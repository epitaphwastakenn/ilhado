using UnityEngine;

namespace Ilhado
{
    public static class PoiCamps
    {
        public static void Fishing(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            PoiLayouts.Home(b, site);
            float shore = Shore(b, site);
            float landZ = shore - 2.5f;
            float back = -site.info.radius + 4f;
            bool ice = site.frozen;
            Swatch wood = b.biome == Biome.Tundra ? Swatch.WoodDark : Swatch.PlankLight;
            var hut = new BuildingSpec { kind = BuildingKind.FishHut, width = 3.8f, depth = 3.2f, crates = 1 };
            hut.style = PoiStyles.House(b);
            hut.style.finish = b.biome == Biome.Desert ? WallFinish.Adobe : WallFinish.Planks;
            hut.style.wall = b.biome == Biome.Desert ? Swatch.AdobeLight : b.biome == Biome.Tundra ? Swatch.TimberRed : Swatch.PlankLight;
            hut.style.wallAlt = PoiStyles.Darker(hut.style.wall);
            hut.style.porch = false;
            hut.style.chimney = b.biome == Biome.Tundra;
            hut.style.roofKind = b.biome == Biome.Desert ? RoofKind.Flat : RoofKind.Gable;
            float hutZ = FlatSpot(b, -5.5f, Mathf.Max(landZ - 5.5f, back + 2f), back + 2f, 2.4f, 2.1f);
            PoiLayouts.Place(b, site, new Vector3(-5.5f, 0f, hutZ), 0f, hut);
            PoiLayouts.Home(b, site);
            if (ice)
            {
                IceHuts(b, site, shore);
            }
            else
            {
                float length = Mathf.Clamp(site.info.radius - shore + 6f, 9f, 14f);
                Vector3 start = new Vector3(2.2f, 0f, shore - 1.2f);
                if (b.TryReserve(start + new Vector3(0f, 0f, length * 0.5f), new Vector2(1.6f, length * 0.5f + 0.5f), 0f, 0.2f))
                {
                    PoiStructures.Dock(b, start, 0f, length, 2.4f);
                    PoiLayouts.Home(b, site);
                    Vector3 boat = new Vector3(4.9f, 0f, shore + length * 0.55f);
                    if (b.WaterAt(boat.x, boat.z) && b.WaterAt(boat.x, boat.z + 2f)) PoiVehicles.Boat(b, boat, 4f, b.Pick(Swatch.ClothBlue, Swatch.ClothRed, Swatch.PaintGreen, Swatch.White), true);
                }
                Vector3 beached = new Vector3(-3f, 0f, shore - 1.8f);
                if (Level(b, beached, 1.4f, 1.4f) && !b.WaterAt(beached.x, beached.z) && b.TryReserve(beached, new Vector2(1.0f, 2.2f), 70f, 0.2f)) PoiVehicles.Boat(b, beached, 70f, b.Pick(Swatch.ClothRed, Swatch.ClothYellow, Swatch.PaintGreen), false);
            }
            Vector3 rack = new Vector3(6.4f, 0f, FlatSpot(b, 6.4f, Mathf.Max(landZ - 2.2f, back + 6f), back + 4f, 1.6f, 0.6f));
            if (Level(b, rack, 1.5f, 0.5f) && b.TryReserve(rack, new Vector2(1.6f, 0.6f), 0f, 0.3f)) PoiStructures.FishRack(b, rack, 0f);
            Vector3 rack2 = new Vector3(6.2f, 0f, rack.z - 3.2f);
            if (Level(b, rack2, 1.5f, 0.5f) && b.TryReserve(rack2, new Vector2(1.6f, 0.6f), 0f, 0.3f)) PoiStructures.FishRack(b, rack2, 0f);
            Vector3 fire = new Vector3(0.5f, 0f, Mathf.Max(hutZ - 7f, back + 2.5f));
            if (b.TryReserve(fire, new Vector2(2.2f, 2.2f), 0f, 0.2f))
            {
                PoiProps.Campfire(b, fire, owner.campfirePrefab);
                PoiProps.Log(b, fire + new Vector3(-1.75f, 0f, 0f), 0f, 1.5f);
                PoiProps.Log(b, fire + new Vector3(0f, 0f, -1.75f), 90f, 1.5f);
            }
            Vector3 table = new Vector3(5.2f, 0f, Mathf.Max(rack.z - 6.6f, back + 1.5f));
            if (b.TryReserve(table, new Vector2(1.0f, 0.6f), 0f, 0.3f)) PoiFurniture.Table(b, PoiProps.Settle(b, table), 0f, 1.6f, 0.8f, wood, 0);
            Vector3 net = new Vector3(-1.5f, 0f, hutZ - 1f);
            if (b.TryReserve(net, new Vector2(0.7f, 0.6f), 0f, 0.2f)) PoiFurniture.NetPile(b, PoiProps.Settle(b, net));
            Vector3 rods = new Vector3(-8.8f, 0f, hutZ + 2.6f);
            if (b.TryReserve(rods, new Vector2(0.6f, 0.3f), 0f, 0.3f)) PoiFurniture.RodRack(b, PoiProps.Settle(b, rods), 90f);
            Vector3 barrels = new Vector3(-9.5f, 0f, hutZ - 2.5f);
            if (b.TryReserve(barrels, new Vector2(1.0f, 1.0f), 0f, 0.3f)) PoiProps.Barrels(b, barrels, 2);
            Vector3 tent = new Vector3(-6.4f, 0f, Mathf.Max(hutZ - 7.5f, back + 2f));
            if (b.TryReserve(tent, new Vector2(1.5f, 1.9f), 20f, 0.3f)) PoiProps.Tent(b, tent, 20f, 2.6f, PoiStyles.Cloth(b));
            Vector3 crate = new Vector3(9.2f, 0f, rack.z - 1.6f);
            if (b.TryReserve(crate, new Vector2(0.6f, 0.45f), 0f, 0.2f)) b.Crate(PoiProps.Settle(b, crate), 180f, false);
            Vector3 pile = new Vector3(-10.4f, 0f, hutZ - 4f);
            if (b.biome != Biome.Desert && b.TryReserve(pile, new Vector2(0.95f, 0.5f), 90f, 0.2f)) PoiProps.WoodPile(b, pile, 90f);
        }

        static float FlatSpot(PoiBuild b, float x, float from, float to, float halfX, float halfZ)
        {
            float best = from;
            float bestRange = float.MaxValue;
            for (float z = from; z >= to - 0.01f; z -= 0.5f)
            {
                float range = Range(b, new Vector3(x, 0f, z), halfX, halfZ);
                if (range < 0.45f) return z;
                if (range < bestRange)
                {
                    bestRange = range;
                    best = z;
                }
            }
            return best;
        }

        static bool Level(PoiBuild b, Vector3 spot, float halfX, float halfZ) => Range(b, spot, halfX, halfZ) < 0.6f;

        static float Range(PoiBuild b, Vector3 spot, float halfX, float halfZ)
        {
            float low = float.MaxValue;
            float high = float.MinValue;
            for (int sx = -1; sx <= 1; sx++)
            {
                for (int sz = -1; sz <= 1; sz++)
                {
                    float h = b.GroundAt(spot.x + sx * halfX, spot.z + sz * halfZ);
                    low = Mathf.Min(low, h);
                    high = Mathf.Max(high, h);
                }
            }
            return high - low;
        }

        static float Shore(PoiBuild b, PoiSite site)
        {
            if (site.frozen) return Mathf.Max(6f, site.shore);
            for (float z = 2f; z < site.info.radius + 16f; z += 0.5f)
            {
                if (b.WaterAt(2.2f, z)) return z;
            }
            return Mathf.Max(6f, site.shore);
        }

        static void IceHuts(PoiBuild b, PoiSite site, float shore)
        {
            for (int k = 0; k < 3; k++)
            {
                Vector3 spot = new Vector3(-4f + k * 5.2f, 0f, shore + 3.5f + (k % 2) * 3f);
                if (!b.TryReserve(spot, new Vector2(1.6f, 1.6f), 0f, 0.4f)) continue;
                if (k != 1)
                {
                    var spec = new BuildingSpec { kind = BuildingKind.Shed, width = 2.4f, depth = 2.4f, crates = k == 0 ? 1 : 0 };
                    spec.style = PoiStyles.House(b);
                    spec.style.finish = WallFinish.Planks;
                    spec.style.wall = k == 0 ? Swatch.TimberRed : Swatch.PaintGreen;
                    spec.style.wallAlt = PoiStyles.Darker(spec.style.wall);
                    spec.style.porch = false;
                    spec.style.chimney = false;
                    spec.style.pitch = 30f;
                    PoiLayouts.Place(b, site, spot, 180f, spec);
                    PoiLayouts.Home(b, site);
                    continue;
                }
                using (b.Group("Buraco no gelo", PartRole.Ground))
                {
                    Vector3 hole = PoiProps.Settle(b, spot);
                    b.Cylinder(hole + Vector3.down * 0.02f, 0.62f, 0.07f, 10, Swatch.SnowShadow);
                    b.Cylinder(hole + Vector3.up * 0.07f, 0.42f, 0.02f, 10, Swatch.WaterDeep);
                }
                using (b.Group("Vara", PartRole.Prop))
                {
                    Vector3 foot = PoiProps.Settle(b, spot + new Vector3(0.9f, 0f, 0.2f));
                    using (b.Role(PartRole.Embedded)) b.Box(foot + Vector3.up * 0.15f, new Vector3(0.3f, 0.4f, 0.3f), Swatch.WoodDark);
                    b.Rod(foot + Vector3.up * 0.35f, foot + new Vector3(-0.7f, 1.1f, -0.1f), 0.015f, 0.01f, 4, Swatch.WoodLight, 0f);
                }
            }
        }

        public static void Survivor(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            PoiLayouts.Home(b, site);
            PoiProps.Campfire(b, Vector3.zero, owner.campfirePrefab);
            b.ReserveRound(Vector3.zero, 1.3f);
            for (int i = 0; i < 3; i++)
            {
                float angle = (i * 120f + 30f) * Mathf.Deg2Rad;
                Vector3 seat = new Vector3(Mathf.Sin(angle) * 2.5f, 0f, Mathf.Cos(angle) * 2.5f);
                float yaw = i * 120f + 120f;
                if (b.TryReserve(seat, new Vector2(0.3f, 0.85f), yaw, 0.1f)) PoiProps.Log(b, seat, yaw, 1.6f);
            }
            float start = b.Range(0f, 360f);
            int tents = b.Next(2, 4);
            for (int i = 0; i < tents; i++)
            {
                float degrees = start + i * (300f / tents) + b.Range(-10f, 10f);
                float angle = degrees * Mathf.Deg2Rad;
                var position = new Vector3(Mathf.Sin(angle) * 7f, 0f, Mathf.Cos(angle) * 7f);
                if (b.biome == Biome.Tundra && i == 0)
                {
                    if (b.TryReserve(position, new Vector2(2.3f, 2.9f), degrees + 180f, 0.3f)) PoiProps.Igloo(b, position, degrees + 180f);
                    continue;
                }
                if (i == tents - 1 && b.TryReserve(position, new Vector2(2.2f, 2.9f), degrees + 180f, 0.3f))
                {
                    PoiProps.BigTent(b, position, degrees + 180f, PoiStyles.Cloth(b));
                    continue;
                }
                if (b.TryReserve(position, new Vector2(1.5f, 2.2f), degrees + 180f, 0.3f)) PoiProps.Tent(b, position, degrees + 180f, b.Range(2.4f, 2.9f), PoiStyles.Cloth(b));
            }
            float back = start + 330f;
            Vector3 wreck = new Vector3(Mathf.Sin(back * Mathf.Deg2Rad) * 9.5f, 0f, Mathf.Cos(back * Mathf.Deg2Rad) * 9.5f);
            if (b.TryReserve(wreck, new Vector2(1.1f, 2.4f), back + 90f, 0.3f)) PoiVehicles.Car(b, wreck, back + 90f, b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothYellow), true);
            Vector3 lean = new Vector3(Mathf.Sin((back + 40f) * Mathf.Deg2Rad) * 8.5f, 0f, Mathf.Cos((back + 40f) * Mathf.Deg2Rad) * 8.5f);
            if (b.TryReserve(lean, new Vector2(1.4f, 1.1f), back + 220f, 0.3f)) PoiProps.LeanTo(b, lean, back + 220f, b.biome == Biome.Tundra ? Swatch.PlankDark : Swatch.Tarp);
            Vector3 stack = new Vector3(Mathf.Sin((back - 45f) * Mathf.Deg2Rad) * 8.6f, 0f, Mathf.Cos((back - 45f) * Mathf.Deg2Rad) * 8.6f);
            if (b.TryReserve(stack, new Vector2(1.1f, 0.6f), back, 0.3f)) PoiProps.CrateStack(b, stack, back, Swatch.PlankLight, 2);
            for (int i = 0; i < 3; i++)
            {
                float angle = (start + 40f + i * 110f) * Mathf.Deg2Rad;
                Vector3 crate = new Vector3(Mathf.Sin(angle) * 4.6f, 0f, Mathf.Cos(angle) * 4.6f);
                if (b.TryReserve(crate, new Vector2(0.55f, 0.45f), start + i * 110f, 0.25f)) b.Crate(PoiProps.Settle(b, crate), start + 40f + i * 110f + 180f, false);
            }
            Vector3 barrels = new Vector3(Mathf.Sin((start + 200f) * Mathf.Deg2Rad) * 10.5f, 0f, Mathf.Cos((start + 200f) * Mathf.Deg2Rad) * 10.5f);
            if (b.TryReserve(barrels, new Vector2(1f, 1f), 0f, 0.3f)) PoiProps.Barrels(b, barrels, 3);
            Vector3 line = new Vector3(Mathf.Sin((start + 160f) * Mathf.Deg2Rad) * 11f, 0f, Mathf.Cos((start + 160f) * Mathf.Deg2Rad) * 11f);
            Vector3 lineDir = new Vector3(Mathf.Cos((start + 160f) * Mathf.Deg2Rad), 0f, -Mathf.Sin((start + 160f) * Mathf.Deg2Rad));
            if (b.TryReserve(line, new Vector2(1.6f, 0.5f), start + 160f + 90f, 0.3f)) PoiDecor.Clothesline(b, line - lineDir * 1.5f, line + lineDir * 1.5f);
            for (int i = 0; i < 5; i++)
            {
                float a0 = (start + 120f + i * 22f) * Mathf.Deg2Rad;
                float a1 = (start + 120f + (i + 1) * 22f) * Mathf.Deg2Rad;
                Vector3 p0 = new Vector3(Mathf.Sin(a0), 0f, Mathf.Cos(a0)) * 13.2f;
                Vector3 p1 = new Vector3(Mathf.Sin(a1), 0f, Mathf.Cos(a1)) * 13.2f;
                if (!b.IsFree((p0 + p1) * 0.5f, new Vector2(0.4f, 2.4f), 0f, 0f)) continue;
                if (i % 2 == 0) PoiProps.Sandbags(b, p0, p1, 3, b.biome == Biome.Tundra ? Swatch.ClothWhite : Swatch.ClothKhaki);
                else PoiProps.Fence(b, p0, p1, FenceKind.Palisade, Swatch.BarkDark);
            }
            PoiProps.Flag(b, new Vector3(Mathf.Sin((start + 270f) * Mathf.Deg2Rad) * 11f, 0f, Mathf.Cos((start + 270f) * Mathf.Deg2Rad) * 11f), 5f, b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothWhite));
            b.MarkRound(Vector3.zero, 1.2f, Swatch.Fire);
        }

        public static void Enemy(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            PoiLayouts.Home(b, site);
            string enemy = ThemeEnemy(owner, site);
            PoiProps.Campfire(b, Vector3.zero, owner.campfirePrefab);
            b.ReserveRound(Vector3.zero, 1.3f);
            for (int i = 0; i < 4; i++)
            {
                float angle = (i * 90f + 45f) * Mathf.Deg2Rad;
                Vector3 seat = new Vector3(Mathf.Sin(angle) * 2.6f, 0f, Mathf.Cos(angle) * 2.6f);
                float yaw = i * 90f + 135f;
                if (b.TryReserve(seat, new Vector2(0.3f, 0.85f), yaw, 0.1f)) PoiProps.Log(b, seat, yaw, 1.6f);
            }
            Swatch[] cloths = b.biome == Biome.Tundra ? new[] { Swatch.ClothWhite, Swatch.ClothGray, Swatch.YetiFur } : b.biome == Biome.Desert ? new[] { Swatch.ClothKhaki, Swatch.ClothOrange, Swatch.Leather } : new[] { Swatch.Tarp, Swatch.ClothGreen, Swatch.Leather };
            int tents = b.Next(3, 5);
            float start = b.Range(0f, 360f);
            for (int i = 0; i < tents; i++)
            {
                float degrees = start + i * (360f / tents) + b.Range(-10f, 10f);
                float angle = degrees * Mathf.Deg2Rad;
                var position = new Vector3(Mathf.Sin(angle) * 9.5f, 0f, Mathf.Cos(angle) * 9.5f);
                float facing = degrees + 180f;
                if (i == 0 && b.TryReserve(position, new Vector2(2.3f, 3.0f), facing, 0.3f)) PoiProps.BigTent(b, position, facing, cloths[0]);
                else if (b.biome == Biome.Tundra && i == 1 && b.TryReserve(position, new Vector2(2.3f, 2.9f), facing, 0.3f)) PoiProps.Igloo(b, position, facing);
                else if (b.TryReserve(position, new Vector2(1.5f, 2.2f), facing, 0.3f)) PoiProps.Tent(b, position, facing, b.Range(2.4f, 2.9f), cloths[i % cloths.Length]);
                float crateAngle = angle + 0.45f;
                Vector3 crate = new Vector3(Mathf.Sin(crateAngle) * 9.8f, 0f, Mathf.Cos(crateAngle) * 9.8f);
                if ((i < 3 || b.Chance(0.5f)) && b.TryReserve(crate, new Vector2(0.55f, 0.4f), degrees, 0.2f)) b.Crate(PoiProps.Settle(b, crate), degrees + 180f, false);
                float totemAngle = angle + Mathf.PI / tents;
                Vector3 totem = new Vector3(Mathf.Sin(totemAngle) * 6f, 0f, Mathf.Cos(totemAngle) * 6f);
                if (i < 3 && b.TryReserve(totem, new Vector2(0.8f, 0.4f), degrees, 0.2f)) PoiProps.Totem(b, totem, degrees + 180f, TotemFirst(b.biome), TotemSecond(b.biome));
            }
            float back = start + 180f / tents + 180f;
            Vector3 arcFrom = Vector3.zero;
            using (b.Group("Palicada", PartRole.Prop))
            {
                for (int i = 0; i <= 16; i++)
                {
                    float angle = (back + (i - 8) * 12f) * Mathf.Deg2Rad;
                    Vector3 point = new Vector3(Mathf.Sin(angle) * 15.5f, 0f, Mathf.Cos(angle) * 15.5f);
                    if (i > 0) PoiProps.Fence(b, arcFrom, point, FenceKind.Palisade, Swatch.BarkDark);
                    arcFrom = point;
                }
            }
            for (int k = 0; k < 2; k++)
            {
                float angle = (back + (k == 0 ? -110f : 110f)) * Mathf.Deg2Rad;
                Vector3 torch = new Vector3(Mathf.Sin(angle) * 14f, 0f, Mathf.Cos(angle) * 14f);
                if (!b.TryReserve(torch, new Vector2(0.3f, 0.3f), 0f, 0.2f)) continue;
                Vector3 foot = PoiProps.Settle(b, torch);
                using (b.Group("Tocha", PartRole.Prop))
                {
                    using (b.Role(PartRole.Embedded)) b.Frustum(foot + Vector3.down * 0.2f, 0.07f, 0.06f, 2.2f, 6, Swatch.BarkDark);
                    b.Frustum(foot + Vector3.up * 2f, 0.12f, 0.16f, 0.22f, 6, Swatch.MetalDark);
                    b.GlowCylinder(foot + Vector3.up * 2.22f, 0.12f, 0.08f, 6, Swatch.Ember);
                    b.Collide(foot + Vector3.up * 1.1f, new Vector3(0.2f, 2.2f, 0.2f));
                }
                if (owner.torchPrefab != null) b.Place(owner.torchPrefab, foot + Vector3.up * 2.35f, 0f);
            }
            CampTheme(b, enemy);
            b.MarkRound(Vector3.zero, 1.2f, Swatch.Fire);
        }

        public static string ThemeEnemy(PoiGenerator owner, PoiSite site)
        {
            MapDefinition map = owner.plannedMap;
            if (map == null || map.campEnemies == null || map.campEnemies.Length == 0) return string.Empty;
            string id = map.campEnemies[site.theme % map.campEnemies.Length];
            return id ?? string.Empty;
        }

        static Swatch TotemFirst(Biome biome) => biome == Biome.Tundra ? Swatch.WoodDark : biome == Biome.Desert ? Swatch.Sandstone : Swatch.WoodLight;

        static Swatch TotemSecond(Biome biome) => biome == Biome.Tundra ? Swatch.Ice : biome == Biome.Desert ? Swatch.Gold : Swatch.ClothRed;

        static bool RingSpot(PoiBuild b, float minimum, float maximum, float radius, out Vector3 spot)
        {
            for (int attempt = 0; attempt < 16; attempt++)
            {
                float angle = b.Range(0f, Mathf.PI * 2f);
                float distance = b.Range(minimum, maximum);
                spot = new Vector3(Mathf.Sin(angle) * distance, 0f, Mathf.Cos(angle) * distance);
                if (b.TryReserve(spot, new Vector2(radius, radius), 0f, 0.15f))
                {
                    spot.y = b.GroundAt(spot.x, spot.z);
                    return true;
                }
            }
            spot = Vector3.zero;
            return false;
        }

        static void CampTheme(PoiBuild b, string enemy)
        {
            if (enemy.Contains("gosma"))
            {
                Swatch goo = enemy.Contains("gelo") ? Swatch.Ice : Swatch.Goo;
                Swatch egg = enemy.Contains("gelo") ? Swatch.IceDark : Swatch.SlimeLight;
                for (int i = 0; i < 7; i++)
                {
                    if (!RingSpot(b, 3.5f, 13f, 1.3f, out Vector3 spot)) continue;
                    using (b.Group("Gosma", PartRole.Ground)) b.Blob(spot + Vector3.down * 0.06f, new Vector3(b.Range(0.9f, 1.4f), 0.16f, b.Range(0.8f, 1.2f)), 0.08f, goo);
                }
                for (int i = 0; i < 7; i++)
                {
                    if (!RingSpot(b, 4f, 12f, 0.45f, out Vector3 spot)) continue;
                    using (b.Group("Ovo", PartRole.Prop)) b.Blob(spot + Vector3.up * 0.32f, new Vector3(0.38f, 0.45f, 0.38f), 0.08f, egg);
                }
                return;
            }
            if (enemy.Contains("pulga") || enemy.Contains("lagarto") || enemy.Contains("escorpiao"))
            {
                Swatch dirt = b.biome == Biome.Desert ? Swatch.DesertSandDark : Swatch.Dirt;
                for (int i = 0; i < 6; i++)
                {
                    if (!RingSpot(b, 4f, 13f, 1.4f, out Vector3 mound)) continue;
                    using (b.Group("Toca", PartRole.Embedded))
                    {
                        b.Blob(mound + Vector3.down * 0.15f, new Vector3(1.3f, 0.62f, 1.3f), 0.12f, dirt);
                        b.Blob(mound + new Vector3(0.35f, 0.38f, 0.35f), new Vector3(0.36f, 0.2f, 0.36f), 0f, Swatch.Black);
                    }
                    b.Obstacle(mound, 1.1f);
                }
                return;
            }
            if (enemy.Contains("mumia"))
            {
                var tomb = new Vector3(0f, 0f, -12f);
                if (b.TryReserve(tomb, new Vector2(1.9f, 0.6f), 0f, 0.2f))
                {
                    Vector3 foot = PoiProps.Settle(b, tomb);
                    using (b.Group("Tumba", PartRole.Structure))
                    {
                        for (int side = -1; side <= 1; side += 2)
                        {
                            using (b.Role(PartRole.Embedded)) b.Box(foot + new Vector3(side * 1.3f, 1.3f, 0f), new Vector3(0.7f, 3.0f, 0.7f), Swatch.Sandstone);
                        }
                        b.Box(foot + new Vector3(0f, 3.05f, 0f), new Vector3(3.4f, 0.5f, 0.9f), Swatch.SandstoneDark);
                        b.Box(foot + new Vector3(0f, 1.25f, -0.2f), new Vector3(1.9f, 2.7f, 0.1f), Swatch.Black);
                        b.Collide(foot + Vector3.up * 1.5f, new Vector3(3.4f, 3f, 0.9f));
                    }
                    b.Obstacle(tomb, 1.8f);
                }
                for (int i = 0; i < 3; i++)
                {
                    if (!RingSpot(b, 4f, 11f, 1.1f, out Vector3 coffin)) continue;
                    using (b.Group("Sarcofago", PartRole.Prop))
                    {
                        b.Box(coffin + Vector3.up * 0.33f, new Vector3(0.8f, 0.7f, 1.9f), Swatch.MummyCloth);
                        b.Box(coffin + Vector3.up * 0.72f, new Vector3(0.86f, 0.08f, 1.96f), Swatch.Gold);
                        b.Collide(coffin + Vector3.up * 0.38f, new Vector3(0.86f, 0.76f, 1.96f));
                    }
                }
                return;
            }
            Swatch rock = b.biome == Biome.Tundra ? Swatch.TundraRock : b.biome == Biome.Desert ? Swatch.SandstoneDark : Swatch.RockMid;
            for (int i = 0; i < 8; i++)
            {
                if (!RingSpot(b, 3f, 13f, 0.6f, out Vector3 bone)) continue;
                using (b.Group("Osso", PartRole.Ground)) b.Box(bone + Vector3.up * 0.04f, Quaternion.Euler(0f, b.Range(0f, 180f), 0f), new Vector3(0.14f, 0.14f, b.Range(0.6f, 1.0f)), Swatch.Bone);
            }
            for (int i = 0; i < 3; i++)
            {
                if (!RingSpot(b, 4f, 12f, 0.5f, out Vector3 skull)) continue;
                using (b.Group("Cranio", PartRole.Prop)) b.Blob(skull + Vector3.up * 0.24f, new Vector3(0.4f, 0.32f, 0.45f), 0.12f, Swatch.Bone);
            }
            if (enemy.Contains("lobo") || enemy.Contains("yeti") || enemy.Contains("brutamonte"))
            {
                var den = new Vector3(0f, 0f, -12.2f);
                if (!b.TryReserve(den, new Vector2(3.4f, 1.8f), 0f, 0.3f)) return;
                Vector3 foot = PoiProps.Settle(b, den);
                using (b.Group("Covil", PartRole.Embedded))
                {
                    b.Blob(foot + new Vector3(-1.7f, 0.8f, 0f), new Vector3(1.6f, 1.6f, 1.5f), 0.15f, rock);
                    b.Blob(foot + new Vector3(1.7f, 0.8f, 0f), new Vector3(1.6f, 1.6f, 1.5f), 0.15f, rock);
                    b.Blob(foot + new Vector3(0f, 2.3f, 0f), new Vector3(2.6f, 0.9f, 1.4f), 0.15f, rock);
                    b.Collide(foot + new Vector3(-1.8f, 1f, 0f), new Vector3(2.2f, 2f, 2.2f));
                    b.Collide(foot + new Vector3(1.8f, 1f, 0f), new Vector3(2.2f, 2f, 2.2f));
                }
                b.Obstacle(den + new Vector3(-1.7f, 0f, 0f), 1.5f);
                b.Obstacle(den + new Vector3(1.7f, 0f, 0f), 1.5f);
            }
        }
    }
}
