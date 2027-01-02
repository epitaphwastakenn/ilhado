using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class RoadRibbon
    {
        struct Mouth
        {
            public bool built;
            public float from;
            public float to;
            public float reach;
            public float side;
        }

        struct Tone
        {
            public Swatch surface;
            public Swatch worn;
            public Swatch verge;
            public Swatch edge;
            public Swatch line;
            public Swatch border;
        }

        const float lift = 0.06f;
        const float slabLift = 0.12f;
        const float skirt = 1.15f;
        const float buried = -0.16f;
        const float sillDeep = 0.55f;

        public readonly List<Vector3> vertices = new List<Vector3>(65536);
        public readonly List<Vector3> normals = new List<Vector3>(65536);
        public readonly List<Vector2> uvs = new List<Vector2>(65536);
        public readonly List<int> indices = new List<int>(131072);
        public readonly List<Vector3> solidVertices = new List<Vector3>(32768);
        public readonly List<int> solidIndices = new List<int>(65536);

        readonly RoadNetwork network;
        readonly System.Func<float, float, float> ground;
        readonly Biome biome;
        readonly bool pieced;
        readonly int seed;
        readonly List<Vector2> centers = new List<Vector2>();
        readonly List<Vector2> rights = new List<Vector2>();
        readonly List<float> stations = new List<float>();
        readonly List<float> halves = new List<float>();
        readonly List<float> lifts = new List<float>();
        Mouth[] mouths;
        Vector2[][] aprons;

        public RoadRibbon(RoadNetwork network, System.Func<float, float, float> ground, int seed)
        {
            this.network = network;
            this.ground = ground;
            this.seed = seed;
            biome = network.biome;
            pieced = network.pieced;
        }

        static Vector2 Right(Vector2 direction) => new Vector2(direction.y, -direction.x);

        static float Flare(RoadClass main, RoadClass arm) => arm == RoadClass.Highway ? 7f : main == RoadClass.Highway ? arm == RoadClass.Street ? 5f : 3.6f : arm == RoadClass.Street ? 2.6f : 2.4f;

        float Hash(int a, int b, int salt) => WorldNoise.Hash01(a, b, seed + salt);

        Vector3 On(Vector2 point, float raise) => new Vector3(point.x, ground(point.x, point.y) + raise, point.y);

        public void Build()
        {
            mouths = new Mouth[network.joints.Count];
            for (int i = 0; i < mouths.Length; i++) mouths[i] = Measure(network.joints[i]);
            aprons = new Vector2[mouths.Length][];
            for (int i = 0; i < mouths.Length; i++) aprons[i] = Apron(network.joints[i], mouths[i]);
            for (int i = 0; i < network.lines.Count; i++) Line(network.lines[i]);
            for (int i = 0; i < mouths.Length; i++) Join(network.joints[i], mouths[i]);
            for (int i = 0; i < network.caps.Count; i++) Disc(network.caps[i]);
        }

        Vector2[] Apron(RoadJoint joint, Mouth mouth)
        {
            const int steps = 8;
            RoadLine main = network.lines[joint.main];
            RoadLine arm = network.lines[joint.arm];
            float reach = mouth.reach + 0.3f;
            float end = joint.atStart ? Mathf.Min(reach, arm.length) : Mathf.Max(0f, arm.length - reach);
            Vector2 tip = arm.PointAt(end, out _);
            Vector2 away = Away(arm, joint.atStart, reach);
            Vector2 across = Right(away) * (arm.WidthAt(end) * 0.5f);
            bool flip = Vector2.Dot(across, main.Direction(joint.along)) < 0f;
            float first = flip ? mouth.to : mouth.from;
            float last = flip ? mouth.from : mouth.to;
            Vector2 left = EdgeOf(main, first, joint.side, 0f);
            Vector2 right = EdgeOf(main, last, joint.side, 0f);
            Vector2 leftKnee = Knee(left, main.Direction(Wrap(main, first)), tip - across, away);
            Vector2 rightKnee = Knee(right, main.Direction(Wrap(main, last)), tip + across, away);
            var shape = new Vector2[steps * 2 + 2];
            for (int k = 0; k <= steps; k++)
            {
                shape[k] = Bend(left, leftKnee, tip - across, k / (float)steps);
                shape[shape.Length - 1 - k] = Bend(right, rightKnee, tip + across, k / (float)steps);
            }
            return shape;
        }

        bool Asphalted(Vector2 point)
        {
            if (network.Edge(point.x, point.y) < -0.04f) return true;
            for (int i = 0; i < aprons.Length; i++)
            {
                Vector2[] shape = aprons[i];
                if ((shape[0] - point).sqrMagnitude > 1600f) continue;
                bool inside = false;
                for (int k = 0, last = shape.Length - 1; k < shape.Length; last = k++)
                {
                    if (shape[k].y > point.y != shape[last].y > point.y && point.x < (shape[last].x - shape[k].x) * (point.y - shape[k].y) / (shape[last].y - shape[k].y) + shape[k].x) inside = !inside;
                }
                if (inside) return true;
            }
            return false;
        }

        Vector3 Under(Vector2 point, float raise) => On(point, Asphalted(point) ? Mathf.Min(raise, buried) : raise);

        Tone ToneFor(RoadClass kind)
        {
            switch (biome)
            {
                case Biome.Desert: return new Tone { surface = Swatch.Clay, worn = Swatch.SandstoneDark, verge = Swatch.DesertSandDark, edge = Swatch.DesertSandDark, line = Swatch.Clay, border = Swatch.Sandstone };
                case Biome.Cavern: return new Tone { surface = Swatch.CastleStoneDark, worn = Swatch.CavernRockLight, verge = Swatch.CavernRock, edge = Swatch.CastleStone, line = Swatch.CastleStoneDark, border = Swatch.CastleStone };
                case Biome.Tundra: return new Tone { surface = Swatch.Asphalt, worn = Swatch.MetalDark, verge = Swatch.Gravel, edge = Swatch.SnowMid, line = Swatch.ClothYellow, border = Swatch.ClothWhite };
                default: return new Tone { surface = Swatch.Asphalt, worn = Swatch.MetalDark, verge = Swatch.Gravel, edge = Swatch.Dirt, line = Swatch.ClothYellow, border = Swatch.ClothWhite };
            }
        }

        Mouth Measure(RoadJoint joint)
        {
            RoadLine main = network.lines[joint.main];
            RoadLine arm = network.lines[joint.arm];
            float hm = main.WidthAt(joint.along) * 0.5f;
            float ha = ArmWidth(arm, joint.atStart, hm + 5f) * 0.5f;
            Vector2 t = main.Direction(joint.along);
            Vector2 m = Right(t) * joint.side;
            Vector2 u = Away(arm, joint.atStart, hm + 1f);
            Vector2 v = Right(u);
            float um = Mathf.Max(0.45f, Vector2.Dot(u, m));
            float radius = Flare(main.kind, arm.kind);
            float low = float.MaxValue;
            float high = float.MinValue;
            float reach = 0f;
            for (int e = -1; e <= 1; e += 2)
            {
                float x = (hm - e * ha * Vector2.Dot(v, m)) / um;
                float y = e * ha * Vector2.Dot(v, t) + x * Vector2.Dot(u, t);
                y += Mathf.Sign(e * Vector2.Dot(v, t)) * radius;
                low = Mathf.Min(low, y);
                high = Mathf.Max(high, y);
                reach = Mathf.Max(reach, x);
            }
            reach = Mathf.Min(reach + radius, arm.length * 0.48f);
            float from = joint.along + low;
            float to = joint.along + high;
            if (!main.closed)
            {
                from = Mathf.Max(0.1f, from);
                to = Mathf.Min(main.length - 0.1f, to);
            }
            return new Mouth { built = true, from = from, to = to, reach = reach, side = joint.side };
        }

        static float ArmWidth(RoadLine arm, bool atStart, float s) => arm.WidthAt(atStart ? Mathf.Min(s, arm.length) : Mathf.Max(0f, arm.length - s));

        static Vector2 Away(RoadLine arm, bool atStart, float s) => atStart ? arm.Direction(Mathf.Min(s, arm.length)) : -arm.Direction(Mathf.Max(0f, arm.length - s));

        static float Wrap(RoadLine line, float s) => line.closed ? Mathf.Repeat(s, line.length) : Mathf.Clamp(s, 0f, line.length);

        bool Open(RoadLine line, float s, float side)
        {
            for (int j = 0; j < line.joints.Count; j++)
            {
                Mouth mouth = mouths[line.joints[j]];
                if (mouth.side != side) continue;
                if (s > mouth.from - 0.01f && s < mouth.to + 0.01f) return true;
                if (line.closed && (s + line.length < mouth.to + 0.01f || s - line.length > mouth.from - 0.01f)) return true;
            }
            return false;
        }

        void Rows(RoadLine line)
        {
            float from = 0f;
            float to = line.length;
            for (int j = 0; j < network.joints.Count; j++)
            {
                if (network.joints[j].arm != line.index) continue;
                if (network.joints[j].atStart) from = mouths[j].reach;
                else to = line.length - mouths[j].reach;
            }
            stations.Clear();
            float spacing = line.kind == RoadClass.Track ? 2f : 1.5f;
            int count = Mathf.Max(2, Mathf.RoundToInt((to - from) / spacing));
            for (int k = 0; k <= count; k++) stations.Add(Mathf.Lerp(from, to, k / (float)count));
            for (int j = 0; j < line.joints.Count; j++)
            {
                Snap(Wrap(line, mouths[line.joints[j]].from));
                Snap(Wrap(line, mouths[line.joints[j]].to));
            }
            centers.Clear();
            rights.Clear();
            halves.Clear();
            lifts.Clear();
            bool track = line.kind == RoadClass.Track;
            for (int k = 0; k < stations.Count; k++)
            {
                float s = stations[k];
                centers.Add(line.PointAt(s, out Vector2 tangent));
                rights.Add(Right(tangent));
                float half = line.WidthAt(s) * 0.5f;
                if (line.startTip == RoadTip.Yard && s < 3.2f) half *= Mathf.Sqrt(Mathf.Max(0.02f, 1f - Mathf.Pow(1f - s / 3.2f, 2f)));
                if (track) half *= 0.95f + 0.13f * Hash(line.index, k, 11);
                halves.Add(half);
                float raise = track ? 0.045f : lift;
                if (line.startTip == RoadTip.Slab || line.startTip == RoadTip.Pumps) raise = Mathf.Lerp(slabLift, raise, TerrainShape.SmoothStep01(s / 9f));
                if (line.endTip == RoadTip.Slab || line.endTip == RoadTip.Pumps) raise = Mathf.Lerp(slabLift, raise, TerrainShape.SmoothStep01((line.length - s) / 9f));
                lifts.Add(raise);
            }
        }

        void Snap(float s)
        {
            int best = -1;
            float distance = 0.8f;
            for (int k = 1; k < stations.Count - 1; k++)
            {
                float gap = Mathf.Abs(stations[k] - s);
                if (gap >= distance) continue;
                distance = gap;
                best = k;
            }
            if (best >= 0) stations[best] = s;
        }

        void Line(RoadLine line)
        {
            if (line.points.Length < 2 || line.length < 1f) return;
            Rows(line);
            if (line.kind == RoadClass.Track) Track(line);
            else Paved(line);
        }

        void Paved(RoadLine line)
        {
            Tone tone = ToneFor(line.kind);
            int rows = stations.Count;
            bool marked = line.kind == RoadClass.Highway;
            bool earth = biome.Earthen();
            for (int k = 0; k + 1 < rows; k++)
            {
                float s = (stations[k] + stations[k + 1]) * 0.5f;
                bool openRight = Open(line, s, 1f);
                bool openLeft = Open(line, s, -1f);
                bool drawn = marked && !earth && s > (Gated(line, true) ? 1.2f : line.startTip == RoadTip.Flush ? 2.5f : 11f) && line.length - s > (Gated(line, false) ? 1.2f : line.endTip == RoadTip.Flush ? 2.5f : 9f);
                float bold0 = Bold(line, stations[k]);
                float bold1 = Bold(line, stations[k + 1]);
                float half0 = halves[k];
                float half1 = halves[k + 1];
                for (int side = -1; side <= 1; side += 2)
                {
                    bool open = side > 0 ? openRight : openLeft;
                    bool covered = !open && Covered(line, (centers[k] + centers[k + 1]) * 0.5f + rights[k] * (side * (half0 - 0.25f)), 0.1f);
                    if (earth)
                    {
                        float wear0 = marked ? Wear(line, stations[k]) : 0f;
                        float wear1 = marked ? Wear(line, stations[k + 1]) : 0f;
                        float in0 = half0 * Mathf.Lerp(0.47f, 0.36f, wear0);
                        float in1 = half1 * Mathf.Lerp(0.47f, 0.36f, wear1);
                        float out0 = half0 * Mathf.Lerp(0.47f, 0.58f, wear0);
                        float out1 = half1 * Mathf.Lerp(0.47f, 0.58f, wear1);
                        Band(k, 0f, 0f, in0, in1, side, tone.surface);
                        Band(k, in0, in1, out0, out1, side, tone.worn);
                        Band(k, out0, out1, half0 - 0.55f, half1 - 0.55f, side, tone.surface);
                        Band(k, half0 - 0.55f, half1 - 0.55f, half0, half1, side, open || covered ? tone.surface : tone.edge);
                    }
                    else
                    {
                        float near0 = half0 - Mathf.Lerp(0.1f, 0.38f, bold0);
                        float near1 = half1 - Mathf.Lerp(0.1f, 0.38f, bold1);
                        Band(k, 0.09f, 0.09f, near0 - 0.08f * bold0, near1 - 0.08f * bold1, side, tone.surface);
                        Band(k, near0 - 0.08f * bold0, near1 - 0.08f * bold1, near0 + 0.08f * bold0, near1 + 0.08f * bold1, side, drawn && !covered && (!open || k % 2 == 0) ? tone.border : tone.surface);
                        Band(k, near0 + 0.08f * bold0, near1 + 0.08f * bold1, half0, half1, side, tone.surface);
                    }
                    if (!open && !covered) Verge(line, k, side, tone);
                    if (!open && !covered && biome == Biome.Tundra && line.site < 0) Bank(line, k, side);
                }
                if (!earth)
                {
                    bool crossing = openLeft || openRight;
                    Swatch middle = drawn && !crossing && k % 5 < 2 && bold0 > 0.75f && bold1 > 0.75f ? tone.line : tone.surface;
                    Band(k, -0.09f, -0.09f, 0.09f, 0.09f, 1, middle);
                }
                Solid(On(centers[k] - rights[k] * half0, lifts[k]), On(centers[k] + rights[k] * half0, lifts[k]), On(centers[k + 1] - rights[k + 1] * half1, lifts[k + 1]), On(centers[k + 1] + rights[k + 1] * half1, lifts[k + 1]));
            }
            Finish(line, tone);
        }

        void Verge(RoadLine line, int k, int side, Tone tone)
        {
            float half0 = halves[k];
            float half1 = halves[k + 1];
            Vector3 a0 = On(centers[k] + rights[k] * (side * half0), lifts[k]);
            Vector3 a1 = On(centers[k + 1] + rights[k + 1] * (side * half1), lifts[k + 1]);
            Vector3 b0 = Under(centers[k] + rights[k] * (side * (half0 + 0.55f)), lifts[k] * 0.45f);
            Vector3 b1 = Under(centers[k + 1] + rights[k + 1] * (side * (half1 + 0.55f)), lifts[k + 1] * 0.45f);
            Vector3 c0 = Under(centers[k] + rights[k] * (side * (half0 + skirt)), -0.09f);
            Vector3 c1 = Under(centers[k + 1] + rights[k + 1] * (side * (half1 + skirt)), -0.09f);
            Quad(a0, b0, a1, b1, tone.verge);
            Quad(b0, c0, b1, c1, tone.edge);
            if (side > 0) Solid(a0, c0, a1, c1);
            else Solid(c0, a0, c1, a1);
        }

        bool Covered(RoadLine line, Vector2 point, float margin)
        {
            float edge = network.Edge(point.x, point.y, out RoadLine other, out _);
            return other != null && other != line && edge < margin;
        }

        float BankHeight(RoadLine line, float s, int side)
        {
            float x = s / 7f + line.index * 17.3f + side * 5.1f;
            int cell = Mathf.FloorToInt(x);
            float wave = Mathf.Lerp(Hash(cell, side, 41), Hash(cell + 1, side, 41), TerrainShape.SmoothStep01(x - cell));
            float height = Mathf.Max(0f, wave - 0.24f) * 0.62f;
            float ends = Mathf.Clamp01((Mathf.Min(s, line.length - s) - 9f) / 6f);
            for (int j = 0; j < line.joints.Count; j++)
            {
                Mouth mouth = mouths[line.joints[j]];
                if (mouth.side != side) continue;
                float gap = s < mouth.from ? mouth.from - s : s - mouth.to;
                ends = Mathf.Min(ends, Mathf.Clamp01((gap - 1f) / 5f));
            }
            return height * ends;
        }

        void Bank(RoadLine line, int k, int side)
        {
            float h0 = BankHeight(line, stations[k], side);
            float h1 = BankHeight(line, stations[k + 1], side);
            if (h0 < 0.02f && h1 < 0.02f) return;
            if (Covered(line, centers[k] + rights[k] * (side * (halves[k] + 1.7f)), 1.2f) || Covered(line, centers[k + 1] + rights[k + 1] * (side * (halves[k + 1] + 1.7f)), 1.2f)) return;
            Vector2 n0 = rights[k] * side;
            Vector2 n1 = rights[k + 1] * side;
            Vector3 a0 = On(centers[k] + n0 * (halves[k] + 0.62f), -0.02f);
            Vector3 a1 = On(centers[k + 1] + n1 * (halves[k + 1] + 0.62f), -0.02f);
            Vector3 b0 = On(centers[k] + n0 * (halves[k] + 1.05f + h0 * 0.6f), h0);
            Vector3 b1 = On(centers[k + 1] + n1 * (halves[k + 1] + 1.05f + h1 * 0.6f), h1);
            Vector3 c0 = On(centers[k] + n0 * (halves[k] + 1.5f + h0 * 1.2f), h0 * 0.82f);
            Vector3 c1 = On(centers[k + 1] + n1 * (halves[k + 1] + 1.5f + h1 * 1.2f), h1 * 0.82f);
            Vector3 d0 = On(centers[k] + n0 * (halves[k] + 2f + h0 * 2.6f), -0.1f);
            Vector3 d1 = On(centers[k + 1] + n1 * (halves[k + 1] + 2f + h1 * 2.6f), -0.1f);
            Quad(a0, b0, a1, b1, Swatch.SnowShadow);
            Quad(b0, c0, b1, c1, Swatch.Snow);
            Quad(c0, d0, c1, d1, Swatch.SnowMid);
        }

        bool Gated(RoadLine line, bool start) => pieced && line.site < 0 && (start ? line.startSite >= 0 && line.startTip == RoadTip.Flush : line.endSite >= 0 && line.endTip == RoadTip.Flush);

        float Bold(RoadLine line, float s)
        {
            float gap = Mathf.Min(Gated(line, true) ? s : 99f, Gated(line, false) ? line.length - s : 99f);
            return TerrainShape.SmoothStep01(Mathf.Clamp01((gap - 1.2f) / 5f));
        }

        void Sill(RoadLine line, bool start)
        {
            float outer = start ? 0f : line.length;
            float inner = start ? sillDeep : line.length - sillDeep;
            Vector2 a = line.PointAt(outer, out Vector2 tangent);
            Vector2 b = line.PointAt(inner, out Vector2 other);
            Vector2 across = Right(tangent);
            Vector2 beyond = Right(other);
            float half0 = line.WidthAt(outer) * 0.5f;
            float half1 = line.WidthAt(inner) * 0.5f;
            int count = Mathf.Max(3, Mathf.RoundToInt(half0 * 2f / 0.62f));
            Quad(On(a - across * half0, lift + 0.006f), On(a + across * half0, lift + 0.006f), On(b - beyond * half1, lift + 0.006f), On(b + beyond * half1, lift + 0.006f), Swatch.StoneBlockDark);
            for (int i = 0; i < count; i++)
            {
                float u0 = Mathf.Lerp(-1f, 1f, (i + 0.03f) / count);
                float u1 = Mathf.Lerp(-1f, 1f, (i + 0.97f) / count);
                Swatch stone = Hash(line.index, i, 53) < 0.34f ? Swatch.CastleStone : Hash(line.index, i, 59) < 0.5f ? Swatch.CastleStoneLight : Swatch.StoneDust;
                Vector2 step = (b - a) * 0.05f;
                Quad(On(a + step + across * (half0 * u0), lift + 0.018f), On(a + step + across * (half0 * u1), lift + 0.018f), On(b - step + beyond * (half1 * u0), lift + 0.018f), On(b - step + beyond * (half1 * u1), lift + 0.018f), stone);
            }
        }

        void Finish(RoadLine line, Tone tone)
        {
            if (!biome.Earthen() && Gated(line, true)) Sill(line, true);
            if (!biome.Earthen() && Gated(line, false)) Sill(line, false);
            if (line.startTip == RoadTip.Compound || line.startTip == RoadTip.Yard) Lip(0, -1f, tone.verge);
            if (line.endTip == RoadTip.Compound || line.endTip == RoadTip.Yard) Lip(stations.Count - 1, 1f, tone.verge);
        }

        void Lip(int row, float direction, Swatch swatch)
        {
            Vector2 forward = new Vector2(-rights[row].y, rights[row].x) * direction;
            Vector2 left = centers[row] - rights[row] * halves[row];
            Vector2 right = centers[row] + rights[row] * halves[row];
            Vector3 a = On(left, lifts[row]);
            Vector3 b = On(right, lifts[row]);
            Vector3 c = On(left + forward * 0.7f - rights[row] * 0.3f, -0.08f);
            Vector3 d = On(right + forward * 0.7f + rights[row] * 0.3f, -0.08f);
            Quad(a, b, c, d, swatch);
            Solid(a, b, c, d);
        }

        void Track(RoadLine line)
        {
            Swatch side;
            Swatch rut;
            Swatch crown;
            Swatch rim;
            switch (biome)
            {
                case Biome.Tundra:
                    side = Swatch.Gravel;
                    rut = Swatch.Mud;
                    crown = Swatch.SnowMid;
                    rim = Swatch.SnowMid;
                    break;
                case Biome.Desert:
                    side = Swatch.DesertSandDark;
                    rut = Swatch.Clay;
                    crown = Swatch.DesertSandDark;
                    rim = Swatch.DuneShadow;
                    break;
                case Biome.Cavern:
                    side = Swatch.CavernRock;
                    rut = Swatch.CavernRockDark;
                    crown = Swatch.CavernMossDark;
                    rim = Swatch.CavernRock;
                    break;
                default:
                    side = Swatch.Dirt;
                    rut = Swatch.WoodDark;
                    crown = Swatch.GrassDark;
                    rim = Swatch.Dirt;
                    break;
            }
            int rows = stations.Count;
            bool Bald(int k)
            {
                float s = (stations[Mathf.Clamp(k, 0, rows - 2)] + stations[Mathf.Clamp(k, 0, rows - 2) + 1]) * 0.5f;
                return k < 0 || k > rows - 2 || Open(line, s, 1f) || Open(line, s, -1f) || s < 5f || line.length - s < 7f || Hash(line.index, k / 4, 31) < 0.14f;
            }
            float Tuft(int k) => Bald(k) || Bald(k - 1) ? 0.03f : (Bald(k + 1) || Bald(k - 2) ? 0.6f : 1f) * (0.2f + 0.22f * Hash(line.index, k, 23));
            for (int k = 0; k + 1 < rows; k++)
            {
                float s = (stations[k] + stations[k + 1]) * 0.5f;
                float grass0 = Tuft(k);
                float grass1 = Tuft(k + 1);
                float rut0 = line.closed ? 1f : Mathf.Clamp01(Mathf.Min(stations[k] - stations[0], stations[rows - 1] - stations[k]) / 5f);
                float rut1 = line.closed ? 1f : Mathf.Clamp01(Mathf.Min(stations[k + 1] - stations[0], stations[rows - 1] - stations[k + 1]) / 5f);
                bool junction = Bald(k);
                for (int lane = -1; lane <= 1; lane += 2)
                {
                    float half0 = halves[k];
                    float half1 = halves[k + 1];
                    float inner0 = Mathf.Min(Mathf.Lerp(0.85f, 0.58f, rut0), half0);
                    float inner1 = Mathf.Min(Mathf.Lerp(0.85f, 0.58f, rut1), half1);
                    float outer0 = Mathf.Min(Mathf.Lerp(0.85f, 1.12f, rut0), half0);
                    float outer1 = Mathf.Min(Mathf.Lerp(0.85f, 1.12f, rut1), half1);
                    Band(k, 0f, 0f, grass0, grass1, lane, junction ? side : crown);
                    Band(k, grass0, grass1, inner0, inner1, lane, side);
                    Band(k, inner0, inner1, outer0, outer1, lane, rut);
                    Band(k, outer0, outer1, half0, half1, lane, side);
                    if (Open(line, s, lane)) continue;
                    Vector3 a0 = On(centers[k] + rights[k] * (lane * half0), lifts[k]);
                    Vector3 a1 = On(centers[k + 1] + rights[k + 1] * (lane * half1), lifts[k + 1]);
                    Vector3 c0 = Under(centers[k] + rights[k] * (lane * (half0 + 0.8f)), -0.08f);
                    Vector3 c1 = Under(centers[k + 1] + rights[k + 1] * (lane * (half1 + 0.8f)), -0.08f);
                    Quad(a0, c0, a1, c1, rim);
                    if (lane > 0) Solid(a0, c0, a1, c1);
                    else Solid(c0, a0, c1, a1);
                }
                Solid(On(centers[k] - rights[k] * halves[k], lifts[k]), On(centers[k] + rights[k] * halves[k], lifts[k]), On(centers[k + 1] - rights[k + 1] * halves[k + 1], lifts[k + 1]), On(centers[k + 1] + rights[k + 1] * halves[k + 1], lifts[k + 1]));
            }
        }

        void Join(RoadJoint joint, Mouth mouth)
        {
            RoadLine main = network.lines[joint.main];
            RoadLine arm = network.lines[joint.arm];
            bool earth = biome.Earthen() || main.kind == RoadClass.Track;
            Tone tone = ToneFor(main.kind);
            Swatch surface = main.kind == RoadClass.Track ? biome == Biome.Tundra ? Swatch.Gravel : biome == Biome.Desert ? Swatch.DesertSandDark : biome == Biome.Cavern ? Swatch.CavernRock : Swatch.Dirt : tone.surface;
            Swatch rim = biome == Biome.Tundra ? Swatch.SnowMid : biome == Biome.Desert ? Swatch.DuneShadow : biome == Biome.Cavern ? Swatch.CavernRock : Swatch.Dirt;
            Swatch verge = main.kind == RoadClass.Track ? rim : tone.verge;
            Swatch edge = main.kind == RoadClass.Track ? rim : tone.edge;
            float raise = main.kind == RoadClass.Track ? 0.045f : lift;
            float reach = mouth.reach + 0.3f;
            float end = joint.atStart ? Mathf.Min(reach, arm.length) : Mathf.Max(0f, arm.length - reach);
            Vector2 tip = arm.PointAt(end, out _);
            Vector2 away = Away(arm, joint.atStart, reach);
            Vector2 across = Right(away);
            float half = arm.WidthAt(end) * 0.5f;
            Vector2 mainDirection = main.Direction(joint.along);
            bool flip = Vector2.Dot(across, mainDirection) < 0f;
            float first = flip ? mouth.to : mouth.from;
            float last = flip ? mouth.from : mouth.to;
            Vector2 leftEnd = tip - across * half;
            Vector2 rightEnd = tip + across * half;
            const int steps = 12;
            const int columns = 9;
            bool rimmed = biome.Earthen() && main.kind != RoadClass.Track;
            bool patched = (main.kind == RoadClass.Track) != (arm.kind == RoadClass.Track);
            var grid = new Vector3[steps + 1, columns + 1];
            Vector2 leftStart = EdgeOf(main, first, joint.side, 0f);
            Vector2 rightStart = EdgeOf(main, last, joint.side, 0f);
            Vector2 leftKnee = Knee(leftStart, main.Direction(Wrap(main, first)), leftEnd, away);
            Vector2 rightKnee = Knee(rightStart, main.Direction(Wrap(main, last)), rightEnd, away);
            for (int j = 0; j <= steps; j++)
            {
                float t = j / (float)steps;
                Vector2 left = Bend(leftStart, leftKnee, leftEnd, t);
                Vector2 right = Bend(rightStart, rightKnee, rightEnd, t);
                for (int c = 0; c <= columns; c++)
                {
                    float x = c / (float)columns;
                    Vector2 point = Vector2.Lerp(left, right, x);
                    Vector2 onMain = EdgeOf(main, Mathf.Lerp(first, last, x), joint.side, j == 0 ? -0.3f : 0f);
                    point += (onMain - Vector2.Lerp(leftStart, rightStart, x)) * (1f - t) * (1f - t);
                    float tuck = j == 0 ? -0.006f : j == steps && patched ? -0.035f : 0f;
                    grid[j, c] = On(point, Mathf.Lerp(raise, arm.kind == RoadClass.Track ? 0.05f : lift, t) + tuck);
                }
            }
            for (int j = 0; j < steps; j++)
            {
                for (int c = 0; c < columns; c++)
                {
                    Quad(grid[j, c], grid[j, c + 1], grid[j + 1, c], grid[j + 1, c + 1], surface);
                    Solid(grid[j, c], grid[j, c + 1], grid[j + 1, c], grid[j + 1, c + 1]);
                }
            }
            for (int side = -1; side <= 1; side += 2)
            {
                Vector2 start = side < 0 ? leftStart : rightStart;
                Vector2 knee = side < 0 ? leftKnee : rightKnee;
                Vector2 finish = side < 0 ? leftEnd : rightEnd;
                Vector2 mainOut = Right(main.Direction(Wrap(main, side < 0 ? first : last))) * joint.side;
                for (int j = 0; j < steps; j++)
                {
                    float t0 = j / (float)steps;
                    float t1 = (j + 1) / (float)steps;
                    Vector2 p0 = Bend(start, knee, finish, t0);
                    Vector2 p1 = Bend(start, knee, finish, t1);
                    Vector2 out0 = Vector2.Lerp(mainOut, across * side, t0).normalized;
                    Vector2 out1 = Vector2.Lerp(mainOut, across * side, t1).normalized;
                    Vector3 a0 = On(p0, rimmed ? raise + Overlay(t0) : raise);
                    Vector3 a1 = On(p1, rimmed ? raise + Overlay(t1) : raise);
                    Vector3 b0 = Under(p0 + out0 * 0.55f, raise * 0.45f);
                    Vector3 b1 = Under(p1 + out1 * 0.55f, raise * 0.45f);
                    Vector3 c0 = Under(p0 + out0 * skirt, -0.09f);
                    Vector3 c1 = Under(p1 + out1 * skirt, -0.09f);
                    Quad(a0, b0, a1, b1, verge);
                    Quad(b0, c0, b1, c1, edge);
                    Solid(a0, c0, a1, c1);
                }
            }
            if (rimmed)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector2 start = side < 0 ? leftStart : rightStart;
                    Vector2 knee = side < 0 ? leftKnee : rightKnee;
                    Vector2 finish = side < 0 ? leftEnd : rightEnd;
                    Vector2 mainOut = Right(main.Direction(Wrap(main, side < 0 ? first : last))) * joint.side;
                    for (int j = 0; j < steps; j++)
                    {
                        float t0 = j / (float)steps;
                        float t1 = (j + 1) / (float)steps;
                        Vector2 p0 = Bend(start, knee, finish, t0);
                        Vector2 p1 = Bend(start, knee, finish, t1);
                        Vector2 out0 = Vector2.Lerp(mainOut, across * side, t0).normalized;
                        Vector2 out1 = Vector2.Lerp(mainOut, across * side, t1).normalized;
                        float wide0 = arm.kind == RoadClass.Track ? 0.55f * (1f - t0) : 0.55f;
                        float wide1 = arm.kind == RoadClass.Track ? 0.55f * (1f - t1) : 0.55f;
                        float over0 = raise + Overlay(t0);
                        float over1 = raise + Overlay(t1);
                        Quad(On(p0, over0), On(p0 - out0 * wide0, over0), On(p1, over1), On(p1 - out1 * wide1, over1), tone.edge);
                    }
                }
            }
            if (earth || arm.kind != RoadClass.Highway || main.kind != RoadClass.Highway) return;
            for (int side = -1; side <= 1; side += 2)
            {
                Vector2 start = side < 0 ? leftStart : rightStart;
                Vector2 knee = side < 0 ? leftKnee : rightKnee;
                Vector2 finish = side < 0 ? leftEnd : rightEnd;
                Vector2 mainOut = Right(main.Direction(Wrap(main, side < 0 ? first : last))) * joint.side;
                for (int j = 0; j < steps; j++)
                {
                    float t0 = j / (float)steps;
                    float t1 = (j + 1) / (float)steps;
                    Vector2 p0 = Bend(start, knee, finish, t0);
                    Vector2 p1 = Bend(start, knee, finish, t1);
                    Vector2 out0 = Vector2.Lerp(mainOut, across * side, t0).normalized;
                    Vector2 out1 = Vector2.Lerp(mainOut, across * side, t1).normalized;
                    float over0 = raise + Overlay(t0);
                    float over1 = raise + Overlay(t1);
                    Quad(On(p0 - out0 * 0.3f, over0), On(p0 - out0 * 0.46f, over0), On(p1 - out1 * 0.3f, over1), On(p1 - out1 * 0.46f, over1), tone.border);
                }
            }
            Vector2 bar = tip - away * 1.2f;
            Vector2 lane = -across;
            Quad(On(bar + lane * 0.25f, lift + 0.02f), On(bar + lane * (half - 0.6f), lift + 0.02f), On(bar + lane * 0.25f + away * 0.5f, lift + 0.02f), On(bar + lane * (half - 0.6f) + away * 0.5f, lift + 0.02f), tone.border);
        }

        static float Overlay(float t) => 0.006f + 0.026f * Mathf.Clamp01(Mathf.Min(t, 1f - t) * 8f);

        float Wear(RoadLine line, float s)
        {
            float gap = line.closed ? 6f : Mathf.Min(6f, Mathf.Min(s, line.length - s));
            for (int j = 0; j < network.joints.Count; j++)
            {
                if (network.joints[j].arm != line.index) continue;
                gap = Mathf.Min(gap, (network.joints[j].atStart ? s : line.length - s) - mouths[j].reach);
            }
            return Mathf.Clamp01(gap / 6f);
        }

        static Vector2 EdgeOf(RoadLine line, float s, int side, float extra)
        {
            float at = Wrap(line, s);
            Vector2 center = line.PointAt(at, out Vector2 tangent);
            return center + Right(tangent) * (side * (line.WidthAt(at) * 0.5f + extra));
        }

        static Vector2 Knee(Vector2 start, Vector2 along, Vector2 finish, Vector2 away)
        {
            float cross = along.x * away.y - along.y * away.x;
            if (Mathf.Abs(cross) < 0.2f) return (start + finish) * 0.5f;
            Vector2 gap = finish - start;
            float t = (gap.x * away.y - gap.y * away.x) / cross;
            Vector2 knee = start + along * t;
            return Vector2.Distance(knee, (start + finish) * 0.5f) > Vector2.Distance(start, finish) * 1.2f ? (start + finish) * 0.5f : knee;
        }

        static Vector2 Bend(Vector2 a, Vector2 b, Vector2 c, float t) => Vector2.Lerp(Vector2.Lerp(a, b, t), Vector2.Lerp(b, c, t), t);

        void Disc(RoadCap cap)
        {
            if (cap.radius <= 0f) return;
            Tone tone = ToneFor(RoadClass.Street);
            const int sides = 28;
            const int rings = 3;
            var center = On(cap.point, lift + 0.004f);
            for (int i = 0; i < sides; i++)
            {
                float a0 = i * Mathf.PI * 2f / sides;
                float a1 = (i + 1) * Mathf.PI * 2f / sides;
                var d0 = new Vector2(Mathf.Sin(a0), Mathf.Cos(a0));
                var d1 = new Vector2(Mathf.Sin(a1), Mathf.Cos(a1));
                Vector3 p0 = center;
                Vector3 p1 = center;
                for (int ring = 1; ring <= rings; ring++)
                {
                    float r = cap.radius * ring / rings;
                    Vector3 q0 = On(cap.point + d0 * r, lift + 0.004f);
                    Vector3 q1 = On(cap.point + d1 * r, lift + 0.004f);
                    if (ring == 1) Triangle(center, q0, q1, tone.surface);
                    else Quad(p0, q0, p1, q1, tone.surface);
                    if (ring == 1) SolidTriangle(center, q0, q1);
                    else Solid(p0, q0, p1, q1);
                    p0 = q0;
                    p1 = q1;
                }
                p0 -= Vector3.up * 0.02f;
                p1 -= Vector3.up * 0.02f;
                Vector3 b0 = Under(cap.point + d0 * (cap.radius + 0.55f), lift * 0.4f);
                Vector3 b1 = Under(cap.point + d1 * (cap.radius + 0.55f), lift * 0.4f);
                Vector3 c0 = Under(cap.point + d0 * (cap.radius + skirt), -0.09f);
                Vector3 c1 = Under(cap.point + d1 * (cap.radius + skirt), -0.09f);
                Quad(p0, b0, p1, b1, tone.verge);
                Quad(b0, c0, b1, c1, tone.edge);
                Solid(p0, c0, p1, c1);
            }
        }

        void Band(int k, float inner0, float inner1, float outer0, float outer1, int side, Swatch swatch)
        {
            if (outer0 - inner0 < 0.005f && outer1 - inner1 < 0.005f) return;
            Vector3 a = On(centers[k] + rights[k] * (side * inner0), lifts[k]);
            Vector3 b = On(centers[k] + rights[k] * (side * outer0), lifts[k]);
            Vector3 c = On(centers[k + 1] + rights[k + 1] * (side * inner1), lifts[k + 1]);
            Vector3 d = On(centers[k + 1] + rights[k + 1] * (side * outer1), lifts[k + 1]);
            Quad(a, b, c, d, swatch);
        }

        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Swatch swatch)
        {
            Vector3 normal = Vector3.Cross(c - a, b - a) + Vector3.Cross(d - c, b - d);
            bool turned = normal.y < 0f;
            normal = turned ? -normal.normalized : normal.normalized;
            Vector2 uv = Palette.Uv(swatch);
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            vertices.Add(d);
            for (int i = 0; i < 4; i++)
            {
                normals.Add(normal);
                uvs.Add(uv);
            }
            Face(indices, start, start + 2, start + 1, turned);
            Face(indices, start + 1, start + 2, start + 3, turned);
        }

        void Triangle(Vector3 a, Vector3 b, Vector3 c, Swatch swatch)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a);
            bool turned = normal.y < 0f;
            normal = turned ? -normal.normalized : normal.normalized;
            Vector2 uv = Palette.Uv(swatch);
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            for (int i = 0; i < 3; i++)
            {
                normals.Add(normal);
                uvs.Add(uv);
            }
            Face(indices, start, start + 1, start + 2, turned);
        }

        void Solid(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            bool turned = (Vector3.Cross(c - a, b - a) + Vector3.Cross(d - c, b - d)).y < 0f;
            int start = solidVertices.Count;
            solidVertices.Add(a);
            solidVertices.Add(b);
            solidVertices.Add(c);
            solidVertices.Add(d);
            Face(solidIndices, start, start + 2, start + 1, turned);
            Face(solidIndices, start + 1, start + 2, start + 3, turned);
        }

        void SolidTriangle(Vector3 a, Vector3 b, Vector3 c)
        {
            bool turned = Vector3.Cross(b - a, c - a).y < 0f;
            int start = solidVertices.Count;
            solidVertices.Add(a);
            solidVertices.Add(b);
            solidVertices.Add(c);
            Face(solidIndices, start, start + 1, start + 2, turned);
        }

        static void Face(List<int> list, int a, int b, int c, bool turned)
        {
            list.Add(a);
            list.Add(turned ? c : b);
            list.Add(turned ? b : c);
        }
    }
}
