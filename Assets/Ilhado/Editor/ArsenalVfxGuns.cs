using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class ArsenalVfx
    {
        static GearSet RailGear() => Gear("railgun", BuildRailGear);

        static GearSet FlamerGear() => Gear("lanca_chamas", BuildFlamerGear);

        static GearSet MinigunGear() => Gear("minigun", BuildMinigunGear);

        static HeavyGear BuildRailGear(bool view)
        {
            HeavyGear gear = GearRoot("TrilhosDoRailgun", view, new Vector3(0f, 0.06f, 0f), Quaternion.identity, out int layer);
            Transform root = gear.transform;
            float s = view ? 1f : 1.5f;
            gear.glowRange = new Vector2(0.75f, 2.3f);
            gear.glowThrob = 0.1f;
            gear.throbSpeed = 5f;
            gear.glowCooling = 2.4f;
            FxSpec Arc(string name, float rate, float z, float length, Vector2 size) => new FxSpec { name = name, kind = FxKind.Glow, material = FireMaterials.spark, loop = true, world = false, rate = rate, life = new Vector2(0.04f, 0.1f), speed = new Vector2(0.2f, 1.1f) * s, size = size * s, shape = ParticleSystemShapeType.Box, shapeScale = new Vector3(0.02f, 0.05f, length), position = new Vector3(0f, 0f, z), scatter = 1f, colorA = spark, colorB = Color.white, stretch = true, lengthScale = 5f, velocityScale = 0.04f, fade = Fade((0f, 1f), (1f, 0f)), layer = layer };
            ParticleSystem arcs = FxParticles.Add(root, Arc("Arcos", 130f, 0.6f, 0.62f, new Vector2(0.007f, 0.014f)));
            ParticleSystem gather = FxParticles.Add(root, new FxSpec { name = "Carga", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, world = false, rate = 40f, life = new Vector2(0.14f, 0.24f), speed = new Vector2(-0.5f, -0.3f) * s, size = new Vector2(0.008f, 0.016f) * s, radius = 0.09f * s, thickness = 0.1f, position = new Vector3(0f, 0f, 0.93f), colorA = spark, colorB = frost, fade = Fade((0f, 0f), (0.4f, 1f), (1f, 0.6f)), layer = layer });
            ParticleSystem halo = FxParticles.Add(root, new FxSpec { name = "Halo", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, world = false, rate = 18f, life = new Vector2(0.09f, 0.14f), size = new Vector2(0.07f, 0.12f) * s, radius = 0.004f, position = new Vector3(0f, 0f, 0.93f), colorA = new Color(0.2f, 0.7f, 1f, 0.5f), colorB = new Color(0.6f, 0.95f, 1f, 0.4f), fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            gear.working = new[] { arcs, gather, halo };
            gear.lamp = Lamp(root, layer, new Vector3(0f, 0.05f, 0.7f), new Color(0.35f, 0.82f, 1f, 1f), view ? 4.5f : 6f, 0.2f);
            gear.lampRange = new Vector2(0.14f, 3.4f);
            return SaveGear(gear);
        }

        static HeavyGear BuildFlamerGear(bool view)
        {
            HeavyGear gear = GearRoot("BicoDoLanca", view, new Vector3(0f, 0.056f, 0.768f), Quaternion.identity, out int layer);
            Transform root = gear.transform;
            Material close = view ? FireMaterials.closeFlame : FireMaterials.hearth;
            ParticleSystem pilot = FxParticles.Add(root, new FxSpec { name = "Piloto", kind = FxKind.Flame, material = close, loop = true, world = false, prewarm = true, rate = 9f, life = new Vector2(0.3f, 0.5f), size = new Vector2(0.03f, 0.044f), aspect = 1.4f, mirror = true, radius = 0.002f, position = new Vector3(0f, -0.034f, 0.012f), frameRate = 34f, startFrame = new Vector2(0f, 1f), fade = Fade((0f, 0f), (0.2f, 1f), (1f, 0f)), layer = layer });
            ParticleSystem ember = FxParticles.Add(root, new FxSpec { name = "PontaAcesa", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, world = false, prewarm = true, rate = 9f, life = new Vector2(0.12f, 0.2f), size = new Vector2(0.03f, 0.05f), radius = 0.001f, position = new Vector3(0f, -0.036f, 0.01f), colorA = new Color(1f, 0.5f, 0.12f, 0.6f), colorB = new Color(1f, 0.72f, 0.3f, 0.5f), fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            gear.resting = new[] { pilot, ember };
            float s = view ? 1f : 1.7f;
            ParticleSystem mouth = FxParticles.Add(root, new FxSpec { name = "Boca", kind = FxKind.Flame, material = close, loop = true, world = false, rate = 90f, limit = 60, life = new Vector2(0.13f, 0.22f), speed = new Vector2(5f, 9f), size = new Vector2(0.16f, 0.3f), aspect = 0.8f, mirror = true, turn = new Vector2(0f, 360f), shape = ParticleSystemShapeType.Cone, angle = 7f, radius = 0.014f, frameRate = 40f, startFrame = new Vector2(0f, 1f), fade = Fade((0f, 0.5f), (0.2f, 1f), (1f, 0f)), grow = Curve((0f, 0.35f), (1f, 1.7f)), layer = layer });
            ParticleSystem glare = FxParticles.Add(root, new FxSpec { name = "Brilho", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, world = false, rate = 26f, life = new Vector2(0.05f, 0.09f), size = new Vector2(0.1f, 0.15f) * s, radius = 0.004f, position = new Vector3(0f, 0f, 0.04f), colorA = new Color(1f, 0.42f, 0.08f, 0.36f), colorB = new Color(1f, 0.66f, 0.24f, 0.3f), fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            gear.burning = new[] { mouth, glare };
            gear.lamp = Lamp(root, layer, new Vector3(0f, 0.02f, 0.06f), blaze, view ? 3f : 4f, 0.4f);
            gear.lampRange = new Vector2(0.35f, 1.6f);
            gear.glowThrob = 0.3f;
            gear.throbSpeed = 11f;
            gear.voice = Voice(root, layer, SfxId.FlamerLoop, 1f, view);
            return SaveGear(gear);
        }

        static HeavyGear BuildMinigunGear(bool view)
        {
            BlenderModel model = BlenderModel.Load("ARSENAL/minigun");
            BlenderPart barrels = model.Part("Canos");
            HeavyGear gear = GearRoot("CanosDaMinigun", view, barrels.pivot, Quaternion.identity, out int layer);
            Transform root = gear.transform;
            Renderer cluster = Solid(root, "Canos", PieceMesh(model, "Canos", "minigun_canos"), BarrelMaterial(), view, layer);
            gear.spinners = new[] { cluster.transform };
            gear.spinSpeed = 1650f;
            gear.spinDrag = 1.5f;
            gear.glows = new[] { cluster };
            gear.glowColor = new Color(3.4f, 0.62f, 0.07f, 1f);
            gear.glowRange = new Vector2(0f, 1f);
            gear.glowThrob = 0.04f;
            gear.glowWarming = 0.1f;
            gear.glowCooling = 0.2f;
            gear.glowLiveOnly = true;
            float s = view ? 1f : 1.6f;
            var mouth = new Vector3(0f, 0f, 0.655f);
            ParticleSystem star = FxParticles.Add(root, new FxSpec { name = "Labareda", kind = FxKind.Glow, material = FireMaterials.flash, loop = true, world = false, rate = 42f, life = new Vector2(0.025f, 0.045f), size = new Vector2(0.17f, 0.3f) * s, turn = new Vector2(0f, 360f), radius = 0.02f, position = mouth, colorA = new Color(1f, 0.55f, 0.16f, 0.8f), colorB = new Color(1f, 0.82f, 0.45f, 0.75f), fade = Fade((0f, 1f), (1f, 0.2f)), layer = layer });
            ParticleSystem prongs = FxParticles.Add(root, new FxSpec { name = "Pontas", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, world = false, rate = 90f, life = new Vector2(0.03f, 0.055f), speed = new Vector2(1.6f, 3.4f) * s, size = new Vector2(0.026f, 0.05f) * s, shape = ParticleSystemShapeType.Cone, angle = 15f, radius = 0.036f, position = mouth, colorA = new Color(1f, 0.5f, 0.12f, 0.9f), colorB = new Color(1f, 0.8f, 0.4f, 0.9f), stretch = true, lengthScale = 2.4f, velocityScale = 0.03f, fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            gear.burning = new[] { star, prongs, FxParticles.Add(root, new FxSpec { name = "FumacaDosCanos", kind = FxKind.Glow, material = FireMaterials.vapor, loop = true, rate = 14f, life = new Vector2(0.5f, 1.1f), speed = new Vector2(0.05f, 0.3f), size = new Vector2(0.045f, 0.08f) * s, turn = new Vector2(0f, 360f), radius = 0.04f, position = new Vector3(0f, 0.03f, 0.6f), rise = new Vector2(0.12f, 0.4f), colorA = new Color(0.5f, 0.5f, 0.52f, 0.22f), colorB = new Color(0.7f, 0.7f, 0.72f, 0.16f), grow = Curve((0f, 0.5f), (1f, 2.6f)), fade = Fade((0f, 0f), (0.2f, 1f), (1f, 0f)), layer = layer }) };
            gear.hum = Voice(root, layer, SfxId.MinigunSpinLoop, 0f, view);
            gear.humVolume = new Vector2(0f, 1f);
            gear.humPitch = new Vector2(0.45f, 1f);
            return SaveGear(gear);
        }

        static FlameStream Stream()
        {
            GameObject root = BuildKit.NewObject("JatoDeFogo");
            var stream = root.AddComponent<FlameStream>();
            Transform at = root.transform;
            stream.flow = new[]
            {
                Spread(FxParticles.Add(at, new FxSpec { name = "Jato", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, rate = 200f, limit = 300, life = new Vector2(0.2f, 0.4f), speed = new Vector2(13f, 22f), size = new Vector2(0.14f, 0.26f), shape = ParticleSystemShapeType.ConeVolume, angle = 1.6f, radius = 0.012f, colorA = new Color(1f, 0.42f, 0.08f, 0.5f), colorB = new Color(1f, 0.72f, 0.28f, 0.55f), stretch = true, lengthScale = 2f, velocityScale = 0.02f, grow = Curve((0f, 0.3f), (0.4f, 1f), (1f, 2.2f)), fade = Fade((0f, 0.9f), (0.5f, 0.5f), (1f, 0f)), collide = true, bounce = 0.05f }), 0.8f, 0.3f),
                Spread(FxParticles.Add(at, new FxSpec { name = "Linguas", kind = FxKind.Flame, material = FireMaterials.wall, loop = true, rate = 96f, limit = 200, life = new Vector2(0.34f, 0.66f), speed = new Vector2(10f, 18f), size = new Vector2(0.8f, 1.35f), aspect = 0.8f, turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-120f, 120f), shape = ParticleSystemShapeType.ConeVolume, angle = 4f, radius = 0.02f, frameRate = 40f, startFrame = new Vector2(0f, 1f), rise = new Vector2(0f, 0.8f), grow = Curve((0f, 0.3f), (0.25f, 0.75f), (1f, 2.1f)), fade = Fade((0f, 0f), (0.07f, 1f), (0.65f, 0.9f), (1f, 0f)), glow = Curve((0f, 1.5f), (0.5f, 1.1f), (1f, 0.5f)), erode = Curve((0f, 0f), (0.6f, 0.03f), (1f, 0.4f)), collide = true, bounce = 0.05f }), 0.82f, 0.12f),
                Spread(FxParticles.Add(at, new FxSpec { name = "Bolas", kind = FxKind.Volume, material = FireMaterials.blast, loop = true, rate = 74f, limit = 200, life = new Vector2(0.5f, 0.95f), speed = new Vector2(9f, 17f), size = new Vector2(0.75f, 1.25f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-70f, 70f), shape = ParticleSystemShapeType.ConeVolume, angle = 4.6f, radius = 0.02f, startFrame = new Vector2(0.02f, 0.1f), frameSpan = 0.62f, framePower = 0.8f, rise = new Vector2(0.1f, 1.4f), drag = 0.05f, dragSpeed = 5f, grow = Curve((0f, 0.26f), (0.3f, 0.8f), (1f, 2.5f)), fade = Fade((0f, 0f), (0.1f, 0.75f), (0.6f, 0.75f), (1f, 0f)), glow = Curve((0f, 1.3f), (0.45f, 1.1f), (1f, 0.15f)), collide = true, bounce = 0.05f }), 0.82f, 0.1f),
                Spread(FxParticles.Add(at, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.smoke, loop = true, rate = 10f, life = new Vector2(1.1f, 2f), speed = new Vector2(8f, 12f), size = new Vector2(0.8f, 1.3f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-24f, 24f), shape = ParticleSystemShapeType.Cone, angle = 5f, radius = 0.05f, rise = new Vector2(0.6f, 1.6f), drag = 0.08f, dragSpeed = 1.6f, colorA = new Color(0.2f, 0.19f, 0.18f, 1f), colorB = new Color(0.32f, 0.31f, 0.3f, 1f), framePower = 0.9f, grow = Curve((0f, 0.3f), (1f, 2.4f)), fade = Fade((0f, 0f), (0.3f, 0f), (0.5f, 0.42f), (1f, 0f)), fireLight = 1.6f, fudge = 3f, collide = true, bounce = 0.05f }), 0.7f, 0f),
                FxParticles.Add(at, new FxSpec { name = "Fagulhas", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, rate = 42f, life = new Vector2(0.5f, 1.4f), speed = new Vector2(7f, 15f), size = new Vector2(0.018f, 0.042f), shape = ParticleSystemShapeType.Cone, angle = 8f, radius = 0.02f, gravity = 0.5f, noise = 1.4f, noiseScale = 0.8f, drag = 0.06f, dragSpeed = 2f, colorA = new Color(1f, 0.42f, 0.08f, 1f), colorB = new Color(1f, 0.75f, 0.3f, 1f), fade = Fade((0f, 1f), (0.6f, 0.9f), (1f, 0f)), collide = true, bounce = 0.3f, maxSize = 0.03f }),
                FxParticles.Add(at, new FxSpec { name = "Calor", kind = FxKind.Glow, material = FireMaterials.haze, loop = true, rate = 9f, life = new Vector2(0.5f, 0.8f), speed = new Vector2(6f, 10f), size = new Vector2(0.8f, 1.4f), shape = ParticleSystemShapeType.Cone, angle = 5f, radius = 0.05f, rise = new Vector2(0.5f, 1.3f), grow = Curve((0f, 0.4f), (1f, 2f)), fade = Fade((0f, 0f), (0.3f, 0.7f), (1f, 0f)) })
            };
            stream.mouthLamp = Lamp(at, 0, new Vector3(0f, 0.1f, 0.7f), blaze, 6f, 0f);
            stream.bodyLamp = Lamp(at, 0, new Vector3(0f, 0.3f, 4f), blaze, 13f, 0f);
            return Save(root).GetComponent<FlameStream>();
        }

        static RailTrail Trail(Mesh ribbon)
        {
            GameObject root = BuildKit.NewObject("RastroDoTrilho");
            var trail = root.AddComponent<RailTrail>();
            Material shaft = Ribbon("TrilhoCorpo", new Color(9f, 11f, 12f, 1f), new Color(0.7f, 4.2f, 8f, 1f), new Color(0.06f, 0.6f, 1.7f, 1f), m =>
            {
                m.SetFloat("_Width", 0.36f);
                m.SetFloat("_Open", 5f);
                m.SetFloat("_Slim", 0.16f);
                m.SetFloat("_Pixels", 6f);
                m.SetFloat("_Flow", 60f);
                m.SetFloat("_Shade", 0.35f);
            });
            trail.core = RibbonOn(root.transform, "Agulha", ribbon, shaft);
            trail.spirals = new Renderer[2];
            for (int i = 0; i < 2; i++)
            {
                int index = i;
                Material spiral = Ribbon("TrilhoEspiral" + i, new Color(2.6f, 4.4f, 5.4f, 1f), new Color(0.35f, 2.2f, 4.6f, 1f), new Color(0.05f, 0.4f, 1.1f, 1f), m =>
                {
                    m.SetFloat("_Width", 0.05f);
                    m.SetFloat("_Open", 4f);
                    m.SetFloat("_Slim", 0.3f);
                    m.SetFloat("_Pixels", 1.8f);
                    m.SetFloat("_Swirl", 0.1f);
                    m.SetFloat("_Twist", index == 0 ? 0.5f : -0.5f);
                    m.SetFloat("_Turn", index == 0 ? 0.35f : -0.35f);
                    m.SetFloat("_Phase", index * Mathf.PI);
                    m.SetFloat("_Reach", 48f);
                    m.SetFloat("_Shade", 0.2f);
                });
                trail.spirals[i] = RibbonOn(root.transform, "Espiral" + i, ribbon, spiral);
            }
            trail.rings = Flat(FxParticles.Add(root.transform, new FxSpec { name = "Aneis", kind = FxKind.Glow, material = ring, limit = 60, life = new Vector2(0.3f, 0.5f), size = new Vector2(0.6f, 0.8f), colorA = new Color(0.4f, 0.88f, 1f, 0.7f), colorB = new Color(0.8f, 0.97f, 1f, 0.55f), grow = Curve((0f, 0.2f), (0.35f, 0.8f), (1f, 1.25f)), fade = Fade((0f, 1f), (0.4f, 0.6f), (1f, 0f)) }));
            ParticleSystem.MainModule turning = trail.rings.main;
            turning.startRotation3D = true;
            trail.vapor = FxParticles.Add(root.transform, new FxSpec { name = "Vapor", kind = FxKind.Glow, material = FireMaterials.vapor, limit = 120, life = new Vector2(0.5f, 1.3f), size = new Vector2(0.08f, 0.2f), turn = new Vector2(0f, 360f), colorA = new Color(0.5f, 0.85f, 1f, 0.5f), colorB = new Color(0.85f, 0.97f, 1f, 0.3f), rise = new Vector2(0f, 0.2f), grow = Curve((0f, 0.5f), (1f, 2.2f)), fade = Fade((0f, 0.9f), (0.3f, 0.6f), (1f, 0f)) });
            return Save(root).GetComponent<RailTrail>();
        }

        static GameObject RailHit(string name, float s)
        {
            GameObject root = Burst(name, 1.5f, 0);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, count = 2, life = new Vector2(0.09f, 0.16f), size = new Vector2(1.5f, 2.2f) * s, turn = new Vector2(0f, 360f), radius = 0.01f, position = new Vector3(0f, 0f, 0.1f), colorA = new Color(0.4f, 0.85f, 1f, 0.8f), colorB = new Color(0.9f, 1f, 1f, 0.7f), fade = Fade((0f, 1f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, count = Mathf.RoundToInt(44 * s), life = new Vector2(0.25f, 0.8f), speed = new Vector2(4f, 17f) * Mathf.Sqrt(s), size = new Vector2(0.024f, 0.055f), shape = ParticleSystemShapeType.Cone, angle = 58f, radius = 0.05f, gravity = 1.4f, colorA = spark, colorB = Color.white, stretch = true, lengthScale = 2.6f, velocityScale = 0.035f, fade = Fade((0f, 1f), (0.6f, 0.9f), (1f, 0f)), collide = true, bounce = 0.4f, maxSize = 0.09f });
            Flat(FxParticles.Add(at, new FxSpec { name = "Onda", kind = FxKind.Glow, material = ring, count = 2, waves = 1, life = new Vector2(0.24f, 0.34f), size = new Vector2(2.2f, 3.2f) * s, world = false, radius = 0.001f, position = new Vector3(0f, 0f, 0.04f), colorA = new Color(0.35f, 0.82f, 1f, 0.8f), colorB = new Color(0.8f, 0.97f, 1f, 0.6f), grow = Curve((0f, 0.06f), (0.4f, 0.74f), (1f, 1f)), fade = Fade((0f, 1f), (0.4f, 0.6f), (1f, 0f)) }));
            FxParticles.Add(at, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.smoke, count = Mathf.RoundToInt(5 * s), life = new Vector2(0.7f, 1.4f), speed = new Vector2(0.6f, 2.4f), size = new Vector2(0.5f, 0.9f) * s, turn = new Vector2(0f, 360f), mirror = true, shape = ParticleSystemShapeType.Cone, angle = 40f, radius = 0.08f, rise = new Vector2(0.2f, 0.8f), colorA = new Color(0.4f, 0.44f, 0.48f, 1f), colorB = new Color(0.6f, 0.64f, 0.68f, 1f), fade = Fade((0f, 0f), (0.1f, 0.6f), (1f, 0f)), grow = Curve((0f, 0.4f), (1f, 2f)), fudge = 2f });
            WeaponVfx.FlashLight(at, 9f * s + 2f, 7f * s, new Color(0.4f, 0.86f, 1f, 1f), 0.22f);
            return Save(root);
        }

        static GameObject RailFlash(bool view)
        {
            int layer = view ? Layers.viewModel : 0;
            float s = view ? 1f : 4.4f;
            GameObject root = Burst(view ? "TrilhoDisparoOlho" : "TrilhoDisparoMundo", 1f, layer);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, world = false, count = 2, life = new Vector2(0.06f, 0.11f), size = new Vector2(0.22f, 0.32f) * s, turn = new Vector2(0f, 360f), radius = 0.001f, colorA = new Color(0.4f, 0.85f, 1f, 0.85f), colorB = new Color(0.92f, 1f, 1f, 0.8f), fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            FxParticles.Add(at, new FxSpec { name = "Jatos", kind = FxKind.Glow, material = FireMaterials.spark, world = false, count = 22, life = new Vector2(0.07f, 0.2f), speed = new Vector2(1.2f, 4.2f) * s, size = new Vector2(0.007f, 0.014f) * s, shape = ParticleSystemShapeType.Cone, angle = 26f, radius = 0.02f * s, colorA = spark, colorB = Color.white, stretch = true, lengthScale = 4f, velocityScale = 0.035f, fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            Flat(FxParticles.Add(at, new FxSpec { name = "Onda", kind = FxKind.Glow, material = ring, world = false, count = 1, life = new Vector2(0.2f, 0.22f), size = new Vector2(0.27f, 0.32f) * s, radius = 0.001f, position = new Vector3(0f, 0f, 0.03f), colorA = new Color(0.4f, 0.88f, 1f, 0.6f), colorB = new Color(0.8f, 0.97f, 1f, 0.5f), grow = Curve((0f, 0.1f), (0.4f, 0.75f), (1f, 1f)), fade = Fade((0f, 1f), (0.4f, 0.6f), (1f, 0f)), layer = layer }));
            FxParticles.Add(at, new FxSpec { name = "Vapor", kind = FxKind.Glow, material = FireMaterials.vapor, count = 12, life = new Vector2(0.4f, 0.9f), speed = new Vector2(0.1f, 0.6f) * s, size = new Vector2(0.03f, 0.06f) * s, turn = new Vector2(0f, 360f), radius = 0.03f * s, position = new Vector3(0f, 0f, -0.1f * s), colorA = new Color(0.6f, 0.9f, 1f, 0.35f), colorB = new Color(0.9f, 1f, 1f, 0.25f), rise = new Vector2(0.05f, 0.2f), grow = Curve((0f, 0.5f), (1f, 2.8f)), fade = Fade((0f, 0.8f), (1f, 0f)), layer = layer });
            WeaponVfx.FlashLight(at, 12f, 5.5f, new Color(0.45f, 0.88f, 1f, 1f), 0.16f);
            return Save(root);
        }

        static PlasmaBolt Rocket()
        {
            BlenderModel model = BlenderModel.Load("ARSENAL/municao");
            GameObject root = BuildKit.NewObject("FogueteEmVoo");
            var bolt = root.AddComponent<PlasmaBolt>();
            bolt.core = BuildKit.NewObject("Eixo", root.transform).transform;
            GameObject body = BuildKit.NewObject("Corpo", bolt.core);
            BuildKit.AddMesh(body, PieceMesh(model, "Foguete", "foguete_voo"), BuildKit.Load<Material>(AssetPaths.paletteLitMaterial), true);
            body.transform.localScale = Vector3.one * 1.15f;
            bolt.throb = 0f;
            bolt.spin = 260f;
            Vector3 tail = new Vector3(0f, 0f, -0.2f);
            ParticleSystem flame = FxParticles.Add(root.transform, new FxSpec { name = "Chama", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, world = false, rate = 120f, life = new Vector2(0.05f, 0.1f), speed = new Vector2(4f, 8f), size = new Vector2(0.1f, 0.19f), shape = ParticleSystemShapeType.Cone, angle = 4f, radius = 0.006f, shapeTurn = new Vector3(0f, 180f, 0f), position = tail, colorA = new Color(1f, 0.55f, 0.14f, 0.9f), colorB = new Color(1f, 0.85f, 0.45f, 0.9f), grow = Curve((0f, 1f), (1f, 0.2f)), fade = Fade((0f, 1f), (1f, 0f)) });
            ParticleSystem flare = FxParticles.Add(root.transform, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, loop = true, world = false, rate = 32f, life = new Vector2(0.04f, 0.06f), size = new Vector2(0.5f, 0.8f), turn = new Vector2(0f, 360f), radius = 0.002f, position = tail, colorA = new Color(1f, 0.55f, 0.18f, 0.7f), colorB = new Color(1f, 0.8f, 0.4f, 0.6f), fade = Fade((0f, 1f), (1f, 0f)) });
            bolt.systems = new[] { flame, flare };
            bolt.glow = Lamp(root.transform, 0, new Vector3(0f, 0f, -0.35f), blaze, 9f, 4f);
            bolt.glowIntensity = 4f;
            var wake = root.AddComponent<RocketWake>();
            wake.nozzle = BuildKit.NewObject("Bocal", root.transform).transform;
            wake.nozzle.localPosition = new Vector3(0f, 0f, -0.3f);
            wake.smoke = RocketSmoke();
            wake.voice = Voice(root.transform, 0, SfxId.RocketFly, 1f, false);
            return Save(root).GetComponent<PlasmaBolt>();
        }

        static GameObject RocketSmoke()
        {
            GameObject root = BuildKit.NewObject("RastroDeFoguete");
            FxParticles.Add(root.transform, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.smoke, loop = true, limit = 900, ratePerMeter = 9f, life = new Vector2(1.1f, 2.4f), speed = new Vector2(0.1f, 0.6f), size = new Vector2(0.36f, 0.62f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-30f, 30f), radius = 0.03f, rise = new Vector2(0.05f, 0.4f), colorA = new Color(0.6f, 0.58f, 0.56f, 1f), colorB = new Color(0.78f, 0.77f, 0.75f, 1f), framePower = 0.9f, noise = 0.18f, noiseScale = 0.5f, grow = Curve((0f, 0.75f), (0.25f, 1.25f), (1f, 2.5f)), fade = Fade((0f, 0.85f), (0.3f, 0.5f), (1f, 0f)), fireLight = 1.4f, fudge = 2f });
            FxParticles.Add(root.transform, new FxSpec { name = "Rescaldo", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, limit = 160, ratePerMeter = 9f, life = new Vector2(0.1f, 0.26f), speed = new Vector2(0.1f, 0.8f), size = new Vector2(0.16f, 0.3f), radius = 0.02f, colorA = new Color(1f, 0.4f, 0.08f, 0.7f), colorB = new Color(1f, 0.7f, 0.25f, 0.6f), grow = Curve((0f, 1f), (1f, 0.2f)), fade = Fade((0f, 1f), (1f, 0f)) });
            return Save(root);
        }

        static GameObject RocketFlash(bool view)
        {
            int layer = view ? Layers.viewModel : 0;
            float s = view ? 1f : 4.4f;
            GameObject root = Burst(view ? "FogueteDisparoOlho" : "FogueteDisparoMundo", 1.6f, layer);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, world = false, count = 1, life = new Vector2(0.06f, 0.09f), size = new Vector2(0.24f, 0.32f) * s, turn = new Vector2(0f, 360f), radius = 0.001f, colorA = new Color(1f, 0.6f, 0.2f, 0.85f), colorB = new Color(1f, 0.85f, 0.5f, 0.8f), fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            FxParticles.Add(at, new FxSpec { name = "Fumaca", kind = FxKind.Glow, material = FireMaterials.vapor, count = 16, life = new Vector2(0.4f, 1.1f), speed = new Vector2(0.2f, 1.1f) * s, size = new Vector2(0.05f, 0.1f) * s, turn = new Vector2(0f, 360f), shape = ParticleSystemShapeType.Cone, angle = 34f, radius = 0.03f * s, colorA = new Color(0.62f, 0.6f, 0.58f, 0.6f), colorB = new Color(0.85f, 0.84f, 0.82f, 0.5f), rise = new Vector2(0.04f, 0.2f), drag = 0.1f, dragSpeed = 0.1f * s, grow = Curve((0f, 0.5f), (1f, 2.8f)), fade = Fade((0f, 0.9f), (0.3f, 0.6f), (1f, 0f)), layer = layer });
            FxParticles.Add(at, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, count = 14, life = new Vector2(0.1f, 0.3f), speed = new Vector2(1f, 3.4f) * s, size = new Vector2(0.006f, 0.011f) * s, shape = ParticleSystemShapeType.Cone, angle = 32f, radius = 0.02f * s, gravity = 0.4f, colorA = new Color(1f, 0.5f, 0.12f, 1f), colorB = new Color(1f, 0.85f, 0.5f, 1f), stretch = true, lengthScale = 3f, velocityScale = 0.03f, fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            WeaponVfx.FlashLight(at, 9f, 4f, blaze, 0.12f);
            return Save(root);
        }

        static GameObject Backblast()
        {
            GameObject root = Burst("SoproTraseiro", 3.2f, 0);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Chama", kind = FxKind.Volume, material = FireMaterials.blast, count = 5, life = new Vector2(0.22f, 0.4f), speed = new Vector2(5f, 10f), size = new Vector2(0.4f, 0.75f), turn = new Vector2(0f, 360f), mirror = true, shape = ParticleSystemShapeType.Cone, angle = 11f, radius = 0.04f, startFrame = new Vector2(0.02f, 0.1f), frameSpan = 0.6f, grow = Curve((0f, 0.3f), (1f, 1.8f)), fade = Fade((0f, 0.9f), (0.5f, 0.7f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.smoke, count = 16, life = new Vector2(1.1f, 2.6f), speed = new Vector2(3f, 11f), size = new Vector2(0.5f, 0.95f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-26f, 26f), shape = ParticleSystemShapeType.Cone, angle = 17f, radius = 0.06f, drag = 0.14f, dragSpeed = 0.5f, rise = new Vector2(0.05f, 0.5f), colorA = new Color(0.55f, 0.53f, 0.5f, 1f), colorB = new Color(0.74f, 0.72f, 0.69f, 1f), framePower = 0.9f, grow = Curve((0f, 0.4f), (0.3f, 1.2f), (1f, 2.8f)), fade = Fade((0f, 0.8f), (0.25f, 0.55f), (1f, 0f)), fudge = 2f });
            WeaponVfx.FlashLight(at, 8f, 4f, blaze, 0.14f);
            return Save(root);
        }
    }
}
