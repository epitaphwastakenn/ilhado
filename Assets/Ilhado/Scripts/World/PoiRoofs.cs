using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct RoofSpec
    {
        public Vector3 center;
        public Vector3 ridge;
        public float length;
        public float span;
        public float eaveY;
        public float pitch;
        public float overhang;
        public float gableOverhang;
        public float thickness;
        public float wallThickness;
        public RoofKind kind;
        public bool snow;
        public bool plates;
    }

    public struct RoofInfo
    {
        public float ridgeY;
        public float rise;
        public float slope;
        public float kneeAcross;
        public float kneeY;
    }

    [NoAutoStaticsCleanup]
    public static class PoiRoofs
    {
        const float rowLength = 0.5f;
        const float step = 0.08f;
        static readonly Vector3[] profile = new Vector3[4];

        public static Vector3 Across(RoofSpec roof) => Vector3.Cross(Vector3.up, roof.ridge).normalized;

        public static RoofInfo Measure(RoofSpec roof)
        {
            float half = roof.span * 0.5f;
            var info = new RoofInfo();
            float tan = Mathf.Tan(roof.pitch * Mathf.Deg2Rad);
            switch (roof.kind)
            {
                case RoofKind.Gambrel:
                    {
                        float knee = roof.span * 0.2f;
                        float lower = Mathf.Tan(62f * Mathf.Deg2Rad);
                        info.kneeAcross = half - knee;
                        info.kneeY = roof.eaveY + knee * lower;
                        info.ridgeY = info.kneeY + info.kneeAcross * tan;
                        info.rise = info.ridgeY - roof.eaveY;
                        info.slope = tan;
                        break;
                    }
                case RoofKind.Shed:
                    info.rise = roof.span * tan;
                    info.ridgeY = roof.eaveY + info.rise;
                    info.slope = tan;
                    break;
                default:
                    info.rise = half * tan;
                    info.ridgeY = roof.eaveY + info.rise;
                    info.slope = tan;
                    break;
            }
            return info;
        }

        public static RoofInfo Build(PoiBuild b, RoofSpec roof, BuildingStyle style)
        {
            RoofInfo info = Measure(roof);
            Vector3 across = Across(roof);
            float half = roof.span * 0.5f;
            float tan = Mathf.Tan(roof.pitch * Mathf.Deg2Rad);
            using (b.Role(PartRole.Roof))
            {
                switch (roof.kind)
                {
                    case RoofKind.Shed:
                        {
                            var low = new Vector2(-half - roof.overhang, roof.eaveY - roof.overhang * tan);
                            var high = new Vector2(half + roof.overhang, roof.eaveY + (roof.span + roof.overhang) * tan);
                            Segment(b, roof, style, across, low, high, true, true, 0);
                            if (roof.snow) Snow(b, roof, across, low, high, roof.thickness + step - 0.05f, 0.24f, 0.12f);
                            break;
                        }
                    case RoofKind.Gambrel:
                        {
                            float lowerTan = Mathf.Tan(62f * Mathf.Deg2Rad);
                            for (int side = -1; side <= 1; side += 2)
                            {
                                var eave = new Vector2(side * (half + roof.overhang), roof.eaveY - roof.overhang * lowerTan);
                                var knee = new Vector2(side * info.kneeAcross, info.kneeY);
                                var top = new Vector2(0f, info.ridgeY);
                                Segment(b, roof, style, across, eave, knee, true, true, side);
                                Segment(b, roof, style, across, knee, top, false, true, side);
                                KneeCap(b, roof, style, across, knee, side);
                                if (roof.snow) Snow(b, roof, across, knee, top, roof.thickness + step - 0.05f, 0.12f, 0f);
                            }
                            RidgeCap(b, roof, style, across, info.ridgeY, Mathf.Atan(tan));
                            break;
                        }
                    default:
                        {
                            for (int side = -1; side <= 1; side += 2)
                            {
                                var eave = new Vector2(side * (half + roof.overhang), roof.eaveY - roof.overhang * tan);
                                var top = new Vector2(0f, info.ridgeY);
                                Segment(b, roof, style, across, eave, top, true, true, side);
                                if (roof.snow) Snow(b, roof, across, eave, top, roof.thickness + step - 0.05f, 0.2f, 0f);
                            }
                            RidgeCap(b, roof, style, across, info.ridgeY, roof.pitch * Mathf.Deg2Rad);
                            break;
                        }
                }
            }
            if (roof.plates) Plates(b, roof, style, across, tan);
            return info;
        }

        static Vector3 At(RoofSpec roof, Vector3 across, float a, float y, float along) => new Vector3(roof.center.x, 0f, roof.center.z) + across * a + roof.ridge * along + Vector3.up * y;

        static void Segment(
            PoiBuild b,
            RoofSpec roof,
            BuildingStyle style,
            Vector3 across,
            Vector2 lower,
            Vector2 upper,
            bool eave,
            bool highEnd,
            int side)
        {
            Vector2 delta = upper - lower;
            float length = delta.magnitude;
            if (length < 0.05f) return;
            Vector2 tangent = delta / length;
            Vector2 normal = new Vector2(-tangent.y, tangent.x);
            if (normal.y < 0f) normal = -normal;
            float halfLength = roof.length * 0.5f + roof.gableOverhang;
            int rows = Mathf.Max(1, Mathf.RoundToInt(length / rowLength));
            float t = roof.thickness;
            int start = b.triangleCursor;
            Vector3 n3 = (across * normal.x + Vector3.up * normal.y).normalized;
            Vector3 t3 = (across * tangent.x + Vector3.up * tangent.y).normalized;
            for (int i = 0; i < rows; i++)
            {
                Vector2 u0 = lower + delta * (i / (float)rows);
                Vector2 u1 = lower + delta * ((i + 1) / (float)rows);
                Vector2 o0 = u0 + normal * (t + step);
                Vector2 o1 = u1 + normal * t;
                Swatch tile = i % 2 == 0 ? style.roof : style.roofAlt;
                Vector3 a0 = At(roof, across, o0.x, o0.y, -halfLength);
                Vector3 a1 = At(roof, across, o0.x, o0.y, halfLength);
                Vector3 b0 = At(roof, across, o1.x, o1.y, -halfLength);
                Vector3 b1 = At(roof, across, o1.x, o1.y, halfLength);
                Vector3 outward = (n3 - t3 * (step / rowLength)).normalized;
                b.kit.QuadFacing(a0, a1, b1, b0, outward, tile);
                Vector2 r0 = i == 0 ? u0 : u0 + normal * t;
                Vector3 c0 = At(roof, across, r0.x, r0.y, -halfLength);
                Vector3 c1 = At(roof, across, r0.x, r0.y, halfLength);
                b.kit.QuadFacing(c0, c1, a1, a0, -t3, i == 0 && eave ? style.roofEdge : tile);
                for (int end = -1; end <= 1; end += 2)
                {
                    float along = end * halfLength;
                    profile[0] = At(roof, across, u0.x, u0.y, along);
                    profile[1] = At(roof, across, u1.x, u1.y, along);
                    profile[2] = At(roof, across, o1.x, o1.y, along);
                    profile[3] = At(roof, across, o0.x, o0.y, along);
                    b.kit.QuadFacing(profile[0], profile[1], profile[2], profile[3], roof.ridge * end, style.roofEdge);
                }
            }
            Vector3 l0 = At(roof, across, lower.x, lower.y, -halfLength);
            Vector3 l1 = At(roof, across, lower.x, lower.y, halfLength);
            Vector3 h0 = At(roof, across, upper.x, upper.y, -halfLength);
            Vector3 h1 = At(roof, across, upper.x, upper.y, halfLength);
            b.kit.QuadFacing(l0, l1, h1, h0, -n3, style.soffit);
            if (highEnd)
            {
                Vector2 top = upper + normal * t;
                Vector3 e0 = At(roof, across, top.x, top.y, -halfLength);
                Vector3 e1 = At(roof, across, top.x, top.y, halfLength);
                b.kit.QuadFacing(h0, h1, e1, e0, t3, style.roofEdge);
            }
            Vector2 mid = (lower + upper) * 0.5f + normal * ((t + step * 0.5f) * 0.5f);
            Vector3 center = At(roof, across, mid.x, mid.y, 0f);
            Quaternion rotation = Quaternion.LookRotation(t3, n3);
            b.NoteRange(start, PartShape.Box, center, rotation, new Vector3(halfLength, (t + step * 0.5f) * 0.5f, length * 0.5f), style.roof);
            b.CollideRotated(center, rotation, new Vector3(halfLength * 2f, t, length));
        }

        static void KneeCap(PoiBuild b, RoofSpec roof, BuildingStyle style, Vector3 across, Vector2 knee, int side)
        {
            float halfLength = roof.length * 0.5f + roof.gableOverhang;
            Vector3 center = At(roof, across, knee.x + side * 0.06f, knee.y + roof.thickness + 0.06f, 0f);
            b.Box(center, Quaternion.LookRotation(roof.ridge, Vector3.up), new Vector3(0.26f, 0.22f, halfLength * 2f + 0.02f), style.roofEdge);
        }

        static void RidgeCap(PoiBuild b, RoofSpec roof, BuildingStyle style, Vector3 across, float ridgeY, float angle)
        {
            float halfLength = roof.length * 0.5f + roof.gableOverhang;
            float lift = roof.thickness / Mathf.Max(0.2f, Mathf.Cos(angle));
            float width = roof.snow ? 0.46f : 0.3f;
            float top = roof.snow ? ridgeY + roof.thickness * Mathf.Cos(angle) + 0.32f : ridgeY + lift + 0.13f;
            float bottom = roof.snow ? top - 0.34f : top - 0.2f;
            bottom = Mathf.Max(ridgeY + 0.02f, Mathf.Min(bottom, ridgeY + lift - width * 0.5f * Mathf.Tan(angle) - 0.02f));
            float height = top - bottom;
            Vector3 center = At(roof, across, 0f, bottom + height * 0.5f, 0f);
            Swatch cap = roof.snow ? Swatch.Snow : style.roofAlt;
            b.Box(center, Quaternion.LookRotation(roof.ridge, Vector3.up), new Vector3(width, height, halfLength * 2f + (roof.snow ? -0.1f : 0.1f)), cap);
        }

        static void Snow(
            PoiBuild b,
            RoofSpec roof,
            Vector3 across,
            Vector2 lower,
            Vector2 upper,
            float lift,
            float inset,
            float topInset)
        {
            Vector2 delta = upper - lower;
            float length = delta.magnitude;
            Vector2 tangent = delta / length;
            Vector2 normal = new Vector2(-tangent.y, tangent.x);
            if (normal.y < 0f) normal = -normal;
            const float depth = 0.16f;
            float a = inset;
            float c = length - topInset;
            if (c - a < 0.3f) return;
            Vector2 mid = lower + tangent * ((a + c) * 0.5f) + normal * (lift + depth * 0.5f);
            Vector3 n3 = (across * normal.x + Vector3.up * normal.y).normalized;
            Vector3 t3 = (across * tangent.x + Vector3.up * tangent.y).normalized;
            float halfLength = roof.length * 0.5f + roof.gableOverhang - 0.12f;
            using (b.Role(PartRole.Decor)) b.Box(At(roof, across, mid.x, mid.y, 0f), Quaternion.LookRotation(t3, n3), new Vector3(halfLength * 2f, depth, c - a), Swatch.Snow);
        }

        static void Plates(PoiBuild b, RoofSpec roof, BuildingStyle style, Vector3 across, float tan)
        {
            float half = roof.span * 0.5f;
            float t = roof.wallThickness;
            float lift = roof.kind == RoofKind.Gambrel ? t * Mathf.Tan(62f * Mathf.Deg2Rad) : t * tan;
            float height = lift + 0.04f;
            float length = roof.length - t - (style.finish == WallFinish.Logs ? PoiWalls.chinkThickness : t);
            for (int side = -1; side <= 1; side += 2)
            {
                if (roof.kind == RoofKind.Shed && side > 0) continue;
                Vector3 center = At(roof, across, side * (half - t * 0.5f), roof.eaveY + height * 0.5f, 0f);
                b.Box(center, Quaternion.LookRotation(roof.ridge, Vector3.up), new Vector3(t, height, length), style.soffit);
            }
        }

        public static void Flat(
            PoiBuild b,
            Vector3 center,
            float width,
            float depth,
            float baseY,
            BuildingStyle style,
            float wallThickness,
            bool vigas)
        {
            const float deck = 0.22f;
            float innerWidth = width - wallThickness * 2f;
            float innerDepth = depth - wallThickness * 2f;
            using (b.Role(PartRole.Roof))
            {
                b.Box6(center + Vector3.up * (baseY + deck * 0.5f), Quaternion.identity, new Vector3(innerWidth, deck, innerDepth), PoiBuild.faceTop | PoiBuild.faceBottom, style.roof, style.roof, style.roofAlt, style.soffit, style.roof, style.roof);
                b.Collide(center + Vector3.up * (baseY + deck * 0.5f), new Vector3(innerWidth, deck, innerDepth));
            }
            if (!vigas) return;
            bool alongZ = depth < width;
            float span = alongZ ? depth : width;
            float run = alongZ ? width : depth;
            int count = Mathf.Max(2, Mathf.RoundToInt((run - wallThickness * 2f) / 0.85f));
            float spacing = (run - wallThickness * 2f - 0.4f) / (count - 1);
            using (b.Group("Vigas", PartRole.Structure, true))
            {
                for (int i = 0; i < count; i++)
                {
                    float along = -run * 0.5f + wallThickness + 0.2f + i * spacing;
                    Vector3 axis = alongZ ? Vector3.forward : Vector3.right;
                    Vector3 offset = alongZ ? new Vector3(along, 0f, 0f) : new Vector3(0f, 0f, along);
                    Vector3 from = center + offset - axis * (span * 0.5f + 0.38f) + Vector3.up * (baseY - 0.085f);
                    Vector3 to = center + offset + axis * (span * 0.5f + 0.38f) + Vector3.up * (baseY - 0.085f);
                    b.Rod(from, to, 0.085f, 0.085f, 6, Swatch.WoodDark, 0.3f);
                }
            }
        }

        public static void Coping(
            PoiBuild b,
            Vector3 center,
            float width,
            float depth,
            float topY,
            float wallThickness,
            Swatch swatch)
        {
            const float height = 0.08f;
            float grow = 0.04f;
            float w = wallThickness + grow * 2f;
            for (int side = -1; side <= 1; side += 2)
            {
                b.Box(center + new Vector3(0f, topY + height * 0.5f, side * (depth * 0.5f - wallThickness * 0.5f)), new Vector3(width + grow * 2f, height, w), swatch);
                b.Box(center + new Vector3(side * (width * 0.5f - wallThickness * 0.5f), topY + height * 0.5f, 0f), new Vector3(w, height, depth - wallThickness * 2f - grow * 2f + 0.002f), swatch);
            }
        }

        public static void Chimney(
            PoiBuild b,
            Vector3 foot,
            Vector3 outward,
            float eaveY,
            float topY,
            Swatch stone,
            Swatch cap)
        {
            Quaternion facing = Quaternion.LookRotation(outward, Vector3.up);
            float baseHeight = Mathf.Max(0.5f, eaveY - 0.35f - foot.y);
            using (b.Group("Chamine", PartRole.Structure, true))
            {
                b.Box(foot + outward * 0.42f + Vector3.up * (baseHeight * 0.5f), facing, new Vector3(1.0f, baseHeight, 0.84f), stone);
                b.Box(foot + outward * 0.42f + Vector3.up * (baseHeight + 0.15f), facing, new Vector3(0.9f, 0.3f, 0.74f), stone);
                float stackBottom = baseHeight + 0.3f;
                float stackHeight = topY - foot.y - stackBottom;
                b.Box(foot + outward * 0.4f + Vector3.up * (stackBottom + stackHeight * 0.5f), facing, new Vector3(0.66f, stackHeight, 0.56f), stone);
                b.Box(foot + outward * 0.4f + Vector3.up * (topY - foot.y + 0.05f), facing, new Vector3(0.8f, 0.1f, 0.7f), cap);
                b.Box(foot + outward * 0.4f + Vector3.up * (topY - foot.y + 0.13f), facing, new Vector3(0.36f, 0.06f, 0.3f), Swatch.Black);
                b.CollideRotated(foot + outward * 0.42f + Vector3.up * (baseHeight * 0.5f), facing, new Vector3(1f, baseHeight, 0.84f));
            }
        }
    }
}
