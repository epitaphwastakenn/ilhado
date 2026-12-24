using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        struct CaveBoulder
        {
            public CaveRockShape shape;
            public Matrix4x4 matrix;
            public Matrix4x4 inverse;
            public Vector3 center;
            public Vector3 radii;
            public bool solid;
            public bool deep;
            public float tone;
        }

        struct CaveRim
        {
            public Vector3 point;
            public Vector3 outward;
            public float height;
            public bool valid;
        }

        const int rimRays = 72;

        public CaveRockKit caveRocks;

        static float PortalRoll(Vector3 point, int salt) => WorldNoise.Hash01(Mathf.RoundToInt(point.x * 20f), Mathf.RoundToInt(point.z * 20f), salt);

        CaveRockShape PickRock(CaveRockForm form, float roll)
        {
            if (caveRocks == null || caveRocks.shapes == null) return null;
            int count = 0;
            for (int i = 0; i < caveRocks.shapes.Length; i++)
            {
                if (caveRocks.shapes[i].form == form) count++;
            }
            if (count == 0) return null;
            int target = Mathf.Min(count - 1, (int)(roll * count));
            for (int i = 0; i < caveRocks.shapes.Length; i++)
            {
                if (caveRocks.shapes[i].form != form) continue;
                if (target-- == 0) return caveRocks.shapes[i];
            }
            return null;
        }

        bool AddBoulder(CaveBuild build, CaveRockForm form, Vector3 center, Quaternion rotation, Vector3 radii, float roll, bool solid, bool deep)
        {
            CaveRockShape shape = PickRock(form, roll) ?? PickRock(CaveRockForm.Shard, roll);
            if (shape == null) return false;
            var scale = new Vector3(radii.x / shape.half.x, radii.y / shape.half.y, radii.z / shape.half.z);
            float mirror = roll * 7.3f % 1f < 0.5f ? 1f : -1f;
            scale.x *= mirror;
            Matrix4x4 matrix = Matrix4x4.TRS(center, rotation, scale);
            build.boulders.Add(new CaveBoulder { shape = shape, matrix = matrix, inverse = matrix.inverse, center = center, radii = radii, solid = solid, deep = deep, tone = PortalRoll(center, 71) - 0.5f });
            return true;
        }

        CaveRim[] TraceRim(CaveLayout layout, CaveMouth mouth)
        {
            var rim = new CaveRim[rimRays];
            Vector3 center = Vector3.Lerp(mouth.position, mouth.trench, 0.45f);
            if (layout.Distance(new Vector3(center.x, RawSurface(center.x, center.z), center.z)) > 0f) return rim;
            float start = Mathf.Atan2(mouth.outward.y, mouth.outward.x);
            for (int k = 0; k < rimRays; k++)
            {
                float angle = start + k * Mathf.PI * 2f / rimRays;
                var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                float low = 0f;
                float high = 0f;
                while (high < 20f)
                {
                    high += 0.4f;
                    if (SurfaceGap(layout, center + way * high) > 0f) break;
                    low = high;
                }
                if (high >= 20f) continue;
                for (int pass = 0; pass < 5; pass++)
                {
                    float middle = (low + high) * 0.5f;
                    if (SurfaceGap(layout, center + way * middle) > 0f) high = middle;
                    else low = middle;
                }
                Vector3 point = center + way * high;
                point.y = RawSurface(point.x, point.z);
                Vector3 inner = center + way * Mathf.Max(0f, high - 0.8f);
                rim[k] = new CaveRim { point = point, outward = RimOutward(layout, point, way), height = point.y - GetHeight(inner.x, inner.z), valid = true };
            }
            return rim;
        }

        float SurfaceGap(CaveLayout layout, Vector3 point) => layout.Distance(new Vector3(point.x, RawSurface(point.x, point.z), point.z));

        Vector3 RimOutward(CaveLayout layout, Vector3 point, Vector3 fallback)
        {
            const float delta = 0.5f;
            float dx = SurfaceGap(layout, point + Vector3.right * delta) - SurfaceGap(layout, point - Vector3.right * delta);
            float dz = SurfaceGap(layout, point + Vector3.forward * delta) - SurfaceGap(layout, point - Vector3.forward * delta);
            var way = new Vector3(dx, 0f, dz);
            return way.sqrMagnitude > 0.0001f ? way.normalized : fallback;
        }

        void FramePortal(CaveBuild build, CaveMouth mouth, int index)
        {
            CaveRim[] rim = TraceRim(build.layout, mouth);
            bool solid = worldGeneration >= 2;
            float girth = solid ? 1.35f : 1.05f;
            float left = Mathf.Lerp(0.85f, 1.3f, PortalRoll(mouth.position, 41));
            float right = Mathf.Lerp(0.85f, 1.3f, PortalRoll(mouth.position, 42));
            var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
            var centers = new List<Vector3>();
            var radii = new List<float>();
            for (int k = 0; k <= rimRays; k++)
            {
                CaveRim spot = rim[k % rimRays];
                float weight = spot.valid ? Ramp(0.25f, 1.7f, spot.height) : 0f;
                if (spot.height < 1.7f && WalkwayDistance(build.layout, spot.point.x, spot.point.z) < 0.1f) weight = 0f;
                if (weight <= 0.02f)
                {
                    CloseCollar(build, centers, radii, index);
                    continue;
                }
                float brow = Ramp(0.55f, 0.95f, spot.height / mouth.height);
                float share = k < rimRays / 2 ? left : right;
                float radius = girth * weight * Mathf.Lerp(share, 1.3f, brow) * Mathf.Lerp(0.8f, 1.2f, CaveLayout.Value(k * 0.31f, 3.3f, 0.7f, build.layout.seed + index));
                Vector3 center = spot.point + spot.outward * (radius * Mathf.Lerp(0.62f, 0.1f, brow)) + Vector3.up * (radius * Mathf.Lerp(0.05f, 0.35f, brow)) + outward * (radius * brow * 0.75f);
                centers.Add(center);
                radii.Add(radius);
                if (solid && k % 3 == 0 && WalkwayDistance(build.layout, center.x, center.z) > 0.3f) AddObstacle(center, radius * 0.85f);
            }
            CloseCollar(build, centers, radii, index);
            ScatterRocks(build, mouth, rim, solid);
            PlantPortal(build, rim);
        }

        static void CloseCollar(CaveBuild build, List<Vector3> centers, List<float> radii, int index)
        {
            if (centers.Count >= 3)
            {
                var collar = new CaveCollar { centers = centers.ToArray(), radii = radii.ToArray(), seed = build.layout.seed + 101 + index };
                collar.Seal();
                build.collars.Add(collar);
            }
            centers.Clear();
            radii.Clear();
        }

        void ScatterRocks(CaveBuild build, CaveMouth mouth, CaveRim[] rim, bool solid)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                bool footed = false;
                float travelled = 0f;
                float next = 2f;
                for (int k = 0; k < rimRays / 2; k++)
                {
                    CaveRim spot = rim[(s * k + rimRays) % rimRays];
                    CaveRim ahead = rim[(s * (k + 1) + rimRays) % rimRays];
                    if (!spot.valid || !ahead.valid || spot.height < 0.5f || spot.height > mouth.height * 0.72f) continue;
                    if (!footed)
                    {
                        footed = true;
                        FootRocks(build, spot, solid);
                    }
                    travelled += Vector3.Distance(spot.point, ahead.point);
                    if (travelled < next) continue;
                    next = travelled + Mathf.Lerp(1.8f, 4f, PortalRoll(spot.point, 12));
                    if (solid && spot.height < mouth.height * 0.45f && PortalRoll(spot.point, 32) < 0.8f) BodyRock(build, spot, Mathf.Lerp(1f, 1.75f, PortalRoll(spot.point, 37)), Mathf.Lerp(2.4f, 3.6f, PortalRoll(spot.point, 38)));
                    LooseRock(build, spot, Mathf.Lerp(0.3f, 0.75f, PortalRoll(spot.point, 11)), Mathf.Lerp(1.9f, 4.2f, PortalRoll(spot.point, 21)), solid);
                }
            }
        }

        void BodyRock(CaveBuild build, CaveRim spot, float size, float away)
        {
            Vector3 center = spot.point + spot.outward * away;
            center.y = RawSurface(center.x, center.z) + size * Mathf.Lerp(-0.38f, -0.16f, PortalRoll(center, 33));
            if (SurfaceGap(build.layout, center) < size * 0.9f || WalkwayDistance(build.layout, center.x, center.z) < size * 0.8f || Buried(build, center, size * 0.7f)) return;
            Vector3 slope = SmoothNormal(surfaceHeights, center.x, center.z, 0f);
            if (slope.y < 0.62f) return;
            Vector3 up = Vector3.Slerp(Vector3.up, slope, 0.35f);
            Quaternion turn = Quaternion.AngleAxis(PortalRoll(center, 34) * 360f, up) * Quaternion.FromToRotation(Vector3.up, up);
            AddBoulder(build, CaveRockForm.Block, center, turn, new Vector3(size, size * Mathf.Lerp(0.72f, 1f, PortalRoll(center, 35)), size * 0.88f), PortalRoll(center, 36), true, false);
            AddObstacle(center, size * 0.9f);
        }

        void FootRocks(CaveBuild build, CaveRim spot, bool solid)
        {
            float size = Mathf.Lerp(0.75f, 1.1f, PortalRoll(spot.point, 31));
            LooseRock(build, spot, size, size * 1.15f, solid);
            LooseRock(build, spot, size * 0.55f, size * 2.3f, solid);
        }

        void LooseRock(CaveBuild build, CaveRim spot, float size, float away, bool solid)
        {
            var tangent = new Vector3(-spot.outward.z, 0f, spot.outward.x);
            Vector3 center = spot.point + spot.outward * away + tangent * Mathf.Lerp(-0.9f, 0.9f, PortalRoll(spot.point, 22));
            float ground = RawSurface(center.x, center.z);
            center.y = ground + size * 0.16f;
            if (SurfaceGap(build.layout, center) < size * 0.8f || WalkwayDistance(build.layout, center.x, center.z) < size * 0.6f || Buried(build, center, size)) return;
            Vector3 slope = SmoothNormal(surfaceHeights, center.x, center.z, 0f);
            if (slope.y < 0.76f) return;
            Vector3 up = Vector3.Slerp(Vector3.up, slope, 0.6f);
            Quaternion turn = Quaternion.AngleAxis(PortalRoll(center, 25) * 360f, up) * Quaternion.FromToRotation(Vector3.up, up);
            float roll = PortalRoll(center, 27);
            CaveRockForm form = size < 0.42f ? CaveRockForm.Pebble : roll < 0.7f ? CaveRockForm.Block : CaveRockForm.Slab;
            Vector3 radii = form == CaveRockForm.Slab ? new Vector3(size * 1.25f, size * 0.45f, size * 0.85f) : new Vector3(size, size * 0.74f, size * 0.86f);
            AddBoulder(build, form, center, turn, radii, PortalRoll(center, 28), solid && size > 0.4f, false);
        }

        static bool Buried(CaveBuild build, Vector3 center, float reach)
        {
            for (int i = 0; i < build.boulders.Count; i++)
            {
                CaveBoulder other = build.boulders[i];
                Vector3 way = other.center - center;
                float limit = Mathf.Min(other.radii.x, other.radii.z) * 0.75f + reach * 0.35f;
                if (way.sqrMagnitude < limit * limit) return true;
            }
            return false;
        }

        float BoulderShade(List<CaveBoulder> boulders, Vector3 point)
        {
            float shade = 1f;
            for (int i = 0; i < boulders.Count; i++)
            {
                CaveBoulder boulder = boulders[i];
                Vector3 way = point - boulder.center;
                float reach = Mathf.Max(boulder.radii.x, Mathf.Max(boulder.radii.y, boulder.radii.z)) + 1.2f;
                if (way.sqrMagnitude > reach * reach) continue;
                Vector3 local = boulder.inverse.MultiplyPoint3x4(point);
                Vector3 half = boulder.shape.half;
                float distance = (new Vector3(local.x / half.x, local.y / half.y, local.z / half.z).magnitude - 1f) * Mathf.Min(boulder.radii.x, Mathf.Min(boulder.radii.y, boulder.radii.z));
                shade = Mathf.Min(shade, 0.5f + 0.5f * Mathf.Clamp01(distance / 0.75f));
            }
            return shade;
        }

        void AppendBoulders(CaveBuild build, CaveSurface surface, CavePaint paint)
        {
            CaveLayout layout = build.layout;
            CaveTint tint = caveTints[(int)layout.rock];
            build.boulderFirst = surface.triangles.Count;
            for (int b = 0; b < build.boulders.Count; b++)
            {
                CaveBoulder boulder = build.boulders[b];
                CaveRockShape shape = boulder.shape;
                int start = surface.vertices.Count;
                Matrix4x4 facing = boulder.inverse.transpose;
                for (int i = 0; i < shape.points.Length; i++)
                {
                    Vector3 point = boulder.matrix.MultiplyPoint3x4(shape.points[i]);
                    Vector3 normal = facing.MultiplyVector(shape.normals[i]).normalized;
                    surface.vertices.Add(point);
                    surface.normals.Add(normal);
                    surface.gaps.Add(5f);
                    surface.rims.Add(5f);
                    surface.parts.Add(boulder.solid ? CavePart.Rock : CavePart.Ghost);
                    paint.Add(BoulderColor(build, tint, boulder, point, normal, out Vector4 earth), BoulderLight(layout, tint, boulder, point, normal), earth, tint.ledgeShare * (boulder.deep ? Ramp(4f, -1f, layout.Depth(point.x, point.z)) : 1f));
                }
                for (int i = 0; i < shape.triangles.Length; i += 3)
                {
                    int a = start + shape.triangles[i];
                    int e = start + shape.triangles[i + 1];
                    int c = start + shape.triangles[i + 2];
                    Vector3 face = Vector3.Cross(surface.vertices[e] - surface.vertices[a], surface.vertices[c] - surface.vertices[a]);
                    bool inside = Vector3.Dot(face, surface.normals[a] + surface.normals[e] + surface.normals[c]) < 0f;
                    surface.triangles.Add(a);
                    surface.triangles.Add(inside ? c : e);
                    surface.triangles.Add(inside ? e : c);
                }
            }
        }

        Color32 BoulderColor(CaveBuild build, CaveTint tint, CaveBoulder boulder, Vector3 point, Vector3 normal, out Vector4 soil)
        {
            CaveLayout layout = build.layout;
            float depth = layout.Depth(point.x, point.z);
            float tone = CaveLayout.Value(point.x * 0.35f, point.y * 0.35f, point.z * 0.35f, layout.seed + 9) * 0.55f + 0.225f + boulder.tone * 0.42f;
            Color color = RockTint(tint, normal, tone, boulder.deep ? Ramp(2f, 14f, depth) : 0f);
            float ground = boulder.deep ? GetHeight(point.x, point.z) : SurfaceHeight(point.x, point.z);
            float above = point.y - ground;
            float contact = Mathf.Lerp(0.5f, 1f, Mathf.Clamp01(above / 0.7f + 0.15f));
            float under = Mathf.Lerp(0.72f, 1f, Mathf.Clamp01(normal.y + 1f));
            float shade = contact * under;
            soil = new Vector4(color.r, color.g, color.b, 1f);
            if (!boulder.deep && TryGroundColorAt(point.x, point.z, out Color earth)) color = Color.Lerp(color, earth, Ramp(0.3f, 0f, above) * 0.5f);
            float dim = 0.72f + 0.28f * shade;
            return new Color(color.r * dim, color.g * dim, color.b * dim, shade);
        }

        static Vector4 BoulderLight(CaveLayout layout, CaveTint tint, CaveBoulder boulder, Vector3 point, Vector3 normal)
        {
            float depth = layout.Depth(point.x, point.z);
            return new Vector4(boulder.deep ? Ramp(5.5f, -0.5f, depth) : 1f, Daylight(layout, point, normal, depth), 0f, tint.layers);
        }
    }
}
