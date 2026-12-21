using UnityEngine;

namespace Ilhado
{
    public static class PoiLandmarks
    {
        public static void Arena(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            b.Frame(site.info.position, site.yaw);
            Biome biome = b.biome;
            Swatch stone = biome == Biome.Desert ? Swatch.Sandstone : Swatch.StoneBlock;
            Swatch stoneDark = biome == Biome.Desert ? Swatch.SandstoneDark : Swatch.StoneBlockDark;
            const int pillars = 14;
            const float ring = 25f;
            bool previousStanding = false;
            Vector3 previousTop = Vector3.zero;
            Vector3 firstTop = Vector3.zero;
            bool firstStanding = false;
            for (int k = 0; k < pillars; k++)
            {
                float angle = k * Mathf.PI * 2f / pillars;
                b.ReserveRound(new Vector3(Mathf.Sin(angle) * ring, 0f, Mathf.Cos(angle) * ring), 1.35f);
            }
            var circle = b.Group("Circulo", PartRole.Structure);
            for (int k = 0; k < pillars; k++)
            {
                float angle = k * Mathf.PI * 2f / pillars;
                var position = new Vector3(Mathf.Sin(angle) * ring, 0f, Mathf.Cos(angle) * ring);
                bool broken = b.Chance(0.25f);
                float height = broken ? b.Range(1.4f, 2.6f) : b.Range(6.5f, 8.5f);
                bool lintel = biome == Biome.Island && !broken && previousStanding && b.Chance(0.6f);
                if (lintel) height = previousTop.y - 0.41f;
                switch (biome)
                {
                    case Biome.Tundra:
                        b.Frustum(position, 1.05f, 0.18f, height, 6, Swatch.Ice);
                        b.Frustum(position + new Vector3(0.7f, 0f, 0.3f), 0.55f, 0.08f, height * 0.55f, 5, Swatch.IceDark);
                        b.Blob(position + Vector3.up * 0.1f, new Vector3(1.5f, 0.45f, 1.5f), 0.1f, Swatch.Snow);
                        b.Collide(position + Vector3.up * height * 0.4f, new Vector3(1.4f, height * 0.8f, 1.4f));
                        break;
                    case Biome.Desert:
                        b.Box(position + Vector3.up * 0.25f, new Vector3(1.9f, 0.5f, 1.9f), stoneDark);
                        b.Frustum(position + Vector3.up * 0.5f, 0.9f, 0.55f, height, 4, stone);
                        if (!broken) b.Frustum(position + Vector3.up * (height + 0.5f), 0.55f, 0f, 1f, 4, Swatch.Gold);
                        b.Collide(position + Vector3.up * (height * 0.5f + 0.25f), new Vector3(1.4f, height + 0.5f, 1.4f));
                        break;
                    default:
                        b.Box(position + Vector3.up * 0.25f, new Vector3(1.8f, 0.5f, 1.8f), stoneDark);
                        b.Solid(position + Vector3.up * (height * 0.5f + 0.25f), new Vector3(1.3f, height, 1.3f), stone);
                        if (!broken) b.Box(position + Vector3.up * (height + 0.33f), new Vector3(1.44f, 0.16f, 1.44f), Swatch.TreantMoss);
                        break;
                }
                if (broken)
                {
                    float fallAngle = angle + b.Range(-0.6f, 0.6f);
                    Vector3 chunk = position + new Vector3(Mathf.Sin(fallAngle) * 2.4f, 0f, Mathf.Cos(fallAngle) * 2.4f);
                    float length = b.Range(2f, 3.2f);
                    float lyingYaw = b.Range(0f, 180f);
                    Quaternion lying = Quaternion.Euler(0f, lyingYaw, 90f) * Quaternion.Euler(0f, 0f, b.Range(-4f, 4f));
                    float lift = PoiProps.Lowest(b, chunk, 0f, length * 0.5f, length * 0.5f);
                    float extent = 0f;
                    for (int c = 0; c < 8; c++)
                    {
                        Vector3 corner = lying * new Vector3((c & 1) == 0 ? -0.55f : 0.55f, (c & 2) == 0 ? -length * 0.5f : length * 0.5f, (c & 4) == 0 ? -0.55f : 0.55f);
                        extent = Mathf.Max(extent, -corner.y);
                    }
                    chunk.y = lift + extent - 0.12f;
                    if (b.TryReserve(new Vector3(chunk.x, 0f, chunk.z), new Vector2(length * 0.5f + 0.1f, 0.65f), lyingYaw, 0f))
                    {
                        using (b.Group("Ruina", PartRole.Embedded))
                        {
                            b.Box(chunk, lying, new Vector3(1.1f, length, 1.1f), biome == Biome.Tundra ? Swatch.IceDark : stone);
                            b.CollideRotated(chunk, lying, new Vector3(1.1f, length, 1.1f));
                        }
                        b.Obstacle(chunk, 1f);
                    }
                }
                var top = new Vector3(position.x, height + (biome == Biome.Island ? 0.41f : 0.4f), position.z);
                if (lintel) Lintel(b, previousTop, top, stone);
                if (k == 0)
                {
                    firstTop = top;
                    firstStanding = !broken;
                }
                previousStanding = !broken;
                previousTop = top;
                b.Obstacle(position, 1f);
                b.MarkRound(position, 1f, stoneDark);
            }
            if (biome == Biome.Island && previousStanding && firstStanding && Mathf.Abs(previousTop.y - firstTop.y) < 0.01f) Lintel(b, previousTop, firstTop, stone);
            circle.Dispose();
            b.Frustum(Vector3.zero, 7.4f, 6.8f, 0.4f, 8, stoneDark);
            b.Frustum(Vector3.up * 0.4f, 4.4f, 4f, 0.4f, 8, stone);
            b.Collide(new Vector3(0f, 0.2f, 0f), new Vector3(10.2f, 0.4f, 10.2f));
            b.Collide(new Vector3(0f, 0.6f, 0f), new Vector3(6f, 0.4f, 6f));
            b.Solid(new Vector3(0f, 1.3f, 0f), new Vector3(2.4f, 1f, 1.4f), stoneDark);
            Swatch rune = biome == Biome.Tundra ? Swatch.Frost : biome == Biome.Desert ? Swatch.Gold : Swatch.Magic;
            b.Glow(new Vector3(0f, 1.82f, 0f), new Vector3(1.6f, 0.04f, 0.4f), rune);
            b.Glow(new Vector3(0f, 1.3f, 0.72f), new Vector3(1.8f, 0.12f, 0.04f), rune);
            b.Glow(new Vector3(0f, 1.3f, -0.72f), new Vector3(1.8f, 0.12f, 0.04f), rune);
            b.Obstacle(Vector3.zero, 1.4f);
            b.MarkRound(Vector3.zero, 7f, stoneDark);
            for (int k = 0; k < 4; k++)
            {
                float angle = (45f + k * 90f) * Mathf.Deg2Rad;
                var brazier = new Vector3(Mathf.Sin(angle) * 17f, 0f, Mathf.Cos(angle) * 17f);
                b.Cylinder(brazier, 0.45f, 1.1f, 8, stoneDark);
                b.Frustum(brazier + Vector3.up * 1.1f, 0.35f, 0.75f, 0.4f, 8, Swatch.MetalDark);
                b.GlowCylinder(brazier + Vector3.up * 1.32f, 0.62f, 0.06f, 8, Swatch.Ember);
                b.Collide(brazier + Vector3.up * 0.75f, new Vector3(1f, 1.5f, 1f));
                b.Obstacle(brazier, 0.8f);
                if (owner.torchPrefab != null) b.Place(owner.torchPrefab, brazier + Vector3.up * 1.5f, 0f);
            }
            Swatch rock = biome == Biome.Tundra ? Swatch.TundraRock : biome == Biome.Desert ? Swatch.SandstoneDark : Swatch.RockMid;
            for (int k = 0; k < 9; k++)
            {
                float angle = (k * 40f + b.Range(-10f, 10f)) * Mathf.Deg2Rad;
                float distance = b.Range(28.5f, 31f);
                float x = Mathf.Sin(angle) * distance;
                float z = Mathf.Cos(angle) * distance;
                float size = b.Range(1.4f, 2.3f);
                if (!b.TryReserve(new Vector3(x, 0f, z), new Vector2(size, size), 0f, 0.2f)) continue;
                var boulder = new Vector3(x, b.GroundAt(x, z) + size * 0.3f, z);
                using (b.Group("Rochedo", PartRole.Embedded)) b.Blob(boulder, new Vector3(size, size * 0.8f, size), 0.2f, rock);
                b.Collide(boulder, new Vector3(size * 1.4f, size * 1.2f, size * 1.4f));
                b.Obstacle(boulder, size);
            }
        }

        static void Lintel(PoiBuild b, Vector3 from, Vector3 to, Swatch swatch)
        {
            Vector3 delta = to - from;
            delta.y = 0f;
            float length = delta.magnitude;
            if (length < 0.5f) return;
            float y = Mathf.Min(from.y, to.y);
            Vector3 middle = (from + to) * 0.5f;
            middle.y = y + 0.36f;
            using (b.Group("Verga", PartRole.Structure, true)) b.Box(middle, Quaternion.LookRotation(delta / length), new Vector3(1.1f, 0.7f, length + 1.1f), swatch);
        }

        public static void Landmark(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            switch (b.biome)
            {
                case Biome.Tundra:
                    RadioTower(b, site, owner);
                    break;
                case Biome.Desert:
                    Pyramid(b, site, owner);
                    break;
                default:
                    Lighthouse(b, site, owner);
                    break;
            }
        }

        static void Lighthouse(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            b.Frame(site.info.position, site.yaw);
            var axis = new Vector3(0f, 0.2f, -1.5f);
            using (b.Role(PartRole.Foundation)) b.Solid(new Vector3(0f, -0.25f, -1.5f), new Vector3(8f, 0.9f, 8f), Swatch.StoneBlock);
            b.AddSurface(new Vector3(0f, 0f, -1.5f), new Vector2(4f, 4f), 0f, 0.2f);
            const int segments = 6;
            const float segment = 2.6f;
            for (int i = 0; i < segments; i++)
            {
                float bottom = Mathf.Lerp(2.6f, 1.7f, i / (float)segments);
                float top = Mathf.Lerp(2.6f, 1.7f, (i + 1) / (float)segments);
                b.Frustum(axis + Vector3.up * (i * segment), bottom, top, segment, 12, i % 2 == 0 ? Swatch.ClothWhite : Swatch.ClothRed);
            }
            b.Collide(axis + Vector3.up * (segments * segment * 0.5f), new Vector3(4.4f, segments * segment, 4.4f));
            b.Box(axis + new Vector3(0f, 1.15f, 2.55f), new Vector3(1.1f, 2.1f, 0.14f), Swatch.WoodDark);
            b.Box(axis + new Vector3(0f, 2.3f, 2.56f), new Vector3(1.4f, 0.16f, 0.16f), Swatch.ClothWhite);
            for (int i = 1; i < 5; i++)
            {
                float height = i * 3.2f + 1.2f;
                float radius = Mathf.Lerp(2.6f, 1.7f, height / (segments * segment));
                b.Box(axis + new Vector3(0f, height, radius - 0.02f), new Vector3(0.45f, 0.7f, 0.12f), Swatch.Glass);
            }
            b.Frustum(axis + Vector3.up * (segments * segment), 2.5f, 2.5f, 0.25f, 12, Swatch.MetalDark);
            for (int i = 0; i < 12; i++)
            {
                float angle = i * Mathf.PI * 2f / 12f;
                b.Box(axis + new Vector3(Mathf.Sin(angle) * 2.35f, segments * segment + 0.75f, Mathf.Cos(angle) * 2.35f), new Vector3(0.07f, 1f, 0.07f), Swatch.MetalDark);
                float next = (i + 1) * Mathf.PI * 2f / 12f;
                b.Beam(axis + new Vector3(Mathf.Sin(angle) * 2.35f, segments * segment + 1.2f, Mathf.Cos(angle) * 2.35f), axis + new Vector3(Mathf.Sin(next) * 2.35f, segments * segment + 1.2f, Mathf.Cos(next) * 2.35f), 0.06f, 0.06f, Swatch.MetalDark);
            }
            for (int i = 0; i < 12; i++)
            {
                Quaternion turn = Quaternion.Euler(0f, i * 30f, 0f);
                b.Glass(axis + turn * new Vector3(0f, 0f, 1.207f) + Vector3.up * (segments * segment + 1.25f), turn, new Vector3(0.647f, 2f, 0.03f), Swatch.Glass);
            }
            b.Cylinder(axis + Vector3.up * (segments * segment + 0.24f), 0.2f, 0.6f, 8, Swatch.MetalDark);
            b.Glow(axis + Vector3.up * (segments * segment + 1.2f), new Vector3(0.8f, 0.8f, 0.8f), Swatch.Flash);
            b.Frustum(axis + Vector3.up * (segments * segment + 2.25f), 1.6f, 0f, 1.5f, 12, Swatch.RoofRed);
            b.Box(axis + Vector3.up * (segments * segment + 3.9f), new Vector3(0.15f, 0.5f, 0.15f), Swatch.Gold);
            if (owner.beaconPrefab != null) b.Place(owner.beaconPrefab, axis + Vector3.up * (segments * segment + 1.2f), 0f);
            b.Obstacle(axis, 2.8f);
            b.MarkRound(axis, 2.6f, Swatch.ClothRed);
            b.Crate(new Vector3(2f, 0.2f, 1.2f), 25f, false);
            BuildingStyle style = PoiStyles.IslandHouse(b);
            style.finish = WallFinish.Plaster;
            style.wall = Swatch.PlasterWhite;
            style.roof = Swatch.RoofTile;
            style.roofAlt = Swatch.RoofTileDark;
            style.shutter = Swatch.ClothBlue;
            style.porch = false;
            style.chimney = true;
            PoiBuildings.Build(b, b.World(new Vector3(-6.2f, 0f, 6.0f)), site.yaw, new BuildingSpec { kind = BuildingKind.Cabin, width = 6.0f, depth = 5.0f, style = style, crates = 1 });
            b.Frame(site.info.position, site.yaw);
            PoiProps.Bench(b, PoiProps.Settle(b, new Vector3(3.6f, 0f, 1.8f)), -60f);
            PoiProps.Barrels(b, new Vector3(4.6f, 0f, 5.2f), 2);
            b.Reserve(new Vector3(-6.2f, 0f, 6.0f), new Vector2(3.8f, 3.4f), 0f);
            b.Reserve(new Vector3(0f, 0f, -1.5f), new Vector2(4.4f, 4.4f), 0f);
            for (int i = 0; i < 5; i++)
            {
                float angle = b.Range(0f, Mathf.PI * 2f);
                float x = Mathf.Sin(angle) * b.Range(9f, 12f);
                float z = Mathf.Cos(angle) * b.Range(9f, 12f);
                float size = b.Range(0.8f, 1.5f);
                if (!b.TryReserve(new Vector3(x, 0f, z), new Vector2(size, size), 0f, 0.3f)) continue;
                using (b.Group("Pedra", PartRole.Embedded)) b.Blob(new Vector3(x, b.GroundAt(x, z) + size * 0.25f, z), new Vector3(size, size * 0.7f, size), 0.2f, Swatch.RockMid);
            }
        }

        static void RadioTower(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            b.Frame(site.info.position, site.yaw);
            var foot = new Vector3(0f, 0f, -2.5f);
            const int sections = 8;
            const float sectionHeight = 3.4f;
            for (int k = 0; k < sections; k++)
            {
                float y0 = k * sectionHeight;
                float y1 = y0 + sectionHeight;
                float h0 = Mathf.Lerp(2.5f, 0.7f, k / (float)sections);
                float h1 = Mathf.Lerp(2.5f, 0.7f, (k + 1) / (float)sections);
                Swatch paint = k % 2 == 0 ? Swatch.ClothRed : Swatch.ClothWhite;
                for (int corner = 0; corner < 4; corner++)
                {
                    float sx = corner == 0 || corner == 3 ? -1f : 1f;
                    float sz = corner < 2 ? -1f : 1f;
                    var bottom = foot + new Vector3(sx * h0, y0, sz * h0);
                    var top = foot + new Vector3(sx * h1, y1, sz * h1);
                    b.Beam(bottom, top, 0.22f, 0.22f, paint);
                    int nextCorner = (corner + 1) % 4;
                    float tx = nextCorner == 0 || nextCorner == 3 ? -1f : 1f;
                    float tz = nextCorner < 2 ? -1f : 1f;
                    var nextBottom = foot + new Vector3(tx * h0, y0, tz * h0);
                    var nextTop = foot + new Vector3(tx * h1, y1, tz * h1);
                    b.Beam(bottom, nextTop, 0.09f, 0.09f, Swatch.MetalLight);
                    b.Beam(nextBottom, top, 0.09f, 0.09f, Swatch.MetalLight);
                    b.Beam(top, nextTop, 0.12f, 0.12f, paint);
                }
                if (k == 3) b.Box(foot + Vector3.up * y1, new Vector3(h1 * 2f + 0.5f, 0.2f, h1 * 2f + 0.5f), Swatch.MetalDark);
            }
            float mastBase = sections * sectionHeight;
            b.Box(foot + Vector3.up * (mastBase + 0.06f), new Vector3(1.62f, 0.12f, 1.62f), Swatch.MetalDark);
            b.Cylinder(foot + Vector3.up * (mastBase + 0.1f), 0.1f, 4.9f, 6, Swatch.ClothWhite);
            b.Beam(foot + new Vector3(-1.2f, mastBase + 2f, 0f), foot + new Vector3(1.2f, mastBase + 2f, 0f), 0.06f, 0.06f, Swatch.MetalLight);
            b.Beam(foot + new Vector3(0f, mastBase + 3.2f, -0.9f), foot + new Vector3(0f, mastBase + 3.2f, 0.9f), 0.06f, 0.06f, Swatch.MetalLight);
            b.Glow(foot + Vector3.up * (mastBase + 5.05f), new Vector3(0.25f, 0.25f, 0.25f), Swatch.Red);
            if (owner.blinkPrefab != null) b.Place(owner.blinkPrefab, foot + Vector3.up * (mastBase + 5.1f), 0f);
            for (int corner = 0; corner < 4; corner++)
            {
                float sx = corner == 0 || corner == 3 ? -1f : 1f;
                float sz = corner < 2 ? -1f : 1f;
                b.Collide(foot + new Vector3(sx * 2.2f, 3.4f, sz * 2.2f), new Vector3(0.45f, 6.8f, 0.45f));
                b.Solid(foot + new Vector3(sx * 2.5f, 0.2f, sz * 2.5f), new Vector3(0.9f, 0.4f, 0.9f), Swatch.ConcreteDark);
                b.Obstacle(foot + new Vector3(sx * 2.4f, 0f, sz * 2.4f), 0.6f);
            }
            b.MarkRound(foot, 2.6f, Swatch.ClothRed);
            BuildingStyle style = PoiStyles.TundraHouse(b);
            style.finish = WallFinish.Siding;
            style.wall = Swatch.TimberRed;
            style.wallAlt = Swatch.TimberRedDark;
            style.trim = Swatch.White;
            style.roof = Swatch.MetalPlateDark;
            style.roofAlt = Swatch.MetalDark;
            style.porch = false;
            style.chimney = true;
            PoiBuildings.Build(b, b.World(new Vector3(6.4f, 0f, 4.6f)), site.yaw - 90f, new BuildingSpec { kind = BuildingKind.Cabin, width = 6.2f, depth = 5.0f, style = style, crates = 2 });
            b.Frame(site.info.position, site.yaw);
            b.Reserve(new Vector3(6.4f, 0f, 4.6f), new Vector2(3.4f, 4.4f), 0f);
            var dish = new Vector3(-6f, 0f, 4f);
            b.Cylinder(dish, 0.16f, 2.2f, 6, Swatch.MetalDark);
            b.Blob(dish + Vector3.up * 2.5f, new Vector3(1.5f, 0.35f, 1.5f), 0f, Swatch.ClothWhite);
            b.Beam(dish + Vector3.up * 2.7f, dish + new Vector3(0f, 3.6f, 0.6f), 0.06f, 0.06f, Swatch.MetalDark);
            b.Collide(dish + Vector3.up * 1.1f, new Vector3(0.35f, 2.2f, 0.35f));
            b.Obstacle(dish, 0.5f);
            var generator = new Vector3(-5.5f, 0f, -6.5f);
            b.Solid(generator + Vector3.up * 0.6f, new Vector3(2f, 1.2f, 1.2f), Swatch.ClothYellow);
            b.Box(generator + new Vector3(0.6f, 1.5f, 0f), new Vector3(0.18f, 0.6f, 0.18f), Swatch.MetalDark);
            b.Obstacle(generator, 1.1f);
            PoiProps.Barrels(b, generator + new Vector3(2.4f, 0f, 0.4f), 2);
            b.Reserve(generator + new Vector3(0.8f, 0f, 0.2f), new Vector2(2.6f, 1.4f), 0f);
            b.Reserve(dish, new Vector2(1.6f, 1.6f), 0f);
            const float fence = 11.5f;
            using (b.Group("Alambrado", PartRole.Prop))
            {
                PoiProps.Fence(b, new Vector3(-fence, 0f, fence), new Vector3(-1.6f, 0f, fence), FenceKind.Wire, Swatch.MetalLight);
                PoiProps.Fence(b, new Vector3(1.6f, 0f, fence), new Vector3(fence, 0f, fence), FenceKind.Wire, Swatch.MetalLight);
                PoiProps.Fence(b, new Vector3(-fence, 0f, -fence), new Vector3(fence, 0f, -fence), FenceKind.Wire, Swatch.MetalLight);
                PoiProps.Fence(b, new Vector3(-fence, 0f, -fence), new Vector3(-fence, 0f, fence), FenceKind.Wire, Swatch.MetalLight);
                PoiProps.Fence(b, new Vector3(fence, 0f, -fence), new Vector3(fence, 0f, fence), FenceKind.Wire, Swatch.MetalLight);
            }
            for (int i = 0; i < 6; i++)
            {
                float x = b.Range(-9f, 9f);
                float z = b.Range(-9f, 9f);
                if (Mathf.Abs(x) < 3.5f && z < 1.5f && z > -6.5f) continue;
                if (!b.TryReserve(new Vector3(x, 0f, z), new Vector2(0.8f, 0.7f), 0f, 0.2f)) continue;
                b.Blob(new Vector3(x, b.GroundAt(x, z) + 0.1f, z), new Vector3(b.Range(0.7f, 1.4f), 0.4f, b.Range(0.7f, 1.2f)), 0.15f, Swatch.Snow);
            }
        }

        static Vector3 OnGround(PoiBuild b, float x, float z) => new Vector3(x, b.GroundAt(x, z), z);

        static void Pyramid(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            b.Frame(site.info.position, site.yaw);
            const int levels = 10;
            const float baseHalf = 13f;
            const float inset = 1.15f;
            for (int k = 0; k < levels; k++)
            {
                float half = baseHalf - k * inset;
                PyramidLevel(b, half, k, Swatch.Sandstone, k <= 3, k <= 2);
            }
            float topHalf = baseHalf - (levels - 1) * inset;
            SquarePyramid(b, new Vector3(0f, levels, 0f), topHalf, 1.8f, Swatch.Gold);
            b.Collide(new Vector3(0f, levels + 0.5f, 0f), new Vector3(topHalf * 1.2f, 1f, topHalf * 1.2f));
            using (b.Role(PartRole.Foundation))
            {
                b.Box(new Vector3(0f, -0.1f, 0f), new Vector3(5.9f, 0.4f, 5.9f), Swatch.SandstoneDark);
                b.Box(new Vector3(8f, -0.1f, 0f), new Vector3(10f, 0.4f, 2.1f), Swatch.SandstoneDark);
            }
            for (int side = -1; side <= 1; side += 2) b.Solid(new Vector3(baseHalf + 0.35f, 1.5f, side * 1.55f), new Vector3(0.8f, 3f, 0.7f), Swatch.SandstoneDark);
            b.Solid(new Vector3(baseHalf + 0.35f, 3.25f, 0f), new Vector3(0.9f, 0.5f, 3.9f), Swatch.SandstoneDark);
            b.Glow(new Vector3(baseHalf + 0.82f, 3.25f, 0f), new Vector3(0.04f, 0.18f, 2.4f), Swatch.Gold);
            b.Solid(new Vector3(0f, 0.6f, -1.7f), new Vector3(2.2f, 1f, 1f), Swatch.MummyCloth);
            b.Box(new Vector3(0f, 1.14f, -1.7f), new Vector3(2.3f, 0.08f, 1.08f), Swatch.Gold);
            for (int i = 0; i < 3; i++) b.Blob(new Vector3(-2.2f + i * 0.5f, 0.25f, -2.4f), new Vector3(0.35f, 0.22f, 0.3f), 0.15f, Swatch.Gold);
            b.Crate(new Vector3(-2f, 0.1f, 1.9f), 0f, false);
            b.Crate(new Vector3(2f, 0.1f, 1.9f), 0f, false);
            if (owner.torchPrefab != null) b.Place(owner.torchPrefab, new Vector3(-2.75f, 1.8f, 0f), 90f);
            b.Frame(b.World(new Vector3(0f, 0f, baseHalf + 2.6f)), site.yaw + 180f);
            SolidStairs(b, baseHalf + 2.6f - topHalf, levels, 3.2f, Swatch.Sandstone);
            b.Frame(site.info.position, site.yaw);
            b.ObstacleBox(Vector3.zero, baseHalf * 2f, baseHalf * 2f);
            b.Mark(Vector3.zero, baseHalf * 2f, baseHalf * 2f, Swatch.Sandstone);
            b.Mark(new Vector3(0f, 0f, baseHalf * 0.6f + 1.3f), 3.2f, baseHalf + 2.6f - topHalf, Swatch.SandstoneDark);
            for (int i = 0; i < 4; i++)
            {
                float sx = i % 2 == 0 ? -1f : 1f;
                float sz = i < 2 ? -1f : 1f;
                var corner = new Vector3(sx * (baseHalf + 1.5f), 0f, sz * (baseHalf + 1.5f));
                corner.y = b.GroundAt(corner.x, corner.z);
                using (b.Role(PartRole.Embedded)) b.Blob(corner, new Vector3(2.6f, 0.8f, 2.4f), 0.12f, Swatch.DesertSand);
            }
            var statue = new Vector3(-6f, 0f, baseHalf + 4f);
            statue.y = b.GroundAt(statue.x, statue.z);
            b.Solid(statue + Vector3.up * 0.5f, new Vector3(1.4f, 1f, 1.4f), Swatch.SandstoneDark);
            b.Solid(statue + Vector3.up * 2.1f, new Vector3(0.9f, 2.2f, 0.7f), Swatch.Sandstone);
            b.Box(statue + Vector3.up * 3.55f, new Vector3(0.7f, 0.7f, 0.7f), Swatch.Sandstone);
            b.Box(statue + new Vector3(0f, 3.83f, 0f), new Vector3(1.1f, 0.25f, 0.9f), Swatch.Gold);
            b.Obstacle(statue, 0.9f);
        }

        static void SolidStairs(PoiBuild b, float run, float rise, float width, Swatch swatch)
        {
            int steps = Mathf.Max(2, Mathf.CeilToInt(rise / 0.3f));
            float stepRun = run / steps;
            float stepRise = rise / steps;
            for (int i = 0; i < steps; i++)
            {
                float height = stepRise * (i + 1);
                using (b.Role(i == 0 ? PartRole.Foundation : PartRole.Structure)) b.Box(new Vector3(0f, height * 0.5f, stepRun * (i + 0.5f)), new Vector3(width, height, stepRun), swatch);
            }
            float angle = Mathf.Atan2(rise, run) * Mathf.Rad2Deg;
            float length = Mathf.Sqrt(run * run + rise * rise);
            Quaternion rotation = Quaternion.Euler(-angle, 0f, 0f);
            Vector3 center = new Vector3(0f, rise * 0.5f + stepRise * 0.5f, run * 0.5f) + rotation * Vector3.down * 0.06f;
            b.CollideRotated(center, rotation, new Vector3(width, 0.12f, length));
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 rail = new Vector3(side * (width * 0.5f + 0.17f), rise * 0.5f + 0.32f, run * 0.5f);
                b.Box(rail, rotation, new Vector3(0.34f, 0.62f, length + 0.3f), Swatch.SandstoneDark);
                b.CollideRotated(rail, rotation, new Vector3(0.34f, 0.62f, length + 0.3f));
            }
        }

        static void PyramidLevel(PoiBuild b, float half, int level, Swatch swatch, bool chamber, bool corridor)
        {
            float y = level;
            if (!chamber)
            {
                b.Solid(new Vector3(0f, y + 0.5f, 0f), new Vector3(half * 2f, 1f, half * 2f), swatch);
                return;
            }
            const float hole = 3f;
            const float passage = 1.1f;
            Rect(b, new Vector4(-half, half, -half, -hole), y, swatch);
            Rect(b, new Vector4(-half, half, hole, half), y, swatch);
            Rect(b, new Vector4(-half, -hole, -hole, hole), y, swatch);
            if (corridor)
            {
                Rect(b, new Vector4(hole, half, -hole, -passage), y, swatch);
                Rect(b, new Vector4(hole, half, passage, hole), y, swatch);
            }
            else
            {
                Rect(b, new Vector4(hole, half, -hole, hole), y, swatch);
            }
        }

        static void Rect(PoiBuild b, Vector4 area, float y, Swatch swatch)
        {
            if (area.y - area.x < 0.05f || area.w - area.z < 0.05f) return;
            b.Solid(new Vector3((area.x + area.y) * 0.5f, y + 0.5f, (area.z + area.w) * 0.5f), new Vector3(area.y - area.x, 1f, area.w - area.z), swatch);
        }

        static void SquarePyramid(PoiBuild b, Vector3 bottom, float half, float height, Swatch swatch)
        {
            Vector3 apex = bottom + Vector3.up * height;
            Vector3 a = bottom + new Vector3(-half, 0f, -half);
            Vector3 c = bottom + new Vector3(half, 0f, -half);
            Vector3 d = bottom + new Vector3(half, 0f, half);
            Vector3 e = bottom + new Vector3(-half, 0f, half);
            Vector3 inside = bottom + Vector3.up * (height * 0.3f);
            b.kit.TriangleAround(a, c, apex, inside, swatch);
            b.kit.TriangleAround(c, d, apex, inside, swatch);
            b.kit.TriangleAround(d, e, apex, inside, swatch);
            b.kit.TriangleAround(e, a, apex, inside, swatch);
        }
    }
}
