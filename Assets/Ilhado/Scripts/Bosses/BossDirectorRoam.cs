using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public partial class BossDirector
    {
        public const float hudRange = 170f;
        const float eventRing = 26f;

        int newsDay = -1;

        public static bool unrest
        {
            get
            {
                BossBase boss = Game.bosses != null ? Game.bosses.activeBoss : null;
                return boss != null && boss.marches;
            }
        }

        public BossBase HudBoss(PlayerAgent viewer)
        {
            IReadOnlyList<BossBase> list = BossBase.all;
            BossBase nearest = null;
            float best = hudRange;
            for (int i = 0; viewer != null && i < list.Count; i++)
            {
                BossBase boss = list[i];
                if (boss == null || !boss.IsSpawned || !boss.isAlive || boss.isLurking) continue;
                float distance = BossBase.PlanarDistance(boss.transform.position, viewer.transform.position);
                if (distance >= best) continue;
                best = distance;
                nearest = boss;
            }
            return nearest;
        }

        public static string WhereText(Vector3 position)
        {
            PoiGenerator pois = Game.pois;
            if (pois == null || pois.pois.Count == 0) return string.Empty;
            PoiInfo near = pois.Nearest(position);
            return near.index < 0 || string.IsNullOrEmpty(near.name) ? string.Empty : " (perto de " + near.name + ")";
        }

        void TickNews(WorldState world)
        {
            int day = world.day.Value;
            if (newsDay == day || world.isNight) return;
            bool first = newsDay < 0;
            newsDay = day;
            BossBase boss = activeBoss;
            if (first || boss == null || Game.chat == null) return;
            Game.chat.ServerAnnounce(boss.displayName + " continua à solta" + WhereText(boss.transform.position) + ", com " + Mathf.CeilToInt(boss.health01 * 100f) + "% da vida. Ele não se cura: terminem o serviço.");
        }

        public BossBase ServerSpawnAdmin(string bossId, Vector3 position, PlayerAgent prey)
        {
            if (!IsServer || !IsSpawned || string.IsNullOrEmpty(bossId)) return null;
            GameObject prefab = PrefabFor(bossId);
            if (prefab == null || prefab.GetComponent<BossBase>().bossId != bossId) return null;
            BossBase boss = Spawn(prefab, position, position, 1f, 1f, 1f, true);
            if (boss != null && prey != null) boss.SetTarget(prey);
            return boss;
        }

        public int ServerSpawnEvent(Vector3 center, PlayerAgent prey)
        {
            MapDefinition map = Game.world != null ? Game.world.map : null;
            if (!IsServer || !IsSpawned || map == null || map.bosses == null || map.bosses.Length == 0) return 0;
            var order = new List<string>(map.bosses);
            for (int i = order.Count - 1; i > 0; i--)
            {
                int other = Random.Range(0, i + 1);
                (order[i], order[other]) = (order[other], order[i]);
            }
            float start = Random.Range(0f, 360f);
            int spawned = 0;
            for (int i = 0; i < 3; i++)
            {
                GameObject prefab = PrefabFor(order[i % order.Count]);
                if (prefab == null) continue;
                Vector3 position = center + Quaternion.Euler(0f, start + i * 120f, 0f) * Vector3.forward * eventRing;
                if (Game.terrain != null && Game.terrain.isGenerated) position = Game.terrain.ClampToBounds(position);
                BossBase boss = Spawn(prefab, position, center, 1f, 1f, 1f, true);
                if (boss == null) continue;
                spawned++;
                boss.ServerJoinTrial();
                if (prey != null) boss.SetTarget(prey);
            }
            return spawned;
        }
    }
}
