using UnityEngine;

namespace Ilhado
{
    public sealed class MolePath
    {
        const float spacing = 0.4f;
        const float dive = 0.07f;
        const float level = 14f;
        const float emerge = 3.8f;

        readonly Vector3[] points;
        readonly Vector3 entry;
        readonly Vector3 leave;

        public float run { get; }
        public Vector3 start => points[0];
        public Vector3 end => points[points.Length - 1];
        public Vector3 direction => entry;

        public MolePath(MoleData mole)
        {
            float lift = MoleRig.radius * mole.scale;
            const int fine = 48;
            var flat = new Vector2[fine + 1];
            var arcs = new float[fine + 1];
            for (int i = 0; i <= fine; i++)
            {
                flat[i] = Curve(mole, i / (float)fine);
                if (i > 0) arcs[i] = arcs[i - 1] + Vector2.Distance(flat[i], flat[i - 1]);
            }
            run = arcs[fine];
            int count = Mathf.Max(2, Mathf.CeilToInt(run / spacing) + 1);
            points = new Vector3[count];
            var floors = new float[count];
            int at = 1;
            for (int i = 0; i < count; i++)
            {
                float along = run * i / (count - 1);
                while (at < fine && arcs[at] < along) at++;
                float share = Mathf.InverseLerp(arcs[at - 1], arcs[at], along);
                Vector2 spot = Vector2.Lerp(flat[at - 1], flat[at], share);
                points[i] = new Vector3(spot.x, 0f, spot.y);
            }
            int inner = Mathf.Min(count - 1, Mathf.CeilToInt(1.4f / spacing));
            for (int i = 0; i < count; i++)
            {
                Vector3 spot = points[Mathf.Max(i, inner)];
                floors[i] = Game.terrain != null ? Game.terrain.GetHeight(spot.x, spot.z) : mole.target.y;
            }
            for (int i = 0; i < count; i++)
            {
                float sum = 0f;
                float weight = 0f;
                for (int k = -4; k <= 4; k++)
                {
                    float part = 5f - Mathf.Abs(k);
                    sum += floors[Mathf.Clamp(i + k, 0, count - 1)] * part;
                    weight += part;
                }
                points[i].y = sum / weight + lift;
            }
            Vector3 way = points[1] - points[0];
            way.y = 0f;
            entry = way.sqrMagnitude > 0.0001f ? way.normalized : Vector3.forward;
            if (mole.surfaced)
            {
                entry = (entry + Vector3.up * (lift * 2f / emerge)).normalized;
                for (int i = 0; i < count; i++)
                {
                    float under = 1f - Mathf.Min(1f, run * i / (count - 1) / emerge);
                    points[i].y -= lift * under * under;
                }
            }
            leave = (points[count - 1] - points[count - 2]).normalized;
        }

        public static Vector2 Curve(MoleData mole, float t) => Curve(new Vector2(mole.breach.x, mole.breach.z), new Vector2(mole.bend.x, mole.bend.z), new Vector2(mole.target.x, mole.target.z), t);

        public static Vector2 Curve(Vector2 from, Vector2 bend, Vector2 to, float t)
        {
            float u = 1f - t;
            return from * (u * u) + bend * (2f * u * t) + to * (t * t);
        }

        public Vector3 At(float along)
        {
            if (along <= 0f)
            {
                float back = -along;
                Vector3 spot = points[0] - entry * back;
                if (back > level) spot.y -= dive * Mathf.Pow(back - level, 1.5f);
                return spot;
            }
            if (along >= run) return end + leave * (along - run);
            float place = along / run * (points.Length - 1);
            int index = Mathf.Min((int)place, points.Length - 2);
            return Vector3.Lerp(points[index], points[index + 1], place - index);
        }

        public void Pose(float front, float back, out Vector3 position, out Quaternion rotation)
        {
            Vector3 ahead = At(front);
            Vector3 behind = At(back);
            position = (ahead + behind) * 0.5f;
            Vector3 way = ahead - behind;
            rotation = Quaternion.LookRotation(way.sqrMagnitude > 0.0001f ? way : entry, Vector3.up);
        }
    }
}
