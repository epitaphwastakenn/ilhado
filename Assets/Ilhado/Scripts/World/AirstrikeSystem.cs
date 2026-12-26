using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class AirstrikeSystem : NetworkBehaviour
    {
        sealed class Run
        {
            public StrikeData strike;
            public readonly bool[] done = new bool[StrikePlan.bombCount];
            public readonly Dictionary<BossBase, float> dealt = new Dictionary<BossBase, float>();
        }

        sealed class Call
        {
            public ulong client;
            public Vector3 target;
            public float at;
        }

        public const string itemId = "radio_aereo";
        public const float callSeconds = 1.3f;

        public float bombRadius = 6.2f;
        public float leaderRadius = 6.8f;
        public float bombDamage = 220f;
        public float bombStructureDamage = 190f;
        public float centerStructureDamage = 650f;
        public float siegeDamage = 3300f;
        public float siegeEdge = 3.5f;
        public float bossShare = 0.15f;
        public int maxStrikes = 4;

        [NonSerialized] public NetworkList<StrikeData> strikes = new NetworkList<StrikeData>();

        readonly List<Run> runs = new List<Run>();
        readonly List<Call> calls = new List<Call>();
        static Run bombing;

        public static AirstrikeSystem instance { get; private set; }

        public float clock => IsSpawned && NetworkManager != null ? (float)NetworkManager.ServerTime.Time : 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            instance = null;
            bombing = null;
        }

        public override void OnNetworkSpawn() => instance = this;

        public override void OnNetworkDespawn()
        {
            if (instance == this) instance = null;
            runs.Clear();
            calls.Clear();
            DamageSystem.ClearSiege();
            ClearShows();
        }

        public bool IsBusy(ulong client)
        {
            for (int i = 0; i < strikes.Count; i++)
            {
                if (strikes[i].caller == client) return true;
            }
            for (int i = 0; i < calls.Count; i++)
            {
                if (calls[i].client == client) return true;
            }
            return false;
        }

        public void RequestStrike(Vector3 target)
        {
            if (IsSpawned) StrikeRpc(target);
        }

        [Rpc(SendTo.Server)]
        void StrikeRpc(Vector3 target, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            string refusal = ServerCall(player, target);
            if (refusal != null && player != null && player.inventory != null) player.inventory.ServerNotify(refusal, true);
        }

        public string ServerCall(PlayerAgent player, Vector3 target)
        {
            if (!IsServer || player == null || !player.isAlive || player.inventory == null) return "Você não pode chamar um ataque agora";
            if (!float.IsFinite(target.x) || !float.IsFinite(target.y) || !float.IsFinite(target.z)) return "Alvo inválido";
            if (player.inventory.heldItem == null || player.inventory.heldItem.id != itemId) return "Segure o rádio para chamar o ataque";
            Vector3 offset = target - player.transform.position;
            if (offset.x * offset.x + offset.z * offset.z > (StrikePlan.maxRange + 10f) * (StrikePlan.maxRange + 10f)) return "Alvo longe demais";
            string blocked = StrikePlan.Blocked(target);
            if (blocked != null) return blocked;
            if (IsBusy(player.OwnerClientId)) return "Você já tem um ataque aéreo a caminho";
            if (strikes.Count + calls.Count >= maxStrikes) return CavernSky.active ? "O teto já está caindo em outros lugares. Tente daqui a pouco" : "Todos os aviões estão no ar. Tente daqui a pouco";
            target.y = Mathf.Max(Game.terrain.SurfaceHeight(target.x, target.z), Game.terrain.seaLevel);
            calls.Add(new Call { client = player.OwnerClientId, target = target, at = clock + callSeconds });
            CallRpc(player.OwnerClientId);
            return null;
        }

        void Update()
        {
            if (!IsSpawned) return;
            float now = clock;
            if (IsServer)
            {
                ServeCalls(now);
                ServeBombs(now);
                DamageSystem.TickSiege();
            }
            if (!CombatLibrary.canRender || !Game.worldReady) return;
            UpdateShows(now);
            AirstrikeRadio.Tidy();
        }

        void ServeCalls(float now)
        {
            for (int i = calls.Count - 1; i >= 0; i--)
            {
                Call call = calls[i];
                if (now < call.at) continue;
                calls.RemoveAt(i);
                PlayerAgent player = Game.FindPlayer(call.client);
                if (player == null || !player.isAlive || player.inventory == null) continue;
                if (!player.inventory.ServerConsume(Game.items.IndexOf(itemId), 1))
                {
                    player.inventory.ServerNotify("A chamada caiu: cadê o rádio?", true);
                    continue;
                }
                ServerLaunch(call.client, player.transform.position, call.target);
            }
        }

        public StrikeData ServerLaunch(ulong client, Vector3 from, Vector3 target)
        {
            int seed = Random.Range(1, 1000000);
            var strike = new StrikeData { caller = client, target = target, time = clock, seed = seed };
            strike.heading = StrikePlan.ChooseHeading(from, target, seed, out strike.altitude);
            strikes.Add(strike);
            runs.Add(new Run { strike = strike });
            return strike;
        }

        void ServeBombs(float now)
        {
            for (int r = runs.Count - 1; r >= 0; r--)
            {
                Run run = runs[r];
                float age = now - run.strike.time;
                for (int i = 0; i < StrikePlan.bombCount; i++)
                {
                    if (run.done[i]) continue;
                    StrikeBomb bomb = StrikePlan.Bomb(run.strike, i);
                    if (age < bomb.impact) continue;
                    run.done[i] = true;
                    Detonate(run, bomb);
                }
                if (age < StrikePlan.endTime) continue;
                runs.RemoveAt(r);
                strikes.Remove(run.strike);
            }
        }

        void Detonate(Run run, StrikeBomb bomb)
        {
            Vector3 point = StrikePlan.Ground(bomb.x, bomb.z, run.strike.altitude - 4f) + Vector3.up * 0.35f;
            DamageInfo template = new DamageInfo(bombDamage, point, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.Player, run.strike.caller, Game.items.IndexOf(itemId));
            bombing = run;
            try
            {
                DamageSystem.Explode(point, bomb.plane == 0 ? leaderRadius : bombRadius, bombDamage, bomb.heavy ? centerStructureDamage : bombStructureDamage, template, true, true);
            }
            finally
            {
                bombing = null;
            }
            DamageSystem.ServerSiege(run.strike.target, StrikePlan.radius + siegeEdge, siegeDamage, template, piece => SiegeShare(run, bomb, piece.center));
        }

        float SiegeShare(Run run, StrikeBomb bomb, Vector3 point)
        {
            float total = 0f;
            for (int i = 0; i < StrikePlan.bombCount; i++) total += SiegeWeight(StrikePlan.Bomb(run.strike, i), point);
            Vector3 offset = point - run.strike.target;
            offset.y = 0f;
            float edge = Mathf.Clamp01((StrikePlan.radius + siegeEdge - offset.magnitude) / Mathf.Max(0.1f, siegeEdge - 1f));
            return SiegeWeight(bomb, point) / Mathf.Max(0.0001f, total) * edge;
        }

        static float SiegeWeight(StrikeBomb bomb, Vector3 point)
        {
            float x = bomb.x - point.x;
            float z = bomb.z - point.z;
            return 1f / (1f + (x * x + z * z) / 16f);
        }

        public static float Limit(Component target, float amount)
        {
            var boss = target as BossBase;
            if (bombing == null || boss == null || instance == null) return amount;
            bombing.dealt.TryGetValue(boss, out float dealt);
            float allowed = Mathf.Clamp(boss.maxHealthValue.Value * instance.bossShare - dealt, 0f, amount);
            bombing.dealt[boss] = dealt + allowed;
            return allowed;
        }
    }
}
