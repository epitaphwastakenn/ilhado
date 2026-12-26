using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const int leveledRoads = 4;
        const int liftedRoads = 3;
        const float liftLeast = 0.9f;
        const float levelLeast = 0.03f;
        const float gentleGrade = 0.12f;
        const float apron = 9f;
        const float rampShare = 0.22f;
        const float jointRoom = 6f;
        const int shortestRamp = 12;
        const int longestRamp = 116;
        const int rampStride = 4;

        sealed class ZoneRamp
        {
            public RoadLine line;
            public bool atStart;
            public float gap;
            public float limit;
            public float[] profile;
            public float[] cuts;
        }

        sealed class GroundLift
        {
            public int minI;
            public int minJ;
            public int width;
            public int depth;
            public float[] amount;

            public float At(int i, int j)
            {
                i -= minI;
                j -= minJ;
                return i >= 0 && j >= 0 && i < width && j < depth ? amount[j * width + i] : 0f;
            }
        }

        ZoneRamp zoneRamp;
        GroundLift groundLift;
        readonly List<int> rampOptions = new List<int>();

        public static bool roadLiftAllowed { get; set; } = true;
        public System.Func<IReadOnlyList<int>, int> rampChooser { get; set; }
        public int zoneRampLength { get; private set; }
        public float zoneRampGap { get; private set; }

        public float RoadLevelAt(PoiSite site) => site.info.kind == PoiKind.DeadZone && worldGeneration >= 3 && zoneDistricts.Count > 0 && zoneDistricts[0].set.gate ? zoneDistricts[0].position.y : site.level;

        public float GroundLiftAt(float x, float z)
        {
            if (groundLift == null) return 0f;
            float gx = (x - origin) / step;
            float gz = (z - origin) / step;
            int i = Mathf.FloorToInt(gx);
            int j = Mathf.FloorToInt(gz);
            float fx = gx - i;
            float fz = gz - j;
            float h00 = groundLift.At(i, j);
            float h11 = groundLift.At(i + 1, j + 1);
            if (fx >= fz)
            {
                float h10 = groundLift.At(i + 1, j);
                return h00 + fx * (h10 - h00) + fz * (h11 - h10);
            }
            float h01 = groundLift.At(i, j + 1);
            return h00 + fz * (h01 - h00) + fx * (h11 - h01);
        }

        float LiftUnder(float x, float z, float radius)
        {
            float lift = GroundLiftAt(x, z);
            if (radius <= 0f) return lift;
            for (int k = 0; k < ring.Length; k++) lift = Mathf.Min(lift, GroundLiftAt(x + ring[k].x * radius, z + ring[k].y * radius));
            return lift;
        }

        public Vector3 OntoLiftedGround(Vector3 position, float reach)
        {
            float lift = GroundLiftAt(position.x, position.z);
            float highest = lift;
            for (int k = 0; k < ring.Length; k++) highest = Mathf.Max(highest, GroundLiftAt(position.x + ring[k].x * reach, position.z + ring[k].y * reach));
            if (highest < 0.05f && lift > -0.05f || IsCaveFootprint(position.x, position.z)) return position;
            float ground = GetHeight(position.x, position.z);
            if (highest < 0.05f)
            {
                if (position.y > ground + 0.1f && position.y < ground - lift + 0.6f) position.y = ground + 0.1f;
                return position;
            }
            for (int k = 0; k < ring.Length; k++) ground = Mathf.Max(ground, GetHeight(position.x + ring[k].x * reach, position.z + ring[k].y * reach));
            if (position.y < ground - 0.1f) position.y = ground + 0.1f;
            return position;
        }

        void ForgetRamp()
        {
            zoneRamp = null;
            groundLift = null;
            zoneRampLength = 0;
            zoneRampGap = 0f;
        }

        float[] PrepareRoads(PoiGenerator pois, float floor)
        {
            if (worldGeneration < liftedRoads || worldGeneration == liftedRoads && !roadLiftAllowed) return null;
            FindRamp(pois, worldGeneration >= leveledRoads ? levelLeast : liftLeast);
            if (zoneRamp == null) return null;
            if (worldGeneration < leveledRoads) return (float[])heights.Clone();
            CollectRamps();
            RaiseRoad(rampOptions[0], floor);
            return null;
        }

        void FindRamp(PoiGenerator pois, float least)
        {
            IReadOnlyList<PoiSite> sites = pois.siteList;
            for (int i = 0; i < roadNetwork.lines.Count; i++)
            {
                RoadLine line = roadNetwork.lines[i];
                if (line.site >= 0) continue;
                bool atStart = line.startSite >= 0 && sites[line.startSite].info.kind == PoiKind.DeadZone;
                if (!atStart && (line.endSite < 0 || sites[line.endSite].info.kind != PoiKind.DeadZone)) continue;
                float gap = RoadLevelAt(sites[atStart ? line.startSite : line.endSite]) - (atStart ? line.startLevel : line.endLevel);
                if (Mathf.Abs(gap) < least) return;
                zoneRampGap = gap;
                zoneRamp = new ZoneRamp { line = line, atStart = atStart, gap = gap, limit = RampLimit(line, atStart), profile = (float[])line.heights.Clone(), cuts = (float[])line.cuts.Clone() };
                return;
            }
        }

        float RampLimit(RoadLine line, bool atStart)
        {
            float limit = line.length - (atStart ? line.endFlat : line.startFlat);
            for (int i = 0; i < roadNetwork.joints.Count; i++)
            {
                RoadJoint joint = roadNetwork.joints[i];
                if (joint.arm == line.index) limit = Mathf.Min(limit, line.length - roadNetwork.lines[joint.main].width * 0.5f - jointRoom);
                if (joint.main == line.index) limit = Mathf.Min(limit, (atStart ? joint.along : line.length - joint.along) - jointRoom);
            }
            return Mathf.Max(shortestRamp, limit);
        }

        static float RampShare(float s, float length)
        {
            float start = Mathf.Clamp(1f + (length - shortestRamp) * 0.3f, 1f, apron);
            float t = Mathf.Clamp01((s - start) / (length - start));
            float peak = 1f / (1f - rampShare);
            if (t < rampShare) return 1f - peak * t * t / (2f * rampShare);
            if (t > 1f - rampShare) return peak * (1f - t) * (1f - t) / (2f * rampShare);
            return 1f - peak * (t - rampShare * 0.5f);
        }

        void CollectRamps()
        {
            rampOptions.Clear();
            int best = shortestRamp;
            float least = float.MaxValue;
            for (int length = shortestRamp; length <= longestRamp && length <= zoneRamp.limit; length += rampStride)
            {
                float grade = RampGrade(length);
                if (grade >= least - 0.002f) continue;
                least = grade;
                best = length;
                if (grade <= gentleGrade) break;
            }
            for (int length = best; length >= shortestRamp; length -= rampStride) rampOptions.Add(length);
        }

        float RampGrade(float length)
        {
            RoadLine line = zoneRamp.line;
            float worst = 0f;
            float before = 0f;
            for (int k = 0; k < line.points.Length; k++)
            {
                float s = zoneRamp.atStart ? line.along[k] : line.length - line.along[k];
                float height = zoneRamp.profile[k] + zoneRamp.gap * RampShare(s, length);
                if (k > 0 && s < length + 4f) worst = Mathf.Max(worst, Mathf.Abs(height - before) / Mathf.Max(0.05f, line.along[k] - line.along[k - 1]));
                before = height;
            }
            return worst;
        }

        void RaiseRoad(int length, float floor)
        {
            RoadLine line = zoneRamp.line;
            zoneRampLength = length;
            for (int k = 0; k < line.points.Length; k++)
            {
                float s = zoneRamp.atStart ? line.along[k] : line.length - line.along[k];
                float share = RampShare(s, length);
                if (share <= 0f) continue;
                line.heights[k] = Mathf.Max(floor, zoneRamp.profile[k] + zoneRamp.gap * share);
                line.cuts[k] = Mathf.Max(zoneRamp.cuts[k], Mathf.Abs(line.heights[k] - RoadBed.GroundUnder(line, k, GetHeight, floor)));
            }
            if (zoneRamp.atStart) line.startLevel += zoneRamp.gap;
            else line.endLevel += zoneRamp.gap;
        }

        public bool RampTouches(int length, float x, float z, float margin)
        {
            RoadLine line = zoneRamp != null ? zoneRamp.line : null;
            if (line == null) return false;
            float distance = line.Nearest(new Vector2(x, z), out float at);
            float s = zoneRamp.atStart ? at : line.length - at;
            float reach = line.WidthAt(at) * 0.5f + RoadBed.Shoulder(line.kind) + RoadBed.widestBlend + step + margin;
            return distance < reach && s < length + step * 2f + margin;
        }

        void PlanRoadLift(float[] bare, List<RoadGuard> guards, float floor)
        {
            if (bare == null) return;
            CollectRamps();
            int length = rampChooser != null ? rampChooser(rampOptions) : rampOptions[0];
            if (length <= 0) return;
            float[] graded = heights;
            heights = bare;
            RaiseRoad(length, floor);
            roadHeights = new RoadBed(roadNetwork, guards).Stamp(bare, verts, step, origin);
            heights = graded;
            int minI = verts;
            int maxI = -1;
            int minJ = verts;
            int maxJ = -1;
            for (int index = 0; index < bare.Length; index++)
            {
                if (bare[index] == graded[index]) continue;
                minI = Mathf.Min(minI, index % verts);
                maxI = Mathf.Max(maxI, index % verts);
                minJ = Mathf.Min(minJ, index / verts);
                maxJ = Mathf.Max(maxJ, index / verts);
            }
            if (maxI < 0) return;
            groundLift = new GroundLift { minI = minI, minJ = minJ, width = maxI - minI + 1, depth = maxJ - minJ + 1 };
            groundLift.amount = new float[groundLift.width * groundLift.depth];
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++) groundLift.amount[(j - minJ) * groundLift.width + i - minI] = bare[j * verts + i] - graded[j * verts + i];
            }
        }

        void LiftZoneRoad()
        {
            if (groundLift == null) return;
            naturalHeights = (float[])heights.Clone();
            naturalPaint = paint;
            for (int j = 0; j < groundLift.depth; j++)
            {
                for (int i = 0; i < groundLift.width; i++)
                {
                    int cell = j * groundLift.width + i;
                    if (groundLift.amount[cell] == 0f) continue;
                    if (BesideCave(groundLift.minI + i, groundLift.minJ + j))
                    {
                        groundLift.amount[cell] = 0f;
                        continue;
                    }
                    int index = (groundLift.minJ + j) * verts + groundLift.minI + i;
                    heights[index] += groundLift.amount[cell];
                    if (surfaceHeights != null) surfaceHeights[index] += groundLift.amount[cell];
                }
            }
        }

        bool BesideCave(int i, int j)
        {
            if (caveCellOwner == null) return false;
            for (int dj = -1; dj <= 0; dj++)
            {
                for (int di = -1; di <= 0; di++)
                {
                    if (i + di >= 0 && j + dj >= 0 && i + di < cells && j + dj < cells && IsCaveCell(i + di, j + dj)) return true;
                }
            }
            return false;
        }
    }
}
