using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado.EditorTools
{
    public static class WaterVfx
    {
        const string folder = AssetPaths.localPrefabs + "/Vfx/Agua";
        const string viewProfilePath = AssetPaths.settings + "/Submerso.asset";
        static readonly Color foamLight = new Color(0.97f, 1f, 1f, 0.95f);
        static readonly Color foamBlue = new Color(0.72f, 0.9f, 0.95f, 0.8f);

        struct Jet
        {
            public string name;
            public int count;
            public Vector2 lifetime;
            public Vector2 speed;
            public Vector2 size;
            public float gravity;
            public ParticleSystemShapeType shape;
            public float angle;
            public float radius;
            public Vector3 rotation;
            public float grow;
            public bool stretch;
        }

        public static void Configure(GameObject water)
        {
            Material drop = Spray("GotaAgua", 0f);
            Material bubble = Spray("BolhaAgua", 1f);
            Material mist = Spray("NevoaAgua", 2f);
            var fx = water.AddComponent<WaterFx>();
            fx.splashSmall = SplashSmall(drop);
            fx.splashBig = SplashBig(drop, mist);
            fx.bubblePuff = BubblePuff(bubble);
            fx.bubbleStream = BubbleStream(bubble);
            fx.motes = Motes(Spray("PlanctonMar", 0f, 0.42f));
            fx.boatLid = BoatLid();
            water.AddComponent<SurfSpray>().template = SurfTemplate(drop, mist);
        }

        public static void ConfigurePlayer(GameObject player)
        {
            player.AddComponent<PlayerBreath>();
            player.AddComponent<PlayerWaterFx>();
            var rig = player.GetComponentInChildren<PlayerCameraRig>(true);
            if (rig == null || rig.worldCamera == null) return;
            GameObject eye = rig.worldCamera.gameObject;
            var filter = eye.AddComponent<AudioLowPassFilter>();
            filter.cutoffFrequency = 22000f;
            filter.enabled = false;
            var view = eye.AddComponent<UnderwaterView>();
            view.filter = filter;
            view.template = ViewTemplate();
        }

        static GameObject ViewTemplate()
        {
            GameObject root = BuildKit.NewObject("VisaoSubmersa");
            var volume = root.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 8f;
            volume.weight = 0f;
            volume.sharedProfile = ViewProfile();
            var hum = root.AddComponent<AudioSource>();
            hum.loop = true;
            hum.playOnAwake = false;
            hum.spatialBlend = 0f;
            hum.bypassListenerEffects = true;
            hum.bypassReverbZones = true;
            hum.priority = 24;
            hum.volume = 0f;
            return BuildKit.SavePrefab(root, folder + "/VisaoSubmersa.prefab");
        }

        public static Material SprayMaterial(string name, float shape) => Spray(name, shape);

        static Material Spray(string name, float shape, float glow = 0f)
        {
            Shader shader = Shader.Find("Ilhado/WaterSpray");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader \"Ilhado/WaterSpray\" não encontrado.");
            var material = new Material(shader) { name = name };
            material.SetFloat("_Shape", shape);
            material.SetFloat("_Glow", glow);
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/" + name + ".mat");
        }

        static VolumeProfile ViewProfile()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(viewProfilePath);
            if (profile == null)
            {
                BuildKit.EnsureParentFolder(viewProfilePath);
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, viewProfilePath);
            }
            foreach (VolumeComponent component in profile.components.ToArray())
            {
                if (component == null) continue;
                AssetDatabase.RemoveObjectFromAsset(component);
                Object.DestroyImmediate(component, true);
            }
            profile.components.Clear();
            var grade = profile.Add<ColorAdjustments>(true);
            grade.postExposure.Override(-0.05f);
            grade.contrast.Override(4f);
            grade.colorFilter.Override(new Color(0.82f, 0.96f, 1f, 1f));
            grade.saturation.Override(12f);
            AssetDatabase.AddObjectToAsset(grade, profile);
            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.32f);
            vignette.smoothness.Override(0.5f);
            AssetDatabase.AddObjectToAsset(vignette, profile);
            EditorUtility.SetDirty(profile);
            return profile;
        }

        static GameObject SplashSmall(Material drop)
        {
            GameObject root = BuildKit.NewObject("RespingoPequeno");
            Add(root.transform, drop, new Jet { name = "Gotas", count = 16, lifetime = new Vector2(0.3f, 0.6f), speed = new Vector2(1.2f, 3.1f), size = new Vector2(0.03f, 0.085f), gravity = 1.4f, shape = ParticleSystemShapeType.Cone, angle = 34f, radius = 0.12f, rotation = new Vector3(-90f, 0f, 0f), grow = 0.3f });
            Add(root.transform, drop, new Jet { name = "Coroa", count = 14, lifetime = new Vector2(0.22f, 0.42f), speed = new Vector2(1f, 1.9f), size = new Vector2(0.04f, 0.1f), gravity = 0.9f, shape = ParticleSystemShapeType.Cone, angle = 62f, radius = 0.16f, rotation = new Vector3(-90f, 0f, 0f), grow = 0.2f });
            return Save(root, 0.8f);
        }

        static GameObject SplashBig(Material drop, Material mist)
        {
            GameObject root = BuildKit.NewObject("RespingoGrande");
            Add(root.transform, drop, new Jet { name = "Coluna", count = 34, lifetime = new Vector2(0.5f, 1.05f), speed = new Vector2(3f, 7.2f), size = new Vector2(0.05f, 0.16f), gravity = 1.6f, shape = ParticleSystemShapeType.Cone, angle = 15f, radius = 0.24f, rotation = new Vector3(-90f, 0f, 0f), grow = 0.25f, stretch = true });
            Add(root.transform, drop, new Jet { name = "Coroa", count = 46, lifetime = new Vector2(0.45f, 0.8f), speed = new Vector2(2.6f, 4.8f), size = new Vector2(0.05f, 0.14f), gravity = 1.5f, shape = ParticleSystemShapeType.Cone, angle = 48f, radius = 0.4f, rotation = new Vector3(-90f, 0f, 0f), grow = 0.25f, stretch = true });
            Add(root.transform, mist, new Jet { name = "Nevoa", count = 9, lifetime = new Vector2(0.5f, 0.95f), speed = new Vector2(0.7f, 1.8f), size = new Vector2(0.9f, 1.6f), gravity = 0.1f, shape = ParticleSystemShapeType.Cone, angle = 50f, radius = 0.35f, rotation = new Vector3(-90f, 0f, 0f), grow = 1.5f });
            return Save(root, 1.3f);
        }

        static GameObject SurfTemplate(Material drop, Material mist)
        {
            GameObject root = BuildKit.NewObject("Arrebentacao");
            Loose(Add(root.transform, drop, new Jet { name = "Gotas", count = 1, lifetime = new Vector2(0.5f, 0.5f), speed = Vector2.zero, size = new Vector2(0.05f, 0.05f), gravity = 1f, shape = ParticleSystemShapeType.Sphere, radius = 0.01f, grow = 0.35f, stretch = true }), 420, 0.03f);
            ParticleSystem haze = Add(root.transform, mist, new Jet { name = "Nevoa", count = 1, lifetime = new Vector2(1f, 1f), speed = Vector2.zero, size = new Vector2(0.8f, 0.8f), gravity = 0.03f, shape = ParticleSystemShapeType.Sphere, radius = 0.01f, grow = 1.6f });
            Loose(haze, 130, 0.45f);
            ParticleSystem.MainModule look = haze.main;
            look.startSize3D = true;
            look.startColor = new ParticleSystem.MinMaxGradient(new Color(0.97f, 1f, 1f, 0.34f), new Color(0.88f, 0.96f, 1f, 0.2f));
            ParticleSystem.ColorOverLifetimeModule fade = haze.colorOverLifetime;
            fade.color = Fade(0.22f, 0.4f);
            return BuildKit.SavePrefab(root, folder + "/Arrebentacao.prefab");
        }

        static void Loose(ParticleSystem system, int most, float widest)
        {
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = true;
            main.maxParticles = most;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            ParticleSystem.ShapeModule shape = system.shape;
            shape.enabled = false;
            system.GetComponent<ParticleSystemRenderer>().maxParticleSize = widest;
        }

        static GameObject BubblePuff(Material bubble)
        {
            GameObject root = BuildKit.NewObject("BaforadaBolhas");
            Add(root.transform, bubble, new Jet { name = "Bolhas", count = 12, lifetime = new Vector2(0.5f, 1.2f), speed = new Vector2(0.2f, 0.9f), size = new Vector2(0.03f, 0.1f), gravity = -0.12f, shape = ParticleSystemShapeType.Sphere, radius = 0.12f, grow = 1.1f });
            return Save(root, 1.4f);
        }

        static GameObject BubbleStream(Material bubble)
        {
            GameObject root = BuildKit.NewObject("Bolhas");
            ParticleSystem system = Add(root.transform, bubble, new Jet { name = "Bolhas", count = 1, lifetime = new Vector2(1f, 1f), speed = Vector2.zero, size = new Vector2(0.05f, 0.1f), shape = ParticleSystemShapeType.Sphere, radius = 0.01f, grow = 1.15f });
            GameObject host = system.gameObject;
            host.transform.SetParent(null, false);
            Object.DestroyImmediate(root);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = true;
            main.maxParticles = 260;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            ParticleSystem.NoiseModule wobble = system.noise;
            wobble.enabled = true;
            wobble.strength = 0.42f;
            wobble.frequency = 1.1f;
            wobble.scrollSpeed = 0.7f;
            wobble.quality = ParticleSystemNoiseQuality.Medium;
            return BuildKit.SavePrefab(host, folder + "/Bolhas.prefab");
        }

        static GameObject Motes(Material drop)
        {
            GameObject host = BuildKit.NewObject("ParticulasMar");
            var system = host.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = false;
            main.duration = 5f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0f, 0.08f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.012f, 0.034f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.8f, 0.95f, 0.9f, 0.55f), new Color(0.6f, 0.85f, 0.9f, 0.3f));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 320;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 52f;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(16f, 9f, 16f);
            ParticleSystem.NoiseModule drift = system.noise;
            drift.enabled = true;
            drift.strength = 0.16f;
            drift.frequency = 0.35f;
            ParticleSystem.ColorOverLifetimeModule fade = system.colorOverLifetime;
            fade.enabled = true;
            fade.color = Fade(0.2f, 0.75f);
            Render(host, drop, 0.02f);
            return BuildKit.SavePrefab(host, folder + "/ParticulasMar.prefab");
        }

        public static Material LidMaterial()
        {
            Shader shader = Shader.Find("Ilhado/WaterLid");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader \"Ilhado/WaterLid\" não encontrado.");
            return BuildKit.SaveAsset(new Material(shader) { name = "TampaBarco" }, AssetPaths.materials + "/TampaBarco.mat");
        }

        static GameObject BoatLid()
        {
            float[] along = { -1.55f, -0.9f, 0f, 0.9f, 1.55f, 1.95f };
            float[] half = { 0.6f, 0.74f, 0.78f, 0.66f, 0.38f, 0.02f };
            var kit = new MeshKit();
            for (int i = 0; i + 1 < along.Length; i++)
            {
                float a = Mathf.Max(0.005f, half[i] - 0.05f);
                float b = Mathf.Max(0.005f, half[i + 1] - 0.05f);
                kit.QuadFacing(new Vector3(-a, 0f, along[i]), new Vector3(a, 0f, along[i]), new Vector3(b, 0f, along[i + 1]), new Vector3(-b, 0f, along[i + 1]), Vector3.up, Swatch.White);
            }
            Material material = LidMaterial();
            GameObject root = BuildKit.NewObject("TampaBarco", null, Layers.world);
            Mesh mesh = BuildKit.SaveMesh(kit, WorldPropBuilder.meshFolder + "/TampaBarco.asset");
            BuildKit.AddMesh(root, mesh, material, false);
            var hull = root.AddComponent<WaterHull>();
            hull.shape = mesh;
            hull.lid = material;
            return BuildKit.SavePrefab(root, folder + "/TampaBarco.prefab");
        }

        internal static ParticleSystem BoatSpray(Transform parent, string name, Vector3 place, Quaternion turn, Vector2 pace, float drop, float mist, float angle, float radius)
        {
            GameObject root = BuildKit.NewObject(name, parent);
            root.transform.SetLocalPositionAndRotation(place, turn);
            ParticleSystem drops = Add(root.transform, Spray("GotaAgua", 0f), new Jet { name = "Gotas", count = 1, lifetime = new Vector2(0.45f, 0.9f), speed = pace, size = new Vector2(drop * 0.6f, drop), gravity = 1f, shape = ParticleSystemShapeType.Cone, angle = angle, radius = radius, grow = 0.4f, stretch = true });
            ParticleSystem haze = Add(drops.transform, Spray("NevoaAgua", 2f), new Jet { name = "Nevoa", count = 1, lifetime = new Vector2(0.5f, 1.1f), speed = pace * 0.55f, size = new Vector2(mist * 0.6f, mist), gravity = 0.25f, shape = ParticleSystemShapeType.Cone, angle = angle * 1.2f, radius = radius, grow = 2f });
            Flowing(drops, 260, 1f, 0.04f);
            Flowing(haze, 90, 18f, 0.5f);
            ParticleSystem.MainModule look = haze.main;
            look.startColor = new ParticleSystem.MinMaxGradient(new Color(0.97f, 1f, 1f, 0.42f), new Color(0.88f, 0.96f, 1f, 0.24f));
            return drops;
        }

        static void Flowing(ParticleSystem system, int most, float rate, float widest)
        {
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = false;
            main.maxParticles = most;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            emission.rateOverTime = rate;
            system.GetComponent<ParticleSystemRenderer>().maxParticleSize = widest;
        }

        static ParticleSystem Add(Transform parent, Material material, Jet jet)
        {
            GameObject host = BuildKit.NewObject(jet.name, parent);
            var system = host.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = Mathf.Max(0.1f, jet.lifetime.y);
            main.startLifetime = new ParticleSystem.MinMaxCurve(jet.lifetime.x, jet.lifetime.y);
            main.startSpeed = new ParticleSystem.MinMaxCurve(jet.speed.x, jet.speed.y);
            main.startSize = new ParticleSystem.MinMaxCurve(jet.size.x, jet.size.y);
            main.startColor = new ParticleSystem.MinMaxGradient(foamLight, foamBlue);
            main.gravityModifier = jet.gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = Mathf.Max(8, jet.count * 2);
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)jet.count) });
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = jet.shape;
            shape.angle = jet.angle;
            shape.radius = jet.radius;
            shape.rotation = jet.rotation;
            ParticleSystem.SizeOverLifetimeModule growth = system.sizeOverLifetime;
            growth.enabled = true;
            growth.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, Mathf.Min(1f, 0.6f / Mathf.Max(0.6f, jet.grow))), new Keyframe(0.25f, 1f), new Keyframe(1f, jet.grow)));
            ParticleSystem.ColorOverLifetimeModule fade = system.colorOverLifetime;
            fade.enabled = true;
            fade.color = Fade(0.04f, 0.6f);
            ParticleSystemRenderer renderer = Render(host, material, 0.4f);
            if (!jet.stretch) return system;
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 1.2f;
            renderer.velocityScale = 0.035f;
            return system;
        }

        static ParticleSystemRenderer Render(GameObject host, Material material, float maxSize)
        {
            var renderer = host.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.maxParticleSize = maxSize;
            return renderer;
        }

        static ParticleSystem.MinMaxGradient Fade(float rise, float hold)
        {
            var ramp = new Gradient();
            ramp.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0.2f, 0f), new GradientAlphaKey(1f, rise), new GradientAlphaKey(1f, hold), new GradientAlphaKey(0f, 1f) });
            return new ParticleSystem.MinMaxGradient(ramp);
        }

        public static void BuildSea(string into)
        {
            Material drop = Spray("GotaAgua", 0f);
            Material mist = Spray("NevoaAgua", 2f);
            var up = new Vector3(-90f, 0f, 0f);
            GameObject blow = BuildKit.NewObject("Sopro");
            ParticleSystem.MainModule breath = Add(blow.transform, mist, new Jet { name = "Coluna", count = 34, lifetime = new Vector2(0.6f, 1.4f), speed = new Vector2(0.8f, 3.3f), size = new Vector2(0.14f, 0.34f), gravity = 0.16f, shape = ParticleSystemShapeType.Cone, angle = 8f, radius = 0.04f, rotation = up, grow = 2.2f }).main;
            breath.startColor = new ParticleSystem.MinMaxGradient(new Color(0.96f, 1f, 1f, 0.3f), new Color(0.86f, 0.95f, 1f, 0.14f));
            Add(blow.transform, drop, new Jet { name = "Gotas", count = 30, lifetime = new Vector2(0.5f, 1.1f), speed = new Vector2(1.2f, 3.2f), size = new Vector2(0.02f, 0.06f), gravity = 0.7f, shape = ParticleSystemShapeType.Cone, angle = 13f, radius = 0.05f, rotation = up, grow = 0.3f });
            Keep(blow, 2.4f, into);
            GameObject crash = BuildKit.NewObject("Estouro");
            Add(crash.transform, drop, new Jet { name = "Cortina", count = 130, lifetime = new Vector2(0.9f, 1.9f), speed = new Vector2(5f, 12f), size = new Vector2(0.1f, 0.34f), gravity = 1.5f, shape = ParticleSystemShapeType.Cone, angle = 38f, radius = 2.2f, rotation = up, grow = 0.3f, stretch = true });
            Add(crash.transform, drop, new Jet { name = "Borda", count = 90, lifetime = new Vector2(0.6f, 1.2f), speed = new Vector2(4f, 8f), size = new Vector2(0.08f, 0.26f), gravity = 1.4f, shape = ParticleSystemShapeType.Cone, angle = 66f, radius = 2.8f, rotation = up, grow = 0.3f, stretch = true });
            ParticleSystem.MainModule haze = Add(crash.transform, mist, new Jet { name = "Nevoa", count = 22, lifetime = new Vector2(0.8f, 1.7f), speed = new Vector2(1f, 3.4f), size = new Vector2(1.1f, 2.5f), gravity = 0.35f, shape = ParticleSystemShapeType.Cone, angle = 58f, radius = 2.6f, rotation = up, grow = 1.5f }).main;
            haze.startColor = new ParticleSystem.MinMaxGradient(new Color(0.97f, 1f, 1f, 0.42f), new Color(0.88f, 0.96f, 1f, 0.22f));
            Keep(crash, 2.9f, into);
            GameObject ink = BuildKit.NewObject("Tinta");
            ParticleSystem cloud = Add(ink.transform, mist, new Jet { name = "Nuvem", count = 30, lifetime = new Vector2(2.6f, 5.5f), speed = new Vector2(0.15f, 0.9f), size = new Vector2(0.6f, 1.3f), gravity = -0.004f, shape = ParticleSystemShapeType.Sphere, radius = 0.2f, grow = 2.3f });
            ParticleSystem.MainModule tone = cloud.main;
            tone.startColor = new ParticleSystem.MinMaxGradient(new Color(0.05f, 0.03f, 0.08f, 0.9f), new Color(0.12f, 0.07f, 0.16f, 0.75f));
            Keep(ink, 5.8f, into);
        }

        static void Keep(GameObject root, float lifetime, string into)
        {
            root.AddComponent<VfxPlayer>().lifetime = lifetime;
            BuildKit.SavePrefab(root, into + "/" + root.name + ".prefab");
        }

        static GameObject Save(GameObject root, float lifetime)
        {
            root.AddComponent<VfxPlayer>().lifetime = lifetime;
            return BuildKit.SavePrefab(root, folder + "/" + root.name + ".prefab");
        }
    }
}
