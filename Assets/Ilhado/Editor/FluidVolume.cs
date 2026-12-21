using System;
using System.Threading.Tasks;

namespace Ilhado.EditorTools
{
    public sealed class FluidVolume
    {
        sealed class Level
        {
            public int nx;
            public int ny;
            public int nz;
            public float[] solution;
            public float[] source;
            public float[] residual;
        }

        public readonly int nx;
        public readonly int ny;
        public readonly int nz;
        public readonly int count;
        public float[] velocityX;
        public float[] velocityY;
        public float[] velocityZ;
        public float[] smoke;
        public float[] heat;
        public float[] fuel;
        public readonly float[] expansion;
        public bool floor;
        public float buoyancy = 60f;
        public float weight = 8f;
        public float confinement = 8f;
        public float drag = 0.2f;
        public float heatLoss = 1.2f;
        public float heatRadiation = 0f;
        public float smokeLoss = 0.1f;
        public float ignition = 0.15f;
        public float burnRate = 3f;
        public float heatYield = 1f;
        public float smokeYield = 1f;
        public float expand = 1f;
        public int cycles = 2;

        readonly Level[] levels;
        float[] nextX;
        float[] nextY;
        float[] nextZ;
        float[] forward;
        float[] backward;
        readonly float[][] behind = new float[3][];
        readonly float[][] ahead = new float[3][];
        readonly float[] curlX;
        readonly float[] curlY;
        readonly float[] curlZ;
        readonly float[] curl;

        public FluidVolume(int nx, int ny, int nz)
        {
            this.nx = nx;
            this.ny = ny;
            this.nz = nz;
            count = nx * ny * nz;
            velocityX = new float[count];
            velocityY = new float[count];
            velocityZ = new float[count];
            nextX = new float[count];
            nextY = new float[count];
            nextZ = new float[count];
            smoke = new float[count];
            heat = new float[count];
            fuel = new float[count];
            expansion = new float[count];
            forward = new float[count];
            backward = new float[count];
            for (int axis = 0; axis < 3; axis++)
            {
                behind[axis] = new float[count];
                ahead[axis] = new float[count];
            }
            curlX = new float[count];
            curlY = new float[count];
            curlZ = new float[count];
            curl = new float[count];
            int depth = 1;
            for (int size = Math.Min(nx, Math.Min(ny, nz)); size > 8 && size % 2 == 0; size /= 2) depth++;
            levels = new Level[depth];
            for (int i = 0; i < depth; i++)
            {
                var level = new Level { nx = nx >> i, ny = ny >> i, nz = nz >> i };
                int cells = level.nx * level.ny * level.nz;
                level.solution = new float[cells];
                level.source = new float[cells];
                level.residual = new float[cells];
                levels[i] = level;
            }
        }

        public int Index(int x, int y, int z) => x + nx * (y + ny * z);

        public void Step(float dt)
        {
            React(dt);
            Push(dt);
            Confine(dt);
            AdvectVelocity(dt);
            Project(dt);
            Plot(behind, dt);
            Plot(ahead, -dt);
            smoke = Carry(smoke);
            heat = Carry(heat);
            fuel = Carry(fuel);
            Fade(dt);
        }

        void React(float dt)
        {
            Parallel.For(0, nz, z =>
            {
                int start = z * nx * ny;
                for (int i = start; i < start + nx * ny; i++)
                {
                    expansion[i] = 0f;
                    float available = fuel[i];
                    if (available <= 0.0001f || heat[i] < ignition) continue;
                    float burned = Math.Min(available, burnRate * dt * (0.35f + Math.Min(1.5f, heat[i])) * available + 0.02f * dt);
                    fuel[i] = available - burned;
                    heat[i] += burned * heatYield;
                    smoke[i] += burned * smokeYield;
                    expansion[i] = burned * expand / dt;
                }
            });
        }

        void Push(float dt)
        {
            float keep = MathF.Exp(-drag * dt);
            Parallel.For(0, nz, z =>
            {
                int start = z * nx * ny;
                for (int i = start; i < start + nx * ny; i++)
                {
                    velocityX[i] *= keep;
                    velocityZ[i] *= keep;
                    velocityY[i] = velocityY[i] * keep + (heat[i] * buoyancy - smoke[i] * weight) * dt;
                }
            });
        }

        void Confine(float dt)
        {
            if (confinement <= 0f) return;
            int row = nx;
            int slab = nx * ny;
            Parallel.For(1, nz - 1, z =>
            {
                for (int y = 1; y < ny - 1; y++)
                {
                    int i = Index(1, y, z);
                    for (int x = 1; x < nx - 1; x++, i++)
                    {
                        float a = (velocityZ[i + row] - velocityZ[i - row] - velocityY[i + slab] + velocityY[i - slab]) * 0.5f;
                        float b = (velocityX[i + slab] - velocityX[i - slab] - velocityZ[i + 1] + velocityZ[i - 1]) * 0.5f;
                        float c = (velocityY[i + 1] - velocityY[i - 1] - velocityX[i + row] + velocityX[i - row]) * 0.5f;
                        curlX[i] = a;
                        curlY[i] = b;
                        curlZ[i] = c;
                        curl[i] = MathF.Sqrt(a * a + b * b + c * c);
                    }
                }
            });
            float strength = confinement * dt;
            Parallel.For(2, nz - 2, z =>
            {
                for (int y = 2; y < ny - 2; y++)
                {
                    int i = Index(2, y, z);
                    for (int x = 2; x < nx - 2; x++, i++)
                    {
                        float gx = curl[i + 1] - curl[i - 1];
                        float gy = curl[i + row] - curl[i - row];
                        float gz = curl[i + slab] - curl[i - slab];
                        float length = MathF.Sqrt(gx * gx + gy * gy + gz * gz);
                        if (length < 0.0001f) continue;
                        float scale = strength / length;
                        gx *= scale;
                        gy *= scale;
                        gz *= scale;
                        velocityX[i] += gy * curlZ[i] - gz * curlY[i];
                        velocityY[i] += gz * curlX[i] - gx * curlZ[i];
                        velocityZ[i] += gx * curlY[i] - gy * curlX[i];
                    }
                }
            });
        }

        public void Stir(float[] swirl, int size, float wavelength, float strength, float shift, float dt)
        {
            float scale = size / wavelength;
            Parallel.For(0, nz, z =>
            {
                for (int y = 0; y < ny; y++)
                {
                    int i = Index(0, y, z);
                    for (int x = 0; x < nx; x++, i++)
                    {
                        float amount = Math.Min(1f, heat[i] + smoke[i] * 0.35f);
                        if (amount < 0.03f) continue;
                        amount *= strength * dt;
                        float px = x * scale + shift * 1.3f;
                        float py = y * scale - shift;
                        float pz = z * scale + shift * 0.7f;
                        velocityX[i] += Tile(swirl, size, px, py, pz, 0) * amount;
                        velocityY[i] += Tile(swirl, size, px, py, pz, 1) * amount;
                        velocityZ[i] += Tile(swirl, size, px, py, pz, 2) * amount;
                    }
                }
            });
        }

        static float Tile(float[] swirl, int size, float x, float y, float z, int axis)
        {
            int mask = size - 1;
            int ix = (int)MathF.Floor(x);
            int iy = (int)MathF.Floor(y);
            int iz = (int)MathF.Floor(z);
            float fx = x - ix;
            float fy = y - iy;
            float fz = z - iz;
            int x0 = ix & mask;
            int x1 = (ix + 1) & mask;
            int y0 = (iy & mask) * size;
            int y1 = ((iy + 1) & mask) * size;
            int z0 = (iz & mask) * size * size;
            int z1 = ((iz + 1) & mask) * size * size;
            float a = swirl[(x0 + y0 + z0) * 3 + axis] + (swirl[(x1 + y0 + z0) * 3 + axis] - swirl[(x0 + y0 + z0) * 3 + axis]) * fx;
            float b = swirl[(x0 + y1 + z0) * 3 + axis] + (swirl[(x1 + y1 + z0) * 3 + axis] - swirl[(x0 + y1 + z0) * 3 + axis]) * fx;
            float c = swirl[(x0 + y0 + z1) * 3 + axis] + (swirl[(x1 + y0 + z1) * 3 + axis] - swirl[(x0 + y0 + z1) * 3 + axis]) * fx;
            float d = swirl[(x0 + y1 + z1) * 3 + axis] + (swirl[(x1 + y1 + z1) * 3 + axis] - swirl[(x0 + y1 + z1) * 3 + axis]) * fx;
            a += (b - a) * fy;
            c += (d - c) * fy;
            return a + (c - a) * fz;
        }

        void Trace(
            int x,
            int y,
            int z,
            int i,
            float dt,
            out float px,
            out float py,
            out float pz
        )
        {
            float half = dt * 0.5f;
            float mx = x - velocityX[i] * half;
            float my = y - velocityY[i] * half;
            float mz = z - velocityZ[i] * half;
            Locate(mx, my, mz, out int cell, out float fx, out float fy, out float fz);
            px = x - Mix(velocityX, cell, fx, fy, fz) * dt;
            py = y - Mix(velocityY, cell, fx, fy, fz) * dt;
            pz = z - Mix(velocityZ, cell, fx, fy, fz) * dt;
        }

        void Locate(
            float x,
            float y,
            float z,
            out int cell,
            out float fx,
            out float fy,
            out float fz
        )
        {
            x = x < 0f ? 0f : x > nx - 1.001f ? nx - 1.001f : x;
            y = y < 0f ? 0f : y > ny - 1.001f ? ny - 1.001f : y;
            z = z < 0f ? 0f : z > nz - 1.001f ? nz - 1.001f : z;
            int ix = (int)x;
            int iy = (int)y;
            int iz = (int)z;
            fx = x - ix;
            fy = y - iy;
            fz = z - iz;
            cell = ix + nx * (iy + ny * iz);
        }

        float Mix(float[] field, int cell, float fx, float fy, float fz)
        {
            int up = cell + nx;
            int deep = cell + nx * ny;
            int corner = deep + nx;
            float a = field[cell] + (field[cell + 1] - field[cell]) * fx;
            float b = field[up] + (field[up + 1] - field[up]) * fx;
            float c = field[deep] + (field[deep + 1] - field[deep]) * fx;
            float d = field[corner] + (field[corner + 1] - field[corner]) * fx;
            a += (b - a) * fy;
            c += (d - c) * fy;
            return a + (c - a) * fz;
        }

        void Range(float[] field, int cell, out float low, out float high)
        {
            int up = cell + nx;
            int deep = cell + nx * ny;
            int corner = deep + nx;
            low = high = field[cell];
            Widen(field[cell + 1], ref low, ref high);
            Widen(field[up], ref low, ref high);
            Widen(field[up + 1], ref low, ref high);
            Widen(field[deep], ref low, ref high);
            Widen(field[deep + 1], ref low, ref high);
            Widen(field[corner], ref low, ref high);
            Widen(field[corner + 1], ref low, ref high);
        }

        static void Widen(float value, ref float low, ref float high)
        {
            if (value < low) low = value;
            if (value > high) high = value;
        }

        void AdvectVelocity(float dt)
        {
            Parallel.For(0, nz, z =>
            {
                for (int y = 0; y < ny; y++)
                {
                    int i = Index(0, y, z);
                    for (int x = 0; x < nx; x++, i++)
                    {
                        Trace(x, y, z, i, dt, out float px, out float py, out float pz);
                        Locate(px, py, pz, out int cell, out float fx, out float fy, out float fz);
                        nextX[i] = Mix(velocityX, cell, fx, fy, fz);
                        nextY[i] = Mix(velocityY, cell, fx, fy, fz);
                        nextZ[i] = Mix(velocityZ, cell, fx, fy, fz);
                    }
                }
            });
            (velocityX, nextX) = (nextX, velocityX);
            (velocityY, nextY) = (nextY, velocityY);
            (velocityZ, nextZ) = (nextZ, velocityZ);
        }

        void Plot(float[][] path, float dt)
        {
            Parallel.For(0, nz, z =>
            {
                for (int y = 0; y < ny; y++)
                {
                    int i = Index(0, y, z);
                    for (int x = 0; x < nx; x++, i++) Trace(x, y, z, i, dt, out path[0][i], out path[1][i], out path[2][i]);
                }
            });
        }

        float[] Carry(float[] field)
        {
            float[][] past = behind;
            float[][] next = ahead;
            Parallel.For(0, nz, z =>
            {
                int start = z * nx * ny;
                for (int i = start; i < start + nx * ny; i++)
                {
                    Locate(past[0][i], past[1][i], past[2][i], out int cell, out float fx, out float fy, out float fz);
                    forward[i] = Mix(field, cell, fx, fy, fz);
                }
            });
            float[] result = backward;
            Parallel.For(0, nz, z =>
            {
                int start = z * nx * ny;
                for (int i = start; i < start + nx * ny; i++)
                {
                    float simple = forward[i];
                    if (simple == 0f && field[i] == 0f)
                    {
                        result[i] = 0f;
                        continue;
                    }
                    Locate(next[0][i], next[1][i], next[2][i], out int cell, out float fx, out float fy, out float fz);
                    float value = simple + (field[i] - Mix(forward, cell, fx, fy, fz)) * 0.5f;
                    Locate(past[0][i], past[1][i], past[2][i], out cell, out fx, out fy, out fz);
                    Range(field, cell, out float low, out float high);
                    result[i] = value < low || value > high ? simple : value;
                }
            });
            backward = field;
            return result;
        }

        void Fade(float dt)
        {
            float cool = MathF.Exp(-heatLoss * dt);
            float thin = MathF.Exp(-smokeLoss * dt);
            Parallel.For(0, nz, z =>
            {
                int start = z * nx * ny;
                for (int i = start; i < start + nx * ny; i++)
                {
                    float value = heat[i] * cool;
                    value -= heatRadiation * value * value * value * value * dt;
                    heat[i] = value < 0.0005f ? 0f : value;
                    smoke[i] = smoke[i] * thin < 0.0005f ? 0f : smoke[i] * thin;
                }
            });
        }

        void Project(float dt)
        {
            int row = nx;
            int slab = nx * ny;
            Level top = levels[0];
            Parallel.For(0, nz, z =>
            {
                for (int y = 0; y < ny; y++)
                {
                    int i = Index(0, y, z);
                    for (int x = 0; x < nx; x++, i++)
                    {
                        if (x == 0 || y == 0 || z == 0 || x == nx - 1 || y == ny - 1 || z == nz - 1)
                        {
                            top.source[i] = 0f;
                            continue;
                        }
                        float below = y == 1 && floor ? 0f : velocityY[i - row];
                        float divergence = (velocityX[i + 1] - velocityX[i - 1] + velocityY[i + row] - below + velocityZ[i + slab] - velocityZ[i - slab]) * 0.5f;
                        top.source[i] = divergence - expansion[i];
                    }
                }
            });
            for (int cycle = 0; cycle < cycles; cycle++) Cycle(0);
            float[] p = top.solution;
            Parallel.For(1, nz - 1, z =>
            {
                for (int y = 1; y < ny - 1; y++)
                {
                    int i = Index(1, y, z);
                    for (int x = 1; x < nx - 1; x++, i++)
                    {
                        velocityX[i] -= (p[i + 1] - p[i - 1]) * 0.5f;
                        velocityY[i] -= (p[i + row] - p[i - row]) * 0.5f;
                        velocityZ[i] -= (p[i + slab] - p[i - slab]) * 0.5f;
                    }
                }
            });
            if (!floor) return;
            Parallel.For(0, nz, z =>
            {
                for (int x = 0; x < nx; x++)
                {
                    int i = Index(x, 0, z);
                    velocityY[i] = 0f;
                    velocityY[i + row] = Math.Max(0f, velocityY[i + row]);
                    velocityX[i] = velocityX[i + row] * 0.6f;
                    velocityZ[i] = velocityZ[i + row] * 0.6f;
                }
            });
        }

        void Cycle(int depth)
        {
            Level level = levels[depth];
            float scale = 1 << (depth * 2);
            if (depth == levels.Length - 1)
            {
                for (int k = 0; k < 16; k++) Smooth(level, scale);
                return;
            }
            Smooth(level, scale);
            Smooth(level, scale);
            Level coarse = levels[depth + 1];
            Residual(level, scale);
            Sweep(coarse.nx, 0, coarse.nz, z =>
            {
                int slab = level.nx * level.ny;
                for (int y = 0; y < coarse.ny; y++)
                {
                    int j = coarse.nx * (y + coarse.ny * z);
                    int i = 2 * (level.nx * (y + level.ny * z));
                    i = 2 * y * level.nx + 2 * z * slab;
                    for (int x = 0; x < coarse.nx; x++, j++, i += 2)
                    {
                        float[] r = level.residual;
                        coarse.source[j] = (r[i] + r[i + 1] + r[i + level.nx] + r[i + level.nx + 1] + r[i + slab] + r[i + slab + 1] + r[i + slab + level.nx] + r[i + slab + level.nx + 1]) * 0.125f;
                        coarse.solution[j] = 0f;
                    }
                }
            });
            Cycle(depth + 1);
            Sweep(level.nx, 0, level.nz, z =>
            {
                for (int y = 0; y < level.ny; y++)
                {
                    int i = level.nx * (y + level.ny * z);
                    int j = coarse.nx * (y / 2 + coarse.ny * (z / 2));
                    for (int x = 0; x < level.nx; x++) level.solution[i + x] += coarse.solution[j + x / 2];
                }
            });
            Smooth(level, scale);
            Smooth(level, scale);
        }

        void Smooth(Level level, float scale)
        {
            for (int color = 0; color < 2; color++)
            {
                int parity = color;
                Sweep(level.nx, 1, level.nz - 1, z =>
                {
                    int row = level.nx;
                    int slab = level.nx * level.ny;
                    float[] p = level.solution;
                    float[] b = level.source;
                    for (int y = 1; y < level.ny - 1; y++)
                    {
                        int first = 1 + ((y + z + parity) & 1);
                        int i = first + row * (y + level.ny * z);
                        for (int x = first; x < level.nx - 1; x += 2, i += 2)
                        {
                            float below = y == 1 && floor ? p[i] : p[i - row];
                            p[i] = (p[i - 1] + p[i + 1] + below + p[i + row] + p[i - slab] + p[i + slab] - b[i] * scale) * (1f / 6f);
                        }
                    }
                });
            }
        }

        static void Sweep(int width, int from, int to, Action<int> body)
        {
            if (width > 40)
            {
                Parallel.For(from, to, body);
                return;
            }
            for (int i = from; i < to; i++) body(i);
        }

        void Residual(Level level, float scale)
        {
            Sweep(level.nx, 0, level.nz, z =>
            {
                int row = level.nx;
                int slab = level.nx * level.ny;
                float[] p = level.solution;
                for (int y = 0; y < level.ny; y++)
                {
                    int i = row * (y + level.ny * z);
                    for (int x = 0; x < level.nx; x++, i++)
                    {
                        if (x == 0 || y == 0 || z == 0 || x == level.nx - 1 || y == level.ny - 1 || z == level.nz - 1)
                        {
                            level.residual[i] = 0f;
                            continue;
                        }
                        float below = y == 1 && floor ? p[i] : p[i - row];
                        level.residual[i] = level.source[i] - (p[i - 1] + p[i + 1] + below + p[i + row] + p[i - slab] + p[i + slab] - 6f * p[i]) / scale;
                    }
                }
            });
        }
    }
}
