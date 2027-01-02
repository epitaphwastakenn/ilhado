using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class TerrainPainter
    {
        readonly Biome biome;
        readonly TerrainShape shape;
        readonly WorldNoise noise;
        readonly float beachHeight;
        readonly float maxHeight;
        readonly bool hasPonds;
        readonly List<Vector3> snowfields = new List<Vector3>();

        public TerrainPainter(TerrainShape shape, WorldNoise noise, List<TerrainPatch> patches = null)
        {
            this.shape = shape;
            this.noise = noise;
            biome = shape.biome;
            beachHeight = shape.beachHeight;
            maxHeight = shape.maxHeight;
            hasPonds = shape.pondCount > 0;
            if (patches == null) return;
            foreach (TerrainPatch patch in patches) if (patch.snow) snowfields.Add(new Vector3(patch.center.x, patch.flatRadius + patch.blend + 12f, patch.center.y));
        }

        bool Snowbound(float x, float z, float shade)
        {
            if (snowfields.Count == 0) return false;
            float ragged = (Patch(x, z, 0.05f, 83f) - 0.5f) * 22f + Jitter(shade, 6f);
            foreach (Vector3 field in snowfields)
            {
                float reach = field.y + ragged;
                float dx = x - field.x;
                float dz = z - field.z;
                if (reach > 0f && dx * dx + dz * dz < reach * reach) return true;
            }
            return false;
        }

        public Swatch Pick(float height, Vector3 normal, float x, float z, float roll, float shade, TerrainTraits traits)
        {
            float slope = Mathf.Acos(Mathf.Clamp(normal.y, -1f, 1f)) * Mathf.Rad2Deg;
            switch (biome)
            {
                case Biome.Tundra: return Tundra(height, slope, normal, x, z, roll, shade, traits);
                case Biome.Desert: return Desert(height, slope, normal, x, z, roll, shade, traits);
                case Biome.Cavern: return Cavern(height, slope, x, z, roll, shade, traits);
                default: return Island(height, slope, x, z, roll, shade, traits);
            }
        }

        float Patch(float x, float z, float scale, float offset) => noise.Sample01(x * scale + offset, z * scale - offset);

        float Jitter(float roll, float amount) => (roll - 0.5f) * amount;

        float Tone(float x, float z, float roll, float scale, float offset) => Patch(x, z, scale, offset) + Jitter(roll, 0.22f);

        Swatch Island(float height, float slope, float x, float z, float roll, float shade, TerrainTraits traits)
        {
            if (height < 0.15f) return roll < 0.75f ? Swatch.SandWet : Swatch.Sand;
            float rockLine = 44f + Jitter(shade, 6f) - traits.volcanic * 10f;
            if (slope > rockLine) return CliffRock(height, x, z, roll, traits);
            float pondEdge = hasPonds ? shape.PondEdgeDistance(x, z) : float.MaxValue;
            if (pondEdge < 2.5f && height < beachHeight + 1.6f) return roll < 0.55f ? Swatch.Sand : roll < 0.8f ? Swatch.SandWet : Swatch.Mud;
            if (height < beachHeight + Jitter(roll, 0.5f) && slope < 22f && traits.coastCliff < 0.4f) return roll < 0.07f ? Swatch.SandWet : Swatch.Sand;
            if (height < beachHeight + 0.7f && slope < 18f) return roll < 0.4f ? Swatch.Sand : Swatch.MeadowGrass;
            float tone = Tone(x, z, roll, 0.035f, 41f);
            if (traits.volcanic > 0.45f + Jitter(shade, 0.2f))
            {
                if (slope > 30f) return tone < 0.55f ? Swatch.Basalt : Swatch.Cinder;
                return tone < 0.3f ? Swatch.BasaltDark : tone < 0.66f ? Swatch.Cinder : Swatch.Scree;
            }
            if (slope > rockLine - 10f) return tone < 0.42f ? Swatch.JungleGrassDark : tone < 0.7f ? Swatch.MossRock : Swatch.BasaltLight;
            if (traits.volcanic > 0.15f + Jitter(shade, 0.15f)) return tone < 0.4f ? Swatch.GrassDark : tone < 0.72f ? Swatch.MossRock : Swatch.Scree;
            if (slope > 26f) return tone < 0.55f ? Swatch.JungleGrassDark : tone < 0.82f ? Swatch.GrassDark : Swatch.MossRock;
            float forest = Patch(x, z, 0.0105f, 17f) + Jitter(shade, 0.08f);
            if (traits.valley > 0.35f || forest > 0.66f) return roll < 0.72f ? Swatch.JungleGrass : roll < 0.92f ? Swatch.JungleGrassDark : Swatch.GrassDark;
            if (height > maxHeight * 0.45f && slope < 24f) return roll < 0.6f ? Swatch.MeadowGrass : roll < 0.85f ? Swatch.GrassMid : Swatch.Scree;
            if (slope > 18f) return roll < 0.75f ? Swatch.GrassMid : Swatch.GrassDark;
            float meadow = Patch(x, z, 0.0062f, 61f) + Jitter(shade, 0.1f);
            if (forest > 0.56f) return roll < 0.78f ? Swatch.GrassDark : Swatch.JungleGrass;
            if (meadow > 0.62f) return roll < 0.82f ? Swatch.MeadowGrass : Swatch.GrassLight;
            float dirt = Patch(x, z, 0.03f, 93f);
            if (dirt > 0.8f && roll < 0.35f) return Swatch.Dirt;
            if (meadow < 0.36f) return roll < 0.8f ? Swatch.GrassMid : Swatch.GrassDark;
            return roll < 0.8f ? Swatch.GrassLight : Swatch.GrassMid;
        }

        Swatch CliffRock(float height, float x, float z, float roll, TerrainTraits traits)
        {
            float tone = Patch(x, z, 0.045f, 23f) + (roll - 0.5f) * 0.35f;
            if (traits.volcanic < 0.3f && tone < 0.3f) return roll < 0.6f ? Swatch.MossRock : Swatch.Basalt;
            if (tone < 0.42f) return Swatch.BasaltDark;
            if (tone > 0.66f) return Swatch.BasaltLight;
            return Swatch.Basalt;
        }

        Swatch Tundra(float height, float slope, Vector3 normal, float x, float z, float roll, float shade, TerrainTraits traits)
        {
            float pondEdge = hasPonds ? shape.PondEdgeDistance(x, z) : float.MaxValue;
            if (pondEdge < -0.6f) return roll < 0.16f ? Swatch.IceDark : Swatch.Ice;
            if (pondEdge < 1.8f) return roll < 0.5f ? Swatch.IceDark : Swatch.SnowShadow;
            if (height < 0.15f) return roll < 0.6f ? Swatch.Gravel : Swatch.TundraRock;
            float rockLine = 43f + Jitter(shade, 6f);
            if (slope > rockLine)
            {
                float wobble = noise.Sample(x * 0.03f + 11f, z * 0.03f + 5f) * 2.5f;
                int band = Mathf.FloorToInt((height + wobble) / 5f);
                bool dark = ((band % 3) + 3) % 3 == 0;
                return roll < 0.86f ? (dark ? Swatch.SlateDark : Swatch.SlateRock) : (dark ? Swatch.SlateRock : Swatch.TundraRock);
            }
            if (traits.glacier > 0.5f && slope < 25f)
            {
                float crevasse = Mathf.Abs(noise.Sample(x * 0.045f + 3f, z * 0.012f + 9f));
                if (crevasse < 0.06f) return Swatch.GlacierBlue;
                return roll < 0.75f ? Swatch.GlacierIce : roll < 0.9f ? Swatch.SnowMid : Swatch.GlacierBlue;
            }
            float tone = Tone(x, z, roll, 0.04f, 37f);
            if (slope > rockLine - 9f) return tone < 0.48f ? Swatch.SlateRock : tone < 0.62f ? Swatch.TundraRock : Swatch.SnowShadow;
            if (height < beachHeight + Jitter(roll, 0.4f)) return roll < 0.45f ? Swatch.Gravel : roll < 0.75f ? Swatch.SnowShadow : Swatch.TundraRock;
            bool lee = normal.x * 0.62f + normal.z * 0.4f > 0.1f;
            if (height > maxHeight * 0.55f)
            {
                if (slope > 28f) return tone < 0.36f ? Swatch.SlateRock : lee ? Swatch.SnowShadow : Swatch.SnowMid;
                return lee ? (roll < 0.6f ? Swatch.SnowShadow : Swatch.SnowMid) : (roll < 0.7f ? Swatch.Snow : Swatch.SnowMid);
            }
            float moss = Patch(x, z, 0.0085f, 29f) + Jitter(shade, 0.1f);
            if (height < maxHeight * 0.3f && slope < 20f && moss > 0.6f && !Snowbound(x, z, shade)) return roll < 0.5f ? Swatch.TundraMoss : roll < 0.8f ? Swatch.FrozenGrass : Swatch.SnowShadow;
            if (slope > 24f) return tone < 0.3f ? Swatch.TundraRock : lee ? Swatch.SnowShadow : Swatch.SnowMid;
            float drift = Patch(x, z, 0.02f, 47f) + Jitter(shade, 0.12f);
            if (lee || drift > 0.68f) return roll < 0.78f ? Swatch.SnowMid : Swatch.SnowShadow;
            return roll < 0.86f ? Swatch.Snow : Swatch.SnowMid;
        }

        Swatch Desert(float height, float slope, Vector3 normal, float x, float z, float roll, float shade, TerrainTraits traits)
        {
            if (height < 0.15f) return roll < 0.7f ? Swatch.SandWet : Swatch.Sand;
            if (hasPonds)
            {
                float pondEdge = shape.PondEdgeDistance(x, z);
                if (pondEdge < 1.2f && height < 1.4f) return roll < 0.6f ? Swatch.SandWet : Swatch.Mud;
                if (pondEdge < 7.5f + Jitter(roll, 2f) && slope < 28f) return roll < 0.5f ? Swatch.OasisGrass : roll < 0.8f ? Swatch.GrassMid : Swatch.GrassDark;
            }
            float rockLine = 42f + Jitter(shade, 6f);
            if (slope > rockLine)
            {
                float wobble = noise.Sample(x * 0.025f + 13f, z * 0.025f + 2f) * 1.6f;
                int band = Mathf.FloorToInt((height + wobble) / 3.4f);
                if (noise.Sample01(x * 0.21f + 3f, z * 0.21f + 1f) > 0.74f && roll < 0.6f) return Swatch.DesertVarnish;
                switch (((band % 5) + 5) % 5)
                {
                    case 0: return roll < 0.8f ? Swatch.RedRock : Swatch.RedRockDark;
                    case 1: return roll < 0.8f ? Swatch.Sandstone : Swatch.RedRock;
                    case 2: return roll < 0.8f ? Swatch.RedRockDark : Swatch.SandstoneDark;
                    case 3: return roll < 0.8f ? Swatch.PaleRock : Swatch.Sandstone;
                    default: return roll < 0.8f ? Swatch.Clay : Swatch.RedRock;
                }
            }
            if (slope > rockLine - 10f) return roll < 0.45f ? Swatch.Clay : roll < 0.8f ? Swatch.SandstoneDark : Swatch.RedRock;
            if (traits.plateau > 0.5f && height > 12f) return roll < 0.5f ? Swatch.PaleRock : roll < 0.8f ? Swatch.Sandstone : Swatch.Clay;
            if (traits.canyon > 0.55f && slope < 22f) return roll < 0.55f ? Swatch.Clay : roll < 0.85f ? Swatch.DesertSandDark : Swatch.RedRockDark;
            if (height < beachHeight + Jitter(roll, 0.5f) && slope < 20f) return roll < 0.08f ? Swatch.SandWet : Swatch.Sand;
            if (traits.mountain > 0.4f) return roll < 0.5f ? Swatch.Sandstone : roll < 0.8f ? Swatch.Clay : Swatch.DesertSandDark;
            if (traits.dune > 0.35f)
            {
                bool lee = normal.x * duneLeeX + normal.z * duneLeeZ > 0.06f;
                if (lee) return roll < 0.8f ? Swatch.DuneShadow : Swatch.DesertSandDark;
                return roll < 0.85f ? Swatch.DuneLight : Swatch.DesertSand;
            }
            float flats = Patch(x, z, 0.008f, 71f) + Jitter(shade, 0.1f);
            if (flats > 0.66f) return roll < 0.7f ? Swatch.DesertSandDark : Swatch.Clay;
            if (slope > 14f) return roll < 0.88f ? Swatch.DesertSand : Swatch.DesertSandDark;
            if (flats < 0.34f) return roll < 0.85f ? Swatch.DuneLight : Swatch.DesertSand;
            return roll < 0.88f ? Swatch.DesertSand : Swatch.DesertSandDark;
        }

        Swatch Cavern(float height, float slope, float x, float z, float roll, float shade, TerrainTraits traits)
        {
            float tone = Tone(x, z, roll, 0.034f, 57f);
            if (traits.valley > 0.5f && height >= 0.1f) return roll < 0.62f ? Swatch.CavernRockDark : roll < 0.9f ? Swatch.CavernRock : Swatch.CavernMossDark;
            if (height < 0.1f) return height < -5f ? (roll < 0.7f ? Swatch.CavernRockDark : Swatch.CavernMossDark) : roll < 0.6f ? Swatch.CavernRock : Swatch.CavernMossDark;
            float rockLine = 42f + Jitter(shade, 7f);
            bool nadir = traits.volcanic > 0.42f + Jitter(shade, 0.22f);
            bool geode = traits.glacier > 0.4f + Jitter(shade, 0.2f);
            bool fungus = traits.dune > 0.4f + Jitter(shade, 0.2f);
            if (slope > rockLine || traits.mountain > 0.42f + Jitter(shade, 0.16f))
            {
                float wobble = noise.Sample(x * 0.028f + 7f, z * 0.028f + 19f) * 2.6f;
                int band = Mathf.FloorToInt((height + wobble) / 5.5f);
                int layer = ((band % 4) + 4) % 4;
                if (nadir) return layer == 0 ? Swatch.NadirRedDark : roll < 0.7f ? Swatch.NadirCrust : Swatch.CavernRockDark;
                if (geode && layer == 2 && roll < 0.55f) return Swatch.GeodePurple;
                if (layer == 0) return roll < 0.8f ? Swatch.CavernRockDark : Swatch.CavernRock;
                if (layer == 2) return roll < 0.75f ? Swatch.CavernRock : Swatch.CavernRockLight;
                return roll < 0.8f ? Swatch.CavernRock : Swatch.CavernRockDark;
            }
            if (nadir) return tone < 0.36f ? Swatch.NadirCrust : tone < 0.6f ? Swatch.CavernRockDark : roll < 0.12f ? Swatch.NadirRedDark : Swatch.Cinder;
            if (traits.canyon > 0.5f) return tone < 0.5f ? Swatch.CavernRock : tone < 0.72f ? Swatch.CavernRockDark : Swatch.CavernMossDark;
            if (height < 1.5f + Jitter(roll, 0.5f)) return roll < 0.55f ? Swatch.CavernRockLight : roll < 0.8f ? Swatch.CavernRock : Swatch.CavernMossDark;
            if (slope > rockLine - 12f) return tone < 0.45f ? Swatch.CavernRock : tone < 0.75f ? Swatch.CavernMossDark : Swatch.CavernRockLight;
            if (geode)
            {
                if (tone < 0.34f) return Swatch.CavernRockDark;
                return roll < 0.1f ? Swatch.GeodePurple : tone < 0.62f ? Swatch.CavernRock : Swatch.CavernRockLight;
            }
            float trail = Mathf.Abs(noise.Sample(x * 0.0112f + 311f, z * 0.0112f + 97f)) + Jitter(roll, 0.05f);
            if (fungus)
            {
                if (trail < 0.05f) return roll < 0.5f ? Swatch.CavernRock : Swatch.CavernMossDark;
                return tone < 0.46f ? Swatch.CavernMossDark : tone < 0.78f ? Swatch.CavernMoss : Swatch.CavernGrass;
            }
            if (traits.plateau > 0.4f) return tone < 0.4f ? Swatch.CavernRock : tone < 0.7f ? Swatch.CavernRockLight : Swatch.CavernMossDark;
            float meadow = Patch(x, z, 0.0085f, 23f) + Jitter(shade, 0.1f) - Mathf.Max(0f, slope - 14f) * 0.012f;
            if (trail < 0.075f || meadow < 0.42f) return tone < 0.42f ? Swatch.CavernRockDark : tone < 0.72f ? Swatch.CavernRock : Swatch.CavernRockLight;
            if (meadow > 0.6f) return roll < 0.5f ? Swatch.CavernMoss : roll < 0.88f ? Swatch.CavernGrass : Swatch.CavernMossDark;
            return tone < 0.55f ? Swatch.CavernMossDark : tone < 0.86f ? Swatch.CavernMoss : Swatch.CavernRock;
        }

        float duneLeeX => shape.duneLee.x;

        float duneLeeZ => shape.duneLee.y;
    }
}
