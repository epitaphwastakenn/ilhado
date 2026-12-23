using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6VEIC
    {
        static bool aiming;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterFarm()
        {
            aiming = false;
            FarmMode("fazendaCampo", FarmField);
            FarmMode("fazendaPista", FarmTrack);
            FarmMode("fazendaVagas", FarmSpots);
            FarmMode("fazendaColheita", FarmCrops);
            FarmMode("fazendaChefe", FarmBoss);
            FarmMode("fazendaPasseio", FarmRide);
            FarmMode("fazendaFotos", FarmPhotos);
            FarmMode("fazendaRede", FarmHost);
            AutoPilot.ShareMode("fazendaRede");
            FarmMode("fazendaPlateia", FarmShow);
            AutoPilot.ShareMode("fazendaPlateia");
            RegisterFarmReview();
        }

        static void FarmMode(string flag, System.Func<AutoPilot, PlayerAgent, IEnumerator> run)
        {
            AutoPilot.RegisterMode(flag, (pilot, player, t) =>
            {
                if (t > 2f && pilot.Once(flag)) pilot.StartCoroutine(run(pilot, player));
                GameInput.simulatedMove = move;
                GameInput.simulatedRise = brake;
                GameInput.simulatedFire = firing;
                GameInput.simulatedAim = aiming;
            });
        }

        static int CutPlants() => CropField.all.Sum(field => field.cutPlants);

        static IEnumerator BoardFarm(AutoPilot pilot, PlayerAgent player, Vehicle vehicle)
        {
            player.motor.Teleport(vehicle.transform.TransformPoint(new Vector3(-vehicle.shape.extents.x - 0.9f, 0.4f, 0.6f)), vehicle.transform.eulerAngles.y + 90f);
            yield return new WaitForSeconds(0.6f);
            string prompt = vehicle.GetPrompt(player);
            player.seat.RequestEnterRpc(vehicle.NetworkObjectId);
            float start = Time.time;
            while (!player.seat.isDriver && Time.time - start < 3f) yield return null;
            Check(pilot, "entra: " + vehicle.kind, player.seat.isDriver && vehicle.IsOwner, "aviso \"" + prompt + "\"");
        }

        static IEnumerator LeaveFarm(AutoPilot pilot, PlayerAgent player, Vehicle vehicle)
        {
            move = Vector2.zero;
            float start = Time.time;
            while (vehicle.speed > 0.6f && Time.time - start < 6f) yield return null;
            GameInput.SimulatePress(GameButton.Interact);
            start = Time.time;
            while (player.seat.isLinked && Time.time - start < 2f) yield return null;
            yield return new WaitForSeconds(0.6f);
            Vector3 local = vehicle.transform.InverseTransformPoint(player.transform.position);
            Check(pilot, "desce: " + vehicle.kind, !player.seat.isLinked && player.motor.isGrounded && player.isAlive, "em " + local.ToString("F1"));
        }

        static IEnumerator Around(AutoPilot pilot, PlayerAgent player, Vehicle vehicle, string name)
        {
            Transform body = vehicle.transform;
            float size = vehicle.kind == "colheitadeira" ? 8.4f : 4.8f;
            float height = vehicle.kind == "colheitadeira" ? 1.5f : 1.1f;
            yield return Photograph(pilot, player, name + "_frente", body.TransformPoint(new Vector3(-size * 0.62f, height * 1.7f, size * 1.15f)), body.TransformPoint(new Vector3(0f, height, 0.4f)));
            yield return Photograph(pilot, player, name + "_lado", body.TransformPoint(new Vector3(-size * 1.2f, height * 1.3f, 0.4f)), body.TransformPoint(new Vector3(0f, height, 0.4f)));
            yield return Photograph(pilot, player, name + "_tras", body.TransformPoint(new Vector3(size * 0.75f, height * 1.9f, -size * 1.0f)), body.TransformPoint(new Vector3(0f, height, 0f)));
        }

        static IEnumerator FarmField(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            yield return new WaitForSeconds(3f);
            int farms = Game.pois.pois.Count(info => info.kind == PoiKind.Farm);
            List<Vehicle> tractors = Vehicle.all.Where(one => one.kind == "trator").ToList();
            List<Vehicle> combines = Vehicle.all.Where(one => one.kind == "colheitadeira").ToList();
            Check(pilot, "tratores e colheitadeiras nas fazendas", tractors.Count > 0 && combines.Count == farms, farms + " fazendas, " + tractors.Count + " tratores, " + combines.Count + " colheitadeiras, " + CropField.all.Count + " canteiros, " + FarmFence.count + " cercas");
            foreach (Vehicle one in tractors.Concat(combines))
            {
                VehicleSpot spot = Game.pois.vehicleSpots.FirstOrDefault(entry => entry.key == one.spotKey);
                pilot.Note(one.kind + " a " + Vector3.Distance(spot.position, one.transform.position).ToString("F1") + " m da vaga, inclinacao " + Vector3.Angle(one.transform.up, Vector3.up).ToString("F0") + ", em " + one.transform.position.ToString("F0"));
            }
            foreach (Vehicle one in tractors.Take(1).Concat(combines))
            {
                player.motor.Teleport(one.transform.TransformPoint(new Vector3(-5f, 1f, 3f)), 0f);
                yield return new WaitForSeconds(2.4f);
                yield return Around(pilot, player, one, "vaga_" + one.kind + (one.kind == "trator" ? 0 : combines.IndexOf(one)));
            }
            if (combines.Count > 0) yield return Harvest(pilot, player, (VehicleHarvester)combines[0]);
            End(pilot);
        }

        static IEnumerator Harvest(AutoPilot pilot, PlayerAgent player, VehicleHarvester combine)
        {
            combine.ServerSetup(combine.maxHealth, combine.tankLiters);
            yield return BoardFarm(pilot, player, combine);
            yield return new WaitForSeconds(2f);
            Check(pilot, "laminas ligam sozinhas", combine.bladesOn && combine.isLethal, "giro " + combine.whirl.ToString("F2") + ", painel \"" + combine.hudStatus + "\"");
            yield return Snap(pilot, "campo_perseguicao");
            Transform body = combine.transform;
            CropField nearest = CropField.all.OrderBy(field => (field.GetComponent<MeshRenderer>().bounds.center - body.position).sqrMagnitude).FirstOrDefault();
            if (nearest != null)
            {
                Vector3 aim = nearest.GetComponent<MeshRenderer>().bounds.center;
                pilot.Note("lavoura mais perto a " + Vector3.Distance(aim, body.position).ToString("F0") + " m");
            }
            int before = CutPlants();
            int broken = VehicleSystem.instance.smashed.Count;
            float start = Time.time;
            int shots = 0;
            move = Vector2.up;
            while (Time.time - start < 7f)
            {
                if (Time.time - start > 1.2f + shots * 1.5f && shots < 4)
                {
                    float side = shots % 2 == 0 ? -1f : 1f;
                    yield return Photograph(pilot, player, "campo_" + shots, body.TransformPoint(new Vector3(side * 5.6f, 3.2f, 8.4f)), body.TransformPoint(new Vector3(0f, 0.9f, 1.8f)));
                    shots++;
                }
                yield return null;
            }
            yield return Snap(pilot, "campo_perseguicao2");
            yield return Photograph(pilot, player, "campo_rastro", body.TransformPoint(new Vector3(3.5f, 6.5f, -13f)), body.TransformPoint(new Vector3(0f, 0.4f, -2f)));
            move = Vector2.zero;
            Check(pilot, "colhe a lavoura", CutPlants() > before, "pes cortados " + (CutPlants() - before) + ", cercas derrubadas " + (VehicleSystem.instance.smashed.Count - broken) + ", vida " + combine.health.Value.ToString("F0") + " de " + combine.maxHealth);
            yield return new WaitForSeconds(1.5f);
            yield return Prey(pilot, player, combine);
            yield return LeaveFarm(pilot, player, combine);
        }

        static IEnumerator Prey(AutoPilot pilot, PlayerAgent player, VehicleHarvester combine)
        {
            Transform body = combine.transform;
            Vector3 open = Meadow();
            combine.ServerPlace(open + Vector3.up * 0.4f, Quaternion.Euler(0f, ClearWay(open), 0f), Vector3.zero);
            yield return new WaitForSeconds(2.5f);
            string[] kinds = { "gosma", "lobo", "bandido", "brutamonte" };
            var victims = new List<Enemy>();
            for (int i = 0; i < kinds.Length; i++)
            {
                Enemy made = Game.enemies.PrefabFor(kinds[i]) != null ? Game.enemies.ServerSpawn(kinds[i], body.TransformPoint(new Vector3(-1.6f + i * 1.05f, 1f, 11f + i * 2.4f)), 1f) : null;
                if (made != null) victims.Add(made);
            }
            if (victims.Count == 0)
            {
                Enemy any = Game.enemies.ServerSpawn("gosma", body.TransformPoint(new Vector3(0f, 1f, 11f)), 1f);
                if (any != null) victims.Add(any);
            }
            yield return new WaitForSeconds(0.3f);
            pilot.Note("presas: " + string.Join(", ", victims.Select(one => one.displayName + " " + one.health.Value.ToString("F0"))));
            float start = Time.time;
            bool taken = false;
            move = Vector2.up;
            while (Time.time - start < 6f && victims.Any(one => one != null && one.isAlive))
            {
                if (!taken && victims.Any(one => one != null && !one.isAlive))
                {
                    taken = true;
                    yield return Photograph(pilot, player, "abate", body.TransformPoint(new Vector3(-4.6f, 2.3f, 8.8f)), body.TransformPoint(new Vector3(0f, 0.9f, 3f)));
                }
                yield return null;
            }
            float took = Time.time - start;
            int dead = victims.Count(one => one == null || !one.isAlive);
            Check(pilot, "laminas matam ao encostar", dead == victims.Count, dead + " de " + victims.Count + " em " + took.ToString("F1") + " s, velocidade " + combine.speed.ToString("F1"));
            yield return new WaitForSeconds(0.25f);
            yield return Photograph(pilot, player, "abate_depois", body.TransformPoint(new Vector3(-4.2f, 2f, 8.2f)), body.TransformPoint(new Vector3(0f, 0.9f, 3f)));
            yield return Photograph(pilot, player, "abate_tras", body.TransformPoint(new Vector3(3.4f, 2.6f, -9f)), body.TransformPoint(new Vector3(0f, 1.2f, -2f)));
            move = Vector2.zero;
            aiming = true;
            yield return new WaitForSeconds(0.2f);
            aiming = false;
            yield return new WaitForSeconds(2.6f);
            Check(pilot, "botao de mira desliga as laminas", !combine.bladesOn && !combine.isLethal, "giro " + combine.whirl.ToString("F2") + ", painel \"" + combine.hudStatus + "\"");
            Enemy spared = Game.enemies.ServerSpawn("gosma", combine.bladeMiddle + body.forward * 0.3f, 1f);
            yield return new WaitForSeconds(1f);
            Check(pilot, "parada nao mata", spared != null && spared.isAlive, spared != null ? spared.health.Value.ToString("F0") + " de vida" : "nao nasceu");
            yield return Photograph(pilot, player, "laminas_paradas", body.TransformPoint(new Vector3(-4.6f, 2.3f, 8.8f)), body.TransformPoint(new Vector3(0f, 0.9f, 3f)));
            aiming = true;
            yield return new WaitForSeconds(0.2f);
            aiming = false;
            yield return new WaitForSeconds(1.6f);
            Check(pilot, "religar mata quem esta encostado", spared == null || !spared.isAlive, "giro " + combine.whirl.ToString("F2"));
        }

        static IEnumerator FarmSpots(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            yield return new WaitForSeconds(3f);
            int farms = Game.pois.pois.Count(info => info.kind == PoiKind.Farm);
            List<Vehicle> machines = Vehicle.all.Where(one => one.kind == "trator" || one.kind == "colheitadeira").ToList();
            int tractors = machines.Count(one => one.kind == "trator");
            Check(pilot, "maquinas nas fazendas", tractors > 0 && machines.Count - tractors == farms, "geracao " + Game.terrain.worldGeneration + ", " + farms + " fazendas, " + tractors + " tratores, " + (machines.Count - tractors) + " colheitadeiras");
            foreach (Vehicle one in machines)
            {
                VehicleSpot spot = Game.pois.vehicleSpots.FirstOrDefault(entry => entry.key == one.spotKey);
                float strayed = Vector3.Distance(spot.position, one.transform.position);
                float lean = Vector3.Angle(one.transform.up, Vector3.up);
                one.ServerSetup(one.maxHealth, one.tankLiters);
                Vector3 from = one.transform.position;
                player.motor.Teleport(one.transform.TransformPoint(new Vector3(-one.shape.extents.x - 0.9f, 0.5f, 0.6f)), one.transform.eulerAngles.y + 90f);
                yield return new WaitForSeconds(0.8f);
                player.seat.ServerEnter(one, 0);
                yield return new WaitForSeconds(0.6f);
                move = Vector2.up;
                float start = Time.time;
                float walked = 0f;
                while (Time.time - start < 4f)
                {
                    walked = Mathf.Max(walked, Vector3.Distance(from, one.transform.position));
                    yield return null;
                }
                move = Vector2.zero;
                Check(pilot, one.kind + " sai da vaga", walked > (one.kind == "trator" ? 5f : 9f) && lean < 12f, "vaga a " + strayed.ToString("F1") + " m, inclinacao " + lean.ToString("F0") + ", andou " + walked.ToString("F0") + " m em 4 s, vida " + one.health.Value.ToString("F0") + " de " + one.maxHealth + ", em " + from.ToString("F0"));
                player.seat.ServerLeave(one.CurrentPose());
                yield return new WaitForSeconds(0.4f);
            }
            Game.save.SaveSilently();
            var written = (WorldSave)typeof(SaveSystem).GetField("lastWritten", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(Game.save);
            WorldSave old = JsonUtility.FromJson<WorldSave>(JsonUtility.ToJson(written));
            old.Normalize();
            int kept = old.vehicles.RemoveAll(one => one.kind == "trator" || one.kind == "colheitadeira");
            VehicleSystem.instance.ServerPopulate(old);
            yield return new WaitForSeconds(1f);
            int back = Vehicle.all.Count(one => one.kind == "trator" || one.kind == "colheitadeira");
            Check(pilot, "save antigo ganha as maquinas", old.vehiclesKnown && kept == machines.Count && back == machines.Count, "tirei " + kept + " do save, voltaram " + back + ", " + Vehicle.all.Count + " veiculos no total");
            End(pilot);
        }

        static IEnumerator FarmCrops(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            yield return new WaitForSeconds(2f);
            var seen = new HashSet<int>();
            foreach (CropField field in CropField.all.OrderByDescending(one => one.plantCount).ToList())
            {
                Bounds area = field.GetComponent<MeshRenderer>().bounds;
                float ground = Game.terrain.GetHeight(area.center.x, area.center.z);
                float tall = area.max.y - ground;
                int kind = tall > 1.9f ? 3 : tall > 1.35f ? 2 : tall > 0.75f ? 1 : 0;
                if (!seen.Add(kind)) continue;
                Vector3 heart = new Vector3(area.center.x, ground, area.center.z);
                Vector3 back = Quaternion.Euler(0f, ClearWay(heart + Vector3.up * 0.6f), 0f) * Vector3.forward;
                Vector3 start = heart + back * 17f;
                start.y = Game.terrain.GetHeight(start.x, start.z) + 0.5f;
                player.motor.Teleport(start + Vector3.up + Vector3.Cross(back, Vector3.up) * 5f, 0f);
                yield return new WaitForSeconds(2.2f);
                var combine = (VehicleHarvester)VehicleSystem.instance.Spawn("colheitadeira", start, Quaternion.LookRotation(-back, Vector3.up), kind % 2 == 0 ? Swatch.ClothYellow : Swatch.ClothRed);
                combine.ServerSetup(combine.maxHealth, combine.tankLiters);
                yield return new WaitForSeconds(0.8f);
                player.seat.ServerEnter(combine, 0);
                yield return new WaitForSeconds(2f);
                string name = "colheita" + kind;
                int before = CutPlants();
                int fences = VehicleSystem.instance.smashed.Count;
                Transform body = combine.transform;
                move = Vector2.up;
                float limit = Time.time + 6f;
                while (Time.time < limit && Vector3.Distance(body.position, heart) > 5f) yield return null;
                yield return Snap(pilot, name + "_perseguicao");
                yield return Photograph(pilot, player, name + "_frente", body.TransformPoint(new Vector3(-6f, 2.6f, 9f)), body.TransformPoint(new Vector3(0f, 0.9f, 2f)));
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.35f);
                yield return Snap(pilot, name + "_cabine");
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.35f);
                yield return Photograph(pilot, player, name + "_tras", body.TransformPoint(new Vector3(3.6f, 3.4f, -8.5f)), body.TransformPoint(new Vector3(0f, 0.6f, -1f)));
                move = Vector2.zero;
                brake = true;
                yield return new WaitForSeconds(1.2f);
                brake = false;
                Check(pilot, "colhe lavoura de " + tall.ToString("F1") + " m", CutPlants() > before, "pes cortados " + (CutPlants() - before) + ", cercas " + (VehicleSystem.instance.smashed.Count - fences) + ", vida " + combine.health.Value.ToString("F0"));
                player.seat.ServerLeave(combine.CurrentPose());
                yield return new WaitForSeconds(0.4f);
                combine.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
            End(pilot);
        }

        static IEnumerator FarmBoss(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            Vector3 open = Meadow();
            float yaw = ClearWay(open);
            player.motor.Teleport(open + Vector3.up * 0.5f + Vector3.left * 6f, 0f);
            yield return new WaitForSeconds(2f);
            var combine = (VehicleHarvester)VehicleSystem.instance.Spawn("colheitadeira", open + Vector3.up * 0.5f, Quaternion.Euler(0f, yaw, 0f), Swatch.ClothRed);
            combine.ServerSetup(combine.maxHealth, combine.tankLiters);
            yield return new WaitForSeconds(1f);
            player.seat.ServerEnter(combine, 0);
            yield return new WaitForSeconds(2f);
            BossBase boss = Game.bosses.ServerSpawnAdmin(Game.data.bossPrefabs[0].GetComponent<BossBase>().bossId, combine.transform.TransformPoint(new Vector3(0f, 0f, 14f)), player);
            float limit = Time.time + 8f;
            while (boss != null && DamageSystem.IsImmune(boss, player) && Time.time < limit) yield return null;
            float life = boss != null ? boss.health.Value : 0f;
            float hull = combine.health.Value;
            float met = -1f;
            limit = Time.time + 14f;
            while (boss != null && boss.isAlive && combine.isRunnable && Time.time < limit)
            {
                Vector3 local = combine.transform.InverseTransformPoint(boss.transform.position);
                move = new Vector2(Mathf.Clamp(local.x * 0.3f, -1f, 1f), 1f);
                if (met < 0f && boss.health.Value < life - 1f) met = Time.time;
                if (met > 0f && Time.time - met > 3f) break;
                yield return null;
            }
            move = Vector2.zero;
            float lost = boss != null ? life - boss.health.Value : 0f;
            Check(pilot, "chefe sofre nas laminas sem morrer de uma vez", boss != null && lost > 40f && boss.isAlive, "chefe " + life.ToString("F0") + " perdeu " + lost.ToString("F0") + ", colheitadeira " + hull.ToString("F0") + " perdeu " + (hull - combine.health.Value).ToString("F0") + " em " + (met > 0f ? Time.time - met : 0f).ToString("F1") + " s");
            yield return Photograph(pilot, player, "chefe", combine.transform.TransformPoint(new Vector3(-8f, 4f, 11f)), combine.transform.TransformPoint(new Vector3(0f, 1.4f, 4f)));
            End(pilot);
        }

        static string Touching(Vehicle vehicle)
        {
            var names = new HashSet<string>();
            foreach (Collider mine in vehicle.chassis)
            {
                Bounds area = mine.bounds;
                foreach (Collider other in Physics.OverlapBox(area.center, area.extents + Vector3.one * 0.15f, Quaternion.identity, Layers.groundMask, QueryTriggerInteraction.Ignore))
                {
                    if (!Physics.ComputePenetration(mine, mine.transform.position, mine.transform.rotation, other, other.transform.position, other.transform.rotation, out _, out float deep) && (other.ClosestPointOnBounds(area.center) - mine.ClosestPoint(other.bounds.center)).magnitude > 1.2f) continue;
                    ResourceNode node = other.GetComponentInParent<ResourceNode>();
                    names.Add(mine.name + ">" + (node != null ? node.kind + " " + node.name : other.name) + " alt " + (other.bounds.max.y - vehicle.transform.position.y).ToString("F1"));
                }
            }
            return names.Count > 0 ? string.Join("; ", names.Take(8)) : "nada";
        }

        static float Outlook(Vector3 from, float yaw, float wide)
        {
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            float reach = Physics.SphereCast(from + Vector3.up * (wide + 0.9f), wide, way, out RaycastHit hit, 34f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) ? hit.distance : 34f;
            for (float at = 4f; at < reach; at += 4f)
            {
                Vector3 spot = from + way * at;
                if (Game.terrain.IsLand(spot.x, spot.z) && Game.terrain.GetNormal(spot.x, spot.z).y > 0.8f) continue;
                return at - 4f;
            }
            return reach;
        }

        static IEnumerator FarmRide(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            foreach (string kind in new[] { "trator", "colheitadeira" })
            {
                Vector3 open = Meadow();
                player.motor.Teleport(open + Vector3.up * 0.5f + Vector3.left * 6f, 0f);
                yield return new WaitForSeconds(2f);
                var car = (VehicleCar)VehicleSystem.instance.Spawn(kind, open + Vector3.up * 0.5f, Quaternion.Euler(0f, ClearWay(open), 0f), Swatch.ClothRed);
                car.ServerSetup(car.maxHealth, car.tankLiters);
                yield return new WaitForSeconds(1f);
                player.seat.ServerEnter(car, 0);
                yield return new WaitForSeconds(1.5f);
                float wide = kind == "trator" ? 1.2f : 2.4f;
                float start = Time.time;
                float next = 0f;
                float heading = car.transform.eulerAngles.y;
                float road = 0f;
                float stuck = 0f;
                float longest = 0f;
                float waiting = 0f;
                float tilt = 0f;
                float jerk = 0f;
                float backing = 0f;
                float airborne = 0f;
                int rough = 0;
                Vector3 last = car.transform.position;
                Vector3 lastVelocity = car.velocity;
                float hull = car.health.Value;
                float tally = 0f;
                while (Time.time - start < 50f)
                {
                    if (hull - car.health.Value > 25f) pilot.Note(kind + " perdeu " + (hull - car.health.Value).ToString("F0") + " de uma vez em " + car.transform.position.ToString("F0"));
                    hull = car.health.Value;
                    if (Time.time > tally)
                    {
                        tally = Time.time + 5f;
                        pilot.Note(kind + " vida " + hull.ToString("F0") + ", perto: " + string.Join(", ", Game.enemies.active.Where(one => one != null && one.isAlive && (one.transform.position - car.transform.position).sqrMagnitude < 45f * 45f).GroupBy(one => one.displayName).Select(group => group.Count() + " " + group.Key)));
                    }
                    if (Time.time > next)
                    {
                        next = Time.time + 0.4f;
                        float best = -1f;
                        for (int i = -7; i <= 7; i++)
                        {
                            float yaw = car.transform.eulerAngles.y + i * 13f;
                            float score = Outlook(car.transform.position, yaw, wide) - Mathf.Abs(i) * 0.9f;
                            if (score <= best) continue;
                            best = score;
                            heading = yaw;
                        }
                    }
                    if (backing > 0f)
                    {
                        backing -= Time.deltaTime;
                        move = new Vector2(0.8f, -1f);
                    }
                    else move = new Vector2(Mathf.Clamp(Mathf.DeltaAngle(car.transform.eulerAngles.y, heading) / 22f, -1f, 1f), 1f);
                    float pace = car.speed;
                    waiting = pace < 0.6f && backing <= 0f ? waiting + Time.deltaTime : 0f;
                    if (pace < 0.6f && backing <= 0f) stuck += Time.deltaTime;
                    longest = Mathf.Max(longest, waiting);
                    if (waiting > 1.6f)
                    {
                        pilot.Note(kind + " parou em " + car.transform.position.ToString("F0") + ", rodas no chao " + car.groundedWheels + ", inclinacao " + Vector3.Angle(car.transform.up, Vector3.up).ToString("F0") + ", encosta em: " + Touching(car));
                        backing = 2f;
                        waiting = 0f;
                    }
                    if (Time.deltaTime > 0f)
                    {
                        float change = Mathf.Abs(car.velocity.y - lastVelocity.y) / Time.deltaTime;
                        jerk = Mathf.Max(jerk, change);
                        if (change > 60f) rough++;
                    }
                    if (car.groundedWheels == 0) airborne += Time.deltaTime;
                    lastVelocity = car.velocity;
                    road += Vector3.Distance(last, car.transform.position);
                    last = car.transform.position;
                    float lean = Vector3.Angle(car.transform.up, Vector3.up);
                    if (lean > 45f && tilt <= 45f) pilot.Note(kind + " inclinou " + lean.ToString("F0") + " em " + car.transform.position.ToString("F0") + " a " + car.speed.ToString("F0") + " m/s, encosta em: " + Touching(car) + ", normal " + Game.terrain.GetNormal(car.transform.position.x, car.transform.position.z).y.ToString("F2"));
                    tilt = Mathf.Max(tilt, lean);
                    yield return null;
                }
                move = Vector2.zero;
                Check(pilot, kind + " passeia pelo mato", road > 180f && tilt < 50f, road.ToString("F0") + " m em 50 s, parado " + stuck.ToString("F1") + " s (maior " + longest.ToString("F1") + "), inclinacao maxima " + tilt.ToString("F0") + ", no ar " + airborne.ToString("F1") + " s, trancos " + rough + " (maior " + jerk.ToString("F0") + "), vida " + car.health.Value.ToString("F0") + " de " + car.maxHealth);
                player.seat.ServerLeave(car.CurrentPose());
                yield return new WaitForSeconds(0.4f);
                car.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
            End(pilot);
        }

        static float ClearWay(Vector3 from)
        {
            float best = 0f;
            float farthest = -1f;
            for (int i = 0; i < 16; i++)
            {
                float yaw = i * 22.5f;
                Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                float reach = Physics.SphereCast(from + Vector3.up * 3.2f, 2.4f, way, out RaycastHit hit, 60f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) ? hit.distance : 60f;
                Vector3 far = from + way * Mathf.Min(reach, 26f);
                if (!Game.terrain.IsLand(far.x, far.z)) reach = 0f;
                if (reach <= farthest) continue;
                farthest = reach;
                best = yaw;
            }
            return best;
        }

        static IEnumerator FarmTrack(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            const float slope = 46f;
            Vector3 rampWay = Quaternion.Euler(-slope, 0f, 0f) * Vector3.forward;
            Slab("Rampa", new Vector3(80f, labHeight, 0f) + rampWay * 34f + Vector3.down * 0.5f, new Vector3(16f, 1f, 70f), Quaternion.Euler(-slope, 0f, 0f));
            foreach (string kind in new[] { "trator", "colheitadeira", "carro" })
            {
                Vehicle vehicle = VehicleSystem.instance.Spawn(kind, new Vector3(-150f, labHeight + 0.05f, -170f), Quaternion.identity, Swatch.ClothRed);
                if (vehicle == null)
                {
                    Check(pilot, kind, false, "sem prefab");
                    continue;
                }
                vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
                yield return new WaitForSeconds(1.2f);
                yield return BoardFarm(pilot, player, vehicle);
                var car = (VehicleCar)vehicle;
                float start = Time.time;
                float top = 0f;
                float tilt = 0f;
                float half = -1f;
                move = Vector2.up;
                while (Time.time - start < 7f)
                {
                    top = Mathf.Max(top, car.forwardSpeed);
                    if (half < 0f && car.forwardSpeed > car.topSpeed * 0.5f) half = Time.time - start;
                    tilt = Mathf.Max(tilt, Vector3.Angle(car.transform.up, Vector3.up));
                    yield return null;
                }
                move = new Vector2(1f, 0.6f);
                yield return new WaitForSeconds(1f);
                float turned = 0f;
                float last = car.transform.eulerAngles.y;
                float pace = 0f;
                int frames = 0;
                start = Time.time;
                while (Time.time - start < 3f)
                {
                    turned += Mathf.DeltaAngle(last, car.transform.eulerAngles.y);
                    last = car.transform.eulerAngles.y;
                    pace += car.speed;
                    frames++;
                    yield return null;
                }
                float rate = Mathf.Abs(turned / 3f);
                float radius = rate > 1f ? pace / Mathf.Max(1, frames) / (rate * Mathf.Deg2Rad) : 999f;
                move = Vector2.zero;
                Check(pilot, kind + " anda e vira", top > car.topSpeed * 0.88f && tilt < 12f && (radius < 30f || kind == "carro"), "maxima " + top.ToString("F1") + " de " + car.topSpeed + ", metade em " + half.ToString("F1") + " s, raio " + radius.ToString("F1") + " m, inclinacao " + tilt.ToString("F0"));
                car.ServerPlace(new Vector3(80f, labHeight + 0.1f, -14f), Quaternion.identity, Vector3.zero);
                yield return new WaitForSeconds(1f);
                move = Vector2.up;
                start = Time.time;
                float high = 0f;
                while (Time.time - start < 9f)
                {
                    high = Mathf.Max(high, car.transform.position.y - labHeight);
                    if (high > 24f) break;
                    yield return null;
                }
                move = Vector2.zero;
                pilot.Note(kind + " na rampa de " + slope + " graus: subiu " + high.ToString("F1") + " m em " + (Time.time - start).ToString("F1") + " s, vida " + car.health.Value.ToString("F0"));
                if (kind == "trator") Check(pilot, "trator sobe ladeira", high > 12f, high.ToString("F1") + " m");
                player.seat.ServerLeave(vehicle.CurrentPose());
                yield return new WaitForSeconds(0.4f);
                vehicle.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
            End(pilot);
        }

        static IEnumerator FarmPhotos(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            Vector3 spot = Meadow();
            foreach (string kind in new[] { "trator", "colheitadeira" })
            {
                player.motor.Teleport(spot + Vector3.up * 0.3f + Vector3.left * 9f, 0f);
                yield return new WaitForSeconds(2f);
                Vehicle vehicle = VehicleSystem.instance.Spawn(kind, spot + Vector3.up * 0.5f, Quaternion.Euler(0f, 30f, 0f), Swatch.ClothRed);
                if (vehicle == null) continue;
                vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
                yield return new WaitForSeconds(1.2f);
                yield return BoardFarm(pilot, player, vehicle);
                yield return new WaitForSeconds(2.2f);
                yield return Around(pilot, player, vehicle, "foto_" + kind);
                Transform body = vehicle.transform;
                Vector3 hips = vehicle.seats[0].anchor.position;
                yield return Photograph(pilot, player, "foto_" + kind + "_motorista", hips + body.TransformDirection(new Vector3(-2.3f, 0.7f, 1.5f)), hips + Vector3.up * 0.35f, 46f);
                yield return Snap(pilot, "foto_" + kind + "_perseguicao");
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.7f);
                yield return Snap(pilot, "foto_" + kind + "_cabine");
                move = new Vector2(-1f, 0f);
                yield return new WaitForSeconds(0.8f);
                yield return Snap(pilot, "foto_" + kind + "_cabine_vira");
                yield return Photograph(pilot, player, "foto_" + kind + "_rodas", body.TransformPoint(new Vector3(-5.2f, 1.2f, -3f)), body.TransformPoint(new Vector3(0f, 0.8f, 0f)));
                move = Vector2.zero;
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.4f);
                if (Game.world != null)
                {
                    Game.world.SkipToNight();
                    Game.world.cycleAnchor.Value -= Game.world.nightLength.Value * 0.35f;
                }
                vehicle.ToggleLights();
                yield return new WaitForSeconds(1.8f);
                yield return Snap(pilot, "noite_" + kind + "_perseguicao");
                yield return Photograph(pilot, player, "noite_" + kind, body.TransformPoint(new Vector3(-6f, 2.2f, 8.4f)), body.TransformPoint(new Vector3(0f, 1.2f, 1f)));
                Noon();
                player.seat.ServerLeave(vehicle.CurrentPose());
                yield return new WaitForSeconds(0.5f);
                if (vehicle.seats.Length > 1)
                {
                    player.seat.ServerEnter(vehicle, 1);
                    yield return new WaitForSeconds(1f);
                    hips = vehicle.seats[1].anchor.position;
                    yield return Photograph(pilot, player, "foto_" + kind + "_carona", hips + body.TransformDirection(new Vector3(-2.1f, 0.8f, 1.7f)), hips + Vector3.up * 0.35f, 46f);
                    player.seat.ServerLeave(vehicle.CurrentPose());
                    yield return new WaitForSeconds(0.5f);
                }
                vehicle.ServerSetup(1f, 0f);
                vehicle.ApplyDamage(new DamageInfo(500f, vehicle.center, Vector3.up, DamageSource.Explosion));
                yield return new WaitForSeconds(2.5f);
                yield return Photograph(pilot, player, "foto_" + kind + "_destroco", body.TransformPoint(new Vector3(-6f, 3f, 8f)), body.TransformPoint(new Vector3(0f, 1f, 0f)));
                vehicle.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.5f);
            }
            End(pilot);
        }

        static IEnumerator FarmHost(AutoPilot pilot, PlayerAgent player)
        {
            if (!Game.isHost)
            {
                yield return FarmGuest(pilot, player);
                yield break;
            }
            player.vitals.godMode = true;
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            player.motor.Teleport(new Vector3(-20f, labHeight + 0.2f, -10f), 0f);
            PlayerAgent guest = null;
            float limit = Time.time + 90f;
            float steady = 0f;
            while (steady < 6f && Time.time < limit)
            {
                PlayerAgent newest = Newest(player);
                steady = newest != null && newest == guest && newest.isIdentified ? steady + Time.deltaTime : 0f;
                guest = newest;
                yield return null;
            }
            if (guest == null)
            {
                Check(pilot, "convidado entrou", false, "ninguem chegou");
                End(pilot);
                yield break;
            }
            var combine = (VehicleHarvester)VehicleSystem.instance.Spawn("colheitadeira", new Vector3(0f, labHeight + 0.05f, -60f), Quaternion.identity, Swatch.ClothRed);
            combine.ServerSetup(combine.maxHealth, combine.tankLiters);
            yield return new WaitForSeconds(1f);
            guest.vitals.ServerReviveFull();
            guest.ServerTeleport(new Vector3(-2.6f, labHeight + 0.2f, -59f), 0f);
            yield return new WaitForSeconds(1.5f);
            limit = Time.time + 12f;
            while (!(guest.seat.isDriver && guest.seat.vehicle == combine) && Time.time < limit)
            {
                guest.seat.ServerEnter(combine, 0);
                yield return new WaitForSeconds(0.5f);
            }
            yield return new WaitForSeconds(2.6f);
            Check(pilot, "convidado dirige com laminas ligadas", guest.seat.isDriver && combine.OwnerClientId == guest.OwnerClientId && combine.isLethal, "giro no servidor " + combine.whirl.ToString("F2"));
            player.vitals.godMode = false;
            player.motor.Teleport(new Vector3(0f, labHeight + 0.1f, -20f), 180f);
            float health = player.vitals.health.Value;
            string cause = null;
            void Died(string text) => cause = text;
            GameEvents.localDied += Died;
            limit = Time.time + 14f;
            while (player.isAlive && Time.time < limit) yield return null;
            float gap = Vector3.Distance(player.transform.position, combine.bladeMiddle);
            Check(pilot, "anfitriao morre nas laminas do convidado", !player.isAlive, "vida antes " + health.ToString("F0") + ", distancia das laminas " + gap.ToString("F1") + " m, causa \"" + cause + "\"");
            GameEvents.localDied -= Died;
            yield return new WaitForSeconds(3f);
            guest.seat.ServerLeave(combine.CurrentPose());
            yield return new WaitForSeconds(2f);
            player.vitals.ServerReviveFull();
            player.vitals.godMode = true;
            combine.ServerPlace(new Vector3(0f, labHeight + 0.1f, -60f), Quaternion.identity, Vector3.zero);
            yield return new WaitForSeconds(1f);
            player.motor.Teleport(new Vector3(-2.6f, labHeight + 0.2f, -59f), 90f);
            yield return new WaitForSeconds(0.6f);
            yield return BoardFarm(pilot, player, combine);
            yield return new WaitForSeconds(2f);
            guest.vitals.ServerReviveFull();
            guest.ServerTeleport(new Vector3(0.8f, labHeight + 0.2f, -30f), 180f);
            yield return new WaitForSeconds(4f);
            Check(pilot, "convidado longe segue vivo", guest.isAlive, "a " + Vector3.Distance(guest.transform.position, combine.bladeMiddle).ToString("F0") + " m");
            move = Vector2.up;
            limit = Time.time + 9f;
            while (guest.isAlive && Time.time < limit) yield return null;
            Check(pilot, "convidado morre nas laminas do anfitriao", !guest.isAlive, "distancia " + Vector3.Distance(guest.transform.position, combine.bladeMiddle).ToString("F1") + " m");
            move = Vector2.zero;
            yield return new WaitForSeconds(2f);
            End(pilot);
        }

        static IEnumerator FarmShow(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            if (!Game.isHost)
            {
                yield return FarmAudience(pilot, player);
                yield break;
            }
            Noon();
            PlayerAgent guest = null;
            float limit = Time.time + 100f;
            float steady = 0f;
            while (steady < 6f && Time.time < limit)
            {
                PlayerAgent newest = Newest(player);
                steady = newest != null && newest == guest && newest.isIdentified ? steady + Time.deltaTime : 0f;
                guest = newest;
                yield return null;
            }
            if (guest == null)
            {
                Check(pilot, "convidado entrou", false, "ninguem chegou");
                End(pilot);
                yield break;
            }
            guest.vitals.godMode = true;
            foreach (Vehicle parked in Vehicle.all.Where(one => one is VehicleFarm).ToList()) parked.NetworkObject.Despawn(true);
            CropField field = CropField.all.OrderByDescending(one => one.plantCount).First();
            Bounds area = field.GetComponent<MeshRenderer>().bounds;
            var heart = new Vector3(area.center.x, Game.terrain.GetHeight(area.center.x, area.center.z), area.center.z);
            Vector3 back = Quaternion.Euler(0f, ClearWay(heart + Vector3.up * 0.6f), 0f) * Vector3.forward;
            Vector3 aside = Vector3.Cross(Vector3.up, back);
            Vector3 start = heart + back * 22f;
            start.y = Game.terrain.GetHeight(start.x, start.z) + 0.5f;
            Vector3 stand = heart + back * 11f + aside * 9f;
            stand.y = Game.terrain.GetHeight(stand.x, stand.z) + 0.2f;
            guest.ServerTeleport(stand, Mathf.Atan2(-aside.x, -aside.z) * Mathf.Rad2Deg);
            player.motor.Teleport(start + aside * 5f + Vector3.up * 0.5f, 0f);
            yield return new WaitForSeconds(3f);
            Vehicle combine = VehicleSystem.instance.Spawn("colheitadeira", start, Quaternion.LookRotation(-back, Vector3.up), Swatch.ClothRed);
            combine.ServerSetup(combine.maxHealth, combine.tankLiters);
            yield return new WaitForSeconds(1f);
            player.seat.ServerEnter(combine, 0);
            yield return new WaitForSeconds(4f);
            for (int i = 0; i < 3; i++) Game.enemies.ServerSpawn("gosma", heart + back * (9f - i * 2f) + aside * (i - 1f), 1f);
            move = Vector2.up;
            yield return new WaitForSeconds(3.4f);
            move = Vector2.zero;
            brake = true;
            yield return new WaitForSeconds(2f);
            brake = false;
            Check(pilot, "anfitriao colheu", CutPlants() > 0, "pes " + CutPlants() + ", cercas " + VehicleSystem.instance.smashed.Count);
            yield return new WaitForSeconds(14f);
            End(pilot);
        }

        static IEnumerator FarmAudience(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 120f;
            VehicleHarvester combine = null;
            while (Time.time < limit && combine == null)
            {
                combine = Vehicle.all.OfType<VehicleHarvester>().FirstOrDefault(one => one.bladesOn && one.whirl > 0.6f && (one.transform.position - player.transform.position).sqrMagnitude < 45f * 45f);
                yield return null;
            }
            Check(pilot, "convidado ve a colheitadeira ligada", combine != null, combine != null ? "a " + Vector3.Distance(combine.transform.position, player.transform.position).ToString("F0") + " m, giro " + combine.whirl.ToString("F2") : "nao apareceu");
            if (combine == null) yield break;
            for (int i = 0; i < 9; i++)
            {
                Vector3 eye = player.transform.position + Vector3.up * 2.6f;
                yield return Photograph(pilot, player, "plateia_" + i, eye, combine.transform.position + Vector3.up * 1.1f + combine.transform.forward * 2f, 62f);
                yield return new WaitForSeconds(0.75f);
            }
            Check(pilot, "convidado ve lavoura cortada e cerca caida", CutPlants() > 0 && VehicleSystem.instance.smashed.Count > 0, "pes " + CutPlants() + ", cercas na lista " + VehicleSystem.instance.smashed.Count);
        }

        static IEnumerator FarmGuest(AutoPilot pilot, PlayerAgent player)
        {
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            string cause = null;
            GameEvents.localDied += text => cause = text;
            float limit = Time.time + 80f;
            while (!player.seat.isDriver && Time.time < limit) yield return null;
            yield return new WaitForSeconds(3f);
            var combine = player.seat.vehicle as VehicleHarvester;
            Check(pilot, "convidado ve as laminas girando", combine != null && combine.bladesOn && combine.whirl > 0.9f, combine != null ? "giro " + combine.whirl.ToString("F2") : "sem colheitadeira");
            move = Vector2.up;
            limit = Time.time + 8f;
            while (player.seat.isDriver && Time.time < limit) yield return null;
            move = Vector2.zero;
            limit = Time.time + 45f;
            while (cause == null && Time.time < limit) yield return null;
            Check(pilot, "convidado recebe a causa da morte", cause != null, "\"" + cause + "\"");
        }
    }
}
