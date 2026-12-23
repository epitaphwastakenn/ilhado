using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class VehicleFarmBuilder
    {
        static readonly Swatch[] tractorPaints = { Swatch.ClothRed, Swatch.ClothGreen, Swatch.ClothYellow, Swatch.ClothBlue };
        static readonly Swatch[] combinePaints = { Swatch.ClothRed, Swatch.ClothYellow, Swatch.ClothGreen };

        static Transform Painted(VehicleForge forge, string part, Swatch[] paints, Transform parent = null)
        {
            var swaps = new Dictionary<Swatch, Swatch>[paints.Length];
            for (int i = 0; i < paints.Length; i++)
            {
                bool yellow = paints[i] == Swatch.ClothYellow;
                Swatch dark = yellow ? Swatch.BlossomYellowDark : PoiTones.Dark(paints[i]);
                Swatch light = yellow ? Swatch.Gold : PoiTones.Light(paints[i]);
                swaps[i] = new Dictionary<Swatch, Swatch> { { Swatch.ClothRed, paints[i] }, { PoiTones.Dark(Swatch.ClothRed), dark }, { PoiTones.Light(Swatch.ClothRed), light } };
            }
            return forge.Painted(part, paints, swaps, parent);
        }

        [MenuItem("Ilhado/Veículos/Montar trator e colheitadeira")]
        public static void Run()
        {
            BuildTractor();
            BuildCombine();
        }

        static VehicleWheel Wheel(VehicleForge forge, string part, float radius, bool steers, bool drives, bool trails = false)
        {
            BlenderPart source = forge.model.Part(part);
            Transform pivot = BuildKit.NewObject(part + "Eixo", forge.body, Layers.vehicle).transform;
            pivot.position = source.pivot;
            Transform spinner = forge.Part(part, pivot);
            return new VehicleWheel { pivot = pivot, spinner = spinner, radius = radius, steers = steers, drives = drives, trails = trails };
        }

        static GameObject Lamp(VehicleForge forge, string part, Transform parent = null)
        {
            Transform lamp = forge.Part(part, parent, forge.glow, false);
            if (lamp == null) return null;
            lamp.gameObject.SetActive(false);
            return lamp.gameObject;
        }

        static T Begin<T>(
            out VehicleForge forge,
            string kind,
            string title,
            float mass,
            Vector3 center,
            Bounds shape,
            Swatch[] paints,
            float tilt,
            out Transform left,
            out Transform right) where T : VehicleFarm
        {
            forge = VehicleForge.Begin<T>(kind, "FAZENDA/" + kind);
            var farm = (T)forge.vehicle;
            farm.displayName = title;
            forge.Mass(mass);
            farm.centerOfMass = center;
            farm.shape = shape;
            Painted(forge, "Corpo", paints);
            Painted(forge, "Chassi", paints);
            Transform inside = Painted(forge, "Interior", paints);
            inside.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            Transform glass = forge.Part("Vidro", null, forge.glass, false);
            if (glass != null) farm.panes = new[] { glass.GetComponent<Renderer>() };
            farm.steeringWheel = forge.Steering("Volante", tilt, out left, out right);
            farm.lampsOn = Lamp(forge, "FarolAceso");
            farm.brakeOn = Lamp(forge, "FreioAceso");
            farm.beaconOn = Lamp(forge, "GiroAceso");
            Transform speedNeedle = forge.Part("PonteiroV", null, null, false);
            Transform fuelNeedle = forge.Part("PonteiroG", null, null, false);
            farm.detailed = new[] { inside.GetComponent<Renderer>(), farm.steeringWheel.GetComponent<Renderer>(), speedNeedle.GetComponent<Renderer>(), fuelNeedle.GetComponent<Renderer>() };
            return farm;
        }

        static void Diesel(VehicleForge forge, Vector3 engine, float pitch, float volume)
        {
            forge.Sound(engine, pitch, volume);
            var audio = forge.root.GetComponent<VehicleAudio>();
            audio.idleSound = SfxId.TractorIdle;
            audio.driveSound = SfxId.TractorDrive;
            audio.idleRange = 45f;
        }

        static Light Beacon(VehicleForge forge, Vector3 position, float range)
        {
            Transform holder = BuildKit.NewObject("LuzGiro", forge.body, Layers.vehicle).transform;
            holder.position = position;
            var lamp = holder.gameObject.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.range = range;
            lamp.intensity = 3f;
            lamp.color = new Color(1f, 0.56f, 0.16f, 1f);
            lamp.shadows = LightShadows.None;
            lamp.enabled = false;
            return lamp;
        }

        static void Headlights(VehicleForge forge, VehicleFarm farm, Vector3 point, float range, float power, float pitch)
        {
            Light left = forge.Headlight("Farol0", new Vector3(-point.x, point.y, point.z), range, power);
            Light right = forge.Headlight("Farol1", point, range, power);
            left.transform.localRotation = right.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            farm.headlights = new[] { left, right, forge.Cabin(farm.steeringWheel.position + new Vector3(0f, 0.34f, -0.16f)) };
        }

        static void BuildTractor()
        {
            VehicleFarm car = Begin<VehicleFarm>(out VehicleForge forge, "trator", "Trator", 3600f, new Vector3(0f, 0.6f, -0.1f), new Bounds(new Vector3(0f, 1.28f, -0.12f), new Vector3(2.3f, 2.1f, 4.6f)), tractorPaints, 40f, out Transform left, out Transform right);
            car.wheels = new[] { Wheel(forge, "RodaFE", 0.5f, true, true), Wheel(forge, "RodaFD", 0.5f, true, true), Wheel(forge, "RodaTE", 0.8f, false, true), Wheel(forge, "RodaTD", 0.8f, false, true) };
            car.maxHealth = 1100f;
            car.topSpeed = 11.5f;
            car.acceleration = 5.6f;
            car.reverseSpeed = 5.5f;
            car.brakePower = 12f;
            car.offroad = 0.97f;
            car.climb = 0.95f;
            car.steep = new Vector2(0.44f, 0.6f);
            car.fellSpeed = 3.2f;
            car.fenceSpeed = 1.5f;
            car.wallSpeed = 1.5f;
            car.wheelBase = 2.24f;
            car.steerAngle = 40f;
            car.steerSpeed = 3.4f;
            car.steeringTurns = 1.15f;
            car.turnRate = 7f;
            car.lateralGrip = 13.5f;
            car.leanHeight = 0.36f;
            car.bump = 0.16f;
            car.rideFrequency = 2f;
            car.rideDamping = 0.65f;
            car.ramWeight = 1.2f;
            car.crashSpeed = 24f;
            car.crashWear = 0.35f;
            car.tankLiters = 70f;
            car.tankSeconds = 900f;
            forge.Chassis(null, new Vector3(0f, 0.98f, 1.02f), new Vector3(0.86f, 0.92f, 2.3f), 0.18f);
            forge.Chassis(null, new Vector3(0f, 1.14f, -0.9f), new Vector3(2.16f, 1.06f, 1.9f), 0.3f);
            forge.Chassis(null, new Vector3(0f, 2.36f, -0.52f), new Vector3(1.4f, 0.4f, 1.9f), 0.12f);
            forge.Chassis(null, new Vector3(0f, 0.84f, -2.24f), new Vector3(1.24f, 0.62f, 0.56f), 0.1f);
            forge.Hull("Motor", new Vector3(0f, 1.0f, 1.1f), new Vector3(0.74f, 0.96f, 1.9f));
            forge.Hull("ParaLamaE", new Vector3(-0.87f, 1.1f, -0.92f), new Vector3(0.56f, 1.3f, 1.8f));
            forge.Hull("ParaLamaD", new Vector3(0.87f, 1.1f, -0.92f), new Vector3(0.56f, 1.3f, 1.8f));
            forge.Hull("Piso", new Vector3(0f, 0.74f, -0.3f), new Vector3(1.2f, 0.3f, 1.4f));
            forge.Hull("Capota", new Vector3(0f, 2.56f, -0.5f), new Vector3(1.5f, 0.12f, 1.9f));
            forge.Rest(forge.Seat("Motorista", "Assento0", new Vector3(0f, 1.28f, -0.64f), 0f, 5f, false, left, right), 0.87f, 0.52f);
            forge.Trunk("Caixa do trator", 6, 4, new Vector3(0f, 0.72f, -2.26f), new Vector3(1.3f, 0.6f, 0.6f)).masculine = false;
            forge.Effects(forge.At("Fumaca", new Vector3(0f, 1.42f, 1.3f)), 1.1f, new Vector3(0f, 0.25f, -1.5f));
            forge.Skids(0.4f, new Vector3(-0.9f, 0f, -0.92f), new Vector3(0.9f, 0f, -0.92f));
            Diesel(forge, new Vector3(0f, 1f, 1.1f), 1f, 1f);
            Headlights(forge, car, new Vector3(0.2f, 1.2f, 2f), 52f, 120f, -2f);
            car.beaconLight = Beacon(forge, new Vector3(0f, 2.86f, -1.04f), 7f);
            car.beaconPower = 2f;
            car.chaseHeight = 2f;
            car.chaseDistance = 6f;
            car.chasePitch = 12f;
            forge.Save();
        }

        static void BuildCombine()
        {
            VehicleHarvester car = Begin<VehicleHarvester>(out VehicleForge forge, "colheitadeira", "Colheitadeira", 8200f, new Vector3(0f, 1.05f, 0.35f), new Bounds(new Vector3(0f, 1.75f, -0.2f), new Vector3(2.8f, 3.2f, 6.2f)), combinePaints, 42f, out Transform left, out Transform right);
            car.feminine = true;
            car.wheels = new[] { Wheel(forge, "RodaFE", 0.86f, false, true), Wheel(forge, "RodaFD", 0.86f, false, true), Wheel(forge, "RodaTE", 0.54f, true, false, true), Wheel(forge, "RodaTD", 0.54f, true, false, true) };
            car.maxHealth = 1900f;
            car.topSpeed = 9.4f;
            car.acceleration = 4.2f;
            car.reverseSpeed = 4.5f;
            car.brakePower = 11f;
            car.offroad = 0.96f;
            car.climb = 0.5f;
            car.steep = new Vector2(0.58f, 0.74f);
            car.fellSpeed = 4f;
            car.fellWidth = 4.7f;
            car.noseReach = 4.5f;
            car.fenceSpeed = 0.8f;
            car.wallSpeed = 1.5f;
            car.wheelBase = 3.4f;
            car.steerAngle = 38f;
            car.steerSpeed = 2.8f;
            car.steeringTurns = 1.15f;
            car.turnRate = 5.5f;
            car.lateralGrip = 12f;
            car.leanHeight = 0.7f;
            car.bump = 0.2f;
            car.rideFrequency = 1.8f;
            car.rideDamping = 0.7f;
            car.ramWeight = 1.4f;
            car.crashSpeed = 26f;
            car.crashWear = 0.35f;
            car.tankLiters = 140f;
            car.tankSeconds = 840f;
            car.blastRadius = 7f;
            car.blastDamage = 130f;
            Transform hinge = BuildKit.NewObject("EixoPlataforma", forge.body, Layers.vehicle).transform;
            hinge.position = forge.At("Engate", new Vector3(0f, 1.46f, 1.3f));
            car.head = hinge;
            Painted(forge, "Plataforma", combinePaints, hinge);
            car.reel = forge.Part("Molinete", hinge);
            car.auger = forge.Part("Caracol", hinge);
            car.knife = forge.Part("Facas", hinge);
            car.chopper = forge.Part("Picador");
            car.screen = forge.Part("Tela");
            car.alarmOn = Lamp(forge, "AlertaAceso", hinge);
            car.stained = new[] { car.reel.GetComponent<Renderer>(), car.auger.GetComponent<Renderer>(), car.knife.GetComponent<Renderer>() };
            car.bodyShape = car.shape;
            car.headShape = new Bounds(new Vector3(0f, 0.85f, 3.85f), new Vector3(4.8f, 1.5f, 1.9f));
            var blades = new Bounds(new Vector3(0f, 0.86f, 3.86f), new Vector3(4.56f, 1.6f, 1.75f));
            car.bladeCenter = blades.center - hinge.position;
            car.bladeHalf = blades.extents;
            forge.Chassis(null, new Vector3(0f, 1.85f, -0.95f), new Vector3(2.62f, 1.6f, 4.3f), 0.35f);
            forge.Chassis(null, new Vector3(0f, 2.55f, 1.55f), new Vector3(2.0f, 1.7f, 1.6f), 0.25f);
            forge.Chassis(null, new Vector3(0f, 3.05f, -0.4f), new Vector3(2.5f, 0.7f, 2.2f), 0.2f);
            forge.Chassis(null, new Vector3(0f, 1.12f, 3.68f), new Vector3(4.74f, 0.72f, 1.96f), 0.26f);
            forge.Hull("Casco", new Vector3(0f, 1.74f, -1.4f), new Vector3(2.6f, 1.36f, 3.6f));
            forge.Hull("Graneleiro", new Vector3(0f, 2.86f, -0.46f), new Vector3(2.7f, 0.96f, 2.2f));
            forge.Hull("PisoCabine", new Vector3(0f, 1.66f, 1.5f), new Vector3(2.9f, 0.3f, 2.2f));
            forge.Hull("TetoCabine", new Vector3(0f, 3.4f, 1.8f), new Vector3(2.0f, 0.2f, 1.8f));
            forge.Hull("RodaE", new Vector3(-1.16f, 0.86f, 1.3f), new Vector3(0.56f, 1.3f, 1.4f));
            forge.Hull("RodaD", new Vector3(1.16f, 0.86f, 1.3f), new Vector3(0.56f, 1.3f, 1.4f));
            forge.Hull("Alimentador", new Vector3(0f, 1.02f, 2.15f), new Vector3(1.1f, 0.7f, 1.4f));
            forge.Hull("CostasPlataforma", new Vector3(0f, 0.74f, 2.92f), new Vector3(4.7f, 1.0f, 0.16f));
            forge.Rest(forge.Seat("Motorista", "Assento0", new Vector3(0.18f, 2.24f, 1.34f), 0f, 6f, false, left, right), 1.83f, 0.5f);
            forge.Rest(forge.Seat("Carona", "Assento1", new Vector3(-0.52f, 2.22f, 1.28f), 0f, 6f, true), 1.83f, 0.46f);
            forge.Trunk("Caixa de ferramentas", 8, 6, new Vector3(-1.1f, 0.86f, -0.55f), new Vector3(0.6f, 0.5f, 1.36f)).masculine = false;
            forge.Effects(forge.At("Fumaca", new Vector3(0f, 2.8f, -2f)), 1.7f, new Vector3(0f, 0.35f, -2.4f));
            forge.Skids(0.5f, new Vector3(-1.16f, 0f, 1.3f), new Vector3(1.16f, 0f, 1.3f));
            Diesel(forge, new Vector3(0f, 2.3f, -1.8f), 0.82f, 1.1f);
            Headlights(forge, car, new Vector3(0.45f, 3.4f, 2.82f), 62f, 170f, 14f);
            car.beaconLight = Beacon(forge, new Vector3(0f, 3.95f, 1.16f), 11f);
            car.chaseHeight = 3.3f;
            car.chaseDistance = 9f;
            car.chasePitch = 15f;
            HarvestEffects(forge, car, hinge);
            forge.Save();
        }

        static Mesh Straw()
        {
            var kit = new MeshKit();
            kit.Box(Vector3.zero, new Vector3(0.15f, 0.05f, 1f), Swatch.White);
            return BuildKit.SaveMesh(kit.ToMesh("Palha"), VehicleForge.meshFolder + "/Palha.asset");
        }

        static void Carried(ParticleSystem system, float share)
        {
            ParticleSystem.MainModule main = system.main;
            main.emitterVelocityMode = ParticleSystemEmitterVelocityMode.Custom;
            ParticleSystem.InheritVelocityModule inherit = system.inheritVelocity;
            inherit.enabled = true;
            inherit.mode = ParticleSystemInheritVelocityMode.Initial;
            inherit.curve = share;
        }

        static void HarvestEffects(VehicleForge forge, VehicleHarvester car, Transform hinge)
        {
            Mesh straw = Straw();
            var shard = AssetDatabase.LoadAssetAtPath<Mesh>(AssetPaths.meshes + "/Fogo/Lasca.asset");
            var hay = new Color(0.93f, 0.77f, 0.4f, 0f);
            var dry = new Color(0.72f, 0.56f, 0.27f, 0f);
            var leaf = new Color(0.5f, 0.68f, 0.26f, 0f);
            var flesh = new Color(0.72f, 0.12f, 0.12f, 0f);
            var dark = new Color(0.34f, 0.06f, 0.07f, 0f);
            AnimationCurve hold = FxParticles.Curve((0f, 1f), (0.86f, 1f), (1f, 0f));
            Vector3 chute = forge.At("Palha", new Vector3(0f, 1.05f, -3.45f));
            car.strawFx = FxParticles.Add(forge.root.transform, new FxSpec { name = "Palha", kind = FxKind.Chunk, material = FireMaterials.chunk, mesh = straw, loop = true, rate = 30f, limit = 340, life = new Vector2(1.2f, 2.4f), speed = new Vector2(2.4f, 5.4f), size = new Vector2(0.16f, 0.42f), shape = ParticleSystemShapeType.Box, shapeScale = new Vector3(1.6f, 0.2f, 0.1f), shapeTurn = new Vector3(188f, 0f, 0f), scatter = 0.22f, position = chute, gravity = 0.9f, spin = new Vector2(-420f, 420f), collide = true, bounce = 0.05f, colorA = hay, colorB = dry, grow = hold, drag = 0.06f, dragSpeed = 1.4f });
            car.cutFx = FxParticles.Add(hinge, new FxSpec { name = "Corte", kind = FxKind.Chunk, material = FireMaterials.chunk, mesh = straw, loop = true, rate = 60f, limit = 200, life = new Vector2(0.45f, 1f), speed = new Vector2(1.6f, 4.6f), size = new Vector2(0.14f, 0.36f), shape = ParticleSystemShapeType.Box, shapeScale = new Vector3(4.3f, 0.2f, 0.5f), shapeTurn = new Vector3(-80f, 0f, 0f), scatter = 0.35f, position = car.bladeCenter + new Vector3(0f, -0.2f, 0.2f), gravity = 1.1f, spin = new Vector2(-600f, 600f), colorA = hay, colorB = leaf, grow = hold });
            car.shredFx = FxParticles.Add(forge.root.transform, new FxSpec { name = "Retalhos", kind = FxKind.Chunk, material = FireMaterials.chunk, mesh = shard, loop = false, rate = 0f, limit = 160, life = new Vector2(0.9f, 1.8f), speed = new Vector2(3f, 9f), size = new Vector2(0.07f, 0.22f), shape = ParticleSystemShapeType.Cone, angle = 50f, radius = 0.35f, shapeTurn = new Vector3(-90f, 0f, 0f), gravity = 1.9f, spin = new Vector2(-700f, 700f), collide = true, bounce = 0.2f, colorA = flesh, colorB = dark, grow = hold });
            car.mistFx = FxParticles.Add(forge.root.transform, new FxSpec { name = "Nevoa", kind = FxKind.Volume, material = FireMaterials.drift, loop = false, rate = 0f, limit = 60, life = new Vector2(0.45f, 0.95f), speed = new Vector2(0.6f, 2.4f), size = new Vector2(0.5f, 1.1f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-40f, 40f), radius = 0.35f, colorA = new Color(0.62f, 0.08f, 0.09f, 1f), colorB = new Color(0.42f, 0.05f, 0.06f, 1f), framePower = 0.85f, fade = FxParticles.Alpha((0f, 0f), (0.1f, 0.7f), (0.5f, 0.35f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.5f), (1f, 1.7f)), drag = 0.14f, dragSpeed = 0.5f, fireLight = 0.3f, fudge = -1f });
            car.spitFx = FxParticles.Add(forge.root.transform, new FxSpec { name = "Restos", kind = FxKind.Chunk, material = FireMaterials.chunk, mesh = shard, loop = true, rate = 40f, limit = 120, life = new Vector2(1.1f, 2.2f), speed = new Vector2(3f, 6.5f), size = new Vector2(0.06f, 0.2f), shape = ParticleSystemShapeType.Box, shapeScale = new Vector3(1.4f, 0.2f, 0.1f), shapeTurn = new Vector3(192f, 0f, 0f), scatter = 0.25f, position = chute, gravity = 1.4f, spin = new Vector2(-600f, 600f), collide = true, bounce = 0.12f, colorA = flesh, colorB = hay, grow = hold });
            Carried(car.cutFx, 0.92f);
            Carried(car.shredFx, 0.7f);
            Carried(car.mistFx, 0.8f);
        }
    }
}
