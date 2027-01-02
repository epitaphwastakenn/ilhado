using System.Collections.Generic;
using System.Reflection;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class BoatLab
    {
        public const string flag = "-naveCasco";

        static readonly List<Vehicle> made = new List<Vehicle>();
        static bool ready;

        public static void Begin()
        {
            made.Clear();
            ready = false;
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) < 0) return;
            SceneManager.sceneLoaded += (scene, mode) => Prepare();
            Prepare();
        }

        static void Prepare()
        {
            NetworkManager network = NetworkManager.Singleton;
            if (ready || network == null || network.IsListening) return;
            ready = true;
            var shelf = new GameObject("Cascos de prova");
            shelf.SetActive(false);
            Object.DontDestroyOnLoad(shelf);
            for (int i = 0; i < BoatBook.all.Length; i++)
            {
                VehicleBoat boat = Build(BoatBook.all[i], shelf.transform, (uint)(890100 + i));
                network.AddNetworkPrefab(boat.gameObject);
                made.Add(boat);
            }
        }

        public static void Join(VehicleSystem system)
        {
            if (made.Count == 0 || system.PrefabOf(BoatBook.row) != null) return;
            var all = new List<Vehicle>(system.prefabs);
            all.AddRange(made);
            system.prefabs = all.ToArray();
        }

        static Transform Point(Transform parent, string name, Vector3 place)
        {
            var point = new GameObject(name);
            point.transform.SetParent(parent, false);
            point.transform.localPosition = place;
            return point.transform;
        }

        static void Box(Transform parent, string name, Vector3 center, Vector3 size, int layer, List<Collider> into)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.layer = layer;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = center;
            part.transform.localScale = size;
            if (into == null) return;
            into.Add(part.GetComponent<Collider>());
            part.GetComponent<MeshRenderer>().enabled = false;
        }

        static VehicleBoat Build(BoatSpec spec, Transform shelf, uint hash)
        {
            var root = new GameObject(spec.kind);
            root.transform.SetParent(shelf, false);
            root.layer = Layers.vehicle;
            var network = root.AddComponent<NetworkObject>();
            network.DontDestroyWithOwner = true;
            typeof(NetworkObject).GetField("GlobalObjectIdHash", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).SetValue(network, hash);
            var sync = root.AddComponent<NetworkTransform>();
            sync.AuthorityMode = NetworkTransform.AuthorityModes.Owner;
            sync.SyncScaleX = sync.SyncScaleY = sync.SyncScaleZ = false;
            sync.UseQuaternionSynchronization = true;
            sync.UseUnreliableDeltas = true;
            sync.PositionThreshold = 0.004f;
            sync.RotAngleThreshold = 0.08f;
            var rigid = root.AddComponent<Rigidbody>();
            rigid.mass = spec.mass;
            rigid.linearDamping = 0.02f;
            rigid.isKinematic = true;
            var boat = root.AddComponent<VehicleBoat>();
            BoatRig.Fill(boat, spec);
            var chassis = new List<Collider>();
            float tall = spec.draft + spec.board;
            Box(root.transform, "Chassi", new Vector3(0f, spec.board - tall * 0.5f, -spec.length * 0.08f), new Vector3(spec.beam, tall, spec.length * 0.84f), Layers.vehicle, chassis);
            Box(root.transform, "ChassiProa", new Vector3(0f, spec.board - tall * 0.35f, spec.length * 0.38f), new Vector3(spec.beam * 0.5f, tall * 0.7f, spec.length * 0.24f), Layers.vehicle, chassis);
            var slick = new PhysicsMaterial { dynamicFriction = 0.12f, staticFriction = 0.12f, frictionCombine = PhysicsMaterialCombine.Minimum, bounciness = 0.04f };
            foreach (Collider part in chassis) part.sharedMaterial = slick;
            boat.chassis = chassis.ToArray();
            var hull = new GameObject("Casco") { layer = Layers.vehicleHull };
            hull.transform.SetParent(root.transform, false);
            boat.hull = hull.AddComponent<Rigidbody>();
            boat.hull.isKinematic = true;
            float rail = spec.deck ? 0.5f : 0.2f;
            float floor = spec.deck ? spec.board - 0.35f : 0.1f;
            Box(hull.transform, "Piso", new Vector3(0f, floor - 0.15f, 0f), new Vector3(spec.beam, 0.3f, spec.length), Layers.vehicleHull, null);
            for (int side = -1; side <= 1; side += 2)
            {
                Box(hull.transform, "Borda", new Vector3(side * (spec.beam * 0.5f - 0.05f), (floor + spec.board) * 0.5f + rail * 0.5f, 0f), new Vector3(0.1f, spec.board - floor + rail, spec.length), Layers.vehicleHull, null);
                Box(hull.transform, "Ponta", new Vector3(0f, (floor + spec.board) * 0.5f + rail * 0.5f, side * (spec.length * 0.5f - 0.05f)), new Vector3(spec.beam, spec.board - floor + rail, 0.1f), Layers.vehicleHull, null);
            }
            var seats = new List<VehicleSeat>();
            for (int i = 0; i < spec.seats; i++)
            {
                float x = spec.kind == BoatBook.ski || i == 0 ? 0f : (i % 2 == 0 ? 0.28f : -0.28f) * spec.beam;
                Transform anchor = Point(root.transform, "Assento" + i, new Vector3(x, floor + 0.45f, spec.length * (0.12f - 0.17f * ((i + 1) / 2))));
                Transform footLeft = Point(anchor, "PeE", new Vector3(-0.14f, -0.36f, 0.5f));
                Transform footRight = Point(anchor, "PeD", new Vector3(0.14f, -0.36f, 0.5f));
                seats.Add(new VehicleSeat { title = i == 0 ? "Leme" : "Banco", anchor = anchor, footLeft = footLeft, footRight = footRight, armed = i > 0, recline = 4f });
            }
            boat.seats = seats.ToArray();
            boat.bow = Point(root.transform, "Proa", new Vector3(0f, spec.board, spec.length * 0.5f));
            boat.stern = Point(root.transform, "Popa", new Vector3(0f, 0f, -spec.length * 0.48f));
            boat.cleats = new[] { Point(root.transform, "Amarra0", new Vector3(-spec.beam * 0.45f, spec.board, spec.length * 0.35f)), Point(root.transform, "Amarra1", new Vector3(spec.beam * 0.45f, spec.board, spec.length * 0.35f)) };
            if (spec.deck)
            {
                boat.stands = new[] { Point(root.transform, "Pe0", new Vector3(spec.beam * 0.28f, floor, -spec.length * 0.1f)), Point(root.transform, "Pe1", new Vector3(-spec.beam * 0.28f, floor, spec.length * 0.25f)) };
                if (spec.kind == BoatBook.trawler)
                {
                    boat.bunk = Point(root.transform, "Cama", new Vector3(-spec.beam * 0.25f, floor + 0.3f, spec.length * 0.32f));
                }
            }
            GameObject chest = GameObject.CreatePrimitive(PrimitiveType.Cube);
            chest.name = "PortaMalas";
            chest.layer = Layers.vehicleHull;
            chest.transform.SetParent(hull.transform, false);
            chest.transform.localPosition = new Vector3(0f, floor + 0.2f, -spec.length * 0.42f);
            chest.transform.localScale = new Vector3(spec.beam * 0.5f, 0.4f, 0.5f);
            var trunk = chest.AddComponent<VehicleTrunk>();
            trunk.vehicle = boat;
            trunk.title = "Baú";
            trunk.width = spec.trunkWidth;
            trunk.height = spec.trunkHeight;
            boat.trunk = trunk;
            return boat;
        }
    }
}
