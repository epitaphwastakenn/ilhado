using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class PlayerVfx
    {
        const string folder = AssetPaths.localPrefabs + "/Player";

        public static void ConfigurePlayer(GameObject player)
        {
            var avatar = player.GetComponent<PlayerAvatar>();
            if (avatar == null) return;
            avatar.slideDust = SlideDust();
            avatar.slideWind = SlideWind();
        }

        static GameObject SlideDust()
        {
            BuildKit.EnsureFolder(folder);
            Material particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            Material haze = BuildKit.Load<Material>(AssetPaths.hazeMaterial);
            GameObject root = BuildKit.NewObject("PoeiraDeslize");
            Cloud(root, haze, 5, 0.7f, 1.7f, 0.42f, -0.08f, Swatch.Concrete, Swatch.SandstoneDark);
            GameObject bits = BuildKit.NewObject("Torroes", root.transform);
            Cloud(bits, particle, 7, 0.5f, 3.6f, 0.07f, 1.3f, Swatch.Dirt, Swatch.SandstoneDark);
            root.AddComponent<VfxPlayer>().lifetime = 0.95f;
            return BuildKit.SavePrefab(root, folder + "/PoeiraDeslize.prefab");
        }

        static GameObject SlideWind()
        {
            Material drop = WaterVfx.SprayMaterial("VentoDeslize", 0f);
            GameObject root = BuildKit.NewObject("VentoDeslize");
            var system = root.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = false;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.16f, 0.26f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(17f, 26f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.008f, 0.02f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 0.5f), new Color(0.9f, 0.96f, 1f, 0.2f));
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.maxParticles = 60;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 70f;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 3f;
            shape.radius = 1.9f;
            shape.radiusThickness = 0.35f;
            shape.position = new Vector3(0f, 0f, 4.2f);
            shape.rotation = new Vector3(0f, 180f, 0f);
            ParticleSystem.ColorOverLifetimeModule fade = system.colorOverLifetime;
            fade.enabled = true;
            var ramp = new Gradient();
            ramp.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.4f), new GradientAlphaKey(0f, 1f) });
            fade.color = new ParticleSystem.MinMaxGradient(ramp);
            var renderer = root.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = drop;
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 2f;
            renderer.velocityScale = 0.035f;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return BuildKit.SavePrefab(root, folder + "/VentoDeslize.prefab");
        }

        static void Cloud(GameObject target, Material material, int count, float lifetime, float speed, float size, float gravity, Swatch light, Swatch dark)
        {
            ParticleSystem system = BuildKit.AddBurstParticles(target, material, count, lifetime, speed, size);
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(light), (Color)Palette.ColorOf(dark));
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = gravity;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(-28f, 0f, 0f);
            shape.angle = 34f;
            shape.radius = 0.16f;
            ParticleSystem.SizeOverLifetimeModule growth = system.sizeOverLifetime;
            growth.enabled = true;
            growth.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(0.35f, 1f), new Keyframe(1f, 0f)));
        }
    }
}
