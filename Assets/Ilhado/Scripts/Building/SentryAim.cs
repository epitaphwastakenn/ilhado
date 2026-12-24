using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class Sentry
    {
        const float seekInterval = 0.18f;
        const float longRest = 2f;
        const float memory = 1.1f;
        const float warnSeconds = 0.75f;
        const float quietSeconds = 5f;
        const float pitchDown = 50f;
        const float pitchUp = 52f;
        const float droop = 34f;
        const float scanAngle = 42f;
        const float calmSight = 12f;
        const int sightMask = Layers.defaultMask | Layers.worldMask | Layers.structureMask | Layers.vehicleHullMask;

        static readonly RaycastHit[] sightHits = new RaycastHit[16];

        Component target;
        IDamageable targetLife;
        Vector3 targetPoint;
        Vector3 targetVelocity;
        float seenTime = -100f;
        float lastFight = -100f;
        float nextSeek;
        float readyTime;
        float nextAimShare;
        float yaw;
        float pitch;
        float turnRate;
        float seed;

        public Component currentTarget => target;
        public float yawNow => yaw;
        public float pitchNow => pitch;

        public static float SightOf(ItemDefinition item, WeaponDefinition weapon)
        {
            if (weapon == null) return 0f;
            if (weapon.action == WeaponAction.Stream) return weapon.range * 0.92f;
            float reach = ClassSight(weapon.weaponClass);
            if (weapon.action == WeaponAction.Rocket) reach = 38f;
            if (weapon.action == WeaponAction.Beam) reach = 40f;
            byte sight = Attachments.Code(weapon.fitted, AttachSlot.Sight);
            if (sight == Attachments.holo) reach *= 1.1f;
            else if (sight == Attachments.doubleSight) reach *= 1.2f;
            else if (sight == Attachments.scope) reach *= 1.35f;
            else if (sight == Attachments.factoryRemoved) reach *= 0.75f;
            return Mathf.Min(reach, weapon.range);
        }

        static float ClassSight(WeaponClass weaponClass)
        {
            switch (weaponClass)
            {
                case WeaponClass.Pistol: return 22f;
                case WeaponClass.Smg: return 25f;
                case WeaponClass.Shotgun: return 16f;
                case WeaponClass.Sniper: return 48f;
                case WeaponClass.Lmg: return 36f;
                case WeaponClass.Bow: return 32f;
                default: return 33f;
            }
        }

        void Forget()
        {
            target = null;
            targetLife = null;
        }

        void Seek()
        {
            if (Time.time < nextSeek) return;
            nextSeek = Time.time + seekInterval + (Time.time - nextSeek > longRest ? Mathf.Repeat(seed, 1f) * seekInterval : 0f);
            DamageSystem.SyncPhysics();
            float sight = SightOf(gunItem, gun);
            Component best = null;
            Vector3 bestPoint = Vector3.zero;
            float bestScore = float.MaxValue;
            Vector3 from = pivot;
            if (Game.enemies != null)
            {
                IReadOnlyList<Enemy> creatures = Game.enemies.active;
                for (int i = 0; i < creatures.Count; i++)
                {
                    Enemy enemy = creatures[i];
                    if (!Defenses.Prey(enemy) || enemy.isDismissed || enemy.aggroRange <= 0f) continue;
                    float limit = enemy.target != null || enemy == target ? sight : Mathf.Max(sight * 0.65f, Mathf.Min(sight, calmSight));
                    Weigh(enemy, enemy.center, enemy.transform.position + Vector3.up * (enemy.height * 0.88f), limit, 0f, from, ref best, ref bestPoint, ref bestScore);
                }
            }
            IReadOnlyList<BossBase> bosses = BossBase.all;
            for (int i = 0; i < bosses.Count; i++)
            {
                BossBase boss = bosses[i];
                if (Defenses.Prey(boss)) Weigh(boss, boss.center, boss.transform.position + Vector3.up * (boss.height * 0.8f), sight + boss.radius, -boss.radius, from, ref best, ref bestPoint, ref bestScore);
            }
            MoleSystem drills = MoleSystem.instance;
            for (int i = 0; drills != null && i < drills.visible.Count; i++)
            {
                MoleBody drill = drills.visible[i].body;
                if (drill != null && drill.isAlive && Defenses.Prey(drill, piece)) Weigh(drill, drill.center, drill.center + Vector3.up * 1.2f, sight + MoleRig.radius, -9f, from, ref best, ref bestPoint, ref bestScore);
            }
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (Defenses.Hostile(piece, player) && (player.vitals == null || !player.vitals.isProtected)) Weigh(player, Vector3.Lerp(player.transform.position, player.eyePosition, 0.7f), player.eyePosition, sight, -4f, from, ref best, ref bestPoint, ref bestScore);
            }
            if (best != null)
            {
                bool fresh = best != target;
                target = best;
                targetLife = best as IDamageable ?? best.GetComponent<IDamageable>();
                targetPoint = bestPoint;
                seenTime = Time.time;
                if (!fresh) return;
                bool rested = Time.time - lastFight > quietSeconds;
                readyTime = Time.time + (rested ? warnSeconds : 0.12f);
                lastFight = Time.time;
                if (rested) WarnRpc();
                return;
            }
            if (target != null && Time.time - seenTime > memory) Forget();
        }

        void Weigh(
            Component candidate,
            Vector3 middle,
            Vector3 top,
            float limit,
            float bonus,
            Vector3 from,
            ref Component best,
            ref Vector3 bestPoint,
            ref float bestScore
        )
        {
            Vector3 offset = middle - from;
            float distance = offset.magnitude;
            if (distance > limit || distance < 0.3f) return;
            float score = distance + bonus - (candidate == target ? 5f : 0f);
            if (score >= bestScore || !WithinSwing(offset)) return;
            if (Sees(from, middle, candidate)) bestPoint = middle;
            else if (Sees(from, top, candidate)) bestPoint = top;
            else return;
            bestScore = score;
            best = candidate;
        }

        bool WithinSwing(Vector3 offset)
        {
            float lift = Mathf.Atan2(offset.y, new Vector2(offset.x, offset.z).magnitude) * Mathf.Rad2Deg;
            return lift < pitchUp + 4f && lift > -pitchDown - 4f;
        }

        bool Sees(Vector3 from, Vector3 to, Component candidate)
        {
            Vector3 line = to - from;
            float length = line.magnitude;
            int count = Physics.RaycastNonAlloc(from, line / length, sightHits, length - 0.05f, sightMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Transform block = sightHits[i].collider.transform;
                if (!block.IsChildOf(transform) && !block.IsChildOf(candidate.transform) && !Vehicle.Carries(sightHits[i].collider, candidate.transform)) return false;
            }
            return true;
        }

        Vector3 Lead()
        {
            Vector3 point = targetPoint;
            Vector3 speed = Vector3.zero;
            switch (target)
            {
                case Enemy enemy:
                    point += enemy.center - targetCenter;
                    speed = enemy.velocity;
                    break;
                case BossBase boss:
                    point += boss.center - targetCenter;
                    speed = boss.velocity;
                    break;
                case MoleBody drill:
                    point += drill.center - targetCenter;
                    speed = drill.velocity;
                    break;
                case PlayerAgent player:
                    point += player.eyePosition - targetCenter;
                    speed = player.motor != null ? player.motor.velocity : Vector3.zero;
                    break;
            }
            if (gun.hitscan || gun.projectileSpeed < 1f) return point;
            targetVelocity = Vector3.Lerp(targetVelocity, speed, 0.25f);
            float flight = Vector3.Distance(pivot, point) / gun.projectileSpeed;
            float fall = gun.isEnergy || gun.action == WeaponAction.Stream ? 0f : 0.5f * 9.81f * gun.projectileGravity * flight * flight;
            return point + targetVelocity * flight + Vector3.up * fall;
        }

        Vector3 targetCenter;

        void NoteCenter()
        {
            if (Time.time > seenTime) return;
            switch (target)
            {
                case Enemy enemy: targetCenter = enemy.center; break;
                case BossBase boss: targetCenter = boss.center; break;
                case MoleBody drill: targetCenter = drill.center; break;
                case PlayerAgent player: targetCenter = player.eyePosition; break;
            }
        }

        void Angles(Vector3 point, out float wantedYaw, out float wantedPitch)
        {
            Vector3 local = Quaternion.Inverse(transform.rotation) * (point - pivot);
            wantedYaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
            wantedPitch = Mathf.Clamp(-Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg, -pitchUp, pitchDown);
        }

        void Rest(SentryState now, out float wantedYaw, out float wantedPitch)
        {
            wantedYaw = 0f;
            wantedPitch = now == SentryState.Off || now == SentryState.NoPower ? droop : 0f;
            if (now != SentryState.Watching) return;
            float clock = NetworkManager != null ? (float)(NetworkManager.ServerTime.Time % 3600.0) : Time.time;
            float wave = Mathf.Sin(clock * 0.62f + seed);
            wantedYaw = Mathf.Sign(wave) * Mathf.SmoothStep(0f, 1f, Mathf.Abs(wave) * 1.25f) * scanAngle;
            wantedPitch = 2f;
        }

        void Pose(float dt)
        {
            bool tracking = IsServer ? target != null && isUsable && enabledByOwner.Value : state >= SentryState.Alert;
            float wantedYaw;
            float wantedPitch;
            if (!tracking) Rest(IsServer ? Condition() : state, out wantedYaw, out wantedPitch);
            else if (IsServer)
            {
                NoteCenter();
                Angles(Lead(), out wantedYaw, out wantedPitch);
            }
            else Unpack(aim.Value, out wantedYaw, out wantedPitch);
            float before = yaw;
            float top = tracking ? 260f : 48f;
            if (tracking && !IsServer)
            {
                float blend = 1f - Mathf.Exp(-16f * dt);
                yaw = Mathf.LerpAngle(yaw, wantedYaw, blend);
                pitch = Mathf.Lerp(pitch, wantedPitch, blend);
            }
            else
            {
                float gap = Mathf.Abs(Mathf.DeltaAngle(yaw, wantedYaw));
                yaw = Mathf.MoveTowardsAngle(yaw, wantedYaw, Mathf.Clamp(gap * 9f, tracking ? 14f : 4f, top) * dt);
                pitch = Mathf.MoveTowards(pitch, wantedPitch, Mathf.Clamp(Mathf.Abs(pitch - wantedPitch) * 9f, 6f, tracking ? 200f : 70f) * dt);
            }
            turnRate = dt > 0f ? Mathf.Lerp(turnRate, Mathf.Abs(Mathf.DeltaAngle(before, yaw)) / dt, 0.3f) : 0f;
            ApplyPose();
            if (!IsServer || !tracking || Time.time < nextAimShare) return;
            uint packed = Pack(yaw, pitch);
            if (packed == aim.Value) return;
            nextAimShare = Time.time + 0.06f;
            aim.Value = packed;
        }

        void ApplyPose()
        {
            if (yawPart != null) yawPart.localRotation = Quaternion.Euler(0f, yaw, 0f);
            if (pitchPart != null) pitchPart.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        void SnapPose()
        {
            if (state >= SentryState.Alert) Unpack(aim.Value, out yaw, out pitch);
            else Rest(state, out yaw, out pitch);
            ApplyPose();
        }

        static uint Pack(float yaw, float pitch) => (uint)Mathf.RoundToInt(Mathf.Repeat(yaw, 360f) * 100f) << 16 | (uint)Mathf.RoundToInt((pitch + 90f) * 100f);

        static void Unpack(uint packed, out float yaw, out float pitch)
        {
            yaw = (packed >> 16) * 0.01f;
            pitch = (packed & 0xFFFF) * 0.01f - 90f;
        }

        bool OnTarget()
        {
            if (target == null) return false;
            Angles(Lead(), out float wantedYaw, out float wantedPitch);
            float tolerance = gun.action == WeaponAction.Stream ? 9f : gun.weaponClass == WeaponClass.Shotgun ? 4f : 1.8f;
            return Mathf.Abs(Mathf.DeltaAngle(yaw, wantedYaw)) < tolerance && Mathf.Abs(pitch - wantedPitch) < tolerance;
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void WarnRpc() => Sfx.PlayAt(SfxId.SentryAlert, pivot, 0.95f, 1f);
    }
}
