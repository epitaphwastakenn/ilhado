using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class MeleeVenom
    {
        struct Dose
        {
            public Component target;
            public int stacks;
            public float until;
        }

        struct Pool
        {
            public Vector3 from;
            public Vector3 to;
            public float until;
            public float next;
            public WeaponController owner;
            public ushort item;
        }

        public const int fullDose = 5;
        const float doseSeconds = 6f;
        const float dosePerStack = 4.5f;
        const float burstDamage = 85f;
        const float burstRadius = 3f;
        const float poolSeconds = 4.5f;
        const float poolWidth = 1.25f;

        static readonly List<Dose> doses = new List<Dose>(24);
        static readonly List<Pool> pools = new List<Pool>(12);
        static readonly Collider[] nearby = new Collider[32];
        static readonly List<Component> seen = new List<Component>(16);
        static int tickedFrame = -1;
        static bool bursting;

        public static int StacksOn(Component target)
        {
            for (int i = 0; i < doses.Count; i++)
            {
                if (doses[i].target == target && doses[i].until > Time.time) return doses[i].stacks;
            }
            return 0;
        }

        public static void Add(Component target, int amount, WeaponController owner, ushort item)
        {
            if (!Game.isServer || target == null || owner == null || amount <= 0 || target is Vehicle) return;
            var damageable = target as IDamageable;
            if (damageable == null || !damageable.isAlive) return;
            int at = -1;
            for (int i = doses.Count - 1; i >= 0; i--)
            {
                if (doses[i].target == null || doses[i].until < Time.time) doses.RemoveAt(i);
            }
            for (int i = 0; i < doses.Count; i++)
            {
                if (doses[i].target == target) at = i;
            }
            int stacks = (at >= 0 ? doses[at].stacks : 0) + amount;
            if (stacks >= fullDose && !bursting)
            {
                if (at >= 0) doses.RemoveAt(at);
                Burst(target, damageable, owner, item);
                return;
            }
            stacks = Mathf.Min(stacks, fullDose - 1);
            var dose = new Dose { target = target, stacks = stacks, until = Time.time + doseSeconds };
            if (at >= 0) doses[at] = dose;
            else doses.Add(dose);
            float dps = stacks * dosePerStack;
            var vitals = target.GetComponentInParent<PlayerVitals>();
            if (vitals != null) vitals.ApplyPoison(dps * 0.3f, doseSeconds);
            else if (Game.projectiles != null) Game.projectiles.ServerPoison(target, dps, doseSeconds, owner.OwnerClientId);
        }

        static void Burst(Component target, IDamageable damageable, WeaponController owner, ushort item)
        {
            Vector3 point = Middle(target);
            bursting = true;
            var info = new DamageInfo(burstDamage, point, Vector3.up, DamageSource.Poison).WithAttacker(AttackerKind.Player, owner.OwnerClientId, item);
            DamageSystem.Apply(damageable, info, 0f);
            Around(point, burstRadius, owner, 2, item, target);
            bursting = false;
            owner.VenomBurstRpc(point);
        }

        static Vector3 Middle(Component target)
        {
            Enemy enemy = target.GetComponentInParent<Enemy>();
            return enemy != null ? enemy.center : target.transform.position + Vector3.up;
        }

        static void Around(Vector3 point, float radius, WeaponController owner, int stacks, ushort item, Component except)
        {
            int count = Physics.OverlapSphereNonAlloc(point, radius, nearby, Layers.enemyMask | Layers.bossMask | Layers.playerMask, QueryTriggerInteraction.Ignore);
            List<Component> found = bursting ? new List<Component>() : seen;
            found.Clear();
            for (int i = 0; i < count; i++)
            {
                Collider collider = nearby[i];
                nearby[i] = null;
                var component = collider != null ? collider.GetComponentInParent<IDamageable>() as Component : null;
                if (component == null || component == except || found.Contains(component) || Enemy.IsBystander(component)) continue;
                PlayerAgent victim = component.GetComponentInParent<PlayerAgent>();
                if (victim != null && !DamageSystem.PlayersHostile(owner.owner, victim)) continue;
                found.Add(component);
            }
            for (int i = 0; i < found.Count; i++) Add(found[i], stacks, owner, item);
        }

        public static void Spill(Vector3 from, Vector3 to, WeaponController owner, ushort item)
        {
            if (pools.Count >= 12) pools.RemoveAt(0);
            pools.Add(new Pool { from = from, to = to, until = Time.time + poolSeconds, next = Time.time + 0.2f, owner = owner, item = item });
        }

        public static void ServerTick()
        {
            if (pools.Count == 0 || tickedFrame == Time.frameCount) return;
            tickedFrame = Time.frameCount;
            for (int i = pools.Count - 1; i >= 0; i--)
            {
                Pool pool = pools[i];
                if (pool.owner == null || Time.time > pool.until)
                {
                    pools.RemoveAt(i);
                    continue;
                }
                if (Time.time < pool.next) continue;
                pool.next = Time.time + 0.9f;
                pools[i] = pool;
                Vector3 along = pool.to - pool.from;
                int steps = Mathf.Max(1, Mathf.CeilToInt(along.magnitude / (poolWidth * 1.6f)));
                for (int k = 0; k <= steps; k++) Around(pool.from + along * (k / (float)steps) + Vector3.up * 0.5f, poolWidth, pool.owner, 1, pool.item, null);
            }
        }

        public static void ShowSpill(Vector3 from, Vector3 to)
        {
            MeleeLibrary library = MeleeLibrary.instance;
            if (library == null || !CombatLibrary.canRender) return;
            Vector3 along = to - from;
            int steps = Mathf.Clamp(Mathf.CeilToInt(along.magnitude / 1.1f), 1, 6);
            for (int i = 0; i <= steps; i++) Vfx.Spawn(library.venomCloud, from + along * (i / (float)steps) + Vector3.up * 0.06f, Quaternion.Euler(0f, i * 73f, 0f));
        }

        public static void ShowBurst(Vector3 point)
        {
            MeleeLibrary library = MeleeLibrary.instance;
            Sfx.PlayAt(SfxId.VenomBurst, point, 0.9f, Random.Range(0.95f, 1.05f));
            if (library != null) ProjectileSystem.SpawnEffect(library.venomBurst, point, Vector3.up, 1f);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            doses.Clear();
            pools.Clear();
            seen.Clear();
            tickedFrame = -1;
            bursting = false;
        }
    }
}
