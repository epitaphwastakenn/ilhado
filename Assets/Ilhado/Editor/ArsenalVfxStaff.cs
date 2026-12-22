using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class ArsenalVfx
    {
        static GearSet StaffGear() => Gear("cajado_julgamento", BuildStaffGear);

        static HeavyGear BuildStaffGear(bool view)
        {
            BlenderModel model = BlenderModel.Load("ARSENAL/cajado");
            Quaternion tilt = Quaternion.Euler(-WeaponBuilder.staffTilt, 0f, 0f);
            HeavyGear gear = GearRoot("PedraDoCajado", view, tilt * model.Part("Pedra").pivot, tilt, out int layer);
            Transform root = gear.transform;
            Transform heart = BuildKit.NewObject("Coracao", root, layer).transform;
            Renderer stone = Solid(heart, "Pedra", PieceMesh(model, "Pedra", "cajado_pedra"), gem, view, layer);
            Renderer shards = Solid(heart, "Lascas", PieceMesh(model, "Lascas", "cajado_lascas"), gem, view, layer);
            gear.spinners = new[] { shards.transform, stone.transform };
            gear.spinSpeed = 620f;
            gear.spinRest = 0.06f;
            gear.spinDrag = 1.6f;
            gear.bob = heart;
            gear.bobHeight = 0.0055f;
            gear.glows = new[] { stone, shards };
            gear.glowProperty = "_Power";
            gear.glowNumber = true;
            gear.glowRange = new Vector2(1f, 1.45f);
            gear.glowThrob = 0.34f;
            gear.throbSpeed = 2.3f;
            float s = view ? 1f : 1.2f;
            ParticleSystem halo = FxParticles.Add(root, new FxSpec { name = "Halo", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, world = false, prewarm = true, rate = 7f, life = new Vector2(0.7f, 1f), size = new Vector2(0.25f, 0.34f) * s, radius = 0.004f, colorA = new Color(0.34f, 0.07f, 0.72f, 0.22f), colorB = new Color(0.5f, 0.1f, 0.85f, 0.16f), fade = Fade((0f, 0f), (0.35f, 1f), (1f, 0f)), layer = layer });
            ParticleSystem motes = FxParticles.Add(root, new FxSpec { name = "Poeira", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, world = !view, prewarm = true, rate = 16f, life = new Vector2(0.7f, 1.6f), speed = new Vector2(0.01f, 0.05f), size = new Vector2(0.006f, 0.014f) * s, radius = 0.1f * s, thickness = 0.4f, colorA = violet, colorB = orchid, rise = new Vector2(0.03f, 0.12f), noise = 0.09f, noiseScale = 3f, noiseSpeed = 0.8f, fade = Fade((0f, 0f), (0.2f, 1f), (0.6f, 0.7f), (1f, 0f)), layer = layer });
            ParticleSystem gloom = FxParticles.Add(root, new FxSpec { name = "Sombra", kind = FxKind.Glow, material = FireMaterials.vapor, loop = true, world = false, prewarm = true, rate = 9f, life = new Vector2(0.8f, 1.5f), speed = new Vector2(0.01f, 0.04f), size = new Vector2(0.07f, 0.13f) * s, turn = new Vector2(0f, 360f), radius = 0.07f * s, colorA = new Color(0.05f, 0f, 0.12f, 0.4f), colorB = new Color(0.02f, 0f, 0.05f, 0.5f), rise = new Vector2(0.05f, 0.15f), grow = Curve((0f, 0.5f), (1f, 1.6f)), fade = Fade((0f, 0f), (0.3f, 0.8f), (1f, 0f)), fudge = 4f, layer = layer });
            gear.resting = new[] { halo, motes, gloom };
            ParticleSystem gather = FxParticles.Add(root, new FxSpec { name = "Suga", kind = FxKind.Glow, material = FireMaterials.spark, loop = true, world = false, rate = 90f, life = new Vector2(0.16f, 0.28f), speed = new Vector2(-1.1f, -0.7f) * s, size = new Vector2(0.007f, 0.013f) * s, radius = 0.24f * s, thickness = 0.12f, colorA = violet, colorB = orchid, stretch = true, lengthScale = 3.4f, velocityScale = 0.05f, fade = Fade((0f, 0f), (0.3f, 1f), (1f, 0.9f)), layer = layer });
            gear.working = new[] { gather };
            ParticleSystem flare = FxParticles.Add(root, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, loop = true, world = false, rate = 30f, life = new Vector2(0.05f, 0.09f), size = new Vector2(0.24f, 0.4f) * s, turn = new Vector2(0f, 360f), radius = 0.002f, colorA = new Color(0.6f, 0.16f, 1f, 0.5f), colorB = new Color(0.8f, 0.4f, 1f, 0.4f), fade = Fade((0f, 1f), (1f, 0f)), fudge = -4f, layer = layer });
            ParticleSystem bolts = FxParticles.Add(root, new FxSpec { name = "Raios", kind = FxKind.Glow, material = FireMaterials.spark, loop = true, world = false, rate = 70f, life = new Vector2(0.06f, 0.17f), speed = new Vector2(0.6f, 2.2f) * s, size = new Vector2(0.006f, 0.012f) * s, radius = 0.05f * s, colorA = orchid, colorB = Color.white, stretch = true, lengthScale = 4.5f, velocityScale = 0.05f, fade = Fade((0f, 1f), (0.7f, 0.8f), (1f, 0f)), layer = layer });
            ParticleSystem waves = FxParticles.Add(root, new FxSpec { name = "Ondas", kind = FxKind.Glow, material = ring, loop = true, world = false, rate = 9f, life = new Vector2(0.2f, 0.26f), size = new Vector2(0.17f, 0.24f) * s, radius = 0.001f, colorA = new Color(0.62f, 0.22f, 1f, 0.4f), colorB = new Color(0.82f, 0.5f, 1f, 0.28f), grow = Curve((0f, 0.15f), (0.4f, 0.7f), (1f, 1f)), fade = Fade((0f, 1f), (0.5f, 0.6f), (1f, 0f)), layer = layer });
            gear.burning = new[] { flare, bolts, waves };
            gear.lamp = Lamp(root, layer, new Vector3(0f, 0f, 0.03f), new Color(0.62f, 0.26f, 1f, 1f), view ? 5f : 6f, 0.4f);
            gear.lampRange = view ? new Vector2(0.32f, 2.6f) : new Vector2(0.4f, 3.2f);
            gear.hum = Voice(root, layer, SfxId.PlasmaHum, 0.1f, view);
            gear.humVolume = new Vector2(view ? 0.09f : 0.2f, 0.4f);
            gear.humPitch = new Vector2(0.42f, 1.1f);
            gear.voice = Voice(root, layer, SfxId.BeamLoop, 1f, view);
            return SaveGear(gear);
        }

        static JudgementBeam Beam(Mesh ribbon)
        {
            GameObject root = BuildKit.NewObject("FeixeDoJulgamento");
            var beam = root.AddComponent<JudgementBeam>();
            Material shaft = Ribbon("FeixeCorpo", new Color(9f, 6.4f, 11f, 1f), new Color(6f, 0.5f, 12f, 1f), new Color(0.9f, 0.05f, 2.6f, 1f), m =>
            {
                m.SetFloat("_Width", 0.62f);
                m.SetFloat("_Open", 3.5f);
                m.SetFloat("_Slim", 0.15f);
                m.SetFloat("_Pixels", 9f);
                m.SetFloat("_Flow", 30f);
                m.SetFloat("_Shade", 0.62f);
            });
            var ribbons = new Renderer[4];
            ribbons[0] = RibbonOn(root.transform, "Corpo", ribbon, shaft);
            for (int i = 0; i < 3; i++)
            {
                int index = i;
                Material strand = Ribbon("FeixeFio" + i, new Color(4.6f, 2.6f, 7f, 1f), new Color(2f, 0.3f, 4.6f, 1f), new Color(0.3f, 0.02f, 0.9f, 1f), m =>
                {
                    m.SetFloat("_Width", 0.07f - 0.012f * index);
                    m.SetFloat("_Open", 5f);
                    m.SetFloat("_Slim", 0.34f);
                    m.SetFloat("_Pixels", 1.6f);
                    m.SetFloat("_Swirl", 0.52f + 0.11f * index);
                    m.SetFloat("_Twist", index == 1 ? -0.34f : 0.42f + 0.1f * index);
                    m.SetFloat("_Turn", index == 1 ? -2.4f : 3.1f);
                    m.SetFloat("_Phase", index * 2.1f);
                    m.SetFloat("_Reach", 34f);
                    m.SetFloat("_Shade", 0.3f);
                });
                ribbons[i + 1] = RibbonOn(root.transform, "Fio" + i, ribbon, strand);
            }
            beam.ribbons = ribbons;
            beam.motes = FxParticles.Add(root.transform, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, loop = true, limit = 500, life = new Vector2(0.18f, 0.55f), size = new Vector2(0.02f, 0.05f), colorA = violet, colorB = orchid, stretch = true, lengthScale = 2.6f, velocityScale = 0.03f, noise = 0.9f, noiseScale = 0.8f, fade = Fade((0f, 1f), (0.5f, 0.8f), (1f, 0f)), maxSize = 0.06f });
            beam.pathLamp = Lamp(root.transform, 0, Vector3.zero, new Color(0.6f, 0.24f, 1f, 1f), 9f, 0f);
            Transform impact = BuildKit.NewObject("Impacto", root.transform).transform;
            beam.impact = impact;
            beam.impactFlow = new[]
            {
                FxParticles.Add(impact, new FxSpec { name = "Nucleo", kind = FxKind.Glow, material = FireMaterials.flash, loop = true, world = false, rate = 34f, life = new Vector2(0.05f, 0.1f), size = new Vector2(1.1f, 1.9f), turn = new Vector2(0f, 360f), radius = 0.02f, position = new Vector3(0f, 0f, 0.12f), colorA = new Color(0.72f, 0.34f, 1f, 0.8f), colorB = new Color(1f, 0.8f, 1f, 0.7f), fade = Fade((0f, 1f), (1f, 0f)), fudge = -6f }),
                FxParticles.Add(impact, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, loop = true, rate = 130f, life = new Vector2(0.22f, 0.65f), speed = new Vector2(4f, 13f), size = new Vector2(0.025f, 0.055f), shape = ParticleSystemShapeType.Cone, angle = 62f, radius = 0.05f, gravity = 1.3f, colorA = orchid, colorB = new Color(1f, 0.92f, 1f, 1f), stretch = true, lengthScale = 2.4f, velocityScale = 0.035f, fade = Fade((0f, 1f), (0.6f, 0.9f), (1f, 0f)), collide = true, bounce = 0.35f, maxSize = 0.08f }),
                FxParticles.Add(impact, new FxSpec { name = "Brasas", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, rate = 34f, life = new Vector2(0.7f, 1.7f), speed = new Vector2(1.2f, 4.6f), size = new Vector2(0.03f, 0.075f), shape = ParticleSystemShapeType.Cone, angle = 55f, radius = 0.1f, gravity = 0.45f, noise = 0.8f, noiseScale = 0.9f, colorA = violet, colorB = orchid, fade = Fade((0f, 1f), (0.5f, 0.8f), (1f, 0f)), maxSize = 0.03f }),
                FxParticles.Add(impact, new FxSpec { name = "Chamas", kind = FxKind.Flame, material = soul, loop = true, rate = 26f, life = new Vector2(0.4f, 0.8f), speed = new Vector2(0.4f, 1.6f), size = new Vector2(0.55f, 1.05f), aspect = 2f, mirror = true, turn = new Vector2(-24f, 24f), shape = ParticleSystemShapeType.Cone, angle = 40f, radius = 0.16f, frameRate = 34f, startFrame = new Vector2(0f, 1f), rise = new Vector2(0.4f, 1.2f), fade = Fade((0f, 0f), (0.12f, 1f), (0.6f, 0.8f), (1f, 0f)), grow = Curve((0f, 0.4f), (0.3f, 1f), (1f, 0.7f)), erode = Curve((0f, 0f), (0.6f, 0.05f), (1f, 0.4f)) }),
                FxParticles.Add(impact, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.smoke, loop = true, rate = 11f, life = new Vector2(1.1f, 2.2f), speed = new Vector2(0.5f, 1.7f), size = new Vector2(0.6f, 1.1f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-30f, 30f), shape = ParticleSystemShapeType.Cone, angle = 38f, radius = 0.12f, rise = new Vector2(0.5f, 1.3f), colorA = new Color(0.16f, 0.1f, 0.22f, 1f), colorB = new Color(0.27f, 0.2f, 0.34f, 1f), framePower = 0.9f, fade = Fade((0f, 0f), (0.12f, 0.62f), (0.5f, 0.4f), (1f, 0f)), grow = Curve((0f, 0.4f), (1f, 2.3f)), fudge = 3f }),
                Flat(FxParticles.Add(impact, new FxSpec { name = "Ondas", kind = FxKind.Glow, material = ring, loop = true, world = false, rate = 9f, life = new Vector2(0.24f, 0.32f), size = new Vector2(1.7f, 2.4f), radius = 0.001f, position = new Vector3(0f, 0f, 0.03f), colorA = new Color(0.6f, 0.2f, 1f, 0.7f), colorB = new Color(0.85f, 0.55f, 1f, 0.55f), grow = Curve((0f, 0.08f), (0.45f, 0.72f), (1f, 1f)), fade = Fade((0f, 1f), (0.4f, 0.7f), (1f, 0f)) }))
            };
            beam.impactLamp = Lamp(impact, 0, new Vector3(0f, 0f, 0.4f), new Color(0.66f, 0.3f, 1f, 1f), 13f, 0f);
            beam.hitVoice = Voice(impact, 0, SfxId.BeamHit, 1f, false);
            return Save(root).GetComponent<JudgementBeam>();
        }

        static GameObject BeamBody()
        {
            GameObject root = Burst("FeixeCorpoAtingido", 0.7f, 0);
            FxParticles.Add(root.transform, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, count = 1, life = new Vector2(0.09f, 0.12f), size = new Vector2(0.9f, 1.2f), turn = new Vector2(0f, 360f), radius = 0.01f, colorA = new Color(0.7f, 0.3f, 1f, 0.75f), colorB = new Color(0.95f, 0.7f, 1f, 0.7f), fade = Fade((0f, 1f), (1f, 0f)) });
            FxParticles.Add(root.transform, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, count = 12, life = new Vector2(0.14f, 0.36f), speed = new Vector2(3f, 9f), size = new Vector2(0.02f, 0.045f), shape = ParticleSystemShapeType.Cone, angle = 55f, radius = 0.06f, gravity = 0.8f, colorA = orchid, colorB = Color.white, stretch = true, lengthScale = 2.4f, velocityScale = 0.035f, fade = Fade((0f, 1f), (1f, 0f)), maxSize = 0.08f });
            FxParticles.Add(root.transform, new FxSpec { name = "Chamas", kind = FxKind.Flame, material = soul, count = 2, life = new Vector2(0.3f, 0.55f), speed = new Vector2(0.2f, 0.8f), size = new Vector2(0.4f, 0.75f), aspect = 2f, mirror = true, turn = new Vector2(-30f, 30f), radius = 0.18f, frameRate = 34f, startFrame = new Vector2(0f, 1f), rise = new Vector2(0.4f, 1f), fade = Fade((0f, 0f), (0.15f, 1f), (1f, 0f)) });
            WeaponVfx.FlashLight(root.transform, 6f, 3f, new Color(0.66f, 0.3f, 1f, 1f), 0.12f);
            return Save(root);
        }

        static GameObject BeamBrand()
        {
            GameObject root = BuildKit.NewObject("MarcaDoFeixe");
            var mark = root.AddComponent<ScorchMark>();
            MeshRenderer renderer = BuildKit.AddMesh(root, WeaponFxMaterials.QuadMesh(), brand, false);
            renderer.receiveShadows = true;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            mark.mark = renderer;
            mark.lifetime = 14f;
            mark.fadeSeconds = 5f;
            mark.heatSeconds = 2.6f;
            root.transform.localScale = Vector3.one * 0.78f;
            return Save(root);
        }

        static GameObject BeamDeath()
        {
            GameObject root = Burst("FeixeJulgado", 2.8f, 0);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, count = 2, life = new Vector2(0.12f, 0.2f), size = new Vector2(2.2f, 3f), turn = new Vector2(0f, 360f), radius = 0.02f, colorA = new Color(0.7f, 0.3f, 1f, 0.8f), colorB = new Color(1f, 0.8f, 1f, 0.75f), fade = Fade((0f, 1f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Chamas", kind = FxKind.Flame, material = soul, count = 15, life = new Vector2(0.5f, 1.1f), speed = new Vector2(0.3f, 1.8f), size = new Vector2(0.7f, 1.4f), aspect = 2f, mirror = true, turn = new Vector2(-26f, 26f), radius = 0.42f, frameRate = 32f, startFrame = new Vector2(0f, 1f), rise = new Vector2(0.8f, 2.2f), fade = Fade((0f, 0f), (0.1f, 1f), (0.6f, 0.8f), (1f, 0f)), grow = Curve((0f, 0.4f), (0.25f, 1f), (1f, 0.6f)), erode = Curve((0f, 0f), (0.5f, 0.05f), (1f, 0.45f)) });
            FxParticles.Add(at, new FxSpec { name = "Cinzas", kind = FxKind.Glow, material = FireMaterials.ember, count = 46, life = new Vector2(0.9f, 2.4f), speed = new Vector2(0.4f, 3.2f), size = new Vector2(0.025f, 0.07f), radius = 0.45f, rise = new Vector2(0.4f, 1.9f), noise = 1f, noiseScale = 0.7f, drag = 0.08f, dragSpeed = 0.5f, colorA = violet, colorB = orchid, fade = Fade((0f, 1f), (0.5f, 0.85f), (1f, 0f)), maxSize = 0.03f });
            FxParticles.Add(at, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, count = 34, life = new Vector2(0.2f, 0.55f), speed = new Vector2(4f, 12f), size = new Vector2(0.025f, 0.06f), radius = 0.2f, gravity = 0.9f, colorA = orchid, colorB = Color.white, stretch = true, lengthScale = 2.6f, velocityScale = 0.035f, fade = Fade((0f, 1f), (1f, 0f)), maxSize = 0.09f });
            FxParticles.Add(at, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.smoke, count = 7, life = new Vector2(1.2f, 2.4f), speed = new Vector2(0.3f, 1.4f), size = new Vector2(0.8f, 1.4f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-26f, 26f), radius = 0.35f, rise = new Vector2(0.5f, 1.3f), colorA = new Color(0.12f, 0.07f, 0.17f, 1f), colorB = new Color(0.22f, 0.15f, 0.28f, 1f), framePower = 0.9f, fade = Fade((0f, 0f), (0.12f, 0.7f), (0.5f, 0.45f), (1f, 0f)), grow = Curve((0f, 0.4f), (1f, 2f)), fudge = 3f });
            FxParticles.Add(at, new FxSpec { name = "Onda", kind = FxKind.Glow, material = ring, count = 1, life = new Vector2(0.34f, 0.36f), size = new Vector2(3.6f, 4f), radius = 0.001f, colorA = new Color(0.6f, 0.2f, 1f, 0.7f), colorB = new Color(0.8f, 0.45f, 1f, 0.6f), grow = Curve((0f, 0.05f), (0.4f, 0.75f), (1f, 1f)), fade = Fade((0f, 1f), (0.4f, 0.6f), (1f, 0f)) });
            WeaponVfx.FlashLight(at, 11f, 7f, new Color(0.66f, 0.3f, 1f, 1f), 0.32f);
            return Save(root);
        }

        static GameObject BeamSteam()
        {
            GameObject root = Burst("FeixeNaAgua", 1.8f, 0);
            FxParticles.Add(root.transform, new FxSpec { name = "Vapor", kind = FxKind.Volume, material = FireMaterials.smoke, count = 4, life = new Vector2(0.8f, 1.5f), speed = new Vector2(1f, 3f), size = new Vector2(0.5f, 0.9f), turn = new Vector2(0f, 360f), mirror = true, shape = ParticleSystemShapeType.Cone, angle = 30f, radius = 0.1f, rise = new Vector2(0.4f, 1.2f), colorA = new Color(0.78f, 0.74f, 0.84f, 1f), colorB = new Color(0.9f, 0.88f, 0.95f, 1f), fade = Fade((0f, 0f), (0.15f, 0.5f), (1f, 0f)), grow = Curve((0f, 0.4f), (1f, 2f)) });
            FxParticles.Add(root.transform, new FxSpec { name = "Gotas", kind = FxKind.Glow, material = FireMaterials.ember, count = 10, life = new Vector2(0.3f, 0.7f), speed = new Vector2(2f, 6f), size = new Vector2(0.02f, 0.05f), shape = ParticleSystemShapeType.Cone, angle = 28f, radius = 0.1f, gravity = 1.6f, colorA = violet, colorB = orchid, fade = Fade((0f, 1f), (1f, 0f)) });
            return Save(root);
        }
    }
}
