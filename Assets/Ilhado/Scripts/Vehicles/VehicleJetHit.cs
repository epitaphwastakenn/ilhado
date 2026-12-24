using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleJet
    {
        const float wingShare = 0.7f;
        const float looseShare = 1.8f;
        const float energyWear = 0.6f;
        const float treeWear = 0.05f;
        const float treeRoom = 14f;
        const float ramSpeed = 20f;
        const float ramBase = 1400f;
        const float ramPerMass = 0.16f;
        const float frailWidth = 1.3f;
        const float creditTime = 12f;
        const float ramReach = 9f;

        static readonly Collider[] ramHits = new Collider[24];

        ulong lastPilot;
        float pilotedAt = -100f;

        protected override float CrashWear(float jolt)
        {
            float hard = Mathf.Max(0f, jolt - gentleSpeed) / Mathf.Max(1f, crashSpeed - gentleSpeed);
            return maxHealth * energyWear * hard * hard;
        }

        protected override void Bang(Collision contact)
        {
            if (!simulates || body.isKinematic || contact.contactCount == 0) return;
            if (!isRunnable || isTowed || contact.collider.GetComponentInParent<Vehicle>() != null)
            {
                base.Bang(contact);
                return;
            }
            if (Brush(contact.collider)) return;
            Vector3 carried = carriedVelocity;
            ContactPoint touch = contact.GetContact(0);
            float hard = -Vector3.Dot(carried, touch.normal);
            for (int i = 1; i < contact.contactCount; i++)
            {
                ContactPoint next = contact.GetContact(i);
                float push = -Vector3.Dot(carried, next.normal);
                if (push <= hard) continue;
                hard = push;
                touch = next;
            }
            bool wing = Mathf.Abs(transform.InverseTransformPoint(touch.point).x) > shape.extents.x;
            float jolt = hard * (wing ? wingShare : 1f) * (isDriven || isLanded || carried.magnitude < stallSpeed ? 1f : looseShare);
            Glance(carried, touch.normal, hard);
            if (!Loud(jolt)) return;
            if (jolt > gentleSpeed) Debug.Log($"[Batida] {kind} em {contact.collider.name}, {(wing ? "asa" : "casco")}");
            ReportCrash(jolt, touch.point, touch.normal);
        }

        bool Brush(Collider part)
        {
            if (part.gameObject.layer == Layers.structure || part is TerrainCollider) return false;
            var node = part.GetComponentInParent<ResourceNode>();
            Vector3 size = part.bounds.size;
            bool tree = node != null && node.kind == ResourceKind.Wood;
            bool frail = node != null ? node.kind == ResourceKind.Berry : Mathf.Min(size.x, size.z) < frailWidth && Mathf.Max(size.x, size.z) < frailWidth * 2f;
            if (!tree && !frail) return false;
            for (int i = 0; i < chassis.Length; i++)
            {
                if (chassis[i] != null) Physics.IgnoreCollision(chassis[i], part, true);
            }
            float fast = carriedSpeed;
            RestoreMomentum(tree ? 0.93f : 0.98f);
            if (!isLanded) pace = Mathf.Max(slowSpeed * 0.9f, pace * (tree ? 0.93f : 0.98f));
            if (tree && fast > 6f) FellRpc(node.nodeId, carriedVelocity);
            return true;
        }

        [Rpc(SendTo.Server)]
        void FellRpc(int nodeId, Vector3 way, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || !isRunnable || !IsFinite(way) || Game.resources == null) return;
            ResourceNode node = Game.resources.GetNode(nodeId);
            if (node == null || (node.center - center).sqrMagnitude > (treeRoom + speed * 0.4f) * (treeRoom + speed * 0.4f)) return;
            if (!Game.resources.ServerFell(nodeId, way)) return;
            ScrapeRpc(node.center);
            ServerWear(maxHealth * treeWear);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void ScrapeRpc(Vector3 point)
        {
            Sfx.PlayAt(SfxId.ImpactMetal, point, 0.7f, 0.8f);
            if (CombatLibrary.canRender) ShotFx.Impact(ShotSurface.Foliage, point, Vector3.up, 90f, null, true);
            Rattle(0.35f);
        }

        void Glance(Vector3 carried, Vector3 normal, float hard)
        {
            if (isLanded || hard < 1f) return;
            Vector3 left = carried + normal * (hard * 1.12f);
            float fast = left.magnitude;
            if (fast < 3f) return;
            pace = Mathf.Max(4f, Mathf.Min(pace, fast));
            course = left / fast;
            climb = Mathf.Asin(Mathf.Clamp(course.y, -1f, 1f)) * Mathf.Rad2Deg;
            climbNow = 0f;
            headingRate *= 0.4f;
            if (course.x * course.x + course.z * course.z > 0.05f) heading = Mathf.Atan2(course.x, course.z) * Mathf.Rad2Deg;
            body.linearVelocity = left;
        }

        protected override bool RamsBoss(BossBase boss, Vector3 point, Vector3 ahead)
        {
            if (isLandedShown || speed < ramSpeed) return false;
            ServerCrash();
            return true;
        }

        protected override void OnServerCrash()
        {
            if (speed < ramSpeed) return;
            int count = Physics.OverlapSphereNonAlloc(center, ramReach, ramHits, Layers.bossMask, QueryTriggerInteraction.Ignore);
            BossBase boss = null;
            Vector3 point = center;
            float nearest = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                BossBase found = ramHits[i].GetComponentInParent<BossBase>();
                Vector3 spot = ramHits[i].bounds.ClosestPoint(center);
                ramHits[i] = null;
                float gap = (spot - center).sqrMagnitude;
                if (found == null || !found.isAlive || gap >= nearest) continue;
                nearest = gap;
                boss = found;
                point = spot;
            }
            if (boss == null) return;
            float share = Mathf.InverseLerp(ramSpeed * 0.5f, boostSpeed, speed) * Mathf.Lerp(1f, 0.5f, Mathf.InverseLerp(ramReach * 0.5f, ramReach, Mathf.Sqrt(nearest)));
            var info = new DamageInfo((ramBase + body.mass * ramPerMass) * share, point, velocity.normalized, DamageSource.Vehicle);
            if (Time.time - pilotedAt < creditTime) info = info.WithAttacker(AttackerKind.Player, lastPilot, 0);
            Credit(info);
            Debug.Log($"[Batida] {kind} acerta {boss.displayName} a {speed:0} m/s: {info.amount:0}");
            DamageSystem.Apply(boss, info);
        }

        protected override void ServerWork(float step)
        {
            base.ServerWork(step);
            PlayerAgent pilot = driver;
            if (pilot == null) return;
            lastPilot = pilot.OwnerClientId;
            pilotedAt = Time.time;
        }
    }
}
