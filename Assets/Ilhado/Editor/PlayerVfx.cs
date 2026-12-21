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
            if (avatar != null) avatar.slideDust = SlideDust();
        }

        static GameObject SlideDust()
        {
            BuildKit.EnsureFolder(folder);
            Material particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            GameObject root = BuildKit.NewObject("PoeiraDeslize");
            Cloud(root, particle, 6, 0.55f, 1.5f, 0.17f, -0.05f, Swatch.Concrete, Swatch.SandstoneDark);
            GameObject bits = BuildKit.NewObject("Torroes", root.transform);
            Cloud(bits, particle, 5, 0.45f, 3f, 0.065f, 1.3f, Swatch.Dirt, Swatch.SandstoneDark);
            root.AddComponent<VfxPlayer>().lifetime = 0.85f;
            return BuildKit.SavePrefab(root, folder + "/PoeiraDeslize.prefab");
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
