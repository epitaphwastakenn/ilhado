using UnityEngine;

namespace Ilhado
{
    public enum TreeKind : byte
    {
        Broadleaf,
        Palm,
        Pine,
        Acacia,
        Blossom
    }

    public enum StreetMark : byte
    {
        None,
        Center,
        Zebra
    }

    public enum PavePattern : byte
    {
        Plain,
        Checker,
        Strips,
        Waves,
        Planks
    }

    public static partial class PoiDecor
    {
        public static float Pavement(
            PoiBuild b,
            Vector3 center,
            float yaw,
            float width,
            float depth,
            float lift,
            Swatch main,
            Swatch accent,
            Swatch curb,
            PavePattern pattern,
            float tile)
        {
            float low = RawLowest(b, center, yaw, width * 0.5f, depth * 0.5f) - 0.14f;
            float top = RawHighest(b, center, yaw, width * 0.5f, depth * 0.5f) + lift;
            var f = new ItemFrame(b, new Vector3(center.x, top, center.z), yaw);
            using (b.Group("Calcada", PartRole.Ground))
            {
                f.Faces(new Vector3(0f, (low - top) * 0.5f, 0f), new Vector3(width, top - low, depth), curb, PoiBuild.faceAll & ~PoiBuild.faceTop & ~PoiBuild.faceBottom);
                int columns = Mathf.Max(1, Mathf.RoundToInt(width / tile));
                int rows = Mathf.Max(1, Mathf.RoundToInt(depth / tile));
                float cx = width / columns;
                float cz = depth / rows;
                for (int j = 0; j < rows; j++)
                {
                    int run = 0;
                    Swatch current = Tile(pattern, 0, j, columns, rows, main, accent);
                    for (int i = 0; i <= columns; i++)
                    {
                        Swatch swatch = i < columns ? Tile(pattern, i, j, columns, rows, main, accent) : current;
                        if (i < columns && swatch == current)
                        {
                            run++;
                            continue;
                        }
                        float x = -width * 0.5f + (i - run * 0.5f) * cx;
                        f.Faces(new Vector3(x, -0.05f, -depth * 0.5f + (j + 0.5f) * cz), new Vector3(run * cx, 0.1f, cz), current, PoiBuild.faceTop);
                        current = swatch;
                        run = 1;
                    }
                }
                f.Solid(new Vector3(0f, (low - top) * 0.5f, 0f), new Vector3(width, top - low, depth));
            }
            b.AddSurface(center, new Vector2(width * 0.5f, depth * 0.5f), yaw, top);
            return top;
        }

        public static float RawLowest(PoiBuild b, Vector3 center, float yaw, float halfX, float halfZ)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            float lowest = b.TerrainAt(center.x, center.z);
            for (int sx = -1; sx <= 1; sx++)
            {
                for (int sz = -1; sz <= 1; sz++)
                {
                    Vector3 point = center + rotation * new Vector3(sx * halfX, 0f, sz * halfZ);
                    lowest = Mathf.Min(lowest, b.TerrainAt(point.x, point.z));
                }
            }
            return lowest;
        }

        public static float RawHighest(PoiBuild b, Vector3 center, float yaw, float halfX, float halfZ)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            float highest = b.TerrainAt(center.x, center.z);
            for (int sx = -1; sx <= 1; sx++)
            {
                for (int sz = -1; sz <= 1; sz++)
                {
                    Vector3 point = center + rotation * new Vector3(sx * halfX, 0f, sz * halfZ);
                    highest = Mathf.Max(highest, b.TerrainAt(point.x, point.z));
                }
            }
            return highest;
        }

        static Swatch Tile(PavePattern pattern, int i, int j, int columns, int rows, Swatch main, Swatch accent)
        {
            switch (pattern)
            {
                case PavePattern.Checker: return (i + j) % 2 == 0 ? main : accent;
                case PavePattern.Strips: return j % 2 == 0 ? main : accent;
                case PavePattern.Planks: return (j * 7 + i * 3) % 5 == 0 ? accent : main;
                case PavePattern.Waves:
                    {
                        float wave = Mathf.Sin(i * 0.55f) * 2.2f;
                        int band = Mathf.FloorToInt((j + wave) / 2.6f);
                        return (band & 1) == 0 ? main : accent;
                    }
                default: return main;
            }
        }

        public static void Street(
            PoiBuild b,
            Vector3 from,
            Vector3 to,
            float width,
            float lift,
            Swatch asphalt,
            Swatch line,
            StreetMark mark)
        {
            Vector3 flat = to - from;
            flat.y = 0f;
            float length = flat.magnitude;
            if (length < 0.3f) return;
            Vector3 direction = flat / length;
            float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            int pieces = mark == StreetMark.Zebra ? 1 : Mathf.Max(1, Mathf.CeilToInt(length / 6f));
            float piece = length / pieces;
            float surface = float.MinValue;
            using (b.Group("Rua", PartRole.Ground))
            {
                for (int p = 0; p < pieces; p++)
                {
                    Vector3 middle = from + direction * (piece * (p + 0.5f));
                    float low = RawLowest(b, middle, yaw, width * 0.5f, piece * 0.5f) - 0.14f;
                    float top = RawHighest(b, middle, yaw, width * 0.5f, piece * 0.5f) + lift;
                    surface = Mathf.Max(surface, top);
                    var f = new ItemFrame(b, new Vector3(middle.x, top, middle.z), yaw);
                    f.Faces(new Vector3(0f, (low - top) * 0.5f, 0f), new Vector3(width, top - low, piece), asphalt, PoiBuild.faceAll & ~PoiBuild.faceTop & ~PoiBuild.faceBottom);
                    if (mark == StreetMark.Zebra)
                    {
                        int stripes = Mathf.Max(3, Mathf.RoundToInt(width / 0.6f) | 1);
                        float stripe = width / stripes;
                        for (int s = 0; s < stripes; s++) f.Faces(new Vector3(-width * 0.5f + (s + 0.5f) * stripe, -0.05f, 0f), new Vector3(stripe, 0.1f, piece), s % 2 == 0 ? line : asphalt, PoiBuild.faceTop);
                    }
                    else if (mark == StreetMark.Center)
                    {
                        const float band = 0.16f;
                        float half = (width - band) * 0.5f;
                        f.Faces(new Vector3(-band * 0.5f - half * 0.5f, -0.05f, 0f), new Vector3(half, 0.1f, piece), asphalt, PoiBuild.faceTop);
                        f.Faces(new Vector3(band * 0.5f + half * 0.5f, -0.05f, 0f), new Vector3(half, 0.1f, piece), asphalt, PoiBuild.faceTop);
                        f.Faces(new Vector3(0f, -0.05f, -piece * 0.25f), new Vector3(band, 0.1f, piece * 0.5f), line, PoiBuild.faceTop);
                        f.Faces(new Vector3(0f, -0.05f, piece * 0.25f), new Vector3(band, 0.1f, piece * 0.5f), asphalt, PoiBuild.faceTop);
                    }
                    else
                    {
                        f.Faces(new Vector3(0f, -0.05f, 0f), new Vector3(width, 0.1f, piece), asphalt, PoiBuild.faceTop);
                    }
                    f.Solid(new Vector3(0f, (low - top) * 0.5f, 0f), new Vector3(width, top - low, piece));
                }
            }
            b.AddSurface((from + to) * 0.5f, new Vector2(width * 0.5f, length * 0.5f), yaw, surface);
            b.Mark((from + to) * 0.5f, width, length, yaw, asphalt);
        }

        public static TreeKind Native(PoiBuild b, bool tall)
        {
            switch (b.biome)
            {
                case Biome.Tundra: return TreeKind.Pine;
                case Biome.Desert: return tall ? TreeKind.Palm : TreeKind.Acacia;
                default: return tall ? TreeKind.Palm : b.Chance(0.18f) ? TreeKind.Blossom : TreeKind.Broadleaf;
            }
        }

        public static void Boardwalk(PoiBuild b, Vector3 center, float yaw, float width, float depth, float lift)
        {
            float lowest = RawLowest(b, center, yaw, width * 0.5f, depth * 0.5f);
            float highest = RawHighest(b, center, yaw, width * 0.5f, depth * 0.5f);
            float top = highest + lift;
            var f = new ItemFrame(b, new Vector3(center.x, top, center.z), yaw);
            using (b.Group("Passarela", PartRole.Ground))
            {
                int planks = Mathf.Max(2, Mathf.RoundToInt(depth / 0.32f));
                float plank = depth / planks;
                for (int i = 0; i < planks; i++) f.Faces(new Vector3(0f, -0.04f, -depth * 0.5f + (i + 0.5f) * plank), new Vector3(width, 0.08f, plank - 0.012f), i % 3 == 1 ? Swatch.PlankDark : Swatch.PlankLight, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * (width * 0.5f - 0.1f), (lowest - top - 0.1f) * 0.5f - 0.04f, 0f), new Vector3(0.14f, top - lowest + 0.02f, depth), Swatch.WoodDark);
                f.Solid(new Vector3(0f, (lowest - top) * 0.5f, 0f), new Vector3(width, top - lowest, depth));
            }
            b.AddSurface(center, new Vector2(width * 0.5f, depth * 0.5f), yaw, top);
        }
    }
}
