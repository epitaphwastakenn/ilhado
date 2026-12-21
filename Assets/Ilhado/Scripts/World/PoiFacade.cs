using UnityEngine;

namespace Ilhado
{
    public static class PoiFacade
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static void FlowerBox(ItemFrame f, float width, int seed)
        {
            using (f.Piece(Swatch.WoodDark))
            {
                f.Loft(V(0f, -0.12f, 0f), Quaternion.identity, Swatch.RootDark, Swatch.Soil, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, width * 0.5f - 0.05f, 0.075f, 0f, Swatch.WoodDark), new Hoop(0.16f, width * 0.5f - 0.015f, 0.1f, 0f, Swatch.WoodDark), new Hoop(0.16f, width * 0.5f, 0.115f, 0f, Swatch.WoodLight), new Hoop(0.23f, width * 0.5f, 0.115f, 0f, Swatch.WoodLight), new Hoop(0.235f, width * 0.5f - 0.03f, 0.085f, 0f, Swatch.BarkLight), new Hoop(0.2f, width * 0.5f - 0.035f, 0.08f, 0f, Swatch.RootDark) });
                for (int side = -1; side <= 1; side += 2) f.Shape(V(side * width * 0.32f, -0.12f, -0.11f), PoiShapes.Yaw(-90f), 0.045f, 0.006f, Swatch.WoodDark, stackalloc Vector2[] { new Vector2(0f, 0f), new Vector2(0f, -0.15f), new Vector2(0.04f, -0.12f), new Vector2(0.17f, 0f) });
            }
        }

        public static void Blooms(ItemFrame f, Vector3 foot, Swatch bloom, bool leafy, int seed)
        {
            using (f.Sub(foot).Piece(Swatch.LeafMid))
            {
                bool frost = f.b.biome == Biome.Tundra;
                PoiFlora.Tuft(f, foot, 0.13f, 0.1f, frost ? Swatch.PineLight : Swatch.LeafLight, frost ? Swatch.PineMid : Swatch.LeafMid, seed);
                if (leafy)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float angle = i * 1.57f + 0.4f;
                        f.Leaf(foot, foot + V(Mathf.Cos(angle) * 0.05f, 0.09f, Mathf.Sin(angle) * 0.05f), foot + V(Mathf.Cos(angle) * 0.11f, 0.04f, Mathf.Sin(angle) * 0.1f), 0.075f, i % 2 == 0 ? Swatch.LeafLight : Swatch.LeafMid, Swatch.LeafDark);
                    }
                    return;
                }
                for (int i = 0; i < 2; i++) PoiFlora.Flower(f, foot + V(i * 0.07f - 0.035f, 0f, (i & 1) * 0.05f - 0.025f), 0.12f + PoiGoods.Pick(seed, i) * 0.045f, 0.062f, bloom, seed + i);
            }
        }

        public static void Awning(ItemFrame f, float width, float depth, float pitch, int stripes, Swatch first)
        {
            float stripe = width / stripes;
            float drop = Mathf.Sin(pitch * Mathf.Deg2Rad) * depth;
            float reach = Mathf.Cos(pitch * Mathf.Deg2Rad) * depth;
            using (f.Piece(first))
            {
                f.Block(V(0f, 0.03f, 0.065f), V(width + 0.06f, 0.1f, 0.13f), 0.02f, Swatch.White);
                for (int i = 0; i < stripes; i++)
                {
                    float left = -width * 0.5f + i * stripe;
                    Swatch cloth = i % 2 == 0 ? first : Swatch.White;
                    f.Sheet(1, 4, V(0f, -2f, 0f), cloth, PoiTones.Dark(cloth), cloth, (u, v) => V(left + u * stripe, -drop * v - Mathf.Sin(Mathf.PI * v) * 0.045f, 0.04f + (reach - 0.04f) * v));
                    f.Shape(V(left + stripe * 0.5f, -drop, reach + 0.012f), Quaternion.identity, 0.022f, 0f, cloth, stackalloc Vector2[] { new Vector2(-stripe * 0.5f, 0.012f), new Vector2(-stripe * 0.5f, -0.17f), new Vector2(-stripe * 0.27f, -0.255f), new Vector2(stripe * 0.27f, -0.255f), new Vector2(stripe * 0.5f, -0.17f), new Vector2(stripe * 0.5f, 0.012f) });
                }
                f.Pipe(0.02f, 6, Swatch.MetalPlate, true, stackalloc Vector3[] { V(-width * 0.5f, -drop - 0.015f, reach - 0.02f), V(width * 0.5f, -drop - 0.015f, reach - 0.02f) });
            }
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * width * 0.46f;
                using (f.Sub(V(x, -0.4f, 0f)).Piece(Swatch.MetalDark))
                {
                    f.Block(V(x, -0.75f, 0.02f), V(0.07f, 0.16f, 0.04f), 0.01f, Swatch.MetalDark);
                    f.Pipe(0.018f, 5, Swatch.MetalDark, false, stackalloc Vector3[] { V(x, -0.75f, 0.03f), V(x, -0.62f, reach * 0.35f), V(x, -drop - 0.03f, reach * 0.94f) });
                }
            }
        }

        public static void BarnLeaf(ItemFrame f, float leaf, float height, Swatch wall)
        {
            Swatch dark = PoiTones.Dark(wall);
            Swatch trim = wall == Swatch.PlasterWhite || wall == Swatch.White ? Swatch.TimberRed : Swatch.White;
            using (f.Piece(wall))
            {
                int boards = Mathf.Max(5, Mathf.RoundToInt(leaf / 0.24f));
                float board = leaf / boards;
                for (int i = 0; i < boards; i++) f.Box(V((i - (boards - 1) * 0.5f) * board, 0f, 0f), V(board - 0.008f, height, 0.05f + (i & 1) * 0.008f), i % 3 == 1 ? dark : wall);
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Block(V(side * (leaf * 0.5f - 0.075f), 0f, 0.045f), V(0.15f, height, 0.04f), 0.01f, trim);
                    f.Block(V(0f, side * (height * 0.5f - 0.075f), 0.045f), V(leaf - 0.3f, 0.15f, 0.04f), 0.01f, trim);
                    float low = side < 0 ? -height * 0.5f + 0.15f : 0.06f;
                    float high = side < 0 ? -0.06f : height * 0.5f - 0.15f;
                    f.Leg(V(-leaf * 0.5f + 0.15f, low + 0.05f, 0.045f), V(leaf * 0.5f - 0.15f, high - 0.05f, 0.045f), new Vector2(0.12f, 0.034f), new Vector2(0.12f, 0.034f), trim, PoiShapes.capBoth);
                    f.Leg(V(leaf * 0.5f - 0.15f, low + 0.05f, 0.043f), V(-leaf * 0.5f + 0.15f, high - 0.05f, 0.043f), new Vector2(0.12f, 0.03f), new Vector2(0.12f, 0.03f), trim, PoiShapes.capBoth);
                    f.Block(V(side * leaf * 0.3f, height * 0.5f + 0.06f, 0.03f), V(0.07f, 0.24f, 0.03f), 0.008f, Swatch.MetalDark);
                    f.Lathe(V(side * leaf * 0.3f, height * 0.5f + 0.16f, 0.02f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.065f, 0f, Swatch.MetalPlateDark), new Spin(0.065f, 0.045f, Swatch.MetalPlateDark), new Spin(0.02f, 0.055f, Swatch.MetalLight), new Spin(0f, 0.06f, Swatch.MetalLight) });
                }
                f.Block(V(0f, 0f, 0.046f), V(leaf - 0.3f, 0.13f, 0.042f), 0.01f, trim);
                f.Handle(V(-leaf * 0.5f + 0.075f, -0.12f, 0.062f), 0.26f, true, 0.055f, 0.016f, Swatch.MetalDark);
            }
        }

        public static void HayDoor(ItemFrame f, Swatch wall)
        {
            Swatch trim = wall == Swatch.PlasterWhite || wall == Swatch.White ? Swatch.TimberRed : Swatch.White;
            using (f.Piece(wall))
            {
                for (int i = 0; i < 6; i++) f.Box(V((i - 2.5f) * 0.245f, 0f, 0.03f), V(0.238f, 1.26f, 0.05f + (i & 1) * 0.008f), i % 2 == 0 ? wall : PoiTones.Dark(wall));
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Block(V(side * 0.76f, 0f, 0.055f), V(0.12f, 1.42f, 0.07f), 0.012f, trim);
                    f.Block(V(0f, side * 0.65f, 0.055f), V(1.64f, 0.12f, 0.08f), 0.012f, trim);
                    f.Leg(V(side * 0.71f, -0.59f, 0.066f + side * 0.002f), V(side * -0.71f, 0.59f, 0.066f + side * 0.002f), new Vector2(0.1f, 0.03f), new Vector2(0.1f, 0.03f), trim, PoiShapes.capBoth);
                }
                f.Block(V(0f, 0.73f, 0.28f), V(0.15f, 0.15f, 0.72f), 0.02f, Swatch.WoodDark);
                f.Lathe(V(-0.03f, 0.55f, 0.52f), PoiShapes.toRight, 9, stackalloc Spin[] { new Spin(0.05f, 0f, Swatch.MetalDark), new Spin(0.085f, 0f, Swatch.MetalPlateDark), new Spin(0.06f, 0.03f, Swatch.MetalDark), new Spin(0.085f, 0.06f, Swatch.MetalPlateDark), new Spin(0f, 0.06f, Swatch.MetalDark) });
                f.Pipe(0.012f, 4, Swatch.MetalDark, false, stackalloc Vector3[] { V(0f, 0.66f, 0.52f), V(0f, 0.55f, 0.52f) });
                f.Pipe(0.014f, 4, Swatch.Rope, false, stackalloc Vector3[] { V(0f, 0.55f, 0.6f), V(0f, -0.35f, 0.61f) });
                f.Pipe(0.016f, 5, Swatch.MetalPlateDark, true, stackalloc Vector3[] { V(0f, -0.34f, 0.61f), V(0f, -0.43f, 0.61f), V(0f, -0.49f, 0.65f), V(0f, -0.45f, 0.7f), V(0f, -0.39f, 0.69f) });
            }
        }

        public static void Chimney(
            ItemFrame f,
            float baseHeight,
            float topHeight,
            float plinth,
            Swatch stone,
            Swatch cap,
            int seed)
        {
            Swatch dark = PoiTones.Dark(stone);
            Swatch light = PoiTones.Light(stone);
            float row = stone == Swatch.Brick ? 0.24f : 0.34f;
            using (f.Piece(stone))
            {
                f.Stand(V(0f, 0f, 0.42f), Quaternion.identity, V(0.95f, baseHeight, 0.79f), 0f, PoiTones.Dark(dark), dark);
                f.Stand(V(0f, baseHeight, 0.4f), Quaternion.identity, V(0.6f, topHeight - baseHeight, 0.5f), 0f, PoiTones.Dark(dark), dark);
                f.Block(V(0f, plinth * 0.5f, 0.42f), V(1.08f, plinth, 0.9f), 0.03f, Swatch.StoneBlock);
                int low = Mathf.Max(2, Mathf.RoundToInt((baseHeight - plinth) / row));
                float size = (baseHeight - plinth) / low;
                for (int i = 0; i < low; i++) Course(f, V(0f, plinth + (i + 0.5f) * size, 0.42f), V(1.0f, size - 0.02f, 0.84f), stone, dark, light, seed + i * 5, i);
                float shoulder = baseHeight + 0.3f;
                f.Loft(V(0f, baseHeight, 0.42f), Quaternion.identity, dark, light, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.53f, 0.44f, 0f, light), new Hoop(0.06f, 0.53f, 0.44f, 0f, light), new Hoop(0.3f, 0.35f, 0.3f, 0f, dark, dark, 0f, -0.02f) });
                int high = Mathf.Max(2, Mathf.RoundToInt((topHeight - shoulder) / row));
                size = (topHeight - shoulder) / high;
                for (int i = 0; i < high; i++) Course(f, V(0f, shoulder + (i + 0.5f) * size, 0.4f), V(0.66f, size - 0.02f, 0.56f), stone, dark, light, seed + i * 7 + 90, i);
                f.Loft(V(0f, topHeight, 0.4f), Quaternion.identity, dark, cap, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(-0.08f, 0.35f, 0.3f, 0f, dark), new Hoop(-0.02f, 0.4f, 0.35f, 0f, light), new Hoop(0.1f, 0.4f, 0.35f, 0f, cap), new Hoop(0.14f, 0.34f, 0.29f, 0f, PoiTones.Light(cap)) });
                for (int side = -1; side <= 1; side += 2) f.Lathe(V(side * 0.15f, topHeight + 0.1f, 0.4f), 8, stackalloc Spin[] { new Spin(0.1f, 0f, Swatch.RoofTileDark), new Spin(0.085f, 0.2f, Swatch.Clay), new Spin(0.1f, 0.22f, Swatch.RoofTile), new Spin(0.1f, 0.27f, Swatch.RoofTile), new Spin(0.075f, 0.27f, Swatch.Soot), new Spin(0f, 0.18f, Swatch.Black) });
            }
        }

        static void Course(
            ItemFrame f,
            Vector3 center,
            Vector3 size,
            Swatch stone,
            Swatch dark,
            Swatch light,
            int seed,
            int index)
        {
            float split = index % 2 == 0 ? 0.34f : 0.62f;
            float left = size.x * split;
            for (int half = 0; half < 2; half++)
            {
                float wide = half == 0 ? left : size.x - left;
                float x = half == 0 ? -size.x * 0.5f + left * 0.5f : size.x * 0.5f - (size.x - left) * 0.5f;
                float tone = PoiGoods.Pick(seed, half);
                f.Block(center + V(x, 0f, 0f), V(wide - 0.014f, size.y, size.z + (PoiGoods.Pick(seed, half + 4) - 0.5f) * 0.02f), 0.014f, tone < 0.26f ? dark : tone > 0.82f ? light : stone);
            }
        }

        public static void PathStone(ItemFrame f, Vector3 size, Swatch stone, int seed)
        {
            Swatch tone = PoiGoods.Pick(seed, 1) < 0.35f ? PoiTones.Dark(stone) : stone;
            float x = size.x * 0.5f;
            float z = size.z * 0.5f;
            using (f.Piece(tone))
            {
                f.Loft(V(0f, -size.y * 0.5f, 0f), Quaternion.Euler(0f, (PoiGoods.Pick(seed, 2) - 0.5f) * 7f, 0f), PoiTones.Dark(tone), tone, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(-0.08f, x, z, 0.09f, PoiTones.Dark(tone)), new Hoop(size.y - 0.025f, x, z, 0.09f, PoiTones.Dark(tone)), new Hoop(size.y, x - 0.03f, z - 0.03f, 0.08f, PoiTones.Light(tone)) });
            }
            if (f.b.biome == Biome.Desert) return;
            using (f.b.Role(PartRole.Vegetation))
            {
                for (int i = 0; i < 2; i++)
                {
                    float side = i == 0 ? -1f : 1f;
                    PoiFlora.Tuft(f, V(side * (x + 0.05f), -0.04f, (PoiGoods.Pick(seed, i + 5) - 0.5f) * size.z), 0.17f, 0.12f, f.b.biome == Biome.Tundra ? Swatch.FrozenGrass : Swatch.GrassLight, f.b.biome == Biome.Tundra ? Swatch.SnowMid : Swatch.GrassDark, seed + i);
                }
            }
        }

        public static void PorchPost(ItemFrame f, float height, Swatch post)
        {
            Swatch dark = PoiTones.Dark(post);
            using (f.Piece(post))
            {
                f.Block(V(0f, 0.12f, 0f), V(0.2f, 0.24f, 0.2f), 0.02f, post);
                f.Lathe(V(0f, 0.24f, 0f), 8, stackalloc Spin[] { new Spin(0.095f, 0f, post), new Spin(0.07f, 0.05f, dark), new Spin(0.08f, 0.1f, post), new Spin(0.062f, 0.14f, dark), new Spin(0.068f, (height - 0.4f) * 0.5f, post), new Spin(0.055f, height - 0.62f, post), new Spin(0.085f, height - 0.56f, dark), new Spin(0.06f, height - 0.5f, post), new Spin(0.095f, height - 0.42f, post) });
                f.Block(V(0f, height - 0.09f, 0f), V(0.2f, 0.18f, 0.2f), 0.02f, post);
            }
        }

        public static void Bracket(ItemFrame f, float side, Swatch post)
        {
            f.Pipe(0.03f, 5, post, true, stackalloc Vector3[] { V(side * 0.03f, -0.58f, 0f), V(side * 0.16f, -0.34f, 0f), V(side * 0.32f, -0.19f, 0f), V(side * 0.56f, -0.1f, 0f) });
        }

        public static void ShingleSlab(ItemFrame f, float width, float length, float thick, Swatch roof)
        {
            Swatch dark = PoiTones.Dark(roof);
            int rows = Mathf.Max(3, Mathf.RoundToInt(length / 0.42f));
            float row = length / rows;
            using (f.Piece(roof))
            {
                f.Box(V(0f, -0.02f, 0f), V(width - 0.02f, thick - 0.04f, length - 0.02f), Swatch.WoodLight);
                for (int i = 0; i < rows; i++) f.Block(V(0f, thick * 0.5f - 0.012f, (i + 0.5f - rows * 0.5f) * row), PoiShapes.Pitch(5f), V(width, 0.05f, row + 0.05f), 0.012f, i % 2 == 0 ? roof : dark);
                for (int side = -1; side <= 1; side += 2) f.Block(V(side * (width * 0.5f + 0.01f), 0f, 0f), V(0.05f, thick + 0.07f, length + 0.02f), 0.012f, Swatch.White);
            }
        }

        public static void Railing(ItemFrame f, float length, Swatch swatch)
        {
            Swatch dark = PoiTones.Dark(swatch);
            using (f.Piece(swatch))
            {
                f.Block(V(0f, 0.9f, 0f), V(0.11f, 0.07f, length), 0.02f, swatch);
                f.Block(V(0f, 0.14f, 0f), V(0.07f, 0.06f, length), 0.014f, swatch);
                int balusters = Mathf.Max(2, Mathf.RoundToInt(length / 0.24f));
                for (int i = 1; i < balusters; i++) f.Lathe(V(0f, 0.16f, (i / (float)balusters - 0.5f) * length), 6, stackalloc Spin[] { new Spin(0.022f, 0f, dark), new Spin(0.036f, 0.2f, swatch), new Spin(0.018f, 0.36f, dark), new Spin(0.032f, 0.52f, swatch), new Spin(0.02f, 0.71f, dark) });
            }
        }

        public static void BalconyPanel(ItemFrame f, float width, float height, Swatch panel, Swatch belt)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(width / 0.7f));
            float piece = width / count;
            using (f.Piece(panel))
            {
                f.Box(Vector3.zero, V(width, height, 0.04f), panel);
                for (int face = -1; face <= 1; face += 2)
                {
                    Quaternion turn = PoiShapes.Yaw(face > 0 ? 0f : 180f);
                    for (int i = 0; i < count; i++) f.Panel(V((i - (count - 1) * 0.5f) * piece, 0f, face * 0.028f), turn, V(piece, height, 0.024f), 0.075f, 0.014f, belt, panel);
                }
            }
        }
    }
}
