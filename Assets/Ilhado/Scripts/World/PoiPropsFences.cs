using UnityEngine;

namespace Ilhado
{
    public static partial class PoiProps
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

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
                        if (i > 0)
                        {
                            b.NextPanel(previous, point, facing, swatch);
                            WallSegment(b, previous, point, kind, swatch, i);
                            b.EndPanel();
                        }
                        if (kind == FenceKind.Stone && i == 1) Quoin(b, previous, facing, swatch, -1f, Mathf.Max(previous.y, point.y));
                        if (kind == FenceKind.Stone && i == segments) Quoin(b, point, facing, swatch, 1f, Mathf.Max(previous.y, point.y));
                        previous = point;
                        continue;
                    }
                    b.NextPanel(i > 0 ? previous : point, point, facing, swatch);
                    Post(b, point, kind, swatch, facing);
                    if (i > 0) Rails(b, previous, point, kind, swatch, facing);
                    b.EndPanel();
                    previous = point;
                }
                b.ObstacleLine(from, to, 0.3f);
            }
        }

        static void Post(PoiBuild b, Vector3 point, FenceKind kind, Swatch swatch, Quaternion facing)
        {
            var f = new ItemFrame(b, point, facing);
            Swatch dark = PoiTones.Dark(swatch);
            Swatch light = PoiTones.Light(swatch);
            using (b.Role(PartRole.Embedded))
            {
                switch (kind)
                {
                    case FenceKind.Rail:
                        f.Lathe(V(0f, -0.15f, 0f), 7, stackalloc Spin[] { new Spin(0.088f, 0f, dark), new Spin(0.08f, 0.34f, dark), new Spin(0.073f, 1.2f, swatch), new Spin(0.052f, 1.25f, light), new Spin(0f, 1.255f, Swatch.LogEnd) });
                        break;
                    case FenceKind.Wire:
                        f.Lathe(V(0f, -0.15f, 0f), 6, stackalloc Spin[] { new Spin(0.09f, 0f, Swatch.ConcreteDark), new Spin(0.08f, 0.21f, Swatch.ConcreteDark), new Spin(0.045f, 0.215f, Swatch.ConcreteDark), new Spin(0.042f, 1.98f, Swatch.MetalLight), new Spin(0.055f, 1.98f, Swatch.MetalPlateDark), new Spin(0.05f, 2.02f, Swatch.MetalPlateDark), new Spin(0f, 2.06f, Swatch.MetalPlate) });
                        break;
                    default:
                        f.Stand(V(0f, -0.15f, 0f), Quaternion.identity, V(0.11f, 1.14f, 0.11f), 0.012f, swatch, light);
                        f.Block(V(0f, 0.985f, 0f), V(0.15f, 0.03f, 0.15f), 0.008f, swatch);
                        f.Loft(V(0f, 1.0f, 0f), Quaternion.identity, dark, light, PoiShapes.capNone, stackalloc Hoop[] { new Hoop(0f, 0.055f, 0.055f, 0f, dark), new Hoop(0.05f, 0.004f, 0.004f, 0f, light) });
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
            var f = new ItemFrame(b, Vector3.zero, Quaternion.identity);
            switch (kind)
            {
                case FenceKind.Rail:
                    {
                        int seed = PoiGoods.Seed(b, middle);
                        for (int k = 0; k < 2; k++)
                        {
                            float y = 0.42f + k * 0.42f;
                            float lean = (PoiGoods.Pick(seed, k) - 0.5f) * 0.07f;
                            Vector3 reach = delta * 0.045f;
                            Swatch bark = PoiGoods.Pick(seed, k + 4) < 0.35f ? PoiTones.Dark(swatch) : swatch;
                            f.Timber(a - reach + Vector3.up * (y + lean), c + reach + Vector3.up * (y - lean), 0.056f, 0.047f, 6, bark, seed + k);
                        }
                        b.CollideRotated(V(middle.x, (low + high) * 0.5f + 0.5f, middle.z), facing, V(0.14f, high - low + 1.0f, length));
                        return;
                    }
                case FenceKind.Wire:
                    f.Pipe(0.03f, 6, Swatch.MetalLight, false, stackalloc Vector3[] { a + Vector3.up * 1.84f, c + Vector3.up * 1.84f });
                    f.Pipe(0.012f, 4, Swatch.MetalPlate, false, stackalloc Vector3[] { a + Vector3.up * 0.14f, c + Vector3.up * 0.14f });
                    if (length > 0.3f) ChainLink(b, a + Vector3.up * 0.14f, c + Vector3.up * 0.14f, 1.69f);
                    b.CollideRotated(V(middle.x, (low + high) * 0.5f + 1.0f, middle.z), facing, V(0.08f, high - low + 2.0f, length));
                    return;
                default:
                    {
                        using (b.Piece(PartShape.Box, middle, facing, swatch))
                        {
                            for (int k = 0; k < 2; k++)
                            {
                                float y = 0.3f + k * 0.45f;
                                f.Bar(a + Vector3.up * y, c + Vector3.up * y, 0.05f, 0.09f, 0.012f, swatch);
                            }
                            int pickets = Mathf.Max(1, Mathf.FloorToInt(length / 0.16f));
                            for (int i = 1; i < pickets; i++)
                            {
                                Vector3 p = Vector3.Lerp(a, c, i / (float)pickets);
                                float ground = b.GroundAt(p.x, p.z);
                                float top = Mathf.Lerp(a.y, c.y, i / (float)pickets) + 0.92f;
                                float bottom = ground - 0.06f;
                                if (top - bottom < 0.3f) continue;
                                var g = new ItemFrame(b, V(p.x, 0f, p.z), facing * Quaternion.Euler(0f, 90f, 0f));
                                g.Shape(V(0f, 0f, 0.04f), Quaternion.identity, 0.026f, 0f, swatch, stackalloc Vector2[] { new Vector2(-0.042f, bottom), new Vector2(0.042f, bottom), new Vector2(0.042f, top - 0.055f), new Vector2(0f, top), new Vector2(-0.042f, top - 0.055f) });
                            }
                        }
                        b.CollideRotated(V(middle.x, (low + high) * 0.5f + 0.48f, middle.z), facing, V(0.14f, high - low + 0.96f, length));
                        return;
                    }
            }
        }

        static void ChainLink(PoiBuild b, Vector3 a, Vector3 c, float height)
        {
            Vector3 along = c - a;
            float length = along.magnitude;
            Vector3 side = Vector3.Cross(Vector3.up, along).normalized;
            using (b.Fine((a + c) * 0.5f))
            {
                using (b.Piece(PartShape.Box, (a + c) * 0.5f, Quaternion.LookRotation(along.normalized, Vector3.up), Swatch.MetalPlate))
                {
                    const float pitch = 0.26f;
                    const float half = 0.009f;
                    for (int direction = -1; direction <= 1; direction += 2)
                    {
                        for (float start = -height + pitch * 0.5f; start < length; start += pitch)
                        {
                            float x0 = Mathf.Max(0f, start);
                            float x1 = Mathf.Min(length, start + height);
                            if (x1 - x0 < 0.05f) continue;
                            float y0 = direction > 0 ? x0 - start : height - (x0 - start);
                            float y1 = direction > 0 ? x1 - start : height - (x1 - start);
                            Vector3 p = a + along * (x0 / length) + Vector3.up * y0 + side * (direction * 0.006f);
                            Vector3 q = a + along * (x1 / length) + Vector3.up * y1 + side * (direction * 0.006f);
                            Vector3 wide = Vector3.Cross(q - p, side).normalized * half;
                            b.kit.Quad(p - wide, q - wide, q + wide, p + wide, Swatch.MetalPlate);
                            b.kit.Quad(p + wide, q + wide, q - wide, p - wide, Swatch.MetalLight);
                        }
                    }
                }
            }
        }

        static void WallSegment(PoiBuild b, Vector3 a, Vector3 c, FenceKind kind, Swatch swatch, int index)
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
            var f = new ItemFrame(b, V(middle.x, low, middle.z), facing);
            int seed = PoiGoods.Seed(b, middle) + index * 13;
            using (b.Role(PartRole.Embedded))
            {
                using (f.Piece(swatch))
                {
                    if (adobe) AdobeWall(f, thickness, high - low, length, swatch, seed);
                    else StoneWall(f, thickness, high - low - (Mathf.Abs(delta.x) > Mathf.Abs(delta.z) ? 0.036f : 0f), length - 0.04f, swatch, seed, Mathf.Abs(delta.x) > Mathf.Abs(delta.z));
                }
            }
            b.CollideRotated(V(middle.x, (low + high) * 0.5f, middle.z), facing, V(thickness, high - low, length));
        }

        static void Quoin(PoiBuild b, Vector3 end, Quaternion facing, Swatch swatch, float way, float ground)
        {
            Vector3 along = facing * Vector3.forward;
            bool crossing = Mathf.Abs(along.x) > Mathf.Abs(along.z);
            float deep = crossing ? 0.38f : 0.4f;
            float wide = crossing ? 0.64f : 0.56f;
            Vector3 center = end - along * (way * (deep * 0.5f - 0.03f));
            float low = b.GroundAt(center.x, center.z) - 0.16f;
            float height = ground + 0.75f - low - (crossing ? 0.036f : 0f);
            int seed = PoiGoods.Seed(b, center);
            using (b.Role(PartRole.Embedded))
            {
                var f = new ItemFrame(b, V(center.x, low, center.z), facing);
                using (f.Piece(swatch))
                {
                    f.Faces(V(0f, height * 0.5f, 0f), V(wide - 0.08f, height, deep - 0.08f), PoiTones.Dark(PoiTones.Dark(swatch)), PoiBuild.faceAll & ~PoiBuild.faceBottom);
                    const int courses = 4;
                    float course = height / courses;
                    for (int k = 0; k < courses; k++)
                    {
                        float tone = PoiGoods.Pick(seed, k);
                        float shrink = (k & 1) * 0.026f;
                        Stone(f, V(0f, (k + 0.5f) * course, 0f), V(wide - shrink, course - 0.018f, deep - shrink), tone < 0.3f ? PoiTones.Dark(swatch) : tone > 0.75f ? PoiTones.Light(swatch) : swatch, PoiShapes.capNone);
                    }
                    f.Loft(V(0f, height, 0f), Quaternion.identity, swatch, PoiTones.Light(swatch), PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, wide * 0.5f + 0.02f, deep * 0.5f + 0.02f, 0.02f, PoiTones.Dark(swatch)), new Hoop(0.08f, wide * 0.5f + 0.04f, deep * 0.5f + 0.04f, 0.02f, swatch), new Hoop(0.13f, wide * 0.5f + 0.03f, deep * 0.5f + 0.03f, 0.02f, PoiTones.Light(swatch)), new Hoop(0.18f, wide * 0.32f, deep * 0.3f, 0.02f, PoiTones.Light(swatch)) });
                }
            }
        }

        static void AdobeWall(ItemFrame f, float thickness, float height, float length, Swatch swatch, int seed)
        {
            Swatch dark = PoiTones.Dark(swatch);
            Swatch light = PoiTones.Light(swatch);
            float x = thickness * 0.5f;
            f.Loft(Vector3.zero, Quaternion.identity, dark, light, PoiShapes.capHigh, stackalloc Hoop[]
            {
                new Hoop(0f, x + 0.04f, length * 0.5f, 0f, dark),
                new Hoop(0.42f, x + 0.03f, length * 0.5f, 0f, dark),
                new Hoop(0.45f, x, length * 0.5f, 0f, dark),
                new Hoop(height - 0.04f, x - 0.02f, length * 0.5f, 0f, swatch),
                new Hoop(height, x + 0.04f, length * 0.5f, 0f, dark),
                new Hoop(height + 0.06f, x + 0.03f, length * 0.5f, 0f, dark),
                new Hoop(height + 0.1f, x - 0.06f, length * 0.5f, 0f, light)
            });
            for (int side = -1; side <= 1; side += 2)
            {
                if (PoiGoods.Pick(seed, side + 3) > 0.34f) continue;
                float z = (PoiGoods.Pick(seed, side + 7) - 0.5f) * length * 0.4f;
                float y = 0.75f + PoiGoods.Pick(seed, side + 9) * 0.5f;
                for (int k = 0; k < 5; k++)
                {
                    int row = k / 2;
                    f.Box(V(side * (x - 0.012f), y + row * 0.095f, z + (k % 2 - 0.5f + (row & 1) * 0.35f) * 0.25f), V(0.034f, 0.08f, 0.225f), k % 2 == 0 ? Swatch.Clay : Swatch.SandstoneDark);
                }
            }
        }

        static void StoneWall(
            ItemFrame f,
            float thickness,
            float height,
            float length,
            Swatch swatch,
            int seed,
            bool crossing)
        {
            Swatch dark = PoiTones.Dark(swatch);
            Swatch light = PoiTones.Light(swatch);
            Swatch mortar = PoiTones.Dark(dark);
            f.Faces(V(0f, height * 0.5f, 0f), V(thickness - (crossing ? 0.07f : 0.076f), height, length + 0.04f), mortar, PoiBuild.faceAll & ~PoiBuild.faceBottom);
            int courses = Mathf.Max(3, Mathf.RoundToInt(height / 0.24f)) + (crossing ? 1 : 0);
            float course = height / courses;
            for (int k = 0; k < courses; k++)
            {
                int stones = 2 + (k + seed & 1);
                float at = -length * 0.5f;
                for (int i = 0; i < stones; i++)
                {
                    float share = i == stones - 1 ? length * 0.5f - at : length / stones * (0.8f + PoiGoods.Pick(seed, k * 5 + i) * 0.4f);
                    float tone = PoiGoods.Pick(seed, k * 5 + i + 60);
                    Swatch stone = tone < 0.28f ? dark : tone > 0.8f ? light : swatch;
                    float grow = (PoiGoods.Pick(seed, k * 5 + i + 30) - 0.5f) * 0.03f;
                    Stone(f, V(0f, (k + 0.5f) * course, at + share * 0.5f), V(thickness + grow, course - 0.018f, share - 0.022f), stone, PoiShapes.capNone);
                    at += share;
                }
            }
            for (int i = 0; i < 2; i++) Stone(f, V(0f, height + 0.045f, (i - 0.5f) * length * 0.5f), V(thickness + 0.08f, 0.1f, length * 0.5f - 0.012f), swatch);
        }

        public static void Stone(ItemFrame f, Vector3 center, Vector3 size, Swatch swatch, int caps = PoiShapes.capHigh)
        {
            Vector3 half = size * 0.5f;
            float cut = Mathf.Min(0.024f, Mathf.Min(half.x, half.y) * 0.5f);
            f.Loft(center, Quaternion.identity, PoiTones.Dark(swatch), swatch, caps, stackalloc Hoop[]
            {
                new Hoop(-half.y, half.x - cut, half.z - cut * 0.5f, 0f, swatch),
                new Hoop(cut - half.y, half.x, half.z, 0f, PoiTones.Dark(swatch)),
                new Hoop(half.y - cut, half.x, half.z, 0f, swatch),
                new Hoop(half.y, half.x - cut, half.z - cut * 0.5f, 0f, PoiTones.Light(swatch))
            });
        }

        static void Palisade(PoiBuild b, Vector3 from, Vector3 direction, float length, int count, Swatch swatch)
        {
            float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            Quaternion facing = Quaternion.Euler(0f, yaw, 0f);
            var f = new ItemFrame(b, Vector3.zero, Quaternion.identity);
            float low = float.MaxValue;
            float high = float.MinValue;
            Vector3 railFrom = Vector3.zero;
            for (int i = 0; i < count; i++)
            {
                Vector3 point = from + direction * ((i + 0.5f) * length / count);
                float ground = b.GroundAt(point.x, point.z);
                float height = 2.1f + WorldNoise.Hash01(i, count, 13) * 0.5f;
                float radius = 0.108f + WorldNoise.Hash01(i, 7, count) * 0.026f;
                Quaternion lean = Quaternion.Euler((WorldNoise.Hash01(i, 5, 3) - 0.5f) * 3f, 0f, (WorldNoise.Hash01(i, 5, 9) - 0.5f) * 3f);
                Swatch bark = i % 3 == 0 ? Swatch.BarkLight : i % 5 == 1 ? PoiTones.Dark(swatch) : swatch;
                using (b.Role(PartRole.Embedded)) f.Lathe(V(point.x, ground - 0.2f, point.z), lean, 6, WorldNoise.Hash01(i, 2, 4) * 2f, stackalloc Spin[] { new Spin(radius * 1.05f, 0f, bark), new Spin(radius * 0.94f, height + 0.16f, bark), new Spin(radius * 0.78f, height + 0.2f, Swatch.WoodLight), new Spin(0.012f, height + 0.48f, Swatch.LogEnd) });
                low = Mathf.Min(low, ground);
                high = Mathf.Max(high, ground + height);
                bool post = i % 5 == 0 || i == count - 1;
                if (!post) continue;
                Vector3 back = facing * V(-0.15f, 0f, 0f);
                Vector3 rail = V(point.x, ground, point.z) + back;
                if (i > 0)
                {
                    for (int k = 0; k < 2; k++)
                    {
                        float y = 0.62f + k * 0.98f;
                        f.Pipe(0.045f, 6, k == 0 ? Swatch.BarkLight : Swatch.WoodDark, true, stackalloc Vector3[] { railFrom + Vector3.up * y, rail + Vector3.up * (y + 0.03f) });
                    }
                }
                railFrom = rail;
                for (int k = 0; k < 2; k++) f.Block(V(point.x, ground - 0.2f, point.z) + lean * V(0f, 0.83f + k * 0.99f, 0f) + back * 0.5f, facing, V(0.31f, 0.13f, radius * 2.24f), 0.03f, Swatch.Leather);
            }
            Vector3 middle = from + direction * (length * 0.5f);
            b.CollideRotated(V(middle.x, (low + high) * 0.5f, middle.z), facing, V(0.24f, high - low, length));
            b.ObstacleLine(from, from + direction * length, 0.35f);
        }
    }
}
