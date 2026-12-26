using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        public const int cannonEvery = 6;
        public const float cannonShare = 0.35f;
        public const float cannonMost = 240f;

        const float cannonMemory = 12f;
        const float cannonBeat = 0.05f;
        const float cannonRest = 0.7f;
        const float cannonBlast = 2.6f;
        const float cannonSplash = 0.6f;
        const int cannonMask = Layers.enemyMask | Layers.bossMask | Layers.playerMask;

        static readonly Collider[] cannonNear = new Collider[24];
        static readonly Component[] cannonStruck = new Component[12];
        static bool cannonStriking;

        int cannonHits;
        float cannonDealt;
        float cannonLast = -100f;
        float cannonNext;

        public int ghostCannonHits => cannonHits;
        public int ghostCannonShots { get; private set; }

        internal void ServerCountCannon(Component target, DamageInfo info, float dealt)
        {
            if (cannonStriking || stats == null || !stats.Has(StatId.GhostCannon)) return;
            if (info.source != DamageSource.Bullet && info.source != DamageSource.Melee && info.source != DamageSource.Explosion && info.source != DamageSource.Laser) return;
            ItemDefinition item = info.weaponItem != 0 && Game.items != null ? Game.items.Get(info.weaponItem) : null;
            if (item != null && item.weapon != null && item.weapon.ignoresMods) return;
            float now = Time.time;
            if (now - cannonLast > cannonMemory)
            {
                cannonHits = 0;
                cannonDealt = 0f;
            }
            cannonDealt += Mathf.Max(0f, dealt);
            if (now - cannonLast < cannonBeat) return;
            cannonLast = now;
            cannonHits = Mathf.Min(cannonHits + 1, cannonEvery);
            if (cannonHits < cannonEvery || now < cannonNext) return;
            var body = target.GetComponentInParent<NetworkObject>();
            if (body == null || !body.IsSpawned) return;
            float damage = Mathf.Clamp(cannonDealt * cannonShare, stats.Get(StatId.GhostCannon), cannonMost);
            cannonHits = 0;
            cannonDealt = 0f;
            cannonNext = now + cannonRest;
            ghostCannonShots++;
            Vector3 mark = body.transform.InverseTransformPoint(info.point);
            GhostCannonRpc(body, mark, info.point);
            StartCoroutine(StrikeCannon(body, mark, info.point, damage, info.weaponItem));
        }

        IEnumerator StrikeCannon(NetworkObject body, Vector3 mark, Vector3 point, float damage, ushort weaponItem)
        {
            float time = 0f;
            float flight = GhostCannon.aimSeconds + Vector3.Distance(transform.position, point) / GhostCannon.ballSpeed;
            while (time < flight)
            {
                time += Time.deltaTime;
                if (body != null && body.IsSpawned) point = body.transform.TransformPoint(mark);
                yield return null;
            }
            if (!IsServer || !IsSpawned || player == null) yield break;
            cannonStriking = true;
            try
            {
                BurstCannon(body != null && body.IsSpawned ? body : null, point, damage, weaponItem);
            }
            finally
            {
                cannonStriking = false;
            }
        }

        void BurstCannon(NetworkObject body, Vector3 point, float damage, ushort weaponItem)
        {
            int count = 0;
            if (body != null)
            {
                var first = body.GetComponentInChildren<IDamageable>() as Component;
                if (first != null)
                {
                    cannonStruck[count++] = first;
                    HurtByCannon(first, point, damage, weaponItem);
                }
            }
            DamageSystem.SyncPhysics();
            int found = Physics.OverlapSphereNonAlloc(point, cannonBlast, cannonNear, cannonMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < found && count < cannonStruck.Length; i++)
            {
                var other = cannonNear[i].GetComponentInParent<IDamageable>() as Component;
                if (other == null || other.transform.root == transform.root || body != null && other.transform.root == body.transform.root) continue;
                bool known = false;
                for (int k = 0; k < count; k++) known |= cannonStruck[k] == other;
                if (known) continue;
                cannonStruck[count++] = other;
                HurtByCannon(other, cannonNear[i].bounds.center, damage * cannonSplash, weaponItem);
            }
            System.Array.Clear(cannonStruck, 0, cannonStruck.Length);
            System.Array.Clear(cannonNear, 0, cannonNear.Length);
        }

        void HurtByCannon(Component target, Vector3 point, float damage, ushort weaponItem)
        {
            Vector3 way = point - transform.position;
            var info = new DamageInfo(damage, point, way.sqrMagnitude > 0.01f ? way.normalized : transform.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, OwnerClientId, weaponItem);
            if (DamageSystem.CanDamage(info, target)) DamageSystem.Apply(target as IDamageable, info, 0f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void GhostCannonRpc(NetworkObjectReference body, Vector3 mark, Vector3 point)
        {
            if (!CombatLibrary.canRender || player == null) return;
            GhostCannon.Fire(player, body.TryGet(out NetworkObject found) ? found.transform : null, mark, point);
        }
    }
}
