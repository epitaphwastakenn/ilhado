using UnityEngine;

namespace Ilhado
{
    public partial class PlayerCameraRig
    {
        const float sightSpeed = 6.5f;
        const float turretRise = 1.5f;

        float gunSight;
        float gunZoom;
        float gunFov = 24f;

        public float gunnerLook => Mathf.Lerp(1f, Mathf.Clamp(gunFov / 60f, 0.12f, 1f), gunZoom);
        public float gunnerZoom => gunZoom;

        bool GunnerView(PlayerSeat seat, Quaternion view, float dt, ref Vector3 position, ref Quaternion rotation)
        {
            VehicleArmament arms = seat.vehicle.armament;
            VehicleTurret turret = arms != null ? arms.TurretOf(seat.index) : null;
            bool sighted = turret != null && turret.sight != null && seat.vehicle.isRunnable;
            bool aiming = sighted && GameInput.aimHeld;
            gunSight = Mathf.MoveTowards(gunSight, sighted && (aiming || !isThirdPerson) ? 1f : 0f, dt * sightSpeed);
            gunZoom = Mathf.MoveTowards(gunZoom, aiming ? 1f : 0f, dt * sightSpeed);
            if (!sighted) return false;
            gunFov = turret.zoomFov;
            if (gunSight <= 0f) return false;
            float ease = isThirdPerson ? gunSight * gunSight * (3f - 2f * gunSight) : 1f;
            position = Vector3.Lerp(position, turret.sight.position + seat.vehicle.transform.up * (seat.vehicle.SightLift(seat.index) * gunZoom), ease);
            rotation = Quaternion.Slerp(rotation, view, ease);
            return ease > 0.6f;
        }

        float GunnerRise()
        {
            PlayerSeat seat = ridingSeat;
            VehicleArmament arms = seat != null ? seat.vehicle.armament : null;
            VehicleTurret turret = arms != null ? arms.TurretOf(seat.index) : null;
            return turret != null && turret.sight != null ? turretRise : 0f;
        }

        float GunnerFov(float normal) => gunZoom <= 0f ? normal : Mathf.Lerp(normal, gunFov, gunZoom * gunZoom * (3f - 2f * gunZoom));
    }
}
