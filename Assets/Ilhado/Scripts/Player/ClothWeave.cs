using UnityEngine;

namespace Ilhado
{
    public static partial class ClothWeave
    {
        static readonly Vector3 sand = new Vector3(196f, 180f, 138f);
        static readonly Vector3 leaf = new Vector3(40f, 128f, 92f);
        static readonly Vector3 cream = new Vector3(250f, 246f, 236f);
        static readonly Vector3 honey = new Vector3(250f, 196f, 74f);
        static readonly Vector3 coral = new Vector3(232f, 92f, 78f);
        static readonly Vector3 thread = new Vector3(232f, 232f, 220f);
        static readonly Vector3 gold = new Vector3(226f, 182f, 70f);
        static readonly Vector3 white = new Vector3(255f, 255f, 255f);

        public static Vector3 Tone(Color32 color) => new Vector3(color.r, color.g, color.b);

        public static Color32 Color(ClothPattern pattern, float x, float y, Vector3 cloth)
        {
            Vector3 tone;
            switch (pattern)
            {
                case ClothPattern.Plaid: tone = Plaid(x, y, cloth); break;
                case ClothPattern.Floral: tone = Floral(x, y, cloth); break;
                case ClothPattern.Camo: tone = Camo(x, y, cloth); break;
                case ClothPattern.Tartan: tone = Tartan(x, y, cloth); break;
                case ClothPattern.Mail: tone = Mail(x, y, cloth); break;
                default: tone = cloth; break;
            }
            return new Color32((byte)Mathf.Clamp(tone.x, 0f, 255f), (byte)Mathf.Clamp(tone.y, 0f, 255f), (byte)Mathf.Clamp(tone.z, 0f, 255f), 255);
        }

        static bool Stripe(float at, float pitch, float start, float width)
        {
            float f = Mathf.Repeat(at / pitch, 1f);
            return f >= start && f < start + width;
        }

        static Vector3 Mail(float x, float y, Vector3 cloth)
        {
            const float pitch = 0.0135f;
            const float rise = 0.0098f;
            float row = Mathf.Floor(y / rise);
            float across = Mathf.Repeat(x / pitch + 0.5f * Mathf.Repeat(row, 2f), 1f) - 0.5f;
            float along = Mathf.Repeat(y / rise, 1f) - 0.5f;
            float distance = Mathf.Sqrt(across * across + along * along);
            if (distance < 0.2f) return cloth * 0.42f;
            return distance < 0.44f ? cloth * (1.12f + 0.8f * Mathf.Clamp01(along + 0.1f)) : cloth * 0.66f;
        }

        static Vector3 Plaid(float x, float y, Vector3 cloth)
        {
            const float pitch = 0.074f;
            Vector3 dark = cloth * 0.42f;
            Vector3 light = Vector3.Lerp(cloth, white, 0.62f);
            Vector3 tone = cloth;
            if (Stripe(x, pitch, 0f, 0.42f)) tone = Vector3.Lerp(tone, dark, 0.5f);
            if (Stripe(y, pitch, 0f, 0.42f)) tone = Vector3.Lerp(tone, dark, 0.5f);
            if (Stripe(x, pitch, 0.68f, 0.07f)) tone = Vector3.Lerp(tone, light, 0.75f);
            if (Stripe(y, pitch, 0.68f, 0.07f)) tone = Vector3.Lerp(tone, light, 0.75f);
            return tone;
        }

        static Vector3 Tartan(float x, float y, Vector3 cloth)
        {
            const float pitch = 0.092f;
            Vector3 dark = cloth * 0.36f;
            Vector3 tone = cloth;
            if (Stripe(x, pitch, 0f, 0.4f)) tone = Vector3.Lerp(tone, dark, 0.55f);
            if (Stripe(y, pitch, 0f, 0.4f)) tone = Vector3.Lerp(tone, dark, 0.55f);
            if (Stripe(x, pitch, 0.18f, 0.045f)) tone = Vector3.Lerp(tone, thread, 0.7f);
            if (Stripe(y, pitch, 0.18f, 0.06f)) tone = Vector3.Lerp(tone, thread, 0.7f);
            if (Stripe(x, pitch, 0.68f, 0.05f)) tone = Vector3.Lerp(tone, gold, 0.85f);
            if (Stripe(y, pitch, 0.68f, 0.065f)) tone = Vector3.Lerp(tone, gold, 0.85f);
            return tone;
        }

        static Vector3 Camo(float x, float y, Vector3 cloth)
        {
            if (Cloud(x, y, 20f, 30f, 3, 0.7f)) return cloth * 0.32f;
            if (Cloud(x, y, 16f, 24f, 2, 0.63f)) return Vector3.Lerp(cloth, sand, 0.6f);
            return cloth * (Cloud(x, y, 15f, 22f, 1, 0.56f) ? 0.6f : 0.96f);
        }

        static bool Cloud(float x, float y, float wide, float tall, int layer, float above)
        {
            float broad = Noise(x * wide + 40f, y * tall + 40f, layer) * 0.7f;
            if (broad > above) return true;
            if (broad + 0.3f <= above) return false;
            return broad + Noise(x * wide * 2.3f + 40f, y * tall * 2.3f + 40f, layer + 7) * 0.3f > above;
        }

        static float Noise(float x, float y, int layer)
        {
            int i = Mathf.FloorToInt(x);
            int j = Mathf.FloorToInt(y);
            float f = x - i;
            float g = y - j;
            f = f * f * (3f - 2f * f);
            g = g * g * (3f - 2f * g);
            float low = Mathf.Lerp(Cell(i, j, layer), Cell(i + 1, j, layer), f);
            float high = Mathf.Lerp(Cell(i, j + 1, layer), Cell(i + 1, j + 1, layer), f);
            return Mathf.Lerp(low, high, g);
        }

        static float Cell(int i, int j, int layer)
        {
            long h = ((long)i * 73856093L ^ (long)j * 19349663L ^ (long)layer * 83492791L) & 0x7fffffffL;
            h = (h ^ h >> 13) * 1274126177L & 0x7fffffffL;
            return ((h ^ h >> 16) & 0xffffL) / 65535f;
        }

        static Vector3 Floral(float x, float y, Vector3 cloth)
        {
            const float pitch = 0.082f;
            Vector3 tone = cloth;
            for (int layer = 0; layer < 2; layer++)
            {
                float shift = layer * 0.5f;
                float u = x / pitch + shift;
                float v = y / pitch + shift;
                int i = Mathf.FloorToInt(u);
                int j = Mathf.FloorToInt(v);
                float px = (u - i - 0.5f - (Cell(i, j, 21 + layer) - 0.5f) * 0.12f) * pitch;
                float py = (v - j - 0.5f - (Cell(i, j, 31 + layer) - 0.5f) * 0.12f) * pitch;
                float r = Mathf.Sqrt(px * px + py * py);
                if (r > 0.0336f) continue;
                float turn = Mathf.Atan2(py, px) + Cell(i, j, 11 + layer) * 6.2832f;
                if (r > 0.012f && r < 0.0335f * Mathf.Sqrt(Mathf.Abs(Mathf.Cos(turn * 1.5f + 0.7f)))) tone = leaf;
                if (r < 0.0135f + 0.0105f * Mathf.Abs(Mathf.Cos(turn * 2.5f))) tone = layer == 0 ? honey : cream;
                if (r < 0.0062f) tone = coral;
            }
            return tone;
        }
    }
}
