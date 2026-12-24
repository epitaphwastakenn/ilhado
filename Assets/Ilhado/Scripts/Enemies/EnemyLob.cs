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

        readonly List<Pending> pending = new List<Pending>();
        readonly List<Pool> pools = new List<Pool>();

        public static void ServerQueue(Vector3 point, float seconds, EnemyLobImpact impact)
        {
            if (!Game.isServer || Game.enemies == null) return;
            if (runner == null) runner = Game.enemies.gameObject.AddComponent<EnemyLob>();
            runner.pending.Add(new Pending { point = point, time = Time.time + seconds, impact = impact });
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
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent victim = players[i];
                if (!Touches(victim, shot.point, shot.impact.radius, 1.9f)) continue;
                Vector3 push = victim.transform.position - shot.point;
                push.y = 0f;
                push = push.sqrMagnitude > 0.01f ? push.normalized : Vector3.forward;
                if (!Hit(victim, shot.impact.damage, push, shot.impact)) continue;
                if (shot.impact.slowPercent > 0f) victim.vitals.ApplySlow(shot.impact.slowPercent, shot.impact.slowSeconds);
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
                if (Touches(players[i], pool.point, pool.impact.poolRadius, 0.9f)) Hit(players[i], pool.impact.poolDps * poolTick, Vector3.up, pool.impact);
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
        }
    }
}
