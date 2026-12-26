using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        public const int geodeHits = 5;
        public const float geodeRadius = 4f;
        const float geodeMemory = 7f;
        const float geodeShare = 0.55f;
        const float geodeLeast = 12f;

        struct GeodePatch
        {
            public ulong target;
            public int count;
            public float damage;
            public float until;
        }

        static readonly Collider[] geodeNear = new Collider[48];
        static readonly List<Component> geodeStruck = new List<Component>(16);
        readonly List<GeodePatch> geodePatches = new List<GeodePatch>(8);

        public int geodeBursts { get; private set; }

        public int GeodeCount(ulong target)
        {
            for (int i = 0; i < geodePatches.Count; i++)
            {
                if (geodePatches[i].target == target && geodePatches[i].until > Time.time) return geodePatches[i].count;
            }
            return 0;
        }

        public void ServerPlantGeode(Component target, DamageInfo info, float dealt)
        {
            if (!IsServer || !IsSpawned || target == null || dealt <= 0f) return;
            NetworkObject body = target.GetComponentInParent<NetworkObject>();
            if (body == null || !body.IsSpawned) return;
            float now = Time.time;
            int index = -1;
            for (int i = geodePatches.Count - 1; i >= 0; i--)
            {
                if (geodePatches[i].until <= now) geodePatches.RemoveAt(i);
            }
            for (int i = 0; i < geodePatches.Count; i++)
            {
                if (geodePatches[i].target == body.NetworkObjectId) index = i;
            }
            GeodePatch patch = index >= 0 ? geodePatches[index] : new GeodePatch { target = body.NetworkObjectId };
            patch.count++;
            patch.damage += dealt;
            patch.until = now + geodeMemory;
            if (patch.count < geodeHits)
            {
                if (index >= 0) geodePatches[index] = patch;
                else geodePatches.Add(patch);
                Transform frame = body.transform;
                GeodePlantRpc(new NetworkObjectReference(body), frame.InverseTransformPoint(info.point), frame.InverseTransformDirection(-info.direction), (byte)patch.count);
                return;
            }
            if (index >= 0) geodePatches.RemoveAt(index);
            geodeBursts++;
            GeodeBurstRpc(new NetworkObjectReference(body), info.point);
            Shatter(target, info, Mathf.Max(geodeLeast, patch.damage * StatValue(stats, StatId.GeodeBurst) / 100f));
        }

        void Shatter(Component first, DamageInfo info, float amount)
        {
            geodeStruck.Clear();
            IDamageable main = first as IDamageable;
            Component mainBody = main as Component;
            if (mainBody != null) geodeStruck.Add(mainBody);
            if (main != null && main.isAlive) DamageSystem.Apply(main, GeodeDamage(amount, info.point, info.direction, info.weaponItem), 0f);
            int count = Physics.OverlapSphereNonAlloc(info.point, geodeRadius, geodeNear, Layers.enemyMask | Layers.bossMask | Layers.playerMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                IDamageable other = geodeNear[i].GetComponentInParent<IDamageable>();
                Component component = other as Component;
                geodeNear[i] = null;
                if (component == null || !other.isAlive || geodeStruck.Contains(component)) continue;
                geodeStruck.Add(component);
                if (component.GetComponentInParent<PlayerAgent>() == player) continue;
                Vector3 center = component.transform.position + Vector3.up;
                Vector3 way = center - info.point;
                DamageSystem.Apply(other, GeodeDamage(amount * geodeShare, center, way.sqrMagnitude > 0.01f ? way.normalized : info.direction, info.weaponItem), 0f);
            }
            geodeStruck.Clear();
        }

        DamageInfo GeodeDamage(float amount, Vector3 point, Vector3 direction, ushort weaponItem) => new DamageInfo(amount, point, direction, DamageSource.Explosion).WithAttacker(AttackerKind.Player, OwnerClientId, weaponItem);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void GeodePlantRpc(NetworkObjectReference target, Vector3 local, Vector3 way, byte count)
        {
            if (target.TryGet(out NetworkObject body)) GeodePlants.Plant(body, local, way, count);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void GeodeBurstRpc(NetworkObjectReference target, Vector3 point)
        {
            target.TryGet(out NetworkObject body);
            GeodePlants.Burst(body, point);
        }
    }
}
