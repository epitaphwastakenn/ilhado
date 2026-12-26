using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        struct Spike
        {
            public Vector3 point;
            public Vector3 along;
            public float due;
            public float damage;
            public ushort item;
            public int wave;
        }

        const int maxSpires = 10;
        const float emberSeconds = 14f;
        const float spireRadius = 1.15f;
        const float spirePace = 0.065f;
        const float spireSlack = 0.05f;
        const float shieldAngle = 78f;
        const float wardReach = 2.3f;

        readonly NetworkVariable<byte> embers = new NetworkVariable<byte>(0);
        readonly List<Spike> spikes = new List<Spike>(16);
        readonly List<Component> spikeHits = new List<Component>(24);
        readonly List<int> spikeWaves = new List<int>(24);
        readonly List<Component> ringed = new List<Component>(24);
        readonly Vector3[] spots = new Vector3[maxSpires];
        int spikeCounter;
        float emberUntil;

        public int bladeEmbers => embers.Value;

        void ServerCoolEmbers()
        {
            if (IsServer && IsSpawned && embers.Value != 0) embers.Value = 0;
        }

        void TickAbismo()
        {
            if (!IsServer) return;
            if (embers.Value > 0 && Time.time > emberUntil) embers.Value = 0;
            if (spikes.Count > 0) ServerSpikes();
        }

        void ServerArtExtras(MeleeMove move, int index, int hit, int count, Vector3 direction, float charge01)
        {
            MeleeArt art = act.art;
            if (art == null) return;
            bool heavy = index == MeleeArt.heavyIndex;
            int spent = 0;
            if (art.embers > 0 && hit == 0)
            {
                if (heavy)
                {
                    spent = embers.Value;
                    embers.Value = 0;
                }
                else if (count > 0)
                {
                    embers.Value = (byte)Mathf.Min(art.embers, embers.Value + 1);
                    emberUntil = Time.time + emberSeconds;
                }
            }
            if (move.spires > 0 && hit == 0) ServerSpires(move, direction, spent, heavy ? Mathf.Lerp(0.5f, 1f, charge01) : 1f);
            if (move.toll > 0f && hit == 0) ServerToll(move, count);
        }

        void ServerSpires(MeleeMove move, Vector3 direction, int extra, float strength)
        {
            int wanted = Mathf.Min(move.spires + extra, maxSpires);
            Vector3 flat = Vector3.ProjectOnPlane(direction, Vector3.up);
            flat = flat.sqrMagnitude > 0.0001f ? flat.normalized : transform.forward;
            Vector3 feet = transform.position;
            Vector3 last = feet;
            int found = 0;
            for (int i = 0; i < wanted; i++)
            {
                Vector3 way = move.crown ? Quaternion.Euler(0f, 360f / wanted * (i + 0.5f), 0f) * flat : flat;
                Vector3 goal = move.crown ? feet + way * 2.1f : i == 0 ? feet + way * 2.1f : last + way * move.spireGap;
                Vector3 from = move.crown ? feet : last;
                bool blocked = Physics.Linecast(from + Vector3.up * 0.9f, goal + Vector3.up * 0.9f, DamageSystem.coverMask, QueryTriggerInteraction.Ignore);
                bool ground = Physics.Raycast(goal + Vector3.up * 1.7f, Vector3.down, out RaycastHit floor, 4.2f, Layers.groundMask, QueryTriggerInteraction.Ignore);
                if (blocked || !ground || Mathf.Abs(floor.point.y - from.y) > 1.9f)
                {
                    if (move.crown) continue;
                    break;
                }
                last = floor.point;
                spots[found++] = floor.point;
            }
            if (found == 0) return;
            float scale = stats != null ? stats.Multiplier(StatId.DamagePercent) : 1f;
            float damage = heldWeapon.meleeDamage * move.spireDamage * strength * scale * (1f + 0.1f * extra);
            int wave = ++spikeCounter;
            var points = new Vector3[found];
            for (int i = 0; i < found; i++)
            {
                points[i] = spots[i];
                Vector3 along = move.crown ? Vector3.ProjectOnPlane(spots[i] - feet, Vector3.up).normalized : flat;
                spikes.Add(new Spike { point = spots[i], along = along, due = Time.time + spireSlack + (move.crown ? 0f : i * spirePace), damage = damage, item = heldIndex, wave = wave });
            }
            SpireRpc(points, Quaternion.LookRotation(flat).eulerAngles.y, move.crown, wave);
        }

        void ServerSpikes()
        {
            int live = 0;
            for (int i = spikes.Count - 1; i >= 0; i--)
            {
                Spike spike = spikes[i];
                if (Time.time < spike.due)
                {
                    live = spike.wave;
                    continue;
                }
                spikes.RemoveAt(i);
                Impale(spike);
            }
            if (live != 0 || spikes.Count > 0) return;
            spikeHits.Clear();
            spikeWaves.Clear();
        }

        void Impale(Spike spike)
        {
            Vector3 middle = spike.point + Vector3.up * 0.65f;
            int count = Physics.OverlapSphereNonAlloc(middle, spireRadius, fleshBuffer, fleshMask, QueryTriggerInteraction.Ignore);
            for (int k = 0; k < count; k++)
            {
                Collider collider = fleshBuffer[k];
                fleshBuffer[k] = null;
                if (!Reachable(collider, middle, out IDamageable damageable, out Component component, out PlayerAgent victim) || Impaled(component, spike.wave)) continue;
                spikeHits.Add(component);
                spikeWaves.Add(spike.wave);
                Vector3 point = ContactPoint(collider, middle);
                var info = new DamageInfo(spike.damage, point, spike.along, DamageSource.Melee).WithAttacker(AttackerKind.Player, OwnerClientId, spike.item);
                if (!DamageSystem.Apply(damageable, info, 0f)) continue;
                ImpaleRpc(point);
                Enemy enemy = component as Enemy;
                if (enemy != null && enemy.isAlive)
                {
                    enemy.Shove(spike.along * (3f * Mathf.Clamp01(enemy.knockbackScale)));
                    enemy.Daze(enemy.maxHealth > 600f ? 0.35f : 0.95f);
                }
                if (victim != null && victim.motor != null) victim.motor.AddImpulse(Vector3.up * 5f + spike.along * 2f);
            }
        }

        bool Impaled(Component target, int wave)
        {
            for (int i = 0; i < spikeHits.Count; i++) if (spikeWaves[i] == wave && spikeHits[i] == target) return true;
            return false;
        }

        bool Reachable(Collider collider, Vector3 from, out IDamageable damageable, out Component component, out PlayerAgent victim)
        {
            damageable = null;
            component = null;
            victim = null;
            if (collider == null || collider.transform.IsChildOf(transform)) return false;
            damageable = collider.GetComponentInParent<IDamageable>();
            component = damageable as Component;
            if (component == null || !damageable.isAlive || component is Vehicle || component is WorldDoor || component is StructurePiece || Enemy.IsBystander(component)) return false;
            victim = component.GetComponentInParent<PlayerAgent>();
            if (victim != null && !DamageSystem.PlayersHostile(player, victim)) return false;
            return !Hidden(from, collider.bounds.center, collider);
        }

        static Vector3 ContactPoint(Collider collider, Vector3 from)
        {
            var hull = collider as MeshCollider;
            return hull != null && !hull.convex ? collider.bounds.ClosestPoint(from) : collider.ClosestPoint(from);
        }

        void ServerToll(MeleeMove move, int struck)
        {
            Vector3 center = transform.position + Vector3.up;
            float scale = stats != null ? stats.Multiplier(StatId.DamagePercent) : 1f;
            float damage = heldWeapon.meleeDamage * move.tollDamage * scale;
            ringed.Clear();
            for (int i = 0; i < struck; i++) ringed.Add(touches[i].target);
            int count = Physics.OverlapSphereNonAlloc(center, move.toll, fleshBuffer, fleshMask, QueryTriggerInteraction.Ignore);
            int direct = struck;
            for (int k = 0; k < count; k++)
            {
                Collider collider = fleshBuffer[k];
                fleshBuffer[k] = null;
                if (!Reachable(collider, center, out IDamageable damageable, out Component component, out PlayerAgent victim)) continue;
                int at = ringed.IndexOf(component);
                if (at >= direct) continue;
                if (at < 0) ringed.Add(component);
                Vector3 away = Vector3.ProjectOnPlane(component.transform.position - transform.position, Vector3.up);
                away = away.sqrMagnitude > 0.01f ? away.normalized : transform.forward;
                if (at < 0)
                {
                    Vector3 point = ContactPoint(collider, center);
                    var info = new DamageInfo(damage, point, away, DamageSource.Melee).WithAttacker(AttackerKind.Player, OwnerClientId, heldIndex);
                    if (!DamageSystem.Apply(damageable, info, 0f)) continue;
                }
                Enemy enemy = component as Enemy;
                if (enemy != null && enemy.isAlive)
                {
                    enemy.Shove(away * (move.tollPush * Mathf.Clamp01(enemy.knockbackScale)));
                    enemy.Daze(move.tollDaze * (enemy.maxHealth > 600f ? 0.4f : 1f));
                }
                if (victim == null || victim.motor == null) continue;
                victim.motor.AddImpulse(away * move.tollPush);
                victim.motor.ApplySlow(35f, 0.8f);
            }
            ringed.Clear();
        }

        void ServerPull(Component target, MeleeMove move, bool riposte)
        {
            Vector3 to = transform.position - target.transform.position;
            to.y = 0f;
            float distance = to.magnitude;
            float drag = Mathf.Clamp(distance - move.gather, 0f, move.pull);
            Vector3 way = distance > 0.01f ? to / distance : Vector3.zero;
            Enemy enemy = target.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                if (!enemy.isAlive) return;
                enemy.Shove(way * (drag * 9.5f * Mathf.Sqrt(Mathf.Clamp01(enemy.knockbackScale))));
                if (enemy.maxHealth > 200f && !move.heavy && move.daze < 0.6f && !riposte) return;
                enemy.Daze(move.daze * (enemy.maxHealth > 600f ? 0.35f : 1f) + (riposte ? 0.4f : 0f));
                return;
            }
            PlayerAgent victim = target.GetComponentInParent<PlayerAgent>();
            if (victim == null || victim.motor == null) return;
            victim.motor.AddImpulse(way * (drag * 3.6f) + Vector3.up * 0.8f);
            if (move.heavy) victim.motor.ApplySlow(35f, 0.6f);
        }

        void ServerHarvest(Component target, Vector3 point)
        {
            if (player == null || player.vitals == null || target is Vehicle) return;
            player.vitals.ServerHeal(act.art.harvest);
            HarvestRpc(point);
        }

        float ServerShieldShot(DamageInfo info, float amount)
        {
            Vector3 from = -info.direction;
            from.y = 0f;
            Vector3 facing = Quaternion.Euler(0f, transform.eulerAngles.y, 0f) * Vector3.forward;
            if (from.sqrMagnitude > 0.01f && Vector3.Angle(from, facing) > shieldAngle) return amount;
            if (player.vitals.currentStamina <= 0.5f) return amount;
            float kept = amount * (1f - act.art.shotBlock);
            GuardFxRpc(player.eyePosition + facing * 0.6f - Vector3.up * 0.3f, facing, 0, Mathf.Clamp(amount * 0.55f, 2f, 30f));
            return kept;
        }

        internal static float ServerWard(PlayerAgent victim, DamageInfo info, float amount)
        {
            bool shot = info.source == DamageSource.Bullet || info.source == DamageSource.Laser;
            if (amount <= 0f || !shot && info.source != DamageSource.Melee && info.source != DamageSource.Boss) return amount;
            List<PlayerAgent> players = Game.players;
            if (players.Count < 2) return amount;
            Component attacker = shot || victim.weapon == null ? null : victim.weapon.Striker(info);
            Vector3 from = attacker != null ? attacker.transform.position - victim.transform.position : -info.direction;
            from.y = 0f;
            if (from.sqrMagnitude < 0.01f) return amount;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent keeper = players[i];
                if (keeper == null || keeper == victim || !keeper.isAlive || keeper.weapon == null || !keeper.weapon.Wards(victim, info, from)) continue;
                return keeper.weapon.ServerCover(amount, shot);
            }
            return amount;
        }

        bool Wards(PlayerAgent victim, DamageInfo info, Vector3 from)
        {
            MeleeArt art = act.art;
            if (art == null || !art.shield || !guardUp.Value || player.vitals == null || player.vitals.currentStamina <= 0.5f) return false;
            if (info.fromPlayer && info.attackerClientId == OwnerClientId || DamageSystem.PlayersHostile(player, victim)) return false;
            Vector3 to = transform.position - victim.transform.position;
            if (Mathf.Abs(to.y) > 1.2f) return false;
            to.y = 0f;
            if (to.sqrMagnitude > wardReach * wardReach || to.sqrMagnitude < 0.04f || Vector3.Angle(to, from) > 52f) return false;
            return Vector3.Angle(Quaternion.Euler(0f, transform.eulerAngles.y, 0f) * Vector3.forward, from) <= shieldAngle;
        }

        float ServerCover(float amount, bool shot)
        {
            Vector3 facing = Quaternion.Euler(0f, transform.eulerAngles.y, 0f) * Vector3.forward;
            GuardFxRpc(player.eyePosition + facing * 0.6f - Vector3.up * 0.3f, facing, 0, Mathf.Clamp(amount * 0.6f, 3f, 40f));
            return amount * (1f - (shot ? act.art.shotBlock : act.art.block));
        }

        void ServerFlash(Vector3 facing)
        {
            MeleeArt art = act.art;
            Vector3 center = player.eyePosition;
            float scale = stats != null ? stats.Multiplier(StatId.DamagePercent) : 1f;
            ringed.Clear();
            int count = Physics.OverlapSphereNonAlloc(center, art.flash, fleshBuffer, fleshMask, QueryTriggerInteraction.Ignore);
            for (int k = 0; k < count; k++)
            {
                Collider collider = fleshBuffer[k];
                fleshBuffer[k] = null;
                if (!Reachable(collider, center, out IDamageable damageable, out Component component, out PlayerAgent victim) || ringed.Contains(component)) continue;
                Vector3 to = Vector3.ProjectOnPlane(component.transform.position - transform.position, Vector3.up);
                if (to.sqrMagnitude > 0.6f && Vector3.Dot(to.normalized, facing) < -0.1f) continue;
                ringed.Add(component);
                Vector3 away = to.sqrMagnitude > 0.01f ? to.normalized : facing;
                var info = new DamageInfo(art.flashDamage * scale, ContactPoint(collider, center), away, DamageSource.Melee).WithAttacker(AttackerKind.Player, OwnerClientId, heldIndex);
                DamageSystem.Apply(damageable, info, 0f);
                Enemy enemy = component as Enemy;
                if (enemy != null && enemy.isAlive) enemy.Daze(enemy.maxHealth > 600f ? 0.8f : 1.7f);
                if (victim == null || victim.motor == null) continue;
                victim.motor.ApplySlow(45f, 1f);
                float sight = Vector3.Dot(Vector3.ProjectOnPlane(victim.transform.forward, Vector3.up).normalized, -away);
                if (sight > 0.1f) DazzleRpc(Mathf.Lerp(0.3f, 0.62f, sight), RpcTarget.Single(victim.OwnerClientId, RpcTargetUse.Temp));
            }
            ringed.Clear();
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void DazzleRpc(float amount, RpcParams rpcParams) => HudGlare.Flash(amount);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SpireRpc(Vector3[] points, float yaw, bool crown, int seed) => ShowSpires(points, yaw, crown, seed);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ImpaleRpc(Vector3 point) => ShowImpale(point);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void HarvestRpc(Vector3 point) => ShowHarvest(point);
    }
}
