using System.Collections.Generic;

namespace Ilhado
{
    public static class BossBag
    {
        public static void Fill(List<string> bag, string[] bosses, int seed, int round, string lastId)
        {
            bag.Clear();
            if (bosses == null) return;
            for (int i = 0; i < bosses.Length; i++)
            {
                if (!string.IsNullOrEmpty(bosses[i]) && !bag.Contains(bosses[i])) bag.Add(bosses[i]);
            }
            var random = new System.Random(WorldNoise.Combine(WorldNoise.Combine(seed, WorldNoise.StableHash("chefes")), round));
            for (int i = bag.Count - 1; i > 0; i--) Swap(bag, i, random.Next(i + 1));
            if (bag.Count > 1 && bag[0] == lastId) Swap(bag, 0, 1 + random.Next(bag.Count - 1));
        }

        public static void Resume(List<string> bag, string[] bosses, int seed, int spawned, out int round, out string lastId)
        {
            round = 0;
            lastId = null;
            bag.Clear();
            if (bosses == null || bosses.Length == 0) return;
            int count = bosses.Length;
            round = spawned / count;
            if (spawned > 0) lastId = bosses[(spawned - 1) % count];
            Fill(bag, bosses, seed, round, lastId);
            for (int i = 0; i < spawned % count; i++) bag.Remove(bosses[i]);
        }

        static void Swap(List<string> bag, int a, int b)
        {
            string held = bag[a];
            bag[a] = bag[b];
            bag[b] = held;
        }
    }
}
