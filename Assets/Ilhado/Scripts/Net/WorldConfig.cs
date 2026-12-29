using System;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public struct WorldConfig
    {
        public const string defaultWorldName = "Meu Mundo";
        public const int maxWorldNameLength = 28;
        public const float defaultDayLength = 400f;
        public const float defaultNightLength = 200f;
        public const int defaultBossIntervalDays = 5;

        public string worldName;
        public int mapIndex;
        public int seed;
        public bool pvp;
        public bool coop;
        public float dayLength;
        public float nightLength;
        public int bossIntervalDays;
        public int worldGeneration;

        public static WorldConfig Default()
        {
            return new WorldConfig { worldName = defaultWorldName, mapIndex = 0, seed = RandomSeed(), pvp = true, dayLength = defaultDayLength, nightLength = defaultNightLength, bossIntervalDays = defaultBossIntervalDays };
        }

        public static int RandomSeed() => UnityEngine.Random.Range(1, 1000000);

        public WorldConfig Sanitized()
        {
            WorldConfig copy = this;
            copy.worldName = CleanName(worldName);
            int mapCount = Game.data != null && Game.data.maps != null ? Game.data.maps.Length : 0;
            copy.mapIndex = mapCount > 0 ? Mathf.Clamp(mapIndex, 0, mapCount - 1) : Mathf.Max(0, mapIndex);
            copy.dayLength = dayLength > 0f ? Mathf.Clamp(dayLength, 30f, 7200f) : defaultDayLength;
            copy.nightLength = nightLength > 0f ? Mathf.Clamp(nightLength, 30f, 7200f) : defaultNightLength;
            copy.bossIntervalDays = bossIntervalDays > 0 ? Mathf.Clamp(bossIntervalDays, 1, 99) : defaultBossIntervalDays;
            copy.worldGeneration = worldGeneration > 0 ? Mathf.Min(worldGeneration, PieceCatalog.NewestFor(copy.mapIndex)) : PieceCatalog.NewestFor(copy.mapIndex);
            return copy;
        }

        public static string CleanName(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return defaultWorldName;
            var builder = new StringBuilder(value.Length);
            foreach (char character in value)
            {
                if (char.IsControl(character) || character == '<' || character == '>' || character == '|') continue;
                builder.Append(character);
            }
            string clean = builder.ToString().Trim();
            if (clean.Length > maxWorldNameLength) clean = clean.Substring(0, maxWorldNameLength).Trim();
            return clean.Length == 0 ? defaultWorldName : clean;
        }
    }
}
