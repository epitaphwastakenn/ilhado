using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class ItemPrefabs
    {
        static NetworkManager cachedManager;
        static GameObject worldItemPrefab;
        static GameObject deathBagPrefab;
        static bool warnedWorldItem;
        static bool warnedDeathBag;

        public static GameObject worldItem => Find<WorldItem>(ref worldItemPrefab, ref warnedWorldItem);
        public static GameObject deathBag => Find<DeathBag>(ref deathBagPrefab, ref warnedDeathBag);

        public static Vector3 GroundPoint(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            bool hasTerrain = terrain != null && terrain.isGenerated;
            if (Physics.Raycast(position + Vector3.up * 0.75f, Vector3.down, out RaycastHit hit, 80f, Layers.groundMask, QueryTriggerInteraction.Ignore)) position = hit.point;
            else if (hasTerrain) position.y = terrain.GetHeight(position.x, position.z);
            if (hasTerrain) position.y = Mathf.Max(position.y, (AirPockets.LevelAt(position + Vector3.up * 0.1f, out float pool) ? pool : terrain.WaterLevelAt(position.x, position.z)) - 0.05f);
            return position;
        }

        static GameObject Find<T>(ref GameObject cache, ref bool warned) where T : Component
        {
            NetworkManager manager = NetworkManager.Singleton;
            if (manager != cachedManager)
            {
                cachedManager = manager;
                worldItemPrefab = null;
                deathBagPrefab = null;
                cache = null;
            }
            if (cache != null) return cache;
            if (manager == null || manager.NetworkConfig == null || manager.NetworkConfig.Prefabs == null) return null;
            NetworkPrefabs prefabs = manager.NetworkConfig.Prefabs;
            IReadOnlyList<NetworkPrefab> registered = prefabs.Prefabs;
            for (int i = 0; registered != null && i < registered.Count; i++)
            {
                GameObject candidate = registered[i] != null ? registered[i].Prefab : null;
                if (candidate != null && candidate.GetComponent<T>() != null) return cache = candidate;
            }
            List<NetworkPrefabsList> lists = prefabs.NetworkPrefabsLists;
            for (int l = 0; lists != null && l < lists.Count; l++)
            {
                if (lists[l] == null) continue;
                IReadOnlyList<NetworkPrefab> listed = lists[l].PrefabList;
                for (int i = 0; listed != null && i < listed.Count; i++)
                {
                    GameObject candidate = listed[i] != null ? listed[i].Prefab : null;
                    if (candidate != null && candidate.GetComponent<T>() != null) return cache = candidate;
                }
            }
            if (!warned)
            {
                warned = true;
                Debug.LogWarning("[Itens] Prefab de rede com " + typeof(T).Name + " não registrado no NetworkManager.");
            }
            return null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cachedManager = null;
            worldItemPrefab = null;
            deathBagPrefab = null;
            warnedWorldItem = false;
            warnedDeathBag = false;
        }
    }
}
