using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class CharacterHair
    {
        public const int styleCount = 32;

        static readonly Vector3 middle = new Vector3(0f, 1.62f, 0f);

        public static float HatLine(float theta) => HeadShell.Around(theta, 1.716f, 1.7f, 1.668f, 1.632f);

        static float Noise(int seed)
        {
            uint h = (uint)seed * 2654435761u;
            h ^= h >> 15;
            h *= 2246822519u;
            h ^= h >> 13;
            return (h & 0xFFFFFF) / 16777216f;
        }

        static float Noise(int seed, float from, float to) => from + (to - from) * Noise(seed);

        static bool Inside(Vector3 p)
        {
            if (p.y >= CharacterBody.crownPole.y) return false;
            Section section = CharacterBody.HeadAt(p.y);
            if (section.width < 0.0005f) return false;
            float n = section.squareness;
            return Mathf.Pow(Mathf.Abs(p.x / section.width), n) + Mathf.Pow(Mathf.Abs((p.z - section.offset) / section.depth), n) <= 1f;
        }

        static float ThetaOf(Vector3 p, float y)
        {
            Section section = CharacterBody.HeadAt(y);
            float n = section.squareness * 0.5f;
            float width = Mathf.Max(0.001f, section.width);
            float depth = Mathf.Max(0.001f, section.depth);
            float across = p.x / width;
            float along = (p.z - section.offset) / depth;
            return Mathf.Atan2(Mathf.Sign(across) * Mathf.Pow(Mathf.Abs(across), n), Mathf.Sign(along) * Mathf.Pow(Mathf.Abs(along), n));
        }

        public static void Surface(float yaw, float elevation, out Vector3 point, out Vector3 normal) => Surface(Compass(yaw, elevation), out point, out normal);

        static void Surface(Vector3 direction, out Vector3 point, out Vector3 normal)
        {
            float low = 0f;
            float high = 0.5f;
            for (int i = 0; i < 26; i++)
            {
                float mid = (low + high) * 0.5f;
                if (Inside(middle + direction * mid)) low = mid;
                else high = mid;
            }
            point = middle + direction * low;
            float y = Mathf.Min(point.y, CharacterBody.crownPole.y - 0.006f);
            normal = CharacterBody.HeadNormal(ThetaOf(point, y), y);
            float top = CharacterBody.Smooth(0.92f, 0.998f, direction.y);
            normal = Vector3.Slerp(normal.sqrMagnitude > 0.1f ? normal : Vector3.up, Vector3.up, top).normalized;
        }

        static Vector3 Scalp(float yaw, float elevation, float lift)
        {
            Surface(yaw, elevation, out Vector3 point, out Vector3 normal);
            return point + normal * lift;
        }

        static float Around(Vector3 p) => Mathf.Atan2(p.x, p.z) / (Mathf.PI * 2f);

        static Influence HairInfluence(Vector3 p)
        {
            float back = CharacterBody.Smooth(0.02f, -0.1f, p.z);
            float low = CharacterBody.Smooth(1.56f, 1.26f, p.y);
            return Influence.Blend(CharacterBody.head, CharacterBody.ponytail, back * low * 0.8f);
        }

        static int Tone(int tone) => tone >= dark ? CharacterLook.whiskerShade + Mathf.Clamp(tone - dark, 0, 1) : CharacterLook.strandDeep + Mathf.Clamp(tone, 0, 3);

        static void Dye(Sculpt sculpt, int from, float across, Func<Vector3, float> tip, int group = CharacterLook.hairGroup)
        {
            for (int i = from; i < sculpt.vertexCount; i++) sculpt.Map(i, group, across, Mathf.Clamp01(tip(sculpt.Position(i))));
        }

        static void Weigh(Sculpt sculpt, int from, Func<Vector3, Influence> influence)
        {
            for (int i = from; i < sculpt.vertexCount; i++) sculpt.Reweight(i, influence(sculpt.Position(i)));
        }

        struct Flow
        {
            public float root;
            public float end;
            public float belly;
            public float tipFrom;
            public float tipTo;
            public int sides;

            public static Flow plain => new Flow { root = 0.7f, end = 0.06f, belly = 0.38f, tipFrom = 0f, tipTo = 1f, sides = 6 };

            public Flow Tips(float from, float to)
            {
                Flow copy = this;
                copy.tipFrom = from;
                copy.tipTo = to;
                return copy;
            }

            public Flow Shape(float rootScale, float bellyAt, float endScale)
            {
                Flow copy = this;
                copy.root = rootScale;
                copy.belly = bellyAt;
                copy.end = endScale;
                return copy;
            }

            public float Profile(float t)
            {
                if (t < belly) return Mathf.Lerp(root, 1f, CharacterBody.Smooth(0f, belly, t));
                return Mathf.Lerp(1f, end, Mathf.Pow((t - belly) / (1f - belly), 1.5f));
            }
        }

        static List<Vector3> Spline(IList<Vector3> points, int steps)
        {
            var result = new List<Vector3>();
            int count = points.Count;
            for (int i = 0; i + 1 < count; i++)
            {
                Vector3 a = points[Mathf.Max(0, i - 1)];
                Vector3 b = points[i];
                Vector3 c = points[i + 1];
                Vector3 d = points[Mathf.Min(count - 1, i + 2)];
                for (int k = 0; k < steps; k++)
                {
                    float t = k / (float)steps;
                    float t2 = t * t;
                    float t3 = t2 * t;
                    result.Add((b * 2f + (c - a) * t + (a * 2f - b * 5f + c * 4f - d) * t2 + (b * 3f - a - c * 3f + d) * t3) * 0.5f);
                }
            }
            result.Add(points[count - 1]);
            return result;
        }

        static void Clump(
            Sculpt sculpt,
            IList<Vector3> path,
            IList<Vector3> normals,
            float width,
            float thick,
            int tone,
            Flow flow
        )
        {
            int from = sculpt.vertexCount;
            int last = path.Count - 1;
            int[] previous = null;
            Vector3 root = path[0];
            Vector3 heart = path[last / 2];
            for (int i = 0; i <= last; i++)
            {
                float t = i / (float)last;
                float profile = flow.Profile(t);
                Vector3 axis = i == 0 ? path[1] - path[0] : i == last ? path[last] - path[last - 1] : (path[i + 1] - path[i]).normalized + (path[i] - path[i - 1]).normalized;
                var spec = new RingSpec(path[i], axis.normalized, width * 0.5f * profile, thick * 0.5f * Mathf.Lerp(0.35f, 1f, profile), 1.8f);
                int[] ring = CharacterBody.Ring(sculpt, spec, flow.sides, Influence.One(CharacterBody.head), normals[i]);
                if (previous == null) sculpt.Cap(ring, path[0] - axis.normalized * thick * 0.3f, Influence.One(CharacterBody.head), Tone(tone));
                else ring = sculpt.Bridge(previous, ring, Tone(tone));
                previous = ring;
            }
            Vector3 end = (path[last] - path[last - 1]).normalized;
            sculpt.Cap(previous, path[last] + end * width * 0.5f * Mathf.Max(0.35f, flow.end), Influence.One(CharacterBody.head), Tone(tone));
            float total = 0f;
            for (int i = 1; i <= last; i++) total += Vector3.Distance(path[i - 1], path[i]);
            Dye(sculpt, from, Around(heart * 0.5f + root * 0.5f), p => Mathf.Lerp(flow.tipFrom, flow.tipTo, Along(path, p, total)));
            Weigh(sculpt, from, HairInfluence);
        }

        static float Along(IList<Vector3> path, Vector3 p, float total)
        {
            float best = float.MaxValue;
            float walked = 0f;
            float result = 0f;
            for (int i = 0; i + 1 < path.Count; i++)
            {
                Vector3 segment = path[i + 1] - path[i];
                float length = segment.magnitude;
                float t = Mathf.Clamp01(Vector3.Dot(p - path[i], segment) / Mathf.Max(1e-8f, length * length));
                float distance = (path[i] + segment * t - p).sqrMagnitude;
                if (distance < best)
                {
                    best = distance;
                    result = walked + length * t;
                }
                walked += length;
            }
            return result / Mathf.Max(1e-6f, total);
        }

        static void Lock(Sculpt sculpt, float width, float thick, int tone, Flow flow, params float[] steps)
        {
            var controls = new List<Vector3>();
            for (int i = 0; i + 2 < steps.Length; i += 3) controls.Add(new Vector3(steps[i], steps[i + 1], steps[i + 2]));
            List<Vector3> dense = Spline(controls, 3);
            var path = new List<Vector3>();
            var normals = new List<Vector3>();
            foreach (Vector3 step in dense)
            {
                Surface(step.x, step.y, out Vector3 point, out Vector3 normal);
                path.Add(point + normal * step.z);
                normals.Add(normal);
            }
            Clump(sculpt, path, normals, width, thick, tone, flow);
        }

        static void Hang(Sculpt sculpt, float width, float thick, int tone, Flow flow, params Vector3[] points)
        {
            List<Vector3> path = Spline(points, 3);
            var normals = new List<Vector3>();
            foreach (Vector3 p in path)
            {
                var away = new Vector3(p.x, Mathf.Max(0f, p.y - 1.74f), p.z + 0.02f);
                normals.Add(away.normalized);
            }
            Clump(sculpt, path, normals, width, thick, tone, flow);
        }

        static void Curl(Sculpt sculpt, Vector3 center, float radius, int tone, float tip, int seed)
        {
            int from = sculpt.vertexCount;
            var radii = new Vector3(radius * Noise(seed, 0.9f, 1.12f), radius * Noise(seed + 1, 0.86f, 1.08f), radius * Noise(seed + 2, 0.9f, 1.12f));
            Quaternion turn = Quaternion.Euler(Noise(seed + 3, 0f, 180f), Noise(seed + 4, 0f, 360f), 0f);
            Shapes.Blob(sculpt, center, radii, turn, 2f, 2f, 4, 7, HairInfluence(center), Tone(tone));
            Dye(sculpt, from, Around(center), p => tip);
        }

        static void Rope(
            Sculpt sculpt,
            IList<Vector3> points,
            float start,
            float end,
            float bumps,
            int tone,
            float tipFrom,
            float tipTo,
            int sides = 6
        )
        {
            int from = sculpt.vertexCount;
            List<Vector3> path = Spline(points, 3);
            var radii = new List<float>();
            for (int i = 0; i < path.Count; i++) radii.Add(Mathf.Lerp(start, end, i / (float)(path.Count - 1)) * (1f + bumps * (i % 2 == 0 ? 1f : -1f)));
            Shapes.Tube(sculpt, path, radii, sides, Influence.One(CharacterBody.head), Tone(tone), true, true, Vector3.forward);
            float total = 0f;
            for (int i = 1; i < path.Count; i++) total += Vector3.Distance(path[i - 1], path[i]);
            Dye(sculpt, from, Around(points[0]), p => Mathf.Lerp(tipFrom, tipTo, Along(path, p, total)));
            Weigh(sculpt, from, HairInfluence);
        }

        static void Braid(
            Sculpt sculpt,
            IList<Vector3> points,
            float start,
            float end,
            float tipFrom,
            float tipTo,
            Func<Vector3, Influence> influence,
            float spacing = 0.92f
        )
        {
            List<Vector3> path = Spline(points, 10);
            float total = 0f;
            for (int i = 1; i < path.Count; i++) total += Vector3.Distance(path[i - 1], path[i]);
            float walked = 0f;
            int index = 0;
            int link = 0;
            float across = Around(points[0]);
            while (walked < total)
            {
                float t = walked / total;
                float radius = Mathf.Lerp(start, end, t);
                Vector3 p = PointAt(path, walked, ref index, out Vector3 direction);
                var away = new Vector3(p.x, 0f, p.z + 0.02f);
                if (away.sqrMagnitude < 0.0004f) away = Vector3.back;
                Vector3 normal = Vector3.ProjectOnPlane(away.normalized, direction).normalized;
                Vector3 side = Vector3.Cross(direction, normal);
                float k = link % 2 == 0 ? 1f : -1f;
                int from = sculpt.vertexCount;
                Quaternion turn = Quaternion.LookRotation(normal, -direction) * Quaternion.Euler(0f, 0f, k * 34f);
                Shapes.Blob(sculpt, p + side * (k * radius * 0.42f) + normal * radius * 0.08f, new Vector3(radius * 0.66f, radius * 1f, radius * 0.72f), turn, 2f, 2f, 4, 7, Influence.One(CharacterBody.head), Tone(link % 4 < 2 ? 2 : 1));
                Dye(sculpt, from, across, v => Mathf.Lerp(tipFrom, tipTo, t));
                Weigh(sculpt, from, influence);
                walked += radius * spacing;
                link++;
            }
        }

        static Vector3 PointAt(List<Vector3> path, float distance, ref int index, out Vector3 direction)
        {
            float walked = 0f;
            for (int i = 0; i + 1 < path.Count; i++)
            {
                float length = Vector3.Distance(path[i], path[i + 1]);
                if (walked + length >= distance || i + 2 == path.Count)
                {
                    index = i;
                    direction = (path[i + 1] - path[i]).normalized;
                    return Vector3.Lerp(path[i], path[i + 1], Mathf.Clamp01((distance - walked) / Mathf.Max(1e-6f, length)));
                }
                walked += length;
            }
            direction = Vector3.down;
            return path[path.Count - 1];
        }

        static void Tie(
            Sculpt sculpt,
            Vector3 center,
            Vector3 axis,
            float radius,
            float halfWidth,
            int slot,
            Func<Vector3, Influence> influence = null
        )
        {
            int from = sculpt.vertexCount;
            Shapes.Band(sculpt, new RingSpec(center, axis.normalized, radius, radius, 2f), Mathf.Abs(axis.normalized.y) > 0.8f ? Vector3.forward : Vector3.up, 0.003f, 0.007f, halfWidth, 12, Influence.One(CharacterBody.head), slot);
            Weigh(sculpt, from, influence ?? HairInfluence);
        }

        static void Bun(Sculpt sculpt, Vector3 center, Vector3 axis, float radius, float tip)
        {
            int from = sculpt.vertexCount;
            Vector3 up = axis.normalized;
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, up);
            Shapes.Blob(sculpt, center, new Vector3(radius * 0.93f, radius * 0.78f, radius * 0.93f), turn, 2f, 2.2f, 7, 12, Influence.One(CharacterBody.head), Tone(1));
            Dye(sculpt, from, Around(center), p => tip);
            for (int i = 0; i < 4; i++)
            {
                var path = new List<Vector3>();
                var normals = new List<Vector3>();
                for (int k = 0; k <= 9; k++)
                {
                    float t = k / 9f;
                    float turnAngle = (i * 90f + t * 215f) * Mathf.Deg2Rad;
                    float polar = Mathf.Lerp(1.95f, 0.22f, t);
                    var local = new Vector3(Mathf.Sin(polar) * Mathf.Cos(turnAngle), Mathf.Cos(polar) * 0.86f, Mathf.Sin(polar) * Mathf.Sin(turnAngle));
                    path.Add(center + turn * local * radius * 0.98f);
                    normals.Add(turn * local.normalized);
                }
                Clump(sculpt, path, normals, radius * 0.72f, radius * 0.3f, i % 2 == 0 ? 2 : 3, Flow.plain.Shape(0.55f, 0.45f, 0.12f).Tips(tip * 0.8f, tip));
            }
        }

        static ShellSpec Cap(
            float front,
            float temple,
            float side,
            float back,
            Func<float, float, float> thickness,
            float jag = 0.006f,
            float teeth = 22f
        )
        {
            return new ShellSpec
            {
                bottom = theta => HeadShell.Around(theta, front, temple, side, back) + jag * (Ridge(theta, teeth, 0f) - 0.5f) * 2f,
                thickness = thickness,
                slotAt = (theta, v) => ClumpTone(theta, teeth, v),
                slot = CharacterLook.strand,
                rimSlot = CharacterLook.strandShade,
                columns = Mathf.RoundToInt(teeth) * 2,
                rows = 11,
                influenceAt = HairInfluence
            };
        }

        static int ClumpTone(float theta, float teeth, float v)
        {
            if (v > 0.84f) return Tone(2);
            int clump = Mathf.FloorToInt(Mathf.Repeat(theta / (Mathf.PI * 2f) * teeth + 0.5f, teeth));
            return Tone(Noise(clump * 3 + 17) < 0.34f ? 1 : 2);
        }

        static float Ridge(float theta, float count, float phase)
        {
            float t = Mathf.Repeat(theta / (Mathf.PI * 2f) * count + phase, 1f);
            return 1f - Mathf.Abs(2f * t - 1f);
        }

        static float Angle(float theta) => Mathf.Abs(Mathf.DeltaAngle(0f, theta * Mathf.Rad2Deg));

        static float Rise(float from, float to, float v) => CharacterBody.Smooth(from, to, v);

        public static void Build(Sculpt sculpt, int style, bool underHat, bool flaps = false)
        {
            if (style >= CharacterTraits.plainHairs)
            {
                CharacterSpecialHair.Build(sculpt, style - CharacterTraits.plainHairs + 1, underHat);
                return;
            }
            Shape(sculpt, style, underHat);
            if (underHat) Flatten(sculpt, 0, flaps, style == 29 ? 0.05f : 0f);
        }

        static float Allowed(float theta, float y, bool flaps)
        {
            float below = HatLine(theta) - y;
            if (below <= 0f) return 0.011f;
            float allowed = 0.011f + Mathf.Min(below, 0.06f) * 0.4f + Mathf.Max(0f, below - 0.06f) * 1.4f;
            float angle = Angle(theta);
            if (flaps && angle > 56f && angle < 124f && y > 1.45f) allowed = Mathf.Min(allowed, 0.026f);
            return allowed;
        }

        public static void Project(Vector3 p, out float theta, out float y, out Vector3 surface, out Vector3 normal, out float distance)
        {
            y = Mathf.Clamp(p.y, 1.404f, CharacterBody.crownPole.y - 0.004f);
            theta = ThetaOf(p, y);
            surface = CharacterBody.HeadSurface(theta, y);
            normal = CharacterBody.HeadNormal(theta, y);
            for (int i = 0; i < 8; i++)
            {
                Vector3 offset = p - surface;
                Vector3 slide = offset - normal * Vector3.Dot(offset, normal);
                y = Mathf.Clamp(y + slide.y * 0.7f, 1.404f, CharacterBody.crownPole.y - 0.004f);
                Vector3 pulled = p - normal * Vector3.Dot(offset, normal) * 0.7f;
                theta = ThetaOf(pulled, y);
                surface = CharacterBody.HeadSurface(theta, y);
                normal = CharacterBody.HeadNormal(theta, y);
            }
            distance = Vector3.Dot(p - surface, normal);
        }

        static void Flatten(Sculpt sculpt, int from, bool flaps, float keep)
        {
            var hidden = new bool[sculpt.vertexCount];
            for (int i = from; i < sculpt.vertexCount; i++)
            {
                Vector3 p = sculpt.Position(i);
                Project(p, out float theta, out float y, out Vector3 surface, out Vector3 normal, out float distance);
                if (y <= 1.41f) continue;
                float allowed = Allowed(theta, y, flaps);
                hidden[i] = y > HatLine(theta) + 0.03f;
                if (distance > allowed) sculpt.Move(i, surface + normal * allowed);
            }
            sculpt.RemoveFaces((a, b, c) => hidden[a] && hidden[b] && hidden[c]);
        }
    }
}
