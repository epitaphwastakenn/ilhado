using UnityEngine;

namespace Ilhado
{
    public static partial class PoiVehicles
    {
        public const string armorSpot = "blindado_vaga";
        public const string launcher = "caminhao_misseis";

        public static void Armor(PoiBuild b, Vector3 position, float yaw, Swatch paint)
        {
            Quaternion turn = Pose(b, position, yaw, 1.3f, 2.8f, out float baseY);
            var at = new Vector3(position.x, baseY + 0.05f, position.z);
            if (!Drivable(b, armorSpot, at, turn, paint, PoiGoods.Seed(b, position))) return;
            for (int k = -1; k <= 1; k++) b.Obstacle(position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, k * 2.6f), 1.8f);
        }

        public static void ArmorOutside(PoiBuild b, Vector3 position, float yaw, Swatch paint, int seed)
        {
            if (PoiBuild.recordAll || b.owner == null || b.poiIndex < 0) return;
            Vector3 world = b.World(b.OnGround(position.x, position.z));
            b.owner.AddVehicleSpot(new VehicleSpot { kind = armorSpot, key = armorSpot + ":" + b.poiIndex, position = world, rotation = b.rotation * Quaternion.Euler(0f, yaw, 0f), paint = paint, seed = seed, poi = b.poiIndex, seek = true });
        }

        static bool roofed => Game.terrain != null && Game.terrain.biome == Biome.Cavern;

        public static string ArmorFor(int seed)
        {
            float roll = VehicleSystem.Roll(seed, 6);
            return roll < 0.24f ? "apc" : roll < 0.36f ? "tanque" : roll < 0.45f ? (roofed ? "apc" : launcher) : string.Empty;
        }
    }
}
