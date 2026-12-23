using UnityEngine;

namespace Ilhado
{
    public static partial class PoiVehicles
    {
        public static bool Aircraft(PoiBuild b, string kind, Vector3 origin, float yaw, Swatch paint) => Drivable(b, kind, origin, Quaternion.Euler(0f, yaw, 0f), paint, PoiGoods.Seed(b, origin));
    }
}
