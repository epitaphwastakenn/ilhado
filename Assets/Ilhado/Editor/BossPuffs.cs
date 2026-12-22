using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class BossPuffs
    {
        public const string chunkPath = BossShapes.materialFolder + "/ChefeTorrao.mat";
        public const string sparkPath = BossShapes.materialFolder + "/ChefeFaisca.mat";
        public const float dustShare = 0.5f;

        const string effectFolder = AssetPaths.materials + "/Fx";
        const string clodPath = AssetPaths.meshes + "/Fogo/Torrao.asset";
        const string shardPath = AssetPaths.meshes + "/Fogo/Lasca.asset";
        const float glowLimit = 1.1f;
        const float bubbleLimit = 0.3f;

        enum Look
        {
            Dust,
            Chunk,
            Glow
        }

        public static void BuildMaterials()
        {
            Copy("FxChunk", chunkPath, "_Heat", 0f);
            Copy("FxEmberHot", sparkPath, "_Intensity", 2.6f);
        }

        static void Copy(string source, string path, string property, float value)
        {
            Material original = BuildKit.Load<Material>(effectFolder + "/" + source + ".mat");
            if (original == null)
            {
                Debug.LogWarning("[Builder] Material de efeito ausente: " + source + "; rode o FireBuilder antes dos chefes.");
                original = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            }
            var material = new Material(original) { name = System.IO.Path.GetFileNameWithoutExtension(path) };
            material.SetFloat(property, value);
            BuildKit.SaveAsset(material, path);
        }

        static Look LookOf(Swatch light, Swatch dark, float size)
        {
            switch (light)
            {
                case Swatch.Flash:
                case Swatch.Magic:
                case Swatch.LichGlow:
                case Swatch.Fire:
                    return size < glowLimit ? Look.Glow : Look.Dust;
                case Swatch.Poison:
                    return dark == Swatch.Goo && size < bubbleLimit ? Look.Glow : Look.Chunk;
                case Swatch.Crystal:
                    return dark == Swatch.Ice ? Look.Chunk : Look.Glow;
                case Swatch.Gold:
                    return dark == Swatch.Flash || dark == Swatch.Fire ? Look.Glow : Look.Chunk;
                case Swatch.Frost:
                    return dark == Swatch.Crystal ? Look.Glow : Look.Dust;
                case Swatch.Smoke:
                case Swatch.White:
                case Swatch.Sand:
                case Swatch.DesertSand:
                case Swatch.DuneLight:
                case Swatch.Snow:
                case Swatch.GhostBlue:
                case Swatch.LichPurple:
                case Swatch.ScorpionAmber:
                case Swatch.WormSkin:
                    return Look.Dust;
                default:
                    return Look.Chunk;
            }
        }

        static bool Splinters(Swatch light)
        {
            switch (light)
            {
                case Swatch.Ice:
                case Swatch.Crystal:
                case Swatch.LeafMid:
                case Swatch.TreantMoss:
                case Swatch.WoodLight:
                case Swatch.TreantBark:
                case Swatch.CrabRed:
                case Swatch.MummyCloth:
                    return true;
                default:
                    return false;
            }
        }

        public static bool IsDust(Swatch light, Swatch dark, float size) => LookOf(light, dark, size) == Look.Dust;

        public static void Dress(ParticleSystem system, Swatch light, Swatch dark, float strength = 1f)
        {
            switch (LookOf(light, dark, system.main.startSize.constantMax))
            {
                case Look.Chunk:
                    Chunk(system, Splinters(light) ? shardPath : clodPath);
                    break;
                case Look.Glow:
                    Glow(system);
                    break;
                default:
                    Dust(system, strength);
                    break;
            }
        }

        static void Dust(ParticleSystem system, float strength)
        {
            ParticleSystem.MainModule main = system.main;
            ParticleSystem.MinMaxCurve life = main.startLifetime;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life.constantMin * 1.5f, life.constantMax * 1.5f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.flipRotation = 0.5f;
            main.gravityModifier = Mathf.Min(main.gravityModifier.constant, 0.45f);
            Thin(system, dustShare);
            FxParticles.Restyle(system, new FxSpec
            {
                kind = FxKind.Volume,
                material = BuildKit.Load<Material>(effectFolder + "/FxDustLit.mat"),
                mirror = true,
                spin = new Vector2(-24f, 24f),
                framePower = 0.74f,
                fade = FxParticles.Alpha((0f, 0f), (0.07f, 0.78f * strength), (0.4f, 0.52f * strength), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.6f), (0.22f, 1.45f), (1f, 2.7f)),
                drag = 0.06f,
                dragSpeed = 0.7f,
                fudge = 1.5f
            });
        }

        static void Chunk(ParticleSystem system, string mesh)
        {
            bool falls = system.main.gravityModifier.constant > 0.5f;
            FxParticles.Restyle(system, new FxSpec
            {
                kind = FxKind.Chunk,
                material = BuildKit.Load<Material>(chunkPath),
                mesh = BuildKit.Load<Mesh>(mesh),
                spin = falls ? new Vector2(-420f, 420f) : new Vector2(-160f, 160f),
                grow = FxParticles.Curve((0f, 0.55f), (0.8f, 0.55f), (1f, 0f)),
                collide = falls,
                bounce = 0.2f
            });
        }

        static void Glow(ParticleSystem system)
        {
            FxParticles.Restyle(system, new FxSpec
            {
                kind = FxKind.Glow,
                material = BuildKit.Load<Material>(sparkPath),
                fade = FxParticles.Alpha((0f, 1f), (0.55f, 0.8f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.85f), (0.5f, 0.6f), (1f, 0.2f)),
                fudge = -2f
            });
        }

        static void Thin(ParticleSystem system, float share)
        {
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = emission.rateOverTime.constant * share;
            emission.rateOverDistance = emission.rateOverDistance.constant * share;
            for (int i = 0; i < emission.burstCount; i++)
            {
                ParticleSystem.Burst burst = emission.GetBurst(i);
                burst.count = Mathf.Max(1, Mathf.CeilToInt(burst.count.constant * share));
                emission.SetBurst(i, burst);
            }
        }

        public static float Span(GameObject root, float lifetime)
        {
            foreach (ParticleSystem system in root.GetComponentsInChildren<ParticleSystem>(true))
            {
                if (!system.main.loop) lifetime = Mathf.Max(lifetime, system.main.startLifetime.constantMax + 0.1f);
            }
            return lifetime;
        }
    }
}
