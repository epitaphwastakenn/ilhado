using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class VehicleArmsVfx
    {
        const string folder = AssetPaths.localPrefabs + "/Vfx/Vehicles";
        static readonly Color blaze = new Color(1f, 0.62f, 0.26f, 1f);

        static Gradient Fade(params (float time, float alpha)[] keys) => FxParticles.Alpha(keys);

        static AnimationCurve Curve(params (float time, float value)[] keys) => FxParticles.Curve(keys);

        static Transform Root(string name, float lifetime)
        {
            GameObject root = BuildKit.NewObject(name);
            root.AddComponent<VfxPlayer>().lifetime = lifetime;
            return root.transform;
        }

        static GameObject Save(Transform root) => BuildKit.SavePrefab(root.gameObject, folder + "/" + root.name + ".prefab");

        public static GameObject CannonFlash()
        {
            Transform at = Root("ClaraoCanhao", 4.5f);
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, world = false, count = 2, life = new Vector2(0.07f, 0.12f), size = new Vector2(3.4f, 4.6f), turn = new Vector2(0f, 360f), radius = 0.01f, colorA = new Color(1f, 0.62f, 0.24f, 0.9f), colorB = new Color(1f, 0.86f, 0.55f, 0.85f), fade = Fade((0f, 1f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Lingua", kind = FxKind.Volume, material = FireMaterials.blast, count = 9, life = new Vector2(0.16f, 0.34f), speed = new Vector2(9f, 22f), size = new Vector2(0.7f, 1.3f), turn = new Vector2(0f, 360f), mirror = true, shape = ParticleSystemShapeType.Cone, angle = 8f, radius = 0.06f, startFrame = new Vector2(0.02f, 0.1f), frameSpan = 0.6f, grow = Curve((0f, 0.35f), (1f, 1.7f)), fade = Fade((0f, 0.95f), (0.5f, 0.7f), (1f, 0f)) });
            for (int side = -1; side <= 1; side += 2) FxParticles.Add(at, new FxSpec { name = "Freio", kind = FxKind.Volume, material = FireMaterials.blast, count = 5, position = new Vector3(side * 0.1f, 0f, -0.2f), shapeTurn = new Vector3(0f, side * 78f, 0f), life = new Vector2(0.14f, 0.26f), speed = new Vector2(6f, 13f), size = new Vector2(0.45f, 0.85f), turn = new Vector2(0f, 360f), mirror = true, shape = ParticleSystemShapeType.Cone, angle = 13f, radius = 0.04f, startFrame = new Vector2(0.02f, 0.12f), frameSpan = 0.6f, grow = Curve((0f, 0.35f), (1f, 1.6f)), fade = Fade((0f, 0.9f), (0.5f, 0.6f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.smoke, count = 20, life = new Vector2(1.4f, 3.2f), speed = new Vector2(2f, 13f), size = new Vector2(0.9f, 1.7f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-24f, 24f), shape = ParticleSystemShapeType.Cone, angle = 15f, radius = 0.1f, drag = 0.16f, dragSpeed = 0.5f, rise = new Vector2(0.1f, 0.6f), colorA = new Color(0.58f, 0.56f, 0.53f, 1f), colorB = new Color(0.8f, 0.78f, 0.75f, 1f), framePower = 0.9f, grow = Curve((0f, 0.4f), (0.3f, 1.2f), (1f, 2.6f)), fade = Fade((0f, 0.75f), (0.25f, 0.5f), (1f, 0f)), fudge = 2f, maxSize = 6f });
            for (int side = -1; side <= 1; side += 2) FxParticles.Add(at, new FxSpec { name = "Sopro", kind = FxKind.Volume, material = FireMaterials.smoke, count = 8, position = new Vector3(side * 0.12f, 0f, -0.2f), shapeTurn = new Vector3(0f, side * 82f, 0f), life = new Vector2(0.9f, 2f), speed = new Vector2(3f, 10f), size = new Vector2(0.6f, 1.1f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-30f, 30f), shape = ParticleSystemShapeType.Cone, angle = 16f, radius = 0.06f, drag = 0.18f, dragSpeed = 0.4f, colorA = new Color(0.62f, 0.6f, 0.57f, 1f), colorB = new Color(0.82f, 0.8f, 0.77f, 1f), framePower = 0.9f, grow = Curve((0f, 0.4f), (1f, 2.4f)), fade = Fade((0f, 0.65f), (0.3f, 0.4f), (1f, 0f)), fudge = 2f, maxSize = 5f });
            FxParticles.Add(at, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, count = 34, life = new Vector2(0.15f, 0.5f), speed = new Vector2(10f, 34f), size = new Vector2(0.03f, 0.06f), shape = ParticleSystemShapeType.Cone, angle = 16f, radius = 0.05f, gravity = 0.5f, colorA = new Color(1f, 0.5f, 0.12f, 1f), colorB = new Color(1f, 0.85f, 0.5f, 1f), stretch = true, lengthScale = 3f, velocityScale = 0.03f, fade = Fade((0f, 1f), (1f, 0f)) });
            WeaponVfx.FlashLight(at, 26f, 14f, blaze, 0.16f);
            return Save(at);
        }

        public static GameObject AutocannonFlash()
        {
            Transform at = Root("ClaraoCanhaoLeve", 1.6f);
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, world = false, count = 1, life = new Vector2(0.04f, 0.07f), size = new Vector2(1.3f, 1.8f), turn = new Vector2(0f, 360f), radius = 0.005f, colorA = new Color(1f, 0.62f, 0.24f, 0.85f), colorB = new Color(1f, 0.86f, 0.55f, 0.8f), fade = Fade((0f, 1f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Lingua", kind = FxKind.Volume, material = FireMaterials.blast, count = 3, life = new Vector2(0.07f, 0.14f), speed = new Vector2(7f, 15f), size = new Vector2(0.3f, 0.52f), turn = new Vector2(0f, 360f), mirror = true, shape = ParticleSystemShapeType.Cone, angle = 6f, radius = 0.02f, startFrame = new Vector2(0.02f, 0.1f), frameSpan = 0.55f, grow = Curve((0f, 0.4f), (1f, 1.5f)), fade = Fade((0f, 0.95f), (0.5f, 0.7f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.smoke, count = 3, life = new Vector2(0.5f, 1.2f), speed = new Vector2(1.5f, 6f), size = new Vector2(0.28f, 0.5f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-30f, 30f), shape = ParticleSystemShapeType.Cone, angle = 14f, radius = 0.03f, drag = 0.16f, dragSpeed = 0.3f, rise = new Vector2(0.1f, 0.5f), colorA = new Color(0.62f, 0.6f, 0.57f, 1f), colorB = new Color(0.82f, 0.8f, 0.77f, 1f), framePower = 0.9f, grow = Curve((0f, 0.5f), (1f, 2.3f)), fade = Fade((0f, 0.45f), (0.3f, 0.3f), (1f, 0f)), fudge = 2f });
            FxParticles.Add(at, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, count = 6, life = new Vector2(0.08f, 0.22f), speed = new Vector2(8f, 22f), size = new Vector2(0.018f, 0.032f), shape = ParticleSystemShapeType.Cone, angle = 14f, radius = 0.02f, gravity = 0.4f, colorA = new Color(1f, 0.5f, 0.12f, 1f), colorB = new Color(1f, 0.85f, 0.5f, 1f), stretch = true, lengthScale = 3f, velocityScale = 0.03f, fade = Fade((0f, 1f), (1f, 0f)) });
            WeaponVfx.FlashLight(at, 13f, 6f, blaze, 0.07f);
            return Save(at);
        }

        public static GameObject LaunchBlast()
        {
            Transform at = Root("SoproDeMissil", 9f);
            FxParticles.Add(at, new FxSpec { name = "Chama", kind = FxKind.Volume, material = FireMaterials.blast, count = 16, waves = 6, waveGap = 0.16f, life = new Vector2(0.3f, 0.6f), speed = new Vector2(6f, 15f), size = new Vector2(1.1f, 2f), turn = new Vector2(0f, 360f), mirror = true, shape = ParticleSystemShapeType.Cone, shapeTurn = new Vector3(0f, 180f, 0f), angle = 14f, radius = 0.2f, startFrame = new Vector2(0.02f, 0.12f), frameSpan = 0.6f, grow = Curve((0f, 0.4f), (1f, 1.8f)), fade = Fade((0f, 0.95f), (0.5f, 0.7f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.smoke, count = 16, waves = 9, waveGap = 0.14f, life = new Vector2(3f, 6.5f), speed = new Vector2(5f, 19f), size = new Vector2(1.7f, 3.2f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-20f, 20f), shape = ParticleSystemShapeType.Cone, shapeTurn = new Vector3(0f, 180f, 0f), angle = 32f, radius = 0.4f, drag = 0.14f, dragSpeed = 0.9f, rise = new Vector2(0.1f, 0.9f), colorA = new Color(0.7f, 0.67f, 0.63f, 1f), colorB = new Color(0.9f, 0.88f, 0.85f, 1f), framePower = 0.9f, grow = Curve((0f, 0.4f), (0.3f, 1.2f), (1f, 2.4f)), fade = Fade((0f, 0.8f), (0.35f, 0.6f), (1f, 0f)), fireLight = 1.4f, fudge = 2f, maxSize = 9f, collide = true, bounce = 0.1f });
            WeaponVfx.FlashLight(at, 34f, 14f, blaze, 1.1f);
            return Save(at);
        }
    }
}
