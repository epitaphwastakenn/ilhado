using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class SecretVault
    {
        const float turnGrace = 0.7f;
        const float turnLoss = 0.35f;
        const float blastNeeded = 600f;
        const float blastMemory = 90f;
        const float noiseReach = 42f;
        const float noiseEvery = 5f;
        const float witnessReach = 20f;
        const float newsReach = 90f;
        const float firstWave = 0.18f;
        const float secondWave = 0.62f;
        static readonly Vector3[] doorsOfWave = { new Vector3(-10.8f, 0.1f, 2.9f), new Vector3(-9.4f, 0.1f, 5.4f), new Vector3(-13.4f, 0.1f, 2.2f) };
        static readonly string[] firstMen = { MafiaRules.henchmanId, MafiaRules.sawedManId };
        static readonly string[] secondMen = { MafiaRules.henchmanId, MafiaRules.sawedManId, MafiaRules.heavyId };

        [System.NonSerialized] public NetworkVariable<bool> vaultOpen = new NetworkVariable<bool>(false);
        [System.NonSerialized] public NetworkVariable<float> vaultTurn = new NetworkVariable<float>(0f);

        MafiaVault mafiaVault;
        PlayerAgent turner;
        float turnedAt = -10f;
        float nextNoise;
        float blast;
        float blastAt;
        int waves;

        public MafiaVault vaultDoor => mafiaVault;

        void SpawnVault()
        {
            vaultOpen.OnValueChanged += OnVaultOpen;
            if (!IsServer || Game.save == null) return;
            Game.save.capturing += CaptureVault;
            Game.save.restored += RestoreVault;
        }

        void DespawnVault()
        {
            vaultOpen.OnValueChanged -= OnVaultOpen;
            if (Game.save != null)
            {
                Game.save.capturing -= CaptureVault;
                Game.save.restored -= RestoreVault;
            }
            DropVault();
        }

        void DropVault()
        {
            if (mafiaVault != null) Destroy(mafiaVault.gameObject);
            mafiaVault = null;
        }

        void ReadyVault()
        {
            DropVault();
            if (IsServer)
            {
                vaultOpen.Value = false;
                vaultTurn.Value = 0f;
                turner = null;
                blast = 0f;
                waves = 0;
            }
            if (!PieceHooks.TryFind(MafiaRules.vaultHook, out PieceHooks.Hook hook)) return;
            mafiaVault = MafiaVault.Raise(null, hook);
            if (mafiaVault != null) mafiaVault.SetOpen(vaultOpen.Value, true);
        }

        void OnVaultOpen(bool previous, bool current)
        {
            if (mafiaVault != null) mafiaVault.SetOpen(current, false);
        }

        void CaptureVault(WorldSave save) => save.mafiaVault = vaultOpen.Value;

        void RestoreVault(WorldSave save)
        {
            if (!IsServer || !save.mafiaVault) return;
            vaultOpen.Value = true;
            if (mafiaVault != null) mafiaVault.SetOpen(true, true);
        }

        bool AtVault(PlayerAgent player) => player != null && player.isAlive && mafiaVault != null && !vaultOpen.Value && mafiaVault.Distance(player.eyePosition) < MafiaVault.reach + 1.5f;

        [Rpc(SendTo.Server)]
        public void TurnVaultRpc(RpcParams rpcParams = default) => ServerTurnVault(Game.FindPlayer(rpcParams.Receive.SenderClientId));

        public void ServerTurnVault(PlayerAgent player)
        {
            if (!IsServer || !AtVault(player) || mafiaVault.IsBehind(player.eyePosition)) return;
            if (turner != null && turner != player && Time.time - turnedAt < turnGrace) return;
            turner = player;
            turnedAt = Time.time;
        }

        [Rpc(SendTo.Server)]
        public void UnlockVaultRpc(RpcParams rpcParams = default) => ServerUnlockVault(Game.FindPlayer(rpcParams.Receive.SenderClientId));

        public bool ServerUnlockVault(PlayerAgent player)
        {
            if (!IsServer || !AtVault(player) || player.inventory == null) return false;
            if (!mafiaVault.IsBehind(player.eyePosition))
            {
                ItemDefinition key = Game.items.Find(MafiaRules.vaultKeyId);
                if (key == null || !player.inventory.ServerConsume(Game.items.IndexOf(MafiaRules.vaultKeyId), 1)) return false;
            }
            OpenVault(player, "O cofre dos Bellacorte abriu. Educado, com chave e tudo.");
            return true;
        }

        void OpenVault(PlayerAgent player, string news)
        {
            if (vaultOpen.Value) return;
            vaultOpen.Value = true;
            vaultTurn.Value = 0f;
            turner = null;
            if (player != null) MafiaRules.ServerVaultOpened(player);
            if (Game.chat == null) return;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent near = Game.players[i];
                if (near != null && (near.transform.position - mafiaVault.center).sqrMagnitude < newsReach * newsReach) Game.chat.ServerNotify(near.OwnerClientId, news, UiTheme.accent);
            }
        }

        public void ServerBlastVault(Vector3 point, float radius, float force, DamageInfo info)
        {
            if (!IsServer || mafiaVault == null || vaultOpen.Value || force <= 0f) return;
            float gap = mafiaVault.Distance(point);
            if (gap > radius * 0.6f) return;
            if (Time.time - blastAt > blastMemory) blast = 0f;
            blastAt = Time.time;
            blast += force * Mathf.Clamp01(1.15f - gap / Mathf.Max(0.5f, radius));
            PlayerAgent bomber = info.fromPlayer ? Game.FindPlayer(info.attackerClientId) : null;
            if (bomber != null) Noise(bomber);
            if (blast >= blastNeeded) OpenVault(bomber, "O cofre dos Bellacorte abriu. A vizinhança inteira ouviu.");
        }

        void TickVault(float dt)
        {
            if (mafiaVault == null || vaultOpen.Value) return;
            bool busy = turner != null && Time.time - turnedAt < turnGrace && AtVault(turner);
            if (!busy)
            {
                turner = null;
                if (vaultTurn.Value > 0f) vaultTurn.Value = Mathf.Max(0f, vaultTurn.Value - dt * turnLoss / MafiaVault.turnSeconds);
                if (vaultTurn.Value <= 0f) waves = 0;
                return;
            }
            float turn = Mathf.Min(1f, vaultTurn.Value + dt / MafiaVault.turnSeconds);
            vaultTurn.Value = turn;
            if (Time.time >= nextNoise)
            {
                nextNoise = Time.time + noiseEvery;
                Noise(turner);
            }
            if (waves == 0 && turn > firstWave) SendMen(firstMen, turner);
            else if (waves == 1 && turn > secondWave) SendMen(secondMen, turner);
            if (turn >= 1f) OpenVault(turner, "O segredo do cofre cedeu. Os Bellacorte vão trocar de número.");
        }

        void Noise(PlayerAgent player)
        {
            Witness(player);
            if (Game.enemies == null) return;
            IReadOnlyList<Enemy> men = Game.enemies.active;
            for (int i = 0; i < men.Count; i++) if (men[i] != null && men[i].isAlive && MafiaRules.IsFamily(men[i].enemyId) && (men[i].transform.position - mafiaVault.center).sqrMagnitude < noiseReach * noiseReach) men[i].ServerAlert(player);
        }

        void Witness(PlayerAgent player)
        {
            if (Game.enemies == null || !MafiaRules.Disguised(player)) return;
            IReadOnlyList<Enemy> men = Game.enemies.active;
            for (int i = 0; i < men.Count; i++)
            {
                if (men[i] == null || !men[i].isAlive || !MafiaRules.IsFamily(men[i].enemyId) || (men[i].transform.position - player.transform.position).sqrMagnitude > witnessReach * witnessReach) continue;
                if (Physics.Linecast(men[i].center, player.eyePosition, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                MafiaRules.ServerBlow(player);
                return;
            }
        }

        void SendMen(string[] men, PlayerAgent player)
        {
            waves++;
            if (Game.enemies == null) return;
            for (int i = 0; i < men.Length; i++)
            {
                if (Game.enemies.PrefabFor(men[i]) == null) continue;
                Enemy man = Game.enemies.ServerSpawn(men[i], mafiaVault.transform.TransformPoint(doorsOfWave[i % doorsOfWave.Length]), 1f, true);
                if (man != null) man.ServerAlert(player);
            }
        }
    }
}
