using System;
using System.Collections.Generic;

namespace Ilhado.EditorTools
{
    public static class FluidNoise
    {
        static uint Mix(int x, int y, int z, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393) ^ (uint)(y * 668265263) ^ (uint)(z * 2147483647) ^ (uint)(seed * 1274126177);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                h *= 2246822519u;
                return h ^ (h >> 13);
            }
        }

        static float Corner(int x, int y, int z, int seed) => (Mix(x, y, z, seed) & 0xFFFFFF) / 16777216f * 2f - 1f;

        public static float Value(float x, float y, float z, int seed)
        {
            int ix = (int)MathF.Floor(x);
            int iy = (int)MathF.Floor(y);
            int iz = (int)MathF.Floor(z);
            float fx = x - ix;
            float fy = y - iy;
            float fz = z - iz;
            fx = fx * fx * fx * (fx * (fx * 6f - 15f) + 10f);
            fy = fy * fy * fy * (fy * (fy * 6f - 15f) + 10f);
            fz = fz * fz * fz * (fz * (fz * 6f - 15f) + 10f);
            float a = Lerp(Corner(ix, iy, iz, seed), Corner(ix + 1, iy, iz, seed), fx);
            float b = Lerp(Corner(ix, iy + 1, iz, seed), Corner(ix + 1, iy + 1, iz, seed), fx);
            float c = Lerp(Corner(ix, iy, iz + 1, seed), Corner(ix + 1, iy, iz + 1, seed), fx);
            float d = Lerp(Corner(ix, iy + 1, iz + 1, seed), Corner(ix + 1, iy + 1, iz + 1, seed), fx);
            return Lerp(Lerp(a, b, fy), Lerp(c, d, fy), fz);
        }

        public static float Fractal(float x, float y, float z, int octaves, int seed)
        {
            float sum = 0f;
            float amplitude = 0.5f;
            for (int i = 0; i < octaves; i++)
            {
                sum += Value(x, y, z, seed + i * 101) * amplitude;
                x = x * 2.03f + 11.3f;
                y = y * 2.03f + 5.7f;
                z = z * 2.03f + 19.1f;
                amplitude *= 0.5f;
            }
            return sum;
        }

        static float Lerp(float a, float b, float t) => a + (b - a) * t;

        static float Wrapped(float x, float y, float z, int period, int seed)
        {
            int ix = (int)MathF.Floor(x);
            int iy = (int)MathF.Floor(y);
            int iz = (int)MathF.Floor(z);
            float fx = x - ix;
            float fy = y - iy;
            float fz = z - iz;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            fz = fz * fz * (3f - 2f * fz);
            int x0 = Wrap(ix, period);
            int x1 = Wrap(ix + 1, period);
            int y0 = Wrap(iy, period);
            int y1 = Wrap(iy + 1, period);
            int z0 = Wrap(iz, period);
            int z1 = Wrap(iz + 1, period);
            float a = Lerp(Corner(x0, y0, z0, seed), Corner(x1, y0, z0, seed), fx);
            float b = Lerp(Corner(x0, y1, z0, seed), Corner(x1, y1, z0, seed), fx);
            float c = Lerp(Corner(x0, y0, z1, seed), Corner(x1, y0, z1, seed), fx);
            float d = Lerp(Corner(x0, y1, z1, seed), Corner(x1, y1, z1, seed), fx);
            return Lerp(Lerp(a, b, fy), Lerp(c, d, fy), fz);
        }

        static int Wrap(int value, int period) => ((value % period) + period) % period;

        public static float[] Swirl(int size, int seed)
        {
            var potential = new float[3][];
            for (int axis = 0; axis < 3; axis++)
            {
                potential[axis] = new float[size * size * size];
                for (int z = 0; z < size; z++)
                {
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            float value = Wrapped(x * 4f / size, y * 4f / size, z * 4f / size, 4, seed + axis * 31) + Wrapped(x * 8f / size, y * 8f / size, z * 8f / size, 8, seed + axis * 31 + 7) * 0.5f;
                            potential[axis][x + size * (y + size * z)] = value;
                        }
                    }
                }
            }
            var field = new float[size * size * size * 3];
            float peak = 0.0001f;
            int mask = size - 1;
            for (int z = 0; z < size; z++)
            {
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float Slope(int of, int along)
                        {
                            int hx = along == 0 ? 1 : 0;
                            int hy = along == 1 ? 1 : 0;
                            int hz = along == 2 ? 1 : 0;
                            return potential[of][((x + hx) & mask) + size * (((y + hy) & mask) + size * ((z + hz) & mask))] - potential[of][((x - hx) & mask) + size * (((y - hy) & mask) + size * ((z - hz) & mask))];
                        }
                        int i = (x + size * (y + size * z)) * 3;
                        field[i] = Slope(2, 1) - Slope(1, 2);
                        field[i + 1] = Slope(0, 2) - Slope(2, 0);
                        field[i + 2] = Slope(1, 0) - Slope(0, 1);
                        peak = MathF.Max(peak, MathF.Abs(field[i]));
                    }
                }
            }
            for (int i = 0; i < field.Length; i++) field[i] /= peak;
            return field;
        }
    }

    public sealed class FlameSpec
    {
        public int unit = 64;
        public int nx = 64;
        public int ny = 128;
        public int nz = 64;
        public int width = 96;
        public int height = 192;
        public int frames = 64;
        public float seconds = 2.1f;
        public float warm = 1.6f;
        public float burnerX = 0.27f;
        public float burnerZ = 0.27f;
        public float lick = 8.5f;
        public float fullness = 0.35f;
        public float heatLoss = 1.5f;
        public float cropX = 0.72f;
        public float cropTop = 0.86f;
        public int seed = 3;
    }

    public static class FluidRecipes
    {
        public static List<SmokeFrame> Blast(int cells, int pixels, int frames, float seconds, float warp, int seed)
        {
            var volume = new FluidVolume(cells, cells, cells)
            {
                buoyancy = 0.95f * cells,
                weight = 0.14f * cells,
                confinement = 0.26f * cells,
                drag = 0.8f,
                heatLoss = 0.75f,
                heatRadiation = 0.7f,
                smokeLoss = 0.3f,
                burnRate = 7f,
                heatYield = 0.7f,
                smokeYield = 1.3f,
                expand = 2.7f
            };
            float centerX = cells * 0.5f;
            float centerY = cells * 0.37f;
            float centerZ = cells * 0.5f;
            float radius = cells * 0.118f;
            float[] swirl = FluidNoise.Swirl(32, seed + 77);
            for (int z = 0; z < cells; z++)
            {
                for (int y = 0; y < cells; y++)
                {
                    for (int x = 0; x < cells; x++)
                    {
                        float dx = (x - centerX) / radius;
                        float dy = (y - centerY) / radius;
                        float dz = (z - centerZ) / radius;
                        float distance = MathF.Sqrt(dx * dx + dy * dy + dz * dz);
                        if (distance > 2.2f) continue;
                        float inverse = 1f / MathF.Max(0.001f, distance);
                        float bump = FluidNoise.Fractal(dx * inverse * 1.7f + 7f, dy * inverse * 1.7f, dz * inverse * 1.7f, 4, seed);
                        float edge = 1f + bump * 0.75f;
                        float inside = Math.Clamp((edge - distance) * 3.5f, 0f, 1f);
                        int i = volume.Index(x, y, z);
                        float grain = FluidNoise.Fractal(x * 22f / cells, y * 22f / cells, z * 22f / cells, 3, seed + 5);
                        volume.fuel[i] = inside * Math.Clamp(1f + 1.3f * grain, 0.2f, 1.8f);
                        volume.heat[i] = inside * Math.Clamp(1f + 1.1f * grain, 0.3f, 1.8f);
                        float kick = inside * cells * (0.4f + 0.8f * bump);
                        volume.velocityX[i] = dx * inverse * kick;
                        volume.velocityY[i] = dy * inverse * kick + inside * cells * 0.1f;
                        volume.velocityZ[i] = dz * inverse * kick;
                    }
                }
            }
            var camera = new SmokeCamera(volume) { extinction = 30f / cells, shadow = 15f / cells, glowGain = 26f / cells, glowPower = 3.2f, heatFloor = 0.03f, glowCover = 0f };
            var result = new List<SmokeFrame>();
            float clock = 0f;
            for (int f = 0; f < frames; f++)
            {
                float goal = seconds * MathF.Pow((f + 0.6f) / frames, warp);
                while (clock < goal - 0.00001f)
                {
                    float dt = Math.Min(goal - clock, clock < 0.25f ? 1f / 160f : 1f / 90f);
                    float vigor = MathF.Exp(-clock * 1.6f);
                    volume.Stir(swirl, 32, cells * 0.42f, cells * 7f * vigor, clock * 9f, dt);
                    volume.Stir(swirl, 32, cells * 0.19f, cells * 5f * vigor, clock * 17f + 9f, dt);
                    volume.Step(dt);
                    clock += dt;
                }
                SmokeFrame shot = camera.Shoot(pixels, pixels);
                float age = clock / seconds;
                Balance(shot, 1.25f * MathF.Exp(-age * 5.2f) + 0.12f * MathF.Exp(-age * 2.2f), 1f + 0.5f * Math.Min(1f, age * 6f));
                shot.Soften(0.07f, 0.09f, 0.05f);
                shot.Bleed(10);
                result.Add(shot);
            }
            return result;
        }

        public static List<SmokeFrame> Flame(FlameSpec spec)
        {
            int cells = spec.unit;
            var volume = new FluidVolume(spec.nx, spec.ny, spec.nz)
            {
                floor = true,
                buoyancy = 8.5f * cells,
                weight = 0f,
                confinement = 0.7f * cells,
                drag = 0.5f,
                heatLoss = spec.heatLoss,
                heatRadiation = 0.9f,
                smokeLoss = 1.6f,
                burnRate = 4.2f,
                heatYield = 1.1f,
                smokeYield = 0.3f,
                expand = 0.7f,
                ignition = 0.05f
            };
            float[] swirl = FluidNoise.Swirl(32, spec.seed + 13);
            var camera = new SmokeCamera(volume) { extinction = 6f / cells, shadow = 4f / cells, glowGain = 3.6f / cells, glowPower = 2.2f, heatFloor = 0.16f, glowCover = 0.35f, cropX = spec.cropX, cropTop = spec.cropTop };
            int blend = spec.frames / 4;
            int total = spec.frames + blend;
            var shots = new List<SmokeFrame>();
            float clock = 0f;
            for (int f = 0; f < total; f++)
            {
                float goal = spec.warm + spec.seconds * f / spec.frames;
                while (clock < goal - 0.00001f)
                {
                    float dt = Math.Min(goal - clock, 1f / 80f);
                    Feed(volume, spec, clock);
                    volume.Stir(swirl, 32, cells * 0.9f, cells * 5f, clock * 14f, dt);
                    volume.Stir(swirl, 32, cells * 0.4f, cells * 4f, clock * 26f + 5f, dt);
                    volume.Step(dt);
                    clock += dt;
                }
                SmokeFrame shot = camera.Shoot(spec.width, spec.height);
                shot.Soften(0.05f, 0.06f, 0.09f);
                shots.Add(shot);
            }
            var result = new List<SmokeFrame>();
            for (int f = 0; f < spec.frames; f++)
            {
                SmokeFrame shot = shots[f + blend];
                int over = f - (spec.frames - blend);
                if (over >= 0) shot = Cross(shot, shots[over], (over + 1f) / (blend + 1f));
                result.Add(shot);
            }
            return result;
        }

        public static List<SmokeFrame> Puff(int cells, int pixels, int frames, float seconds, int seed)
        {
            var volume = new FluidVolume(cells, cells, cells)
            {
                buoyancy = 0.9f * cells,
                weight = 0f,
                confinement = 0.3f * cells,
                drag = 0.9f,
                heatLoss = 1f,
                smokeLoss = 0.05f,
                burnRate = 9f,
                heatYield = 0.1f,
                smokeYield = 0.25f,
                ignition = 0.02f,
                expand = 2.2f
            };
            float centerX = cells * 0.5f;
            float centerY = cells * 0.42f;
            float centerZ = cells * 0.5f;
            float radius = cells * 0.15f;
            float[] swirl = FluidNoise.Swirl(32, seed + 41);
            for (int z = 0; z < cells; z++)
            {
                for (int y = 0; y < cells; y++)
                {
                    for (int x = 0; x < cells; x++)
                    {
                        float dx = (x - centerX) / radius;
                        float dy = (y - centerY) / radius;
                        float dz = (z - centerZ) / radius;
                        float distance = MathF.Sqrt(dx * dx + dy * dy + dz * dz);
                        if (distance > 2f) continue;
                        float inverse = 1f / MathF.Max(0.001f, distance);
                        float bump = FluidNoise.Fractal(dx * inverse * 1.6f + 3f, dy * inverse * 1.6f, dz * inverse * 1.6f, 4, seed);
                        float inside = Math.Clamp((1f + bump * 0.55f - distance) * 3f, 0f, 1f);
                        int i = volume.Index(x, y, z);
                        float grain = FluidNoise.Fractal(x * 16f / cells, y * 16f / cells, z * 16f / cells, 3, seed + 5);
                        volume.smoke[i] = inside * Math.Clamp(1f + 0.9f * grain, 0.4f, 1.6f);
                        volume.fuel[i] = inside * Math.Clamp(0.8f + 1.2f * grain, 0.1f, 1.6f);
                        volume.heat[i] = inside * Math.Clamp(0.8f + 0.9f * grain, 0.1f, 1.5f);
                        float kick = inside * cells * (0.2f + 0.5f * bump);
                        volume.velocityX[i] = dx * inverse * kick;
                        volume.velocityY[i] = dy * inverse * kick;
                        volume.velocityZ[i] = dz * inverse * kick;
                    }
                }
            }
            var camera = new SmokeCamera(volume) { extinction = 34f / cells, shadow = 17f / cells, glowGain = 0f };
            var result = new List<SmokeFrame>();
            float clock = 0f;
            for (int f = 0; f < frames; f++)
            {
                float goal = 0.12f + seconds * MathF.Pow((f + 0.5f) / frames, 1.35f);
                while (clock < goal - 0.00001f)
                {
                    float dt = Math.Min(goal - clock, 1f / 90f);
                    float vigor = MathF.Exp(-clock * 0.8f);
                    volume.Stir(swirl, 32, cells * 0.45f, cells * 1.8f * vigor, clock * 7f, dt);
                    volume.Stir(swirl, 32, cells * 0.2f, cells * 2.6f * vigor, clock * 12f + 9f, dt);
                    volume.Step(dt);
                    clock += dt;
                }
                camera.extinction = (34f * MathF.Exp(-1.9f * f / frames) + 2f) / cells;
                camera.shadow = (15f * MathF.Exp(-1.2f * f / frames) + 2f) / cells;
                SmokeFrame shot = camera.Shoot(pixels, pixels);
                shot.Soften(0.07f, 0.07f, 0.07f);
                shot.Bleed(10);
                result.Add(shot);
            }
            return result;
        }

        static void Feed(FluidVolume volume, FlameSpec spec, float clock)
        {
            float centerX = spec.nx * 0.5f;
            float centerZ = spec.nz * 0.5f;
            float scale = spec.lick / spec.unit;
            for (int z = 0; z < spec.nz; z++)
            {
                for (int x = 0; x < spec.nx; x++)
                {
                    float dx = (x - centerX) / (spec.burnerX * spec.unit);
                    float dz = (z - centerZ) / (spec.burnerZ * spec.unit);
                    float distance = MathF.Sqrt(dx * dx + dz * dz);
                    if (distance > 1.3f) continue;
                    float bed = Math.Clamp((1.12f - distance) * 4f, 0f, 1f);
                    float lick = FluidNoise.Fractal(x * scale, clock * 4.2f, z * scale, 2, spec.seed);
                    float open = Math.Clamp(spec.fullness + lick * 3.2f, 0f, 1f) * bed;
                    for (int y = 1; y < 6; y++)
                    {
                        int i = volume.Index(x, y, z);
                        volume.fuel[i] = Math.Max(volume.fuel[i], open);
                        volume.heat[i] = Math.Max(volume.heat[i], open * 0.75f);
                        if (open > 0.05f) volume.velocityY[i] = Math.Max(volume.velocityY[i], open * spec.unit * 0.7f);
                    }
                }
            }
        }

        static SmokeFrame Cross(SmokeFrame a, SmokeFrame b, float t)
        {
            var mixed = new SmokeFrame(a.width, a.height);
            for (int i = 0; i < a.alpha.Length; i++)
            {
                mixed.alpha[i] = a.alpha[i] + (b.alpha[i] - a.alpha[i]) * t;
                mixed.glow[i] = a.glow[i] + (b.glow[i] - a.glow[i]) * t;
                for (int k = 0; k < 6; k++) mixed.light[k][i] = a.light[k][i] + (b.light[k][i] - a.light[k][i]) * t;
            }
            return mixed;
        }

        static void Balance(SmokeFrame frame, float goal, float contrast)
        {
            var sorted = (float[])frame.glow.Clone();
            Array.Sort(sorted);
            int lit = 0;
            for (int i = 0; i < sorted.Length; i++) if (sorted[i] > 0.0001f) lit++;
            if (lit == 0) return;
            float high = sorted[sorted.Length - 1 - lit / 50];
            float unit = 1f / MathF.Max(0.00001f, high);
            for (int i = 0; i < frame.glow.Length; i++) frame.glow[i] = MathF.Min(1.6f, MathF.Pow(frame.glow[i] * unit, contrast)) * goal;
        }
    }
}
