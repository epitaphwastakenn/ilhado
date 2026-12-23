using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static class VehicleGroundBuilder
    {
        static readonly Swatch[] armyPaints = { Swatch.ClothOlive, Swatch.ClothKhaki, Swatch.ClothGray, Swatch.ClothWhite };
        static readonly Dictionary<Swatch, Swatch>[] armyTones = { Tone(Swatch.ClothOlive, Swatch.OliveDark, Swatch.OliveLight), Tone(Swatch.ClothKhaki, Swatch.KhakiDark, Swatch.KhakiLight), Tone(Swatch.ClothGray, Swatch.SteelGrayDark, Swatch.SteelGrayLight), Tone(Swatch.ClothWhite, Swatch.WinterShade, Swatch.White) };

        static Dictionary<Swatch, Swatch> Tone(Swatch paint, Swatch dark, Swatch light) => new Dictionary<Swatch, Swatch> { { Swatch.ClothRed, paint }, { Swatch.TimberRed, dark }, { Swatch.MushroomRed, light } };

        static Transform Coat(VehicleForge forge, string part) => forge.Has(part) ? forge.Painted(part, armyPaints, armyTones) : null;

        [MenuItem("Ilhado/Veículos/Montar blindados")]
        public static void Run()
        {
            BuildApc();
            BuildTank();
            BuildLauncher();
            AssetDatabase.SaveAssets();
        }

        public static VehicleStation Autocannon(int seat, int turret, Transform muzzle, Transform barrel)
        {
            return new VehicleStation { title = "Canhão 30 mm", kind = VehicleWeaponKind.Gun, seat = seat, turret = turret, muzzles = new[] { muzzle }, barrels = new[] { barrel }, ammo = "municao_30mm", capacity = 90, interval = 0.2f, clip = 15, reload = 2.6f, damage = 70f, structureDamage = 34f, blastRadius = 1.8f, blastDamage = 26f, speed = 260f, gravity = 0.6f, range = 520f, spread = 0.22f, voice = GunVoice.Autocannon, voicePitch = 1f, voiceVolume = 1.3f, flash = 1f, flashFx = VehicleArmsVfx.AutocannonFlash(), kick = 0.2f, kickReturn = 14f, rock = 0.35f, shake = 0.13f };
        }

        static T Begin<T>(
            out VehicleForge forge,
            string kind,
            string path,
            string title,
            float mass,
            Vector3 center,
            Bounds shape,
            float tilt,
            out Transform handLeft,
            out Transform handRight
        ) where T : VehicleCar
        {
            forge = VehicleForge.Begin<T>(kind, path);
            var car = (T)forge.vehicle;
            car.displayName = title;
            forge.Mass(mass);
            car.centerOfMass = center;
            car.shape = shape;
            Coat(forge, "Corpo");
            Coat(forge, "Chassi");
            forge.Part("Estepe");
            Transform inside = Coat(forge, "Interior");
            if (inside != null) VehicleForge.Shade(inside.GetComponent<Renderer>(), false);
            Transform glass = forge.Part("Vidro", null, forge.glass, false);
            if (glass != null) car.panes = new[] { glass.GetComponent<Renderer>() };
            car.steeringWheel = forge.Steering("Volante", tilt, out handLeft, out handRight);
            car.lampsOn = VehicleBuilder.Lamp(forge, "FarolAceso");
            car.brakeOn = VehicleBuilder.Lamp(forge, "FreioAceso");
            car.reverseOn = VehicleBuilder.Lamp(forge, "ReAceso");
            var inner = new System.Collections.Generic.List<Renderer>();
            if (inside != null) inner.Add(inside.GetComponent<Renderer>());
            inner.Add(car.steeringWheel.GetComponent<Renderer>());
            foreach (string needle in new[] { "PonteiroV", "PonteiroG" })
            {
                Transform made = forge.Part(needle, null, null, false);
                if (made != null) inner.Add(made.GetComponent<Renderer>());
            }
            car.detailed = inner.ToArray();
            return car;
        }

        static void Belted(VehicleForge forge, VehicleTank tank, int frames, float side)
        {
            tank.beltFrames = new Mesh[frames];
            for (int i = 0; i < frames; i++) tank.beltFrames[i] = BuildKit.SaveMesh(forge.model.Part("Esteira" + i).ToMesh("tanque_Esteira" + i), VehicleForge.meshFolder + "/tanque_Esteira" + i + ".asset");
            tank.belts = new MeshFilter[2];
            for (int i = 0; i < 2; i++)
            {
                GameObject belt = BuildKit.NewObject(i == 0 ? "EsteiraE" : "EsteiraD", forge.body, Layers.vehicle);
                belt.transform.localPosition = new Vector3(i == 0 ? -side : side, 0f, 0f);
                BuildKit.AddMesh(belt, tank.beltFrames[0], forge.lit).receiveShadows = true;
                tank.belts[i] = belt.GetComponent<MeshFilter>();
            }
        }

        static VehicleWheel Hidden(VehicleForge forge, string name, Vector3 position, float radius)
        {
            Transform pivot = BuildKit.NewObject(name, forge.body, Layers.vehicle).transform;
            pivot.position = position;
            return new VehicleWheel { pivot = pivot, radius = radius, steers = false, drives = true };
        }

        static void Diesel(VehicleForge forge, Vector3 engine, float pitch, float volume)
        {
            forge.Sound(engine, pitch, volume);
            var audio = forge.root.GetComponent<VehicleAudio>();
            audio.idleSound = SfxId.TractorIdle;
            audio.driveSound = SfxId.TractorDrive;
            audio.idleRange = 48f;
            audio.driveRange = 140f;
        }

        static void Dim(VehicleCar car, float intensity)
        {
            foreach (Light lamp in car.headlights)
            {
                if (lamp != null && lamp.type == LightType.Point) lamp.intensity = intensity;
            }
        }

        static void Armored(VehicleCar car, float health, float armor, float liters)
        {
            car.maxHealth = health;
            car.armor = armor;
            car.enclosed = true;
            car.tankLiters = liters;
            car.tankSeconds = 660f;
            car.freshHealth = new Vector2(0.45f, 0.85f);
            car.freshFuel = new Vector2(0.15f, 0.5f);
            car.blastRadius = 7.5f;
            car.blastDamage = 170f;
            car.blastStructure = 220f;
            car.crashSpeed = 30f;
        }

        static void BuildApc()
        {
            VehicleCar car = Begin<VehicleCar>(out VehicleForge forge, "apc", "TERRA/apc", "Blindado", 9000f, new Vector3(0f, 0.75f, 0f), new Bounds(new Vector3(0f, 1.45f, 0.05f), new Vector3(2.78f, 2.2f, 6.7f)), 30f, out Transform left, out Transform right);
            Armored(car, 2600f, 0.92f, 140f);
            car.wheels = new[] { VehicleBuilder.Wheel(forge, "RodaAE", 0.53f, true, true), VehicleBuilder.Wheel(forge, "RodaAD", 0.53f, true, true), VehicleBuilder.Wheel(forge, "RodaBE", 0.53f, true, true), VehicleBuilder.Wheel(forge, "RodaBD", 0.53f, true, true), VehicleBuilder.Wheel(forge, "RodaCE", 0.53f, false, true), VehicleBuilder.Wheel(forge, "RodaCD", 0.53f, false, true), VehicleBuilder.Wheel(forge, "RodaDE", 0.53f, false, true), VehicleBuilder.Wheel(forge, "RodaDD", 0.53f, false, true) };
            car.topSpeed = 18f;
            car.acceleration = 6.2f;
            car.reverseSpeed = 7f;
            car.offroad = 0.93f;
            car.wheelBase = 2.9f;
            car.steerAngle = 25f;
            car.steerSpeed = 3.8f;
            car.turnRate = 6.5f;
            car.bump = 0.2f;
            car.rideFrequency = 1.8f;
            car.rideDamping = 0.62f;
            car.lateralGrip = 11.5f;
            car.leanHeight = 0.34f;
            car.brakePower = 15f;
            car.fellSpeed = 5f;
            car.fenceSpeed = 2.5f;
            car.wallSpeed = 6f;
            car.fellKeep = 0.9f;
            car.ramWeight = 1.6f;
            forge.Chassis(null, new Vector3(0f, 1.38f, 0.05f), new Vector3(2.72f, 1.16f, 6.5f), 0.36f);
            forge.Chassis(null, new Vector3(0f, 2.42f, -0.55f), new Vector3(1.5f, 0.62f, 1.6f), 0.24f);
            forge.Hull("Casco1", new Vector3(0f, 1.2f, 0.05f), new Vector3(2.74f, 0.6f, 6.5f));
            forge.Hull("Casco2", new Vector3(0f, 1.8f, -0.42f), new Vector3(2.3f, 0.7f, 5.5f));
            forge.Hull("TorreCasco", new Vector3(0f, 2.46f, -0.55f), new Vector3(1.55f, 0.6f, 1.6f));
            forge.Rest(forge.Seat("Motorista", "Assento0", new Vector3(-0.5f, 1.1f, 1.6f), 0f, 8f, false, left, right), 0.77f, 0.58f);
            VehicleSeat gunner = forge.Rest(forge.Seat("Artilheiro", "Assento1", new Vector3(0f, 1.12f, -0.55f), 0f, 5f, false), 0.77f, 0.46f);
            for (int i = 0; i < 6; i++) forge.Rest(forge.Seat("Banco de tropa", "Assento" + (i + 2), new Vector3(i % 2 == 0 ? -0.78f : 0.78f, 1.08f, -1.44f - i / 2 * 0.62f), i % 2 == 0 ? 90f : -90f, 3f, false), 0.77f, 0.42f);
            forge.Trunk("Carga do blindado", 10, 6, new Vector3(0f, 1.35f, -3.26f), new Vector3(1.3f, 0.95f, 0.24f));
            forge.Effects(forge.At("Fumaca", new Vector3(0f, 2.2f, 1.14f)), 1.5f, new Vector3(0f, 0.35f, -2.8f));
            forge.Skids(0.32f, new Vector3(-1.1f, 0f, -1.9f), new Vector3(1.1f, 0f, -1.9f));
            Diesel(forge, new Vector3(0f, 1.2f, 1.6f), 0.94f, 1.1f);
            VehicleBuilder.Headlights(forge, car, 0.93f, 1.31f, 3.32f);
            Dim(car, 0.07f);
            car.chaseHeight = 2.8f;
            car.chaseDistance = 7f;
            VehicleTurret turret = forge.Turret("Torre", "Berco", 1, new Vector2(-180f, 180f), new Vector2(-7f, 52f), 95f, 65f, armyTones);
            Transform barrel = forge.Tinted("Cano", turret.pitch, armyTones);
            Transform muzzle = forge.Spot("Boca", new Vector3(0f, 2.475f, 2.53f), barrel);
            turret.sight = forge.Spot("Luneta", new Vector3(0.4f, 3f, 0.07f), turret.yaw);
            turret.zoomFov = 20f;
            gunner.Ride(turret.yaw);
            forge.Arm(new[] { turret }, Autocannon(1, 0, muzzle, barrel));
            forge.Save();
        }

        static void BuildTank()
        {
            VehicleTank tank = Begin<VehicleTank>(out VehicleForge forge, "tanque", "TERRA/tanque", "Tanque", 26000f, new Vector3(0f, 0.6f, -0.1f), new Bounds(new Vector3(0f, 1.2f, -0.05f), new Vector3(3.44f, 2.2f, 6.5f)), 24f, out Transform left, out Transform right);
            Armored(tank, 4200f, 0.97f, 200f);
            const float side = 1.36f;
            const float drum = 0.43f;
            float[] axles = { 2.02f, 0.68f, -0.66f, -1.98f };
            tank.wheels = new VehicleWheel[8];
            for (int i = 0; i < 8; i++) tank.wheels[i] = Hidden(forge, "Apoio" + i, new Vector3(i % 2 == 0 ? -side : side, drum, axles[i / 2]), drum);
            Belted(forge, tank, 8, side);
            tank.leftWheels = new Transform[8];
            tank.rightWheels = new Transform[8];
            tank.wheelSizes = new[] { 0.4f, 0.4f, 0.4f, 0.4f, 0.4f, 0.4f, 0.35f, 0.37f };
            for (int i = 0; i < 6; i++)
            {
                tank.leftWheels[i] = forge.Part("RodinhaE" + i);
                tank.rightWheels[i] = forge.Part("RodinhaD" + i);
            }
            tank.leftWheels[6] = forge.Part("TensorE");
            tank.rightWheels[6] = forge.Part("TensorD");
            tank.leftWheels[7] = forge.Part("CoroaE");
            tank.rightWheels[7] = forge.Part("CoroaD");
            tank.halfTrack = side;
            tank.linkPitch = 0.22411f;
            tank.topSpeed = 13.5f;
            tank.acceleration = 5.4f;
            tank.reverseSpeed = 7f;
            tank.offroad = 0.97f;
            tank.pivotRate = 62f;
            tank.steerSpeed = 3.4f;
            tank.turnRate = 7.5f;
            tank.bump = 0.13f;
            tank.rideFrequency = 2.5f;
            tank.rideDamping = 0.75f;
            tank.lateralGrip = 15f;
            tank.leanHeight = 0.42f;
            tank.brakePower = 16f;
            tank.steeringTurns = 0.7f;
            tank.fellSpeed = 1.6f;
            tank.fenceSpeed = 0.8f;
            tank.wallSpeed = 2.5f;
            tank.fellKeep = 0.97f;
            tank.crushesRock = true;
            tank.ramWeight = 2.2f;
            forge.Chassis(null, new Vector3(0f, 0.98f, -0.04f), new Vector3(3.36f, 0.86f, 6.3f), 0.34f);
            forge.Chassis(null, new Vector3(0f, 1.8f, -0.45f), new Vector3(2.2f, 0.72f, 3.2f), 0.34f);
            forge.Hull("Casco1", new Vector3(0f, 0.86f, -0.04f), new Vector3(3.4f, 1.06f, 6.2f));
            forge.Hull("TorreCasco", new Vector3(0f, 1.82f, -0.42f), new Vector3(2.2f, 0.72f, 3f));
            forge.Rest(forge.Seat("Motorista", "Assento0", new Vector3(-0.52f, 0.72f, 1.28f), 0f, 14f, false, left, right), 0.57f, 0.52f);
            VehicleSeat gunner = forge.Rest(forge.Seat("Artilheiro", "Assento1", new Vector3(0.4f, 0.86f, -0.42f), 0f, 6f, false), 0.56f, 0.44f);
            forge.Trunk("Carga do tanque", 10, 6, new Vector3(0f, 1.46f, -3.2f), new Vector3(2f, 0.5f, 0.42f));
            forge.Effects(forge.At("Fumaca", new Vector3(0f, 1.55f, -2.4f)), 1.8f, new Vector3(0f, 0.3f, -2.9f));
            forge.Skids(0.5f, new Vector3(-side, 0f, -1.98f), new Vector3(side, 0f, -1.98f));
            tank.treads = tank.skidTrails;
            tank.skidTrails = new TrailRenderer[0];
            Diesel(forge, new Vector3(0f, 1.2f, -2.2f), 0.74f, 1.3f);
            VehicleBuilder.Headlights(forge, tank, 1.3f, 1.26f, 2.68f);
            Dim(tank, 0.035f);
            tank.chaseHeight = 2.8f;
            tank.chaseDistance = 7.6f;
            VehicleTurret turret = forge.Turret("Torre", "Mantelete", 1, new Vector2(-180f, 180f), new Vector2(-6f, 24f), 48f, 26f, armyTones);
            Transform barrel = forge.Tinted("Cano", turret.pitch, armyTones);
            Transform muzzle = forge.Spot("Boca", new Vector3(0f, 1.82f, 5.48f), barrel);
            turret.sight = forge.Spot("Luneta", new Vector3(0.44f, 2.53f, 0.32f), turret.yaw);
            turret.zoomFov = 17f;
            gunner.Ride(turret.yaw);
            var cannon = new VehicleStation { title = "Canhão 120 mm", kind = VehicleWeaponKind.Cannon, seat = 1, turret = 0, muzzles = new[] { muzzle }, barrels = new[] { barrel }, ammo = "obus_tanque", capacity = 16, interval = 4.2f, reload = 4.2f, damage = 520f, structureDamage = 780f, blastRadius = 6f, blastDamage = 260f, speed = 170f, gravity = 0.8f, range = 720f, spread = 0.05f, voice = GunVoice.Tank, voicePitch = 1f, voiceVolume = 1.6f, flash = 1f, flashFx = VehicleArmsVfx.CannonFlash(), kick = 0.5f, kickReturn = 3.6f, rock = 2.4f, shake = 0.75f, tracer = new Color(1f, 0.55f, 0.15f, 1f) };
            forge.Arm(new[] { turret }, cannon);
            forge.Save();
        }

        static void BuildLauncher()
        {
            VehicleLauncher truck = Begin<VehicleLauncher>(out VehicleForge forge, "caminhao_misseis", "TERRA/caminhao_misseis", "Caminhão de Mísseis", 13000f, new Vector3(0f, 0.85f, 0f), new Bounds(new Vector3(0f, 1.65f, 0f), new Vector3(2.7f, 2.6f, 8.6f)), 32f, out Transform left, out Transform right);
            Armored(truck, 1700f, 0.55f, 180f);
            truck.wheels = new[] { VehicleBuilder.Wheel(forge, "RodaAE", 0.57f, true, true), VehicleBuilder.Wheel(forge, "RodaAD", 0.57f, true, true), VehicleBuilder.Wheel(forge, "RodaBE", 0.57f, true, true), VehicleBuilder.Wheel(forge, "RodaBD", 0.57f, true, true), VehicleBuilder.Wheel(forge, "RodaCE", 0.57f, false, true), VehicleBuilder.Wheel(forge, "RodaCD", 0.57f, false, true), VehicleBuilder.Wheel(forge, "RodaDE", 0.57f, false, true), VehicleBuilder.Wheel(forge, "RodaDD", 0.57f, false, true) };
            truck.topSpeed = 16f;
            truck.acceleration = 5.2f;
            truck.reverseSpeed = 5.5f;
            truck.offroad = 0.84f;
            truck.wheelBase = 5f;
            truck.steerAngle = 27f;
            truck.steerSpeed = 3.4f;
            truck.turnRate = 6f;
            truck.bump = 0.2f;
            truck.rideFrequency = 1.8f;
            truck.rideDamping = 0.65f;
            truck.lateralGrip = 10.5f;
            truck.leanHeight = 0.4f;
            truck.brakePower = 13f;
            truck.fellSpeed = 6f;
            truck.fenceSpeed = 3f;
            truck.wallSpeed = 7f;
            forge.Chassis(null, new Vector3(0f, 1.28f, 0f), new Vector3(2.62f, 0.9f, 8.3f), 0.32f);
            forge.Chassis(null, new Vector3(0f, 2.2f, 2.8f), new Vector3(2.4f, 1.4f, 2.7f), 0.36f);
            forge.Hull("Cabine", new Vector3(0f, 1.9f, 3.24f), new Vector3(2.62f, 2f, 1.76f));
            forge.Hull("Gerador", new Vector3(0f, 2f, 1.78f), new Vector3(2.44f, 1.5f, 0.96f));
            forge.Hull("Plataforma", new Vector3(0f, 1.1f, -1.5f), new Vector3(2.62f, 0.6f, 5.6f));
            forge.Rest(forge.Seat("Motorista", "Assento0", new Vector3(-0.62f, 1.62f, 2.92f), 0f, 6f, false, left, right), 1.31f, 0.6f);
            forge.Rest(forge.Seat("Operador de mísseis", "Assento1", new Vector3(0.62f, 1.62f, 2.92f), 0f, 6f, false), 1.31f, 0.6f);
            forge.Trunk("Carga do lançador", 10, 8, new Vector3(1.22f, 1f, 0.8f), new Vector3(0.36f, 0.66f, 0.7f));
            forge.Effects(forge.At("Fumaca", new Vector3(0f, 2.8f, 1.78f)), 1.7f, new Vector3(0f, 0.35f, -3.9f));
            forge.Skids(0.34f, new Vector3(-1.1f, 0f, -3.22f), new Vector3(1.1f, 0f, -3.22f));
            Diesel(forge, new Vector3(0f, 1.7f, 1.8f), 0.84f, 1.15f);
            VehicleBuilder.Headlights(forge, truck, 0.88f, 1.24f, 4.32f);
            truck.chaseHeight = 3.1f;
            truck.chaseDistance = 8.8f;
            VehicleTurret rack = forge.Turret(null, "Braco", 1, new Vector2(0f, 0f), new Vector2(0f, 80f), 0f, 120f, armyTones);
            var stores = new GameObject[2];
            var muzzles = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                stores[i] = forge.Part("Missil" + i, rack.pitch).gameObject;
                muzzles[i] = BuildKit.NewObject("Trilho" + i, rack.pitch, Layers.vehicle).transform;
                muzzles[i].SetPositionAndRotation(stores[i].transform.position, stores[i].transform.rotation);
            }
            truck.legs = forge.Part("Patas");
            truck.cylinder = forge.Part("Cilindro");
            truck.cylinder.position = forge.At("PistaoA", new Vector3(0f, 1.1f, -1.75f));
            truck.rod = forge.Part("Haste");
            truck.rod.position = truck.cylinder.position;
            truck.rodEnd = forge.Spot("PistaoB", new Vector3(0f, 1.5f, -0.55f), rack.pitch);
            var launcher = new VehicleStation { title = "Míssil Tático", kind = VehicleWeaponKind.BallisticMissile, seat = 1, turret = -1, muzzles = muzzles, stores = stores, ammo = "missil_tatico", capacity = 2, interval = 4f, reload = 4f, damage = 0f, structureDamage = 0f, blastRadius = 13f, blastDamage = 420f, speed = 60f, gravity = 0f, range = 1300f, minRange = truck.nearLimit, spread = 0f, missile = VehicleMissileBuilder.Tactical(), voice = GunVoice.Rocket, voicePitch = 0.6f, voiceVolume = 1.2f, flash = 1f, flashFx = VehicleArmsVfx.LaunchBlast(), kick = 0f, rock = 1.2f, shake = 0.8f };
            forge.Arm(new[] { rack }, launcher);
            forge.Save();
        }
    }
}
