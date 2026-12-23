using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class VehicleForgeArms
    {
        public static VehicleArmament Arm(this VehicleForge forge, VehicleTurret[] turrets, params VehicleStation[] stations)
        {
            var arms = forge.root.AddComponent<VehicleArmament>();
            arms.vehicle = forge.vehicle;
            arms.rocker = forge.body;
            arms.turrets = turrets;
            arms.stations = stations;
            forge.vehicle.armament = arms;
            return arms;
        }

        public static VehicleTurret Turret(
            this VehicleForge forge,
            string yawPart,
            string pitchPart,
            int seat,
            Vector2 yawLimits,
            Vector2 pitchLimits,
            float yawSpeed,
            float pitchSpeed,
            Dictionary<Swatch, Swatch>[] swaps = null
        )
        {
            Transform yaw = yawPart != null ? forge.Tinted(yawPart, null, swaps) : null;
            Transform pitch = pitchPart != null ? forge.Tinted(pitchPart, yaw, swaps) : null;
            return new VehicleTurret { seat = seat, yaw = yaw, pitch = pitch, yawLimits = yawLimits, pitchLimits = pitchLimits, yawSpeed = yawSpeed, pitchSpeed = pitchSpeed };
        }

        public static Transform Tinted(this VehicleForge forge, string part, Transform parent = null, Dictionary<Swatch, Swatch>[] swaps = null)
        {
            Swatch[] paints = forge.vehicle.paints;
            if (paints.Length == 0) return forge.Part(part, parent);
            return swaps != null ? forge.Painted(part, paints, swaps, parent) : forge.Painted(part, paints, parent);
        }

        public static void Ride(this VehicleSeat seat, Transform carrier)
        {
            seat.anchor.SetParent(carrier, true);
            seat.footLeft.SetParent(carrier, true);
            seat.footRight.SetParent(carrier, true);
            if (seat.handLeft != null) seat.handLeft.SetParent(carrier, true);
            if (seat.handRight != null) seat.handRight.SetParent(carrier, true);
        }

        public static Transform Spot(this VehicleForge forge, string point, Vector3 fallback, Transform parent) => forge.Point(point, fallback, parent);
    }
}
