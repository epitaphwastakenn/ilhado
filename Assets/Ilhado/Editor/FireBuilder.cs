using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static partial class FireBuilder
    {
        public const string prefabFolder = AssetPaths.localPrefabs + "/Fogo";
        public const string meshFolder = AssetPaths.meshes + "/Fogo";
        public const string libraryPath = AssetPaths.root + "/Resources/" + FireLibrary.resourcePath + ".asset";
        public const string smallBlastPath = prefabFolder + "/ExplosaoPequena.prefab";
        public const string largeBlastPath = prefabFolder + "/ExplosaoGrande.prefab";
        const float blastPower = 0.588f;
        const float puffPower = 0.74f;

        static readonly Color fireColor = new Color(1f, 0.6f, 0.26f, 1f);
        static Mesh clod;
        static Mesh shard;

        public static void Run()
        {
            BuildKit.EnsureFolder(prefabFolder);
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            FxTextures.Run();
            FireMaterials.Run();
            clod = Clod();
            shard = Shard();
            var library = ScriptableObject.CreateInstance<FireLibrary>();
            library.name = FireLibrary.resourcePath;
            library.blastSmall = BlastSmall();
            library.blastLarge = BlastLarge();
            library.blastHeavy = BlastHeavy();
            library.blastWater = BlastWater();
            library.scorch = ScorchPrefab();
            library.emitters = Emitters();
            library.charredTree = CharredTree();
            library.groundTile = GroundTile();
            library.treeBurn = FireMaterials.treeBurn;
            library.plane = StrikePlanePrefab();
            library.bomb = FallingBombPrefab();
            library.strikeCircle = StrikeCircle();
            library.speaker = Speaker();
            library.closeFire = CloseFire();
            library.burnScreen = FireMaterials.burnScreen;
            BuildKit.SaveAsset(library, libraryPath);
            Orbital();
            AssetDatabase.SaveAssets();
        }

        public static void RebuildFire()
        {
            Run();
            BuildTools.BuildWindows();
        }

        static Mesh Clod()
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, new Vector3(0.5f, 0.42f, 0.46f), 0, 0.28f, 611, Swatch.White);
            return BuildKit.SaveMesh(kit, meshFolder + "/Torrao.asset");
        }

        static Mesh Shard()
        {
            var kit = new MeshKit();
            kit.TriangleAround(new Vector3(-0.5f, -0.1f, -0.2f), new Vector3(0.45f, -0.16f, -0.12f), new Vector3(0.1f, 0.2f, 0.05f), Vector3.zero, Swatch.White);
            kit.TriangleAround(new Vector3(-0.5f, -0.1f, -0.2f), new Vector3(-0.2f, -0.05f, 0.28f), new Vector3(0.45f, -0.16f, -0.12f), Vector3.zero, Swatch.White);
            kit.TriangleAround(new Vector3(-0.2f, -0.05f, 0.28f), new Vector3(0.1f, 0.2f, 0.05f), new Vector3(0.45f, -0.16f, -0.12f), Vector3.zero, Swatch.White);
            kit.TriangleAround(new Vector3(-0.5f, -0.1f, -0.2f), new Vector3(0.1f, 0.2f, 0.05f), new Vector3(-0.2f, -0.05f, 0.28f), Vector3.zero, Swatch.White);
            return BuildKit.SaveMesh(kit, meshFolder + "/Lasca.asset");
        }

        sealed class FlashSpec
        {
            public float peak;
            public float range;
            public float seconds;
            public float height;
            public float smoke;
        }

        sealed class BlastParts
        {
            public GameObject root;
            public ExplosionFx effect;
            public readonly List<ParticleSystem> systems = new List<ParticleSystem>();
            public readonly List<ParticleSystem> trailing = new List<ParticleSystem>();
            public readonly List<ParticleSystem> grounded = new List<ParticleSystem>();
            public readonly List<ParticleSystem> dust = new List<ParticleSystem>();
            public readonly List<ParticleSystem> chunks = new List<ParticleSystem>();
            public readonly List<ParticleSystem> drifting = new List<ParticleSystem>();

            public ParticleSystem Add(FxSpec spec, params List<ParticleSystem>[] groups)
            {
                ParticleSystem system = FxParticles.Add(root.transform, spec);
                systems.Add(system);
                foreach (List<ParticleSystem> group in groups) group.Add(system);
                return system;
            }
        }

        static BlastParts Begin(string name)
        {
            var parts = new BlastParts { root = BuildKit.NewObject(name) };
            parts.effect = parts.root.AddComponent<ExplosionFx>();
            return parts;
        }

        static GameObject End(BlastParts parts, float lifetime, FlashSpec shine)
        {
            GameObject lightObject = BuildKit.NewObject("Clarao", parts.root.transform);
            lightObject.transform.localPosition = new Vector3(0f, shine.height, 0f);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = fireColor;
            light.range = shine.range;
            light.intensity = shine.peak;
            light.shadows = LightShadows.None;
            light.enabled = false;
            ExplosionFx effect = parts.effect;
            effect.flash = light;
            effect.flashPeak = shine.peak;
            effect.flashRange = shine.range;
            effect.flashSeconds = shine.seconds;
            effect.smokeLight = shine.smoke;
            effect.flashCurve = FxParticles.Curve((0f, 1f), (0.05f, 0.85f), (0.14f, 0.45f), (0.35f, 0.27f), (0.65f, 0.13f), (1f, 0f));
            effect.lifetime = lifetime;
            effect.systems = parts.systems.ToArray();
            effect.trailing = parts.trailing.ToArray();
            effect.grounded = parts.grounded.ToArray();
            effect.dust = parts.dust.ToArray();
            effect.chunks = parts.chunks.ToArray();
            effect.drifting = parts.drifting.ToArray();
            effect.volumes = Volumes(parts.root);
            return BuildKit.SavePrefab(parts.root, prefabFolder + "/" + parts.root.name + ".prefab");
        }

        static Renderer[] Volumes(GameObject root)
        {
            var list = new List<Renderer>();
            foreach (ParticleSystemRenderer renderer in root.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                if (renderer.sharedMaterial != null && renderer.sharedMaterial.shader.name == "Ilhado/FxVolume") list.Add(renderer);
            }
            return list.ToArray();
        }

        static Gradient SparkFade() => FxParticles.Fade((0f, new Color(1f, 0.93f, 0.7f), 1f), (0.25f, new Color(1f, 0.66f, 0.25f), 1f), (0.7f, new Color(1f, 0.34f, 0.08f), 0.8f), (1f, new Color(0.7f, 0.1f, 0.02f), 0f));

        static Gradient EmberFade() => FxParticles.Fade((0f, new Color(1f, 0.75f, 0.35f), 0f), (0.06f, new Color(1f, 0.62f, 0.22f), 1f), (0.5f, new Color(1f, 0.4f, 0.1f), 0.9f), (0.8f, new Color(0.9f, 0.2f, 0.04f), 0.55f), (1f, new Color(0.5f, 0.06f, 0.01f), 0f));

        static Gradient BlastFade(float hold) => FxParticles.Fade((0f, new Color(0.4f, 0.4f, 0.4f), 1f), (0.35f, new Color(0.46f, 0.46f, 0.46f), 1f), (hold, new Color(0.66f, 0.66f, 0.66f), 0.8f), (1f, new Color(0.9f, 0.9f, 0.9f), 0f));

        static Gradient TailFade() => FxParticles.Fade((0f, new Color(1f, 0.9f, 0.62f), 1f), (0.25f, new Color(1f, 0.6f, 0.2f), 0.85f), (0.6f, new Color(1f, 0.28f, 0.06f), 0.45f), (1f, new Color(0.5f, 0.06f, 0.01f), 0f));

        static FxSpec Flash(float size, float seconds, float alpha)
        {
            var tint = new Color(1f, 0.74f, 0.42f, alpha);
            return new FxSpec { name = "Flash", kind = FxKind.Glow, material = FireMaterials.flash, count = 1, life = new Vector2(seconds, seconds), size = new Vector2(size, size), turn = new Vector2(0f, 360f), radius = 0.001f, position = new Vector3(0f, 0.8f, 0f), colorA = tint, colorB = tint, fade = FxParticles.Alpha((0f, 1f), (0.35f, 0.6f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.7f), (0.3f, 1f), (1f, 0.85f)), fudge = -6f, maxSize = 4f };
        }

        static FxSpec Shock(float size, float seconds)
        {
            return new FxSpec { name = "Onda", kind = FxKind.Glow, material = FireMaterials.shock, count = 1, life = new Vector2(seconds, seconds), size = new Vector2(size, size), radius = 0.001f, position = new Vector3(0f, 0.8f, 0f), fade = FxParticles.Alpha((0f, 1f), (0.5f, 0.7f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.08f), (0.25f, 0.5f), (0.6f, 0.83f), (1f, 1f)) };
        }

        static FxSpec Fireball(string name, int count, Vector2 size, Vector2 life, Vector2 speed)
        {
            return new FxSpec { name = name, kind = FxKind.Volume, material = FireMaterials.blast, count = count, life = life, speed = speed, size = size, turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-14f, 14f), framePower = blastPower, fade = BlastFade(0.62f), grow = FxParticles.Curve((0f, 0.8f), (0.15f, 1f), (1f, 1.3f)), fireLight = 0.5f };
        }

        static FxSpec Streamer(int count, Vector2 speed, Vector2 size, float width)
        {
            return new FxSpec { name = "Estilhacos", kind = FxKind.Chunk, material = FireMaterials.chunk, mesh = shard, count = count, life = new Vector2(0.9f, 1.8f), speed = speed, size = size, shape = ParticleSystemShapeType.Cone, angle = 52f, radius = 0.35f, shapeTurn = new Vector3(-90f, 0f, 0f), gravity = 1.7f, colorA = new Color(0.2f, 0.17f, 0.15f, 1f), colorB = new Color(0.1f, 0.09f, 0.08f, 0.8f), fade = FxParticles.Alpha((0f, 1f), (0.5f, 0.7f), (1f, 0.1f)), spin = new Vector2(-700f, 700f), collide = true, bounce = 0.25f, tail = 0.13f, tailWidth = width, tailMaterial = FireMaterials.spark, tailFade = TailFade() };
        }

        static void Trail(BlastParts parts, ParticleSystem owner, float size, float rate)
        {
            var spec = new FxSpec { name = "Rastro", kind = FxKind.Volume, material = FireMaterials.blast, duration = 2f, rate = rate, limit = 900, life = new Vector2(0.8f, 1.7f), speed = new Vector2(0f, 0.35f), size = new Vector2(size * 0.7f, size * 1.15f), turn = new Vector2(0f, 360f), mirror = true, radius = 0.04f, framePower = blastPower, startFrame = new Vector2(0.27f, 0.36f), frameSpan = 0.6f, rise = new Vector2(0.1f, 0.5f), fade = FxParticles.Fade((0f, new Color(0.42f, 0.42f, 0.42f), 0.8f), (0.3f, new Color(0.52f, 0.52f, 0.52f), 0.46f), (1f, new Color(0.8f, 0.8f, 0.8f), 0f)), grow = FxParticles.Curve((0f, 0.6f), (0.35f, 1f), (1f, 1.8f)), glow = FxParticles.Curve((0f, 1f), (0.18f, 0.4f), (0.45f, 0f), (1f, 0f)) };
            ParticleSystem trail = FxParticles.Add(owner.transform, spec);
            parts.trailing.Add(trail);
            ParticleSystem.SubEmittersModule sub = owner.subEmitters;
            sub.enabled = true;
            sub.AddSubEmitter(trail, ParticleSystemSubEmitterType.Birth, ParticleSystemSubEmitterProperties.InheritNothing);
        }

        static FxSpec Sparks(int count, Vector2 speed, Vector2 size)
        {
            return new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, count = count, life = new Vector2(0.3f, 1.05f), speed = speed, size = size, shape = ParticleSystemShapeType.Cone, angle = 72f, radius = 0.3f, shapeTurn = new Vector3(-90f, 0f, 0f), gravity = 1.5f, drag = 0.045f, dragSpeed = 2f, stretch = true, lengthScale = 1.6f, velocityScale = 0.035f, fade = SparkFade(), fudge = -4f };
        }

        static FxSpec Embers(int count, Vector2 speed, float radius)
        {
            return new FxSpec { name = "Brasas", kind = FxKind.Glow, material = FireMaterials.ember, count = count, life = new Vector2(1.3f, 3.4f), speed = speed, size = new Vector2(0.045f, 0.11f), shape = ParticleSystemShapeType.Hemisphere, radius = radius, shapeTurn = new Vector3(-90f, 0f, 0f), drag = 0.08f, dragSpeed = 0.7f, gravity = 0.05f, rise = new Vector2(0.2f, 1.3f), noise = 1.1f, noiseScale = 0.55f, noiseSpeed = 0.6f, fade = EmberFade(), maxSize = 0.025f, fudge = -4f };
        }

        static FxSpec DustRing(int count, Vector2 speed, Vector2 size, Vector2 life)
        {
            return new FxSpec { name = "PoeiraAnel", kind = FxKind.Volume, material = FireMaterials.dust, count = count, life = life, speed = speed, size = size, turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-25f, 25f), shape = ParticleSystemShapeType.Circle, radius = 0.6f, thickness = 0f, shapeTurn = new Vector3(-90f, 0f, 0f), position = new Vector3(0f, size.y * 0.24f, 0f), drag = 0.14f, dragSpeed = 0.6f, framePower = puffPower, fade = FxParticles.Alpha((0f, 0f), (0.06f, 0.62f), (0.35f, 0.42f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.35f), (0.2f, 0.85f), (1f, 1.7f)), rise = new Vector2(0.25f, 0.9f), fudge = 3f, fireLight = 1f };
        }

        static FxSpec Plume(int count, Vector2 speed, Vector2 size, float angle)
        {
            return new FxSpec { name = "PoeiraJato", kind = FxKind.Volume, material = FireMaterials.dust, count = count, life = new Vector2(0.9f, 1.8f), speed = speed, size = size, turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-30f, 30f), shape = ParticleSystemShapeType.Cone, angle = angle, radius = 0.5f, shapeTurn = new Vector3(-90f, 0f, 0f), drag = 0.1f, dragSpeed = 0.8f, gravity = 0.55f, framePower = puffPower, fade = FxParticles.Alpha((0f, 0f), (0.06f, 0.9f), (0.45f, 0.6f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.3f), (0.25f, 0.85f), (1f, 1.5f)), fudge = 1.5f, fireLight = 1f };
        }

        static FxSpec Clods(int count, Vector2 speed, Vector2 size)
        {
            return new FxSpec { name = "Torroes", kind = FxKind.Chunk, material = FireMaterials.chunk, mesh = clod, count = count, life = new Vector2(1.3f, 2.8f), speed = speed, size = size, shape = ParticleSystemShapeType.Cone, angle = 48f, radius = 0.5f, shapeTurn = new Vector3(-90f, 0f, 0f), gravity = 2f, spin = new Vector2(-500f, 500f), collide = true, bounce = 0.2f, grow = FxParticles.Curve((0f, 1f), (0.85f, 1f), (1f, 0f)) };
        }

        static FxSpec Column(int count, int waves, float gap, Vector2 size, Vector2 life, Vector2 rise)
        {
            return new FxSpec { name = "Coluna", kind = FxKind.Volume, material = FireMaterials.smoke, count = count, waves = waves, waveGap = gap, duration = waves * gap + 0.1f, delay = 0.16f, life = life, speed = new Vector2(0.2f, 0.9f), size = size, turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-9f, 9f), radius = 0.9f, position = new Vector3(0f, 1.3f, 0f), colorA = new Color(0.22f, 0.21f, 0.2f, 1f), colorB = new Color(0.36f, 0.345f, 0.33f, 1f), framePower = puffPower, fade = FxParticles.Alpha((0f, 0f), (0.08f, 0.85f), (0.4f, 0.66f), (0.72f, 0.3f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.5f), (0.25f, 0.95f), (1f, 2f)), rise = rise, noise = 0.25f, noiseScale = 0.2f, noiseSpeed = 0.25f, fudge = 2f, fireLight = 1.2f };
        }

        static FxSpec Crater(int waves, float gap, Vector2 size, Vector2 life)
        {
            FxSpec smoke = Column(1, waves, gap, size, life, new Vector2(1f, 2f));
            smoke.name = "Cratera";
            smoke.delay = 0.9f;
            smoke.radius = 0.6f;
            smoke.position = new Vector3(0f, size.x * 0.4f, 0f);
            smoke.startFrame = new Vector2(0.24f, 0.38f);
            smoke.frameSpan = 0.6f;
            smoke.fade = FxParticles.Alpha((0f, 0f), (0.12f, 0.62f), (0.45f, 0.42f), (1f, 0f));
            return smoke;
        }

        static GameObject BlastSmall()
        {
            BlastParts parts = Begin("ExplosaoPequena");
            parts.Add(Flash(6.5f, 0.07f, 0.6f));
            FxSpec ball = Fireball("Bola", 4, new Vector2(1.7f, 2.6f), new Vector2(0.7f, 1.15f), new Vector2(0.8f, 3f));
            ball.framePower = 0.8f;
            ball.drag = 0.12f;
            parts.Add(ball);
            parts.Add(Sparks(12, new Vector2(6f, 15f), new Vector2(0.035f, 0.06f)));
            FxSpec puff = Column(3, 1, 0.1f, new Vector2(1f, 1.6f), new Vector2(1.1f, 2f), new Vector2(0.5f, 1.2f));
            puff.radius = 0.3f;
            puff.delay = 0.08f;
            puff.position = Vector3.zero;
            parts.Add(puff, parts.drifting);
            parts.Add(Shock(4.6f, 0.17f));
            return End(parts, 2.4f, new FlashSpec { peak = 20f, range = 16f, seconds = 0.45f, height = 0.8f, smoke = 0.75f });
        }

        static GameObject BlastLarge()
        {
            BlastParts parts = Begin("ExplosaoGrande");
            FillLarge(parts);
            return End(parts, 9.2f, new FlashSpec { peak = 130f, range = 44f, seconds = 1.9f, height = 2.6f, smoke = 0.33f });
        }

        static void FillLarge(BlastParts parts)
        {
            parts.Add(Flash(17f, 0.1f, 1f));
            FxSpec core = Fireball("Nucleo", 5, new Vector2(4.6f, 6f), new Vector2(2f, 2.8f), new Vector2(0.3f, 1.2f));
            core.radius = 0.5f;
            core.position = new Vector3(0f, 1.1f, 0f);
            core.rise = new Vector2(0.8f, 1.8f);
            parts.Add(core);
            FxSpec lobes = Fireball("Lobulos", 12, new Vector2(3f, 4.6f), new Vector2(1.3f, 2.3f), new Vector2(7f, 13.5f));
            lobes.shape = ParticleSystemShapeType.Hemisphere;
            lobes.shapeTurn = new Vector3(-90f, 0f, 0f);
            lobes.radius = 0.4f;
            lobes.position = new Vector3(0f, 0.6f, 0f);
            lobes.drag = 0.17f;
            lobes.dragSpeed = 0.5f;
            lobes.rise = new Vector2(0.4f, 1.8f);
            parts.Add(lobes);
            parts.Add(Column(3, 7, 0.14f, new Vector2(2.9f, 4.4f), new Vector2(4.5f, 7.5f), new Vector2(1.1f, 2.7f)), parts.drifting);
            parts.Add(Crater(13, 0.3f, new Vector2(1.5f, 2.6f), new Vector2(2.8f, 4.4f)), parts.grounded, parts.drifting);
            parts.Add(DustRing(24, new Vector2(9f, 16f), new Vector2(1.7f, 2.9f), new Vector2(1.2f, 2.6f)), parts.grounded, parts.dust);
            parts.Add(Plume(10, new Vector2(8f, 16f), new Vector2(1.4f, 2.4f), 24f), parts.grounded, parts.dust);
            parts.Add(Clods(26, new Vector2(7f, 16f), new Vector2(0.07f, 0.24f)), parts.grounded, parts.chunks);
            ParticleSystem streamers = parts.Add(Streamer(6, new Vector2(10f, 19f), new Vector2(0.12f, 0.26f), 0.26f));
            Trail(parts, streamers, 1.05f, 74f);
            parts.Add(Sparks(50, new Vector2(9f, 27f), new Vector2(0.045f, 0.085f)));
            parts.Add(Embers(30, new Vector2(2f, 8f), 0.8f));
            parts.Add(Shock(14f, 0.26f));
        }

        static GameObject BlastHeavy()
        {
            BlastParts parts = Begin("ExplosaoPesada");
            FillHeavy(parts);
            return End(parts, 15f, new FlashSpec { peak = 380f, range = 80f, seconds = 2.8f, height = 4.6f, smoke = 0.24f });
        }

        static void FillHeavy(BlastParts parts)
        {
            parts.Add(Flash(32f, 0.13f, 1f));
            FxSpec core = Fireball("Nucleo", 7, new Vector2(7f, 9.5f), new Vector2(2.6f, 3.7f), new Vector2(0.6f, 2.4f));
            core.radius = 0.9f;
            core.position = new Vector3(0f, 2f, 0f);
            core.rise = new Vector2(1.5f, 3.2f);
            parts.Add(core);
            FxSpec lobes = Fireball("Lobulos", 16, new Vector2(4.6f, 7f), new Vector2(1.7f, 3f), new Vector2(11f, 21f));
            lobes.shape = ParticleSystemShapeType.Hemisphere;
            lobes.shapeTurn = new Vector3(-90f, 0f, 0f);
            lobes.radius = 0.6f;
            lobes.position = new Vector3(0f, 0.9f, 0f);
            lobes.drag = 0.15f;
            lobes.dragSpeed = 0.7f;
            lobes.rise = new Vector2(0.8f, 3f);
            parts.Add(lobes);
            FxSpec column = Column(3, 12, 0.17f, new Vector2(4.4f, 6.8f), new Vector2(7f, 12f), new Vector2(1.7f, 4.4f));
            column.radius = 1.5f;
            column.position = new Vector3(0f, 2.4f, 0f);
            parts.Add(column, parts.drifting);
            parts.Add(Crater(26, 0.3f, new Vector2(2.4f, 4f), new Vector2(3.6f, 6f)), parts.grounded, parts.drifting);
            parts.Add(DustRing(36, new Vector2(15f, 26f), new Vector2(2.6f, 4.6f), new Vector2(1.8f, 3.8f)), parts.grounded, parts.dust);
            parts.Add(Plume(16, new Vector2(12f, 24f), new Vector2(2.1f, 3.7f), 20f), parts.grounded, parts.dust);
            parts.Add(Clods(48, new Vector2(10f, 24f), new Vector2(0.09f, 0.4f)), parts.grounded, parts.chunks);
            ParticleSystem streamers = parts.Add(Streamer(11, new Vector2(14f, 28f), new Vector2(0.16f, 0.4f), 0.42f));
            Trail(parts, streamers, 1.65f, 58f);
            parts.Add(Sparks(84, new Vector2(13f, 38f), new Vector2(0.06f, 0.11f)));
            parts.Add(Embers(60, new Vector2(3f, 13f), 1.4f));
            parts.Add(Shock(26f, 0.36f));
        }

        static FxSpec Jet(string name, int count, Vector2 speed, Vector2 size, float angle, Vector2 life)
        {
            FxSpec jet = Plume(count, speed, size, angle);
            jet.name = name;
            jet.life = life;
            jet.radius = 0.35f;
            jet.gravity = 1.6f;
            jet.drag = 0f;
            jet.stretch = true;
            jet.lengthScale = 1.7f;
            jet.velocityScale = 0.05f;
            jet.startFrame = new Vector2(0.3f, 0.44f);
            jet.frameSpan = 0.55f;
            jet.colorA = new Color(0.8f, 0.85f, 0.88f, 1f);
            jet.colorB = new Color(0.6f, 0.71f, 0.78f, 1f);
            jet.fade = FxParticles.Alpha((0f, 0f), (0.04f, 0.85f), (0.45f, 0.62f), (1f, 0f));
            jet.grow = FxParticles.Curve((0f, 0.4f), (0.3f, 0.95f), (1f, 1.7f));
            return jet;
        }

        static GameObject BlastWater()
        {
            BlastParts parts = Begin("ExplosaoNaAgua");
            parts.Add(Flash(13f, 0.09f, 0.8f));
            FxSpec fire = Fireball("Bola", 3, new Vector2(2.2f, 3.2f), new Vector2(0.4f, 0.75f), new Vector2(1f, 4f));
            fire.position = new Vector3(0f, 0.5f, 0f);
            fire.rise = new Vector2(1f, 2.5f);
            parts.Add(fire);
            parts.Add(Jet("Coluna", 34, new Vector2(4f, 25f), new Vector2(1.1f, 2f), 7f, new Vector2(1.2f, 2.2f)));
            parts.Add(Jet("Leque", 30, new Vector2(5f, 17f), new Vector2(0.7f, 1.4f), 34f, new Vector2(0.9f, 1.7f)));
            parts.Add(Jet("Respingos", 34, new Vector2(9f, 24f), new Vector2(0.14f, 0.36f), 46f, new Vector2(0.8f, 1.6f)));
            FxSpec surge = DustRing(30, new Vector2(6f, 11f), new Vector2(1.5f, 2.6f), new Vector2(1.4f, 2.8f));
            surge.name = "Onda";
            surge.colorA = new Color(0.78f, 0.84f, 0.87f, 1f);
            surge.colorB = new Color(0.62f, 0.73f, 0.79f, 1f);
            surge.rise = new Vector2(0f, 0.3f);
            surge.startFrame = new Vector2(0.28f, 0.42f);
            surge.frameSpan = 0.56f;
            parts.Add(surge);
            var foam = new FxSpec { name = "Espuma", kind = FxKind.Volume, material = FireMaterials.dust, count = 5, life = new Vector2(3.4f, 5f), size = new Vector2(4.5f, 7f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-8f, 8f), radius = 1.1f, shape = ParticleSystemShapeType.Circle, shapeTurn = new Vector3(-90f, 0f, 0f), position = new Vector3(0f, 0.1f, 0f), flat = true, colorA = new Color(0.95f, 0.98f, 1f, 1f), colorB = new Color(0.85f, 0.94f, 0.98f, 1f), framePower = puffPower, startFrame = new Vector2(0.35f, 0.5f), frameSpan = 0.48f, fade = FxParticles.Alpha((0f, 0f), (0.1f, 0.6f), (0.5f, 0.4f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.35f), (0.25f, 0.9f), (1f, 1.5f)), fudge = 5f, fireLight = 0.4f };
            parts.Add(foam);
            parts.Add(Shock(12f, 0.26f));
            return End(parts, 5.4f, new FlashSpec { peak = 90f, range = 36f, seconds = 0.7f, height = 2.2f, smoke = 0.35f });
        }

        public static void Backblast(Transform parent)
        {
            FxSpec fire = Fireball("Fogo", 4, new Vector2(0.45f, 0.8f), new Vector2(0.25f, 0.45f), new Vector2(2.5f, 6f));
            fire.shape = ParticleSystemShapeType.Cone;
            fire.angle = 14f;
            fire.radius = 0.04f;
            FxParticles.Add(parent, fire);
            FxSpec smoke = Column(6, 1, 0.1f, new Vector2(0.4f, 0.8f), new Vector2(0.6f, 1.2f), new Vector2(0.2f, 0.7f));
            smoke.name = "Fumaca";
            smoke.delay = 0.02f;
            smoke.position = Vector3.zero;
            smoke.shape = ParticleSystemShapeType.Cone;
            smoke.angle = 26f;
            smoke.radius = 0.06f;
            smoke.speed = new Vector2(0.8f, 3f);
            smoke.drag = 0.12f;
            smoke.dragSpeed = 0.4f;
            FxParticles.Add(parent, smoke);
            FxSpec sparks = Sparks(8, new Vector2(5f, 12f), new Vector2(0.03f, 0.05f));
            sparks.shapeTurn = Vector3.zero;
            sparks.angle = 24f;
            sparks.radius = 0.05f;
            FxParticles.Add(parent, sparks);
        }

        static GameObject ScorchPrefab()
        {
            GameObject root = BuildKit.NewObject("Queimado");
            MeshRenderer renderer = BuildKit.AddMesh(root, WeaponFxMaterials.QuadMesh(), FireMaterials.scorch, false);
            renderer.receiveShadows = true;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            root.AddComponent<ScorchMark>().mark = renderer;
            return BuildKit.SavePrefab(root, prefabFolder + "/Queimado.prefab");
        }
    }
}
