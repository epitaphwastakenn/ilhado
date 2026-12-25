using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public class WeaponBurst
    {
        public string name = "Burst";
        public int layer;
        public int count = 6;
        public Vector2 lifetime = new Vector2(0.2f, 0.3f);
        public Vector2 speed = new Vector2(1f, 2f);
        public Vector2 size = new Vector2(0.05f, 0.1f);
        public Swatch colorA = Swatch.White;
        public Swatch colorB = Swatch.White;
        public float gravity;
        public bool local;
        public bool loop;
        public float rate = 20f;
        public bool spin;
        public ParticleSystemShapeType shape = ParticleSystemShapeType.Sphere;
        public float shapeRadius = 0.05f;
        public float shapeAngle = 25f;
        public Vector3 shapeRotation;
        public Vector3 position;
        public Material material;
        public float maxSize = -1f;
        public bool stretch;
        public float lengthScale = 2.25f;
        public float velocityScale = 0.012f;
        public bool fadeOut;
        public bool haze;
        public float grow = 1.55f;
        public float hazeAlpha = 0.54f;
        public Mesh mesh;
        public bool tumble;
        public bool collide;
        public float bounce = 0.3f;
        public float delay;
    }

    public static class WeaponVfx
    {
        public const string vfxFolder = AssetPaths.localPrefabs + "/Vfx";
        public const string explosiveFolder = AssetPaths.netPrefabs + "/Explosives";
        const float thrownScale = 1.6f;
        const float grenadeScale = 2f;
        public const string viewModelRigPath = AssetPaths.localPrefabs + "/Weapons/ViewModelRig.prefab";
        public const string physicsFolder = AssetPaths.data + "/Physics";
        public const string shotFxPath = AssetPaths.root + "/Resources/" + ShotFxLibrary.resourcePath + ".asset";

        public static ParticleSystem Burst(Transform parent, Material material, WeaponBurst spec)
        {
            GameObject go = BuildKit.NewObject(spec.name, parent, spec.layer);
            go.transform.localPosition = spec.position;
            bool haze = spec.haze || spec.name == "Smoke" || spec.name == "Dust" || spec.name == "Puff";
            if (spec.material != null) material = spec.material;
            else if (haze) material = BuildKit.Load<Material>(AssetPaths.materials + "/Haze.mat");
            ParticleSystem system = BuildKit.AddBurstParticles(go, material, spec.count, spec.lifetime.y, spec.speed.y, spec.size.y);
            ParticleSystem.MainModule main = system.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(spec.lifetime.x, spec.lifetime.y);
            main.startSpeed = new ParticleSystem.MinMaxCurve(spec.speed.x, spec.speed.y);
            main.startSize = new ParticleSystem.MinMaxCurve(spec.size.x, spec.size.y);
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(spec.colorA), (Color)Palette.ColorOf(spec.colorB));
            main.gravityModifier = spec.gravity;
            main.simulationSpace = spec.local ? ParticleSystemSimulationSpace.Local : ParticleSystemSimulationSpace.World;
            if (spec.spin) main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            if (spec.delay > 0f)
            {
                ParticleSystem.EmissionModule delayed = system.emission;
                delayed.SetBursts(new[] { new ParticleSystem.Burst(spec.delay, (short)spec.count) });
                main.duration = Mathf.Max(main.duration, spec.delay + 0.05f);
            }
            if (spec.loop)
            {
                main.loop = true;
                main.duration = 1f;
                main.maxParticles = Mathf.Max(16, Mathf.CeilToInt(spec.rate * spec.lifetime.y * 1.5f) + 4);
                ParticleSystem.EmissionModule emission = system.emission;
                emission.rateOverTime = spec.rate;
                emission.SetBursts(new ParticleSystem.Burst[0]);
            }
            ParticleSystem.ShapeModule shape = system.shape;
            shape.enabled = true;
            shape.shapeType = spec.shape;
            shape.radius = Mathf.Max(0.0001f, spec.shapeRadius);
            shape.angle = spec.shapeAngle;
            shape.rotation = spec.shapeRotation;
            ParticleSystem.SizeOverLifetimeModule shrink = system.sizeOverLifetime;
            shrink.enabled = true;
            var renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.maxParticleSize = spec.layer == Layers.viewModel ? .045f : .095f;
            if (spec.mesh != null)
            {
                renderer.renderMode = ParticleSystemRenderMode.Mesh;
                renderer.mesh = spec.mesh;
                renderer.alignment = ParticleSystemRenderSpace.World;
                main.startSize = new ParticleSystem.MinMaxCurve(spec.size.x, spec.size.y);
                shrink.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.9f, 1f), new Keyframe(1f, 0f)));
            }
            else if (haze)
            {
                var fade = system.colorOverLifetime;
                fade.enabled = true;
                var ramp = new Gradient();
                ramp.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                    new[] { new GradientAlphaKey(spec.hazeAlpha * 0.12f / 0.54f, 0), new GradientAlphaKey(spec.hazeAlpha, .17f), new GradientAlphaKey(0, 1) });
                fade.color = ramp;
                shrink.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0, .36f, 1, spec.grow));
                main.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI);
                renderer.maxParticleSize = .062f;
            }
            else
            {
                bool streak = spec.stretch || spec.name == "Sparks" || spec.name == "Embers" || spec.name == "Drops" || spec.name == "Splinters";
                if (streak)
                {
                    renderer.renderMode = ParticleSystemRenderMode.Stretch;
                    renderer.lengthScale = spec.stretch ? spec.lengthScale : spec.name == "Sparks" ? 2.25f : 1.4f;
                    renderer.velocityScale = spec.velocityScale;
                    renderer.maxParticleSize = .033f;
                }
                shrink.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0, .9f), new Keyframe(.16f, 1), new Keyframe(.58f, .57f), new Keyframe(1, 0)));
            }
            if (spec.fadeOut)
            {
                var fade = system.colorOverLifetime;
                fade.enabled = true;
                var ramp = new Gradient();
                ramp.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                    new[] { new GradientAlphaKey(1f, 0), new GradientAlphaKey(0.85f, 0.4f), new GradientAlphaKey(0, 1) });
                fade.color = ramp;
            }
            if (spec.tumble)
            {
                main.startRotation3D = true;
                main.startRotationX = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
                main.startRotationY = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
                main.startRotationZ = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
                var turn = system.rotationOverLifetime;
                turn.enabled = true;
                turn.separateAxes = true;
                turn.x = new ParticleSystem.MinMaxCurve(-14f, 14f);
                turn.y = new ParticleSystem.MinMaxCurve(-9f, 9f);
                turn.z = new ParticleSystem.MinMaxCurve(-20f, 20f);
            }
            if (spec.collide)
            {
                var collision = system.collision;
                collision.enabled = true;
                collision.type = ParticleSystemCollisionType.World;
                collision.mode = ParticleSystemCollisionMode.Collision3D;
                collision.collidesWith = Layers.groundMask;
                collision.dampen = 0.45f;
                collision.bounce = spec.bounce;
                collision.lifetimeLoss = 0f;
                collision.radiusScale = 0.5f;
                collision.quality = ParticleSystemCollisionQuality.Medium;
                collision.enableDynamicColliders = false;
            }
            if (spec.maxSize > 0f) renderer.maxParticleSize = spec.maxSize;
            return system;
        }

        public static Light FlashLight(Transform parent, float range, float intensity, Color color, float lifetime)
        {
            GameObject go = BuildKit.NewObject("Light", parent, parent.gameObject.layer);
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = range;
            light.intensity = intensity;
            light.color = color;
            light.shadows = LightShadows.None;
            light.enabled = false;
            var flash = go.AddComponent<LightFlash>();
            flash.target = light;
            flash.lifetime = lifetime;
            flash.peakIntensity = intensity;
            flash.baseRange = range;
            return light;
        }

        static GameObject Root(string name, float lifetime, int layer)
        {
            GameObject root = BuildKit.NewObject(name, null, layer);
            root.AddComponent<VfxPlayer>().lifetime = lifetime;
            return root;
        }

        static GameObject Save(GameObject root, string name)
        {
            BuildKit.SetLayerRecursively(root, root.layer);
            return BuildKit.SavePrefab(root, vfxFolder + "/" + name + ".prefab");
        }

        enum FlashKind
        {
            Standard,
            Shotgun,
            Brake
        }

        static void Flash(Transform root, int layer, bool view, FlashKind kind)
        {
            Material glow = WeaponFxMaterials.Glow();
            Material add = WeaponFxMaterials.Additive();
            Material smoke = WeaponFxMaterials.Smoke();
            float s = view ? 1f : 4.4f;
            float v = view ? 1f : 4.4f;
            float cap = view ? 0.55f : 0.35f;
            bool wide = kind == FlashKind.Shotgun;
            bool brake = kind == FlashKind.Brake;
            float z = view ? 0.01f : 0.045f;
            Burst(root, glow, new WeaponBurst { name = "Core", layer = layer, material = glow, count = 1, lifetime = new Vector2(0.045f, 0.055f), speed = Vector2.zero, size = new Vector2(0.06f, 0.072f) * s * (wide ? 1.25f : brake ? 1.15f : 1f), colorA = Swatch.Flash, colorB = Swatch.Gold, local = true, shapeRadius = 0.0005f, position = new Vector3(0f, 0f, z), spin = true, maxSize = cap, fadeOut = true });
            Burst(root, glow, new WeaponBurst { name = "Halo", layer = layer, material = glow, count = 1, lifetime = new Vector2(0.035f, 0.04f), speed = Vector2.zero, size = new Vector2(0.12f, 0.14f) * s * (wide ? 1.3f : 1f), colorA = Swatch.Ember, colorB = Swatch.Fire, local = true, shapeRadius = 0.0005f, position = new Vector3(0f, 0f, z * 2f), maxSize = cap, fadeOut = true });
            if (brake)
            {
                foreach (float side in new[] { 90f, -90f })
                    Burst(root, glow, new WeaponBurst { name = "Jet", layer = layer, material = glow, count = 3, lifetime = new Vector2(0.04f, 0.055f), speed = new Vector2(0.45f, 0.7f) * v, size = new Vector2(0.034f, 0.046f) * s, colorA = Swatch.Fire, colorB = Swatch.Gold, local = true, shape = ParticleSystemShapeType.Cone, shapeAngle = 10f, shapeRadius = 0.003f * s, shapeRotation = new Vector3(0f, side, 0f), position = new Vector3(0f, 0f, z * 0.5f), stretch = true, lengthScale = 2.2f, velocityScale = 0.02f, maxSize = cap, fadeOut = true });
            }
            Burst(root, glow, new WeaponBurst { name = "Prongs", layer = layer, material = glow, count = wide ? 9 : brake ? 3 : 6, lifetime = new Vector2(0.04f, 0.055f), speed = new Vector2(0.6f, 1.1f) * v * (wide ? 0.9f : 1f), size = new Vector2(0.03f, 0.042f) * s * (wide ? 1.15f : 1f), colorA = Swatch.Fire, colorB = Swatch.Gold, local = true, shape = ParticleSystemShapeType.Cone, shapeAngle = wide ? 24f : 11f, shapeRadius = 0.003f * s, position = new Vector3(0f, 0f, z), stretch = true, lengthScale = 2.4f, velocityScale = 0.025f, maxSize = cap, fadeOut = true });
            Burst(root, add, new WeaponBurst { name = "Spikes", layer = layer, material = add, count = wide ? 7 : 5, lifetime = new Vector2(0.03f, 0.04f), speed = new Vector2(0.7f, 1.1f) * v, size = new Vector2(0.007f, 0.011f) * s, colorA = Swatch.Flash, colorB = Swatch.Gold, local = true, shape = ParticleSystemShapeType.Cone, shapeAngle = wide ? 20f : 9f, shapeRadius = 0.002f * s, position = new Vector3(0f, 0f, z), stretch = true, lengthScale = 7f, velocityScale = 0.03f, maxSize = cap, fadeOut = true });
            Burst(root, glow, new WeaponBurst { name = "Star", layer = layer, material = glow, count = 4, lifetime = new Vector2(0.03f, 0.04f), speed = new Vector2(0.35f, 0.55f) * v, size = new Vector2(0.022f, 0.03f) * s, colorA = Swatch.Gold, colorB = Swatch.Flash, local = true, shape = ParticleSystemShapeType.Circle, shapeRadius = 0.002f * s, position = new Vector3(0f, 0f, z), stretch = true, lengthScale = 2f, velocityScale = 0.02f, maxSize = cap, fadeOut = true });
            Burst(root, add, new WeaponBurst { name = "Sparks", layer = layer, material = add, count = wide ? 16 : 7, lifetime = wide ? new Vector2(0.1f, 0.26f) : new Vector2(0.06f, 0.12f), speed = new Vector2(2.2f, 4.5f) * v * (wide ? 0.7f : 1f), size = new Vector2(0.004f, 0.007f) * s, colorA = Swatch.HotSpark, colorB = wide ? Swatch.Ember : Swatch.Flash, gravity = wide ? 0.9f : 0.3f, shape = ParticleSystemShapeType.Cone, shapeAngle = wide ? 30f : 16f, shapeRadius = 0.003f * s, position = new Vector3(0f, 0f, z), stretch = true, lengthScale = 2f, velocityScale = 0.025f, maxSize = cap, fadeOut = true });
            Burst(root, smoke, new WeaponBurst { name = "Smoke", layer = layer, material = smoke, count = (view ? 2 : 5) + (wide || brake ? 3 : 0), lifetime = view ? new Vector2(0.3f, 0.55f) : new Vector2(0.8f, 1.4f), speed = new Vector2(0.12f, 0.45f) * v, size = new Vector2(0.04f, 0.07f) * s * (wide || brake ? 1.4f : 1f), colorA = Swatch.Smoke, colorB = Swatch.RockLight, gravity = -0.04f, shape = ParticleSystemShapeType.Cone, shapeAngle = brake ? 70f : 24f, shapeRadius = 0.006f * s, position = new Vector3(0f, 0f, z * 2f), haze = true, hazeAlpha = view ? 0.32f : 0.5f, grow = 2.4f, maxSize = cap, spin = true, delay = 0.012f });
        }

        public static GameObject MuzzleFlashView(Material particle)
        {
            WeaponFxMaterials.Reset();
            int layer = Layers.viewModel;
            GameObject root = Root("MuzzleFlashView", 0.75f, layer);
            Flash(root.transform, layer, true, FlashKind.Standard);
            FlashLight(root.transform, 7f, 2.4f, new Color(1f, 0.74f, 0.42f, 1f), 0.05f);
            return Save(root, "MuzzleFlashView");
        }

        public static GameObject MuzzleFlashWorld(Material particle)
        {
            GameObject root = Root("MuzzleFlashWorld", 1.4f, 0);
            Flash(root.transform, 0, false, FlashKind.Standard);
            FlashLight(root.transform, 10f, 3.2f, new Color(1f, 0.72f, 0.4f, 1f), 0.055f);
            return Save(root, "MuzzleFlashWorld");
        }

        static GameObject FlashVariant(string name, bool view, FlashKind kind)
        {
            int layer = view ? Layers.viewModel : 0;
            GameObject root = Root(name, view ? 0.8f : 1.5f, layer);
            Flash(root.transform, layer, view, kind);
            FlashLight(root.transform, view ? 8f : 11f, view ? 3f : 4f, new Color(1f, 0.7f, 0.38f, 1f), kind == FlashKind.Shotgun ? 0.065f : 0.055f);
            return Save(root, name);
        }

        public static GameObject ShellEject(Material particle)
        {
            return Shell("ShellEject", true, false);
        }

        static GameObject Shell(string name, bool view, bool hull)
        {
            int layer = view ? Layers.viewModel : 0;
            Material lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            Mesh mesh = hull ? WeaponFxMaterials.HullMesh() : WeaponFxMaterials.BrassMesh();
            GameObject root = Root(name, view ? 0.7f : 2.6f, layer);
            ParticleSystem system = Burst(root.transform, lit, new WeaponBurst { name = "Casing", layer = layer, material = lit, mesh = mesh, count = 1, lifetime = view ? new Vector2(0.6f, 0.65f) : new Vector2(2.3f, 2.5f), speed = view ? new Vector2(1.5f, 2.1f) : new Vector2(2.2f, 3.2f), size = Vector2.one, gravity = view ? 1.4f : 1f, local = view, shape = ParticleSystemShapeType.Cone, shapeAngle = 14f, shapeRadius = 0.001f, shapeRotation = new Vector3(-35f, 90f, 0f), tumble = true, collide = !view, bounce = hull ? 0.2f : 0.35f, maxSize = 1f });
            var renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return Save(root, name);
        }

        public static GameObject Impact(Material particle, string name, Swatch dust, Swatch chip)
        {
            if (name.Contains("Wood")) return ImpactWood(particle, name);
            return ImpactGround(particle, name, dust, Swatch.Dirt, Swatch.GrassDark, 1f, 1f);
        }

        static GameObject ImpactGround(
            Material particle,
            string name,
            Swatch dust,
            Swatch chip,
            Swatch fleck,
            float dustAmount,
            float chipAmount
        )
        {
            GameObject root = Root(name, 1.1f, 0);
            Material smoke = WeaponFxMaterials.Smoke();
            Burst(root.transform, particle, new WeaponBurst { name = "Dust", material = smoke, haze = true, hazeAlpha = 0.8f, count = Mathf.RoundToInt(6 * dustAmount), lifetime = new Vector2(0.5f, 1.1f), speed = new Vector2(0.9f, 2.8f), size = new Vector2(0.22f, 0.38f), colorA = dust, colorB = dust, gravity = 0.22f, shape = ParticleSystemShapeType.Cone, shapeAngle = 30f, shapeRadius = 0.04f, grow = 2.4f, spin = true, maxSize = 0.3f });
            Burst(root.transform, particle, new WeaponBurst { name = "Column", material = smoke, haze = true, hazeAlpha = 0.9f, count = Mathf.RoundToInt(3 * dustAmount), lifetime = new Vector2(0.25f, 0.45f), speed = new Vector2(3f, 5.5f), size = new Vector2(0.12f, 0.2f), colorA = dust, colorB = chip, gravity = 1.8f, shape = ParticleSystemShapeType.Cone, shapeAngle = 9f, shapeRadius = 0.02f, grow = 1.8f, maxSize = 0.3f });
            Burst(root.transform, particle, new WeaponBurst { name = "Clods", count = Mathf.RoundToInt(8 * chipAmount), lifetime = new Vector2(0.35f, 0.7f), speed = new Vector2(2.6f, 6f), size = new Vector2(0.04f, 0.075f), colorA = chip, colorB = fleck, gravity = 2.6f, shape = ParticleSystemShapeType.Cone, shapeAngle = 26f, shapeRadius = 0.015f, spin = true, maxSize = 0.12f });
            Burst(root.transform, particle, new WeaponBurst { name = "Spray", count = Mathf.RoundToInt(6 * chipAmount), lifetime = new Vector2(0.14f, 0.26f), speed = new Vector2(4.5f, 9f), size = new Vector2(0.016f, 0.028f), colorA = chip, colorB = dust, gravity = 1.6f, shape = ParticleSystemShapeType.Cone, shapeAngle = 16f, shapeRadius = 0.01f, stretch = true, lengthScale = 1.8f, velocityScale = 0.02f, maxSize = 0.08f });
            return Save(root, name);
        }

        static GameObject ImpactWood(Material particle, string name)
        {
            GameObject root = Root(name, 1f, 0);
            Material smoke = WeaponFxMaterials.Smoke();
            Burst(root.transform, particle, new WeaponBurst { name = "Splinters", count = 9, lifetime = new Vector2(0.3f, 0.55f), speed = new Vector2(3f, 6.5f), size = new Vector2(0.018f, 0.03f), colorA = Swatch.PlankLight, colorB = Swatch.WoodLight, gravity = 2.2f, shape = ParticleSystemShapeType.Cone, shapeAngle = 30f, shapeRadius = 0.012f, stretch = true, lengthScale = 2.4f, velocityScale = 0.012f, maxSize = 0.1f });
            Burst(root.transform, particle, new WeaponBurst { name = "Chips", count = 5, lifetime = new Vector2(0.3f, 0.55f), speed = new Vector2(2f, 4.5f), size = new Vector2(0.025f, 0.045f), colorA = Swatch.BarkDark, colorB = Swatch.WoodLight, gravity = 2.4f, shape = ParticleSystemShapeType.Cone, shapeAngle = 34f, shapeRadius = 0.012f, spin = true, maxSize = 0.1f });
            Burst(root.transform, particle, new WeaponBurst { name = "Dust", material = smoke, haze = true, hazeAlpha = 0.7f, count = 4, lifetime = new Vector2(0.4f, 0.8f), speed = new Vector2(0.7f, 1.8f), size = new Vector2(0.16f, 0.26f), colorA = Swatch.WoodLight, colorB = Swatch.PlankLight, gravity = 0.1f, shape = ParticleSystemShapeType.Cone, shapeAngle = 25f, shapeRadius = 0.02f, grow = 2f, maxSize = 0.25f });
            return Save(root, name);
        }

        static GameObject ImpactStone(Material particle)
        {
            GameObject root = Root("ImpactStone", 1f, 0);
            Material smoke = WeaponFxMaterials.Smoke();
            Material add = WeaponFxMaterials.Additive();
            Burst(root.transform, particle, new WeaponBurst { name = "Dust", material = smoke, haze = true, hazeAlpha = 0.75f, count = 6, lifetime = new Vector2(0.45f, 0.95f), speed = new Vector2(0.9f, 2.6f), size = new Vector2(0.2f, 0.34f), colorA = Swatch.StoneDust, colorB = Swatch.Smoke, gravity = 0.12f, shape = ParticleSystemShapeType.Cone, shapeAngle = 28f, shapeRadius = 0.03f, grow = 2.3f, spin = true, maxSize = 0.3f });
            Burst(root.transform, particle, new WeaponBurst { name = "Chips", count = 8, lifetime = new Vector2(0.3f, 0.6f), speed = new Vector2(3f, 7f), size = new Vector2(0.03f, 0.055f), colorA = Swatch.RockLight, colorB = Swatch.RockMid, gravity = 2.6f, shape = ParticleSystemShapeType.Cone, shapeAngle = 34f, shapeRadius = 0.01f, spin = true, maxSize = 0.12f });
            Burst(root.transform, add, new WeaponBurst { name = "Sparks", material = add, count = 3, lifetime = new Vector2(0.05f, 0.12f), speed = new Vector2(4f, 8f), size = new Vector2(0.006f, 0.01f), colorA = Swatch.HotSpark, colorB = Swatch.Flash, gravity = 1.2f, shape = ParticleSystemShapeType.Cone, shapeAngle = 45f, shapeRadius = 0.005f, stretch = true, lengthScale = 2.2f, velocityScale = 0.02f, fadeOut = true, maxSize = 0.06f });
            return Save(root, "ImpactStone");
        }

        public static GameObject ImpactMetal(Material particle)
        {
            GameObject root = Root("ImpactMetal", 0.8f, 0);
            Material add = WeaponFxMaterials.Additive();
            Material glow = WeaponFxMaterials.Glow();
            Burst(root.transform, add, new WeaponBurst { name = "Sparks", material = add, count = 12, lifetime = new Vector2(0.1f, 0.32f), speed = new Vector2(3f, 8f), size = new Vector2(0.007f, 0.012f), colorA = Swatch.HotSpark, colorB = Swatch.Flash, gravity = 1.6f, shape = ParticleSystemShapeType.Cone, shapeAngle = 50f, shapeRadius = 0.008f, stretch = true, lengthScale = 2.6f, velocityScale = 0.022f, fadeOut = true, maxSize = 0.06f });
            Burst(root.transform, glow, new WeaponBurst { name = "Flash", material = glow, count = 1, lifetime = new Vector2(0.035f, 0.05f), speed = Vector2.zero, size = new Vector2(0.18f, 0.24f), colorA = Swatch.Flash, colorB = Swatch.White, shapeRadius = 0.001f, fadeOut = true, maxSize = 0.2f });
            Burst(root.transform, particle, new WeaponBurst { name = "Puff", count = 2, lifetime = new Vector2(0.25f, 0.45f), speed = new Vector2(0.4f, 1f), size = new Vector2(0.08f, 0.14f), colorA = Swatch.Smoke, colorB = Swatch.MetalLight, gravity = -0.1f, shape = ParticleSystemShapeType.Cone, shapeAngle = 30f, shapeRadius = 0.02f });
            return Save(root, "ImpactMetal");
        }

        public static GameObject ImpactFlesh(Material particle)
        {
            return Wound("ImpactFlesh", Swatch.Blood, Swatch.Red, Swatch.Meat);
        }

        static GameObject Wound(string name, Swatch dark, Swatch light, Swatch chunk)
        {
            Material particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            Material smoke = WeaponFxMaterials.Smoke();
            GameObject root = Root(name, 0.9f, 0);
            Burst(root.transform, particle, new WeaponBurst { name = "Drops", count = 9, lifetime = new Vector2(.14f, .32f), speed = new Vector2(1.2f, 3.2f), size = new Vector2(.016f, .03f), colorA = dark, colorB = light, gravity = 1.6f, shape = ParticleSystemShapeType.Cone, shapeAngle = 60, shapeRadius = .02f, maxSize = 0.06f });
            Burst(root.transform, particle, new WeaponBurst { name = "Chunks", count = 4, lifetime = new Vector2(.2f, .4f), speed = new Vector2(1.4f, 2.6f), size = new Vector2(.028f, .045f), colorA = chunk, colorB = dark, gravity = 2.2f, shape = ParticleSystemShapeType.Cone, shapeAngle = 40, shapeRadius = .02f, spin = true, maxSize = 0.08f });
            Burst(root.transform, smoke, new WeaponBurst { name = "Mist", material = smoke, haze = true, hazeAlpha = 0.85f, count = 4, lifetime = new Vector2(.25f, .5f), speed = new Vector2(.5f, 1.4f), size = new Vector2(.14f, .24f), colorA = dark, colorB = light, shape = ParticleSystemShapeType.Cone, shapeAngle = 40, shapeRadius = .02f, grow = 1.8f, maxSize = 0.22f });
            return Save(root, name);
        }

        public static GameObject Sparks(Material particle)
        {
            GameObject root = Root("Sparks", 0.5f, 0);
            Material add = WeaponFxMaterials.Additive();
            Burst(root.transform, add, new WeaponBurst { name = "Sparks", material = add, count = 10, lifetime = new Vector2(0.1f, 0.25f), speed = new Vector2(2.5f, 5.5f), size = new Vector2(0.008f, 0.014f), colorA = Swatch.White, colorB = Swatch.HotSpark, gravity = 1f, shape = ParticleSystemShapeType.Cone, shapeAngle = 60f, shapeRadius = 0.01f, stretch = true, lengthScale = 2.4f, velocityScale = 0.02f, fadeOut = true, maxSize = 0.06f });
            return Save(root, "Sparks");
        }

        static GameObject BulletHole()
        {
            GameObject root = BuildKit.NewObject("BulletHole");
            BuildKit.AddMesh(root, WeaponFxMaterials.QuadMesh(), WeaponFxMaterials.Decal(), false);
            root.AddComponent<VfxPlayer>().lifetime = 45f;
            return BuildKit.SavePrefab(root, vfxFolder + "/BulletHole.prefab");
        }

        static StuckBolt StuckBolt()
        {
            GameObject root = BuildKit.NewObject("VirotePreso");
            GameObject shaft = BuildKit.NewObject("Haste", root.transform);
            BuildKit.AddMesh(shaft, BuildKit.SaveMesh(WeaponModels.StuckBolt(), vfxFolder + "/VirotePreso.asset"), BuildKit.Load<Material>(AssetPaths.paletteLitMaterial), true);
            var bolt = root.AddComponent<StuckBolt>();
            bolt.shaft = shaft.transform;
            return BuildKit.SavePrefab(root, vfxFolder + "/VirotePreso.prefab").GetComponent<StuckBolt>();
        }

        static void BuildShotFx(Material particle)
        {
            var fx = ScriptableObject.CreateInstance<ShotFxLibrary>();
            fx.name = ShotFxLibrary.resourcePath;
            fx.impactStone = ImpactStone(particle);
            fx.impactSand = ImpactGround(particle, "ImpactSand", Swatch.DesertSand, Swatch.Sand, Swatch.DesertSandDark, 1.5f, 0.6f);
            fx.impactSnow = ImpactGround(particle, "ImpactSnow", Swatch.Snow, Swatch.White, Swatch.SnowShadow, 1.5f, 0.8f);
            fx.impactCreature = Wound("ImpactCreature", Swatch.Ichor, Swatch.BruteDark, Swatch.Ichor);
            fx.flashViewShotgun = FlashVariant("MuzzleFlashViewShotgun", true, FlashKind.Shotgun);
            fx.flashViewBrake = FlashVariant("MuzzleFlashViewBrake", true, FlashKind.Brake);
            fx.flashWorldShotgun = FlashVariant("MuzzleFlashWorldShotgun", false, FlashKind.Shotgun);
            fx.flashWorldBrake = FlashVariant("MuzzleFlashWorldBrake", false, FlashKind.Brake);
            fx.shellViewHull = Shell("ShellEjectHull", true, true);
            fx.shellWorld = Shell("ShellWorld", false, false);
            fx.shellWorldHull = Shell("ShellWorldHull", false, true);
            fx.bulletHole = BulletHole();
            fx.stuckBolt = StuckBolt();
            BuildKit.SaveAsset(fx, shotFxPath);
        }

        public static GameObject Tracer(Material particle)
        {
            BuildShotFx(particle);
            GameObject root = BuildKit.NewObject("Tracer");
            LineRenderer line = TracerLine(root, WeaponFxMaterials.TracerGlow());
            GameObject coreObject = BuildKit.NewObject("Core", root.transform);
            LineRenderer core = TracerLine(coreObject, WeaponFxMaterials.TracerCore());
            core.numCapVertices = 2;
            GameObject sparkObject = BuildKit.NewObject("Spark", root.transform);
            LineRenderer spark = TracerLine(sparkObject, WeaponFxMaterials.Glow());
            spark.numCapVertices = 5;
            var tracer = root.AddComponent<Tracer>();
            tracer.line = line;
            tracer.core = core;
            tracer.spark = spark;
            tracer.width = 0.05f;
            tracer.lifetime = 0.08f;
            return BuildKit.SavePrefab(root, vfxFolder + "/Tracer.prefab");
        }

        static LineRenderer TracerLine(GameObject host, Material material)
        {
            var line = host.AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.positionCount = 2;
            line.SetPosition(0, Vector3.zero);
            line.SetPosition(1, Vector3.forward);
            line.useWorldSpace = true;
            line.startWidth = 0.035f;
            line.endWidth = 0.035f;
            line.numCapVertices = 0;
            line.numCornerVertices = 1;
            line.alignment = LineAlignment.View;
            line.textureMode = LineTextureMode.Stretch;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.generateLightingData = false;
            line.lightProbeUsage = LightProbeUsage.Off;
            line.reflectionProbeUsage = ReflectionProbeUsage.Off;
            line.startColor = Color.white;
            line.endColor = Color.white;
            line.enabled = false;
            return line;
        }

        public static GameObject ImpactGoo(Material particle)
        {
            GameObject root = Root("ImpactGoo", 0.8f, 0);
            Burst(root.transform, particle, new WeaponBurst { name = "Blobs", count = 10, lifetime = new Vector2(0.35f, 0.6f), speed = new Vector2(1.5f, 3.5f), size = new Vector2(0.06f, 0.13f), colorA = Swatch.Goo, colorB = Swatch.SlimeLight, gravity = 1.6f, shape = ParticleSystemShapeType.Cone, shapeAngle = 55f, shapeRadius = 0.04f, spin = true });
            Burst(root.transform, particle, new WeaponBurst { name = "Splat", count = 12, lifetime = new Vector2(0.25f, 0.4f), speed = new Vector2(2f, 3f), size = new Vector2(0.05f, 0.09f), colorA = Swatch.SlimeDark, colorB = Swatch.Goo, shape = ParticleSystemShapeType.Circle, shapeRadius = 0.06f });
            return Save(root, "ImpactGoo");
        }

        public static GameObject SeedSprout(Material particle)
        {
            GameObject root = Root("SeedSprout", 1f, 0);
            Burst(root.transform, particle, new WeaponBurst { name = "Leaves", count = 12, lifetime = new Vector2(0.5f, 0.85f), speed = new Vector2(1.2f, 2.6f), size = new Vector2(0.05f, 0.1f), colorA = Swatch.LeafLight, colorB = Swatch.GrassLight, gravity = 0.5f, shape = ParticleSystemShapeType.Cone, shapeAngle = 35f, shapeRadius = 0.05f, spin = true });
            Burst(root.transform, particle, new WeaponBurst { name = "Berries", count = 4, lifetime = new Vector2(0.5f, 0.7f), speed = new Vector2(1.5f, 2.4f), size = new Vector2(0.05f, 0.07f), colorA = Swatch.Berry, colorB = Swatch.Red, gravity = 1.4f, shape = ParticleSystemShapeType.Cone, shapeAngle = 30f, shapeRadius = 0.03f });
            Burst(root.transform, particle, new WeaponBurst { name = "Dirt", count = 6, lifetime = new Vector2(0.25f, 0.4f), speed = new Vector2(1f, 2f), size = new Vector2(0.05f, 0.09f), colorA = Swatch.Dirt, colorB = Swatch.Sand, gravity = 1.2f, shape = ParticleSystemShapeType.Cone, shapeAngle = 45f, shapeRadius = 0.04f });
            return Save(root, "SeedSprout");
        }

        public static GameObject Splash(Material particle)
        {
            GameObject root = Root("Splash", 0.9f, 0);
            Burst(root.transform, particle, new WeaponBurst { name = "Column", count = 10, lifetime = new Vector2(0.35f, 0.6f), speed = new Vector2(2.5f, 4.5f), size = new Vector2(0.05f, 0.1f), colorA = Swatch.White, colorB = Swatch.WaterShallow, gravity = 1.6f, shape = ParticleSystemShapeType.Cone, shapeAngle = 12f, shapeRadius = 0.03f });
            Burst(root.transform, particle, new WeaponBurst { name = "Ring", count = 12, lifetime = new Vector2(0.25f, 0.4f), speed = new Vector2(1.4f, 2.2f), size = new Vector2(0.05f, 0.08f), colorA = Swatch.WaterShallow, colorB = Swatch.White, gravity = 0.8f, shape = ParticleSystemShapeType.Circle, shapeRadius = 0.08f });
            return Save(root, "Splash");
        }

        public static GameObject RocketPuff()
        {
            GameObject root = Root("RocketPuff", 1.4f, 0);
            FireBuilder.Backblast(root.transform);
            FlashLight(root.transform, 6f, 6f, new Color(1f, 0.6f, 0.25f, 1f), 0.12f);
            return Save(root, "RocketPuff");
        }

        public static GameObject LifeSteal(Material particle)
        {
            GameObject root = Root("LifeSteal", 0.9f, 0);
            Burst(root.transform, particle, new WeaponBurst { name = "Hearts", count = 9, lifetime = new Vector2(0.45f, 0.75f), speed = new Vector2(0.6f, 1.6f), size = new Vector2(0.05f, 0.09f), colorA = Swatch.Red, colorB = Swatch.ClothPink, gravity = -0.5f, shapeRadius = 0.15f, spin = true });
            return Save(root, "LifeSteal");
        }

        public static PhysicsMaterial SavePhysics(string name, float bounciness, float friction)
        {
            var material = new PhysicsMaterial(name) { bounciness = bounciness, dynamicFriction = friction, staticFriction = friction, bounceCombine = PhysicsMaterialCombine.Maximum, frictionCombine = PhysicsMaterialCombine.Average };
            return BuildKit.SaveAsset(material, physicsFolder + "/" + name + ".asset");
        }

        static GameObject ExplosiveRoot(string name, Mesh mesh, Material lit, ExplosiveKind kind, float mass)
        {
            GameObject root = BuildKit.NewObject(name, null, Layers.item);
            root.AddComponent<NetworkObject>();
            var sync = root.AddComponent<NetworkTransform>();
            sync.SyncScaleX = false;
            sync.SyncScaleY = false;
            sync.SyncScaleZ = false;
            sync.Interpolate = true;
            sync.UseQuaternionSynchronization = true;
            sync.UseUnreliableDeltas = true;
            sync.PositionThreshold = 0.004f;
            sync.RotAngleThreshold = 0.5f;
            sync.PositionInterpolationType = NetworkTransform.InterpolationTypes.LegacyLerp;
            sync.RotationInterpolationType = NetworkTransform.InterpolationTypes.LegacyLerp;
            sync.PositionLerpSmoothing = true;
            sync.RotationLerpSmoothing = true;
            sync.PositionMaxInterpolationTime = 0.06f;
            sync.RotationMaxInterpolationTime = 0.08f;
            var body = root.AddComponent<Rigidbody>();
            body.mass = mass;
            body.linearDamping = 0.05f;
            body.angularDamping = 0.5f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.isKinematic = true;
            var explosive = root.AddComponent<Explosive>();
            explosive.kind = kind;
            explosive.body = body;
            GameObject visual = BuildKit.NewObject("Visual", root.transform, Layers.item);
            BuildKit.AddMesh(visual, mesh, lit, true);
            explosive.visual = visual;
            explosive.shownScale = thrownScale;
            return root;
        }

        static void Mark(GameObject root, Explosive explosive, Color streak, float width, float seconds)
        {
            var trail = BuildKit.NewObject("Rastro", root.transform, Layers.item).AddComponent<TrailRenderer>();
            trail.sharedMaterial = WeaponFxMaterials.TracerGlow();
            trail.time = seconds;
            trail.minVertexDistance = 0.08f;
            trail.widthMultiplier = width;
            trail.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.35f, 0.6f), new Keyframe(1f, 0f));
            trail.startColor = streak;
            trail.endColor = new Color(streak.r, streak.g, streak.b, 0f);
            trail.shadowCastingMode = ShadowCastingMode.Off;
            trail.receiveShadows = false;
            trail.emitting = false;
            explosive.streak = trail;
        }

        static void Signal(GameObject root, Explosive explosive, Vector3 at)
        {
            Light lamp = FlashLight(root.transform, 2.6f, 3f, new Color(1f, 0.15f, 0.1f, 1f), 0.12f);
            lamp.transform.localPosition = at;
            LightFlash flash = lamp.GetComponent<LightFlash>();
            flash.playOnEnable = false;
            flash.scaleRangeWithTransform = false;
            explosive.blink = flash;
            ParticleSystem flare = Burst(root.transform, WeaponFxMaterials.Glow(), new WeaponBurst { name = "Led", material = WeaponFxMaterials.Glow(), layer = Layers.item, count = 1, local = true, lifetime = new Vector2(0.15f, 0.15f), speed = Vector2.zero, size = new Vector2(0.45f, 0.45f), colorA = Swatch.Red, colorB = Swatch.Red, shapeRadius = 0.001f, position = at });
            ParticleSystem.MainModule main = flare.main;
            main.playOnAwake = false;
            explosive.flare = flare;
        }

        public static GameObject Grenade(Mesh mesh, Material lit, PhysicsMaterial bounce, WeaponDefinition weapon, CombatLibrary library)
        {
            GameObject root = ExplosiveRoot("Granada", mesh, lit, ExplosiveKind.Grenade, 0.45f);
            var shape = root.AddComponent<SphereCollider>();
            shape.radius = 0.042f * grenadeScale;
            shape.sharedMaterial = bounce;
            Explosive explosive = root.GetComponent<Explosive>();
            Configure(explosive, weapon, library);
            explosive.shownScale = grenadeScale;
            Mark(root, explosive, new Color(1f, 0.78f, 0.36f, 0.9f), 0.09f, 0.6f);
            Signal(root, explosive, new Vector3(0f, 0.062f * grenadeScale, 0f));
            BuildKit.SetLayerRecursively(root, Layers.item);
            return BuildKit.SavePrefab(root, explosiveFolder + "/Granada.prefab");
        }

        public static GameObject C4(Mesh mesh, Material lit, PhysicsMaterial sticky, WeaponDefinition weapon, CombatLibrary library)
        {
            GameObject root = ExplosiveRoot("C4", mesh, lit, ExplosiveKind.Sticky, 0.6f);
            var shape = root.AddComponent<BoxCollider>();
            shape.center = new Vector3(0f, 0.025f, 0f) * thrownScale;
            shape.size = new Vector3(0.16f, 0.05f, 0.1f) * thrownScale;
            shape.sharedMaterial = sticky;
            Explosive explosive = root.GetComponent<Explosive>();
            Configure(explosive, weapon, library);
            explosive.stickOffset = 0.008f;
            Mark(root, explosive, new Color(1f, 0.5f, 0.38f, 0.9f), 0.09f, 0.6f);
            Signal(root, explosive, new Vector3(-0.012f, 0.08f, 0f) * thrownScale);
            BuildKit.SetLayerRecursively(root, Layers.item);
            return BuildKit.SavePrefab(root, explosiveFolder + "/C4.prefab");
        }

        public static GameObject Molotov(Mesh mesh, Material lit, Material particle, PhysicsMaterial sticky, WeaponDefinition weapon, CombatLibrary library)
        {
            GameObject root = ExplosiveRoot("Molotov", mesh, lit, ExplosiveKind.Fire, 0.7f);
            var shape = root.AddComponent<CapsuleCollider>();
            shape.radius = 0.036f * thrownScale;
            shape.height = 0.26f * thrownScale;
            shape.direction = 1;
            shape.center = new Vector3(0f, 0.02f, 0f) * thrownScale;
            shape.sharedMaterial = sticky;
            Explosive explosive = root.GetComponent<Explosive>();
            Configure(explosive, weapon, library);
            explosive.burnDuration = 6f;
            explosive.burnDps = 12f;
            explosive.burnStructureDps = 40f;
            Mark(root, explosive, new Color(1f, 0.62f, 0.25f, 0.75f), 0.09f, 0.4f);
            explosive.trail = FireBuilder.TorchLoop(root.transform, new Vector3(0f, 0.13f, 0f) * thrownScale, 0.2f * thrownScale, Layers.item);
            explosive.fireLoop = FireBuilder.PoolFire(root.transform, 2.9f, Layers.item);
            GameObject glowObject = BuildKit.NewObject("Glow", root.transform, Layers.item);
            glowObject.transform.localPosition = new Vector3(0f, 1.1f, 0f);
            var glow = glowObject.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = new Color(1f, 0.55f, 0.2f, 1f);
            glow.range = 14f;
            glow.intensity = 9f;
            glow.shadows = LightShadows.None;
            glow.enabled = false;
            explosive.glow = glow;
            explosive.glowIntensity = 9f;
            BuildKit.SetLayerRecursively(root, Layers.item);
            return BuildKit.SavePrefab(root, explosiveFolder + "/Molotov.prefab");
        }

        static void Configure(Explosive explosive, WeaponDefinition weapon, CombatLibrary library)
        {
            explosive.library = library;
            if (weapon == null) return;
            explosive.fuseTime = weapon.fuseTime;
            explosive.explosionRadius = weapon.explosionRadius;
            explosive.explosionDamage = weapon.explosionDamage;
            explosive.explosionStructureDamage = weapon.explosionStructureDamage;
        }

        public static GameObject ViewModelRig(Material lit, Mesh rightArm, Mesh rightSleeve, Mesh leftArm, Mesh leftSleeve)
        {
            int layer = Layers.viewModel;
            GameObject root = BuildKit.NewObject("ViewModelRig", null, layer);
            var viewModel = root.AddComponent<ViewModel>();
            GameObject weapon = BuildKit.NewObject("WeaponMesh", root.transform, layer);
            viewModel.weaponRenderer = BuildKit.AddMesh(weapon, null, lit, false);
            viewModel.weaponFilter = weapon.GetComponent<MeshFilter>();
            viewModel.weaponPivot = weapon.transform;
            GameObject bolt = BuildKit.NewObject("Bolt", weapon.transform, layer);
            viewModel.boltRenderer = BuildKit.AddMesh(bolt, null, lit, false);
            viewModel.boltFilter = bolt.GetComponent<MeshFilter>();
            viewModel.bolt = bolt.transform;
            viewModel.partPivots = new Transform[ReloadFrame.capacity];
            viewModel.partFilters = new MeshFilter[ReloadFrame.capacity];
            viewModel.partRenderers = new MeshRenderer[ReloadFrame.capacity];
            for (int i = 0; i < ReloadFrame.capacity; i++)
            {
                GameObject part = BuildKit.NewObject("Part" + i, weapon.transform, layer);
                viewModel.partRenderers[i] = BuildKit.AddMesh(part, null, lit, false);
                viewModel.partFilters[i] = part.GetComponent<MeshFilter>();
                viewModel.partPivots[i] = part.transform;
            }
            viewModel.muzzle = BuildKit.NewObject("Muzzle", root.transform, layer).transform;
            viewModel.muzzle.localPosition = new Vector3(0f, 0.04f, 0.6f);
            viewModel.ejector = BuildKit.NewObject("Ejector", root.transform, layer).transform;
            viewModel.ejector.localPosition = new Vector3(0.04f, 0.05f, 0.05f);
            GameObject right = BuildKit.NewObject("RightArm", root.transform, layer);
            viewModel.rightArmRenderer = BuildKit.AddMesh(right, rightArm, lit, false);
            viewModel.rightArm = right.transform;
            GameObject rightCuff = BuildKit.NewObject("RightSleeve", right.transform, layer);
            viewModel.rightSleeveRenderer = BuildKit.AddMesh(rightCuff, rightSleeve, lit, false);
            GameObject left = BuildKit.NewObject("LeftArm", root.transform, layer);
            viewModel.leftArmRenderer = BuildKit.AddMesh(left, leftArm, lit, false);
            viewModel.leftArm = left.transform;
            GameObject leftCuff = BuildKit.NewObject("LeftSleeve", left.transform, layer);
            viewModel.leftSleeveRenderer = BuildKit.AddMesh(leftCuff, leftSleeve, lit, false);
            viewModel.defaultMaterial = lit;
            foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            }
            BuildKit.SetLayerRecursively(root, layer);
            return BuildKit.SavePrefab(root, viewModelRigPath);
        }

        public static Sprite ScopeSprite(string path)
        {
            const int size = 1024;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float radius = Mathf.Sqrt(dx * dx + dy * dy);
                    float wall = Mathf.InverseLerp(0.938f, 0.944f, radius);
                    float shade = Mathf.InverseLerp(0.7f, 0.944f, radius);
                    float alpha = Mathf.Max(wall, shade * shade * shade * 0.62f);
                    float rim = Mathf.Clamp01(1f - Mathf.Abs(radius - 0.957f) / 0.012f) * (0.55f + 0.45f * dy / Mathf.Max(0.001f, radius));
                    byte tone = (byte)Mathf.RoundToInt(38f * rim * wall);
                    pixels[y * size + x] = new Color32(tone, tone, tone, (byte)Mathf.RoundToInt(Mathf.Clamp01(alpha) * 255f));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            BuildKit.SavePng(texture, path, true, Vector4.zero);
            Object.DestroyImmediate(texture);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.filterMode = FilterMode.Bilinear;
                importer.spritePixelsPerUnit = 100f;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
