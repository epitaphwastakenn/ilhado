using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class FireBuilder
    {
        static GameObject StrikeCircle()
        {
            GameObject root = BuildKit.NewObject("CirculoDeAtaque");
            MeshRenderer renderer = BuildKit.AddMesh(root, null, FireMaterials.circle, false);
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            var circle = root.AddComponent<GroundCircle>();
            circle.body = renderer;
            circle.filter = root.GetComponent<MeshFilter>();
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
            holder.AddComponent<SoundMuffle>();
            return source;
        }

        static GameObject StrikePlanePrefab()
        {
            Material lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            Mesh hull = BuildKit.SaveMesh(WeaponModels.BomberPlane(), meshFolder + "/Aviao.asset");
            Mesh blades = BuildKit.SaveMesh(WeaponModels.PlanePropeller(), meshFolder + "/Helice.asset");
            Mesh disc = BuildKit.SaveMesh(BladeDisc(), meshFolder + "/DiscoDaHelice.asset");
            GameObject root = BuildKit.NewObject("AviaoDeAtaque");
            var plane = root.AddComponent<StrikePlane>();
            GameObject body = BuildKit.NewObject("Fuselagem", root.transform);
            BuildKit.AddMesh(body, hull, lit);
            Vector3[] hubs = WeaponModels.PlaneHubs();
            plane.propellers = new Transform[hubs.Length];
            for (int i = 0; i < hubs.Length; i++)
            {
                GameObject propeller = BuildKit.NewObject("Helice" + i, root.transform);
                propeller.transform.localPosition = hubs[i];
                BuildKit.AddMesh(propeller, blades, lit);
                plane.propellers[i] = propeller.transform;
                GameObject blur = BuildKit.NewObject("Giro" + i, root.transform);
                blur.transform.localPosition = hubs[i] + new Vector3(0f, 0f, 0.03f);
                BuildKit.AddMesh(blur, disc, FireMaterials.blades, false);
                for (int side = -1; side <= 1; side += 2) EngineGlow(root.transform, hubs[i] + new Vector3(side * 0.66f, -0.18f, -2.1f));
            }
            plane.trails = new[] { Vapor(root.transform, -10f), Vapor(root.transform, 10f) };
            Beacon(root.transform, "LuzVermelha", new Vector3(-10.05f, 0.16f, 0.45f), new Color(1f, 0.07f, 0.04f, 0.34f), 1f, 2.7f);
            Beacon(root.transform, "LuzVerde", new Vector3(10.05f, 0.16f, 0.45f), new Color(0.08f, 1f, 0.25f, 0.3f), 1f, 2.7f);
            Beacon(root.transform, "LuzBranca", new Vector3(0f, 2.36f, -6.35f), new Color(1f, 0.95f, 0.85f, 0.5f), 0.09f, 3.6f);
            AudioSource engine = Voice(root, 34f, 620f);
            engine.dopplerLevel = 1.1f;
            engine.priority = 20;
            engine.spread = 40f;
            engine.rolloffMode = AudioRolloffMode.Custom;
            engine.SetCustomCurve(AudioSourceCurveType.CustomRolloff, FxParticles.Curve((0f, 1f), (0.08f, 0.9f), (0.2f, 0.5f), (0.45f, 0.18f), (0.75f, 0.05f), (1f, 0f)));
            plane.engine = engine;
            return BuildKit.SavePrefab(root, prefabFolder + "/AviaoDeAtaque.prefab");
        }

        static MeshKit BladeDisc()
        {
            const int sides = 20;
            const float radius = 1.62f;
            var kit = new MeshKit();
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides;
                float b = (i + 1) * Mathf.PI * 2f / sides;
                kit.TriangleFacing(Vector3.zero, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * radius, new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f) * radius, Vector3.forward, Swatch.White);
            }
            return kit;
        }

        static void EngineGlow(Transform parent, Vector3 position)
        {
            var hot = new Color(1f, 0.42f, 0.12f, 0.55f);
            FxParticles.Add(parent, new FxSpec { name = "Escape", kind = FxKind.Glow, material = FireMaterials.flash, loop = true, play = true, world = false, prewarm = true, rate = 26f, limit = 8, life = new Vector2(0.08f, 0.16f), size = new Vector2(0.8f, 1.5f), radius = 0.02f, position = position, speed = new Vector2(3f, 6f), shape = ParticleSystemShapeType.Cone, shapeTurn = new Vector3(0f, 180f, 0f), angle = 6f, colorA = hot, colorB = hot, fade = FxParticles.Alpha((0f, 1f), (1f, 0f)) });
        }

        static void Beacon(Transform parent, string name, Vector3 position, Color color, float seconds, float size)
        {
            FxParticles.Add(parent, new FxSpec { name = name, kind = FxKind.Glow, material = FireMaterials.flash, loop = true, play = true, world = false, prewarm = seconds > 0.5f, rate = 1f, limit = 3, life = new Vector2(seconds, seconds), size = new Vector2(size, size), radius = 0.001f, position = position, colorA = color, colorB = color, fade = FxParticles.Alpha((0f, 1f), (1f, 1f)) });
        }

        static TrailRenderer Vapor(Transform parent, float x)
        {
            GameObject holder = BuildKit.NewObject("Rastro", parent);
            holder.transform.localPosition = new Vector3(x, 0.12f, -0.1f);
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
            Mesh mesh = BuildKit.SaveMesh(WeaponModels.AerialBomb(), meshFolder + "/Bomba.asset");
            GameObject root = BuildKit.NewObject("BombaCaindo");
            GameObject body = BuildKit.NewObject("Corpo", root.transform);
            body.transform.localScale = Vector3.one * 2f;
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
