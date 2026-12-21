using UnityEngine;

namespace Ilhado
{
    public static partial class PoiLandmarks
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
                        b.Skip(1);
                        PoiRelics.IceSpire(new ItemFrame(b, position, 0f), height, PoiGoods.Seed(b, position));
                        b.Collide(position + Vector3.up * height * 0.4f, new Vector3(1.4f, height * 0.8f, 1.4f));
                        break;
                    case Biome.Desert:
                        PoiRelics.Obelisk(new ItemFrame(b, position, 0f), height, broken, PoiGoods.Seed(b, position));
                        b.Collide(position + Vector3.up * (height * 0.5f + 0.25f), new Vector3(1.4f, height + 0.5f, 1.4f));
                        break;
                    default:
                        PoiRelics.MossStone(new ItemFrame(b, position, 0f), height, broken, PoiGoods.Seed(b, position));
                        b.Collide(position + Vector3.up * (height * 0.5f + 0.25f), new Vector3(1.3f, height, 1.3f));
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
                            PoiRelics.Fallen(new ItemFrame(b, chunk, lying), length, biome == Biome.Tundra ? Swatch.IceDark : stone, PoiGoods.Seed(b, chunk));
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
            b.Collide(new Vector3(0f, 0.2f, 0f), new Vector3(10.2f, 0.4f, 10.2f));
            b.Collide(new Vector3(0f, 0.6f, 0f), new Vector3(6f, 0.4f, 6f));
            b.Collide(new Vector3(0f, 1.3f, 0f), new Vector3(2.4f, 1f, 1.4f));
            Swatch rune = biome == Biome.Tundra ? Swatch.Frost : biome == Biome.Desert ? Swatch.Gold : Swatch.Magic;
            using (b.Group("Altar de pedra", PartRole.Structure))
            {
                PoiRelics.Dais(new ItemFrame(b, Vector3.zero, 0f), stone, stoneDark, rune);
                PoiRelics.Shrine(new ItemFrame(b, Vector3.zero, 0f), stone, stoneDark, rune);
                b.Glow(new Vector3(0f, 1.82f, 0f), new Vector3(1.6f, 0.04f, 0.4f), rune);
                b.Glow(new Vector3(0f, 1.08f, 0.575f), new Vector3(1.8f, 0.05f, 0.04f), rune);
                b.Glow(new Vector3(0f, 1.08f, -0.575f), new Vector3(1.8f, 0.05f, 0.04f), rune);
            }
            b.Obstacle(Vector3.zero, 1.4f);
            b.MarkRound(Vector3.zero, 7f, stoneDark);
            for (int k = 0; k < 4; k++)
            {
                float angle = (45f + k * 90f) * Mathf.Deg2Rad;
                var brazier = new Vector3(Mathf.Sin(angle) * 17f, 0f, Mathf.Cos(angle) * 17f);
                PoiRelics.Brazier(new ItemFrame(b, brazier, 0f), stoneDark, k * 17 + 3);
                b.GlowCylinder(brazier + Vector3.up * 1.32f, 0.62f, 0.06f, 8, Swatch.Ember);
                b.Collide(brazier + Vector3.up * 0.75f, new Vector3(1f, 1.5f, 1f));
                b.Obstacle(brazier, 0.8f);
                if (owner.torchPrefab != null) b.Place(owner.torchPrefab, brazier + Vector3.up * 1.5f, 0f);
            }
            for (int k = 0; k < 9; k++)
            {
                float angle = (k * 40f + b.Range(-10f, 10f)) * Mathf.Deg2Rad;
                float distance = b.Range(28.5f, 31f);
                float x = Mathf.Sin(angle) * distance;
                float z = Mathf.Cos(angle) * distance;
                float size = b.Range(1.4f, 2.3f);
                if (!b.TryReserve(new Vector3(x, 0f, z), new Vector2(size, size), 0f, 0.2f)) continue;
                var boulder = new Vector3(x, b.GroundAt(x, z) + size * 0.3f, z);
                b.Skip(1);
                using (b.Group("Rochedo", PartRole.Embedded)) Boulder(new ItemFrame(b, boulder, 0f), size, PoiGoods.Seed(b, boulder));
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
            var f = new ItemFrame(b, middle, Quaternion.LookRotation(delta / length));
            using (b.Group("Verga", PartRole.Structure, true))
            {
                f.Block(Vector3.zero, new Vector3(1.16f, 0.7f, length + 1.1f), 0.06f, swatch);
                using (b.Role(PartRole.Vegetation)) f.Cushion(new Vector3(0f, 0.36f, length * 0.12f), new Vector3(1.02f, 0.14f, length * 0.62f), 0.06f, Swatch.TreantMoss, Swatch.MossGreen, Swatch.LeafDark);
            }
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
            b.Collide(axis + Vector3.up * (segments * segment * 0.5f), new Vector3(4.4f, segments * segment, 4.4f));
            using (b.Group("Torre do farol", PartRole.Structure)) LighthouseTower(new ItemFrame(b, axis, 0f), segments * segment);
            for (int i = 0; i < 12; i++)
            {
                Quaternion turn = Quaternion.Euler(0f, i * 30f, 0f);
                b.Glass(axis + turn * new Vector3(0f, 0f, 1.207f) + Vector3.up * (segments * segment + 1.25f), turn, new Vector3(0.647f, 2f, 0.03f), Swatch.Glass);
            }
            b.Glow(axis + Vector3.up * (segments * segment + 1.2f), new Vector3(0.8f, 0.8f, 0.8f), Swatch.Flash);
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
                b.Skip(1);
                var stone = new Vector3(x, b.GroundAt(x, z) + size * 0.25f, z);
                using (b.Group("Pedra", PartRole.Embedded)) Boulder(new ItemFrame(b, stone, 0f), size * 0.94f, PoiGoods.Seed(b, stone));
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
            b.Skip(1);
            Antenna(new ItemFrame(b, dish, -35f));
            b.Collide(dish + Vector3.up * 1.1f, new Vector3(0.35f, 2.2f, 0.35f));
            b.Obstacle(dish, 0.5f);
            var generator = new Vector3(-5.5f, 0f, -6.5f);
            b.Collide(generator + Vector3.up * 0.6f, new Vector3(2f, 1.2f, 1.2f));
            PoiStructures.GeneratorBody(new ItemFrame(b, generator, 0f));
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
                float rx = b.Range(0.7f, 1.4f);
                float rz = b.Range(0.7f, 1.2f);
                b.Skip(1);
                var drift = new ItemFrame(b, new Vector3(x, b.GroundAt(x, z), z), 0f);
                using (b.Role(PartRole.Ground)) drift.Mottled(new Vector3(0f, 0.04f, 0f), Quaternion.identity, new Vector3(rx, 0.42f, rz), 2, 0.07f, i + 7, Swatch.Snow, Swatch.White, Swatch.SnowShadow);
            }
        }

        static Vector3 OnGround(PoiBuild b, float x, float z) => new Vector3(x, b.GroundAt(x, z), z);

        static void Pyramid(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            b.Frame(site.info.position, site.yaw);
            const int levels = 10;
            const float baseHalf = 13f;
            const float inset = 1.15f;
            float topHalf = baseHalf - (levels - 1) * inset;
            int pyramid;
            using (b.Group("Piramide", PartRole.Structure))
            {
                pyramid = b.group;
                for (int k = 0; k < levels; k++)
                {
                    float half = baseHalf - k * inset;
                    PyramidLevel(b, half, k, Swatch.Sandstone, k <= 3, k <= 2);
                }
                Capstone(new ItemFrame(b, new Vector3(0f, levels, 0f), 0f), topHalf, 1.8f);
                b.Collide(new Vector3(0f, levels + 0.5f, 0f), new Vector3(topHalf * 1.2f, 1f, topHalf * 1.2f));
                using (b.Role(PartRole.Foundation))
                {
                    b.Box(new Vector3(0f, -0.1f, 0f), new Vector3(5.9f, 0.4f, 5.9f), Swatch.SandstoneDark);
                    b.Box(new Vector3(8f, -0.1f, 0f), new Vector3(10f, 0.4f, 2.1f), Swatch.SandstoneDark);
                }
                Portal(b, baseHalf);
                b.Glow(new Vector3(baseHalf + 0.82f, 3.25f, 0f), new Vector3(0.04f, 0.18f, 2.4f), Swatch.Gold);
                b.Collide(new Vector3(0f, 0.6f, -1.7f), new Vector3(2.2f, 1f, 1f));
                PoiRelics.Sarcophagus(new ItemFrame(b, new Vector3(0f, 0.1f, -1.7f), 90f), 1.06f, 1.04f, 2.3f);
                b.Skip(3);
                for (int i = 0; i < 3; i++) PoiRelics.GoldHeap(new ItemFrame(b, new Vector3(-2.2f + i * 0.5f, 0.1f, -2.4f), 0f), Vector3.zero, i == 1 ? 1.05f : 0.8f, i * 7 + 2);
                Chamber(b);
            }
            b.Crate(new Vector3(-2f, 0.1f, 1.9f), 0f, false);
            b.Crate(new Vector3(2f, 0.1f, 1.9f), 0f, false);
            if (owner.torchPrefab != null) b.Place(owner.torchPrefab, new Vector3(-2.75f, 1.8f, 0f), 90f);
            b.Frame(b.World(new Vector3(0f, 0f, baseHalf + 2.6f)), site.yaw + 180f);
            using (b.Group("Escadaria", PartRole.Structure, pyramid)) SolidStairs(b, baseHalf + 2.6f - topHalf, levels, 3.2f, Swatch.Sandstone);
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
                b.Skip(1);
                var drift = new ItemFrame(b, corner, 0f);
                using (b.Group("Duna", PartRole.Embedded, pyramid)) drift.Mottled(Vector3.zero, Quaternion.identity, new Vector3(2.6f, 0.8f, 2.4f), 2, 0.06f, i + 3, Swatch.DesertSand, Swatch.DuneLight, Swatch.DuneShadow);
            }
            var statue = new Vector3(-6f, 0f, baseHalf + 4f);
            statue.y = b.GroundAt(statue.x, statue.z);
            b.Collide(statue + Vector3.up * 0.5f, new Vector3(1.4f, 1f, 1.4f));
            b.Collide(statue + Vector3.up * 2.1f, new Vector3(0.9f, 2.2f, 0.7f));
            using (b.Group("Colosso", PartRole.Structure)) PoiRelics.Colossus(new ItemFrame(b, statue, 0f));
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
                var step = new ItemFrame(b, new Vector3(0f, 0f, stepRun * (i + 0.5f)), 0f);
                Swatch tone = i % 3 == 1 ? Swatch.SandstoneDark : swatch;
                float skirt = Mathf.Max(0f, height - stepRise - 0.06f);
                using (b.Role(i == 0 ? PartRole.Foundation : PartRole.Structure))
                {
                    step.Stand(new Vector3(0f, skirt, 0f), Quaternion.identity, new Vector3(width, height - skirt, stepRun), 0.03f, tone, PoiTones.Light(swatch));
                    if (skirt > 0f) step.Faces(new Vector3(0f, skirt * 0.5f, 0f), new Vector3(width, skirt, stepRun), tone, PoiBuild.faceLeft | PoiBuild.faceRight);
                }
            }
            float angle = Mathf.Atan2(rise, run) * Mathf.Rad2Deg;
            float length = Mathf.Sqrt(run * run + rise * rise);
            Quaternion rotation = Quaternion.Euler(-angle, 0f, 0f);
            Vector3 center = new Vector3(0f, rise * 0.5f + stepRise * 0.5f, run * 0.5f) + rotation * Vector3.down * 0.06f;
            b.CollideRotated(center, rotation, new Vector3(width, 0.12f, length));
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 rail = new Vector3(side * (width * 0.5f + 0.17f), rise * 0.5f + 0.32f, run * 0.5f);
                Balustrade(new ItemFrame(b, rail, rotation), length + 0.3f);
                b.CollideRotated(rail, rotation, new Vector3(0.34f, 0.62f, length + 0.3f));
            }
        }

        static void PyramidLevel(PoiBuild b, float half, int level, Swatch swatch, bool chamber, bool corridor)
        {
            var f = new ItemFrame(b, new Vector3(0f, level, 0f), 0f);
            if (!chamber)
            {
                using (f.Piece(swatch))
                {
                    Courses(f, half, level, swatch, corridor);
                    f.Faces(new Vector3(0f, 0.5f, 0f), new Vector3(half * 2f - 0.3f, 1f, half * 2f - 0.3f), PoiTones.Dark(swatch), PoiBuild.faceAll & ~PoiBuild.faceTop);
                    b.Collide(new Vector3(0f, level + 0.5f, 0f), new Vector3(half * 2f, 1f, half * 2f));
                }
                return;
            }
            Courses(f, half, level, swatch, corridor);
            const float hole = 3f;
            const float passage = 1.1f;
            Rect(f, new Vector4(-half, half, -half, -hole), half, swatch);
            Rect(f, new Vector4(-half, half, hole, half), half, swatch);
            Rect(f, new Vector4(-half, -hole, -hole, hole), half, swatch);
            if (corridor)
            {
                Rect(f, new Vector4(hole, half, -hole, -passage), half, swatch);
                Rect(f, new Vector4(hole, half, passage, hole), half, swatch);
            }
            else
            {
                Rect(f, new Vector4(hole, half, -hole, hole), half, swatch);
            }
        }

        static void Rect(ItemFrame f, Vector4 area, float half, Swatch swatch)
        {
            if (area.y - area.x < 0.05f || area.w - area.z < 0.05f) return;
            f.Solid(new Vector3((area.x + area.y) * 0.5f, 0.5f, (area.z + area.w) * 0.5f), new Vector3(area.y - area.x, 1f, area.w - area.z));
            float rim = half - 0.15f;
            float x0 = Mathf.Max(area.x, -rim);
            float x1 = Mathf.Min(area.y, rim);
            float z0 = Mathf.Max(area.z, -rim);
            float z1 = Mathf.Min(area.w, rim);
            f.Faces(new Vector3((x0 + x1) * 0.5f, 0.5f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, 1f, z1 - z0), swatch, PoiBuild.faceAll & ~(PoiBuild.faceTop | PoiBuild.faceBottom));
        }
    }
}
