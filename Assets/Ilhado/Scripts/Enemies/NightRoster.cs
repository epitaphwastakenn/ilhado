using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [Serializable]
    public class NightSpawn
    {
        public string enemyId;
        public int firstDay = 1;
        public float weight = 1f;
        public int groupMin = 2;
        public int groupMax = 4;
        public int limit = 12;

        public NightSpawn()
        {
        }

        public NightSpawn(string enemyId, int firstDay, float weight, int groupMin, int groupMax, int limit)
        {
            this.enemyId = enemyId;
            this.firstDay = firstDay;
            this.weight = weight;
            this.groupMin = groupMin;
            this.groupMax = groupMax;
            this.limit = limit;
        }
    }

    [NoAutoStaticsCleanup]
    public static class NightRoster
    {
        public const int growthDays = 5;
        public const int maxGrowth = 2;
        public const int mixedFromDay = 3;
        public const float mixedChance = 0.4f;

        static readonly List<NightSpawn> open = new List<NightSpawn>(16);

        public static int Available(MapDefinition map, int day)
        {
            int count = 0;
            if (map == null || map.nightEnemies == null) return 0;
            for (int i = 0; i < map.nightEnemies.Length; i++)
            {
                if (map.nightEnemies[i] != null && map.nightEnemies[i].firstDay <= day) count++;
            }
            return count;
        }

        public static NightSpawn Pick(MapDefinition map, int day, string avoidId, IReadOnlyList<Enemy> alive)
        {
            if (map == null || map.nightEnemies == null) return null;
            open.Clear();
            float total = 0f;
            for (int i = 0; i < map.nightEnemies.Length; i++)
            {
                NightSpawn entry = map.nightEnemies[i];
                if (entry == null || entry.firstDay > day || string.IsNullOrEmpty(entry.enemyId) || entry.enemyId == avoidId) continue;
                if (Count(alive, entry.enemyId) >= entry.limit) continue;
                open.Add(entry);
                total += Weight(entry, day);
            }
            if (open.Count == 0) return null;
            float roll = Random.value * total;
            NightSpawn choice = open[open.Count - 1];
            for (int i = 0; i < open.Count; i++)
            {
                roll -= Weight(open[i], day);
                if (roll > 0f) continue;
                choice = open[i];
                break;
            }
            open.Clear();
            return choice;
        }

        public static int GroupSize(NightSpawn entry, int day, IReadOnlyList<Enemy> alive)
        {
            int growth = entry.groupMax > 1 ? Mathf.Min(maxGrowth, Mathf.Max(0, day - 1) / growthDays) : 0;
            int size = Random.Range(entry.groupMin, entry.groupMax + 1) + growth;
            return Mathf.Clamp(size, 1, Mathf.Max(1, entry.limit - Count(alive, entry.enemyId)));
        }

        static float Weight(NightSpawn entry, int day) => entry.weight * (entry.firstDay == day && day > 1 ? 2.2f : 1f);

        static int Count(IReadOnlyList<Enemy> alive, string enemyId)
        {
            int count = 0;
            if (alive == null) return 0;
            for (int i = 0; i < alive.Count; i++)
            {
                if (alive[i] != null && alive[i].isAlive && alive[i].enemyId == enemyId) count++;
            }
            return count;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            open.Clear();
        }
    }
}
