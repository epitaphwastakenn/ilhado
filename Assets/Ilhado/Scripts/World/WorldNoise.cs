namespace Ilhado
{
    public sealed class WorldNoise
    {
        readonly int[] permutation = new int[512];

        public WorldNoise(int seed)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < 256; i++) permutation[i] = i;
            for (int i = 255; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int swap = permutation[i];
                permutation[i] = permutation[j];
                permutation[j] = swap;
            }
            for (int i = 0; i < 256; i++) permutation[256 + i] = permutation[i];
        }

        public float Sample(float x, float y)
        {
            int xi = FastFloor(x);
            int yi = FastFloor(y);
            float xf = x - xi;
            float yf = y - yi;
            xi &= 255;
            yi &= 255;
            float u = Fade(xf);
            float v = Fade(yf);
            int a = permutation[xi] + yi;
            int b = permutation[xi + 1] + yi;
            float bottom = Lerp(Gradient(permutation[a], xf, yf), Gradient(permutation[b], xf - 1f, yf), u);
            float top = Lerp(Gradient(permutation[a + 1], xf, yf - 1f), Gradient(permutation[b + 1], xf - 1f, yf - 1f), u);
            float value = Lerp(bottom, top, v) * 0.92f;
            return value < -1f ? -1f : value > 1f ? 1f : value;
        }

        public float Sample01(float x, float y) => Sample(x, y) * 0.5f + 0.5f;

        public float Fbm(float x, float y, int octaves, float persistence, float lacunarity)
        {
            float amplitude = 1f;
            float frequency = 1f;
            float sum = 0f;
            float total = 0f;
            for (int octave = 0; octave < octaves; octave++)
            {
                sum += Sample(x * frequency + octave * 17.17f, y * frequency + octave * 31.31f) * amplitude;
                total += amplitude;
                amplitude *= persistence;
                frequency *= lacunarity;
            }
            return total > 0f ? sum / total : 0f;
        }

        public float Ridged(float x, float y, int octaves)
        {
            float amplitude = 1f;
            float frequency = 1f;
            float sum = 0f;
            float total = 0f;
            for (int octave = 0; octave < octaves; octave++)
            {
                float ridge = 1f - System.Math.Abs(Sample(x * frequency + octave * 11.3f, y * frequency + octave * 7.7f));
                sum += ridge * ridge * amplitude;
                total += amplitude;
                amplitude *= 0.5f;
                frequency *= 2.03f;
            }
            return total > 0f ? sum / total : 0f;
        }

        public static uint Hash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)seed * 374761393u + (uint)x * 668265263u + (uint)y * 2246822519u;
                h = (h ^ (h >> 13)) * 1274126177u;
                return h ^ (h >> 16);
            }
        }

        public static float Hash01(int x, int y, int seed) => (Hash(x, y, seed) & 16777215u) / 16777215f;

        public static int StableHash(string text)
        {
            unchecked
            {
                uint hash = 2166136261u;
                if (text != null)
                {
                    for (int i = 0; i < text.Length; i++)
                    {
                        hash ^= text[i];
                        hash *= 16777619u;
                    }
                }
                return (int)hash;
            }
        }

        public static int Combine(int a, int b)
        {
            unchecked
            {
                uint h = (uint)a * 2654435761u ^ (uint)b * 2246822519u;
                h ^= h >> 15;
                h *= 2246822519u;
                h ^= h >> 13;
                return (int)h;
            }
        }

        static int FastFloor(float value)
        {
            int truncated = (int)value;
            return value < truncated ? truncated - 1 : truncated;
        }

        static float Fade(float t) => t * t * t * (t * (t * 6f - 15f) + 10f);

        static float Lerp(float a, float b, float t) => a + (b - a) * t;

        static float Gradient(int hash, float x, float y)
        {
            switch (hash & 7)
            {
                case 0: return x + y;
                case 1: return -x + y;
                case 2: return x - y;
                case 3: return -x - y;
                case 4: return x * 1.41421f;
                case 5: return -x * 1.41421f;
                case 6: return y * 1.41421f;
                default: return -y * 1.41421f;
            }
        }
    }
}
