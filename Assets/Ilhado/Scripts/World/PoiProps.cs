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

    public static partial class PoiProps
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

        public static void LampPost(PoiBuild b, Vector3 position, float yaw, GameObject lamp)
        {
            const float reach = 1.8f;
            const Swatch iron = Swatch.MetalDark;
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            using (b.Group("Poste", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    f.Lathe(V(0f, -0.1f, 0f), 8, stackalloc Spin[]
                    {
                        new Spin(0.22f, 0f, Swatch.ConcreteDark),
                        new Spin(0.21f, 0.18f, Swatch.ConcreteDark),
                        new Spin(0.17f, 0.2f, Swatch.StoneDust),
                        new Spin(0.17f, 0.24f, iron),
                        new Spin(0.14f, 0.28f, Swatch.MetalPlateDark),
                        new Spin(0.12f, 0.62f, iron),
                        new Spin(0.15f, 0.66f, Swatch.MetalPlateDark),
                        new Spin(0.15f, 0.72f, iron),
                        new Spin(0.085f, 0.8f, Swatch.MetalPlateDark)
                    });
                }
                f.Lathe(V(0f, 0.7f, 0f), 8, stackalloc Spin[]
                {
                    new Spin(0.085f, 0f, iron),
                    new Spin(0.075f, 1.3f, iron),
                    new Spin(0.095f, 1.33f, Swatch.MetalPlateDark),
                    new Spin(0.095f, 1.38f, iron),
                    new Spin(0.072f, 1.41f, Swatch.MetalPlateDark),
                    new Spin(0.06f, 3.2f, iron),
                    new Spin(0.085f, 3.24f, Swatch.MetalPlateDark),
                    new Spin(0.085f, 3.34f, iron),
                    new Spin(0.05f, 3.4f, Swatch.MetalPlateDark),
                    new Spin(0.06f, 3.52f, Swatch.Brass),
                    new Spin(0f, 3.62f, Swatch.Gold)
                });
                f.Pipe(0.036f, 6, iron, false, stackalloc Vector3[] { V(0f, 3.9f, 0.05f), V(0f, 4.14f, 0.36f), V(0f, 4.24f, 0.78f), V(0f, 4.24f, 1.3f), V(0f, 4.19f, 1.62f), V(0f, 4.1f, reach) });
                f.Pipe(0.022f, 5, iron, false, stackalloc Vector3[] { V(0f, 3.5f, 0.06f), V(0f, 3.62f, 0.3f), V(0f, 3.86f, 0.46f), V(0f, 4.02f, 0.4f), V(0f, 4.04f, 0.28f), V(0f, 3.95f, 0.22f) });
                f.Lathe(V(0f, 3.89f, reach), 8, stackalloc Spin[]
                {
                    new Spin(0.17f, 0f, Swatch.MetalPlateDark),
                    new Spin(0.235f, 0f, Swatch.MetalPlateDark),
                    new Spin(0.24f, 0.04f, iron),
                    new Spin(0.2f, 0.09f, iron),
                    new Spin(0.09f, 0.17f, Swatch.MetalPlateDark),
                    new Spin(0.06f, 0.2f, iron),
                    new Spin(0.05f, 0.26f, Swatch.Brass),
                    new Spin(0f, 0.29f, Swatch.Gold)
                });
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
            const Swatch iron = Swatch.MetalDark;
            using (b.Group("Banco", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    float x = side * 0.66f;
                    using (b.Role(PartRole.Embedded))
                    {
                        f.Leg(V(x, -sink, 0.21f), V(x, 0.42f, 0.15f), new Vector2(0.05f, 0.075f), new Vector2(0.05f, 0.055f), iron, PoiShapes.capBoth);
                        f.Leg(V(x, -sink, -0.25f), V(x, 0.42f, -0.15f), new Vector2(0.05f, 0.075f), new Vector2(0.05f, 0.055f), iron, PoiShapes.capBoth);
                    }
                    f.Shape(V(x, 0f, 0f), PoiShapes.Yaw(-90f), 0.05f, 0.008f, iron, stackalloc Vector2[] { new Vector2(-0.19f, 0.4f), new Vector2(0.22f, 0.4f), new Vector2(0.235f, 0.44f), new Vector2(-0.16f, 0.44f), new Vector2(-0.255f, 0.84f), new Vector2(-0.3f, 0.83f) });
                    f.Pipe(0.018f, 5, iron, false, stackalloc Vector3[] { V(x, 0.42f, 0.2f), V(x, 0.58f, 0.23f), V(x, 0.645f, 0.17f), V(x, 0.64f, -0.17f) });
                    f.Pipe(0.014f, 5, Swatch.MetalPlateDark, false, stackalloc Vector3[] { V(x, 0.16f, 0.17f), V(x, 0.24f, 0f), V(x, 0.16f, -0.2f) });
                }
                f.Pipe(0.014f, 5, iron, false, stackalloc Vector3[] { V(-0.66f, 0.2f, -0.02f), V(0.66f, 0.2f, -0.02f) });
                for (int i = 0; i < 4; i++) f.Block(V(0f, 0.4575f, -0.125f + i * 0.106f), PoiShapes.Pitch(i == 3 ? 7f : 0f), V(1.54f, 0.035f, 0.09f), 0.009f, (i & 1) == 0 ? Swatch.WoodLight : Swatch.PlankDark);
                for (int i = 0; i < 3; i++) f.Block(V(0f, 0.57f + i * 0.118f, -0.177f - i * 0.028f), PoiShapes.Pitch(-13.5f), V(1.54f, 0.095f, 0.032f), 0.009f, (i & 1) == 0 ? Swatch.WoodLight : Swatch.PlankDark);
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int i = 0; i < 4; i++) f.Bolt(V(side * 0.66f, 0.474f, -0.125f + i * 0.106f), Quaternion.identity, 0.012f, 0.006f, Swatch.MetalPlate);
                }
                f.Solid(new Vector3(0f, 0.45f, -0.03f), new Vector3(1.56f, 0.9f, 0.5f));
            }
        }

        public static void PicnicTable(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = Lowest(b, position, yaw, 0.9f, 0.8f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            Swatch wood = b.biome == Biome.Tundra ? Swatch.WoodDark : Swatch.WoodLight;
            Swatch dark = PoiTones.Dark(wood);
            using (b.Group("Mesa", PartRole.Prop))
            {
                for (int i = 0; i < 4; i++) f.Block(V((i & 1) * 0.02f - 0.01f, 0.775f, -0.3f + i * 0.2f), V(1.78f, 0.05f, 0.19f), 0.012f, (i & 1) == 0 ? wood : PoiTones.Light(wood));
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int i = 0; i < 2; i++) f.Block(V(0f, 0.45f, side * (0.555f + i * 0.13f)), V(1.78f, 0.05f, 0.122f), 0.012f, i == 0 ? wood : PoiTones.Light(wood));
                    for (int lean = -1; lean <= 1; lean += 2)
                    {
                        using (b.Role(PartRole.Embedded)) f.Leg(V(side * 0.68f, -0.05f, lean * 0.62f), V(side * 0.68f, 0.75f, lean * 0.2f), new Vector2(0.06f, 0.11f), new Vector2(0.06f, 0.11f), dark, PoiShapes.capBoth);
                        f.Bolt(V(side * 0.71f, 0.425f, lean * 0.37f), PoiShapes.Yaw(side * 90f) * PoiShapes.toFront, 0.02f, 0.012f, Swatch.MetalDark);
                    }
                    f.Block(V(side * 0.68f, 0.4f, 0f), V(0.05f, 0.06f, 1.46f), 0.01f, dark);
                    f.Block(V(side * 0.68f, 0.735f, 0f), V(0.05f, 0.05f, 0.76f), 0.01f, dark);
                    f.Leg(V(side * 0.66f, 0.42f, 0f), V(side * 0.2f, 0.74f, 0f), 0.05f, 0.05f, dark);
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
                        Quaternion nudge = rotation * Quaternion.Euler(0f, level == 0 ? 0f : (PoiGoods.Pick(level * 7 + i, 3) - 0.5f) * 9f, 0f);
                        WoodCrate(b, center, nudge, 0.9f, (i + level) % 2 == 0 ? swatch : Swatch.PlankDark);
                    }
                }
                b.CollideRotated(new Vector3(position.x, lowest + levels * 0.45f, position.z), rotation, new Vector3(width * 0.96f, levels * 0.9f, 0.9f));
            }
            b.Obstacle(position, 0.6f + levels * 0.35f);
        }

        public static void WoodCrate(PoiBuild b, Vector3 center, Quaternion rotation, float size, Swatch swatch) => Crate(new ItemFrame(b, center, rotation), Vector3.zero, Quaternion.identity, Vector3.one * size, swatch);

        public static void Crate(this ItemFrame f, Vector3 center, Quaternion rotation, Vector3 size, Swatch swatch)
        {
            float small = Mathf.Min(size.x, Mathf.Min(size.y, size.z));
            float rail = small * 0.115f;
            float thick = small * 0.055f;
            float sink = thick * 0.62f;
            Swatch frame = swatch == Swatch.PlankDark || swatch == Swatch.WoodLight ? Swatch.WoodDark : PoiTones.Dark(swatch);
            Swatch other = PoiTones.Dark(swatch) == frame ? PoiTones.Light(swatch) : PoiTones.Dark(swatch);
            ItemFrame g = f.Sub(center, rotation);
            using (g.Piece(swatch))
            {
                for (int face = 0; face < 5; face++)
                {
                    bool lid = face == 4;
                    bool across = !lid && (face & 1) == 1;
                    Quaternion turn = lid ? PoiShapes.toBack : PoiShapes.Yaw(face * 90f);
                    float width = across ? size.z - thick * 2f : size.x;
                    float height = lid ? size.z : size.y - thick;
                    float reach = lid ? size.y * 0.5f : across ? size.x * 0.5f : size.z * 0.5f;
                    Vector3 middle = turn * V(0f, 0f, reach - thick * 0.5f) + (lid ? Vector3.zero : V(0f, -thick * 0.5f, 0f));
                    g.Panel(middle, turn, V(width, height, thick), rail, sink, frame, Swatch.RootDark);
                    float inside = height - rail * 2f - sink * 1.6f;
                    float wide = width - rail * 2f - sink * 1.6f;
                    int planks = Mathf.Max(3, Mathf.RoundToInt(inside / (small * 0.18f)));
                    float plank = inside / planks;
                    for (int i = 0; i < planks; i++) g.Card(middle + turn * V(0f, (i - (planks - 1) * 0.5f) * plank, thick * 0.5f - sink + 0.0045f + (i & 1) * 0.002f), turn, wide, plank - 0.012f, (i & 1) == 0 ? swatch : other);
                    if (lid) continue;
                    float slope = Mathf.Atan2(inside, wide) * Mathf.Rad2Deg;
                    g.Box(middle + turn * V(0f, 0f, thick * 0.5f - sink * 0.5f), turn * PoiShapes.Roll(across ? -slope : slope), V(Mathf.Sqrt(inside * inside + wide * wide) * 0.93f, rail * 0.8f, sink), frame);
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sy = -1; sy <= 1; sy += 2) g.Card(middle + turn * V(sx * (width * 0.5f - rail * 0.5f), sy * (height * 0.5f - rail * 0.5f), thick * 0.5f + 0.004f), turn * PoiShapes.Roll(45f), small * 0.022f, small * 0.022f, Swatch.MetalDark);
                    }
                }
            }
        }

        public static void WoodPile(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = Lowest(b, position, yaw, 0.9f, 0.4f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Lenha", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        for (int k = -1; k <= 1; k += 2) f.Leg(V(side * 0.775f, -0.05f, k * 0.22f), V(side * 0.8f, 1.12f, k * 0.22f), 0.08f, 0.07f, Swatch.WoodDark);
                    }
                }
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Block(V(0f, 0.05f, side * 0.22f), V(1.68f, 0.08f, 0.09f), 0.012f, Swatch.WoodDark);
                    f.Block(V(side * 0.8f, 0.96f, 0f), V(0.05f, 0.07f, 0.56f), 0.01f, Swatch.BarkLight);
                }
                for (int row = 0; row < 5; row++)
                {
                    int count = row % 2 == 0 ? 7 : 6;
                    for (int i = 0; i < count; i++)
                    {
                        float x = (i - (count - 1) * 0.5f) * 0.208f;
                        float push = (PoiGoods.Pick(seed, row * 9 + i) - 0.5f) * 0.06f;
                        float roll = PoiGoods.Pick(seed, row * 9 + i + 50) * 360f;
                        if ((i + row * 2) % 3 == 0) f.Timber(V(x, 0.19f + row * 0.185f, -0.33f + push), V(x, 0.19f + row * 0.185f, 0.33f + push), 0.1f, 0.096f, 7, Swatch.BarkDark, seed + row * 9 + i);
                        else Wedge(f, V(x, 0.19f + row * 0.185f, push), roll, 0.105f, 0.66f, i % 2 == 0 ? Swatch.BarkDark : Swatch.BarkLight);
                    }
                }
                if (b.biome == Biome.Tundra)
                {
                    f.Block(V(0f, 1.15f, 0f), Quaternion.Euler(-10f, 0f, 0f), V(1.9f, 0.05f, 0.96f), 0.012f, Swatch.PlankDark);
                    using (b.Role(PartRole.Decor)) f.Cushion(V(0f, 1.225f, 0f), Quaternion.Euler(-10f, 0f, 0f), V(1.84f, 0.12f, 0.9f), 0.05f, Swatch.Snow);
                }
                f.Solid(new Vector3(0f, 0.55f, 0f), new Vector3(1.66f, 1.1f, 0.7f));
            }
            b.Obstacle(position, 0.9f);
        }

        static void Wedge(ItemFrame f, Vector3 center, float roll, float radius, float length, Swatch bark)
        {
            const int arc = 4;
            System.Span<Vector2> ring = stackalloc Vector2[arc + 2];
            ring[0] = new Vector2(0f, -radius * 0.62f);
            for (int i = 0; i <= arc; i++)
            {
                float angle = (40f + i * 100f / arc) * Mathf.Deg2Rad;
                ring[i + 1] = new Vector2(Mathf.Cos(angle) * radius * 1.12f, Mathf.Sin(angle) * radius * 1.12f - radius * 0.45f);
            }
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Quaternion turn = f.rotation * PoiShapes.Roll(roll);
            Vector3 origin = f.At(center);
            Vector3 deep = f.rotation * Vector3.forward * (length * 0.5f);
            Vector3 inside = origin + turn * (Vector3)new Vector2(0f, 0.02f);
            for (int i = 0; i < ring.Length; i++)
            {
                Vector3 p = origin + turn * (Vector3)ring[i];
                Vector3 q = origin + turn * (Vector3)ring[(i + 1) % ring.Length];
                Swatch swatch = i == 0 ? Swatch.LogEnd : i == ring.Length - 1 ? Swatch.PlankLight : bark;
                kit.QuadFacing(p - deep, q - deep, q + deep, p + deep, (p + q) * 0.5f - inside, swatch);
                if (i == 0 || i == ring.Length - 1) continue;
                Vector3 tip = origin + turn * (Vector3)ring[0];
                kit.TriangleFacing(tip + deep, p + deep, q + deep, deep, Swatch.LogEnd);
                kit.TriangleFacing(tip - deep, p - deep, q - deep, -deep, Swatch.LogEnd);
            }
            if (f.b.noting) f.b.NoteRange(start, PartShape.Box, origin, turn, new Vector3(radius * 0.8f, radius * 0.7f, length * 0.5f), bark);
        }

        public static void Log(PoiBuild b, Vector3 position, float yaw, float length)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            Vector3 a = position + rotation * new Vector3(0f, 0f, -length * 0.5f);
            Vector3 c = position + rotation * new Vector3(0f, 0f, length * 0.5f);
            float ga = b.GroundAt(a.x, a.z);
            float gc = b.GroundAt(c.x, c.z);
            const float radius = 0.21f;
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Tora", PartRole.Prop))
            {
                Vector3 from = new Vector3(a.x, ga + radius - 0.05f, a.z);
                Vector3 to = new Vector3(c.x, gc + radius - 0.05f, c.z);
                var f = new ItemFrame(b, Vector3.zero, Quaternion.identity);
                f.Timber(from, to, radius, radius * 0.93f, 9, Swatch.BarkDark, seed);
                Vector3 along = (to - from).normalized;
                Vector3 side = Vector3.Cross(Vector3.up, along).normalized;
                Vector3 knot = Vector3.Lerp(from, to, 0.28f + PoiGoods.Pick(seed, 1) * 0.12f) + side * radius * 0.7f;
                f.Timber(knot, knot + (side + Vector3.up * 0.7f + along * 0.3f).normalized * 0.2f, 0.06f, 0.045f, 6, Swatch.BarkDark, seed + 2);
                for (int i = 0; i < 3; i++)
                {
                    Vector3 strip = Vector3.Lerp(from, to, 0.24f + i * 0.26f) + Vector3.up * (radius * 0.9f) + side * ((PoiGoods.Pick(seed, 4 + i) - 0.5f) * 0.12f);
                    Swatch moss = b.biome == Biome.Tundra ? Swatch.Snow : b.biome == Biome.Desert ? Swatch.DeadWood : Swatch.MossGreen;
                    f.Lump(strip, Quaternion.LookRotation(along), V(0.11f, 0.055f, 0.17f + PoiGoods.Pick(seed, 8 + i) * 0.08f), 1, 0.2f, i + 3, moss);
                }
                for (int i = 0; i < 4; i++)
                {
                    Vector3 shelf = Vector3.Lerp(from, to, 0.62f + i * 0.055f) - side * (radius * 0.92f) + Vector3.up * (0.05f - (i % 2) * 0.09f);
                    f.Lathe(shelf, Quaternion.LookRotation(along), 6, stackalloc Spin[] { new Spin(0.03f, -0.02f, Swatch.MushroomCream), new Spin(0.075f, 0f, Swatch.MushroomCream), new Spin(0.07f, 0.022f, Swatch.ClothOrange), new Spin(0f, 0.034f, Swatch.BruteLight) });
                }
                b.CollideRotated(new Vector3(position.x, (ga + gc) * 0.5f + radius - 0.05f, position.z), Quaternion.LookRotation(new Vector3(c.x - a.x, gc - ga, c.z - a.z)), new Vector3(radius * 1.8f, radius * 1.8f, length));
            }
        }

        public static void Stump(PoiBuild b, Vector3 position, bool axe)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, 0f);
            using (b.Group("Toco", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    f.Staves(V(0f, -0.1f, 0f), Quaternion.identity, 10, Swatch.BarkDark, Swatch.BarkLight, stackalloc Spin[]
                    {
                        new Spin(0.4f, 0f, Swatch.BarkDark),
                        new Spin(0.34f, 0.16f, Swatch.BarkDark),
                        new Spin(0.3f, 0.34f, Swatch.BarkDark),
                        new Spin(0.305f, 0.54f, Swatch.BarkDark),
                        new Spin(0.285f, 0.575f, Swatch.RootDark),
                        new Spin(0.2f, 0.58f, Swatch.LogEnd),
                        new Spin(0.185f, 0.58f, Swatch.LogLight),
                        new Spin(0.11f, 0.58f, Swatch.LogEnd),
                        new Spin(0.095f, 0.58f, Swatch.LogLight),
                        new Spin(0f, 0.58f, Swatch.LogEnd)
                    });
                    for (int i = 0; i < 5; i++)
                    {
                        float angle = i * 1.26f + 0.4f;
                        Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                        f.Leg(outward * 0.5f + V(0f, -0.07f, 0f), outward * 0.24f + V(0f, 0.2f, 0f), new Vector2(0.06f, 0.06f), new Vector2(0.15f, 0.13f), i % 2 == 0 ? Swatch.BarkDark : Swatch.BarkLight, PoiShapes.capLow);
                    }
                }
                if (axe)
                {
                    using (b.Role(PartRole.Decor))
                    {
                        var handle = new Vector3(0.82f, 0.57f, 0f);
                        Quaternion turn = Quaternion.LookRotation(new Vector3(handle.y, -handle.x, 0f), -handle);
                        Vector3 extents = PoiGoods.ExtentsOf("machado");
                        Vector3 bite = foot + V(-0.03f, 0.445f, 0.02f);
                        var g = new ItemFrame(b, Vector3.zero, Quaternion.identity);
                        g.Posed("machado", bite - turn * V(0f, extents.y * 0.8f, extents.z), turn, 1f, PoiGoods.hideNone);
                        for (int i = 0; i < 5; i++) f.Box(V((PoiGoods.Pick(i, 3) - 0.5f) * 0.4f, 0.487f, (PoiGoods.Pick(i, 5) - 0.5f) * 0.36f), PoiShapes.Yaw(i * 47f), V(0.07f, 0.014f, 0.03f), Swatch.LogEnd);
                    }
                }
                b.Collide(foot + Vector3.up * 0.25f, new Vector3(0.6f, 0.5f, 0.6f));
            }
        }

        public static void Campfire(PoiBuild b, Vector3 position, GameObject fire)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, 0f);
            b.Skip(10);
            using (b.Group("Fogueira", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    for (int i = 0; i < 11; i++)
                    {
                        float angle = i * Mathf.PI * 2f / 11f;
                        float grow = 0.88f + WorldNoise.Hash01(i, 4, 21) * 0.3f;
                        Vector3 stone = V(Mathf.Cos(angle) * 0.77f, 0f, Mathf.Sin(angle) * 0.77f);
                        stone.y = b.GroundAt(foot.x + stone.x, foot.z + stone.z) - foot.y + 0.05f;
                        bool dark = i % 3 == 0;
                        f.Mottled(stone, Quaternion.Euler(0f, i * 53f, i * 17f), V(0.2f, 0.15f, 0.17f) * grow, 1, 0.13f, i + 5, dark ? Swatch.RockDark : Swatch.RockMid, dark ? Swatch.RockMid : Swatch.RockLight, Swatch.Soot);
                    }
                }
                using (b.Role(PartRole.Ground)) f.Lathe(V(0f, -0.06f, 0f), 10, stackalloc Spin[] { new Spin(0.66f, 0f, Swatch.Soot), new Spin(0.6f, 0.12f, Swatch.Soot), new Spin(0.42f, 0.15f, Swatch.ClothBlack), new Spin(0f, 0.17f, Swatch.Soot) });
                for (int i = 0; i < 5; i++)
                {
                    float angle = (i * 72f + 20f) * Mathf.Deg2Rad;
                    Vector3 outer = V(Mathf.Cos(angle) * 0.44f, 0.09f, Mathf.Sin(angle) * 0.44f);
                    Vector3 inner = V(Mathf.Cos(angle + 0.5f) * 0.05f, 0.5f, Mathf.Sin(angle + 0.5f) * 0.05f);
                    f.Timber(outer, inner, 0.06f, 0.04f, 6, i % 2 == 0 ? Swatch.BarkDark : Swatch.Soot, i + 11);
                }
                for (int i = 0; i < 2; i++) f.Timber(V(-0.3f + i * 0.1f, 0.16f + i * 0.07f, 0.2f - i * 0.42f), V(0.28f, 0.15f + i * 0.07f, -0.16f + i * 0.3f), 0.055f, 0.05f, 6, Swatch.RootDark, i + 31);
                b.GlowCylinder(foot + Vector3.up * 0.09f, 0.34f, 0.05f, 8, Swatch.Ember);
            }
            b.Obstacle(foot, 0.95f);
            if (fire != null) b.Place(fire, foot + Vector3.up * 0.12f, 0f);
        }
    }
}
