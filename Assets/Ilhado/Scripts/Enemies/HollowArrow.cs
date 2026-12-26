using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct HollowShot : INetworkSerializable
    {
        const float lobShare = 0.829f;
        const int freeParts = 8;

        public Vector3 from;
        public Vector3 velocity;
        public float gravity;
        public float seconds;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref from);
            serializer.SerializeValue(ref velocity);
            serializer.SerializeValue(ref gravity);
            serializer.SerializeValue(ref seconds);
        }

        public Vector3 At(float t) => from + velocity * t + Vector3.down * (0.5f * gravity * t * t);

        public Vector3 Way(float t) => velocity + Vector3.down * (gravity * t);

        public static HollowShot Lob(Vector3 from, Vector3 to, float gravity)
        {
            float reach = Mathf.Max(3f, new Vector2(to.x - from.x, to.z - from.z).magnitude);
            return Aim(from, to, Mathf.Sqrt(gravity * reach / lobShare), gravity, true);
        }

        public bool isFree
        {
            get
            {
                Vector3 before = from;
                for (int i = 1; i <= freeParts; i++)
                {
                    Vector3 after = At(seconds * 0.97f * i / freeParts);
                    if (Physics.Linecast(before, after, HollowArrow.solidMask, QueryTriggerInteraction.Ignore)) return false;
                    before = after;
                }
                return true;
            }
        }

        public static HollowShot Aim(Vector3 from, Vector3 to, float speed, float gravity, bool high)
        {
            Vector3 offset = to - from;
            Vector3 flat = new Vector3(offset.x, 0f, offset.z);
            float x = Mathf.Max(0.5f, flat.magnitude);
            float square = speed * speed;
            float root = square * square - gravity * (gravity * x * x + 2f * offset.y * square);
            while (root < 0f && speed < 90f)
            {
                speed *= 1.08f;
                square = speed * speed;
                root = square * square - gravity * (gravity * x * x + 2f * offset.y * square);
            }
            float tangent = (square + (high ? 1f : -1f) * Mathf.Sqrt(Mathf.Max(0f, root))) / (gravity * x);
            float angle = Mathf.Atan(tangent);
            Vector3 velocity = flat / x * (Mathf.Cos(angle) * speed) + Vector3.up * (Mathf.Sin(angle) * speed);
            return new HollowShot { from = from, velocity = velocity, gravity = gravity, seconds = x / Mathf.Max(0.5f, Mathf.Cos(angle) * speed) };
        }
    }

    [NoAutoStaticsCleanup]
    public class HollowVolley : MonoBehaviour
    {
        const float girth = 0.4f;
        const float life = 7f;

        struct Flight
        {
            public HollowShot shot;
            public float age;
            public float damage;
            public float push;
            public ulong attacker;
        }

        static HollowVolley runner;

        readonly List<Flight> flights = new List<Flight>(32);

        public static int hits { get; private set; }
        public static int misses { get; private set; }

        public static void ServerLoose(HollowShot shot, float damage, float push, ulong attacker)
        {
            if (!Game.isServer || Game.enemies == null) return;
            if (runner == null) runner = Game.enemies.gameObject.AddComponent<HollowVolley>();
            runner.flights.Add(new Flight { shot = shot, damage = damage, push = push, attacker = attacker });
        }

        void OnEnable() => GameEvents.sessionEnded += Clear;

        void OnDisable() => GameEvents.sessionEnded -= Clear;

        void Clear() => flights.Clear();

        void Update()
        {
            if (!Game.isServer)
            {
                if (flights.Count > 0) Clear();
                return;
            }
            float dt = Time.deltaTime;
            for (int i = flights.Count - 1; i >= 0; i--)
            {
                Flight flight = flights[i];
                Vector3 before = flight.shot.At(flight.age);
                flight.age += dt;
                Vector3 after = flight.shot.At(flight.age);
                flights[i] = flight;
                bool blocked = Physics.Linecast(before, after, out RaycastHit wall, HollowArrow.solidMask, QueryTriggerInteraction.Ignore);
                if (blocked) after = wall.point;
                PlayerAgent victim = Touched(before, after);
                if (victim != null)
                {
                    hits++;
                    Wound(victim, flight, flight.shot.Way(flight.age).normalized);
                    flights.RemoveAt(i);
                    continue;
                }
                if (!blocked && flight.age < life) continue;
                misses++;
                flights.RemoveAt(i);
            }
        }

        static void Wound(PlayerAgent victim, Flight flight, Vector3 way)
        {
            Vector3 point = victim.transform.position + Vector3.up * 1.2f;
            var info = new DamageInfo(flight.damage, point, way, DamageSource.Bullet).WithAttacker(AttackerKind.Enemy, flight.attacker, 0);
            if (victim.weapon != null && victim.weapon.isGuarding)
            {
                if (victim.weapon.ServerGuard(info, flight.damage) <= 0f) return;
                info = new DamageInfo(flight.damage, point, way, DamageSource.Melee);
            }
            if (DamageSystem.Apply(victim.vitals, info) && victim.motor != null) victim.motor.ServerKnock(new Vector3(way.x, 0f, way.z).normalized * flight.push);
        }

        public static PlayerAgent Touched(Vector3 before, Vector3 after)
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive || player.vitals == null || Game.pois != null && Game.pois.IsSafeZone(player.transform.position)) continue;
                Vector3 feet = player.transform.position + Vector3.up * 0.3f;
                Vector3 head = player.transform.position + Vector3.up * Mathf.Max(0.45f, player.eyePosition.y - player.transform.position.y);
                if (Gap(before, after, feet, head) < girth) return player;
            }
            return null;
        }

        static float Gap(Vector3 p, Vector3 q, Vector3 a, Vector3 b)
        {
            Vector3 u = q - p;
            Vector3 v = b - a;
            Vector3 w = p - a;
            float uu = Vector3.Dot(u, u);
            float uv = Vector3.Dot(u, v);
            float vv = Vector3.Dot(v, v);
            float uw = Vector3.Dot(u, w);
            float vw = Vector3.Dot(v, w);
            float denominator = uu * vv - uv * uv;
            float s = denominator > 0.0001f ? Mathf.Clamp01((uv * vw - vv * uw) / denominator) : 0f;
            float t = vv > 0.0001f ? Mathf.Clamp01((uv * s + vw) / vv) : 0f;
            s = uu > 0.0001f ? Mathf.Clamp01((uv * t - uw) / uu) : 0f;
            return (p + u * s - a - v * t).magnitude;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            runner = null;
            hits = 0;
            misses = 0;
        }
    }

    public class HollowArrow : MonoBehaviour, IPoolable
    {
        public const int solidMask = Layers.defaultMask | Layers.worldMask | Layers.structureMask | 1 << Layers.pane;
        const float stay = 5f;

        public Transform model;
        public TrailRenderer trail;
        public GameObject hitVfx;
        public float sink = 0.12f;

        HollowShot shot;
        float age;
        float stuck;
        bool flying;

        public void OnSpawned()
        {
            flying = false;
            age = 0f;
            if (trail != null)
            {
                trail.emitting = false;
                trail.Clear();
            }
        }

        public void OnDespawned() => flying = false;

        public void Launch(HollowShot value)
        {
            shot = value;
            age = 0f;
            stuck = 0f;
            flying = true;
            transform.SetPositionAndRotation(shot.from, Quaternion.LookRotation(shot.velocity));
            transform.localScale = Vector3.one;
            if (trail == null) return;
            trail.Clear();
            trail.emitting = true;
        }

        void Update()
        {
            if (!flying)
            {
                if (stuck <= 0f) return;
                stuck -= Time.deltaTime;
                if (stuck < 0.6f) transform.localScale = Vector3.one * Mathf.Clamp01(stuck / 0.6f);
                if (stuck <= 0f) Pools.Despawn(gameObject);
                return;
            }
            Vector3 before = transform.position;
            age += Time.deltaTime;
            Vector3 after = shot.At(age);
            Vector3 way = shot.Way(age).normalized;
            if (HollowVolley.Touched(before, after) != null)
            {
                Burst(after, -way);
                Pools.Despawn(gameObject);
                return;
            }
            if (Physics.Linecast(before, after, out RaycastHit wall, solidMask, QueryTriggerInteraction.Ignore))
            {
                flying = false;
                stuck = stay;
                transform.SetPositionAndRotation(wall.point + way * sink, Quaternion.LookRotation(way));
                if (trail != null) trail.emitting = false;
                Burst(wall.point, wall.normal);
                return;
            }
            transform.SetPositionAndRotation(after, Quaternion.LookRotation(way));
            if (age > 8f) Pools.Despawn(gameObject);
        }

        void Burst(Vector3 point, Vector3 normal)
        {
            if (hitVfx != null) Vfx.Spawn(hitVfx, point, Quaternion.LookRotation(normal));
            Sfx.PlayAt(SfxId.ImpactStone, point, 0.6f, Random.Range(1.2f, 1.4f), 26f);
        }
    }
}
