using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleHarvester
    {
        const int preyMask = Layers.playerMask | Layers.enemyMask | Layers.bossMask;
        const float reapGap = 0.05f;
        const float biteGap = 0.25f;
        const float lethalDamage = 100000f;
        const float playerMargin = 200f;
        const float bossBite = 42f;
        const float leaverGrace = 3f;

        static readonly Collider[] prey = new Collider[96];
        static readonly List<Component> digested = new List<Component>();
        readonly Dictionary<Component, float> bitten = new Dictionary<Component, float>();
        float nextReap;
        PlayerAgent leaver;
        float leaverUntil;

        internal override void SpareLeaver(PlayerAgent leaving)
        {
            base.SpareLeaver(leaving);
            leaver = leaving;
            leaverUntil = Time.time + leaverGrace;
        }

        public override bool FindExit(int index, out Vector3 point)
        {
            bool found = base.FindExit(index, out point);
            if (!found || transform.InverseTransformPoint(point).z < bodyShape.max.z) return found;
            point = center + Vector3.up * (shape.extents.y + 0.35f);
            return false;
        }

        void Reap()
        {
            if (Time.time < nextReap || head == null) return;
            nextReap = Time.time + reapGap;
            Vector3 way = transform.forward;
            Vector3 middle = bladeMiddle + way * Mathf.Clamp(forwardSpeed * reapGap, 0f, 0.6f);
            int count = Physics.OverlapBoxNonAlloc(middle, bladeHalf, prey, head.rotation, preyMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider part = prey[i];
                prey[i] = null;
                if (part == null) continue;
                IDamageable damageable = part.GetComponentInParent<IDamageable>();
                Component target = damageable as Component;
                if (target == null || !damageable.isAlive) continue;
                if (bitten.TryGetValue(target, out float last) && Time.time - last < biteGap || Walled(part.bounds.center)) continue;
                bitten[target] = Time.time;
                PlayerAgent player = target.GetComponentInParent<PlayerAgent>();
                Vector3 point = part.bounds.ClosestPoint(middle);
                if (player != null) ReapPlayer(player, point, way);
                else ReapCreature(damageable, target, point, way);
            }
            if (bitten.Count > 24) ForgetBitten();
        }

        bool Walled(Vector3 body)
        {
            Vector3 local = head.InverseTransformPoint(body);
            var root = new Vector3(Mathf.Clamp(local.x, -bladeHalf.x, bladeHalf.x), bladeCenter.y, bladeCenter.z - bladeHalf.z + 0.1f);
            return Physics.Linecast(head.TransformPoint(root), body, DamageSystem.coverMask, QueryTriggerInteraction.Ignore);
        }

        void ForgetBitten()
        {
            digested.Clear();
            foreach (KeyValuePair<Component, float> pair in bitten)
            {
                if (pair.Key == null || Time.time - pair.Value > 3f) digested.Add(pair.Key);
            }
            for (int i = 0; i < digested.Count; i++) bitten.Remove(digested[i]);
        }

        DamageInfo Cut(float amount, Vector3 point, Vector3 way)
        {
            var info = new DamageInfo(amount, point, way, DamageSource.Harvester);
            PlayerAgent pilot = driver;
            return pilot != null ? info.WithAttacker(AttackerKind.Player, pilot.OwnerClientId, 0) : info;
        }

        bool Spares(PlayerAgent player)
        {
            if (!DamageSystem.pvpEnabled) return true;
            return Game.pois != null && (Game.pois.IsSafeZone(player.transform.position) || Game.pois.IsSafeZone(transform.position));
        }

        void ReapPlayer(PlayerAgent player, Vector3 point, Vector3 way)
        {
            if (player == driver || player == leaver && Time.time < leaverUntil || player.vitals == null || player.seat != null && player.seat.isLinked) return;
            if (Spares(player))
            {
                Vector3 side = Vector3.ProjectOnPlane(player.transform.position - bladeMiddle, Vector3.up).normalized;
                if (player.motor != null) player.motor.AddImpulse((way + side * 0.5f).normalized * 9f + Vector3.up * 3f);
                MinceRpc(point, 0, false, false);
                return;
            }
            DamageSystem.Apply(player.vitals, Cut((player.vitals.health.Value + playerMargin) * 2.5f, point, way));
            if (player.vitals.isAlive) player.vitals.ApplyDamage(Cut(lethalDamage, point, way));
            bool dead = !player.vitals.isAlive;
            if (dead) ServerWear(2f);
            MinceRpc(point, 0, dead, dead);
        }

        void ReapCreature(IDamageable damageable, Component target, Vector3 point, Vector3 way)
        {
            Enemy enemy = target.GetComponentInParent<Enemy>();
            if (enemy == null)
            {
                if (!DamageSystem.Apply(damageable, Cut(bossBite, point, way))) return;
                ServerWear(16f);
                MinceRpc(point, 0, false, false);
                return;
            }
            bool landed = DamageSystem.Apply(damageable, Cut(enemy.health.Value + 1f, point, way));
            if (enemy.isAlive) landed |= DamageSystem.Apply(damageable, Cut(lethalDamage, point, way));
            bool dead = !enemy.isAlive;
            if (!landed && !dead) return;
            if (!dead) enemy.Shove(way * 9f + Vector3.up * 2f);
            ServerWear(dead ? 2f : 5f);
            bool soft = ShotFx.CreatureOf(target) != ShotSurface.Metal;
            MinceRpc(point, dead && enemy.NetworkObject != null ? enemy.NetworkObjectId : 0, dead, dead && soft);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void MinceRpc(Vector3 point, ulong body, bool dead, bool soft)
        {
            Sfx.PlayAt(dead ? SfxId.HarvesterGrind : SfxId.ImpactMetal, point, dead ? 1f : 0.8f, Random.Range(0.94f, 1.06f));
            Rattle(dead ? 0.5f : 0.3f);
            if (!CombatLibrary.canRender) return;
            if (!dead)
            {
                ShotFx.Impact(ShotSurface.Metal, point, -transform.forward, 60f, null, false);
                return;
            }
            Splash(point, soft);
            if (body == 0 || !NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(body, out NetworkObject found) || found == null) return;
            foreach (Renderer part in found.GetComponentsInChildren<Renderer>())
            {
                if (!(part is ParticleSystemRenderer)) part.enabled = false;
            }
        }
    }
}
