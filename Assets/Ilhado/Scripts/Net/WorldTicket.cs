using System.Globalization;

namespace Ilhado
{
    public struct WorldTicket
    {
        const string word = "mundo";
        const string format = "1";

        public int mapIndex;
        public int seed;
        public int worldGeneration;
        public int deadzoneSlot;
        public int deadzoneAnnexes;
        public string worldName;

        public bool Matches(WorldTicket other) => mapIndex == other.mapIndex && seed == other.seed && worldGeneration == other.worldGeneration && deadzoneSlot == other.deadzoneSlot && deadzoneAnnexes == other.deadzoneAnnexes;

        public string Write() => string.Join("|", word, format, Text(mapIndex), Text(seed), Text(worldGeneration), Text(deadzoneSlot), Text(deadzoneAnnexes), worldName);

        static string Text(int value) => value.ToString(CultureInfo.InvariantCulture);

        static bool Read(string text, out int value) => int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);

        public static bool TryRead(string text, out WorldTicket ticket)
        {
            ticket = default;
            if (string.IsNullOrEmpty(text)) return false;
            string[] parts = text.Split(new[] { '|' }, 8);
            if (parts.Length != 8 || parts[0] != word || parts[1] != format) return false;
            if (!Read(parts[2], out ticket.mapIndex) || !Read(parts[3], out ticket.seed) || !Read(parts[4], out ticket.worldGeneration)) return false;
            if (!Read(parts[5], out ticket.deadzoneSlot) || !Read(parts[6], out ticket.deadzoneAnnexes)) return false;
            ticket.worldName = NetText.Clean(parts[7], WorldConfig.maxWorldNameLength);
            return ticket.worldGeneration > 0;
        }
    }
}
