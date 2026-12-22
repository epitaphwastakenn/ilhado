using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class OrbitalSystem : NetworkBehaviour
    {
        sealed class Run
        {
            public OrbitalData strike;
            public Vector3[] path;
            public int ticks;
            public bool ignited;
            public readonly Dictionary<BossBase, float> dealt = new Dictionary<BossBase, float>();
        }

        sealed class Call
        {
            public ulong client;
            public Vector3 target;
            public float at;
        }

        public const string itemId = "canhao_orbital";
        public const float callSeconds = AirstrikeSystem.callSeconds;
        const float shelterDepth = 2f;

        public float tickSeconds = 0.2f;
        public float siegeDamage = 8000f;
        public float siegeEdge = 2.5f;
        public float siegeFocus = 3.2f;
        public float coreRadius = 3.6f;
        public float coreDamage = 420f;
        public float scorchRadius = 6.5f;
        public float scorchDamage = 60f;
        public float circleDamage = 9f;
        public float creatureScale = 3f;
        public float bossShare = 0.3f;
        public float blastRadius = 14f;
        public float blastDamage = 170f;
        public float doorDamage = 260f;
        public float ceiling = 420f;

        [NonSerialized] public NetworkList<OrbitalData> strikes = new NetworkList<OrbitalData>();

        readonly List<Run> runs = new List<Run>();
        readonly List<Call> calls = new List<Call>();
        readonly Collider[] caught = new Collider[192];
        readonly HashSet<Component> burned = new HashSet<Component>();

        public static OrbitalSystem instance { get; private set; }

        public float clock => IsSpawned && NetworkManager != null ? (float)NetworkManager.ServerTime.Time : 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public override void OnNetworkSpawn() => instance = this;

        public override void OnNetworkDespawn()
        {
            if (instance == this) instance = null;
            runs.Clear();
            calls.Clear();
            ClearShows();
        }

        public bool isBusy
        {
            get
            {
                if (calls.Count > 0) return true;
                float now = clock;
                for (int i = 0; i < strikes.Count; i++)
                {
                    if (now - strikes[i].time < OrbitalPlan.busyTime) return true;
                }
                return false;
            }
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
            if (!IsServer || player == null || !player.isAlive || player.inventory == null) return "Você não pode chamar o satélite agora";
            if (!float.IsFinite(target.x) || !float.IsFinite(target.y) || !float.IsFinite(target.z)) return "Alvo inválido";
            if (player.inventory.heldItem == null || player.inventory.heldItem.id != itemId) return "Segure o controle orbital para chamar o satélite";
            Vector3 offset = target - player.transform.position;
            float reach = OrbitalPlan.maxRange + 10f;
            if (offset.x * offset.x + offset.z * offset.z > reach * reach) return "Alvo longe demais";
            string blocked = OrbitalPlan.Blocked(target);
            if (blocked != null) return blocked;
            if (isBusy) return "O satélite já está disparando. Espere ele esfriar";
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
                ServeBeams(now);
            }
            if (!CombatLibrary.canRender || !Game.worldReady) return;
            UpdateShows(now);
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
                    player.inventory.ServerNotify("O sinal caiu: cadê o controle orbital?", true);
                    continue;
                }
                ServerLaunch(call.client, call.target);
            }
        }

        public OrbitalData ServerLaunch(ulong client, Vector3 target)
        {
            var strike = new OrbitalData { caller = client, target = target, time = clock, seed = Random.Range(1, 1000000) };
            int count = Mathf.CeilToInt(OrbitalPlan.burn / tickSeconds);
            var run = new Run { strike = strike, path = new Vector3[count] };
            for (int i = 0; i < count; i++) run.path[i] = Grounded(OrbitalPlan.Beam(strike, OrbitalPlan.ignite + (i + 0.5f) * tickSeconds));
            strikes.Add(strike);
            runs.Add(run);
            return strike;
        }

        void ServeBeams(float now)
        {
            for (int i = strikes.Count - 1; i >= 0; i--)
            {
                if (now - strikes[i].time >= OrbitalPlan.endTime) strikes.RemoveAt(i);
            }
            for (int r = runs.Count - 1; r >= 0; r--)
            {
                Run run = runs[r];
                float age = now - run.strike.time;
                if (age < OrbitalPlan.ignite) continue;
                if (!run.ignited) Ignite(run);
                while (run.ticks < run.path.Length && age >= OrbitalPlan.ignite + run.ticks * tickSeconds)
                {
                    Scald(run, run.ticks);
                    run.ticks++;
                }
                if (run.ticks < run.path.Length) continue;
                Cool(run);
                runs.RemoveAt(r);
            }
        }

        DamageInfo Template(Run run, Vector3 point) => new DamageInfo(0f, point, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.Player, run.strike.caller, Game.items.IndexOf(itemId));

        void Ignite(Run run)
        {
            run.ignited = true;
            Vector3 center = run.strike.target;
            DamageSystem.Explode(center + Vector3.up * 1.2f, blastRadius, blastDamage, doorDamage, Template(run, center), false, true);
            if (Game.resources != null) Game.resources.ServerFellRadius(center, 6f, 16);
            FireSystem.ServerChar(center, 4.6f);
            Kindle(run, 4, OrbitalPlan.radius + 2f, OrbitalPlan.radius + 7f);
        }

        static void Kindle(Run run, int count, float from, float to)
        {
            float start = Random.Range(0f, 360f);
            for (int i = 0; i < count; i++)
            {
                Vector3 offset = Quaternion.Euler(0f, start + (i + Random.value * 0.5f) * 360f / count, 0f) * Vector3.forward * Random.Range(from, to);
                Fire.ServerIgniteArea(Grounded(run.strike.target + offset), 1.2f, run.strike.caller);
            }
        }

        void Scald(Run run, int tick)
        {
            Vector3 beam = run.path[tick];
            DamageInfo template = Template(run, beam);
            DamageSystem.ServerSiege(run.strike.target, OrbitalPlan.radius + siegeEdge, siegeDamage, template, piece => SiegeShare(run, tick, piece.center));
            Burn(run, beam, template);
            if (tick % 3 == 0 && Game.resources != null) Game.resources.ServerFellRadius(beam, coreRadius + 0.8f, 10);
            if (tick % 6 == 3 && WorldDoors.instance != null) WorldDoors.instance.ServerBlast(beam, scorchRadius, doorDamage, template);
            if (tick % 9 == 8) FireSystem.ServerChar(run.strike.target, 4.6f + OrbitalPlan.radius * 0.6f * tick / run.path.Length);
        }

        static Vector3 Grounded(Vector3 point)
        {
            point.y = Mathf.Max(Game.terrain.SurfaceHeight(point.x, point.z), Game.terrain.seaLevel);
            return point;
        }

        float SiegeShare(Run run, int tick, Vector3 point)
        {
            float total = 0f;
            for (int i = 0; i < run.path.Length; i++) total += SiegeWeight(run.path[i], point);
            Vector3 offset = point - run.strike.target;
            offset.y = 0f;
            float edge = Mathf.Clamp01((OrbitalPlan.radius + siegeEdge - offset.magnitude) / Mathf.Max(0.1f, siegeEdge - 1f));
            return SiegeWeight(run.path[tick], point) / Mathf.Max(0.0001f, total) * edge;
        }

        float SiegeWeight(Vector3 beam, Vector3 point)
        {
            float x = beam.x - point.x;
            float z = beam.z - point.z;
            return 0.06f + 1f / (1f + (x * x + z * z) / (siegeFocus * siegeFocus));
        }

        void Burn(Run run, Vector3 beam, DamageInfo template)
        {
            DamageSystem.SyncPhysics();
            int mask = DamageSystem.explosionMask & ~Layers.structureMask;
            int count = Physics.OverlapCapsuleNonAlloc(run.strike.target + Vector3.down * OrbitalPlan.radius, run.strike.target + Vector3.up * ceiling, OrbitalPlan.radius, caught, mask, QueryTriggerInteraction.Ignore);
            burned.Clear();
            for (int i = 0; i < count; i++)
            {
                Collider collider = caught[i];
                if (collider == null) continue;
                IDamageable target = collider.GetComponentInParent<IDamageable>();
                var component = target as Component;
                if (component == null || !target.isAlive || DamageSystem.IsStructure(component)) continue;
                Bounds bounds = collider.bounds;
                if (bounds.max.y < Grounded(bounds.center).y - shelterDepth || !burned.Add(component)) continue;
                Vector3 closest = bounds.ClosestPoint(new Vector3(beam.x, bounds.center.y, beam.z));
                float x = closest.x - beam.x;
                float z = closest.z - beam.z;
                float gap = Mathf.Sqrt(x * x + z * z);
                float amount = gap <= coreRadius ? coreDamage : gap <= scorchRadius ? scorchDamage : circleDamage;
                if (!(component is PlayerVitals)) amount = Limit(run, component, amount * creatureScale);
                if (amount < 0.5f) continue;
                DamageInfo info = template;
                info.amount = amount;
                info.point = closest;
                info.direction = gap > 0.05f ? new Vector3(x / gap, 0.25f, z / gap).normalized : Vector3.up;
                DamageSystem.Apply(target, info);
            }
            burned.Clear();
        }

        float Limit(Run run, Component target, float amount)
        {
            var boss = target as BossBase;
            if (boss == null) return amount;
            run.dealt.TryGetValue(boss, out float dealt);
            float allowed = Mathf.Clamp(boss.maxHealthValue.Value * bossShare - dealt, 0f, amount);
            run.dealt[boss] = dealt + allowed;
            return allowed;
        }

        void Cool(Run run)
        {
            FireSystem.ServerChar(run.strike.target, OrbitalPlan.radius + 0.8f);
            Kindle(run, 5, OrbitalPlan.radius + 1f, OrbitalPlan.radius + 5f);
        }
    }
}
