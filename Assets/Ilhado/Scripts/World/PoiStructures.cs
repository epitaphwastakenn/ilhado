using UnityEngine;

namespace Ilhado
{
    public static partial class PoiStructures
    {
        public static void Stairs(
            PoiBuild b,
            Vector3 bottom,
            float yaw,
            float width,
            float rise,
            float run,
            Swatch swatch,
            bool rails)
        {
            var f = new ItemFrame(b, bottom, yaw);
            int steps = Mathf.Max(2, Mathf.CeilToInt(rise / 0.22f));
            float stepRun = run / steps;
            float stepRise = rise / steps;
            using (b.Role(PartRole.Floor))
            {
                for (int i = 0; i < steps; i++) f.Block(new Vector3(0f, stepRise * (i + 1) - 0.03f, stepRun * (i + 0.5f)), new Vector3(width, 0.06f, stepRun - 0.01f), 0.012f, i % 3 == 1 ? PoiTones.Light(swatch) : swatch);
            }
            float angle = Mathf.Atan2(rise, run) * Mathf.Rad2Deg;
            float length = Mathf.Sqrt(run * run + rise * rise);
            for (int side = -1; side <= 1; side += 2)
            {
                using (b.Role(PartRole.Embedded)) f.Block(new Vector3(side * (width * 0.5f + 0.04f), rise * 0.5f - 0.06f, run * 0.5f), Quaternion.Euler(-angle, 0f, 0f), new Vector3(0.08f, 0.26f, length + 0.1f), 0.016f, PoiStyles.Darker(swatch) == swatch ? Swatch.WoodDark : PoiStyles.Darker(swatch));
                if (!rails) continue;
                float railX = side * (width * 0.5f + 0.105f);
                f.Block(new Vector3(railX, rise * 0.5f + 0.9f, run * 0.5f), Quaternion.Euler(-angle, 0f, 0f), new Vector3(0.06f, 0.075f, length), 0.016f, swatch);
                for (int k = 0; k <= 2; k++)
                {
                    float t = k / 2f;
                    f.Block(new Vector3(railX, rise * t + 0.45f, run * t), new Vector3(0.055f, 0.9f, 0.055f), 0.01f, PoiTones.Dark(swatch));
                }
            }
            Quaternion ramp = Quaternion.Euler(-angle, 0f, 0f);
            b.CollideRotated(f.At(new Vector3(0f, rise * 0.5f - 0.05f, run * 0.5f)), f.rotation * ramp, new Vector3(width, 0.1f, length + 0.08f));
        }

        public static void MilitaryTower(
            PoiBuild b,
            Vector3 position,
            float yaw,
            Swatch wood,
            Swatch roof,
            bool crate,
            float stairSide)
        {
            const float platform = 4.2f;
            const float half = 1.6f;
            float lowest = PoiProps.Lowest(b, position, yaw, half, half);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            bool snow = b.biome == Biome.Tundra;
            using (b.Group("Torre", PartRole.Structure))
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        using (b.Role(PartRole.Embedded))
                        {
                            f.Stand(new Vector3(sx * (half - 0.15f), -0.3f, sz * (half - 0.15f)), new Vector3(0.25f, platform + 3.08f, 0.25f), 0.026f, wood);
                            f.Block(new Vector3(sx * (half - 0.15f), 0.04f, sz * (half - 0.15f)), new Vector3(0.5f, 0.4f, 0.5f), 0.035f, Swatch.ConcreteDark);
                        }
                        f.Solid(new Vector3(sx * (half - 0.15f), platform * 0.5f, sz * (half - 0.15f)), new Vector3(0.26f, platform, 0.26f));
                    }
                }
                for (int face = 0; face < 4; face++)
                {
                    Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                    Vector3 a = turn * new Vector3(-(half - 0.15f), 0.5f, half - 0.15f);
                    Vector3 c = turn * new Vector3(half - 0.15f, platform - 0.5f, half - 0.15f);
                    f.Bar(a, c, 0.1f, 0.13f, 0.014f, wood);
                    f.Bar(turn * new Vector3(half - 0.15f, 0.5f, half - 0.26f), turn * new Vector3(-(half - 0.15f), platform - 0.5f, half - 0.26f), 0.09f, 0.12f, 0.014f, PoiTones.Light(wood));
                    f.Block(turn * new Vector3(0f, platform - 0.32f, half - 0.15f), turn, new Vector3(half * 2f - 0.3f, 0.18f, 0.1f), 0.016f, wood);
                }
                using (b.Role(PartRole.Floor))
                {
                    using (f.Piece(Swatch.PlankDark))
                    {
                        for (int i = 0; i < 10; i++) f.Block(new Vector3((i - 4.5f) * 0.32f, platform - 0.1f, 0f), new Vector3(0.314f, 0.2f, half * 2f), 0.014f, i % 3 == 0 ? Swatch.WoodLight : Swatch.PlankDark);
                    }
                }
                f.Solid(new Vector3(0f, platform - 0.1f, 0f), new Vector3(half * 2f, 0.2f, half * 2f));
                for (int face = 0; face < 4; face++)
                {
                    Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                    bool opening = face * 90f == Mathf.Repeat(stairSide, 360f);
                    float length = half * 2f - 0.3f;
                    if (opening)
                    {
                        Vector3 piece = turn * new Vector3(half - 0.05f, platform + 0.5f, 0.45f);
                        Parapet(f, piece, turn, length - 1.3f, wood);
                        f.Solid(piece, turn, new Vector3(0.1f, 1f, length - 1.3f));
                        continue;
                    }
                    Vector3 middle = turn * new Vector3(half - 0.05f, platform + 0.5f, 0f);
                    Parapet(f, middle, turn, length, wood);
                    f.Solid(middle, turn, new Vector3(0.1f, 1f, length));
                }
                using (b.Role(PartRole.Roof))
                {
                    f.Canopy(new Vector3(0f, platform + 2.68f, 0f), 4, half * 1.62f, 0.12f, 1.1f, 0.2f, 4, roof, PoiTones.Dark(roof), wood);
                    f.Lathe(new Vector3(0f, platform + 3.76f, 0f), 7, stackalloc Spin[] { new Spin(0.14f, 0f, wood), new Spin(0.12f, 0.1f, wood), new Spin(0.03f, 0.14f, Swatch.MetalDark), new Spin(0.02f, 0.6f, Swatch.MetalDark), new Spin(0f, 0.62f, Swatch.ClothRed) });
                    if (snow)
                    {
                        using (b.Role(PartRole.Decor)) f.Frustum(new Vector3(0f, platform + 2.78f, 0f), half * 1.5f, 0.5f, 0.82f, 4, Swatch.Snow);
                    }
                }
                using (b.Role(PartRole.Decor))
                {
                    Quaternion look = Quaternion.Euler(0f, stairSide + 180f, 0f);
                    Searchlight(f.Sub(look * new Vector3(half - 0.42f, platform + 1f, half - 0.05f), look * PoiShapes.Yaw(24f)));
                }
                if (crate) b.Crate(f.At(new Vector3(-0.4f, platform, -0.5f)), yaw, true);
                Quaternion stair = Quaternion.Euler(0f, stairSide, 0f);
                const float run = 5.2f;
                Vector3 foot = stair * new Vector3(half + run, 0f, -0.84f);
                using (b.Group("Escada", PartRole.Structure, true))
                {
                    Vector3 bottomLocal = f.At(foot);
                    float ground = b.GroundAt(bottomLocal.x, bottomLocal.z);
                    float rise = lowest + platform - ground;
                    Stairs(b, new Vector3(bottomLocal.x, ground, bottomLocal.z), yaw + stairSide - 90f, 0.84f, rise, run, wood, true);
                }
            }
            b.Obstacle(f.origin, half);
            b.MarkRound(f.origin, 1.8f, roof);
        }

        public static void LookoutTower(PoiBuild b, Vector3 position, float yaw, float height, Swatch wood, Swatch roof)
        {
            const float half = 2.6f;
            const float w = 0.95f;
            float lowest = PoiProps.Lowest(b, position, yaw, half + 0.3f, half + 0.3f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            int flights = Mathf.Max(2, Mathf.RoundToInt(height / 2.4f));
            float rise = height / flights;
            float deck = flights * rise;
            float inner = half - 0.16f;
            bool snow = b.biome == Biome.Tundra;
            using (b.Group("Mirante", PartRole.Structure))
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        using (b.Role(PartRole.Embedded)) f.Stand(new Vector3(sx * half, -0.4f, sz * half), new Vector3(0.29f, deck + 3.0f, 0.29f), 0.03f, wood);
                        f.Solid(new Vector3(sx * half, deck * 0.5f, sz * half), new Vector3(0.3f, deck, 0.3f));
                        using (b.Role(PartRole.Embedded)) f.Block(new Vector3(sx * half, 0.05f, sz * half), new Vector3(0.6f, 0.5f, 0.6f), 0.045f, Swatch.ConcreteDark);
                    }
                }
                for (int level = 0; level < flights; level++)
                {
                    float y0 = level * rise + 0.25f;
                    float y1 = (level + 1) * rise - 0.25f;
                    for (int face = 0; face < 4; face++)
                    {
                        Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                        bool flip = (level + face) % 2 == 0;
                        Vector3 a = turn * new Vector3(flip ? -half : half, y0, half + 0.18f);
                        Vector3 c = turn * new Vector3(flip ? half : -half, y1, half + 0.18f);
                        f.Bar(a, c, 0.1f, 0.15f, 0.016f, level % 2 == 0 ? wood : PoiTones.Light(wood));
                    }
                }
                for (int level = 0; level < flights; level++)
                {
                    int face = level % 4;
                    Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                    float y = level * rise;
                    float run = inner * 2f - w * 2f;
                    Vector3 start = f.At(turn * new Vector3(-inner + w, 0f, inner - w * 0.5f));
                    Stairs(b, new Vector3(start.x, f.origin.y + y, start.z), yaw + face * 90f + 90f, w - 0.06f, rise, run, Swatch.PlankDark, false);
                    if (level == flights - 1) continue;
                    Vector3 landing = turn * new Vector3(inner - w * 0.5f, y + rise - 0.06f, inner - w * 0.5f);
                    using (b.Role(PartRole.Floor)) f.Block(landing, new Vector3(w, 0.12f, w), 0.018f, Swatch.PlankLight);
                    f.Solid(landing, new Vector3(w, 0.12f, w));
                }
                int last = (flights - 1) % 4;
                Quaternion lastTurn = Quaternion.Euler(0f, last * 90f, 0f);
                float edge = half + 0.18f;
                float holeZ = inner - w;
                DeckPiece(b, f, lastTurn, new Vector4(-edge, edge, -edge, holeZ), deck);
                DeckPiece(b, f, lastTurn, new Vector4(inner - w, edge, holeZ, edge), deck);
                DeckPiece(b, f, lastTurn, new Vector4(-edge, -inner + w, holeZ, edge), deck);
                DeckPiece(b, f, lastTurn, new Vector4(-inner + w, inner - w, inner, edge), deck);
                Vector3 guard = lastTurn * new Vector3(0f, deck + 0.5f, holeZ - 0.04f);
                f.Block(guard + Vector3.up * 0.45f, lastTurn, new Vector3(inner * 2f - w * 2f + 0.1f, 0.075f, 0.09f), 0.02f, wood);
                for (int k = 0; k < 3; k++) f.Block(lastTurn * new Vector3(-inner + w + k * (inner - w), deck + 0.47f, holeZ - 0.04f), lastTurn, new Vector3(0.075f, 0.94f, 0.075f), 0.014f, wood);
                f.Solid(guard, lastTurn, new Vector3(inner * 2f - w * 2f, 1f, 0.1f));
                for (int face = 0; face < 4; face++)
                {
                    Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                    Vector3 rail = turn * new Vector3(0f, deck + 0.95f, half + 0.1f);
                    using (f.Sub(rail, turn).Piece(wood))
                    {
                        f.Block(rail + Vector3.up * 0.01f, turn, new Vector3(half * 2f - 0.28f, 0.075f, 0.13f), 0.022f, wood);
                        f.Block(rail + Vector3.down * 0.79f, turn, new Vector3(half * 2f - 0.28f, 0.07f, 0.06f), 0.014f, PoiTones.Light(wood));
                        for (int k = 1; k < 14; k++) f.Box(turn * new Vector3(-half + k * half * 2f / 14f, deck + 0.53f, half + 0.1f), turn, new Vector3(0.05f, 0.76f, 0.045f), k % 2 == 0 ? wood : PoiTones.Light(wood));
                    }
                    f.Solid(turn * new Vector3(0f, deck + 0.5f, half + 0.1f), turn, new Vector3(half * 2f, 1f, 0.12f));
                }
                using (b.Role(PartRole.Roof))
                {
                    for (int face = 0; face < 4; face++) f.Block(Quaternion.Euler(0f, face * 90f, 0f) * new Vector3(0f, deck + 2.46f, half), Quaternion.Euler(0f, face * 90f, 0f), new Vector3(half * 2f + 0.5f, 0.2f, 0.16f), 0.022f, wood);
                    f.Canopy(new Vector3(0f, deck + 2.54f, 0f), 4, (half + 0.45f) * 1.414f, 0.14f, 1.6f, 0.16f, 6, roof, PoiTones.Dark(roof), wood);
                    f.Lathe(new Vector3(0f, deck + 4.1f, 0f), 7, stackalloc Spin[] { new Spin(0.18f, 0f, wood), new Spin(0.14f, 0.12f, wood), new Spin(0.035f, 0.16f, Swatch.MetalDark), new Spin(0.1f, 0.3f, Swatch.Brass), new Spin(0.1f, 0.38f, Swatch.Gold), new Spin(0.02f, 0.46f, Swatch.MetalDark), new Spin(0.015f, 0.9f, Swatch.MetalDark), new Spin(0f, 0.92f, Swatch.MetalDark) });
                    if (snow)
                    {
                        using (b.Role(PartRole.Decor)) f.Frustum(new Vector3(0f, deck + 2.64f, 0f), (half + 0.35f) * 1.414f, 0.6f, 1.2f, 4, Swatch.Snow);
                    }
                }
                f.Lathe(new Vector3(0f, deck + 2.28f, 0f), 8, stackalloc Spin[] { new Spin(0.12f, 0f, Swatch.MetalDark), new Spin(0.24f, 0f, Swatch.MetalDark), new Spin(0.1f, 0.1f, Swatch.MetalPlateDark), new Spin(0.02f, 0.13f, Swatch.MetalDark), new Spin(0.02f, 0.3f, Swatch.MetalDark) });
                using (b.Role(PartRole.Decor)) Spyglass(f.Sub(new Vector3(half - 0.4f, deck, half - 0.4f), PoiShapes.Yaw(45f)));
                f.Glow(new Vector3(0f, deck + 2.2f, 0f), new Vector3(0.28f, 0.16f, 0.28f), Swatch.Flash);
            }
            b.ObstacleBox(f.origin, half * 2f, half * 2f);
            b.Mark(f.origin, half * 2f + 0.6f, half * 2f + 0.6f, yaw, roof);
        }

        static void Parapet(ItemFrame f, Vector3 middle, Quaternion turn, float length, Swatch wood)
        {
            Swatch light = PoiTones.Light(wood);
            using (f.Sub(middle, turn).Piece(wood))
            {
                for (int k = 0; k < 4; k++) f.Block(middle + turn * new Vector3(0.012f * (k & 1), -0.37f + k * 0.245f, 0f), turn, new Vector3(0.07f, 0.232f, length), 0.014f, k % 2 == 0 ? wood : light);
                f.Block(middle + turn * new Vector3(0f, 0.505f, 0f), turn, new Vector3(0.17f, 0.06f, length), 0.016f, light);
                int posts = Mathf.Max(2, Mathf.RoundToInt(length / 0.9f) + 1);
                for (int k = 0; k < posts; k++) f.Block(middle + turn * new Vector3(-0.06f, -0.01f, (k / (posts - 1f) - 0.5f) * (length - 0.12f)), turn, new Vector3(0.07f, 0.98f, 0.1f), 0.012f, wood);
            }
        }

        static void Searchlight(ItemFrame f)
        {
            using (f.Piece(Swatch.MetalPlateDark))
            {
                f.Lathe(Vector3.zero, 8, stackalloc Spin[] { new Spin(0.1f, 0f, Swatch.MetalDark), new Spin(0.1f, 0.04f, Swatch.MetalPlateDark), new Spin(0.035f, 0.06f, Swatch.MetalDark), new Spin(0.035f, 0.16f, Swatch.MetalPlate) });
                f.Pipe(0.018f, 5, Swatch.MetalPlateDark, false, stackalloc Vector3[] { V(-0.17f, 0.38f, 0f), V(-0.17f, 0.2f, 0f), V(0f, 0.15f, 0f), V(0.17f, 0.2f, 0f), V(0.17f, 0.38f, 0f) });
                f.Lathe(V(0f, 0.38f, -0.14f), PoiShapes.Pitch(96f), 12, stackalloc Spin[] { new Spin(0f, 0f, Swatch.MetalDark), new Spin(0.07f, 0f, Swatch.MetalDark), new Spin(0.12f, 0.06f, Swatch.ClothOlive), new Spin(0.15f, 0.14f, Swatch.ClothOlive), new Spin(0.16f, 0.3f, Swatch.ClothOlive), new Spin(0.18f, 0.31f, Swatch.MetalPlate), new Spin(0.18f, 0.35f, Swatch.MetalPlate), new Spin(0.15f, 0.35f, Swatch.MetalPlateDark), new Spin(0.14f, 0.32f, Swatch.Flash), new Spin(0f, 0.34f, Swatch.White) });
            }
        }

        static void Spyglass(ItemFrame f)
        {
            using (f.Piece(Swatch.Brass))
            {
                for (int i = 0; i < 3; i++) f.Leg(PoiShapes.Yaw(i * 120f + 60f) * V(0f, 0f, 0.24f), V(0f, 1.02f, 0f), 0.026f, 0.034f, Swatch.WoodDark);
                f.Drum(V(0f, 0.98f, 0f), 0.045f, 0.1f, 7, 0.01f, Swatch.BrassDark);
                f.Lathe(V(0f, 1.12f, -0.28f), PoiShapes.Pitch(96f), 9, stackalloc Spin[] { new Spin(0f, 0f, Swatch.Black), new Spin(0.03f, 0f, Swatch.BrassDark), new Spin(0.03f, 0.05f, Swatch.BrassDark), new Spin(0.036f, 0.06f, Swatch.Brass), new Spin(0.036f, 0.26f, Swatch.Brass), new Spin(0.05f, 0.27f, Swatch.Gold), new Spin(0.05f, 0.31f, Swatch.Gold), new Spin(0.047f, 0.32f, Swatch.Leather), new Spin(0.05f, 0.56f, Swatch.Leather), new Spin(0.064f, 0.57f, Swatch.Gold), new Spin(0.066f, 0.63f, Swatch.Gold), new Spin(0.05f, 0.63f, Swatch.BrassDark), new Spin(0f, 0.61f, Swatch.IceDark) });
            }
        }

        static void Pile(PoiBuild b, Vector3 foot, float height, float deck, int seed)
        {
            var f = new ItemFrame(b, foot, 0f);
            f.Staves(Vector3.zero, Quaternion.Euler(0f, seed * 37f, 0f), 8, Swatch.WoodDark, Swatch.BarkLight, stackalloc Spin[] { new Spin(0.14f, 0f, Swatch.RootDark), new Spin(0.135f, height * 0.5f, Swatch.WoodDark), new Spin(0.13f, height - 0.03f, Swatch.WoodDark), new Spin(0.1f, height, Swatch.LogEnd), new Spin(0.05f, height + 0.004f, Swatch.LogLight), new Spin(0f, height + 0.006f, Swatch.LogEnd) });
            if (deck <= 0f) return;
            for (int k = 0; k < 3; k++) f.Lathe(new Vector3(0f, deck + 0.2f + k * 0.05f, 0f), 8, stackalloc Spin[] { new Spin(0.13f, 0f, Swatch.AdobeDark), new Spin(0.155f, 0.012f, Swatch.Rope), new Spin(0.155f, 0.038f, Swatch.Rope), new Spin(0.13f, 0.05f, Swatch.AdobeDark) });
        }

        static void DockGear(ItemFrame f, float width, float length)
        {
            Vector3 coil = V(-width * 0.3f, 0f, length - 0.7f);
            using (f.Sub(coil).Round(Swatch.Rope))
            {
                for (int k = 0; k < 3; k++) f.Staves(coil + V(0f, k * 0.045f, 0f), Quaternion.Euler(0f, k * 20f, 0f), 12, Swatch.Rope, Swatch.AdobeDark, stackalloc Spin[] { new Spin(0.13f, 0.01f, Swatch.HayDark), new Spin(0.24f - k * 0.015f, 0f, Swatch.HayDark), new Spin(0.26f - k * 0.015f, 0.024f, Swatch.Rope), new Spin(0.24f - k * 0.015f, 0.048f, Swatch.Rope), new Spin(0.14f, 0.048f, Swatch.Rope), new Spin(0.12f, 0.02f, Swatch.HayDark) });
                f.Pipe(0.022f, 5, Swatch.Rope, true, stackalloc Vector3[] { coil + V(0.24f, 0.03f, 0f), coil + V(0.4f, 0.024f, 0.14f), coil + V(0.5f, 0.024f, 0.34f), coil + V(0.44f, 0.03f, 0.5f) });
            }
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 cleat = V(side * (width * 0.5f - 0.24f), 0f, length - 1.5f);
                using (f.Sub(cleat).Piece(Swatch.MetalDark))
                {
                    f.Block(cleat + V(0f, 0.015f, 0f), V(0.12f, 0.03f, 0.26f), 0.01f, Swatch.MetalPlateDark);
                    for (int k = -1; k <= 1; k += 2) f.Leg(cleat + V(0f, 0.02f, k * 0.06f), cleat + V(0f, 0.1f, k * 0.05f), 0.045f, 0.035f, Swatch.MetalDark);
                    f.Pipe(0.024f, 6, Swatch.MetalDark, true, stackalloc Vector3[] { cleat + V(0f, 0.125f, -0.19f), cleat + V(0f, 0.105f, 0f), cleat + V(0f, 0.125f, 0.19f) });
                }
            }
            PoiProps.Bucket(f, V(width * 0.28f, 0f, length - 2.3f), 1.1f);
            PoiProps.Lantern(f, V(width * 0.36f, 0f, length - 0.42f));
        }

        static void DeckPiece(PoiBuild b, ItemFrame f, Quaternion turn, Vector4 area, float deck)
        {
            if (area.y - area.x < 0.05f || area.w - area.z < 0.05f) return;
            Vector3 center = turn * new Vector3((area.x + area.y) * 0.5f, deck - 0.08f, (area.z + area.w) * 0.5f);
            using (b.Role(PartRole.Floor))
            {
                using (f.Sub(center, turn).Piece(Swatch.PlankDark))
                {
                    float width = area.y - area.x;
                    int planks = Mathf.Max(1, Mathf.RoundToInt(width / 0.26f));
                    for (int i = 0; i < planks; i++) f.Block(center + turn * new Vector3(((i + 0.5f) / planks - 0.5f) * width, 0f, 0f), turn, new Vector3(width / planks - 0.008f, 0.16f, area.w - area.z), 0.012f, i % 3 == 0 ? Swatch.WoodLight : Swatch.PlankDark);
                }
            }
            f.Solid(center, turn, new Vector3(area.y - area.x, 0.16f, area.w - area.z));
        }

        public static void Dock(PoiBuild b, Vector3 start, float yaw, float length, float width)
        {
            Quaternion heading = Quaternion.Euler(0f, yaw, 0f);
            float sea = b.seaAt;
            float land = b.GroundAt(start.x, start.z);
            float deck = Mathf.Max(land + 0.12f, sea + 0.85f);
            var f = new ItemFrame(b, new Vector3(start.x, deck, start.z), yaw);
            using (b.Group("Pier", PartRole.Structure))
            {
                int planks = Mathf.Max(2, Mathf.FloorToInt(length / 0.3f));
                float pitch = length / planks;
                using (b.Role(PartRole.Floor))
                {
                    for (int i = 0; i < planks; i++)
                    {
                        float z = (i + 0.5f) * pitch;
                        f.Block(new Vector3(0f, -0.04f, z), new Vector3(width + (i % 5 == 2 ? 0.08f : 0f), 0.08f, pitch - 0.03f), 0.012f, i % 3 == 1 ? Swatch.PlankDark : i % 4 == 0 ? Swatch.WoodLight : Swatch.PlankLight);
                    }
                }
                using (b.Role(PartRole.Embedded))
                {
                    for (int side = -1; side <= 1; side += 2) f.Block(new Vector3(side * (width * 0.5f - 0.12f), -0.18f, length * 0.5f), new Vector3(0.14f, 0.2f, length), 0.02f, Swatch.WoodDark);
                }
                int pairs = Mathf.Max(2, Mathf.CeilToInt(length / 2.2f) + 1);
                for (int i = 0; i < pairs; i++)
                {
                    float z = Mathf.Lerp(0.2f, length - 0.15f, i / (float)(pairs - 1));
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Vector3 local = new Vector3(side * (width * 0.5f + 0.02f), 0f, z);
                        Vector3 point = f.At(local);
                        float bottom = b.GroundAt(point.x, point.z) - 0.4f;
                        float topY = i == pairs - 1 || i % 2 == 0 ? deck + 0.55f : deck - 0.09f;
                        using (b.Role(PartRole.Embedded)) Pile(b, new Vector3(point.x, bottom, point.z), topY - bottom, topY > deck ? deck - bottom : 0f, i * 5 + side);
                        if (topY > deck && i > 0 && i < pairs - 1) PoiProps.Tire(f, local + new Vector3(side * 0.16f, -0.42f, 0f), PoiShapes.Yaw(side * 90f) * PoiShapes.toFront, 0.3f, 0.16f);
                    }
                    Vector3 brace = f.At(new Vector3(0f, -0.38f, z));
                    using (b.Role(PartRole.Embedded)) new ItemFrame(b, brace, heading).Block(Vector3.zero, new Vector3(width + 0.2f, 0.14f, 0.1f), 0.014f, Swatch.WoodDark);
                }
                b.CollideRotated(f.At(new Vector3(0f, -0.15f, length * 0.5f)), heading, new Vector3(width, 0.3f, length));
                Vector3 ladder = f.At(new Vector3(width * 0.25f, 0f, length + 0.02f));
                float ladderBottom = Mathf.Max(b.GroundAt(ladder.x, ladder.z), sea - 0.8f);
                for (int side = -1; side <= 1; side += 2) b.Box(new Vector3(ladder.x, (deck + 0.5f + ladderBottom) * 0.5f, ladder.z) + heading * new Vector3(side * 0.22f, 0f, 0f), heading, new Vector3(0.05f, deck + 0.5f - ladderBottom, 0.05f), Swatch.MetalDark);
                for (float y = ladderBottom + 0.3f; y < deck; y += 0.3f) b.Box(new Vector3(ladder.x, y, ladder.z), heading, new Vector3(0.44f, 0.04f, 0.04f), Swatch.MetalDark);
            }
            using (b.Group("Corda", PartRole.Decor)) DockGear(f, width, length);
            b.Mark(f.origin + heading * new Vector3(0f, 0f, length * 0.5f), width, length, yaw - b.yaw, Swatch.PlankLight);
        }

        public static void Helipad(PoiBuild b, Vector3 center, float yaw, float size)
        {
            float lowest = PoiProps.Lowest(b, center, yaw, size * 0.5f, size * 0.5f);
            float highest = PoiProps.Highest(b, center, yaw, size * 0.5f, size * 0.5f);
            var f = new ItemFrame(b, new Vector3(center.x, highest + 0.1f, center.z), yaw);
            int cells = 15;
            float cell = size / cells;
            using (b.Group("Heliponto", PartRole.Floor))
            {
                using (f.Piece(Swatch.Concrete))
                {
                    f.Faces(new Vector3(0f, -(highest + 0.1f - lowest + 0.25f) * 0.5f, 0f), new Vector3(size, highest + 0.1f - lowest + 0.25f, size), Swatch.ConcreteDark, PoiBuild.faceAll & ~PoiBuild.faceTop & ~PoiBuild.faceBottom);
                    for (int j = 0; j < cells; j++)
                    {
                        int run = 0;
                        Swatch current = Paint(0, j, cells);
                        for (int i = 0; i <= cells; i++)
                        {
                            Swatch swatch = i < cells ? Paint(i, j, cells) : (Swatch)(-1);
                            if (i < cells && swatch == current)
                            {
                                run++;
                                continue;
                            }
                            float x = -size * 0.5f + (i - run * 0.5f) * cell;
                            f.Faces(new Vector3(x, -0.05f, -size * 0.5f + (j + 0.5f) * cell), new Vector3(run * cell, 0.1f, cell), current, PoiBuild.faceTop);
                            current = swatch;
                            run = 1;
                        }
                    }
                    const int arcs = 28;
                    float outer = size * 0.385f;
                    for (int i = 0; i < arcs; i++)
                    {
                        if (i % 7 != 6) f.Arc(Vector3.zero, i * 360f / arcs, (i + 1) * 360f / arcs, outer - 0.17f, outer, 0f, 0.0055f, 0f, Swatch.White);
                    }
                }
                f.Solid(new Vector3(0f, -(highest + 0.1f - lowest + 0.25f) * 0.5f, 0f), new Vector3(size, highest + 0.1f - lowest + 0.25f, size));
                HelipadLights(f, size);
            }
            PoiVehicles.Pad(b, f.origin, yaw);
            b.Mark(f.origin, size, size, yaw - b.yaw, Swatch.ConcreteDark);
        }

        static void HelipadLights(ItemFrame f, float size)
        {
            using (f.b.Role(PartRole.Decor))
            {
                for (int k = 0; k < 4; k++)
                {
                    Quaternion turn = PoiShapes.Yaw(k * 90f);
                    for (int side = -1; side <= 1; side++)
                    {
                        Vector3 spot = turn * V(side * (size * 0.5f - 0.3f), 0f, size * 0.5f - 0.3f);
                        if (side == 1) continue;
                        using (f.Sub(spot).Round(Swatch.MetalDark))
                        {
                            f.Lathe(spot, 9, stackalloc Spin[] { new Spin(0.15f, 0f, Swatch.MetalDark), new Spin(0.14f, 0.035f, Swatch.MetalPlateDark), new Spin(0.085f, 0.045f, Swatch.MetalPlate), new Spin(0.08f, 0.09f, side == 0 ? Swatch.ClothRed : Swatch.LeafLight), new Spin(0.05f, 0.12f, side == 0 ? Swatch.MushroomRed : Swatch.PlasterMint), new Spin(0f, 0.125f, side == 0 ? Swatch.MushroomRed : Swatch.PlasterMint) });
                            for (int i = 0; i < 3; i++) f.Pipe(0.008f, 3, Swatch.MetalDark, false, stackalloc Vector3[] { spot + PoiShapes.Yaw(i * 60f) * V(0f, 0.04f, 0.1f), spot + V(0f, 0.145f, 0f), spot + PoiShapes.Yaw(i * 60f) * V(0f, 0.04f, -0.1f) });
                        }
                    }
                }
            }
        }

        static Swatch Paint(int i, int j, int cells)
        {
            int edge = Mathf.Min(Mathf.Min(i, j), Mathf.Min(cells - 1 - i, cells - 1 - j));
            if (edge == 0) return Swatch.ClothYellow;
            int c = cells / 2;
            bool bar = (i == c - 3 || i == c + 3) && j >= c - 3 && j <= c + 3;
            bool cross = j == c && i >= c - 3 && i <= c + 3;
            return bar || cross ? Swatch.White : Swatch.Concrete;
        }

        static void ShedFrame(ItemFrame f, float width, float depth, float height, float ridge, int columns)
        {
            const Swatch wood = Swatch.WoodDark;
            float reach = depth * 0.5f - 0.15f;
            float slope = (ridge - height) / (depth * 0.5f);
            using (f.Sub(V(0f, ridge - 0.12f, 0f)).Piece(wood)) f.Block(V(0f, ridge - 0.12f, 0f), V(width, 0.16f, 0.12f), 0.018f, wood);
            for (int i = 0; i < columns; i++)
            {
                float x = Mathf.Lerp(-width * 0.5f + 0.15f, width * 0.5f - 0.15f, i / (columns - 1f));
                using (f.Sub(V(x, height, 0f)).Piece(wood))
                {
                    f.Block(V(x, height - 0.07f, 0f), V(0.13f, 0.15f, reach * 2f), 0.018f, wood);
                    f.Block(V(x, (height + ridge) * 0.5f - 0.08f, 0f), V(0.12f, ridge - height - 0.1f, 0.12f), 0.016f, wood);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Bar(V(x, height + 0.15f * slope - 0.075f, side * reach), V(x, ridge - 0.075f, 0f), 0.11f, 0.13f, 0.016f, wood);
                        f.Bar(V(x, height, side * 0.05f), V(x, height + reach * 0.5f * slope - 0.1f, side * reach * 0.5f), 0.08f, 0.09f, 0.012f, Swatch.BarkLight);
                    }
                }
                for (int side = -1; side <= 1; side += 2)
                {
                    using (f.Sub(V(x, height - 0.5f, side * reach)).Piece(Swatch.BarkLight))
                    {
                        f.Bar(V(x, height - 0.82f, side * (reach - 0.06f)), V(x, height - 0.1f, side * (reach - 0.78f)), 0.09f, 0.11f, 0.014f, Swatch.BarkLight);
                        for (int way = -1; way <= 1; way += 2)
                        {
                            if (i == 0 && way < 0 || i == columns - 1 && way > 0) continue;
                            f.Bar(V(x + way * 0.06f, height - 0.82f, side * reach), V(x + way * 0.78f, height - 0.14f, side * reach), 0.11f, 0.09f, 0.014f, Swatch.BarkLight);
                        }
                    }
                }
            }
            int rafters = Mathf.Max(2, Mathf.RoundToInt(width / 0.9f));
            using (f.Sub(V(0f, ridge, 0f)).Piece(wood))
            {
                for (int i = 0; i < rafters; i++)
                {
                    float x = (i + 0.5f - rafters * 0.5f) * width / rafters;
                    for (int side = -1; side <= 1; side += 2) f.Bar(V(x, height + 0.15f * slope - 0.05f, side * reach), V(x, ridge - 0.05f, 0f), 0.07f, 0.08f, 0.01f, wood);
                }
            }
        }

        public static void OpenShed(
            PoiBuild b,
            Vector3 center,
            float yaw,
            float width,
            float depth,
            float height,
            BuildingStyle style)
        {
            float lowest = PoiProps.Lowest(b, center, yaw, width * 0.5f, depth * 0.5f);
            float highest = PoiProps.Highest(b, center, yaw, width * 0.5f, depth * 0.5f);
            var f = new ItemFrame(b, new Vector3(center.x, highest, center.z), yaw);
            using (b.Group("Galpao", PartRole.Structure))
            {
                int columns = Mathf.Max(2, Mathf.RoundToInt(width / 3f) + 1);
                for (int i = 0; i < columns; i++)
                {
                    float x = Mathf.Lerp(-width * 0.5f + 0.15f, width * 0.5f - 0.15f, i / (float)(columns - 1));
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Vector3 post = new Vector3(x, 0f, side * (depth * 0.5f - 0.15f));
                        float drop = highest - lowest + 0.2f;
                        using (b.Role(PartRole.Embedded))
                        {
                            f.Stand(post + Vector3.down * drop, Quaternion.identity, new Vector3(0.22f, height + drop, 0.22f), 0.024f, Swatch.WoodDark, Swatch.BarkLight);
                            Vector3 foot = f.At(post);
                            float ground = b.GroundAt(foot.x, foot.z) - f.origin.y;
                            f.Block(post + Vector3.up * (ground + 0.06f), new Vector3(0.38f, 0.32f, 0.38f), 0.04f, Swatch.StoneBlock);
                        }
                        f.Solid(post + Vector3.up * height * 0.5f, new Vector3(0.24f, height, 0.24f));
                    }
                }
                for (int side = -1; side <= 1; side += 2) f.Block(new Vector3(0f, height - 0.09f, side * (depth * 0.5f - 0.15f)), new Vector3(width, 0.18f, 0.18f), 0.02f, Swatch.WoodDark);
                var roof = new RoofSpec { center = Vector3.zero, ridge = Vector3.right, length = width, span = depth, eaveY = height, pitch = style.pitch > 1f ? style.pitch : 24f, overhang = 0.4f, gableOverhang = 0.3f, thickness = 0.14f, wallThickness = 0.18f, kind = RoofKind.Gable, snow = style.snow, plates = false };
                var roofStyle = style;
                if (style.roofKind == RoofKind.Flat)
                {
                    roofStyle.roof = Swatch.MetalPlate;
                    roofStyle.roofAlt = Swatch.MetalPlateDark;
                    roofStyle.roofEdge = Swatch.WoodDark;
                    roofStyle.soffit = Swatch.WoodLight;
                    roof.pitch = 14f;
                }
                Vector3 previousOrigin = b.origin;
                float previousYaw = b.yaw;
                b.Frame(b.World(f.origin), previousYaw + yaw);
                PoiRoofs.Build(b, roof, roofStyle);
                RoofInfo info = PoiRoofs.Measure(roof);
                ShedFrame(new ItemFrame(b, Vector3.zero, 0f), width, depth, height, info.ridgeY, columns);
                b.Frame(previousOrigin, previousYaw);
            }
            b.ObstacleBox(f.origin, width, depth);
            b.Mark(f.origin, width + 0.6f, depth + 0.8f, yaw, style.roof);
        }
    }
}
