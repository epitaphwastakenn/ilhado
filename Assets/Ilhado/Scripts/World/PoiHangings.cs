using UnityEngine;

namespace Ilhado
{
    public static class PoiHangings
    {
        static readonly string[] island = { "ssssssssssssssss", "ssssssssgggsssss", "ssssgggggggggsss", "sssgggkkgggggsss", "ssggggkkkggggyss", "ssyggggkggggggss", "ssyyggggggrgggss", "sssyggggggggysss", "ssssyygggggyssss", "sssssssyyyssssss" };
        static readonly string[][] posters =
        {
            new[] { "yyyyyyyy", "yrryyyry", "yrryyryy", "yyyyryyy", "yyyryyyy", "yyryyrry", "yryyyrry", "yyyyyyyy", "bbbbbbbb", "bwwwwwwb", "bbbbbbbb" },
            new[] { "wwwwwwww", "wwwrrwww", "wwwrrwww", "wrrrrrrw", "wrrrrrrw", "wwwrrwww", "wwwrrwww", "wwwwwwww", "gggggggg", "gwwwwwwg", "gggggggg" },
            new[] { "bbbbbbbb", "bwbbbbwb", "bwwwwwwb", "bbwwwwbb", "bbwrrwbb", "bbwwwwbb", "bbwwwwbb", "bbwwwwbb", "bbbbbbbb", "byyyyyyb", "bbbbbbbb" },
            new[] { "oooooooo", "okkkkkoo", "okkkkkoo", "ookkoooo", "ooodoooo", "ooodoooo", "ooodoooo", "ooodoooo", "oooooooo", "owwwwwwo", "oooooooo" },
            new[] { "wwwwwwww", "wwwkkwww", "wwwkwwww", "wwkkkkww", "wwwwwwww", "wkkwkkww", "wwwwwwww", "wkwkwkkw", "wwwwwwww", "kwkwkwkw", "wwwwwwww" },
            new[] { "wwwwwwww", "wbwwwwww", "wbwwwwrw", "wbwwwrww", "wbwrrwww", "wbrwwwww", "wbwwwwww", "wbbbbbbw", "wwwwwwww", "wkkkkwww", "wwwwwwww" }
        };

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static Swatch Tone(char tone)
        {
            switch (tone)
            {
                case 's': return Swatch.PlasterSky;
                case 'g': return Swatch.LeafLight;
                case 'k': return Swatch.ClothBlack;
                case 'y': return Swatch.ClothYellow;
                case 'r': return Swatch.ClothRed;
                case 'b': return Swatch.ClothBlue;
                case 'o': return Swatch.ClothOrange;
                case 'd': return Swatch.WoodDark;
                default: return Swatch.White;
            }
        }

        public static void Build(ItemFrame f, int kind, RoomKind room, ShelfTheme theme, int seed)
        {
            switch (kind)
            {
                case 0: Clock(f, seed); break;
                case 1: Notice(f, seed); break;
                case 2: Map(f, seed); break;
                case 3: Hooks(f, room, seed); break;
                case 4: Poster(f, room, theme, seed); break;
                case 5: Utensils(f, seed); break;
                case 6: Shelf(f, room, seed); break;
                case 7: Extinguisher(f); break;
                case 8: Darts(f, seed); break;
                case 9: Tack(f, seed); break;
                case 10: Kitbags(f, seed); break;
                case 11: Mirror(f, seed); break;
                case 12: FirstAid(f); break;
                case 13: Banner(f); break;
                case 14: Menu(f, seed); break;
                case 15: Trophy(f, seed); break;
                case 16: Coils(f, seed); break;
                default: Sconce(f); break;
            }
        }

        static void Clock(ItemFrame f, int seed)
        {
            Swatch rim = PoiGoods.Choose(seed, 4, Swatch.WoodDark, Swatch.ClothRed, Swatch.MetalDark, Swatch.Brass);
            Vector3 center = V(0f, 1.98f, 0f);
            using (f.Sub(center).Piece(rim))
            {
                f.Lathe(center, PoiShapes.toFront, 14, stackalloc Spin[] { new Spin(0.17f, 0f, PoiTones.Dark(rim)), new Spin(0.18f, 0.02f, rim), new Spin(0.176f, 0.05f, PoiTones.Light(rim)), new Spin(0.15f, 0.055f, rim), new Spin(0.145f, 0.036f, Swatch.White), new Spin(0f, 0.036f, Swatch.White) });
                for (int i = 0; i < 12; i++) f.Card(center + PoiShapes.Roll(i * 30f) * V(0f, 0.122f, 0f) + V(0f, 0f, 0.0405f), PoiShapes.Roll(i * 30f), i % 3 == 0 ? 0.018f : 0.01f, i % 3 == 0 ? 0.03f : 0.018f, Swatch.ClothBlack);
                float hour = PoiGoods.Pick(seed, 5) * 360f;
                f.Box(center + PoiShapes.Roll(hour) * V(0f, 0.032f, 0f) + V(0f, 0f, 0.045f), PoiShapes.Roll(hour), V(0.016f, 0.08f, 0.008f), Swatch.Black);
                f.Box(center + PoiShapes.Roll(hour * 12f) * V(0f, 0.05f, 0f) + V(0f, 0f, 0.05f), PoiShapes.Roll(hour * 12f), V(0.011f, 0.12f, 0.008f), Swatch.Red);
            }
        }

        static void Notice(ItemFrame f, int seed)
        {
            ItemFrame g = f.Sub(V(0f, 1.62f, 0.022f));
            using (g.Piece(Swatch.WoodLight))
            {
                g.Panel(Vector3.zero, V(0.96f, 0.66f, 0.044f), 0.035f, 0.012f, Swatch.WoodDark, Swatch.LogEnd);
                for (int i = 0; i < 7; i++)
                {
                    float x = -0.33f + (i % 4) * 0.22f + (PoiGoods.Pick(seed, i) - 0.5f) * 0.05f;
                    float y = i < 4 ? 0.13f : -0.13f;
                    if (i >= 4) x += 0.1f;
                    float wide = 0.12f + PoiGoods.Pick(seed, i + 9) * 0.05f;
                    Quaternion turn = PoiShapes.Roll((PoiGoods.Pick(seed, i + 20) - 0.5f) * 14f);
                    Swatch paper = PoiGoods.Choose(seed, i + 30, Swatch.White, Swatch.Paper, Swatch.PlasterSky, Swatch.PlasterPink, Swatch.ClothYellow);
                    g.Card(V(x, y, 0.0135f + (i & 1) * 0.0015f), turn, wide, 0.17f, paper);
                    for (int k = 0; k < 3; k++) g.Card(V(x, y, 0.0175f) + turn * V(0f, 0.03f - k * 0.035f, 0f), turn, wide * (k == 2 ? 0.4f : 0.7f), 0.011f, Swatch.MetalPlate);
                    g.Ball(V(x, y, 0.022f) + turn * V(0f, 0.07f, 0f), V(0.012f, 0.012f, 0.01f), 0, PoiGoods.Choose(seed, i + 50, Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothGreen));
                }
            }
        }

        static void Map(ItemFrame f, int seed)
        {
            ItemFrame g = f.Sub(V(0f, 1.6f, 0.02f));
            using (g.Piece(Swatch.WoodDark))
            {
                g.Panel(Vector3.zero, V(1.24f, 0.84f, 0.04f), 0.035f, 0.01f, Swatch.WoodDark, Swatch.Paper);
                g.Mosaic(V(0f, 0f, 0.014f), Quaternion.identity, new Vector2(1.06f, 0.66f), island, tone => tone == 'k' ? Swatch.RockMid : tone == 'y' ? Swatch.Sand : tone == 'r' ? Swatch.ClothRed : Tone(tone));
                Vector3 last = Vector3.zero;
                for (int i = 0; i < 4; i++)
                {
                    Vector3 pin = V(-0.24f + i * 0.17f, (PoiGoods.Pick(seed, i) - 0.5f) * 0.32f, 0.03f);
                    if (i > 0) g.Leg(last, pin, new Vector2(0.008f, 0.005f), new Vector2(0.008f, 0.005f), Swatch.Red, PoiShapes.capNone);
                    g.Ball(pin, V(0.017f, 0.017f, 0.014f), 0, i == 3 ? Swatch.ClothBlue : Swatch.ClothRed);
                    last = pin;
                }
            }
        }

        static void Rail(ItemFrame f, float width, float y, int pegs, Swatch wood)
        {
            f.Block(V(0f, y, 0.02f), V(width, 0.1f, 0.04f), 0.01f, wood);
            for (int i = 0; i < pegs; i++)
            {
                float x = ((i + 0.5f) / pegs - 0.5f) * width;
                f.Pipe(0.011f, 5, Swatch.MetalDark, true, stackalloc Vector3[] { V(x, y - 0.01f, 0.038f), V(x, y - 0.015f, 0.09f), V(x, y + 0.02f, 0.115f) });
            }
        }

        static void Hooks(ItemFrame f, RoomKind room, int seed)
        {
            using (f.Sub(V(0f, 1.72f, 0f)).Piece(Swatch.WoodDark)) Rail(f, 1.06f, 1.74f, 4, Swatch.WoodDark);
            string[] things = room == RoomKind.Hut ? new[] { "gorro", "jaqueta", "mochila_viagem", "chapeu_cowboy" } : room == RoomKind.Barn ? new[] { "chapeu_cowboy", "corda", "jaqueta", "corda" } : new[] { "bone", "jaqueta", "chapeu_cowboy", "mochila_pequena" };
            int first = Mathf.FloorToInt(PoiGoods.Pick(seed, 3) * 4f);
            for (int i = 0; i < 4; i++)
            {
                if (PoiGoods.Pick(seed, i + 11) < 0.18f) continue;
                Dangle(f, things[(first + i) % 4], V((i - 1.5f) * 0.265f, 1.72f, 0.07f), seed + i);
            }
        }

        static void Dangle(ItemFrame f, string id, Vector3 peg, int seed)
        {
            if (!PoiGoods.Exists(id)) return;
            Vector3 extents = PoiGoods.ExtentsOf(id);
            switch (id)
            {
                case "jaqueta":
                    {
                        Swatch cloth = PoiGoods.Choose(seed, 1, Swatch.Leather, Swatch.ClothOlive, Swatch.ClothNavy, Swatch.TimberRedDark);
                        Coat(f, peg, cloth);
                        return;
                    }
                case "corda":
                    f.Posed("corda", peg + V(0f, -extents.z * 0.8f, 0.02f), PoiShapes.toFront, 0.9f, PoiGoods.hideBack);
                    return;
                default:
                    {
                        float scale = Mathf.Min(1.1f, 0.13f / Mathf.Max(0.05f, extents.x));
                        f.Posed(id, peg + V(0f, -extents.y * scale * 0.86f, extents.z * scale * 0.55f), PoiShapes.Yaw(180f), scale, PoiGoods.hideNone);
                        return;
                    }
            }
        }

        static void Coat(ItemFrame f, Vector3 peg, Swatch cloth)
        {
            Swatch dark = PoiTones.Dark(cloth);
            using (f.Sub(peg).Piece(cloth))
            {
                f.Loft(peg + V(0f, -0.62f, -0.005f), Quaternion.identity, dark, cloth, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.15f, 0.055f, 0.03f, dark), new Hoop(0.05f, 0.145f, 0.052f, 0.03f, cloth, dark), new Hoop(0.4f, 0.135f, 0.05f, 0.03f, cloth, dark), new Hoop(0.54f, 0.15f, 0.045f, 0.03f, cloth), new Hoop(0.6f, 0.06f, 0.035f, 0.02f, dark) });
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Leg(peg + V(side * 0.14f, -0.1f, 0f), peg + V(side * 0.175f, -0.5f, 0.012f), 0.085f, 0.07f, cloth);
                    f.Box(peg + V(side * 0.175f, -0.5f, 0.012f), V(0.078f, 0.04f, 0.078f), dark);
                    f.Box(peg + V(side * 0.075f, -0.42f, 0.049f), V(0.085f, 0.075f, 0.014f), dark);
                }
                f.Box(peg + V(0f, -0.34f, 0.05f), V(0.014f, 0.5f, 0.012f), Swatch.MetalLight);
            }
        }

        static void Poster(ItemFrame f, RoomKind room, ShelfTheme theme, int seed)
        {
            int art = room == RoomKind.Ward ? ((seed & 1) == 0 ? 4 : 1) : room == RoomKind.Office ? 5 : theme == ShelfTheme.Pharmacy ? 1 : theme == ShelfTheme.Clothing ? 2 : theme == ShelfTheme.Tools ? 3 : 0;
            ItemFrame g = f.Sub(V(0f, 1.6f, 0.017f), PoiShapes.Roll((PoiGoods.Pick(seed, 3) - 0.5f) * 3f));
            using (g.Piece(Swatch.White))
            {
                g.Box(Vector3.zero, V(0.54f, 0.74f, 0.034f), Swatch.White);
                g.Mosaic(V(0f, 0f, 0.021f), Quaternion.identity, new Vector2(0.5f, 0.7f), posters[art], Tone);
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sy = -1; sy <= 1; sy += 2) g.Box(V(sx * 0.245f, sy * 0.345f, 0.02f), PoiShapes.Roll(sx * sy * 45f), V(0.09f, 0.03f, 0.012f), Swatch.PlasterCream);
                }
            }
        }

        static void Utensils(ItemFrame f, int seed)
        {
            using (f.Sub(V(0f, 1.6f, 0f)).Piece(Swatch.MetalPlate))
            {
                f.Pipe(0.013f, 6, Swatch.MetalPlate, true, stackalloc Vector3[] { V(-0.42f, 1.74f, 0.06f), V(0.42f, 1.74f, 0.06f) });
                for (int side = -1; side <= 1; side += 2) f.Block(V(side * 0.36f, 1.74f, 0.03f), V(0.05f, 0.05f, 0.06f), 0.01f, Swatch.MetalDark);
                for (int i = 0; i < 5; i++) f.Pipe(0.006f, 4, Swatch.MetalLight, false, stackalloc Vector3[] { V(-0.3f + i * 0.15f, 1.75f, 0.075f), V(-0.3f + i * 0.15f, 1.7f, 0.078f), V(-0.3f + i * 0.15f, 1.685f, 0.066f) });
                f.Lathe(V(-0.3f, 1.42f, 0.04f), PoiShapes.toFront, 11, stackalloc Spin[] { new Spin(0f, 0f, Swatch.ClothBlack), new Spin(0.09f, 0f, Swatch.ClothBlack), new Spin(0.115f, 0.04f, Swatch.ClothBlack), new Spin(0.105f, 0.042f, Swatch.MetalDark), new Spin(0.085f, 0.012f, Swatch.MetalPlateDark), new Spin(0f, 0.012f, Swatch.MetalPlateDark) });
                f.Box(V(-0.3f, 1.61f, 0.058f), V(0.024f, 0.17f, 0.014f), Swatch.WoodDark);
                f.Box(V(-0.15f, 1.58f, 0.062f), V(0.014f, 0.22f, 0.01f), Swatch.MetalLight);
                f.Lathe(V(-0.15f, 1.42f, 0.062f), 7, stackalloc Spin[] { new Spin(0.018f, 0f, Swatch.MetalPlate), new Spin(0.044f, 0.028f, Swatch.MetalLight), new Spin(0.046f, 0.05f, Swatch.MetalLight), new Spin(0.038f, 0.05f, Swatch.MetalPlateDark), new Spin(0f, 0.02f, Swatch.MetalPlateDark) });
                f.Box(V(0f, 1.6f, 0.062f), V(0.014f, 0.18f, 0.01f), Swatch.WoodLight);
                f.Shape(V(0f, 1.45f, 0.062f), Quaternion.identity, 0.01f, 0f, Swatch.MetalLight, stackalloc Vector2[] { new Vector2(-0.035f, -0.07f), new Vector2(0.035f, -0.07f), new Vector2(0.03f, 0.05f), new Vector2(-0.03f, 0.05f) });
                f.Drape(V(0.24f, 1.71f, 0.07f), V(0.38f, 1.71f, 0.07f), 0.36f, 2, 0.02f, 0f, PoiGoods.Choose(seed, 2, Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothYellow), Swatch.White);
            }
            f.Hang("faca", V(0.15f, 1.55f, 0.06f), false, 0f, 0.9f);
        }

        static void Shelf(ItemFrame f, RoomKind room, int seed)
        {
            Swatch wood = PoiGoods.Choose(seed, 6, Swatch.WoodDark, Swatch.WoodLight);
            using (f.Sub(V(0f, 1.45f, 0f)).Piece(wood))
            {
                f.Block(V(0f, 1.45f, 0.1f), V(0.84f, 0.04f, 0.2f), 0.01f, wood);
                for (int side = -1; side <= 1; side += 2) f.Shape(V(side * 0.3f, 1.43f, 0f), PoiShapes.Yaw(-90f), 0.03f, 0.006f, PoiTones.Dark(wood), stackalloc Vector2[] { new Vector2(0f, 0f), new Vector2(0f, -0.15f), new Vector2(0.03f, -0.13f), new Vector2(0.06f, -0.05f), new Vector2(0.15f, 0f) });
            }
            using (f.Fine())
            {
                if (room == RoomKind.Kitchen)
                {
                    f.Jar(V(-0.32f, 1.47f, 0.1f), 0.042f, 0.14f, Swatch.Hay, Swatch.WoodDark);
                    f.Jar(V(-0.21f, 1.47f, 0.1f), 0.042f, 0.12f, Swatch.ClothRed, Swatch.WoodDark);
                    f.Jar(V(-0.1f, 1.47f, 0.1f), 0.042f, 0.15f, Swatch.LeafMid, Swatch.WoodDark);
                    for (int i = 0; i < 3; i++) f.Mug(V(0.06f + i * 0.12f, 1.47f, 0.1f), 0.036f, 0.08f, PoiGoods.Choose(seed, 20 + i, Swatch.White, Swatch.ClothBlue, Swatch.ClothYellow, Swatch.ClothRed), i * 40f);
                    return;
                }
                float x = -0.36f;
                for (int i = 0; i < 6; i++)
                {
                    float wide = 0.032f + PoiGoods.Pick(seed, 30 + i) * 0.02f;
                    float tall = 0.17f + PoiGoods.Pick(seed, 40 + i) * 0.06f;
                    Swatch cover = PoiGoods.Choose(seed, 50 + i, Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothNavy, Swatch.PaintGreen, Swatch.ClothYellow, Swatch.Leather);
                    f.Box(V(x + wide * 0.5f, 1.47f + tall * 0.5f, 0.09f), V(wide - 0.003f, tall, 0.14f), cover);
                    f.Card(V(x + wide * 0.5f, 1.47f + tall * 0.74f, 0.1645f), wide * 0.9f, 0.018f, PoiTones.Light(cover));
                    x += wide;
                }
                f.Lathe(V(0.1f, 1.47f, 0.1f), 8, stackalloc Spin[] { new Spin(0.035f, 0f, Swatch.Clay), new Spin(0.05f, 0.07f, Swatch.Clay), new Spin(0.055f, 0.075f, Swatch.RoofTile), new Spin(0.05f, 0.09f, Swatch.RoofTile), new Spin(0.036f, 0.08f, Swatch.Soil), new Spin(0f, 0.08f, Swatch.Soil) });
                for (int i = 0; i < 6; i++)
                {
                    float angle = i * 1.05f;
                    f.Leaf(V(0.1f, 1.55f, 0.1f), V(0.1f + Mathf.Cos(angle) * 0.05f, 1.63f, 0.1f + Mathf.Sin(angle) * 0.045f), V(0.1f + Mathf.Cos(angle) * 0.1f, 1.57f - (i & 1) * 0.06f, 0.1f + Mathf.Sin(angle) * 0.07f), 0.04f, i % 2 == 0 ? Swatch.LeafLight : Swatch.LeafMid, Swatch.LeafDark);
                }
                f.Lathe(V(0.31f, 1.47f, 0.1f), 8, stackalloc Spin[] { new Spin(0.03f, 0f, Swatch.WoodDark), new Spin(0.028f, 0.02f, Swatch.WoodDark), new Spin(0.009f, 0.03f, Swatch.Brass), new Spin(0.014f, 0.07f, Swatch.Gold), new Spin(0.04f, 0.1f, Swatch.Gold), new Spin(0.042f, 0.15f, Swatch.Gold), new Spin(0.032f, 0.15f, Swatch.BrassDark), new Spin(0f, 0.11f, Swatch.BrassDark) });
            }
        }

        static void Extinguisher(ItemFrame f)
        {
            using (f.Sub(V(0f, 1f, 0f)).Piece(Swatch.ClothRed))
            {
                f.Block(V(0f, 0.98f, 0.018f), V(0.12f, 0.24f, 0.036f), 0.008f, Swatch.MetalPlateDark);
                f.Lathe(V(0f, 0.72f, 0.1f), 10, stackalloc Spin[] { new Spin(0.062f, 0f, Swatch.ClothBlack), new Spin(0.07f, 0.02f, Swatch.TimberRed), new Spin(0.072f, 0.05f, Swatch.ClothRed), new Spin(0.072f, 0.36f, Swatch.ClothRed), new Spin(0.05f, 0.43f, Swatch.MushroomRed), new Spin(0.022f, 0.45f, Swatch.MetalDark), new Spin(0.022f, 0.5f, Swatch.MetalDark), new Spin(0f, 0.5f, Swatch.MetalDark) });
                f.Lathe(V(0f, 0.9f, 0.1f), 10, stackalloc Spin[] { new Spin(0.0735f, 0f, Swatch.White), new Spin(0.0755f, 0.004f, Swatch.White), new Spin(0.0755f, 0.1f, Swatch.White), new Spin(0.0735f, 0.104f, Swatch.White) });
                f.Leg(V(0f, 1.23f, 0.09f), V(0.01f, 1.25f, 0.18f), 0.024f, 0.03f, Swatch.ClothBlack);
                f.Pipe(0.011f, 5, Swatch.ClothBlack, true, stackalloc Vector3[] { V(0.02f, 1.2f, 0.1f), V(0.09f, 1.17f, 0.11f), V(0.1f, 1.0f, 0.12f), V(0.095f, 0.84f, 0.12f) });
                f.Block(V(0f, 1.44f, 0.018f), V(0.22f, 0.22f, 0.036f), 0.008f, Swatch.ClothRed);
                f.Shape(V(0f, 1.43f, 0.04f), Quaternion.identity, 0.012f, 0f, Swatch.White, stackalloc Vector2[] { new Vector2(0f, -0.065f), new Vector2(0.05f, -0.03f), new Vector2(0.04f, 0.025f), new Vector2(0f, 0.08f), new Vector2(-0.04f, 0.025f), new Vector2(-0.05f, -0.03f) });
            }
        }

        static void Darts(ItemFrame f, int seed)
        {
            Vector3 center = V(0f, 1.68f, 0f);
            using (f.Sub(center).Piece(Swatch.ClothBlack))
            {
                f.Block(center + V(0f, 0f, 0.017f), V(0.6f, 0.6f, 0.034f), 0.012f, Swatch.WoodDark);
                f.Lathe(center + V(0f, 0f, 0.03f), PoiShapes.toFront, 20, stackalloc Spin[] { new Spin(0.25f, 0f, Swatch.ClothBlack), new Spin(0.25f, 0.03f, Swatch.ClothBlack), new Spin(0.21f, 0.034f, Swatch.ClothBlack) });
                for (int ring = 0; ring < 4; ring++)
                {
                    float outer = ring == 0 ? 0.21f : ring == 1 ? 0.19f : ring == 2 ? 0.125f : 0.105f;
                    float inner = ring == 0 ? 0.19f : ring == 1 ? 0.125f : ring == 2 ? 0.105f : 0.036f;
                    for (int i = 0; i < 20; i++)
                    {
                        float a = i * Mathf.PI * 0.1f;
                        float c = (i + 1) * Mathf.PI * 0.1f;
                        bool even = i % 2 == 0;
                        Swatch tone = ring % 2 == 0 ? even ? Swatch.ClothRed : Swatch.ClothGreen : even ? Swatch.ClothBlack : Swatch.PlasterCream;
                        Vector3 p = center + V(Mathf.Cos(a), Mathf.Sin(a), 0f) * outer + V(0f, 0f, 0.064f);
                        Vector3 q = center + V(Mathf.Cos(c), Mathf.Sin(c), 0f) * outer + V(0f, 0f, 0.064f);
                        Vector3 s = center + V(Mathf.Cos(c), Mathf.Sin(c), 0f) * inner + V(0f, 0f, 0.064f);
                        Vector3 t = center + V(Mathf.Cos(a), Mathf.Sin(a), 0f) * inner + V(0f, 0f, 0.064f);
                        f.b.kit.QuadFacing(f.At(p), f.At(q), f.At(s), f.At(t), f.rotation * Vector3.forward, tone);
                    }
                }
                f.Lathe(center + V(0f, 0f, 0.06f), PoiShapes.toFront, 10, stackalloc Spin[] { new Spin(0.036f, 0.004f, Swatch.ClothGreen), new Spin(0.018f, 0.004f, Swatch.ClothGreen), new Spin(0.017f, 0.007f, Swatch.ClothRed), new Spin(0f, 0.008f, Swatch.ClothRed) });
                for (int i = 0; i < 3; i++)
                {
                    Vector3 hit = center + V((PoiGoods.Pick(seed, i) - 0.5f) * 0.24f, (PoiGoods.Pick(seed, i + 5) - 0.5f) * 0.24f, 0.064f);
                    f.Leg(hit, hit + V(0f, 0.012f, 0.09f), 0.007f, 0.012f, Swatch.Brass);
                    f.Leg(hit + V(0f, 0.012f, 0.08f), hit + V(0f, 0.02f, 0.13f), 0.01f, 0.036f, i == 1 ? Swatch.ClothBlue : Swatch.ClothRed);
                }
            }
        }

        static void Tack(ItemFrame f, int seed)
        {
            using (f.Sub(V(0f, 1.5f, 0f)).Piece(Swatch.WoodDark))
            {
                Rail(f, 1.14f, 1.78f, 4, Swatch.WoodDark);
                System.Span<Vector3> shoe = stackalloc Vector3[8];
                for (int i = 0; i < 8; i++)
                {
                    float angle = (-50f + i * 280f / 7f) * Mathf.Deg2Rad;
                    shoe[i] = V(-0.43f + Mathf.Cos(angle) * 0.075f, 1.62f + Mathf.Sin(angle) * 0.095f, 0.04f);
                }
                f.Pipe(0.016f, 4, Swatch.MetalPlate, true, shoe);
                System.Span<Vector3> collar = stackalloc Vector3[13];
                for (int i = 0; i < 13; i++)
                {
                    float angle = i * Mathf.PI / 6f;
                    collar[i] = V(-0.13f + Mathf.Cos(angle) * 0.17f, 1.44f + Mathf.Sin(angle) * 0.29f, 0.09f);
                }
                f.Pipe(0.055f, 7, Swatch.Leather, false, collar);
                for (int i = 0; i < 6; i++) f.Block(collar[i * 2], PoiShapes.Roll(i * 60f), V(0.12f, 0.035f, 0.12f), 0.01f, Swatch.CharLeatherDark);
                for (int side = -1; side <= 1; side += 2) f.Ball(V(-0.13f + side * 0.11f, 1.75f, 0.1f), Vector3.one * 0.026f, 0, Swatch.Brass);
                f.Pipe(0.012f, 4, Swatch.CharLeatherDark, false, stackalloc Vector3[] { V(0.14f, 1.8f, 0.08f), V(0.07f, 1.5f, 0.07f), V(0.1f, 1.16f, 0.07f), V(0.2f, 1.1f, 0.08f), V(0.24f, 1.4f, 0.07f), V(0.15f, 1.8f, 0.08f) });
                f.Pipe(0.012f, 4, Swatch.Leather, false, stackalloc Vector3[] { V(0.14f, 1.8f, 0.09f), V(0.13f, 1.4f, 0.09f), V(0.18f, 1.0f, 0.08f), V(0.24f, 0.94f, 0.08f) });
                f.Lathe(V(0.17f, 1.22f, 0.07f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.036f, 0f, Swatch.MetalLight), new Spin(0.04f, 0.01f, Swatch.MetalLight), new Spin(0.036f, 0.02f, Swatch.MetalPlate), new Spin(0.026f, 0.02f, Swatch.MetalPlate), new Spin(0.026f, 0f, Swatch.MetalPlate) });
            }
            f.Posed("corda", V(0.43f, 1.6f, 0.07f), PoiShapes.toFront, 0.95f, PoiGoods.hideBack);
        }

        static void Coils(ItemFrame f, int seed)
        {
            using (f.Sub(V(0f, 1.6f, 0f)).Piece(Swatch.WoodLight))
            {
                Rail(f, 0.94f, 1.8f, 3, Swatch.WoodLight);
                Swatch cable = PoiGoods.Choose(seed, 3, Swatch.ClothOrange, Swatch.ClothYellow, Swatch.ClothBlack);
                for (int k = 0; k < 3; k++)
                {
                    System.Span<Vector3> loop = stackalloc Vector3[11];
                    for (int i = 0; i < 11; i++)
                    {
                        float angle = i * Mathf.PI * 0.2f + 1.57f;
                        loop[i] = V(Mathf.Cos(angle) * (0.12f + k * 0.012f), 1.6f + Mathf.Sin(angle) * (0.18f + k * 0.016f), 0.05f + k * 0.022f);
                    }
                    f.Pipe(0.013f, 4, k == 1 ? PoiTones.Dark(cable) : cable, false, loop);
                }
                f.Block(V(0f, 1.62f, 0.07f), V(0.05f, 0.06f, 0.09f), 0.01f, Swatch.ClothBlack);
                f.Pipe(0.013f, 4, cable, true, stackalloc Vector3[] { V(0.02f, 1.42f, 0.06f), V(0.06f, 1.28f, 0.06f), V(0.03f, 1.16f, 0.06f) });
                f.Block(V(0.03f, 1.13f, 0.06f), V(0.045f, 0.07f, 0.035f), 0.008f, Swatch.ClothBlack);
            }
            f.Posed("corda", V(-0.31f, 1.62f, 0.07f), PoiShapes.toFront, 1f, PoiGoods.hideBack);
            f.Posed("corda", V(0.31f, 1.63f, 0.07f), PoiShapes.toFront * PoiShapes.Yaw(70f), 0.86f, PoiGoods.hideBack);
        }

        static void Kitbags(ItemFrame f, int seed)
        {
            Swatch cloth = f.b.biome == Biome.Desert ? Swatch.ClothKhaki : f.b.biome == Biome.Tundra ? Swatch.ClothGray : Swatch.ClothOlive;
            Swatch dark = PoiTones.Dark(cloth);
            using (f.Sub(V(0f, 1.7f, 0f)).Piece(Swatch.WoodDark))
            {
                Rail(f, 1.6f, 1.76f, 5, Swatch.WoodDark);
                f.Block(V(0f, 1.9f, 0.09f), V(1.64f, 0.035f, 0.18f), 0.01f, Swatch.WoodLight);
            }
            for (int i = 0; i < 5; i++)
            {
                Vector3 peg = V((i - 2) * 0.32f, 1.74f, 0.07f);
                float roll = PoiGoods.Pick(seed, i);
                if (roll < 0.42f) Coat(f, peg, cloth);
                else if (roll < 0.72f)
                {
                    float scale = 0.92f;
                    Vector3 extents = PoiGoods.ExtentsOf("mochila_militar");
                    f.Posed("mochila_militar", peg + V(0f, -extents.y * scale * 0.9f, extents.z * scale * 0.7f - 0.02f), PoiShapes.Yaw(180f), scale, PoiGoods.hideNone);
                }
                if (PoiGoods.Pick(seed, i + 10) < 0.6f)
                {
                    float turn = 180f + (PoiGoods.Pick(seed, i + 20) - 0.5f) * 30f;
                    f.Upright("capacete", V((i - 2) * 0.32f, 1.917f, 0.12f), turn, 0.86f, PoiGoods.hideUnder);
                }
            }
            using (f.Fine())
            {
                for (int i = 0; i < 3; i++)
                {
                    float x = (i - 1) * 0.54f;
                    if (PoiGoods.Pick(seed, i + 30) < 0.5f)
                    {
                        using (f.Sub(V(x, 0f, 0.13f)).Piece(cloth))
                        {
                            f.Lathe(V(x - 0.22f, 0.12f, 0.14f), PoiShapes.toRight, 9, stackalloc Spin[] { new Spin(0f, 0f, dark), new Spin(0.08f, 0f, dark), new Spin(0.115f, 0.04f, cloth), new Spin(0.118f, 0.4f, cloth), new Spin(0.08f, 0.44f, dark), new Spin(0f, 0.44f, dark) });
                            for (int k = -1; k <= 1; k += 2) f.Lathe(V(x + k * 0.1f - 0.012f, 0.12f, 0.14f), PoiShapes.toRight, 9, stackalloc Spin[] { new Spin(0.12f, 0f, Swatch.CharStrap), new Spin(0.123f, 0.004f, Swatch.CharStrap), new Spin(0.123f, 0.026f, Swatch.CharStrap), new Spin(0.12f, 0.03f, Swatch.CharStrap) });
                            f.Handle(V(x, 0.235f, 0.14f), PoiShapes.toBack, 0.16f, false, 0.03f, 0.009f, Swatch.CharStrap);
                        }
                        continue;
                    }
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Vector3 foot = V(x + side * 0.07f, 0f, 0.1f);
                        using (f.Sub(foot).Piece(Swatch.ClothBlack))
                        {
                            f.Block(foot + V(0f, 0.02f, 0.05f), V(0.095f, 0.04f, 0.26f), 0.012f, Swatch.Rubber);
                            f.Block(foot + V(0f, 0.07f, 0.09f), V(0.088f, 0.08f, 0.16f), 0.028f, Swatch.ClothBlack);
                            f.Loft(foot + V(0f, 0.04f, -0.015f), Quaternion.identity, Swatch.ClothBlack, Swatch.Black, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.044f, 0.055f, 0.015f, Swatch.ClothBlack), new Hoop(0.2f, 0.046f, 0.056f, 0.015f, Swatch.ClothBlack, Swatch.MetalDark), new Hoop(0.22f, 0.05f, 0.06f, 0.015f, Swatch.MetalDark) });
                            for (int k = 0; k < 3; k++) f.Box(foot + V(0f, 0.12f + k * 0.045f, 0.046f), V(0.05f, 0.01f, 0.012f), Swatch.PlasterCream);
                        }
                    }
                }
            }
        }

        static void Mirror(ItemFrame f, int seed)
        {
            Swatch wood = PoiGoods.Choose(seed, 5, Swatch.WoodDark, Swatch.Brass, Swatch.White, Swatch.WoodLight);
            using (f.Sub(V(0f, 1.42f, 0f)).Piece(wood))
            {
                f.Shape(V(0f, 1.42f, 0.02f), Quaternion.identity, 0.04f, 0.012f, wood, stackalloc Vector2[] { new Vector2(-0.24f, -0.46f), new Vector2(0.24f, -0.46f), new Vector2(0.27f, -0.2f), new Vector2(0.27f, 0.2f), new Vector2(0.18f, 0.41f), new Vector2(0f, 0.48f), new Vector2(-0.18f, 0.41f), new Vector2(-0.27f, 0.2f), new Vector2(-0.27f, -0.2f) });
                f.Shape(V(0f, 1.42f, 0.039f), Quaternion.identity, 0.01f, 0f, Swatch.IceDark, stackalloc Vector2[] { new Vector2(-0.19f, -0.41f), new Vector2(0.19f, -0.41f), new Vector2(0.22f, -0.18f), new Vector2(0.22f, 0.18f), new Vector2(0.14f, 0.36f), new Vector2(0f, 0.42f), new Vector2(-0.14f, 0.36f), new Vector2(-0.22f, 0.18f), new Vector2(-0.22f, -0.18f) });
                f.Card(V(-0.05f, 1.42f, 0.0485f), PoiShapes.Roll(26f), 0.06f, 0.56f, Swatch.Ice);
                f.Card(V(0.04f, 1.42f, 0.0485f), PoiShapes.Roll(26f), 0.022f, 0.54f, Swatch.White);
            }
        }

        static void FirstAid(ItemFrame f)
        {
            using (f.Sub(V(0f, 1.55f, 0f)).Piece(Swatch.White))
            {
                f.Block(V(0f, 1.56f, 0.07f), V(0.42f, 0.42f, 0.14f), 0.018f, Swatch.White);
                f.Panel(V(0f, 1.56f, 0.143f), V(0.38f, 0.38f, 0.02f), 0.03f, 0.007f, Swatch.White, Swatch.PlasterWhite);
                f.Box(V(0f, 1.56f, 0.15f), V(0.2f, 0.065f, 0.016f), Swatch.Red);
                f.Box(V(0f, 1.56f, 0.15f), V(0.065f, 0.2f, 0.017f), Swatch.Red);
                f.Block(V(0.17f, 1.56f, 0.155f), V(0.03f, 0.07f, 0.02f), 0.006f, Swatch.MetalLight);
            }
        }

        static void Banner(ItemFrame f)
        {
            Swatch cloth = f.b.biome == Biome.Desert ? Swatch.ClothGreen : f.b.biome == Biome.Tundra ? Swatch.ClothRed : Swatch.ClothBlue;
            Swatch dark = PoiTones.Dark(cloth);
            using (f.Sub(V(0f, 1.5f, 0f)).Piece(cloth))
            {
                f.Pipe(0.018f, 6, Swatch.Brass, true, stackalloc Vector3[] { V(-0.48f, 2.12f, 0.06f), V(0.48f, 2.12f, 0.06f) });
                for (int side = -1; side <= 1; side += 2) f.Ball(V(side * 0.49f, 2.12f, 0.06f), Vector3.one * 0.032f, 0, Swatch.Gold);
                f.Sheet(6, 3, V(0f, 1.5f, -0.2f), cloth, dark, Swatch.Gold, (u, v) => V(Mathf.Lerp(-0.42f, 0.42f, u), 2.12f - v * (1.08f + 0.22f * (1f - Mathf.Abs(u * 2f - 1f))), 0.062f + Mathf.Sin(u * Mathf.PI * 3f) * 0.012f * v));
                PoiVehicles.Star(f, V(0f, 1.62f, 0.082f), Quaternion.identity, 0.2f);
                f.Box(V(0f, 1.98f, 0.075f), V(0.82f, 0.045f, 0.02f), Swatch.White);
                f.Box(V(0f, 1.26f, 0.08f), V(0.82f, 0.045f, 0.02f), Swatch.White);
            }
        }

        static void Menu(ItemFrame f, int seed)
        {
            ItemFrame g = f.Sub(V(0f, 1.58f, 0.022f));
            using (g.Piece(Swatch.WoodDark))
            {
                g.Panel(Vector3.zero, V(0.84f, 0.68f, 0.044f), 0.045f, 0.012f, Swatch.WoodLight, Swatch.RoofSlateDark);
                g.Card(V(0f, 0.2f, 0.0145f), 0.36f, 0.05f, Swatch.ClothYellow);
                for (int i = 0; i < 4; i++)
                {
                    float wide = 0.2f + PoiGoods.Pick(seed, i) * 0.16f;
                    g.Card(V(-0.29f + wide * 0.5f, 0.09f - i * 0.085f, 0.0145f), wide, 0.024f, i == 2 ? Swatch.PlasterPink : Swatch.White);
                    g.Card(V(0.25f, 0.09f - i * 0.085f, 0.0145f), 0.09f, 0.024f, Swatch.ClothYellow);
                }
                g.Block(V(0f, -0.34f, 0.045f), V(0.5f, 0.02f, 0.05f), 0.004f, Swatch.WoodLight);
                g.Box(V(-0.1f, -0.322f, 0.045f), V(0.07f, 0.016f, 0.016f), Swatch.White);
                g.Box(V(0.12f, -0.318f, 0.045f), V(0.1f, 0.028f, 0.036f), Swatch.WoodDark);
            }
        }

        static void Trophy(ItemFrame f, int seed)
        {
            ItemFrame g = f.Sub(V(0f, 1.74f, 0f));
            using (g.Piece(Swatch.WoodDark))
            {
                g.Shape(V(0f, 0f, 0.022f), Quaternion.identity, 0.044f, 0.014f, Swatch.WoodDark, Swatch.WoodLight, Swatch.WoodLight, stackalloc Vector2[] { new Vector2(-0.4f, -0.12f), new Vector2(-0.3f, -0.19f), new Vector2(0.3f, -0.19f), new Vector2(0.4f, -0.12f), new Vector2(0.4f, 0.12f), new Vector2(0.3f, 0.19f), new Vector2(-0.3f, 0.19f), new Vector2(-0.4f, 0.12f) });
                g.Block(V(0f, -0.155f, 0.048f), V(0.2f, 0.045f, 0.012f), 0.004f, Swatch.Brass);
            }
            float length = PoiGoods.LengthOf("peixe");
            if (length > 0f) g.Sub(V(0f, 0.02f, 0.075f), PoiShapes.Roll((seed & 1) == 0 ? 90f : -90f)).Hang("peixe", Vector3.zero, true, 0f, 0.62f / length);
        }

        static void Sconce(ItemFrame f)
        {
            using (f.Sub(V(0f, 1.8f, 0f)).Piece(Swatch.Brass))
            {
                f.Lathe(V(0f, 1.8f, 0f), PoiShapes.toFront, 9, stackalloc Spin[] { new Spin(0.075f, 0f, Swatch.BrassDark), new Spin(0.075f, 0.02f, Swatch.Brass), new Spin(0.04f, 0.036f, Swatch.Brass), new Spin(0f, 0.04f, Swatch.Gold) });
                f.Pipe(0.014f, 5, Swatch.Brass, false, stackalloc Vector3[] { V(0f, 1.8f, 0.03f), V(0f, 1.77f, 0.1f), V(0f, 1.79f, 0.14f), V(0f, 1.85f, 0.15f) });
                f.Lathe(V(0f, 1.84f, 0.15f), 9, stackalloc Spin[] { new Spin(0.03f, 0f, Swatch.BrassDark), new Spin(0.06f, 0.02f, Swatch.Brass), new Spin(0.05f, 0.04f, Swatch.PlasterCream), new Spin(0.1f, 0.18f, Swatch.PlasterCream), new Spin(0.09f, 0.18f, Swatch.Paper), new Spin(0.03f, 0.08f, Swatch.Flash), new Spin(0f, 0.12f, Swatch.White) });
            }
        }
    }
}
