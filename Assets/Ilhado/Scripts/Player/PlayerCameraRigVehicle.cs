using UnityEngine;

namespace Ilhado
{
    public partial class PlayerCameraRig
    {
        const string chaseKey = "Ilhado.VehicleChase";

        public float vehicleFovKick = 13f;
        public float vehicleReturnSpeed = 4.5f;

        bool riding;
        bool? sessionChase;
        float rideRoom = 1f;
        float rideHeight;
        float rideHeightVelocity;
        float rideKick;
        float rideTime;
        Vector3 rideSway;
        Vector3 rideVelocity;
        Quaternion rideRotation = Quaternion.identity;

        public bool ridesInChase => sessionChase ?? (SaveFolders.isAutopilot || PlayerPrefs.GetInt(chaseKey, 1) != 0);

        PlayerSeat ridingSeat => agent != null && agent.seat != null && agent.seat.isSeated ? agent.seat : null;

        bool ToggleVehicleView()
        {
            if (!riding) return ridingSeat != null;
            chosenThirdPerson = !chosenThirdPerson;
            if (SaveFolders.isAutopilot) sessionChase = chosenThirdPerson;
            else PlayerPrefs.SetInt(chaseKey, chosenThirdPerson ? 1 : 0);
            rideRoom = 1f;
            firstPersonKnown = false;
            return true;
        }

        bool VehicleAim(out Ray ray)
        {
            ray = default;
            if (!riding || !isActive || !isThirdPerson) return false;
            Vector3 forward = transform.rotation * Vector3.forward;
            float along = Vector3.Dot(EyePosition(false) - transform.position, forward);
            ray = new Ray(transform.position + forward * Mathf.Max(0f, along), forward);
            return true;
        }

        void BeginRide(Vehicle vehicle)
        {
            riding = true;
            rideTime = 0f;
            rideRoom = 1f;
            rideKick = 0f;
            rideSway = Vector3.zero;
            rideVelocity = vehicle.velocity;
            rideHeight = ChasePoint(vehicle).y;
            rideHeightVelocity = 0f;
            chosenThirdPerson = ridesInChase;
            firstPersonKnown = false;
        }

        void EndRide()
        {
            riding = false;
            chosenThirdPerson = GameSettings.thirdPerson;
            firstPersonKnown = false;
            if (agent.model != null) agent.model.SetHeadless(false);
            Snap();
        }

        static Vector3 ChasePoint(Vehicle vehicle) => vehicle.chaseAnchor != null ? vehicle.chaseAnchor.position : vehicle.transform.position + Vector3.up * vehicle.chaseHeight;

        bool VehicleView(float dt)
        {
            PlayerSeat seat = ridingSeat;
            if (seat == null || !IsAlive())
            {
                if (riding) EndRide();
                return false;
            }
            Vehicle vehicle = seat.vehicle;
            if (!riding) BeginRide(vehicle);
            rideTime += dt;
            trauma = Mathf.Max(0f, trauma - shakeDecay * dt);
            deathStart = -1f;
            isDeathCamera = false;
            dipOffset = 0f;
            dipVelocity = 0f;
            UpdateScopeSlide(dt, seat.canShoot);
            Quaternion view = ViewRotation();
            bool armed = seat.canShoot;
            float roll = 0f;
            bool hideBody = false;
            bool headless = false;
            bool showViewModel = false;
            Vector3 position;
            Quaternion rotation;
            if (isThirdPerson)
            {
                position = ChasePosition(vehicle, view, dt);
                rotation = view;
                if (scopeEase > 0f)
                {
                    CockpitPose(seat, vehicle, view, dt, out Vector3 eye, out Quaternion sight, out roll);
                    position = Vector3.Lerp(position, eye, scopeEase);
                    rotation = Quaternion.Slerp(rotation, sight, scopeEase);
                    hideBody = Vector3.Distance(position, eye) < minimumThirdPersonDistance;
                }
            }
            else
            {
                CockpitPose(seat, vehicle, view, dt, out position, out rotation, out roll);
                hideBody = armed && agent.weapon != null && agent.weapon.heldItem != null;
                showViewModel = hideBody;
                headless = !hideBody;
            }
            if (isThirdPerson && vehicle.enclosed) hideBody = true;
            if (GunnerView(seat, view, dt, ref position, ref rotation))
            {
                hideBody = true;
                headless = false;
                showViewModel = false;
            }
            transform.SetPositionAndRotation(position, rotation);
            if (worldCamera != null)
            {
                worldCamera.transform.localRotation = ShakeRotation(roll);
                UpdateFov(dt, true);
                float pace = Mathf.Clamp01(vehicle.speed / Mathf.Max(1f, vehicle.topSpeed));
                float aim = armed && agent.weapon != null ? agent.weapon.aimBlend : 0f;
                rideKick = Mathf.Lerp(rideKick, vehicleFovKick * pace * pace * (1f - aim) * (isThirdPerson ? 1f : 0.6f), 1f - Mathf.Exp(-4f * dt));
                worldCamera.fieldOfView = Mathf.Clamp(GunnerFov(worldCamera.fieldOfView + rideKick), 4f, 130f);
            }
            SetViewModelVisible(showViewModel);
            if (agent.model != null) agent.model.SetHeadless(headless);
            SetBodyHidden(hideBody);
            return true;
        }

        Vector3 ChasePosition(Vehicle vehicle, Quaternion view, float dt)
        {
            Vector3 pivot = ChasePoint(vehicle) + Vector3.up * GunnerRise();
            rideHeight = Mathf.SmoothDamp(rideHeight, pivot.y, ref rideHeightVelocity, 0.07f, 200f, Mathf.Max(0.0001f, dt));
            rideHeight = Mathf.Clamp(rideHeight, pivot.y - 0.5f, pivot.y + 0.5f);
            pivot.y = rideHeight;
            float aim = agent.weapon != null && ridingSeat.canShoot ? agent.weapon.aimBlend : 0f;
            float pace = Mathf.Clamp01(vehicle.speed / Mathf.Max(1f, vehicle.topSpeed));
            float distance = vehicle.chaseDistance * Mathf.Lerp(1f, 1.16f, pace) * Mathf.Lerp(1f, 0.55f, aim);
            Vector3 offset = view * new Vector3(aim * 0.7f, 0f, -distance) + Vector3.up * (vehicle.chaseDistance * 0.07f);
            float length = offset.magnitude;
            Vector3 direction = offset / Mathf.Max(0.001f, length);
            float room = Mathf.Clamp01((ChaseRoom(pivot, direction, length) - collisionMargin) / length);
            rideRoom = room < rideRoom ? Mathf.Lerp(rideRoom, room, 1f - Mathf.Exp(-22f * dt)) : Mathf.MoveTowards(rideRoom, room, vehicleReturnSpeed * dt / length);
            Vector3 position = pivot + direction * (length * Mathf.Max(0.12f, Mathf.Min(rideRoom, room + 0.12f)));
            if (WaterSurface.isReady) position.y = Mathf.Max(position.y, WaterSurface.HeightAt(position) + cameraClearanceAbove);
            return position;
        }

        const float cameraClearanceAbove = 0.35f;

        float ChaseRoom(Vector3 pivot, Vector3 direction, float length)
        {
            int count = Physics.SphereCastNonAlloc(pivot, collisionRadius, direction, hits, length, Layers.cameraBlockMask, QueryTriggerInteraction.Ignore);
            float nearest = length + collisionMargin;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].distance >= nearest || hits[i].collider == null) continue;
                if (hits[i].distance <= 0f || hits[i].collider.GetComponentInParent<ResourceNode>() != null) continue;
                nearest = hits[i].distance;
            }
            return nearest;
        }

        void CockpitPose(
            PlayerSeat seat,
            Vehicle vehicle,
            Quaternion view,
            float dt,
            out Vector3 position,
            out Quaternion rotation,
            out float roll
        )
        {
            Vector3 change = dt > 0f ? (vehicle.velocity - rideVelocity) / dt : Vector3.zero;
            rideVelocity = vehicle.velocity;
            Vector3 pull = Vector3.ClampMagnitude(Quaternion.Inverse(vehicle.transform.rotation) * change, 18f);
            rideSway = Vector3.Lerp(rideSway, new Vector3(-pull.x * 0.0022f, 0f, -pull.z * 0.0026f), 1f - Mathf.Exp(-5f * dt));
            position = seat.EyePoint() + vehicle.transform.rotation * rideSway;
            Quaternion hull = vehicle.transform.rotation;
            Quaternion level = Quaternion.Euler(0f, hull.eulerAngles.y, 0f);
            Quaternion tilt = hull * Quaternion.Inverse(level);
            float steady = seat.canShoot && agent.weapon != null ? Mathf.Max(scopeEase, Mathf.Clamp01(agent.weapon.aimBlend)) : 0f;
            rotation = Quaternion.Slerp(Quaternion.identity, tilt, 0.7f * (1f - steady)) * view;
            vehicle.CockpitView(view, ref rotation);
            roll = 0f;
        }
    }
}
