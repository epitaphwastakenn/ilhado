using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class VultoSpot
    {
        static readonly Vector2[] ring = { new Vector2(1f, 0f), new Vector2(0.71f, 0.71f), new Vector2(0f, 1f), new Vector2(-0.71f, 0.71f), new Vector2(-1f, 0f), new Vector2(-0.71f, -0.71f), new Vector2(0f, -1f), new Vector2(0.71f, -0.71f) };

        public readonly List<Vector3> path = new List<Vector3>(64);
        readonly List<float> marks = new List<float>(64);
        public VultoKind kind;
        public float length;
        public float seenFrom;
        public float hiddenFrom;
        public float speed;
        public float share;
        public Vector3 eye;
        public float born;
        public bool ambush;
        public bool ownBase;
        public bool bare;
        public bool comes;
        public WorldDoor door;
        public Vector3 mouth;
        public Vector3 inward;
        public float darkFrom;
        public float darkFull;

        public Vector3 start => path[0];
        public Vector3 end => path[path.Count - 1];

        public void Clear(VultoKind next)
        {
            kind = next;
            path.Clear();
            marks.Clear();
            length = seenFrom = hiddenFrom = speed = share = 0f;
            ambush = false;
            ownBase = false;
            bare = false;
            comes = false;
            door = null;
            darkFrom = darkFull = 0f;
            born = Time.time;
        }

        public void Take(List<Vector3> points, int first, int count, bool reversed)
        {
            path.Clear();
            for (int i = 0; i < count; i++) path.Add(points[reversed ? first + count - 1 - i : first + i]);
            Measure();
        }

        public void Measure()
        {
            marks.Clear();
            length = 0f;
            for (int i = 0; i < path.Count; i++)
            {
                if (i > 0) length += Vector3.Distance(path[i - 1], path[i]);
                marks.Add(length);
            }
        }

        public void Extend(Vector3 point)
        {
            length += Vector3.Distance(end, point);
            path.Add(point);
            marks.Add(length);
        }

        public Vector3 At(float arc)
        {
            if (arc <= 0f || path.Count == 1) return path[0];
            for (int i = 1; i < path.Count; i++)
            {
                if (arc > marks[i]) continue;
                float span = marks[i] - marks[i - 1];
                return Vector3.Lerp(path[i - 1], path[i], span > 0.0001f ? (arc - marks[i - 1]) / span : 1f);
            }
            return end;
        }

        public float Nearest(Vector3 point, float from, float to)
        {
            float best = from;
            float bestGap = float.MaxValue;
            for (int i = 1; i < path.Count; i++)
            {
                if (marks[i] < from || marks[i - 1] > to) continue;
                Vector3 a = path[i - 1];
                Vector3 way = path[i] - a;
                float span = way.x * way.x + way.z * way.z;
                float t = span > 0.00001f ? Mathf.Clamp01(((point.x - a.x) * way.x + (point.z - a.z) * way.z) / span) : 1f;
                Vector3 off = a + way * t - point;
                float gap = off.x * off.x + off.z * off.z;
                float arc = Mathf.Clamp(Mathf.Lerp(marks[i - 1], marks[i], t), from, to);
                if (gap >= bestGap) continue;
                bestGap = gap;
                best = arc;
            }
            return best;
        }

        public float Mark(int index) => marks[Mathf.Clamp(index, 0, marks.Count - 1)];

        public Vector3 Course(float arc)
        {
            Vector3 way = At(arc + 0.35f) - At(arc - 0.35f);
            way.y = 0f;
            if (way.sqrMagnitude < 0.0001f) way = Vector3.ProjectOnPlane(end - start, Vector3.up);
            return way.sqrMagnitude > 0.0001f ? way.normalized : Vector3.forward;
        }

        public static void Shape(Vector3 feet, List<Vector3> points)
        {
            points.Clear();
            for (int i = 0; i < ring.Length; i++)
            {
                var side = new Vector3(ring[i].x, 0f, ring[i].y);
                points.Add(feet + side * 0.32f + Vector3.up * 0.02f);
                points.Add(feet + side * 0.78f + Vector3.up * 1.88f);
            }
            points.Add(feet + Vector3.up * 2.18f);
        }
    }
}
