using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        static readonly Color coolant = new Color(0.1f, 0.56f, 1f);
        static readonly Color coolantPale = new Color(0.46f, 0.86f, 1f);
        static readonly Color steamTone = new Color(0.86f, 0.94f, 0.98f);

        static Material MoteMaterial() => BuildKit.Load<Material>(BossPuffs.sparkPath);

        static Material HazeMaterial() => BuildKit.Load<Material>(AssetPaths.materials + "/Fx/FxDustLit.mat");

        static ParticleSystem Motes(Transform parent, string name, int count, float speed, float size, float gravity, float radius, bool streaks)
        {
            return FxParticles.Add(parent, new FxSpec
            {
                name = name,
                kind = FxKind.Glow,
                material = MoteMaterial(),
                count = count,
                life = new Vector2(0.35f, 0.9f),
                speed = new Vector2(speed * 0.35f, speed),
                size = new Vector2(size * 0.5f, size),
                colorA = coolant,
                colorB = coolantPale,
                gravity = gravity,
                radius = radius,
                stretch = streaks,
                lengthScale = 1.4f,
                velocityScale = 0.045f,
                fade = FxParticles.Alpha((0f, 1f), (0.6f, 0.85f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 1f), (0.6f, 0.7f), (1f, 0.15f)),
                fudge = -2f
            });
        }

        static ParticleSystem Haze(Transform parent, string name, int count, float speed, Vector2 size, Color tone, float alpha, float radius, float rise = 0f)
        {
            return FxParticles.Add(parent, new FxSpec
            {
                name = name,
                kind = FxKind.Volume,
                material = HazeMaterial(),
                count = count,
                life = new Vector2(0.9f, 1.7f),
                speed = new Vector2(speed * 0.4f, speed),
                size = size,
                colorA = tone,
                colorB = Color.Lerp(tone, Color.white, 0.25f),
                turn = new Vector2(0f, 360f),
                spin = new Vector2(-24f, 24f),
                mirror = true,
                radius = radius,
                framePower = 0.74f,
                fade = FxParticles.Alpha((0f, 0f), (0.06f, alpha), (0.4f, alpha * 0.6f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.6f), (0.22f, 1.45f), (1f, 2.5f)),
                drag = 0.07f,
                dragSpeed = 0.6f,
                gravity = -rise,
                fudge = 1.5f
            });
        }

        static void Jet(ParticleSystem system, Vector3 position, Vector3 direction)
        {
            system.transform.localPosition = position;
            system.transform.localRotation = Quaternion.LookRotation(direction);
        }

        static ParticleSystem LiquidJet(Transform parent, Vector3 position, Vector3 direction)
        {
            ParticleSystem core = FxParticles.Add(parent, new FxSpec
            {
                name = "Jato",
                kind = FxKind.Glow,
                material = MoteMaterial(),
                loop = true,
                rate = 170f,
                life = new Vector2(0.42f, 0.62f),
                speed = new Vector2(9.6f, 11.4f),
                size = new Vector2(0.05f, 0.1f),
                colorA = coolant,
                colorB = coolantPale,
                shape = ParticleSystemShapeType.Cone,
                angle = 3.2f,
                radius = 0.02f,
                gravity = 0.55f,
                stretch = true,
                lengthScale = 2.6f,
                velocityScale = 0.05f,
                fade = FxParticles.Alpha((0f, 0.9f), (0.7f, 0.7f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.6f), (0.5f, 1f), (1f, 1.3f)),
                fudge = -2f,
                layer = Layers.enemy
            });
            Jet(core, position, direction);
            FxParticles.Add(core.transform, new FxSpec
            {
                name = "Nevoa",
                kind = FxKind.Volume,
                material = HazeMaterial(),
                loop = true,
                rate = 34f,
                life = new Vector2(0.55f, 0.9f),
                speed = new Vector2(6f, 9f),
                size = new Vector2(0.16f, 0.3f),
                colorA = Color.Lerp(coolantPale, Color.white, 0.35f),
                colorB = steamTone,
                turn = new Vector2(0f, 360f),
                spin = new Vector2(-40f, 40f),
                mirror = true,
                shape = ParticleSystemShapeType.Cone,
                angle = 7f,
                radius = 0.03f,
                gravity = 0.3f,
                framePower = 0.74f,
                fade = FxParticles.Alpha((0f, 0f), (0.1f, 0.34f), (0.6f, 0.24f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.5f), (0.4f, 1.6f), (1f, 3f)),
                fudge = 1f,
                layer = Layers.enemy
            });
            return core;
        }

        static ParticleSystem SteamJet(Transform parent, Vector3 position, Vector3 direction)
        {
            ParticleSystem steam = FxParticles.Add(parent, new FxSpec
            {
                name = "Vapor",
                kind = FxKind.Volume,
                material = HazeMaterial(),
                loop = true,
                rate = 60f,
                life = new Vector2(0.4f, 0.75f),
                speed = new Vector2(4.6f, 6.4f),
                size = new Vector2(0.12f, 0.2f),
                colorA = steamTone,
                colorB = Color.white,
                turn = new Vector2(0f, 360f),
                spin = new Vector2(-60f, 60f),
                mirror = true,
                shape = ParticleSystemShapeType.Cone,
                angle = 8f,
                radius = 0.02f,
                framePower = 0.74f,
                fade = FxParticles.Alpha((0f, 0f), (0.06f, 0.8f), (0.5f, 0.42f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.5f), (0.35f, 1.9f), (1f, 4.2f)),
                drag = 0.05f,
                dragSpeed = 1f,
                fudge = 1f,
                layer = Layers.enemy
            });
            Jet(steam, position, direction);
            ParticleSystem drops = Motes(steam.transform, "Respingos", 0, 6.5f, 0.07f, 1.2f, 0.02f, true);
            drops.gameObject.layer = Layers.enemy;
            ParticleSystem.MainModule main = drops.main;
            main.loop = true;
            main.maxParticles = 60;
            ParticleSystem.EmissionModule emission = drops.emission;
            emission.rateOverTime = 40f;
            ParticleSystem.ShapeModule shape = drops.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 15f;
            return steam;
        }

        static ParticleSystem AntlerSparks(Transform parent, Vector3 position)
        {
            ParticleSystem sparks = Motes(parent, "Faiscas", 0, 1.4f, 0.09f, 0.12f, 0.75f, false);
            sparks.gameObject.layer = Layers.enemy;
            sparks.transform.localPosition = position;
            ParticleSystem.MainModule main = sparks.main;
            main.loop = true;
            main.maxParticles = 140;
            ParticleSystem.EmissionModule emission = sparks.emission;
            emission.rateOverTime = 85f;
            return sparks;
        }

        static void DustRing(Transform parent, Color tone, int count, float speed)
        {
            FxParticles.Add(parent, new FxSpec
            {
                name = "Anel",
                kind = FxKind.Volume,
                material = HazeMaterial(),
                count = count,
                life = new Vector2(0.7f, 1.2f),
                speed = new Vector2(speed * 0.9f, speed),
                size = new Vector2(0.5f, 0.85f),
                colorA = tone,
                colorB = Color.Lerp(tone, Color.white, 0.3f),
                turn = new Vector2(0f, 360f),
                spin = new Vector2(-30f, 30f),
                mirror = true,
                shape = ParticleSystemShapeType.Circle,
                shapeTurn = new Vector3(-90f, 0f, 0f),
                radius = 1f,
                thickness = 0f,
                framePower = 0.74f,
                fade = FxParticles.Alpha((0f, 0f), (0.05f, 0.85f), (0.5f, 0.5f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.7f), (0.3f, 1.3f), (1f, 2.1f)),
                drag = 0.09f,
                dragSpeed = 0.8f,
                fudge = 1.5f
            });
        }
    }
}
