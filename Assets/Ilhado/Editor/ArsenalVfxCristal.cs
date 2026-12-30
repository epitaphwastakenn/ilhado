using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class ArsenalVfx
    {
        const string crystalLibraryPath = AssetPaths.root + "/Resources/" + CrystalLibrary.resourcePath + ".asset";

        public static void RunCristal()
        {
            BlenderModel shots = BlenderModel.Load("MAGIA/projeteis");
            var library = ScriptableObject.CreateInstance<CrystalLibrary>();
            library.name = CrystalLibrary.resourcePath;
            library.flashView = CrystalFlash(true);
            library.flashWorld = CrystalFlash(false);
            library.snapView = CrystalSnap(shots, true);
            library.snapWorld = CrystalSnap(shots, false);
            library.hit = ShardHit(shots, "CristalBate", 0.75f, true);
            library.beam = CrystalBeam();
            library.motes = CrystalMotes();
            BuildKit.EnsureParentFolder(crystalLibraryPath);
            BuildKit.SaveAsset(library, crystalLibraryPath);
        }

        static GameObject CrystalFlash(bool view)
        {
            int layer = view ? Layers.viewModel : 0;
            float s = view ? 1f : 3.8f;
            GameObject root = Burst(view ? "CristalDisparoOlho" : "CristalDisparoMundo", 0.7f, layer);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, world = false, count = 1, life = new Vector2(0.04f, 0.07f), size = new Vector2(0.17f, 0.23f) * s, turn = new Vector2(0f, 360f), radius = 0.001f, colorA = new Color(1f, 0.42f, 0.8f, 0.7f), colorB = new Color(1f, 0.85f, 0.97f, 0.65f), fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            for (int i = 0; i < 6; i++)
            {
                bool longRay = i % 2 == 0;
                Quaternion turn = Quaternion.Euler(0f, 0f, i * 60f) * Quaternion.Euler(-82f, 0f, 0f);
                FxParticles.Add(at, new FxSpec { name = "Ponta" + i, kind = FxKind.Glow, material = FireMaterials.spark, world = false, count = 1, life = new Vector2(0.05f, 0.075f), speed = new Vector2(1f, 1.2f) * (s * (longRay ? 1f : 0.55f)), size = new Vector2(0.016f, 0.02f) * s, shape = ParticleSystemShapeType.Cone, angle = 0.5f, radius = 0.0005f, shapeTurn = turn.eulerAngles, colorA = rose, colorB = rosePale, stretch = true, lengthScale = longRay ? 7f : 4.5f, velocityScale = 0.02f, fade = Fade((0f, 1f), (0.5f, 0.8f), (1f, 0f)), layer = layer });
            }
            Flat(FxParticles.Add(at, new FxSpec { name = "Onda", kind = FxKind.Glow, material = ring, world = false, count = 1, life = new Vector2(0.09f, 0.12f), size = new Vector2(0.1f, 0.13f) * s, radius = 0.001f, position = new Vector3(0f, 0f, 0.015f * s), colorA = new Color(1f, 0.5f, 0.85f, 0.45f), colorB = new Color(1f, 0.85f, 0.97f, 0.4f), grow = Curve((0f, 0.2f), (0.4f, 0.8f), (1f, 1f)), fade = Fade((0f, 1f), (0.4f, 0.6f), (1f, 0f)), layer = layer }));
            FxParticles.Add(at, new FxSpec { name = "Po", kind = FxKind.Glow, material = FireMaterials.ember, count = 5, life = new Vector2(0.2f, 0.5f), speed = new Vector2(0.4f, 1.6f) * s, size = new Vector2(0.003f, 0.007f) * s, shape = ParticleSystemShapeType.Cone, angle = 32f, radius = 0.012f * s, drag = 0.09f, dragSpeed = 0.2f, colorA = rose, colorB = rosePale, fade = Fade((0f, 1f), (0.5f, 0.8f), (1f, 0f)), layer = layer });
            WeaponVfx.FlashLight(at, 8f, 3.2f, new Color(1f, 0.5f, 0.86f, 1f), 0.08f);
            return SaveMagic(root);
        }

        static GameObject CrystalSnap(BlenderModel shots, bool view)
        {
            int layer = view ? Layers.viewModel : 0;
            float s = view ? 1f : 2.4f;
            GameObject root = Burst(view ? "CristalApagaOlho" : "CristalApagaMundo", 1.6f, layer);
            Transform at = root.transform;
            var back = new Vector3(0f, 0f, -0.05f);
            FxParticles.Add(at, new FxSpec { name = "Estalo", kind = FxKind.Glow, material = FireMaterials.flash, world = false, position = back, count = 1, life = new Vector2(0.1f, 0.14f), size = new Vector2(0.26f, 0.32f) * s, turn = new Vector2(0f, 360f), radius = 0.001f, colorA = new Color(1f, 0.6f, 0.9f, 0.8f), colorB = new Color(1f, 0.92f, 1f, 0.8f), fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            FxParticles.Add(at, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, position = back, count = 16, life = new Vector2(0.15f, 0.45f), speed = new Vector2(0.6f, 2.2f) * s, size = new Vector2(0.005f, 0.01f) * s, radius = 0.02f * s, gravity = 0.5f, colorA = rose, colorB = Color.white, stretch = true, lengthScale = 2.4f, velocityScale = 0.03f, fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            FxParticles.Add(at, new FxSpec { name = "Fumaca", kind = FxKind.Glow, material = FireMaterials.vapor, position = back, count = 7, life = new Vector2(0.6f, 1.2f), speed = new Vector2(0.03f, 0.12f) * s, size = new Vector2(0.04f, 0.07f) * s, turn = new Vector2(0f, 360f), radius = 0.02f * s, rise = new Vector2(0.06f, 0.16f), colorA = new Color(0.72f, 0.66f, 0.75f, 0.32f), colorB = new Color(0.55f, 0.55f, 0.62f, 0.26f), grow = Curve((0f, 0.5f), (1f, 2.2f)), fade = Fade((0f, 0.8f), (1f, 0f)), layer = layer });
            if (!view) Chips(at, PieceMesh(shots, "LascaRosa", "GeodoLasca"), roseGem, 4, new Vector2(0.8f, 2.2f), new Vector2(0.3f, 0.6f), new Vector2(0.5f, 1f), 70f, 0.02f);
            WeaponVfx.FlashLight(at, 6f, 2.6f, new Color(1f, 0.6f, 0.9f, 1f), 0.16f);
            return SaveMagic(root);
        }

        static Tracer CrystalBeam()
        {
            CombatLibrary combat = WeaponBuilder.LoadLibrary();
            GameObject root = Object.Instantiate(combat.tracer.gameObject);
            root.name = "CristalRaio";
            var tracer = root.GetComponent<Tracer>();
            tracer.width = 0.03f;
            tracer.coreWidth = 0.011f;
            tracer.minPixelWidth = 4.2f;
            tracer.coreMinPixel = 1.8f;
            tracer.steady = true;
            tracer.tailTravel = 0.12f;
            tracer.coreIntensity = 1.25f;
            return SaveMagic(root).GetComponent<Tracer>();
        }

        static ShotTrail CrystalMotes()
        {
            GameObject root = BuildKit.NewObject("CristalPontos");
            var trail = root.AddComponent<ShotTrail>();
            ParticleSystem dots = FxParticles.Add(root.transform, new FxSpec { name = "Pontos", kind = FxKind.Glow, material = FireMaterials.ember, limit = 500, life = new Vector2(0.12f, 0.42f), size = new Vector2(0.02f, 0.05f), radius = 0.001f, colorA = rose, colorB = rosePale, fade = Fade((0f, 1f), (0.4f, 0.8f), (1f, 0f)), grow = Curve((0f, 0.6f), (0.2f, 1f), (1f, 0.3f)) });
            trail.systems = new[] { dots };
            trail.density = new[] { 1.1f };
            trail.maxPerSegment = 36;
            trail.farthest = 34f;
            trail.nearest = 1.4f;
            trail.speed = new Vector2(0.02f, 0.3f);
            trail.spread = 0.03f;
            return SaveMagic(root).GetComponent<ShotTrail>();
        }

        public static void CrystalSparkle(CrystalGear gear, bool view, int layer)
        {
            float s = view ? 1f : 1.6f;
            gear.motes = FxParticles.Add(gear.transform, new FxSpec { name = "Poeira", kind = FxKind.Glow, material = FireMaterials.ember, position = new Vector3(0f, 0f, 0.06f), loop = true, play = true, world = false, rate = 7f, life = new Vector2(0.5f, 1.1f), speed = new Vector2(0.004f, 0.022f), size = new Vector2(0.0025f, 0.0055f) * s, radius = 0.028f, rise = new Vector2(0.005f, 0.03f), colorA = rose, colorB = rosePale, fade = Fade((0f, 0f), (0.25f, 1f), (0.7f, 0.8f), (1f, 0f)), layer = layer });
        }
    }
}
