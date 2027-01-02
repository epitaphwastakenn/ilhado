using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public enum CropKind : byte
    {
        Corn,
        Wheat,
        Cabbage,
        Pumpkin,
        Cane,
        Coffee
    }

    public static class PoiFarm
    {
        static Vector3 Side(float m, float x, float z) => new Vector3(x * m, 0f, z);

        public static IEnumerator<LoadPause> Steps(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            PoiLayouts.Home(b, site);
            float m = (site.ordinal + (site.seed & 1)) % 2 == 0 ? 1f : -1f;
            bool swap = site.ordinal % 3 == 1;
            float radius = site.info.radius;
            b.Reserve(new Vector3(0f, 0f, radius * 0.55f), new Vector2(2.6f, radius * 0.45f), 0f);
            BuildingStyle style = PoiStyles.House(b);
            var house = new BuildingSpec { kind = BuildingKind.House, width = b.Range(8.6f, 10f), depth = b.Range(6.8f, 7.8f), crates = 2, style = style, porch = b.biome != Biome.Desert };
            yield return LoadPause.Run(PoiLayouts.PlaceSteps(b, site, Side(m, -9.5f, swap ? -4.5f : 7.5f), m * 90f, house, new BuildingResult()));
            PoiLayouts.Home(b, site);
            yield return LoadPause.slice;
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
            yield return LoadPause.Run(PoiLayouts.PlaceSteps(b, site, Side(m, 9.5f, swap ? 6f : -3f), m * -90f, barn, new BuildingResult()));
            PoiLayouts.Home(b, site);
            yield return LoadPause.slice;
            float siloZ = swap ? -4f : 6.5f;
            Vector3 silo = Side(m, 18.2f, siloZ);
            if (b.TryReserve(silo, new Vector2(2.6f, 2.6f), 0f, 0.2f)) PoiStructures.Silo(b, silo, 2.2f, b.Range(8f, 10f), b.biome == Biome.Desert ? Swatch.MetalLight : Swatch.MetalPlate);
            Vector3 silo2 = Side(m, 18.2f, siloZ + (swap ? -5.7f : 5.7f));
            if (b.biome != Biome.Desert && site.ordinal % 3 != 2 && b.TryReserve(silo2, new Vector2(2.2f, 2.2f), 0f, 0.2f)) PoiStructures.Silo(b, silo2, 1.8f, b.Range(6.5f, 8f), Swatch.MetalLight);
            yield return LoadPause.slice;
            Fields(b, site, m);
            yield return LoadPause.slice;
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
                PoiVehicles.Tractor(b, shedSpot + new Vector3(-1.8f, 0f, 0.2f), 90f, b.Pick(Swatch.ClothRed, Swatch.ClothGreen, Swatch.ClothYellow), shedSpot + new Vector3(-2.7f, 0f, swap ? -1.2f : 1.2f), swap ? 180f : 0f);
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

        public static void Park(PoiBuild b, PoiSite site)
        {
            PoiLayouts.Home(b, site);
            float limit = site.info.radius - 5.5f;
            float best = float.MaxValue;
            Vector3 place = Vector3.zero;
            float heading = 0f;
            for (float distance = 9f; distance <= limit; distance += 2.8f)
            {
                for (int k = 0; k < 24; k++)
                {
                    float angle = (k + distance * 0.17f) * Mathf.PI / 12f;
                    var spot = new Vector3(Mathf.Sin(angle) * distance, 0f, Mathf.Cos(angle) * distance);
                    for (int turn = 0; turn < 4; turn++)
                    {
                        float yaw = turn * 90f;
                        float score = ParkScore(b, spot, yaw);
                        if (score >= best) continue;
                        best = score;
                        place = spot;
                        heading = yaw;
                    }
                }
            }
            if (best == float.MaxValue) place = new Vector3(0f, 0f, -limit);
            PoiVehicles.Harvester(b, place, heading, b.terrain.worldGeneration >= 3);
        }

        static float ParkScore(PoiBuild b, Vector3 spot, float yaw)
        {
            var half = new Vector2(2.7f, 4.7f);
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Vector3 middle = spot + turn * new Vector3(0f, 0f, 0.8f);
            if (!b.IsFree(middle, half, yaw, 0.35f)) return float.MaxValue;
            float low = float.MaxValue;
            float high = float.MinValue;
            for (int i = 0; i < 6; i++)
            {
                Vector3 corner = middle + turn * new Vector3(i % 2 == 0 ? -half.x : half.x, 0f, (i / 2 - 1) * half.y);
                if (b.WaterAt(corner.x, corner.z)) return float.MaxValue;
                float ground = b.TerrainAt(corner.x, corner.z);
                low = Mathf.Min(low, ground);
                high = Mathf.Max(high, ground);
            }
            if (high - low > 1.6f) return float.MaxValue;
            Vector3 nose = middle + turn * new Vector3(0f, 0f, half.y + 2f);
            float field = b.sown.Count == 0 ? spot.magnitude : float.MaxValue;
            for (int i = 0; i < b.sown.Count; i++)
            {
                Vector4 plot = b.sown[i];
                float gapX = Mathf.Max(0f, Mathf.Abs(nose.x - plot.x) - plot.z * 0.5f);
                float gapZ = Mathf.Max(0f, Mathf.Abs(nose.z - plot.y) - plot.w * 0.5f);
                field = Mathf.Min(field, gapX + gapZ);
            }
            return field + (high - low) * 5f + spot.magnitude * 0.08f;
        }

        static void FieldFence(PoiBuild b, Vector3 center, float width, float depth, int index)
        {
            FenceKind kind = b.biome == Biome.Desert ? FenceKind.Adobe : FenceKind.Rail;
            Swatch color = b.biome == Biome.Desert ? Swatch.AdobeDark : b.biome == Biome.Tundra ? Swatch.WoodDark : Swatch.WoodLight;
            float hx = width * 0.5f;
            float hz = depth * 0.5f;
            using (b.Group("Cerca do campo", PartRole.Prop))
            {
                b.BeginFence(kind == FenceKind.Adobe);
                PoiProps.Fence(b, center + new Vector3(-hx, 0f, -hz), center + new Vector3(hx, 0f, -hz), kind, color);
                PoiProps.Fence(b, center + new Vector3(-hx, 0f, -hz), center + new Vector3(-hx, 0f, hz), kind, color);
                PoiProps.Fence(b, center + new Vector3(hx, 0f, -hz), center + new Vector3(hx, 0f, hz), kind, color);
                float opening = b.terrain.worldGeneration >= 3 ? 3f : 1.6f;
                float corner = opening + 0.6f;
                float gate = index == 1 ? 0f : index == 0 ? hx - corner : -hx + corner;
                PoiProps.Fence(b, center + new Vector3(-hx, 0f, hz), center + new Vector3(gate - opening, 0f, hz), kind, color);
                PoiProps.Fence(b, center + new Vector3(gate + opening, 0f, hz), center + new Vector3(hx, 0f, hz), kind, color);
                b.EndFence();
            }
        }

        static float Soil(PoiBuild b, float floor, float x, float z) => Mathf.Max(floor, b.GroundAt(x, z));

        public static void Field(PoiBuild b, Vector3 center, float yaw, float width, float depth, CropKind crop, float floor = float.MinValue)
        {
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            float spacing = crop == CropKind.Wheat ? 0.8f : crop == CropKind.Coffee ? 1.9f : 1.1f;
            int rows = Mathf.Max(1, Mathf.FloorToInt(width / spacing));
            const float segment = 2.4f;
            int pieces = Mathf.Max(1, Mathf.RoundToInt(depth / segment));
            float piece = depth / pieces;
            b.sown.Add(new Vector4(center.x, center.z, width, depth));
            b.BeginField(crop);
            using (b.Group("Plantacao", PartRole.Vegetation))
            {
                for (int r = 0; r < rows; r++)
                {
                    float x = -width * 0.5f + (r + 0.5f) * width / rows;
                    for (int k = 0; k < pieces; k++)
                    {
                        float z = -depth * 0.5f + (k + 0.5f) * piece;
                        Vector3 spot = center + turn * new Vector3(x, 0f, z);
                        float ground = Soil(b, floor, spot.x, spot.z);
                        PoiCrops.Ridge(b, spot, turn, piece, k == 0, k == pieces - 1, floor);
                        float top = ground + 0.11f;
                        float wave = Mathf.Sin(r * 1.7f + k * 0.9f) * 0.08f;
                        int seed = PoiGoods.Seed(b, spot);
                        using (b.Piece(PartShape.Box, new Vector3(spot.x, top, spot.z), turn, Swatch.CropGreen))
                        {
                            if (crop == CropKind.Wheat)
                            {
                                Vector3 lift = turn * new Vector3(0f, 0f, piece * 0.5f);
                                float slope = Mathf.Atan2(Soil(b, floor, spot.x + lift.x, spot.z + lift.z) - Soil(b, floor, spot.x - lift.x, spot.z - lift.z), piece) * Mathf.Rad2Deg;
                                int cuts = b.brittle ? 2 : 1;
                                for (int c = 0; c < cuts; c++)
                                {
                                    Vector3 at = spot + turn * new Vector3(0f, 0f, (c + 0.5f) * piece / cuts - piece * 0.5f);
                                    at.y = Soil(b, floor, at.x, at.z) + 0.11f;
                                    b.BeginCrop(at, Swatch.Hay);
                                    PoiCrops.WheatRow(new ItemFrame(b, at, turn * Quaternion.Euler(-slope, 0f, 0f)), piece / cuts, 0.76f + wave, seed + c * 31, b.biome == Biome.Tundra);
                                    b.EndCrop();
                                }
                            }
                            else if (crop == CropKind.Pumpkin)
                            {
                                bool fruit = (r + k) % 2 == 0;
                                b.BeginCrop(new Vector3(spot.x, top, spot.z), fruit ? Swatch.ClothOrange : Swatch.DryBush);
                                PoiCrops.PumpkinVine(new ItemFrame(b, new Vector3(spot.x, top, spot.z), turn), piece, seed, fruit);
                                b.EndCrop();
                                if (fruit) b.Skip(1);
                            }
                            else if (crop == CropKind.Coffee)
                            {
                                for (int p = 0; p < 2; p++)
                                {
                                    Vector3 bush = spot + turn * new Vector3(Mathf.Sin(p * 2.3f + r) * 0.08f, 0f, (p - 0.5f) * piece * 0.5f);
                                    bush.y = Soil(b, floor, bush.x, bush.z) + 0.1f;
                                    b.BeginCrop(bush, Swatch.DryBush);
                                    PoiCrops.Coffee(new ItemFrame(b, bush, (p * 137 + r * 61 + k * 29) % 360), 1.45f + Mathf.Sin(p * 1.9f + r * 0.7f + k) * 0.16f, seed + p);
                                    b.EndCrop();
                                }
                            }
                            else
                            {
                                for (int p = 0; p < 4; p++)
                                {
                                    float sway = crop == CropKind.Cabbage ? 0f : Mathf.Sin(p * 2.3f + r) * 0.06f;
                                    Vector3 plant = spot + turn * new Vector3(sway, 0f, -piece * 0.5f + (p + 0.5f) * piece / 4f);
                                    plant.y = Soil(b, floor, plant.x, plant.z) + 0.13f;
                                    var f = new ItemFrame(b, plant, (p * 137 + r * 61 + k * 29) % 360);
                                    float height = (crop == CropKind.Cane ? 1.9f : 1.5f) + Mathf.Sin(p * 1.9f + r * 0.7f + k) * 0.18f;
                                    b.BeginCrop(plant, crop == CropKind.Cabbage ? Swatch.TundraMoss : Swatch.Hay);
                                    if (crop == CropKind.Cabbage) PoiCrops.Cabbage(f, 0.95f + Mathf.Sin(p * 2.1f + r) * 0.12f, seed + p, b.biome == Biome.Tundra);
                                    else if (crop == CropKind.Cane) PoiCrops.Cane(f, height * 1.12f, seed + p);
                                    else PoiCrops.Corn(f, height * 1.08f, seed + p);
                                    b.EndCrop();
                                }
                            }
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
                        using (b.Role(PartRole.Embedded)) f.Leg(new Vector3(sx * 1.2f, -0.2f, sz * 1.2f), new Vector3(sx * 0.25f, height, sz * 0.25f), 0.11f, 0.08f, Swatch.MetalPlateDark);
                        using (b.Role(PartRole.Embedded)) f.Block(new Vector3(sx * 1.19f, 0.04f, sz * 1.19f), new Vector3(0.44f, 0.34f, 0.44f), 0.03f, Swatch.ConcreteDark);
                    }
                }
                WindpumpHead(f, height);
                using (b.Role(PartRole.Embedded)) WindpumpTank(f, new Vector3(1.9f, 0f, 0f));
                f.Solid(new Vector3(0f, height * 0.5f, 0f), new Vector3(1.6f, height, 1.6f));
                f.Solid(new Vector3(1.9f, 0.45f, 0f), new Vector3(1.8f, 0.9f, 1.8f));
            }
            b.Obstacle(f.origin, 1.6f);
        }

        static void WindpumpHead(ItemFrame f, float height)
        {
            for (int level = 1; level <= 4; level++)
            {
                float y = level * height / 5f;
                float below = (level - 1) * height / 5f + 0.15f;
                float half = Mathf.Lerp(1.2f, 0.25f, y / height);
                float wide = Mathf.Lerp(1.2f, 0.25f, below / height);
                for (int face = 0; face < 4; face++)
                {
                    Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                    f.Leg(turn * new Vector3(-half, y, half), turn * new Vector3(half, y, half), 0.055f, 0.055f, Swatch.MetalPlateDark);
                    f.Leg(turn * new Vector3(-wide, below, wide), turn * new Vector3(half, y, half), 0.034f, 0.034f, Swatch.MetalPlate);
                    f.Leg(turn * new Vector3(wide, below, wide), turn * new Vector3(-half, y, half), 0.034f, 0.034f, Swatch.MetalPlate);
                }
            }
            for (int side = -1; side <= 1; side += 2) f.Leg(new Vector3(side * 0.17f, 0f, 1.32f), new Vector3(side * 0.15f, height * 0.96f, 0.32f), 0.036f, 0.036f, Swatch.MetalDark);
            for (float y = 0.4f; y < height * 0.94f; y += 0.36f) f.Box(new Vector3(0f, y, Mathf.Lerp(1.32f, 0.32f, y / (height * 0.96f))), new Vector3(0.34f, 0.03f, 0.03f), Swatch.MetalPlate);
            f.Pipe(0.024f, 5, Swatch.MetalLight, false, stackalloc Vector3[] { new Vector3(0f, 0f, 0f), new Vector3(0f, height + 0.3f, 0f) });
            f.Block(new Vector3(0f, height + 0.05f, 0f), new Vector3(1.0f, 0.1f, 1.0f), 0.02f, Swatch.WoodDark);
            using (f.Piece(Swatch.MetalDark))
            {
                f.Loft(new Vector3(0f, height + 0.55f, -0.42f), PoiShapes.toFront, Swatch.MetalPlateDark, Swatch.MetalPlateDark, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.12f, 0.12f, 0.03f, Swatch.MetalPlateDark), new Hoop(0.12f, 0.2f, 0.22f, 0.05f, Swatch.ClothRed), new Hoop(0.6f, 0.22f, 0.24f, 0.05f, Swatch.ClothRed), new Hoop(0.72f, 0.14f, 0.14f, 0.03f, Swatch.TimberRed) });
                f.Lathe(new Vector3(0f, height + 0.1f, 0f), 8, stackalloc Spin[] { new Spin(0.16f, 0f, Swatch.MetalDark), new Spin(0.14f, 0.1f, Swatch.MetalPlateDark), new Spin(0.1f, 0.26f, Swatch.MetalDark) });
                f.Pipe(0.035f, 5, Swatch.MetalDark, true, stackalloc Vector3[] { new Vector3(0f, height + 0.55f, -0.3f), new Vector3(0f, height + 0.6f, -1.7f) });
                f.Leg(new Vector3(0f, height + 0.32f, -0.12f), new Vector3(0f, height + 0.57f, -0.95f), 0.03f, 0.03f, Swatch.MetalDark);
                f.Shape(new Vector3(0f, height + 0.62f, 0f), Quaternion.Euler(0f, 90f, 0f), 0.03f, 0.006f, Swatch.ClothRed, stackalloc Vector2[] { new Vector2(1.16f, -0.05f), new Vector2(1.86f, -0.36f), new Vector2(1.76f, 0f), new Vector2(1.86f, 0.36f), new Vector2(1.16f, 0.05f) });
                f.Shape(new Vector3(0f, height + 0.62f, 0f), Quaternion.Euler(0f, 90f, 0f), 0.038f, 0f, Swatch.White, stackalloc Vector2[] { new Vector2(1.42f, -0.13f), new Vector2(1.56f, -0.19f), new Vector2(1.52f, 0f), new Vector2(1.56f, 0.19f), new Vector2(1.42f, 0.13f) });
            }
            ItemFrame g = f.Sub(new Vector3(0f, height + 0.55f, 0.42f));
            using (g.Piece(Swatch.MetalLight))
            {
                g.Lathe(new Vector3(0f, 0f, -0.14f), PoiShapes.toFront, 10, stackalloc Spin[] { new Spin(0.08f, 0f, Swatch.MetalDark), new Spin(0.2f, 0.06f, Swatch.MetalPlateDark), new Spin(0.2f, 0.18f, Swatch.MetalPlate), new Spin(0.12f, 0.24f, Swatch.ClothRed), new Spin(0f, 0.32f, Swatch.ClothRed) });
                const int blades = 14;
                for (int i = 0; i < blades; i++)
                {
                    Quaternion spin = Quaternion.Euler(0f, 0f, i * 360f / blades);
                    Quaternion twist = spin * Quaternion.Euler(0f, 24f, 0f);
                    g.Shape(spin * new Vector3(0f, 0f, 0f), twist, 0.024f, 0f, i % 2 == 0 ? Swatch.MetalLight : Swatch.ClothRed, stackalloc Vector2[] { new Vector2(-0.075f, 0.52f), new Vector2(0.075f, 0.52f), new Vector2(0.17f, 1.4f), new Vector2(-0.17f, 1.4f) });
                    g.Leg(spin * new Vector3(0f, 0.12f, 0f), spin * new Vector3(0f, 1.36f, -0.02f), 0.026f, 0.02f, Swatch.MetalDark);
                }
                System.Span<Vector3> rim = stackalloc Vector3[blades + 1];
                for (int k = 0; k < 2; k++)
                {
                    float radius = k == 0 ? 0.66f : 1.22f;
                    for (int i = 0; i <= blades; i++) rim[i] = new Vector3(Mathf.Sin(i * Mathf.PI * 2f / blades) * radius, Mathf.Cos(i * Mathf.PI * 2f / blades) * radius, -0.05f);
                    g.Pipe(0.016f, 4, Swatch.MetalDark, false, rim);
                }
            }
        }

        static void WindpumpTank(ItemFrame f, Vector3 foot)
        {
            f.Staves(foot, Quaternion.identity, 18, Swatch.MetalPlate, Swatch.MetalLight, stackalloc Spin[] { new Spin(0.92f, -0.15f, Swatch.MetalDark), new Spin(0.92f, 0.06f, Swatch.MetalPlateDark), new Spin(0.9f, 0.08f, Swatch.MetalPlate), new Spin(0.9f, 0.4f, Swatch.MetalPlate), new Spin(0.935f, 0.43f, Swatch.MetalPlateDark), new Spin(0.9f, 0.46f, Swatch.MetalPlateDark), new Spin(0.9f, 0.82f, Swatch.MetalPlate), new Spin(0.94f, 0.84f, Swatch.MetalPlateDark), new Spin(0.94f, 0.9f, Swatch.MetalPlateDark), new Spin(0.86f, 0.9f, Swatch.MetalPlateDark), new Spin(0.85f, 0.8f, Swatch.MetalDark), new Spin(0.7f, 0.8f, Swatch.WaterDeep), new Spin(0.62f, 0.805f, Swatch.IceDark), new Spin(0.54f, 0.8f, Swatch.WaterShallow), new Spin(0f, 0.8f, Swatch.WaterShallow) });
            f.Pipe(0.04f, 6, Swatch.MetalPlateDark, true, stackalloc Vector3[] { new Vector3(0f, 0.5f, 0f), new Vector3(0.7f, 1.12f, 0f), new Vector3(1.2f, 1.16f, 0f), new Vector3(1.42f, 1.1f, 0f), new Vector3(1.44f, 0.98f, 0f) });
            f.Pipe(0.022f, 5, Swatch.Ice, false, stackalloc Vector3[] { new Vector3(1.44f, 1.0f, 0f), new Vector3(1.46f, 0.8f, 0f) });
        }
    }
}
