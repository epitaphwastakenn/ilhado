using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class ProjectileSystem
    {
        struct JellyCharge
        {
            public float next;
            public float stored;
        }

        const int jellyJumps = 3;
        const float jellyReach = 11f;
        const float jellyBite = 0.25f;
        const float jellyShare = 0.55f;
        const float jellyKeep = 0.82f;
        const float jellyPause = 0.14f;

        static readonly Color jellyColor = new Color(0.55f, 0.72f, 1f, 1f);

        [System.NonSerialized] public int jellySparks;
        [System.NonSerialized] public int jellyLeaps;

        readonly Dictionary<ulong, JellyCharge> jellyCharges = new Dictionary<ulong, JellyCharge>();
        readonly Component[] jellyStruck = new Component[jellyJumps + 1];
        readonly Vector3[] jellyStops = new Vector3[jellyJumps];

        public static byte JellySpark(PlayerAgent shooter, PlayerStats stats) => (byte)(shooter != null && stats != null && shooter.motor != null && stats.Has(StatId.JellyFloat) && shooter.motor.isAloft ? jellyJumps : 0);

        void ReleaseJelly(Component target, Vector3 point, float amount, ProjectileSpec spec)
        {
            if (!IsServer || spec.jelly == 0 || amount <= 0f || target == null) return;
            jellyCharges.TryGetValue(spec.ownerClientId, out JellyCharge charge);
            charge.stored += amount;
            if (Time.time < charge.next)
            {
                jellyCharges[spec.ownerClientId] = charge;
                return;
            }
            float damage = charge.stored;
            jellyCharges[spec.ownerClientId] = new JellyCharge { next = Time.time + jellyPause };
            PlayerAgent shooter = Game.FindPlayer(spec.ownerClientId);
            var bite = new DamageInfo(damage * jellyBite, point, Vector3.up, DamageSource.Bullet).WithAttacker(spec.attackerKind, spec.ownerClientId, spec.weaponItem);
            var first = target.GetComponentInParent<IDamageable>();
            if (first != null && first.isAlive) DamageSystem.Apply(first, bite, 0f);
            for (int i = 0; i < jellyStruck.Length; i++) jellyStruck[i] = null;
            jellyStruck[0] = first as Component;
            Vector3 from = point;
            for (int i = 0; i < jellyStops.Length; i++) jellyStops[i] = point;
            int count = 0;
            damage *= jellyShare;
            DamageSystem.SyncPhysics();
            for (int jump = 0; jump < Mathf.Min(jellyJumps, spec.jelly); jump++)
            {
                Collider next = NextJelly(from, spec, shooter, count + 1);
                if (next == null) break;
                var damageable = next.GetComponentInParent<IDamageable>();
                Vector3 middle = next.bounds.center;
                jellyStruck[count + 1] = damageable as Component;
                jellyStops[count++] = middle;
                var info = new DamageInfo(damage, middle, (middle - from).normalized, DamageSource.Bullet).WithAttacker(spec.attackerKind, spec.ownerClientId, spec.weaponItem);
                if (DamageSystem.Apply(damageable, info, 0f)) Shock(jellyStruck[count]);
                damage *= jellyKeep;
                from = middle;
            }
            jellySparks++;
            jellyLeaps += count;
            JellyRpc(point, jellyStops[0], jellyStops[1], jellyStops[2], (byte)count);
        }

        Collider NextJelly(Vector3 from, ProjectileSpec spec, PlayerAgent shooter, int visited)
        {
            Collider nearest = null;
            float best = jellyReach * jellyReach;
            int count = Physics.OverlapSphereNonAlloc(from, jellyReach, nearby, targetMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider candidate = nearby[i];
                if (candidate == null) continue;
                Bounds bounds = candidate.bounds;
                float distance = (bounds.center - from).sqrMagnitude;
                if (distance >= best || !IsTarget(candidate, spec, shooter, null) || DamageSystem.IsImmune(candidate, shooter)) continue;
                var owner = candidate.GetComponentInParent<IDamageable>() as Component;
                if (owner == null || System.Array.IndexOf(jellyStruck, owner, 0, visited) >= 0 || !ArcReaches(from, bounds)) continue;
                best = distance;
                nearest = candidate;
            }
            return nearest;
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void JellyRpc(Vector3 origin, Vector3 first, Vector3 second, Vector3 third, byte count)
        {
            LumeLibrary library = LumeLibrary.instance;
            if (library == null || !CombatLibrary.canRender) return;
            SpawnEffect(library.spark, origin, Vector3.up, 1f);
            Sfx.PlayAt(SfxId.LumeHit, origin, 0.55f, Random.Range(1.15f, 1.35f), 45f);
            if (count > 0) JellyArc(library, origin, first);
            if (count > 1) JellyArc(library, first, second);
            if (count > 2) JellyArc(library, second, third);
        }

        void JellyArc(LumeLibrary library, Vector3 from, Vector3 to)
        {
            if (library.arc == null) return;
            GameObject made = Pools.Spawn(library.arc, from, Quaternion.identity);
            if (made != null && made.TryGetComponent(out LumeArc arc)) arc.Strike(from, to, jellyColor, 0.03f, 0.32f, 0.12f);
            SpawnEffect(library.spark, to, from - to, 0.85f);
        }
    }
}
