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

    public static class PoiDecor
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

        public static void Tree(PoiBuild b, Vector3 position, float scale, TreeKind kind)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            using (b.Group("Arvore", PartRole.Prop))
            {
                switch (kind)
                {
                    case TreeKind.Palm:
                        Palm(b, foot, scale);
                        break;
                    case TreeKind.Pine:
                        Pine(b, foot, scale);
                        break;
                    case TreeKind.Acacia:
                        Acacia(b, foot, scale);
                        break;
                    default:
                        Broadleaf(b, foot, scale, kind == TreeKind.Blossom);
                        break;
                }
                b.Collide(foot + Vector3.up * 1.2f * scale, new Vector3(0.5f * scale, 2.4f * scale, 0.5f * scale));
            }
            b.Obstacle(foot, 0.45f * scale);
        }

        static void Broadleaf(PoiBuild b, Vector3 foot, float scale, bool blossom)
        {
            float height = 2.4f * scale;
            using (b.Role(PartRole.Embedded)) b.Frustum(foot + Vector3.down * 0.15f, 0.24f * scale, 0.15f * scale, height + 0.15f, 6, Swatch.BarkDark);
            Vector3 top = foot + Vector3.up * height;
            b.Rod(top - Vector3.up * 0.5f * scale, top + new Vector3(0.7f, 0.5f, 0.2f) * scale, 0.08f * scale, 0.05f * scale, 5, Swatch.BarkDark, 0f);
            b.Rod(top - Vector3.up * 0.4f * scale, top + new Vector3(-0.6f, 0.6f, -0.3f) * scale, 0.08f * scale, 0.05f * scale, 5, Swatch.BarkDark, 0f);
            Swatch main = blossom ? Swatch.ClothPink : Swatch.LeafMid;
            Swatch light = blossom ? Swatch.PlasterPink : Swatch.LeafLight;
            using (b.Role(PartRole.Vegetation))
            {
                b.Blob(top + new Vector3(0f, 1.0f, 0f) * scale, new Vector3(1.35f, 1.05f, 1.3f) * scale, 0.12f, main);
                b.Blob(top + new Vector3(0.75f, 0.75f, 0.25f) * scale, new Vector3(0.95f, 0.8f, 0.9f) * scale, 0.12f, light);
                b.Blob(top + new Vector3(-0.7f, 0.8f, -0.35f) * scale, new Vector3(0.9f, 0.75f, 0.95f) * scale, 0.12f, blossom ? main : Swatch.LeafDark);
                b.Blob(top + new Vector3(0.1f, 1.65f, -0.15f) * scale, new Vector3(0.8f, 0.6f, 0.8f) * scale, 0.12f, light);
            }
        }

        static void Palm(PoiBuild b, Vector3 foot, float scale)
        {
            const int segments = 5;
            Vector3 previous = foot + Vector3.down * 0.15f;
            float bend = 0.55f * scale;
            for (int i = 1; i <= segments; i++)
            {
                float t = i / (float)segments;
                Vector3 next = foot + new Vector3(bend * t * t, 4.6f * scale * t, bend * 0.3f * t * t);
                using (b.Role(i == 1 ? PartRole.Embedded : PartRole.Prop)) b.Rod(previous, next, Mathf.Lerp(0.2f, 0.12f, t - 0.2f) * scale, Mathf.Lerp(0.2f, 0.12f, t) * scale, 6, i % 2 == 0 ? Swatch.BarkLight : Swatch.BarkDark, 0f);
                previous = next;
            }
            using (b.Role(PartRole.Vegetation))
            {
                for (int k = 0; k < 7; k++)
                {
                    float angle = k * Mathf.PI * 2f / 7f;
                    var outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    Vector3 tip = previous + outward * 1.9f * scale + Vector3.down * 0.7f * scale;
                    Vector3 mid = previous + outward * 1.0f * scale + Vector3.up * 0.25f * scale;
                    b.Beam(previous, mid, 0.42f * scale, 0.05f, Swatch.PalmLeaf);
                    b.Beam(mid, tip, 0.34f * scale, 0.05f, k % 2 == 0 ? Swatch.PalmLeaf : Swatch.LeafMid);
                }
                for (int k = 0; k < 3; k++)
                {
                    float angle = k * 2.1f;
                    b.Blob(previous + new Vector3(Mathf.Cos(angle) * 0.2f, -0.22f, Mathf.Sin(angle) * 0.2f) * scale, Vector3.one * 0.13f * scale, 0, 0f, Swatch.WoodDark);
                }
            }
        }

        static void Pine(PoiBuild b, Vector3 foot, float scale)
        {
            using (b.Role(PartRole.Embedded)) b.Frustum(foot + Vector3.down * 0.15f, 0.2f * scale, 0.12f * scale, 1.6f * scale, 6, Swatch.BarkDark);
            bool snow = b.biome == Biome.Tundra;
            using (b.Role(PartRole.Vegetation))
            {
                for (int k = 0; k < 3; k++)
                {
                    float y = (1.0f + k * 1.15f) * scale;
                    float radius = (1.55f - k * 0.38f) * scale;
                    b.Frustum(foot + Vector3.up * y, radius, 0f, 1.9f * scale, 8, k == 1 ? Swatch.LeafDark : Swatch.LeafMid);
                    if (snow) b.Frustum(foot + Vector3.up * (y + 1.0f * scale), radius * 0.56f, 0f, 1.06f * scale, 8, Swatch.Snow);
                }
            }
        }

        static void Acacia(PoiBuild b, Vector3 foot, float scale)
        {
            using (b.Role(PartRole.Embedded)) b.Frustum(foot + Vector3.down * 0.15f, 0.2f * scale, 0.14f * scale, 1.7f * scale, 6, Swatch.DeadWood);
            Vector3 fork = foot + Vector3.up * 1.6f * scale;
            Vector3 left = fork + new Vector3(-0.9f, 1.1f, 0.2f) * scale;
            Vector3 right = fork + new Vector3(0.85f, 1.2f, -0.25f) * scale;
            b.Rod(fork, left, 0.12f * scale, 0.07f * scale, 5, Swatch.DeadWood, 0f);
            b.Rod(fork, right, 0.12f * scale, 0.07f * scale, 5, Swatch.DeadWood, 0f);
            using (b.Role(PartRole.Vegetation))
            {
                b.Blob(left + Vector3.up * 0.15f * scale, new Vector3(1.4f, 0.35f, 1.2f) * scale, 0.1f, Swatch.DryBush);
                b.Blob(right + Vector3.up * 0.15f * scale, new Vector3(1.3f, 0.35f, 1.3f) * scale, 0.1f, Swatch.CactusDark);
            }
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

        public static void Hydrant(PoiBuild b, Vector3 position)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            using (b.Group("Hidrante", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) b.Frustum(foot + Vector3.down * 0.05f, 0.15f, 0.13f, 0.62f, 8, Swatch.Red);
                b.Frustum(foot + Vector3.up * 0.57f, 0.16f, 0.06f, 0.16f, 8, Swatch.Red);
                b.Rod(foot + new Vector3(-0.2f, 0.38f, 0f), foot + new Vector3(0.2f, 0.38f, 0f), 0.055f, 0.055f, 6, Swatch.MetalLight, 0f);
                b.Collide(foot + Vector3.up * 0.36f, new Vector3(0.36f, 0.72f, 0.36f));
            }
        }

        public static void Planter(PoiBuild b, Vector3 position, float yaw, float width, float depth, Swatch stone)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, width * 0.5f, depth * 0.5f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Canteiro", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    f.Faces(new Vector3(0f, 0.22f, depth * 0.5f - 0.1f), new Vector3(width, 0.6f, 0.2f), stone, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                    f.Faces(new Vector3(0f, 0.22f, -depth * 0.5f + 0.1f), new Vector3(width, 0.6f, 0.2f), stone, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                    f.Faces(new Vector3(width * 0.5f - 0.1f, 0.22f, 0f), new Vector3(0.2f, 0.6f, depth - 0.4f), stone, PoiBuild.faceAll & ~PoiBuild.faceBottom & ~PoiBuild.faceFront & ~PoiBuild.faceBack);
                    f.Faces(new Vector3(-width * 0.5f + 0.1f, 0.22f, 0f), new Vector3(0.2f, 0.6f, depth - 0.4f), stone, PoiBuild.faceAll & ~PoiBuild.faceBottom & ~PoiBuild.faceFront & ~PoiBuild.faceBack);
                    f.Faces(new Vector3(0f, 0.2f, 0f), new Vector3(width - 0.4f, 0.56f, depth - 0.4f), Swatch.Soil, PoiBuild.faceTop);
                }
                using (b.Role(PartRole.Vegetation))
                {
                    int plants = Mathf.Max(2, Mathf.RoundToInt(width * depth / 0.9f));
                    for (int i = 0; i < plants; i++)
                    {
                        float x = b.Range(-width * 0.5f + 0.45f, width * 0.5f - 0.45f);
                        float z = b.Range(-depth * 0.5f + 0.45f, depth * 0.5f - 0.45f);
                        Swatch bloom = b.biome == Biome.Desert ? b.Pick(Swatch.Cactus, Swatch.CactusDark) : b.Pick(Swatch.LeafLight, Swatch.LeafMid, Swatch.ClothRed, Swatch.ClothYellow, Swatch.ClothPink);
                        f.Blob(new Vector3(x, 0.55f, z), new Vector3(0.22f, 0.18f, 0.22f), bloom);
                    }
                }
                f.Solid(new Vector3(0f, 0.25f, 0f), new Vector3(width, 0.5f, depth));
            }
            b.Obstacle(position, Mathf.Max(width, depth) * 0.45f);
        }

        public static void Bandstand(PoiBuild b, Vector3 position, float yaw, Swatch roof, Swatch trim)
        {
            const float radius = 3.4f;
            const float deck = 0.9f;
            const float height = 2.7f;
            float lowest = PoiProps.Lowest(b, position, yaw, radius, radius);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Coreto", PartRole.Structure))
            {
                using (b.Role(PartRole.Embedded)) f.Frustum(new Vector3(0f, -0.2f, 0f), radius, radius - 0.05f, deck + 0.2f, 8, Swatch.StoneBlock);
                using (b.Role(PartRole.Floor)) f.Frustum(new Vector3(0f, deck, 0f), radius - 0.02f, radius - 0.02f, 0.08f, 8, Swatch.PlankLight);
                for (int k = 0; k < 8; k++)
                {
                    float angle = (k + 0.5f) * Mathf.PI * 2f / 8f;
                    var post = new Vector3(Mathf.Sin(angle) * (radius - 0.3f), deck + 0.08f, Mathf.Cos(angle) * (radius - 0.3f));
                    f.Cylinder(post, 0.09f, height, 6, trim);
                    if (k == 0) continue;
                    float next = (k + 1.5f) * Mathf.PI * 2f / 8f;
                    var postNext = new Vector3(Mathf.Sin(next) * (radius - 0.3f), deck + 0.08f, Mathf.Cos(next) * (radius - 0.3f));
                    b.Beam(f.At(post + Vector3.up * 0.95f), f.At(postNext + Vector3.up * 0.95f), 0.07f, 0.07f, trim);
                    b.Beam(f.At(post + Vector3.up * 0.45f), f.At(postNext + Vector3.up * 0.45f), 0.05f, 0.05f, trim);
                }
                using (b.Role(PartRole.Roof))
                {
                    f.Frustum(new Vector3(0f, deck + 0.08f + height, 0f), radius + 0.35f, 0.25f, 1.6f, 8, roof);
                    f.Frustum(new Vector3(0f, deck + 0.08f + height - 0.12f, 0f), radius + 0.4f, radius + 0.4f, 0.12f, 8, trim);
                    f.Frustum(new Vector3(0f, deck + 1.68f + height, 0f), 0.08f, 0.02f, 0.5f, 6, Swatch.Gold);
                }
                for (int step = 0; step < 3; step++)
                {
                    float rise = deck * (step + 1) / 4f;
                    f.Box(new Vector3(0f, rise * 0.5f, radius + 0.15f + (2 - step) * 0.3f), new Vector3(1.4f, rise, 0.3f), Swatch.StoneBlockDark);
                }
                f.Solid(new Vector3(0f, deck * 0.5f, 0f), new Vector3(radius * 1.6f, deck, radius * 1.6f));
                f.Solid(new Vector3(0f, deck * 0.5f, radius + 0.45f), new Vector3(1.4f, deck * 0.6f, 0.9f));
            }
            b.Obstacle(f.origin, radius);
        }

        public static void Statue(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 1.1f, 1.1f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Estatua", PartRole.Structure))
            {
                using (b.Role(PartRole.Embedded)) f.Box(new Vector3(0f, 0.2f, 0f), new Vector3(2.2f, 0.6f, 2.2f), Swatch.StoneBlockDark);
                f.Box(new Vector3(0f, 1.2f, 0f), new Vector3(1.3f, 1.4f, 1.3f), Swatch.StoneBlock);
                f.Box(new Vector3(0f, 1.95f, 0f), new Vector3(1.5f, 0.12f, 1.5f), Swatch.StoneBlockDark);
                f.Box(new Vector3(0f, 2.5f, 0f), new Vector3(0.5f, 1.0f, 0.32f), Swatch.Rust);
                f.Blob(new Vector3(0f, 3.2f, 0f), new Vector3(0.22f, 0.26f, 0.22f), Swatch.Rust);
                f.Box(new Vector3(0.38f, 2.75f, 0.1f), Quaternion.Euler(-30f, 0f, 20f), new Vector3(0.14f, 0.75f, 0.14f), Swatch.Rust);
                f.Box(new Vector3(-0.32f, 2.55f, 0f), new Vector3(0.14f, 0.7f, 0.14f), Swatch.Rust);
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
            using (b.Group("Varal", PartRole.Prop))
            {
                foreach (Vector3 post in new[] { a, c })
                {
                    using (b.Role(PartRole.Embedded)) b.Box(post + Vector3.up * 0.85f, Quaternion.LookRotation(direction), new Vector3(0.08f, 1.9f, 0.08f), Swatch.WoodDark);
                    b.Box(post + Vector3.up * 1.76f, Quaternion.LookRotation(direction), new Vector3(0.7f, 0.06f, 0.06f), Swatch.WoodDark);
                }
                for (int line = -1; line <= 1; line += 2)
                {
                    b.Rod(a + Vector3.up * 1.74f + side * line * 0.3f, c + Vector3.up * 1.74f + side * line * 0.3f, 0.01f, 0.01f, 4, Swatch.Rope, 0f);
                }
                int clothes = Mathf.Max(2, Mathf.FloorToInt(length / 0.9f));
                for (int i = 1; i < clothes; i++)
                {
                    float t = i / (float)clothes;
                    if (b.Chance(0.3f)) continue;
                    Vector3 hang = Vector3.Lerp(a, c, t) + Vector3.up * 1.46f + side * (i % 2 == 0 ? 0.3f : -0.3f);
                    b.Box(hang, Quaternion.LookRotation(direction), new Vector3(0.03f, 0.56f, b.Range(0.4f, 0.6f)), b.Pick(Swatch.ClothWhite, Swatch.ClothBlue, Swatch.ClothRed, Swatch.ClothYellow, Swatch.Denim));
                }
            }
        }

        public static void GardenBed(PoiBuild b, Vector3 position, float yaw, float width, float depth)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, width * 0.5f, depth * 0.5f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Horta", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Box(new Vector3(0f, 0.12f, side * (depth * 0.5f - 0.05f)), new Vector3(width, 0.36f, 0.1f), Swatch.PlankDark);
                        f.Box(new Vector3(side * (width * 0.5f - 0.05f), 0.12f, 0f), new Vector3(0.1f, 0.36f, depth - 0.2f), Swatch.PlankDark);
                    }
                    f.Faces(new Vector3(0f, 0.1f, 0f), new Vector3(width - 0.2f, 0.36f, depth - 0.2f), Swatch.Soil, PoiBuild.faceTop);
                }
                using (b.Role(PartRole.Vegetation))
                {
                    int rows = Mathf.Max(1, Mathf.FloorToInt((depth - 0.2f) / 0.5f));
                    int columns = Mathf.Max(1, Mathf.FloorToInt((width - 0.2f) / 0.45f));
                    Swatch crop = b.biome == Biome.Tundra ? Swatch.FrozenGrass : b.Pick(Swatch.CropGreen, Swatch.LeafLight);
                    for (int r = 0; r < rows; r++)
                    {
                        for (int c = 0; c < columns; c++)
                        {
                            Vector3 p = new Vector3(-width * 0.5f + 0.1f + (c + 0.5f) * (width - 0.2f) / columns, 0.28f, -depth * 0.5f + 0.1f + (r + 0.5f) * (depth - 0.2f) / rows);
                            f.Frustum(p, 0.13f, 0f, 0.3f, 4, (r + c) % 4 == 0 ? Swatch.ClothRed : crop);
                        }
                    }
                }
                f.Solid(new Vector3(0f, 0.15f, 0f), new Vector3(width, 0.3f, depth));
            }
        }

        public static void Dumpster(PoiBuild b, Vector3 position, float yaw, Swatch paint)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 0.95f, 0.6f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Cacamba", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) f.Box(new Vector3(0f, 0.62f, 0f), new Vector3(1.9f, 1.2f, 1.1f), paint);
                f.Box(new Vector3(0f, 1.26f, -0.04f), Quaternion.Euler(-6f, 0f, 0f), new Vector3(1.96f, 0.08f, 1.16f), PoiStyles.Darker(paint) == paint ? Swatch.MetalDark : PoiStyles.Darker(paint));
                for (int side = -1; side <= 1; side += 2) f.Box(new Vector3(side * 1.0f, 0.85f, 0f), new Vector3(0.1f, 0.12f, 0.5f), Swatch.MetalDark);
                f.Solid(new Vector3(0f, 0.65f, 0f), new Vector3(1.9f, 1.3f, 1.1f));
            }
            b.Obstacle(f.origin, 1.0f);
        }

        public static void Bollard(PoiBuild b, Vector3 position)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            using (b.Group("Balizador", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) b.Frustum(foot + Vector3.down * 0.1f, 0.11f, 0.1f, 0.85f, 6, Swatch.ConcreteDark);
                b.Frustum(foot + Vector3.up * 0.75f, 0.1f, 0.06f, 0.08f, 6, Swatch.ClothYellow);
                b.Collide(foot + Vector3.up * 0.4f, new Vector3(0.22f, 0.8f, 0.22f));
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

        public static void HitchingRail(PoiBuild b, Vector3 position, float yaw)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            using (b.Group("Amarrador", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    using (b.Role(PartRole.Embedded)) f.Box(new Vector3(side * 1.0f, 0.49f, 0f), new Vector3(0.12f, 1.18f, 0.12f), Swatch.WoodDark);
                }
                f.Box(new Vector3(0f, 0.97f, 0f), new Vector3(2.3f, 0.1f, 0.05f), Swatch.WoodLight);
                f.Solid(new Vector3(0f, 0.5f, 0f), new Vector3(2.3f, 1.0f, 0.14f));
            }
        }

        public static void Shrub(PoiBuild b, Vector3 position, float scale)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            Swatch leaf = b.biome == Biome.Desert ? Swatch.DryBush : b.biome == Biome.Tundra ? Swatch.FrozenGrass : Swatch.BushGreen;
            using (b.Group("Arbusto", PartRole.Vegetation))
            {
                b.Blob(foot + Vector3.up * 0.3f * scale, new Vector3(0.6f, 0.45f, 0.55f) * scale, 0.15f, leaf);
                if (b.biome == Biome.Tundra) b.Blob(foot + Vector3.up * 0.62f * scale, new Vector3(0.42f, 0.16f, 0.4f) * scale, 0.1f, Swatch.Snow);
            }
        }
    }
}
