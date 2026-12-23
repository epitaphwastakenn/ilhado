using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleArmament
    {
        const float lockGap = 0.12f;
        const float lockKeep = 1.35f;
        const float farAway = 2000f;
        const float guideGap = 0.06f;
        const float guideHold = 1.5f;

        SoundLoop motor;
        float loadSoundAt;
        ulong locked;
        float lockCheck;
        float lockSince;
        float guideSent;
        float guideAt = -10f;
        int guideStation = -1;
        Vector3 guidePoint;

        public Vector3 viewedPoint { get; private set; }
        public ulong lockedTarget => locked;
        public float lockTime => locked != 0 ? Time.time - lockSince : 0f;

        void LateUpdate()
        {
            if (!IsSpawned) return;
            float step = Time.deltaTime;
            float heading = transform.eulerAngles.y;
            float turned = headingKnown ? Mathf.DeltaAngle(lastHeading, heading) : 0f;
            lastHeading = heading;
            headingKnown = true;
            int seat = localSeat;
            for (int i = 0; i < turrets.Length && i < VehicleAims.slots; i++) Turn(i, seat, turned, step);
            Recoil(step);
            Voices();
        }

        void Turn(int index, int seat, float turned, float step)
        {
            VehicleTurret turret = turrets[index];
            Transform top = turret.yaw != null ? turret.yaw : turret.pitch;
            if (top == null || top.parent == null) return;
            TurretAim state = aims.Value[index];
            float yaw;
            float pitch;
            bool alive = vehicle.isRunnable;
            bool mine = alive && seat >= 0 && seat == turret.seat && vehicle.FreeTurret(index);
            bool steady = mine || state.steady && alive && vehicle.FreeTurret(index);
            if (steady)
            {
                Vector3 direction = mine ? LocalAim(turret, step) : state.direction;
                if (mine) TellAim(index, direction);
                Vector3 local = top.parent.InverseTransformDirection(direction);
                yaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
                pitch = Mathf.Asin(Mathf.Clamp(local.y, -1f, 1f)) * Mathf.Rad2Deg;
                if (turret.isFree) turret.yawNow -= turned;
            }
            else
            {
                yaw = state.steady ? turret.yawNow : state.yaw01;
                pitch = alive ? state.steady ? turret.pitchNow : state.pitch01 : turret.pitchLimits.x;
                vehicle.StowTurret(index, ref yaw, ref pitch);
            }
            float ease = 1f - Mathf.Exp(-13f * step);
            if (turret.yaw != null)
            {
                float goal = turret.isFree ? yaw : Mathf.Clamp(Mathf.DeltaAngle(0f, yaw), turret.yawLimits.x, turret.yawLimits.y);
                float gap = turret.isFree ? Mathf.DeltaAngle(turret.yawNow, goal) : goal - turret.yawNow;
                float move = Mathf.Clamp(gap * ease, -turret.yawSpeed * step, turret.yawSpeed * step);
                turret.yawNow = Mathf.DeltaAngle(0f, turret.yawNow + move);
                turret.yawRate = step > 0f ? Mathf.Lerp(turret.yawRate, move / step, 1f - Mathf.Exp(-18f * step)) : 0f;
                turret.yaw.localRotation = Quaternion.Euler(0f, turret.yawNow, 0f);
            }
            if (turret.pitch == null) return;
            float lift = Mathf.Clamp(pitch, turret.pitchLimits.x, turret.pitchLimits.y);
            turret.pitchNow += Mathf.Clamp((lift - turret.pitchNow) * ease, -turret.pitchSpeed * step, turret.pitchSpeed * step);
            turret.pitch.localRotation = Quaternion.Euler(-turret.pitchNow, 0f, 0f);
        }

        void Voices()
        {
            if (!CombatLibrary.canRender) return;
            if (loadSoundAt > 0f && Time.time >= loadSoundAt)
            {
                loadSoundAt = 0f;
                if (vehicle.isRunnable) Sfx.PlayAt(SfxId.ShellLoad, vehicle.center, 0.9f, Random.Range(0.97f, 1.03f));
            }
            float pace = 0f;
            for (int i = 0; i < turrets.Length; i++)
            {
                if (turrets[i].yaw != null) pace = Mathf.Max(pace, Mathf.Abs(turrets[i].yawRate) / Mathf.Max(1f, turrets[i].yawSpeed));
            }
            bool turning = pace > 0.06f && vehicle.hasPassengers;
            if (motor == null && !turning) return;
            if (motor == null) motor = SoundLoop.Attach(turrets[0].pivot, SfxId.TurretLoop, 30f);
            motor.Set(turning, Mathf.Lerp(0.3f, 0.85f, pace), Mathf.Lerp(0.8f, 1.12f, pace));
        }

        Vector3 LocalAim(VehicleTurret turret, float step)
        {
            PlayerAgent local = Game.localPlayer;
            Quaternion view = Quaternion.Euler(local.motor.pitch, local.motor.yaw, 0f);
            Vector3 forward = view * Vector3.forward;
            Vector3 origin = local.cameraRig != null ? local.cameraRig.transform.position : turret.pivot.position;
            Vector3 pivot = turret.pivot.position;
            float along = Mathf.Max(0f, Vector3.Dot(pivot - origin, forward));
            Vector3 from = origin + forward * along;
            float reach = Reach(from, forward);
            if (turret.reach <= 0f) turret.reach = reach;
            turret.reach = Mathf.Lerp(turret.reach, reach, 1f - Mathf.Exp(-18f * step));
            turret.point = from + forward * turret.reach;
            Vector3 aim = turret.point - pivot;
            VehicleStation station = current;
            if (station != null && station.isTraced && station.gravity > 0f)
            {
                float flight = aim.magnitude / Mathf.Max(20f, station.speed);
                aim.y += 0.5f * 9.81f * station.gravity * flight * flight;
            }
            return aim.sqrMagnitude < nearest * nearest ? forward : aim.normalized;
        }

        float Reach(Vector3 from, Vector3 forward)
        {
            int count = Physics.RaycastNonAlloc(from, forward, rays, aimRange, Layers.shootMask, QueryTriggerInteraction.Ignore);
            float best = aimRange;
            for (int i = 0; i < count; i++)
            {
                Collider part = rays[i].collider;
                if (part == null || rays[i].distance >= best || IsOwn(part)) continue;
                best = rays[i].distance;
            }
            return Mathf.Max(2f, best);
        }

        public bool IsOwn(Collider part)
        {
            if (part.transform.IsChildOf(transform)) return true;
            for (int i = 0; i < vehicle.seats.Length; i++)
            {
                PlayerAgent occupant = vehicle.seats[i].occupant;
                if (occupant != null && part.transform.IsChildOf(occupant.transform)) return true;
            }
            return false;
        }

        void TellAim(int index, Vector3 direction)
        {
            TurretAim next = TurretAim.Toward(direction);
            if (Time.time - aimSent[index] < aimGap || next.Equals(aimTold[index]) && aims.Value[index].steady) return;
            aimSent[index] = Time.time;
            aimTold[index] = next;
            if (IsServer) WriteAim(index, next);
            else AimRpc((byte)index, next);
        }

        [Rpc(SendTo.Server, Delivery = RpcDelivery.Unreliable)]
        void AimRpc(byte index, TurretAim next, RpcParams rpcParams = default)
        {
            PlayerAgent gunner = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (index >= turrets.Length || gunner == null || gunner.seat == null || gunner.seat.vehicle != vehicle || gunner.seat.index != turrets[index].seat) return;
            next.steady = true;
            WriteAim(index, next);
        }

        void WriteAim(int index, TurretAim next)
        {
            VehicleAims all = aims.Value;
            if (all[index].Equals(next)) return;
            all[index] = next;
            aims.Value = all;
        }

        void ReleaseTurrets()
        {
            for (int i = 0; i < turrets.Length && i < VehicleAims.slots; i++)
            {
                if (!aims.Value[i].steady) continue;
                int seat = turrets[i].seat;
                if (seat < vehicle.seats.Length && vehicle.seats[seat].occupant != null) continue;
                WriteAim(i, TurretAim.Of(turrets[i].yawNow, turrets[i].pitchNow, false));
            }
        }

        public void ServerPoint(int turret, float yaw, float pitch)
        {
            if (IsServer && turret < turrets.Length) WriteAim(turret, TurretAim.Of(yaw, pitch, false));
        }

        void Designate(int index, VehicleStation station)
        {
            PlayerAgent local = Game.localPlayer;
            if (local.cameraRig == null) return;
            Vector3 forward = Quaternion.Euler(local.motor.pitch, local.motor.yaw, 0f) * Vector3.forward;
            Vector3 eye = local.cameraRig.transform.position;
            Vector3 from = eye + forward * Mathf.Max(0f, Vector3.Dot(vehicle.center - eye, forward));
            float reach = Far(Reach(from, forward));
            viewedPoint = from + forward * reach;
            if (Time.time - station.lastShot > station.range / station.speed + 2f || Time.time - guideSent < guideGap) return;
            guideSent = Time.time;
            if (IsServer) Guided(index, viewedPoint);
            else GuideRpc((byte)index, viewedPoint);
        }

        static float Far(float reach) => reach >= aimRange ? farAway : reach;

        void Guided(int index, Vector3 point)
        {
            guideStation = index;
            guidePoint = point;
            guideAt = Time.time;
        }

        [Rpc(SendTo.Server, Delivery = RpcDelivery.Unreliable)]
        void GuideRpc(byte index, Vector3 point, RpcParams rpcParams = default)
        {
            PlayerAgent gunner = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (index >= stations.Length || !stations[index].lockByView || !Vehicle.IsFinite(point)) return;
            if (gunner == null || !gunner.isAlive || gunner.seat == null || gunner.seat.vehicle != vehicle || gunner.seat.index != stations[index].seat) return;
            Guided(index, point);
        }

        public Vector3 ServerLaser(int station)
        {
            VehicleStation held = stations[station];
            if (held.lockByView && guideStation == station && Time.time - guideAt < guideHold) return guidePoint;
            Transform eye = held.turret >= 0 ? turrets[held.turret].pivot : held.muzzles.Length > 0 ? held.muzzles[0] : transform;
            Vector3 forward = held.turret >= 0 && aims.Value[held.turret].steady ? aims.Value[held.turret].direction : eye.forward;
            return eye.position + forward * Far(Reach(eye.position, forward));
        }

        void SeekLock(VehicleStation station)
        {
            if (station.lockAngle <= 0f)
            {
                locked = 0;
                return;
            }
            if (Time.time < lockCheck) return;
            lockCheck = Time.time + lockGap;
            PlayerAgent local = Game.localPlayer;
            Vector3 origin = station.muzzles.Length > 0 ? station.muzzles[0].position : vehicle.center;
            Vector3 forward = station.turret >= 0 || station.lockByView ? Quaternion.Euler(local.motor.pitch, local.motor.yaw, 0f) * Vector3.forward : station.muzzles.Length > 0 ? station.muzzles[0].forward : transform.forward;
            ulong best = 0;
            float score = station.lockAngle;
            IReadOnlyList<Vehicle> vehicles = Vehicle.all;
            for (int i = 0; i < vehicles.Count; i++)
            {
                Vehicle other = vehicles[i];
                if (other == null || other == vehicle || !other.IsSpawned || !other.isRunnable || !other.hasPassengers || Friendly(other, local)) continue;
                Weigh(other.NetworkObjectId, other.center, origin, forward, station, ref best, ref score);
            }
            IReadOnlyList<BossBase> bosses = BossBase.all;
            for (int i = 0; i < bosses.Count; i++)
            {
                BossBase boss = bosses[i];
                if (boss != null && boss.IsSpawned && boss.isAlive) Weigh(boss.NetworkObjectId, boss.center, origin, forward, station, ref best, ref score);
            }
            if (best == locked) return;
            locked = best;
            lockSince = Time.time;
            if (best != 0) Sfx.Play(SfxId.C4Beep, 0.6f, 1.5f);
        }

        void Weigh(
            ulong id,
            Vector3 center,
            Vector3 origin,
            Vector3 forward,
            VehicleStation station,
            ref ulong best,
            ref float score
        )
        {
            Vector3 way = center - origin;
            float distance = way.magnitude;
            if (distance < 12f || distance > station.range) return;
            float angle = Vector3.Angle(forward, way) / (id == locked ? lockKeep : 1f);
            if (angle >= score || Physics.Linecast(origin, center, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) return;
            best = id;
            score = angle;
        }

        static bool Friendly(Vehicle other, PlayerAgent local)
        {
            for (int i = 0; i < other.seats.Length; i++)
            {
                PlayerAgent occupant = other.seats[i].occupant;
                if (occupant != null && !DamageSystem.PlayersHostile(local, occupant)) return true;
            }
            return false;
        }

        public static bool TargetCenter(ulong id, out Vector3 center, out Vector3 moving)
        {
            center = Vector3.zero;
            moving = Vector3.zero;
            NetworkManager network = NetworkManager.Singleton;
            if (id == 0 || network == null || network.SpawnManager == null || !network.SpawnManager.SpawnedObjects.TryGetValue(id, out NetworkObject found) || found == null) return false;
            if (found.TryGetComponent(out Vehicle other))
            {
                center = other.center;
                moving = other.velocity;
                return other.isRunnable;
            }
            BossBase boss = found.GetComponentInChildren<BossBase>();
            if (boss == null || !boss.isAlive) return false;
            center = boss.center;
            return true;
        }

        public bool PredictBomb(VehicleStation station, out Vector3 point)
        {
            Vector3 position = station.muzzles.Length > 0 ? station.muzzles[0].position : vehicle.center;
            Vector3 moving = vehicle.velocity;
            point = position;
            const float slice = 0.25f;
            for (int i = 0; i < 48; i++)
            {
                Vector3 next = position + moving * slice + Vector3.down * (0.5f * 9.81f * station.gravity * slice * slice);
                moving += Vector3.down * (9.81f * station.gravity * slice);
                if (Physics.Linecast(position, next, out RaycastHit hit, Layers.groundMask, QueryTriggerInteraction.Ignore))
                {
                    point = hit.point;
                    return true;
                }
                position = next;
                if (Game.terrain == null || position.y > Game.terrain.seaLevel) continue;
                point = position;
                return true;
            }
            return false;
        }
    }
}
