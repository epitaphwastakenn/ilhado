using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class TerrainShape
    {
        enum ChannelKind
        {
            Valley,
            Canyon,
            Fjord,
            River
        }

        sealed class Spine
        {
            public readonly Vector2[] points;
            public readonly float[] along;
            public readonly float length;
            readonly float minX;
            readonly float minZ;
            readonly float maxX;
            readonly float maxZ;

            public Spine(List<Vector2> controls, float spacing)
            {
                var samples = new List<Vector2>();
                for (int i = 0; i < controls.Count - 1; i++)
                {
                    Vector2 p0 = controls[Mathf.Max(0, i - 1)];
                    Vector2 p1 = controls[i];
                    Vector2 p2 = controls[i + 1];
                    Vector2 p3 = controls[Mathf.Min(controls.Count - 1, i + 2)];
                    int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(p1, p2) / spacing));
                    for (int s = 0; s < steps; s++) samples.Add(CatmullRom(p0, p1, p2, p3, s / (float)steps));
                }
                samples.Add(controls[controls.Count - 1]);
                points = samples.ToArray();
                along = new float[points.Length];
                minX = maxX = points[0].x;
                minZ = maxZ = points[0].y;
                for (int i = 1; i < points.Length; i++)
                {
                    along[i] = along[i - 1] + Vector2.Distance(points[i - 1], points[i]);
                    minX = Mathf.Min(minX, points[i].x);
                    maxX = Mathf.Max(maxX, points[i].x);
                    minZ = Mathf.Min(minZ, points[i].y);
                    maxZ = Mathf.Max(maxZ, points[i].y);
                }
                length = Mathf.Max(0.01f, along[points.Length - 1]);
            }

            public bool Closest(float x, float z, float reach, out float distance, out int index, out float t)
            {
                distance = float.MaxValue;
                index = 0;
                t = 0f;
                if (x < minX - reach || x > maxX + reach || z < minZ - reach || z > maxZ + reach) return false;
                float best = reach * reach;
                bool found = false;
                for (int i = 0; i < points.Length - 1; i++)
                {
                    Vector2 a = points[i];
                    Vector2 b = points[i + 1];
                    float sx = b.x - a.x;
                    float sz = b.y - a.y;
                    float px = x - a.x;
                    float pz = z - a.y;
                    float lengthSquared = sx * sx + sz * sz;
                    float u = lengthSquared > 0.0001f ? (px * sx + pz * sz) / lengthSquared : 0f;
                    if (u < 0f) u = 0f;
                    else if (u > 1f) u = 1f;
                    float dx = px - sx * u;
                    float dz = pz - sz * u;
                    float squared = dx * dx + dz * dz;
                    if (squared >= best) continue;
                    best = squared;
                    index = i;
                    t = u;
                    found = true;
                }
                if (found) distance = Mathf.Sqrt(best);
                return found;
            }

            public float Along(int index, float t) => along[index] + (along[index + 1] - along[index]) * t;

            static Vector2 CatmullRom(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
            {
                float t2 = t * t;
                float t3 = t2 * t;
                return 0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3);
            }
        }

        sealed class Ridge
        {
            public Spine spine;
            public float[] crest;
            public float[] width;
            public float reach;
            public float detail;
            public float profile;
            public float bands;
            public float bandStep;
        }

        sealed class Massif
        {
            public Vector2 center;
            public float radius;
            public float height;
            public float exponent;
            public float crater;
            public float craterDepth;
            public float gullies;
            public float bands;
            public float bandStep;
            public float phase;
            public bool volcano;
        }

        sealed class Plateau
        {
            public Vector2 center;
            public float radius;
            public float height;
            public float cliffWidth;
            public float talus;
            public float talusWidth;
            public float outline;
            public float rampAngle;
            public float rampCos = -2f;
            public float rampLength;
            public int steps;
            public float phase;
            public float tiltX;
            public float tiltZ;
            public float elongation;
            public float axisCos = 1f;
            public float axisSin;
            public bool glacier;
        }

        sealed class Channel
        {
            public Spine spine;
            public float[] floor;
            public float[] depth;
            public float floorWidth;
            public float wallWidth;
            public float wallPower;
            public float reach;
            public float phase;
            public int steps;
            public ChannelKind kind;
            public bool sea => kind == ChannelKind.Fjord || kind == ChannelKind.River;
        }

        readonly List<Ridge> ridges = new List<Ridge>();
        readonly List<Massif> massifs = new List<Massif>();
        readonly List<Plateau> plateaus = new List<Plateau>();
        readonly List<Channel> channels = new List<Channel>();
        float lowlandBase = 1.5f;
        float lowlandRelief = 8f;
        float lowlandRoll = 5f;
        float hillHeight = 18f;
        float hillThreshold = 0.55f;
        float detailScale = 0.009f;
        float duneHeight;
        float duneThreshold = 2f;
        float roughness = 2f;
        float gentleTarget = 0.47f;

        public void Roughen(float[] heights, int verts, float step, float origin)
        {
            var source = (float[])heights.Clone();
            float floor = seaLevel + beachHeight + 1f;
            Parallel.For(1, verts - 1, j =>
            {
                float z = origin + j * step;
                for (int i = 1; i < verts - 1; i++)
                {
                    int k = j * verts + i;
                    float height = source[k];
                    if (height < floor) continue;
                    float gradientX = (source[k + 1] - source[k - 1]) * 0.5f / step;
                    float gradientZ = (source[k + verts] - source[k - verts]) * 0.5f / step;
                    float weight = SmoothStep01((Mathf.Sqrt(gradientX * gradientX + gradientZ * gradientZ) - 0.75f) / 0.9f);
                    if (weight <= 0f) continue;
                    float x = origin + i * step;
                    if (rivers.Count > 0 && NearStream(x, z, streamHalf + 3f)) continue;
                    float bump = noise.Sample(x * 0.13f + 71f, z * 0.13f - 29f) + 0.5f * noise.Sample(x * 0.31f - 13f, z * 0.31f + 47f);
                    heights[k] = height + weight * roughness * bump;
                }
            });
        }

        float LandHeight(float x, float z, ref TerrainTraits traits)
        {
            float height = Lowland(x, z) + Hills(x, z);
            float dunes = duneHeight > 0f ? Dunes(x, z, ref traits) : 0f;
            float warpX = x + noise.Sample(x * 0.0075f + warpOffset.x + 7f, z * 0.0075f + warpOffset.y + 3f) * 26f;
            float warpZ = z + noise.Sample(x * 0.0075f + warpOffset.y + 13f, z * 0.0075f + warpOffset.x + 29f) * 26f;
            float detail = -1f;
            float mountain = 0f;
            for (int i = 0; i < ridges.Count; i++) mountain = Mathf.Max(mountain, RidgeHeight(ridges[i], warpX, warpZ, ref detail, ref traits));
            for (int i = 0; i < massifs.Count; i++) mountain = Mathf.Max(mountain, MassifHeight(massifs[i], warpX, warpZ, ref detail, ref traits));
            height += mountain + dunes * (1f - SmoothStep01(mountain / 12f));
            traits.mountain = Mathf.Clamp01(mountain / 35f);
            for (int i = 0; i < plateaus.Count; i++) height = Mathf.Max(height, PlateauHeight(plateaus[i], x, z, ref traits));
            for (int i = 0; i < channels.Count; i++)
            {
                if (!channels[i].sea) height = Carve(channels[i], x, z, height, ref traits);
            }
            return height;
        }

        float Lowland(float x, float z)
        {
            float broad = noise.Fbm(x * 0.0026f + baseOffset.x, z * 0.0026f + baseOffset.y, 3, 0.5f, 2.1f);
            float middle = noise.Fbm(x * 0.0078f + baseOffset.y + 40f, z * 0.0078f + baseOffset.x + 40f, 2, 0.5f, 2.1f);
            float fine = noise.Sample(x * 0.021f + baseOffset.y, z * 0.021f + baseOffset.x);
            return beachHeight + lowlandBase + lowlandRelief * Mathf.Clamp01(0.5f + broad * 0.9f) + middle * lowlandRoll + fine * 0.35f;
        }

        float Hills(float x, float z)
        {
            if (hillHeight <= 0f) return 0f;
            float mask = SmoothStep01((noise.Sample01(x * 0.0022f + maskOffset.x, z * 0.0022f + maskOffset.y) - hillThreshold) / 0.2f);
            if (mask <= 0f) return 0f;
            float shape = Mathf.Clamp01(0.5f + noise.Fbm(x * 0.0068f + ridgeOffset.y, z * 0.0068f + ridgeOffset.x, 3, 0.5f, 2.05f) * 1.15f);
            return mask * hillHeight * shape * shape;
        }

        float Detail(float x, float z, ref float detail)
        {
            if (detail < 0f) detail = noise.Ridged(x * detailScale + ridgeOffset.x, z * detailScale + ridgeOffset.y, 3);
            return detail;
        }

        float RidgeHeight(Ridge ridge, float x, float z, ref float detail, ref TerrainTraits traits)
        {
            if (!ridge.spine.Closest(x, z, ridge.reach, out float distance, out int index, out float t)) return 0f;
            float width = Mathf.Lerp(ridge.width[index], ridge.width[index + 1], t);
            if (distance >= width) return 0f;
            float crest = Mathf.Lerp(ridge.crest[index], ridge.crest[index + 1], t);
            if (crest <= 0.01f) return 0f;
            float across = distance / width;
            float envelope = crest * Mathf.Lerp(1f - SmoothStep01(across), Mathf.Pow(1f - across, ridge.profile), 0.65f);
            float structure = 0.4f + 0.6f * Detail(x, z, ref detail);
            float foot = SmoothStep01((1f - across) / 0.35f);
            float height = envelope * Mathf.Lerp(1f, structure, ridge.detail * foot);
            if (ridge.bands > 0f) height = Band(height, ridge.bands, ridge.bandStep, across, x, z, ref traits);
            return height;
        }

        float MassifHeight(Massif massif, float x, float z, ref float detail, ref TerrainTraits traits)
        {
            float dx = x - massif.center.x;
            float dz = z - massif.center.y;
            float reach = massif.radius * 1.2f;
            float squared = dx * dx + dz * dz;
            if (squared >= reach * reach) return 0f;
            float radius = Mathf.Sqrt(squared);
            float cos = radius > 0.001f ? dx / radius : 1f;
            float sin = radius > 0.001f ? dz / radius : 0f;
            float outline = 1f + 0.15f * noise.Sample(massif.phase + cos * 1.4f, massif.phase * 0.7f + sin * 1.4f);
            float a = radius / (massif.radius * outline);
            if (a >= 1f) return 0f;
            float height = massif.height * Mathf.Pow(1f - a, massif.exponent);
            if (massif.crater > 0f)
            {
                if (a < massif.crater)
                {
                    float u = a / massif.crater;
                    height = massif.height * Mathf.Pow(1f - massif.crater, massif.exponent) - massif.craterDepth * (1f - u * u * u);
                }
                float lip = (a - massif.crater) / (massif.crater * 0.4f);
                height += massif.height * 0.03f * Mathf.Exp(-lip * lip);
            }
            float flank = Mathf.Clamp01(a * (1f - a) * 4f) * SmoothStep01((a - massif.crater) / 0.08f);
            float gully = 1f - Mathf.Abs(noise.Sample(massif.phase + 40f + cos * 3.4f + radius * 0.003f, massif.phase + 70f + sin * 3.4f));
            height *= 1f - massif.gullies * (1f - gully) * flank;
            height *= 1f - 0.16f * (1f - Detail(x, z, ref detail)) * flank;
            if (massif.bands > 0f) height = Band(height, massif.bands, massif.bandStep, a, x, z, ref traits);
            if (massif.volcano) traits.volcanic = Mathf.Max(traits.volcanic, SmoothStep01((0.42f - a) / 0.16f));
            return height;
        }

        float Band(float height, float strength, float step, float across, float x, float z, ref TerrainTraits traits)
        {
            float mask = strength * SmoothStep01((noise.Sample01(x * 0.0062f + cliffOffset.y, z * 0.0062f + cliffOffset.x) - 0.5f) / 0.14f);
            mask *= SmoothStep01((across - 0.12f) / 0.12f) * SmoothStep01((0.9f - across) / 0.14f);
            if (mask <= 0f) return height;
            traits.bands = Mathf.Max(traits.bands, mask);
            float offset = noise.Sample(x * 0.011f + cliffOffset.x, z * 0.011f + cliffOffset.y) * step * 0.6f;
            return Mathf.Lerp(height, Terrace(height + offset, step, 0.34f) - offset, mask);
        }

        float PlateauHeight(Plateau plateau, float x, float z, ref TerrainTraits traits)
        {
            float dx = x - plateau.center.x;
            float dz = z - plateau.center.y;
            float reach = plateau.radius * (1f + plateau.outline + plateau.elongation) + plateau.cliffWidth + Mathf.Max(plateau.talusWidth, plateau.rampLength);
            float squared = dx * dx + dz * dz;
            if (squared >= reach * reach) return 0f;
            float radius = Mathf.Sqrt(squared);
            float cos = radius > 0.001f ? dx / radius : 1f;
            float sin = radius > 0.001f ? dz / radius : 0f;
            float shape = noise.Sample(plateau.phase + cos * 1.6f, plateau.phase * 0.6f + sin * 1.6f) * 0.75f + noise.Sample(plateau.phase + 50f + cos * 4.2f, plateau.phase + 20f + sin * 4.2f) * 0.25f;
            float stretch = plateau.elongation * ((cos * cos - sin * sin) * plateau.axisCos + 2f * sin * cos * plateau.axisSin);
            float edge = plateau.radius * (1f + plateau.outline * shape + stretch);
            float outside = radius - edge + noise.Sample(x * 0.085f + plateau.phase, z * 0.085f - plateau.phase) * 3.2f;
            float top = plateau.height + noise.Sample(x * 0.02f + plateau.phase, z * 0.02f) * 0.9f + dx * plateau.tiltX + dz * plateau.tiltZ;
            float height;
            if (outside <= 0f)
            {
                height = top;
                float inner = SmoothStep01(-outside / 8f);
                traits.plateau = Mathf.Max(traits.plateau, inner);
                if (plateau.glacier) traits.glacier = Mathf.Max(traits.glacier, inner);
            }
            else if (outside < plateau.cliffWidth)
            {
                height = Mathf.Lerp(top, top * plateau.talus, Steps(outside / plateau.cliffWidth, plateau.steps));
            }
            else
            {
                float u = (outside - plateau.cliffWidth) / plateau.talusWidth;
                height = u >= 1f ? 0f : top * plateau.talus * (1f - u) * (1f - u);
            }
            if (plateau.rampCos > -1.5f && outside > 0f)
            {
                float facing = cos * Mathf.Cos(plateau.rampAngle) + sin * Mathf.Sin(plateau.rampAngle);
                if (facing > plateau.rampCos)
                {
                    float blend = SmoothStep01((facing - plateau.rampCos) / 0.07f);
                    float ramp = top * SmoothStep01(1f - outside / plateau.rampLength);
                    height = Mathf.Max(height, Mathf.Lerp(height, ramp, blend));
                }
            }
            return height;
        }

        float Carve(Channel channel, float x, float z, float height, ref TerrainTraits traits)
        {
            if (!channel.spine.Closest(x, z, channel.reach, out float distance, out int index, out float t)) return height;
            float floor = Mathf.Lerp(channel.floor[index], channel.floor[index + 1], t);
            if (height <= floor) return height;
            float along = channel.spine.Along(index, t);
            float floorWidth = channel.floorWidth * (0.8f + 0.4f * noise.Sample01(channel.phase + along * 0.018f, channel.phase + 3f));
            float u = (distance - floorWidth) / channel.wallWidth;
            if (u >= 1f) return height;
            float keep = u <= 0f ? 0f : WallProfile(channel, u);
            float carved = floor + (height - floor) * keep;
            if (channel.depth != null) carved = Mathf.Max(height - Mathf.Lerp(channel.depth[index], channel.depth[index + 1], t) * (1f - keep), floor);
            float depth = 1f - keep;
            switch (channel.kind)
            {
                case ChannelKind.Canyon:
                    traits.canyon = Mathf.Max(traits.canyon, depth);
                    break;
                case ChannelKind.Valley:
                    traits.valley = Mathf.Max(traits.valley, depth);
                    break;
                default:
                    traits.valley = Mathf.Max(traits.valley, depth * 0.6f);
                    break;
            }
            return carved;
        }

        float ChannelDepthMask(Channel channel, float x, float z)
        {
            if (!channel.spine.Closest(x, z, channel.reach, out float distance, out int index, out float t)) return 0f;
            float u = (distance - channel.floorWidth) / channel.wallWidth;
            return u <= 0f ? 1f : u >= 1f ? 0f : 1f - WallProfile(channel, u);
        }

        static float WallProfile(Channel channel, float u)
        {
            switch (channel.kind)
            {
                case ChannelKind.Canyon: return Steps(u, channel.steps);
                case ChannelKind.Fjord: return Mathf.Pow(u, channel.wallPower);
                default: return SmoothStep01(u);
            }
        }

        float CarveSeaChannels(float x, float z, float elevation, ref TerrainTraits traits)
        {
            for (int i = 0; i < channels.Count; i++)
            {
                if (channels[i].sea) elevation = Carve(channels[i], x, z, elevation, ref traits);
            }
            return elevation;
        }

        float Dunes(float x, float z, ref TerrainTraits traits)
        {
            float mask = SmoothStep01((noise.Sample01(x * 0.0024f + duneOffset.x, z * 0.0024f + duneOffset.y) - duneThreshold) / 0.16f);
            if (mask <= 0f) return 0f;
            float warp = noise.Sample(x * 0.009f + warpOffset.x, z * 0.009f + warpOffset.y) * 1.6f;
            float along = (x * duneDirection.x + z * duneDirection.y) * 0.015f + warp;
            float phase = along - Mathf.Floor(along);
            float profile = phase < 0.76f ? SmoothStep01(phase / 0.76f) : 1f - SmoothStep01((phase - 0.76f) / 0.24f);
            float variation = 0.55f + 0.45f * noise.Sample01(x * 0.017f + duneOffset.y, z * 0.017f + duneOffset.x);
            traits.dune = Mathf.Max(traits.dune, mask);
            return duneHeight * mask * profile * variation;
        }

        static float Terrace(float height, float step, float sharp)
        {
            float scaled = height / step;
            float level = Mathf.Floor(scaled);
            float fraction = scaled - level;
            float rise = SmoothStep01((fraction - (1f - sharp)) / sharp);
            return (level + fraction * 0.2f + rise * 0.8f) * step;
        }

        static float Steps(float u, int steps)
        {
            if (steps <= 1) return SmoothStep01(u);
            float scaled = Mathf.Clamp01(u) * steps;
            float level = Mathf.Min(Mathf.Floor(scaled), steps - 1);
            float fraction = scaled - level;
            return (level + SmoothStep01(fraction * 1.6f)) / steps;
        }
    }
}
