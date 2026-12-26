using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct EnemyLobPath : INetworkSerializable
    {
        public Vector3 from;
        public Vector3 to;
        public float arch;
        public float seconds;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref from);
            serializer.SerializeValue(ref to);
            serializer.SerializeValue(ref arch);
            serializer.SerializeValue(ref seconds);
        }

        public Vector3 At(float t) => Vector3.LerpUnclamped(from, to, t) + Vector3.up * (4f * arch * t * (1f - t));
    }

    public struct EnemyLobImpact
    {
        public float radius;
        public float damage;
        public float knockback;
        public float slowPercent;
        public float slowSeconds;
        public float poolSeconds;
        public float poolRadius;
        public float poolDps;
        public float poolSlow;
        public float poolHeight;
        public bool airborne;
        public bool blast;
        public float blastStructure;
        public DamageSource source;
        public ulong attackerId;
    }

    [NoAutoStaticsCleanup]
    public class EnemyLob : MonoBehaviour
    {
        const float poolTick = 0.5f;

        struct Pending
        {
            public Vector3 point;
            public float time;
            public EnemyLobImpact impact;
        }

        struct Pool
        {
            public Vector3 point;
            public float until;
            public float next;
            public EnemyLobImpact impact;
        }

        static EnemyLob runner;
        static readonly Dictionary<ulong, float> snares = new Dictionary<ulong, float>();

        readonly List<Pending> pending = new List<Pending>();
        readonly List<Pool> pools = new List<Pool>();

        public static void ServerQueue(Vector3 point, float seconds, EnemyLobImpact impact)
        {
            if (!Game.isServer || Game.enemies == null) return;
            if (runner == null) runner = Game.enemies.gameObject.AddComponent<EnemyLob>();
            runner.pending.Add(new Pending { point = point, time = Time.time + seconds, impact = impact });
        }

        public static bool IsSnared(PlayerAgent player) => player != null && snares.TryGetValue(player.OwnerClientId, out float until) && Time.time < until;

        static void Snare(PlayerAgent victim, float percent, float seconds)
        {
            if (!victim.isAlive) return;
            victim.vitals.ApplySlow(percent, seconds);
            snares[victim.OwnerClientId] = Time.time + seconds;
        }

        void OnEnable()
        {
            GameEvents.sessionEnded += Clear;
        }

        void OnDisable()
        {
            GameEvents.sessionEnded -= Clear;
        }

        void Clear()
        {
            pending.Clear();
            pools.Clear();
        }

        void Update()
        {
            if (!Game.isServer)
            {
                if (pending.Count + pools.Count > 0) Clear();
                return;
            }
            float now = Time.time;
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                Pending shot = pending[i];
                if (now < shot.time) continue;
                pending.RemoveAt(i);
                Land(shot);
            }
            for (int i = pools.Count - 1; i >= 0; i--)
            {
                Pool pool = pools[i];
                if (now >= pool.until)
                {
                    pools.RemoveAt(i);
                    continue;
                }
                if (now < pool.next) continue;
                pool.next = now + poolTick;
                pools[i] = pool;
                Soak(pool);
            }
        }

        void Land(Pending shot)
        {
            if (shot.impact.blast)
            {
                var template = new DamageInfo(shot.impact.damage, shot.point, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.Enemy, shot.impact.attackerId, 0);
                DamageSystem.Explode(shot.point + Vector3.up * 0.25f, shot.impact.radius, shot.impact.damage, shot.impact.blastStructure, template);
                return;
            }
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent victim = players[i];
                if (!Touches(victim, shot.point, shot.impact.radius, 1.9f)) continue;
                Vector3 push = victim.transform.position - shot.point;
                push.y = 0f;
                push = push.sqrMagnitude > 0.01f ? push.normalized : Vector3.forward;
                float share = shot.impact.airborne && GasMask.TryWorn(victim, out _) ? 0.5f : 1f;
                if (!Hit(victim, shot.impact.damage * share, push, shot.impact)) continue;
                if (shot.impact.slowPercent > 0f) Snare(victim, shot.impact.slowPercent, shot.impact.slowSeconds);
                if (shot.impact.knockback > 0f && victim.motor != null) victim.motor.ServerKnock(push * shot.impact.knockback);
            }
            if (shot.impact.poolSeconds <= 0f) return;
            pools.Add(new Pool { point = shot.point, until = Time.time + shot.impact.poolSeconds, next = Time.time + poolTick, impact = shot.impact });
        }

        void Soak(Pool pool)
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                if (!Touches(players[i], pool.point, pool.impact.poolRadius, pool.impact.poolHeight > 0f ? pool.impact.poolHeight : 0.9f) || pool.impact.airborne && GasMask.TryWorn(players[i], out _)) continue;
                if (pool.impact.poolDps > 0f) Hit(players[i], pool.impact.poolDps * poolTick, Vector3.up, pool.impact);
                if (pool.impact.poolSlow > 0f) Snare(players[i], pool.impact.poolSlow, poolTick * 1.5f);
            }
        }

        static bool Touches(PlayerAgent victim, Vector3 point, float radius, float height)
        {
            if (victim == null || !victim.IsSpawned || !victim.isAlive || victim.vitals == null) return false;
            Vector3 offset = victim.transform.position - point;
            if (Mathf.Abs(offset.y) > height || offset.x * offset.x + offset.z * offset.z > radius * radius) return false;
            if (Game.pois != null && Game.pois.IsSafeZone(victim.transform.position)) return false;
            return !Physics.Linecast(point + Vector3.up * 0.5f, victim.transform.position + Vector3.up * 0.9f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
        }

        static bool Hit(PlayerAgent victim, float amount, Vector3 direction, EnemyLobImpact impact)
        {
            var info = new DamageInfo(amount, victim.transform.position + Vector3.up, direction, impact.source).WithAttacker(AttackerKind.Enemy, impact.attackerId, 0);
            return DamageSystem.Apply(victim.vitals, info);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            runner = null;
            snares.Clear();
        }
    }
}
