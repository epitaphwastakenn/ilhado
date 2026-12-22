using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class FireBuilder
    {
        const float flameRate = 30f;

        static Gradient FlameFade() => FxParticles.Alpha((0f, 0f), (0.16f, 1f), (0.62f, 0.92f), (1f, 0f));

        static AnimationCurve FlameGrow() => FxParticles.Curve((0f, 0.5f), (0.28f, 1f), (1f, 0.82f));

        static AnimationCurve FlameErode() => FxParticles.Curve((0f, 0.04f), (0.5f, 0f), (1f, 0.2f));

        static FxSpec FlameSpec(string name, bool low, Vector2 size, Vector2 life, float rate)
        {
            return new FxSpec
            {
                name = name,
                kind = FxKind.Flame,
                material = low ? FireMaterials.wall : FireMaterials.flame,
                loop = true,
                rate = rate,
                life = life,
                size = low ? size * 1.9f : size,
                aspect = low ? 0.5f : 2f,
                mirror = true,
                shape = ParticleSystemShapeType.Circle,
                shapeTurn = new Vector3(-90f, 0f, 0f),
                frameRate = flameRate,
                startFrame = new Vector2(0f, 1f),
                fade = FlameFade(),
                grow = FlameGrow(),
                erode = FlameErode(),
                upright = true,
                rooted = true,
                play = true
            };
        }

        public static ParticleSystem FlameLoop(Transform parent, Vector3 position, float width, float strength, int layer)
        {
            FxSpec tall = FlameSpec("Chamas", false, new Vector2(width * 0.9f, width * 1.4f), new Vector2(0.9f, 1.5f), 5.4f * strength);
            tall.material = FireMaterials.hearth;
            tall.position = position;
            tall.radius = width * 0.14f;
            tall.rise = new Vector2(0f, 0.12f);
            tall.layer = layer;
            tall.world = false;
            tall.prewarm = true;
            ParticleSystem flames = FxParticles.Add(parent, tall);
            FxSpec bed = FlameSpec("ChamasBaixas", true, new Vector2(width * 0.65f, width * 0.9f), new Vector2(0.8f, 1.3f), 3.4f * strength);
            bed.material = FireMaterials.hearthBed;
            bed.radius = width * 0.16f;
            bed.layer = layer;
            bed.world = false;
            bed.prewarm = true;
            FxParticles.Add(flames.transform, bed);
            FxParticles.Add(flames.transform, new FxSpec { name = "Brasas", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, play = true, rate = 5.5f * strength, life = new Vector2(0.9f, 2.6f), speed = new Vector2(0.1f, 0.5f), size = new Vector2(0.022f, 0.05f), shape = ParticleSystemShapeType.Cone, angle = 22f, radius = width * 0.22f, shapeTurn = new Vector3(-90f, 0f, 0f), position = new Vector3(0f, width * 0.35f, 0f), rise = new Vector2(0.6f, 1.7f), noise = 0.55f, noiseScale = 0.9f, noiseSpeed = 0.7f, fade = EmberFade(), maxSize = 0.02f, layer = layer });
            FxParticles.Add(flames.transform, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.smoke, loop = true, play = true, rate = 1.1f * strength, life = new Vector2(2.4f, 4f), speed = new Vector2(0f, 0.15f), size = new Vector2(width * 0.7f, width * 1.1f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-14f, 14f), radius = width * 0.15f, position = new Vector3(0f, width * 1.5f, 0f), rise = new Vector2(0.55f, 1f), colorA = new Color(0.42f, 0.41f, 0.4f, 1f), colorB = new Color(0.56f, 0.55f, 0.53f, 1f), framePower = puffPower, fade = FxParticles.Alpha((0f, 0f), (0.18f, 0.3f), (0.55f, 0.18f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.5f), (1f, 2.1f)), noise = 0.12f, noiseScale = 0.4f, fireLight = 0.8f, fudge = 2f, layer = layer });
            FxParticles.Add(flames.transform, new FxSpec { name = "Calor", kind = FxKind.Glow, material = FireMaterials.haze, loop = true, play = true, rate = 1.4f, life = new Vector2(1.2f, 1.8f), speed = new Vector2(0f, 0.1f), size = new Vector2(width * 1.5f, width * 2f), radius = width * 0.1f, position = new Vector3(0f, width * 1.4f, 0f), rise = new Vector2(0.35f, 0.7f), fade = FxParticles.Alpha((0f, 0f), (0.3f, 0.8f), (1f, 0f)), layer = layer });
            return flames;
        }

        public static ParticleSystem TorchLoop(Transform parent, Vector3 position, float width, int layer)
        {
            FxSpec tall = FlameSpec("Chamas", false, new Vector2(width * 0.9f, width * 1.25f), new Vector2(0.7f, 1.1f), 6.5f);
            tall.material = FireMaterials.hearth;
            tall.position = position;
            tall.radius = width * 0.07f;
            tall.layer = layer;
            tall.world = false;
            tall.prewarm = true;
            ParticleSystem flames = FxParticles.Add(parent, tall);
            FxParticles.Add(flames.transform, new FxSpec { name = "Brasas", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, play = true, rate = 2.6f, life = new Vector2(0.6f, 1.6f), speed = new Vector2(0.05f, 0.3f), size = new Vector2(0.018f, 0.036f), shape = ParticleSystemShapeType.Cone, angle = 20f, radius = width * 0.15f, shapeTurn = new Vector3(-90f, 0f, 0f), position = new Vector3(0f, width * 0.5f, 0f), rise = new Vector2(0.4f, 1.1f), noise = 0.4f, noiseScale = 1f, noiseSpeed = 0.7f, fade = EmberFade(), maxSize = 0.02f, layer = layer });
            return flames;
        }

        public static ParticleSystem PoolFire(Transform parent, float radius, int layer)
        {
            FxSpec low = FlameSpec("Fogo", true, new Vector2(1.3f, 2.2f), new Vector2(0.9f, 1.5f), 5.5f * radius);
            low.radius = radius;
            low.layer = layer;
            low.play = false;
            ParticleSystem fire = FxParticles.Add(parent, low);
            FxSpec tall = FlameSpec("Linguas", false, new Vector2(1.1f, 2.1f), new Vector2(0.8f, 1.4f), 5f * radius);
            tall.radius = radius * 0.72f;
            tall.layer = layer;
            tall.play = false;
            FxParticles.Add(fire.transform, tall);
            FxParticles.Add(fire.transform, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.smoke, loop = true, rate = 4.2f, life = new Vector2(3f, 5.5f), speed = new Vector2(0f, 0.3f), size = new Vector2(1.9f, 3.1f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-14f, 14f), shape = ParticleSystemShapeType.Circle, shapeTurn = new Vector3(-90f, 0f, 0f), radius = radius * 0.6f, position = new Vector3(0f, 2f, 0f), rise = new Vector2(1.1f, 2.3f), colorA = new Color(0.25f, 0.24f, 0.23f, 1f), colorB = new Color(0.38f, 0.37f, 0.36f, 1f), framePower = puffPower, fade = FxParticles.Alpha((0f, 0f), (0.14f, 0.55f), (0.5f, 0.35f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.5f), (1f, 2f)), fireLight = 1.3f, fudge = 2f, layer = layer });
            FxParticles.Add(fire.transform, new FxSpec { name = "Brasas", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, rate = 14f, life = new Vector2(0.9f, 2.4f), speed = new Vector2(0.2f, 0.9f), size = new Vector2(0.035f, 0.08f), shape = ParticleSystemShapeType.Circle, shapeTurn = new Vector3(-90f, 0f, 0f), radius = radius * 0.8f, position = new Vector3(0f, 0.3f, 0f), rise = new Vector2(0.8f, 2.2f), noise = 0.8f, noiseScale = 0.7f, noiseSpeed = 0.7f, fade = EmberFade(), maxSize = 0.02f, layer = layer });
            return fire;
        }

        static GameObject Emitters()
        {
            GameObject root = BuildKit.NewObject("FogoDoMundo");
            var view = root.AddComponent<FireView>();
            FxSpec tall = FlameSpec("ChamaAlta", false, Vector2.one, Vector2.one, 0f);
            tall.limit = 1100;
            view.tall = FxParticles.Add(root.transform, tall);
            FxSpec wide = FlameSpec("ChamaLarga", true, Vector2.one, Vector2.one, 0f);
            wide.limit = 640;
            view.wide = FxParticles.Add(root.transform, wide);
            view.smoke = FxParticles.Add(root.transform, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.drift, loop = true, play = true, limit = 640, mirror = true, spin = new Vector2(-10f, 10f), framePower = 0.9f, startFrame = new Vector2(0.26f, 0.42f), frameSpan = 0.56f, fade = FxParticles.Alpha((0f, 0f), (0.14f, 0.85f), (0.45f, 0.62f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.55f), (0.3f, 1f), (1f, 2.1f)), noise = 0.3f, noiseScale = 0.18f, noiseSpeed = 0.3f, fireLight = 1.3f, fudge = 4f });
            view.embers = FxParticles.Add(root.transform, new FxSpec { name = "Brasas", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, play = true, limit = 700, noise = 1f, noiseScale = 0.5f, noiseSpeed = 0.6f, fade = EmberFade(), maxSize = 0.02f, fudge = -3f });
            view.ash = FxParticles.Add(root.transform, new FxSpec { name = "FolhasEmBrasa", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, play = true, limit = 240, gravity = 0.16f, noise = 1.3f, noiseScale = 0.8f, noiseSpeed = 0.9f, fade = FxParticles.Fade((0f, new Color(1f, 0.7f, 0.3f), 1f), (0.4f, new Color(1f, 0.42f, 0.12f), 0.9f), (0.75f, new Color(0.7f, 0.12f, 0.03f), 0.6f), (1f, new Color(0.2f, 0.03f, 0.01f), 0f)), maxSize = 0.03f, fudge = -2f });
            view.haze = FxParticles.Add(root.transform, new FxSpec { name = "Calor", kind = FxKind.Glow, material = FireMaterials.haze, loop = true, play = true, limit = 60, fade = FxParticles.Alpha((0f, 0f), (0.3f, 0.8f), (1f, 0f)) });
            view.lights = new Light[6];
            for (int i = 0; i < view.lights.Length; i++)
            {
                GameObject holder = BuildKit.NewObject("Luz" + i, root.transform);
                var light = holder.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = view.lightColor;
                light.range = 12f;
                light.intensity = 0f;
                light.shadows = LightShadows.None;
                light.enabled = false;
                view.lights[i] = light;
            }
            view.voices = new AudioSource[3];
            for (int i = 0; i < view.voices.Length; i++)
            {
                GameObject holder = BuildKit.NewObject("Som" + i, root.transform);
                var source = holder.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = true;
                source.volume = 0f;
                source.spatialBlend = 1f;
                source.rolloffMode = AudioRolloffMode.Linear;
                source.minDistance = i == 0 ? 9f : 3f;
                source.maxDistance = i == 0 ? 90f : 42f;
                source.dopplerLevel = 0f;
                source.spread = i == 0 ? 120f : 30f;
                view.voices[i] = source;
                holder.AddComponent<SoundMuffle>().carries = false;
            }
            return BuildKit.SavePrefab(root, prefabFolder + "/FogoDoMundo.prefab");
        }

        static GameObject CloseFire()
        {
            GameObject root = BuildKit.NewObject("FogoNosOlhos");
            FxSpec licks = FlameSpec("Linguas", true, new Vector2(0.2f, 0.34f), new Vector2(0.45f, 0.85f), 13f);
            licks.material = FireMaterials.closeFlame;
            licks.world = false;
            licks.play = false;
            licks.shape = ParticleSystemShapeType.Box;
            licks.shapeTurn = Vector3.zero;
            licks.shapeScale = new Vector3(1.25f, 0.02f, 0.08f);
            licks.position = new Vector3(0f, -0.43f, 0.62f);
            licks.upright = false;
            FxParticles.Add(root.transform, licks);
            FxParticles.Add(root.transform, new FxSpec { name = "Brasas", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, world = false, rate = 9f, life = new Vector2(0.4f, 0.9f), speed = new Vector2(0.1f, 0.3f), size = new Vector2(0.008f, 0.016f), shape = ParticleSystemShapeType.Box, shapeScale = new Vector3(1f, 0.02f, 0.05f), position = new Vector3(0f, -0.4f, 0.6f), rise = new Vector2(0.4f, 0.9f), noise = 0.25f, noiseScale = 2f, noiseSpeed = 0.7f, fade = EmberFade(), maxSize = 0.02f });
            return BuildKit.SavePrefab(root, prefabFolder + "/FogoNosOlhos.prefab");
        }

        static GameObject CharredTree()
        {
            GameObject root = BuildKit.NewObject("EsqueletoDeArvore");
            BuildKit.AddMesh(root, null, BuildKit.Load<Material>(AssetPaths.paletteLitMaterial), true);
            return BuildKit.SavePrefab(root, prefabFolder + "/EsqueletoDeArvore.prefab");
        }

        static GameObject GroundTile()
        {
            GameObject root = BuildKit.NewObject("ChaoQueimado");
            MeshRenderer renderer = BuildKit.AddMesh(root, null, FireMaterials.ground, false);
            renderer.receiveShadows = true;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return BuildKit.SavePrefab(root, prefabFolder + "/ChaoQueimado.prefab");
        }
    }
}
