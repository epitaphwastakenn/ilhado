using UnityEngine;

namespace Ilhado
{
    public static class FallShapes
    {
        const float pull = 9.81f;
        const float foamLift = 0.014f;

        public static float Time(float drop) => Mathf.Sqrt(2f * Mathf.Max(0.05f, drop) / pull);

        public static void Curtain(SheetKit kit, WaterFall fall, Vector3 origin, float glow, int seed)
        {
            float phase = WorldNoise.Hash01(seed, 5, 11) * 40f;
            if (fall.kind == FallKind.Jet)
            {
                Ribbon(kit, fall, origin, fall.side, 0f, fall.width, phase, glow);
                Ribbon(kit, fall, origin, fall.way, 0f, fall.width, phase + 3f, glow);
                return;
            }
            if (fall.kind == FallKind.Bell)
            {
                Bell(kit, fall, origin, phase, glow);
                return;
            }
            Sheet(kit, fall, origin, 0f, 1f, 0f, phase, 1f, glow);
            Sheet(kit, fall, origin, 0f, 0.86f, 0.07f, phase + 9f, 0.75f, glow);
            Sheet(kit, fall, origin, fall.width * 0.36f, 0.3f, 0.12f, phase + 17f, 0.8f, glow);
            Sheet(kit, fall, origin, fall.width * -0.33f, 0.34f, -0.05f, phase + 23f, 0.8f, glow);
            if (fall.drop < 1.5f) return;
            for (int i = -1; i <= 1; i++) Ribbon(kit, fall, origin, fall.way, fall.width * 0.3f * i, 0.42f, phase + 31f + i * 7f, glow);
        }

        static void Sheet(SheetKit kit, WaterFall fall, Vector3 origin, float across, float share, float ahead, float phase, float cover, float glow)
        {
            int rows = Mathf.Clamp(Mathf.CeilToInt(fall.drop * 2.5f), 6, 16);
            const int columns = 6;
            float time = Time(fall.drop);
            float grain = Mathf.Lerp(4.6f, 2.6f, Mathf.InverseLerp(0.6f, 7f, fall.drop));
            int start = kit.points.Count;
            for (int row = -1; row <= rows; row++)
            {
                float u = Mathf.Max(0f, row / (float)rows);
                Vector3 middle = fall.Along(u) - origin;
                if (row < 0) middle -= fall.way * 0.25f;
                float wide = fall.width * share * Mathf.Lerp(1f, 0.88f, Mathf.Sin(u * Mathf.PI) * 0.7f);
                for (int column = 0; column <= columns; column++)
                {
                    float k = column / (float)columns * 2f - 1f;
                    Vector3 point = middle + fall.side * (across + k * wide * 0.5f) + fall.way * (ahead * u + (1f - k * k) * 0.05f * u);
                    float edge = Mathf.Lerp(Mathf.Clamp01((1f - Mathf.Abs(k)) * 2.4f + 0.32f), 1f - Mathf.Abs(k) * 0.96f, Mathf.Clamp01(u * 1.7f));
                    kit.Point(point, new Color(Mathf.Lerp(0.25f, 1f, u * 2.2f), 0.35f, 0f, cover * Mathf.Lerp(1f, 0.45f, Mathf.InverseLerp(0.86f, 1f, u))), new Vector4(k * wide * 0.5f + across + phase, u * time - (row < 0 ? 0.12f : 0f), edge, 1f), new Vector4(grain - 1f, 0f, glow, 0f));
                }
            }
            Weave(kit, start, rows + 1, columns);
        }

        public static void Stream(SheetKit kit, WaterFall fall, Vector3 origin, float glow, int seed)
        {
            const int columns = 8;
            const float pace = 1.15f;
            int rows = Mathf.Clamp(Mathf.CeilToInt(fall.reach * 2f), 3, 60);
            float phase = WorldNoise.Hash01(seed, 5, 11) * 40f;
            int start = kit.points.Count;
            for (int row = 0; row <= rows; row++)
            {
                float u = row / (float)rows;
                Vector3 middle = fall.lip - origin + fall.way * (fall.reach * u) + Vector3.down * (fall.drop * u) + Vector3.up * foamLift;
                float ends = Mathf.Clamp01(Mathf.Min(u, 1f - u) * fall.reach / 0.35f);
                for (int column = 0; column <= columns; column++)
                {
                    float k = column / (float)columns * 2f - 1f;
                    float bank = (1f - Mathf.Abs(k)) * fall.width * 0.5f;
                    kit.Point(middle + fall.side * (k * fall.width * 0.5f), new Color(0.16f, Mathf.Lerp(0.62f, 0.4f, Mathf.Clamp01(bank * 3f)), 0f, ends * 0.9f), new Vector4(k * fall.width * 0.5f + phase, u * fall.reach / pace, bank * 1.4f, 0f), new Vector4(1.6f, 0f, glow, 0f));
                }
            }
            Weave(kit, start, rows, columns);
        }

        static void Ribbon(SheetKit kit, WaterFall fall, Vector3 origin, Vector3 side, float across, float width, float phase, float glow)
        {
            const int rows = 9;
            float time = Time(fall.drop);
            int start = kit.points.Count;
            for (int row = 0; row <= rows; row++)
            {
                float u = row / (float)rows;
                Vector3 middle = fall.Along(u) - origin;
                middle += fall.side * across;
                float half = width * Mathf.Lerp(0.5f, 0.82f, u);
                for (int column = 0; column <= 2; column++)
                {
                    float k = column - 1f;
                    kit.Point(middle + side * (k * half), new Color(1f, 0.4f, 0f, Mathf.Lerp(1f, 0.85f, u)), new Vector4(k * half + phase, u * time, 1f - Mathf.Abs(k) * 0.9f, 1f), new Vector4(6f, 0f, glow, 0f));
                }
            }
            Weave(kit, start, rows, 2);
        }

        static void Bell(SheetKit kit, WaterFall fall, Vector3 origin, float phase, float glow)
        {
            const int around = 28;
            const int rows = 7;
            float time = Time(fall.drop);
            int start = kit.points.Count;
            for (int row = 0; row <= rows; row++)
            {
                float u = row / (float)rows;
                float radius = fall.width + fall.reach * u;
                for (int i = 0; i <= around; i++)
                {
                    float angle = i * Mathf.PI * 2f / around;
                    Vector3 point = fall.lip - origin + new Vector3(Mathf.Cos(angle) * radius, -fall.drop * u * u, Mathf.Sin(angle) * radius);
                    kit.Point(point, new Color(Mathf.Lerp(0.5f, 1f, u * 2f), 0.3f, 0f, Mathf.Lerp(0.9f, 0.7f, u)), new Vector4(Mathf.Abs(angle - Mathf.PI) * (fall.width + fall.reach * 0.5f) + phase, u * time, 0.8f, 1f), new Vector4(5.5f, 0f, glow, 0f));
                }
            }
            Weave(kit, start, rows, around);
        }

        public static void Disc(SheetKit kit, Vector3 center, Vector3 side, float width, float radius, float level, float foam, float ring, float glow, float grain, in WaterBasin basin, bool bounded, Vector3 origin)
        {
            const int around = 32;
            const int rows = 9;
            int start = kit.points.Count;
            for (int row = 0; row <= rows; row++)
            {
                float share = row / (float)rows;
                for (int i = 0; i <= around; i++)
                {
                    float angle = i * Mathf.PI * 2f / around;
                    var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    float lean = Vector3.Dot(way, side);
                    float room = bounded ? basin.Room(center, way, radius + width * 0.5f) : radius + width * 0.5f;
                    float reach = Mathf.Min(room - 0.02f, share * radius + Mathf.Abs(lean) * width * 0.5f * Mathf.Min(1f, share * 3f));
                    reach = Mathf.Max(0f, reach);
                    float fade = Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.55f, 1f, share));
                    var seat = new Vector3(center.x + way.x * reach, level, center.z + way.z * reach) - origin;
                    kit.Point(seat, new Color(0f, foam * Mathf.Pow(1f - share, 1.3f) * Mathf.Lerp(0.45f, 1f, Mathf.Clamp01(share * 4f)), 0f, fade), new Vector4(way.x * reach, way.z * reach, 0.6f, 0f), new Vector4(grain, ring * Mathf.Lerp(1f, 0.35f, share), glow, 1f));
                }
            }
            Weave(kit, start, rows, around);
        }

        public static void Puffs(SheetKit mist, WaterFall fall, Vector3 origin, System.Random random)
        {
            float power = Mathf.Clamp(Mathf.Sqrt(fall.drop) * Mathf.Lerp(0.5f, 1f, Mathf.Clamp01(fall.flow)), 0.3f, 2.8f);
            int count = Mathf.Clamp(Mathf.RoundToInt(3f + fall.flow * power * 2.2f), 3, 11);
            for (int i = 0; i < count; i++)
            {
                float spread = Next(random, -0.5f, 0.5f);
                Vector3 seat = fall.foot + fall.side * (spread * fall.width) + fall.way * Next(random, -0.15f, 0.35f) * power - origin;
                Vector3 drift = fall.side * (spread * power * 0.8f) + fall.way * (Next(random, 0f, 0.7f) * power) + Vector3.up * (Next(random, 0.15f, 0.6f) * power);
                mist.Board(seat, new Color(0.7f, 0.86f, 0.92f, (float)random.NextDouble()), Next(random, 0.28f, 0.5f) * power, Next(random, 0.28f, 0.5f), new Vector4(drift.x, drift.y, drift.z, 0.8f));
            }
        }

        static float Next(System.Random random, float low, float high) => low + (float)random.NextDouble() * (high - low);

        public static void Weave(SheetKit kit, int start, int rows, int columns)
        {
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    int a = start + row * (columns + 1) + column;
                    kit.Quad(a, a + 1, a + columns + 2, a + columns + 1);
                }
            }
        }

        public static Mesh Bake(SheetKit kit, string name)
        {
            var mesh = new Mesh { name = name };
            Fill(mesh, kit);
            mesh.RecalculateBounds();
            return mesh;
        }

        public static void Fill(Mesh mesh, SheetKit kit)
        {
            mesh.SetVertices(kit.points);
            mesh.SetColors(kit.colors);
            mesh.SetUVs(0, kit.first);
            mesh.SetUVs(1, kit.second);
            mesh.SetTriangles(kit.indices, 0, false);
        }
    }
}
