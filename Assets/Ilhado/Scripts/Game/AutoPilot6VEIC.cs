using System.Collections;
using System.Collections.Generic;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot6VEIC
    {
        const float labHeight = 300f;

        static Vector2 move;
        static bool brake;
        static bool firing;
        static int passed;
        static int failed;
        static readonly List<GameObject> lab = new List<GameObject>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            move = Vector2.zero;
            brake = false;
            firing = false;
            passed = 0;
            failed = 0;
            lab.Clear();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            Mode("veicLab", Lab);
            Mode("veicFotos", Photos);
            Mode("veicMapa", Census);
            Mode("veicDano", Damage);
            Mode("veicUso", Service);
            Mode("veicNet", Host);
            Mode("veicEstrada", Road);
            Mode("veicBancos", Riders);
            Mode("veicSaida", Escape);
            Mode("veicAgua", Water);
            Mode("veicCena", Drama);
        }

        static void Mode(string flag, System.Func<AutoPilot, PlayerAgent, IEnumerator> run)
        {
            AutoPilot.RegisterMode(flag, (pilot, player, t) =>
            {
                if (t > 2f && pilot.Once(flag)) pilot.StartCoroutine(run(pilot, player));
                GameInput.simulatedMove = move;
                GameInput.simulatedRise = brake;
                GameInput.simulatedFire = firing;
            });
        }

        static void Check(AutoPilot pilot, string name, bool ok, string detail)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK " : "FALHA ") + name + ": " + detail);
        }

        static void End(AutoPilot pilot)
        {
            move = Vector2.zero;
            brake = false;
            pilot.Note("VEIC total OK=" + passed + " FALHA=" + failed);
            foreach (GameObject box in lab) Object.Destroy(box);
            lab.Clear();
            pilot.Leave();
        }

        static GameObject Slab(string name, Vector3 center, Vector3 size, Quaternion rotation)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.layer = Layers.world;
            box.transform.SetPositionAndRotation(center, rotation);
            box.transform.localScale = size;
            var renderer = box.GetComponent<Renderer>();
            if (Game.terrain != null && Game.terrain.terrainMaterial != null) renderer.sharedMaterial = Game.terrain.terrainMaterial;
            lab.Add(box);
            Physics.SyncTransforms();
            return box;
        }

        static IEnumerator Board(AutoPilot pilot, PlayerAgent player, Vehicle vehicle)
        {
            player.motor.Teleport(vehicle.transform.TransformPoint(new Vector3(-1.9f, 0.2f, 0.2f)), vehicle.transform.eulerAngles.y + 90f);
            yield return new WaitForSeconds(0.4f);
            string prompt = vehicle.GetPrompt(player);
            vehicle.Interact(player);
            float start = Time.time;
            while (!player.seat.isDriver && Time.time - start < 3f) yield return null;
            Check(pilot, "entra ao volante", player.seat.isDriver && vehicle.IsOwner, "aviso \"" + prompt + "\", assento " + player.seat.index + ", em " + (Time.time - start).ToString("F2") + " s");
        }

        static IEnumerator Lab(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            string[] kinds = { "carro", "picape", "jipe", "caminhao" };
            foreach (string kind in kinds)
            {
                if (VehicleSystem.instance == null || VehicleSystem.instance.PrefabOf(kind) == null) continue;
                Vehicle vehicle = VehicleSystem.instance.Spawn(kind, new Vector3(-150f, labHeight + 0.05f, -170f), Quaternion.identity, Swatch.ClothBlue);
                vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
                yield return new WaitForSeconds(1.5f);
                yield return Board(pilot, player, vehicle);
                yield return Sprint(pilot, player, (VehicleCar)vehicle);
                yield return Corner(pilot, player, (VehicleCar)vehicle);
                yield return Drift(pilot, player, (VehicleCar)vehicle);
                yield return Leave(pilot, player, vehicle);
                vehicle.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.3f);
            }
            End(pilot);
        }

        static IEnumerator Sprint(AutoPilot pilot, PlayerAgent player, VehicleCar car)
        {
            var profile = new StringBuilder(car.kind + " velocidade a cada 0,5 s:");
            float start = Time.time;
            float half = -1f;
            float next = 0f;
            float top = 0f;
            float worstTilt = 0f;
            move = Vector2.up;
            while (Time.time - start < 9f)
            {
                float t = Time.time - start;
                top = Mathf.Max(top, car.forwardSpeed);
                if (half < 0f && car.forwardSpeed > 14f) half = t;
                worstTilt = Mathf.Max(worstTilt, Vector3.Angle(car.transform.up, Vector3.up));
                if (t >= next)
                {
                    profile.Append(' ').Append(car.forwardSpeed.ToString("F1"));
                    next += 0.5f;
                }
                yield return null;
            }
            pilot.Note(profile.ToString());
            Check(pilot, car.kind + " acelera", top > car.topSpeed * 0.9f && half > 0f, "maxima " + top.ToString("F1") + " de " + car.topSpeed + ", 0-14 em " + half.ToString("F2") + " s, inclinacao maxima " + worstTilt.ToString("F1"));
            Vector3 from = car.transform.position;
            float speed = car.forwardSpeed;
            start = Time.time;
            move = Vector2.down;
            while (car.forwardSpeed > 0.8f && Time.time - start < 6f) yield return null;
            move = Vector2.zero;
            Check(pilot, car.kind + " freia", Time.time - start < 3.2f, "de " + speed.ToString("F1") + " a zero em " + (Time.time - start).ToString("F2") + " s e " + Vector3.Distance(from, car.transform.position).ToString("F1") + " m");
            yield return new WaitForSeconds(1f);
            float rest = car.speed;
            Check(pilot, car.kind + " fica parado", rest < 0.15f, "velocidade " + rest.ToString("F3"));
        }

        static IEnumerator Corner(AutoPilot pilot, PlayerAgent player, VehicleCar car)
        {
            car.ServerPlace(new Vector3(0f, labHeight + 0.1f, 0f), Quaternion.identity, Vector3.zero);
            yield return new WaitForSeconds(0.5f);
            move = Vector2.up;
            while (car.forwardSpeed < 12f) yield return null;
            move = new Vector2(1f, 0.35f);
            yield return new WaitForSeconds(1f);
            float start = Time.time;
            float turned = 0f;
            float last = car.transform.eulerAngles.y;
            float roll = 0f;
            float speed = 0f;
            int frames = 0;
            while (Time.time - start < 3f)
            {
                float now = car.transform.eulerAngles.y;
                turned += Mathf.DeltaAngle(last, now);
                last = now;
                roll = Mathf.Max(roll, Mathf.Abs(Mathf.DeltaAngle(0f, car.transform.eulerAngles.z)));
                speed += car.speed;
                frames++;
                yield return null;
            }
            speed /= Mathf.Max(1, frames);
            float rate = turned / 3f;
            float radius = Mathf.Abs(rate) > 1f ? speed / (rate * Mathf.Deg2Rad) : 999f;
            Check(pilot, car.kind + " vira", rate > 20f && radius < 22f && roll < 14f, "giro " + rate.ToString("F0") + " graus/s a " + speed.ToString("F1") + " m/s, raio " + radius.ToString("F1") + " m, rolagem maxima " + roll.ToString("F1"));
            move = Vector2.zero;
            yield return new WaitForSeconds(1.2f);
        }

        static IEnumerator Drift(AutoPilot pilot, PlayerAgent player, VehicleCar car)
        {
            car.ServerPlace(new Vector3(0f, labHeight + 0.1f, -120f), Quaternion.identity, Vector3.zero);
            yield return new WaitForSeconds(0.4f);
            move = Vector2.up;
            yield return new WaitForSeconds(3.4f);
            move = new Vector2(1f, 0.6f);
            brake = true;
            float start = Time.time;
            float widest = 0f;
            float lean = 0f;
            while (Time.time - start < 1.3f)
            {
                Vector3 course = car.velocity;
                course.y = 0f;
                if (course.sqrMagnitude > 9f) widest = Mathf.Max(widest, Vector3.Angle(course, car.transform.forward));
                lean = Mathf.Max(lean, Vector3.Angle(car.transform.up, Vector3.up));
                yield return null;
            }
            brake = false;
            move = Vector2.up;
            yield return new WaitForSeconds(1.4f);
            Vector3 after = car.velocity;
            after.y = 0f;
            float left = after.sqrMagnitude > 1f ? Vector3.Angle(after, car.transform.forward) : 0f;
            Check(pilot, car.kind + " derrapa e recupera", widest > 14f && widest < 100f && left < 14f && lean < 25f, "angulo maximo " + widest.ToString("F0") + ", depois " + left.ToString("F0") + ", inclinacao " + lean.ToString("F0") + ", velocidade " + car.speed.ToString("F1"));
            move = Vector2.zero;
            yield return new WaitForSeconds(1.6f);
        }

        static IEnumerator Leave(AutoPilot pilot, PlayerAgent player, Vehicle vehicle)
        {
            while (vehicle.speed > 0.5f) yield return null;
            GameInput.SimulatePress(GameButton.Interact);
            float start = Time.time;
            while (player.seat.isLinked && Time.time - start < 2f) yield return null;
            yield return new WaitForSeconds(0.5f);
            float distance = Vector3.Distance(vehicle.transform.position, player.transform.position);
            Check(pilot, vehicle.kind + " desce", !player.seat.isLinked && distance < 4f && player.motor.isGrounded && !player.motor.isSeated, "a " + distance.ToString("F1") + " m do veiculo, no chao=" + player.motor.isGrounded);
        }

        static IEnumerator Photograph(AutoPilot pilot, PlayerAgent player, string name, Vector3 position, Vector3 target, float fov = 50f)
        {
            PlayerCameraRig rig = player.cameraRig;
            rig.enabled = false;
            if (rig.viewModelCamera != null) rig.viewModelCamera.cullingMask = 0;
            rig.transform.SetPositionAndRotation(position, Quaternion.LookRotation(target - position));
            rig.worldCamera.transform.localRotation = Quaternion.identity;
            float before = rig.worldCamera.fieldOfView;
            rig.worldCamera.fieldOfView = fov;
            if (player.model != null)
            {
                player.model.SetHeadless(false);
                player.model.SetFirstPersonMode(false);
            }
            yield return null;
            yield return new WaitForEndOfFrame();
            pilot.Shot(name);
            yield return null;
            rig.worldCamera.fieldOfView = before;
            rig.enabled = true;
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            Vector3 spot = Game.terrain.ClampToBounds(player.transform.position);
            IReadOnlyList<VehicleSpot> spots = Game.pois.vehicleSpots;
            if (spots.Count > 0) spot = spots[0].position;
            Vector3 ground = new Vector3(spot.x, labHeight, spot.z);
            Slab("Patio", ground + Vector3.down * 0.5f, new Vector3(60f, 1f, 60f), Quaternion.identity);
            string[] kinds = { "carro", "picape", "jipe", "caminhao", "helicoptero" };
            foreach (string kind in kinds)
            {
                if (VehicleSystem.instance == null || VehicleSystem.instance.PrefabOf(kind) == null) continue;
                Vehicle vehicle = VehicleSystem.instance.Spawn(kind, ground + Vector3.up * 0.05f, Quaternion.Euler(0f, 20f, 0f), kind == "caminhao" ? Swatch.ClothOlive : Swatch.ClothRed);
                vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
                yield return new WaitForSeconds(1.2f);
                yield return Board(pilot, player, vehicle);
                yield return new WaitForSeconds(1.2f);
                yield return Snap(pilot, kind + "_perseguicao");
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.6f);
                yield return Snap(pilot, kind + "_cabine");
                move = new Vector2(-0.9f, 0f);
                yield return new WaitForSeconds(0.7f);
                yield return Snap(pilot, kind + "_cabine_vira");
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.3f);
                Transform body = vehicle.transform;
                float size = vehicle.shape.size.z;
                yield return Photograph(pilot, player, kind + "_frente", body.TransformPoint(new Vector3(-size * 0.75f, 1.9f, size * 0.95f)), body.TransformPoint(new Vector3(0f, 0.85f, 0f)));
                yield return Photograph(pilot, player, kind + "_lado", body.TransformPoint(new Vector3(-size * 1.15f, 1.5f, 0.2f)), body.TransformPoint(new Vector3(0f, 0.95f, 0f)));
                yield return Photograph(pilot, player, kind + "_tras", body.TransformPoint(new Vector3(size * 0.7f, 2.4f, -size * 0.95f)), body.TransformPoint(new Vector3(0f, 0.85f, 0f)));
                yield return Photograph(pilot, player, kind + "_motorista", body.TransformPoint(new Vector3(-2.3f, 1.55f, 0.9f)), body.TransformPoint(new Vector3(-0.2f, 1.1f, 0.1f)), 46f);
                move = Vector2.zero;
                GameInput.SimulatePress(GameButton.Interact);
                yield return new WaitForSeconds(0.8f);
                vehicle.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.3f);
            }
            End(pilot);
        }

        static void Noon()
        {
            if (Game.world == null) return;
            Game.world.SkipToDay();
            Game.world.cycleAnchor.Value -= Game.world.dayLength.Value * 0.42f;
        }

        static IEnumerator Census(AutoPilot pilot, PlayerAgent player)
        {
            var counts = new Dictionary<string, int>();
            int tipped = 0;
            int moved = 0;
            yield return new WaitForSeconds(4f);
            foreach (Vehicle vehicle in Vehicle.all)
            {
                counts.TryGetValue(vehicle.kind, out int count);
                counts[vehicle.kind] = count + 1;
                if (Vector3.Angle(vehicle.transform.up, Vector3.up) > 25f) tipped++;
                foreach (VehicleSpot spot in Game.pois.vehicleSpots)
                {
                    if (spot.key != vehicle.spotKey) continue;
                    float distance = Vector3.Distance(spot.position, vehicle.transform.position);
                    if (distance > 0.8f)
                    {
                        moved++;
                        pilot.Note(vehicle.kind + " saiu da vaga " + distance.ToString("F1") + " m em " + vehicle.transform.position);
                    }
                }
            }
            var text = new StringBuilder("vagas " + Game.pois.vehicleSpots.Count + ", veiculos " + Vehicle.all.Count + ":");
            foreach (KeyValuePair<string, int> pair in counts) text.Append(' ').Append(pair.Key).Append('=').Append(pair.Value);
            pilot.Note(text.ToString());
            Check(pilot, "vagas ocupadas e de pe", Vehicle.all.Count > 0 && tipped == 0 && moved == 0, "tombados " + tipped + ", fora da vaga " + moved);
            End(pilot);
        }
    }
}
