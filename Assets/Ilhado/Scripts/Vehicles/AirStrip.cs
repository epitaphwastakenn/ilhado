using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AirStrip
    {
        const float approachReach = 650f;

        public struct Line
        {
            public Vector3 start;
            public Vector3 end;
            public float width;
            public float yaw;

            public float length => Vector3.Distance(start, end);
            public Vector3 middle => (start + end) * 0.5f;
        }

        static readonly List<Line> lines = new List<Line>();

        public static IReadOnlyList<Line> all => lines;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => lines.Clear();

        public static void Clear() => lines.Clear();

        public static void Add(Vector3 start, Vector3 end, float width) => lines.Add(Of(start, end, width));

        static Line Of(Vector3 start, Vector3 end, float width)
        {
            Vector3 way = end - start;
            return new Line { start = start, end = end, width = width, yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg };
        }

        public static bool Nearest(Vector3 position, float heading, out Line found)
        {
            found = default;
            float best = approachReach;
            for (int i = 0; i < lines.Count * 2; i++)
            {
                Line line = lines[i / 2];
                if (i % 2 == 1) line = Of(line.end, line.start, line.width);
                if (Mathf.Abs(Mathf.DeltaAngle(heading, line.yaw)) > 75f) continue;
                Vector3 way = Quaternion.Euler(0f, line.yaw, 0f) * Vector3.forward;
                float past = Vector3.Dot(position - line.start, way);
                if (past > line.length * 0.7f) continue;
                float distance = new Vector2(position.x - line.start.x, position.z - line.start.z).magnitude;
                if (distance >= best) continue;
                best = distance;
                found = line;
            }
            return best < approachReach;
        }

        public static bool On(Vector3 position, float heading, out float left)
        {
            left = 0f;
            for (int i = 0; i < lines.Count; i++)
            {
                Line line = lines[i];
                float turned = Mathf.Abs(Mathf.DeltaAngle(heading, line.yaw));
                if (turned > 30f && turned < 150f || Mathf.Abs(position.y - line.start.y) > 4f) continue;
                Quaternion turn = Quaternion.Euler(0f, line.yaw, 0f);
                Vector3 way = position - line.start;
                float along = Vector3.Dot(way, turn * Vector3.forward);
                float span = line.length;
                if (Mathf.Abs(Vector3.Dot(way, turn * Vector3.right)) > line.width * 0.5f + 3f || along < -20f || along > span + 20f) continue;
                left = turned < 90f ? span - along : along;
                return true;
            }
            return false;
        }

        public static bool Closest(Vector3 position, out Line found)
        {
            found = default;
            float best = float.MaxValue;
            for (int i = 0; i < lines.Count; i++)
            {
                float distance = (lines[i].middle - position).sqrMagnitude;
                if (distance >= best) continue;
                best = distance;
                found = lines[i];
            }
            return best < float.MaxValue;
        }
    }
}
