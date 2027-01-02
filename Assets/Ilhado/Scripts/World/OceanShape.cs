using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class OceanShape
    {
        public const float side = 3200f;
        public const float reach = 1500f;
        public const float inner = 720f;
        const float joinStart = 650f;
        const float joinEnd = 712f;

        public sealed class Islet
        {
            public Vector2 center;
            public float radius;
            public float height;
            public float phase;
            public string name;
        }

        struct Bump
        {
            public SeaSpotKind kind;
            public Vector2 center;
            public float radius;
            public float depth;
        }

        struct Trench
        {
            public Vector2[] points;
            public float width;
            public float depth;
        }

        public struct Crag
        {
            public Vector2 center;
            public float radius;
            public float height;
            public float depth;
            public int seed;
        }

        public sealed class Slot
        {
            public SeaCatalog.Place place;
            public Vector2 center;
            public float radius;
            public float level;
            public float yaw;
            public float floor;
            public float blend;
        }

        public readonly List<SeaSpot> spots = new List<SeaSpot>();
        public readonly List<Islet> islets = new List<Islet>();
        public readonly List<Slot> slots = new List<Slot>();
        public readonly List<Crag> rocks = new List<Crag>();
        public readonly List<Crag> bergs = new List<Crag>();
        public readonly List<Crag> floes = new List<Crag>();
        readonly List<Bump> bumps = new List<Bump>();
        readonly List<Trench> trenches = new List<Trench>();
        readonly List<Vector3> taken = new List<Vector3>();
        readonly WorldNoise noise;
        readonly Biome biome;
        readonly float shelf;
        readonly float open;
        readonly float bayAngle;

        static readonly string[] isletNames = { "Ilhota das Gaivotas", "Ilhota do Náufrago", "Ilhota Comprida", "Ilhota do Meio", "Ilhota da Garrafa", "Ilhota dos Caranguejos", "Ilhota Perdida" };
        static readonly string[] coldNames = { "Ilhota das Focas", "Ilhota do Vento", "Ilhota Branca", "Ilhota do Último Abrigo", "Ilhota do Silêncio" };
        static readonly string[] dryNames = { "Ilhota do Sal", "Ilhota da Miragem", "Ilhota das Conchas", "Ilhota Vermelha", "Ilhota do Camelo", "Ilhota Rasa" };

        public OceanShape(Biome biome, int seed)
        {
            this.biome = biome;
            noise = new WorldNoise(WorldNoise.Combine(seed, 70707));
            var random = new System.Random(WorldNoise.Combine(seed, 70708));
            shelf = biome == Biome.Tundra ? 9f : biome == Biome.Desert ? 4.6f : 6.8f;
            open = biome == Biome.Tundra ? 34f : biome == Biome.Desert ? 21f : 28f;
            bayAngle = Range(random, 0f, Mathf.PI * 2f);
            SetTrenches(random);
            string[] names = biome == Biome.Tundra ? coldNames : biome == Biome.Desert ? dryNames : isletNames;
            for (int i = 0; i < names.Length; i++) PlaceIslet(random, Range(random, 25f, i < 2 ? 64f : 46f), names[i]);
            Scatter(random, SeaSpotKind.Bank, 3, 80f, 120f, 1.9f, 1300f);
            Scatter(random, SeaSpotKind.Reef, biome == Biome.Tundra ? 0 : biome == Biome.Desert ? 8 : 7, 55f, 95f, 4.4f, 1250f);
            Scatter(random, SeaSpotKind.Kelp, biome == Biome.Tundra ? 7 : biome == Biome.Desert ? 2 : 5, 65f, 100f, 11f, 1250f);
            PlaceSlots(random);
            PlaceRocks(random);
            if (biome == Biome.Tundra) PlaceIce(random);
        }

        static float Range(System.Random random, float min, float max) => min + (float)random.NextDouble() * (max - min);

        static float Step(float value) => TerrainShape.SmoothStep01(value);

        void SetTrenches(System.Random random)
        {
            int count = biome == Biome.Desert ? 1 : 2;
            float turn = Range(random, 0f, Mathf.PI * 2f);
            for (int t = 0; t < count; t++)
            {
                float start = turn + t * Mathf.PI * Range(random, 0.8f, 1.2f);
                float span = Range(random, 0.55f, 0.95f);
                float away = Range(random, 1120f, 1240f);
                var points = new Vector2[7];
                for (int i = 0; i < points.Length; i++)
                {
                    float angle = start + span * i / (points.Length - 1);
                    points[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (away + Range(random, -55f, 55f));
                    if (i == 0 || i == points.Length - 1 || i == 3) spots.Add(new SeaSpot { kind = SeaSpotKind.Trench, position = new Vector3(points[i].x, 0f, points[i].y), radius = 60f, name = "Fossa" });
                }
                trenches.Add(new Trench { points = points, width = Range(random, 62f, 88f), depth = biome == Biome.Tundra ? 38f : biome == Biome.Desert ? 24f : 33f });
            }
        }

        bool Find(System.Random random, float radius, float gap, float outer, float nearest, out Vector2 center)
        {
            center = Vector2.zero;
            for (int attempt = 0; attempt < 500; attempt++)
            {
                float angle = Range(random, 0f, Mathf.PI * 2f);
                float away = Mathf.Sqrt(Range(random, 760f * 760f, outer * outer));
                center = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * away;
                if (Mathf.Max(Mathf.Abs(center.x), Mathf.Abs(center.y)) < nearest || !Free(center, radius, gap)) continue;
                return true;
            }
            return false;
        }

        bool Free(Vector2 center, float radius, float gap)
        {
            for (int i = 0; i < taken.Count; i++) if (new Vector2(taken[i].x - center.x, taken[i].y - center.y).sqrMagnitude < (taken[i].z + radius + gap) * (taken[i].z + radius + gap)) return false;
            return true;
        }

        void PlaceIslet(System.Random random, float radius, string name)
        {
            if (!Find(random, radius + 60f, 45f, 1290f, inner + radius * 1.3f + 72f, out Vector2 center)) return;
            taken.Add(new Vector3(center.x, center.y, radius + 60f));
            var islet = new Islet { center = center, radius = radius, height = Range(random, 3.5f, 4.5f + radius * 0.17f), phase = Range(random, 0f, 200f), name = name };
            islets.Add(islet);
            spots.Add(new SeaSpot { kind = SeaSpotKind.Islet, position = new Vector3(center.x, 0f, center.y), radius = radius, name = name });
        }

        void PlaceSlots(System.Random random)
        {
            int[] order = { 4, 7, 1, 2, 5, 0, 3, 6 };
            int turn = 0;
            foreach (SeaCatalog.Place place in SeaCatalog.For(biome))
            {
                float best = float.MaxValue;
                Vector2 center = Vector2.zero;
                float wanted = 800f + 430f * (order[turn++ % order.Length] + Range(random, 0f, 1f)) / order.Length;
                for (int attempt = 0; attempt < 90; attempt++)
                {
                    if (!Find(random, place.radius, 40f, 1330f, inner + place.radius * 1.4f + 14f, out Vector2 spot)) break;
                    float miss = Mathf.Max(0f, Mathf.Abs(-Floor(spot.x, spot.y) - place.water) - 2f) * 0.5f + Mathf.Abs(spot.magnitude - wanted) * 0.06f;
                    for (int i = 0; i < slots.Count; i++) miss += Mathf.Max(0f, 420f - (slots[i].center - spot).magnitude) * 0.12f;
                    if (miss >= best) continue;
                    best = miss;
                    center = spot;
                    if (miss < 1f) break;
                }
                if (best == float.MaxValue) continue;
                float level = place.seat == SeaSeat.Afloat ? 0f : -place.water;
                taken.Add(new Vector3(center.x, center.y, place.radius + 20f));
                slots.Add(new Slot { place = place, center = center, radius = place.radius, level = level, floor = -place.water, blend = Mathf.Max(place.radius * 0.75f + 12f, Mathf.Abs(-Floor(center.x, center.y) - place.water) * 4f), yaw = Range(random, 0f, 360f) });
                spots.Add(new SeaSpot { kind = SeaSpotKind.Place, position = new Vector3(center.x, level, center.y), radius = place.radius, name = place.name });
            }
        }

        void Scatter(System.Random random, SeaSpotKind kind, int count, float small, float large, float depth, float outer)
        {
            for (int i = 0; i < count; i++)
            {
                float radius = Range(random, small, large);
                if (!Find(random, radius, 15f, outer, 0f, out Vector2 center)) continue;
                taken.Add(new Vector3(center.x, center.y, radius * 0.6f));
                bumps.Add(new Bump { kind = kind, center = center, radius = radius, depth = depth });
                spots.Add(new SeaSpot { kind = kind, position = new Vector3(center.x, -depth, center.y), radius = radius, name = kind == SeaSpotKind.Reef ? "Recife" : kind == SeaSpotKind.Kelp ? "Bosque de alga" : "Banco de areia" });
            }
        }

        void PlaceRocks(System.Random random)
        {
            int groups = biome == Biome.Tundra ? 4 : 7;
            for (int g = 0; g < groups; g++)
            {
                if (!Find(random, 26f, 20f, 1320f, inner + 45f, out Vector2 center)) continue;
                taken.Add(new Vector3(center.x, center.y, 30f));
                int count = 3 + random.Next(5);
                for (int i = 0; i < count; i++)
                {
                    float angle = i * 2.4f + Range(random, -0.5f, 0.5f);
                    float radius = Range(random, 3f, i == 0 ? 9f : 6f);
                    Vector2 spot = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (i == 0 ? 0f : 8f + i * 3f);
                    rocks.Add(new Crag { center = spot, radius = radius, height = radius * Range(random, 0.7f, i == 0 ? 2f : 1.4f), depth = -Floor(spot.x, spot.y) + 2f, seed = random.Next() });
                }
                spots.Add(new SeaSpot { kind = SeaSpotKind.Rocks, position = new Vector3(center.x, 0f, center.y), radius = 28f, name = "Rochedos" });
            }
        }

        void PlaceIce(System.Random random)
        {
            for (int i = 0; i < 17; i++)
            {
                float radius = i < 4 ? Range(random, 24f, 38f) : Range(random, 9f, 20f);
                if (!Find(random, radius, 30f, 1400f, inner + radius + 20f, out Vector2 center)) continue;
                taken.Add(new Vector3(center.x, center.y, radius));
                float depth = -Floor(center.x, center.y);
                bergs.Add(new Crag { center = center, radius = radius, height = radius * (i % 3 == 0 ? Range(random, 1.25f, 1.75f) : Range(random, 0.6f, 1.1f)), depth = Mathf.Min(depth + 1.5f, radius * 1.1f), seed = random.Next() });
                spots.Add(new SeaSpot { kind = SeaSpotKind.Iceberg, position = new Vector3(center.x, 0f, center.y), radius = radius, name = "Iceberg" });
            }
            for (int g = 0; g < 11; g++)
            {
                if (!Find(random, 42f, 10f, 1180f, inner + 50f, out Vector2 center)) continue;
                taken.Add(new Vector3(center.x, center.y, 42f));
                int first = floes.Count;
                for (int i = 0; i < 9; i++)
                {
                    float radius = Range(random, 3.5f, 9.5f);
                    for (int attempt = 0; attempt < 12; attempt++)
                    {
                        float angle = Range(random, 0f, Mathf.PI * 2f);
                        Vector2 spot = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (Mathf.Sqrt(Range(random, 0f, 1f)) * 38f);
                        bool fine = true;
                        for (int k = first; k < floes.Count && fine; k++) fine = (floes[k].center - spot).magnitude > (floes[k].radius + radius) * 1.06f + 0.5f;
                        if (!fine) continue;
                        floes.Add(new Crag { center = spot, radius = radius, height = Range(random, 0.55f, 0.95f), depth = Range(random, 1.3f, 2.2f), seed = random.Next() });
                        break;
                    }
                }
                spots.Add(new SeaSpot { kind = SeaSpotKind.Floe, position = new Vector3(center.x, 0.7f, center.y), radius = 42f, name = "Placas de gelo" });
            }
        }

        public static float JoinAt(float x, float z) => Step((Mathf.Sqrt(x * x + z * z) - joinStart) / (joinEnd - joinStart));

        public float HeightAt(float x, float z)
        {
            float height = Floor(x, z);
            for (int i = 0; i < slots.Count; i++)
            {
                Slot slot = slots[i];
                float away = new Vector2(x - slot.center.x, z - slot.center.y).magnitude - slot.radius * 0.62f;
                float blend = slot.blend;
                if (away < blend) height = Mathf.Lerp(slot.floor, height, Step(away / blend));
            }
            for (int i = 0; i < islets.Count; i++) height = Raise(islets[i], x, z, height);
            return height;
        }

        float Raise(Islet islet, float x, float z, float height)
        {
            float dx = x - islet.center.x;
            float dz = z - islet.center.y;
            float away = Mathf.Sqrt(dx * dx + dz * dz);
            if (away > islet.radius * 1.5f + 165f) return height;
            float cos = away > 0.01f ? dx / away : 1f;
            float sin = away > 0.01f ? dz / away : 0f;
            float shape = noise.Sample(islet.phase + cos * 1.1f, islet.phase * 1.7f + sin * 1.1f) * 0.42f + noise.Sample(islet.phase * 2.3f + cos * 3.4f, islet.phase + sin * 3.4f) * 0.1f;
            float inland = islet.radius * Mathf.Max(0.55f, 1f + shape) - away;
            float ground;
            if (inland <= 0f) ground = inland * (0.1f - 0.0024f * inland);
            else
            {
                float beach = Mathf.Min(1.3f, inland * 0.12f);
                float top = islet.height * (0.72f + 0.45f * noise.Sample01(x * 0.03f + islet.phase, z * 0.03f + islet.phase));
                ground = Mathf.Lerp(beach, top, Step((inland - 5f) / (islet.radius * 0.55f)));
            }
            const float soft = 5f;
            float mix = Mathf.Clamp01(0.5f + 0.5f * (ground - height) / soft);
            return inland > 0f ? Mathf.Max(height, ground) : Mathf.Lerp(height, ground, mix) + soft * mix * (1f - mix) * Mathf.Clamp01(-inland / 40f);
        }

        float Floor(float x, float z)
        {
            float away = Mathf.Sqrt(x * x + z * z);
            float cos = away > 0.01f ? x / away : 1f;
            float sin = away > 0.01f ? z / away : 0f;
            float broad = noise.Sample(cos * 1.6f + 20f, sin * 1.6f + 20f);
            float fine = noise.Sample(cos * 4.3f + 60f, sin * 4.3f + 60f);
            float ledge = 815f + broad * 75f + fine * 30f;
            float bay = 0f;
            if (biome == Biome.Desert)
            {
                bay = Step(1f - (Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2(sin, cos) * Mathf.Rad2Deg, bayAngle * Mathf.Rad2Deg)) - 16f) / 16f);
                ledge += bay * 210f;
            }
            float drop = Step((away - ledge) / (165f + fine * 55f));
            float roll = noise.Sample(x * 0.011f + 7f, z * 0.011f + 3f);
            float small = noise.Sample(x * 0.041f + 70f, z * 0.041f + 30f);
            float bend = noise.Sample(x * 0.013f + 91f, z * 0.013f + 47f);
            float near = Mathf.Lerp(shelf, 3.1f, bay) + roll * (shelf * 0.22f) + small * 0.5f;
            float depth = Mathf.Lerp(near, open + roll * 5f + small * 1.3f, drop);
            for (int t = 0; t < trenches.Count; t++)
            {
                float gap = Gap(trenches[t].points, x + small * 14f, z + roll * 22f, out float along);
                if (gap < trenches[t].width) depth += trenches[t].depth * Step((1f - gap / trenches[t].width) * 1.5f) * Step(Mathf.Min(along, 1f - along) * 6f) * (0.9f + 0.1f * small);
            }
            for (int i = 0; i < bumps.Count; i++)
            {
                Bump bump = bumps[i];
                float dx = x - bump.center.x + roll * bump.radius * 0.5f + small * 9f;
                float dz = z - bump.center.y + bend * bump.radius * 0.5f - small * 7f;
                float skirt = bump.radius + Mathf.Max(24f, (depth - bump.depth) * 3.1f);
                float square = dx * dx + dz * dz;
                if (square > skirt * skirt) continue;
                float share = Step((skirt - Mathf.Sqrt(square)) / (skirt - bump.radius * 0.55f));
                float crest = bump.depth;
                if (bump.kind == SeaSpotKind.Reef) crest += 1.1f - 3.1f * Mathf.Abs(noise.Sample(x * 0.07f + 11f, z * 0.07f + 5f)) + 1.2f * Mathf.Abs(noise.Sample(x * 0.19f, z * 0.19f + 9f));
                else if (bump.kind == SeaSpotKind.Bank) crest += small * 0.6f + 0.35f * Mathf.Sin((x + roll * 30f) * 0.11f + z * 0.05f);
                else crest += small * 1.1f;
                if (depth > crest) depth = Mathf.Lerp(depth, Mathf.Max(0.8f, crest), share);
            }
            return -Mathf.Max(0.8f, depth);
        }

        static float Gap(Vector2[] points, float x, float z, out float along)
        {
            var point = new Vector2(x, z);
            float best = float.MaxValue;
            along = 0f;
            for (int i = 0; i + 1 < points.Length; i++)
            {
                Vector2 line = points[i + 1] - points[i];
                float t = Mathf.Clamp01(Vector2.Dot(point - points[i], line) / line.sqrMagnitude);
                float gap = (point - points[i] - line * t).sqrMagnitude;
                if (gap >= best) continue;
                best = gap;
                along = (i + t) / (points.Length - 1);
            }
            return Mathf.Sqrt(best);
        }

        public float ShareOf(SeaSpotKind kind, float x, float z)
        {
            float best = 0f;
            for (int i = 0; i < bumps.Count; i++)
            {
                if (bumps[i].kind != kind) continue;
                float away = new Vector2(x - bumps[i].center.x, z - bumps[i].center.y).magnitude;
                best = Mathf.Max(best, Step((bumps[i].radius * 1.15f - away) / (bumps[i].radius * 0.45f)));
            }
            return best;
        }

        public SeaZone ZoneAt(float x, float z, float depth)
        {
            if (ShareOf(SeaSpotKind.Reef, x, z) > 0.4f) return SeaZone.Reef;
            if (ShareOf(SeaSpotKind.Kelp, x, z) > 0.4f) return SeaZone.Kelp;
            if (ShareOf(SeaSpotKind.Bank, x, z) > 0.4f) return SeaZone.Bank;
            return depth < 12f ? SeaZone.Shelf : depth < open - 7f ? SeaZone.Slope : depth > open + 12f ? SeaZone.Trench : SeaZone.Open;
        }
    }
}
