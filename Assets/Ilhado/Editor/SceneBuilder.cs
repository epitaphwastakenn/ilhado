using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Ilhado.EditorTools
{
    public static class SceneBuilder
    {
        public static void Run()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var sunObject = new GameObject("Sol");
            var sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Hard;
            sunObject.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            var database = new GameObject("Database").AddComponent<GameDatabase>();
            ItemDatabaseBuilder.Configure(database);
            database.maps = WorldBuilder.LoadMaps();
            database.buildCatalog = BuildKit.Load<BuildCatalog>(AssetPaths.buildCatalog);
            database.shops = EnemyBuilder.AllShops();
            database.enemyPrefabs = EnemyBuilder.AllEnemyPrefabs();
            database.bossPrefabs = BossPrefabs();

            var network = new GameObject("NetworkManager");
            NetworkBuilder.ConfigureNetworkManager(network);
            var session = network.GetComponent<SessionManager>();

            var world = new GameObject("Mundo");
            var terrain = world.AddComponent<TerrainGenerator>();
            var pois = world.AddComponent<PoiGenerator>();
            var cycle = world.AddComponent<DayNightCycle>();
            world.AddComponent<LampDirector>();
            WorldBuilder.Configure(terrain);
            WorldBuilder.Configure(pois);
            WorldBuilder.Configure(cycle, sun);

            new GameObject("Inimigos").AddComponent<EnemyManager>();
            var building = new GameObject("Construcao").AddComponent<BuildingSystem>();
            BuildingBuilder.Configure(building);

            Camera menuCamera = CreateMenuCamera();
            if (session != null) session.menuCamera = menuCamera;

            var display = (GameObject)PrefabUtility.InstantiatePrefab(Prefab(AssetPaths.pixelDisplayPrefab));
            var pixels = display.GetComponent<PixelRenderer>();
            if (pixels != null) pixels.fallbackCamera = menuCamera;

            var ui = new GameObject("UI").AddComponent<UiRoot>();
            ui.previewPrefab = Prefab(AssetPaths.characterPreviewPrefab);

            var events = new GameObject("EventSystem");
            events.AddComponent<EventSystem>();
            events.AddComponent<InputSystemUIInputModule>();

            new GameObject("Audio").AddComponent<SfxPlayer>();

            var post = new GameObject("PosProcessamento");
            var volume = post.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = BuildKit.Load<VolumeProfile>(AssetPaths.volumeProfile);

            BuildKit.EnsureParentFolder(AssetPaths.gameScene);
            EditorSceneManager.SaveScene(scene, AssetPaths.gameScene);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(AssetPaths.gameScene, true) };
        }

        static Camera CreateMenuCamera()
        {
            var go = new GameObject("MenuCamera");
            go.transform.SetPositionAndRotation(new Vector3(0f, 60f, -170f), Quaternion.Euler(18f, 0f, 0f));
            var camera = go.AddComponent<Camera>();
            camera.fieldOfView = 55f;
            camera.nearClipPlane = 0.3f;
            camera.farClipPlane = 1500f;
            camera.cullingMask = ~Layers.viewModelMask;
            UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
            data.renderType = CameraRenderType.Base;
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.None;
            go.AddComponent<AudioListener>();
            return camera;
        }

        static GameObject Prefab(string path)
        {
            GameObject prefab = BuildKit.Load<GameObject>(path);
            if (prefab == null) throw new System.InvalidOperationException($"[Builder] Prefab necessário para a cena não existe: {path}");
            return prefab;
        }

        static GameObject[] BossPrefabs()
        {
            var results = new List<GameObject>();
            string folder = AssetPaths.netPrefabs + "/Bosses";
            if (!AssetDatabase.IsValidFolder(folder)) return results.ToArray();
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { folder }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab != null && prefab.GetComponent<BossBase>() != null) results.Add(prefab);
            }
            results.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            return results.ToArray();
        }
    }
}
