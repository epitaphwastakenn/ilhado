using System;
using System.Text;
using Unity.Collections;

namespace Ilhado
{
    public static class NetText
    {
        public const string reasonMarker = "[ilhado]";
        public const string defaultPlayerName = "Sobrevivente";
        public const int maxPlayerNameLength = 20;
        public const int maxPlayerNameBytes = 29;

        public static FixedString32Bytes ToFixed32(string text)
        {
            var value = new FixedString32Bytes();
            if (!string.IsNullOrEmpty(text)) value.CopyFromTruncated(text);
            return value;
        }

        public static FixedString64Bytes ToFixed64(string text)
        {
            var value = new FixedString64Bytes();
            if (!string.IsNullOrEmpty(text)) value.CopyFromTruncated(text);
            return value;
        }

        public static FixedString512Bytes ToFixed512(string text)
        {
            var value = new FixedString512Bytes();
            if (!string.IsNullOrEmpty(text)) value.CopyFromTruncated(text);
            return value;
        }

        public static string Clean(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text) || maxLength <= 0) return string.Empty;
            var builder = new StringBuilder(Math.Min(text.Length, maxLength + 8));
            foreach (char character in text)
            {
                if (char.IsControl(character)) builder.Append(' ');
                else if (character == '<') builder.Append('\u2039');
                else if (character == '>') builder.Append('\u203A');
                else builder.Append(character);
            }
            string clean = builder.ToString().Trim();
            if (clean.Length <= maxLength) return clean;
            int cut = maxLength;
            if (char.IsHighSurrogate(clean[cut - 1])) cut--;
            return clean.Substring(0, cut).TrimEnd();
        }

        public static string CleanPlayerName(string name)
        {
            var builder = new StringBuilder(maxPlayerNameLength);
            if (name != null)
            {
                for (int i = 0; i < name.Length && builder.Length < maxPlayerNameLength; i++)
                {
                    char character = name[i];
                    if (char.IsControl(character) || character == '<' || character == '>' || char.IsSurrogate(character)) continue;
                    builder.Append(character);
                }
            }
            string clean = builder.ToString().Trim();
            while (clean.Length > 0 && Encoding.UTF8.GetByteCount(clean) > maxPlayerNameBytes) clean = clean.Substring(0, clean.Length - 1);
            clean = clean.TrimEnd();
            return clean.Length == 0 ? defaultPlayerName : clean;
        }

        public static bool SameName(string a, string b)
        {
            if (a == null || b == null) return false;
            return string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public static string StripReasonMarker(string reason)
        {
            if (string.IsNullOrEmpty(reason)) return null;
            int index = reason.IndexOf(reasonMarker, StringComparison.Ordinal);
            if (index < 0) return null;
            return reason.Substring(index + reasonMarker.Length).Trim();
        }
    }
}
