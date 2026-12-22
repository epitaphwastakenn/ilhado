using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PoiLetters
    {
        const string order = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-.";
        const string shapes = "0E11111F111111 1E11111E11111E 0E11101010110E 1E11111111111E 1F10101E10101F 1F10101E101010 0E11101711110F 1111111F111111 0E04040404040E 0702020202120C 11121418141211 1010101010101F 111B1515111111 11191513111111 0E11111111110E 1E11111E101010 0E11111115120D 1E11111E141211 0F10100E01011E 1F040404040404 1111111111110E 11111111110A04 11111115151B11 11110A040A1111 11110A04040404 1F01020408101F 0E11131519110E 040C040404040E 0E11010608101F 1F02040201110E 02060A121F0202 1F101E0101110E 0608101E11110E 1F010204080808 0E11110E11110E 0E11110F01020C 0000000E000000 00000000000C0C";
        static readonly Dictionary<char, byte[]> glyphs = Decode();

        static Dictionary<char, byte[]> Decode()
        {
            var result = new Dictionary<char, byte[]>();
            string[] parts = shapes.Split(' ');
            for (int i = 0; i < order.Length; i++)
            {
                var rows = new byte[7];
                for (int r = 0; r < 7; r++) rows[r] = System.Convert.ToByte(parts[i].Substring(r * 2, 2), 16);
                result[order[i]] = rows;
            }
            return result;
        }

        static char Plain(char letter, out int above, out bool below)
        {
            above = 0;
            below = false;
            switch (letter)
            {
                case 'Á': above = 1; return 'A';
                case 'É': above = 1; return 'E';
                case 'Í': above = 1; return 'I';
                case 'Ó': above = 1; return 'O';
                case 'Ú': above = 1; return 'U';
                case 'Ã': above = 2; return 'A';
                case 'Õ': above = 2; return 'O';
                case 'Â': above = 3; return 'A';
                case 'Ê': above = 3; return 'E';
                case 'Ô': above = 3; return 'O';
                case 'Ç': below = true; return 'C';
                default: return letter;
            }
        }

        static int Accent(int kind, int row)
        {
            if (kind == 1) return row == 0 ? 2 : 4;
            if (kind == 2) return row == 0 ? 9 : 22;
            return row == 0 ? 4 : 10;
        }

        public static int Columns(string text)
        {
            int total = 0;
            for (int i = 0; i < text.Length; i++) total += text[i] == ' ' ? 4 : 6;
            return Mathf.Max(1, total - 1);
        }

        public static void Write(ItemFrame f, Vector3 center, float pixel, string text, Swatch ink)
        {
            text = text.ToUpperInvariant();
            float left = center.x + Columns(text) * pixel * 0.5f;
            float top = center.y + pixel * 3.5f;
            int cursor = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == ' ')
                {
                    cursor += 4;
                    continue;
                }
                char letter = Plain(text[i], out int above, out bool below);
                if (!glyphs.TryGetValue(letter, out byte[] rows))
                {
                    cursor += 6;
                    continue;
                }
                for (int r = 0; r < 7; r++) Row(f, rows[r], left - cursor * pixel, top - (r + 0.5f) * pixel, center.z, pixel, ink);
                for (int r = 0; above > 0 && r < 2; r++) Row(f, Accent(above, r), left - cursor * pixel, top + (2.4f - r) * pixel, center.z, pixel, ink);
                for (int r = 0; below && r < 2; r++) Row(f, r == 0 ? 4 : 8, left - cursor * pixel, top - (7.5f + r) * pixel, center.z, pixel, ink);
                cursor += 6;
            }
        }

        static void Row(ItemFrame f, int bits, float left, float y, float z, float pixel, Swatch ink)
        {
            int start = -1;
            for (int c = 0; c <= 5; c++)
            {
                bool on = c < 5 && (bits >> (4 - c) & 1) != 0;
                if (on && start < 0) start = c;
                if (on || start < 0) continue;
                f.Card(new Vector3(left - (start + c) * 0.5f * pixel, y, z), (c - start) * pixel, pixel * 1.02f, ink);
                start = -1;
            }
        }
    }
}
