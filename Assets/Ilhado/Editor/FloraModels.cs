using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public sealed class LeafTreeShape
    {
        public int seed = 1;
        public float height = 4f;
        public float radius = 0.25f;
        public float flare;
        public int lobes = 4;
        public int roots;
        public float lean = 0.05f;
        public int branches = 4;
        public float branchLow = 0.62f;
        public float branchHigh = 0.95f;
        public float lift = 0.45f;
        public float reach = 2.2f;
        public float taper;
        public float clump = 1.4f;
        public float flatness = 0.85f;
        public float topClump = 1.1f;
        public int fillers;
        public float split;
        public ClumpStyle leaves;
        public FloraBark bark;
    }

    public sealed class PalmShape
    {
        public int seed = 1;
        public float height = 6.5f;
        public float curve = 1.2f;
        public float wave;
        public float radius = 0.24f;
        public int fronds = 9;
        public float frondLength = 2.8f;
        public float droop = 1f;
        public int young = 3;
        public int dead;
        public int fruits = 4;
        public bool dates;
        public Swatch fruit = Swatch.ClothBrown;
        public Swatch head = Swatch.LeafDark;
        public Swatch ringA = Swatch.BarkLight;
        public Swatch ringB = Swatch.WoodLight;
        public FrondStyle leaf;
        public FrondStyle deadLeaf;
    }

    public sealed class PineShape
    {
        public int seed = 1;
        public float height = 7f;
        public float radius = 0.22f;
        public float flare;
        public float baseTier = 1.1f;
        public float spread = 2.2f;
        public float topSpread = 0.28f;
        public int tiers = 5;
        public float droop = 0.35f;
        public float overlap = 2.1f;
        public float irregular;
        public int points = 8;
        public FloraPaint needles;
        public FloraPaint snow;
        public FloraPaint under;
        public FloraBark bark;
    }

    public sealed class BirchShape
    {
        public int seed = 1;
        public float height = 8.5f;
        public float radius = 0.15f;
        public int branches = 6;
        public float reach = 1.3f;
        public float clump = 0.75f;
        public float lean = 0.05f;
        public ClumpStyle leaves;
    }

    public sealed class DeadShape
    {
        public int seed = 1;
        public float height = 4.4f;
        public float radius = 0.24f;
        public int branches = 4;
        public float reach = 1.6f;
        public float lean = 0.12f;
        public bool twigs = true;
        public FloraBark bark;
    }

    public sealed class RockShape
    {
        public int seed = 1;
        public float size = 1f;
        public float stretch = 1.2f;
        public float height = 0.7f;
        public int chunks = 2;
        public float jitter = 0.22f;
        public bool slab;
        public FloraPaint paint;
        public FloraCoat coat;
    }

    public static class FloraModels
    {
        sealed class TreeFrame
        {
            public float angle;
            public Vector3 lean;
            public Vector3 wiggle;
            public List<(Vector3 center, float size, int seed)> clumps = new List<(Vector3 center, float size, int seed)>();
        }

        sealed class Growth
        {
            public FloraSmith smith;
            public System.Random random;
            public int depth;
            public ClumpStyle style;
            public List<Vector3> fruits;
        }

        const float goldenAngle = 2.39996f;

        static float Range(System.Random random, float min, float max) => FloraSmith.Range(random, min, max);

        static Vector3 Flat(float angle) => new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));

        static Vector3 Heading(float angle, float lift)
        {
            float pitch = lift * Mathf.PI * 0.5f;
            return new Vector3(Mathf.Cos(angle) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Sin(angle) * Mathf.Cos(pitch));
        }

        static float Lobe(float angle, int lobes, float phase) => Mathf.Pow(Mathf.Max(0f, Mathf.Cos(lobes * (angle - phase))), 3f);

        static Vector3 Bend(float y, float height, float lean, Vector3 leanDirection, Vector3 wiggleDirection)
        {
            float u = Mathf.Clamp01(y / Mathf.Max(0.01f, height));
            return leanDirection * (lean * height * u * u) + wiggleDirection * (Mathf.Sin(u * Mathf.PI) * height * lean * 0.45f) + Vector3.up * y;
        }

        public static void LeafTree(FloraSmith s, LeafTreeShape shape)
        {
            var random = new System.Random(shape.seed);
            float leanAngle = Range(random, 0f, Mathf.PI * 2f);
            float lobePhase = Range(random, 0f, Mathf.PI * 2f);
            Vector3 leanDirection = Flat(leanAngle);
            Vector3 wiggleDirection = Flat(leanAngle + Range(random, 1.2f, 2f));
            float height = shape.height;
            float trunkTop = shape.split > 0f ? height * shape.split : height;
            float depth = 0.45f + shape.radius * 0.9f;
            float flareTop = 0.3f + shape.flare * 0.6f + shape.radius * 0.5f;
            var levels = new List<float> { -depth, 0.02f, Mathf.Min(flareTop, trunkTop * 0.4f) };
            for (int i = 1; i <= 4; i++) levels.Add(Mathf.Lerp(levels[2], trunkTop, i / 4f));
            var path = new Vector3[levels.Count];
            var radii = new float[levels.Count];
            for (int i = 0; i < levels.Count; i++)
            {
                path[i] = Bend(Mathf.Max(0f, levels[i]), height, shape.lean, leanDirection, wiggleDirection) + Vector3.up * Mathf.Min(0f, levels[i]);
                radii[i] = TrunkRadius(shape, levels[i]);
            }
            bool lobed = s.high && shape.flare > 0.05f;
            int sides = s.high ? (lobed ? shape.lobes * 3 : (shape.radius > 0.5f ? 11 : 8)) : (shape.radius > 0.5f ? 7 : 5);
            float flare = shape.flare;
            int lobes = shape.lobes;
            s.Tube(path, radii, new TubeStyle
            {
                sides = sides,
                phase = lobePhase,
                shape = (ring, angle) => lobed ? (ring <= 1 ? 1f + flare * Lobe(angle, lobes, lobePhase) : ring == 2 ? 1f + 0.4f * flare * Lobe(angle, lobes, lobePhase) : 1f) : (ring <= 1 ? 1f + flare * 0.35f : 1f),
                bark = shape.bark,
                capEnd = 0.4f
            });
            s.stemTop = path[path.Length - 1];
            s.stemRadius = shape.radius;
            s.trunk = Mathf.Max(s.trunk, shape.radius * (1f + shape.flare * 0.8f));
            for (int r = 0; r < shape.roots; r++)
            {
                float angle = lobePhase + r * Mathf.PI * 2f / shape.roots + Range(random, -0.25f, 0.25f);
                float reach = shape.radius * Range(random, 2.3f, 3.1f);
                Vector3 direction = Flat(angle);
                Vector3[] root = { direction * (shape.radius * 0.3f) + Vector3.up * (shape.radius * 0.7f), direction * (reach * 0.5f) + Vector3.up * 0.14f, direction * reach + Vector3.down * 0.3f };
                if (!s.far) s.Tube(root, new[] { shape.radius * 0.42f, shape.radius * 0.24f, shape.radius * 0.05f }, new TubeStyle { sides = s.high ? 5 : 3, phase = angle, bark = shape.bark });
                s.trunk = Mathf.Max(s.trunk, reach * 0.72f);
            }
            var frame = new TreeFrame { angle = leanAngle, lean = leanDirection, wiggle = wiggleDirection };
            List<(Vector3 center, float size, int seed)> clumps = frame.clumps;
            if (shape.split > 0f) Limbs(s, shape, random, path, frame);
            else Branches(s, shape, random, frame);
            Vector3 top = Bend(trunkTop, height, shape.lean, leanDirection, wiggleDirection);
            float topSize = shape.clump * shape.topClump;
            float topRise = shape.split > 0f ? (height - trunkTop) * 0.72f : topSize * 0.45f;
            clumps.Add((top + Vector3.up * topRise, topSize, random.Next()));
            for (int f = 0; f < shape.fillers; f++)
            {
                float angle = leanAngle + (f + 0.5f) * Mathf.PI * 2f / shape.fillers + Range(random, -0.3f, 0.3f);
                float distance = shape.reach * Range(random, 0.42f, 0.66f);
                float y = Mathf.Lerp(shape.branchLow, shape.branchHigh, Range(random, 0.45f, 0.95f)) * (shape.split > 0f ? height * 0.86f : trunkTop);
                Vector3 center = Bend(Mathf.Min(y, trunkTop), height, shape.lean, leanDirection, wiggleDirection) + Flat(angle) * distance + Vector3.up * (shape.clump * 0.35f);
                if (shape.split > 0f) center.y = y;
                clumps.Add((center, shape.clump * Range(random, 0.72f, 0.92f), random.Next()));
            }
            if (s.charred)
            {
                for (int i = 0; i < clumps.Count - shape.fillers; i++) s.Twigs(clumps[i].center - Vector3.up * (clumps[i].size * 0.26f), clumps[i].size, clumps[i].seed);
            }
            foreach (var clump in clumps) s.Clump(clump.center, new Vector3(clump.size, clump.size * shape.flatness, clump.size), shape.leaves, clump.seed);
        }

        static float TrunkRadius(LeafTreeShape shape, float y)
        {
            if (y <= 0f) return shape.radius * 1.05f;
            float u = Mathf.Clamp01(y / Mathf.Max(0.01f, shape.split > 0f ? shape.height * shape.split : shape.height));
            float end = shape.split > 0f ? 0.78f : 0.55f;
            return shape.radius * Mathf.Lerp(1f, end, Mathf.Pow(u, 0.85f));
        }

        static void Branches(FloraSmith s, LeafTreeShape shape, System.Random random, TreeFrame frame)
        {
            float leanAngle = frame.angle;
            for (int b = 0; b < shape.branches; b++)
            {
                float u = (b + Range(random, 0.15f, 0.85f)) / shape.branches;
                float y = Mathf.Lerp(shape.branchLow, shape.branchHigh, u) * shape.height;
                float angle = leanAngle + b * goldenAngle + Range(random, -0.35f, 0.35f);
                float lift = Mathf.Clamp01(shape.lift + Range(random, -0.12f, 0.12f));
                float length = shape.reach * Range(random, 0.8f, 1.05f) * (1f - shape.taper * u);
                float size = shape.clump * Range(random, 0.85f, 1.12f) * (1f - shape.taper * 0.5f * u);
                int seed = random.Next();
                Vector3 start = Bend(y, shape.height, shape.lean, frame.lean, frame.wiggle);
                Vector3 direction = Heading(angle, lift);
                Vector3 end = start + direction * length;
                Vector3 middle = start + direction * (length * 0.5f) + Vector3.up * (length * 0.07f);
                float baseRadius = TrunkRadius(shape, y) * 0.55f;
                if (s.high || baseRadius > 0.12f) s.Tube(new[] { start, middle, end }, new[] { baseRadius, baseRadius * 0.62f, baseRadius * 0.3f }, new TubeStyle { sides = s.high ? 5 : 3, phase = angle, bark = shape.bark });
                frame.clumps.Add((end + Vector3.up * (size * 0.22f), size, seed));
            }
        }

        static void Limbs(FloraSmith s, LeafTreeShape shape, System.Random random, Vector3[] trunk, TreeFrame frame)
        {
            float leanAngle = frame.angle;
            List<(Vector3 center, float size, int seed)> clumps = frame.clumps;
            Vector3 fork = trunk[trunk.Length - 1] - Vector3.up * (shape.radius * 0.6f);
            float limbRadius = TrunkRadius(shape, shape.height * shape.split) * 0.66f;
            for (int b = 0; b < shape.branches; b++)
            {
                float angle = leanAngle + b * Mathf.PI * 2f / shape.branches + Range(random, -0.3f, 0.3f);
                float lift = Mathf.Clamp01(shape.lift + Range(random, -0.1f, 0.1f));
                float length = shape.reach * Range(random, 0.85f, 1.05f);
                float size = shape.clump * Range(random, 0.95f, 1.15f);
                float sideAngle = angle + (random.NextDouble() < 0.5 ? -1f : 1f) * Range(random, 0.7f, 1.1f);
                float sideSize = shape.clump * Range(random, 0.7f, 0.85f);
                int seed = random.Next();
                int sideSeed = random.Next();
                Vector3 direction = Heading(angle, lift);
                Vector3 bendUp = Heading(angle, Mathf.Min(0.92f, lift + 0.25f));
                Vector3 a = fork + direction * (length * 0.35f);
                Vector3 b2 = a + Vector3.Lerp(direction, bendUp, 0.5f) * (length * 0.35f);
                Vector3 end = b2 + bendUp * (length * 0.3f);
                s.Tube(new[] { fork, a, b2, end }, new[] { limbRadius, limbRadius * 0.82f, limbRadius * 0.6f, limbRadius * 0.38f }, new TubeStyle { sides = s.high ? 8 : 5, phase = angle, bark = shape.bark });
                clumps.Add((end + Vector3.up * (size * 0.3f), size, seed));
                Vector3 sideDirection = Heading(sideAngle, 0.35f);
                Vector3 sideEnd = a + sideDirection * (length * 0.55f) + Vector3.up * (length * 0.12f);
                if (s.high) s.Tube(new[] { a, (a + sideEnd) * 0.5f + Vector3.up * 0.2f, sideEnd }, new[] { limbRadius * 0.45f, limbRadius * 0.3f, limbRadius * 0.14f }, new TubeStyle { sides = 5, phase = sideAngle, bark = shape.bark });
                clumps.Add((sideEnd + Vector3.up * (sideSize * 0.25f), sideSize, sideSeed));
            }
        }

        public static void Palm(FloraSmith s, PalmShape shape)
        {
            var random = new System.Random(shape.seed);
            float yaw = Range(random, 0f, Mathf.PI * 2f);
            Vector3 heading = Flat(yaw);
            var side = new Vector3(-heading.z, 0f, heading.x);
            int segments = s.high ? 12 : 6;
            var path = new Vector3[segments + 2];
            var radii = new float[segments + 2];
            path[0] = Vector3.down * 0.6f;
            radii[0] = shape.radius * 1.45f;
            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;
                path[i + 1] = heading * (shape.curve * Mathf.Pow(t, 2.2f)) + side * (shape.wave * Mathf.Sin(t * Mathf.PI) * t) + Vector3.up * (t * shape.height);
                radii[i + 1] = shape.radius * (t < 0.08f ? Mathf.Lerp(1.45f, 1.08f, t / 0.08f) : Mathf.Lerp(1.05f, 0.72f, t));
            }
            int count = path.Length;
            Swatch ringA = shape.ringA;
            Swatch ringB = shape.ringB;
            s.Tube(path, radii, new TubeStyle { sides = s.high ? 7 : 5, phase = yaw, paint = (normal, along, speckle) => Mathf.FloorToInt(along * (count - 1)) % 2 == 0 ? ringA : ringB, capEnd = 0.3f });
            s.trunk = shape.radius * 1.45f;
            s.stemTop = path[Mathf.RoundToInt((count - 1) * 0.6f)];
            s.stemRadius = shape.radius * 1.1f;
            Vector3 top = path[count - 1];
            s.Clump(top + Vector3.up * 0.08f, new Vector3(0.36f, 0.3f, 0.36f), new ClumpStyle { jitter = 0.12f, flatten = 0.2f, paint = FloraSmith.Solid(shape.head) }, shape.seed + 5);
            FrondStyle leaf = shape.leaf;
            leaf.segments = s.high ? 7 : 3;
            leaf.serrate = s.high;
            float baseDroop = leaf.droop;
            for (int f = 0; f < shape.fronds; f++)
            {
                float frondYaw = yaw + f * Mathf.PI * 2f / shape.fronds + Range(random, -0.16f, 0.16f);
                float pitch = f % 2 == 0 ? Range(random, 0.32f, 0.6f) : Range(random, 0.02f, 0.3f);
                float length = shape.frondLength * Range(random, 0.86f, 1.1f);
                leaf.droop = baseDroop * shape.droop * Range(random, 0.8f, 1.18f);
                if (s.far && f % 2 == 1) continue;
                s.Frond(top + Vector3.up * 0.12f + new Vector3(Mathf.Sin(frondYaw), 0f, Mathf.Cos(frondYaw)) * 0.12f, frondYaw, pitch, length, leaf);
            }
            for (int f = 0; f < shape.young; f++)
            {
                float frondYaw = yaw + f * Mathf.PI * 2f / Mathf.Max(1, shape.young) + 0.5f + Range(random, -0.2f, 0.2f);
                float pitch = Range(random, 1.1f, 1.32f);
                leaf.droop = 0.35f;
                if (s.far) continue;
                s.Frond(top + Vector3.up * 0.18f, frondYaw, pitch, shape.frondLength * Range(random, 0.42f, 0.55f), leaf);
            }
            leaf.droop = baseDroop;
            if (shape.deadLeaf != null)
            {
                FrondStyle dead = shape.deadLeaf;
                dead.segments = s.high ? 5 : 2;
                dead.serrate = s.high;
                for (int f = 0; f < shape.dead; f++)
                {
                    float frondYaw = yaw + f * Mathf.PI * 2f / Mathf.Max(1, shape.dead) + Range(random, -0.2f, 0.2f);
                    float pitch = Range(random, -1.25f, -0.95f);
                    if (s.far && f % 2 == 1) continue;
                    s.Frond(top - Vector3.up * 0.2f, frondYaw, pitch, shape.frondLength * Range(random, 0.55f, 0.75f), dead);
                }
            }
            var fruitStyle = new ClumpStyle { jitter = 0.08f, flatten = 0f, paint = FloraSmith.Solid(shape.fruit) };
            for (int k = 0; k < shape.fruits && !s.far; k++)
            {
                float angle = yaw + k * Mathf.PI * 2f / shape.fruits + Range(random, -0.3f, 0.3f);
                if (shape.dates)
                {
                    Vector3 hang = top + Flat(angle) * 0.34f - Vector3.up * 0.42f;
                    for (int d = 0; d < 5; d++) s.Clump(hang + new Vector3(Range(random, -0.1f, 0.1f), Range(random, -0.14f, 0.08f), Range(random, -0.1f, 0.1f)), Vector3.one * 0.075f, fruitStyle, shape.seed + 40 + k * 7 + d);
                }
                else
                {
                    s.Clump(top + Flat(angle) * 0.27f - Vector3.up * 0.2f, Vector3.one * 0.15f, fruitStyle, shape.seed + 60 + k);
                }
            }
        }

        public static void Pine(FloraSmith s, PineShape shape)
        {
            var random = new System.Random(shape.seed);
            float phase = Range(random, 0f, Mathf.PI * 2f);
            float lobePhase = Range(random, 0f, Mathf.PI * 2f);
            float trunkEnd = shape.height * 0.84f;
            Vector3[] path = { Vector3.down * (0.55f + shape.radius), Vector3.up * 0.02f, Vector3.up * (0.35f + shape.flare * 0.6f), Vector3.up * (trunkEnd * 0.5f), Vector3.up * trunkEnd };
            float r = shape.radius;
            float[] radii = { r * 1.08f, r, r * 0.88f, r * 0.6f, r * 0.24f };
            bool lobed = s.high && shape.flare > 0.05f;
            float flare = shape.flare;
            s.Tube(path, radii, new TubeStyle
            {
                sides = s.high ? (lobed ? 15 : 7) : 5,
                phase = lobePhase,
                shape = (ring, angle) => lobed ? (ring <= 1 ? 1f + flare * Lobe(angle, 5, lobePhase) : ring == 2 ? 1f + 0.35f * flare * Lobe(angle, 5, lobePhase) : 1f) : (ring <= 1 ? 1f + flare * 0.3f : 1f),
                bark = shape.bark
            });
            s.trunk = r * (1f + shape.flare * 0.8f);
            s.stemTop = Vector3.up * (shape.height * 0.6f);
            s.stemRadius = r * 1.1f;
            var style = new SkirtStyle { points = s.high ? shape.points : Mathf.Max(4, shape.points - 3), inner = 0.66f, jitter = 0.1f + shape.irregular * 0.08f, paint = shape.needles, band = shape.snow, under = shape.under };
            int n = Mathf.Max(1, shape.tiers);
            float rimTop = shape.height * 0.72f;
            float spacing = (rimTop - shape.baseTier) / Mathf.Max(1, n - 1);
            for (int i = 0; i < n; i++)
            {
                float u = n == 1 ? 0f : i / (float)(n - 1);
                float rimY = shape.baseTier + spacing * i;
                float tierHeight = i == n - 1 ? shape.height - rimY : spacing * Mathf.Lerp(shape.overlap, shape.overlap * 0.85f, u);
                float radius = shape.spread * Mathf.Lerp(1f, shape.topSpread, Mathf.Pow(u, 0.9f)) * (1f + shape.irregular * Range(random, -0.16f, 0.16f));
                var offset = new Vector3(Range(random, -1f, 1f), 0f, Range(random, -1f, 1f)) * (shape.irregular * 0.1f * radius);
                float tierPhase = phase + i * 0.41f + Range(random, 0f, 0.3f);
                style.droop = shape.droop * Mathf.Lerp(1f, 0.5f, u) * (radius / Mathf.Max(0.1f, shape.spread));
                if (s.far && i % 2 == 1 && i != n - 1) continue;
                s.Skirt(offset + Vector3.up * rimY, tierHeight, radius, tierPhase, style);
            }
        }

        public static void Birch(FloraSmith s, BirchShape shape)
        {
            var random = new System.Random(shape.seed);
            float leanAngle = Range(random, 0f, Mathf.PI * 2f);
            Vector3 leanDirection = Flat(leanAngle);
            Vector3 wiggleDirection = Flat(leanAngle + Range(random, 1.3f, 1.9f));
            float trunkTop = shape.height * 0.93f;
            var path = new Vector3[8];
            var radii = new float[8];
            path[0] = Vector3.down * 0.5f;
            radii[0] = shape.radius * 1.1f;
            for (int i = 1; i < 8; i++)
            {
                float y = i == 1 ? 0.02f : trunkTop * (i - 1) / 6f;
                path[i] = Bend(y, shape.height, shape.lean, leanDirection, wiggleDirection);
                radii[i] = shape.radius * Mathf.Lerp(1.08f, 0.32f, y / trunkTop);
            }
            var bark = new FloraBark(Swatch.BirchBark, -0.7f, FloraCoat.Climbing(Swatch.BarkGray, 0f, 1.3f, 0.85f, 0.12f), new Vector2(3.4f, 13f));
            s.Tube(path, radii, new TubeStyle { sides = s.high ? 7 : 5, phase = leanAngle, bark = bark, capEnd = 0.5f });
            s.trunk = shape.radius * 1.2f;
            s.stemTop = path[5];
            s.stemRadius = shape.radius * 1.05f;
            var clumps = new List<(Vector3 center, float size, int seed)>();
            for (int b = 0; b < shape.branches; b++)
            {
                float u = (b + Range(random, 0.2f, 0.8f)) / shape.branches;
                float y = Mathf.Lerp(0.44f, 0.84f, u) * shape.height;
                float angle = leanAngle + b * goldenAngle + Range(random, -0.3f, 0.3f);
                float length = shape.reach * Range(random, 0.8f, 1.15f) * (1.15f - 0.45f * u);
                float lift = Range(random, 0.42f, 0.62f);
                float size = shape.clump * Range(random, 0.8f, 1.1f);
                int seed = random.Next();
                Vector3 start = Bend(y, shape.height, shape.lean, leanDirection, wiggleDirection);
                Vector3 end = start + Heading(angle, lift) * length;
                if (s.high) s.Tube(new[] { start, (start + end) * 0.5f + Vector3.up * 0.1f, end }, new[] { 0.055f, 0.035f, 0.015f }, new TubeStyle { sides = 4, phase = angle, bark = new FloraBark(Swatch.BarkGray, 0.15f) });
                clumps.Add((end + Vector3.up * (size * 0.1f), size, seed));
            }
            Vector3 crownTop = Bend(trunkTop, shape.height, shape.lean, leanDirection, wiggleDirection);
            clumps.Add((crownTop - Vector3.up * (shape.clump * 0.15f), shape.clump * 1.05f, random.Next()));
            clumps.Add((Bend(shape.height * 0.66f, shape.height, shape.lean, leanDirection, wiggleDirection), shape.clump * 0.9f, random.Next()));
            if (s.charred)
            {
                for (int i = 0; i <= shape.branches; i++) s.Twigs(clumps[i].center - Vector3.up * (clumps[i].size * 0.1f), clumps[i].size * 0.8f, clumps[i].seed);
            }
            foreach (var clump in clumps) s.Clump(clump.center, new Vector3(clump.size, clump.size * 1.3f, clump.size), shape.leaves, clump.seed);
        }

        public static void DeadTree(FloraSmith s, DeadShape shape)
        {
            var random = new System.Random(shape.seed);
            float leanAngle = Range(random, 0f, Mathf.PI * 2f);
            Vector3 leanDirection = Flat(leanAngle);
            Vector3 wiggleDirection = Flat(leanAngle + Range(random, 1.3f, 2.2f));
            var path = new Vector3[7];
            var radii = new float[7];
            path[0] = Vector3.down * 0.5f;
            radii[0] = shape.radius * 1.15f;
            for (int i = 1; i < 7; i++)
            {
                float y = i == 1 ? 0.02f : shape.height * (i - 1) / 5f;
                path[i] = Bend(y, shape.height, shape.lean, leanDirection, wiggleDirection);
                radii[i] = shape.radius * Mathf.Lerp(i == 1 ? 1.2f : 1f, 0.18f, y / shape.height);
            }
            s.Tube(path, radii, new TubeStyle { sides = s.high ? 7 : 5, phase = leanAngle, bark = shape.bark, capEnd = 1.2f });
            s.trunk = shape.radius * 1.25f;
            s.stemTop = path[4];
            s.stemRadius = shape.radius;
            var twig = new TubeStyle { sides = 3, bark = shape.bark };
            for (int b = 0; b < shape.branches; b++)
            {
                float u = (b + Range(random, 0.15f, 0.85f)) / shape.branches;
                float y = Mathf.Lerp(0.4f, 0.9f, u) * shape.height;
                float angle = leanAngle + b * goldenAngle + Range(random, -0.4f, 0.4f);
                float lift = Range(random, 0.28f, 0.62f);
                float length = shape.reach * Range(random, 0.75f, 1.1f) * (1f - 0.3f * u);
                float forkAngle = angle + (random.NextDouble() < 0.5 ? -1f : 1f) * Range(random, 0.5f, 0.9f);
                float forkLift = Mathf.Min(0.9f, lift + Range(random, 0.1f, 0.3f));
                float tipAngle = angle + Range(random, -0.6f, 0.6f);
                Vector3 start = Bend(y, shape.height, shape.lean, leanDirection, wiggleDirection);
                Vector3 direction = Heading(angle, lift);
                Vector3 end = start + direction * length;
                Vector3 middle = start + direction * (length * 0.5f) + Vector3.up * (length * 0.12f);
                float baseRadius = Mathf.Max(0.05f, shape.radius * Mathf.Lerp(0.55f, 0.32f, u));
                s.Tube(new[] { start, middle, end }, new[] { baseRadius, baseRadius * 0.6f, baseRadius * 0.15f }, new TubeStyle { sides = s.high ? 5 : 3, phase = angle, bark = shape.bark });
                s.Grow(end, 0f);
                if (!s.high || !shape.twigs) continue;
                Vector3 forkStart = Vector3.Lerp(start, end, 0.55f);
                Vector3 forkEnd = forkStart + Heading(forkAngle, forkLift) * (length * 0.48f);
                twig.phase = forkAngle;
                s.Tube(new[] { forkStart, forkEnd }, new[] { baseRadius * 0.42f, 0.01f }, twig);
                Vector3 tipEnd = end + Heading(tipAngle, Mathf.Min(0.95f, lift + 0.3f)) * (length * 0.32f);
                twig.phase = tipAngle;
                s.Tube(new[] { Vector3.Lerp(middle, end, 0.7f), tipEnd }, new[] { baseRadius * 0.25f, 0.008f }, twig);
                s.Grow(forkEnd, 0f);
            }
        }

        public static void Snag(FloraSmith s, int seed, float height, float radius, FloraBark bark)
        {
            var random = new System.Random(seed);
            float leanAngle = Range(random, 0f, Mathf.PI * 2f);
            Vector3 lean = Flat(leanAngle) * Range(random, 0.1f, 0.3f);
            Vector3[] path = { Vector3.down * 0.6f, Vector3.up * 0.02f, Vector3.up * 0.6f + lean * 0.05f, Vector3.up * (height * 0.5f) + lean * 0.4f, Vector3.up * height + lean };
            float[] radii = { radius * 1.15f, radius * 1.12f, radius, radius * 0.72f, radius * 0.45f };
            var jag = new float[16];
            for (int i = 0; i < jag.Length; i++) jag[i] = Range(random, 0f, 1f);
            int sides = s.high ? 8 : 5;
            s.Tube(path, radii, new TubeStyle { sides = sides, phase = leanAngle, bark = bark, capEnd = 0.6f, shape = (ring, angle) => ring == 4 ? 0.6f + jag[Mathf.Abs(Mathf.RoundToInt(angle * 7f)) % jag.Length] * 0.8f : 1f });
            s.trunk = radius * 1.2f;
            s.stemTop = path[4];
            s.stemRadius = radius;
            int stubs = s.high ? 12 : 0;
            var stub = new TubeStyle { sides = 4, bark = bark };
            for (int i = 0; i < 12; i++)
            {
                float y = Mathf.Lerp(0.3f, 0.92f, (i + Range(random, 0f, 1f)) / 12f) * height;
                float angle = i * goldenAngle + Range(random, -0.3f, 0.3f);
                float length = Range(random, 0.7f, 1.5f) * (1.15f - y / height);
                if (i >= stubs) continue;
                Vector3 start = Vector3.up * y + lean * (y / height);
                Vector3 end = start + Heading(angle, -0.12f) * length;
                stub.phase = angle;
                s.Tube(new[] { start, end }, new[] { radius * 0.3f, 0.015f }, stub);
                s.Grow(end, 0f);
            }
        }

        public static void Joshua(FloraSmith s, int seed, float trunk, float radius, int depth)
        {
            var random = new System.Random(seed);
            var bark = new FloraBark(Swatch.BarkGray, 0.24f, Husk(0.42f));
            s.Tube(new[] { Vector3.down * 0.5f, Vector3.up * 0.02f, Vector3.up * (trunk * 0.5f), Vector3.up * trunk }, new[] { radius * 1.25f, radius * 1.2f, radius, radius * 0.85f }, new TubeStyle { sides = s.high ? 7 : 5, bark = bark });
            s.trunk = radius * 1.3f;
            s.stemTop = Vector3.up * trunk;
            s.stemRadius = radius * 1.1f;
            JoshuaLimb(new Growth { smith = s, random = random, depth = depth }, Vector3.up * trunk, Vector3.up, 0.9f, radius * 0.85f, 0);
        }

        static FloraCoat Husk(float share) => new FloraCoat { swatch = Swatch.DryBush, share = share, soft = 0.12f, weight = (point, normal) => 1f };

        static void JoshuaLimb(Growth grow, Vector3 start, Vector3 direction, float length, float radius, int level)
        {
            FloraSmith s = grow.smith;
            System.Random random = grow.random;
            int depth = grow.depth;
            int children = level == 0 ? 2 + random.Next(2) : 2;
            float bendAngle = Range(random, 0f, Mathf.PI * 2f);
            float leaf = Range(random, 0f, 1f);
            int seed = random.Next();
            Vector3 end = start + direction * length;
            Vector3 middle = start + direction * (length * 0.5f) + Flat(bendAngle) * (length * 0.08f);
            var bark = new FloraBark(Swatch.BarkGray, 0.24f, Husk(0.56f));
            s.Tube(new[] { start, middle, end }, new[] { radius, radius * 0.9f, radius * 0.8f }, new TubeStyle { sides = s.high ? 6 : 4, phase = bendAngle, bark = bark });
            bool tip = level >= depth || (level >= 1 && leaf < 0.22f);
            if (tip)
            {
                FloraPaint spikes = (normal, along, speckle) => speckle < 0.35f ? Swatch.LeafDark : Swatch.JoshuaLeaf;
                if (s.high)
                {
                    s.Spikes(end, 0.46f, 0.045f, 18, seed, spikes);
                    s.Clump(end, Vector3.one * 0.17f, new ClumpStyle { jitter = 0.1f, flatten = 0f, paint = FloraSmith.Solid(Swatch.LeafDark) }, seed);
                }
                else
                {
                    s.Clump(end + Vector3.up * 0.08f, new Vector3(0.42f, 0.38f, 0.42f), new ClumpStyle { jitter = 0.25f, flatten = 0.2f, paint = spikes }, seed);
                }
                s.Grow(end, 0.46f);
                return;
            }
            for (int c = 0; c < children; c++)
            {
                float angle = bendAngle + c * Mathf.PI * 2f / children + Range(random, -0.4f, 0.4f);
                float spread = Range(random, 0.35f, 0.6f);
                Vector3 childDirection = (direction * (1f - spread) + Flat(angle) * spread + Vector3.up * 0.25f).normalized;
                JoshuaLimb(grow, end, childDirection, length * Range(random, 0.72f, 0.92f), radius * 0.74f, level + 1);
            }
        }

        public static void Acacia(FloraSmith s, int seed, float height, float spread)
        {
            var random = new System.Random(seed);
            float yaw = Range(random, 0f, Mathf.PI * 2f);
            var bark = new FloraBark(Swatch.BarkGray, 0.24f);
            float radius = 0.2f + height * 0.012f;
            float fork = height * 0.38f;
            s.Tube(new[] { Vector3.down * 0.5f, Vector3.up * 0.02f, Vector3.up * (fork * 0.5f), Vector3.up * fork }, new[] { radius * 1.2f, radius * 1.15f, radius, radius * 0.88f }, new TubeStyle { sides = s.high ? 7 : 5, phase = yaw, bark = bark });
            s.trunk = radius * 1.25f;
            s.stemTop = Vector3.up * fork;
            s.stemRadius = radius;
            var leaves = new ClumpStyle { jitter = 0.14f, flatten = 0.65f, paint = FloraSmith.Foliage(Swatch.JoshuaLeaf, Swatch.LeafMid, Swatch.LeafDark, 0.3f) };
            float crownY = height * 0.86f;
            int limbs = 3;
            var centers = new List<Vector3>();
            for (int l = 0; l < limbs; l++)
            {
                float angle = yaw + l * Mathf.PI * 2f / limbs + Range(random, -0.3f, 0.3f);
                float reach = spread * Range(random, 0.42f, 0.62f);
                Vector3 start = Vector3.up * (fork - 0.1f);
                Vector3 end = Flat(angle) * reach + Vector3.up * crownY;
                Vector3 middle = Vector3.Lerp(start, end, 0.5f) + Flat(angle) * (reach * 0.12f);
                s.Tube(new[] { start, middle, end }, new[] { radius * 0.7f, radius * 0.5f, radius * 0.3f }, new TubeStyle { sides = s.high ? 5 : 3, phase = angle, bark = bark });
                centers.Add(end + Vector3.up * 0.25f);
                if (s.charred) s.Twigs(end, spread * 0.34f, seed + l * 5);
            }
            centers.Add(Vector3.up * (crownY + 0.35f));
            for (int k = 0; k < 3; k++) centers.Add(Flat(yaw + 1f + k * 2.1f) * (spread * Range(random, 0.55f, 0.75f)) + Vector3.up * (crownY + Range(random, 0f, 0.2f)));
            for (int k = 0; k < centers.Count; k++)
            {
                float size = spread * Range(random, 0.36f, 0.46f);
                s.Clump(centers[k], new Vector3(size, size * 0.32f, size), leaves, seed + 11 * k);
            }
        }

        public static void Saguaro(FloraSmith s, int seed, float height, float radius, int arms, bool flowers)
        {
            var random = new System.Random(seed);
            float phase = Range(random, 0f, Mathf.PI * 2f);
            int ribs = s.high ? 9 : 5;
            System.Func<int, float, float> rib = (ring, angle) => 1f + 0.09f * Mathf.Cos(ribs * (angle - phase));
            FloraPaint paint = FloraSmith.Foliage(Swatch.Cactus, Swatch.Cactus, Swatch.CactusDark, 0.5f);
            float r = radius;
            Vector3[] path = { Vector3.down * 0.4f, Vector3.up * 0.02f, Vector3.up * (height * 0.33f), Vector3.up * (height * 0.66f), Vector3.up * (height - r * 0.9f), Vector3.up * (height - r * 0.35f) };
            float[] radii = { r * 0.92f, r * 0.96f, r * 1.02f, r, r * 0.92f, r * 0.62f };
            s.Tube(path, radii, new TubeStyle { sides = ribs * 2, phase = phase, shape = rib, paint = paint, capEnd = 0.55f });
            s.trunk = r * 1.1f;
            s.stemTop = Vector3.up * height;
            s.stemRadius = r * 1.05f;
            s.Grow(Vector3.up * height, r);
            var tops = new List<Vector3> { Vector3.up * height };
            for (int a = 0; a < arms; a++)
            {
                float angle = phase + a * Mathf.PI * 2f / arms + Range(random, -0.5f, 0.5f);
                float h = height * Range(random, 0.3f, 0.52f);
                float rise = (height - h) * Range(random, 0.55f, 0.95f);
                float ra = r * Range(random, 0.58f, 0.7f);
                Vector3 d = Flat(angle);
                Vector3[] arm = { Vector3.up * h, d * (r + 0.22f) + Vector3.up * (h + 0.04f), d * (r + 0.45f) + Vector3.up * (h + 0.26f), d * (r + 0.52f) + Vector3.up * (h + 0.65f), d * (r + 0.54f) + Vector3.up * (h + rise - ra * 0.8f), d * (r + 0.54f) + Vector3.up * (h + rise - ra * 0.3f) };
                float[] armRadii = { ra * 0.9f, ra, ra, ra, ra * 0.95f, ra * 0.62f };
                s.Tube(arm, armRadii, new TubeStyle { sides = ribs * 2, phase = phase, shape = rib, paint = paint, capEnd = 0.55f });
                tops.Add(d * (r + 0.54f) + Vector3.up * (h + rise));
                s.Grow(arm[arm.Length - 1], ra);
            }
            if (!flowers || !s.high) return;
            var petals = new ClumpStyle { jitter = 0.1f, flatten = 0.2f, paint = (normal, along, speckle) => speckle < 0.3f ? Swatch.BlossomYellow : Swatch.CactusFlower };
            for (int t = 0; t < tops.Count; t++)
            {
                for (int k = 0; k < 3; k++) s.Clump(tops[t] + Flat(phase + k * 2.1f + t) * 0.12f - Vector3.up * 0.04f, new Vector3(0.08f, 0.06f, 0.08f), petals, seed + 100 + t * 5 + k);
            }
        }

        public static void Barrel(FloraSmith s, int seed, float radius, Swatch flower)
        {
            var random = new System.Random(seed);
            float phase = Range(random, 0f, Mathf.PI * 2f);
            int ribs = s.high ? 10 : 6;
            float r = radius;
            Vector3[] path = { Vector3.down * 0.15f, Vector3.up * 0.04f, Vector3.up * (r * 0.7f), Vector3.up * (r * 1.3f), Vector3.up * (r * 1.62f) };
            float[] radii = { r * 0.85f, r * 0.95f, r * 1.05f, r * 0.86f, r * 0.42f };
            s.Tube(path, radii, new TubeStyle { sides = ribs * 2, phase = phase, shape = (ring, angle) => 1f + 0.1f * Mathf.Cos(ribs * (angle - phase)), paint = FloraSmith.Foliage(Swatch.Cactus, Swatch.Cactus, Swatch.CactusDark, 0.4f), capEnd = 0.35f });
            s.trunk = r;
            s.stemTop = Vector3.up * (r * 1.4f);
            s.stemRadius = r;
            var petals = new ClumpStyle { jitter = 0.1f, flatten = 0.3f, paint = FloraSmith.Solid(flower) };
            for (int k = 0; k < 5; k++) s.Clump(Flat(phase + k * 1.257f) * (r * 0.28f) + Vector3.up * (r * 1.7f), new Vector3(0.07f, 0.06f, 0.07f), petals, seed + k);
        }

        public static void PricklyPear(FloraSmith s, int seed, int levels, List<Vector3> fruitSpots)
        {
            var random = new System.Random(seed);
            var style = new ClumpStyle { jitter = 0.08f, flatten = 0f, paint = FloraSmith.Foliage(Swatch.PricklyPear, Swatch.PricklyPear, Swatch.CactusDark, 0.4f) };
            var grow = new Growth { smith = s, random = random, style = style, fruits = fruitSpots };
            int roots = 2;
            for (int p = 0; p < roots; p++)
            {
                float yaw = Range(random, 0f, 360f);
                float tilt = Range(random, -14f, 14f);
                Quaternion rotation = Quaternion.Euler(0f, yaw, tilt);
                Vector3 center = new Vector3(Range(random, -0.18f, 0.18f), 0.32f, Range(random, -0.18f, 0.18f));
                Pad(grow, center, rotation, 1f, levels);
            }
            s.trunk = 0.45f;
            s.stemTop = Vector3.up * 0.7f;
            s.stemRadius = 0.4f;
        }

        static void Pad(Growth grow, Vector3 center, Quaternion rotation, float size, int levels)
        {
            System.Random random = grow.random;
            int seed = random.Next();
            var radii = new Vector3(0.27f, 0.34f, 0.065f) * size;
            grow.smith.Clump(center, rotation, radii, grow.style, seed);
            int children = levels > 0 ? 1 + random.Next(2) : 0;
            float fruit = Range(random, 0f, 1f);
            for (int c = 0; c < children; c++)
            {
                float side = children == 1 ? Range(random, -0.5f, 0.5f) : (c == 0 ? -1f : 1f) * Range(random, 0.35f, 0.7f);
                Quaternion childRotation = rotation * Quaternion.Euler(Range(random, -25f, 25f), Range(random, -35f, 35f), -side * 35f);
                Vector3 anchor = center + rotation * new Vector3(side * radii.x * 0.8f, radii.y * 0.82f, 0f);
                Vector3 childCenter = anchor + childRotation * new Vector3(0f, radii.y * 0.78f * 0.85f, 0f);
                Pad(grow, childCenter, childRotation, size * 0.86f, levels - 1);
            }
            bool bears = children == 0 ? fruit < 0.75f : fruit < 0.2f;
            if (grow.fruits == null || !bears) return;
            for (int k = 0; k < 3; k++) grow.fruits.Add(center + rotation * new Vector3((k - 1) * radii.x * 0.55f, radii.y * (0.95f - Mathf.Abs(k - 1) * 0.12f), 0f));
        }

        public static void Fern(FloraSmith s, int seed, float size, Swatch front, Swatch back)
        {
            var random = new System.Random(seed);
            int fronds = 6;
            float yaw = Range(random, 0f, Mathf.PI * 2f);
            for (int f = 0; f < fronds; f++)
            {
                float angle = yaw + f * Mathf.PI * 2f / fronds + Range(random, -0.25f, 0.25f);
                float pitch = Range(random, 0.6f, 1f);
                float droop = Range(random, 0.9f, 1.3f);
                float length = size * Range(random, 0.75f, 1.05f);
                var heading = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                var side = new Vector3(heading.z, 0f, -heading.x);
                Vector3 previous = Vector3.up * 0.02f;
                for (int i = 1; i <= 3; i++)
                {
                    float t = i / 3f;
                    Vector3 point = Vector3.up * 0.02f + heading * (Mathf.Cos(pitch) * length * t) + Vector3.up * ((Mathf.Sin(pitch) * t - droop * t * t) * length);
                    float width = size * 0.2f * (1.1f - t * 0.6f);
                    Vector3 middle = Vector3.Lerp(previous, point, 0.6f) + heading * (width * 0.25f);
                    s.Blade(previous, point, middle + side * width, front, back);
                    s.Blade(previous, middle - side * width, point, front, back);
                    previous = point;
                    s.Grow(point, width);
                }
            }
        }

        public static void GroundCover(FloraSmith s, int seed, float size, Swatch front, Swatch back)
        {
            var random = new System.Random(seed);
            int leaves = 5;
            float yaw = Range(random, 0f, Mathf.PI * 2f);
            for (int i = 0; i < leaves; i++)
            {
                float angle = yaw + i * Mathf.PI * 2f / leaves + Range(random, -0.3f, 0.3f);
                float length = size * Range(random, 0.55f, 1f);
                float width = length * Range(random, 0.28f, 0.4f);
                float lift = Range(random, 0.08f, 0.22f) * size;
                var heading = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                var side = new Vector3(-heading.z, 0f, heading.x);
                Vector3 root = Vector3.up * 0.02f;
                Vector3 tip = heading * length + Vector3.up * lift;
                Vector3 middle = heading * (length * 0.45f) + Vector3.up * (lift * 1.3f);
                s.Blade(root, middle + side * width, tip, front, back);
                s.Blade(root, tip, middle - side * width, front, back);
                s.Grow(tip, 0f);
            }
        }

        public static void Twigs(FloraSmith s, int seed, float size, Swatch light, Swatch dark)
        {
            var random = new System.Random(seed);
            var style = new TubeStyle { sides = 3 };
            for (int i = 0; i < 4; i++)
            {
                float angle = Range(random, 0f, Mathf.PI * 2f);
                float length = size * Range(random, 0.5f, 1f);
                var offset = new Vector3(Range(random, -0.3f, 0.3f), 0f, Range(random, -0.3f, 0.3f)) * size;
                var heading = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 start = offset - heading * (length * 0.5f) + Vector3.up * 0.03f;
                Vector3 end = offset + heading * (length * 0.5f) + Vector3.up * 0.05f;
                style.phase = angle;
                style.paint = FloraSmith.Solid(i % 2 == 0 ? dark : light);
                s.Tube(new[] { start, end }, new[] { 0.035f * size, 0.02f * size }, style);
                s.Grow(end, 0f);
            }
        }

        public static void Bush(FloraSmith s, int seed, float size, ClumpStyle leaves)
        {
            var random = new System.Random(seed);
            s.Clump(Vector3.up * (size * 0.5f), new Vector3(size, size * 0.72f, size * 0.92f), leaves, seed);
            int sides = 3 + random.Next(2);
            float yaw = Range(random, 0f, Mathf.PI * 2f);
            for (int i = 0; i < sides; i++)
            {
                float angle = yaw + i * Mathf.PI * 2f / sides + Range(random, -0.3f, 0.3f);
                float r = size * Range(random, 0.5f, 0.68f);
                s.Clump(Flat(angle) * (size * Range(random, 0.55f, 0.75f)) + Vector3.up * (r * 0.62f), new Vector3(r, r * 0.8f, r), leaves, seed + 7 * (i + 1));
            }
            s.trunk = size * 0.6f;
        }

        public static void Mushrooms(FloraSmith s, int seed, int count, Swatch cap, Swatch spot)
        {
            var random = new System.Random(seed);
            var stem = new TubeStyle { sides = 3, paint = FloraSmith.Solid(Swatch.MushroomCream) };
            var capStyle = new ClumpStyle { jitter = 0.06f, flatten = 0.85f, paint = (normal, along, speckle) => normal.y < -0.3f ? Swatch.MushroomCream : speckle < 0.24f ? spot : cap };
            for (int i = 0; i < count; i++)
            {
                float angle = i * goldenAngle + Range(random, 0f, 0.6f);
                float distance = i == 0 ? 0f : Range(random, 0.08f, 0.26f);
                float height = Range(random, 0.08f, 0.22f) * (i == 0 ? 1.25f : 1f);
                float radius = Range(random, 0.025f, 0.04f) * (i == 0 ? 1.3f : 1f);
                float capSize = height * Range(random, 0.55f, 0.75f);
                int capSeed = random.Next();
                Vector3 foot = Flat(angle) * distance;
                Vector3 head = foot + Vector3.up * height + Flat(angle) * (height * 0.12f);
                s.Tube(new[] { foot + Vector3.down * 0.05f, head }, new[] { radius * 1.2f, radius }, stem);
                s.Clump(head, new Vector3(capSize, capSize * 0.55f, capSize), capStyle, capSeed);
            }
        }

        static readonly Swatch[] growthRings = { Swatch.RootDark, Swatch.PlankLight, Swatch.WoodLight, Swatch.PlankLight, Swatch.PlankDark };

        static void SnowRidge(FloraSmith s, Vector3[] path, float[] radii, System.Random random)
        {
            int stations = s.high ? 10 : 6;
            int arcs = s.high ? 6 : 4;
            FloraPaint snow = (normal, along, speckle) => normal.y < 0.25f ? Swatch.SnowMid : Swatch.Snow;
            float from = Range(random, 0.03f, 0.08f);
            float gap = Range(random, 0.42f, 0.56f);
            foreach (Vector2 span in new[] { new Vector2(from, gap), new Vector2(gap + Range(random, 0.05f, 0.09f), Range(random, 0.9f, 0.97f)) })
            {
                var grid = new Vector3[(stations + 1) * (arcs + 1)];
                var middles = new Vector3[stations + 1];
                for (int i = 0; i <= stations; i++)
                {
                    float u = i / (float)stations;
                    float at = Mathf.Lerp(span.x, span.y, u) * (path.Length - 1);
                    int k = Mathf.Min((int)at, path.Length - 2);
                    Vector3 middle = Vector3.Lerp(path[k], path[k + 1], at - k);
                    float radius = Mathf.Lerp(radii[k], radii[k + 1], at - k);
                    Vector3 way = (path[k + 1] - path[k]).normalized;
                    Vector3 side = Vector3.Cross(way, Vector3.up).normalized;
                    Vector3 up = Vector3.Cross(side, way).normalized;
                    float swell = Mathf.Sqrt(Mathf.Max(0f, Mathf.Sin(u * Mathf.PI)));
                    float left = (0.45f + 0.65f * swell) * (0.8f + 0.4f * WorldNoise.Hash01(i, Mathf.RoundToInt(span.x * 1000f), 71));
                    float right = (0.45f + 0.65f * swell) * (0.8f + 0.4f * WorldNoise.Hash01(i, Mathf.RoundToInt(span.x * 1000f), 73));
                    float thick = radius * 0.05f + 0.085f * swell * (0.8f + 0.4f * WorldNoise.Hash01(i, Mathf.RoundToInt(span.x * 1000f), 79));
                    middles[i] = middle;
                    for (int a = 0; a <= arcs; a++)
                    {
                        float across = a * 2f / arcs - 1f;
                        float angle = across * (across < 0f ? left : right);
                        float rise = Mathf.Pow(Mathf.Max(0f, Mathf.Cos(across * Mathf.PI * 0.5f)), 0.6f) * swell;
                        float distance = Mathf.Lerp(radius * 0.86f, radius + thick, rise);
                        grid[i * (arcs + 1) + a] = middle + (up * Mathf.Cos(angle) + side * Mathf.Sin(angle)) * distance;
                    }
                }
                for (int i = 0; i < stations; i++)
                {
                    for (int a = 0; a < arcs; a++)
                    {
                        Vector3 p = grid[i * (arcs + 1) + a];
                        Vector3 q = grid[i * (arcs + 1) + a + 1];
                        Vector3 r = grid[(i + 1) * (arcs + 1) + a + 1];
                        Vector3 t = grid[(i + 1) * (arcs + 1) + a];
                        Vector3 interior = (middles[i] + middles[i + 1]) * 0.5f;
                        s.Face(p, q, r, interior, 0.5f, snow);
                        s.Face(p, r, t, interior, 0.5f, snow);
                    }
                }
            }
        }

        public static void Log(FloraSmith s, int seed, float length, float radius, FloraBark bark, bool snowy = false)
        {
            var random = new System.Random(seed);
            var path = new Vector3[5];
            var radii = new float[5];
            for (int i = 0; i < 5; i++)
            {
                float t = i / 4f;
                path[i] = new Vector3((t - 0.5f) * length, radius * 0.6f + Mathf.Sin(t * Mathf.PI) * Range(random, -0.04f, 0.06f), Mathf.Sin(t * Mathf.PI) * Range(random, -0.12f, 0.12f));
                radii[i] = radius * Mathf.Lerp(1f, 0.82f, t);
            }
            FloraPaint cut = FloraSmith.Solid(Swatch.PlankLight);
            s.Tube(path, radii, new TubeStyle { sides = s.high ? 10 : 6, phase = Range(random, 0f, 1f), bark = bark, cap = cut, rings = growthRings, capStart = 0.08f, capEnd = 0.08f });
            float stubA = Range(random, 0.2f, 0.45f);
            float stubB = Range(random, 0.55f, 0.8f);
            float yawA = Range(random, -0.6f, 0.6f);
            float yawB = Range(random, 2.5f, 3.6f);
            if (s.high)
            {
                var stub = new TubeStyle { sides = 4, bark = bark, cap = cut, capEnd = 0.1f };
                foreach (var (at, yaw) in new[] { (stubA, yawA), (stubB, yawB) })
                {
                    Vector3 root = new Vector3((at - 0.5f) * length, radius * 0.6f, 0f);
                    Vector3 tip = root + new Vector3(Mathf.Sin(yaw) * 0.25f, radius + 0.25f, Mathf.Cos(yaw) * 0.25f);
                    s.Tube(new[] { root, tip }, new[] { radius * 0.32f, radius * 0.24f }, stub);
                }
            }
            if (snowy) SnowRidge(s, path, radii, random);
            s.trunk = radius;
        }

        public static void Stump(FloraSmith s, int seed, float radius, float height, FloraBark bark, bool snowy = false)
        {
            var random = new System.Random(seed);
            float phase = Range(random, 0f, Mathf.PI * 2f);
            bool lobed = s.high;
            Vector3[] path = { Vector3.down * 0.4f, Vector3.up * 0.02f, Vector3.up * (height * 0.35f), Vector3.up * height };
            float[] radii = { radius * 1.3f, radius * 1.28f, radius * 1.06f, radius };
            FloraPaint cut = FloraSmith.Solid(Swatch.PlankLight);
            s.Tube(path, radii, new TubeStyle { sides = s.high ? 15 : 6, phase = phase, shape = (ring, angle) => lobed && ring <= 1 ? 1f + 0.42f * Lobe(angle, 5, phase) : 1f, bark = bark, cap = cut, rings = growthRings, capEnd = 0.05f });
            if (snowy) s.Clump(new Vector3(radius * 0.1f, height + 0.02f, radius * -0.08f), new Vector3(radius * 0.9f, 0.15f, radius * 0.84f), new ClumpStyle { jitter = 0.07f, flatten = 0.75f, paint = (normal, along, speckle) => normal.y < 0.3f ? Swatch.SnowMid : Swatch.Snow }, seed + 9);
            s.trunk = radius * 1.35f;
        }

        public static void Rock(FloraSmith s, RockShape shape)
        {
            var random = new System.Random(shape.seed);
            float yaw = Range(random, 0f, 360f);
            Quaternion rotation = Quaternion.Euler(shape.slab ? 180f : 0f, yaw, 0f);
            var style = new ClumpStyle { jitter = shape.jitter, flatten = shape.slab ? 0.7f : 0.55f, paint = shape.paint, coat = shape.coat };
            float size = shape.size;
            var radii = new Vector3(size * shape.stretch, size * shape.height, size);
            s.Clump(Vector3.up * (radii.y * (shape.slab ? 0.42f : 0.55f)), rotation, radii, style, shape.seed);
            s.trunk = size * shape.stretch * 0.9f;
            for (int c = 0; c < shape.chunks; c++)
            {
                float angle = yaw * Mathf.Deg2Rad + c * 2.4f + Range(random, -0.4f, 0.4f);
                float chunk = size * Range(random, 0.42f, 0.62f);
                Vector3 center = Flat(angle) * (size * Range(random, 0.7f, 0.95f) * shape.stretch) + Vector3.up * (chunk * 0.45f);
                s.Clump(center, Quaternion.Euler(0f, Range(random, 0f, 360f), 0f), new Vector3(chunk * 1.15f, chunk * 0.8f, chunk), style, shape.seed + 13 * (c + 1));
            }
            s.trunk = s.crown * 0.92f;
        }

        public static void Ore(FloraSmith s, int seed, Vector3 center, Vector3 radii, int count)
        {
            var random = new System.Random(seed);
            var gold = new ClumpStyle { jitter = 0.2f, flatten = 0f, paint = FloraSmith.Solid(Swatch.Gold) };
            var silver = new ClumpStyle { jitter = 0.2f, flatten = 0f, paint = FloraSmith.Solid(Swatch.MetalLight) };
            var rust = new ClumpStyle { jitter = 0.2f, flatten = 0f, paint = FloraSmith.Solid(Swatch.Rust) };
            for (int i = 0; i < count; i++)
            {
                float angle = i * goldenAngle + Range(random, 0f, 0.5f);
                float y = Mathf.Lerp(0.75f, 0.05f, i / Mathf.Max(1f, count - 1f));
                float ring = Mathf.Sqrt(Mathf.Max(0.05f, 1f - y * y));
                var direction = new Vector3(Mathf.Cos(angle) * ring, y, Mathf.Sin(angle) * ring);
                float size = Range(random, 0.08f, 0.13f);
                int nuggetSeed = random.Next();
                Vector3 at = center + Vector3.Scale(direction * 0.9f, radii);
                s.Clump(at, Quaternion.Euler(Range(random, 0f, 360f), Range(random, 0f, 360f), 0f), new Vector3(size, size * 0.8f, size * 1.2f), i % 3 == 0 ? gold : i % 3 == 1 ? silver : rust, nuggetSeed);
            }
        }

        public static void Hoodoo(FloraSmith s, int seed, float height)
        {
            var random = new System.Random(seed);
            Swatch[] bands = { Swatch.SandstoneDark, Swatch.Clay, Swatch.Sandstone, Swatch.SandstoneDark };
            float y = 0f;
            float radius = Range(random, 1.3f, 1.6f);
            for (int i = 0; i < 4; i++)
            {
                float tier = height * (i == 3 ? 0.14f : 0.3f);
                float r = i == 3 ? radius * 0.95f : radius * Mathf.Lerp(1f, 0.55f, i / 2.5f);
                Swatch band = bands[i];
                var style = new ClumpStyle { jitter = 0.14f, flatten = 0.4f, paint = (normal, along, speckle) => normal.y > 0.6f ? Swatch.Sandstone : speckle < 0.2f ? Swatch.Clay : band };
                s.Clump(Vector3.up * (y + tier * 0.5f), Quaternion.Euler(0f, Range(random, 0f, 360f), 0f), new Vector3(r, tier * 0.62f, r * 0.92f), style, seed + i * 17);
                y += tier * 0.86f;
            }
            s.trunk = Mathf.Max(radius, s.crown * 0.95f);
        }
    }
}
