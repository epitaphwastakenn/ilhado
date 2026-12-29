using System;

namespace Ilhado
{
    public sealed class AbismoRoll
    {
        const int planes = 26;
        const int orderPlanes = 3;
        const int limit = 1 << 24;
        const int placeGrain = 4096;
        const int planGrain = 1024;
        const int modes = 12;
        const double flat = 0.95;

        public int[] x = new int[0], y, z, u, v, order = new int[0];
        public uint[] normal, trait, paint;
        public byte[] raw = new byte[0], packed = new byte[0];
        bool[] done = new bool[0];
        readonly int[] sizes = new int[4];
        readonly int[] starts = new int[4];
        readonly int[] used = new int[4];
        readonly int[] corner = new int[3];
        readonly int[] fresh = new int[3];
        readonly int[] frame = new int[6];
        int span;
        int fresher;
        int anchor;
        double luck;
        double lowU;
        double lowV;
        readonly double[] across = new double[3];
        readonly double[] along = new double[3];
        readonly double[] face = new double[3];
        int vertices;
        int corners;
        int modeStart;
        int orderStart;
        bool mirrored;
        bool writing;

        public static int SizeFor(int vertices, int corners) => vertices * planes + corners / 3 + corners * orderPlanes;

        public void Fit(int vertexCount, int cornerCount, int packedSize)
        {
            vertices = vertexCount;
            corners = cornerCount;
            if (x.Length < vertices)
            {
                int room = Room(vertices);
                x = new int[room];
                y = new int[room];
                z = new int[room];
                u = new int[room];
                v = new int[room];
                normal = new uint[room];
                trait = new uint[room];
                paint = new uint[room];
                done = new bool[room];
            }
            if (order.Length < corners) order = new int[Room(corners)];
            if (raw.Length < SizeFor(vertices, corners)) raw = new byte[Room(SizeFor(vertices, corners))];
            if (packed.Length < packedSize) packed = new byte[Room(packedSize)];
        }

        static int Room(int size)
        {
            int room = 4096;
            while (room < size) room *= 2;
            return room;
        }

        public void Fold(bool twin)
        {
            writing = true;
            mirrored = twin;
            Array.Clear(raw, 0, SizeFor(vertices, corners));
            Order();
            Walk();
        }

        public void Unfold(bool twin)
        {
            writing = false;
            mirrored = twin;
            Order();
            Walk();
        }

        void Order()
        {
            modeStart = vertices * planes;
            orderStart = modeStart + corners / 3;
            int next = 0;
            for (int i = 0; i < corners; i++)
            {
                int t = i - i % 3;
                int code = 0;
                if (writing && order[i] != next)
                {
                    code = next + 3 - order[i];
                    for (int c = 0; c < 3 && t > 0; c++) if (order[t - 3 + c] == order[i]) code = c + 1;
                }
                Step(orderStart + i, corners, ref code);
                if (!writing) order[i] = code == 0 ? next : code < 4 ? order[t - 4 + code] : next + 3 - code;
                if (order[i] >= next) next = order[i] + 1;
            }
            Array.Clear(done, 0, vertices);
            Array.Clear(sizes, 0, 4);
            for (int t = 0; t < corners; t += 3)
            {
                int known = 0;
                for (int c = 0; c < 3; c++) if (done[order[t + c]]) known++;
                for (int c = 0; c < 3; c++)
                {
                    if (done[order[t + c]]) continue;
                    done[order[t + c]] = true;
                    sizes[known++]++;
                }
            }
            sizes[3] = vertices - sizes[0] - sizes[1] - sizes[2];
            int start = 0;
            for (int r = 0; r < 4; r++)
            {
                starts[r] = start;
                used[r] = 0;
                start += sizes[r] * planes;
            }
            Array.Clear(done, 0, vertices);
        }

        void Step(int at, int stride, ref int value)
        {
            if (writing)
            {
                int folded = value << 1 ^ value >> 31;
                if (folded < 0 || folded >= limit) throw new InvalidOperationException("Malha grande demais para guardar.");
                raw[at] = (byte)folded;
                raw[at + stride] = (byte)(folded >> 8);
                raw[at + stride * 2] = (byte)(folded >> 16);
                return;
            }
            int read = raw[at] | raw[at + stride] << 8 | raw[at + stride * 2] << 16;
            value = read >> 1 ^ -(read & 1);
        }

        void Code(int role, int plane, ref int value, int guess)
        {
            int step = writing ? value - guess : 0;
            Step(starts[role] + sizes[role] * plane + used[role], sizes[role], ref step);
            if (!writing) value = guess + step;
        }

        void Bits(int role, int plane, int count, ref uint value, uint guess, bool numeric)
        {
            int at = starts[role] + sizes[role] * plane + used[role];
            uint result = 0;
            for (int p = 0; p < count; p++, at += sizes[role])
            {
                byte old = (byte)(guess >> 8 * p);
                if (writing)
                {
                    byte now = (byte)(value >> 8 * p);
                    raw[at] = numeric ? (byte)(now - old) : (byte)(now ^ old);
                }
                else result |= (uint)(numeric ? (byte)(raw[at] + old) : (byte)(raw[at] ^ old)) << 8 * p;
            }
            if (!writing) value = result;
        }

        void Meet(int t)
        {
            corner[0] = order[t];
            corner[1] = order[t + 1];
            corner[2] = order[t + 2];
            fresher = 0;
            anchor = -1;
            for (int c = 0; c < 3; c++)
            {
                if (done[corner[c]])
                {
                    if (anchor < 0) anchor = corner[c];
                    continue;
                }
                if (fresher > 0 && fresh[0] == corner[c] || fresher > 1 && fresh[1] == corner[c]) continue;
                fresh[fresher++] = corner[c];
            }
        }

        int Known()
        {
            int known = 0;
            for (int c = 0; c < 3; c++) if (done[corner[c]]) known++;
            return known;
        }

        void Walk()
        {
            int last = Places();
            Array.Clear(done, 0, vertices);
            Array.Clear(used, 0, 4);
            uint lastTrait = 0;
            uint lastPaint = 0;
            for (int t = 0; t < corners;)
            {
                span = Paired(t) ? 6 : 3;
                for (int c = 0; c < span; c++) frame[c] = order[t + c];
                Lean();
                Meet(t);
                int slot = modeStart + t / 3;
                int mode = writing ? Best() : raw[slot];
                if (writing) raw[slot] = (byte)mode;
                Aim(mode);
                for (int half = 0; half < span; half += 3)
                {
                    if (half > 0) Meet(t + 3);
                    if (fresher > 0) Skin(mode, Known(), ref lastTrait, ref lastPaint);
                    for (int k = 0; k < fresher; k++) done[fresh[k]] = true;
                }
                t += span;
            }
            for (int i = 0; i < vertices; i++)
            {
                if (done[i]) continue;
                Bits(3, 9, 3, ref normal[i], 0, true);
                Bits(3, 12, 4, ref trait[i], 0, false);
                Bits(3, 16, 4, ref paint[i], 0, false);
                Code(3, 20, ref u[i], 0);
                Code(3, 23, ref v[i], 0);
                used[3]++;
            }
        }

        int Places()
        {
            int last = -1;
            for (int t = 0; t < corners; t += 3)
            {
                Meet(t);
                int known = Known();
                int from = anchor >= 0 ? anchor : last;
                for (int k = 0; k < fresher; k++)
                {
                    int at = fresh[k];
                    int role = known + k;
                    int gx = from < 0 ? 0 : x[from], gy = from < 0 ? 0 : y[from], gz = from < 0 ? 0 : z[from];
                    if (known == 2 && t > 0)
                    {
                        int a = corner[0] == at ? corner[1] : corner[0];
                        int b = corner[2] == at ? corner[1] : corner[2];
                        int p = order[t - 3], q = order[t - 2], w = order[t - 1];
                        int far = p != a && p != b ? p : q != a && q != b ? q : w;
                        if ((p == a || q == a || w == a) && (p == b || q == b || w == b))
                        {
                            gx = x[a] + x[b] - x[far];
                            gy = y[a] + y[b] - y[far];
                            gz = z[a] + z[b] - z[far];
                        }
                    }
                    Code(role, 0, ref x[at], gx);
                    Code(role, 3, ref y[at], gy);
                    Code(role, 6, ref z[at], gz);
                    used[role]++;
                    last = at;
                    from = at;
                }
                for (int k = 0; k < fresher; k++) done[fresh[k]] = true;
            }
            for (int i = 0; i < vertices; i++)
            {
                if (done[i]) continue;
                Code(3, 0, ref x[i], last < 0 ? 0 : x[last]);
                Code(3, 3, ref y[i], last < 0 ? 0 : y[last]);
                Code(3, 6, ref z[i], last < 0 ? 0 : z[last]);
                used[3]++;
                last = i;
            }
            return last;
        }

        bool Alike(int a, int b) => a == b || Math.Abs(x[a] - x[b]) < 2 && Math.Abs(y[a] - y[b]) < 2 && Math.Abs(z[a] - z[b]) < 2;

        bool Paired(int t)
        {
            if (t + 5 >= corners) return false;
            int shared = 0;
            for (int a = 0; a < 3; a++) for (int b = 3; b < 6; b++) if (Alike(order[t + a], order[t + b])) shared++;
            if (shared != 2) return false;
            Cross(order[t], order[t + 1], order[t + 2], out double ax, out double ay, out double az);
            Cross(order[t + 3], order[t + 4], order[t + 5], out double bx, out double by, out double bz);
            double size = Math.Sqrt(ax * ax + ay * ay + az * az) * Math.Sqrt(bx * bx + by * by + bz * bz);
            return size > 0.0 && ax * bx + ay * by + az * bz > 0.9995 * size;
        }

        void Cross(int a, int b, int c, out double nx, out double ny, out double nz)
        {
            double abx = x[b] - x[a], aby = y[b] - y[a], abz = z[b] - z[a];
            double acx = x[c] - x[a], acy = y[c] - y[a], acz = z[c] - z[a];
            nx = aby * acz - abz * acy;
            ny = abz * acx - abx * acz;
            nz = abx * acy - aby * acx;
        }

        void Skin(int mode, int first, ref uint lastTrait, ref uint lastPaint)
        {
            uint tilt = Signed(face[0]) | Signed(face[1]) << 8 | Signed(face[2]) << 16;
            uint tone = (mode >> 2 & 3) == 1 ? lastTrait & 0xffff00ff | (uint)(byte)(int)Math.Floor(92.5 + luck * 72.0) << 8 : lastTrait;
            for (int k = 0; k < fresher; k++)
            {
                int at = fresh[k];
                int role = first + k;
                int near = k > 0 ? fresh[0] : anchor;
                Bits(role, 9, 3, ref normal[at], near >= 0 ? normal[near] : tilt, true);
                Bits(role, 12, 4, ref trait[at], near >= 0 ? trait[near] : tone, false);
                Bits(role, 16, 4, ref paint[at], near >= 0 ? paint[near] : lastPaint, false);
                Guess(mode, at, near, out int gu, out int gv);
                Code(role, 20, ref u[at], gu);
                Code(role, 23, ref v[at], gv);
                used[role]++;
            }
            lastTrait = trait[fresh[0]];
            lastPaint = paint[fresh[0]];
        }

        static uint Signed(double value) => (uint)((int)Math.Round(value * 127.0) & 0xff);

        void Lean()
        {
            Cross(frame[0], frame[1], frame[2], out double nx, out double ny, out double nz);
            double size = Math.Sqrt(nx * nx + ny * ny + nz * nz);
            face[0] = size > 0.0 ? nx / size : 0.0;
            face[1] = size > 0.0 ? ny / size : 0.0;
            face[2] = size > 0.0 ? nz / size : 0.0;
        }

        void Aim(int mode)
        {
            bool turned = (mode & 1) != 0;
            bool plain = (mode & 2) != 0;
            int kind = mode >> 2 & 3;
            double side = mirrored ? -1.0 : 1.0;
            double nx = face[0] * side, ny = face[1], nz = face[2];
            double ax = 1.0, az = 0.0;
            bool level = Math.Abs(ny) > flat;
            if (level)
            {
                if (!plain) Level(side, ref ax, ref az);
                across[0] = ax;
                across[1] = 0.0;
                across[2] = az;
                along[0] = -az;
                along[1] = 0.0;
                along[2] = ax;
            }
            else
            {
                double size = Math.Sqrt(nx * nx + nz * nz);
                if (size > 0.0)
                {
                    ax = nz / size;
                    az = -nx / size;
                }
                across[0] = ax;
                across[1] = 0.0;
                across[2] = az;
                along[0] = ny * az;
                along[1] = nz * ax - nx * az;
                along[2] = -ny * ax;
            }
            lowU = double.MaxValue;
            lowV = double.MaxValue;
            for (int c = 0; c < span; c++)
            {
                int at = frame[c];
                lowU = Math.Min(lowU, across[0] * side * x[at] + across[1] * y[at] + across[2] * z[at]);
                lowV = Math.Min(lowV, along[0] * side * x[at] + along[1] * y[at] + along[2] * z[at]);
            }
            lowU /= placeGrain;
            lowV /= placeGrain;
            luck = kind == 1 ? Mix(lowU, lowV, (nx * side * x[frame[0]] + ny * y[frame[0]] + nz * z[frame[0]]) / placeGrain, mode >> 4) : 0.0;
            if (turned)
            {
                for (int i = 0; i < 3; i++)
                {
                    double held = across[i];
                    across[i] = along[i];
                    along[i] = -held;
                }
            }
            across[0] *= side;
            along[0] *= side;
        }

        void Level(double side, ref double ax, ref double az)
        {
            double square = 2.0;
            for (int c = 0; c < 3; c++)
            {
                int o = frame[c], p = frame[(c + 1) % 3], q = frame[(c + 2) % 3];
                double px = (x[p] - x[o]) * side, pz = z[p] - z[o];
                double qx = (x[q] - x[o]) * side, qz = z[q] - z[o];
                double pl = Math.Sqrt(px * px + pz * pz), ql = Math.Sqrt(qx * qx + qz * qz);
                if (pl < 4.0 || ql < 4.0) continue;
                double lean = Math.Abs((px * qx + pz * qz) / (pl * ql));
                if (lean >= square - 1e-6) continue;
                square = lean;
                ax = px / pl;
                az = pz / pl;
            }
            if (Math.Abs(ax) < Math.Abs(az) - 0.001)
            {
                double held = ax;
                ax = az;
                az = -held;
            }
            if (ax >= 0.0) return;
            ax = -ax;
            az = -az;
        }

        double Dot(double[] way, int at, int near)
        {
            const double scale = (double)planGrain / placeGrain;
            if (near < 0) return (way[0] * x[at] + way[1] * y[at] + way[2] * z[at]) * scale;
            return (way[0] * (x[at] - x[near]) + way[1] * (y[at] - y[near]) + way[2] * (z[at] - z[near])) * scale;
        }

        static double Nudged(double value, bool other)
        {
            double scaled = value * 50.0;
            double whole = Math.Floor(scaled + 0.5);
            return other ? scaled >= whole ? whole + 1.0 : whole - 1.0 : whole;
        }

        static double Mix(double a, double b, double c, int nudge)
        {
            double sum = Nudged(a, (nudge & 1) != 0) * 12.9898f + Nudged(b, (nudge & 2) != 0) * 78.233f + Nudged(c, (nudge & 4) != 0) * 37.719f;
            double value = (float)Sine((float)sum) * (double)43758.547f;
            return value - Math.Floor(value);
        }

        static double Sine(double angle)
        {
            const double turnHigh = 6.28318500518798828125;
            const double turnLow = 3.0199159819675634e-7;
            const double half = 3.141592653589793;
            double turns = Math.Floor(angle / (half * 2.0) + 0.5);
            double rest = angle - turns * turnHigh - turns * turnLow;
            if (rest > half * 0.5) rest = half - rest;
            else if (rest < half * -0.5) rest = -half - rest;
            double square = rest * rest;
            double sum = 0.0;
            for (int n = 21; n > 1; n -= 2) sum = (sum + 1.0) * -square / (n * (n - 1));
            return rest * (sum + 1.0);
        }

        void Guess(int mode, int at, int near, out int guessU, out int guessV)
        {
            double run = Dot(across, at, near);
            double raise = Dot(along, at, near);
            if (near < 0 && (mode >> 2 & 3) == 1)
            {
                run += luck * 7.0 * planGrain;
                raise += luck * 131.0 % 4.0 * planGrain;
            }
            if (near < 0 && (mode >> 2 & 3) == 2) raise -= lowV * planGrain;
            guessU = (near < 0 ? 0 : u[near]) + (int)Math.Floor(run + 0.5);
            guessV = (near < 0 ? 0 : v[near]) + (int)Math.Floor(raise + 0.5);
        }

        int Best()
        {
            if (fresher == 0) return 0;
            int best = 0;
            double least = double.MaxValue;
            for (int mode = 0; mode < modes; mode++)
            {
                if (anchor >= 0 && mode >> 2 > 0) break;
                Try(mode, ref best, ref least);
            }
            for (int nudge = 1; nudge < 8 && anchor < 0 && least > 8.0; nudge++) for (int way = 0; way < 4; way++) Try(way | 4 | nudge << 4, ref best, ref least);
            return best;
        }

        void Try(int mode, ref int best, ref double least)
        {
            Aim(mode);
            double cost = mode == 0 ? 0.0 : 0.5;
            for (int k = 0; k < fresher; k++)
            {
                Guess(mode, fresh[k], k > 0 ? fresh[0] : anchor, out int gu, out int gv);
                cost += Math.Log(1.0 + Math.Abs((double)u[fresh[k]] - gu)) + Math.Log(1.0 + Math.Abs((double)v[fresh[k]] - gv));
            }
            if (cost >= least - 1e-9) return;
            least = cost;
            best = mode;
        }
    }
}
