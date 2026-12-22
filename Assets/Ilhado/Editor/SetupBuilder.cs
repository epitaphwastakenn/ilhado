using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado.EditorTools
{
    public static class SetupBuilder
    {
        public static void Run()
        {
            ImportTextMeshPro();
            EnsureLayers();
            TunePipeline(AssetPaths.pipelineAsset);
            TunePipeline(AssetPaths.mobilePipelineAsset);
            DisableAmbientOcclusion(AssetPaths.rendererAsset);
            SceneryBuilder.AddFeature(AssetPaths.rendererAsset);
            ConfigureQuality();
            ConfigurePhysics();
            ConfigurePlayer();
            MarkSettingsDirty("ProjectSettings/QualitySettings.asset");
            MarkSettingsDirty("ProjectSettings/DynamicsManager.asset");
            MarkSettingsDirty("ProjectSettings/ProjectSettings.asset");
            CreateVolumeProfile();
            AssetDatabase.SaveAssets();
        }

        static void DisableAmbientOcclusion(string path)
        {
            var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
            if (rendererData == null)
            {
                Debug.LogWarning($"[Builder] Renderer não encontrado: {path}");
                return;
            }
            foreach (ScriptableRendererFeature feature in rendererData.rendererFeatures)
            {
                if (feature == null || feature.GetType().Name != "ScreenSpaceAmbientOcclusion" || !feature.isActive) continue;
                feature.SetActive(false);
                EditorUtility.SetDirty(feature);
                EditorUtility.SetDirty(rendererData);
            }
        }

        static Object LoadSettings(string path)
        {
            Object[] found = AssetDatabase.LoadAllAssetsAtPath(path);
            return found != null && found.Length > 0 ? found[0] : null;
        }

        static void MarkSettingsDirty(string path)
        {
            Object settings = LoadSettings(path);
            if (settings != null) EditorUtility.SetDirty(settings);
        }

        static void EnsureLayers()
        {
            Object tagManagerAsset = LoadSettings("ProjectSettings/TagManager.asset");
            if (tagManagerAsset == null)
            {
                Debug.LogWarning("[Builder] ProjectSettings/TagManager.asset não encontrado; camadas não conferidas.");
                return;
            }
            var tagManager = new SerializedObject(tagManagerAsset);
            SerializedProperty layers = tagManager.FindProperty("layers");
            if (layers == null || !layers.isArray)
            {
                Debug.LogWarning("[Builder] Lista de camadas não encontrada no TagManager; camadas não conferidas.");
                return;
            }
            bool changed = false;
            foreach (int layer in new[] { Layers.world, Layers.enemy, Layers.viewModel, Layers.player, Layers.structure, Layers.item, Layers.boss, Layers.vehicle, Layers.vehicleHull })
            {
                string layerName = Layers.NameOf(layer);
                if (string.IsNullOrEmpty(layerName) || layer >= layers.arraySize) continue;
                SerializedProperty entry = layers.GetArrayElementAtIndex(layer);
                if (entry.stringValue == layerName) continue;
                entry.stringValue = layerName;
                changed = true;
            }
            if (changed) tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        static void TunePipeline(string path)
        {
            Object asset = AssetDatabase.LoadMainAssetAtPath(path);
            if (asset == null)
            {
                Debug.LogWarning($"[Builder] Asset do URP não encontrado: {path}");
                return;
            }
            var serialized = new SerializedObject(asset);
            SetNumber(serialized, "m_MSAA", 1f);
            SetNumber(serialized, "m_RenderScale", 1f);
            SetNumber(serialized, "m_UpscalingFilter", 0f);
            SetNumber(serialized, "m_SupportsHDR", 1f);
            SetNumber(serialized, "m_MainLightShadowmapResolution", 2048f);
            SetNumber(serialized, "m_ShadowDistance", 120f);
            SetNumber(serialized, "m_ShadowCascadeCount", 3f);
            SetNumber(serialized, "m_SoftShadowsSupported", path == AssetPaths.pipelineAsset ? 1f : 0f);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        static void SetNumber(SerializedObject serialized, string propertyName, float value)
        {
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogWarning($"[Builder] Propriedade {propertyName} não existe em {serialized.targetObject.name}; ignorada.");
                return;
            }
            switch (property.propertyType)
            {
                case SerializedPropertyType.Boolean:
                    property.boolValue = value != 0f;
                    break;
                case SerializedPropertyType.Integer:
                case SerializedPropertyType.Enum:
                    property.intValue = Mathf.RoundToInt(value);
                    break;
                case SerializedPropertyType.Float:
                    property.floatValue = value;
                    break;
                default:
                    Debug.LogWarning($"[Builder] Propriedade {propertyName} de {serialized.targetObject.name} tem tipo inesperado ({property.propertyType}); ignorada.");
                    break;
            }
        }

        static void ConfigureQuality()
        {
            int levelCount = QualitySettings.names.Length;
            int current = QualitySettings.GetQualityLevel();
            try
            {
                for (int level = 0; level < levelCount; level++)
                {
                    QualitySettings.SetQualityLevel(level, false);
                    QualitySettings.vSyncCount = 1;
                }
            }
            finally
            {
                QualitySettings.SetQualityLevel(current, false);
            }
        }

        static void ConfigurePhysics()
        {
            for (int layer = 0; layer < 32; layer++) Physics.IgnoreLayerCollision(Layers.viewModel, layer, true);
            Physics.IgnoreLayerCollision(Layers.item, Layers.player, true);
            Physics.IgnoreLayerCollision(Layers.item, Layers.enemy, true);
            Physics.IgnoreLayerCollision(Layers.item, Layers.item, true);
            Physics.IgnoreLayerCollision(Layers.item, Layers.boss, true);
            Physics.IgnoreLayerCollision(Layers.item, Layers.pane, true);
            Physics.IgnoreLayerCollision(Layers.enemy, Layers.enemy, true);
            Physics.IgnoreLayerCollision(Layers.enemy, Layers.boss, true);
            Physics.IgnoreLayerCollision(Layers.boss, Layers.boss, true);
            Physics.IgnoreLayerCollision(Layers.boss, Layers.structure, true);
            Physics.IgnoreLayerCollision(Layers.boss, Layers.player, true);
            ConfigureVehicles();
        }

        static void ConfigureVehicles()
        {
            int solid = Layers.defaultMask | Layers.worldMask | Layers.structureMask | 1 << Layers.pane | Layers.vehicleMask;
            int living = Layers.playerMask | Layers.enemyMask | Layers.bossMask | Layers.itemMask;
            for (int layer = 0; layer < 32; layer++)
            {
                Physics.IgnoreLayerCollision(Layers.vehicle, layer, (solid & 1 << layer) == 0);
                Physics.IgnoreLayerCollision(Layers.vehicleHull, layer, (living & 1 << layer) == 0);
            }
        }

        static void ImportTextMeshPro()
        {
            if (AssetDatabase.LoadMainAssetAtPath("Assets/TextMesh Pro/Resources/TMP Settings.asset") != null) return;
            Debug.LogWarning("[Builder] TMP Essential Resources não encontrado em Assets/TextMesh Pro. Importe pelo menu Window > TextMeshPro > Import TMP Essential Resources.");
        }

        static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "Ilhado";
            PlayerSettings.productName = "Ilhado";
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.visibleInBackground = true;
        }

        static void CreateVolumeProfile()
        {
            string path = AssetPaths.volumeProfile;
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.DeleteAsset(path);
                BuildKit.EnsureParentFolder(path);
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                profile.name = "PostProfile";
                AssetDatabase.CreateAsset(profile, path);
            }
            else
            {
                foreach (VolumeComponent component in profile.components.ToArray())
                {
                    if (component == null) continue;
                    AssetDatabase.RemoveObjectFromAsset(component);
                    Object.DestroyImmediate(component, true);
                }
                profile.components.Clear();
            }

            var tonemapping = profile.Add<Tonemapping>(true);
            tonemapping.mode.Override(TonemappingMode.Neutral);
            AssetDatabase.AddObjectToAsset(tonemapping, profile);

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1f);
            bloom.intensity.Override(0.55f);
            bloom.scatter.Override(0.66f);
            AssetDatabase.AddObjectToAsset(bloom, profile);

            var colorAdjustments = profile.Add<ColorAdjustments>(true);
            colorAdjustments.postExposure.Override(0f);
            colorAdjustments.contrast.Override(8f);
            colorAdjustments.saturation.Override(15f);
            AssetDatabase.AddObjectToAsset(colorAdjustments, profile);

            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.18f);
            vignette.smoothness.Override(0.4f);
            AssetDatabase.AddObjectToAsset(vignette, profile);

            EditorUtility.SetDirty(profile);
        }
    }
}
