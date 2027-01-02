using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FarmSoil
    {
        public const int variants = 3;
        const int wide = 12;
        const int deep = 10;
        const float half = CropBook.tileSize * 0.5f;
        const float buried = -0.34f;

        static readonly Mesh[] made = new Mesh[variants * 2];

        static readonly List<Vector3> points = new List<Vector3>();
        static readonly List<Vector2> paints = new List<Vector2>();
        static readonly List<int> corners = new List<int>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => System.Array.Clear(made, 0, made.Length);

        public static Mesh Shape(ushort id, bool wet)
        {
            int at = id % variants + (wet ? variants : 0);
            if (made[at] == null) made[at] = Build(id % variants, wet);
            return made[at];
        }

        static float Ridge(float x) => 0.055f + 0.05f * Mathf.Cos(Mathf.PI * 2f * (Mathf.Abs(x) - 0.375f) / 0.75f);

        static Mesh Build(int variant, bool wet)
        {
            var random = new System.Random(71 + variant * 13);
            float Next() => (float)random.NextDouble();
            points.Clear();
            paints.Clear();
            corners.Clear();
            Swatch dark = wet ? Swatch.RootDark : Swatch.Soil;
            Swatch low = wet ? Swatch.CharLeatherDark : Swatch.RootDark;
            Swatch light = wet ? Swatch.RootDark : Swatch.Leather;
            var grid = new Vector3[wide + 1, deep + 1];
            for (int i = 0; i <= wide; i++)
            {
                for (int k = 0; k <= deep; k++)
                {
                    float x = -half + CropBook.tileSize * i / wide;
                    float z = -half + CropBook.tileSize * k / deep;
                    bool rim = i == 0 || k == 0 || i == wide || k == deep;
                    float y = Ridge(x) + (rim ? 0f : (Next() - 0.5f) * 0.035f);
                    grid[i, k] = new Vector3(x + (i == 0 || i == wide ? 0f : (Next() - 0.5f) * 0.05f), y, z + (k == 0 || k == deep ? 0f : (Next() - 0.5f) * 0.06f));
                }
            }
            for (int i = 0; i < wide; i++)
            {
                float middle = Mathf.Abs(Mathf.Abs(-half + CropBook.tileSize * (i + 0.5f) / wide) - 0.375f);
                for (int k = 0; k < deep; k++) Quad(grid[i, k], grid[i, k + 1], grid[i + 1, k + 1], grid[i + 1, k], middle > 0.24f ? low : Next() < 0.1f ? light : dark);
            }
            var rimLine = new List<Vector3>();
            for (int i = 0; i < wide; i++) rimLine.Add(grid[i, 0]);
            for (int k = 0; k < deep; k++) rimLine.Add(grid[wide, k]);
            for (int i = wide; i > 0; i--) rimLine.Add(grid[i, deep]);
            for (int k = deep; k > 0; k--) rimLine.Add(grid[0, k]);
            int count = rimLine.Count;
            var bank = new Vector3[count];
            var foot = new Vector3[count];
            var root = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                Vector3 edge = rimLine[i];
                Vector3 way = new Vector3(Mathf.Abs(edge.x) > half - 0.01f ? Mathf.Sign(edge.x) : edge.x * 0.15f, 0f, Mathf.Abs(edge.z) > half - 0.01f ? Mathf.Sign(edge.z) : edge.z * 0.15f).normalized;
                float spread = 0.1f + 0.15f * Next() + 0.05f * Mathf.Sin(i * 0.9f + variant * 2f);
                bank[i] = edge + way * (spread * 0.5f) + Vector3.up * (-edge.y * 0.55f - 0.012f + (Next() - 0.4f) * 0.022f);
                foot[i] = edge + way * spread + Vector3.up * (-edge.y - 0.1f);
                root[i] = new Vector3(foot[i].x, buried, foot[i].z);
            }
            for (int i = 0; i < count; i++)
            {
                int j = (i + 1) % count;
                Quad(rimLine[i], rimLine[j], bank[j], bank[i], Next() < 0.25f ? light : dark);
                Quad(bank[i], bank[j], foot[j], foot[i], Next() < 0.3f ? low : dark);
                Quad(foot[i], foot[j], root[j], root[i], dark);
            }
            for (int i = 0; i < 20; i++)
            {
                int at = random.Next(count);
                Vector3 edge = rimLine[at];
                Vector3 way = foot[at] - edge;
                way.y = 0f;
                float away = 0.35f + Next() * 1.05f;
                Clod(new Vector3(edge.x, Mathf.Lerp(-0.005f, -0.045f, away), edge.z) + way * away + new Vector3(Next() - 0.5f, 0f, Next() - 0.5f) * 0.07f, 0.014f + Next() * 0.024f, i % 3 == 0 ? light : dark, Next() * 6f);
            }
            for (int i = 0; i < 6; i++)
            {
                float x = (Next() - 0.5f) * 1.3f;
                Clod(new Vector3(x, Ridge(x), (Next() - 0.5f) * 1.3f), 0.02f + Next() * 0.016f, i % 2 == 0 ? light : low, Next() * 6f);
            }
            var mesh = new Mesh { name = "TerraArada" + variant + (wet ? "Molhada" : "Seca") };
            mesh.SetVertices(points);
            mesh.SetUVs(0, paints);
            mesh.SetTriangles(corners, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        static void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Swatch tone)
        {
            Face(a, b, c, tone);
            Face(a, c, d, tone);
        }

        static void Face(Vector3 a, Vector3 b, Vector3 c, Swatch tone)
        {
            int first = points.Count;
            Vector2 paint = Palette.Uv(tone);
            points.Add(a);
            points.Add(b);
            points.Add(c);
            for (int i = 0; i < 3; i++)
            {
                paints.Add(paint);
                corners.Add(first + i);
            }
        }

        static void Clod(Vector3 place, float size, Swatch tone, float spin)
        {
            Vector3 top = place + Vector3.up * size * 0.8f;
            Vector3 low = place - Vector3.up * size * 0.7f;
            for (int i = 0; i < 5; i++)
            {
                Vector3 a = place + Round(spin + i * Mathf.PI * 0.4f) * size * (1f + 0.3f * (i % 2));
                Vector3 b = place + Round(spin + (i + 1) * Mathf.PI * 0.4f) * size * (1f + 0.3f * ((i + 1) % 5 % 2));
                Face(top, b, a, tone);
                Face(low, a, b, tone);
            }
        }

        static Vector3 Round(float turn) => new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
    }
}
