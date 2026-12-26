using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        static readonly Color nadirHot = new Color(1f, 0.2f, 0.27f, 1f);
        static readonly Color nadirPale = new Color(1f, 0.72f, 0.68f, 1f);
        static readonly Color nadirDust = new Color(0.36f, 0.29f, 0.3f, 1f);
        static readonly Color nadirSteel = new Color(1f, 0.74f, 0.36f, 1f);
        static readonly Color lumeTone = new Color(0.5f, 0.9f, 1f, 1f);
        static readonly Color nadirLight = new Color(0.92f, 1f, 1f, 1f);

        static Mesh[] nadirShards;

        static void NadirSparks(Transform parent, int count, Vector2 speed, Vector2 size, float life, float radius, float gravity, Color a, Color b, ParticleSystemShapeType shape = ParticleSystemShapeType.Sphere, float angle = 30f)
        {
            FxParticles.Add(parent, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = AlienFx("FxSparkHot"), count = count, life = new Vector2(life * 0.45f, life), speed = speed, size = size, colorA = a, colorB = b, gravity = gravity, drag = 0.08f, dragSpeed = 1.5f, shape = shape, angle = angle, radius = radius, stretch = true, lengthScale = 2.1f, velocityScale = 0.045f, fade = FxParticles.Alpha((0f, 1f), (0.6f, 0.8f), (1f, 0f)), maxSize = 0.09f });
        }

        static void NadirGlare(Transform parent, float size, float life, float alpha, Color tone)
        {
            FxParticles.Add(parent, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = AlienFx("FxFlash"), count = 1, life = new Vector2(life, life), size = new Vector2(size, size), turn = new Vector2(0f, 360f), colorA = new Color(tone.r, tone.g, tone.b, alpha), colorB = new Color(tone.r, tone.g, tone.b, alpha), radius = 0.001f, fade = FxParticles.Alpha((0f, 1f), (0.3f, 0.7f), (1f, 0f)), maxSize = 1f });
        }

        static void NadirRing(Transform parent, string name, bool flat, float from, float to, float life, float alpha, Color tone, float delay = 0f)
        {
            var shown = new Color(tone.r, tone.g, tone.b, alpha);
            FxParticles.Add(parent, new FxSpec { name = name, kind = FxKind.Glow, material = AlienFx("FxAnel"), count = 1, delay = delay, life = new Vector2(life, life), size = new Vector2(to, to), turn = new Vector2(0f, 360f), colorA = shown, colorB = shown, radius = 0.001f, flat = flat, grow = FxParticles.Curve((0f, from / to), (0.35f, 0.75f), (1f, 1f)), fade = FxParticles.Alpha((0f, 0f), (0.08f, 1f), (0.55f, 0.7f), (1f, 0f)), maxSize = 2f });
        }

        static void NadirInflow(Transform parent, int count, float rate, float radius, float life, Vector2 size, float duration, Color a, Color b)
        {
            FxParticles.Add(parent, new FxSpec { name = "Atrai", kind = FxKind.Glow, material = AlienFx("FxSparkHot"), count = count, rate = rate, duration = duration, world = false, life = new Vector2(life * 0.7f, life), speed = new Vector2(-radius / life, -radius / life), size = size, colorA = a, colorB = b, radius = radius, thickness = 0.1f, stretch = true, lengthScale = 2.4f, velocityScale = 0.05f, fade = FxParticles.Alpha((0f, 0f), (0.35f, 0.9f), (0.9f, 1f), (1f, 0f)), maxSize = 0.1f });
        }

        static ParticleSystem NadirSplinters(Transform parent, int kind, int count, Vector2 speed, Vector2 size, Vector2 life, float radius, float gravity, bool bright = true, ParticleSystemShapeType shape = ParticleSystemShapeType.Sphere, float angle = 30f)
        {
            ParticleSystem system = FxParticles.Add(parent, new FxSpec { name = "Lascas" + kind, kind = FxKind.Chunk, material = bright ? nadirGlow : lit, mesh = nadirShards[kind], count = count, life = life, speed = speed, size = size, radius = radius, gravity = gravity, shape = shape, angle = angle, spin = new Vector2(-640f, 640f), collide = gravity > 0.3f, bounce = 0.32f, grow = FxParticles.Curve((0f, 1f), (0.78f, 1f), (1f, 0f)) });
            system.GetComponent<ParticleSystemRenderer>().SetActiveVertexStreams(new List<ParticleSystemVertexStream> { ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Normal, ParticleSystemVertexStream.UV });
            return system;
        }

        static Light NadirLight(Transform parent, Vector3 position, float range, float intensity, Color tone, string name = "Luz")
        {
            GameObject lamp = BuildKit.NewObject(name, parent);
            lamp.transform.localPosition = position;
            var light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = tone;
            light.range = range;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            return light;
        }

        static void NadirFlash(Transform parent, float range, float peak, float seconds, Color tone)
        {
            Light light = NadirLight(parent, Vector3.up * 0.25f, range, peak, tone, "Lampejo");
            var flash = light.gameObject.AddComponent<LightFlash>();
            flash.target = light;
            flash.lifetime = seconds;
            flash.peakIntensity = peak;
            flash.baseRange = range;
        }

        static GameObject NadirHitVfx()
        {
            GameObject root = BuildKit.NewObject("NadirAcerto");
            ParticleSystem bits = BuildKit.AddBurstParticles(root, particle, 6, 0.3f, 2.5f, 0.055f);
            ConfigureBurst(bits, Swatch.NadirCrust, Swatch.NadirRedDark, 1.4f, 55f, 0.05f, false);
            ParticleSystem.ShapeModule shape = bits.shape;
            shape.rotation = Vector3.zero;
            bits.GetComponent<ParticleSystemRenderer>().maxParticleSize = 0.03f;
            NadirSparks(root.transform, 6, new Vector2(1.6f, 4.2f), new Vector2(0.02f, 0.05f), 0.34f, 0.05f, 0.8f, nadirHot, nadirPale);
            return SaveVfx(root, 0.6f);
        }

        static GameObject NadirCrumble(string name, int count, float speed, float size, float scale)
        {
            GameObject root = Burst(name, 0.8f, count, speed, size, Swatch.NadirCrust, Swatch.BasaltDark, 1.5f, 66f, 0.18f * scale);
            NadirSplinters(root.transform, 1, Mathf.Max(5, count / 2), new Vector2(speed * 0.35f, speed), new Vector2(0.4f, 0.8f) * scale, new Vector2(0.8f, 1.6f), 0.15f * scale, 1.3f);
            NadirSparks(root.transform, count, new Vector2(speed * 0.4f, speed * 1.2f), new Vector2(0.03f, 0.07f), 0.7f, 0.15f * scale, 1f, nadirHot, nadirPale);
            Haze(root.transform, "Po", 5, 1.2f, new Vector2(0.3f, 0.55f) * scale, nadirDust, 0.42f, 0.25f * scale);
            return SaveVfx(root, 1.4f);
        }

        static GameObject MinerSparkVfx()
        {
            GameObject root = BuildKit.NewObject("MineiroFaisca");
            NadirSparks(root.transform, 13, new Vector2(1.8f, 6.5f), new Vector2(0.018f, 0.045f), 0.42f, 0.03f, 1.5f, nadirSteel, nadirHot, ParticleSystemShapeType.Cone, 52f);
            NadirGlare(root.transform, 0.42f, 0.08f, 0.85f, nadirSteel);
            ParticleSystem bits = BuildKit.AddBurstParticles(BuildKit.NewObject("Pedrinhas", root.transform), particle, 5, 0.6f, 2.4f, 0.05f);
            ConfigureBurst(bits, Swatch.BasaltDark, Swatch.NadirCrust, 1.8f, 48f, 0.03f);
            ParticleSystem.ShapeModule shape = bits.shape;
            shape.rotation = Vector3.zero;
            NadirFlash(root.transform, 3.2f, 1.6f, 0.09f, nadirSteel);
            return SaveVfx(root, 0.8f);
        }

        static GameObject MinerStrikeVfx()
        {
            GameObject root = Burst("MineiroPancada", 0.7f, 12, 4f, 0.13f, Swatch.BasaltDark, Swatch.NadirCrust, 1.4f, 60f, 0.2f);
            NadirSparks(root.transform, 20, new Vector2(2f, 7f), new Vector2(0.025f, 0.06f), 0.5f, 0.08f, 1.6f, nadirSteel, nadirHot);
            NadirRing(root.transform, "Onda", true, 0.4f, 2.6f, 0.3f, 0.6f, nadirHot);
            Haze(root.transform, "Po", 6, 1.8f, new Vector2(0.28f, 0.5f), nadirDust, 0.5f, 0.25f);
            NadirGlare(root.transform, 0.7f, 0.1f, 0.7f, nadirPale);
            NadirFlash(root.transform, 5f, 2.4f, 0.14f, nadirHot);
            return SaveVfx(root, 1.2f);
        }

        static GameObject MinerBreakVfx()
        {
            GameObject root = BuildKit.NewObject("MineiroLasca");
            NadirSplinters(root.transform, 0, 7, new Vector2(2f, 5.5f), new Vector2(0.55f, 1f), new Vector2(1f, 2f), 0.1f, 1.5f, true, ParticleSystemShapeType.Cone, 48f);
            NadirSplinters(root.transform, 2, 12, new Vector2(1.5f, 6.5f), new Vector2(0.5f, 1f), new Vector2(0.8f, 1.7f), 0.1f, 1.5f, true, ParticleSystemShapeType.Cone, 60f);
            NadirSparks(root.transform, 18, new Vector2(1.5f, 6f), new Vector2(0.025f, 0.06f), 0.55f, 0.08f, 1f, nadirHot, nadirPale);
            NadirGlare(root.transform, 0.95f, 0.12f, 0.9f, nadirHot);
            NadirFlash(root.transform, 5f, 2.6f, 0.18f, nadirHot);
            return SaveVfx(root, 2f);
        }

        static GameObject MinerBurstVfx()
        {
            GameObject root = Burst("MineiroEstouro", 1f, 18, 7.5f, 0.17f, Swatch.NadirCrust, Swatch.BasaltDark, 1.5f, 80f, 0.3f);
            for (int i = 0; i < 3; i++) NadirSplinters(root.transform, i, 20, new Vector2(5f, 14f), new Vector2(0.6f, 1.25f), new Vector2(0.9f, 2.1f), 0.3f, 1.3f);
            NadirGlare(root.transform, 4.6f, 0.2f, 1f, nadirHot);
            NadirGlare(root.transform, 2f, 0.13f, 1f, nadirPale);
            NadirRing(root.transform, "Onda", true, 0.8f, 7f, 0.34f, 0.9f, nadirHot);
            NadirRing(root.transform, "Casca", false, 0.6f, 5f, 0.24f, 0.18f, nadirHot);
            NadirSparks(root.transform, 60, new Vector2(5f, 15f), new Vector2(0.03f, 0.09f), 0.6f, 0.3f, 0.9f, nadirHot, nadirPale);
            Haze(root.transform, "Po", 12, 4.5f, new Vector2(0.6f, 1.1f), new Color(0.5f, 0.24f, 0.26f), 0.55f, 0.4f);
            NadirFlash(root.transform, 11f, 7f, 0.34f, nadirHot);
            return SaveVfx(root, 2.2f);
        }

        static GameObject MinerChargeVfx()
        {
            GameObject root = BuildKit.NewObject("MineiroCarga");
            NadirInflow(root.transform, 0, 70f, 1.4f, 0.4f, new Vector2(0.025f, 0.06f), 0.75f, nadirHot, nadirPale);
            return SaveVfx(root, 1.3f);
        }

        static GameObject SproutPrefab()
        {
            GameObject dust = Burst("CristalBrotaPo", 0.7f, 7, 3f, 0.09f, Swatch.BasaltDark, Swatch.NadirCrust, 1.6f, 50f, 0.15f);
            Haze(dust.transform, "Po", 3, 1f, new Vector2(0.22f, 0.4f), nadirDust, 0.45f, 0.18f);
            NadirSparks(dust.transform, 7, new Vector2(1.5f, 4.5f), new Vector2(0.02f, 0.05f), 0.35f, 0.08f, 1f, nadirHot, nadirPale);
            GameObject shatter = BuildKit.NewObject("CristalBrotaQuebra");
            NadirSplinters(shatter.transform, 1, 7, new Vector2(1f, 3.4f), new Vector2(0.5f, 0.95f), new Vector2(0.6f, 1.2f), 0.2f, 1.6f);
            GameObject root = BuildKit.NewObject("CristalBrota");
            GameObject body = NadirPiece(root.transform, "Cristais", "eco_pecas", "broto", 0);
            var sprout = root.AddComponent<EnemySprout>();
            sprout.body = body.transform;
            sprout.startVfx = SaveVfx(dust, 1f);
            sprout.endVfx = SaveVfx(shatter, 1.3f);
            sprout.startPitch = 1.35f;
            sprout.startVolume = 0.45f;
            return BuildKit.SavePrefab(root, vfxFolder + "/CristalBrota.prefab");
        }

        static GameObject NadirPiece(Transform parent, string name, string file, string part, int layer, Material shine = null, Material shell = null)
        {
            BlenderModel model = BlenderModel.Load("BICHOS/" + file);
            GameObject holder = BuildKit.NewObject(name, parent, layer);
            if (model.Has(part)) BuildKit.AddMesh(holder, BuildKit.SaveMesh(model.Part(part).ToMesh(part), nadirMeshes + "/" + file + "_" + part + ".asset"), shell != null ? shell : lit);
            if (!model.Has(part + "_brilho")) return holder;
            GameObject bright = BuildKit.NewObject("Brilho", holder.transform, layer);
            BuildKit.AddMesh(bright, BuildKit.SaveMesh(model.Part(part + "_brilho").ToMesh(part + "_brilho"), nadirMeshes + "/" + file + "_" + part + "_brilho.asset"), shine != null ? shine : nadirGlow, false);
            return holder;
        }

        static GameObject EchoAppearVfx()
        {
            GameObject root = BuildKit.NewObject("EcoSurge");
            NadirInflow(root.transform, 34, 0f, 1.7f, 0.36f, new Vector2(0.025f, 0.06f), 0.3f, nadirHot, nadirPale);
            NadirRing(root.transform, "Anel", false, 2.6f, 2.7f, 0.3f, 0.45f, nadirHot);
            NadirSplinters(root.transform, 2, 12, new Vector2(-3.4f, -1.6f), new Vector2(0.5f, 0.9f), new Vector2(0.3f, 0.5f), 1.1f, 0f, false);
            NadirFlash(root.transform, 5f, 2f, 0.3f, nadirHot);
            return SaveVfx(root, 0.8f);
        }

        static GameObject EchoTearVfx()
        {
            GameObject root = BuildKit.NewObject("EcoRasga");
            NadirInflow(root.transform, 0, 90f, 1.5f, 0.34f, new Vector2(0.02f, 0.05f), 0.55f, nadirHot, nadirPale);
            NadirRing(root.transform, "Anel", false, 0.4f, 2.6f, 0.45f, 0.7f, nadirHot);
            NadirGlare(root.transform, 1.6f, 0.3f, 0.5f, nadirHot);
            return SaveVfx(root, 1f);
        }

        static GameObject EchoTouchVfx()
        {
            GameObject root = BuildKit.NewObject("EcoToca");
            NadirSparks(root.transform, 16, new Vector2(1.5f, 5f), new Vector2(0.025f, 0.06f), 0.35f, 0.15f, 0.3f, nadirHot, nadirPale);
            NadirSplinters(root.transform, 2, 7, new Vector2(1f, 3f), new Vector2(0.4f, 0.8f), new Vector2(0.4f, 0.8f), 0.15f, 1f, false);
            NadirGlare(root.transform, 0.9f, 0.1f, 0.8f, nadirHot);
            return SaveVfx(root, 0.9f);
        }

        static GameObject EchoDeathVfx()
        {
            GameObject root = BuildKit.NewObject("EcoMorte");
            for (int i = 0; i < 3; i++) NadirSplinters(root.transform, i, 13, new Vector2(1.2f, 5.5f), new Vector2(0.5f, 1.1f), new Vector2(0.9f, 1.8f), 0.4f, 0.5f, i == 1);
            NadirRing(root.transform, "Anel", false, 0.3f, 3.6f, 0.4f, 0.75f, nadirHot, 0.12f);
            NadirSparks(root.transform, 30, new Vector2(1.5f, 6f), new Vector2(0.025f, 0.06f), 0.8f, 0.4f, 0.1f, nadirHot, nadirPale);
            Haze(root.transform, "Sombra", 7, 1.3f, new Vector2(0.4f, 0.7f), new Color(0.16f, 0.07f, 0.09f), 0.55f, 0.4f, 0.05f);
            NadirFlash(root.transform, 7f, 3.4f, 0.4f, nadirHot);
            return SaveVfx(root, 2f);
        }

        static ParticleSystem WormDust(Transform parent)
        {
            ParticleSystem dust = FxParticles.Add(parent, new FxSpec { name = "PoDaToca", kind = FxKind.Volume, material = HazeMaterial(), loop = true, rate = 16f, life = new Vector2(0.6f, 1.1f), speed = new Vector2(0.5f, 1.4f), size = new Vector2(0.2f, 0.4f), colorA = nadirDust, colorB = Color.Lerp(nadirDust, Color.white, 0.2f), turn = new Vector2(0f, 360f), spin = new Vector2(-30f, 30f), mirror = true, shape = ParticleSystemShapeType.Cone, shapeTurn = new Vector3(-90f, 0f, 0f), angle = 34f, radius = 0.4f, framePower = 0.74f, fade = FxParticles.Alpha((0f, 0f), (0.1f, 0.5f), (0.5f, 0.35f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.6f), (0.3f, 1.4f), (1f, 2.4f)), layer = Layers.enemy });
            ParticleSystem stones = Loop(dust.transform, "Pedrinhas", Swatch.BasaltDark, Swatch.NadirCrust, 16f, 0.6f, 2.6f, 0.06f, 0.35f, 1.6f);
            ParticleSystem.MainModule main = stones.main;
            main.playOnAwake = false;
            FxParticles.Add(dust.transform, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = AlienFx("FxSparkHot"), loop = true, rate = 26f, life = new Vector2(0.3f, 0.7f), speed = new Vector2(1f, 3.4f), size = new Vector2(0.02f, 0.05f), colorA = nadirHot, colorB = nadirPale, gravity = 0.7f, shape = ParticleSystemShapeType.Cone, shapeTurn = new Vector3(-90f, 0f, 0f), angle = 38f, radius = 0.35f, stretch = true, lengthScale = 2f, velocityScale = 0.04f, fade = FxParticles.Alpha((0f, 1f), (0.6f, 0.8f), (1f, 0f)), maxSize = 0.06f, layer = Layers.enemy });
            return dust;
        }

        static GameObject WormEmergeVfx()
        {
            GameObject root = Burst("VermeIrrompe", 1f, 26, 6.2f, 0.17f, Swatch.BasaltDark, Swatch.NadirCrust, 1.5f, 46f, 0.4f);
            NadirSplinters(root.transform, 1, 12, new Vector2(2.5f, 7f), new Vector2(0.5f, 1f), new Vector2(0.8f, 1.6f), 0.3f, 1.4f);
            NadirSparks(root.transform, 34, new Vector2(2.5f, 9f), new Vector2(0.03f, 0.07f), 0.6f, 0.3f, 1.2f, nadirHot, nadirPale);
            Haze(root.transform, "Po", 11, 2.6f, new Vector2(0.4f, 0.8f), nadirDust, 0.62f, 0.45f, 0.04f);
            NadirRing(root.transform, "Onda", true, 0.5f, 3.6f, 0.32f, 0.6f, nadirHot);
            NadirFlash(root.transform, 7f, 3.4f, 0.24f, nadirHot);
            return SaveVfx(root, 1.8f);
        }

        static GameObject WormHolePrefab()
        {
            GameObject root = BuildKit.NewObject("VermeToca");
            GameObject body = NadirPiece(root.transform, "Toca", "verme_pecas", "toca", 0);
            var sprout = root.AddComponent<EnemySprout>();
            sprout.body = body.transform;
            sprout.rise = 0.01f;
            sprout.hold = 1.6f;
            sprout.fall = 1.3f;
            sprout.startVolume = 0f;
            return BuildKit.SavePrefab(root, vfxFolder + "/VermeToca.prefab");
        }

        static GameObject WormSpitVfx()
        {
            GameObject root = BuildKit.NewObject("VermeCospe");
            NadirGlare(root.transform, 1.5f, 0.12f, 0.9f, lumeTone);
            NadirSparks(root.transform, 20, new Vector2(3f, 10f), new Vector2(0.03f, 0.07f), 0.35f, 0.08f, 0.5f, lumeTone, nadirLight, ParticleSystemShapeType.Cone, 22f);
            NadirRing(root.transform, "Anel", false, 0.2f, 1.6f, 0.2f, 0.6f, lumeTone);
            NadirFlash(root.transform, 6f, 3f, 0.14f, lumeTone);
            return SaveVfx(root, 0.6f);
        }

        static GameObject WormBiteVfx()
        {
            GameObject root = Burst("VermeMorde", 0.8f, 14, 4.2f, 0.13f, Swatch.BasaltDark, Swatch.NadirCrust, 1.5f, 62f, 0.25f);
            Haze(root.transform, "Po", 6, 1.8f, new Vector2(0.3f, 0.55f), nadirDust, 0.55f, 0.3f);
            NadirSparks(root.transform, 12, new Vector2(2f, 6f), new Vector2(0.025f, 0.05f), 0.4f, 0.1f, 1.2f, nadirHot, nadirPale);
            return SaveVfx(root, 1.2f);
        }

        static GameObject WormTearVfx()
        {
            GameObject root = Burst("VermeArranca", 1.1f, 34, 7f, 0.22f, Swatch.BasaltDark, Swatch.NadirCrust, 1.5f, 40f, 0.45f);
            ParticleSystem.ShapeModule shape = root.GetComponent<ParticleSystem>().shape;
            shape.rotation = Vector3.zero;
            NadirSplinters(root.transform, 0, 9, new Vector2(2.5f, 7f), new Vector2(0.6f, 1.1f), new Vector2(1f, 1.9f), 0.3f, 1.4f, true, ParticleSystemShapeType.Cone, 44f);
            Haze(root.transform, "Po", 14, 3.4f, new Vector2(0.5f, 0.95f), nadirDust, 0.65f, 0.5f);
            NadirSparks(root.transform, 26, new Vector2(2f, 8f), new Vector2(0.03f, 0.07f), 0.6f, 0.3f, 1.2f, nadirHot, nadirPale);
            NadirFlash(root.transform, 7f, 3.4f, 0.24f, nadirHot);
            return SaveVfx(root, 1.8f);
        }

        static GameObject WormPopVfx()
        {
            GameObject root = BuildKit.NewObject("VermeApaga");
            NadirGlare(root.transform, 2.2f, 0.2f, 0.9f, lumeTone);
            NadirRing(root.transform, "Anel", false, 0.3f, 2.8f, 0.34f, 0.7f, lumeTone);
            NadirSparks(root.transform, 44, new Vector2(1.5f, 7f), new Vector2(0.03f, 0.08f), 1.1f, 0.15f, 0.7f, lumeTone, nadirLight);
            NadirFlash(root.transform, 8f, 4f, 0.4f, lumeTone);
            return SaveVfx(root, 1.4f);
        }

        static GameObject SeedPrefab()
        {
            GameObject land = Burst("SementeFinca", 0.5f, 6, 2.2f, 0.07f, Swatch.BasaltDark, Swatch.NadirCrust, 1.5f, 60f, 0.1f);
            NadirSparks(land.transform, 9, new Vector2(1f, 4f), new Vector2(0.02f, 0.05f), 0.35f, 0.06f, 1f, lumeTone, nadirLight);
            GameObject burst = BuildKit.NewObject("SementeEstoura");
            NadirGlare(burst.transform, 3f, 0.18f, 1f, lumeTone);
            NadirGlare(burst.transform, 1.3f, 0.12f, 1f, nadirLight);
            NadirRing(burst.transform, "Onda", true, 0.4f, 4f, 0.32f, 0.9f, lumeTone);
            NadirRing(burst.transform, "Casca", false, 0.4f, 3.2f, 0.22f, 0.16f, lumeTone);
            NadirSparks(burst.transform, 40, new Vector2(3f, 10f), new Vector2(0.03f, 0.08f), 0.55f, 0.15f, 0.8f, lumeTone, nadirLight);
            NadirSplinters(burst.transform, 2, 10, new Vector2(2f, 7f), new Vector2(0.5f, 0.9f), new Vector2(0.7f, 1.4f), 0.12f, 1.4f);
            NadirFlash(burst.transform, 9f, 5f, 0.3f, lumeTone);
            GameObject root = BuildKit.NewObject("SementeDeLume");
            GameObject body = NadirPiece(root.transform, "Corpo", "verme_pecas", "semente", 0, lumeGlow);
            var seed = root.AddComponent<EnemySeedVisual>();
            seed.body = body.transform;
            seed.shine = body.transform.GetChild(0).GetComponent<Renderer>();
            seed.trail = FxParticles.Add(root.transform, new FxSpec { name = "Rastro", kind = FxKind.Glow, material = AlienFx("FxSparkHot"), loop = true, ratePerMeter = 9f, limit = 140, life = new Vector2(0.2f, 0.5f), speed = new Vector2(0.1f, 0.6f), size = new Vector2(0.04f, 0.11f), colorA = lumeTone, colorB = nadirLight, radius = 0.08f, fade = FxParticles.Alpha((0f, 1f), (0.4f, 0.7f), (1f, 0f)), maxSize = 0.12f });
            seed.lamp = NadirLight(root.transform, Vector3.up * 0.15f, 4.5f, 1.5f, lumeTone);
            seed.landVfx = SaveVfx(land, 0.7f);
            seed.burstVfx = SaveVfx(burst, 1.6f);
            return BuildKit.SavePrefab(root, vfxFolder + "/SementeDeLume.prefab");
        }

        static GameObject LobPiece(string name, string part, GameObject splat, SfxId sound, float pitch, float dust)
        {
            GameObject root = BuildKit.NewObject(name);
            GameObject ball = NadirPiece(root.transform, "Bola", "capataz_pecas", part, 0);
            FxParticles.Add(root.transform, new FxSpec { name = "Rastro", kind = FxKind.Volume, material = HazeMaterial(), loop = true, play = true, ratePerMeter = 1.6f, limit = 40, life = new Vector2(0.4f, 0.9f), speed = new Vector2(0.1f, 0.4f), size = new Vector2(0.3f, 0.55f) * dust, colorA = nadirDust, colorB = Color.Lerp(nadirDust, Color.white, 0.2f), turn = new Vector2(0f, 360f), mirror = true, radius = 0.2f * dust, framePower = 0.74f, fade = FxParticles.Alpha((0f, 0f), (0.1f, 0.4f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.7f), (1f, 1.9f)) });
            var visual = root.AddComponent<EnemyLobVisual>();
            visual.ball = ball.transform;
            visual.splatPrefab = splat;
            visual.splatSound = sound;
            visual.splatPitch = pitch;
            return BuildKit.SavePrefab(root, vfxFolder + "/" + name + ".prefab");
        }

        static GameObject BallBreakVfx()
        {
            GameObject root = Burst("CapatazBolaQuebra", 1.2f, 34, 8.5f, 0.27f, Swatch.BasaltDark, Swatch.NadirCrust, 1.5f, 80f, 0.5f);
            NadirSplinters(root.transform, 0, 16, new Vector2(3f, 10f), new Vector2(0.8f, 1.5f), new Vector2(1f, 2.2f), 0.4f, 1.4f);
            NadirSplinters(root.transform, 2, 18, new Vector2(3f, 12f), new Vector2(0.7f, 1.3f), new Vector2(0.8f, 1.8f), 0.4f, 1.4f);
            DustRing(root.transform, nadirDust, 22, 7f);
            Haze(root.transform, "Po", 14, 4f, new Vector2(0.6f, 1.2f), nadirDust, 0.65f, 0.6f);
            NadirSparks(root.transform, 40, new Vector2(3f, 11f), new Vector2(0.03f, 0.08f), 0.6f, 0.4f, 1.2f, nadirHot, nadirPale);
            NadirRing(root.transform, "Onda", true, 0.8f, 5.4f, 0.34f, 0.75f, nadirHot);
            NadirFlash(root.transform, 10f, 5f, 0.3f, nadirHot);
            return SaveVfx(root, 2.4f);
        }

        static GameObject ForemanSlamVfx()
        {
            GameObject root = Burst("CapatazPancada", 1f, 26, 6.8f, 0.2f, Swatch.BasaltDark, Swatch.NadirCrust, 1.5f, 72f, 0.5f);
            DustRing(root.transform, nadirDust, 24, 6f);
            Haze(root.transform, "Po", 8, 2.6f, new Vector2(0.5f, 0.9f), nadirDust, 0.6f, 0.5f);
            NadirSparks(root.transform, 44, new Vector2(3f, 11f), new Vector2(0.03f, 0.08f), 0.6f, 0.25f, 1.5f, nadirSteel, nadirHot);
            NadirRing(root.transform, "Onda", true, 0.6f, 4.2f, 0.3f, 0.8f, nadirHot);
            NadirGlare(root.transform, 1.6f, 0.12f, 0.8f, nadirPale);
            NadirFlash(root.transform, 9f, 4.6f, 0.22f, nadirHot);
            return SaveVfx(root, 2f);
        }

        static GameObject ForemanLiftVfx()
        {
            GameObject root = Burst("CapatazArranca", 1f, 22, 4.6f, 0.2f, Swatch.BasaltDark, Swatch.NadirCrust, 1.4f, 58f, 0.6f);
            DustRing(root.transform, nadirDust, 16, 3.4f);
            Haze(root.transform, "Po", 9, 2f, new Vector2(0.5f, 0.9f), nadirDust, 0.6f, 0.6f);
            NadirSplinters(root.transform, 1, 9, new Vector2(1.5f, 5f), new Vector2(0.6f, 1.1f), new Vector2(0.8f, 1.5f), 0.4f, 1.4f);
            return SaveVfx(root, 1.8f);
        }

        static GameObject ForemanRoofVfx()
        {
            GameObject root = BuildKit.NewObject("CapatazTeto");
            ParticleSystem grit = BuildKit.AddBurstParticles(root, particle, 12, 0.9f, 1.6f, 0.08f);
            ConfigureBurst(grit, Swatch.BasaltDark, Swatch.NadirCrust, 1.6f, 30f, 0.35f);
            ParticleSystem.ShapeModule shape = grit.shape;
            shape.rotation = Vector3.zero;
            FxParticles.Add(root.transform, new FxSpec { name = "Poeira", kind = FxKind.Volume, material = HazeMaterial(), rate = 20f, duration = 0.7f, life = new Vector2(0.7f, 1.3f), speed = new Vector2(0.4f, 1.3f), size = new Vector2(0.22f, 0.45f), colorA = nadirDust, colorB = Color.Lerp(nadirDust, Color.white, 0.25f), turn = new Vector2(0f, 360f), mirror = true, shape = ParticleSystemShapeType.Cone, angle = 12f, radius = 0.35f, gravity = 0.12f, framePower = 0.74f, fade = FxParticles.Alpha((0f, 0f), (0.1f, 0.55f), (0.5f, 0.35f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.6f), (1f, 2.2f)) });
            return SaveVfx(root, 2f);
        }

        static GameObject ForemanRockVfx()
        {
            GameObject root = Burst("CapatazPedra", 0.9f, 18, 5.4f, 0.16f, Swatch.BasaltDark, Swatch.NadirCrust, 1.5f, 72f, 0.3f);
            NadirSplinters(root.transform, 1, 9, new Vector2(2f, 7f), new Vector2(0.6f, 1.1f), new Vector2(0.8f, 1.5f), 0.25f, 1.4f);
            Haze(root.transform, "Po", 7, 2.6f, new Vector2(0.4f, 0.75f), nadirDust, 0.6f, 0.35f);
            NadirSparks(root.transform, 18, new Vector2(2f, 7f), new Vector2(0.025f, 0.06f), 0.45f, 0.2f, 1.3f, nadirHot, nadirPale);
            NadirFlash(root.transform, 6f, 2.6f, 0.18f, nadirHot);
            return SaveVfx(root, 1.6f);
        }

        static GameObject ForemanSparkVfx()
        {
            GameObject root = BuildKit.NewObject("CapatazFaisca");
            NadirSparks(root.transform, 18, new Vector2(2f, 7f), new Vector2(0.02f, 0.05f), 0.45f, 0.05f, 1.5f, nadirSteel, nadirHot, ParticleSystemShapeType.Cone, 50f);
            NadirGlare(root.transform, 0.5f, 0.08f, 0.8f, nadirSteel);
            return SaveVfx(root, 0.7f);
        }

        static GameObject ForemanGlassVfx()
        {
            GameObject root = BuildKit.NewObject("CapatazLampiao");
            NadirGlare(root.transform, 3.4f, 0.22f, 1f, nadirHot);
            NadirGlare(root.transform, 1.6f, 0.14f, 1f, nadirPale);
            NadirRing(root.transform, "Anel", false, 0.3f, 3.6f, 0.34f, 0.8f, nadirHot);
            NadirSparks(root.transform, 60, new Vector2(3f, 11f), new Vector2(0.03f, 0.08f), 0.9f, 0.15f, 1.2f, nadirHot, nadirPale);
            NadirSplinters(root.transform, 2, 14, new Vector2(2f, 7f), new Vector2(0.4f, 0.8f), new Vector2(0.9f, 1.8f), 0.2f, 1.4f);
            FxParticles.Add(root.transform, new FxSpec { name = "Cacos", kind = FxKind.Chunk, material = AlienFx("FxChunk"), mesh = BuildKit.Load<Mesh>(AssetPaths.meshes + "/Fogo/Lasca.asset"), count = 26, life = new Vector2(1.2f, 2.4f), speed = new Vector2(1.5f, 6f), size = new Vector2(0.05f, 0.13f), colorA = new Color(0.8f, 0.86f, 0.86f, 0f), colorB = new Color(0.5f, 0.6f, 0.62f, 0f), gravity = 1.5f, spin = new Vector2(-620f, 620f), radius = 0.2f, collide = true, bounce = 0.3f, grow = FxParticles.Curve((0f, 1f), (0.8f, 1f), (1f, 0f)) });
            Haze(root.transform, "Fumaca", 6, 1.6f, new Vector2(0.3f, 0.55f), new Color(0.2f, 0.17f, 0.18f), 0.6f, 0.2f, 0.1f);
            NadirFlash(root.transform, 12f, 7f, 0.4f, nadirHot);
            return SaveVfx(root, 2.4f);
        }

        static GameObject ForemanFallVfx()
        {
            GameObject root = Burst("CapatazQueda", 1f, 16, 4.4f, 0.17f, Swatch.BasaltDark, Swatch.NadirCrust, 1.4f, 78f, 0.7f);
            DustRing(root.transform, nadirDust, 24, 5f);
            Haze(root.transform, "Po", 10, 2.4f, new Vector2(0.55f, 1f), nadirDust, 0.6f, 0.7f);
            return SaveVfx(root, 2f);
        }

        static ParticleSystem ForemanSmoke(Transform parent, Vector3 position, bool whistle)
        {
            ParticleSystem smoke = FxParticles.Add(parent, new FxSpec { name = whistle ? "VaporApito" : "Fumaca", kind = FxKind.Volume, material = HazeMaterial(), loop = !whistle, rate = whistle ? 90f : 9f, duration = whistle ? 0.62f : 1f, life = whistle ? new Vector2(0.35f, 0.7f) : new Vector2(1f, 1.9f), speed = whistle ? new Vector2(5f, 8f) : new Vector2(0.6f, 1.1f), size = whistle ? new Vector2(0.12f, 0.22f) : new Vector2(0.14f, 0.26f), colorA = whistle ? steamTone : new Color(0.17f, 0.15f, 0.16f), colorB = whistle ? Color.white : new Color(0.3f, 0.26f, 0.27f), turn = new Vector2(0f, 360f), spin = new Vector2(-30f, 30f), mirror = true, shape = ParticleSystemShapeType.Cone, shapeTurn = new Vector3(-90f, 0f, 0f), angle = whistle ? 7f : 10f, radius = 0.03f, framePower = 0.74f, fade = FxParticles.Alpha((0f, 0f), (0.08f, whistle ? 0.85f : 0.6f), (0.5f, 0.35f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.5f), (0.35f, 1.7f), (1f, 3.4f)), drag = 0.05f, dragSpeed = 0.6f, layer = Layers.enemy });
            smoke.transform.localPosition = position;
            return smoke;
        }

        static Mesh BeamCone(float angle)
        {
            const int sides = 28;
            float far = Mathf.Tan(angle * Mathf.Deg2Rad);
            var points = new Vector3[sides * 2 + 2];
            var normals = new Vector3[points.Length];
            var faces = new int[sides * 6];
            for (int i = 0; i <= sides; i++)
            {
                float turn = i * Mathf.PI * 2f / sides;
                var way = new Vector3(Mathf.Cos(turn), Mathf.Sin(turn), 0f);
                points[i * 2] = way * 0.012f;
                points[i * 2 + 1] = way * far + Vector3.forward;
                normals[i * 2] = normals[i * 2 + 1] = (way - Vector3.forward * far).normalized;
                if (i == sides) continue;
                int at = i * 6;
                faces[at] = i * 2;
                faces[at + 1] = i * 2 + 1;
                faces[at + 2] = i * 2 + 3;
                faces[at + 3] = i * 2;
                faces[at + 4] = i * 2 + 3;
                faces[at + 5] = i * 2 + 2;
            }
            var mesh = new Mesh { name = "Facho", vertices = points, normals = normals, triangles = faces };
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, nadirMeshes + "/Facho.asset");
        }
    }
}
