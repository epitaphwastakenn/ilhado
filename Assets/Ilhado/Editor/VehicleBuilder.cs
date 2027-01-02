using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class VehicleBuilder
    {
        static readonly Swatch[] townPaints = { Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothYellow, Swatch.ClothWhite, Swatch.PaintGreen, Swatch.PlasterSky, Swatch.ClothBlack };

        [MenuItem("Ilhado/Veículos/Montar")]
        public static void Run()
        {
            BuildCar();
            BuildPickup();
            BuildJeep();
            BuildTruck();
            VehicleHeliBuilder.Run();
            VehicleGroundBuilder.Run();
            AircraftBuilder.Run();
            VehicleFarmBuilder.Run();
            BoatBuilder.Run();
            AssetDatabase.SaveAssets();
        }

        public static void Refresh()
        {
            SetupBuilder.Run();
            ItemBuilder.Run();
            FireBuilder.Run();
            ItemDatabaseBuilder.Run();
            IconBuilder.Run();
            LootBuilder.Run();
            CraftingBuilder.Run();
            PlayerBuilder.Run();
            Run();
            NetworkBuilder.BuildWorldStatePrefab();
            NetworkBuilder.RegisterNetworkPrefabs();
            SceneBuilder.Run();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            BuildTools.BuildWindows();
        }

        public static void ConfigurePlayer(GameObject player)
        {
            if (player.GetComponent<PlayerSeat>() == null) player.AddComponent<PlayerSeat>();
        }

        public static void Configure(VehicleSystem system)
        {
            var found = new List<Vehicle>();
            if (AssetDatabase.IsValidFolder(VehicleForge.prefabFolder))
            {
                foreach (string path in AssetDatabase.FindAssets("t:Prefab", new[] { VehicleForge.prefabFolder }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(path => path, System.StringComparer.Ordinal))
                {
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (prefab != null && prefab.TryGetComponent(out Vehicle vehicle)) found.Add(vehicle);
                }
            }
            system.prefabs = found.ToArray();
            Debug.Log("[Builder] Veículos: " + string.Join(", ", found.Select(vehicle => vehicle.kind)));
        }

        internal static VehicleWheel Wheel(VehicleForge forge, string part, float radius, bool steers, bool drives)
        {
            BlenderPart source = forge.model.Part(part);
            Transform pivot = BuildKit.NewObject(part + "Eixo", forge.body, Layers.vehicle).transform;
            pivot.position = source.pivot;
            Transform spinner = forge.Part(part, pivot);
            return new VehicleWheel { pivot = pivot, spinner = spinner, radius = radius, steers = steers, drives = drives };
        }

        internal static VehicleCar Begin(out VehicleForge forge, string kind, string title, float mass, Vector3 center, Bounds shape, Swatch[] paints, float tilt, out Transform handLeft, out Transform handRight)
        {
            forge = VehicleForge.Begin<VehicleCar>(kind, "VEIC/" + kind);
            var car = (VehicleCar)forge.vehicle;
            car.displayName = title;
            forge.Mass(mass);
            car.centerOfMass = center;
            car.shape = shape;
            forge.Painted("Corpo", paints);
            forge.Painted("Lona", paints);
            forge.Part("Chassi");
            forge.Part("Estepe");
            bool dyed = kind == "jipe" || kind == "caminhao";
            Transform inside = dyed ? forge.Painted("Interior", paints) : forge.Part("Interior", null, null, false);
            inside.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Transform glass = forge.Part("Vidro", null, forge.glass, false);
            if (glass != null) car.panes = new[] { glass.GetComponent<Renderer>() };
            car.steeringWheel = forge.Steering("Volante", tilt, out handLeft, out handRight);
            car.lampsOn = Lamp(forge, "FarolAceso");
            car.brakeOn = Lamp(forge, "FreioAceso");
            car.reverseOn = Lamp(forge, "ReAceso");
            Transform speedNeedle = forge.Part("PonteiroV", null, null, false);
            Transform fuelNeedle = forge.Part("PonteiroG", null, null, false);
            car.detailed = new[] { inside.GetComponent<Renderer>(), car.steeringWheel.GetComponent<Renderer>(), speedNeedle.GetComponent<Renderer>(), fuelNeedle.GetComponent<Renderer>() };
            return car;
        }

        internal static GameObject Lamp(VehicleForge forge, string part)
        {
            Transform lamp = forge.Part(part, null, forge.glow, false);
            if (lamp == null) return null;
            lamp.gameObject.SetActive(false);
            return lamp.gameObject;
        }

        static void BuildCar()
        {
            VehicleCar car = Begin(out VehicleForge forge, "carro", "Carro", 1200f, new Vector3(0f, 0.52f, 0.05f), new Bounds(new Vector3(0f, 1.02f, 0f), new Vector3(1.86f, 1.5f, 4.4f)), townPaints, 24.8f, out Transform left, out Transform right);
            car.wheels = new[] { Wheel(forge, "RodaFE", 0.36f, true, true), Wheel(forge, "RodaFD", 0.36f, true, true), Wheel(forge, "RodaTE", 0.36f, false, true), Wheel(forge, "RodaTD", 0.36f, false, true) };
            forge.Chassis(null, new Vector3(0f, 0.74f, 0f), new Vector3(1.8f, 0.72f, 4.34f), 0.2f);
            forge.Chassis(null, new Vector3(0f, 1.36f, -0.55f), new Vector3(1.42f, 0.76f, 2f), 0.2f);
            forge.Hull("Lataria", new Vector3(0f, 0.64f, 0f), new Vector3(1.86f, 0.64f, 4.36f));
            forge.Hull("Teto", new Vector3(0f, 1.72f, -0.58f), new Vector3(1.4f, 0.12f, 1.86f));
            forge.Rest(forge.Seat("Motorista", "Assento0", new Vector3(-0.42f, 0.56f, 0f), 0f, 12f, false, left, right), 0.32f, 0.62f);
            forge.Rest(forge.Seat("Carona", "Assento1", new Vector3(0.42f, 0.56f, 0f), 0f, 12f, true), 0.32f, 0.62f);
            forge.Rest(forge.Seat("Banco de trás", "Assento2", new Vector3(-0.42f, 0.6f, -0.9f), 0f, 11f, true), 0.32f, 0.46f);
            forge.Rest(forge.Seat("Banco de trás", "Assento3", new Vector3(0.42f, 0.6f, -0.9f), 0f, 11f, true), 0.32f, 0.46f);
            forge.Trunk("Porta-malas", 6, 4, new Vector3(0f, 0.72f, -2.1f), new Vector3(1.6f, 0.66f, 0.42f));
            forge.Effects(forge.At("Fumaca", new Vector3(0f, 0.95f, 1.5f)), 1.1f, new Vector3(0f, 0.25f, -1.7f));
            forge.Skids(0.22f, new Vector3(-0.8f, 0f, -1.32f), new Vector3(0.8f, 0f, -1.32f));
            forge.Sound(new Vector3(0f, 0.7f, 1.4f), 1.08f, 0.9f);
            Headlights(forge, car, 0.57f, 0.71f, 2.2f);
            car.chaseHeight = 1.42f;
            car.chaseDistance = 5.3f;
            forge.Save();
        }

        static void BuildPickup()
        {
            VehicleCar car = Begin(out VehicleForge forge, "picape", "Picape", 1650f, new Vector3(0f, 0.6f, 0.12f), new Bounds(new Vector3(0f, 1.1f, 0f), new Vector3(1.94f, 1.5f, 4.8f)), townPaints, 25f, out Transform left, out Transform right);
            car.feminine = true;
            car.wheels = new[] { Wheel(forge, "RodaFE", 0.41f, true, true), Wheel(forge, "RodaFD", 0.41f, true, true), Wheel(forge, "RodaTE", 0.41f, false, true), Wheel(forge, "RodaTD", 0.41f, false, true) };
            car.maxHealth = 750f;
            car.topSpeed = 22f;
            car.acceleration = 7.6f;
            car.offroad = 0.86f;
            car.wheelBase = 2.9f;
            car.bump = 0.2f;
            car.rideFrequency = 1.75f;
            car.lateralGrip = 12.4f;
            car.tankLiters = 60f;
            forge.Chassis(null, new Vector3(0f, 0.86f, 0f), new Vector3(1.86f, 0.74f, 4.7f), 0.2f);
            forge.Chassis(null, new Vector3(0f, 1.48f, 0.22f), new Vector3(1.5f, 0.78f, 1.4f), 0.2f);
            forge.Hull("Lataria", new Vector3(0f, 0.74f, 0f), new Vector3(1.9f, 0.7f, 4.72f));
            forge.Hull("Teto", new Vector3(0f, 1.81f, 0.02f), new Vector3(1.5f, 0.12f, 0.9f));
            forge.Rest(forge.Seat("Motorista", "Assento0", new Vector3(-0.43f, 0.68f, 0.08f), 0f, 8f, false, left, right), 0.42f, 0.6f);
            forge.Rest(forge.Seat("Carona", "Assento1", new Vector3(0.43f, 0.68f, 0.08f), 0f, 8f, true), 0.42f, 0.6f);
            forge.Rest(forge.Seat("Caçamba", "Assento2", new Vector3(-0.42f, 0.87f, -0.86f), 180f, 12f, true), 0.76f, 0.64f);
            forge.Rest(forge.Seat("Caçamba", "Assento3", new Vector3(0.42f, 0.87f, -0.86f), 180f, 12f, true), 0.76f, 0.64f);
            forge.Trunk("Caixa da caçamba", 8, 6, new Vector3(0f, 0.86f, -2.3f), new Vector3(1.6f, 0.62f, 0.3f));
            forge.Effects(forge.At("Fumaca", new Vector3(0f, 1.08f, 1.7f)), 1.2f, new Vector3(0f, 0.28f, -1.9f));
            forge.Skids(0.25f, new Vector3(-0.82f, 0f, -1.45f), new Vector3(0.82f, 0f, -1.45f));
            forge.Sound(new Vector3(0f, 0.8f, 1.6f), 0.95f, 1f);
            Headlights(forge, car, 0.66f, 0.87f, 2.42f);
            car.chaseHeight = 1.55f;
            car.chaseDistance = 5.7f;
            forge.Save();
        }

        static void BuildJeep()
        {
            VehicleCar car = Begin(out VehicleForge forge, "jipe", "Jipe", 1350f, new Vector3(0f, 0.6f, 0.05f), new Bounds(new Vector3(0f, 1.15f, 0.05f), new Vector3(1.88f, 1.6f, 4f)), new[] { Swatch.ClothOlive, Swatch.ClothKhaki, Swatch.ClothRed, Swatch.ClothYellow, Swatch.ClothWhite, Swatch.PaintGreen }, 27f, out Transform left, out Transform right);
            car.wheels = new[] { Wheel(forge, "RodaFE", 0.43f, true, true), Wheel(forge, "RodaFD", 0.43f, true, true), Wheel(forge, "RodaTE", 0.43f, false, true), Wheel(forge, "RodaTD", 0.43f, false, true) };
            car.maxHealth = 650f;
            car.topSpeed = 23f;
            car.acceleration = 8.4f;
            car.offroad = 0.95f;
            car.wheelBase = 2.4f;
            car.bump = 0.22f;
            car.rideFrequency = 1.7f;
            car.lateralGrip = 12f;
            car.tankLiters = 50f;
            forge.Chassis(null, new Vector3(0f, 0.86f, 0.05f), new Vector3(1.78f, 0.66f, 3.84f), 0.2f);
            forge.Chassis(null, new Vector3(0f, 1.52f, -0.1f), new Vector3(1.4f, 0.74f, 1.2f), 0.24f);
            forge.Hull("Lataria", new Vector3(0f, 0.78f, 0.05f), new Vector3(1.78f, 0.6f, 3.8f));
            forge.Hull("Capo", new Vector3(0f, 1.0f, 1.18f), new Vector3(1.2f, 0.34f, 1.14f));
            forge.Hull("Traseira", new Vector3(0f, 0.95f, -1.8f), new Vector3(1.6f, 0.34f, 0.12f));
            forge.Rest(forge.Seat("Motorista", "Assento0", new Vector3(-0.4f, 0.77f, 0f), 0f, 7f, false, left, right), 0.545f, 0.39f);
            forge.Rest(forge.Seat("Carona", "Assento1", new Vector3(0.4f, 0.77f, 0f), 0f, 7f, true), 0.545f, 0.39f);
            forge.Rest(forge.Seat("Banco de trás", "Assento2", new Vector3(-0.26f, 0.79f, -0.98f), 0f, 9f, true), 0.545f, 0.5f);
            forge.Rest(forge.Seat("Banco de trás", "Assento3", new Vector3(0.26f, 0.79f, -0.98f), 0f, 9f, true), 0.545f, 0.5f);
            forge.Trunk("Bagageiro", 6, 4, new Vector3(0f, 0.9f, -1.92f), new Vector3(1.5f, 0.6f, 0.34f));
            forge.Effects(forge.At("Fumaca", new Vector3(0f, 1.14f, 1.2f)), 1f, new Vector3(0f, 0.28f, -1.6f));
            forge.Skids(0.25f, new Vector3(-0.79f, 0f, -1.2f), new Vector3(0.79f, 0f, -1.2f));
            forge.Sound(new Vector3(0f, 0.9f, 1.2f), 1f, 1f);
            Headlights(forge, car, 0.42f, 0.93f, 1.86f);
            car.chaseHeight = 1.6f;
            car.chaseDistance = 5.2f;
            forge.Save();
        }

        static void BuildTruck()
        {
            VehicleCar car = Begin(out VehicleForge forge, "caminhao", "Caminhão Militar", 4200f, new Vector3(0f, 0.85f, 0f), new Bounds(new Vector3(0f, 1.75f, -0.05f), new Vector3(2.36f, 2.5f, 6.7f)), new[] { Swatch.ClothOlive, Swatch.ClothKhaki, Swatch.ClothGray, Swatch.ClothWhite }, 34f, out Transform left, out Transform right);
            car.wheels = new[] { Wheel(forge, "RodaFE", 0.52f, true, true), Wheel(forge, "RodaFD", 0.52f, true, true), Wheel(forge, "RodaME", 0.52f, false, true), Wheel(forge, "RodaMD", 0.52f, false, true), Wheel(forge, "RodaTE", 0.52f, false, true), Wheel(forge, "RodaTD", 0.52f, false, true) };
            car.maxHealth = 1200f;
            car.topSpeed = 17f;
            car.acceleration = 5.6f;
            car.reverseSpeed = 6f;
            car.offroad = 0.88f;
            car.wheelBase = 3.9f;
            car.steerAngle = 31f;
            car.steerSpeed = 3.6f;
            car.turnRate = 6.5f;
            car.bump = 0.22f;
            car.rideFrequency = 1.7f;
            car.rideDamping = 0.6f;
            car.lateralGrip = 10.5f;
            car.leanHeight = 0.42f;
            car.brakePower = 14f;
            car.tankLiters = 120f;
            forge.Chassis(null, new Vector3(0f, 1.2f, 0f), new Vector3(2.24f, 1.1f, 6.6f), 0.28f);
            forge.Chassis(null, new Vector3(0f, 2.25f, 2.2f), new Vector3(2f, 1.1f, 1.7f), 0.26f);
            forge.Chassis(null, new Vector3(0f, 2.3f, -1.05f), new Vector3(1.8f, 1.1f, 4.2f), 0.4f);
            forge.Hull("Cabine", new Vector3(0f, 1.28f, 2.25f), new Vector3(2.26f, 1f, 1.84f));
            forge.Hull("TetoCabine", new Vector3(0f, 2.74f, 2.12f), new Vector3(2f, 0.18f, 1.6f));
            forge.Hull("Cacamba", new Vector3(0f, 1.24f, -1.09f), new Vector3(2.32f, 0.62f, 4.44f));
            forge.Rest(forge.Seat("Motorista", "Assento0", new Vector3(-0.6f, 1.42f, 1.96f), 0f, 6f, false, left, right), 1.045f, 0.58f);
            forge.Rest(forge.Seat("Carona", "Assento1", new Vector3(0.6f, 1.42f, 1.96f), 0f, 6f, true), 1.045f, 0.58f);
            forge.Seat("Banco da caçamba", "Assento2", new Vector3(-0.84f, 1.62f, -0.35f), 90f, 2f, true);
            forge.Seat("Banco da caçamba", "Assento3", new Vector3(0.84f, 1.62f, -0.35f), -90f, 2f, true);
            forge.Seat("Banco da caçamba", "Assento4", new Vector3(-0.84f, 1.62f, -1.85f), 90f, 2f, true);
            forge.Seat("Banco da caçamba", "Assento5", new Vector3(0.84f, 1.62f, -1.85f), -90f, 2f, true);
            forge.Trunk("Carga do caminhão", 10, 8, new Vector3(0f, 1.24f, -3.3f), new Vector3(2.2f, 0.66f, 0.3f));
            forge.Effects(forge.At("Fumaca", new Vector3(0f, 1.5f, 3.1f)), 1.6f, new Vector3(0f, 0.35f, -2.8f));
            forge.Skids(0.32f, new Vector3(-0.94f, 0f, -2.25f), new Vector3(0.94f, 0f, -2.25f));
            forge.Sound(new Vector3(0f, 1.1f, 2.4f), 0.72f, 1.15f);
            Headlights(forge, car, 0.8f, 1.1f, 3.28f);
            car.chaseHeight = 2.4f;
            car.chaseDistance = 8f;
            forge.Save();
        }

        internal static void Headlights(VehicleForge forge, VehicleCar car, float x, float y, float z)
        {
            Vector3 wheel = car.steeringWheel.position;
            car.headlights = new[] { forge.Headlight("Farol0", new Vector3(-x, y, z), 58f, 130f), forge.Headlight("Farol1", new Vector3(x, y, z), 58f, 130f), forge.Cabin(wheel + new Vector3(0.12f, 0.34f, -0.14f)) };
        }
    }
}
