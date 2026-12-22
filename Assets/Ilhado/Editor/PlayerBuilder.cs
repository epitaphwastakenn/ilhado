using System.Collections.Generic;
using System.Reflection;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado.EditorTools
{
    public static class PlayerBuilder
    {
        public const string viewModelRigPath = AssetPaths.localPrefabs + "/Weapons/ViewModelRig.prefab";

        public static void Run()
        {
            Material lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            Material glow = AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteGlowMaterial);
            BuildPreview(lit, glow);
            BuildPlayer(lit, glow);
            AssetDatabase.SaveAssets();
        }

        static void BuildPreview(Material lit, Material glow)
        {
            GameObject root = BuildKit.NewObject("CharacterPreview");
            PlayerCharacterBuilder.Build(root, 0, lit, glow);
            BuildKit.SavePrefab(root, AssetPaths.characterPreviewPrefab);
        }

        static void BuildPlayer(Material lit, Material glow)
        {
            GameObject root = BuildKit.NewObject("Player", null, Layers.player);
            root.tag = "Player";
            root.AddComponent<NetworkObject>();
            ConfigureNetworkTransform(root.AddComponent<NetworkTransform>());
            ConfigureBody(root.AddComponent<CharacterController>());
            root.AddComponent<PlayerAgent>();
            root.AddComponent<PlayerMotor>();
            root.AddComponent<PlayerVitals>();
            root.AddComponent<PlayerInventory>();
            root.AddComponent<PlayerStats>();
            root.AddComponent<WeaponController>();
            var buildTool = root.AddComponent<BuildTool>();
            root.AddComponent<PlayerInteractor>();
            var avatar = root.AddComponent<PlayerAvatar>();

            GameObject modelObject = BuildKit.NewObject("Model", root.transform, Layers.player);
            PlayerCharacterBuilder.Build(modelObject, Layers.player, lit, glow);

            GameObject anchor = BuildKit.NewObject("NameAnchor", root.transform, Layers.player);
            anchor.transform.localPosition = new Vector3(0f, avatar.nameHeight, 0f);
            avatar.nameAnchor = anchor.transform;

            BuildCameraRig(root.transform);
            AssignIfEmpty(buildTool, "ghostValidMaterial", AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.ghostValidMaterial));
            AssignIfEmpty(buildTool, "ghostInvalidMaterial", AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.ghostInvalidMaterial));
            InvokeConfigureHooks(root);
            BuildKit.SavePrefab(root, AssetPaths.playerPrefab);
        }

        static void ConfigureNetworkTransform(NetworkTransform networkTransform)
        {
            networkTransform.AuthorityMode = NetworkTransform.AuthorityModes.Owner;
            networkTransform.SyncPositionX = true;
            networkTransform.SyncPositionY = true;
            networkTransform.SyncPositionZ = true;
            networkTransform.SyncRotAngleX = false;
            networkTransform.SyncRotAngleY = true;
            networkTransform.SyncRotAngleZ = false;
            networkTransform.SyncScaleX = false;
            networkTransform.SyncScaleY = false;
            networkTransform.SyncScaleZ = false;
            networkTransform.InLocalSpace = false;
            networkTransform.Interpolate = true;
            networkTransform.UseHalfFloatPrecision = false;
            networkTransform.PositionThreshold = 0.005f;
            networkTransform.RotAngleThreshold = 0.5f;
        }

        static void ConfigureBody(CharacterController body)
        {
            body.height = 1.8f;
            body.radius = 0.35f;
            body.center = new Vector3(0f, 0.9f, 0f);
            body.stepOffset = 0.45f;
            body.slopeLimit = 50f;
            body.skinWidth = 0.04f;
            body.minMoveDistance = 0f;
        }

        static void BuildCameraRig(Transform root)
        {
            GameObject rigObject = BuildKit.NewObject("CameraRig", root, Layers.player);
            rigObject.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            var rig = rigObject.AddComponent<PlayerCameraRig>();

            GameObject worldObject = BuildKit.NewObject("WorldCamera", rigObject.transform, Layers.player);
            var worldCamera = worldObject.AddComponent<Camera>();
            worldCamera.clearFlags = CameraClearFlags.Skybox;
            worldCamera.fieldOfView = 80f;
            worldCamera.nearClipPlane = 0.05f;
            worldCamera.farClipPlane = 1600f;
            worldCamera.cullingMask = ~Layers.viewModelMask;
            worldCamera.depth = -10f;
            worldCamera.allowMSAA = false;
            worldCamera.allowHDR = true;
            worldCamera.enabled = false;
            var listener = worldObject.AddComponent<AudioListener>();
            listener.enabled = false;

            GameObject viewModelObject = BuildKit.NewObject("ViewModelCamera", worldObject.transform, Layers.player);
            var viewModelCamera = viewModelObject.AddComponent<Camera>();
            viewModelCamera.clearFlags = CameraClearFlags.Depth;
            viewModelCamera.fieldOfView = 52f;
            viewModelCamera.nearClipPlane = 0.01f;
            viewModelCamera.farClipPlane = 10f;
            viewModelCamera.cullingMask = Layers.viewModelMask;
            viewModelCamera.allowMSAA = false;
            viewModelCamera.allowHDR = true;
            viewModelCamera.enabled = false;

            UniversalAdditionalCameraData baseData = worldCamera.GetUniversalAdditionalCameraData();
            baseData.renderType = CameraRenderType.Base;
            baseData.renderPostProcessing = false;
            baseData.antialiasing = AntialiasingMode.None;
            baseData.renderShadows = true;
            UniversalAdditionalCameraData overlayData = viewModelCamera.GetUniversalAdditionalCameraData();
            overlayData.renderType = CameraRenderType.Overlay;
            overlayData.renderPostProcessing = true;
            overlayData.antialiasing = AntialiasingMode.None;
            overlayData.renderShadows = false;
            AddToStack(baseData, viewModelCamera);

            GameObject lightObject = BuildKit.NewObject("Flashlight", worldObject.transform, Layers.player);
            lightObject.transform.SetLocalPositionAndRotation(new Vector3(0.14f, -0.1f, 0.12f), Quaternion.Euler(-3f, 0f, 0f));
            var flashlight = lightObject.AddComponent<Light>();
            flashlight.type = LightType.Spot;
            flashlight.range = 52f;
            flashlight.spotAngle = 74f;
            flashlight.innerSpotAngle = 28f;
            flashlight.intensity = 20f;
            flashlight.color = new Color(1f, 0.95f, 0.82f, 1f);
            flashlight.shadows = LightShadows.Hard;
            flashlight.shadowNearPlane = 1.1f;
            flashlight.enabled = false;
            var beam = lightObject.AddComponent<FlashlightBeam>();
            beam.beam = flashlight;
            beam.viewModelCamera = viewModelCamera;

            rig.worldCamera = worldCamera;
            rig.viewModelCamera = viewModelCamera;
            rig.flashlight = flashlight;
            rig.viewModelMirror = BuildKit.NewObject("ViewModelMirror", worldObject.transform, Layers.viewModel).transform;
            rig.viewModelRoot = AttachViewModelRig(rig.viewModelMirror);
        }

        static Transform AttachViewModelRig(Transform parent)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(viewModelRigPath);
            if (prefab == null)
            {
                Debug.LogWarning($"[Builder] ViewModelRig não encontrado em {viewModelRigPath}; o jogador ficará sem viewmodel em primeira pessoa.");
                return null;
            }
            var instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            if (instance == null)
            {
                Debug.LogWarning($"[Builder] Falha ao instanciar {viewModelRigPath}");
                return null;
            }
            instance.transform.SetParent(parent, false);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
            SetInstanceLayer(instance, Layers.viewModel);
            return instance.transform;
        }

        static void AddToStack(UniversalAdditionalCameraData baseData, Camera overlay)
        {
            List<Camera> stack = null;
            try
            {
                if (UniversalRenderPipeline.asset != null) stack = baseData.cameraStack;
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning($"[Builder] cameraStack indisponível ({exception.Message}), gravando direto no componente");
            }
            if (stack != null)
            {
                if (!stack.Contains(overlay)) stack.Add(overlay);
                return;
            }
            var serialized = new SerializedObject(baseData);
            SerializedProperty cameras = serialized.FindProperty("m_Cameras");
            if (cameras == null || !cameras.isArray)
            {
                Debug.LogError("[Builder] Não foi possível montar o camera stack do jogador");
                return;
            }
            cameras.arraySize = 1;
            cameras.GetArrayElementAtIndex(0).objectReferenceValue = overlay;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetInstanceLayer(GameObject target, int layer)
        {
            if (target.layer != layer)
            {
                target.layer = layer;
                PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            }
            foreach (Transform child in target.transform) SetInstanceLayer(child.gameObject, layer);
        }

        static void AssignIfEmpty(Component component, string propertyName, Object value)
        {
            if (component == null || value == null) return;
            var serialized = new SerializedObject(component);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property == null || property.propertyType != SerializedPropertyType.ObjectReference || property.objectReferenceValue != null) return;
            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        static void InvokeConfigureHooks(GameObject player)
        {
            foreach (System.Type type in typeof(PlayerBuilder).Assembly.GetTypes())
            {
                if (type == typeof(PlayerBuilder) || type.Namespace != "Ilhado.EditorTools" || !type.IsAbstract || !type.IsSealed) continue;
                MethodInfo method = type.GetMethod("ConfigurePlayer", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(GameObject) }, null);
                if (method == null) continue;
                try
                {
                    method.Invoke(null, new object[] { player });
                }
                catch (System.Exception exception)
                {
                    Debug.LogError($"[Builder] {type.Name}.ConfigurePlayer falhou: {exception.GetBaseException().Message}");
                }
            }
        }
    }
}
