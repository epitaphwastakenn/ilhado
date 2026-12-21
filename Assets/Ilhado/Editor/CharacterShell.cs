using System;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public sealed class ShellSpec
    {
        public float thetaFrom = -Mathf.PI;
        public float thetaTo = Mathf.PI;
        public int columns = 40;
        public int rows = 12;
        public Func<float, float> bottom;
        public Func<float, float> top;
        public Func<float, float, float> thickness;
        public Func<float, float, int> slotAt;
        public float curtain = -1f;
        public float flare;
        public float rimDepth = 0.004f;
        public bool rimBottom = true;
        public Influence influence = Influence.One(CharacterBody.head);
        public Func<Vector3, Influence> influenceAt;
        public bool torso;
        public int slot = CharacterLook.hair;
        public int rimSlot = -1;
        public Func<float, float, float> tipAt;
        public bool lining;

        public bool mapped => slot >= CharacterLook.mapped;
    }

    public static class HeadShell
    {
        const int samples = 40;

        public static void Build(Sculpt sculpt, ShellSpec spec)
        {
            bool closed = spec.thetaTo - spec.thetaFrom >= Mathf.PI * 2f - 0.001f;
            bool pole = spec.top == null;
            int columns = spec.columns;
            int columnCount = closed ? columns : columns + 1;
            int rowCount = pole ? spec.rows : spec.rows + 1;
            var outer = new int[columnCount, rowCount];
            var facing = new Vector3[columnCount, rowCount];
            var bottomBase = new Vector3[columnCount];
            var bottomNormal = new Vector3[columnCount];
            var topBase = new Vector3[columnCount];
            var topNormal = new Vector3[columnCount];
            var points = new Vector3[samples + 1];
            var normals = new Vector3[samples + 1];
            var lengths = new float[samples + 1];
            for (int c = 0; c < columnCount; c++)
            {
                float theta = Theta(spec, c);
                float yBottom = spec.bottom(theta);
                float yTop = pole ? CharacterBody.crownPole.y : spec.top(theta);
                if (yTop < yBottom) yTop = yBottom;
                Meridian(spec, theta, yBottom, yTop, points, normals, lengths);
                for (int r = 0; r < rowCount; r++)
                {
                    float v = r / (float)spec.rows;
                    Sample(points, normals, lengths, v, out Vector3 point, out Vector3 normal);
                    float depth = spec.thickness(theta, v);
                    facing[c, r] = normal;
                    outer[c, r] = sculpt.Add(point + normal * depth, InfluenceAt(spec, point + normal * depth));
                    MapStrand(sculpt, spec, outer[c, r], theta, v);
                }
                Sample(points, normals, lengths, 0f, out bottomBase[c], out bottomNormal[c]);
                Sample(points, normals, lengths, 1f, out topBase[c], out topNormal[c]);
            }
            int quads = closed ? columnCount : columnCount - 1;
            for (int c = 0; c < quads; c++)
            {
                int next = (c + 1) % columnCount;
                float theta = Theta(spec, c) + (spec.thetaTo - spec.thetaFrom) * 0.5f / columns;
                for (int r = 0; r + 1 < rowCount; r++)
                {
                    float v = (r + 0.5f) / spec.rows;
                    int slot = spec.slotAt != null ? spec.slotAt(theta, v) : spec.slot;
                    Vector3 outward = Outward(sculpt, outer[c, r], outer[next, r], outer[next, r + 1], outer[c, r + 1], facing[c, r] + facing[next, r] + facing[next, r + 1] + facing[c, r + 1]);
                    sculpt.Quad(outer[c, r], outer[next, r], outer[next, r + 1], outer[c, r + 1], outward, slot);
                }
            }
            int rim = spec.rimSlot >= 0 ? spec.rimSlot : spec.slot;
            if (spec.lining) Lining(sculpt, spec, outer, columnCount, quads, rowCount, rim);
            if (pole)
            {
                float poleDepth = spec.thickness(0f, 1f);
                int apex = sculpt.Add(CharacterBody.crownPole + Vector3.up * poleDepth, spec.influence);
                MapStrand(sculpt, spec, apex, float.NaN, 1f);
                int last = rowCount - 1;
                for (int c = 0; c < quads; c++)
                {
                    int next = (c + 1) % columnCount;
                    float theta = Theta(spec, c);
                    int slot = spec.slotAt != null ? spec.slotAt(theta, 1f) : spec.slot;
                    sculpt.Triangle(outer[c, last], outer[next, last], apex, Vector3.up, slot);
                }
            }
            else
            {
                Rim(sculpt, spec, outer, rowCount - 1, rowCount - 2, topBase, topNormal, columnCount, closed, rim);
            }
            if (spec.rimBottom) Rim(sculpt, spec, outer, 0, 1, bottomBase, bottomNormal, columnCount, closed, rim);
            if (closed) return;
            SideRim(sculpt, spec, outer, 0, 1, rowCount, rim, pole);
            SideRim(sculpt, spec, outer, columnCount - 1, columnCount - 2, rowCount, rim, pole);
        }

        static void Lining(
            Sculpt sculpt,
            ShellSpec spec,
            int[,] outer,
            int columnCount,
            int quads,
            int rowCount,
            int slot
        )
        {
            var inner = new int[columnCount, rowCount];
            for (int c = 0; c < columnCount; c++)
            {
                float theta = Theta(spec, c);
                for (int r = 0; r < rowCount; r++)
                {
                    Vector3 p = sculpt.Position(outer[c, r]);
                    BaseSurface(spec, theta, p.y, out Vector3 point, out Vector3 normal);
                    Vector3 at = Vector3.Lerp(p, new Vector3(point.x, p.y, point.z), 0.85f) - normal * spec.rimDepth;
                    inner[c, r] = sculpt.Add(at, InfluenceAt(spec, at));
                    MapStrand(sculpt, spec, inner[c, r], theta, r / (float)spec.rows);
                }
            }
            for (int c = 0; c < quads; c++)
            {
                int next = (c + 1) % columnCount;
                for (int r = 0; r + 1 < rowCount; r++)
                {
                    if (sculpt.Position(outer[c, r]).y > spec.curtain && sculpt.Position(outer[next, r]).y > spec.curtain) continue;
                    Vector3 center = (sculpt.Position(inner[c, r]) + sculpt.Position(inner[next, r + 1])) * 0.5f;
                    sculpt.Quad(inner[c, r], inner[next, r], inner[next, r + 1], inner[c, r + 1], new Vector3(-center.x, 0f, -center.z), slot);
                }
            }
        }

        static Vector3 Outward(Sculpt sculpt, int a, int b, int c, int d, Vector3 fallback)
        {
            Vector3 normal = Vector3.Cross(sculpt.Position(b) - sculpt.Position(a), sculpt.Position(d) - sculpt.Position(a));
            return Vector3.Dot(normal, fallback) >= 0f ? normal : -normal;
        }

        static void Rim(
            Sculpt sculpt,
            ShellSpec spec,
            int[,] outer,
            int row,
            int neighbour,
            Vector3[] bases,
            Vector3[] normals,
            int columnCount,
            bool closed,
            int slot
        )
        {
            var inner = new int[columnCount];
            for (int c = 0; c < columnCount; c++)
            {
                inner[c] = sculpt.Add(bases[c] - normals[c] * spec.rimDepth, InfluenceAt(spec, bases[c]));
                MapStrand(sculpt, spec, inner[c], Theta(spec, c), row / (float)spec.rows);
            }
            int quads = closed ? columnCount : columnCount - 1;
            for (int c = 0; c < quads; c++)
            {
                int next = (c + 1) % columnCount;
                Vector3 away = sculpt.Position(outer[c, row]) - sculpt.Position(outer[c, neighbour]) + sculpt.Position(outer[next, row]) - sculpt.Position(outer[next, neighbour]);
                sculpt.Quad(outer[c, row], outer[next, row], inner[next], inner[c], away, slot);
            }
        }

        static void SideRim(
            Sculpt sculpt,
            ShellSpec spec,
            int[,] outer,
            int column,
            int neighbour,
            int rowCount,
            int slot,
            bool pole
        )
        {
            float theta = Theta(spec, column);
            float yBottom = spec.bottom(theta);
            float yTop = pole ? CharacterBody.crownPole.y : spec.top(theta);
            var points = new Vector3[samples + 1];
            var normals = new Vector3[samples + 1];
            var lengths = new float[samples + 1];
            Meridian(spec, theta, yBottom, Mathf.Max(yBottom, yTop), points, normals, lengths);
            var inner = new int[rowCount];
            for (int r = 0; r < rowCount; r++)
            {
                Sample(points, normals, lengths, r / (float)spec.rows, out Vector3 point, out Vector3 normal);
                inner[r] = sculpt.Add(point - normal * spec.rimDepth, InfluenceAt(spec, point));
                MapStrand(sculpt, spec, inner[r], theta, r / (float)spec.rows);
            }
            for (int r = 0; r + 1 < rowCount; r++)
            {
                Vector3 away = sculpt.Position(outer[column, r]) - sculpt.Position(outer[neighbour, r]);
                sculpt.Quad(outer[column, r], outer[column, r + 1], inner[r + 1], inner[r], away, slot);
            }
        }

        static void MapStrand(Sculpt sculpt, ShellSpec spec, int vertex, float theta, float v)
        {
            if (!spec.mapped) return;
            float across = float.IsNaN(theta) ? theta : Mathf.DeltaAngle(0f, theta * Mathf.Rad2Deg) / 360f;
            sculpt.Map(vertex, CharacterLook.GroupOf(spec.slot), across, spec.tipAt != null && !float.IsNaN(theta) ? spec.tipAt(theta, v) : 1f - v);
        }

        static Influence InfluenceAt(ShellSpec spec, Vector3 point) => spec.influenceAt != null ? spec.influenceAt(point) : spec.influence;

        static float Theta(ShellSpec spec, int column) => spec.thetaFrom + (spec.thetaTo - spec.thetaFrom) * column / spec.columns;

        public static void BaseSurface(ShellSpec spec, float theta, float y, out Vector3 point, out Vector3 normal)
        {
            if (spec.curtain > 0f && y < spec.curtain)
            {
                Vector3 anchor = CharacterBody.HeadSurface(theta, spec.curtain);
                Vector3 flat = CharacterBody.HeadNormal(theta, spec.curtain);
                flat.y = 0f;
                flat.Normalize();
                float drop = spec.curtain - y;
                point = new Vector3(anchor.x, y, anchor.z) + flat * (drop * spec.flare);
                normal = flat;
                return;
            }
            if (spec.torso)
            {
                point = CharacterBody.TorsoSurface(theta, y);
                normal = CharacterBody.TorsoNormal(theta, y);
                return;
            }
            point = CharacterBody.HeadSurface(theta, y);
            normal = CharacterBody.HeadNormal(theta, y);
        }

        static void Meridian(
            ShellSpec spec,
            float theta,
            float yBottom,
            float yTop,
            Vector3[] points,
            Vector3[] normals,
            float[] lengths
        )
        {
            for (int k = 0; k <= samples; k++)
            {
                float y = Mathf.Lerp(yBottom, yTop, k / (float)samples);
                if (k == samples && spec.top == null) y = CharacterBody.crownPole.y - 0.0005f;
                BaseSurface(spec, theta, y, out points[k], out normals[k]);
                lengths[k] = k == 0 ? 0f : lengths[k - 1] + Vector3.Distance(points[k], points[k - 1]);
            }
        }

        static void Sample(Vector3[] points, Vector3[] normals, float[] lengths, float v, out Vector3 point, out Vector3 normal)
        {
            float total = lengths[samples];
            if (total <= 1e-6f)
            {
                point = points[0];
                normal = normals[0];
                return;
            }
            float target = Mathf.Clamp01(v) * total;
            for (int k = 1; k <= samples; k++)
            {
                if (lengths[k] < target && k < samples) continue;
                float span = Mathf.Max(1e-6f, lengths[k] - lengths[k - 1]);
                float t = Mathf.Clamp01((target - lengths[k - 1]) / span);
                point = Vector3.Lerp(points[k - 1], points[k], t);
                normal = Vector3.Slerp(normals[k - 1], normals[k], t).normalized;
                return;
            }
            point = points[samples];
            normal = normals[samples];
        }

        public static float Around(float theta, float front, float temple, float side, float back)
        {
            float a = Mathf.Abs(Mathf.DeltaAngle(0f, theta * Mathf.Rad2Deg));
            if (a < 34f) return Mathf.Lerp(front, temple, CharacterBody.Smooth(0f, 34f, a));
            if (a < 88f) return Mathf.Lerp(temple, side, CharacterBody.Smooth(34f, 88f, a));
            return Mathf.Lerp(side, back, CharacterBody.Smooth(88f, 180f, a));
        }
    }
}
