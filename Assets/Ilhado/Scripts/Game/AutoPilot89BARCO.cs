using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot89BARCO
    {
        static AutoPilot pilot;
        static PlayerAgent me;
        static Vector2 stick;

        static readonly Dictionary<string, Vector3[]> walks = new Dictionary<string, Vector3[]>
        {
            { "porao", new[] { new Vector3(0.5f, 0.95f, -0.3f), new Vector3(0f, 0.95f, -0.45f), new Vector3(0f, -1.1f, -2.9f), new Vector3(0f, -1.17f, -4.1f), new Vector3(0f, -1.1f, -2.9f), new Vector3(0f, 0.95f, -0.3f) } },
            { "timao", new[] { new Vector3(0.48f, 0.95f, -0.3f), new Vector3(0.48f, 0.95f, 0.5f), new Vector3(0.1f, 0.95f, 0.85f), new Vector3(0.48f, 0.95f, 0.5f), new Vector3(0.48f, 0.95f, -0.3f) } },
            { "proa", new[] { new Vector3(-1.4f, 0.95f, -0.9f), new Vector3(-1.5f, 0.95f, 1.5f), new Vector3(-1.45f, 0.95f, 2.7f), new Vector3(-1.3f, 1.5f, 3.7f), new Vector3(0.9f, 1.5f, 3.9f) } },
            { "popa", new[] { new Vector3(-1.4f, 0.95f, -0.9f), new Vector3(-0.95f, 0.95f, -3.9f), new Vector3(0.9f, 0.95f, -3.9f), new Vector3(1.3f, 0.95f, -1f) } },
            { "cabine", new[] { new Vector3(0f, 0.24f, -1.8f), new Vector3(0f, 0.24f, -1.1f), new Vector3(0f, -0.44f, 0f), new Vector3(0f, -0.44f, 0.95f), new Vector3(0f, -0.44f, 0f), new Vector3(0f, 0.24f, -1.3f) } },
            { "passeio", new[] { new Vector3(-0.72f, 0.66f, -1.6f), new Vector3(-1.25f, 0.96f, -0.8f), new Vector3(-1.27f, 0.96f, 0.9f), new Vector3(-1.05f, 1.05f, 2.5f), new Vector3(0f, 1.05f, 3f) } }
        };

        public static void Register()
        {
            stick = Vector2.zero;
            AutoPilot.RegisterMode("barcoFotos", (owner, player, t) =>
            {
                GameInput.simulatedMove = stick;
                if (t < 2f || !owner.Once("barcoFotos")) return;
                pilot = owner;
                me = player;
                owner.Once("timeout");
                owner.StartCoroutine(Run());
            });
        }

        static WaitForSeconds Wait(float seconds) => new WaitForSeconds(seconds);

        static void Photo(VehicleBoat boat, string name, Vector3 eye, Vector3 target, float view) => AutoPilot5Q.Photo(pilot, name, boat.transform.TransformPoint(eye), boat.transform.TransformPoint(target), view, 960, 540);

        static IEnumerator Run()
        {
            string only = AutoPilot.Arg(System.Environment.GetCommandLineArgs(), "-barcoSo", string.Empty);
            me.vitals.godMode = true;
            AutoPilot89NAVE.FindSea(out Vector3 sea, out float yaw);
            SetHour(10.5f);
            bool walking = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-barcoAnda") >= 0;
            foreach (BoatSpec spec in BoatBook.all)
            {
                if (only.Length > 0 && !only.Contains(spec.kind)) continue;
                yield return walking ? Steps(spec, sea, yaw) : Look(spec, sea, yaw);
            }
            stick = Vector2.zero;
            yield return Wait(0.5f);
            pilot.Leave();
        }

        static IEnumerator Look(BoatSpec spec, Vector3 sea, float yaw)
        {
            string id = spec.kind;
            var boat = (VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(id, sea, yaw);
            if (boat == null) yield break;
            Recast(boat);
            me.motor.Teleport(sea + Vector3.up * (spec.board + 1.2f), yaw);
            yield return Wait(0.2f);
            me.seat.ServerEnter(boat, 0);
            yield return Wait(2f);
            float low = 0f;
            float tilt = 0f;
            float pitch = 0f;
            int count = 0;
            for (float t = 0f; t < 4f; t += Time.deltaTime)
            {
                Vector3 here = boat.transform.position;
                low += here.y - VehicleBoat.SurfaceAt(here.x, here.z);
                tilt += Mathf.DeltaAngle(0f, boat.transform.eulerAngles.z);
                pitch += Mathf.DeltaAngle(0f, boat.transform.eulerAngles.x);
                count++;
                yield return null;
            }
            pilot.Note($"{id}: linha {low / count:0.00} m, rola {tilt / count:0.0}, arfa {pitch / count:0.0}");
            float size = spec.length;
            float eye = spec.board + 0.9f;
            foreach (Biome biome in new[] { Biome.Tundra, Biome.Desert, Biome.Island })
            {
                boat.skin.Show(biome);
                yield return null;
                Photo(boat, $"{id}_{biome}", new Vector3(size * 0.85f, size * 0.28f + 0.5f, size * 0.75f), new Vector3(0f, spec.board * 0.6f, 0f), 46f);
            }
            Photo(boat, id + "_popa", new Vector3(-size * 0.6f, size * 0.3f + 0.8f, -size * 0.85f), new Vector3(0f, spec.board * 0.5f, 0f), 46f);
            Photo(boat, id + "_cima", new Vector3(0.1f, size * 0.75f + 1f, -size * 0.45f), new Vector3(0f, 0f, 0f), 50f);
            Vector3 seat = boat.transform.InverseTransformPoint(boat.seats[0].anchor.position);
            Photo(boat, id + "_sentado", seat + new Vector3(-1.1f, 0.75f, 1.1f), seat + new Vector3(0f, 0.1f, 0.25f), 62f);
            Photo(boat, id + "_sentado2", seat + new Vector3(0.75f, 0.9f, -0.9f), seat + new Vector3(0f, 0.15f, 0.4f), 62f);
            me.motor.Face(boat.transform.eulerAngles.y, -8f);
            if (me.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            yield return Wait(1f);
            pilot.Shot(id + "_p1");
            yield return Wait(0.3f);
            me.motor.Face(boat.transform.eulerAngles.y, 30f);
            yield return Wait(0.4f);
            pilot.Shot(id + "_p1baixo");
            yield return Wait(0.3f);
            GameInput.SimulatePress(GameButton.Perspective);
            yield return Wait(1.2f);
            me.motor.Face(boat.transform.eulerAngles.y, -10f);
            stick = new Vector2(0.2f, 1f);
            yield return Wait(spec.deck ? 7f : 3.5f);
            pilot.Shot(id + "_p3");
            yield return Wait(0.3f);
            stick = Vector2.zero;
            if (id == BoatBook.row)
            {
                for (float t = 0f; t < 2.4f; t += 0.6f)
                {
                    stick = Vector2.up;
                    yield return Wait(0.6f);
                    Photo(boat, $"{id}_rema{Mathf.RoundToInt(t * 10f)}", new Vector3(1.9f, 1.3f, -2f), new Vector3(0f, 0.4f, -0.3f), 60f);
                }
                stick = Vector2.zero;
                boat.ServerFitMotor(10f);
                yield return Wait(1.2f);
                seat = boat.transform.InverseTransformPoint(boat.seats[0].anchor.position);
                Photo(boat, id + "_motor", seat + new Vector3(-1.3f, 0.8f, 0.9f), seat + new Vector3(0f, 0.1f, -0.1f), 60f);
            }
            GameInput.SimulatePress(GameButton.Perspective);
            SetHour(22.5f);
            boat.lights.Value = true;
            yield return Wait(1.5f);
            Photo(boat, id + "_noite", new Vector3(size * 0.7f, size * 0.25f + 0.6f, size * 0.7f), new Vector3(0f, spec.board * 0.7f, 0f), 50f);
            me.motor.Face(boat.transform.eulerAngles.y, -6f);
            yield return Wait(0.3f);
            pilot.Shot(id + "_noite_p1");
            yield return Wait(0.3f);
            SetHour(10.5f);
            boat.lights.Value = false;
            yield return Wait(0.5f);
            if (spec.deck)
            {
                for (int i = 1; i < boat.seats.Length; i++)
                {
                    me.seat.ServerLeave(boat.CurrentPose());
                    yield return Wait(0.3f);
                    me.seat.ServerEnter(boat, i);
                    yield return Wait(0.8f);
                    seat = boat.transform.InverseTransformPoint(boat.seats[i].anchor.position);
                    if (i < 3) Photo(boat, $"{id}_banco{i}", seat + boat.transform.InverseTransformDirection(boat.seats[i].anchor.TransformDirection(new Vector3(0.9f, 0.7f, 1.3f))), seat, 62f);
                }
                me.seat.ServerLeave(boat.CurrentPose());
                yield return Wait(0.6f);
                foreach (string walk in id == BoatBook.trawler ? new[] { "timao", "porao", "proa", "popa" } : new[] { "cabine", "passeio" }) yield return Walk(boat, walk, walks[walk]);
            }
            else me.seat.ServerLeaveTo(sea + Vector3.up * 20f, 0f);
            yield return Wait(0.3f);
            me.motor.Teleport(sea + Vector3.up * 20f, 0f);
            yield return Wait(0.2f);
            boat.NetworkObject.Despawn(true);
            yield return Wait(0.3f);
        }

        static IEnumerator Steps(BoatSpec spec, Vector3 sea, float yaw)
        {
            var boat = (VehicleBoat)VehicleSystem.instance.ServerSpawnBoat(spec.kind, sea, yaw);
            Recast(boat);
            yield return Wait(1.5f);
            foreach (string walk in spec.kind == BoatBook.trawler ? new[] { "timao", "porao", "proa", "popa" } : new[] { "cabine", "passeio" }) yield return Walk(boat, walk, walks[walk]);
            me.motor.Teleport(sea + Vector3.up * 20f, 0f);
            boat.NetworkObject.Despawn(true);
            yield return Wait(0.4f);
        }

        static void Recast(VehicleBoat boat)
        {
            string folder = AutoPilot.Arg(System.Environment.GetCommandLineArgs(), "-barcoMolde", string.Empty);
            if (folder.Length == 0) return;
            var shapes = new Dictionary<string, Mesh>();
            using (var reader = new BinaryReader(File.OpenRead(Path.Combine(folder, boat.kind + "_col.bytes"))))
            {
                reader.ReadInt32();
                reader.ReadInt32();
                int count = reader.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    string name = Word(reader);
                    Word(reader);
                    var pivot = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                    int points = reader.ReadInt32();
                    int corners = reader.ReadInt32();
                    int colors = reader.ReadInt32();
                    reader.ReadInt32();
                    for (int k = 0; k < colors; k++) Word(reader);
                    var spots = new Vector3[points];
                    for (int k = 0; k < points; k++)
                    {
                        spots[k] = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()) + pivot;
                        reader.ReadBytes(16);
                    }
                    var faces = new int[corners];
                    for (int k = 0; k < corners; k++) faces[k] = reader.ReadInt32();
                    shapes[name] = new Mesh { vertices = spots, triangles = faces };
                }
            }
            foreach (BoxCollider seed in boat.GetComponentsInChildren<BoxCollider>(true)) if (seed.name == "Casco0") seed.transform.localPosition += Vector3.forward * (boat.spec.length * 0.42f);
            int swapped = 0;
            foreach (MeshCollider old in boat.GetComponentsInChildren<MeshCollider>(true))
            {
                if (!old.convex || !shapes.TryGetValue(old.name, out Mesh mesh)) continue;
                old.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                old.sharedMesh = mesh;
                swapped++;
            }
            if (boat.holdTrunk != null)
            {
                boat.holdTrunk.transform.localPosition = new Vector3(0.78f, -0.82f, -3.95f);
                if (boat.holdTrunk.TryGetComponent(out BoxCollider box)) box.size = new Vector3(0.62f, 0.6f, 0.5f);
            }
            pilot.Note($"{boat.kind}: {swapped} de {shapes.Count} colisões trocadas");
        }

        static string Word(BinaryReader reader) => Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()));

        static IEnumerator Walk(VehicleBoat boat, string name, Vector3[] path)
        {
            me.motor.Teleport(boat.transform.TransformPoint(path[0] + Vector3.up * 0.15f), boat.transform.eulerAngles.y);
            yield return Wait(0.7f);
            for (int i = 1; i < path.Length; i++)
            {
                float t = 0f;
                Vector3 here = default;
                while (t < 5f)
                {
                    here = boat.transform.InverseTransformPoint(me.transform.position);
                    Vector3 way = path[i] - here;
                    way.y = 0f;
                    if (way.magnitude < 0.16f) break;
                    Vector3 world = boat.transform.TransformDirection(way);
                    me.motor.Face(Mathf.Atan2(world.x, world.z) * Mathf.Rad2Deg, 14f);
                    stick = Vector2.up * 0.6f;
                    t += Time.deltaTime;
                    yield return null;
                }
                stick = Vector2.zero;
                bool good = t < 5f && Mathf.Abs(here.y - path[i].y) < 0.4f && boat.localAboard;
                pilot.Note($"{(good ? "OK   " : "FALHA")} {boat.kind} {name} {i}: pe {here:0.00} alvo {path[i]:0.00} em {t:0.0} s, a bordo {boat.localAboard}");
                if (!good)
                {
                    var near = new List<string>();
                    Vector3 feet = me.transform.position;
                    foreach (Collider other in Physics.OverlapCapsule(feet + Vector3.up * 0.3f, feet + Vector3.up * 1.5f, 0.42f, ~0, QueryTriggerInteraction.Ignore)) near.Add(other.name);
                    pilot.Note("       perto: " + string.Join(", ", near));
                }
                yield return Wait(0.25f);
                pilot.Shot($"{boat.kind}_anda_{name}{i}");
                yield return Wait(0.25f);
            }
        }

        static void SetHour(float hour) => Game.world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - Game.world.dayLength.Value * (hour - 6f) / 12f;
    }
}
