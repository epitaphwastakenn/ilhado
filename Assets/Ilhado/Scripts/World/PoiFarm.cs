using UnityEngine;

namespace Ilhado
{
    public enum CropKind : byte
    {
        Corn,
        Wheat,
        Cabbage,
        Pumpkin,
        Cane
    }

    public static class PoiFarm
    {
        static Vector3 Side(float m, float x, float z) => new Vector3(x * m, 0f, z);

        public static void Build(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            PoiLayouts.Home(b, site);
            float m = (site.ordinal + (site.seed & 1)) % 2 == 0 ? 1f : -1f;
            bool swap = site.ordinal % 3 == 1;
            float radius = site.info.radius;
            b.Reserve(new Vector3(0f, 0f, radius * 0.55f), new Vector2(2.6f, radius * 0.45f), 0f);
            BuildingStyle style = PoiStyles.House(b);
            var house = new BuildingSpec { kind = BuildingKind.House, width = b.Range(8.6f, 10f), depth = b.Range(6.8f, 7.8f), crates = 2, style = style, porch = b.biome != Biome.Desert };
            PoiLayouts.Place(b, site, Side(m, -9.5f, swap ? -4.5f : 7.5f), m * 90f, house);
            PoiLayouts.Home(b, site);
            var barn = new BuildingSpec { kind = BuildingKind.Barn, width = 10.4f, depth = 12.6f, crates = 2 };
            Swatch[] paints = { Swatch.TimberRed, Swatch.PlasterWhite, Swatch.PaintGreen };
            barn.style = PoiStyles.Civic(b, b.biome == Biome.Desert ? Swatch.AdobeLight : paints[site.ordinal % paints.Length], Swatch.White, b.biome == Biome.Desert ? Swatch.MetalPlate : site.ordinal % 2 == 0 ? Swatch.RoofSlate : Swatch.RoofShingle);
            barn.style.finish = b.biome == Biome.Desert ? WallFinish.Adobe : WallFinish.Planks;
            barn.style.wallAlt = PoiStyles.Darker(barn.style.wall);
            barn.style.snow = b.biome == Biome.Tundra;
            barn.style.floor = Swatch.PlankDark;
            barn.style.floorAlt = Swatch.WoodDark;
            barn.style.pitch = 32f;
            if (b.biome == Biome.Desert) barn.style.roofKind = RoofKind.Shed;
            PoiLayouts.Place(b, site, Side(m, 9.5f, swap ? 6f : -3f), m * -90f, barn);
            PoiLayouts.Home(b, site);
            float siloZ = swap ? -4f : 6.5f;
            Vector3 silo = Side(m, 18.2f, siloZ);
            if (b.TryReserve(silo, new Vector2(2.6f, 2.6f), 0f, 0.2f)) PoiStructures.Silo(b, silo, 2.2f, b.Range(8f, 10f), b.biome == Biome.Desert ? Swatch.MetalLight : Swatch.MetalPlate);
            Vector3 silo2 = Side(m, 18.2f, siloZ + (swap ? -5.7f : 5.7f));
            if (b.biome != Biome.Desert && site.ordinal % 3 != 2 && b.TryReserve(silo2, new Vector2(2.2f, 2.2f), 0f, 0.2f)) PoiStructures.Silo(b, silo2, 1.8f, b.Range(6.5f, 8f), Swatch.MetalLight);
            Fields(b, site, m);
            Yard(b, site, owner, m, swap);
        }

        static void Yard(PoiBuild b, PoiSite site, PoiGenerator owner, float m, bool swap)
        {
            PoiLayouts.Home(b, site);
            Vector3 shedSpot = Side(m, -8f, swap ? 9.5f : -10.5f);
            BuildingStyle style = PoiStyles.House(b);
            style.roofKind = b.biome == Biome.Desert ? RoofKind.Flat : RoofKind.Gable;
            style.pitch = 20f;
            if (b.TryReserve(shedSpot, new Vector2(4.6f, 2.8f), 0f, 0.2f))
            {
                PoiStructures.OpenShed(b, shedSpot, 0f, 8.4f, 5f, 3f, style);
                PoiVehicles.Tractor(b, shedSpot + new Vector3(-1.8f, 0f, 0.2f), 90f, b.Pick(Swatch.ClothRed, Swatch.ClothGreen, Swatch.ClothYellow));
                PoiFurniture.Workbench(b, PoiProps.Settle(b, shedSpot + new Vector3(2.4f, 0f, -1.7f)), 0f, 1.6f);
            }
            Vector3 trough = Side(m, 2.6f, swap ? -4.5f : 9.5f);
            if (b.TryReserve(trough, new Vector2(1.3f, 0.5f), 0f, 0.3f)) PoiFurniture.Trough(b, PoiProps.Settle(b, trough), 0f, 2.2f);
            Vector3 hay = Side(m, 3f, -11.5f);
            if (b.biome != Biome.Desert && b.TryReserve(hay, new Vector2(1.4f, 1.4f), 0f, 0.3f)) PoiProps.Haystack(b, hay);
            Vector3 bales = Side(m, 3.4f, swap ? -8f : 3f);
            if (b.TryReserve(bales, new Vector2(1.3f, 0.8f), 90f, 0.3f)) PoiFurniture.HayBales(b, PoiProps.Settle(b, bales), 90f, 2);
            Vector3 cart = Side(m, 4.6f, 18.5f);
            if (b.TryReserve(cart, new Vector2(1.1f, 2.6f), 25f, 0.3f)) PoiVehicles.Cart(b, cart, 25f, 0);
            Vector3 pump = Side(m, -21f, 3f);
            if (b.TryReserve(pump, new Vector2(2.4f, 2.4f), 0f, 0.3f))
            {
                if (b.biome == Biome.Tundra) PoiProps.Well(b, pump, Swatch.StoneBlockDark, Swatch.PlankDark, true);
                else if (site.ordinal % 3 == 2) PoiStructures.WaterTower(b, pump, 5.4f);
                else Windpump(b, pump);
            }
            Vector3 coop = Side(m, -17.5f, swap ? 12f : -5f);
            if (b.TryReserve(coop, new Vector2(1.8f, 1.8f), 0f, 0.3f))
            {
                var spec = new BuildingSpec { kind = BuildingKind.Shed, width = 3.3f, depth = 2.8f, crates = 1, style = style };
                spec.style.porch = false;
                spec.style.chimney = false;
                spec.style.shutters = false;
                PoiLayouts.Place(b, site, coop, m * 90f, spec);
                PoiLayouts.Home(b, site);
            }
            Vector3 lamp = Side(m, -3.2f, 14.5f);
            if (b.TryReserve(lamp, new Vector2(0.4f, 0.4f), 0f, 0.1f)) PoiProps.LampPost(b, lamp, m * 90f, owner.lampPrefab);
            for (int k = 0; k < 4; k++)
            {
                Vector3 tree = Side(m, b.Range(-16f, -12f) + k * 1.5f, 14f + k * 3.5f);
                if (!b.TryReserve(tree, new Vector2(2.1f, 2.1f), 0f, 0.3f)) continue;
                PoiDecor.Tree(b, tree, b.Range(0.95f, 1.25f), PoiDecor.Native(b, b.biome == Biome.Desert));
            }
        }

        static void Fields(PoiBuild b, PoiSite site, float m)
        {
            PoiLayouts.Home(b, site);
            CropKind[] crops;
            switch (b.biome)
            {
                case Biome.Tundra:
                    crops = new[] { CropKind.Cabbage, CropKind.Wheat, CropKind.Cabbage };
                    break;
                case Biome.Desert:
                    crops = new[] { CropKind.Wheat, CropKind.Pumpkin, CropKind.Corn };
                    break;
                default:
                    crops = new[] { CropKind.Corn, CropKind.Cane, CropKind.Pumpkin };
                    break;
            }
            Vector4[] plots = { new Vector4(-23.5f * m, -12f, 13f, 17f), new Vector4(1.5f * m, -26f, 21f, 11f), new Vector4(25f * m, -11.5f, 11.5f, 17f), new Vector4(-26f * m, 11f, 11f, 13f), new Vector4(27f * m, 9f, 10f, 13f) };
            int planted = 0;
            for (int k = 0; k < plots.Length && planted < 3; k++)
            {
                int i = (k + site.ordinal) % plots.Length;
                Vector4 p = plots[i];
                var center = new Vector3(p.x, 0f, p.y);
                bool inside = true;
                for (int sx = -1; sx <= 1 && inside; sx += 2)
                {
                    for (int sz = -1; sz <= 1 && inside; sz += 2) inside = new Vector2(p.x + sx * p.z * 0.5f, p.y + sz * p.w * 0.5f).magnitude < site.info.radius - 2f;
                }
                if (!inside || !b.TryReserve(center, new Vector2(p.z * 0.5f + 0.6f, p.w * 0.5f + 0.6f), 0f, 0.2f)) continue;
                Field(b, center, 0f, p.z - 1.6f, p.w - 1.6f, crops[(planted + site.ordinal) % crops.Length]);
                FieldFence(b, center, p.z, p.w, i == 1 ? 1 : p.x < 0f ? 0 : 2);
                planted++;
            }
            if (b.biome == Biome.Desert)
            {
                for (int k = 0; k < 5; k++)
                {
                    Vector3 palm = Side(m, -30f + k * 4.2f, -1.5f);
                    if (!b.TryReserve(palm, new Vector2(1.2f, 1.2f), 0f, 0.2f)) continue;
                    PoiDecor.Tree(b, palm, b.Range(0.95f, 1.2f), TreeKind.Palm);
                }
            }
        }

        static void FieldFence(PoiBuild b, Vector3 center, float width, float depth, int index)
        {
            FenceKind kind = b.biome == Biome.Desert ? FenceKind.Adobe : FenceKind.Rail;
            Swatch color = b.biome == Biome.Desert ? Swatch.AdobeDark : b.biome == Biome.Tundra ? Swatch.WoodDark : Swatch.WoodLight;
            float hx = width * 0.5f;
            float hz = depth * 0.5f;
            using (b.Group("Cerca do campo", PartRole.Prop))
            {
                PoiProps.Fence(b, center + new Vector3(-hx, 0f, -hz), center + new Vector3(hx, 0f, -hz), kind, color);
                PoiProps.Fence(b, center + new Vector3(-hx, 0f, -hz), center + new Vector3(-hx, 0f, hz), kind, color);
                PoiProps.Fence(b, center + new Vector3(hx, 0f, -hz), center + new Vector3(hx, 0f, hz), kind, color);
                float gate = index == 1 ? 0f : index == 0 ? hx - 2.2f : -hx + 2.2f;
                PoiProps.Fence(b, center + new Vector3(-hx, 0f, hz), center + new Vector3(gate - 1.6f, 0f, hz), kind, color);
                PoiProps.Fence(b, center + new Vector3(gate + 1.6f, 0f, hz), center + new Vector3(hx, 0f, hz), kind, color);
            }
        }

        public static void Field(PoiBuild b, Vector3 center, float yaw, float width, float depth, CropKind crop)
        {
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            float spacing = crop == CropKind.Wheat ? 0.8f : 1.1f;
            int rows = Mathf.Max(1, Mathf.FloorToInt(width / spacing));
            const float segment = 2.4f;
            int pieces = Mathf.Max(1, Mathf.RoundToInt(depth / segment));
            float piece = depth / pieces;
            using (b.Group("Plantacao", PartRole.Vegetation))
            {
                for (int r = 0; r < rows; r++)
                {
                    float x = -width * 0.5f + (r + 0.5f) * width / rows;
                    for (int k = 0; k < pieces; k++)
                    {
                        float z = -depth * 0.5f + (k + 0.5f) * piece;
                        Vector3 spot = center + turn * new Vector3(x, 0f, z);
                        float ground = b.GroundAt(spot.x, spot.z);
                        using (b.Role(PartRole.Ground)) b.Faces(new Vector3(spot.x, ground + 0.02f, spot.z), turn, new Vector3(0.62f, 0.24f, piece + 0.01f), Swatch.Soil, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                        float top = ground + 0.14f;
                        float wave = Mathf.Sin(r * 1.7f + k * 0.9f) * 0.08f;
                        switch (crop)
                        {
                            case CropKind.Corn:
                            case CropKind.Cane:
                                for (int p = 0; p < 4; p++)
                                {
                                    Vector3 plant = spot + turn * new Vector3(Mathf.Sin(p * 2.3f + r) * 0.06f, 0f, -piece * 0.5f + (p + 0.5f) * piece / 4f);
                                    float height = (crop == CropKind.Cane ? 1.9f : 1.5f) + Mathf.Sin(p * 1.9f + r * 0.7f + k) * 0.18f;
                                    b.Frustum(new Vector3(plant.x, top, plant.z), crop == CropKind.Cane ? 0.17f : 0.24f, 0.02f, height, 4, (p + r) % 3 == 0 ? Swatch.LeafLight : crop == CropKind.Cane ? Swatch.LeafMid : Swatch.CropGreen);
                                    if (crop == CropKind.Corn && p % 2 == 0) b.Frustum(new Vector3(plant.x, top + height * 0.62f, plant.z), 0.05f, 0.03f, 0.22f, 4, Swatch.Hay);
                                }
                                break;
                            case CropKind.Wheat:
                                b.Box(new Vector3(spot.x, top + 0.38f + wave * 0.5f, spot.z), turn, new Vector3(0.5f, 0.76f + wave, piece - 0.08f), b.biome == Biome.Tundra ? Swatch.HayDark : Swatch.Hay);
                                break;
                            case CropKind.Cabbage:
                                for (int p = 0; p < 4; p++)
                                {
                                    Vector3 plant = spot + turn * new Vector3(0f, 0f, -piece * 0.5f + (p + 0.5f) * piece / 4f);
                                    b.Frustum(new Vector3(plant.x, top, plant.z), 0.22f, 0.04f, 0.3f, 5, (p + r) % 3 == 0 ? Swatch.LeafLight : b.biome == Biome.Tundra ? Swatch.FrozenGrass : Swatch.CropGreen);
                                }
                                break;
                            default:
                                b.Box(new Vector3(spot.x, top + 0.08f, spot.z), turn, new Vector3(0.5f, 0.16f, piece - 0.2f), Swatch.LeafMid);
                                if ((r + k) % 2 == 0) b.Blob(new Vector3(spot.x, top + 0.34f, spot.z), new Vector3(0.24f, 0.18f, 0.24f), 0, 0.08f, Swatch.ClothOrange);
                                break;
                        }
                    }
                }
                b.Obstacle(center, Mathf.Min(width, depth) * 0.3f);
            }
            b.Mark(center, width, depth, yaw, crop == CropKind.Wheat ? Swatch.Hay : Swatch.CropGreen);
        }

        public static void Windpump(PoiBuild b, Vector3 position)
        {
            float lowest = PoiProps.Lowest(b, position, 0f, 1.3f, 1.3f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), 0f);
            const float height = 7.4f;
            using (b.Group("Cata-vento", PartRole.Structure))
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        using (b.Role(PartRole.Embedded)) b.Rod(f.At(new Vector3(sx * 1.2f, -0.2f, sz * 1.2f)), f.At(new Vector3(sx * 0.25f, height, sz * 0.25f)), 0.06f, 0.05f, 5, Swatch.MetalDark, 0f);
                    }
                }
                for (int level = 1; level <= 3; level++)
                {
                    float y = level * height / 4f;
                    float half = Mathf.Lerp(1.2f, 0.25f, y / height);
                    for (int face = 0; face < 4; face++)
                    {
                        Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                        b.Beam(f.At(turn * new Vector3(-half, y, half)), f.At(turn * new Vector3(half, y, half)), 0.04f, 0.04f, Swatch.MetalDark);
                    }
                }
                f.Box(new Vector3(0f, height + 0.375f, 0f), new Vector3(0.5f, 0.75f, 0.5f), Swatch.MetalDark);
                Vector3 hub = new Vector3(0f, height + 0.55f, 0.5f);
                b.Rod(f.At(hub + new Vector3(0f, 0f, -0.35f)), f.At(hub + new Vector3(0f, 0f, 0.12f)), 0.16f, 0.16f, 8, Swatch.MetalLight, 0f);
                for (int blade = 0; blade < 12; blade++)
                {
                    float angle = blade * 30f;
                    Quaternion spin = Quaternion.Euler(0f, 0f, angle);
                    f.Box(hub + spin * new Vector3(0f, 0.78f, 0f), spin * Quaternion.Euler(0f, 20f, 0f), new Vector3(0.24f, 1.3f, 0.03f), blade % 2 == 0 ? Swatch.MetalLight : Swatch.ClothRed);
                }
                f.Box(new Vector3(0f, height + 0.55f, -0.575f), new Vector3(0.06f, 0.06f, 1.15f), Swatch.MetalDark);
                f.Box(new Vector3(0f, height + 0.6f, -1.45f), new Vector3(0.04f, 0.6f, 0.6f), Swatch.MetalLight);
                using (b.Role(PartRole.Embedded)) f.Cylinder(new Vector3(1.9f, -0.15f, 0f), 0.9f, 1.05f, 10, Swatch.ConcreteDark);
                f.Cylinder(new Vector3(1.9f, 0.9f, 0f), 0.82f, 0.04f, 10, Swatch.WaterShallow);
                f.Solid(new Vector3(0f, height * 0.5f, 0f), new Vector3(1.6f, height, 1.6f));
                f.Solid(new Vector3(1.9f, 0.45f, 0f), new Vector3(1.8f, 0.9f, 1.8f));
            }
            b.Obstacle(f.origin, 1.6f);
        }
    }
}
