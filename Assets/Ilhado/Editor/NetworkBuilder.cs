using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class NetworkBuilder
    {
        public const ushort defaultPort = 7777;
        public const uint tickRate = 30;

        public static void Run()
        {
            BuildWorldStatePrefab();
            RegisterNetworkPrefabs();
        }

        public static void BuildWorldStatePrefab()
        {
            GameObject root = BuildKit.NewObject("WorldState");
            var networkObject = root.AddComponent<NetworkObject>();
            networkObject.SynchronizeTransform = false;
            root.AddComponent<WorldState>();
            root.AddComponent<GroupManager>();
            root.AddComponent<ChatSystem>();
            root.AddComponent<ResourceSystem>();
            root.AddComponent<WorldDoors>();
            root.AddComponent<ProjectileSystem>();
            BossBuilder.Configure(root.AddComponent<BossDirector>());
            LootBuilder.Configure(root.AddComponent<GroundLoot>());
            root.AddComponent<FireSystem>();
            root.AddComponent<AirstrikeSystem>();
            root.AddComponent<WeatherSystem>();
            root.AddComponent<AdminSystem>();
            root.AddComponent<OrbitalSystem>();
            root.AddComponent<MoleSystem>();
            root.AddComponent<SupplyDropSystem>();
            root.AddComponent<SecretVault>();
            VehicleBuilder.Configure(root.AddComponent<VehicleSystem>());
            AltarBuilder.Configure(root.AddComponent<AltarSystem>());
            root.AddComponent<MapMarks>();
            root.AddComponent<TreasureSystem>();
            root.AddComponent<FishingSystem>();
            root.AddComponent<FarmSystem>();
            root.AddComponent<AuroraNet>();
            BuildKit.SavePrefab(root, AssetPaths.worldStatePrefab);
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Ilhado/Rede/Registrar prefabs de rede")]
        public static void RegisterNetworkPrefabs()
        {
            BuildKit.EnsureFolder(AssetPaths.netPrefabs);
            List<string> paths = FindNetworkPrefabPaths();
            foreach (string path in paths)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab != null && prefab.GetComponent<NetworkObject>() != null) TrySave(prefab, path);
            }
            AssetDatabase.SaveAssets();
            var valid = new List<GameObject>();
            var hashes = new Dictionary<uint, string>();
            int errors = 0;
            foreach (string path in paths)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null)
                {
                    Debug.LogError($"[NetworkBuilder] Não deu para carregar o prefab {path}");
                    errors++;
                    continue;
                }
                NetworkObject networkObject = prefab.GetComponent<NetworkObject>();
                if (networkObject == null)
                {
                    Debug.LogError($"[NetworkBuilder] Prefab de rede sem NetworkObject na raiz: {path}");
                    errors++;
                    continue;
                }
                if (prefab.GetComponentsInChildren<NetworkObject>(true).Length > 1)
                {
                    Debug.LogError($"[NetworkBuilder] NetworkObject aninhado (não suportado) em {path}");
                    errors++;
                }
                uint hash = ReadHash(networkObject);
                if (hash == 0) hash = RefreshHash(path);
                if (hash == 0)
                {
                    Debug.LogError($"[NetworkBuilder] GlobalObjectIdHash continua 0 em {path}; esse prefab não vai funcionar em rede.");
                    errors++;
                    continue;
                }
                if (hashes.TryGetValue(hash, out string other))
                {
                    Debug.LogError($"[NetworkBuilder] GlobalObjectIdHash {hash} repetido em {path} e {other}.");
                    errors++;
                    continue;
                }
                hashes.Add(hash, path);
                valid.Add(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            }
            NetworkPrefabsList list = LoadOrCreateList();
            foreach (NetworkPrefab entry in list.PrefabList.ToList()) list.Remove(entry);
            foreach (GameObject prefab in valid) list.Add(new NetworkPrefab { Prefab = prefab });
            EditorUtility.SetDirty(list);
            AssetDatabase.SaveAssets();
            if (!paths.Contains(AssetPaths.playerPrefab)) Debug.LogError($"[NetworkBuilder] Prefab do jogador ausente: {AssetPaths.playerPrefab}");
            if (!paths.Contains(AssetPaths.worldStatePrefab)) Debug.LogError($"[NetworkBuilder] Prefab do mundo ausente: {AssetPaths.worldStatePrefab}");
            string summary = $"[NetworkBuilder] {valid.Count} prefabs de rede registrados em {AssetPaths.networkPrefabsList}";
            if (errors > 0) Debug.LogError($"{summary} ({errors} problemas, veja os erros acima)");
            else Debug.Log(summary);
        }

        public static void ConfigureNetworkManager(GameObject go)
        {
            var manager = GetOrAdd<NetworkManager>(go);
            var transport = GetOrAdd<UnityTransport>(go);
            transport.ConnectionData = new UnityTransport.ConnectionAddressData { Address = "127.0.0.1", Port = defaultPort, ServerListenAddress = "0.0.0.0" };
            transport.ConnectTimeoutMS = 1000;
            transport.MaxConnectAttempts = 12;
            transport.DisconnectTimeoutMS = 20000;
            transport.MaxPacketQueueSize = Mathf.Max(transport.MaxPacketQueueSize, 512);
            if (manager.NetworkConfig == null) manager.NetworkConfig = new NetworkConfig();
            NetworkConfig config = manager.NetworkConfig;
            config.NetworkTransport = transport;
            config.PlayerPrefab = BuildKit.Load<GameObject>(AssetPaths.playerPrefab);
            NetworkPrefabsList list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(AssetPaths.networkPrefabsList);
            if (list == null)
            {
                RegisterNetworkPrefabs();
                list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(AssetPaths.networkPrefabsList);
            }
            if (config.Prefabs == null) config.Prefabs = new NetworkPrefabs();
            config.Prefabs.NetworkPrefabsLists = list != null ? new List<NetworkPrefabsList> { list } : new List<NetworkPrefabsList>();
            config.TickRate = tickRate;
            config.ConnectionApproval = true;
            config.EnableSceneManagement = false;
            config.ForceSamePrefabs = true;
            config.EnsureNetworkVariableLengthSafety = true;
            config.RecycleNetworkIds = true;
            config.ClientConnectionBufferTimeout = 15;
            manager.RunInBackground = true;
            var session = GetOrAdd<SessionManager>(go);
            session.port = defaultPort;
            session.worldStatePrefab = BuildKit.Load<GameObject>(AssetPaths.worldStatePrefab);
            GetOrAdd<SaveSystem>(go);
            GetOrAdd<DebugCheats>(go);
            EditorUtility.SetDirty(manager);
            EditorUtility.SetDirty(transport);
            EditorUtility.SetDirty(session);
            if (config.PlayerPrefab != null && list != null && !list.Contains(config.PlayerPrefab)) Debug.LogError("[NetworkBuilder] O prefab do jogador não está na lista de prefabs de rede.");
        }

        static uint RefreshHash(string path)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            NetworkObject networkObject = prefab != null ? prefab.GetComponent<NetworkObject>() : null;
            if (networkObject == null || !TrySave(prefab, path)) return 0;
            AssetDatabase.SaveAssets();
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            networkObject = prefab != null ? prefab.GetComponent<NetworkObject>() : null;
            return networkObject != null ? ReadHash(networkObject) : 0;
        }

        static bool TrySave(GameObject prefab, string path)
        {
            try
            {
                PrefabUtility.SavePrefabAsset(prefab);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"[NetworkBuilder] Falha ao salvar {path}: {exception.Message}");
                return false;
            }
        }

        static uint ReadHash(NetworkObject networkObject)
        {
            var serialized = new SerializedObject(networkObject);
            SerializedProperty property = serialized.FindProperty("GlobalObjectIdHash");
            uint serializedHash = property != null ? property.uintValue : 0u;
            return serializedHash != 0 ? serializedHash : networkObject.PrefabIdHash;
        }

        static List<string> FindNetworkPrefabPaths()
        {
            return AssetDatabase.FindAssets("t:Prefab", new[] { AssetPaths.netPrefabs }).Select(AssetDatabase.GUIDToAssetPath).Where(path => path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)).Distinct().OrderBy(path => path, StringComparer.Ordinal).ToList();
        }

        static NetworkPrefabsList LoadOrCreateList()
        {
            var list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(AssetPaths.networkPrefabsList);
            if (list != null) return list;
            if (AssetDatabase.LoadMainAssetAtPath(AssetPaths.networkPrefabsList) != null) AssetDatabase.DeleteAsset(AssetPaths.networkPrefabsList);
            BuildKit.EnsureParentFolder(AssetPaths.networkPrefabsList);
            list = ScriptableObject.CreateInstance<NetworkPrefabsList>();
            list.name = "NetworkPrefabs";
            AssetDatabase.CreateAsset(list, AssetPaths.networkPrefabsList);
            return list;
        }

        static T GetOrAdd<T>(GameObject go) where T : Component
        {
            T component = go.GetComponent<T>();
            return component != null ? component : go.AddComponent<T>();
        }
    }
}
