using UnityEngine;

namespace Ilhado
{
    public static class PoiStructures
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
                for (int i = 0; i < steps; i++) f.Box(new Vector3(0f, stepRise * (i + 1) - 0.03f, stepRun * (i + 0.5f)), new Vector3(width, 0.06f, stepRun - 0.01f), swatch);
            }
            float angle = Mathf.Atan2(rise, run) * Mathf.Rad2Deg;
            float length = Mathf.Sqrt(run * run + rise * rise);
            for (int side = -1; side <= 1; side += 2)
            {
                using (b.Role(PartRole.Embedded)) f.Box(new Vector3(side * (width * 0.5f + 0.04f), rise * 0.5f - 0.06f, run * 0.5f), Quaternion.Euler(-angle, 0f, 0f), new Vector3(0.08f, 0.26f, length + 0.1f), PoiStyles.Darker(swatch) == swatch ? Swatch.WoodDark : PoiStyles.Darker(swatch));
                if (!rails) continue;
                float railX = side * (width * 0.5f + 0.105f);
                f.Box(new Vector3(railX, rise * 0.5f + 0.9f, run * 0.5f), Quaternion.Euler(-angle, 0f, 0f), new Vector3(0.05f, 0.06f, length), swatch);
                for (int k = 0; k <= 2; k++)
                {
                    float t = k / 2f;
                    f.Box(new Vector3(railX, rise * t + 0.45f, run * t), new Vector3(0.05f, 0.9f, 0.05f), swatch);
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
                        using (b.Role(PartRole.Embedded)) f.Box(new Vector3(sx * (half - 0.15f), (platform + 2.64f - 0.3f) * 0.5f, sz * (half - 0.15f)), new Vector3(0.24f, platform + 2.94f, 0.24f), wood);
                        f.Solid(new Vector3(sx * (half - 0.15f), platform * 0.5f, sz * (half - 0.15f)), new Vector3(0.26f, platform, 0.26f));
                    }
                }
                for (int face = 0; face < 4; face++)
                {
                    Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                    Vector3 a = turn * new Vector3(-(half - 0.15f), 0.5f, half - 0.15f);
                    Vector3 c = turn * new Vector3(half - 0.15f, platform - 0.5f, half - 0.15f);
                    b.Beam(f.At(a), f.At(c), 0.1f, 0.12f, wood);
                }
                using (b.Role(PartRole.Floor)) f.Box(new Vector3(0f, platform - 0.1f, 0f), new Vector3(half * 2f, 0.2f, half * 2f), Swatch.PlankDark);
                f.Solid(new Vector3(0f, platform - 0.1f, 0f), new Vector3(half * 2f, 0.2f, half * 2f));
                for (int face = 0; face < 4; face++)
                {
                    Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                    bool opening = face * 90f == Mathf.Repeat(stairSide, 360f);
                    float length = half * 2f - 0.3f;
                    if (opening)
                    {
                        Vector3 piece = turn * new Vector3(half - 0.05f, platform + 0.5f, 0.45f);
                        f.Box(piece, turn, new Vector3(0.1f, 1f, length - 1.3f), wood);
                        f.Solid(piece, turn, new Vector3(0.1f, 1f, length - 1.3f));
                        continue;
                    }
                    Vector3 middle = turn * new Vector3(half - 0.05f, platform + 0.5f, 0f);
                    f.Box(middle, turn, new Vector3(0.1f, 1f, length), wood);
                    f.Solid(middle, turn, new Vector3(0.1f, 1f, length));
                }
                using (b.Role(PartRole.Roof))
                {
                    f.Frustum(new Vector3(0f, platform + 2.7f, 0f), half * 1.62f, 0.2f, 1.1f, 4, roof);
                    if (snow)
                    {
                        using (b.Role(PartRole.Decor)) f.Frustum(new Vector3(0f, platform + 2.78f, 0f), half * 1.5f, 0.5f, 0.82f, 4, Swatch.Snow);
                    }
                    f.Box(new Vector3(0f, platform + 2.66f, 0f), new Vector3(half * 2.1f, 0.08f, half * 2.1f), roof);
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
                        using (b.Role(PartRole.Embedded)) f.Box(new Vector3(sx * half, (deck + 2.6f) * 0.5f - 0.2f, sz * half), new Vector3(0.28f, deck + 3.0f, 0.28f), wood);
                        f.Solid(new Vector3(sx * half, deck * 0.5f, sz * half), new Vector3(0.3f, deck, 0.3f));
                        using (b.Role(PartRole.Embedded)) f.Box(new Vector3(sx * half, 0.05f, sz * half), new Vector3(0.6f, 0.5f, 0.6f), Swatch.ConcreteDark);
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
                        b.Beam(f.At(a), f.At(c), 0.1f, 0.14f, wood);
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
                    using (b.Role(PartRole.Floor)) f.Box(landing, new Vector3(w, 0.12f, w), Swatch.PlankLight);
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
                f.Box(guard + Vector3.up * 0.45f, lastTurn, new Vector3(inner * 2f - w * 2f + 0.1f, 0.06f, 0.06f), wood);
                for (int k = 0; k < 3; k++) f.Box(lastTurn * new Vector3(-inner + w + k * (inner - w), deck + 0.47f, holeZ - 0.04f), lastTurn, new Vector3(0.06f, 0.94f, 0.06f), wood);
                f.Solid(guard, lastTurn, new Vector3(inner * 2f - w * 2f, 1f, 0.1f));
                for (int face = 0; face < 4; face++)
                {
                    Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                    Vector3 rail = turn * new Vector3(0f, deck + 0.95f, half + 0.1f);
                    f.Box(rail, turn, new Vector3(half * 2f - 0.28f, 0.08f, 0.08f), wood);
                    for (int k = 1; k < 7; k++) f.Box(turn * new Vector3(-half + k * half * 2f / 7f, deck + 0.47f, half + 0.1f), turn, new Vector3(0.06f, 0.94f, 0.06f), wood);
                    f.Solid(turn * new Vector3(0f, deck + 0.5f, half + 0.1f), turn, new Vector3(half * 2f, 1f, 0.12f));
                }
                using (b.Role(PartRole.Roof))
                {
                    f.Box(new Vector3(0f, deck + 2.5f, 0f), new Vector3(half * 2f + 0.6f, 0.12f, half * 2f + 0.6f), wood);
                    f.Frustum(new Vector3(0f, deck + 2.56f, 0f), (half + 0.45f) * 1.414f, 0.2f, 1.6f, 4, roof);
                    if (snow)
                    {
                        using (b.Role(PartRole.Decor)) f.Frustum(new Vector3(0f, deck + 2.64f, 0f), (half + 0.35f) * 1.414f, 0.6f, 1.2f, 4, Swatch.Snow);
                    }
                }
                f.Box(new Vector3(0f, deck + 2.36f, 0f), new Vector3(0.05f, 0.14f, 0.05f), Swatch.MetalDark);
                f.Glow(new Vector3(0f, deck + 2.2f, 0f), new Vector3(0.28f, 0.16f, 0.28f), Swatch.Flash);
            }
            b.ObstacleBox(f.origin, half * 2f, half * 2f);
            b.Mark(f.origin, half * 2f + 0.6f, half * 2f + 0.6f, yaw, roof);
        }

        static void DeckPiece(PoiBuild b, ItemFrame f, Quaternion turn, Vector4 area, float deck)
        {
            if (area.y - area.x < 0.05f || area.w - area.z < 0.05f) return;
            Vector3 center = turn * new Vector3((area.x + area.y) * 0.5f, deck - 0.08f, (area.z + area.w) * 0.5f);
            using (b.Role(PartRole.Floor)) f.Box(center, turn, new Vector3(area.y - area.x, 0.16f, area.w - area.z), Swatch.PlankDark);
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
                        f.Box(new Vector3(0f, -0.04f, z), new Vector3(width + (i % 5 == 2 ? 0.08f : 0f), 0.08f, pitch - 0.035f), i % 3 == 1 ? Swatch.PlankDark : Swatch.PlankLight);
                    }
                }
                using (b.Role(PartRole.Embedded))
                {
                    for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * (width * 0.5f - 0.12f), -0.18f, length * 0.5f), new Vector3(0.14f, 0.2f, length), Swatch.WoodDark);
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
                        using (b.Role(PartRole.Embedded)) b.Frustum(new Vector3(point.x, bottom, point.z), 0.13f, 0.12f, topY - bottom, 7, Swatch.WoodDark);
                        if (topY > deck)
                        {
                            using (b.Role(PartRole.Embedded)) b.Frustum(new Vector3(point.x, topY, point.z), 0.13f, 0.05f, 0.08f, 7, Swatch.WoodDark);
                        }
                    }
                    Vector3 brace = f.At(new Vector3(0f, -0.38f, z));
                    using (b.Role(PartRole.Embedded)) b.Box(brace, heading, new Vector3(width + 0.2f, 0.12f, 0.1f), Swatch.WoodDark);
                }
                b.CollideRotated(f.At(new Vector3(0f, -0.15f, length * 0.5f)), heading, new Vector3(width, 0.3f, length));
                Vector3 ladder = f.At(new Vector3(width * 0.25f, 0f, length + 0.02f));
                float ladderBottom = Mathf.Max(b.GroundAt(ladder.x, ladder.z), sea - 0.8f);
                for (int side = -1; side <= 1; side += 2) b.Box(new Vector3(ladder.x, (deck + 0.5f + ladderBottom) * 0.5f, ladder.z) + heading * new Vector3(side * 0.22f, 0f, 0f), heading, new Vector3(0.05f, deck + 0.5f - ladderBottom, 0.05f), Swatch.MetalDark);
                for (float y = ladderBottom + 0.3f; y < deck; y += 0.3f) b.Box(new Vector3(ladder.x, y, ladder.z), heading, new Vector3(0.44f, 0.04f, 0.04f), Swatch.MetalDark);
            }
            using (b.Group("Corda", PartRole.Decor)) b.Frustum(f.At(new Vector3(-width * 0.3f, 0f, length - 0.7f)), 0.24f, 0.2f, 0.12f, 8, Swatch.Rope);
            b.Mark(f.origin + heading * new Vector3(0f, 0f, length * 0.5f), width, length, yaw - b.yaw, Swatch.PlankLight);
        }

        public static void FishRack(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 1.4f, 0.5f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Varal", PartRole.Prop))
            {
                for (int end = -1; end <= 1; end += 2)
                {
                    for (int lean = -1; lean <= 1; lean += 2)
                    {
                        using (b.Role(PartRole.Embedded)) f.Rod(new Vector3(end * 1.3f, -0.1f, lean * 0.45f), new Vector3(end * 1.3f, 1.86f, lean * 0.04f), 0.045f, Swatch.WoodDark);
                    }
                }
                f.Rod(new Vector3(-1.45f, 1.76f, 0f), new Vector3(1.45f, 1.76f, 0f), 0.04f, Swatch.WoodLight);
                f.Rod(new Vector3(-1.38f, 1.1f, 0.28f), new Vector3(1.38f, 1.1f, 0.28f), 0.03f, Swatch.WoodLight);
                using (b.Role(PartRole.Decor))
                {
                    for (int i = 0; i < 7; i++)
                    {
                        float x = -1.05f + i * 0.35f;
                        f.Rod(new Vector3(x, 1.72f, 0f), new Vector3(x, 1.5f, 0f), 0.008f, Swatch.Rope);
                        f.Box(new Vector3(x, 1.32f, 0f), Quaternion.Euler(0f, 0f, 90f), new Vector3(0.38f, 0.14f, 0.04f), i % 3 == 0 ? Swatch.ClothOrange : Swatch.MetalLight);
                        f.Box(new Vector3(x, 1.1f, 0f), Quaternion.Euler(0f, 0f, 45f), new Vector3(0.08f, 0.08f, 0.03f), Swatch.MetalLight);
                    }
                }
                f.Solid(new Vector3(0f, 0.9f, 0f), new Vector3(2.9f, 1.8f, 0.9f));
            }
            b.Obstacle(position, 1.2f);
        }

        public static void MarketStall(PoiBuild b, Vector3 position, float yaw, Swatch cloth, int goods)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 1.3f, 0.9f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Barraca", PartRole.Prop))
            {
                f.Box(new Vector3(0f, 0.45f, 0.35f), new Vector3(2.3f, 0.9f, 0.7f), Swatch.WoodLight);
                f.Box(new Vector3(0f, 0.92f, 0.36f), new Vector3(2.4f, 0.05f, 0.8f), Swatch.WoodDark);
                f.Box(new Vector3(0f, 0.45f, 0.715f), new Vector3(2.2f, 0.8f, 0.03f), cloth);
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        float height = sz > 0 ? 2.1f : 2.5f;
                        using (b.Role(PartRole.Embedded)) f.Box(new Vector3(sx * 1.18f, height * 0.5f - 0.1f, sz * 0.78f), new Vector3(0.08f, height + 0.2f, 0.08f), Swatch.WoodDark);
                    }
                }
                int stripes = 6;
                float stripe = 2.6f / stripes;
                float angle = Mathf.Atan2(0.4f, 1.8f) * Mathf.Rad2Deg;
                for (int i = 0; i < stripes; i++) f.Box(new Vector3(-1.3f + (i + 0.5f) * stripe, 2.32f, 0f), Quaternion.Euler(angle, 0f, 0f), new Vector3(stripe, 0.04f, 1.95f), i % 2 == 0 ? cloth : Swatch.White);
                for (int i = 0; i < stripes; i++) f.Box(new Vector3(-1.3f + (i + 0.5f) * stripe, 1.97f, 0.975f), new Vector3(stripe, 0.24f, 0.03f), i % 2 == 0 ? Swatch.White : cloth);
                using (b.Role(PartRole.Decor))
                {
                    for (int i = 0; i < 3; i++)
                    {
                        Vector3 basket = new Vector3(-0.75f + i * 0.75f, 0.945f, 0.36f);
                        f.Frustum(basket, 0.2f, 0.26f, 0.14f, 8, Swatch.Rope);
                        Swatch fruit = goods == 1 ? b.Pick(Swatch.MetalLight, Swatch.ClothOrange, Swatch.MetalPlate) : b.Pick(Swatch.ClothOrange, Swatch.Berry, Swatch.LeafLight, Swatch.ClothYellow, Swatch.Red);
                        for (int k = 0; k < 4; k++) f.Blob(basket + new Vector3((k % 2 - 0.5f) * 0.16f, 0.16f + (k / 2) * 0.06f, (k / 2 - 0.5f) * 0.14f), new Vector3(0.08f, 0.07f, 0.08f), fruit);
                    }
                }
                f.Solid(new Vector3(0f, 0.47f, 0.36f), new Vector3(2.4f, 0.94f, 0.8f));
                for (int side = -1; side <= 1; side += 2) f.LootTop(new Vector3(side * 0.375f, 0.945f, 0.36f), 0.1f, 0.32f);
            }
            b.Obstacle(position, 1.2f);
        }

        public static void FuelCanopy(PoiBuild b, Vector3 center, float yaw, float width, float depth, GameObject lamp) => FuelCanopy(b, center, yaw, width, depth, lamp, 0f);

        public static void FuelCanopy(
            PoiBuild b,
            Vector3 center,
            float yaw,
            float width,
            float depth,
            GameObject lamp,
            float baseLift)
        {
            float lowest = PoiProps.Lowest(b, center, yaw, width * 0.5f, depth * 0.5f) + baseLift;
            var f = new ItemFrame(b, new Vector3(center.x, lowest, center.z), yaw);
            const float height = 4.4f;
            using (b.Group("Cobertura", PartRole.Structure, true))
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        Vector3 pillar = new Vector3(sx * (width * 0.5f - 0.8f), 0f, sz * (depth * 0.5f - 0.9f));
                        using (b.Role(PartRole.Embedded)) f.Box(pillar + Vector3.up * (height * 0.5f - 0.1f), new Vector3(0.3f, height + 0.2f, 0.3f), Swatch.MetalLight);
                        f.Solid(pillar + Vector3.up * height * 0.5f, new Vector3(0.3f, height, 0.3f));
                    }
                }
                f.Faces(new Vector3(0f, height + 0.25f, 0f), new Vector3(width, 0.5f, depth), Swatch.White, PoiBuild.faceAll);
                int stripes = Mathf.Max(4, Mathf.RoundToInt(width / 0.9f));
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int i = 0; i < stripes; i++) f.Box(new Vector3(-width * 0.5f + (i + 0.5f) * width / stripes, height + 0.25f, side * (depth * 0.5f + 0.02f)), new Vector3(width / stripes, 0.36f, 0.04f), i % 2 == 0 ? Swatch.ClothRed : Swatch.White);
                }
                for (int i = 0; i < 3; i++) f.Glow(new Vector3(-width * 0.3f + i * width * 0.3f, height - 0.02f, 0f), new Vector3(0.8f, 0.04f, 0.3f), Swatch.Flash);
                f.Solid(new Vector3(0f, height + 0.25f, 0f), new Vector3(width, 0.5f, depth));
                using (b.Role(PartRole.Floor))
                {
                    f.Faces(new Vector3(0f, 0.09f, 0f), new Vector3(1.4f, 0.18f, depth - 2.0f), Swatch.Concrete, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                }
                for (int side = -1; side <= 1; side += 2) Pump(b, f.At(new Vector3(0f, 0.18f, side * 1.3f)), yaw + (side > 0 ? 0f : 180f));
            }
            if (lamp != null) b.Place(lamp, f.At(new Vector3(0f, height - 0.1f, 0f)), yaw);
            b.Obstacle(f.origin, 1.2f);
            b.Mark(f.origin, width, depth, yaw - b.yaw, Swatch.ClothRed);
        }

        public static void Pump(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Bomba", PartRole.Prop))
            {
                f.Box(new Vector3(0f, 0.7f, 0f), new Vector3(0.62f, 1.4f, 0.46f), Swatch.ClothRed);
                f.Box(new Vector3(0f, 1.18f, 0.245f), new Vector3(0.44f, 0.3f, 0.03f), Swatch.ClothBlack);
                f.Box(new Vector3(0f, 1.48f, 0f), new Vector3(0.66f, 0.16f, 0.5f), Swatch.White);
                f.Box(new Vector3(0.33f, 0.85f, 0.1f), new Vector3(0.06f, 0.24f, 0.08f), Swatch.ClothBlack);
                f.Rod(new Vector3(0.36f, 0.8f, 0.1f), new Vector3(0.45f, 0.3f, 0.25f), 0.025f, Swatch.ClothBlack);
                f.Solid(new Vector3(0f, 0.75f, 0f), new Vector3(0.66f, 1.5f, 0.5f));
            }
        }

        public static void Silo(PoiBuild b, Vector3 position, float radius, float height, Swatch body)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            foot.y = PoiProps.Lowest(b, position, 0f, radius, radius) - 0.2f;
            using (b.Group("Silo", PartRole.Structure))
            {
                int bands = Mathf.Max(3, Mathf.RoundToInt(height / 1.2f));
                float band = height / bands;
                for (int i = 0; i < bands; i++)
                {
                    b.Frustum(foot + Vector3.up * (i * band), radius, radius, band - 0.08f, 14, i % 2 == 0 ? body : PoiStyles.Darker(body));
                    b.Frustum(foot + Vector3.up * (i * band + band - 0.08f), radius + 0.04f, radius + 0.04f, 0.08f, 14, Swatch.MetalDark);
                }
                b.Frustum(foot + Vector3.up * height, radius + 0.05f, radius * 0.25f, radius * 0.7f, 14, Swatch.MetalLight);
                b.Frustum(foot + Vector3.up * (height + radius * 0.7f), radius * 0.25f, 0.12f, 0.3f, 8, Swatch.MetalLight);
                for (int side = -1; side <= 1; side += 2) b.Box(foot + new Vector3(side * 0.22f, height * 0.5f + 0.3f, -radius - 0.16f), new Vector3(0.05f, height - 0.2f, 0.05f), Swatch.MetalDark);
                for (float y = 0.7f; y < height; y += 0.35f) b.Box(foot + new Vector3(0f, y, -radius - 0.16f), new Vector3(0.44f, 0.04f, 0.04f), Swatch.MetalDark);
                for (int k = 0; k < 4; k++) b.Box(foot + new Vector3(0f, 0.6f + k * (height - 1f) / 3f, -radius - 0.07f), new Vector3(0.5f, 0.05f, 0.14f), Swatch.MetalDark);
                b.Collide(foot + Vector3.up * height * 0.5f, new Vector3(radius * 1.8f, height, radius * 1.8f));
            }
            b.Obstacle(foot, radius + 0.2f);
            b.MarkRound(foot, radius, body);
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
                f.Solid(new Vector3(0f, -(highest + 0.1f - lowest + 0.25f) * 0.5f, 0f), new Vector3(size, highest + 0.1f - lowest + 0.25f, size));
            }
            b.Mark(f.origin, size, size, yaw - b.yaw, Swatch.ConcreteDark);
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

        public static void PerimeterWall(
            PoiBuild b,
            Vector3 from,
            Vector3 to,
            float height,
            Swatch wall,
            Swatch top,
            bool merlons)
        {
            Vector3 delta = to - from;
            delta.y = 0f;
            float length = delta.magnitude;
            if (length < 0.5f) return;
            Vector3 direction = delta / length;
            Quaternion facing = Quaternion.LookRotation(direction);
            int segments = Mathf.Max(1, Mathf.CeilToInt(length / 3f));
            float segment = length / segments;
            const float thickness = 0.5f;
            using (b.Group("Muro", PartRole.Structure, true))
            {
                for (int i = 0; i < segments; i++)
                {
                    Vector3 a = from + direction * (i * segment);
                    Vector3 c = from + direction * ((i + 1) * segment);
                    a.y = 0f;
                    c.y = 0f;
                    Vector3 middle = (a + c) * 0.5f;
                    float ga = b.GroundAt(a.x, a.z);
                    float gc = b.GroundAt(c.x, c.z);
                    float gm = b.GroundAt(middle.x, middle.z);
                    float low = Mathf.Min(ga, Mathf.Min(gc, gm)) - 0.3f;
                    float crest = Mathf.Max(ga, gc) + height;
                    using (b.Role(PartRole.Embedded)) b.Box(new Vector3(middle.x, (low + crest) * 0.5f, middle.z), facing, new Vector3(thickness, crest - low, segment + 0.01f), wall);
                    b.Box(new Vector3(middle.x, crest + 0.06f, middle.z), facing, new Vector3(thickness + 0.1f, 0.12f, segment + 0.02f), top);
                    b.Box(new Vector3(a.x, (low + crest + 0.2f) * 0.5f, a.z), facing, new Vector3(thickness + 0.14f, crest + 0.2f - low, 0.34f), top);
                    b.CollideRotated(new Vector3(middle.x, (low + crest) * 0.5f, middle.z), facing, new Vector3(thickness, crest - low, segment));
                    if (merlons)
                    {
                        for (float d = 0.4f; d < segment - 0.3f; d += 1.0f)
                        {
                            Vector3 merlon = a + direction * d;
                            b.Box(new Vector3(merlon.x, crest + 0.42f, merlon.z), facing, new Vector3(thickness, 0.6f, 0.5f), wall);
                        }
                    }
                    else
                    {
                            b.Box(new Vector3(a.x, crest + 0.55f, a.z), facing, new Vector3(0.06f, 0.9f, 0.06f), Swatch.MetalDark);
                        b.Rod(new Vector3(a.x, crest + 0.85f, a.z), new Vector3(c.x, crest + 0.85f, c.z), 0.14f, 0.14f, 6, Swatch.MetalPlateDark, 0.4f);
                    }
                }
                b.ObstacleLine(from, to, 0.6f);
            }
        }

        public static void GuardBooth(PoiBuild b, Vector3 position, float yaw, Swatch wall, Swatch roof)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 1.1f, 1.1f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Guarita", PartRole.Structure))
            {
                using (b.Role(PartRole.Foundation)) f.Box(new Vector3(0f, 0.08f, 0f), new Vector3(2.2f, 0.26f, 2.2f), Swatch.ConcreteDark);
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2) f.Box(new Vector3(sx * 0.98f, 1.35f, sz * 0.98f), new Vector3(0.2f, 2.3f, 0.2f), wall);
                }
                for (int face = 0; face < 4; face++)
                {
                    Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                    if (face == 2)
                    {
                        f.Box(turn * new Vector3(0.5f, 1.35f, 0.98f), turn, new Vector3(0.76f, 2.3f, 0.14f), wall);
                        f.Solid(turn * new Vector3(0.55f, 1.35f, 0.98f), turn, new Vector3(0.86f, 2.3f, 0.14f));
                        continue;
                    }
                    f.Box(turn * new Vector3(0f, 0.7f, 0.98f), turn, new Vector3(1.76f, 1.0f, 0.14f), wall);
                    b.Glass(f.At(turn * new Vector3(0f, 1.6f, 0.98f)), f.rotation * turn, new Vector3(1.76f, 0.8f, 0.04f), Swatch.Glass);
                    b.Barrier(f.At(turn * new Vector3(0f, 1.6f, 0.98f)), f.rotation * turn, new Vector3(1.96f, 0.8f, 0.08f));
                    f.Solid(turn * new Vector3(0f, 0.7f, 0.98f), turn, new Vector3(1.96f, 1.0f, 0.14f));
                    f.Solid(turn * new Vector3(0f, 2.35f, 0.98f), turn, new Vector3(1.96f, 0.3f, 0.14f));
                    f.Box(turn * new Vector3(0f, 2.35f, 0.98f), turn, new Vector3(1.76f, 0.3f, 0.14f), wall);
                }
                f.Box(new Vector3(0f, 2.6f, 0f), new Vector3(2.6f, 0.2f, 2.6f), roof);
                f.Solid(new Vector3(0f, 2.6f, 0f), new Vector3(2.6f, 0.2f, 2.6f));
                f.Solid(new Vector3(0f, 0.08f, 0f), new Vector3(2.2f, 0.26f, 2.2f));
            }
            b.Obstacle(f.origin, 1.2f);
        }

        public static void Barrier(PoiBuild b, Vector3 position, float yaw, float length)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            using (b.Group("Cancela", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) f.Box(new Vector3(0f, 0.5f, 0f), new Vector3(0.3f, 1.2f, 0.3f), Swatch.ConcreteDark);
                int stripes = Mathf.Max(3, Mathf.RoundToInt(length / 0.5f));
                for (int i = 0; i < stripes; i++) f.Box(new Vector3(0.15f + (i + 0.5f) * length / stripes, 1.0f, 0f), new Vector3(length / stripes, 0.1f, 0.1f), i % 2 == 0 ? Swatch.ClothRed : Swatch.White);
            }
        }

        public static void RadarDish(PoiBuild b, Vector3 position, float yaw)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            using (b.Group("Radar", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) f.Box(new Vector3(0f, 0.2f, 0f), new Vector3(1.4f, 0.6f, 1.4f), Swatch.ConcreteDark);
                f.Frustum(new Vector3(0f, 0.5f, 0f), 0.3f, 0.22f, 2.4f, 8, Swatch.MetalDark);
                f.Box(new Vector3(0f, 2.95f, 0f), new Vector3(0.7f, 0.2f, 0.5f), Swatch.MetalDark);
                Quaternion tilt = Quaternion.Euler(-35f, 0f, 0f);
                Vector3 dish = new Vector3(0f, 3.35f, 0.1f);
                f.Box(dish, tilt, new Vector3(2.6f, 1.6f, 0.08f), Swatch.MetalLight);
                f.Box(dish + tilt * new Vector3(0f, -0.25f, -0.09f), tilt, new Vector3(0.3f, 0.6f, 0.12f), Swatch.MetalDark);
                f.Rod(dish + tilt * new Vector3(0f, 0f, 0.04f), dish + tilt * new Vector3(0f, 0f, 0.9f), 0.03f, Swatch.MetalDark);
                f.Solid(new Vector3(0f, 1.5f, 0f), new Vector3(0.6f, 3f, 0.6f));
            }
            b.Obstacle(foot, 0.9f);
        }

        public static void Generator(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 1.1f, 0.65f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Gerador", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) f.Box(new Vector3(0f, 0.05f, 0f), new Vector3(2.2f, 0.2f, 1.3f), Swatch.ConcreteDark);
                f.Box(new Vector3(0f, 0.75f, 0f), new Vector3(2.0f, 1.2f, 1.1f), Swatch.ClothYellow);
                for (int k = 0; k < 4; k++) f.Box(new Vector3(-0.5f + k * 0.33f, 0.85f, 0.565f), new Vector3(0.2f, 0.7f, 0.03f), Swatch.MetalDark);
                f.Frustum(new Vector3(0.7f, 1.35f, -0.25f), 0.08f, 0.07f, 0.6f, 6, Swatch.MetalDark);
                f.Box(new Vector3(-0.8f, 1.0f, 0.565f), new Vector3(0.3f, 0.26f, 0.03f), Swatch.ClothBlack);
                f.Solid(new Vector3(0f, 0.7f, 0f), new Vector3(2.0f, 1.4f, 1.1f));
            }
            b.Obstacle(f.origin, 1.1f);
        }

        public static void FuelTank(PoiBuild b, Vector3 position, float yaw, Swatch paint)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 0.8f, 2.0f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Tanque", PartRole.Prop))
            {
                for (int end = -1; end <= 1; end += 2)
                {
                    using (b.Role(PartRole.Embedded)) f.Box(new Vector3(0f, 0.3f, end * 1.3f), new Vector3(1.4f, 0.8f, 0.3f), Swatch.ConcreteDark);
                }
                f.Rod(new Vector3(0f, 1.25f, -1.9f), new Vector3(0f, 1.25f, 1.9f), 0.78f, paint);
                for (int end = -1; end <= 1; end += 2) f.Rod(new Vector3(0f, 1.25f, end * 1.9f), new Vector3(0f, 1.25f, end * 2.0f), 0.6f, PoiStyles.Darker(paint) == paint ? Swatch.MetalDark : PoiStyles.Darker(paint));
                f.Cylinder(new Vector3(0f, 1.98f, 0.6f), 0.18f, 0.18f, 8, Swatch.MetalDark);
                f.Solid(new Vector3(0f, 1.1f, 0f), new Vector3(1.6f, 2.2f, 4.0f));
            }
            b.Obstacle(f.origin, 1.6f);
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
                        using (b.Role(PartRole.Embedded)) f.Box(post + Vector3.up * (height - drop) * 0.5f, new Vector3(0.22f, height + drop, 0.22f), Swatch.WoodDark);
                        f.Solid(post + Vector3.up * height * 0.5f, new Vector3(0.24f, height, 0.24f));
                    }
                }
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(0f, height - 0.09f, side * (depth * 0.5f - 0.15f)), new Vector3(width, 0.18f, 0.18f), Swatch.WoodDark);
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
                for (int end = -1; end <= 1; end += 2)
                {
                    float x = end * (width * 0.5f - 0.15f);
                    b.Beam(new Vector3(x, height, -depth * 0.5f + 0.15f), new Vector3(x, info.ridgeY - 0.1f, 0f), 0.14f, 0.14f, Swatch.WoodDark);
                    b.Beam(new Vector3(x, height, depth * 0.5f - 0.15f), new Vector3(x, info.ridgeY - 0.1f, 0f), 0.14f, 0.14f, Swatch.WoodDark);
                    b.Box(new Vector3(x, (height + info.ridgeY) * 0.5f, 0f), new Vector3(0.14f, info.ridgeY - height, 0.14f), Swatch.WoodDark);
                }
                b.Frame(previousOrigin, previousYaw);
            }
            b.ObstacleBox(f.origin, width, depth);
            b.Mark(f.origin, width + 0.6f, depth + 0.8f, yaw, style.roof);
        }

        public static void SawBench(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 0.6f, 2.0f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Serra", PartRole.Prop))
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        using (b.Role(PartRole.Embedded)) f.Box(new Vector3(sx * 0.5f, 0.42f, -1.6f + k * 1.6f), new Vector3(0.12f, 0.9f, 0.12f), Swatch.WoodDark);
                    }
                }
                f.Box(new Vector3(0f, 0.92f, 0f), new Vector3(1.2f, 0.12f, 3.8f), Swatch.PlankDark);
                for (int sx = -1; sx <= 1; sx += 2) f.Box(new Vector3(sx * 0.48f, 1.04f, 0f), new Vector3(0.08f, 0.12f, 3.6f), Swatch.MetalDark);
                f.Rod(new Vector3(-0.02f, 0.92f, 0.4f), new Vector3(0.02f, 0.92f, 0.4f), 0.5f, Swatch.MetalLight);
                f.Box(new Vector3(0.45f, 0.6f, 0.4f), new Vector3(0.5f, 0.5f, 0.6f), Swatch.ClothRed);
                f.Rod(new Vector3(0f, 1.2f, -1.7f), new Vector3(0f, 1.2f, -0.2f), 0.24f, Swatch.BarkDark);
                f.Solid(new Vector3(0f, 0.6f, 0f), new Vector3(1.2f, 1.2f, 3.8f));
            }
            b.Obstacle(position, 1.2f);
        }

        public static void LogStack(PoiBuild b, Vector3 position, float yaw, float length, int levels)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, levels * 0.3f + 0.3f, length * 0.5f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Toras", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int k = -1; k <= 1; k += 2)
                    {
                        using (b.Role(PartRole.Embedded)) f.Box(new Vector3(side * (levels * 0.29f + 0.22f), 0.3f, k * length * 0.32f), new Vector3(0.12f, 0.8f, 0.12f), Swatch.WoodDark);
                    }
                }
                for (int level = 0; level < levels; level++)
                {
                    int count = levels - level + 1;
                    for (int i = 0; i < count; i++)
                    {
                        float x = (i - (count - 1) * 0.5f) * 0.56f;
                        float y = 0.26f + level * 0.46f;
                        b.Rod(f.At(new Vector3(x, y, -length * 0.5f)), f.At(new Vector3(x, y, length * 0.5f)), 0.26f, 0.24f, 7, (i + level) % 2 == 0 ? Swatch.BarkDark : Swatch.BarkLight, 0.3f);
                        for (int end = -1; end <= 1; end += 2) b.Rod(f.At(new Vector3(x, y, end * (length * 0.5f - 0.025f))), f.At(new Vector3(x, y, end * (length * 0.5f + 0.035f))), 0.2f, 0.2f, 7, Swatch.LogEnd, 0.3f);
                    }
                }
                f.Solid(new Vector3(0f, levels * 0.25f, 0f), new Vector3((levels + 1) * 0.56f, levels * 0.5f, length));
            }
            b.Obstacle(position, length * 0.4f);
        }

        public static void LumberStack(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 0.7f, 1.6f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Tabuas", PartRole.Prop))
            {
                for (int k = -1; k <= 1; k++)
                {
                    using (b.Role(PartRole.Embedded)) f.Box(new Vector3(0f, 0.04f, k * 1.3f), new Vector3(1.3f, 0.14f, 0.14f), Swatch.WoodDark);
                }
                for (int level = 0; level < 5; level++)
                {
                    float y = 0.14f + level * 0.14f;
                    for (int i = 0; i < 5; i++) f.Box(new Vector3(-0.5f + i * 0.25f, y, 0f), new Vector3(0.22f, 0.06f, 3.0f), Swatch.PlankLight);
                    if (level < 4)
                    {
                        for (int k = -1; k <= 1; k++) f.Box(new Vector3(0f, y + 0.06f, k * 1.3f), new Vector3(1.3f, 0.06f, 0.06f), Swatch.WoodDark);
                    }
                }
                f.Solid(new Vector3(0f, 0.45f, 0f), new Vector3(1.3f, 0.9f, 3.0f));
            }
            b.Obstacle(position, 1.2f);
        }

        public static void WaterTower(PoiBuild b, Vector3 position, float height)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            foot.y = PoiProps.Lowest(b, position, 0f, 1.4f, 1.4f);
            float sink = PoiDecor.RawLowest(b, position, 0f, 1.4f, 1.4f) < foot.y - 0.05f ? 0f : 0.2f;
            using (b.Group("Caixa d'agua", PartRole.Structure))
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        using (b.Role(PartRole.Embedded)) b.Box(foot + new Vector3(sx * 1.2f, (height - sink) * 0.5f, sz * 1.2f), new Vector3(0.22f, height + sink, 0.22f), Swatch.WoodDark);
                    }
                }
                for (int face = 0; face < 4; face++)
                {
                    Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                    b.Beam(foot + turn * new Vector3(-1.2f, 0.4f, 1.27f), foot + turn * new Vector3(1.2f, height - 0.5f, 1.27f), 0.08f, 0.1f, Swatch.WoodDark);
                }
                b.Box(foot + Vector3.up * (height + 0.06f), new Vector3(3.0f, 0.12f, 3.0f), Swatch.WoodDark);
                int staves = 16;
                for (int i = 0; i < staves; i++)
                {
                    float angle = (i + 0.5f) * Mathf.PI * 2f / staves;
                    Vector3 p = foot + new Vector3(Mathf.Cos(angle) * 1.55f, height + 1.32f, Mathf.Sin(angle) * 1.55f);
                    b.Box(p, Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f), new Vector3(0.12f, i % 2 == 0 ? 2.4f : 2.48f, 0.64f), i % 2 == 0 ? Swatch.PlankLight : Swatch.PlankDark);
                }
                for (int k = 0; k < 2; k++) b.Frustum(foot + Vector3.up * (height + 0.5f + k * 1.4f), 1.7f, 1.7f, 0.07f, 16, Swatch.MetalDark);
                b.Frustum(foot + Vector3.up * (height + 2.52f), 1.85f, 0.1f, 1.1f, 16, Swatch.WoodDark);
                b.Collide(foot + Vector3.up * (height + 1.3f), new Vector3(3.2f, 2.6f, 3.2f));
                b.Collide(foot + Vector3.up * (height * 0.5f), new Vector3(2.6f, height, 2.6f));
            }
            b.Obstacle(foot, 1.6f);
            b.MarkRound(foot, 1.8f, Swatch.PlankLight);
        }
    }
}
