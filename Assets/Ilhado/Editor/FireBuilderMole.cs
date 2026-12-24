using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado.EditorTools
{
    public static partial class FireBuilder
    {
        static readonly Color stoneLight = new Color(0.5f, 0.47f, 0.43f, 1f);
        static readonly Color stoneDark = new Color(0.32f, 0.3f, 0.28f, 1f);

        static Gradient HotChipFade() => FxParticles.Alpha((0f, 1f), (0.45f, 0.7f), (1f, 0.1f));

        static FxSpec MoleDust(string name, float rate, Vector2 size, Vector2 life, Vector2 speed, float cover)
        {
            return new FxSpec { name = name, kind = FxKind.Volume, material = FireMaterials.dust, loop = rate > 0f, rate = rate, duration = 4f, life = life, speed = speed, size = size, turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-26f, 26f), colorA = stoneLight, colorB = stoneDark, framePower = puffPower, startFrame = new Vector2(0.14f, 0.32f), frameSpan = 0.66f, drag = 0.12f, dragSpeed = 0.8f, fade = FxParticles.Alpha((0f, 0f), (0.08f, cover), (0.45f, cover * 0.62f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.35f), (0.22f, 0.9f), (1f, 1.9f)), fireLight = 1.2f, fudge = 2f };
        }

        static FxSpec MoleChips(string name, float rate, int count, Vector2 size, Vector2 life, Vector2 speed)
        {
            return new FxSpec { name = name, kind = FxKind.Chunk, material = moleRock, mesh = moleStones[0], loop = rate > 0f, rate = rate, count = count, duration = 4f, life = life, speed = speed, size = size, gravity = 1.7f, spin = new Vector2(-520f, 520f), collide = true, bounce = 0.22f, colorA = new Color(0.36f, 0.2f, 0f, 1f), colorB = new Color(1f, 0.8f, 0f, 1f), grow = FxParticles.Curve((0f, 1f), (0.86f, 1f), (1f, 0f)) };
        }

        static FxSpec MoleMolten(string name, float rate, int count, Vector2 speed, float angle, float radius)
        {
            return new FxSpec { name = name, kind = FxKind.Chunk, material = FireMaterials.chunk, mesh = shard, loop = rate > 0f, rate = rate, count = count, duration = 4f, life = new Vector2(0.7f, 1.5f), speed = speed, size = new Vector2(0.05f, 0.15f), shape = ParticleSystemShapeType.Cone, angle = angle, radius = radius, gravity = 1.6f, colorA = new Color(0.22f, 0.12f, 0.07f, 1f), colorB = new Color(0.12f, 0.07f, 0.05f, 0.85f), fade = HotChipFade(), spin = new Vector2(-700f, 700f), collide = true, bounce = 0.32f, tail = 0.1f, tailWidth = 0.055f, tailMaterial = FireMaterials.spark, tailFade = TailFade() };
        }

        static FxSpec MoleSparks(string name, float rate, int count, Vector2 speed, float angle, float radius)
        {
            FxSpec sparks = Sparks(count, speed, new Vector2(0.035f, 0.075f));
            sparks.name = name;
            sparks.loop = rate > 0f;
            sparks.rate = rate;
            sparks.duration = 4f;
            sparks.shapeTurn = Vector3.zero;
            sparks.angle = angle;
            sparks.radius = radius;
            return sparks;
        }

        internal static Mesh[] moleStones;
        internal static Material moleRock;

        static ParticleSystem Under(Transform parent, FxSpec spec, List<ParticleSystem> into, params List<ParticleSystem>[] also)
        {
            ParticleSystem system = FxParticles.Add(parent, spec);
            if (spec.mesh == moleStones[0]) system.GetComponent<ParticleSystemRenderer>().SetMeshes(moleStones, moleStones.Length);
            into?.Add(system);
            foreach (List<ParticleSystem> list in also) list.Add(system);
            return system;
        }

        static Transform MoleSpot(string name, Transform parent, Vector3 position, Quaternion rotation)
        {
            Transform holder = BuildKit.NewObject(name, parent).transform;
            holder.localPosition = position;
            holder.localRotation = rotation;
            return holder;
        }

        internal static void MoleMachineFx(MoleRig rig, Transform front, Transform head)
        {
            var dusty = new List<ParticleSystem>();
            var bore = new List<ParticleSystem>();
            var smoke = new List<ParticleSystem>();
            var sparks = new List<ParticleSystem>();
            var overload = new List<ParticleSystem>();
            var damage = new List<ParticleSystem>();
            var dead = new List<ParticleSystem>();
            var hurt = new List<ParticleSystem>();
            Transform face = MoleSpot("FrenteDaBroca", head, new Vector3(0f, 0f, 1f), Quaternion.identity);
            FxSpec spray = MoleDust("PoeiraDaBroca", 34f, new Vector2(1.1f, 2.1f), new Vector2(1.1f, 2.3f), new Vector2(3f, 8f), 0.6f);
            spray.shape = ParticleSystemShapeType.Cone;
            spray.angle = 48f;
            spray.radius = 1.7f;
            Under(face, spray, bore, dusty);
            FxSpec chips = MoleChips("LascasDaBroca", 60f, 0, new Vector2(0.07f, 0.26f), new Vector2(0.8f, 1.7f), new Vector2(3f, 10f));
            chips.shape = ParticleSystemShapeType.Cone;
            chips.angle = 54f;
            chips.radius = 1.7f;
            Under(face, chips, bore);
            var dawn = new Color(1f, 0.42f, 0.12f, 0.26f);
            Under(face, new FxSpec { name = "ClaraoNaPoeira", kind = FxKind.Glow, material = FireMaterials.flash, loop = true, duration = 4f, rate = 9f, limit = 8, world = false, life = new Vector2(0.3f, 0.46f), size = new Vector2(5f, 7.4f), turn = new Vector2(0f, 360f), radius = 0.2f, position = new Vector3(0f, 0f, 0.9f), colorA = dawn, colorB = dawn, fade = FxParticles.Alpha((0f, 0f), (0.4f, 1f), (1f, 0f)), fudge = -12f }, bore);
            FxSpec grind = MoleSparks("FaiscasDaBroca", 110f, 0, new Vector2(4f, 15f), 66f, 1.6f);
            grind.thickness = 0.3f;
            Under(face, grind, sparks);
            FxSpec molten = MoleMolten("BrasasDaBroca", 13f, 0, new Vector2(4f, 11f), 60f, 1.5f);
            Under(face, molten, sparks);
            FxSpec heat = new FxSpec { name = "CalorDaBroca", kind = FxKind.Glow, material = FireMaterials.haze, loop = true, duration = 4f, rate = 5f, limit = 14, life = new Vector2(0.8f, 1.4f), size = new Vector2(3.4f, 4.8f), radius = 0.8f, position = new Vector3(0f, 0f, 1.4f), rise = new Vector2(0.6f, 1.6f), fade = FxParticles.Alpha((0f, 0f), (0.3f, 0.9f), (1f, 0f)) };
            Under(face, heat, sparks);
            FxSpec trail = MoleDust("PoeiraDasEsteiras", 12f, new Vector2(0.9f, 1.7f), new Vector2(1.4f, 2.8f), new Vector2(0.4f, 1.6f), 0.42f);
            trail.shape = ParticleSystemShapeType.Box;
            trail.shapeScale = new Vector3(2.6f, 0.2f, 1.6f);
            trail.position = new Vector3(0f, -1.7f, 0f);
            trail.rise = new Vector2(0.1f, 0.6f);
            for (int i = 1; i < 4; i++) Under(rig.hulls[i], trail, smoke, dusty);
            for (int side = -1; side <= 1; side += 2)
            {
                float angle = side * 40f * Mathf.Deg2Rad;
                var pipe = new Vector3(Mathf.Sin(angle), Mathf.Cos(angle), 0f) * 1.78f;
                FxSpec fume = Column(0, 1, 0.1f, new Vector2(0.3f, 0.6f), new Vector2(1.1f, 2.1f), new Vector2(0.5f, 1.3f));
                fume.name = "FumacaDoEscape";
                fume.loop = true;
                fume.duration = 4f;
                fume.delay = 0f;
                fume.rate = 13f;
                fume.radius = 0.1f;
                fume.speed = new Vector2(1.4f, 3f);
                fume.shape = ParticleSystemShapeType.Cone;
                fume.angle = 12f;
                fume.shapeTurn = new Vector3(-28f, 180f, 0f);
                fume.position = pipe + new Vector3(0f, 0f, -0.75f);
                fume.drag = 0.1f;
                Under(rig.hulls[2], fume, smoke);
            }
            var jetTurns = new[] { 30f, -38f, 104f, -98f };
            for (int i = 0; i < jetTurns.Length; i++)
            {
                float angle = jetTurns[i] * Mathf.Deg2Rad;
                var way = new Vector3(Mathf.Sin(angle), Mathf.Cos(angle), i % 2 == 0 ? 0.3f : -0.3f);
                Transform joint = MoleSpot("Vapor" + i, rig.hulls[1 + i % 3], new Vector3(way.x, way.y, 0f) * 1.36f + new Vector3(0f, 0f, 1.1f), Quaternion.LookRotation(way));
                FxSpec steam = MoleDust("Jato", 46f, new Vector2(0.28f, 0.55f), new Vector2(0.35f, 0.75f), new Vector2(7f, 13f), 0.7f);
                steam.shape = ParticleSystemShapeType.Cone;
                steam.angle = 7f;
                steam.radius = 0.06f;
                steam.colorA = new Color(0.92f, 0.92f, 0.92f, 1f);
                steam.colorB = new Color(0.72f, 0.72f, 0.73f, 1f);
                steam.grow = FxParticles.Curve((0f, 0.3f), (0.4f, 1.1f), (1f, 2.6f));
                steam.delay = 0.3f + i * 0.55f;
                Under(joint, steam, overload);
            }
            Under(face, new FxSpec { name = "SugaBrasa", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, duration = 4f, rate = 90f, limit = 160, life = new Vector2(0.5f, 1f), speed = new Vector2(-7f, -3.4f), size = new Vector2(0.05f, 0.11f), shape = ParticleSystemShapeType.Sphere, radius = 4.2f, thickness = 0.2f, stretch = true, lengthScale = 2.2f, velocityScale = 0.05f, fade = FxParticles.Fade((0f, new Color(1f, 0.4f, 0.1f), 0f), (0.4f, new Color(1f, 0.55f, 0.2f), 0.9f), (1f, new Color(1f, 0.9f, 0.6f), 1f)), maxSize = 0.03f }, overload);
            var halo = new Color(1f, 0.55f, 0.2f, 0.34f);
            Under(face, new FxSpec { name = "HaloDoNucleo", kind = FxKind.Glow, material = FireMaterials.flash, loop = true, duration = 4f, rate = 9f, limit = 8, world = false, life = new Vector2(0.28f, 0.42f), size = new Vector2(3.6f, 5.6f), turn = new Vector2(0f, 360f), radius = 0.05f, colorA = halo, colorB = halo, fade = FxParticles.Alpha((0f, 0f), (0.4f, 1f), (1f, 0f)), fudge = -4f }, overload);
            FxSpec arcs = MoleSparks("FaiscasDoCasco", 120f, 0, new Vector2(4f, 13f), 80f, 1.5f);
            Under(rig.hulls[1], arcs, overload);
            Under(rig.hulls[2], arcs, overload);
            FxSpec leak = Column(0, 1, 0.1f, new Vector2(0.6f, 1.2f), new Vector2(1.4f, 2.6f), new Vector2(0.7f, 1.6f));
            leak.name = "FumacaDoDano";
            leak.loop = true;
            leak.duration = 4f;
            leak.delay = 0f;
            leak.rate = 9f;
            leak.radius = 0.5f;
            leak.position = new Vector3(0f, 1.3f, 0f);
            Under(rig.hulls[2], leak, damage);
            FxSpec fizz = MoleSparks("FaiscasDoDano", 16f, 0, new Vector2(3f, 9f), 70f, 0.4f);
            fizz.shapeTurn = new Vector3(-90f, 0f, 0f);
            fizz.position = new Vector3(0.7f, 1.2f, 0.4f);
            Under(rig.hulls[1], fizz, damage);
            FxSpec pall = Column(0, 1, 0.1f, new Vector2(1.1f, 2f), new Vector2(2.6f, 4.6f), new Vector2(0.7f, 1.5f));
            pall.name = "FumacaDaMorte";
            pall.loop = true;
            pall.duration = 4f;
            pall.delay = 0f;
            pall.rate = 8f;
            pall.radius = 0.7f;
            pall.position = new Vector3(0f, 1f, 0f);
            Under(rig.hulls[2], pall, dead);
            Under(rig.hulls[0], pall, dead);
            FxSpec drops = MoleSparks("FaiscasDaMorte", 26f, 0, new Vector2(2f, 7f), 75f, 0.9f);
            drops.shapeTurn = new Vector3(-90f, 0f, 0f);
            drops.position = new Vector3(0f, 0.9f, 0f);
            Under(rig.hulls[1], drops, dead);
            FxSpec fire = FlameSpec("FogoNoMotor", false, new Vector2(0.7f, 1.2f), new Vector2(0.6f, 1.1f), 9f);
            fire.play = false;
            fire.duration = 4f;
            fire.radius = 0.55f;
            fire.position = new Vector3(0f, 1.25f, 0f);
            Under(rig.hulls[2], fire, dead);
            Transform hit = MoleSpot("TiroNoCasco", rig.transform, Vector3.zero, Quaternion.identity);
            FxSpec clang = MoleSparks("FaiscasDoTiro", 0f, 11, new Vector2(4f, 13f), 48f, 0.03f);
            clang.life = new Vector2(0.15f, 0.5f);
            Under(hit, clang, hurt);
            Under(hit, new FxSpec { name = "ClaraoDoTiro", kind = FxKind.Glow, material = FireMaterials.flash, count = 1, life = new Vector2(0.06f, 0.09f), size = new Vector2(0.5f, 0.8f), turn = new Vector2(0f, 360f), radius = 0.001f, colorA = new Color(1f, 0.75f, 0.45f, 0.7f), colorB = new Color(1f, 0.75f, 0.45f, 0.7f), fade = FxParticles.Alpha((0f, 1f), (1f, 0f)) }, hurt);
            rig.boreDust = bore.ToArray();
            rig.exhausts = smoke.ToArray();
            rig.sparks = sparks.ToArray();
            rig.overloadFx = overload.ToArray();
            rig.damageFx = damage.ToArray();
            rig.deadFx = dead.ToArray();
            rig.hurtFx = hurt.ToArray();
            foreach (MoleArm arm in rig.arms)
            {
                foreach (ParticleSystem system in arm.plant)
                {
                    if (system.name == "PoeiraDaGarra") dusty.Add(system);
                }
            }
            rig.dusty = dusty.ToArray();
        }

        internal static ParticleSystem[] MolePlant(Transform parent, int index)
        {
            var list = new List<ParticleSystem>();
            Transform spot = MoleSpot("Cravada" + index, parent, Vector3.zero, Quaternion.identity);
            FxSpec puff = DustRing(9, new Vector2(2f, 5f), new Vector2(0.5f, 1.1f), new Vector2(0.7f, 1.4f));
            puff.name = "PoeiraDaGarra";
            puff.radius = 0.25f;
            Under(spot, puff, list);
            FxSpec bits = MoleChips("PedrasDaGarra", 0f, 12, new Vector2(0.05f, 0.18f), new Vector2(0.6f, 1.2f), new Vector2(2f, 7f));
            bits.shape = ParticleSystemShapeType.Cone;
            bits.angle = 50f;
            bits.radius = 0.25f;
            bits.shapeTurn = new Vector3(-90f, 0f, 0f);
            Under(spot, bits, list);
            FxSpec flint = MoleSparks("FaiscasDaGarra", 0f, 14, new Vector2(3f, 9f), 74f, 0.2f);
            flint.shapeTurn = new Vector3(-90f, 0f, 0f);
            flint.life = new Vector2(0.15f, 0.5f);
            Under(spot, flint, list);
            return list.ToArray();
        }

        internal static void MoleBreachFx(MoleBreach breach)
        {
            Transform root = breach.transform;
            var dusty = new List<ParticleSystem>();
            var dribble = new List<ParticleSystem>();
            var burst = new List<ParticleSystem>();
            var collapse = new List<ParticleSystem>();
            Transform mouth = MoleSpot("Boca", root, new Vector3(0f, 0f, 0.25f), Quaternion.identity);
            FxSpec leak = MoleDust("PoeiraDaFresta", 20f, new Vector2(0.4f, 0.9f), new Vector2(0.8f, 1.9f), new Vector2(1.5f, 4.6f), 0.5f);
            leak.shape = ParticleSystemShapeType.Cone;
            leak.angle = 14f;
            leak.radius = 1.8f;
            Under(mouth, leak, dribble, dusty);
            FxSpec pebbles = MoleChips("PedrinhasDaFresta", 34f, 0, new Vector2(0.04f, 0.15f), new Vector2(1f, 1.8f), new Vector2(0.4f, 2.4f));
            pebbles.shape = ParticleSystemShapeType.Cone;
            pebbles.angle = 20f;
            pebbles.radius = 2.1f;
            Under(mouth, pebbles, dribble);
            FxSpec glint = MoleSparks("FaiscasDaFresta", 30f, 0, new Vector2(3f, 9f), 22f, 1.5f);
            glint.delay = 1.4f;
            Under(mouth, glint, dribble);
            FxSpec flare = Flash(11f, 0.16f, 0.9f);
            flare.position = new Vector3(0f, 0f, 1f);
            Under(mouth, flare, burst);
            FxSpec wall = MoleDust("FrenteDePoeira", 0f, new Vector2(2.8f, 5.2f), new Vector2(3.2f, 6.4f), new Vector2(4f, 20f), 0.5f);
            wall.count = 42;
            wall.shape = ParticleSystemShapeType.Cone;
            wall.angle = 46f;
            wall.radius = 1.7f;
            wall.drag = 0.11f;
            wall.dragSpeed = 0.7f;
            wall.rise = new Vector2(0f, 0.35f);
            wall.collide = true;
            wall.bounce = 0.1f;
            Under(mouth, wall, burst, dusty);
            FxSpec side = MoleDust("PoeiraDosLados", 0f, new Vector2(2.4f, 4.4f), new Vector2(2f, 4.2f), new Vector2(2.4f, 11f), 0.46f);
            side.count = 34;
            side.shape = ParticleSystemShapeType.Circle;
            side.radius = 2.6f;
            side.thickness = 0.5f;
            side.position = new Vector3(0f, 0f, 0.5f);
            Under(mouth, side, burst, dusty);
            FxSpec boulders = MoleChips("Pedregulhos", 0f, 40, new Vector2(0.24f, 0.85f), new Vector2(3.4f, 6f), new Vector2(5f, 17f));
            boulders.shape = ParticleSystemShapeType.Cone;
            boulders.angle = 30f;
            boulders.radius = 1.7f;
            boulders.spin = new Vector2(-300f, 300f);
            boulders.bounce = 0.18f;
            Under(mouth, boulders, burst);
            FxSpec gravel = MoleChips("Cascalho", 0f, 120, new Vector2(0.06f, 0.24f), new Vector2(1.6f, 3.4f), new Vector2(6f, 24f));
            gravel.shape = ParticleSystemShapeType.Cone;
            gravel.angle = 44f;
            gravel.radius = 1.8f;
            Under(mouth, gravel, burst);
            Under(mouth, MoleSparks("Faiscas", 0f, 170, new Vector2(8f, 30f), 50f, 1.6f), burst);
            Under(mouth, MoleMolten("Brasas", 0f, 26, new Vector2(7f, 20f), 42f, 1.4f), burst);
            FxSpec embers = Embers(60, new Vector2(3f, 11f), 1.6f);
            embers.shape = ParticleSystemShapeType.Cone;
            embers.angle = 40f;
            embers.shapeTurn = Vector3.zero;
            Under(mouth, embers, burst);
            FxSpec pulse = Shock(13f, 0.32f);
            pulse.position = new Vector3(0f, 0f, 1.2f);
            Under(mouth, pulse, burst);
            FxSpec haze = MoleDust("PoeiraNoAr", 0f, new Vector2(3.4f, 5.6f), new Vector2(7f, 12f), new Vector2(1.4f, 6f), 0.24f);
            haze.count = 16;
            haze.shape = ParticleSystemShapeType.Cone;
            haze.angle = 40f;
            haze.radius = 1.6f;
            haze.delay = 0.3f;
            Under(mouth, haze, burst, dusty);
            FxSpec spill = MoleChips("PedrasCaindo", 0f, 0, new Vector2(0.1f, 0.4f), new Vector2(1.6f, 3f), new Vector2(0.5f, 2.5f));
            spill.rate = 34f;
            spill.duration = 2.6f;
            spill.loop = false;
            spill.shape = ParticleSystemShapeType.Circle;
            spill.radius = 2.2f;
            spill.thickness = 0.1f;
            Under(mouth, spill, burst);
            FxSpec slide = MoleChips("Desmoronamento", 0f, 0, new Vector2(0.2f, 0.8f), new Vector2(1.6f, 3f), new Vector2(0.5f, 3.6f));
            slide.rate = 48f;
            slide.duration = 1.4f;
            slide.loop = false;
            slide.shape = ParticleSystemShapeType.Circle;
            slide.radius = 1.7f;
            slide.position = new Vector3(0f, 1.2f, 0.4f);
            Under(mouth, slide, collapse);
            FxSpec cloud = MoleDust("PoeiraDoDesmoronamento", 0f, new Vector2(1.8f, 3.4f), new Vector2(2.4f, 5f), new Vector2(3f, 9f), 0.7f);
            cloud.count = 26;
            cloud.shape = ParticleSystemShapeType.Cone;
            cloud.angle = 46f;
            cloud.radius = 1.8f;
            Under(mouth, cloud, collapse, dusty);
            breach.dribble = dribble.ToArray();
            breach.burst = burst.ToArray();
            breach.collapse = collapse.ToArray();
            breach.dusty = dusty.ToArray();
        }

        internal static void MoleBlastFx(MoleBlast blast)
        {
            Transform root = blast.transform;
            var systems = new List<ParticleSystem>();
            var dusty = new List<ParticleSystem>();
            Transform heart = MoleSpot("Coracao", root, new Vector3(0f, 1.7f, 0f), Quaternion.identity);
            Under(heart, Flash(30f, 0.16f, 1f), systems);
            FxSpec ball = Fireball("Nucleo", 9, new Vector2(5f, 8f), new Vector2(1.9f, 3.3f), new Vector2(0.8f, 4f));
            ball.count = 14;
            ball.radius = 1.3f;
            ball.rise = new Vector2(0.4f, 1.4f);
            Under(heart, ball, systems);
            FxSpec lobes = Fireball("Lobulos", 36, new Vector2(3.4f, 6f), new Vector2(1.3f, 2.8f), new Vector2(7f, 24f));
            lobes.shape = ParticleSystemShapeType.Sphere;
            lobes.radius = 0.5f;
            lobes.drag = 0.15f;
            lobes.dragSpeed = 0.7f;
            lobes.collide = true;
            lobes.bounce = 0.12f;
            Under(heart, lobes, systems);
            FxSpec rim = DustRing(34, new Vector2(12f, 24f), new Vector2(2f, 3.8f), new Vector2(2f, 4.4f));
            rim.name = "AnelDePoeira";
            rim.radius = 1.4f;
            rim.position = new Vector3(0f, -1.2f, 0f);
            rim.collide = true;
            rim.bounce = 0.1f;
            Under(heart, rim, systems, dusty);
            Under(heart, Shock(26f, 0.42f), systems);
            FxSpec sparks = Sparks(150, new Vector2(12f, 36f), new Vector2(0.05f, 0.1f));
            sparks.shape = ParticleSystemShapeType.Sphere;
            Under(heart, sparks, systems);
            FxSpec streams = Streamer(16, new Vector2(10f, 24f), new Vector2(0.14f, 0.36f), 0.32f);
            streams.angle = 74f;
            streams.life = new Vector2(1.2f, 2.6f);
            streams.bounce = 0.34f;
            Under(heart, streams, systems);
            FxSpec rocks = MoleChips("Pedras", 0f, 70, new Vector2(0.1f, 0.5f), new Vector2(2f, 4f), new Vector2(7f, 22f));
            rocks.shape = ParticleSystemShapeType.Sphere;
            rocks.radius = 0.8f;
            Under(heart, rocks, systems);
            FxSpec embers = Embers(120, new Vector2(3f, 15f), 1.8f);
            embers.life = new Vector2(3f, 8f);
            embers.shape = ParticleSystemShapeType.Sphere;
            Under(heart, embers, systems);
            FxSpec smoke = Column(3, 9, 0.22f, new Vector2(3f, 5.2f), new Vector2(6f, 11f), new Vector2(0.5f, 1.4f));
            smoke.name = "FumacaPresa";
            smoke.delay = 0.35f;
            smoke.radius = 2.6f;
            smoke.speed = new Vector2(0.6f, 2.6f);
            smoke.position = Vector3.zero;
            smoke.collide = true;
            smoke.bounce = 0.05f;
            Under(heart, smoke, systems);
            FxSpec blaze = FlameSpec("ChamasNoChao", false, new Vector2(0.9f, 2f), new Vector2(0.7f, 1.3f), 17f);
            blaze.play = false;
            blaze.loop = false;
            blaze.duration = 7.5f;
            blaze.delay = 0.35f;
            blaze.radius = 5f;
            blaze.position = new Vector3(0f, -1.85f, 0f);
            Under(heart, blaze, systems);
            FxSpec bed = FlameSpec("ChamasBaixas", true, new Vector2(0.9f, 1.7f), new Vector2(0.8f, 1.5f), 12f);
            bed.play = false;
            bed.loop = false;
            bed.duration = 8f;
            bed.delay = 0.35f;
            bed.radius = 5f;
            bed.position = new Vector3(0f, -1.85f, 0f);
            Under(heart, bed, systems);
            blast.roof = MoleSpot("Teto", root, new Vector3(0f, 5f, 0f), Quaternion.identity);
            FxSpec crawl = Fireball("FogoNoTeto", 34, new Vector2(3f, 5.4f), new Vector2(1.3f, 2.7f), new Vector2(3f, 17f));
            crawl.shape = ParticleSystemShapeType.Circle;
            crawl.shapeTurn = new Vector3(-90f, 0f, 0f);
            crawl.radius = 2.2f;
            crawl.thickness = 1f;
            crawl.drag = 0.1f;
            crawl.dragSpeed = 1.2f;
            crawl.delay = 0.46f;
            crawl.collide = true;
            crawl.bounce = 0.06f;
            crawl.rise = new Vector2(0.2f, 0.8f);
            Under(blast.roof, crawl, systems);
            FxSpec fall = MoleChips("PedrasDoTeto", 0f, 0, new Vector2(0.1f, 0.55f), new Vector2(1.4f, 2.6f), new Vector2(0f, 0.8f));
            fall.rate = 26f;
            fall.duration = 3.4f;
            fall.loop = false;
            fall.delay = 0.25f;
            fall.shape = ParticleSystemShapeType.Circle;
            fall.shapeTurn = new Vector3(-90f, 0f, 0f);
            fall.radius = 5.5f;
            Under(blast.roof, fall, systems);
            FxSpec veil = MoleDust("PoeiraDoTeto", 0f, new Vector2(1.4f, 2.8f), new Vector2(2f, 4f), new Vector2(0f, 0.6f), 0.4f);
            veil.rate = 13f;
            veil.duration = 3f;
            veil.loop = false;
            veil.delay = 0.2f;
            veil.shape = ParticleSystemShapeType.Circle;
            veil.shapeTurn = new Vector3(-90f, 0f, 0f);
            veil.radius = 5.5f;
            veil.gravity = 0.16f;
            Under(blast.roof, veil, systems, dusty);
            blast.tongues = new Transform[3];
            for (int k = 0; k < blast.tongues.Length; k++)
            {
                Transform tongue = MoleSpot("Lingua" + k, root, Vector3.zero, Quaternion.identity);
                FxSpec roll = Fireball("FogoRolando", 4, new Vector2(2.6f, 4.8f), new Vector2(1.2f, 2.5f), new Vector2(9f, 32f));
                roll.waves = 11;
                roll.waveGap = 0.055f;
                roll.duration = 0.6f;
                roll.shape = ParticleSystemShapeType.Cone;
                roll.angle = 13f;
                roll.radius = 1.1f;
                roll.drag = 0.055f;
                roll.dragSpeed = 2f;
                roll.collide = true;
                roll.bounce = 0.08f;
                roll.rise = new Vector2(0.4f, 1.8f);
                Under(tongue, roll, null);
                FxSpec push = MoleDust("PoeiraEmpurrada", 0f, new Vector2(2f, 3.8f), new Vector2(2.4f, 5f), new Vector2(12f, 32f), 0.42f);
                push.count = 26;
                push.shape = ParticleSystemShapeType.Cone;
                push.angle = 15f;
                push.radius = 1.3f;
                push.drag = 0.07f;
                push.dragSpeed = 0.9f;
                push.collide = true;
                push.bounce = 0.08f;
                Under(tongue, push, null, dusty);
                Under(tongue, MoleSparks("FaiscasEmpurradas", 0f, 60, new Vector2(14f, 40f), 14f, 1f), null);
                blast.tongues[k] = tongue;
            }
            blast.systems = systems.ToArray();
            blast.dusty = dusty.ToArray();
            var light = MoleSpot("Clarao", root, new Vector3(0f, 2.4f, 0f), Quaternion.identity).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 42f;
            light.color = new Color(1f, 0.6f, 0.28f, 1f);
            light.shadows = LightShadows.None;
            light.enabled = false;
            blast.flash = light;
            blast.flashPeak = 300f;
            blast.glare = OrbitalVolume("ClaraoDaToupeira", root, 9f, profile =>
            {
                var grade = profile.Add<ColorAdjustments>(false);
                grade.postExposure.Override(2f);
                grade.saturation.Override(-18f);
                grade.colorFilter.Override(new Color(1f, 0.9f, 0.76f, 1f));
                var bloom = profile.Add<Bloom>(false);
                bloom.intensity.Override(1.4f);
                bloom.scatter.Override(0.8f);
            });
        }

        internal static GameObject MoleMouthJet(string folder)
        {
            GameObject root = BuildKit.NewObject("BaforadaNaBoca");
            var fx = root.AddComponent<MoleFx>();
            var systems = new List<ParticleSystem>();
            var dusty = new List<ParticleSystem>();
            FxSpec jet = MoleDust("Jato", 0f, new Vector2(2.6f, 4.8f), new Vector2(2.4f, 4.6f), new Vector2(12f, 30f), 0.78f);
            jet.count = 5;
            jet.waves = 9;
            jet.waveGap = 0.09f;
            jet.duration = 1f;
            jet.shape = ParticleSystemShapeType.Cone;
            jet.angle = 13f;
            jet.radius = 2f;
            jet.position = new Vector3(0f, 0.2f, -1.6f);
            jet.drag = 0.075f;
            jet.dragSpeed = 1.2f;
            jet.rise = new Vector2(0.2f, 1f);
            Under(root.transform, jet, systems, dusty);
            FxSpec skirt = MoleDust("Rasteira", 0f, new Vector2(1.8f, 3.4f), new Vector2(2.6f, 5f), new Vector2(7f, 18f), 0.6f);
            skirt.count = 24;
            skirt.shape = ParticleSystemShapeType.Cone;
            skirt.angle = 30f;
            skirt.radius = 2f;
            skirt.position = new Vector3(0f, -1.8f, -0.6f);
            skirt.shapeScale = new Vector3(1f, 0.25f, 1f);
            skirt.drag = 0.09f;
            Under(root.transform, skirt, systems, dusty);
            FxSpec tongue = Fireball("Labareda", 3, new Vector2(1.8f, 3.2f), new Vector2(0.6f, 1.2f), new Vector2(9f, 20f));
            tongue.waves = 4;
            tongue.waveGap = 0.07f;
            tongue.shape = ParticleSystemShapeType.Cone;
            tongue.angle = 12f;
            tongue.radius = 1.4f;
            tongue.position = new Vector3(0f, 0f, -3f);
            tongue.drag = 0.1f;
            tongue.dragSpeed = 1f;
            Under(root.transform, tongue, systems);
            FxSpec cloud = Column(3, 9, 0.24f, new Vector2(3f, 5f), new Vector2(4.4f, 6.6f), new Vector2(1.2f, 2.8f));
            cloud.name = "Nuvem";
            cloud.delay = 0.25f;
            cloud.radius = 1.8f;
            cloud.position = new Vector3(0f, 0.6f, 0.6f);
            cloud.speed = new Vector2(1f, 4f);
            Under(root.transform, cloud, systems);
            FxSpec bits = MoleChips("Pedrinhas", 0f, 70, new Vector2(0.05f, 0.3f), new Vector2(1.4f, 3f), new Vector2(8f, 24f));
            bits.shape = ParticleSystemShapeType.Cone;
            bits.angle = 20f;
            bits.radius = 2f;
            Under(root.transform, bits, systems);
            FxSpec embers = Embers(70, new Vector2(6f, 20f), 1.8f);
            embers.shape = ParticleSystemShapeType.Cone;
            embers.shapeTurn = Vector3.zero;
            embers.angle = 20f;
            embers.life = new Vector2(2f, 5f);
            Under(root.transform, embers, systems);
            Under(root.transform, MoleSparks("Faiscas", 0f, 60, new Vector2(12f, 32f), 18f, 1.6f), systems);
            var light = MoleSpot("Clarao", root.transform, new Vector3(0f, 0.4f, -2.4f), Quaternion.identity).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 22f;
            light.color = new Color(1f, 0.5f, 0.2f, 1f);
            light.shadows = LightShadows.None;
            light.enabled = false;
            fx.glow = light;
            fx.glowPeak = 90f;
            fx.glowSeconds = 1.3f;
            fx.systems = systems.ToArray();
            fx.dusty = dusty.ToArray();
            return BuildKit.SavePrefab(root, folder + "/BaforadaNaBoca.prefab");
        }

        internal static GameObject MoleDrizzle(string folder, string name, bool heavy)
        {
            GameObject root = BuildKit.NewObject(name);
            var fx = root.AddComponent<MoleFx>();
            var systems = new List<ParticleSystem>();
            var dusty = new List<ParticleSystem>();
            FxSpec veil = MoleDust("Veu", 0f, heavy ? new Vector2(0.7f, 1.5f) : new Vector2(0.4f, 0.9f), new Vector2(1.3f, 2.8f), new Vector2(0f, 0.4f), heavy ? 0.52f : 0.38f);
            veil.rate = heavy ? 16f : 9f;
            veil.duration = heavy ? 1.1f : 0.7f;
            veil.radius = heavy ? 0.5f : 0.2f;
            veil.gravity = 0.3f;
            veil.drag = 0.05f;
            veil.dragSpeed = 2.4f;
            Under(root.transform, veil, systems, dusty);
            FxSpec sand = MoleChips("Areia", 0f, 0, new Vector2(0.02f, 0.06f), new Vector2(0.9f, 1.6f), new Vector2(0f, 0.5f));
            sand.rate = heavy ? 60f : 36f;
            sand.duration = heavy ? 1.2f : 0.8f;
            sand.radius = heavy ? 0.45f : 0.18f;
            sand.gravity = 1f;
            Under(root.transform, sand, systems);
            if (heavy)
            {
                FxSpec stones = MoleChips("Pedras", 0f, 0, new Vector2(0.08f, 0.34f), new Vector2(1.6f, 2.8f), new Vector2(0f, 0.8f));
                stones.rate = 9f;
                stones.duration = 1.1f;
                stones.radius = 0.6f;
                Under(root.transform, stones, systems);
            }
            fx.systems = systems.ToArray();
            fx.dusty = dusty.ToArray();
            return BuildKit.SavePrefab(root, folder + "/" + name + ".prefab");
        }

        internal static GameObject MoleCrush(string folder)
        {
            GameObject root = BuildKit.NewObject("PecaEsmagada");
            var fx = root.AddComponent<MoleFx>();
            var systems = new List<ParticleSystem>();
            var dusty = new List<ParticleSystem>();
            FxSpec puff = MoleDust("Poeira", 0f, new Vector2(1f, 2f), new Vector2(0.9f, 1.8f), new Vector2(2f, 6f), 0.62f);
            puff.count = 10;
            puff.shape = ParticleSystemShapeType.Cone;
            puff.angle = 60f;
            puff.radius = 0.7f;
            Under(root.transform, puff, systems, dusty);
            FxSpec splinters = MoleChips("Estilhacos", 0f, 26, new Vector2(0.12f, 0.5f), new Vector2(1f, 2f), new Vector2(3f, 11f));
            splinters.mesh = shard;
            splinters.shape = ParticleSystemShapeType.Cone;
            splinters.angle = 58f;
            splinters.radius = 0.9f;
            splinters.colorA = new Color(0.46f, 0.36f, 0.26f, 0f);
            splinters.colorB = new Color(0.24f, 0.22f, 0.22f, 0f);
            Under(root.transform, splinters, systems);
            Under(root.transform, MoleSparks("Faiscas", 0f, 34, new Vector2(4f, 15f), 62f, 0.7f), systems);
            Under(root.transform, MoleMolten("Brasas", 0f, 5, new Vector2(4f, 11f), 52f, 0.5f), systems);
            fx.systems = systems.ToArray();
            fx.dusty = dusty.ToArray();
            return BuildKit.SavePrefab(root, folder + "/PecaEsmagada.prefab");
        }
    }
}
