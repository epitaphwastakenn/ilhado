using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class WorldBuilder
    {
        public const string waterPrefabPath = WorldPropBuilder.waterPrefabPath;
        public const string plantedBushPrefabPath = WorldPropBuilder.plantedBushPrefabPath;

        public static void Run()
        {
            if (FireMaterials.flora == null) FireMaterials.Run();
            Material lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            Material glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            Material particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            BuildKit.EnsureFolder(WorldPropBuilder.meshFolder);
            BuildKit.EnsureFolder(WorldPropBuilder.propFolder);
            BuildKit.EnsureFolder(WorldPropBuilder.vfxFolder);
            BuildKit.EnsureFolder(AssetPaths.mapsFolder);
            WorldProps props = WorldPropBuilder.Build(lit, glow, particle);
            AbismoFlora.Run();
            WorldMapBuilder.Build(props);
            CaveBuilder.Run();
            AssetDatabase.SaveAssets();
        }

        public static void Configure(TerrainGenerator terrain)
        {
            if (terrain == null) return;
            terrain.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            terrain.transform.localScale = Vector3.one;
            terrain.terrainMaterial = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            Transform props = terrain.transform.Find("Props");
            if (props == null)
            {
                props = new GameObject("Props").transform;
                props.SetParent(terrain.transform, false);
            }
            terrain.propsRoot = props;
            terrain.waterPrefab = BuildKit.Load<GameObject>(waterPrefabPath);
            terrain.plantedBushPrefab = BuildKit.Load<GameObject>(plantedBushPrefabPath);
            CaveBuilder.Configure(terrain);
            var ambience = terrain.GetComponent<WorldAmbience>();
            if (ambience == null) ambience = terrain.gameObject.AddComponent<WorldAmbience>();
            ambience.snowPrefab = BuildKit.Load<GameObject>(WorldPropBuilder.snowAmbiencePath);
            ambience.dustPrefab = BuildKit.Load<GameObject>(WorldPropBuilder.dustAmbiencePath);
            ambience.fireflyPrefab = BuildKit.Load<GameObject>(WorldPropBuilder.fireflyAmbiencePath);
            EditorUtility.SetDirty(ambience);
            Transform oldWater = terrain.transform.Find("Agua");
            if (oldWater != null) Object.DestroyImmediate(oldWater.gameObject);
            terrain.water = null;
            if (terrain.waterPrefab != null)
            {
                var water = (GameObject)PrefabUtility.InstantiatePrefab(terrain.waterPrefab, terrain.transform);
                water.name = "Agua";
                water.transform.localPosition = Vector3.zero;
                terrain.water = water.GetComponentInChildren<Renderer>();
            }
            EditorUtility.SetDirty(terrain);
        }

        public static void Configure(PoiGenerator pois)
        {
            if (pois == null) return;
            pois.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            pois.transform.localScale = Vector3.one;
            pois.material = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            pois.glowMaterial = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            pois.glassMaterial = BuildKit.Load<Material>(AssetPaths.paletteGlassMaterial);
            pois.lootCratePrefab = Optional(AssetPaths.lootCratePrefab);
            pois.militaryCratePrefab = Optional(AssetPaths.militaryCratePrefab);
            pois.cratePrefabs = CrateBuilder.LoadPrefabs();
            pois.traderPrefab = Optional(AssetPaths.traderPrefab);
            pois.campfirePrefab = BuildKit.Load<GameObject>(WorldPropBuilder.campfirePrefabPath);
            pois.lampPrefab = BuildKit.Load<GameObject>(WorldPropBuilder.lampPrefabPath);
            pois.beaconPrefab = BuildKit.Load<GameObject>(WorldPropBuilder.beaconPrefabPath);
            pois.blinkPrefab = BuildKit.Load<GameObject>(WorldPropBuilder.blinkPrefabPath);
            pois.torchPrefab = BuildKit.Load<GameObject>(WorldPropBuilder.torchPrefabPath);
            EditorUtility.SetDirty(pois);
        }

        public static void Configure(DayNightCycle cycle, Light sun)
        {
            if (cycle == null) return;
            cycle.sun = sun;
            cycle.skyboxMaterial = BuildKit.Load<Material>(AssetPaths.skyboxMaterial);
            cycle.eyeMaterial = BuildKit.Load<Material>(AssetPaths.eyeMaterial);
            cycle.hazeMaterials = new[] { BuildKit.Load<Material>(AssetPaths.hazeMaterial), WeaponFxMaterials.Smoke(), BuildKit.Load<Material>(AssetPaths.paletteGlassMaterial) };
            if (sun != null)
            {
                sun.type = LightType.Directional;
                sun.shadows = LightShadows.Hard;
                sun.shadowStrength = 0.85f;
                sun.color = new Color(1f, 0.95f, 0.85f);
                sun.intensity = 1.25f;
                sun.useColorTemperature = false;
                sun.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
                RenderSettings.sun = sun;
                EditorUtility.SetDirty(sun);
            }
            if (cycle.skyboxMaterial != null) RenderSettings.skybox = cycle.skyboxMaterial;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0042f;
            RenderSettings.fogColor = new Color(0.67f, 0.83f, 0.98f);
            EditorUtility.SetDirty(cycle);
        }

        public static MapDefinition[] LoadMaps()
        {
            var maps = new List<MapDefinition>(4);
            foreach (string path in new[] { AssetPaths.mapIlha, AssetPaths.mapTundra, AssetPaths.mapDeserto, AssetPaths.mapAbismo })
            {
                var map = AssetDatabase.LoadAssetAtPath<MapDefinition>(path);
                if (map != null) maps.Add(map);
                else Debug.LogError($"[Builder] Mapa não encontrado: {path}");
            }
            return maps.ToArray();
        }

        static GameObject Optional(string path)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) Debug.LogWarning($"[Builder] Prefab opcional ainda não existe: {path}");
            return prefab;
        }
    }
}
