using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        const float runSpeed = 4f;
        const float tossFrom = 6f;
        const float strikeGap = 0.6f;
        const float leaverSpare = 2f;
        const float bangGap = 0.25f;
        const float ramGap = 0.7f;
        const int victimMask = Layers.playerMask | Layers.enemyMask | Layers.bossMask;

        public float runDamage = 12f;
        public float ramWeight = 1f;

        static readonly Collider[] victims = new Collider[96];
        static readonly List<Component> forgotten = new List<Component>();
        readonly Dictionary<Component, float> struck = new Dictionary<Component, float>();
        float nextSweep;
        float nextBang;
        Vehicle rammed;
        float rammedUntil;

        protected virtual Bounds runShape => shape;

        void RunOver()
        {
            if (speed < runSpeed || Time.time < nextSweep) return;
            nextSweep = Time.time + 0.06f;
            Vector3 ahead = velocity / speed;
            Bounds form = runShape;
            Vector3 middle = transform.TransformPoint(form.center) + ahead * 0.3f;
            Vector3 half = form.extents + new Vector3(0.12f, 0f, 0.12f);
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
                if (player != null && player.motor != null && player.motor.isTossed) continue;
                if (player != null && Spares(player)) continue;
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

        protected virtual bool Spares(PlayerAgent player) => false;

        protected virtual bool RamsBoss(BossBase boss, Vector3 point, Vector3 ahead) => false;

        void Strike(IDamageable damageable, Component target, PlayerAgent player, Collider part, Vector3 ahead)
        {
            struck[target] = Time.time;
            float amount = (speed - runSpeed) * runDamage * ramWeight;
            BossBase boss = target.GetComponentInParent<BossBase>();
            Enemy enemy = target.GetComponentInParent<Enemy>();
            if (enemy != null && enemy.isTossed) return;
            Vector3 point = part.bounds.ClosestPoint(center);
            if (boss != null && RamsBoss(boss, point, ahead)) return;
            if (boss != null) amount = Mathf.Min(amount * 0.4f, 60f);
            else if (enemy != null) amount = Mathf.Min(amount * 0.35f, (enemy.health.Value - 1f) * 0.5f);
            else if (player != null && player.vitals != null) amount = Mathf.Min(6f + speed * 0.9f, (player.vitals.health.Value - 1f) * 0.5f);
            var info = new DamageInfo(amount, point, ahead, DamageSource.Vehicle);
            PlayerAgent pilot = driver;
            if (pilot != null) info = info.WithAttacker(AttackerKind.Player, pilot.OwnerClientId, 0);
            if (player != null && player == pilot) return;
            DamageSystem.Apply(damageable, info);
            Vector3 side = Vector3.ProjectOnPlane(part.bounds.center - center, Vector3.up).normalized;
            Vector3 launch = LaunchVelocity((ahead + side * 0.3f).normalized, speed);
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
                if (!dead && (speed < tossFrom || !enemy.ServerToss(launch))) enemy.Shove(ahead * Mathf.Min(speed * 0.8f, 12f) + Vector3.up * 2f);
                if (!dead && enemy.isTossed) keep = 0.94f;
                ServerWear(dead || enemy.isTossed ? 1.5f : 4f);
            }
            else if (player != null && player.motor != null)
            {
                if (speed < tossFrom) player.motor.AddImpulse((ahead + side * 0.35f).normalized * (speed * 0.8f) + Vector3.up * 2.5f);
                else player.motor.ServerToss(launch);
                keep = 0.95f;
            }
            StrikeRpc(point, Mathf.Clamp01(speed / 18f), keep);
        }

        public static Vector3 LaunchVelocity(Vector3 way, float pace)
        {
            Vector3 flat = Vector3.ProjectOnPlane(way, Vector3.up).normalized;
            pace = Mathf.Clamp(pace, 0f, 32f);
            return flat * (4f + pace * 1.05f) + Vector3.up * (7f + pace * 0.6f);
        }

        internal virtual void SpareLeaver(PlayerAgent leaver)
        {
            if (IsServer && leaver != null && leaver.vitals != null) struck[leaver.vitals] = Time.time + leaverSpare - strikeGap;
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void StrikeRpc(Vector3 point, float force, float keep)
        {
            Sfx.PlayAt(SfxId.PunchHit, point, 0.55f + force * 0.45f, Random.Range(0.55f, 0.7f));
            Rattle(0.12f + force * 0.28f);
            if (simulates && !body.isKinematic && keep < 1f) body.linearVelocity *= keep;
        }

        void OnCollisionEnter(Collision contact) => Bang(contact);

        protected bool Loud(float jolt) => jolt >= 2.2f && (Time.time >= nextBang || jolt >= lastJolt + 1.5f);

        protected virtual void Bang(Collision contact)
        {
            if (!simulates || body.isKinematic || contact.contactCount == 0) return;
            ContactPoint touch = contact.GetContact(0);
            Vehicle other = contact.collider.GetComponentInParent<Vehicle>();
            float jolt = Jolt(contact, touch, other);
            if (!crashExplodes)
            {
                BeginImpact(touch, other, jolt);
                return;
            }
            if (!Loud(jolt)) return;
            nextBang = Time.time + bangGap;
            lastJolt = jolt;
            ulong otherId = other != null && other.IsSpawned ? other.NetworkObjectId : 0;
            BangRpc(jolt, touch.point, touch.normal, otherId);
        }

        [Rpc(SendTo.Server)]
        void BangRpc(float jolt, Vector3 point, Vector3 normal, ulong otherId, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || float.IsNaN(jolt) || !IsFinite(point) || !IsFinite(normal)) return;
            jolt = Mathf.Clamp(jolt, 0f, 40f);
            if (Hung(jolt)) jolt = Mathf.Min(jolt * towJolt, crashSpeed * 0.9f);
            if ((point - center).sqrMagnitude > 100f) point = center;
            Vehicle other = null;
            if (otherId != 0 && NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(otherId, out NetworkObject found)) found.TryGetComponent(out other);
            if (other == this) other = null;
            if (HangsWith(other)) return;
            BangFxRpc(point, normal, Mathf.Clamp01(jolt / 16f));
            if (other != null && !crashExplodes && SettledWith(other)) return;
            bool spared = isWhirlSpared;
            if (other != null) jolt = ServerRam(other, jolt, point, normal);
            float wear = CrashWear(jolt);
            if (jolt > gentleSpeed) Debug.Log($"[Batida] {kind} a {jolt:0.0} m/s em {point:0}: perde {wear:0}");
            if (spared) wear = Mathf.Min(wear, maxHealth * (hasPassengers ? whirlDrivenScars : whirlScars));
            if (crashExplodes && !spared && (jolt >= crashSpeed || wear >= health.Value))
            {
                ServerCrash();
                return;
            }
            HurtOccupants(jolt, normal, spared ? whirlMercy : 0f);
            ServerWear(wear);
        }

        bool SettledWith(Vehicle other) => rammed == other && Time.time < rammedUntil;

        float ServerRam(Vehicle other, float jolt, Vector3 point, Vector3 normal)
        {
            rammed = other;
            other.rammed = this;
            rammedUntil = other.rammedUntil = Time.time + ramGap;
            float mine = Mathf.Max(1f, body.mass);
            float theirs = Mathf.Max(1f, other.body.mass);
            bool together = other.OwnerClientId == OwnerClientId && !other.isParked;
            float passed = Mathf.Min(together ? jolt * mine / theirs : jolt * mine / (mine + theirs), 26f);
            other.AddPush(Vector3.ProjectOnPlane(other.center - center, Vector3.up).normalized * (jolt * mine * 0.85f), point);
            other.HurtOccupants(passed, -normal);
            other.ServerWear(other.CrashWear(passed) * 0.8f);
            return together || crashExplodes ? jolt : jolt * theirs / (mine + theirs);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void BangFxRpc(Vector3 point, Vector3 normal, float force)
        {
            bool boat = this is VehicleBoat;
            if (boat) Sfx.PlayAt(SfxId.HullBump, point, 0.5f + force * 0.5f, Random.Range(0.92f, 1.08f));
            if (!boat || force > 0.5f) Sfx.PlayAt(force > 0.28f ? SfxId.CarCrash : SfxId.ImpactMetal, point, 0.45f + force * 0.55f, Random.Range(0.92f, 1.08f));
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
            if (Shelters(info))
            {
                if (info.source != DamageSource.Melee && info.source != DamageSource.Boss) return 0f;
                ApplyDamage(info);
                return 0f;
            }
            bool covered = info.source == DamageSource.Melee || info.source == DamageSource.Boss || info.source == DamageSource.Fire;
            if (!covered || !IsServer) return amount;
            DamageInfo passed = info;
            passed.amount = amount * 0.75f;
            ApplyDamage(passed);
            return amount * 0.25f;
        }
    }
}
