using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class CharacterSpecialHair
    {
        public const int styleCount = 10;

        struct Tones
        {
            public int under;
            public int root;
            public int middle;
            public int tip;

            public Tones(int under, int root, int middle, int tip)
            {
                this.under = under;
                this.root = root;
                this.middle = middle;
                this.tip = tip;
            }
        }

        struct Cut
        {
            public float root;
            public float belly;
            public float sharp;
            public float ridge;
            public float rootTone;
            public float tipTone;
            public float twist;
            public float under;
            public int steps;

            public Cut Shape(float rootScale, float bellyAt, float sharpness)
            {
                Cut copy = this;
                copy.root = rootScale;
                copy.belly = bellyAt;
                copy.sharp = sharpness;
                return copy;
            }

            public Cut Tone(float from, float to)
            {
                Cut copy = this;
                copy.rootTone = from;
                copy.tipTone = to;
                return copy;
            }

            public Cut Ridge(float middle)
            {
                Cut copy = this;
                copy.ridge = middle;
                return copy;
            }

            public Cut Twist(float degrees)
            {
                Cut copy = this;
                copy.twist = degrees;
                return copy;
            }

            public Cut Full(float depth)
            {
                Cut copy = this;
                copy.under = depth;
                return copy;
            }

            public Cut Steps(int count)
            {
                Cut copy = this;
                copy.steps = count;
                return copy;
            }

            public float Width(float t)
            {
                if (t < belly) return Mathf.Lerp(root, 1f, CharacterBody.Smooth(0f, belly, t));
                return 1f - Mathf.Pow((t - belly) / (1f - belly), sharp);
            }
        }

        static readonly Tones natural = new Tones(CharacterLook.strandDeep, CharacterLook.strandShade, CharacterLook.strand, CharacterLook.strandLight);
        static readonly Tones gathered = new Tones(CharacterLook.strandShade, CharacterLook.strand, CharacterLook.strand, CharacterLook.strandShade);
        static readonly Tones gatheredLight = new Tones(CharacterLook.strandShade, CharacterLook.strandLight, CharacterLook.strandLight, CharacterLook.strandShade);
        static readonly Cut leaf = new Cut { root = 0.6f, belly = 0.4f, sharp = 1.7f, ridge = 1f, rootTone = 0.22f, tipTone = 0.74f, under = 0.4f, steps = 3 };
        static readonly Cut grooved = leaf.Ridge(0.52f);
        static readonly Vector2[] section = { new Vector2(-1f, 0f), new Vector2(-0.6f, 0.74f), new Vector2(0f, 1f), new Vector2(0.6f, 0.74f), new Vector2(1f, 0f), new Vector2(0f, -1f) };

        public static void Build(Sculpt sculpt, int variant, bool underHat)
        {
            switch (variant)
            {
                case 1: Gale(sculpt, underHat); break;
                case 2: Twins(sculpt, underHat); break;
                case 3: Ringlets(sculpt, underHat); break;
                case 4: Sidelong(sculpt, underHat); break;
                case 5: Topknot(sculpt, underHat); break;
                case 6: Warrior(sculpt, underHat); break;
                case 7: Flame(sculpt, underHat); break;
                case 8: Cloud(sculpt, underHat); break;
                case 9: Split(sculpt, underHat); break;
                case 10: Ribbons(sculpt, underHat); break;
            }
        }

        static Influence OnHead(Vector3 p) => Influence.One(CharacterBody.head);

        static Influence Mane(Vector3 p) => Influence.Blend(CharacterBody.head, CharacterBody.ponytail, CharacterBody.Smooth(-0.2f, -0.46f, p.z) * 0.34f + CharacterBody.Smooth(1.96f, 1.3f, p.y) * 0.6f);

        static Influence LowMane(Vector3 p) => Influence.Blend(CharacterBody.head, CharacterBody.ponytail, CharacterBody.Smooth(1.58f, 1.2f, p.y) * 0.92f);

        static Influence Tail(Vector3 p) => Influence.One(CharacterBody.head).With(CharacterBody.ponytail, CharacterBody.Smooth(1.8f, 1.3f, p.y) * 0.62f).With(CharacterBody.torso, CharacterBody.Smooth(1.4f, 1.08f, p.y) * 0.4f);

        static Influence Nape(Vector3 p) => Influence.Blend(CharacterBody.head, CharacterBody.ponytail, CharacterBody.Smooth(1.58f, 1.36f, p.y) * CharacterBody.Smooth(0.02f, -0.1f, p.z) * 0.6f);

        static Influence Resting(Vector3 p) => Influence.One(CharacterBody.head).With(CharacterBody.ponytail, CharacterBody.Smooth(1.56f, 1.32f, p.y) * 0.4f).With(CharacterBody.torso, CharacterBody.Smooth(1.46f, 1.14f, p.y) * 0.55f);

        static Influence Chest(Vector3 p) => Influence.Blend(CharacterBody.head, CharacterBody.torso, CharacterBody.Smooth(1.46f, 1.27f, p.y) * 0.94f);

        static Vector3 On(float yaw, float elevation, float lift)
        {
            CharacterHair.Surface(yaw, elevation, out Vector3 point, out Vector3 normal);
            return point + normal * lift;
        }

        static Vector3 Away(Vector3 p) => (p - new Vector3(0f, Mathf.Clamp(p.y, 1.2f, 1.66f), -0.012f)).normalized;

        static float Turn(Vector3 p) => Mathf.Atan2(p.x, p.z) / (Mathf.PI * 2f);

        static List<Vector3> Spline(IList<Vector3> points, int steps)
        {
            var result = new List<Vector3>();
            int count = points.Count;
            for (int i = 0; i + 1 < count; i++)
            {
                Vector3 a = i > 0 ? points[i - 1] : points[0] * 2f - points[1];
                Vector3 b = points[i];
                Vector3 c = points[i + 1];
                Vector3 d = i + 2 < count ? points[i + 2] : points[count - 1] * 2f - points[count - 2];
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

        static Vector3 Axis(IList<Vector3> path, int i)
        {
            int last = path.Count - 1;
            if (i == 0) return (path[1] - path[0]).normalized;
            if (i == last) return (path[last] - path[last - 1]).normalized;
            return ((path[i + 1] - path[i]).normalized + (path[i] - path[i - 1]).normalized).normalized;
        }

        static float[] Lengths(IList<Vector3> path)
        {
            var walked = new float[path.Count];
            for (int i = 1; i < path.Count; i++) walked[i] = walked[i - 1] + Vector3.Distance(path[i - 1], path[i]);
            float total = Mathf.Max(1e-6f, walked[path.Count - 1]);
            for (int i = 0; i < path.Count; i++) walked[i] /= total;
            return walked;
        }

        static void Clear(List<Vector3> path, float gap)
        {
            for (int i = 1; i < path.Count; i++)
            {
                Vector3 p = path[i];
                if (p.y < 1.41f || (p - new Vector3(0f, 1.62f, 0f)).sqrMagnitude > 0.14f) continue;
                CharacterHair.Project(p, out _, out _, out Vector3 surface, out Vector3 normal, out float distance);
                if (distance < gap) path[i] = surface + normal * gap;
            }
        }

        static void Blade(
            Sculpt sculpt,
            float width,
            float thick,
            Tones tones,
            Cut cut,
            Func<Vector3, Influence> bones,
            params Vector3[] points
        ) => Blade(sculpt, width, thick, tones, cut, bones, Vector3.zero, points);

        static void Blade(
            Sculpt sculpt,
            float width,
            float thick,
            Tones tones,
            Cut cut,
            Func<Vector3, Influence> bones,
            Vector3 facing,
            Vector3[] points,
            Vector3? heart = null,
            Vector3[] spine = null
        )
        {
            List<Vector3> path = Spline(points, cut.steps);
            List<Vector3> middle = spine != null ? Spline(spine, cut.steps) : null;
            if (heart == null) Clear(path, thick * 0.32f);
            float[] along = Lengths(path);
            int last = path.Count - 1;
            float across = Turn((path[0] + path[last / 2]) * 0.5f);
            int[] previous = null;
            for (int i = 0; i < last; i++)
            {
                float t = along[i];
                float scale = Mathf.Max(0.05f, cut.Width(t));
                Vector3 axis = Axis(path, i);
                Vector3 outward = heart != null ? path[i] - heart.Value : middle != null && i > 1 ? path[i] - middle[i] : facing == Vector3.zero ? Away(path[i]) : facing;
                Vector3 front = Vector3.ProjectOnPlane(outward, axis);
                if (front.sqrMagnitude < 1e-5f) front = Vector3.ProjectOnPlane(Vector3.up, axis);
                front = Quaternion.AngleAxis(cut.twist * t, axis) * front.normalized;
                Vector3 side = Vector3.Cross(axis, front);
                float rise = 0.72f * Mathf.Lerp(0.3f, 1f, scale) * Mathf.Lerp(0.3f, 1f, CharacterBody.Smooth(0f, 0.2f, t));
                float point = i == 0 ? 0f : Mathf.Cos(Mathf.PI * Mathf.InverseLerp(cut.rootTone, cut.tipTone, t)) * width * 0.24f * scale;
                var ring = new int[section.Length];
                for (int k = 0; k < ring.Length; k++)
                {
                    float high = k == 2 ? cut.ridge : k == 5 ? -cut.under : section[k].y;
                    float slide = k == 2 ? point : k == 1 || k == 3 ? point * 0.35f : k == 5 ? 0f : -point * 0.6f;
                    Vector3 p = path[i] + side * (section[k].x * width * 0.5f * scale) + front * (high * thick * rise) + axis * slide;
                    ring[k] = sculpt.Add(p, bones(p));
                    sculpt.Map(ring[k], CharacterLook.hairGroup, across, t);
                }
                if (previous != null) Wrap(sculpt, previous, ring, (t + along[i - 1]) * 0.5f, tones, cut);
                previous = ring;
            }
            int apex = sculpt.Add(path[last], bones(path[last]));
            sculpt.Map(apex, CharacterLook.hairGroup, across, 1f);
            for (int k = 0; k < previous.Length; k++) sculpt.Raw(previous[k], previous[(k + 1) % previous.Length], apex, Tone(k, 1f, tones, cut));
        }

        static int Tone(int side, float t, Tones tones, Cut cut)
        {
            if (side >= 4) return tones.under;
            if (t < cut.rootTone) return tones.root;
            return t > cut.tipTone ? tones.tip : tones.middle;
        }

        static void Wrap(Sculpt sculpt, int[] lower, int[] upper, float t, Tones tones, Cut cut)
        {
            for (int k = 0; k < lower.Length; k++) Side(sculpt, lower, upper, k, Tone(k, t, tones, cut));
        }

        static void Side(Sculpt sculpt, int[] lower, int[] upper, int k, int slot)
        {
            int next = (k + 1) % lower.Length;
            float first = (sculpt.Position(lower[k]) - sculpt.Position(upper[next])).sqrMagnitude;
            float second = (sculpt.Position(lower[next]) - sculpt.Position(upper[k])).sqrMagnitude;
            if (first <= second)
            {
                sculpt.Raw(lower[k], lower[next], upper[next], slot);
                sculpt.Raw(lower[k], upper[next], upper[k], slot);
                return;
            }
            sculpt.Raw(lower[k], lower[next], upper[k], slot);
            sculpt.Raw(lower[next], upper[next], upper[k], slot);
        }

        static void Spike(
            Sculpt sculpt,
            float yaw,
            float elevation,
            Vector3 tip,
            float width,
            float thick,
            Tones tones,
            Cut cut,
            Func<Vector3, Influence> bones
        )
        {
            CharacterHair.Surface(yaw, elevation, out Vector3 point, out Vector3 normal);
            Vector3 root = point - normal * 0.012f;
            float reach = Vector3.Distance(root, tip);
            Vector3 bend = root + normal * reach * 0.5f;
            var points = new Vector3[5];
            for (int i = 0; i < points.Length; i++)
            {
                float t = i / (points.Length - 1f);
                points[i] = Vector3.Lerp(Vector3.Lerp(root, bend, t), Vector3.Lerp(bend, tip, t), t);
            }
            Vector3 aim = (tip - root).normalized;
            Vector3 facing = Vector3.ProjectOnPlane(new Vector3(normal.x, 0.25f, normal.z), aim);
            if (facing.sqrMagnitude < 0.02f) facing = Vector3.ProjectOnPlane(Vector3.up, aim);
            Blade(sculpt, width, thick, tones, cut.Steps(2), bones, facing, points);
        }

        static void Feather(
            Sculpt sculpt,
            float yaw,
            float elevation,
            float drop,
            float sway,
            float lift,
            float flick,
            float width,
            float thick,
            Tones tones,
            Cut cut,
            Func<Vector3, Influence> bones
        )
        {
            Vector3 high = On(yaw + sway * 0.6f, elevation - drop * 0.68f, lift * 1.15f);
            Vector3 low = On(yaw + sway, elevation - drop, lift * 1.15f);
            Vector3 away = Away(low);
            away.y = 0f;
            Blade(sculpt, width, thick, tones, cut, bones, On(yaw, elevation, 0f), On(yaw + sway * 0.25f, elevation - drop * 0.32f, lift * 0.9f), high, low + away.normalized * flick);
        }

        static void Skull(
            Sculpt sculpt,
            float front,
            float temple,
            float side,
            float back,
            float depth,
            int slot,
            int rim,
            float crown = 0.014f
        )
        {
            const float teeth = 15f;
            HeadShell.Build(sculpt, new ShellSpec
            {
                bottom = theta => HeadShell.Around(theta, front, temple, side, back) + 0.012f * (Ridge(theta, teeth) - 0.5f),
                thickness = (theta, v) => depth * Mathf.Lerp(0.5f, 1f, CharacterBody.Smooth(0f, 0.3f, v)) + crown * CharacterBody.Smooth(0.3f, 1f, v) + 0.005f * Ridge(theta, teeth) * (1f - CharacterBody.Smooth(0.6f, 0.95f, v)),
                slot = slot,
                rimSlot = rim,
                columns = 30,
                rows = 6,
                influenceAt = Nape
            });
        }

        static void Pull(
            Sculpt sculpt,
            float yaw,
            float elevation,
            float toYaw,
            float toElevation,
            float lift,
            float width,
            float thick,
            int layer
        )
        {
            Vector3 from = Compass(yaw, elevation);
            Vector3 to = Compass(toYaw, toElevation);
            var points = new Vector3[5];
            for (int i = 0; i < points.Length; i++)
            {
                float t = i / (points.Length - 1f);
                Vector3 way = Vector3.Slerp(from, to, t);
                points[i] = On(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, Mathf.Asin(Mathf.Clamp(way.y, -1f, 1f)) * Mathf.Rad2Deg, Mathf.Lerp(0.002f, lift + layer % 2 * 0.01f, CharacterBody.Smooth(0f, 0.5f, t)));
            }
            Blade(sculpt, width, thick, layer % 2 == 0 ? gathered : gatheredLight, grooved.Shape(0.5f, 0.42f, 2.8f).Tone(0f, 0.74f).Steps(2), OnHead, points);
        }

        static Vector3 Compass(float yaw, float elevation)
        {
            float a = yaw * Mathf.Deg2Rad;
            float e = elevation * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(a) * Mathf.Cos(e), Mathf.Sin(e), Mathf.Cos(a) * Mathf.Cos(e));
        }

        static void Dye(Sculpt sculpt, int from, float across, float along)
        {
            for (int i = from; i < sculpt.vertexCount; i++) sculpt.Map(i, CharacterLook.hairGroup, across, along);
        }

        static void Strip(
            Sculpt sculpt,
            float start,
            float end,
            float thick,
            int slot,
            int shade,
            Func<Vector3, Influence> bones,
            Vector3 facing,
            params Vector3[] points
        )
        {
            List<Vector3> path = Spline(points, 2);
            float[] along = Lengths(path);
            int last = path.Count - 1;
            int[] previous = null;
            for (int i = 0; i <= last; i++)
            {
                Vector3 axis = Axis(path, i);
                Vector3 front = Vector3.ProjectOnPlane(facing == Vector3.zero ? Away(path[i]) : facing, axis).normalized;
                Vector3 side = Vector3.Cross(axis, front);
                float half = Mathf.Lerp(start, end, along[i]) * 0.5f;
                float notch = i == last ? half * 1.1f : 0f;
                var ring = new int[6];
                for (int k = 0; k < 6; k++)
                {
                    float x = k == 0 || k == 5 ? -1f : k == 1 || k == 4 ? 0f : 1f;
                    float rise = k < 3 ? 0.5f : -0.5f;
                    Vector3 p = path[i] + side * (x * half) + front * (rise * thick) - axis * (x == 0f ? notch : 0f);
                    ring[k] = sculpt.Add(p, bones(p));
                }
                for (int k = 0; previous != null && k < 6; k++) Side(sculpt, previous, ring, k, k < 2 ? slot : shade);
                previous = ring;
            }
            Vector3 way = Axis(path, last);
            sculpt.Quad(previous[0], previous[1], previous[4], previous[5], way, shade);
            sculpt.Quad(previous[1], previous[2], previous[3], previous[4], way, shade);
        }

        static void Bow(
            Sculpt sculpt,
            Vector3 center,
            Vector3 right,
            Vector3 up,
            float size,
            float tails,
            int slot,
            int shade,
            Func<Vector3, Influence> bones,
            Func<Vector3, Influence> drape = null,
            float rest = 0f
        )
        {
            Vector3 fall = Vector3.Slerp(up, Vector3.up, 0.8f);
            Vector3 front = Vector3.Cross(right, up).normalized;
            if (Vector3.Dot(front, Away(center)) < 0f) front = -front;
            var tones = new Tones(shade, shade, slot, slot);
            Cut loop = leaf.Shape(0.3f, 0.66f, 4.5f).Ridge(0.3f).Tone(0.24f, 0.9f).Full(0.8f).Steps(2);
            for (int k = -1; k <= 1; k += 2)
            {
                Vector3 side = right * k;
                Vector3 wide = Vector3.Lerp(front, up, 0.06f);
                Blade(sculpt, size * 0.74f, size * 0.36f, tones, loop, bones, wide, new[] { center + side * size * 0.03f, center + side * size * 0.32f + up * size * 0.1f + front * size * 0.08f, center + side * size * 0.66f + up * size * 0.18f + front * size * 0.05f, center + side * size * 0.94f + up * size * 0.16f - front * size * 0.06f });
                if (tails > 0f) Strip(sculpt, size * 0.16f, size * 0.3f, size * 0.05f, slot, shade, drape ?? bones, front, center + side * size * 0.04f, center + side * size * 0.22f - fall * tails * 0.4f + front * (size * 0.08f + rest), center + side * size * 0.36f - fall * tails * 0.75f + front * rest, center + side * size * 0.34f - fall * tails + front * (size * 0.05f + rest * 0.6f));
            }
            Shapes.Blob(sculpt, center + front * size * 0.06f, new Vector3(size * 0.15f, size * 0.17f, size * 0.15f), Quaternion.LookRotation(front, up), 2.4f, 2.2f, 4, 7, bones(center), slot);
        }

        static void Drill(
            Sculpt sculpt,
            float start,
            float end,
            int turns,
            float hand,
            Tones tones,
            Func<Vector3, Influence> bones,
            params Vector3[] points
        )
        {
            const int sides = 7;
            const int layers = 3;
            List<Vector3> path = Spline(points, 6);
            float[] along = Lengths(path);
            int rows = turns * layers;
            float across = Turn(points[0]);
            var grid = new int[sides, rows + layers + 1];
            for (int c = 0; c < sides; c++)
            {
                for (int r = 0; r <= rows + layers; r++)
                {
                    float t = Mathf.Clamp01((r - layers + (float)c * layers / sides) / rows);
                    Frame(path, along, t, out Vector3 center, out Vector3 axis);
                    Vector3 front = Vector3.ProjectOnPlane(Vector3.forward, axis).normalized;
                    float angle = hand * c * Mathf.PI * 2f / sides;
                    int layer = r % layers;
                    float bulge = layer == 0 ? 0.74f : layer == 1 ? 1.04f : 0.98f;
                    float close = t <= 0f ? 0.3f : t >= 1f ? 0.02f : 1f;
                    float radius = Mathf.Lerp(start, end, Mathf.Pow(t, 1.35f)) * bulge * close;
                    Vector3 p = center + (front * Mathf.Cos(angle) + Vector3.Cross(axis, front) * Mathf.Sin(angle)) * radius;
                    grid[c, r] = sculpt.Add(p, bones(p));
                    sculpt.Map(grid[c, r], CharacterLook.hairGroup, across, t);
                }
            }
            for (int c = 0; c < sides; c++)
            {
                for (int r = 0; r < rows + layers; r++)
                {
                    bool seam = c == sides - 1;
                    if (seam && r + 1 + layers > rows + layers) continue;
                    int a = grid[c, r];
                    int b = grid[c, r + 1];
                    int d = seam ? grid[0, r + layers] : grid[c + 1, r];
                    int e = seam ? grid[0, r + layers + 1] : grid[c + 1, r + 1];
                    float t = Mathf.Clamp01((r - layers + (c + 0.5f) * layers / sides) / rows);
                    Frame(path, along, t, out Vector3 heart, out _);
                    int layer = r % layers;
                    sculpt.QuadAround(a, d, e, b, heart, layer == 0 ? tones.middle : layer == 1 ? tones.tip : tones.under);
                }
            }
        }

        static void Frame(List<Vector3> path, float[] along, float t, out Vector3 point, out Vector3 axis)
        {
            int i = 0;
            while (i + 2 < path.Count && along[i + 1] < t) i++;
            point = Vector3.Lerp(path[i], path[i + 1], Mathf.InverseLerp(along[i], along[i + 1], t));
            axis = (path[i + 1] - path[i]).normalized;
        }

        static void Puff(Sculpt sculpt, Vector3 center, float radius, float along, Tones tones, Func<Vector3, Influence> bones)
        {
            const int stacks = 6;
            const int slices = 9;
            Vector3 up = Vector3.Slerp(Away(center), Vector3.up, 0.45f).normalized;
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, up);
            float across = Turn(center);
            int from = sculpt.vertexCount;
            int top = sculpt.Add(center + up * radius, bones(center));
            int[] previous = null;
            for (int i = 1; i < stacks; i++)
            {
                float polar = Mathf.PI * i / stacks;
                var ring = new int[slices];
                for (int j = 0; j < slices; j++)
                {
                    float angle = (j + i * 0.5f) * Mathf.PI * 2f / slices;
                    ring[j] = sculpt.Add(center + turn * new Vector3(Mathf.Sin(polar) * Mathf.Cos(angle), Mathf.Cos(polar) * 0.94f, Mathf.Sin(polar) * Mathf.Sin(angle)) * radius, bones(center));
                }
                int slot = i <= 2 ? tones.tip : i <= 3 ? tones.middle : tones.root;
                for (int j = 0; j < slices; j++)
                {
                    int next = (j + 1) % slices;
                    if (previous == null) sculpt.TriangleAround(ring[j], ring[next], top, center, slot);
                    else sculpt.QuadAround(previous[j], previous[next], ring[next], ring[j], center, slot);
                }
                previous = ring;
            }
            Dye(sculpt, from, across, along);
        }

        static void Lash(
            Sculpt sculpt,
            float angle,
            float drop,
            Vector3[] spine,
            Vector2[] spread,
            float width,
            float thick,
            Cut cut,
            Func<Vector3, Influence> bones
        )
        {
            float side = Mathf.Sin(angle * Mathf.Deg2Rad);
            float depth = Mathf.Cos(angle * Mathf.Deg2Rad);
            var points = new Vector3[spine.Length];
            Vector3 first = Vector3.zero;
            for (int i = 0; i < points.Length; i++)
            {
                Vector3 across = Vector3.right * side * spread[i].x + Vector3.Cross(Axis(spine, i), Vector3.right).normalized * depth * spread[i].y;
                if (i == 1) first = across;
                points[i] = spine[i] + across;
            }
            points[points.Length - 1] += Vector3.up * drop;
            Blade(sculpt, width, thick, natural, cut, bones, first, points, null, spine);
        }

        static void Core(Sculpt sculpt, Vector3 center, float radius)
        {
            int from = sculpt.vertexCount;
            Shapes.Blob(sculpt, center, Vector3.one * radius, Quaternion.identity, 2f, 2f, 4, 7, OnHead(center), CharacterLook.strandShade);
            Dye(sculpt, from, Turn(center), 0.4f);
        }

        static void Stick(Sculpt sculpt, Vector3 from, Vector3 to, float radius, int slot, int cap)
        {
            Vector3 way = (to - from).normalized;
            float length = Vector3.Distance(from, to);
            var body = new[] { from, from + way * length * 0.45f, from + way * length * 0.84f };
            Shapes.Tube(sculpt, body, new[] { radius * 0.45f, radius * 0.8f, radius }, 6, OnHead(from), slot, true, true, Vector3.up);
            var crown = new[] { body[2] - way * 0.002f, body[2] + way * length * 0.03f, body[2] + way * length * 0.1f, to };
            Shapes.Tube(sculpt, crown, new[] { radius * 1.4f, radius * 1.4f, radius * 1.05f, radius * 1.25f }, 6, OnHead(from), cap, true, true, Vector3.up);
        }

        static void Star(
            Sculpt sculpt,
            Vector3 center,
            Vector3 normal,
            float radius,
            float thick,
            float roll,
            int slot,
            int shade
        )
        {
            Quaternion turn = Quaternion.LookRotation(normal, Vector3.up) * Quaternion.Euler(0f, 0f, roll);
            var rim = new int[10];
            for (int i = 0; i < 10; i++)
            {
                float angle = i * Mathf.PI / 5f;
                float reach = i % 2 == 0 ? radius : radius * 0.5f;
                rim[i] = sculpt.Add(center + turn * new Vector3(Mathf.Sin(angle) * reach, Mathf.Cos(angle) * reach, 0f), OnHead(center));
            }
            int high = sculpt.Add(center + normal * thick, OnHead(center));
            int low = sculpt.Add(center - normal * thick, OnHead(center));
            for (int i = 0; i < 10; i++)
            {
                sculpt.Triangle(rim[i], rim[(i + 1) % 10], high, normal, i % 2 == 0 ? slot : shade);
                sculpt.Triangle(rim[i], rim[(i + 1) % 10], low, -normal, shade);
            }
        }

        static void Pin(
            Sculpt sculpt,
            float yaw,
            float elevation,
            float lift,
            float roll,
            float length,
            float width,
            int slot
        )
        {
            CharacterHair.Surface(yaw, elevation, out Vector3 point, out Vector3 normal);
            Quaternion turn = Quaternion.LookRotation(normal, Vector3.up) * Quaternion.Euler(0f, 0f, roll);
            Shapes.Blob(sculpt, point + normal * lift, new Vector3(width * 0.5f, length * 0.5f, 0.007f), turn, 4f, 5f, 4, 8, OnHead(point), slot);
        }

        static void Binding(
            Sculpt sculpt,
            Vector3 center,
            Vector3 axis,
            float radius,
            float width,
            int slot,
            Func<Vector3, Influence> bones,
            float flat = 1f
        )
        {
            Shapes.Blob(sculpt, center, new Vector3(radius + 0.007f, width * 0.5f, (radius + 0.007f) * flat), Quaternion.FromToRotation(Vector3.up, axis.normalized), 2f, 5f, 4, 11, bones(center), slot);
        }

        static float Ridge(float theta, float count)
        {
            float t = Mathf.Repeat(theta / (Mathf.PI * 2f) * count, 1f);
            return 1f - Mathf.Abs(2f * t - 1f);
        }

        static void Flatten(Sculpt sculpt, int from = 0)
        {
            var hidden = new bool[sculpt.vertexCount];
            for (int i = from; i < sculpt.vertexCount; i++)
            {
                Vector3 p = sculpt.Position(i);
                CharacterHair.Project(p, out float theta, out float y, out Vector3 surface, out Vector3 normal, out float distance);
                if (y <= 1.41f) continue;
                float below = CharacterHair.HatLine(theta) - y;
                hidden[i] = below < -0.03f;
                float allowed = below <= 0f ? 0.011f : 0.011f + Mathf.Min(below, 0.06f) * 0.4f + Mathf.Max(0f, below - 0.06f) * 1.4f;
                if (distance > allowed) sculpt.Move(i, surface + normal * allowed);
            }
            sculpt.RemoveFaces((a, b, c) => hidden[a] && hidden[b] && hidden[c]);
        }
    }
}
