using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class Volcano
    {
        public struct Deposit
        {
            public Vector3 position;
            public float yaw;
            public float size;
            public float share;
        }

        public const int depositCount = 9;
        const int rimSamples = 48;
        const int flowCount = 3;
        const float flowSpread = 46f;

        public static readonly List<VolcanoFlow> flows = new List<VolcanoFlow>();
        public static readonly List<Deposit> deposits = new List<Deposit>();
        public static readonly VolcanoBomb[] bombs = new VolcanoBomb[VolcanoPlan.bombCount];

        static readonly float[] rimHeights = new float[rimSamples];
        static readonly float[] rimRadii = new float[rimSamples];
        static TerrainGenerator surveyed;
        static int surveyedSeed;
        static int surveyedGeneration;

        public static bool exists { get; private set; }
        public static Vector2 center { get; private set; }
        public static float crater { get; private set; }
        public static float floor { get; private set; }
        public static float brim { get; private set; }
        public static Vector3 vent { get; private set; }

        public static bool isLive { get; private set; }
        public static double start { get; private set; }
        public static float age { get; private set; }
        public static float duration { get; private set; }
        public static float smoke { get; private set; }
        public static float fury { get; private set; }
        public static float tremor { get; private set; }
        public static float lake { get; private set; }
        public static float front { get; private set; }
        public static float cool { get; private set; }
        public static float sink { get; private set; }

        public static bool isAngry => isLive && age < duration;
        public static bool burns => isLive && cool < 0.55f;
        public static bool depositsReady => isLive && age > duration + VolcanoPlan.readyAfter && sink < 0.5f;
        public static float lakeHeight => Mathf.Lerp(floor - 1f, brim - 0.4f, lake);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Clear();
            surveyed = null;
            exists = false;
        }

        public static void Clear()
        {
            isLive = false;
            start = 0.0;
            age = 0f;
            duration = 0f;
            smoke = 0f;
            fury = 0f;
            tremor = 0f;
            lake = 0f;
            front = 0f;
            cool = 0f;
            sink = 0f;
            flows.Clear();
            deposits.Clear();
        }

        public static bool Survey()
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || terrain.shape == null) return false;
            if (surveyed == terrain && surveyedSeed == terrain.seed && surveyedGeneration == terrain.generation) return exists;
            surveyed = terrain;
            surveyedSeed = terrain.seed;
            surveyedGeneration = terrain.generation;
            exists = !terrain.hasCeiling && terrain.shape.TryVolcano(out Vector2 middle, out float reach) && Measure(terrain, middle, reach);
            return exists;
        }

        static bool Measure(TerrainGenerator terrain, Vector2 middle, float reach)
        {
            center = middle;
            brim = float.MaxValue;
            float sum = 0f;
            for (int i = 0; i < rimSamples; i++)
            {
                Vector2 way = Way(i);
                rimHeights[i] = float.MinValue;
                for (float radius = reach * 0.6f; radius < reach * 1.6f; radius += 1.5f)
                {
                    float height = terrain.GetHeight(middle.x + way.x * radius, middle.y + way.y * radius);
                    if (height <= rimHeights[i]) continue;
                    rimHeights[i] = height;
                    rimRadii[i] = radius;
                }
                sum += rimRadii[i];
                brim = Mathf.Min(brim, rimHeights[i]);
            }
            crater = sum / rimSamples;
            floor = terrain.GetHeight(middle.x, middle.y);
            vent = new Vector3(middle.x, brim - 1f, middle.y);
            return brim > floor + 3f && brim > terrain.seaLevel + 25f;
        }

        static Vector2 Way(int index)
        {
            float turn = index * Mathf.PI * 2f / rimSamples;
            return new Vector2(Mathf.Cos(turn), Mathf.Sin(turn));
        }

        public static void Begin(double startedAt, float heading)
        {
            if (isLive && start == startedAt) return;
            Clear();
            isLive = true;
            start = startedAt;
            var random = new System.Random(VolcanoPlan.Seed(heading));
            PlanFlows(random);
            PlanBombs(random);
            PlanDeposits(random);
        }

        static float Next(System.Random random, float from, float to) => from + (to - from) * (float)random.NextDouble();

        static void PlanFlows(System.Random random)
        {
            var found = new List<(VolcanoFlow flow, int index, float score)>();
            for (int i = 0; i < rimSamples; i++)
            {
                float phase = Next(random, 0f, 6f);
                float luck = Next(random, 0f, 90f);
                VolcanoFlow flow = VolcanoFlow.Trace(center, Way(i), rimRadii[i], phase);
                if (flow != null) found.Add((flow, i, flow.length - (rimHeights[i] - brim) * 9f + luck));
            }
            found.Sort((a, b) => a.score != b.score ? b.score.CompareTo(a.score) : a.index.CompareTo(b.index));
            for (int i = 0; i < found.Count && flows.Count < flowCount; i++)
            {
                bool crowded = false;
                Vector3 end = found[i].flow.points[found[i].flow.points.Count - 1];
                for (int k = 0; k < flows.Count && !crowded; k++) crowded = flows[k].Gap(end, float.MaxValue, out _) < flowSpread || flows[k].Gap(found[i].flow.points[found[i].flow.points.Count / 2], float.MaxValue, out _) < flowSpread * 0.6f;
                if (!crowded) flows.Add(found[i].flow);
            }
        }

        static void PlanBombs(System.Random random)
        {
            TerrainGenerator terrain = Game.terrain;
            for (int i = 0; i < bombs.Length; i++)
            {
                float turn = Next(random, 0f, Mathf.PI * 2f);
                float share = Mathf.Pow(Next(random, 0f, 1f), 1.25f);
                float away = Mathf.Lerp(crater + 12f, VolcanoPlan.reachMost, share);
                float size = i % 9 == 4 ? Next(random, 1.5f, 1.9f) : Next(random, 0.65f, 1.15f);
                var bomb = new VolcanoBomb
                {
                    launch = VolcanoPlan.bombsFrom + i * VolcanoPlan.bombGap + Next(random, 0f, 0.5f),
                    flight = Mathf.Lerp(3.9f, 6.6f, share) * Next(random, 0.92f, 1.1f),
                    size = size,
                    arc = Mathf.Lerp(62f, 118f, share) * Next(random, 0.85f, 1.2f),
                    turn = Next(random, 120f, 520f),
                    smoulders = Next(random, 0f, 1f) < 0.3f
                };
                float x = center.x + Mathf.Cos(turn) * away;
                float z = center.y + Mathf.Sin(turn) * away;
                bomb.land = new Vector3(x, Mathf.Max(terrain.SurfaceHeight(x, z), terrain.seaLevel), z);
                if (Game.pois != null && Game.pois.IsSafeZone(bomb.land)) bomb.size = 0f;
                bombs[i] = bomb;
            }
        }

        static void PlanDeposits(System.Random random)
        {
            for (int i = 0; i < depositCount && flows.Count > 0; i++)
            {
                VolcanoFlow flow = flows[i % flows.Count];
                int step = i / flows.Count;
                float share = Mathf.Clamp(0.34f + step * 0.27f + Next(random, -0.07f, 0.07f), 0.2f, 0.94f);
                float along = flow.length * share;
                Vector3 spot = flow.At(along, out Vector3 way);
                Vector3 side = new Vector3(-way.z, 0f, way.x).normalized * ((i + step) % 2 == 0 ? 1f : -1f);
                spot += side * (flow.Half(along) + Next(random, 0.2f, 1.1f));
                spot.y = Game.terrain.SurfaceHeight(spot.x, spot.z);
                deposits.Add(new Deposit { position = spot, yaw = Next(random, 0f, 360f), size = Next(random, 0.9f, 1.25f), share = share });
            }
        }

        public static void Tick(float seconds, float whole)
        {
            age = seconds;
            duration = whole;
            smoke = VolcanoPlan.Smoke(seconds, whole);
            fury = VolcanoPlan.Fury(seconds, whole);
            tremor = VolcanoPlan.Tremor(seconds, whole);
            lake = VolcanoPlan.Lake(seconds, whole);
            front = VolcanoPlan.Front(seconds, whole);
            cool = VolcanoPlan.Cool(seconds, whole);
            sink = VolcanoPlan.Sink(seconds, whole);
        }

        public static float Distance(Vector3 position) => new Vector2(position.x - center.x, position.z - center.y).magnitude;

        public static float Ash(Vector3 position) => isLive ? VolcanoPlan.Ash(Distance(position)) : 0f;

        public static float LavaGap(Vector3 position)
        {
            if (!isLive) return float.MaxValue;
            float best = lake > 0.05f ? Mathf.Max(0f, Distance(position) - crater * 0.86f) : float.MaxValue;
            if (front <= 0f) return best;
            for (int i = 0; i < flows.Count; i++) best = Mathf.Min(best, flows[i].Gap(position, flows[i].length * front, out _));
            return best;
        }

        public static bool InLava(Vector3 feet)
        {
            if (!burns) return false;
            if (Distance(feet) < crater * 0.9f && lake > 0.05f && feet.y < lakeHeight + 0.5f && feet.y > floor - 6f) return true;
            if (front <= 0f) return false;
            float ground = Game.terrain.SurfaceHeight(feet.x, feet.z);
            if (feet.y > ground + 1.1f || feet.y < ground - 1.5f) return false;
            for (int i = 0; i < flows.Count; i++)
            {
                if (flows[i].Gap(feet, flows[i].length * front, out _) < -0.35f) return true;
            }
            return false;
        }

        public static bool Drowns(Vector3 position) => burns && age > VolcanoPlan.blastAt - 8f && Distance(position) < crater * 1.05f;

        public static float Heat(Vector3 position) => burns ? Mathf.Clamp01(1f - LavaGap(position) / 7f) * (1f - cool) : 0f;

        public static Vector3 Roofed(VolcanoBomb bomb)
        {
            if (Physics.Raycast(bomb.land + Vector3.up * 34f, Vector3.down, out RaycastHit hit, 33f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return hit.point;
            return bomb.land;
        }
    }
}
