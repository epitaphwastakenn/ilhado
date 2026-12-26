using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        struct Touch
        {
            public Component target;
            public IDamageable damageable;
            public Vector3 point;
            public float distance;
        }

        struct Crescent
        {
            public Vector3 position;
            public Vector3 direction;
            public float traveled;
            public float limit;
            public float damage;
            public ushort item;
            public int id;
        }

        const int touchCapacity = 14;
        const int fleshMask = Layers.playerMask | Layers.enemyMask | Layers.bossMask | Layers.vehicleHullMask;
        const float riposteSeconds = 2.2f;
        const float waveHealth = 0.95f;

        readonly Collider[] fleshBuffer = new Collider[64];

        readonly NetworkVariable<bool> guardUp = new NetworkVariable<bool>(false);
        readonly Touch[] touches = new Touch[touchCapacity];
        readonly List<Crescent> crescents = new List<Crescent>(6);
        readonly List<Component> waveHits = new List<Component>(24);
        readonly List<int> waveOwners = new List<int>(24);
        double serverStrikeAt = -10.0;
        MeleeMove serverMove;
        int serverMoveIndex = -1;
        int serverHit;
        int serverEcho;
        int waveCounter;
        float guardRaisedAt = -10f;
        float guardLoweredAt = -10f;
        bool guardFresh;
        float riposteUntil;

        int Sweep(MeleeMove move, Vector3 eye, Vector3 direction, float slack)
        {
            int found = 0;
            float range = move.range + slack;
            bool slam = move.radius > 0f;
            Vector3 center = eye;
            Vector3 flat = Vector3.ProjectOnPlane(direction, Vector3.up).normalized;
            if (slam) center = transform.position + Vector3.up * 0.6f + flat * (move.arc >= 300f || move.shape == MeleeShape.Plunge ? 0.4f : Mathf.Min(1.5f, range * 0.5f));
            float reach = slam ? move.radius + slack : range;
            int count = Physics.OverlapSphereNonAlloc(center, reach, fleshBuffer, fleshMask, QueryTriggerInteraction.Ignore);
            Component direct = null;
            if (Physics.SphereCast(eye - direction * 0.2f, 0.12f, direction, out RaycastHit aimed, range + 0.2f, Layers.shootMask & ~Layers.playerMask, QueryTriggerInteraction.Ignore)) direct = aimed.collider.GetComponentInParent<IDamageable>() as Component;
            for (int i = 0; i < count; i++)
            {
                Collider collider = fleshBuffer[i];
                fleshBuffer[i] = null;
                if (collider == null || collider.transform.IsChildOf(transform)) continue;
                IDamageable damageable = collider.GetComponentInParent<IDamageable>();
                var component = damageable as Component;
                if (component == null || !damageable.isAlive || component is WorldDoor || component is StructurePiece) continue;
                PlayerAgent victim = component.GetComponentInParent<PlayerAgent>();
                if (victim != null && !DamageSystem.PlayersHostile(player, victim)) continue;
                if (component != direct && (component is Vehicle || Enemy.IsBystander(component))) continue;
                Vector3 probe = slam ? center : eye + direction * Mathf.Min(range, Vector3.Distance(eye, collider.bounds.center)) - Vector3.up * (move.shape == MeleeShape.Thrust ? 0f : 0.34f);
                var hull = collider as MeshCollider;
                Vector3 point = hull != null && !hull.convex ? collider.bounds.ClosestPoint(probe) : collider.ClosestPoint(probe);
                Vector3 to = point - center;
                float distance = to.magnitude;
                if (distance > reach + 0.05f || component != direct && !InArc(move, eye, direction, flat, point, collider.bounds, slam)) continue;
                if (Hidden(slam ? center : eye, point, collider)) continue;
                found = Keep(found, new Touch { target = component, damageable = damageable, point = point, distance = component == direct ? distance * 0.5f : distance }, Mathf.Min(move.targets + (move.shape == MeleeShape.Thrust ? StatInt(StatsFor(heldWeapon), StatId.Pierce) : 0), touchCapacity));
            }
            return found;
        }

        static bool InArc(MeleeMove move, Vector3 eye, Vector3 direction, Vector3 flat, Vector3 point, Bounds bounds, bool slam)
        {
            Vector3 to = point - eye;
            Vector3 level = Vector3.ProjectOnPlane(to, Vector3.up);
            if (slam) return move.arc >= 300f || move.shape == MeleeShape.Plunge || level.sqrMagnitude < 1.2f || Vector3.Dot(level.normalized, flat) > 0.1f;
            if (move.shape == MeleeShape.Thrust && !move.bash)
            {
                float along = Mathf.Clamp(Vector3.Dot(to, direction), 0f, move.range + 0.5f);
                Vector3 line = eye + direction * along;
                return along > 0f && (bounds.ClosestPoint(line) - line).sqrMagnitude < 0.3f;
            }
            float pitch = Mathf.Asin(Mathf.Clamp(direction.y, -1f, 1f)) * Mathf.Rad2Deg;
            float height = Mathf.Atan2(to.y, Mathf.Max(0.3f, level.magnitude)) * Mathf.Rad2Deg;
            if (level.sqrMagnitude < 0.5f) return move.arc >= 300f || Vector3.Dot(level, flat) > -0.2f;
            if (Mathf.Abs(height - pitch) > 52f) return false;
            return Vector3.Angle(level, flat) <= move.arc * 0.5f;
        }

        static bool Hidden(Vector3 from, Vector3 point, Collider target)
        {
            Vector3 to = point - from;
            if (to.sqrMagnitude < 0.04f) return false;
            return Physics.Linecast(from, point - to.normalized * 0.06f, out RaycastHit block, DamageSystem.coverMask, QueryTriggerInteraction.Ignore) && block.collider != target;
        }

        int Keep(int found, Touch touch, int limit)
        {
            for (int i = 0; i < found; i++)
            {
                if (touches[i].target != touch.target) continue;
                if (touches[i].distance <= touch.distance) return found;
                for (int k = i; k < found - 1; k++) touches[k] = touches[k + 1];
                found--;
                break;
            }
            int at = found;
            while (at > 0 && touches[at - 1].distance > touch.distance) at--;
            if (at >= limit) return found;
            for (int k = Mathf.Min(found, limit - 1); k > at; k--) touches[k] = touches[k - 1];
            touches[at] = touch;
            return Mathf.Min(found + 1, limit);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void StrikeRpc(byte index, byte hit, Vector3 direction, byte charge, double time, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || player == null || !player.isAlive || act.art == null || heldWeapon == null) return;
            if (!IsFinite(direction) || direction.sqrMagnitude < 0.0001f || player.seat != null && player.seat.isPosed) return;
            MeleeMove move = act.art.Move(index);
            if (move == null || hit >= move.hits) return;
            double now = NetworkManager.ServerTime.Time;
            double at = double.IsNaN(time) || time < now - 1.0 ? now - 1.0 : System.Math.Min(time, now + 0.5);
            float speed = MeleeArts.Speed(stats);
            float charge01 = charge / 255f;
            if (at - serverStrikeAt < Pause(move, index, hit, charge01, speed) * 0.78f) return;
            serverStrikeAt = at;
            ServerDropGuard();
            serverMove = move;
            serverMoveIndex = index;
            serverHit = hit;
            if (EnemyBehaviourParasite.ServerSwing(player)) return;
            direction.Normalize();
            DamageSystem.SyncPhysics();
            bool remote = OwnerClientId != NetworkManager.ServerClientId;
            ProjectileSystem projectiles = Game.projectiles;
            if (remote && projectiles != null) projectiles.BeginRewind(at, transform);
            int count = Sweep(move, player.eyePosition, direction, remote ? 0.45f : 0.12f);
            if (remote && projectiles != null) projectiles.EndRewind();
            float power = move.damage * (index == MeleeArt.heavyIndex ? Mathf.Lerp(0.5f, 1f, charge01) : 1f);
            bool riposte = Time.time < riposteUntil;
            if (riposte && count > 0)
            {
                power *= act.art.riposte;
                riposteUntil = 0f;
            }
            if (count > 0) ServerCut(move, count, power, direction, riposte);
            else ServerScrape(move, direction);
            if (act.art.wave && player.vitals != null && player.vitals.health01 >= waveHealth) ServerWave(move, direction, power, count);
            if (move.trail && hit == 0) ServerVenomTrail(direction);
            ServerArtExtras(move, index, hit, count, direction, charge01);
        }

        double Pause(MeleeMove move, int index, int hit, float charge01, float speed)
        {
            if (serverMove == null) return 0.0;
            if (hit > 0 && serverMoveIndex == index && hit == serverHit + 1) return move.gap * move.length / speed;
            float tail = Mathf.Max(0f, serverMove.next - serverMove.ContactAt(serverHit)) * serverMove.length;
            float lead = move.ContactAt(hit) * move.length;
            if (index == MeleeArt.heavyIndex) lead += charge01 * act.art.chargeTime;
            return (tail + lead) / speed;
        }

        void ServerCut(MeleeMove move, int count, float power, Vector3 direction, bool riposte)
        {
            float scale = stats != null ? stats.Multiplier(StatId.DamagePercent) : 1f;
            float headBonus = 1.5f + StatValue(stats, StatId.HeadshotDamagePercent) / 100f;
            int echoEvery = StatInt(stats, StatId.DoubleShotEvery);
            bool echo = echoEvery > 0 && ++serverEcho % echoEvery == 0;
            int shot = Game.projectiles != null ? Game.projectiles.NextShot() : 0;
            float share = 1f;
            var struck = System.Buffers.ArrayPool<Touch>.Shared.Rent(touchCapacity);
            System.Array.Copy(touches, struck, count);
            for (int i = 0; i < count; i++)
            {
                Touch touch = struck[i];
                if (touch.target == null || !touch.damageable.isAlive) continue;
                bool head = move.shape == MeleeShape.Thrust && i == 0 && DamageSystem.IsHeadshot(touch.target, touch.point);
                float amount = heldWeapon.meleeDamage * power * scale * share * (head ? headBonus : 1f) * (echo ? 1.6f : 1f) * (serverHit > 0 && touch.target is PlayerVitals ? 0.5f : 1f);
                Vector3 away = Vector3.ProjectOnPlane(touch.target.transform.position - transform.position, Vector3.up);
                away = away.sqrMagnitude > 0.01f ? away.normalized : direction;
                var info = new DamageInfo(amount, touch.point, move.pull > 0f ? -away : away, DamageSource.Melee, head || riposte).WithAttacker(AttackerKind.Player, OwnerClientId, heldIndex);
                bool landed = DamageSystem.Apply(touch.damageable, info);
                StrikeFxRpc(touch.point, -direction, landed, move.heavy || riposte);
                if (!landed) continue;
                share = Mathf.Max(0.55f, share * 0.9f);
                if (act.art.harvest > 0f && !touch.damageable.isAlive) ServerHarvest(touch.target, touch.point);
                if (move.pull > 0f) ServerPull(touch.target, move, riposte);
                else Stagger(touch.target, move, away, riposte);
                ServerOnHit(touch.target, touch.point, amount, shot, i == 0 && move.heavy);
                if (act.art.venom) MeleeVenom.Add(touch.target, move.stacks, this, heldIndex);
            }
            System.Array.Clear(struck, 0, count);
            System.Buffers.ArrayPool<Touch>.Shared.Return(struck);
        }

        static void Stagger(Component target, MeleeMove move, Vector3 away, bool riposte)
        {
            Enemy enemy = target.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                if (!enemy.isAlive) return;
                float weight = Mathf.Clamp01(enemy.knockbackScale);
                enemy.Shove(away * (move.push * Mathf.Lerp(0.25f, 1f, weight)));
                if (enemy.maxHealth > 200f && !move.heavy && move.daze < 0.6f && !riposte) return;
                enemy.Daze(move.daze * (enemy.maxHealth > 600f ? 0.35f : 1f) + (riposte ? 0.4f : 0f));
                return;
            }
            PlayerAgent victim = target.GetComponentInParent<PlayerAgent>();
            if (victim == null || victim.motor == null) return;
            victim.motor.AddImpulse(away * (move.push * 0.8f) + Vector3.up * (move.push * 0.16f));
            if (move.heavy) victim.motor.ApplySlow(35f, 0.6f);
        }

        void ServerOnHit(Component target, Vector3 point, float amount, int shot, bool bursts)
        {
            if (Game.projectiles == null || stats == null || heldWeapon != null && heldWeapon.ignoresMods) return;
            WeaponDefinition weapon = activeMelee;
            if (weapon == null) return;
            ProjectileSpec spec = BuildSpec(weapon, heldIndex, stats, point, transform.forward, OwnerClientId);
            spec.shot = shot;
            spec.jelly = ProjectileSystem.JellySpark(player, stats);
            Game.projectiles.ServerMeleeHit(target, point, amount, spec, bursts);
            ServerEchoBlow(target, point, amount);
        }

        void ServerScrape(MeleeMove move, Vector3 direction)
        {
            if (!TraceMelee(player.eyePosition, direction, Mathf.Min(move.range, heldWeapon.meleeRange), out RaycastHit hit, out MeleeSurface surface, out Component target)) return;
            if (surface == MeleeSurface.Flesh) return;
            if (target is StructurePiece piece && piece.device == null)
            {
                ScrapeFxRpc(hit.point, hit.normal, surface);
                return;
            }
            bool own = target is ResourceNode;
            surface = ServerMeleeHit(heldWeapon, hit, surface, target, direction);
            if (surface != MeleeSurface.None && (!own || surface == MeleeSurface.Blocked)) ScrapeFxRpc(hit.point, hit.normal, surface);
        }

        void ServerWave(MeleeMove move, Vector3 direction, float power, int cut)
        {
            if (crescents.Count >= 8 || move.shape == MeleeShape.Plunge) return;
            Vector3 origin = SafeOrigin(player.eyePosition, player.eyePosition + direction * 0.7f - Vector3.up * 0.25f);
            float limit = Physics.Raycast(origin, direction, out RaycastHit wall, BladeWave.reach, DamageSystem.coverMask, QueryTriggerInteraction.Ignore) ? wall.distance : BladeWave.reach;
            float scale = stats != null ? stats.Multiplier(StatId.DamagePercent) : 1f;
            bool big = move.shape == MeleeShape.Spin || power > 1.7f;
            crescents.Add(new Crescent { position = origin, direction = direction, limit = limit, damage = heldWeapon.meleeDamage * scale * (big ? 0.95f : 0.6f), item = heldIndex, id = ++waveCounter });
            for (int i = 0; i < cut; i++)
            {
                if (!(touches[i].target is PlayerVitals)) continue;
                waveHits.Add(touches[i].target);
                waveOwners.Add(waveCounter);
            }
            WaveFxRpc(origin, direction, move.shape == MeleeShape.Thrust ? 90f : move.travel, big ? 1.5f : 1f);
        }

        void ServerWaves(float dt)
        {
            for (int i = crescents.Count - 1; i >= 0; i--)
            {
                Crescent wave = crescents[i];
                float step = Mathf.Min(BladeWave.speed * dt, wave.limit - wave.traveled);
                Vector3 middle = wave.position + wave.direction * (step * 0.5f);
                int count = Physics.OverlapSphereNonAlloc(middle, 0.95f + step * 0.5f, fleshBuffer, fleshMask, QueryTriggerInteraction.Ignore);
                for (int k = 0; k < count; k++)
                {
                    Collider collider = fleshBuffer[k];
                    fleshBuffer[k] = null;
                    if (collider == null || collider.transform.IsChildOf(transform)) continue;
                    IDamageable damageable = collider.GetComponentInParent<IDamageable>();
                    var component = damageable as Component;
                    if (component == null || !damageable.isAlive || component is Vehicle || Enemy.IsBystander(component) || WaveKnows(wave.id, component) || Hidden(wave.position, collider.bounds.center, collider)) continue;
                    PlayerAgent victim = component.GetComponentInParent<PlayerAgent>();
                    if (victim != null && !DamageSystem.PlayersHostile(player, victim)) continue;
                    waveHits.Add(component);
                    waveOwners.Add(wave.id);
                    var info = new DamageInfo(wave.damage, collider.bounds.center, wave.direction, DamageSource.Melee).WithAttacker(AttackerKind.Player, OwnerClientId, wave.item);
                    if (DamageSystem.Apply(damageable, info, 0f)) StrikeFxRpc(collider.bounds.center, -wave.direction, true, false);
                }
                wave.position += wave.direction * step;
                wave.traveled += step;
                crescents[i] = wave;
                if (wave.traveled < wave.limit - 0.01f) continue;
                for (int k = waveOwners.Count - 1; k >= 0; k--)
                {
                    if (waveOwners[k] != wave.id) continue;
                    waveOwners.RemoveAt(k);
                    waveHits.RemoveAt(k);
                }
                crescents.RemoveAt(i);
            }
        }

        bool WaveKnows(int id, Component target)
        {
            for (int i = 0; i < waveHits.Count; i++)
            {
                if (waveOwners[i] == id && waveHits[i] == target) return true;
            }
            return false;
        }

        void ServerVenomTrail(Vector3 direction)
        {
            Vector3 flat = Vector3.ProjectOnPlane(direction, Vector3.up).normalized;
            Vector3 from = Floor(transform.position - flat * 2.4f);
            Vector3 to = Floor(transform.position + flat * 1.6f);
            MeleeVenom.Spill(from, to, this, heldIndex);
            VenomTrailRpc(from, to);
        }

        static Vector3 Floor(Vector3 point) => Physics.Raycast(point + Vector3.up * 1.2f, Vector3.down, out RaycastHit hit, 4f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.point : point;

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void GuardRpc(bool up, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || act.art == null) return;
            if (!up)
            {
                ServerDropGuard();
                return;
            }
            if (guardUp.Value) return;
            guardRaisedAt = Time.time;
            guardFresh = Time.time - guardLoweredAt >= parryRest;
            guardUp.Value = true;
        }

        void ServerDropGuard()
        {
            if (!IsServer || !IsSpawned || !guardUp.Value) return;
            guardLoweredAt = Time.time;
            guardUp.Value = false;
        }

        public float ServerGuard(DamageInfo info, float amount)
        {
            MeleeArt art = act.art;
            if (!IsServer || art == null || !guardUp.Value || amount <= 0f || player == null) return amount;
            bool shot = info.source == DamageSource.Bullet || info.source == DamageSource.Laser;
            if (shot && art.shield && !art.deflects) return ServerShieldShot(info, amount);
            if (shot ? !art.deflects : info.source != DamageSource.Melee && info.source != DamageSource.Boss) return amount;
            Component attacker = Striker(info);
            Vector3 from = attacker != null && !shot ? attacker.transform.position - transform.position : -info.direction;
            from.y = 0f;
            Vector3 facing = Quaternion.Euler(0f, transform.eulerAngles.y, 0f) * Vector3.forward;
            if (from.sqrMagnitude > 0.01f && Vector3.Angle(from, facing) > 72f) return amount;
            Vector3 point = player.eyePosition + facing * 0.55f - Vector3.up * 0.3f;
            bool parried = guardFresh && Time.time - guardRaisedAt <= art.parry + (IsOwner ? 0f : 0.08f);
            if (!parried && player.vitals.currentStamina <= 0.5f) return amount;
            if (shot)
            {
                Deflect(info, amount, point, parried);
                return 0f;
            }
            if (!parried)
            {
                float kept = amount * (1f - art.block);
                GuardFxRpc(point, facing, 0, Mathf.Clamp(amount * 0.75f, 4f, 45f));
                player.vitals.ServerReflect(info, amount - kept);
                return kept;
            }
            guardFresh = false;
            riposteUntil = Time.time + riposteSeconds;
            GuardFxRpc(point, facing, 1, 0f);
            player.vitals.ServerReflect(info, amount);
            if (art.flash > 0f) ServerFlash(facing);
            var enemy = attacker as Enemy;
            if (enemy != null && enemy.isAlive)
            {
                enemy.Shove(from.normalized * (5f * Mathf.Clamp01(enemy.knockbackScale)));
                enemy.Daze(enemy.maxHealth > 600f ? 0.9f : 1.7f);
            }
            var rival = attacker as PlayerAgent;
            if (rival != null && rival.motor != null)
            {
                rival.motor.AddImpulse(from.normalized * 6f);
                rival.motor.ApplySlow(60f, 1f);
                if (rival.weapon != null) rival.weapon.ServerDropGuard();
            }
            return 0f;
        }

        Component Striker(DamageInfo info)
        {
            if (info.fromPlayer) return Game.FindPlayer(info.attackerClientId);
            if (info.attackerKind != AttackerKind.Enemy || NetworkManager == null || NetworkManager.SpawnManager == null) return null;
            if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(info.attackerClientId, out NetworkObject source) || source == null) return null;
            Enemy enemy = source.GetComponent<Enemy>();
            return enemy != null ? enemy : source;
        }

        void Deflect(DamageInfo info, float amount, Vector3 point, bool perfect)
        {
            GuardFxRpc(point, transform.forward, 2, perfect ? 0f : Mathf.Clamp(amount * 0.3f, 1.5f, 24f));
            if (info.indirect || Game.projectiles == null) return;
            Vector3 aim = player.AimRay().direction;
            aim = perfect ? aim : (aim + Random.insideUnitSphere * 0.035f).normalized;
            float force = Mathf.Max(amount, info.fromPlayer ? amount * 1.4f : 26f) * (perfect ? 1.5f : 1f);
            var spec = new ProjectileSpec
            {
                origin = point + aim * 0.2f,
                velocity = aim * 210f,
                range = 160f,
                damage = force,
                headshotMultiplier = 1.5f,
                ownerClientId = OwnerClientId,
                attackerKind = AttackerKind.Player,
                weaponItem = heldIndex,
                tracerColor = act.art.hot,
                lifeOnHit = 0f
            };
            Game.projectiles.SpawnServer(spec);
            Game.projectiles.BroadcastShot(spec, DamageInfo.noClient);
        }

        [Rpc(SendTo.NotOwner, InvokePermission = RpcInvokePermission.Server)]
        void StrikeFxRpc(Vector3 point, Vector3 normal, bool landed, bool strong)
        {
            if (act.art == null) return;
            FoeFx(point, normal, act.art, strong, false);
            if (act.move == null) return;
            if (act.art.blunt && act.move.shape != MeleeShape.Spin) act.Clash();
            act.hold = Mathf.Max(act.hold, act.move.stop * 0.8f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ScrapeFxRpc(Vector3 point, Vector3 normal, MeleeSurface surface)
        {
            if (act.art != null) SurfaceFx(point, normal, surface);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void WaveFxRpc(Vector3 origin, Vector3 direction, float roll, float scale) => ShowWave(origin, direction, roll, scale);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void VenomTrailRpc(Vector3 from, Vector3 to) => MeleeVenom.ShowSpill(from, to);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        internal void VenomBurstRpc(Vector3 point) => MeleeVenom.ShowBurst(point);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void GuardFxRpc(Vector3 point, Vector3 facing, byte kind, float strain)
        {
            act.shock = 1f;
            GuardSpark(point, facing, kind);
            if (!IsOwner) return;
            if (cameraRig != null) cameraRig.AddShake(kind == 1 ? 0.22f : 0.14f);
            if (kind == 1)
            {
                strongUntil = Time.time + riposteSeconds;
                if (player.vitals != null) player.vitals.OwnerRestoreStamina(18f);
                return;
            }
            if (strain <= 0f || player.vitals == null) return;
            player.vitals.OwnerSpendStamina(strain);
            if (player.vitals.currentStamina <= 0.5f) BreakGuard();
        }
    }
}
