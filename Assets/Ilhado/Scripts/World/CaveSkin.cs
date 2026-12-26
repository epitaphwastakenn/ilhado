using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class CavePaint
    {
        public readonly List<Color32> colors = new List<Color32>();
        public readonly List<Vector4> lights = new List<Vector4>();
        public readonly List<Vector4> earths = new List<Vector4>();
        public readonly List<Vector2> dusts = new List<Vector2>();
        public readonly List<bool> bare = new List<bool>();

        public void Add(Color32 color, Vector4 light, Vector4 earth, float dust, float soft = 0f, bool plain = false)
        {
            colors.Add(color);
            lights.Add(light);
            earths.Add(earth);
            dusts.Add(new Vector2(dust, soft));
            bare.Add(plain);
        }
    }

    public partial class TerrainGenerator
    {
        sealed class CaveGround : ICaveGround
        {
            readonly TerrainGenerator terrain;

            public CaveGround(TerrainGenerator terrain) => this.terrain = terrain;

            public float Surface(float x, float z) => terrain.RawSurface(x, z);

            public float Floor(float x, float z) => terrain.GetHeight(x, z);

            public Vector3 SurfaceNormal(float x, float z) => terrain.SmoothNormal(terrain.surfaceHeights, x, z, cliffFacet);

            public Vector3 FloorNormal(float x, float z) => terrain.SmoothNormal(terrain.heights, x, z, 0f);
        }

        struct CaveTint
        {
            public Color dark;
            public Color middle;
            public Color light;
            public Color ledge;
            public Color floorNear;
            public Color floorFar;
            public Color path;
            public float ledgeShare;
            public float layers;
            public float glow;
        }

        static readonly CaveTint[] caveTints =
        {
            new CaveTint { dark = Blend(Swatch.BasaltDark, Swatch.Basalt, 0.7f), middle = Blend(Swatch.Basalt, Swatch.BasaltLight, 0.8f), light = Blend(Swatch.BasaltLight, Swatch.Scree, 0.85f), ledge = Blend(Swatch.MossRock, Swatch.GrassDark, 0.55f), floorNear = Tint(Swatch.Mud), floorFar = Tint(Swatch.Cinder), path = Tint(Swatch.Gravel), ledgeShare = 0.92f, layers = 0.18f, glow = 1f },
            new CaveTint { dark = Tint(Swatch.SlateDark), middle = Tint(Swatch.SlateRock), light = Tint(Swatch.TundraRock), ledge = Tint(Swatch.Snow), floorNear = Tint(Swatch.SnowShadow), floorFar = Tint(Swatch.SlateRock), path = Tint(Swatch.Gravel), ledgeShare = 1f, layers = 0.3f, glow = 1f },
            new CaveTint { dark = Tint(Swatch.IceDark), middle = Tint(Swatch.GlacierBlue), light = Tint(Swatch.GlacierIce), ledge = Tint(Swatch.Snow), floorNear = Tint(Swatch.SnowShadow), floorFar = Tint(Swatch.IceDark), path = Tint(Swatch.SnowMid), ledgeShare = 1f, layers = 0.25f, glow = 1.4f },
            new CaveTint { dark = Tint(Swatch.RedRockDark), middle = Tint(Swatch.RedRock), light = Tint(Swatch.Sandstone), ledge = Tint(Swatch.DesertSandDark), floorNear = Tint(Swatch.DesertSandDark), floorFar = Tint(Swatch.Clay), path = Tint(Swatch.Sandstone), ledgeShare = 0.55f, layers = 1f, glow = 1f },
            new CaveTint { dark = Tint(Swatch.CavernRockDark), middle = Tint(Swatch.CavernRock), light = Blend(Swatch.CavernRock, Swatch.CavernRockLight, 0.55f), ledge = Blend(Swatch.CavernRockLight, Swatch.CavernMossDark, 0.6f), floorNear = Tint(Swatch.CavernRock), floorFar = Tint(Swatch.CavernRockDark), path = Tint(Swatch.CavernRockLight), ledgeShare = 0.55f, layers = 0.35f, glow = 1f }
        };

        CaveTint TintOf(CaveLayout layout) => caveTints[biome == Biome.Cavern ? caveTints.Length - 1 : (int)layout.rock];

        public static void CaveTones(CaveRock rock, bool cavern, out Color dark, out Color middle, out Color light)
        {
            CaveTint tint = caveTints[cavern ? caveTints.Length - 1 : (int)rock];
            dark = tint.dark;
            middle = tint.middle;
            light = tint.light;
        }

        static Color Tint(Swatch swatch) => Palette.ColorOf(swatch);

        static Color Blend(Swatch from, Swatch to, float share) => Color.Lerp(Tint(from), Tint(to), share);

        static float Ramp(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }

        Vector3 SmoothNormal(float[] source, float x, float z, float faceted)
        {
            Locate(x, z, out int index, out float fx, out float fz);
            int i = index % verts;
            int j = index / verts;
            Vector3 low = Vector3.Lerp(SlopeNormal(source, i, j), SlopeNormal(source, i + 1, j), fx);
            Vector3 high = Vector3.Lerp(SlopeNormal(source, i, j + 1), SlopeNormal(source, i + 1, j + 1), fx);
            Vector3 smooth = Vector3.Lerp(low, high, fz);
            if (faceted <= 0f) return smooth.normalized;
            float h00 = source[index];
            float h10 = source[index + 1];
            float h01 = source[index + verts];
            float h11 = source[index + verts + 1];
            float riseX = fx >= fz ? h10 - h00 : h11 - h01;
            float riseZ = fx >= fz ? h11 - h10 : h01 - h00;
            Vector3 face = new Vector3(-riseX / step, 1f, -riseZ / step).normalized;
            return Vector3.Lerp(smooth, face, Mathf.InverseLerp(0.86f, 0.6f, face.y) * faceted).normalized;
        }

        static float CaveOcclusion(CaveMesher mesher, Vector3 point, Vector3 normal)
        {
            float near = Mathf.Clamp01(-mesher.Field(point + normal * 0.7f) / 0.7f);
            float middle = Mathf.Clamp01(-mesher.Field(point + normal * 1.6f) / 1.6f);
            float far = Mathf.Clamp01(-mesher.Field(point + normal * 3f) / 3f);
            return Mathf.Clamp01(0.28f + near * 0.3f + middle * 0.28f + far * 0.2f);
        }

        static float Daylight(CaveLayout layout, Vector3 point, Vector3 normal, float depth)
        {
            float fall = 0.4f + 0.6f * Mathf.Exp(-Mathf.Max(0f, depth - 1f) / 6.5f);
            Vector3 toward = Vector3.up;
            float best = float.MaxValue;
            for (int m = 0; m < layout.mouths.Count; m++)
            {
                Vector3 way = layout.mouths[m].position + Vector3.up * 1.6f - point;
                if (way.sqrMagnitude >= best) continue;
                best = way.sqrMagnitude;
                toward = way;
            }
            float facing = 0.5f + 0.5f * Vector3.Dot(toward.normalized, normal);
            float up = 0.5f + 0.5f * normal.y;
            float share = Mathf.Exp(-Mathf.Max(0f, depth) / 22f);
            return fall * (0.52f + 0.9f * facing * facing * share + 0.32f * up * up) * caveTints[(int)layout.rock].glow;
        }

        CavePaint PaintSurface(CaveBuild build, CaveMesher mesher, CaveSurface surface, List<CaveRect> rects)
        {
            CaveLayout layout = build.layout;
            int count = surface.vertices.Count;
            var paint = new CavePaint();
            CaveTint tint = TintOf(layout);
            for (int v = 0; v < count; v++)
            {
                Vector3 point = surface.vertices[v];
                Vector3 normal = surface.normals[v];
                CavePart part = surface.parts[v];
                float gap = surface.gaps[v];
                float rim = surface.rims[v];
                float depth = layout.Depth(point.x, point.z);
                float wide = CaveLayout.Value(point.x * 0.12f, point.y * 0.15f, point.z * 0.12f, layout.seed + 5);
                float fine = CaveLayout.Value(point.x * 0.42f, point.y * 0.42f, point.z * 0.42f, layout.seed + 9);
                float tone = wide * 0.68f + fine * 0.32f;
                float carve = RawSurface(point.x, point.z) - GetHeight(point.x, point.z);
                TryGroundColorAt(point.x, point.z, out Color earth);
                float rocky;
                Color color;
                float facet;
                float open;
                float dust = 0f;
                bool bare = false;
                float outdoors = Ramp(4f, -1f, depth) * tint.ledgeShare;
                if (part == CavePart.Top)
                {
                    rocky = Mathf.Max(Ramp(2.4f, 0.9f, gap + (tone - 0.5f) * 1.6f) * Ramp(0.4f, 1.8f, carve), Ramp(1.3f, 0.2f, rim + (tone - 0.5f) * 1.2f)) * Ramp(0f, 1.6f, RectEdge(rects, point.x, point.z));
                    color = RockTint(tint, normal, tone, 0f);
                    facet = rocky;
                    open = 1f;
                    dust = outdoors;
                    bare = rocky < 0.004f;
                }
                else if (part == CavePart.Floor)
                {
                    float outside = Ramp(1.5f, -4f, depth + (tone - 0.5f) * 3f);
                    float beside = Ramp(-1.7f, -0.35f, gap + (fine - 0.5f) * 0.9f) * Ramp(0.3f, 1.2f, carve);
                    color = Color.Lerp(FloorTint(layout, tint, point, tone, depth), RockTint(tint, Vector3.right, tone * 0.7f, Ramp(2f, 14f, depth)), beside);
                    rocky = Mathf.Max(1f - outside, beside);
                    facet = 0f;
                    open = Ramp(6f, -0.5f, depth);
                    bare = outside > 0.996f && beside < 0.004f;
                }
                else
                {
                    rocky = Mathf.Max(Mathf.Max(Ramp(0.3f, 1.1f, carve), Ramp(0.7f, 0.35f, normal.y) * Ramp(0.05f, 0.3f, carve)), Ramp(0.7f, 0f, rim));
                    color = RockTint(tint, normal, tone, Ramp(2f, 14f, depth));
                    facet = rocky;
                    open = Ramp(5.5f, -0.5f, depth);
                    dust = outdoors * Mathf.Max(Ramp(1f, 0f, rim), Ramp(0.5f, 1.2f, point.y - GetHeight(point.x, point.z)));
                }
                float shade = part == CavePart.Top && gap > 3.2f && rim > 1.6f ? 1f : CaveOcclusion(mesher, point, normal);
                if (depth < 6f) shade *= BoulderShade(build.boulders, point);
                shade = Mathf.Lerp(1f, shade, rocky);
                float dim = Mathf.Lerp(1f, 0.72f + 0.28f * shade, rocky);
                paint.Add(new Color(color.r * dim, color.g * dim, color.b * dim, shade), new Vector4(open, Daylight(layout, point, normal, depth), facet, part == CavePart.Floor ? 0f : tint.layers), new Vector4(earth.r, earth.g, earth.b, rocky), dust, part == CavePart.Floor ? 1f : 0f, bare);
            }
            return paint;
        }

        void AppendDecor(CaveBuild build, MeshKit kit, bool stony, CaveSurface surface, CavePaint paint)
        {
            CaveLayout layout = build.layout;
            CaveTint tint = TintOf(layout);
            int start = surface.vertices.Count;
            var swatches = new List<Vector2>(kit.vertexCount);
            if (stony) build.stoneFirst = surface.triangles.Count;
            else build.decorFirst = surface.triangles.Count;
            kit.CopyTo(surface.vertices, surface.normals, swatches, surface.triangles);
            for (int i = 0; i < swatches.Count; i++)
            {
                Vector3 point = surface.vertices[start + i];
                Vector3 normal = surface.normals[start + i];
                float depth = layout.Depth(point.x, point.z);
                float above = point.y - GetHeight(point.x, point.z);
                float shade = Mathf.Lerp(0.6f, 1f, Mathf.Clamp01(above * 1.6f + 0.1f)) * Mathf.Lerp(0.8f, 1f, Mathf.Clamp01(normal.y + 1f));
                Color color = stony ? RockTint(tint, normal, 0.62f + CaveLayout.Value(point.x * 0.4f, point.y * 0.4f, point.z * 0.4f, layout.seed + 9) * 0.3f, Ramp(2f, 14f, depth) * 0.5f) : (Color)Palette.At(swatches[i]);
                surface.gaps.Add(5f);
                surface.rims.Add(5f);
                surface.parts.Add(CavePart.Ghost);
                paint.Add(new Color(color.r, color.g, color.b, shade), new Vector4(Ramp(5.5f, -0.5f, depth), Daylight(layout, point, normal, depth), 0f, stony ? tint.layers * 0.5f : 0f), new Vector4(0f, 0f, 0f, 1f), 0f);
            }
        }

        static float RectEdge(List<CaveRect> rects, float x, float z)
        {
            for (int r = 0; r < rects.Count; r++)
            {
                CaveRect rect = rects[r];
                if (rect.Contains(x, z, 0.01f)) return Mathf.Min(Mathf.Min(x - rect.minX, rect.maxX - x), Mathf.Min(z - rect.minZ, rect.maxZ - z));
            }
            return 0f;
        }

        static Color RockTint(CaveTint tint, Vector3 normal, float tone, float deep)
        {
            Color color = Color.Lerp(tint.dark, tint.middle, Ramp(0.24f, 0.52f, tone));
            color = Color.Lerp(color, tint.light, Ramp(0.5f, 0.78f, tone));
            color = Color.Lerp(color, tint.dark, deep * 0.3f);
            return normal.y < 0f ? Color.Lerp(color, tint.dark, -normal.y * 0.3f) : color;
        }

        static Color FloorTint(CaveLayout layout, CaveTint tint, Vector3 point, float tone, float depth)
        {
            Color color = Color.Lerp(tint.floorNear, tint.floorFar, Ramp(2f, 12f, depth + (tone - 0.5f) * 8f));
            color = Color.Lerp(color, tint.dark, Ramp(0.55f, 0.85f, tone) * 0.35f);
            float trail = float.MaxValue;
            for (int t = 0; t < layout.tunnels.Count; t++)
            {
                if (layout.tunnels[t].Column(point.x, point.z, out float radial, out float _, out float _, out float _)) trail = Mathf.Min(trail, radial);
            }
            return Color.Lerp(color, tint.path, Ramp(1.9f, 0.5f, trail + (tone - 0.5f) * 1.2f) * 0.5f);
        }
    }
}
