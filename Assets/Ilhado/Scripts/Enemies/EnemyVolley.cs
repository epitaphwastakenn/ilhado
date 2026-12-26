using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class EnemyVolley : MonoBehaviour
    {
        const int wallMask = Layers.worldMask | Layers.structureMask | Layers.defaultMask;
        const float bodyWidth = 0.34f;

        struct Shot
        {
            public Vector3 position;
            public Vector3 velocity;
            public float left;
            public float radius;
            public float damage;
            public float knock;
            public ulong attackerId;
        }

        static EnemyVolley runner;

        readonly List<Shot> shots = new List<Shot>(32);

        public static void ServerFire(Vector3 from, Vector3 velocity, float seconds, float radius, float damage, float knock, ulong attackerId)
        {
            if (!Game.isServer || Game.enemies == null) return;
            if (runner == null) runner = Game.enemies.gameObject.AddComponent<EnemyVolley>();
            runner.shots.Add(new Shot { position = from, velocity = velocity, left = seconds, radius = radius, damage = damage, knock = knock, attackerId = attackerId });
        }

        public static float Reach(Vector3 from, Vector3 way, float longest) => Physics.Raycast(from, way, out RaycastHit hit, longest, wallMask, QueryTriggerInteraction.Ignore) ? hit.distance : longest;

        void OnEnable() => GameEvents.sessionEnded += Clear;

        void OnDisable() => GameEvents.sessionEnded -= Clear;

        void Clear() => shots.Clear();

        void Update()
        {
            if (shots.Count == 0) return;
            if (!Game.isServer)
            {
                Clear();
                return;
            }
            float dt = Time.deltaTime;
            for (int i = shots.Count - 1; i >= 0; i--)
            {
                Shot shot = shots[i];
                float step = Mathf.Min(dt, shot.left);
                Vector3 next = shot.position + shot.velocity * step;
                bool ended = Strike(shot, next) || Physics.Linecast(shot.position, next, wallMask, QueryTriggerInteraction.Ignore);
                shot.position = next;
                shot.left -= dt;
                if (ended || shot.left <= 0f) shots.RemoveAt(i);
                else shots[i] = shot;
            }
        }

        static bool Strike(Shot shot, Vector3 next)
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive || player.vitals == null) continue;
                Vector3 feet = player.transform.position;
                if (Game.pois != null && Game.pois.IsSafeZone(feet)) continue;
                Vector3 near = Closest(shot.position, next, feet);
                Vector3 offset = near - feet;
                if (offset.y < -shot.radius || offset.y > Tall(player) + shot.radius || offset.x * offset.x + offset.z * offset.z > (shot.radius + bodyWidth) * (shot.radius + bodyWidth)) continue;
                Vector3 push = new Vector3(shot.velocity.x, 0f, shot.velocity.z).normalized;
                var info = new DamageInfo(shot.damage, near, push, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, shot.attackerId, 0);
                if (DamageSystem.Apply(player.vitals, info) && shot.knock > 0f && player.motor != null) player.motor.ServerKnock(push * shot.knock + Vector3.up * (shot.knock * 0.3f));
                return true;
            }
            return false;
        }

        static Vector3 Closest(Vector3 from, Vector3 to, Vector3 feet)
        {
            Vector3 way = to - from;
            float flat = way.x * way.x + way.z * way.z;
            float along = flat < 0.000001f ? 0f : Mathf.Clamp01(((feet.x - from.x) * way.x + (feet.z - from.z) * way.z) / flat);
            return from + way * along;
        }

        static float Tall(PlayerAgent player)
        {
            byte flags = player.motor != null ? player.motor.moveFlags.Value : (byte)0;
            return (flags & PlayerMotor.flagProne) != 0 ? 0.5f : (flags & PlayerMotor.flagSliding) != 0 ? 0.95f : (flags & PlayerMotor.flagCrouching) != 0 ? 1.25f : 1.8f;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => runner = null;
    }
}
