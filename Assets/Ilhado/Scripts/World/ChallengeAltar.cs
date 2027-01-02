using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum AltarState : byte
    {
        Idle,
        Summoning,
        Active,
        Cooling
    }

    [NoAutoStaticsCleanup]
    public partial class ChallengeAltar : NetworkBehaviour, IInteractable
    {
        public const float summonSeconds = 3.4f;
        public const float omenSeconds = 5f;
        public const float holdSeconds = 1.1f;
        public const float reach = 4.6f;
        public const float spawnRing = 8.2f;
        public const float keepOut = 13f;
        public const float arenaRadius = 32f;
        const float plinthFoot = -0.35f;

        static readonly List<ChallengeAltar> registry = new List<ChallengeAltar>();
        public static IReadOnlyList<ChallengeAltar> all => registry;

        public NetworkVariable<FixedString32Bytes> enemyId = new NetworkVariable<FixedString32Bytes>();
        public NetworkVariable<byte> state = new NetworkVariable<byte>(0);
        public NetworkVariable<byte> alive = new NetworkVariable<byte>(0);
        public NetworkVariable<bool> omen = new NetworkVariable<bool>(false);
        public NetworkVariable<int> readyDay = new NetworkVariable<int>(0);
        public NetworkVariable<double> changedAt = new NetworkVariable<double>(0);

        string pendingEnemy;
        int pendingDay;
        float charge;
        bool charging;
        string shownId;
        string shownName = string.Empty;
        string danger = string.Empty;
        int dangerFor = -1;

        public AltarState phase => (AltarState)state.Value;
        public string guardianId
        {
            get
            {
                Refresh();
                return shownId;
            }
        }
        public string guardianName
        {
            get
            {
                Refresh();
                return shownName;
            }
        }
        public float phaseTime => Mathf.Max(0f, (float)(Now() - changedAt.Value));
        public float summonTime => omen.Value ? omenSeconds : summonSeconds;
        public float charge01 => Mathf.Clamp01(charge / holdSeconds);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => registry.Clear();

        public static bool Near(Vector3 position, float distance)
        {
            for (int i = 0; i < registry.Count; i++)
            {
                if (registry[i] != null && BossBase.PlanarDistance(registry[i].transform.position, position) < distance) return true;
            }
            return false;
        }

        public void ServerSetup(string id, int day)
        {
            pendingEnemy = id;
            pendingDay = day;
        }

        public override void OnNetworkSpawn()
        {
            if (!registry.Contains(this)) registry.Add(this);
            if (IsServer)
            {
                enemyId.Value = new FixedString32Bytes(pendingEnemy ?? "gosma");
                readyDay.Value = pendingDay;
                changedAt.Value = Now() - 60d;
                state.Value = (byte)(Day() < pendingDay ? AltarState.Cooling : AltarState.Idle);
            }
            BeginLook();
        }

        public override void OnNetworkDespawn()
        {
            registry.Remove(this);
            EndLook();
        }

        public override void OnDestroy()
        {
            registry.Remove(this);
            base.OnDestroy();
        }

        void Refresh()
        {
            if (shownId != null && enemyId.Value.Equals(shownId)) return;
            shownId = enemyId.Value.ToString();
            GameObject prefab = Game.enemies != null ? Game.enemies.PrefabFor(shownId) : null;
            Enemy template = prefab != null ? prefab.GetComponent<Enemy>() : null;
            shownName = template != null ? template.displayName : shownId;
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            switch (phase)
            {
                case AltarState.Idle when Volcano.Drowns(transform.position): return "O altar está debaixo da lava";
                case AltarState.Idle: return charging ? "Invocando..." : "[E] Segure para desafiar 3 gigantes: " + guardianName + "   " + Danger();
                case AltarState.Summoning: return "Afaste-se!";
                case AltarState.Active: return "Desafio em andamento";
                default:
                    int days = Mathf.Max(1, readyDay.Value - Day());
                    return days == 1 ? "Altar apagado. Reacende amanhã" : "Altar apagado. Reacende em " + days + " dias";
            }
        }

        string Danger()
        {
            int company = 0;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++) if (players[i] != null && players[i].IsSpawned && players[i].isAlive && Vector3.Distance(players[i].transform.position, transform.position) < 60f && (players[i] == Game.localPlayer || Game.groups != null && Game.groups.AreAllies(Game.localPlayer, players[i]))) company++;
            if (company == dangerFor) return danger;
            dangerFor = company;
            danger = company <= 1 ? UiKit.Colored("<b>MORTAL SOZINHO</b>", UiTheme.bad) : company == 2 ? UiKit.Colored("<b>DIFÍCIL EM DUPLA</b>", UiTheme.accent) : UiKit.Colored("<b>JUSTO PARA " + company + "</b>", UiTheme.good);
            return danger;
        }

        public bool CanInteract(PlayerAgent viewer) => IsSpawned && phase == AltarState.Idle && viewer != null && viewer.isAlive && !Volcano.Drowns(transform.position);

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer)) return;
            charging = true;
            charge = 0f;
        }

        void TickCharge(float dt)
        {
            PlayerAgent local = Game.localPlayer;
            bool held = charging && phase == AltarState.Idle && local != null && local.isAlive && GameInput.gameplayEnabled && (GameInput.RawHeld(GameButton.Interact) || holdForTest) && BossBase.PlanarDistance(local.transform.position, transform.position) < reach;
            if (!held)
            {
                charging = false;
                charge = Mathf.MoveTowards(charge, 0f, dt * 2f);
                return;
            }
            charge += dt;
            if (charge < holdSeconds) return;
            charging = false;
            RequestActivateRpc();
        }

        [System.NonSerialized] public bool holdForTest;

        [Rpc(SendTo.Server)]
        void RequestActivateRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || phase != AltarState.Idle || Day() < readyDay.Value || Volcano.Drowns(transform.position)) return;
            if ((player.transform.position - transform.position).magnitude > reach + 2f || !InteractSight.ServerReaches(player, this)) return;
            if (AltarSystem.instance != null) AltarSystem.instance.ServerActivate(this, player);
        }

        public void ServerEnter(AltarState next)
        {
            if (!IsServer || !IsSpawned) return;
            changedAt.Value = Now();
            state.Value = (byte)next;
        }

        public static Vector3 SpawnWay(float yaw, int index) => Quaternion.Euler(0f, yaw + 60f + index * 120f, 0f) * Vector3.forward;

        public Vector3 SpawnSpot(int index)
        {
            Vector3 spot = transform.position + SpawnWay(transform.eulerAngles.y, index) * spawnRing;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return spot;
            spot.y = terrain.GetHeight(spot.x, spot.z);
            for (int i = 0; i < 8; i++) spot.y = Mathf.Max(spot.y, terrain.GetHeight(spot.x + Mathf.Cos(i * Mathf.PI * 0.25f) * 2f, spot.z + Mathf.Sin(i * Mathf.PI * 0.25f) * 2f));
            spot.y = Mathf.Max(spot.y, transform.position.y + plinthFoot);
            return spot;
        }

        static int Day() => Game.world != null ? Game.world.day.Value : 1;

        double Now()
        {
            NetworkManager manager = NetworkManager;
            return manager != null && manager.IsListening ? manager.ServerTime.Time : Time.timeAsDouble;
        }
    }
}
