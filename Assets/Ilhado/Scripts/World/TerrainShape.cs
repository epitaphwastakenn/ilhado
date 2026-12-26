using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct TerrainTraits
    {
        public float mountain;
        public float bands;
        public float glacier;
        public float volcanic;
        public float canyon;
        public float dune;
        public float valley;
        public float plateau;
        public float coastCliff;
    }

    public sealed partial class TerrainShape
    {
        readonly WorldNoise noise;
        readonly Vector2 baseOffset;
        readonly Vector2 coastOffset;
        readonly Vector2 cliffOffset;
        readonly Vector2 ridgeOffset;
        readonly Vector2 maskOffset;
        readonly Vector2 duneOffset;
        readonly Vector2 warpOffset;
        readonly Vector2 duneDirection;
        readonly List<TerrainPond> ponds = new List<TerrainPond>();
        readonly List<float> pondRims = new List<float>();
        float coastVariation;
        float cliffThreshold;
        float cliffCoverage = 0.12f;
        float shoreWidth = 60f;
        float headlandHeight;
        bool pondsActive;

        public readonly Biome biome;
        public readonly float islandRadius;
        public readonly float boundaryRadius;
        public readonly float maxHeight;
        public readonly float seaLevel;
        public float beachHeight { get; private set; }
        public float seabedDepth { get; private set; }
        public int pondCount => ponds.Count;
        public Vector2 duneLee => duneDirection;

        public TerrainShape(TerrainShapeSettings settings, int seed)
        {
            biome = settings.biome;
            islandRadius = Mathf.Max(20f, settings.islandRadius);
            boundaryRadius = Mathf.Max(islandRadius + 4f, settings.boundaryRadius);
            maxHeight = Mathf.Max(4f, settings.maxHeight);
            seaLevel = settings.seaLevel;
            var random = new System.Random(seed);
            noise = new WorldNoise(random.Next());
            baseOffset = RandomOffset(random);
            coastOffset = RandomOffset(random);
            cliffOffset = RandomOffset(random);
            ridgeOffset = RandomOffset(random);
            maskOffset = RandomOffset(random);
            duneOffset = RandomOffset(random);
            warpOffset = RandomOffset(random);
            float duneAngle = Range(random, 0f, Mathf.PI * 2f);
            duneDirection = new Vector2(Mathf.Cos(duneAngle), Mathf.Sin(duneAngle));
            switch (biome)
            {
                case Biome.Tundra:
                    SetupTundra(random);
                    break;
                case Biome.Desert:
                    SetupDesert(random);
                    break;
                case Biome.Cavern:
                    SetupCavern(random);
                    break;
                default:
                    SetupIsland(random);
                    break;
            }
            pondsActive = true;
            BuildAnchors();
        }

        public TerrainPond Pond(int index) => ponds[index];

        public float Sample(float x, float z) => Sample(x, z, out TerrainTraits _);

        public float Sample(float x, float z, out TerrainTraits traits)
        {
            traits = default;
            if (biome == Biome.Cavern) return SampleCavern(x, z, ref traits);
            float warpX = x + noise.Sample(x * 0.004f + warpOffset.x, z * 0.004f + warpOffset.y) * 22f;
            float warpZ = z + noise.Sample(x * 0.004f + warpOffset.y + 31f, z * 0.004f + warpOffset.x + 17f) * 22f;
            float distance = Mathf.Sqrt(warpX * warpX + warpZ * warpZ);
            float cos = distance > 0.0001f ? warpX / distance : 1f;
            float sin = distance > 0.0001f ? warpZ / distance : 0f;
            float inland = CoastRadius(cos, sin) - distance;
            float seabed = Mathf.Max(inland * 0.085f, -seabedDepth - 9f);
            float elevation;
            if (inland < -3f)
            {
                elevation = seabed;
            }
            else
            {
                float cliff = CliffMask(cos, sin);
                float land = LandHeight(x, z, ref traits);
                if (cliff > 0f) land += headlandHeight * cliff * (0.7f + 0.3f * noise.Sample01(x * 0.012f + cliffOffset.x, z * 0.012f + cliffOffset.y)) * SmoothStep01((230f - inland) / 120f);
                float shore = Mathf.Lerp(shoreWidth, 11f, cliff);
                float beach = inland < 0f ? seabed : Mathf.Min(beachHeight, inland * 0.085f);
                float weight = inland <= 0f ? 0f : SmoothStep01(inland / shore);
                elevation = Mathf.Lerp(beach, land, weight);
                traits.coastCliff = cliff * (1f - SmoothStep01(inland / 60f));
            }
            elevation = CarveSeaChannels(x, z, elevation, ref traits);
            if (pondsActive) elevation = ApplyPonds(x, z, elevation);
            return seaLevel + elevation;
        }

        public bool InPond(float x, float z, float margin)
        {
            for (int i = 0; i < ponds.Count; i++)
            {
                TerrainPond pond = ponds[i];
                float dx = x - pond.center.x;
                float dz = z - pond.center.y;
                float reach = pond.radius * 1.4f + margin;
                float distanceSquared = dx * dx + dz * dz;
                if (distanceSquared >= reach * reach) continue;
                float limit = PondRadius(i, dx, dz) + margin;
                if (distanceSquared < limit * limit) return true;
            }
            return false;
        }

        public float PondEdgeDistance(float x, float z)
        {
            float best = float.MaxValue;
            for (int i = 0; i < ponds.Count; i++)
            {
                TerrainPond pond = ponds[i];
                float dx = x - pond.center.x;
                float dz = z - pond.center.y;
                float distance = Mathf.Sqrt(dx * dx + dz * dz);
                if (distance - pond.radius * 1.4f >= best) continue;
                float edge = distance > pond.radius * 1.4f + 20f ? distance - pond.radius : distance - PondRadius(i, dx, dz);
                if (edge < best) best = edge;
            }
            return best;
        }

        float PondRadius(int index, float dx, float dz)
        {
            float radius = ponds[index].radius;
            float length = Mathf.Sqrt(dx * dx + dz * dz);
            if (length < 0.001f) return radius;
            float cos = dx / length;
            float sin = dz / length;
            float broad = noise.Sample(index * 31.7f + 40f + cos * 1.3f, index * 17.3f + 40f + sin * 1.3f);
            float fine = noise.Sample(index * 13.1f + 90f + cos * 3.1f, index * 23.9f + 90f + sin * 3.1f);
            return radius * Mathf.Clamp(1f + broad * 0.42f + fine * 0.14f, 0.65f, 1.38f);
        }

        public bool InCanyon(float x, float z)
        {
            for (int i = 0; i < channels.Count; i++)
            {
                if (channels[i].kind == ChannelKind.Canyon && ChannelDepthMask(channels[i], x, z) > 0.5f) return true;
            }
            return false;
        }

        bool TryAddPond(System.Random random, float radius, float level, bool frozen, float rim, Vector2 near, float spread, float minHeight, float maxHeight)
        {
            pondsActive = false;
            try
            {
                for (int attempt = 0; attempt < 140; attempt++)
                {
                    Vector2 center = near + Polar(Range(random, 0f, Mathf.PI * 2f), spread * Mathf.Sqrt((float)random.NextDouble()));
                    if (center.magnitude > islandRadius * 0.8f) continue;
                    float pondLevel = level;
                    if (!PondSiteValid(center, radius, rim, frozen, minHeight, maxHeight, ref pondLevel, out float surround)) continue;
                    AddPond(new TerrainPond { center = center, radius = radius, level = pondLevel, frozen = frozen }, surround);
                    return true;
                }
                return false;
            }
            finally
            {
                pondsActive = true;
            }
        }

        bool PondSiteValid(Vector2 center, float radius, float rim, bool frozen, float minHeight, float maxHeight, ref float level, out float surround)
        {
            surround = 0f;
            for (int i = 0; i < ponds.Count; i++)
            {
                if (Vector2.Distance(ponds[i].center, center) < (ponds[i].radius + radius) * 1.4f + rim + 30f) return false;
            }
            float centerHeight = Sample(center.x, center.y);
            if (centerHeight < seaLevel + minHeight || centerHeight > seaLevel + maxHeight) return false;
            float lowest = centerHeight;
            float highest = centerHeight;
            float sum = 0f;
            for (int ring = 0; ring < 2; ring++)
            {
                float reach = ring == 0 ? radius * 0.9f : radius * 1.4f + rim + 4f;
                for (int k = 0; k < 12; k++)
                {
                    float angle = k * Mathf.PI / 6f + ring * 0.26f;
                    float height = Sample(center.x + Mathf.Cos(angle) * reach, center.y + Mathf.Sin(angle) * reach);
                    if (height < seaLevel + beachHeight + 0.4f) return false;
                    if (height < lowest) lowest = height;
                    if (height > highest) highest = height;
                    sum += height;
                }
            }
            if (highest - lowest > (frozen ? 6f : 9f)) return false;
            if (frozen) level = lowest - 0.35f;
            surround = sum / 24f;
            return true;
        }

        void AddPond(TerrainPond pond, float surround)
        {
            float rim = pond.frozen ? 8f + pond.radius * 0.12f : 10f + pond.radius * 0.18f;
            rim = Mathf.Clamp(Mathf.Max(rim, (surround - pond.level) * (pond.frozen ? 3f : 5.5f)), rim, 75f);
            ponds.Add(pond);
            pondRims.Add(rim);
        }

        float ApplyPonds(float x, float z, float elevation)
        {
            for (int i = 0; i < ponds.Count; i++)
            {
                TerrainPond pond = ponds[i];
                float dx = x - pond.center.x;
                float dz = z - pond.center.y;
                float rim = pondRims[i];
                float reach = pond.radius * 1.4f + rim;
                float distanceSquared = dx * dx + dz * dz;
                if (distanceSquared >= reach * reach) continue;
                float distance = Mathf.Sqrt(distanceSquared);
                float radius = PondRadius(i, dx, dz);
                float weight = distance <= radius ? 1f : SmoothStep01(1f - (distance - radius) / rim);
                float target = pond.level - seaLevel;
                if (!pond.frozen)
                {
                    float inner = Mathf.Clamp01(distance / radius);
                    target -= (1f - inner * inner) * Mathf.Min(2.6f, 1.2f + radius * 0.03f);
                }
                elevation = Mathf.Lerp(elevation, target, weight);
            }
            return elevation;
        }

        float CoastRadius(float cos, float sin)
        {
            float broad = noise.Sample01(coastOffset.x + cos * 1.15f, coastOffset.y + sin * 1.15f);
            float middle = noise.Sample01(coastOffset.x + 57f + cos * 2.7f, coastOffset.y + 57f + sin * 2.7f);
            float fine = noise.Sample01(coastOffset.x + 91f + cos * 7.5f, coastOffset.y + 91f + sin * 7.5f);
            float shape = Mathf.Clamp01(0.5f + (broad - 0.5f) * 1.8f + (middle - 0.5f) * 1.25f + (fine - 0.5f) * 0.45f);
            return islandRadius * (1f - coastVariation * (1f - shape));
        }

        float CliffMask(float cos, float sin)
        {
            float value = noise.Sample01(cliffOffset.x + cos * 2.1f, cliffOffset.y + sin * 2.1f);
            return SmoothStep01((value - cliffThreshold) / cliffCoverage);
        }

        public static float Range(System.Random random, float min, float max) => min + (float)random.NextDouble() * (max - min);

        public static float SmoothStep01(float value)
        {
            float t = value < 0f ? 0f : value > 1f ? 1f : value;
            return t * t * (3f - 2f * t);
        }

        static Vector2 Polar(float angle, float distance) => new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;

        static Vector2 RandomOffset(System.Random random) => new Vector2(Range(random, 10f, 240f), Range(random, 10f, 240f));
    }
}
