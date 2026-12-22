using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        const float runSpeed = 4f;
        const float strikeGap = 0.6f;
        const float bangGap = 0.25f;
        const int victimMask = Layers.playerMask | Layers.enemyMask | Layers.bossMask;

        public float runDamage = 12f;
        public float ramWeight = 1f;

        static readonly Collider[] victims = new Collider[96];
        static readonly List<Component> forgotten = new List<Component>();
        readonly Dictionary<Component, float> struck = new Dictionary<Component, float>();
        float nextSweep;
        float nextBang;

        void RunOver()
        {
            if (speed < runSpeed || Time.time < nextSweep) return;
            nextSweep = Time.time + 0.06f;
            Vector3 ahead = velocity / speed;
            Vector3 middle = center + ahead * 0.3f;
            Vector3 half = shape.extents + new Vector3(0.12f, 0f, 0.12f);
            int count = Physics.OverlapBoxNonAlloc(middle, half, victims, transform.rotation, victimMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider part = victims[i];
                victims[i] = null;
                if (part == null) continue;
                IDamageable damageable = part.GetComponentInParent<IDamageable>();
                Component target = damageable as Component;
                if (target == null || !damageable.isAlive) continue;
                if (struck.TryGetValue(target, out float last) && Time.time - last < strikeGap) continue;
                PlayerAgent player = target.GetComponentInParent<PlayerAgent>();
                if (player != null && player.seat != null && player.seat.isLinked) continue;
                Vector3 offset = part.bounds.center - center;
                if (Vector3.Dot(offset, ahead) < -shape.extents.z * 0.25f) continue;
                Strike(damageable, target, player, part, ahead);
            }
            if (struck.Count > 24) ForgetStruck();
        }

        void ForgetStruck()
        {
            forgotten.Clear();
            foreach (KeyValuePair<Component, float> pair in struck)
            {
                if (pair.Key == null || Time.time - pair.Value > 3f) forgotten.Add(pair.Key);
            }
            for (int i = 0; i < forgotten.Count; i++) struck.Remove(forgotten[i]);
        }

        void Strike(IDamageable damageable, Component target, PlayerAgent player, Collider part, Vector3 ahead)
        {
            struck[target] = Time.time;
            float amount = (speed - runSpeed) * runDamage * ramWeight;
            BossBase boss = target.GetComponentInParent<BossBase>();
            Enemy enemy = target.GetComponentInParent<Enemy>();
            Vector3 point = part.bounds.ClosestPoint(center);
            if (boss != null) amount = Mathf.Min(amount * 0.4f, 60f);
            var info = new DamageInfo(amount, point, ahead, DamageSource.Vehicle);
            PlayerAgent pilot = driver;
            if (pilot != null) info = info.WithAttacker(AttackerKind.Player, pilot.OwnerClientId, 0);
            if (player != null && player == pilot) return;
            bool landed = DamageSystem.Apply(damageable, info);
            float keep = 1f;
            if (boss != null)
            {
                keep = 0.25f;
                ServerWear(30f + speed * 3f);
            }
            else if (enemy != null)
            {
                bool dead = !enemy.isAlive;
                keep = dead ? 0.96f : 0.84f;
                if (!dead) enemy.Shove(ahead * Mathf.Min(speed * 0.8f, 12f) + Vector3.up * 2f);
                ServerWear(dead ? 2f : 4f);
            }
            else if (player != null && landed && player.motor != null)
            {
                Vector3 side = Vector3.ProjectOnPlane(player.transform.position - center, Vector3.up).normalized;
                player.motor.AddImpulse((ahead + side * 0.35f).normalized * Mathf.Min(speed * 0.8f, 16f) + Vector3.up * Mathf.Min(7f, 2.5f + speed * 0.25f));
                keep = 0.93f;
            }
            StrikeRpc(point, Mathf.Clamp01(speed / 18f), keep);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void StrikeRpc(Vector3 point, float force, float keep)
        {
            Sfx.PlayAt(SfxId.PunchHit, point, 0.55f + force * 0.45f, Random.Range(0.55f, 0.7f));
            Rattle(0.12f + force * 0.28f);
            if (simulates && !body.isKinematic && keep < 1f) body.linearVelocity *= keep;
        }

        void OnCollisionEnter(Collision contact) => Bang(contact);

        protected virtual void Bang(Collision contact)
        {
            if (!simulates || body.isKinematic || contact.contactCount == 0) return;
            float jolt = contact.impulse.magnitude / Mathf.Max(1f, body.mass);
            ContactPoint touch = contact.GetContact(0);
            Vehicle other = contact.collider.GetComponentInParent<Vehicle>();
            if (touch.normal.y > 0.75f && other == null) jolt *= 0.5f;
            if (jolt < 2.2f || Time.time < nextBang) return;
            nextBang = Time.time + bangGap;
            ulong otherId = other != null && other.IsSpawned ? other.NetworkObjectId : 0;
            BangRpc(jolt, touch.point, touch.normal, otherId);
        }

        [Rpc(SendTo.Server)]
        void BangRpc(float jolt, Vector3 point, Vector3 normal, ulong otherId, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || float.IsNaN(jolt) || !IsFinite(point) || !IsFinite(normal)) return;
            jolt = Mathf.Clamp(jolt, 0f, 40f);
            if ((point - center).sqrMagnitude > 100f) point = center;
            float wear = Mathf.Pow(Mathf.Max(0f, jolt - 3.2f), 1.35f) * 4f * maxHealth / 600f;
            BangFxRpc(point, normal, Mathf.Clamp01(jolt / 16f));
            if (otherId != 0 && NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(otherId, out NetworkObject found) && found.TryGetComponent(out Vehicle other))
            {
                Vector3 push = Vector3.ProjectOnPlane(other.center - center, Vector3.up).normalized;
                other.AddPush(push * (jolt * body.mass * 0.85f), point);
                other.ServerWear(wear * 0.7f);
            }
            for (int i = 0; i < seats.Length && jolt > 12f; i++)
            {
                PlayerAgent occupant = seats[i].occupant;
                if (occupant != null && occupant.vitals != null) occupant.vitals.ApplyDamage(new DamageInfo((jolt - 12f) * 3f, occupant.transform.position, -normal, DamageSource.Fall));
            }
            ServerWear(wear);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void BangFxRpc(Vector3 point, Vector3 normal, float force)
        {
            Sfx.PlayAt(force > 0.28f ? SfxId.CarCrash : SfxId.ImpactMetal, point, 0.45f + force * 0.55f, Random.Range(0.92f, 1.08f));
            if (CombatLibrary.canRender) ShotFx.Impact(ShotSurface.Metal, point, normal, 20f + force * 60f, null, false);
            Rattle(0.15f + force * 0.7f);
        }

        protected void Rattle(float amount)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.cameraRig == null || local.seat == null || local.seat.vehicle != this) return;
            local.cameraRig.AddShake(amount);
        }

        public float ShieldOccupant(DamageInfo info, float amount)
        {
            bool covered = info.source == DamageSource.Melee || info.source == DamageSource.Boss || info.source == DamageSource.Fire;
            if (!covered || !IsServer) return amount;
            DamageInfo passed = info;
            passed.amount = amount * 0.75f;
            ApplyDamage(passed);
            return amount * 0.25f;
        }
    }
}
