using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class FireBuilder
    {
        static GameObject StrikeCircle()
        {
            GameObject root = BuildKit.NewObject("CirculoDeAtaque");
            var kit = new MeshKit();
            kit.Box(Vector3.zero, Vector3.one, Swatch.White);
            MeshRenderer renderer = BuildKit.AddMesh(root, BuildKit.SaveMesh(kit, meshFolder + "/Cubo.asset"), FireMaterials.circle, false);
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            root.AddComponent<GroundCircle>().body = renderer;
            return BuildKit.SavePrefab(root, prefabFolder + "/CirculoDeAtaque.prefab");
        }

        static GameObject Speaker()
        {
            GameObject root = BuildKit.NewObject("VozDeRadio");
            AudioSource source = Voice(root, 3f, 45f);
            source.priority = 60;
            return BuildKit.SavePrefab(root, prefabFolder + "/VozDeRadio.prefab");
        }

        static AudioSource Voice(GameObject holder, float near, float far)
        {
            var source = holder.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = near;
            source.maxDistance = far;
            source.dopplerLevel = 0f;
            return source;
        }

        static GameObject StrikePlanePrefab()
        {
            Material lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            Mesh hull = BuildKit.SaveMesh(AirstrikeModels.Plane(), meshFolder + "/Aviao.asset");
            Mesh blades = BuildKit.SaveMesh(AirstrikeModels.Propeller(), meshFolder + "/Helice.asset");
            Mesh bomb = BuildKit.SaveMesh(AirstrikeModels.Bomb(), meshFolder + "/Bomba.asset");
            GameObject root = BuildKit.NewObject("AviaoDeAtaque");
            var plane = root.AddComponent<StrikePlane>();
            GameObject body = BuildKit.NewObject("Fuselagem", root.transform);
            BuildKit.AddMesh(body, hull, lit);
            GameObject propeller = BuildKit.NewObject("Helice", root.transform);
            propeller.transform.localPosition = new Vector3(0f, -0.05f, 5.3f);
            BuildKit.AddMesh(propeller, blades, lit);
            plane.propeller = propeller.transform;
            plane.stores = new GameObject[StrikePlan.storesPerPlane];
            for (int i = 0; i < plane.stores.Length; i++)
            {
                GameObject store = BuildKit.NewObject("Bomba" + i, root.transform);
                store.transform.localPosition = AirstrikeModels.StorePoint(i % 2 == 0 ? -1 : 1, 2 - i / 2);
                BuildKit.AddMesh(store, bomb, lit);
                plane.stores[i] = store;
            }
            plane.trails = new[] { Vapor(root.transform, -7.4f), Vapor(root.transform, 7.4f) };
            AudioSource engine = Voice(root, 34f, 620f);
            engine.dopplerLevel = 1.1f;
            engine.priority = 20;
            engine.spread = 40f;
            engine.rolloffMode = AudioRolloffMode.Custom;
            engine.SetCustomCurve(AudioSourceCurveType.CustomRolloff, FxParticles.Curve((0f, 1f), (0.08f, 0.9f), (0.2f, 0.5f), (0.45f, 0.18f), (0.75f, 0.05f), (1f, 0f)));
            plane.engine = engine;
            return BuildKit.SavePrefab(root, prefabFolder + "/AviaoDeAtaque.prefab");
        }

        static TrailRenderer Vapor(Transform parent, float x)
        {
            GameObject holder = BuildKit.NewObject("Rastro", parent);
            holder.transform.localPosition = new Vector3(x, 0.2f, -0.2f);
            var trail = holder.AddComponent<TrailRenderer>();
            trail.time = 1.6f;
            trail.minVertexDistance = 4f;
            trail.widthCurve = FxParticles.Curve((0f, 0.12f), (0.3f, 0.32f), (1f, 0.75f));
            trail.colorGradient = FxParticles.Fade((0f, Color.white, 0.5f), (0.4f, Color.white, 0.22f), (1f, Color.white, 0f));
            trail.sharedMaterial = FireMaterials.vapor;
            trail.shadowCastingMode = ShadowCastingMode.Off;
            trail.receiveShadows = false;
            trail.alignment = LineAlignment.View;
            trail.textureMode = LineTextureMode.Stretch;
            trail.emitting = false;
            return trail;
        }

        static GameObject FallingBombPrefab()
        {
            Mesh mesh = BuildKit.SaveMesh(AirstrikeModels.Bomb(), meshFolder + "/Bomba.asset");
            GameObject root = BuildKit.NewObject("BombaCaindo");
            GameObject body = BuildKit.NewObject("Corpo", root.transform);
            body.transform.localScale = Vector3.one * 1.7f;
            BuildKit.AddMesh(body, mesh, BuildKit.Load<Material>(AssetPaths.paletteLitMaterial));
            var bomb = root.AddComponent<FallingBomb>();
            bomb.body = body.transform;
            AudioSource whistle = Voice(root, 12f, 190f);
            whistle.volume = 0.7f;
            whistle.dopplerLevel = 0.4f;
            bomb.whistle = whistle;
            return BuildKit.SavePrefab(root, prefabFolder + "/BombaCaindo.prefab");
        }
    }
}
