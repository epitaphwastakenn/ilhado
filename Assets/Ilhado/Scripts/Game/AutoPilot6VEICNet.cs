using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(1000)]
    public class VehicleNetClient : MonoBehaviour
    {
        public bool roads;

        void Start() => StartCoroutine(roads ? AutoPilot6VEIC.ClientRoads() : AutoPilot6VEIC.ClientDrive());

        void Update() => AutoPilot6VEIC.HoldKeys();
    }

    [DefaultExecutionOrder(900)]
    public class VehicleSmoothness : MonoBehaviour
    {
        public Transform target;
        public Transform reference;
        public bool relative;

        readonly List<float> jumps = new List<float>();
        float slowest;
        int rough;
        Vector3 last;
        Vector3 lastStep;
        float lastTime;
        int samples;

        public void Restart()
        {
            jumps.Clear();
            samples = 0;
            slowest = 0f;
            rough = 0;
        }

        void LateUpdate()
        {
            if (target == null || Time.deltaTime <= 0f) return;
            Vector3 position = relative && reference != null ? reference.InverseTransformPoint(target.position) : target.position;
            Vector3 speed = samples > 0 ? (position - last) / Time.deltaTime : Vector3.zero;
            if (samples > 1)
            {
                float jump = (speed - lastStep).magnitude;
                jumps.Add(jump);
                if (jump > 2f) rough++;
                slowest = Mathf.Max(slowest, Time.unscaledDeltaTime);
            }
            last = position;
            lastStep = speed;
            samples++;
        }

        public string Report(out float median, out float worst)
        {
            median = 0f;
            worst = 0f;
            if (jumps.Count == 0) return "sem amostras";
            jumps.Sort();
            median = jumps[jumps.Count / 2];
            worst = jumps[Mathf.Min(jumps.Count - 1, Mathf.FloorToInt(jumps.Count * 0.98f))];
            return "variacao de velocidade entre quadros: mediana " + median.ToString("F2") + ", 98% abaixo de " + worst.ToString("F2") + " m/s em " + jumps.Count + " quadros (" + rough + " acima de 2, quadro mais longo " + (slowest * 1000f).ToString("F0") + " ms)";
        }
    }

    public static partial class AutoPilot6VEIC
    {
        static readonly Vector3 netStart = new Vector3(0f, labHeight, -180f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterClient()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            bool roads = System.Array.IndexOf(args, "-estradasRede") >= 0;
            if (System.Array.IndexOf(args, "-veicNet") < 0 && !roads || System.Array.IndexOf(args, "client") < 0) return;
            var holder = new GameObject("VehicleNetClient");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<VehicleNetClient>().roads = roads;
        }

        public static void HoldKeys()
        {
            GameInput.simulatedMove = move;
            GameInput.simulatedRise = brake;
        }

        static AutoPilot Pilot() => Object.FindAnyObjectByType<AutoPilot>();

        static VehicleSmoothness Watch(Transform target, Transform reference, bool relative)
        {
            var watcher = new GameObject("Suavidade").AddComponent<VehicleSmoothness>();
            watcher.target = target;
            watcher.reference = reference;
            watcher.relative = relative;
            return watcher;
        }

        static IEnumerator Host(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            Vehicle parked = VehicleSystem.instance.Spawn("carro", new Vector3(30f, labHeight + 0.05f, 0f), Quaternion.identity, Swatch.ClothYellow);
            parked.ServerSetup(parked.maxHealth, parked.tankLiters);
            yield return new WaitForSeconds(1f);
            yield return Board(pilot, player, parked);
            float limit = Time.time + 110f;
            PlayerAgent guest = null;
            float steady = 0f;
            while (steady < 7f && Time.time < limit)
            {
                PlayerAgent newest = Newest(player);
                steady = newest != null && newest == guest && newest.isIdentified ? steady + Time.deltaTime : 0f;
                guest = newest;
                yield return null;
            }
            if (guest == null)
            {
                Check(pilot, "cliente entrou", false, "ninguem chegou");
                End(pilot);
                yield break;
            }
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1f);
            Vehicle car = VehicleSystem.instance.Spawn("picape", netStart + Vector3.up * 0.05f, Quaternion.identity, Swatch.ClothBlue);
            car.ServerSetup(car.maxHealth, car.tankLiters);
            float settled = Time.time + 25f;
            while (Time.time < settled && !(guest.seat.isDriver && guest.seat.vehicle == car))
            {
                if (!guest.seat.isLinked && Vector3.Distance(guest.transform.position, car.transform.position) > 4f) guest.ServerTeleport(car.transform.TransformPoint(new Vector3(-1.9f, 0.1f, 0.3f)), 90f);
                yield return new WaitForSeconds(1f);
            }
            Check(pilot, "cliente ao volante", guest.seat.isDriver && car.OwnerClientId == guest.OwnerClientId, "dono " + car.OwnerClientId + ", motorista " + (car.driver != null ? car.driver.displayName : "ninguem"));
            player.motor.Teleport(car.transform.TransformPoint(new Vector3(1.9f, 0.1f, 0.3f)), 270f);
            yield return new WaitForSeconds(0.4f);
            car.Interact(player);
            yield return new WaitForSeconds(0.6f);
            Check(pilot, "anfitriao de carona", player.seat.isSeated && player.seat.index == 1 && player.seat.vehicle == car, "assento " + player.seat.index);
            limit = Time.time + 20f;
            while (car.speed < 8f && Time.time < limit) yield return null;
            VehicleSmoothness world = Watch(car.transform, null, false);
            VehicleSmoothness ride = Watch(player.cameraRig.transform, car.transform, true);
            VehicleSmoothness body = Watch(player.transform, car.transform, true);
            yield return new WaitForSeconds(3f);
            float seen = car.speed;
            string text = world.Report(out float median, out float worst);
            Check(pilot, "carro remoto suave", median < 1.2f && worst < 5f, text + ", a " + seen.ToString("F1") + " m/s");
            text = ride.Report(out median, out worst);
            Check(pilot, "camera do passageiro suave", median < 0.9f && worst < 4f, text);
            text = body.Report(out median, out worst);
            Check(pilot, "passageiro preso ao banco", worst < 0.4f, text);
            limit = Time.time + 25f;
            while (guest != null && guest.seat.isLinked && Time.time < limit) yield return null;
            yield return null;
            float rolling = car.speed;
            yield return new WaitForSeconds(0.4f);
            Check(pilot, "motorista pulou e o carro segue", car.IsOwner && rolling > 3f, "dono servidor=" + car.IsOwner + ", " + rolling.ToString("F1") + " m/s, depois " + car.speed.ToString("F1"));
            limit = Time.time + 30f;
            while (guest != null && Game.players.Contains(guest) && !(guest.seat.isDriver && car.speed > 8f) && Time.time < limit) yield return null;
            limit = Time.time + 40f;
            while (guest != null && Game.players.Contains(guest) && Time.time < limit) yield return null;
            yield return new WaitForSeconds(0.5f);
            Check(pilot, "motorista caiu da rede", car != null && car.IsSpawned && car.IsOwner && car.driver == null, "carro existe=" + (car != null && car.IsSpawned) + ", " + (car != null ? car.speed.ToString("F1") : "-") + " m/s");
            yield return new WaitForSeconds(3f);
            Check(pilot, "carro para sozinho", car != null && car.speed < 1f, car != null ? car.speed.ToString("F2") + " m/s" : "-");
            End(pilot);
        }

        static PlayerAgent Newest(PlayerAgent local)
        {
            PlayerAgent best = null;
            foreach (PlayerAgent agent in Game.players)
            {
                if (agent != null && agent != local && (best == null || agent.OwnerClientId > best.OwnerClientId)) best = agent;
            }
            return best;
        }

        public static IEnumerator ClientRoads()
        {
            while (Game.localPlayer == null || !Game.worldReady || !Game.localPlayer.IsSpawned || !Game.localPlayer.motor.isPlaced) yield return null;
            yield return Together(Pilot(), Game.localPlayer);
        }

        public static IEnumerator ClientDrive()
        {
            while (Game.localPlayer == null || !Game.worldReady || !Game.localPlayer.IsSpawned) yield return null;
            PlayerAgent player = Game.localPlayer;
            AutoPilot pilot = Pilot();
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            yield return new WaitForSeconds(3f);
            PlayerAgent host = null;
            foreach (PlayerAgent agent in Game.players)
            {
                if (agent != player && agent.OwnerClientId == Unity.Netcode.NetworkManager.ServerClientId) host = agent;
            }
            Check(pilot, "quem chega depois ve o motorista sentado", host != null && host.seat.isSeated && host.seat.isDriver, host != null ? "ligado=" + host.seat.isLinked + ", veiculo=" + (host.seat.vehicle != null ? host.seat.vehicle.kind : "nenhum") + ", veiculos " + Vehicle.all.Count : "sem anfitriao");
            Vehicle car = null;
            float limit = Time.time + 40f;
            while (car == null && Time.time < limit)
            {
                foreach (Vehicle vehicle in Vehicle.all)
                {
                    if (Vector3.Distance(vehicle.transform.position, netStart) < 15f) car = vehicle;
                }
                yield return new WaitForSeconds(0.25f);
            }
            if (car == null)
            {
                Check(pilot, "carro apareceu no cliente", false, "nenhuma picape na pista");
                yield break;
            }
            yield return Take(pilot, player, car);
            yield return new WaitForSeconds(3f);
            VehicleSmoothness world = Watch(car.transform, null, false);
            VehicleSmoothness camera = Watch(player.cameraRig.transform, car.transform, true);
            move = Vector2.up;
            yield return new WaitForSeconds(3f);
            world.Restart();
            camera.Restart();
            yield return new WaitForSeconds(3f);
            string text = world.Report(out float median, out float worst);
            Check(pilot, "carro suave para o motorista", median < 0.8f && worst < 3f, text + ", a " + car.forwardSpeed.ToString("F1") + " m/s");
            text = camera.Report(out median, out worst);
            Check(pilot, "camera suave para o motorista", median < 0.8f && worst < 3f, text);
            GameInput.SimulatePress(GameButton.Interact);
            limit = Time.time + 4f;
            while (player.seat.isLinked && Time.time < limit) yield return null;
            move = Vector2.zero;
            yield return new WaitForSeconds(1f);
            Check(pilot, "cliente pulou do carro andando", !player.seat.isLinked && !player.motor.isSeated && player.isAlive, "vida " + player.vitals.health.Value.ToString("F0") + ", altura " + (player.transform.position.y - labHeight).ToString("F1"));
            limit = Time.time + 12f;
            while (car.speed > 1f && Time.time < limit) yield return null;
            player.motor.Teleport(car.transform.TransformPoint(new Vector3(-1.9f, 0.2f, 0.3f)), car.transform.eulerAngles.y + 90f);
            yield return new WaitForSeconds(0.6f);
            yield return Take(pilot, player, car);
            move = Vector2.down;
            yield return new WaitForSeconds(3.5f);
            pilot.Note("VEIC cliente OK=" + passed + " FALHA=" + failed + ", saindo a " + car.speed.ToString("F1") + " m/s");
            pilot.Leave();
        }

        static IEnumerator Take(AutoPilot pilot, PlayerAgent player, Vehicle car)
        {
            float limit = Time.time + 25f;
            while (Vector3.Distance(player.transform.position, car.transform.position) > 5f && Time.time < limit) yield return null;
            limit = Time.time + 6f;
            float start = Time.time;
            car.Interact(player);
            while (!(player.seat.isDriver && car.IsOwner) && Time.time < limit) yield return null;
            Check(pilot, "cliente assume o volante", player.seat.isDriver && car.IsOwner && !car.body.isKinematic, "em " + (Time.time - start).ToString("F2") + " s");
        }
    }
}
