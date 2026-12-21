using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum HoleStyle : byte
    {
        Plain,
        Window,
        Display,
        Tall,
        Small,
        Door,
        WideDoor,
        Passage,
        Arch,
        Roller,
        Gap
    }

    public struct WallHole
    {
        public float center;
        public float width;
        public float bottom;
        public float top;
        public HoleStyle style;
        public bool leafRight;

        public bool isDoor => style == HoleStyle.Door || style == HoleStyle.WideDoor || style == HoleStyle.Passage || style == HoleStyle.Arch || style == HoleStyle.Roller || style == HoleStyle.Gap;
    }

    public struct WallSpec
    {
        public Vector3 start;
        public Vector3 along;
        public Vector3 outward;
        public float length;
        public float bottom;
        public float top;
        public float thickness;
        public float gableRise;
        public float gableCenter;
        public float gableHalf;
        public float kneeHalf;
        public float kneeRise;
        public float logOverhangStart;
        public float logOverhangEnd;
        public bool logShift;
        public bool topVisible;
        public bool interior;
    }

    [NoAutoStaticsCleanup]
    public static class PoiWalls
    {
        public const float frameWidth = 0.09f;
        public const float casing = 0.06f;
        public const float frameOut = 0.05f;
        public const float frameIn = 0.035f;
        public const float sillHeight = 0.06f;
        public const float logSpacing = 0.27f;
        public const float boardHeight = 0.28f;
        public const float courseHeight = 0.3f;
        public const float chinkThickness = 0.1f;

        static readonly List<WallHole> sorted = new List<WallHole>();
        static readonly List<float> breaks = new List<float>();
        static readonly Vector3[] outline = new Vector3[8];

        public static Vector3 Point(WallSpec wall, float s, float y, float w) => wall.start + wall.along * s + wall.outward * w + new Vector3(0f, y, 0f);

        public static Quaternion Facing(WallSpec wall) => Quaternion.LookRotation(wall.outward, Vector3.up);

        public static float GableTop(WallSpec wall, float s)
        {
            if (wall.gableRise <= 0f) return wall.top;
            float distance = Mathf.Abs(s - wall.gableCenter);
            if (distance >= wall.gableHalf) return wall.top;
            if (wall.kneeRise > 0f && wall.kneeHalf > 0.01f)
            {
                if (distance >= wall.kneeHalf) return wall.top + (wall.gableHalf - distance) / Mathf.Max(0.01f, wall.gableHalf - wall.kneeHalf) * wall.kneeRise;
                return wall.top + wall.kneeRise + (wall.kneeHalf - distance) / wall.kneeHalf * (wall.gableRise - wall.kneeRise);
            }
            float slope = wall.gableRise / Mathf.Max(0.01f, wall.gableHalf);
            return wall.top + (wall.gableHalf - distance) * slope;
        }

        public static float GableReach(WallSpec wall, float y)
        {
            float above = y - wall.top;
            if (above <= 0f) return wall.gableHalf;
            if (above >= wall.gableRise) return 0f;
            if (wall.kneeRise > 0f && wall.kneeHalf > 0.01f)
            {
                if (above <= wall.kneeRise) return wall.gableHalf - above / wall.kneeRise * (wall.gableHalf - wall.kneeHalf);
                return wall.kneeHalf * (1f - (above - wall.kneeRise) / Mathf.Max(0.01f, wall.gableRise - wall.kneeRise));
            }
            return wall.gableHalf * (1f - above / wall.gableRise);
        }

        public static void Build(PoiBuild b, WallSpec wall, BuildingStyle style, List<WallHole> holes)
        {
            sorted.Clear();
            if (holes != null) sorted.AddRange(holes);
            sorted.Sort((x, y) => x.center.CompareTo(y.center));
            for (int i = 0; i < sorted.Count; i++)
            {
                WallHole hole = sorted[i];
                float left = hole.center - hole.width * 0.5f;
                float right = hole.center + hole.width * 0.5f;
                float before = 0f;
                float after = wall.length;
                for (int j = 0; j < sorted.Count; j++)
                {
                    if (j == i) continue;
                    float otherLeft = sorted[j].center - sorted[j].width * 0.5f;
                    float otherRight = sorted[j].center + sorted[j].width * 0.5f;
                    if (otherRight <= left + 0.0005f) before = Mathf.Max(before, otherRight);
                    if (otherLeft >= right - 0.0005f) after = Mathf.Min(after, otherLeft);
                }
                if (left - before > 0.0005f && left - before < 0.04f) left = before;
                if (after - right > 0.0005f && after - right < 0.04f) right = after;
                hole.center = (left + right) * 0.5f;
                hole.width = right - left;
                sorted[i] = hole;
            }
            breaks.Clear();
            breaks.Add(0f);
            breaks.Add(wall.length);
            for (int i = 0; i < sorted.Count; i++)
            {
                breaks.Add(Mathf.Clamp(sorted[i].center - sorted[i].width * 0.5f, 0f, wall.length));
                breaks.Add(Mathf.Clamp(sorted[i].center + sorted[i].width * 0.5f, 0f, wall.length));
            }
            breaks.Sort();
            WallFinish finish = wall.interior ? WallFinish.Plaster : style.finish;
            for (int k = 0; k + 1 < breaks.Count; k++)
            {
                float s0 = breaks[k];
                float s1 = breaks[k + 1];
                if (s1 - s0 < 0.005f) continue;
                Covering(s0, s1);
                bool open = covering.Count == 0;
                bool first = open && s0 < 0.001f;
                bool last = open && s1 > wall.length - 0.001f;
                float y = wall.bottom;
                for (int i = 0; i < covering.Count; i++)
                {
                    if (covering[i].bottom > y + 0.005f) Cover(b, wall, style, finish, new Vector2(s0, s1), new Vector2(y, covering[i].bottom), first, last);
                    y = Mathf.Max(y, covering[i].top);
                }
                if (y < wall.top - 0.005f) Cover(b, wall, style, finish, new Vector2(s0, s1), new Vector2(y, wall.top), first, last);
            }
            if (wall.gableRise > 0f) Gable(b, wall, style, finish);
            Collide(b, wall);
            for (int i = 0; i < sorted.Count; i++) Frame(b, wall, style, sorted[i], i);
        }

        static void Cover(
            PoiBuild b,
            WallSpec wall,
            BuildingStyle style,
            WallFinish finish,
            Vector2 along,
            Vector2 up,
            bool first,
            bool last)
        {
            if (style.lining == WallLining.None || !wall.interior && finish == WallFinish.Logs)
            {
                Fill(b, wall, style, finish, along.x, along.y, up.x, up.y, first, last);
                return;
            }
            using (b.Piece(PartShape.Box, Point(wall, (along.x + along.y) * 0.5f, (up.x + up.y) * 0.5f, 0f), Facing(wall), style.wall))
            {
                Fill(b, wall, style, finish, along.x, along.y, up.x, up.y, first, last);
                PoiLinings.Cover(b, wall, style, along, up);
            }
        }

        static readonly List<WallHole> covering = new List<WallHole>();

        static void Covering(float s0, float s1)
        {
            covering.Clear();
            for (int i = 0; i < sorted.Count; i++)
            {
                WallHole hole = sorted[i];
                if (hole.center - hole.width * 0.5f > s0 + 0.001f || hole.center + hole.width * 0.5f < s1 - 0.001f) continue;
                int at = covering.Count;
                while (at > 0 && covering[at - 1].bottom > hole.bottom) at--;
                covering.Insert(at, hole);
            }
        }

        static void Collide(PoiBuild b, WallSpec wall)
        {
            Quaternion facing = Facing(wall);
            for (int k = 0; k + 1 < breaks.Count; k++)
            {
                float s0 = breaks[k];
                float s1 = breaks[k + 1];
                if (s1 - s0 < 0.02f) continue;
                Covering(s0, s1);
                float y = wall.bottom;
                for (int i = 0; i < covering.Count; i++)
                {
                    if (covering[i].bottom > y + 0.02f) ColliderPiece(b, wall, facing, s0, s1, y, covering[i].bottom);
                    y = Mathf.Max(y, covering[i].top);
                }
                if (y < wall.top - 0.02f) ColliderPiece(b, wall, facing, s0, s1, y, wall.top);
            }
        }

        static void ColliderPiece(
            PoiBuild b,
            WallSpec wall,
            Quaternion facing,
            float s0,
            float s1,
            float y0,
            float y1)
        {
            Vector3 center = Point(wall, (s0 + s1) * 0.5f, (y0 + y1) * 0.5f, 0f);
            b.CollideRotated(center, facing, new Vector3(s1 - s0, y1 - y0, wall.thickness));
        }

        static void Fill(
            PoiBuild b,
            WallSpec wall,
            BuildingStyle style,
            WallFinish finish,
            float s0,
            float s1,
            float y0,
            float y1,
            bool first,
            bool last)
        {
            switch (finish)
            {
                case WallFinish.Siding:
                    Bands(b, wall, style, s0, s1, y0, y1, boardHeight, 0.03f, false);
                    break;
                case WallFinish.Logs:
                    Logs(b, wall, style, s0, s1, y0, y1, first, last);
                    break;
                case WallFinish.Stone:
                    Stones(b, wall, style, s0, s1, y0, y1);
                    break;
                case WallFinish.Metal:
                    Strips(b, wall, style, s0, s1, y0, y1, 0.26f, 0.13f);
                    break;
                case WallFinish.Planks:
                    Strips(b, wall, style, s0, s1, y0, y1, 0.3f, 0.07f);
                    break;
                default:
                    Slab(b, wall, style, s0, s1, y0, y1);
                    break;
            }
        }

        static void Slab(
            PoiBuild b,
            WallSpec wall,
            BuildingStyle style,
            float s0,
            float s1,
            float y0,
            float y1)
        {
            Swatch outer = wall.interior ? style.inner : style.wall;
            int mask = PoiBuild.faceAll;
            if (Mathf.Abs(y0 - wall.bottom) < 0.005f) mask &= ~PoiBuild.faceBottom;
            if (!wall.topVisible && Mathf.Abs(y1 - wall.top) < 0.005f) mask &= ~PoiBuild.faceTop;
            b.Box6(Point(wall, (s0 + s1) * 0.5f, (y0 + y1) * 0.5f, 0f), Facing(wall), new Vector3(s1 - s0, y1 - y0, wall.thickness), mask, outer, outer, outer, outer, outer, style.inner);
        }

        static void Bands(
            PoiBuild b,
            WallSpec wall,
            BuildingStyle style,
            float s0,
            float s1,
            float y0,
            float y1,
            float band,
            float recess,
            bool alternate)
        {
            Quaternion facing = Facing(wall);
            int first = Mathf.FloorToInt((y0 - wall.bottom) / band + 0.001f);
            for (int k = first; ; k++)
            {
                float a = Mathf.Max(y0, wall.bottom + k * band);
                float c = Mathf.Min(y1, wall.bottom + (k + 1) * band);
                if (a >= y1 - 0.004f) break;
                if (c - a < 0.004f) continue;
                bool inset = k % 2 == 1;
                float thickness = wall.thickness - (inset ? recess : 0f);
                float w = inset ? -recess * 0.5f : 0f;
                Swatch outer = alternate && inset ? style.wallAlt : style.wall;
                int mask = PoiBuild.faceAll;
                if (Mathf.Abs(a - wall.bottom) < 0.004f) mask &= ~PoiBuild.faceBottom;
                if (!wall.topVisible && Mathf.Abs(c - wall.top) < 0.004f && wall.gableRise <= 0f) mask &= ~PoiBuild.faceTop;
                b.Box6(Point(wall, (s0 + s1) * 0.5f, (a + c) * 0.5f, w), facing, new Vector3(s1 - s0, c - a, thickness), mask, outer, outer, outer, outer, outer, style.inner);
            }
        }

        static void Strips(
            PoiBuild b,
            WallSpec wall,
            BuildingStyle style,
            float s0,
            float s1,
            float y0,
            float y1,
            float period,
            float batten)
        {
            Quaternion facing = Facing(wall);
            const float recess = 0.03f;
            float cursor = s0;
            int guard = 0;
            while (cursor < s1 - 0.004f && guard++ < 400)
            {
                float phase = Mathf.Repeat(cursor, period);
                bool raised = phase < batten - 0.0005f;
                float next = raised ? cursor + (batten - phase) : cursor + (period - phase);
                if (next - cursor < 0.03f) next += raised ? period - batten : batten;
                if (s1 - next < 0.03f) next = s1;
                next = Mathf.Min(next, s1);
                if (next - cursor < 0.004f)
                {
                    cursor = next + 0.0005f;
                    continue;
                }
                float thickness = wall.thickness - (raised ? 0f : recess);
                float w = raised ? 0f : -recess * 0.5f;
                int mask = PoiBuild.faceAll;
                if (Mathf.Abs(y0 - wall.bottom) < 0.004f) mask &= ~PoiBuild.faceBottom;
                if (!wall.topVisible && Mathf.Abs(y1 - wall.top) < 0.004f) mask &= ~PoiBuild.faceTop;
                Swatch outer = raised ? style.wallAlt : style.wall;
                b.Box6(Point(wall, (cursor + next) * 0.5f, (y0 + y1) * 0.5f, w), facing, new Vector3(next - cursor, y1 - y0, thickness), mask, outer, outer, outer, outer, outer, style.inner);
                cursor = next;
            }
        }

        static void Stones(
            PoiBuild b,
            WallSpec wall,
            BuildingStyle style,
            float s0,
            float s1,
            float y0,
            float y1)
        {
            Quaternion facing = Facing(wall);
            int first = Mathf.FloorToInt((y0 - wall.bottom) / courseHeight + 0.001f);
            for (int k = first; ; k++)
            {
                float a = Mathf.Max(y0, wall.bottom + k * courseHeight);
                float c = Mathf.Min(y1, wall.bottom + (k + 1) * courseHeight);
                if (a >= y1 - 0.004f) break;
                if (c - a < 0.004f) continue;
                float cursor = s0;
                int block = 0;
                while (cursor < s1 - 0.004f)
                {
                    float hash = WorldNoise.Hash01(Mathf.RoundToInt(cursor * 10f) + k * 31, k, 77);
                    float length = Mathf.Lerp(0.38f, 0.8f, hash);
                    if (block == 0 && k % 2 == 1) length *= 0.5f;
                    float next = Mathf.Min(s1, cursor + length);
                    if (s1 - next < 0.18f) next = s1;
                    bool proud = WorldNoise.Hash01(block * 7 + k * 13, k + block, 91) > 0.5f;
                    float thickness = wall.thickness - (proud ? 0f : 0.03f);
                    float w = proud ? 0f : -0.015f;
                    Swatch outer = proud ? style.wall : style.wallAlt;
                    int mask = PoiBuild.faceAll;
                    if (Mathf.Abs(a - wall.bottom) < 0.004f) mask &= ~PoiBuild.faceBottom;
                    b.Box6(Point(wall, (cursor + next) * 0.5f, (a + c) * 0.5f, w), facing, new Vector3(next - cursor, c - a, thickness), mask, outer, outer, outer, outer, outer, style.inner);
                    cursor = next;
                    block++;
                }
            }
        }

        static void Logs(
            PoiBuild b,
            WallSpec wall,
            BuildingStyle style,
            float s0,
            float s1,
            float y0,
            float y1,
            bool first,
            bool last)
        {
            Chinking(b, wall, style, s0, s1, y0, y1);
            float radius = logSpacing * 0.56f;
            float shift = wall.logShift ? logSpacing * 0.5f : 0f;
            int start = Mathf.FloorToInt((y0 - wall.bottom - shift) / logSpacing) - 1;
            for (int k = start; ; k++)
            {
                float y = wall.bottom + shift + (k + 0.5f) * logSpacing;
                if (y > y1 + 0.001f) break;
                if (y < y0 - 0.001f) continue;
                if (y < wall.bottom + radius * 0.5f) continue;
                float a = s0 - (first ? wall.logOverhangStart : 0f);
                float c = s1 + (last ? wall.logOverhangEnd : 0f);
                Log(b, wall, a, c, y, radius, style.wall, first && wall.logOverhangStart > 0f ? Swatch.LogEnd : style.wall, last && wall.logOverhangEnd > 0f ? Swatch.LogEnd : style.wall);
            }
        }

        static void Chinking(
            PoiBuild b,
            WallSpec wall,
            BuildingStyle style,
            float s0,
            float s1,
            float y0,
            float y1)
        {
            Swatch clay = PoiStyles.Darker(style.wall);
            b.Faces(Point(wall, (s0 + s1) * 0.5f, (y0 + y1) * 0.5f, 0f), Facing(wall), new Vector3(s1 - s0, y1 - y0, chinkThickness), clay, PoiBuild.faceAll & ~PoiBuild.faceRight & ~PoiBuild.faceLeft);
        }

        static readonly Vector3[] ring = new Vector3[6];

        public static void Log(
            PoiBuild b,
            WallSpec wall,
            float s0,
            float s1,
            float y,
            float radius,
            Swatch body,
            Swatch startCap,
            Swatch endCap)
        {
            Vector3 from = Point(wall, s0, y, 0f);
            Vector3 to = Point(wall, s1, y, 0f);
            Vector3 axis = (to - from).normalized;
            const int sides = 6;
            for (int i = 0; i < sides; i++)
            {
                float angle = Mathf.PI * 0.5f + i * Mathf.PI * 2f / sides;
                ring[i] = Vector3.up * (Mathf.Sin(angle) * radius) + wall.outward * (Mathf.Cos(angle) * radius * 0.86f);
            }
            int start = b.triangleCursor;
            for (int i = 0; i < sides; i++)
            {
                Vector3 a = ring[i];
                Vector3 c = ring[(i + 1) % sides];
                b.kit.QuadFacing(from + a, from + c, to + c, to + a, (a + c).normalized, body);
            }
            for (int i = 1; i < sides - 1; i++)
            {
                b.kit.TriangleFacing(from + ring[0], from + ring[i], from + ring[i + 1], -axis, startCap);
                b.kit.TriangleFacing(to + ring[0], to + ring[i], to + ring[i + 1], axis, endCap);
            }
            b.NoteRange(start, PartShape.Box, (from + to) * 0.5f, Quaternion.LookRotation(wall.outward, Vector3.up), new Vector3((s1 - s0) * 0.5f, radius * 0.9f, radius * 0.8f), body);
        }

        static void Gable(PoiBuild b, WallSpec wall, BuildingStyle style, WallFinish finish)
        {
            float left = wall.gableCenter - wall.gableHalf + 0.012f;
            float right = wall.gableCenter + wall.gableHalf - 0.012f;
            float apex = wall.top + wall.gableRise;
            Quaternion facing = Facing(wall);
            if (finish == WallFinish.Logs)
            {
                float radius = logSpacing * 0.56f;
                float shift = wall.logShift ? logSpacing * 0.5f : 0f;
                int k0 = Mathf.CeilToInt((wall.top - wall.bottom - shift) / logSpacing - 0.5f);
                for (int k = k0; ; k++)
                {
                    float y = wall.bottom + shift + (k + 0.5f) * logSpacing;
                    if (y + radius * 0.4f > apex) break;
                    if (y < wall.top + 0.001f) continue;
                    float reach = GableReach(wall, y + radius * 0.8f);
                    if (reach < 0.15f) break;
                    float a = Mathf.Max(left, wall.gableCenter - reach);
                    float c = Mathf.Min(right, wall.gableCenter + reach);
                    Log(b, wall, a, c, y, radius, style.wall, Swatch.LogEnd, Swatch.LogEnd);
                }
                int corners = GableOutline(wall, left, right, chinkThickness * 0.5f);
                Swatch clay = PoiStyles.Darker(style.wall);
                if (corners >= 3) b.Extrude(outline, corners, -wall.outward * chinkThickness, clay, clay, clay);
                b.CollideRotated(Point(wall, wall.gableCenter, wall.top + wall.gableRise * 0.33f, 0f), facing, new Vector3((right - left) * 0.6f, wall.gableRise * 0.66f, wall.thickness));
                return;
            }
            if (finish == WallFinish.Siding || finish == WallFinish.Planks || finish == WallFinish.Metal)
            {
                float band = finish == WallFinish.Siding ? boardHeight : 0.5f;
                int k = Mathf.FloorToInt((wall.top - wall.bottom) / band + 0.001f);
                for (; ; k++)
                {
                    float a = Mathf.Max(wall.top, wall.bottom + k * band);
                    float c = wall.bottom + (k + 1) * band;
                    if (a >= apex - 0.01f) break;
                    if (c - a < 0.06f)
                    {
                        k++;
                        c += band;
                    }
                    c = Mathf.Min(c, apex);
                    bool inset = finish == WallFinish.Siding && k % 2 == 1;
                    float recess = inset ? 0.03f : 0f;
                    float knee = wall.top + wall.kneeRise;
                    if (wall.kneeRise > 0f && a < knee - 0.01f && c > knee + 0.01f)
                    {
                        GableBand(b, wall, style, a, knee, recess, left, right);
                        GableBand(b, wall, style, knee, c, recess, left, right);
                    }
                    else
                    {
                        GableBand(b, wall, style, a, c, recess, left, right);
                    }
                }
                return;
            }
            int count = GableOutline(wall, left, right, wall.thickness * 0.5f);
            if (count < 3) return;
            Swatch outer = style.wall;
            b.Extrude(outline, count, -wall.outward * wall.thickness, outer, style.inner, outer);
        }

        static int GableOutline(WallSpec wall, float left, float right, float w0)
        {
            float topLeft = GableTop(wall, left);
            float topRight = GableTop(wall, right);
            float apex = wall.top + wall.gableRise;
            int count = 0;
            outline[count++] = Point(wall, left, wall.top, w0);
            outline[count++] = Point(wall, right, wall.top, w0);
            if (topRight > wall.top + 0.005f) outline[count++] = Point(wall, right, topRight, w0);
            if (wall.kneeRise > 0f)
            {
                float kneeRight = wall.gableCenter + wall.kneeHalf;
                if (kneeRight < right - 0.01f && kneeRight > left + 0.01f) outline[count++] = Point(wall, kneeRight, wall.top + wall.kneeRise, w0);
            }
            if (wall.gableCenter > left + 0.01f && wall.gableCenter < right - 0.01f) outline[count++] = Point(wall, wall.gableCenter, apex, w0);
            if (wall.kneeRise > 0f)
            {
                float kneeLeft = wall.gableCenter - wall.kneeHalf;
                if (kneeLeft > left + 0.01f && kneeLeft < right - 0.01f) outline[count++] = Point(wall, kneeLeft, wall.top + wall.kneeRise, w0);
            }
            if (topLeft > wall.top + 0.005f) outline[count++] = Point(wall, left, topLeft, w0);
            return count;
        }

        static void GableBand(
            PoiBuild b,
            WallSpec wall,
            BuildingStyle style,
            float a,
            float c,
            float recess,
            float left,
            float right)
        {
            float reachBottom = GableReach(wall, a);
            float reachTop = GableReach(wall, c);
            float lb = Mathf.Max(left, wall.gableCenter - reachBottom);
            float rb = Mathf.Min(right, wall.gableCenter + reachBottom);
            float lt = Mathf.Max(left, wall.gableCenter - reachTop);
            float rt = Mathf.Min(right, wall.gableCenter + reachTop);
            if (rb - lb < 0.02f) return;
            float w = wall.thickness * 0.5f - recess;
            int count = 0;
            outline[count++] = Point(wall, lb, a, w);
            outline[count++] = Point(wall, rb, a, w);
            if (rt - lt > 0.01f)
            {
                outline[count++] = Point(wall, rt, c, w);
                outline[count++] = Point(wall, lt, c, w);
            }
            else
            {
                outline[count++] = Point(wall, (lt + rt) * 0.5f, c, w);
            }
            b.Extrude(outline, count, -wall.outward * (wall.thickness - recess), style.wall, PoiLinings.Gable(style, a), style.wall);
        }

        static void Frame(PoiBuild b, WallSpec wall, BuildingStyle style, WallHole hole, int index)
        {
            Quaternion facing = Facing(wall);
            float t = wall.thickness;
            float fw = wall.interior ? 0.07f : frameWidth;
            float left = hole.center - hole.width * 0.5f;
            float right = hole.center + hole.width * 0.5f;
            bool door = hole.isDoor;
            float sill = door ? hole.bottom : hole.bottom + sillHeight;
            float headBottom = hole.top - fw;
            float wIn = -t * 0.5f - frameIn;
            float wOut = t * 0.5f + frameOut;
            if (wall.interior)
            {
                wIn = -t * 0.5f - frameOut;
                wOut = t * 0.5f + frameOut;
            }
            bool logs = !wall.interior && style.finish == WallFinish.Logs;
            float tuck = logs ? 0.05f : 0f;
            Swatch trim = style.trim;
            float clearWidth = hole.width - fw * 2f;
            using (b.Role(PartRole.Structure))
            {
                if (hole.style != HoleStyle.Plain && hole.style != HoleStyle.Gap)
                {
                    float jambDepth = wOut - wIn;
                    float jambW = (wOut + wIn) * 0.5f;
                    float jambHeight = headBottom - sill;
                    float leftOuter = Mathf.Max(left - casing, 0.005f);
                    float rightOuter = Mathf.Min(right + casing, wall.length - 0.005f);
                    float faceIn = t * 0.5f + 0.002f;
                    float faceDepth = wOut - faceIn;
                    float faceW = (wOut + faceIn) * 0.5f;
                    float headTop = Mathf.Min(hole.top + casing, Mathf.Min(GableTop(wall, left), wall.top) - 0.005f);
                    b.Box(Point(wall, left + (fw - tuck) * 0.5f, sill + jambHeight * 0.5f, jambW), facing, new Vector3(fw + tuck, jambHeight, jambDepth), trim);
                    b.Box(Point(wall, right - (fw - tuck) * 0.5f, sill + jambHeight * 0.5f, jambW), facing, new Vector3(fw + tuck, jambHeight, jambDepth), trim);
                    b.Box(Point(wall, hole.center, (headBottom + hole.top) * 0.5f, jambW), facing, new Vector3(hole.width + tuck * 2f, hole.top - headBottom, jambDepth), trim);
                    if (!wall.interior && style.finish == WallFinish.Logs)
                    {
                        leftOuter = left;
                        rightOuter = right;
                        headTop = hole.top;
                    }
                    float casingBottom = door ? sill : hole.bottom;
                    float casingTop = headTop > hole.top + 0.01f ? headTop : hole.top;
                    if (left - leftOuter > 0.01f) b.Box(Point(wall, (leftOuter + left) * 0.5f, (casingBottom + casingTop) * 0.5f, faceW), facing, new Vector3(left - leftOuter, casingTop - casingBottom, faceDepth), trim);
                    if (rightOuter - right > 0.01f) b.Box(Point(wall, (right + rightOuter) * 0.5f, (casingBottom + casingTop) * 0.5f, faceW), facing, new Vector3(rightOuter - right, casingTop - casingBottom, faceDepth), trim);
                    if (headTop > hole.top + 0.01f) b.Box(Point(wall, hole.center, (hole.top + headTop) * 0.5f, faceW), facing, new Vector3(hole.width, headTop - hole.top, faceDepth), trim);
                    if (wall.interior)
                    {
                        float backW = -faceW;
                        if (left - leftOuter > 0.01f) b.Box(Point(wall, (leftOuter + left) * 0.5f, (casingBottom + casingTop) * 0.5f, backW), facing, new Vector3(left - leftOuter, casingTop - casingBottom, faceDepth), trim);
                        if (rightOuter - right > 0.01f) b.Box(Point(wall, (right + rightOuter) * 0.5f, (casingBottom + casingTop) * 0.5f, backW), facing, new Vector3(rightOuter - right, casingTop - casingBottom, faceDepth), trim);
                        if (headTop > hole.top + 0.01f) b.Box(Point(wall, hole.center, (hole.top + headTop) * 0.5f, backW), facing, new Vector3(hole.width, headTop - hole.top, faceDepth), trim);
                    }
                    float sillOut = t * 0.5f + (!wall.interior && style.finish == WallFinish.Logs ? 0.2f : 0.1f);
                    if (!door && logs) b.Box(Point(wall, hole.center, hole.bottom + sillHeight * 0.5f, (wIn + sillOut) * 0.5f), facing, new Vector3(hole.width + 0.1f, sillHeight, sillOut - wIn), trim);
                    else if (!door)
                    {
                        float lip = Mathf.Min(hole.width + 0.1f, rightOuter - leftOuter);
                        float face = t * 0.5f;
                        b.Box(Point(wall, hole.center, hole.bottom + sillHeight * 0.5f, (wIn + face) * 0.5f), facing, new Vector3(hole.width, sillHeight, face - wIn), trim);
                        b.Box(Point(wall, hole.center, hole.bottom + sillHeight * 0.5f, (face + sillOut) * 0.5f), facing, new Vector3(lip, sillHeight, sillOut - face), trim);
                    }
                }
                if (b.biome == Biome.Desert && !wall.interior && !door) Lintel(b, wall, facing, left, right, hole.top);
            }
            float clearBottom = sill;
            float clearTop = headBottom;
            switch (hole.style)
            {
                case HoleStyle.Window:
                case HoleStyle.Display:
                case HoleStyle.Tall:
                case HoleStyle.Small:
                    Pane(b, wall, style, facing, hole, left + fw, right - fw, clearBottom, clearTop);
                    b.Barrier(Point(wall, hole.center, (hole.bottom + hole.top) * 0.5f, 0f), facing, new Vector3(hole.width + 0.04f, hole.top - hole.bottom + 0.04f, 0.08f));
                    if (!wall.interior && style.shutters && hole.style == HoleStyle.Window) Shutters(b, wall, style, facing, hole, index);
                    if (!wall.interior && style.flowerBoxes && hole.style == HoleStyle.Window) FlowerBox(b, wall, facing, hole);
                    if (!wall.interior && style.snow && hole.style != HoleStyle.Display) SnowSill(b, wall, facing, hole);
                    break;
                case HoleStyle.Door:
                case HoleStyle.WideDoor:
                    Leaf(b, wall, style, facing, hole, left + fw, right - fw, clearBottom, clearTop, wIn);
                    break;
            }
            OpeningKind kind = door ? OpeningKind.Door : OpeningKind.Window;
            if (hole.style == HoleStyle.Passage || hole.style == HoleStyle.Arch) kind = OpeningKind.Passage;
            if (hole.style == HoleStyle.Small) kind = OpeningKind.Vent;
            b.RecordOpening(Point(wall, hole.center, clearBottom, 0f), wall.outward, clearWidth, clearBottom, clearTop, t, kind, wall.interior);
        }

        static void Lintel(PoiBuild b, WallSpec wall, Quaternion facing, float left, float right, float top)
        {
            float a = Mathf.Max(0.02f, left - 0.18f);
            float c = Mathf.Min(wall.length - 0.02f, right + 0.18f);
            if (top + 0.16f > wall.top - 0.02f) return;
            b.Box(Point(wall, (a + c) * 0.5f, top + casing + 0.08f, wall.thickness * 0.5f + 0.06f), facing, new Vector3(c - a, 0.16f, 0.12f), Swatch.WoodDark);
        }

        static void Pane(
            PoiBuild b,
            WallSpec wall,
            BuildingStyle style,
            Quaternion facing,
            WallHole hole,
            float s0,
            float s1,
            float y0,
            float y1)
        {
            if (s1 - s0 < 0.05f || y1 - y0 < 0.05f) return;
            Swatch glass = hole.style == HoleStyle.Tall ? Swatch.Stained : Swatch.Glass;
            b.Glass(Point(wall, (s0 + s1) * 0.5f, (y0 + y1) * 0.5f, 0f), facing, new Vector3(s1 - s0, y1 - y0, 0.03f), glass);
            if (!style.mullions && hole.style != HoleStyle.Display && hole.style != HoleStyle.Tall) return;
            Swatch bar = style.trim;
            const float barWidth = 0.05f;
            const float barDepth = 0.1f;
            float width = s1 - s0;
            float height = y1 - y0;
            using (b.Role(PartRole.Structure))
            {
                if (hole.style == HoleStyle.Display)
                {
                    int panes = Mathf.Max(1, Mathf.RoundToInt(width / 0.9f));
                    for (int i = 1; i < panes; i++) b.Box(Point(wall, s0 + width * i / panes, (y0 + y1) * 0.5f, 0f), facing, new Vector3(barWidth, height - 0.02f, barDepth), bar);
                    return;
                }
                if (hole.style == HoleStyle.Tall)
                {
                    for (int i = 1; i < 3; i++) b.Box(Point(wall, (s0 + s1) * 0.5f, y0 + height * i / 3f, 0f), facing, new Vector3(width - 0.02f, barWidth, barDepth), Swatch.MetalDark);
                    b.Box(Point(wall, (s0 + s1) * 0.5f, (y0 + y1) * 0.5f, 0f), facing, new Vector3(barWidth, height - 0.02f, barDepth), Swatch.MetalDark);
                    return;
                }
                if (width > 0.55f) b.Box(Point(wall, (s0 + s1) * 0.5f, (y0 + y1) * 0.5f, 0f), facing, new Vector3(barWidth, height - 0.02f, barDepth), bar);
                if (height > 0.6f) b.Box(Point(wall, (s0 + s1) * 0.5f, y0 + height * 0.55f, 0f), facing, new Vector3(width - 0.02f, barWidth, barDepth), bar);
            }
        }

        static void Shutters(PoiBuild b, WallSpec wall, BuildingStyle style, Quaternion facing, WallHole hole, int index)
        {
            float panel = hole.width * 0.5f - 0.02f;
            float leftEdge = hole.center - hole.width * 0.5f - casing - 0.01f;
            float rightEdge = hole.center + hole.width * 0.5f + casing + 0.01f;
            float room0 = index > 0 ? sorted[index - 1].center + sorted[index - 1].width * 0.5f + (sorted[index - 1].style == HoleStyle.Window ? panel + casing : casing) : 0.05f;
            float room1 = index + 1 < sorted.Count ? sorted[index + 1].center - sorted[index + 1].width * 0.5f - (sorted[index + 1].style == HoleStyle.Window ? panel + casing : casing) : wall.length - 0.05f;
            if (leftEdge - panel < room0 + 0.04f || rightEdge + panel > room1 - 0.04f) return;
            float height = hole.top - hole.bottom - sillHeight;
            float y = hole.bottom + sillHeight + height * 0.5f;
            float w = wall.thickness * 0.5f + 0.025f;
            using (b.Group("Veneziana", PartRole.Structure, true))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    float s = side < 0 ? leftEdge - panel * 0.5f : rightEdge + panel * 0.5f;
                    b.Box(Point(wall, s, y, w), facing, new Vector3(panel, height, 0.05f), style.shutter);
                    for (int k = 0; k < 3; k++)
                    {
                        float rail = hole.bottom + sillHeight + height * (0.18f + k * 0.32f);
                        b.Box(Point(wall, s, rail, w + 0.0425f), facing, new Vector3(panel - 0.06f, 0.07f, 0.035f), style.shutter == Swatch.White ? Swatch.PlasterCream : Swatch.White);
                    }
                }
            }
        }

        static void FlowerBox(PoiBuild b, WallSpec wall, Quaternion facing, WallHole hole)
        {
            float width = hole.width - 0.04f;
            float y = hole.bottom - 0.26f;
            float w = wall.thickness * 0.5f + 0.11f;
            using (b.Group("Floreira", PartRole.Prop, true))
            {
                var f = new ItemFrame(b, Point(wall, hole.center, y, w), facing);
                int seed = PoiGoods.Seed(b, f.origin);
                PoiFacade.FlowerBox(f, width, seed);
                using (b.Role(PartRole.Vegetation))
                {
                    int count = Mathf.Max(2, Mathf.RoundToInt(width / 0.22f));
                    for (int i = 0; i < count; i++)
                    {
                        float s = hole.center - width * 0.5f + (i + 0.5f) * width / count;
                        Swatch bloom = i % 2 == 0 ? Swatch.LeafLight : b.Pick(Swatch.ClothRed, Swatch.ClothYellow, Swatch.ClothPink, Swatch.White);
                        b.Skip(1);
                        PoiFacade.Blooms(f, Quaternion.Inverse(facing) * (Point(wall, s, y + 0.075f, w) - f.origin), bloom, i % 2 == 0, seed + i * 7);
                    }
                }
            }
        }

        static void SnowSill(PoiBuild b, WallSpec wall, Quaternion facing, WallHole hole)
        {
            using (b.Group("NeveJanela", PartRole.Decor, true)) b.Box(Point(wall, hole.center, hole.bottom + sillHeight + 0.035f, wall.thickness * 0.5f + 0.06f), facing, new Vector3(hole.width - 0.16f, 0.07f, 0.08f), Swatch.Snow);
        }

        static void Leaf(
            PoiBuild b,
            WallSpec wall,
            BuildingStyle style,
            Quaternion facing,
            WallHole hole,
            float s0,
            float s1,
            float y0,
            float y1,
            float inside)
        {
            float width = s1 - s0;
            float height = y1 - y0;
            if (width < 0.3f || height < 0.5f) return;
            bool wide = hole.style == HoleStyle.WideDoor;
            float stopW = inside + PoiDoors.thickness + PoiDoors.gap + PoiDoors.stopDepth * 0.5f;
            using (b.Role(PartRole.Structure))
            {
                Vector3 post = new Vector3(PoiDoors.stopWidth, height, PoiDoors.stopDepth);
                b.Box(Point(wall, s0 + PoiDoors.stopWidth * 0.5f, y0 + height * 0.5f, stopW), facing, post, style.trim);
                b.Box(Point(wall, s1 - PoiDoors.stopWidth * 0.5f, y0 + height * 0.5f, stopW), facing, post, style.trim);
                b.Box(Point(wall, (s0 + s1) * 0.5f, y1 - PoiDoors.stopWidth * 0.5f, stopW), facing, new Vector3(width - PoiDoors.stopWidth * 2f, PoiDoors.stopWidth, PoiDoors.stopDepth), style.trim);
            }
            int doorway = b.Doorway(Point(wall, (s0 + s1) * 0.5f, y0, 0f), wall.outward, width, height, wall.interior);
            float leafHeight = height - PoiDoors.gap * 2f;
            float leafWidth = wide ? width * 0.5f - PoiDoors.gap * 1.5f : width - PoiDoors.gap * 2f;
            for (int side = 0; side < 2; side++)
            {
                if (!wide && side == 0 == hole.leafRight) continue;
                float hinge = side == 0 ? s0 + PoiDoors.gap : s1 - PoiDoors.gap;
                b.DoorLeaf(doorway, Point(wall, hinge, y0 + PoiDoors.gap, inside), side == 0 ? wall.along : -wall.along, wall.outward, leafWidth, leafHeight, style.door, wide ? PoiDoors.gap * 1.5f : 0f, wide && side == 0);
            }
        }

        public static void Corner(PoiBuild b, Vector3 local, float size, float bottom, float top, BuildingStyle style, Vector2 outward)
        {
            float height = top - bottom;
            switch (style.finish)
            {
                case WallFinish.Logs:
                    return;
                case WallFinish.Adobe:
                    b.Frustum(new Vector3(local.x, bottom, local.z), size * 0.62f, size * 0.6f, height, 8, style.wall);
                    break;
                case WallFinish.Stone:
                case WallFinish.Plaster:
                    {
                        Swatch quoin = style.finish == WallFinish.Stone ? style.wallAlt : style.trim;
                        Swatch alternate = style.finish == WallFinish.Stone ? style.wall : style.trim;
                        int courses = Mathf.Max(1, Mathf.RoundToInt(height / 0.36f));
                        float course = height / courses;
                        for (int k = 0; k < courses; k++)
                        {
                            float grow = k % 2 == 0 ? 0.04f : 0f;
                            b.Box(new Vector3(local.x + outward.x * grow * 0.5f, bottom + (k + 0.5f) * course, local.z + outward.y * grow * 0.5f), new Vector3(size + grow, course, size + grow), k % 2 == 0 ? quoin : alternate);
                        }
                        break;
                    }
                default:
                    b.Faces(new Vector3(local.x, bottom + height * 0.5f, local.z), Quaternion.identity, new Vector3(size, height, size), style.trim, PoiBuild.faceAll & ~PoiBuild.faceBottom);
                    break;
            }
            b.Collide(new Vector3(local.x, bottom + height * 0.5f, local.z), new Vector3(size, height, size));
        }
    }
}
