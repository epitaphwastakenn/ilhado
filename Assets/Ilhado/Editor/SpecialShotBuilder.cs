using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class SpecialShotBuilder
    {
        const string libraryPath = AssetPaths.root + "/Resources/" + SpecialShotLibrary.resourcePath + ".asset";
        const string prefabs = WeaponVfx.vfxFolder + "/Special";

        static readonly Color sky = new Color(0.1f, 0.55f, 1f, 1f);
        static readonly Color amber = new Color(1f, 0.62f, 0.08f, 1f);
        static readonly Color mint = new Color(0.1f, 0.92f, 0.32f, 1f);
        static readonly Color flameHot = new Color(1f, 0.68f, 0.12f, 1f);
        static readonly Color flameDeep = new Color(0.96f, 0.2f, 0.02f, 1f);
        static readonly Swatch[] lamps = { Swatch.Electric, Swatch.Neon, Swatch.LichGlow, Swatch.Crystal, Swatch.Flash, Swatch.Fire, Swatch.Gold };

        public static void Run()
        {
            Material particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            var library = ScriptableObject.CreateInstance<SpecialShotLibrary>();
            library.name = SpecialShotLibrary.resourcePath;
            library.arc = Arc();
            library.electricHit = ElectricHit();
            library.sparkTrail = SparkTrail();
            library.fireHit = FireHit(particle);
            library.emberTrail = EmberTrail();
            library.plasma = new[] { Plasma("PlasmaSmall", amber, 0.05f, 0.09f, 0.5f), Plasma("PlasmaMedium", mint, 0.1f, 0.13f, 1.6f), Plasma("PlasmaLarge", sky, 0.2f, 0.18f, 3.4f) };
            library.plasmaHit = PlasmaHit("PlasmaHit", amber, 0.55f, 9);
            library.plasmaBurst = PlasmaHit("PlasmaBurst", sky, 1.25f, 22);
            library.plasmaFlashView = Flashes("PlasmaFlashView", true);
            library.plasmaFlashWorld = Flashes("PlasmaFlashWorld", false);
            library.chargeView = Charge("PlasmaChargeView", true);
            library.chargeWorld = Charge("PlasmaChargeWorld", false);
            library.ventView = Vent("PlasmaVentView", true);
            library.ventWorld = Vent("PlasmaVentWorld", false);
            BuildKit.SaveAsset(library, libraryPath);
        }

        static Material Blended(string name, Material source, Color color)
        {
            var material = new Material(source) { name = name };
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            return BuildKit.SaveAsset(material, WeaponFxMaterials.folder + "/" + name + ".mat");
        }

        static Material Soft() => Blended("SpecialSoft", WeaponFxMaterials.Glow(), new Color(1.15f, 1.15f, 1.15f, 1f));

        static Material Solid() => Blended("SpecialSolid", WeaponFxMaterials.Additive(), new Color(1.1f, 1.1f, 1.1f, 1f));

        static LineRenderer LineOn(Transform parent, string name, Material material)
        {
            var line = BuildKit.NewObject(name, parent).AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.numCornerVertices = 2;
            line.numCapVertices = 2;
            line.alignment = LineAlignment.View;
            line.textureMode = LineTextureMode.Stretch;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.lightProbeUsage = LightProbeUsage.Off;
            line.reflectionProbeUsage = ReflectionProbeUsage.Off;
            line.enabled = false;
            return line;
        }

        static ElectricArc Arc()
        {
            GameObject root = BuildKit.NewObject("ElectricArc");
            var arc = root.AddComponent<ElectricArc>();
            arc.glow = LineOn(root.transform, "Glow", WeaponFxMaterials.TracerGlow());
            arc.core = LineOn(root.transform, "Core", WeaponFxMaterials.TracerCore());
            arc.twig = LineOn(root.transform, "Twig", arc.core.sharedMaterial);
            return BuildKit.SavePrefab(root, prefabs + "/ElectricArc.prefab").GetComponent<ElectricArc>();
        }

        static GameObject Root(string name, float lifetime, int layer)
        {
            GameObject root = BuildKit.NewObject(name, null, layer);
            root.AddComponent<VfxPlayer>().lifetime = lifetime;
            return root;
        }

        static GameObject Save(GameObject root)
        {
            BuildKit.SetLayerRecursively(root, root.layer);
            return BuildKit.SavePrefab(root, prefabs + "/" + root.name + ".prefab");
        }

        static ParticleSystem Tint(ParticleSystem system, Color a, Color b)
        {
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient(a, b);
            return system;
        }

        static Color Pale(Color color) => Color.Lerp(color, Color.white, 0.45f);

        static GameObject ElectricHit()
        {
            Material add = Solid();
            Material glow = Soft();
            GameObject root = Root("ElectricHit", 0.6f, 0);
            Tint(WeaponVfx.Burst(root.transform, add, new WeaponBurst { name = "Sparks", material = add, count = 16, lifetime = new Vector2(0.12f, 0.34f), speed = new Vector2(2.5f, 7f), size = new Vector2(0.01f, 0.018f), gravity = 1.4f, shapeRadius = 0.05f, stretch = true, lengthScale = 2.8f, velocityScale = 0.03f, fadeOut = true, maxSize = 0.09f }), sky, Pale(sky));
            Tint(WeaponVfx.Burst(root.transform, glow, new WeaponBurst { name = "Pop", material = glow, count = 2, lifetime = new Vector2(0.05f, 0.09f), speed = Vector2.zero, size = new Vector2(0.35f, 0.55f), shapeRadius = 0.02f, fadeOut = true, maxSize = 0.3f }), sky, Pale(sky));
            Tint(WeaponVfx.Burst(root.transform, glow, new WeaponBurst { name = "Crackle", material = glow, count = 9, lifetime = new Vector2(0.18f, 0.42f), speed = new Vector2(0.2f, 0.9f), size = new Vector2(0.03f, 0.07f), shapeRadius = 0.32f, fadeOut = true, maxSize = 0.12f }), sky, Pale(sky));
            WeaponVfx.FlashLight(root.transform, 6f, 3.5f, sky, 0.12f);
            return Save(root);
        }

        static ParticleSystem Emitter(Transform parent, WeaponBurst spec, int capacity, float grow)
        {
            spec.count = 1;
            spec.speed = Vector2.zero;
            spec.fadeOut = true;
            spec.spin = true;
            spec.maxSize = 0.14f;
            ParticleSystem system = WeaponVfx.Burst(parent, spec.material, spec);
            ParticleSystem.MainModule main = system.main;
            main.maxParticles = capacity;
            main.loop = true;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            emission.rateOverTime = 0f;
            ParticleSystem.SizeOverLifetimeModule growth = system.sizeOverLifetime;
            growth.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.7f), new Keyframe(0.25f, 1f), new Keyframe(1f, grow)));
            return system;
        }

        static ShotTrail SparkTrail()
        {
            GameObject root = BuildKit.NewObject("SparkTrail");
            var trail = root.AddComponent<ShotTrail>();
            ParticleSystem streaks = Tint(Emitter(root.transform, new WeaponBurst { name = "Streaks", material = Solid(), lifetime = new Vector2(0.08f, 0.22f), size = new Vector2(0.018f, 0.032f), gravity = 0.4f, stretch = true, lengthScale = 5f, velocityScale = 0.05f }, 500, 0f), sky, Color.white);
            ParticleSystem motes = Tint(Emitter(root.transform, new WeaponBurst { name = "Motes", material = Soft(), lifetime = new Vector2(0.12f, 0.3f), size = new Vector2(0.06f, 0.13f) }, 700, 0.2f), sky, Pale(sky));
            trail.systems = new[] { streaks, motes };
            trail.density = new[] { 3.2f, 1.8f };
            trail.maxPerSegment = 60;
            trail.nearest = 3f;
            trail.speed = new Vector2(0.4f, 2.6f);
            trail.spread = 0.05f;
            return BuildKit.SavePrefab(root, prefabs + "/SparkTrail.prefab").GetComponent<ShotTrail>();
        }

        static ShotTrail EmberTrail()
        {
            GameObject root = BuildKit.NewObject("EmberTrail");
            var trail = root.AddComponent<ShotTrail>();
            ParticleSystem smoke = Tint(Emitter(root.transform, new WeaponBurst { name = "Haze", material = WeaponFxMaterials.Smoke(), lifetime = new Vector2(0.35f, 0.7f), size = new Vector2(0.08f, 0.16f), gravity = -0.05f }, 260, 1.9f), new Color(0.2f, 0.17f, 0.16f, 0.22f), new Color(0.3f, 0.26f, 0.24f, 0.12f));
            ParticleSystem flames = Tint(Emitter(root.transform, new WeaponBurst { name = "Flames", material = Soft(), lifetime = new Vector2(0.12f, 0.36f), size = new Vector2(0.09f, 0.19f), gravity = -0.16f }, 900, 0.1f), flameHot, flameDeep);
            ParticleSystem embers = Tint(Emitter(root.transform, new WeaponBurst { name = "Cinders", material = Solid(), lifetime = new Vector2(0.3f, 0.8f), size = new Vector2(0.016f, 0.032f), gravity = 0.25f }, 900, 0f), flameHot, flameDeep);
            trail.systems = new[] { smoke, flames, embers };
            trail.density = new[] { 0.7f, 4.5f, 2f };
            trail.maxPerSegment = 70;
            trail.nearest = 1.6f;
            trail.speed = new Vector2(0.05f, 0.6f);
            trail.spread = 0.035f;
            return BuildKit.SavePrefab(root, prefabs + "/EmberTrail.prefab").GetComponent<ShotTrail>();
        }

        static GameObject FireHit(Material particle)
        {
            Material add = Solid();
            Material glow = Soft();
            Material smoke = WeaponFxMaterials.Smoke();
            GameObject root = Root("FireHit", 1.2f, 0);
            WeaponVfx.Burst(root.transform, particle, new WeaponBurst { name = "Smoke", material = smoke, haze = true, hazeAlpha = 0.4f, count = 3, lifetime = new Vector2(0.5f, 1f), speed = new Vector2(0.3f, 0.9f), size = new Vector2(0.18f, 0.3f), colorA = Swatch.Soot, colorB = Swatch.Smoke, gravity = -0.12f, shape = ParticleSystemShapeType.Cone, shapeAngle = 30f, shapeRadius = 0.04f, grow = 2.2f, spin = true, maxSize = 0.3f });
            Tint(WeaponVfx.Burst(root.transform, glow, new WeaponBurst { name = "Flames", material = glow, count = 16, lifetime = new Vector2(0.18f, 0.5f), speed = new Vector2(0.5f, 2.4f), size = new Vector2(0.18f, 0.4f), gravity = -0.3f, shape = ParticleSystemShapeType.Cone, shapeAngle = 38f, shapeRadius = 0.05f, fadeOut = true, spin = true, maxSize = 0.3f }), flameHot, flameDeep);
            Tint(WeaponVfx.Burst(root.transform, add, new WeaponBurst { name = "Embers", material = add, count = 14, lifetime = new Vector2(0.3f, 0.85f), speed = new Vector2(1.5f, 4.5f), size = new Vector2(0.01f, 0.02f), gravity = 0.9f, shape = ParticleSystemShapeType.Cone, shapeAngle = 55f, shapeRadius = 0.03f, stretch = true, lengthScale = 2f, velocityScale = 0.02f, fadeOut = true, maxSize = 0.08f }), flameHot, flameDeep);
            WeaponVfx.FlashLight(root.transform, 5f, 3f, new Color(1f, 0.5f, 0.18f, 1f), 0.22f);
            return Save(root);
        }

        static Material CoreMaterial(string name, Color color)
        {
            return Blended(name, WeaponFxMaterials.Additive(), Color.Lerp(color, Color.white, 0.62f));
        }

        static Mesh CoreMesh()
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, Vector3.one, 1, 0f, 5, Swatch.White);
            return BuildKit.SaveMesh(kit, WeaponFxMaterials.meshFolder + "/PlasmaCore.asset");
        }

        static PlasmaBolt Plasma(string name, Color color, float radius, float trailTime, float light)
        {
            GameObject root = BuildKit.NewObject(name);
            var bolt = root.AddComponent<PlasmaBolt>();
            bolt.core = BuildKit.NewObject("Hub", root.transform).transform;
            GameObject core = BuildKit.NewObject("Core", bolt.core);
            BuildKit.AddMesh(core, CoreMesh(), CoreMaterial(name + "Core", color), false);
            core.transform.localScale = new Vector3(radius, radius, radius * 1.7f);
            Material glow = Soft();
            Material add = Solid();
            ParticleSystem halo = Tint(WeaponVfx.Burst(root.transform, glow, new WeaponBurst { name = "Halo", material = glow, loop = true, rate = 24f, local = true, lifetime = new Vector2(0.1f, 0.14f), speed = Vector2.zero, size = new Vector2(radius * 4.6f, radius * 5.6f), shapeRadius = 0.001f, spin = true, maxSize = 0.6f }), color, Color.Lerp(color, Color.white, 0.25f));
            ParticleSystem drops = Tint(WeaponVfx.Burst(root.transform, add, new WeaponBurst { name = "Wake", material = add, loop = true, rate = 60f + radius * 500f, lifetime = new Vector2(0.12f, 0.34f), speed = new Vector2(0.3f, 1.6f), size = new Vector2(radius * 0.14f, radius * 0.32f), shapeRadius = radius * 0.8f, fadeOut = true, spin = true, maxSize = 0.12f }), color, Color.white);
            bolt.systems = new[] { halo, drops };
            foreach (ParticleSystem system in bolt.systems)
            {
                ParticleSystem.MainModule main = system.main;
                main.playOnAwake = false;
            }
            var trail = BuildKit.NewObject("Trail", root.transform).AddComponent<TrailRenderer>();
            trail.sharedMaterial = WeaponFxMaterials.TracerGlow();
            trail.time = trailTime;
            trail.minVertexDistance = 0.12f;
            trail.widthMultiplier = radius * 2.6f;
            trail.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.4f, 0.55f), new Keyframe(1f, 0f));
            trail.startColor = color;
            trail.endColor = new Color(color.r, color.g, color.b, 0f);
            trail.shadowCastingMode = ShadowCastingMode.Off;
            trail.receiveShadows = false;
            trail.emitting = false;
            bolt.trail = trail;
            bolt.glow = Lamp(root.transform, 0, color, 3f + radius * 26f, light);
            bolt.glowIntensity = light;
            return BuildKit.SavePrefab(root, prefabs + "/" + name + ".prefab").GetComponent<PlasmaBolt>();
        }

        static Light Lamp(Transform parent, int layer, Color color, float range, float intensity)
        {
            var lamp = BuildKit.NewObject("Light", parent, layer).AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = color;
            lamp.range = range;
            lamp.intensity = intensity;
            lamp.shadows = LightShadows.None;
            return lamp;
        }

        static GameObject PlasmaHit(string name, Color color, float scale, int drops)
        {
            Material add = Solid();
            Material glow = Soft();
            GameObject root = Root(name, 0.9f, 0);
            Tint(WeaponVfx.Burst(root.transform, glow, new WeaponBurst { name = "Pop", material = glow, count = 2, lifetime = new Vector2(0.08f, 0.14f), speed = Vector2.zero, size = new Vector2(0.7f, 0.9f) * scale, shapeRadius = 0.01f, fadeOut = true, maxSize = 0.5f }), color, Pale(color));
            Tint(WeaponVfx.Burst(root.transform, glow, new WeaponBurst { name = "Ring", material = glow, count = drops * 2, lifetime = new Vector2(0.14f, 0.24f), speed = new Vector2(3.2f, 4f) * scale, size = new Vector2(0.08f, 0.13f) * scale, shape = ParticleSystemShapeType.Circle, shapeRadius = 0.04f, fadeOut = true, maxSize = 0.2f }), color, Pale(color));
            Tint(WeaponVfx.Burst(root.transform, add, new WeaponBurst { name = "Splash", material = add, count = drops, lifetime = new Vector2(0.2f, 0.5f), speed = new Vector2(2f, 6f) * Mathf.Sqrt(scale), size = new Vector2(0.018f, 0.04f) * scale, gravity = 1.3f, shape = ParticleSystemShapeType.Cone, shapeAngle = 58f, shapeRadius = 0.03f, stretch = true, lengthScale = 1.8f, velocityScale = 0.02f, fadeOut = true, maxSize = 0.12f }), color, Color.white);
            Tint(WeaponVfx.Burst(root.transform, glow, new WeaponBurst { name = "Motes", material = glow, count = drops, lifetime = new Vector2(0.3f, 0.7f), speed = new Vector2(0.2f, 1f), size = new Vector2(0.03f, 0.08f) * scale, gravity = -0.15f, shapeRadius = 0.2f * scale, fadeOut = true, maxSize = 0.12f }), color, Pale(color));
            WeaponVfx.FlashLight(root.transform, 5f + 4f * scale, 3f * scale, color, 0.18f);
            return Save(root);
        }

        static GameObject[] Flashes(string name, bool view) => new[] { PlasmaFlash(name + "0", view, amber, 0.75f), PlasmaFlash(name + "1", view, mint, 1.15f), PlasmaFlash(name + "2", view, sky, 1.8f) };

        static GameObject PlasmaFlash(string name, bool view, Color color, float scale)
        {
            int layer = view ? Layers.viewModel : 0;
            float s = scale * (view ? 1f : 4f);
            Material add = Solid();
            Material glow = Soft();
            GameObject root = Root(name, 0.5f, layer);
            Tint(WeaponVfx.Burst(root.transform, glow, new WeaponBurst { name = "Core", layer = layer, material = glow, count = 1, lifetime = new Vector2(0.06f, 0.07f), speed = Vector2.zero, size = new Vector2(0.11f, 0.13f) * s, local = true, shapeRadius = 0.0005f, fadeOut = true, maxSize = 0.6f }), color, Pale(color));
            Tint(WeaponVfx.Burst(root.transform, glow, new WeaponBurst { name = "Ring", layer = layer, material = glow, count = 16, lifetime = new Vector2(0.08f, 0.12f), speed = new Vector2(0.75f, 0.9f) * s, size = new Vector2(0.018f, 0.026f) * s, local = true, shape = ParticleSystemShapeType.Circle, shapeRadius = 0.03f * s, fadeOut = true, maxSize = 0.3f }), color, Pale(color));
            Tint(WeaponVfx.Burst(root.transform, add, new WeaponBurst { name = "Jets", layer = layer, material = add, count = 9, lifetime = new Vector2(0.06f, 0.13f), speed = new Vector2(1f, 2.6f) * s, size = new Vector2(0.005f, 0.009f) * s, shape = ParticleSystemShapeType.Cone, shapeAngle = 24f, shapeRadius = 0.02f * s, stretch = true, lengthScale = 4f, velocityScale = 0.03f, fadeOut = true, maxSize = 0.4f }), color, Color.white);
            WeaponVfx.FlashLight(root.transform, 6f + 3f * scale, 2.2f * scale, color, 0.08f);
            return Save(root);
        }

        static ChargeGlow Charge(string name, bool view)
        {
            int layer = view ? Layers.viewModel : 0;
            float s = view ? 1f : 1.25f;
            Material glow = Soft();
            Material add = Solid();
            GameObject root = BuildKit.NewObject(name, null, layer);
            var charge = root.AddComponent<ChargeGlow>();
            charge.ballSize = view ? 0.085f : 0.07f;
            GameObject ball = BuildKit.NewObject("Ball", root.transform, layer);
            charge.ballRenderer = BuildKit.AddMesh(ball, CoreMesh(), CoreMaterial("ChargeCore", sky), false);
            charge.ball = ball.transform;
            GameObject heart = BuildKit.NewObject("Heart", ball.transform, layer);
            BuildKit.AddMesh(heart, CoreMesh(), Blended("ChargeHeart", WeaponFxMaterials.Additive(), Color.white), false);
            charge.heart = heart.transform;
            ParticleSystem halo = WeaponVfx.Burst(ball.transform, glow, new WeaponBurst { name = "Halo", layer = layer, material = glow, loop = true, rate = 26f, local = true, lifetime = new Vector2(0.1f, 0.14f), speed = Vector2.zero, size = new Vector2(3.4f, 4.1f), shapeRadius = 0.001f, spin = true, maxSize = 0.5f });
            ParticleSystem.MainModule haloMain = halo.main;
            haloMain.scalingMode = ParticleSystemScalingMode.Hierarchy;
            haloMain.startColor = new Color(1f, 1f, 1f, 0.5f);
            charge.halo = halo;
            charge.haloRenderer = halo.GetComponent<ParticleSystemRenderer>();
            charge.inflow = WeaponVfx.Burst(root.transform, add, new WeaponBurst { name = "Inflow", layer = layer, material = add, loop = true, rate = 40f, local = true, lifetime = new Vector2(0.2f, 0.32f), speed = new Vector2(-0.62f, -0.42f) * s, size = new Vector2(0.005f, 0.009f) * s, shapeRadius = 0.16f * s, stretch = true, lengthScale = 3f, velocityScale = 0.05f, maxSize = 0.2f });
            ParticleSystem.ShapeModule shell = charge.inflow.shape;
            shell.radiusThickness = 0.15f;
            charge.sparks = WeaponVfx.Burst(root.transform, add, new WeaponBurst { name = "Sparks", layer = layer, material = add, loop = true, rate = 20f, lifetime = new Vector2(0.1f, 0.24f), speed = new Vector2(0.4f, 1.3f) * s, size = new Vector2(0.004f, 0.007f) * s, gravity = 0.2f, shapeRadius = 0.03f * s, stretch = true, lengthScale = 3f, velocityScale = 0.04f, fadeOut = true, maxSize = 0.2f });
            charge.pulse = WeaponVfx.Burst(root.transform, glow, new WeaponBurst { name = "Pulse", layer = layer, material = glow, count = 20, local = true, lifetime = new Vector2(0.14f, 0.2f), speed = new Vector2(0.7f, 0.85f) * s, size = new Vector2(0.02f, 0.03f) * s, shape = ParticleSystemShapeType.Circle, shapeRadius = 0.03f * s, fadeOut = true, maxSize = 0.3f });
            ParticleSystem.MainModule pulseMain = charge.pulse.main;
            pulseMain.playOnAwake = false;
            charge.glow = Lamp(root.transform, layer, sky, view ? 4.5f : 6f, 1f);
            charge.hum = root.AddComponent<AudioSource>();
            charge.hum.playOnAwake = false;
            charge.hum.loop = true;
            charge.hum.spatialBlend = view ? 0f : 1f;
            charge.hum.rolloffMode = AudioRolloffMode.Linear;
            charge.hum.minDistance = 2f;
            charge.hum.maxDistance = 30f;
            charge.hum.dopplerLevel = 0f;
            if (!view) root.AddComponent<SoundMuffle>();
            BuildKit.SetLayerRecursively(root, layer);
            root.SetActive(false);
            return BuildKit.SavePrefab(root, prefabs + "/" + name + ".prefab").GetComponent<ChargeGlow>();
        }

        static GameObject Vent(string name, bool view)
        {
            int layer = view ? Layers.viewModel : 0;
            float s = view ? 1f : 3.2f;
            Material smoke = WeaponFxMaterials.Smoke();
            Material add = Solid();
            GameObject root = Root(name, 1.7f, layer);
            ParticleSystem steam = WeaponVfx.Burst(root.transform, smoke, new WeaponBurst { name = "Smoke", layer = layer, material = smoke, haze = true, hazeAlpha = 0.45f, count = 16, lifetime = new Vector2(0.5f, 1.1f), speed = new Vector2(0.15f, 0.55f) * s, size = new Vector2(0.03f, 0.055f) * s, colorA = Swatch.White, colorB = Swatch.Smoke, gravity = -0.05f, shape = ParticleSystemShapeType.Cone, shapeAngle = 50f, shapeRadius = 0.02f * s, shapeRotation = new Vector3(-60f, 0f, 0f), grow = 2.6f, spin = true, maxSize = 0.4f });
            ParticleSystem.MainModule main = steam.main;
            main.duration = 1f;
            ParticleSystem.EmissionModule emission = steam.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 6), new ParticleSystem.Burst(0.18f, 5), new ParticleSystem.Burst(0.4f, 4), new ParticleSystem.Burst(0.7f, 3) });
            Tint(WeaponVfx.Burst(root.transform, add, new WeaponBurst { name = "Sparks", layer = layer, material = add, count = 12, lifetime = new Vector2(0.15f, 0.4f), speed = new Vector2(0.5f, 1.6f) * s, size = new Vector2(0.004f, 0.007f) * s, gravity = 0.7f, shape = ParticleSystemShapeType.Cone, shapeAngle = 60f, shapeRadius = 0.02f * s, stretch = true, lengthScale = 2.5f, velocityScale = 0.03f, fadeOut = true, maxSize = 0.2f }), flameHot, Color.white);
            return Save(root);
        }

        public static Material BusterMaterial()
        {
            Texture2D map = Palette.CreateTexture();
            var pixels = new Color32[map.width * map.height];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(0, 0, 0, 255);
            foreach (Swatch swatch in lamps)
            {
                Vector2 uv = Palette.Uv(swatch);
                int left = Mathf.FloorToInt(uv.x * Palette.columns) * Palette.cellSize;
                int bottom = Mathf.FloorToInt(uv.y * Palette.rows) * Palette.cellSize;
                for (int y = 0; y < Palette.cellSize; y++)
                {
                    for (int x = 0; x < Palette.cellSize; x++) pixels[(bottom + y) * map.width + left + x] = Palette.ColorOf(swatch);
                }
            }
            map.SetPixels32(pixels);
            map.Apply();
            string path = WeaponFxMaterials.textureFolder + "/BusterGlow.png";
            BuildKit.SavePng(map, path, false, Vector4.zero);
            Object.DestroyImmediate(map);
            var material = new Material(BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial)) { name = "Megabuster" };
            material.SetTexture("_EmissionMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path));
            material.SetColor("_EmissionColor", new Color(0.7f, 0.7f, 0.7f, 1f));
            return BuildKit.SaveAsset(material, WeaponFxMaterials.folder + "/Megabuster.mat");
        }
    }
}
