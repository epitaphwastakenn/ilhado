using UnityEngine;

namespace Ilhado
{
    public static partial class PoiDecor
    {
        static readonly string[] broadleafs = { "Arvore", "Arvore Frondosa", "Arvore" };
        static readonly string[] blossoms = { "Ipe Rosa", "Ipe Amarelo" };
        static readonly string[] palms = { "Palmeira", "Palmeira Curva", "Palmeira Torta" };
        static readonly string[] dates = { "Tamareira", "Tamareira", "Palmeira" };
        static readonly string[] pines = { "Pinheiro Nevado", "Pinheiro", "Pinheiro Nevado" };
        static readonly string[] acacias = { "Acacia" };

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static void Tree(PoiBuild b, Vector3 position, float scale, TreeKind kind)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Arvore", PartRole.Prop))
            {
                switch (kind)
                {
                    case TreeKind.Palm:
                        b.Skip(3);
                        Grow(b, foot, b.biome == Biome.Desert ? dates : palms, 2.45f * scale, 5.4f * scale, seed);
                        break;
                    case TreeKind.Pine:
                        Grow(b, foot, pines, 1.75f * scale, 6f * scale, seed);
                        break;
                    case TreeKind.Acacia:
                        b.Skip(2);
                        Grow(b, foot, acacias, 2.5f * scale, 4.4f * scale, seed);
                        break;
                    default:
                        b.Skip(4);
                        Grow(b, foot, kind == TreeKind.Blossom ? blossoms : broadleafs, 2.05f * scale, 5.2f * scale, seed);
                        break;
                }
                b.Collide(foot + Vector3.up * 1.2f * scale, new Vector3(0.5f * scale, 2.4f * scale, 0.5f * scale));
            }
            b.Obstacle(foot, 0.45f * scale);
        }

        static void Grow(PoiBuild b, Vector3 foot, string[] names, float reach, float tallest, int seed)
        {
            int first = Mathf.FloorToInt(PoiGoods.Pick(seed, 3) * names.Length);
            for (int i = 0; i < names.Length; i++)
            {
                if (PoiFlora.Tree(b, foot, names[(first + i) % names.Length], reach, tallest, seed)) return;
            }
            var f = new ItemFrame(b, foot, 0f);
            float height = tallest * 0.5f;
            using (b.Role(PartRole.Embedded)) f.Timber(V(0f, -0.15f, 0f), V(0f, height, 0f), 0.2f, 0.12f, 7, Swatch.BarkDark, seed);
            using (b.Role(PartRole.Vegetation))
            {
                for (int i = 0; i < 4; i++)
                {
                    float angle = i * 1.7f;
                    float ring = i == 0 ? 0f : reach * 0.42f;
                    f.Lump(V(Mathf.Cos(angle) * ring, height + (i == 0 ? reach * 0.5f : reach * 0.2f), Mathf.Sin(angle) * ring), Quaternion.identity, V(reach * 0.6f, reach * 0.46f, reach * 0.6f), 1, 0.12f, seed + i, i % 2 == 0 ? Swatch.LeafMid : Swatch.LeafLight);
                }
            }
        }

        public static void Hydrant(PoiBuild b, Vector3 position)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            var f = new ItemFrame(b, foot, PoiGoods.Pick(PoiGoods.Seed(b, position), 1) * 360f);
            const Swatch paint = Swatch.ClothRed;
            const Swatch cap = Swatch.ClothYellow;
            using (b.Group("Hidrante", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    f.Lathe(V(0f, -0.05f, 0f), 10, stackalloc Spin[]
                    {
                        new Spin(0.17f, 0f, Swatch.ConcreteDark),
                        new Spin(0.17f, 0.08f, Swatch.ConcreteDark),
                        new Spin(0.155f, 0.08f, Swatch.TimberRed),
                        new Spin(0.155f, 0.115f, paint),
                        new Spin(0.115f, 0.12f, Swatch.TimberRed),
                        new Spin(0.105f, 0.48f, paint),
                        new Spin(0.14f, 0.5f, Swatch.TimberRed),
                        new Spin(0.145f, 0.535f, paint),
                        new Spin(0.125f, 0.55f, Swatch.MushroomRed),
                        new Spin(0.11f, 0.63f, paint),
                        new Spin(0.06f, 0.7f, Swatch.MushroomRed),
                        new Spin(0.035f, 0.71f, cap),
                        new Spin(0.03f, 0.765f, cap),
                        new Spin(0f, 0.765f, Swatch.Gold)
                    });
                }
                using (f.Piece(paint))
                {
                    for (int side = 0; side < 3; side++)
                    {
                        Quaternion turn = PoiShapes.Yaw(side * 90f - 90f) * PoiShapes.toFront;
                        float size = side == 1 ? 1.2f : 1f;
                        f.Lathe(V(0f, side == 1 ? 0.33f : 0.37f, 0f), turn, 8, stackalloc Spin[] { new Spin(0.05f * size, 0.08f, Swatch.TimberRed), new Spin(0.05f * size, 0.135f, paint), new Spin(0.064f * size, 0.137f, cap), new Spin(0.064f * size, 0.165f, cap), new Spin(0.05f * size, 0.178f, Swatch.Gold), new Spin(0.022f, 0.18f, Swatch.BrassDark), new Spin(0.022f, 0.205f, Swatch.Brass), new Spin(0f, 0.205f, Swatch.Gold) });
                    }
                    for (int i = 0; i < 6; i++)
                    {
                        float angle = i * Mathf.PI / 3f + 0.26f;
                        f.Bolt(V(Mathf.Cos(angle) * 0.137f, 0.065f, Mathf.Sin(angle) * 0.137f), Quaternion.identity, 0.014f, 0.018f, Swatch.MetalLight);
                    }
                    f.Pipe(0.006f, 4, Swatch.MetalLight, false, stackalloc Vector3[] { V(0.15f, 0.33f, 0f), V(0.17f, 0.25f, 0.03f), V(0.13f, 0.21f, 0.08f), V(0.09f, 0.26f, 0.09f) });
                }
                b.Collide(foot + Vector3.up * 0.36f, new Vector3(0.36f, 0.72f, 0.36f));
            }
        }

        public static void Planter(PoiBuild b, Vector3 position, float yaw, float width, float depth, Swatch stone)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, width * 0.5f, depth * 0.5f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch dark = PoiTones.Dark(stone);
            using (b.Group("Canteiro", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    using (f.Piece(stone))
                    {
                        for (int side = -1; side <= 1; side += 2)
                        {
                            Kerb(f, V(0f, 0f, side * (depth * 0.5f - 0.1f)), Quaternion.identity, width, stone, dark, seed + side);
                            Kerb(f, V(side * (width * 0.5f - 0.1f), 0f, 0f), PoiShapes.Yaw(90f), depth - 0.4f, stone, dark, seed + side * 3);
                        }
                        f.Loft(V(0f, 0.3f, 0f), Quaternion.identity, Swatch.Mud, Swatch.Soil, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, width * 0.5f - 0.19f, depth * 0.5f - 0.19f, 0f, Swatch.Mud), new Hoop(0.12f, width * 0.5f - 0.19f, depth * 0.5f - 0.19f, 0f, Swatch.Mud), new Hoop(0.18f, width * 0.5f - 0.38f, depth * 0.5f - 0.38f, 0f, Swatch.Mud) });
                    }
                }
                using (b.Role(PartRole.Vegetation))
                {
                    int plants = Mathf.Max(2, Mathf.RoundToInt(width * depth / 0.9f));
                    Swatch bloom = Swatch.ClothRed;
                    for (int i = 0; i < plants; i++)
                    {
                        b.Skip(2);
                        Swatch choice = b.biome == Biome.Desert ? b.Pick(Swatch.Cactus, Swatch.CactusDark) : b.Pick(Swatch.LeafLight, Swatch.LeafMid, Swatch.ClothRed, Swatch.ClothYellow, Swatch.ClothPink);
                        b.Skip(1);
                        if (i == 0) bloom = choice;
                    }
                    Bed(f, width - 0.5f, depth - 0.5f, bloom, seed);
                }
                f.Solid(new Vector3(0f, 0.25f, 0f), new Vector3(width, 0.5f, depth));
            }
            b.Obstacle(position, Mathf.Max(width, depth) * 0.45f);
        }

        static void Kerb(
            ItemFrame f,
            Vector3 middle,
            Quaternion turn,
            float length,
            Swatch stone,
            Swatch dark,
            int seed)
        {
            int stones = Mathf.Max(1, Mathf.RoundToInt(length / 0.62f));
            float piece = length / stones;
            for (int i = 0; i < stones; i++)
            {
                float x = (i - (stones - 1) * 0.5f) * piece;
                float roll = PoiGoods.Pick(seed, i);
                f.Stand(middle + turn * V(x, -0.08f, 0f), turn, V(piece - 0.008f, 0.51f, 0.17f), 0.012f, roll < 0.3f ? dark : stone, PoiTones.Light(stone));
            }
            int caps = Mathf.Max(1, Mathf.RoundToInt(length / 0.9f));
            float cap = length / caps;
            for (int i = 0; i < caps; i++) f.Block(middle + turn * V((i - (caps - 1) * 0.5f) * cap, 0.47f, 0f), turn, V(cap - 0.008f, 0.1f, 0.24f), 0.02f, i % 2 == 0 ? stone : PoiTones.Light(stone));
        }

        static void Bed(ItemFrame f, float width, float depth, Swatch bloom, int seed)
        {
            PoiBuild b = f.b;
            bool desert = b.biome == Biome.Desert;
            bool tundra = b.biome == Biome.Tundra;
            const float soil = 0.47f;
            if (desert)
            {
                int count = Mathf.Max(2, Mathf.RoundToInt(width * depth / 0.55f));
                for (int i = 0; i < count; i++)
                {
                    float x = Along(i, count, width) + (PoiGoods.Pick(seed, i) - 0.5f) * 0.16f;
                    float z = (PoiGoods.Pick(seed, i + 40) - 0.5f) * depth * 0.7f;
                    string kind = i % 3 == 0 ? "Cacto Barril" : i % 3 == 1 ? "Cacto Jovem" : "Cacto Barril";
                    float scale = kind == "Cacto Jovem" ? 0.34f : 0.42f + PoiGoods.Pick(seed, i + 80) * 0.2f;
                    if (!PoiFlora.Plant(f, kind, V(x, soil - 0.02f, z), PoiGoods.Pick(seed, i + 60) * 360f, scale, 1f, true)) f.Lump(V(x, soil + 0.12f, z), Quaternion.identity, V(0.13f, 0.17f, 0.13f), 1, 0.05f, seed + i, i % 2 == 0 ? Swatch.Cactus : Swatch.CactusDark);
                }
                for (int i = 0; i < count * 2; i++) f.Lump(V((PoiGoods.Pick(seed, i + 100) - 0.5f) * width, soil, (PoiGoods.Pick(seed, i + 130) - 0.5f) * depth), Quaternion.Euler(0f, i * 40f, 0f), V(0.06f, 0.035f, 0.05f), 0, 0.16f, seed + i, i % 2 == 0 ? Swatch.SandstoneDark : Swatch.PaleRock);
                return;
            }
            Swatch[] blooms = tundra ? new[] { Swatch.White, Swatch.ClothBlue, Swatch.LichPurple } : new[] { Swatch.ClothRed, Swatch.ClothYellow, Swatch.BlossomPink, Swatch.White, Swatch.ClothOrange };
            Swatch second = blooms[Mathf.FloorToInt(PoiGoods.Pick(seed, 1) * blooms.Length)];
            Swatch first = tundra ? blooms[Mathf.FloorToInt(PoiGoods.Pick(seed, 2) * blooms.Length)] : bloom == Swatch.LeafLight || bloom == Swatch.LeafMid ? Swatch.BlossomPink : bloom;
            int columns = Mathf.Max(2, Mathf.RoundToInt(width / 0.3f));
            int rows = Mathf.Max(1, Mathf.RoundToInt(depth / 0.34f));
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    int roll = seed + r * 37 + c;
                    Vector3 spot = V(Along(c, columns, width) + (PoiGoods.Pick(roll, 1) - 0.5f) * 0.12f, soil - 0.02f, Along(r, rows, depth) + (PoiGoods.Pick(roll, 2) - 0.5f) * 0.12f);
                    float kind = PoiGoods.Pick(roll, 3);
                    if (kind < 0.2f) PoiFlora.Tuft(f, spot, 0.24f, 0.14f, tundra ? Swatch.FrozenGrass : Swatch.LeafLight, tundra ? Swatch.PineLight : Swatch.LeafMid, roll);
                    else PoiFlora.Flower(f, spot, 0.2f + PoiGoods.Pick(roll, 4) * 0.13f, 0.085f + PoiGoods.Pick(roll, 6) * 0.02f, (r + c) % 3 == 0 ? second : first, roll);
                }
            }
            if (tundra) f.Cushion(V(-width * 0.3f, soil + 0.02f, depth * 0.24f), V(width * 0.4f, 0.09f, depth * 0.5f), 0.04f, Swatch.Snow);
        }

        static float Along(int index, int count, float length) => ((index + 0.5f) / count - 0.5f) * length;

        public static void Bandstand(PoiBuild b, Vector3 position, float yaw, Swatch roof, Swatch trim)
        {
            const float radius = 3.4f;
            const float deck = 0.9f;
            const float height = 2.7f;
            float lowest = PoiProps.Lowest(b, position, yaw, radius, radius);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            Swatch trimDark = PoiTones.Dark(trim);
            using (b.Group("Coreto", PartRole.Structure))
            {
                using (b.Role(PartRole.Embedded))
                {
                    using (b.Piece(PartShape.Prism, f.origin, f.rotation, Swatch.StoneBlock))
                    {
                        f.Lathe(V(0f, -0.2f, 0f), PoiShapes.Yaw(0f), 8, stackalloc Spin[] { new Spin(radius * 0.985f, 0f, Swatch.SlateDark), new Spin(radius * 0.985f, deck + 0.13f, Swatch.SlateDark) });
                        for (int row = 0; row < 3; row++)
                        {
                            for (int k = 0; k < 8; k++)
                            {
                                Vector3 a = Corner(k, radius);
                                Vector3 c = Corner(k + 1, radius);
                                int stones = row % 2 == 0 ? 4 : 5;
                                for (int i = 0; i < stones; i++)
                                {
                                    Vector3 p = Vector3.Lerp(a, c, (i + 0.5f) / stones);
                                    float length = (c - a).magnitude / stones;
                                    Vector3 facing = Vector3.Cross((c - a).normalized, Vector3.up);
                                    Quaternion face = Quaternion.LookRotation(facing * Mathf.Sign(Vector3.Dot(facing, p)));
                                    f.Block(p + V(0f, -0.055f + row * 0.29f, 0f), face, V(length - 0.012f, 0.278f, 0.1f), 0.018f, (i * 3 + k + row) % 5 < 2 ? Swatch.StoneBlockDark : (i + k * 2 + row) % 7 == 0 ? Swatch.RockLight : Swatch.StoneBlock);
                                }
                            }
                        }
                    }
                }
                using (b.Role(PartRole.Floor))
                {
                    using (b.Piece(PartShape.Prism, f.origin, f.rotation, Swatch.PlankLight))
                    {
                        Octagon(f, radius + 0.09f, deck - 0.11f, deck - 0.02f, trim, trimDark);
                        const int planks = 18;
                        for (int i = 0; i < planks; i++)
                        {
                            float x = (i - (planks - 1) * 0.5f) * (radius * 2f * 0.924f / planks);
                            float half = Mathf.Min(radius * 0.924f, radius * 0.924f * 1.4142f - Mathf.Abs(x) - 0.12f);
                            f.Faces(V(x, deck - 0.02f, 0f), V(radius * 2f * 0.924f / planks - 0.012f, 0.05f, half * 2f), i % 3 == 0 ? Swatch.WoodLight : i % 3 == 1 ? Swatch.PlankLight : Swatch.PlankDark, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                        }
                    }
                }
                for (int k = 0; k < 8; k++)
                {
                    Vector3 post = Corner(k, radius - 0.3f) + V(0f, deck, 0f);
                    f.Lathe(post, 8, stackalloc Spin[] { new Spin(0.13f, 0f, trim), new Spin(0.13f, 0.12f, trim), new Spin(0.08f, 0.16f, trimDark), new Spin(0.065f, 0.3f, trim), new Spin(0.07f, 1.0f, trim), new Spin(0.095f, 1.04f, trimDark), new Spin(0.07f, 1.08f, trim), new Spin(0.055f, height - 0.34f, trim), new Spin(0.09f, height - 0.28f, trimDark), new Spin(0.11f, height - 0.2f, trim), new Spin(0.11f, height + 0.02f, trim) });
                    Vector3 next = Corner(k + 1, radius - 0.3f) + V(0f, deck, 0f);
                    Vector3 along = (next - post).normalized;
                    Quaternion turn = Quaternion.LookRotation(Vector3.Cross(along, Vector3.up));
                    using (f.Piece(trim))
                    {
                        for (int end = 0; end < 2; end++)
                        {
                            Vector3 root = end == 0 ? post : next;
                            Vector3 reach = end == 0 ? along : -along;
                            f.Pipe(0.026f, 5, trim, false, stackalloc Vector3[] { root + reach * 0.07f + V(0f, height - 0.62f, 0f), root + reach * 0.2f + V(0f, height - 0.38f, 0f), root + reach * 0.5f + V(0f, height - 0.18f, 0f) });
                        }
                        f.Block((post + next) * 0.5f + V(0f, height - 0.1f, 0f), turn, V((next - post).magnitude - 0.12f, 0.13f, 0.07f), 0.014f, trim);
                        if (k == 7) continue;
                        float span = (next - post).magnitude;
                        f.Block((post + next) * 0.5f + V(0f, 0.93f, 0f), turn, V(span - 0.1f, 0.06f, 0.1f), 0.02f, trim);
                        f.Block((post + next) * 0.5f + V(0f, 0.16f, 0f), turn, V(span - 0.1f, 0.05f, 0.06f), 0.012f, trimDark);
                        const int balusters = 9;
                        for (int i = 0; i < balusters; i++) f.Lathe(Vector3.Lerp(post, next, (i + 1f) / (balusters + 1f)) + V(0f, 0.18f, 0f), 5, stackalloc Spin[] { new Spin(0.02f, 0f, trimDark), new Spin(0.036f, 0.2f, trim), new Spin(0.018f, 0.38f, trimDark), new Spin(0.03f, 0.52f, trim), new Spin(0.02f, 0.73f, trim) });
                    }
                }
                using (b.Role(PartRole.Roof))
                {
                    float eave = deck + height;
                    using (b.Piece(PartShape.Prism, f.At(V(0f, eave, 0f)), f.rotation, roof))
                    {
                        Swatch roofDark = PoiTones.Dark(roof);
                        for (int k = 0; k < 8; k++)
                        {
                            const int courses = 5;
                            for (int row = 0; row < courses; row++)
                            {
                                float t0 = row / (float)courses;
                                float t1 = (row + 1f) / courses;
                                Vector3 a = Corner(k, Mathf.Lerp(radius + 0.42f, 0.24f, t0)) + V(0f, eave + 0.02f + Rise(t0), 0f);
                                Vector3 c = Corner(k + 1, Mathf.Lerp(radius + 0.42f, 0.24f, t0)) + V(0f, eave + 0.02f + Rise(t0), 0f);
                                Vector3 d = Corner(k + 1, Mathf.Lerp(radius + 0.36f, 0.2f, t1)) + V(0f, eave + Rise(t1), 0f);
                                Vector3 e = Corner(k, Mathf.Lerp(radius + 0.36f, 0.2f, t1)) + V(0f, eave + Rise(t1), 0f);
                                Vector3 drop = V(0f, 0.05f, 0f);
                                b.kit.QuadAround(f.At(a), f.At(c), f.At(d), f.At(e), f.At(V(0f, eave - 0.6f, 0f)), (row + k) % 2 == 0 ? roof : roofDark);
                                b.kit.QuadFacing(f.At(a - drop), f.At(c - drop), f.At(c), f.At(a), f.rotation * (a + c - V(0f, a.y + c.y, 0f)), roofDark);
                            }
                            for (int row = 0; row < courses; row++)
                            {
                                float t0 = row / (float)courses;
                                float t1 = (row + 1f) / courses;
                                f.Pipe(0.05f, 5, trim, false, stackalloc Vector3[] { Corner(k, Mathf.Lerp(radius + 0.42f, 0.22f, t0)) + V(0f, eave + 0.03f + Rise(t0), 0f), Corner(k, Mathf.Lerp(radius + 0.42f, 0.22f, t1)) + V(0f, eave + 0.03f + Rise(t1), 0f) });
                            }
                            Vector3 low = Corner(k, radius + 0.4f) + V(0f, eave, 0f);
                            Vector3 high = Corner(k + 1, radius + 0.4f) + V(0f, eave, 0f);
                            Quaternion turn = Quaternion.LookRotation(V(low.x + high.x, 0f, low.z + high.z).normalized);
                            f.Block((low + high) * 0.5f + V(0f, -0.06f, 0f), turn, V((high - low).magnitude, 0.13f, 0.07f), 0.014f, trim);
                            const int scallops = 9;
                            for (int i = 0; i < scallops; i++) f.Shape(Vector3.Lerp(low, high, (i + 0.5f) / scallops) + V(0f, -0.12f, 0f) + turn * V(0f, 0f, 0.012f), turn, 0.024f, 0f, i % 2 == 0 ? trim : roof, stackalloc Vector2[] { new Vector2(-0.15f, 0f), new Vector2(-0.15f, -0.09f), new Vector2(-0.08f, -0.17f), new Vector2(0f, -0.2f), new Vector2(0.08f, -0.17f), new Vector2(0.15f, -0.09f), new Vector2(0.15f, 0f) });
                        }
                        Octagon(f, radius + 0.36f, eave - 0.02f, eave + 0.02f, Swatch.PlankLight, Swatch.WoodLight);
                    }
                    f.Lathe(V(0f, eave + 1.56f, 0f), 8, stackalloc Spin[] { new Spin(0.32f, 0f, trim), new Spin(0.28f, 0.1f, trimDark), new Spin(0.09f, 0.16f, Swatch.Brass), new Spin(0.17f, 0.32f, Swatch.Gold), new Spin(0.15f, 0.42f, Swatch.Gold), new Spin(0.04f, 0.5f, Swatch.Brass), new Spin(0.02f, 0.86f, Swatch.Brass), new Spin(0f, 0.9f, Swatch.Gold) });
                }
                for (int i = 0; i < 3; i++)
                {
                    float rise = deck * (i + 1) / 4f;
                    f.Block(V(0f, rise * 0.5f, radius + 0.15f + (2 - i) * 0.3f), V(1.4f, rise, 0.3f), 0.016f, Swatch.StoneBlockDark);
                    f.Block(V(0f, rise - 0.02f, radius + 0.163f + (2 - i) * 0.3f), V(1.46f, 0.07f, 0.34f), 0.02f, Swatch.StoneBlock);
                }
                using (b.Role(PartRole.Decor)) f.Lathe(V(0f, deck + height - 0.72f, 0f), 8, stackalloc Spin[] { new Spin(0f, 0f, Swatch.Brass), new Spin(0.05f, 0.02f, Swatch.Brass), new Spin(0.13f, 0.08f, Swatch.Flash), new Spin(0.15f, 0.26f, Swatch.Flash), new Spin(0.17f, 0.28f, Swatch.BrassDark), new Spin(0.05f, 0.4f, Swatch.Brass), new Spin(0.014f, 0.42f, Swatch.BrassDark), new Spin(0.014f, 0.74f, Swatch.BrassDark) });
                f.Solid(new Vector3(0f, deck * 0.5f, 0f), new Vector3(radius * 1.6f, deck, radius * 1.6f));
                f.Solid(new Vector3(0f, deck * 0.5f, radius + 0.45f), new Vector3(1.4f, deck * 0.6f, 0.9f));
            }
            b.Obstacle(f.origin, radius);
        }

        static float Rise(float t) => 1.62f * (0.72f * t + 0.28f * t * t);

        static Vector3 Corner(int k, float radius)
        {
            float angle = (k + 0.5f) * Mathf.PI * 0.25f;
            return new Vector3(Mathf.Sin(angle) * radius, 0f, Mathf.Cos(angle) * radius);
        }

        static void Octagon(ItemFrame f, float radius, float low, float high, Swatch side, Swatch flat)
        {
            MeshKit kit = f.b.kit;
            Vector3 middle = f.At(V(0f, (low + high) * 0.5f, 0f));
            for (int k = 0; k < 8; k++)
            {
                Vector3 a = Corner(k, radius);
                Vector3 c = Corner(k + 1, radius);
                kit.QuadAround(f.At(a + V(0f, low, 0f)), f.At(c + V(0f, low, 0f)), f.At(c + V(0f, high, 0f)), f.At(a + V(0f, high, 0f)), middle, side);
                kit.TriangleAround(f.At(V(0f, high, 0f)), f.At(a + V(0f, high, 0f)), f.At(c + V(0f, high, 0f)), middle, flat);
                kit.TriangleAround(f.At(V(0f, low, 0f)), f.At(a + V(0f, low, 0f)), f.At(c + V(0f, low, 0f)), middle, flat);
            }
        }

        public static void Statue(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 1.1f, 1.1f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            b.Skip(1);
            const Swatch stone = Swatch.StoneBlock;
            const Swatch dark = Swatch.StoneBlockDark;
            const Swatch bronze = Swatch.BrassDark;
            const Swatch shine = Swatch.Brass;
            const Swatch shade = Swatch.Rust;
            using (b.Group("Estatua", PartRole.Structure))
            {
                using (b.Role(PartRole.Embedded))
                {
                    f.Block(V(0f, 0.11f, 0f), V(2.2f, 0.42f, 2.2f), 0.04f, dark);
                    f.Block(V(0f, 0.41f, 0f), V(1.8f, 0.2f, 1.8f), 0.035f, stone);
                }
                using (f.Piece(stone))
                {
                    f.Loft(V(0f, 0.5f, 0f), Quaternion.identity, dark, stone, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.76f, 0.76f, 0.03f, dark), new Hoop(0.1f, 0.76f, 0.76f, 0.03f, dark), new Hoop(0.18f, 0.64f, 0.64f, 0.03f, stone, Swatch.RockLight), new Hoop(1.22f, 0.62f, 0.62f, 0.03f, stone, Swatch.RockLight), new Hoop(1.3f, 0.7f, 0.7f, 0.03f, dark), new Hoop(1.4f, 0.76f, 0.76f, 0.03f, Swatch.RockLight), new Hoop(1.5f, 0.76f, 0.76f, 0.03f, stone), new Hoop(1.51f, 0.62f, 0.62f, 0.03f, dark) });
                    for (int face = 0; face < 4; face++)
                    {
                        Quaternion turn = PoiShapes.Yaw(face * 90f);
                        if (face == 0) continue;
                        f.Panel(turn * V(0f, 1.2f, 0.628f), turn, V(0.92f, 0.86f, 0.04f), 0.06f, 0.018f, Swatch.RockLight, dark);
                    }
                    f.Block(V(0f, 1.24f, 0.638f), V(0.84f, 0.5f, 0.04f), 0.014f, bronze);
                    for (int i = 0; i < 4; i++) f.Box(V(i == 3 ? -0.12f : 0f, 1.38f - i * 0.09f, 0.659f), V(i == 0 ? 0.42f : i == 3 ? 0.4f : 0.64f, 0.03f, 0.008f), i == 0 ? Swatch.Gold : Swatch.RootDark);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        for (int end = -1; end <= 1; end += 2) f.Bolt(V(side * 0.38f, 1.24f + end * 0.21f, 0.658f), PoiShapes.toFront, 0.018f, 0.012f, Swatch.Gold);
                    }
                }
                using (f.Piece(bronze))
                {
                    f.Block(V(0f, 2.05f, 0f), V(0.86f, 0.09f, 0.66f), 0.02f, shade);
                    f.Lump(V(0.22f, 2.13f, -0.1f), Quaternion.identity, V(0.24f, 0.16f, 0.2f), 1, 0.14f, 3, shade);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        bool forward = side > 0;
                        Vector3 heel = V(side * 0.12f, forward ? 2.24f : 2.09f, forward ? 0.02f : -0.04f);
                        Vector3 knee = V(side * 0.13f, forward ? 2.5f : 2.42f, forward ? 0.13f : 0.0f);
                        Vector3 hip = V(side * 0.09f, 2.76f, 0f);
                        f.Block(heel + V(0f, 0.025f, 0.05f), V(0.12f, 0.08f, 0.26f), 0.02f, shade);
                        f.Loft(heel, Quaternion.FromToRotation(Vector3.up, (knee - heel).normalized), shade, bronze, PoiShapes.capNone, stackalloc Hoop[] { new Hoop(0f, 0.066f, 0.07f, 0.02f, shade), new Hoop((knee - heel).magnitude * 0.72f, 0.085f, 0.09f, 0.026f, shade, bronze), new Hoop((knee - heel).magnitude * 0.78f, 0.076f, 0.08f, 0.024f, bronze, shine), new Hoop((knee - heel).magnitude, 0.078f, 0.084f, 0.024f, bronze, shine) });
                        f.Leg(knee, hip, 0.15f, 0.19f, bronze);
                    }
                    f.Loft(V(0f, 2.62f, 0f), Quaternion.identity, shade, bronze, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.27f, 0.2f, 0.07f, shade, shade, 0f, -0.03f), new Hoop(0.16f, 0.2f, 0.145f, 0.055f, bronze, shine), new Hoop(0.2f, 0.205f, 0.15f, 0.055f, shade), new Hoop(0.25f, 0.2f, 0.145f, 0.055f, shade), new Hoop(0.45f, 0.25f, 0.155f, 0.065f, bronze, shine), new Hoop(0.54f, 0.21f, 0.13f, 0.06f, bronze, shine), new Hoop(0.58f, 0.08f, 0.08f, 0.03f, shine) });
                    f.Sheet(6, 4, V(0f, 2.8f, 0.1f), bronze, shade, shade, (u, v) => V(Mathf.Lerp(-0.23f, 0.23f, u) * (1f + v * 0.5f), 3.13f - v * 0.86f, -0.13f - v * 0.16f - Mathf.Abs(Mathf.Sin(u * Mathf.PI * 2.5f)) * 0.05f * (0.3f + v)));
                    f.Lathe(V(0f, 3.16f, 0.01f), 8, stackalloc Spin[] { new Spin(0.07f, 0f, bronze), new Spin(0.068f, 0.06f, bronze), new Spin(0.105f, 0.1f, bronze), new Spin(0.122f, 0.19f, shine), new Spin(0.12f, 0.27f, bronze), new Spin(0f, 0.3f, bronze) });
                    f.Leg(V(0f, 3.33f, 0.11f), V(0f, 3.3f, 0.155f), 0.034f, 0.04f, shine);
                    f.Box(V(0f, 3.26f, 0.115f), V(0.07f, 0.014f, 0.016f), shade);
                    for (int side = -1; side <= 1; side += 2) f.Box(V(side * 0.045f, 3.35f, 0.114f), V(0.03f, 0.018f, 0.014f), Swatch.RootDark);
                    ItemFrame hat = f.Sub(V(0f, 3.4f, 0f), PoiShapes.Pitch(-6f));
                    hat.Lathe(Vector3.zero, 10, stackalloc Spin[] { new Spin(0.12f, -0.01f, shade), new Spin(0.26f, 0.0f, shade), new Spin(0.262f, 0.018f, shine), new Spin(0.135f, 0.026f, bronze), new Spin(0.138f, 0.026f, shade), new Spin(0.134f, 0.06f, shade), new Spin(0.128f, 0.06f, bronze), new Spin(0.105f, 0.16f, bronze), new Spin(0.06f, 0.17f, shine), new Spin(0f, 0.145f, shade) });
                    f.Leg(V(0.23f, 3.08f, 0.01f), V(0.42f, 3.2f, 0.12f), 0.12f, 0.1f, bronze);
                    f.Leg(V(0.42f, 3.2f, 0.12f), V(0.44f, 3.52f, 0.2f), 0.1f, 0.076f, bronze);
                    f.Ball(V(0.44f, 3.56f, 0.21f), V(0.055f, 0.06f, 0.05f), 0, shine);
                    f.Lathe(V(0.44f, 3.44f, 0.21f), 7, stackalloc Spin[] { new Spin(0.022f, 0f, shade), new Spin(0.03f, 0.26f, shade), new Spin(0.075f, 0.32f, shine), new Spin(0.08f, 0.37f, shine), new Spin(0.05f, 0.37f, shade), new Spin(0.07f, 0.44f, Swatch.Gold), new Spin(0.045f, 0.54f, Swatch.Gold), new Spin(0f, 0.66f, Swatch.Flash) });
                    f.Leg(V(-0.23f, 3.08f, 0f), V(-0.33f, 2.84f, 0.02f), 0.12f, 0.1f, bronze);
                    f.Leg(V(-0.33f, 2.84f, 0.02f), V(-0.21f, 2.72f, 0.17f), 0.1f, 0.076f, bronze);
                    f.Ball(V(-0.2f, 2.71f, 0.18f), V(0.05f, 0.05f, 0.05f), 0, shine);
                }
                f.Solid(new Vector3(0f, 1.2f, 0f), new Vector3(2.2f, 2.4f, 2.2f));
            }
            b.Obstacle(f.origin, 1.3f);
        }

        public static void Clothesline(PoiBuild b, Vector3 from, Vector3 to)
        {
            Vector3 a = PoiProps.Settle(b, from);
            Vector3 c = PoiProps.Settle(b, to);
            Vector3 span = c - a;
            span.y = 0f;
            float length = span.magnitude;
            if (length < 1f) return;
            Vector3 direction = span / length;
            Vector3 side = Vector3.Cross(Vector3.up, direction);
            Quaternion facing = Quaternion.LookRotation(direction);
            int seed = PoiGoods.Seed(b, from);
            var f = new ItemFrame(b, Vector3.zero, Quaternion.identity);
            using (b.Group("Varal", PartRole.Prop))
            {
                for (int end = 0; end < 2; end++)
                {
                    var g = new ItemFrame(b, end == 0 ? a : c, facing);
                    using (b.Role(PartRole.Embedded)) g.Stand(V(0f, -0.1f, 0f), V(0.09f, 1.9f, 0.09f), 0.014f, Swatch.WoodDark);
                    g.Block(V(0f, 1.76f, 0f), V(0.76f, 0.07f, 0.07f), 0.014f, Swatch.WoodDark);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        g.Leg(V(s * 0.03f, 1.46f, 0f), V(s * 0.27f, 1.73f, 0f), 0.045f, 0.045f, Swatch.WoodLight);
                        g.Bolt(V(s * 0.3f, 1.8f, 0f), Quaternion.identity, 0.018f, 0.02f, Swatch.MetalDark);
                    }
                    g.Block(V(0f, 1.83f, 0f), V(0.12f, 0.03f, 0.12f), 0.01f, Swatch.WoodLight);
                }
                for (int line = -1; line <= 1; line += 2)
                {
                    Vector3 lift = side * (line * 0.3f);
                    f.Pipe(0.01f, 4, Swatch.Rope, false, stackalloc Vector3[] { a + lift + Vector3.up * 1.79f, Vector3.Lerp(a, c, 0.25f) + lift + Vector3.up * 1.755f, Vector3.Lerp(a, c, 0.5f) + lift + Vector3.up * 1.74f, Vector3.Lerp(a, c, 0.75f) + lift + Vector3.up * 1.755f, c + lift + Vector3.up * 1.79f });
                }
                int clothes = Mathf.Max(2, Mathf.FloorToInt(length / 0.9f));
                for (int i = 1; i < clothes; i++)
                {
                    float t = i / (float)clothes;
                    if (b.Chance(0.3f)) continue;
                    Vector3 hang = Vector3.Lerp(a, c, t) + Vector3.up * 1.745f + side * (i % 2 == 0 ? 0.3f : -0.3f);
                    float wide = b.Range(0.4f, 0.6f);
                    Swatch cloth = b.Pick(Swatch.ClothWhite, Swatch.ClothBlue, Swatch.ClothRed, Swatch.ClothYellow, Swatch.Denim);
                    var g = new ItemFrame(b, hang, facing * Quaternion.Euler(0f, 90f, 0f) * Quaternion.Euler((PoiGoods.Pick(seed, i) - 0.5f) * 12f, 0f, 0f));
                    using (g.Piece(cloth)) Garment(g, cloth, wide, PoiGoods.Pick(seed, i + 20));
                }
            }
        }

        static void Garment(ItemFrame g, Swatch cloth, float wide, float kind)
        {
            Swatch dark = PoiTones.Dark(cloth);
            if (cloth == Swatch.Denim)
            {
                g.Shape(V(0f, 0f, 0f), Quaternion.identity, 0.05f, 0.014f, cloth, stackalloc Vector2[] { new Vector2(-0.18f, -0.03f), new Vector2(0.18f, -0.03f), new Vector2(0.2f, -0.24f), new Vector2(0.215f, -0.72f), new Vector2(0.06f, -0.72f), new Vector2(0.015f, -0.3f), new Vector2(-0.015f, -0.3f), new Vector2(-0.06f, -0.72f), new Vector2(-0.215f, -0.72f), new Vector2(-0.2f, -0.24f) });
                g.Box(V(0f, -0.045f, 0f), V(0.37f, 0.04f, 0.058f), dark);
                for (int side = -1; side <= 1; side += 2)
                {
                    g.Box(V(side * 0.1375f, -0.7f, 0f), V(0.16f, 0.04f, 0.056f), PoiTones.Light(cloth));
                    g.Box(V(side * 0.11f, -0.14f, 0.018f), V(0.09f, 0.1f, 0.022f), dark);
                }
            }
            else if (kind < 0.5f)
            {
                g.Shape(V(0f, 0f, 0f), Quaternion.identity, 0.05f, 0.014f, cloth, stackalloc Vector2[] { new Vector2(-0.09f, 0f), new Vector2(-0.05f, -0.045f), new Vector2(0.05f, -0.045f), new Vector2(0.09f, 0f), new Vector2(0.2f, -0.03f), new Vector2(0.33f, -0.17f), new Vector2(0.25f, -0.25f), new Vector2(0.18f, -0.19f), new Vector2(0.185f, -0.56f), new Vector2(-0.185f, -0.56f), new Vector2(-0.18f, -0.19f), new Vector2(-0.25f, -0.25f), new Vector2(-0.33f, -0.17f), new Vector2(-0.2f, -0.03f) });
                Swatch print = cloth == Swatch.ClothWhite ? Swatch.ClothRed : cloth == Swatch.ClothYellow ? Swatch.ClothBlue : Swatch.White;
                if (kind < 0.25f)
                {
                    for (int k = 0; k < 3; k++) g.Box(V(0f, -0.27f - k * 0.1f, 0f), V(0.366f, 0.036f, 0.056f), print);
                }
                else
                {
                    g.Box(V(0f, -0.28f, 0f), V(0.17f, 0.13f, 0.056f), print);
                    g.Box(V(0f, -0.28f, 0f), PoiShapes.Roll(45f), V(0.07f, 0.07f, 0.06f), cloth);
                }
            }
            else
            {
                g.Drape(V(-wide * 0.5f, -0.005f, 0f), V(wide * 0.5f, -0.005f, 0f), 0.6f, 4, 0.03f, 0f, cloth, dark);
                g.Box(V(0f, -0.52f, 0f), V(wide, 0.035f, 0.045f), cloth == Swatch.ClothWhite ? Swatch.ClothBlue : Swatch.White);
            }
            for (int side = -1; side <= 1; side += 2) g.Box(V(side * (cloth == Swatch.Denim ? 0.14f : kind < 0.5f ? 0.12f : wide * 0.4f), 0f, 0f), V(0.018f, 0.075f, 0.066f), Swatch.WoodLight);
        }

        public static void GardenBed(PoiBuild b, Vector3 position, float yaw, float width, float depth)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, width * 0.5f, depth * 0.5f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            int seed = PoiGoods.Seed(b, position);
            bool tundra = b.biome == Biome.Tundra;
            using (b.Group("Horta", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    using (f.Piece(Swatch.PlankDark))
                    {
                        for (int side = -1; side <= 1; side += 2)
                        {
                            for (int k = 0; k < 2; k++)
                            {
                                f.Block(V(0f, 0.03f + k * 0.18f, side * (depth * 0.5f - 0.045f)), V(width - 0.06f, 0.172f, 0.05f), 0.01f, k == 0 ? Swatch.PlankDark : Swatch.PlankLight);
                                f.Block(V(side * (width * 0.5f - 0.045f), 0.03f + k * 0.18f, 0f), V(0.05f, 0.172f, depth - 0.12f), 0.01f, k == 0 ? Swatch.WoodLight : Swatch.PlankDark);
                            }
                            for (int end = -1; end <= 1; end += 2) f.Stand(V(side * (width * 0.5f - 0.05f), -0.1f, end * (depth * 0.5f - 0.05f)), V(0.1f, 0.48f, 0.1f), 0.014f, Swatch.WoodDark);
                        }
                        f.Faces(V(0f, 0.09f, 0f), V(width - 0.13f, 0.36f, depth - 0.13f), Swatch.Soil, PoiBuild.faceTop);
                    }
                }
                using (b.Role(PartRole.Vegetation))
                {
                    int rows = Mathf.Max(1, Mathf.FloorToInt((depth - 0.2f) / 0.5f));
                    int columns = Mathf.Max(1, Mathf.FloorToInt((width - 0.2f) / 0.45f));
                    Swatch crop = tundra ? Swatch.FrozenGrass : b.Pick(Swatch.CropGreen, Swatch.LeafLight);
                    for (int r = 0; r < rows; r++)
                    {
                        float z = -depth * 0.5f + 0.1f + (r + 0.5f) * (depth - 0.2f) / rows;
                        using (f.Piece(Swatch.Mud)) f.Loft(V(0f, 0.25f, z), Quaternion.identity, Swatch.Mud, Swatch.Soil, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, width * 0.5f - 0.1f, 0.17f, 0.03f, Swatch.Mud), new Hoop(0.075f, width * 0.5f - 0.15f, 0.09f, 0.03f, Swatch.Mud) });
                        int species = Mathf.FloorToInt(PoiGoods.Pick(seed, r) * 3f);
                        for (int c = 0; c < columns; c++)
                        {
                            Vector3 p = V(-width * 0.5f + 0.1f + (c + 0.5f) * (width - 0.2f) / columns, 0.315f, z);
                            using (f.Sub(p).Piece(crop)) Vegetable(f.Sub(p), species, crop, seed + r * 17 + c, tundra);
                        }
                    }
                    using (f.Piece(Swatch.WoodLight))
                    {
                        f.Box(V(width * 0.5f - 0.2f, 0.42f, depth * 0.5f - 0.14f), PoiShapes.Yaw(12f), V(0.022f, 0.3f, 0.016f), Swatch.WoodLight);
                        f.Box(V(width * 0.5f - 0.2f, 0.56f, depth * 0.5f - 0.13f), PoiShapes.Yaw(12f), V(0.16f, 0.1f, 0.016f), Swatch.Paper);
                        f.Card(V(width * 0.5f - 0.198f, 0.56f, depth * 0.5f - 0.117f), PoiShapes.Yaw(12f), 0.06f, 0.05f, Swatch.ClothOrange);
                    }
                }
                f.Solid(new Vector3(0f, 0.15f, 0f), new Vector3(width, 0.3f, depth));
            }
        }

        static void Vegetable(ItemFrame g, int species, Swatch crop, int seed, bool tundra)
        {
            if (species == 0 || tundra)
            {
                PoiCrops.Cabbage(g, 0.72f + PoiGoods.Pick(seed, 1) * 0.12f, seed, tundra);
                return;
            }
            if (species == 1)
            {
                g.Lathe(V(0f, -0.03f, 0f), 6, stackalloc Spin[] { new Spin(0.05f, 0f, Swatch.ClothOrange), new Spin(0.055f, 0.04f, Swatch.ClothOrange), new Spin(0.03f, 0.07f, Swatch.BruteDark), new Spin(0f, 0.075f, Swatch.LeafDark) });
                PoiFlora.Tuft(g, V(0f, 0.03f, 0f), 0.3f, 0.14f, Swatch.LeafLight, crop, seed);
                PoiFlora.Tuft(g, V(0f, 0.03f, 0f), 0.24f, 0.18f, crop, Swatch.LeafMid, seed + 5);
                return;
            }
            g.Box(V(0f, 0.27f, 0f), V(0.018f, 0.6f, 0.018f), Swatch.WoodLight);
            for (int i = 0; i < 6; i++)
            {
                float angle = i * 2.2f + PoiGoods.Pick(seed, i);
                Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                float y = 0.06f + i * 0.075f;
                g.Leaf(V(0f, y, 0f), outward * 0.08f + V(0f, y + 0.05f, 0f), outward * 0.17f + V(0f, y + 0.01f, 0f), 0.1f, i % 2 == 0 ? crop : Swatch.LeafMid, Swatch.LeafDark);
                if (i % 2 == 1) g.Ball(outward * -0.07f + V(0f, y + 0.02f, 0f), Vector3.one * 0.04f, 1, i == 3 ? Swatch.ClothOrange : Swatch.ClothRed);
            }
        }

        public static void Dumpster(PoiBuild b, Vector3 position, float yaw, Swatch paint)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 0.95f, 0.6f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch dark = PoiTones.Dark(paint);
            Swatch light = PoiTones.Light(paint);
            using (b.Group("Cacamba", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2)
                        {
                            f.Lathe(V(sx * 0.72f - 0.03f, 0.06f, sz * 0.36f), PoiShapes.toRight, 9, stackalloc Spin[] { new Spin(0f, 0f, Swatch.MetalLight), new Spin(0.09f, 0f, Swatch.ClothBlack), new Spin(0.09f, 0.06f, Swatch.Rubber), new Spin(0f, 0.06f, Swatch.MetalLight) });
                            f.Block(V(sx * 0.72f, 0.14f, sz * 0.36f), V(0.12f, 0.08f, 0.14f), 0.012f, Swatch.MetalDark);
                        }
                    }
                }
                using (f.Piece(paint))
                {
                    f.Loft(V(0f, 0.17f, 0f), Quaternion.identity, dark, Swatch.ClothBlack, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.8f, 0.42f, 0.02f, dark), new Hoop(0.06f, 0.82f, 0.44f, 0.02f, dark), new Hoop(0.94f, 0.9f, 0.5f, 0.02f, paint, light), new Hoop(0.95f, 0.95f, 0.55f, 0.02f, dark), new Hoop(1.03f, 0.95f, 0.55f, 0.02f, light), new Hoop(1.035f, 0.88f, 0.48f, 0.02f, dark), new Hoop(0.95f, 0.86f, 0.46f, 0.02f, Swatch.ClothBlack) });
                    for (int i = 0; i < 5; i++)
                    {
                        float x = -0.7f + i * 0.35f;
                        for (int side = -1; side <= 1; side += 2) f.Leg(V(x * 0.95f, 0.24f, side * 0.45f), V(x * 1.04f, 1.1f, side * 0.51f), new Vector2(0.05f, 0.04f), new Vector2(0.05f, 0.04f), dark, PoiShapes.capNone);
                    }
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Block(V(side * 0.93f, 0.84f, 0f), V(0.13f, 0.17f, 0.72f), 0.014f, Swatch.MetalDark);
                        f.Card(V(side * 0.9985f, 0.84f, 0f), PoiShapes.Yaw(side * 90f), 0.5f, 0.1f, Swatch.Black);
                    }
                    f.Block(V(0f, 0.62f, 0.497f), PoiShapes.Pitch(4f), V(0.62f, 0.34f, 0.018f), 0.005f, Swatch.White);
                    f.Card(V(0f, 0.62f, 0.5105f), PoiShapes.Pitch(4f), 0.55f, 0.27f, light);
                    for (int i = 0; i < 3; i++)
                    {
                        Quaternion spin = PoiShapes.Pitch(4f) * PoiShapes.Roll(i * 120f);
                        f.Card(V(0f, 0.62f, 0.5145f) + spin * V(0f, 0.075f, 0f), spin * PoiShapes.Roll(18f), 0.12f, 0.034f, Swatch.White);
                        f.Card(V(0f, 0.62f, 0.5145f) + spin * V(0.064f, 0.062f, 0f), spin * PoiShapes.Roll(45f), 0.045f, 0.045f, Swatch.White);
                    }
                }
                using (f.Piece(Swatch.ClothBlack))
                {
                    bool ajar = PoiGoods.Pick(seed, 1) < 0.55f;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Quaternion tilt = PoiShapes.Pitch(side > 0 && ajar ? -24f : -4f);
                        Vector3 hinge = V(side * 0.475f, 1.22f, -0.54f);
                        f.Block(hinge + tilt * V(0f, 0.035f, 0.55f), tilt, V(0.93f, 0.05f, 1.12f), 0.02f, Swatch.ClothBlack);
                        for (int k = -1; k <= 1; k++) f.Block(hinge + tilt * V(k * 0.28f, 0.066f, 0.55f), tilt, V(0.05f, 0.03f, 1.0f), 0.01f, Swatch.MetalDark);
                        f.Pipe(0.014f, 5, Swatch.MetalPlateDark, false, stackalloc Vector3[] { hinge + tilt * V(-0.1f, 0.05f, 1.1f), hinge + tilt * V(-0.1f, 0.06f, 1.15f), hinge + tilt * V(0.1f, 0.06f, 1.15f), hinge + tilt * V(0.1f, 0.05f, 1.1f) });
                    }
                    if (ajar)
                    {
                        f.Lump(V(0.5f, 1.2f, 0.16f), Quaternion.identity, V(0.3f, 0.2f, 0.26f), 1, 0.1f, seed, Swatch.MetalPlateDark);
                        f.Lump(V(0.72f, 1.18f, 0.34f), Quaternion.identity, V(0.16f, 0.13f, 0.15f), 1, 0.14f, seed + 1, Swatch.ClothBlue);
                        f.Block(V(0.24f, 1.2f, 0.28f), Quaternion.Euler(20f, 30f, 14f), V(0.24f, 0.18f, 0.2f), 0.004f, Swatch.LogEnd);
                    }
                }
                f.Solid(new Vector3(0f, 0.65f, 0f), new Vector3(1.9f, 1.3f, 1.1f));
            }
            b.Obstacle(f.origin, 1.0f);
        }

        public static void Bollard(PoiBuild b, Vector3 position)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            var f = new ItemFrame(b, foot, 0f);
            using (b.Group("Balizador", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    f.Lathe(V(0f, -0.1f, 0f), 8, stackalloc Spin[] { new Spin(0.14f, 0f, Swatch.ConcreteDark), new Spin(0.14f, 0.13f, Swatch.ConcreteDark), new Spin(0.1f, 0.17f, Swatch.StoneDust), new Spin(0.095f, 0.52f, Swatch.ConcreteDark), new Spin(0.099f, 0.52f, Swatch.ClothYellow), new Spin(0.098f, 0.66f, Swatch.ClothYellow), new Spin(0.094f, 0.66f, Swatch.Gold), new Spin(0.093f, 0.76f, Swatch.ConcreteDark), new Spin(0.11f, 0.78f, Swatch.StoneDust), new Spin(0.11f, 0.84f, Swatch.ConcreteDark), new Spin(0.07f, 0.92f, Swatch.StoneDust), new Spin(0f, 0.94f, Swatch.StoneDust) });
                }
                b.Collide(foot + Vector3.up * 0.4f, new Vector3(0.22f, 0.8f, 0.22f));
            }
        }

        public static void HitchingRail(PoiBuild b, Vector3 position, float yaw)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Amarrador", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    using (b.Role(PartRole.Embedded)) f.Timber(V(side * 1.0f, -0.1f, 0f), V(side * 1.0f, 1.1f, 0f), 0.075f, 0.065f, 7, Swatch.WoodDark, seed + side);
                    f.Block(V(side * 1.0f, 0.97f, 0.035f), V(0.17f, 0.14f, 0.16f), 0.045f, Swatch.Rope);
                }
                f.Timber(V(-1.2f, 0.96f, 0.05f), V(1.2f, 0.98f, 0.05f), 0.05f, 0.045f, 7, Swatch.BarkLight, seed + 4);
                f.Pipe(0.014f, 5, Swatch.Rope, true, stackalloc Vector3[] { V(0.34f, 1.03f, 0.05f), V(0.36f, 0.97f, 0.115f), V(0.35f, 0.7f, 0.12f), V(0.42f, 0.55f, 0.13f), V(0.52f, 0.68f, 0.12f), V(0.5f, 0.97f, 0.112f), V(0.49f, 1.03f, 0.05f) });
                f.Lathe(V(-0.4f, 0.9f, 0.108f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.055f, 0f, Swatch.MetalDark), new Spin(0.06f, 0.008f, Swatch.MetalPlate), new Spin(0.055f, 0.016f, Swatch.MetalPlate), new Spin(0.042f, 0.016f, Swatch.MetalDark), new Spin(0.04f, 0f, Swatch.MetalDark) });
                f.Solid(new Vector3(0f, 0.5f, 0f), new Vector3(2.3f, 1.0f, 0.14f));
            }
        }

        public static void Shrub(PoiBuild b, Vector3 position, float scale)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            int seed = PoiGoods.Seed(b, position);
            var f = new ItemFrame(b, foot, PoiGoods.Pick(seed, 1) * 360f);
            string kind = b.biome == Biome.Desert ? "Arbusto Seco" : b.biome == Biome.Tundra ? "Arbusto Nevado" : "Arbusto";
            float size = (b.biome == Biome.Tundra ? 0.68f : 0.95f) * scale;
            Swatch leaf = b.biome == Biome.Desert ? Swatch.DryBush : b.biome == Biome.Tundra ? Swatch.FrozenGrass : Swatch.BushGreen;
            b.Skip(b.biome == Biome.Tundra ? 2 : 1);
            using (b.Group("Arbusto", PartRole.Vegetation))
            {
                if (PoiFlora.Plant(f, kind, V(0f, -0.03f, 0f), 0f, size, 1.05f, false))
                {
                    PoiFlora.Plant(f, kind, V(0.34f * scale, -0.06f, 0.2f * scale), 130f, size * 0.62f, 1f, false);
                    return;
                }
                f.Lump(V(0f, 0.3f * scale, 0f), Quaternion.identity, V(0.6f, 0.45f, 0.55f) * scale, 1, 0.15f, seed, leaf);
                if (b.biome == Biome.Tundra) f.Lump(V(0f, 0.62f * scale, 0f), Quaternion.identity, V(0.42f, 0.16f, 0.4f) * scale, 1, 0.1f, seed + 1, Swatch.Snow);
            }
        }
    }
}
