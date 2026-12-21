using UnityEngine;

namespace Ilhado
{
    public enum FenceKind : byte
    {
        Picket,
        Rail,
        Wire,
        Stone,
        Adobe,
        Palisade
    }

    public static class PoiProps
    {
        public static float Lowest(PoiBuild b, Vector3 center, float yaw, float halfX, float halfZ)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            float lowest = b.GroundAt(center.x, center.z);
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    Vector3 corner = center + rotation * new Vector3(sx * halfX, 0f, sz * halfZ);
                    lowest = Mathf.Min(lowest, b.GroundAt(corner.x, corner.z));
                }
            }
            return lowest;
        }

        public static float Highest(PoiBuild b, Vector3 center, float yaw, float halfX, float halfZ)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            float highest = b.GroundAt(center.x, center.z);
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    Vector3 corner = center + rotation * new Vector3(sx * halfX, 0f, sz * halfZ);
                    highest = Mathf.Max(highest, b.GroundAt(corner.x, corner.z));
                }
            }
            return highest;
        }

        public static Vector3 Settle(PoiBuild b, Vector3 local) => new Vector3(local.x, b.GroundAt(local.x, local.z), local.z);

        public static void Fence(PoiBuild b, Vector3 from, Vector3 to, FenceKind kind, Swatch swatch)
        {
            Vector3 flat = to - from;
            flat.y = 0f;
            float length = flat.magnitude;
            if (length < 0.3f) return;
            Vector3 direction = flat / length;
            float spacing = kind == FenceKind.Stone || kind == FenceKind.Adobe ? 1.2f : kind == FenceKind.Palisade ? 0.24f : 2.1f;
            int segments = Mathf.Max(1, Mathf.CeilToInt(length / spacing));
            float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            Quaternion facing = Quaternion.Euler(0f, yaw, 0f);
            using (b.Group("Cerca", PartRole.Prop, true))
            {
                if (kind == FenceKind.Palisade)
                {
                    Palisade(b, from, direction, length, segments, swatch);
                    return;
                }
                Vector3 previous = Vector3.zero;
                for (int i = 0; i <= segments; i++)
                {
                    Vector3 point = from + direction * (length * i / segments);
                    point.y = b.GroundAt(point.x, point.z);
                    if (kind == FenceKind.Stone || kind == FenceKind.Adobe)
                    {
                        if (i > 0) WallSegment(b, previous, point, kind, swatch);
                        previous = point;
                        continue;
                    }
                    Post(b, point, kind, swatch);
                    if (i > 0) Rails(b, previous, point, kind, swatch, facing);
                    previous = point;
                }
                b.ObstacleLine(from, to, 0.3f);
            }
        }

        static void Post(PoiBuild b, Vector3 point, FenceKind kind, Swatch swatch)
        {
            using (b.Role(PartRole.Embedded))
            {
                switch (kind)
                {
                    case FenceKind.Rail:
                        b.Frustum(point + Vector3.down * 0.15f, 0.075f, 0.065f, 1.25f, 6, swatch);
                        break;
                    case FenceKind.Wire:
                        b.Frustum(point + Vector3.down * 0.15f, 0.045f, 0.045f, 2.15f, 6, Swatch.MetalDark);
                        break;
                    default:
                        b.Box(point + Vector3.up * 0.42f, new Vector3(0.11f, 1.14f, 0.11f), swatch);
                        b.Box(point + Vector3.up * 1.01f, new Vector3(0.15f, 0.04f, 0.15f), swatch);
                        break;
                }
            }
        }

        static void Rails(PoiBuild b, Vector3 a, Vector3 c, FenceKind kind, Swatch swatch, Quaternion facing)
        {
            Vector3 delta = c - a;
            float length = new Vector2(delta.x, delta.z).magnitude;
            Vector3 middle = (a + c) * 0.5f;
            float low = Mathf.Min(a.y, c.y);
            float high = Mathf.Max(a.y, c.y);
            switch (kind)
            {
                case FenceKind.Rail:
                    for (int k = 0; k < 2; k++)
                    {
                        float y = 0.42f + k * 0.42f;
                        b.Rod(a + Vector3.up * y, c + Vector3.up * y, 0.05f, 0.05f, 6, swatch, 0.4f);
                    }
                    b.CollideRotated(new Vector3(middle.x, (low + high) * 0.5f + 0.5f, middle.z), facing, new Vector3(0.14f, high - low + 1.0f, length));
                    return;
                case FenceKind.Wire:
                    b.Beam(a + Vector3.up * 1.83f, c + Vector3.up * 1.83f, 0.09f, 0.06f, Swatch.MetalDark);
                    if (length > 0.3f) b.Box(Vector3.Lerp(a, c, 0.5f) + Vector3.up * 1.0f, facing, new Vector3(0.02f, 1.6f, length - 0.18f), Swatch.MetalPlate);
                    b.CollideRotated(new Vector3(middle.x, (low + high) * 0.5f + 1.0f, middle.z), facing, new Vector3(0.08f, high - low + 2.0f, length));
                    return;
                default:
                    for (int k = 0; k < 2; k++)
                    {
                        float y = 0.3f + k * 0.45f;
                        b.Beam(a + Vector3.up * y, c + Vector3.up * y, 0.05f, 0.09f, swatch);
                    }
                    int pickets = Mathf.Max(1, Mathf.FloorToInt(length / 0.16f));
                    for (int i = 1; i < pickets; i++)
                    {
                        Vector3 p = Vector3.Lerp(a, c, i / (float)pickets);
                        float ground = b.GroundAt(p.x, p.z);
                        float top = Mathf.Lerp(a.y, c.y, i / (float)pickets) + 0.92f;
                        float bottom = ground - 0.06f;
                        if (top - bottom < 0.3f) continue;
                        b.Box(new Vector3(p.x, (bottom + top) * 0.5f, p.z) + facing * new Vector3(0.04f, 0f, 0f), facing, new Vector3(0.025f, top - bottom, 0.08f), swatch);
                    }
                    b.CollideRotated(new Vector3(middle.x, (low + high) * 0.5f + 0.48f, middle.z), facing, new Vector3(0.14f, high - low + 0.96f, length));
                    return;
            }
        }

        static void WallSegment(PoiBuild b, Vector3 a, Vector3 c, FenceKind kind, Swatch swatch)
        {
            bool adobe = kind == FenceKind.Adobe;
            float height = adobe ? 1.5f : 0.75f;
            float thickness = adobe ? 0.34f : 0.46f;
            Vector3 delta = c - a;
            float length = new Vector2(delta.x, delta.z).magnitude + (adobe ? 0.02f : 0.04f);
            float yaw = Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg;
            Quaternion facing = Quaternion.Euler(0f, yaw, 0f);
            Vector3 middle = (a + c) * 0.5f;
            float low = Mathf.Min(a.y, c.y, b.GroundAt(middle.x, middle.z)) - 0.15f;
            float high = Mathf.Max(a.y, c.y) + height;
            using (b.Role(PartRole.Embedded))
            {
                b.Faces(new Vector3(middle.x, (low + high) * 0.5f, middle.z), facing, new Vector3(thickness, high - low, length), swatch, PoiBuild.faceAll & ~PoiBuild.faceTop);
                b.Box(new Vector3(middle.x, high + 0.05f, middle.z), facing, new Vector3(thickness + 0.08f, 0.1f, length + 0.01f), adobe ? PoiStyles.Darker(swatch) : PoiStyles.Darker(swatch) == swatch ? Swatch.StoneBlockDark : PoiStyles.Darker(swatch));
            }
            b.CollideRotated(new Vector3(middle.x, (low + high) * 0.5f, middle.z), facing, new Vector3(thickness, high - low, length));
        }

        static void Palisade(PoiBuild b, Vector3 from, Vector3 direction, float length, int count, Swatch swatch)
        {
            float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            Quaternion facing = Quaternion.Euler(0f, yaw, 0f);
            float low = float.MaxValue;
            float high = float.MinValue;
            for (int i = 0; i < count; i++)
            {
                Vector3 point = from + direction * ((i + 0.5f) * length / count);
                float ground = b.GroundAt(point.x, point.z);
                float height = 2.1f + WorldNoise.Hash01(i, count, 13) * 0.5f;
                float radius = 0.1f + WorldNoise.Hash01(i, 7, count) * 0.03f;
                using (b.Role(PartRole.Embedded)) b.Frustum(new Vector3(point.x, ground - 0.2f, point.z), radius, radius * 0.92f, height + 0.2f, 6, i % 3 == 0 ? Swatch.BarkLight : swatch);
                b.Frustum(new Vector3(point.x, ground + height, point.z), radius * 0.92f, 0f, 0.32f, 6, Swatch.WoodLight);
                low = Mathf.Min(low, ground);
                high = Mathf.Max(high, ground + height);
            }
            Vector3 middle = from + direction * (length * 0.5f);
            b.CollideRotated(new Vector3(middle.x, (low + high) * 0.5f, middle.z), facing, new Vector3(0.24f, high - low, length));
            b.ObstacleLine(from, from + direction * length, 0.35f);
        }

        public static void LampPost(PoiBuild b, Vector3 position, float yaw, GameObject lamp)
        {
            const float reach = 1.8f;
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            using (b.Group("Poste", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) b.Frustum(foot + Vector3.down * 0.1f, 0.2f, 0.14f, 0.5f, 8, Swatch.MetalDark);
                b.Frustum(foot + Vector3.up * 0.4f, 0.075f, 0.06f, 3.8f, 8, Swatch.MetalDark);
                f.Box(new Vector3(0f, 4.12f, reach * 0.5f), new Vector3(0.07f, 0.07f, reach + 0.08f), Swatch.MetalDark);
                f.Box(new Vector3(0f, 3.92f, 0.17f), Quaternion.Euler(-45f, 0f, 0f), new Vector3(0.05f, 0.05f, 0.46f), Swatch.MetalDark);
                f.Box(new Vector3(0f, 4.06f, reach), new Vector3(0.05f, 0.1f, 0.05f), Swatch.MetalDark);
                f.Frustum(new Vector3(0f, 3.98f, reach), 0.24f, 0.06f, 0.14f, 6, Swatch.MetalDark);
                f.Frustum(new Vector3(0f, 3.9f, reach), 0.19f, 0.22f, 0.08f, 6, Swatch.MetalDark);
                b.Collide(foot + Vector3.up * 2.1f, new Vector3(0.2f, 4.2f, 0.2f));
            }
            b.Obstacle(foot, 0.3f);
            if (lamp != null) b.Place(lamp, f.At(new Vector3(0f, 3.85f, reach)), yaw);
            else f.Glow(new Vector3(0f, 3.85f, reach), new Vector3(0.26f, 0.08f, 0.26f), Swatch.Flash);
        }

        public static void Bench(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = Lowest(b, position, yaw, 0.75f, 0.25f);
            float lift = position.y > lowest + 0.02f && position.y - lowest < 0.05f ? position.y : Mathf.Max(position.y, lowest);
            var f = new ItemFrame(b, new Vector3(position.x, lift, position.z), yaw);
            bool decked = PoiDecor.RawLowest(b, position, yaw, 0.75f, 0.25f) < lowest - 0.05f;
            float sink = decked || lift - lowest > 0.1f ? 0f : lift - lowest + 0.06f;
            using (b.Group("Banco", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    using (b.Role(PartRole.Embedded)) f.Box(new Vector3(side * 0.68f, 0.21f - sink * 0.5f, 0f), new Vector3(0.07f, 0.42f + sink, 0.5f), Swatch.MetalDark);
                    f.Box(new Vector3(side * 0.68f, 0.62f, -0.286f), Quaternion.Euler(-12f, 0f, 0f), new Vector3(0.07f, 0.48f, 0.07f), Swatch.MetalDark);
                }
                for (int i = 0; i < 3; i++) f.Box(new Vector3(0f, 0.45f, -0.09f + i * 0.13f), new Vector3(1.56f, 0.05f, 0.11f), Swatch.WoodLight);
                for (int i = 0; i < 2; i++) f.Box(new Vector3(0f, 0.62f + i * 0.17f, -0.23f - i * 0.035f), Quaternion.Euler(-12f, 0f, 0f), new Vector3(1.56f, 0.11f, 0.04f), Swatch.WoodLight);
                f.Solid(new Vector3(0f, 0.45f, -0.03f), new Vector3(1.56f, 0.9f, 0.5f));
            }
        }

        public static void PicnicTable(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = Lowest(b, position, yaw, 0.9f, 0.8f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            Swatch wood = b.biome == Biome.Tundra ? Swatch.WoodDark : Swatch.WoodLight;
            using (b.Group("Mesa", PartRole.Prop))
            {
                for (int i = 0; i < 4; i++) f.Box(new Vector3(0f, 0.76f, -0.3f + i * 0.2f), new Vector3(1.8f, 0.05f, 0.18f), wood);
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Box(new Vector3(0f, 0.45f, side * 0.62f), new Vector3(1.8f, 0.05f, 0.26f), wood);
                    for (int lean = -1; lean <= 1; lean += 2)
                    {
                        using (b.Role(PartRole.Embedded)) f.Box(new Vector3(side * 0.7f, 0.36f, lean * 0.38f), Quaternion.Euler(-lean * 28f, 0f, 0f), new Vector3(0.08f, 0.88f, 0.08f), PoiStyles.Darker(wood));
                    }
                    f.Box(new Vector3(side * 0.7f, 0.43f, 0f), new Vector3(0.06f, 0.06f, 1.5f), PoiStyles.Darker(wood));
                }
                f.Solid(new Vector3(0f, 0.4f, 0f), new Vector3(1.8f, 0.8f, 1.5f));
                f.LootTop(new Vector3(0f, 0.8f, 0f), 0.85f, 0.32f);
            }
        }

        public static void Barrels(PoiBuild b, Vector3 position, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = i * 2.2f;
                float distance = i == 0 ? 0f : 0.8f;
                Vector3 spot = position + new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                spot.y = b.GroundAt(spot.x, spot.z) - 0.04f;
                PoiFurniture.Barrel(b, spot, b.Pick(Swatch.Rust, Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothOlive, Swatch.WoodDark));
            }
            b.Obstacle(position, count > 1 ? 1.1f : 0.5f);
        }

        public static void CrateStack(PoiBuild b, Vector3 position, float yaw, Swatch swatch, int levels)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            int width = Mathf.Max(1, levels);
            float lowest = Lowest(b, position, yaw, width * 0.48f, 0.48f) - 0.03f;
            using (b.Group("Caixotes", PartRole.Prop))
            {
                for (int level = 0; level < levels; level++)
                {
                    int count = levels - level;
                    for (int i = 0; i < count; i++)
                    {
                        Vector3 local = new Vector3((i - (count - 1) * 0.5f) * 0.96f, 0.45f + level * 0.9f, 0f);
                        Vector3 center = new Vector3(position.x, lowest, position.z) + rotation * local;
                        WoodCrate(b, center, rotation, 0.9f, (i + level) % 2 == 0 ? swatch : Swatch.PlankDark);
                    }
                }
                b.CollideRotated(new Vector3(position.x, lowest + levels * 0.45f, position.z), rotation, new Vector3(width * 0.96f, levels * 0.9f, 0.9f));
            }
            b.Obstacle(position, 0.6f + levels * 0.35f);
        }

        public static void WoodCrate(PoiBuild b, Vector3 center, Quaternion rotation, float size, Swatch swatch)
        {
            float half = size * 0.5f;
            const float batten = 0.08f;
            b.Box(center, rotation, Vector3.one * (size - 0.06f), swatch);
            Swatch frame = swatch == Swatch.PlankDark ? Swatch.WoodDark : Swatch.PlankDark;
            for (int a = -1; a <= 1; a += 2)
            {
                for (int c = -1; c <= 1; c += 2)
                {
                    b.Box(center + rotation * new Vector3(a * (half - batten * 0.5f), 0f, c * (half - batten * 0.5f)), rotation, new Vector3(batten, size, batten), frame);
                    b.Box(center + rotation * new Vector3(0f, a * (half - batten * 0.5f), c * (half - batten * 0.5f)), rotation, new Vector3(size - batten * 2f, batten, batten), frame);
                    b.Box(center + rotation * new Vector3(a * (half - batten * 0.5f), c * (half - batten * 0.5f), 0f), rotation, new Vector3(batten, batten, size - batten * 2f), frame);
                }
            }
        }

        public static void WoodPile(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = Lowest(b, position, yaw, 0.9f, 0.4f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Lenha", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * 0.78f, 0.5f, 0f), new Vector3(0.1f, 1.1f, 0.1f), Swatch.WoodDark);
                }
                f.Box(new Vector3(0f, 0.04f, 0f), new Vector3(1.66f, 0.08f, 0.7f), Swatch.WoodDark);
                for (int row = 0; row < 4; row++)
                {
                    int count = 5 - (row % 2);
                    for (int i = 0; i < count; i++)
                    {
                        float x = (i - (count - 1) * 0.5f) * 0.29f;
                        float y = 0.21f + row * 0.24f;
                        Vector3 from = new Vector3(x, y, -0.32f);
                        Vector3 to = new Vector3(x, y, 0.32f);
                        b.Rod(f.At(from), f.At(to), 0.13f, 0.13f, 6, (i + row) % 3 == 0 ? Swatch.BarkLight : Swatch.BarkDark, 0.5f);
                        for (int end = -1; end <= 1; end += 2) b.Rod(f.At(new Vector3(x, y, end * 0.295f)), f.At(new Vector3(x, y, end * 0.355f)), 0.095f, 0.095f, 6, Swatch.LogEnd, 0.5f);
                    }
                }
                if (b.biome == Biome.Tundra)
                {
                    f.Box(new Vector3(0f, 1.13f, 0f), Quaternion.Euler(-10f, 0f, 0f), new Vector3(1.9f, 0.06f, 0.96f), Swatch.PlankDark);
                    using (b.Role(PartRole.Decor)) f.Box(new Vector3(0f, 1.22f, 0f), Quaternion.Euler(-10f, 0f, 0f), new Vector3(1.8f, 0.12f, 0.86f), Swatch.Snow);
                }
                f.Solid(new Vector3(0f, 0.55f, 0f), new Vector3(1.66f, 1.1f, 0.7f));
            }
            b.Obstacle(position, 0.9f);
        }

        public static void Log(PoiBuild b, Vector3 position, float yaw, float length)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            Vector3 a = position + rotation * new Vector3(0f, 0f, -length * 0.5f);
            Vector3 c = position + rotation * new Vector3(0f, 0f, length * 0.5f);
            float ga = b.GroundAt(a.x, a.z);
            float gc = b.GroundAt(c.x, c.z);
            const float radius = 0.21f;
            using (b.Group("Tora", PartRole.Prop))
            {
                b.Rod(new Vector3(a.x, ga + radius - 0.05f, a.z), new Vector3(c.x, gc + radius - 0.05f, c.z), radius, radius * 0.94f, 7, Swatch.BarkDark, 0.2f);
                b.CollideRotated(new Vector3(position.x, (ga + gc) * 0.5f + radius - 0.05f, position.z), Quaternion.LookRotation(new Vector3(c.x - a.x, gc - ga, c.z - a.z)), new Vector3(radius * 1.8f, radius * 1.8f, length));
            }
        }

        public static void Stump(PoiBuild b, Vector3 position, bool axe)
        {
            Vector3 foot = Settle(b, position);
            using (b.Group("Toco", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) b.Frustum(foot + Vector3.down * 0.1f, 0.36f, 0.3f, 0.55f, 7, Swatch.BarkDark);
                b.Frustum(foot + Vector3.up * 0.43f, 0.29f, 0.29f, 0.05f, 7, Swatch.LogEnd);
                if (axe)
                {
                    b.Box(foot + new Vector3(0.05f, 0.5f, 0f), Quaternion.Euler(0f, 0f, 20f), new Vector3(0.05f, 0.18f, 0.22f), Swatch.MetalLight);
                    b.Box(foot + new Vector3(0.3f, 0.72f, 0f), Quaternion.Euler(0f, 0f, -55f), new Vector3(0.05f, 0.7f, 0.05f), Swatch.WoodLight);
                }
                b.Collide(foot + Vector3.up * 0.25f, new Vector3(0.6f, 0.5f, 0.6f));
            }
        }

        public static void Campfire(PoiBuild b, Vector3 position, GameObject fire)
        {
            Vector3 foot = Settle(b, position);
            using (b.Group("Fogueira", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    for (int i = 0; i < 10; i++)
                    {
                        float angle = i * Mathf.PI * 2f / 10f;
                        Vector3 stone = foot + new Vector3(Mathf.Cos(angle) * 0.78f, 0f, Mathf.Sin(angle) * 0.78f);
                        stone.y = b.GroundAt(stone.x, stone.z) + 0.04f;
                        b.Blob(stone, new Vector3(0.21f, 0.15f, 0.19f), 0.18f, i % 3 == 0 ? Swatch.RockDark : Swatch.RockMid);
                    }
                }
                using (b.Role(PartRole.Ground)) b.Frustum(foot + Vector3.down * 0.06f, 0.62f, 0.56f, 0.15f, 10, Swatch.ClothBlack);
                for (int i = 0; i < 4; i++)
                {
                    float angle = (i * 90f + 20f) * Mathf.Deg2Rad;
                    Vector3 outer = foot + new Vector3(Mathf.Cos(angle) * 0.42f, 0.06f, Mathf.Sin(angle) * 0.42f);
                    b.Rod(outer, foot + Vector3.up * 0.55f, 0.06f, 0.035f, 5, i % 2 == 0 ? Swatch.BarkDark : Swatch.BarkLight, 0f);
                }
                b.GlowCylinder(foot + Vector3.up * 0.09f, 0.34f, 0.05f, 8, Swatch.Ember);
            }
            b.Obstacle(foot, 0.95f);
            if (fire != null) b.Place(fire, foot + Vector3.up * 0.12f, 0f);
        }

        public static void Tent(PoiBuild b, Vector3 position, float yaw, float length, Swatch cloth)
        {
            const float halfWidth = 1.2f;
            const float height = 1.75f;
            float lowest = Lowest(b, position, yaw, halfWidth, length * 0.5f + 0.3f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            float angle = Mathf.Atan2(height, halfWidth) * Mathf.Rad2Deg;
            float slant = Mathf.Sqrt(halfWidth * halfWidth + height * height);
            Swatch dark = PoiStyles.Darker(cloth) == cloth ? Swatch.ClothGray : PoiStyles.Darker(cloth);
            using (b.Group("Barraca", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Quaternion tilt = Quaternion.Euler(0f, 0f, side * (90f - angle));
                    f.Box(new Vector3(side * halfWidth * 0.5f, height * 0.5f - 0.02f, 0f), tilt, new Vector3(0.04f, slant, length), cloth);
                }
                Vector3 l0 = f.At(new Vector3(-halfWidth, 0f, -length * 0.5f - 0.03f));
                Vector3 r0 = f.At(new Vector3(halfWidth, 0f, -length * 0.5f - 0.03f));
                Vector3 t0 = f.At(new Vector3(0f, height, -length * 0.5f - 0.03f));
                Vector3 back = f.rotation * Vector3.back;
                b.Triangle(l0, r0, t0, back, dark);
                b.Triangle(l0 - back * 0.035f, r0 - back * 0.035f, t0 - back * 0.035f, -back, dark);
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 a = f.At(new Vector3(side * halfWidth, 0f, length * 0.5f));
                    Vector3 c = f.At(new Vector3(0f, height, length * 0.5f));
                    Vector3 d = f.At(new Vector3(side * (halfWidth + 0.35f), 0f, length * 0.5f + 0.55f));
                    Vector3 normal = Vector3.Cross(c - a, d - a).normalized;
                    b.Triangle(a, c, d, normal, dark);
                    b.Triangle(a - normal * 0.03f, c - normal * 0.03f, d - normal * 0.03f, -normal, dark);
                }
                f.Rod(new Vector3(0f, height + 0.03f, -length * 0.5f - 0.15f), new Vector3(0f, height + 0.03f, length * 0.5f + 0.15f), 0.03f, Swatch.WoodDark);
                for (int end = -1; end <= 1; end += 2)
                {
                    f.Rod(new Vector3(0f, -0.05f, end * (length * 0.5f + 0.12f)), new Vector3(0f, height + 0.06f, end * (length * 0.5f + 0.12f)), 0.03f, Swatch.WoodDark);
                    f.Rod(new Vector3(0f, height, end * (length * 0.5f + 0.12f)), new Vector3(0f, -0.04f, end * (length * 0.5f + 1.0f)), 0.012f, Swatch.Rope);
                }
                float sheet = Highest(b, position, yaw, halfWidth * 0.85f, length * 0.5f - 0.05f) - lowest + 0.1f;
                using (b.Role(PartRole.Ground)) f.Box(new Vector3(0f, (sheet - 0.12f) * 0.5f, 0f), new Vector3(halfWidth * 1.7f, sheet + 0.12f, length - 0.2f), dark);
                using (b.Role(PartRole.Decor)) f.Box(new Vector3(-0.35f, sheet + 0.05f, 0f), new Vector3(0.6f, 0.1f, length * 0.7f), b.Pick(Swatch.ClothBlue, Swatch.ClothRed, Swatch.ClothOlive));
                f.Solid(new Vector3(-0.6f, 0.6f, 0f), new Vector3(0.2f, 1.2f, length));
                f.Solid(new Vector3(0.6f, 0.6f, 0f), new Vector3(0.2f, 1.2f, length));
                f.Solid(new Vector3(0f, 0.6f, -length * 0.5f), new Vector3(halfWidth * 1.6f, 1.2f, 0.1f));
            }
            b.ObstacleLine(f.At(new Vector3(0f, 0f, -length * 0.5f)), f.At(new Vector3(0f, 0f, length * 0.5f)), 1.1f);
        }

        public static void BigTent(PoiBuild b, Vector3 position, float yaw, Swatch cloth)
        {
            const float width = 4.2f;
            const float length = 5.6f;
            const float wall = 1.5f;
            const float ridge = 2.9f;
            float lowest = Lowest(b, position, yaw, width * 0.5f, length * 0.5f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            Swatch dark = PoiStyles.Darker(cloth) == cloth ? Swatch.ClothGray : PoiStyles.Darker(cloth);
            using (b.Group("Tenda", PartRole.Structure))
            {
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * width * 0.5f, wall * 0.5f, 0f), new Vector3(0.05f, wall, length), cloth);
                f.Box(new Vector3(0f, wall * 0.5f, -length * 0.5f), new Vector3(width, wall, 0.05f), cloth);
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * (width * 0.25f + 0.55f), wall * 0.5f, length * 0.5f), new Vector3(width * 0.5f - 1.1f, wall, 0.05f), cloth);
                float run = width * 0.5f + 0.25f;
                float rise = ridge - wall + 0.15f;
                float slant = Mathf.Sqrt(run * run + rise * rise);
                float angle = Mathf.Atan2(rise, run) * Mathf.Rad2Deg;
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * run * 0.5f, wall + rise * 0.5f - 0.1f, 0f), Quaternion.Euler(0f, 0f, -side * angle), new Vector3(slant, 0.05f, length + 0.3f), dark);
                for (int end = -1; end <= 1; end += 2)
                {
                    Vector3 a = f.At(new Vector3(-width * 0.5f, wall, end * length * 0.5f));
                    Vector3 c = f.At(new Vector3(width * 0.5f, wall, end * length * 0.5f));
                    Vector3 top = f.At(new Vector3(0f, ridge - 0.05f, end * length * 0.5f));
                    Vector3 normal = f.rotation * new Vector3(0f, 0f, end);
                    b.Triangle(a, c, top, normal, cloth);
                    b.Triangle(a - normal * 0.04f, c - normal * 0.04f, top - normal * 0.04f, -normal, cloth);
                }
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * 1.0f, wall * 0.5f, length * 0.5f + 0.31f), Quaternion.Euler(0f, side * 70f, 0f), new Vector3(0.55f, wall - 0.04f, 0.04f), dark);
                for (int end = -1; end <= 1; end += 2) f.Cylinder(new Vector3(0f, 0f, end * (length * 0.5f - 0.1f)), 0.05f, ridge, 6, Swatch.WoodDark);
                f.Solid(new Vector3(-width * 0.5f, 1f, 0f), new Vector3(0.1f, 2f, length));
                f.Solid(new Vector3(width * 0.5f, 1f, 0f), new Vector3(0.1f, 2f, length));
                f.Solid(new Vector3(0f, 1f, -length * 0.5f), new Vector3(width, 2f, 0.1f));
                f.Solid(new Vector3(-width * 0.3f - 0.32f, 1f, length * 0.5f), new Vector3(width * 0.4f - 0.64f + 0.2f, 2f, 0.1f));
                f.Solid(new Vector3(width * 0.3f + 0.32f, 1f, length * 0.5f), new Vector3(width * 0.4f - 0.64f + 0.2f, 2f, 0.1f));
            }
            b.ObstacleBox(f.origin, width, length);
        }

        public static void LeanTo(PoiBuild b, Vector3 position, float yaw, Swatch cover)
        {
            float lowest = Lowest(b, position, yaw, 1.3f, 0.9f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Abrigo", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    using (b.Role(PartRole.Embedded)) f.Rod(new Vector3(side * 1.2f, -0.15f, 0.7f), new Vector3(side * 1.2f, 1.7f, 0.7f), 0.06f, Swatch.BarkDark);
                }
                f.Rod(new Vector3(-1.35f, 1.65f, 0.7f), new Vector3(1.35f, 1.65f, 0.7f), 0.06f, Swatch.BarkDark);
                float angle = Mathf.Atan2(1.65f, 1.5f) * Mathf.Rad2Deg;
                float slant = Mathf.Sqrt(1.65f * 1.65f + 1.5f * 1.5f);
                f.Box(new Vector3(0f, 0.83f, -0.05f), Quaternion.Euler(-angle, 0f, 0f), new Vector3(2.5f, 0.06f, slant), cover);
                using (b.Role(PartRole.Decor))
                {
                    for (int i = 0; i < 4; i++) f.Rod(new Vector3(-1.0f + i * 0.66f, 1.7f, 0.76f), new Vector3(-1.0f + i * 0.66f, 0.02f, -0.8f), 0.035f, Swatch.BarkLight);
                    f.Box(new Vector3(0f, 0.06f, 0.05f), new Vector3(0.7f, 0.12f, 1.9f), b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothOlive));
                }
                f.Solid(new Vector3(0f, 0.8f, -0.2f), new Vector3(2.5f, 1.6f, 0.2f));
            }
            b.Obstacle(position, 1.2f);
        }

        public static void Totem(PoiBuild b, Vector3 position, float yaw, Swatch first, Swatch second)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            using (b.Group("Totem", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) f.Box(new Vector3(0f, 0.3f, 0f), new Vector3(0.62f, 0.8f, 0.62f), first);
                f.Box(new Vector3(0f, 1.05f, 0f), new Vector3(0.66f, 0.7f, 0.66f), second);
                f.Box(new Vector3(0f, 1.75f, 0f), new Vector3(0.6f, 0.7f, 0.6f), first);
                f.Box(new Vector3(0f, 1.95f, 0f), new Vector3(1.5f, 0.16f, 0.26f), second);
                f.Box(new Vector3(0f, 2.18f, 0f), new Vector3(0.36f, 0.3f, 0.36f), second);
                for (int level = 0; level < 2; level++)
                {
                    float y = 1.15f + level * 0.7f;
                    float face = level == 0 ? 0.33f : 0.3f;
                    for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * 0.14f, y, face + 0.02f), new Vector3(0.12f, 0.12f, 0.04f), Swatch.Black);
                    f.Box(new Vector3(0f, y - 0.2f, face + 0.02f), new Vector3(0.3f, 0.07f, 0.04f), Swatch.Red);
                }
                f.Solid(new Vector3(0f, 1.1f, 0f), new Vector3(0.66f, 2.2f, 0.66f));
            }
            b.Obstacle(foot, 0.5f);
        }

        public static void Sandbags(PoiBuild b, Vector3 from, Vector3 to, int rows, Swatch swatch)
        {
            Vector3 delta = to - from;
            delta.y = 0f;
            float length = delta.magnitude;
            if (length < 0.3f) return;
            Vector3 direction = delta / length;
            Quaternion rotation = Quaternion.LookRotation(direction);
            int count = Mathf.Max(1, Mathf.RoundToInt(length / 0.62f));
            float step = length / count;
            using (b.Group("Sacos", PartRole.Prop))
            {
                for (int row = 0; row < rows; row++)
                {
                    float offset = row % 2 == 0 ? 0f : step * 0.5f;
                    int inRow = row % 2 == 0 ? count : count - 1;
                    float taper = row * 0.06f;
                    for (int i = 0; i < inRow; i++)
                    {
                        Vector3 p = from + direction * (offset + step * (i + 0.5f));
                        float ground = b.GroundAt(p.x, p.z);
                        Vector3 center = new Vector3(p.x, ground + 0.11f + row * 0.21f, p.z);
                        if (row == 0) center.y -= 0.03f;
                        b.Box(center, rotation, new Vector3(0.46f - taper, 0.2f, step - 0.03f), i % 3 == 1 ? PoiStyles.Darker(swatch) == swatch ? Swatch.ClothKhaki : PoiStyles.Darker(swatch) : swatch);
                        b.Box(center + Vector3.up * 0.08f, rotation, new Vector3(0.34f - taper, 0.12f, step - 0.12f), swatch);
                    }
                }
                Vector3 middle = (from + to) * 0.5f;
                float g = b.GroundAt(middle.x, middle.z);
                b.CollideRotated(new Vector3(middle.x, g + rows * 0.105f, middle.z), rotation, new Vector3(0.5f, rows * 0.21f + 0.1f, length));
            }
            b.ObstacleLine(from, to, 0.35f);
        }

        public static void Flag(PoiBuild b, Vector3 position, float height, Swatch cloth)
        {
            Vector3 foot = Settle(b, position);
            using (b.Group("Bandeira", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) b.Frustum(foot + Vector3.down * 0.1f, 0.3f, 0.26f, 0.3f, 8, Swatch.ConcreteDark);
                b.Frustum(foot + Vector3.up * 0.2f, 0.06f, 0.045f, height, 6, Swatch.MetalLight);
                b.Blob(foot + Vector3.up * (height + 0.27f), new Vector3(0.09f, 0.09f, 0.09f), 0f, Swatch.Gold);
                b.Box(foot + new Vector3(0.78f, height - 0.35f, 0f), new Vector3(1.46f, 0.46f, 0.03f), cloth);
                b.Box(foot + new Vector3(0.78f, height - 0.81f, 0f), new Vector3(1.46f, 0.46f, 0.03f), cloth == Swatch.White ? Swatch.ClothRed : Swatch.White);
                b.Collide(foot + Vector3.up * (height * 0.5f), new Vector3(0.14f, height, 0.14f));
            }
            b.Obstacle(foot, 0.35f);
        }

        public static void Snowman(PoiBuild b, Vector3 position, float yaw)
        {
            Vector3 foot = Settle(b, position);
            Quaternion facing = Quaternion.Euler(0f, yaw, 0f);
            using (b.Group("Boneco", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) b.Blob(foot + Vector3.up * 0.38f, new Vector3(0.56f, 0.5f, 0.56f), 0.05f, Swatch.Snow);
                b.Blob(foot + Vector3.up * 1.08f, new Vector3(0.4f, 0.38f, 0.4f), 0.05f, Swatch.Snow);
                b.Blob(foot + Vector3.up * 1.6f, new Vector3(0.28f, 0.27f, 0.28f), 0.05f, Swatch.Snow);
                b.Box(foot + facing * new Vector3(0f, 1.62f, 0.33f), facing, new Vector3(0.06f, 0.06f, 0.24f), Swatch.ClothOrange);
                for (int side = -1; side <= 1; side += 2) b.Box(foot + facing * new Vector3(side * 0.1f, 1.7f, 0.24f), facing, new Vector3(0.06f, 0.06f, 0.06f), Swatch.Black);
                b.Frustum(foot + Vector3.up * 1.82f, 0.22f, 0.22f, 0.04f, 8, Swatch.ClothBlack);
                b.Frustum(foot + Vector3.up * 1.86f, 0.15f, 0.15f, 0.28f, 8, Swatch.ClothBlack);
                b.Box(foot + facing * new Vector3(0f, 1.36f, 0.04f), facing, new Vector3(0.7f, 0.1f, 0.5f), Swatch.ClothRed);
                for (int side = -1; side <= 1; side += 2) b.Rod(foot + facing * new Vector3(side * 0.32f, 1.12f, 0f), foot + facing * new Vector3(side * 0.85f, 1.5f, 0.05f), 0.025f, 0.015f, 5, Swatch.BarkDark, 0f);
                b.Collide(foot + Vector3.up * 0.9f, new Vector3(0.8f, 1.8f, 0.8f));
            }
            b.Obstacle(foot, 0.6f);
        }

        public static void Well(PoiBuild b, Vector3 position, Swatch stone, Swatch roof, bool snow)
        {
            Vector3 foot = Settle(b, position);
            float lowest = Lowest(b, position, 0f, 1.0f, 1.0f);
            foot.y = lowest;
            using (b.Group("Poco", PartRole.Prop))
            {
                const int stones = 10;
                for (int i = 0; i < stones; i++)
                {
                    float angle = i * Mathf.PI * 2f / stones;
                    Vector3 p = foot + new Vector3(Mathf.Cos(angle) * 0.82f, 0f, Mathf.Sin(angle) * 0.82f);
                    float rise = i % 2 == 0 ? 0f : -0.04f;
                    using (b.Role(PartRole.Embedded)) b.Box(p + Vector3.up * (0.37f + rise * 0.5f), Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f), new Vector3(0.3f, 0.94f + rise, 0.56f), i % 2 == 0 ? stone : PoiStyles.Darker(stone));
                }
                b.Frustum(foot + Vector3.up * 0.86f, 0.98f, 0.98f, 0.08f, 10, PoiStyles.Darker(stone));
                b.Cylinder(foot + Vector3.up * 0.3f, 0.72f, 0.04f, 10, Swatch.WaterDeep);
                for (int side = -1; side <= 1; side += 2) b.Box(foot + new Vector3(side * 0.9f, 1.705f, 0f), new Vector3(0.14f, 1.71f, 0.14f), Swatch.WoodDark);
                b.Box(foot + Vector3.up * 1.98f, new Vector3(1.8f, 0.12f, 0.12f), Swatch.WoodDark);
                b.Rod(foot + new Vector3(-0.86f, 1.7f, 0f), foot + new Vector3(0.86f, 1.7f, 0f), 0.07f, 0.07f, 6, Swatch.WoodLight, 0f);
                b.Rod(foot + new Vector3(0f, 1.63f, 0f), foot + new Vector3(0f, 1.18f, 0f), 0.01f, 0.01f, 4, Swatch.Rope, 0f);
                b.Frustum(foot + Vector3.up * 0.98f, 0.12f, 0.15f, 0.2f, 8, Swatch.WoodDark);
                for (int side = -1; side <= 1; side += 2)
                {
                    Quaternion tilt = Quaternion.Euler(side * 34f, 0f, 0f);
                    Vector3 board = foot + new Vector3(0f, 2.3f, side * 0.48f);
                    b.Box(board, tilt, new Vector3(2.3f, 0.07f, 1.15f), roof);
                    if (snow)
                    {
                        using (b.Role(PartRole.Decor)) b.Box(board + tilt * new Vector3(0f, 0.074f, 0f), tilt, new Vector3(2.1f, 0.08f, 0.95f), Swatch.Snow);
                    }
                }
                b.Box(foot + Vector3.up * 2.62f, new Vector3(2.42f, 0.1f, 0.12f), roof);
                b.Collide(foot + Vector3.up * 0.47f, new Vector3(1.9f, 0.94f, 1.9f));
            }
            b.Obstacle(foot, 1.1f);
        }

        public static void Fountain(PoiBuild b, Vector3 position)
        {
            Vector3 foot = Settle(b, position);
            foot.y = Lowest(b, position, 0f, 2.2f, 2.2f);
            using (b.Group("Chafariz", PartRole.Prop))
            {
                const int pieces = 16;
                for (int i = 0; i < pieces; i++)
                {
                    float angle = (i + 0.5f) * Mathf.PI * 2f / pieces;
                    Vector3 p = foot + new Vector3(Mathf.Cos(angle) * 2.05f, 0f, Mathf.Sin(angle) * 2.05f);
                    using (b.Role(PartRole.Embedded)) b.Box(p + Vector3.up * 0.24f, Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f), new Vector3(0.34f, 0.68f, 0.86f), Swatch.StoneBlock);
                    b.Box(p + Vector3.up * 0.62f, Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f), new Vector3(0.44f, 0.08f, 0.9f), Swatch.StoneBlockDark);
                }
                using (b.Role(PartRole.Floor)) b.Cylinder(foot + Vector3.down * 0.1f, 1.92f, 0.22f, 16, Swatch.StoneBlockDark);
                b.Cylinder(foot + Vector3.up * 0.12f, 1.9f, 0.3f, 16, Swatch.WaterShallow);
                b.Cylinder(foot + Vector3.up * 0.42f, 0.32f, 1.1f, 8, Swatch.StoneBlock);
                b.Frustum(foot + Vector3.up * 1.5f, 0.42f, 0.86f, 0.3f, 10, Swatch.StoneBlock);
                b.Cylinder(foot + Vector3.up * 1.62f, 0.66f, 0.1f, 10, Swatch.WaterShallow);
                b.Frustum(foot + Vector3.up * 1.8f, 0.14f, 0.08f, 0.4f, 8, Swatch.StoneBlock);
                b.Blob(foot + Vector3.up * 2.28f, new Vector3(0.14f, 0.14f, 0.14f), 0f, Swatch.StoneBlock);
                b.Collide(foot + Vector3.up * 0.35f, new Vector3(4.4f, 0.7f, 4.4f));
            }
            b.Obstacle(foot, 2.3f);
        }

        public static void Outhouse(PoiBuild b, Vector3 position, float yaw, Swatch wall, Swatch roof)
        {
            float lowest = Lowest(b, position, yaw, 0.7f, 0.7f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Casinha", PartRole.Structure))
            {
                using (b.Role(PartRole.Foundation)) f.Box(new Vector3(0f, 0.05f, 0f), new Vector3(1.4f, 0.22f, 1.4f), Swatch.PlankDark);
                f.Box(new Vector3(0f, 1.22f, -0.6f), new Vector3(1.3f, 2.2f, 0.1f), wall);
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * 0.6f, 1.22f, 0.05f), new Vector3(0.1f, 2.2f, 1.2f), wall);
                f.Box(new Vector3(0f, 1.2f, 0.62f), new Vector3(1.1f, 2.16f, 0.06f), Swatch.WoodDark);
                f.Box(new Vector3(0f, 1.95f, 0.665f), new Vector3(0.18f, 0.18f, 0.03f), Swatch.ClothBlack);
                f.Box(new Vector3(0.38f, 1.15f, 0.67f), new Vector3(0.06f, 0.06f, 0.04f), Swatch.MetalDark);
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * 0.6f, 1.22f, 0.62f), new Vector3(0.1f, 2.2f, 0.1f), wall);
                f.Box(new Vector3(0f, 2.42f, 0.05f), Quaternion.Euler(-12f, 0f, 0f), new Vector3(1.6f, 0.08f, 1.7f), roof);
                if (b.biome == Biome.Tundra)
                {
                    using (b.Role(PartRole.Decor)) f.Box(new Vector3(0f, 2.51f, 0.04f), Quaternion.Euler(-12f, 0f, 0f), new Vector3(1.45f, 0.1f, 1.5f), Swatch.Snow);
                }
                f.Solid(new Vector3(0f, 1.2f, 0f), new Vector3(1.3f, 2.4f, 1.3f));
            }
            b.Obstacle(position, 0.9f);
        }

        public static void TrashCan(PoiBuild b, Vector3 position)
        {
            Vector3 foot = Settle(b, position);
            using (b.Group("Lixeira", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) b.Frustum(foot + Vector3.down * 0.03f, 0.24f, 0.28f, 0.82f, 8, Swatch.PaintGreen);
                b.Frustum(foot + Vector3.up * 0.79f, 0.3f, 0.3f, 0.06f, 8, Swatch.MetalDark);
                b.Collide(foot + Vector3.up * 0.42f, new Vector3(0.56f, 0.84f, 0.56f));
            }
        }

        public static void Mailbox(PoiBuild b, Vector3 position, float yaw)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            using (b.Group("Caixa de correio", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) f.Box(new Vector3(0f, 0.5f, 0f), new Vector3(0.09f, 1.2f, 0.09f), Swatch.WoodDark);
                f.Box(new Vector3(0f, 1.18f, 0.05f), new Vector3(0.26f, 0.24f, 0.48f), b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.MetalLight));
                f.Box(new Vector3(0.15f, 1.32f, 0.14f), new Vector3(0.03f, 0.2f, 0.05f), Swatch.ClothRed);
            }
        }

        public static void Scarecrow(PoiBuild b, Vector3 position, float yaw)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            using (b.Group("Espantalho", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) f.Rod(new Vector3(0f, -0.2f, 0f), new Vector3(0f, 2.0f, 0f), 0.05f, Swatch.WoodDark);
                f.Rod(new Vector3(-0.75f, 1.45f, 0f), new Vector3(0.75f, 1.45f, 0f), 0.04f, Swatch.WoodDark);
                f.Box(new Vector3(0f, 1.25f, 0f), new Vector3(0.62f, 0.62f, 0.26f), b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.Denim));
                f.Box(new Vector3(0f, 1.45f, 0f), new Vector3(1.3f, 0.2f, 0.2f), b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.Denim));
                f.Blob(new Vector3(0f, 1.82f, 0f), new Vector3(0.2f, 0.22f, 0.2f), Swatch.Canvas);
                f.Frustum(new Vector3(0f, 1.94f, 0f), 0.34f, 0.32f, 0.04f, 8, Swatch.Hay);
                f.Frustum(new Vector3(0f, 1.98f, 0f), 0.17f, 0.13f, 0.2f, 8, Swatch.Hay);
                for (int side = -1; side <= 1; side += 2) f.Blob(new Vector3(side * 0.72f, 1.4f, 0f), new Vector3(0.1f, 0.12f, 0.1f), Swatch.Hay);
            }
            b.Obstacle(foot, 0.4f);
        }

        public static void CropRows(PoiBuild b, Vector3 center, float yaw, float width, float depth, int crop)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            int rows = Mathf.Max(1, Mathf.FloorToInt(width / 1.1f));
            using (b.Group("Plantacao", PartRole.Vegetation))
            {
                for (int r = 0; r < rows; r++)
                {
                    float x = -width * 0.5f + (r + 0.5f) * width / rows;
                    int count = Mathf.Max(1, Mathf.FloorToInt(depth / 0.55f));
                    for (int i = 0; i < count; i++)
                    {
                        float z = -depth * 0.5f + (i + 0.5f) * depth / count;
                        Vector3 p = center + rotation * new Vector3(x, 0f, z);
                        p.y = b.GroundAt(p.x, p.z);
                        using (b.Role(PartRole.Ground)) b.Box(p + Vector3.up * 0.02f, rotation, new Vector3(0.5f, 0.2f, depth / count + 0.02f), Swatch.Soil);
                        switch (crop)
                        {
                            case 1:
                                b.Rod(p + Vector3.up * 0.1f, p + Vector3.up * 1.5f, 0.03f, 0.02f, 4, Swatch.CropGreen, 0f);
                                b.Box(p + Vector3.up * 1.0f, rotation * Quaternion.Euler(0f, i * 47f, 25f), new Vector3(0.05f, 0.5f, 0.14f), Swatch.LeafLight);
                                b.Box(p + new Vector3(0f, 1.25f, 0f), rotation, new Vector3(0.08f, 0.22f, 0.08f), Swatch.Hay);
                                break;
                            case 2:
                                if ((i + r) % 2 == 0) b.Blob(p + Vector3.up * 0.3f, new Vector3(0.22f, 0.17f, 0.22f), 0.1f, Swatch.ClothOrange);
                                else b.Blob(p + Vector3.up * 0.2f, new Vector3(0.22f, 0.1f, 0.22f), 0.2f, Swatch.LeafMid);
                                break;
                            default:
                                b.Blob(p + Vector3.up * 0.28f, new Vector3(0.2f, 0.16f, 0.2f), 0.2f, (i + r) % 3 == 0 ? Swatch.LeafLight : Swatch.CropGreen);
                                break;
                        }
                    }
                }
            }
        }

        public static void Haystack(PoiBuild b, Vector3 position)
        {
            Vector3 foot = Settle(b, position);
            using (b.Group("Palheiro", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) b.Frustum(foot + Vector3.down * 0.15f, 1.25f, 1.05f, 1.15f, 9, Swatch.Hay);
                b.Frustum(foot + Vector3.up * 1.0f, 1.05f, 0.1f, 1.3f, 9, Swatch.HayDark);
                b.Collide(foot + Vector3.up * 0.9f, new Vector3(2.0f, 1.8f, 2.0f));
            }
            b.Obstacle(foot, 1.3f);
        }

        public static void Igloo(PoiBuild b, Vector3 position, float yaw)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            using (b.Group("Iglu", PartRole.Structure))
            {
                using (b.Role(PartRole.Embedded)) b.Blob(foot + Vector3.down * 0.1f, new Vector3(2.1f, 1.8f, 2.1f), 2, 0.02f, Swatch.Snow);
                using (b.Role(PartRole.Embedded)) f.Box(new Vector3(0f, 0.5f, 2.05f), new Vector3(1.2f, 1.2f, 1.2f), Swatch.SnowShadow);
                f.Box(new Vector3(0f, 0.48f, 2.67f), new Vector3(0.72f, 0.88f, 0.04f), Swatch.ClothBlack);
                b.Collide(foot + Vector3.up * 0.8f, new Vector3(3.6f, 1.6f, 3.6f));
            }
            b.Obstacle(foot, 2.2f);
        }
    }
}
