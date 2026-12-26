using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class ProjectileSystem
    {
        struct Fuse
        {
            public ProjectileSpec spec;
            public Transform host;
            public Vector3 spot;
            public Vector3 point;
            public float time;
        }

        struct Pit
        {
            public ProjectileSpec spec;
            public Vector3 center;
            public float until;
            public float nextPull;
            public float nextBite;
            public float nextYank;
        }

        struct Fall
        {
            public ProjectileSpec spec;
            public Vector3 point;
            public float time;
        }

        const byte lumeShot = (byte)MagicKind.Lume;
        const byte voidShot = (byte)MagicKind.Void;
        const byte quarrelShot = (byte)MagicKind.Quarrel;
        const byte shardShot = (byte)MagicKind.Shard;
        const float pullInterval = 0.05f;
        const float yankInterval = 0.25f;

        public const float heldGirth = 0.2f;
        public const float tapGirth = 0.11f;

        readonly List<Fuse> fuses = new List<Fuse>(8);
        readonly List<Pit> pits = new List<Pit>(4);
        readonly List<Fall> falls = new List<Fall>(4);
        readonly Collider[] conjured = new Collider[96];
        readonly HashSet<Component> touched = new HashSet<Component>();
        float nextShardSound;

        public int activePits => pits.Count;

        void ReleaseMagic()
        {
            fuses.Clear();
            pits.Clear();
            falls.Clear();
        }

        void Enchant(ref Projectile projectile)
        {
            if (projectile.spec.magic != lumeShot) return;
            projectile.curved = true;
            projectile.prey = FindPrey(projectile.spec, projectile.ignoreRoot);
        }

        bool Conjure(ref Projectile projectile, bool flare)
        {
            MagicLibrary fx = MagicLibrary.instance;
            ProjectileSpec spec = projectile.spec;
            PlasmaBolt model = fx != null ? fx.BoltOf((MagicKind)spec.magic, spec.girth >= heldGirth) : null;
            if (model == null) return false;
            Vector3 start = spec.origin + projectile.renderOffset;
            PlasmaBolt bolt = Pools.Spawn(model, start, Quaternion.LookRotation(spec.velocity));
            if (bolt == null) return false;
            bolt.Launch(start, spec.velocity);
            if (bolt.glow != null) bolt.glow.enabled = flare || spec.magic != shardShot;
            projectile.bolt = bolt;
            return true;
        }

        Collider FindPrey(in ProjectileSpec spec, Transform ignoreRoot)
        {
            Vector3 way = spec.guide - spec.origin;
            float reach = Mathf.Min(way.magnitude + 5f, spec.range);
            if (spec.attackerKind != AttackerKind.Player || reach < 1f) return null;
            way.Normalize();
            float slope = Mathf.Tan(MagicRules.preyCone * Mathf.Deg2Rad);
            float girth = Mathf.Clamp(0.8f + reach * slope, 1.2f, 6f);
            PlayerAgent shooter = Game.FindPlayer(spec.ownerClientId);
            int count = Physics.OverlapCapsuleNonAlloc(spec.origin + way * 1.5f, spec.origin + way * reach, girth, conjured, targetMask, QueryTriggerInteraction.Ignore);
            Collider best = null;
            float bestScore = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                Collider candidate = conjured[i];
                if (candidate == null || ignoreRoot != null && candidate.transform.IsChildOf(ignoreRoot)) continue;
                Vector3 center = candidate.bounds.center;
                Vector3 to = center - spec.origin;
                float along = Vector3.Dot(to, way);
                if (along < 0.8f || along > reach) continue;
                float allowed = 0.8f + along * slope;
                float aside = (to - way * along).magnitude;
                if (aside > allowed) continue;
                float score = aside / allowed + along * 0.006f;
                if (score >= bestScore || !IsTarget(candidate, spec, shooter, null)) continue;
                if (Physics.Linecast(spec.origin, center, DamageSystem.coverMask, QueryTriggerInteraction.Ignore)) continue;
                bestScore = score;
                best = candidate;
            }
            return best;
        }

        static void Bend(ref Projectile projectile, float dt)
        {
            float since = projectile.age - MagicRules.bendDelay;
            if (since <= 0f) return;
            Collider prey = projectile.prey;
            bool hunting = prey != null && prey.enabled && prey.gameObject.activeInHierarchy;
            Vector3 to = (hunting ? prey.bounds.center : projectile.spec.guide) - projectile.position;
            float gap = to.magnitude;
            float speed = projectile.velocity.magnitude;
            if (gap < 0.35f || speed < 0.1f) return;
            float ahead = Vector3.Dot(to, projectile.velocity) / (gap * speed);
            if (ahead < (hunting ? -0.1f : 0.35f)) return;
            float rate = (projectile.spec.girth >= heldGirth ? MagicRules.bendHeld : MagicRules.bendTap) * Mathf.Clamp01(since / 0.16f);
            projectile.velocity = Vector3.RotateTowards(projectile.velocity, to * (speed / gap), rate * Mathf.Deg2Rad * dt, 0f);
        }

        void Swallow(ref Projectile projectile, Vector3 point, bool server)
        {
            bool waits = !server && projectile.velocity != Vector3.zero;
            projectile.position = point;
            projectile.alive = waits;
            if (server) OpenPit(projectile.spec, point);
            if (!waits) return;
            projectile.velocity = Vector3.zero;
            projectile.renderOffset = Vector3.zero;
            projectile.age = Mathf.Max(projectile.age, maxLifetime - 0.8f);
        }

        void OpenPit(ProjectileSpec spec, Vector3 point)
        {
            if (Physics.Raycast(point + Vector3.up * 0.2f, Vector3.down, out RaycastHit floor, 1.5f, Layers.groundMask, QueryTriggerInteraction.Ignore)) point.y = Mathf.Max(point.y, floor.point.y + 1.3f);
            float now = Time.time;
            pits.Add(new Pit { spec = spec, center = point, until = now + MagicRules.voidSeconds, nextPull = now + 0.1f, nextBite = now + MagicRules.voidTick, nextYank = now + 0.12f });
            PitRpc(point, NetworkManager.ServerTime.Time + MagicRules.voidSeconds, spec.ownerClientId);
        }

        public bool ServerCollapse(ulong owner)
        {
            if (!IsServer) return false;
            for (int i = 0; i < serverProjectiles.Count; i++)
            {
                Projectile projectile = serverProjectiles[i];
                if (projectile.spec.magic != voidShot || projectile.spec.ownerClientId != owner || !projectile.alive) continue;
                OpenPit(projectile.spec, projectile.position);
                int last = serverProjectiles.Count - 1;
                serverProjectiles[i] = serverProjectiles[last];
                serverProjectiles.RemoveAt(last);
                return true;
            }
            return false;
        }

        void LightFuse(ProjectileSpec spec, Collider host, Vector3 point)
        {
            Transform holder = host != null ? host.transform : null;
            fuses.Add(new Fuse { spec = spec, host = holder, spot = holder != null ? holder.InverseTransformPoint(point) : point, point = point, time = Time.time + MagicRules.quarrelFuse });
        }

        public void ServerFall(ProjectileSpec spec, Vector3 point, Vector3 normal)
        {
            if (!IsServer) return;
            TerrainGenerator terrain = Game.terrain;
            float height = terrain != null && terrain.hasCeiling ? Mathf.Clamp(terrain.CeilingAt(point.x, point.z) - point.y, 2.2f, MagicRules.fallCeiling) : MagicRules.fallHeight;
            if (Physics.Raycast(point + Vector3.up * 0.4f, Vector3.up, out RaycastHit roof, height, Layers.groundMask, QueryTriggerInteraction.Ignore)) height = Mathf.Max(2.2f, roof.distance + 0.1f);
            falls.Add(new Fall { spec = spec, point = point, time = Time.time + MagicRules.fallSeconds });
            FallRpc(point, normal, height, NetworkManager.ServerTime.Time + MagicRules.fallSeconds, spec.ownerClientId);
        }

        void TickMagic()
        {
            if (fuses.Count == 0 && pits.Count == 0 && falls.Count == 0) return;
            if (!IsServer)
            {
                ReleaseMagic();
                return;
            }
            float now = Time.time;
            DamageSystem.SyncPhysics();
            for (int i = fuses.Count - 1; i >= 0; i--)
            {
                Fuse fuse = fuses[i];
                if (fuse.host != null) fuse.point = fuse.host.TransformPoint(fuse.spot);
                fuses[i] = fuse;
                if (now < fuse.time) continue;
                fuses.RemoveAt(i);
                WeaponDefinition weapon = WeaponOf(fuse.spec);
                if (weapon == null) continue;
                BurstRpc(fuse.point);
                MagicBlast(fuse.spec, fuse.point, weapon.explosionRadius, weapon.explosionDamage * fuse.spec.damage / Mathf.Max(1f, weapon.damage), 0.45f, 0f);
            }
            for (int i = pits.Count - 1; i >= 0; i--)
            {
                Pit pit = pits[i];
                if (now >= pit.until)
                {
                    pits.RemoveAt(i);
                    WeaponDefinition weapon = WeaponOf(pit.spec);
                    MagicBlast(pit.spec, pit.center, weapon != null ? weapon.explosionRadius : 3.5f, pit.spec.damage, 0.5f, 5f);
                    continue;
                }
                if (now >= pit.nextPull)
                {
                    bool yanks = now >= pit.nextYank;
                    pit.nextPull = now + pullInterval;
                    if (yanks) pit.nextYank = now + yankInterval;
                    Drag(pit, yanks);
                }
                if (now >= pit.nextBite)
                {
                    pit.nextBite = now + MagicRules.voidTick;
                    WeaponDefinition weapon = WeaponOf(pit.spec);
                    float share = weapon != null ? pit.spec.damage / Mathf.Max(1f, weapon.damage) : 1f;
                    MagicBlast(pit.spec, pit.center, MagicRules.voidReach * 0.7f, MagicRules.voidBite * share, 0.6f, 0f);
                }
                if (i < pits.Count) pits[i] = pit;
            }
            for (int i = falls.Count - 1; i >= 0; i--)
            {
                Fall fall = falls[i];
                if (now < fall.time) continue;
                falls.RemoveAt(i);
                WeaponDefinition weapon = WeaponOf(fall.spec);
                MagicBlast(fall.spec, fall.point + Vector3.up * 0.5f, weapon != null ? weapon.explosionRadius : 4f, fall.spec.damage, 0.4f, 6f);
                if (Game.enemies != null) Game.enemies.ReportShot(fall.point + Vector3.up, AttackerKind.World, DamageInfo.noClient, 0.7f, false);
            }
        }

        void Drag(in Pit pit, bool yanks)
        {
            PlayerAgent shooter = Game.FindPlayer(pit.spec.ownerClientId);
            int count = Physics.OverlapSphereNonAlloc(pit.center, MagicRules.voidReach, conjured, Layers.enemyMask | Layers.playerMask, QueryTriggerInteraction.Ignore);
            touched.Clear();
            for (int i = 0; i < count; i++)
            {
                Collider collider = conjured[i];
                conjured[i] = null;
                if (collider == null) continue;
                Enemy enemy = collider.GetComponentInParent<Enemy>();
                if (enemy != null)
                {
                    if (!touched.Add(enemy) || !enemy.isAlive || enemy.knockbackScale <= 0f || Enemy.IsBystander(enemy)) continue;
                    if (!Draw(pit.center, enemy.center, out Vector3 heading, out float gap)) continue;
                    enemy.Shove(heading * (Mathf.Min(MagicRules.voidPull, gap * 3.4f) * 0.38f * Mathf.Clamp(enemy.knockbackScale, 0.25f, 1f)));
                    enemy.ApplySlow(55f, 0.35f);
                    enemy.HoldAttack(0.2f);
                    continue;
                }
                if (!yanks) continue;
                PlayerAgent victim = collider.GetComponentInParent<PlayerAgent>();
                if (victim == null || !touched.Add(victim) || !victim.isAlive || victim.motor == null || !DamageSystem.PlayersHostile(shooter, victim)) continue;
                if (Draw(pit.center, victim.transform.position + Vector3.up, out Vector3 toward, out float far)) victim.motor.ServerKnock(toward * Mathf.Min(4.2f, far * 1.6f));
            }
        }

        static bool Draw(Vector3 center, Vector3 body, out Vector3 heading, out float gap)
        {
            heading = center - body;
            heading.y = 0f;
            gap = heading.magnitude;
            if (gap < 0.35f) return false;
            heading /= gap;
            return !Physics.Linecast(center, body, DamageSystem.coverMask, QueryTriggerInteraction.Ignore);
        }

        void MagicBlast(ProjectileSpec spec, Vector3 point, float radius, float amount, float edge, float push)
        {
            if (radius <= 0f || amount <= 0f) return;
            PlayerAgent shooter = spec.attackerKind == AttackerKind.Player ? Game.FindPlayer(spec.ownerClientId) : null;
            int count = Physics.OverlapSphereNonAlloc(point, radius, conjured, targetMask, QueryTriggerInteraction.Ignore);
            touched.Clear();
            for (int i = 0; i < count; i++)
            {
                Collider collider = conjured[i];
                if (collider == null) continue;
                IDamageable target = collider.GetComponentInParent<IDamageable>();
                var component = target as Component;
                if (component == null || !target.isAlive || touched.Contains(component)) continue;
                if (!IsTarget(collider, spec, shooter, null) || shooter == null && component is PlayerAgent) continue;
                Bounds bounds = collider.bounds;
                if (Screened(point, bounds)) continue;
                touched.Add(component);
                Vector3 near = bounds.ClosestPoint(point);
                Vector3 away = bounds.center - point;
                Vector3 direction = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.up;
                float share = Mathf.Lerp(1f, edge, Mathf.Clamp01((near - point).magnitude / radius));
                var info = new DamageInfo(amount * share, near, direction, DamageSource.Explosion).WithAttacker(spec.attackerKind, spec.ownerClientId, spec.weaponItem);
                if (!DamageSystem.Apply(target, info, 0f) || push <= 0f || !target.isAlive) continue;
                Enemy enemy = component as Enemy;
                if (enemy != null) enemy.Shove(new Vector3(direction.x, 0f, direction.z) * (push * enemy.knockbackScale));
                else if (component.TryGetComponent(out PlayerMotor motor)) motor.ServerKnock((direction + Vector3.up * 0.5f) * push);
            }
            for (int i = 0; i < count; i++) conjured[i] = null;
        }

        static bool Screened(Vector3 point, Bounds bounds)
        {
            if (!Physics.Linecast(point, bounds.center, DamageSystem.coverMask, QueryTriggerInteraction.Ignore)) return false;
            var top = new Vector3(bounds.center.x, bounds.max.y - 0.1f, bounds.center.z);
            return Physics.Linecast(point + Vector3.up * 0.4f, top, DamageSystem.coverMask, QueryTriggerInteraction.Ignore);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void PitRpc(Vector3 center, double closesAt, ulong owner)
        {
            for (int i = visualProjectiles.Count - 1; i >= 0; i--)
            {
                Projectile flying = visualProjectiles[i];
                if (flying.spec.magic != voidShot || flying.spec.ownerClientId != owner) continue;
                if (flying.bolt != null) flying.bolt.End();
                visualProjectiles.RemoveAt(i);
            }
            PlayerAgent caster = Game.FindPlayer(owner);
            if (caster != null && caster.weapon != null) caster.weapon.VoidOpened();
            MagicLibrary fx = MagicLibrary.instance;
            if (fx == null || fx.pit == null || !CombatLibrary.canRender) return;
            MagicPit pit = Pools.Spawn(fx.pit, center, Quaternion.identity);
            if (pit != null) pit.Open(Remaining(closesAt, MagicRules.voidSeconds));
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void FallRpc(Vector3 point, Vector3 normal, float height, double landsAt, ulong owner)
        {
            MagicLibrary fx = MagicLibrary.instance;
            if (fx == null || fx.meteor == null || !CombatLibrary.canRender) return;
            MagicMeteor meteor = Pools.Spawn(fx.meteor, point, Quaternion.identity);
            if (meteor != null) meteor.Begin(point, normal, height, Remaining(landsAt, MagicRules.fallSeconds), owner == Game.localClientId);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void BurstRpc(Vector3 point)
        {
            MagicLibrary fx = MagicLibrary.instance;
            if (fx == null || !CombatLibrary.canRender) return;
            Vfx.Spawn(fx.quarrelBurst, point, Quaternion.identity);
            Sfx.PlayAt(SfxId.LumeHit, point, 1f, Random.Range(0.58f, 0.66f));
            Rumble(point, 3f, 0.3f);
        }

        float Remaining(double at, float whole) => NetworkManager == null ? whole : Mathf.Clamp((float)(at - NetworkManager.ServerTime.Time), whole * 0.4f, whole);

        public static void Rumble(Vector3 point, float reach, float strength)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || !local.isAlive || local.cameraRig == null) return;
            float distance = Vector3.Distance(local.transform.position + Vector3.up, point);
            float near = 1f - distance / (reach * 4f + 4f);
            if (near > 0f) local.cameraRig.AddShake(strength * near * near);
        }

        void MagicImpact(ProjectileSpec spec, Vector3 point, Vector3 normal)
        {
            MagicLibrary fx = MagicLibrary.instance;
            if (fx == null) return;
            switch (spec.magic)
            {
                case lumeShot:
                    bool held = spec.girth >= heldGirth;
                    SpawnEffect(held ? fx.lumeBurst : fx.lumeHit, point, normal, 1f);
                    Sfx.PlayAt(SfxId.LumeHit, point, held ? 0.95f : 0.7f, (held ? 0.88f : 1.12f) * Random.Range(0.96f, 1.04f));
                    Rumble(point, 1.2f, 0.12f);
                    break;
                case quarrelShot:
                    SpawnEffect(fx.quarrelHit, point, normal, 1f);
                    break;
                case shardShot:
                    SpawnEffect(fx.shardHit, point, normal, 1f);
                    ShardSound(point, 0.5f, 1.25f);
                    break;
            }
        }

        void ShardSound(Vector3 point, float volume, float pitch)
        {
            if (Time.time < nextShardSound) return;
            nextShardSound = Time.time + 0.035f;
            Sfx.PlayAt(SfxId.GeodeHit, point, volume, pitch * Random.Range(0.9f, 1.15f));
        }

        void Rebound(in Projectile projectile, Vector3 point, Vector3 normal)
        {
            MagicLibrary fx = MagicLibrary.instance;
            if (projectile.spec.magic != shardShot || fx == null)
            {
                PlayRicochet(point);
                return;
            }
            SpawnEffect(fx.shardBounce, point, normal, 1f);
            ShardSound(point, 0.4f, 1.7f);
        }

        static StuckBolt StuckModel(ProjectileSpec spec, ShotFxLibrary fx)
        {
            MagicLibrary magic = spec.magic == quarrelShot ? MagicLibrary.instance : null;
            if (magic != null && magic.stuckQuarrel != null) return magic.stuckQuarrel;
            return fx != null ? fx.stuckBolt : null;
        }

        public void ConjureVisual(ProjectileSpec spec, Vector3 renderOrigin) => SpawnVisual(spec, renderOrigin, 1f, true);

        public void BroadcastLume(ProjectileSpec spec, byte count, int seed, ulong excludeClientId)
        {
            if (!IsServer || !IsSpawned) return;
            LumeRpc(spec, count, seed, RpcTarget.Not(excludeClientId, RpcTargetUse.Temp));
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void LumeRpc(ProjectileSpec spec, byte count, int seed, RpcParams rpcParams)
        {
            if (!CombatLibrary.canRender) return;
            PlayerAgent shooter = Game.FindPlayer(spec.ownerClientId);
            Vector3 from = spec.origin;
            if (shooter != null && shooter.weapon != null && shooter.weapon.TryGetWorldMuzzle(out Vector3 muzzle) && (muzzle - spec.origin).sqrMagnitude < 9f) from = muzzle;
            Vector3 forward = spec.velocity.normalized;
            float speed = spec.velocity.magnitude;
            for (int i = 0; i < Mathf.Min((int)count, 12); i++)
            {
                ProjectileSpec bolt = spec;
                bolt.velocity = MagicRules.Fan(forward, i, count, seed, Vector3.Distance(spec.origin, spec.guide)) * speed;
                ConjureVisual(bolt, from);
            }
        }
    }
}
