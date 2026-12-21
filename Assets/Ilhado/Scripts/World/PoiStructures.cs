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
    }
}
