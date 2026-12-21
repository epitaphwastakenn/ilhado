using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class TerrainShape
    {
        void SetupIsland(System.Random random)
        {
            coastVariation = 0.27f;
            cliffThreshold = 0.62f;
            cliffCoverage = 0.1f;
            shoreWidth = 80f;
            headlandHeight = 15f;
            beachHeight = 1.4f;
            seabedDepth = 1.2f;
            lowlandBase = 1.4f;
            lowlandRelief = 9f;
            lowlandRoll = 3.8f;
            hillHeight = 15f;
            hillThreshold = 0.58f;
            detailScale = 0.0068f;
            float theta = Range(random, 0f, Mathf.PI * 2f);
            float side = random.NextDouble() < 0.5 ? 1f : -1f;
            Vector2 volcano = Polar(theta, islandRadius * Range(random, 0.36f, 0.42f));
            float volcanoRadius = Range(random, 275f, 305f);
            massifs.Add(new Massif { center = volcano, radius = volcanoRadius, height = maxHeight * Range(random, 1.18f, 1.24f), exponent = 1.45f, crater = 0.13f, craterDepth = Range(random, 15f, 20f), gullies = 0.18f, phase = Range(random, 0f, 200f), volcano = true });
            float armA = theta + side * Range(random, 1.4f, 1.7f);
            AddRidge(random, Walk(random, volcano + Polar(armA, 90f), armA, Range(random, 430f, 500f), 5, 0.2f, side * 0.13f), maxHeight * Range(random, 0.7f, 0.8f), maxHeight * Range(random, 0.4f, 0.46f), 3, Range(random, 175f, 195f), 0.55f, 1.35f, 0f, 14f);
            float armB = theta - side * Range(random, 0.55f, 0.85f);
            AddRidge(random, Walk(random, volcano + Polar(armB, 80f), armB, Range(random, 250f, 310f), 4, 0.22f, 0f), maxHeight * Range(random, 0.55f, 0.64f), maxHeight * Range(random, 0.34f, 0.4f), 2, Range(random, 135f, 155f), 0.55f, 1.35f, 0f, 12f);
            float coastAngle = theta + Mathf.PI - side * Range(random, 0.95f, 1.3f);
            Vector2 coastCenter = Polar(coastAngle, islandRadius * Range(random, 0.56f, 0.64f));
            float coastHeading = coastAngle + Mathf.PI * 0.5f * side + Range(random, -0.3f, 0.3f);
            AddRidge(random, Walk(random, coastCenter - Polar(coastHeading, 150f), coastHeading, Range(random, 270f, 330f), 4, 0.25f, 0f), maxHeight * Range(random, 0.5f, 0.58f), maxHeight * Range(random, 0.3f, 0.36f), 2, Range(random, 115f, 135f), 0.55f, 1.3f, 0f, 13f);
            int valleyCount = random.Next(2, 4);
            for (int i = 0; i < valleyCount; i++)
            {
                float angle = theta + side * Range(random, -0.35f, 0.15f) + (i - (valleyCount - 1) * 0.5f) * 0.8f;
                Vector2 head = volcano + Polar(angle, volcanoRadius * Range(random, 0.26f, 0.34f));
                AddValley(random, Walk(random, head, angle, ReachToCoast(head, angle), 5, 0.22f, 0f), Range(random, 20f, 28f), beachHeight + 0.5f, Range(random, 5f, 8f), Range(random, 34f, 44f));
            }
            Calibrate();
            float riverAngle = theta + Mathf.PI + Range(random, -0.8f, 0.8f);
            Vector2 riverHead = Polar(riverAngle + Range(random, -0.4f, 0.4f), islandRadius * Range(random, 0.18f, 0.3f));
            AddChannel(random, Walk(random, riverHead, riverAngle, ReachToCoast(riverHead, riverAngle), 6, 0.3f, 0f), ChannelKind.River, -1.9f, -1.9f, 1f, 4.5f, 28f, 1f, 1);
            AddPond(new TerrainPond { center = riverHead, radius = Range(random, 30f, 40f), level = seaLevel - 0.65f }, Sample(riverHead.x + 70f, riverHead.y));
            int lakeCount = random.Next(3, 5);
            for (int i = 0; i < lakeCount; i++) TryAddPond(random, Range(random, 22f, 38f), seaLevel - 0.65f, false, 12f, Vector2.zero, islandRadius * 0.75f, 2f, 12f);
            EnsurePond(random, false);
        }

        void SetupTundra(System.Random random)
        {
            coastVariation = 0.29f;
            cliffThreshold = 0.52f;
            cliffCoverage = 0.12f;
            shoreWidth = 60f;
            headlandHeight = 20f;
            beachHeight = 0.9f;
            seabedDepth = 1.6f;
            lowlandBase = 1.2f;
            lowlandRelief = 10f;
            hillHeight = 22f;
            hillThreshold = 0.55f;
            detailScale = 0.0078f;
            float theta = Range(random, 0f, Mathf.PI * 2f);
            var main = new List<Vector2>();
            float span = Range(random, 1.05f, 1.25f);
            for (int k = 0; k <= 5; k++) main.Add(Polar(theta - span + k * span * 0.4f, islandRadius * Range(random, 0.47f, 0.55f)));
            AddRidge(random, main, maxHeight * Range(random, 1.1f, 1.16f), maxHeight * Range(random, 0.56f, 0.64f), 4, Range(random, 185f, 205f), 0.7f, 1.45f, 0.25f, 16f);
            var second = new List<Vector2>();
            float secondSpan = Range(random, 0.6f, 0.8f);
            float secondAngle = theta + Mathf.PI + Range(random, -0.5f, 0.5f);
            for (int k = 0; k <= 3; k++) second.Add(Polar(secondAngle - secondSpan + k * secondSpan * 0.667f, islandRadius * Range(random, 0.45f, 0.53f)));
            AddRidge(random, second, maxHeight * Range(random, 0.84f, 0.94f), maxHeight * Range(random, 0.46f, 0.54f), 3, Range(random, 160f, 180f), 0.7f, 1.45f, 0.2f, 15f);
            Vector2 glacier = Polar(theta + Range(random, -0.4f, 0.4f), islandRadius * Range(random, 0.26f, 0.32f));
            var glacierPlateau = new Plateau { center = glacier, radius = Range(random, 90f, 115f), height = maxHeight * Range(random, 0.4f, 0.46f), cliffWidth = 19f, talus = 0.46f, talusWidth = 48f, outline = 0.26f, rampCos = 0.9f, rampLength = 170f, steps = 3, phase = Range(random, 0f, 200f), glacier = true };
            plateaus.Add(glacierPlateau);
            int fjordCount = random.Next(2, 4);
            for (int i = 0; i < fjordCount; i++)
            {
                float angle = theta + (i - (fjordCount - 1) * 0.5f) * Range(random, 0.55f, 0.7f) + Range(random, -0.15f, 0.15f);
                Vector2 head = Polar(angle, islandRadius * Range(random, 0.42f, 0.5f));
                float heading = angle + Range(random, -0.25f, 0.25f);
                AddChannel(random, Walk(random, head, heading, ReachToCoast(head, heading), 5, 0.2f, 0f), ChannelKind.Fjord, beachHeight + 0.8f, -5f, 0.16f, Range(random, 13f, 18f), Range(random, 62f, 78f), 2.1f, 1);
            }
            SetRamp(glacierPlateau, 230f, 0.045f);
            Calibrate();
            int lakeCount = random.Next(6, 9);
            for (int i = 0; i < lakeCount; i++) TryAddPond(random, Range(random, 20f, 40f), seaLevel, true, 8f, Vector2.zero, islandRadius * 0.78f, 2.5f, 75f);
            EnsurePond(random, true);
        }

        void SetupDesert(System.Random random)
        {
            coastVariation = 0.25f;
            cliffThreshold = 0.6f;
            cliffCoverage = 0.12f;
            shoreWidth = 70f;
            headlandHeight = 13f;
            beachHeight = 1.2f;
            seabedDepth = 1.2f;
            lowlandBase = 1.3f;
            lowlandRelief = 7f;
            hillHeight = 12f;
            hillThreshold = 0.6f;
            detailScale = 0.0072f;
            duneHeight = 8f;
            duneThreshold = 0.5f;
            float theta = Range(random, 0f, Mathf.PI * 2f);
            Vector2 rangeCenter = Polar(theta, islandRadius * Range(random, 0.44f, 0.52f));
            float rangeHeading = theta + Mathf.PI * 0.5f + Range(random, -0.3f, 0.3f);
            float rangeLength = Range(random, 400f, 480f);
            Vector2 rangeStart = rangeCenter - Polar(rangeHeading, rangeLength * 0.5f);
            AddRidge(random, Walk(random, rangeStart, rangeHeading, rangeLength, 5, 0.25f, 0f), maxHeight * Range(random, 1.06f, 1.14f), maxHeight * Range(random, 0.5f, 0.58f), 3, Range(random, 160f, 180f), 0.65f, 1.3f, 0.5f, 12f);
            float tableAngle = theta + Mathf.PI * 2f / 3f + Range(random, -0.3f, 0.3f);
            Vector2 table = Polar(tableAngle, islandRadius * Range(random, 0.42f, 0.5f));
            float tableRadius = Range(random, 150f, 180f);
            var tablePlateau = new Plateau { center = table, radius = tableRadius, height = Range(random, 30f, 38f), cliffWidth = 13f, talus = 0.38f, talusWidth = 34f, outline = 0.34f, rampCos = 0.93f, rampLength = 130f, steps = 2, phase = Range(random, 0f, 200f) };
            plateaus.Add(tablePlateau);
            int canyonCount = random.Next(2, 4);
            for (int i = 0; i < canyonCount; i++)
            {
                Vector2 head = table + Polar(Range(random, 0f, Mathf.PI * 2f), tableRadius * Range(random, 0.15f, 0.45f));
                float heading = tableAngle + (i - (canyonCount - 1) * 0.5f) * 0.6f + Range(random, -0.2f, 0.2f);
                AddChannel(random, Walk(random, head, heading, ReachToCoast(head, heading), 6, 0.3f, 0f), ChannelKind.Canyon, Range(random, 5f, 7f), beachHeight + 0.5f, 1f, Range(random, 9f, 13f), Range(random, 20f, 26f), 1f, 3);
            }
            int oasisValleys = random.Next(1, 3);
            for (int i = 0; i < oasisValleys; i++)
            {
                float angle = theta + Mathf.PI * 4f / 3f + Range(random, -1.2f, 1.2f);
                Vector2 head = Polar(angle, islandRadius * Range(random, 0.1f, 0.25f));
                AddValley(random, Walk(random, head, angle, ReachToCoast(head, angle), 5, 0.3f, 0f), Range(random, 5f, 7f), beachHeight + 0.6f, Range(random, 16f, 24f), Range(random, 45f, 60f));
            }
            SetRamp(tablePlateau, tableRadius + 110f, 0f);
            float mesaAngle = theta + Mathf.PI * 4f / 3f;
            var spots = new List<Vector2> { rangeCenter, table };
            int mesaCount = random.Next(4, 7);
            for (int i = 0; i < mesaCount; i++)
            {
                if (!TryPlace(random, spots, Polar(mesaAngle, islandRadius * 0.42f), islandRadius * 0.5f, 170f, out Vector2 center)) continue;
                float radius = Range(random, 40f, 88f);
                bool ramp = radius > 55f || random.NextDouble() < 0.5;
                float axis = Range(random, 0f, Mathf.PI);
                plateaus.Add(new Plateau { center = center, radius = radius, height = Range(random, 32f, 62f), cliffWidth = 13f, talus = 0.32f, talusWidth = 28f, outline = 0.24f, rampAngle = RampDirection(center, radius + 90f), rampCos = ramp ? 0.9f : -2f, rampLength = 115f, steps = random.Next(2, 4), phase = Range(random, 0f, 200f), elongation = Range(random, 0.1f, 0.32f), axisCos = Mathf.Cos(axis * 2f), axisSin = Mathf.Sin(axis * 2f) });
            }
            int butteCount = random.Next(4, 7);
            for (int i = 0; i < butteCount; i++)
            {
                if (!TryPlace(random, spots, Vector2.zero, islandRadius * 0.74f, 95f, out Vector2 center)) continue;
                plateaus.Add(new Plateau { center = center, radius = Range(random, 12f, 22f), height = Range(random, 26f, 46f), cliffWidth = 9f, talus = 0.38f, talusWidth = 18f, outline = 0.14f, steps = random.Next(1, 3), phase = Range(random, 0f, 200f) });
            }
            Calibrate();
            int oasisCount = random.Next(4, 7);
            for (int i = 0; i < oasisCount; i++) TryAddPond(random, Range(random, 15f, 28f), seaLevel - 1.6f, false, 11f, Vector2.zero, islandRadius * 0.75f, 2f, 11f);
            EnsurePond(random, false);
        }

        void Calibrate()
        {
            for (int pass = 0; pass < 3 && GentleShare() < gentleTarget; pass++)
            {
                hillHeight *= 0.6f;
                for (int r = 0; r < ridges.Count; r++)
                {
                    Ridge ridge = ridges[r];
                    for (int i = 0; i < ridge.width.Length; i++) ridge.width[i] *= 0.9f;
                    ridge.reach *= 0.9f;
                }
                for (int m = 0; m < massifs.Count; m++) massifs[m].radius *= 0.94f;
            }
        }

        float GentleShare()
        {
            float limit = Mathf.Tan(10.5f * Mathf.Deg2Rad) * 2.5f;
            int land = 0;
            int gentle = 0;
            for (float z = -islandRadius; z <= islandRadius; z += 20f)
            {
                for (float x = -islandRadius; x <= islandRadius; x += 20f)
                {
                    float height = Sample(x, z);
                    if (height <= seaLevel + 0.5f) continue;
                    land++;
                    float riseX = Sample(x + 2.5f, z) - height;
                    float riseZ = Sample(x, z + 2.5f) - height;
                    if (riseX * riseX + riseZ * riseZ < limit * limit) gentle++;
                }
            }
            return land > 0 ? gentle / (float)land : 1f;
        }

        void EnsurePond(System.Random random, bool frozen)
        {
            if (ponds.Count > 0) return;
            for (int k = 0; k < 6 && ponds.Count == 0; k++) TryAddPond(random, 18f, frozen ? seaLevel : seaLevel - 0.65f, frozen, 9f, Vector2.zero, islandRadius * 0.8f, 1f, frozen ? 90f : 16f);
            if (ponds.Count > 0) return;
            Vector2 center = Polar(Range(random, 0f, Mathf.PI * 2f), islandRadius * 0.3f);
            float level = frozen ? Sample(center.x, center.y) - 0.3f : seaLevel - 0.65f;
            AddPond(new TerrainPond { center = center, radius = 16f, level = level, frozen = frozen }, Sample(center.x, center.y));
        }

        bool TryPlace(System.Random random, List<Vector2> spots, Vector2 near, float spread, float spacing, out Vector2 point)
        {
            for (int attempt = 0; attempt < 60; attempt++)
            {
                Vector2 candidate = near + Polar(Range(random, 0f, Mathf.PI * 2f), spread * Mathf.Sqrt((float)random.NextDouble()));
                if (candidate.magnitude > islandRadius * 0.74f) continue;
                bool clear = true;
                for (int i = 0; i < spots.Count && clear; i++) clear = Vector2.Distance(spots[i], candidate) >= spacing;
                if (!clear) continue;
                spots.Add(candidate);
                point = candidate;
                return true;
            }
            point = Vector2.zero;
            return false;
        }

        float RampDirection(Vector2 center, float distance)
        {
            float best = Mathf.Atan2(-center.y, -center.x);
            float lowest = float.MaxValue;
            for (int k = 0; k < 16; k++)
            {
                float angle = k * Mathf.PI / 8f;
                Vector2 far = center + Polar(angle, distance);
                Vector2 middle = center + Polar(angle, distance * 0.55f);
                if (far.magnitude > islandRadius * 0.85f || InChannel(far) || InChannel(middle)) continue;
                float farHeight = Sample(far.x, far.y);
                float middleHeight = Sample(middle.x, middle.y);
                if (farHeight < seaLevel + 2f || middleHeight < seaLevel + 2f) continue;
                float score = farHeight + middleHeight * 0.5f + far.magnitude * 0.02f;
                if (score >= lowest) continue;
                lowest = score;
                best = angle;
            }
            return best;
        }

        void SetRamp(Plateau plateau, float distance, float tilt)
        {
            plateau.rampAngle = RampDirection(plateau.center, distance);
            plateau.tiltX = Mathf.Cos(plateau.rampAngle) * -tilt;
            plateau.tiltZ = Mathf.Sin(plateau.rampAngle) * -tilt;
        }

        bool InChannel(Vector2 point)
        {
            for (int i = 0; i < channels.Count; i++)
            {
                if (ChannelDepthMask(channels[i], point.x, point.y) > 0.05f) return true;
            }
            return false;
        }

        float ReachToCoast(Vector2 start, float heading)
        {
            Vector2 direction = Polar(heading, 1f);
            for (float distance = 20f; distance < islandRadius * 2.2f; distance += 10f)
            {
                Vector2 point = start + direction * distance;
                float radius = point.magnitude;
                if (radius < 0.001f) continue;
                if (radius > CoastRadius(point.x / radius, point.y / radius) + 70f) return distance;
            }
            return islandRadius;
        }

        static List<Vector2> Walk(System.Random random, Vector2 start, float heading, float length, int segments, float turn, float bias)
        {
            var points = new List<Vector2> { start };
            Vector2 position = start;
            float angle = heading;
            float step = length / Mathf.Max(1, segments);
            for (int i = 0; i < segments; i++)
            {
                angle += bias + Range(random, -turn, turn);
                position += Polar(angle, step);
                points.Add(position);
            }
            return points;
        }

        void AddRidge(System.Random random, List<Vector2> controls, float peak, float pass, int peaks, float width, float detail, float profile, float bands, float bandStep)
        {
            var spine = new Spine(controls, 12f);
            int count = spine.points.Length;
            var crest = new float[count];
            var widths = new float[count];
            var peakAt = new float[peaks];
            var peakHeight = new float[peaks];
            int main = random.Next(peaks);
            for (int k = 0; k < peaks; k++)
            {
                peakAt[k] = (k + 0.5f + Range(random, -0.25f, 0.25f)) / peaks;
                peakHeight[k] = k == main ? peak : Range(random, Mathf.Lerp(pass, peak, 0.5f), peak * 0.94f);
            }
            float spread = 0.5f / peaks;
            float phase = Range(random, 0f, 100f);
            float reach = 0f;
            for (int i = 0; i < count; i++)
            {
                float f = spine.along[i] / spine.length;
                float height = pass;
                for (int k = 0; k < peaks; k++)
                {
                    float d = (f - peakAt[k]) / spread;
                    height = Mathf.Max(height, peakHeight[k] * Mathf.Exp(-d * d));
                }
                height *= 0.92f + 0.16f * noise.Sample01(phase + spine.along[i] * 0.012f, phase);
                float end = SmoothStep01(Mathf.Min(f, 1f - f) / 0.24f);
                crest[i] = height * end;
                widths[i] = width * (0.6f + 0.4f * Mathf.Sqrt(Mathf.Clamp01(crest[i] / peak))) * (0.9f + 0.2f * noise.Sample01(phase + 9f + spine.along[i] * 0.01f, phase + 5f));
                reach = Mathf.Max(reach, widths[i]);
            }
            ridges.Add(new Ridge { spine = spine, crest = crest, width = widths, reach = reach + 1f, detail = detail, profile = profile, bands = bands, bandStep = bandStep });
        }

        void AddChannel(System.Random random, List<Vector2> controls, ChannelKind kind, float headFloor, float mouthFloor, float headShare, float floorWidth, float wallWidth, float wallPower, int steps)
        {
            var spine = new Spine(controls, 10f);
            var floor = new float[spine.points.Length];
            for (int i = 0; i < floor.Length; i++)
            {
                float f = spine.along[i] / spine.length;
                floor[i] = Mathf.Lerp(headFloor, mouthFloor, headShare >= 0.999f ? f : SmoothStep01(f / Mathf.Max(0.01f, headShare)));
            }
            channels.Add(new Channel { spine = spine, floor = floor, floorWidth = floorWidth, wallWidth = wallWidth, wallPower = wallPower, reach = floorWidth * 1.25f + wallWidth, phase = Range(random, 0f, 100f), steps = steps, kind = kind });
        }

        void AddValley(System.Random random, List<Vector2> controls, float depth, float floorMin, float floorWidth, float wallWidth)
        {
            var spine = new Spine(controls, 10f);
            var floor = new float[spine.points.Length];
            var depths = new float[spine.points.Length];
            for (int i = 0; i < floor.Length; i++)
            {
                float f = spine.along[i] / spine.length;
                floor[i] = floorMin;
                depths[i] = depth * SmoothStep01(f / 0.18f) * (1f - 0.55f * f);
            }
            channels.Add(new Channel { spine = spine, floor = floor, depth = depths, floorWidth = floorWidth, wallWidth = wallWidth, wallPower = 1f, reach = floorWidth * 1.25f + wallWidth, phase = Range(random, 0f, 100f), steps = 1, kind = ChannelKind.Valley });
        }
    }
}
