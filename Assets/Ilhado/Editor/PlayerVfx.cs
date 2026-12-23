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
            avatar.parachute = ParachuteBuilder.Build();
        }

        static GameObject SlideDust()
        {
            BuildKit.EnsureFolder(folder);
            Material particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            GameObject root = BuildKit.NewObject("PoeiraDeslize");
            Puff(root, WaterVfx.SprayMaterial("PoeiraSolta", 2f), 7, new Vector2(0.5f, 1.15f), new Vector2(0.8f, 2.4f), new Vector2(0.55f, 1.2f), 0.85f);
            GameObject bits = BuildKit.NewObject("Torroes", root.transform);
            Cloud(bits, particle, 15, 0.6f, 5f, 0.07f, 1.6f, Swatch.Dirt, Swatch.SandstoneDark);
            root.AddComponent<VfxPlayer>().lifetime = 1.1f;
            return BuildKit.SavePrefab(root, folder + "/PoeiraDeslize.prefab");
        }

        static void Puff(
            GameObject host,
            Material material,
            int count,
            Vector2 lifetime,
            Vector2 speed,
            Vector2 size,
            float alpha
        )
        {
            var system = host.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = lifetime.y;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime.x, lifetime.y);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed.x, speed.y);
            main.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = -0.04f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = count * 2;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 42f;
            shape.radius = 0.16f;
            shape.rotation = new Vector3(-24f, 0f, 0f);
            ParticleSystem.LimitVelocityOverLifetimeModule drag = system.limitVelocityOverLifetime;
            drag.enabled = true;
            drag.limit = 0.35f;
            drag.dampen = 0.09f;
            ParticleSystem.SizeOverLifetimeModule growth = system.sizeOverLifetime;
            growth.enabled = true;
            growth.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.35f), new Keyframe(0.3f, 0.78f), new Keyframe(1f, 1.2f)));
            ParticleSystem.ColorOverLifetimeModule fade = system.colorOverLifetime;
            fade.enabled = true;
            var ramp = new Gradient();
            ramp.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(alpha, 0.1f), new GradientAlphaKey(alpha * 0.7f, 0.45f), new GradientAlphaKey(0f, 1f) });
            fade.color = new ParticleSystem.MinMaxGradient(ramp);
            var renderer = host.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.maxParticleSize = 0.6f;
        }

        static void Grains(Transform parent)
        {
            GameObject host = BuildKit.NewObject("Graos", parent);
            var system = host.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = false;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.22f, 0.42f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 3.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.012f, 0.045f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
            main.startColor = new ParticleSystem.MinMaxGradient(Palette.ColorOf(Swatch.Dirt), Palette.ColorOf(Swatch.SandstoneDark));
            main.gravityModifier = 0.7f;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.maxParticles = 90;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 130f;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 52f;
            shape.radius = 0.42f;
            shape.position = new Vector3(0f, -0.95f, 1.35f);
            shape.rotation = new Vector3(-105f, 0f, 0f);
            var renderer = host.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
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
            Grains(root.transform);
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
