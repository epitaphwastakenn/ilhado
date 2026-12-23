using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7TERRA
    {
        const float yardStep = 0.7f;
        const int yardTurns = 48;
        static readonly Collider[] yardHits = new Collider[24];

        struct Pace
        {
            public Vector3 position;
            public float yaw;
            public int from;
            public float cost;
            public int gear;
            public int shifts;
        }

        static IEnumerator Yard(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            yield return new WaitForSeconds(2f);
            foreach (VehicleSpot bay in Bays())
            {
                PoiInfo poi = Game.pois.pois.OrderBy(one => (one.position - bay.position).sqrMagnitude).First();
                player.motor.Teleport(bay.position + Vector3.up * 9f, 0f);
                yield return new WaitForSeconds(1.6f);
                foreach (string kind in kinds)
                {
                    var car = VehicleSystem.instance.PrefabOf(kind) as VehicleCar;
                    bool free = Leaves(car, bay, 0f, false, out string way);
                    string alone = free ? string.Empty : Leaves(car, bay, 0f, true, out string other) ? ", sem os outros veiculos sai: " + other : ", nem sem os outros veiculos";
                    Check(pilot, kind + " sai da vaga em " + poi.name, free, way + alone + ", " + Vector3.Distance(bay.position, poi.position).ToString("F0") + " m da base, sorteio " + PoiVehicles.ArmorFor(bay.seed));
                    yield return null;
                }
            }
            Loot(pilot);
            Vector3 spot = Meadow(130f, 420f, 14f);
            player.motor.Teleport(spot + Vector3.up * 0.4f + Vector3.left * 7f, 0f);
            yield return new WaitForSeconds(2.5f);
            var truck = Make("caminhao_misseis", spot + Vector3.up * 0.5f, 20f, true) as VehicleLauncher;
            yield return new WaitForSeconds(1.4f);
            yield return Board(pilot, player, truck, 1);
            yield return Roofed(pilot, player, truck);
            player.seat.ServerLeave(truck.CurrentPose());
            yield return new WaitForSeconds(0.5f);
            truck.NetworkObject.Despawn(true);
            yield return Stored(pilot, player);
            End(pilot);
        }

        static List<VehicleSpot> Bays()
        {
            var bays = new List<VehicleSpot>();
            foreach (VehicleSpot spot in Game.pois.vehicleSpots.Where(one => one.kind == PoiVehicles.armorSpot))
            {
                VehicleSpot bay = spot;
                Vehicle live = Vehicle.all.FirstOrDefault(one => one != null && one.spotKey == spot.key);
                if (live != null)
                {
                    bay.position = live.transform.position;
                    bay.rotation = Quaternion.Euler(0f, live.transform.eulerAngles.y, 0f);
                }
                bays.Add(bay);
            }
            return bays;
        }

        static bool Leaves(VehicleCar car, VehicleSpot spot, float extra, bool alone, out string way)
        {
            float begin = spot.rotation.eulerAngles.y + extra;
            float turn = car.pivotRate > 0f ? 2.5f : car.wheelBase / Mathf.Tan(car.steerAngle * Mathf.Deg2Rad);
            float bend = yardStep / turn * Mathf.Rad2Deg;
            var paces = new List<Pace>();
            var known = new HashSet<Vector3Int>();
            var open = new SortedDictionary<int, Queue<int>>();
            paces.Add(new Pace { position = spot.position, yaw = begin, from = -1 });
            open[0] = new Queue<int>(new[] { 0 });
            int swaps = 0;
            if (Bumps(car, spot.position, begin, alone, out string first))
            {
                way = "a propria vaga bate em " + first;
                return false;
            }
            string last = "nada";
            while (open.Count > 0 && paces.Count < 160000)
            {
                KeyValuePair<int, Queue<int>> bucket = open.First();
                int index = bucket.Value.Dequeue();
                if (bucket.Value.Count == 0) open.Remove(bucket.Key);
                Pace now = paces[index];
                Vector3 gone = now.position - spot.position;
                gone.y = 0f;
                if (gone.magnitude > 48f)
                {
                    way = "caminho de " + now.cost.ToString("F0") + " m, " + now.shifts + " trocas de marcha, " + paces.Count + " passos vistos";
                    return true;
                }
                for (int gear = -1; gear <= 1; gear += 2)
                {
                    for (int steer = -1; steer <= 1; steer++)
                    {
                        float yaw = now.yaw + steer * bend * gear;
                        Vector3 next = now.position + Quaternion.Euler(0f, (yaw + now.yaw) * 0.5f, 0f) * Vector3.forward * (gear * yardStep);
                        next.y = Game.terrain.GetHeight(next.x, next.z);
                        var key = new Vector3Int(Mathf.RoundToInt(next.x / 0.6f), Mathf.RoundToInt(Mathf.Repeat(yaw, 360f) / 360f * yardTurns) % yardTurns, Mathf.RoundToInt(next.z / 0.6f));
                        if (!known.Add(key)) continue;
                        if (next.y < Game.terrain.seaLevel + 0.2f || Mathf.Abs(next.y - now.position.y) > 0.5f) continue;
                        if (Bumps(car, next, yaw, alone, out string blocker))
                        {
                            last = blocker;
                            swaps++;
                            continue;
                        }
                        bool swap = now.gear != 0 && now.gear != gear;
                        float cost = now.cost + yardStep * (gear < 0 ? 1.15f : 1f) + (swap ? 4f : 0f);
                        int rank = Mathf.RoundToInt((cost - gone.magnitude) * 2f) + 200;
                        if (!open.TryGetValue(rank, out Queue<int> line)) open[rank] = line = new Queue<int>();
                        line.Enqueue(paces.Count);
                        paces.Add(new Pace { position = next, yaw = yaw, from = index, cost = cost, gear = gear, shifts = now.shifts + (swap ? 1 : 0) });
                    }
                }
            }
            way = "PRESO depois de " + paces.Count + " passos e " + swaps + " batidas, a ultima em " + last;
            return false;
        }

        static bool Bumps(VehicleCar car, Vector3 position, float yaw, bool alone, out string blocker)
        {
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Bounds shape = car.shape;
            float low = 0.55f;
            float high = shape.max.y;
            Vector3 middle = position + turn * new Vector3(shape.center.x, 0f, shape.center.z) + Vector3.up * ((low + high) * 0.5f);
            var half = new Vector3(shape.extents.x + 0.08f, (high - low) * 0.5f, shape.extents.z + 0.08f);
            int count = Physics.OverlapBoxNonAlloc(middle, half, yardHits, turn, Layers.groundMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider part = yardHits[i];
                if (part is TerrainCollider || part.name.StartsWith("Terra") || part.GetComponentInParent<ResourceNode>() is ResourceNode node && node.kind == ResourceKind.Wood) continue;
                Vehicle other = Vehicle.Of(part);
                if (other != null && (alone || kinds.Contains(other.kind))) continue;
                blocker = other != null ? other.kind : part.transform.parent != null ? part.transform.parent.name + "/" + part.name : part.name;
                return true;
            }
            blocker = null;
            return false;
        }

        static void Clock(bool night)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + 0.5f * world.nightLength.Value : 0.42f * world.dayLength.Value;
            world.cycleAnchor.Value = Unity.Netcode.NetworkManager.Singleton.ServerTime.Time - time;
        }

        static IEnumerator Review(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            foreach (VehicleSpot bay in Bays())
            {
                player.motor.Teleport(bay.position + Vector3.up * 9f, 0f);
                yield return new WaitForSeconds(1.2f);
                foreach (string kind in kinds)
                {
                    var car = VehicleSystem.instance.PrefabOf(kind) as VehicleCar;
                    foreach (float extra in new[] { 0f, 180f, 90f, -90f }) pilot.Note(kind + " girado " + extra + " em " + bay.key + ": " + (Leaves(car, bay, extra, false, out string way) ? "sai, " : "") + way);
                    yield return null;
                }
            }
            Vector3 spot = Meadow(130f, 420f, 14f);
            player.motor.Teleport(spot + Vector3.up * 0.4f + Vector3.left * 7f, 0f);
            yield return new WaitForSeconds(2.5f);
            yield return Album(pilot, player, spot);
            End(pilot);
        }

        static void Loot(AutoPilot pilot)
        {
            foreach (LootTable table in Game.data.lootTables)
            {
                float total = table.entries.Where(one => one != null && one.weight > 0f).Sum(one => one.weight);
                string found = string.Join(" ", table.entries.Where(one => one != null && one.item != null && VehicleArmament.IsAmmo(one.item)).Select(one => one.item.id + "=" + (one.weight / total * (table.rolls.x + table.rolls.y) * 50f).ToString("F1") + "%"));
                if (found.Length > 0) pilot.Note("saque " + table.id + ": " + found);
            }
        }

        static IEnumerator Album(AutoPilot pilot, PlayerAgent player, Vector3 spot)
        {
            foreach (string kind in kinds)
            {
                Clock(false);
                var car = Make(kind, spot + Vector3.up * 0.5f, 20f, true) as VehicleCar;
                yield return new WaitForSeconds(1.4f);
                yield return Board(pilot, player, car);
                foreach (int post in car.seats.Length > 2 ? new[] { 0, 1, 3, 6 } : new[] { 0, 1 })
                {
                    if (post > 0)
                    {
                        player.seat.ServerLeave(car.CurrentPose());
                        yield return new WaitForSeconds(0.4f);
                        player.seat.ServerEnter(car, post);
                        yield return new WaitForSeconds(0.8f);
                    }
                    Transform anchor = car.seats[post].anchor;
                    yield return Crew(pilot, player, kind + "_tripulante" + post, anchor.position + car.transform.TransformDirection(new Vector3(-0.75f, 0.45f, 1f)).normalized * 5.5f + Vector3.up * 0.6f, anchor.position + Vector3.up * 0.4f);
                    if (post == 0 || post == 1) yield return Crew(pilot, player, kind + "_dentro" + post, car.transform.TransformPoint(car.shape.center + new Vector3(0f, 0.1f, kind == "apc" ? -1.9f : -0.4f)), anchor.position + Vector3.up * 0.3f);
                }
                player.seat.ServerLeave(car.CurrentPose());
                yield return new WaitForSeconds(0.4f);
                player.seat.ServerEnter(car, 0);
                yield return new WaitForSeconds(0.5f);
                Clock(true);
                if (!car.lights.Value) car.ToggleLights();
                yield return new WaitForSeconds(1.2f);
                yield return Around(pilot, player, car, kind + "_noite");
                yield return Snap(pilot, kind + "_noite_perseguicao");
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.7f);
                yield return Snap(pilot, kind + "_noite_cabine");
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.4f);
                GameInput.SimulatePress(GameButton.Rotate);
                yield return new WaitForSeconds(1f);
                if (kind != "caminhao_misseis")
                {
                    aiming = true;
                    yield return new WaitForSeconds(0.8f);
                    yield return Snap(pilot, kind + "_noite_mira");
                    aiming = false;
                    yield return new WaitForSeconds(0.6f);
                    GameInput.simulatedFireFrame = Time.frameCount;
                    firing = true;
                    yield return null;
                    yield return null;
                    yield return Snap(pilot, kind + "_noite_tiro");
                    firing = false;
                    yield return new WaitForSeconds(0.5f);
                }
                else yield return Roofed(pilot, player, car as VehicleLauncher);
                player.seat.ServerLeave(car.CurrentPose());
                yield return new WaitForSeconds(0.4f);
                car.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
            Clock(false);
            foreach ((string id, int amount) in new[] { ("municao_30mm", 24), ("obus_tanque", 2), ("missil_tatico", 1) }) DebugCheats.Give(player, id, amount);
            yield return new WaitForSeconds(0.6f);
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(1.2f);
            yield return Snap(pilot, "inventario");
            Game.ui.CloseAll();
        }

        static IEnumerator Crew(AutoPilot pilot, PlayerAgent player, string name, Vector3 position, Vector3 target)
        {
            PlayerCameraRig rig = player.cameraRig;
            rig.enabled = false;
            if (rig.viewModelCamera != null) rig.viewModelCamera.cullingMask = 0;
            rig.transform.SetPositionAndRotation(position, Quaternion.LookRotation(target - position));
            rig.worldCamera.transform.localRotation = Quaternion.identity;
            float before = rig.worldCamera.fieldOfView;
            rig.worldCamera.fieldOfView = 50f;
            player.model.SetHeadless(false);
            player.model.SetFirstPersonMode(false);
            yield return null;
            yield return new WaitForEndOfFrame();
            pilot.Shot(name);
            yield return null;
            rig.worldCamera.fieldOfView = before;
            rig.enabled = true;
        }

        static IEnumerator Roofed(AutoPilot pilot, PlayerAgent player, VehicleLauncher truck)
        {
            Vector3 goal = Vector3.zero;
            for (int i = 0; i < 300 && goal == Vector3.zero; i++)
            {
                if (Game.terrain.TrySpawnPoint(truck.transform.position, 150f, 300f, out Vector3 found) && truck.Refusal(found) == null) goal = found;
            }
            GameObject roof = Slab("Teto", truck.transform.position + Vector3.up * 8f, new Vector3(16f, 0.4f, 16f), Quaternion.identity);
            yield return new WaitForSeconds(0.6f);
            truck.TargetRpc(goal);
            yield return new WaitForSeconds(2f);
            Check(pilot, "nao ergue debaixo de teto", !truck.raised.Value && truck.aimed.Value && truck.WeaponBlock(0) == "Tem algo em cima", "aviso " + truck.WeaponBlock(0));
            Object.Destroy(roof);
            float limit = Time.time + 9f;
            while (!(truck.isErect && truck.WeaponBlock(0) == null) && Time.time < limit) yield return null;
            Check(pilot, "ergue no ceu aberto", truck.isErect && truck.WeaponBlock(0) == null, "braco " + truck.lift01.ToString("F2") + ", aviso " + truck.WeaponBlock(0));
            yield return Around(pilot, player, truck, "caminhao_misseis_noite_erguido");
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return new WaitForSeconds(0.8f);
            yield return Photograph(pilot, player, "caminhao_misseis_noite_lancamento", truck.transform.TransformPoint(new Vector3(-13f, 3.2f, 6f)), truck.transform.TransformPoint(new Vector3(0f, 5f, -4f)), 62f);
            Check(pilot, "lanca depois do teto", truck.armament.rounds.Value[0] == 1, "cargas " + truck.armament.rounds.Value[0]);
        }

        static IEnumerator Stored(AutoPilot pilot, PlayerAgent player)
        {
            ushort shell = Game.items.IndexOf("obus_tanque");
            DebugCheats.Give(player, "obus_tanque", 2);
            yield return new WaitForSeconds(0.4f);
            var amounts = new Dictionary<string, int> { { "apc", 37 }, { "tanque", 5 }, { "caminhao_misseis", 1 } };
            foreach (KeyValuePair<string, int> pair in amounts)
            {
                Vehicle made = VehicleSystem.instance.ServerSpawnAdmin(pair.Key, player.transform);
                if (made == null)
                {
                    Check(pilot, "admin cria " + pair.Key, false, "sem lugar");
                    continue;
                }
                made.armament.ServerRestore(new[] { pair.Value });
                if (pair.Key != "tanque") continue;
                made.lockOwner.Value = "Vizinho";
                made.locked.Value = true;
                player.motor.Teleport(made.transform.TransformPoint(new Vector3(-made.shape.extents.x - 1.1f, 0.3f, 0.2f)), made.transform.eulerAngles.y + 90f);
                yield return new WaitForSeconds(0.6f);
                string prompt = made.GetPrompt(player);
                made.armament.TryLoad(player);
                yield return new WaitForSeconds(0.5f);
                Check(pilot, "trancado de outro grupo nao recebe municao", !prompt.Contains("Carregar") && made.armament.rounds.Value[0] == 5 && player.inventory.model.Count(shell) == 2, "aviso " + prompt + ", cargas " + made.armament.rounds.Value[0]);
            }
            Game.save.SaveWorld();
            pilot.Note("salvo: " + string.Join(" ", Vehicle.all.Where(one => kinds.Contains(one.kind)).Select(one => one.kind + "=" + one.armament.rounds.Value[0] + (one.isLocked ? " trancado" : ""))));
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Back(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(2f);
            pilot.Note("voltou: " + string.Join(" ", Vehicle.all.Where(one => kinds.Contains(one.kind)).Select(one => one.kind + "=" + one.armament.rounds.Value[0] + (one.isLocked ? " trancado" : ""))));
            foreach ((string kind, int amount) in new[] { ("apc", 37), ("tanque", 5), ("caminhao_misseis", 1) }) Check(pilot, kind + " volta com as cargas", Vehicle.all.Count(one => one.kind == kind && one.armament.rounds.Value[0] == amount && one.isLocked == (kind == "tanque")) == 1, amount.ToString());
            End(pilot);
        }

        static Vector3 Quiet()
        {
            Vector3 spot = Vector3.zero;
            for (int i = 0; i < 30; i++)
            {
                spot = Meadow(130f, 420f, 12f);
                if (Game.pois.pois.All(one => (one.position - spot).sqrMagnitude > 85f * 85f)) return spot;
            }
            return spot;
        }

        static IEnumerator LateHost(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            Vector3 spot = Quiet();
            player.motor.Teleport(spot + Vector3.up * 0.4f + Vector3.left * 8f, 0f);
            yield return new WaitForSeconds(2f);
            var truck = Make("caminhao_misseis", spot + Vector3.up * 0.4f, 0f, true) as VehicleLauncher;
            yield return new WaitForSeconds(1.2f);
            yield return Board(pilot, player, truck, 1);
            Vector3 goal = Vector3.zero;
            for (int i = 0; i < 400 && goal == Vector3.zero; i++)
            {
                if (Game.terrain.TrySpawnPoint(spot, 380f, 640f, out Vector3 found) && truck.Refusal(found) == null) goal = found;
            }
            truck.TargetRpc(goal);
            pilot.Note("alvo a " + truck.FlatDistance(goal).ToString("F0") + " m");
            float limit = Time.time + 260f;
            PlayerAgent guest = null;
            float seen = 0f;
            while (Time.time < limit && seen < 12f)
            {
                guest = Game.players.FirstOrDefault(one => one != null && one != player && one.IsSpawned && one.isIdentified);
                if (guest != null) seen += Time.deltaTime;
                truck.health.Value = truck.maxHealth;
                if (truck.isErect && truck.WeaponBlock(0) == null && Object.FindAnyObjectByType<VehicleMissile>() == null)
                {
                    GameInput.simulatedFireFrame = Time.frameCount;
                    yield return new WaitForSeconds(0.3f);
                    truck.armament.ServerFill();
                }
                yield return null;
            }
            Check(pilot, "convidado atrasado chegou", guest != null, guest != null ? guest.displayName : "ninguem");
            if (guest == null)
            {
                End(pilot);
                yield break;
            }
            Vehicle apc = Make("apc", spot + Vector3.up * 0.6f + Vector3.right * 9f, 0f, true);
            yield return new WaitForSeconds(1.2f);
            player.seat.ServerLeave(truck.CurrentPose());
            yield return new WaitForSeconds(0.4f);
            player.seat.ServerEnter(apc, 0);
            guest.seat.ServerEnter(apc, 4);
            yield return new WaitForSeconds(11f);
            guest.seat.ServerLeave(apc.CurrentPose());
            yield return new WaitForSeconds(0.5f);
            guest.seat.ServerEnter(apc, 1);
            yield return new WaitForSeconds(2.5f);
            move = new Vector2(1f, 0.8f);
            yield return new WaitForSeconds(7f);
            move = Vector2.zero;
            yield return new WaitForSeconds(3f);
            End(pilot);
        }

        static IEnumerator LateGuest(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 6f;
            VehicleLauncher truck = null;
            while (truck == null && Time.time < limit)
            {
                truck = Object.FindAnyObjectByType<VehicleLauncher>();
                yield return null;
            }
            Check(pilot, "ve o braco erguido ao entrar", truck != null && truck.raised.Value && truck.lift01 > 0.99f && truck.armament.turrets[0].pitchNow > 70f, truck != null ? "braco " + truck.lift01.ToString("F2") + ", giro " + truck.armament.turrets[0].pitchNow.ToString("F0") : "sem caminhao");
            if (truck == null) yield break;
            limit = Time.time + 20f;
            VehicleMissile missile = null;
            while (missile == null && Time.time < limit)
            {
                missile = Object.FindAnyObjectByType<VehicleMissile>();
                yield return null;
            }
            yield return null;
            bool flying = missile != null && missile.flight.Value.time > 0d;
            Vector3 place = flying ? missile.transform.position : Vector3.zero;
            float gap = flying ? Vector3.Distance(place, missile.flight.Value.At(Unity.Netcode.NetworkManager.Singleton.ServerTime.Time, out _)) : 999f;
            Check(pilot, "ve o missil no ar", flying && gap < 12f, flying ? "a " + (place.y - truck.transform.position.y).ToString("F0") + " m de altura, erro " + gap.ToString("F1") : "sem missil");
            Transform body = truck.transform;
            yield return Photograph(pilot, player, "tarde_caminhao", body.TransformPoint(new Vector3(-10f, 4f, 9f)), body.TransformPoint(new Vector3(0f, 3f, -1f)), 60f);
            if (missile != null) yield return Photograph(pilot, player, "tarde_missil", missile.transform.position + new Vector3(16f, -8f, 10f), missile.transform.position, 50f);
            limit = Time.time + 25f;
            while (!(player.seat.isSeated && player.seat.vehicle.kind == "apc") && Time.time < limit) yield return null;
            if (!player.seat.isSeated) yield break;
            yield return new WaitForSeconds(0.5f);
            for (int i = 0; i < 5 && player.cameraRig.isThirdPerson; i++)
            {
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.6f);
            }
            Vehicle apc = player.seat.vehicle;
            PlayerAgent host = apc.seats[0].occupant;
            lookPoint = apc.seats[0].anchor.position + Vector3.up * 0.5f;
            looking = true;
            yield return new WaitForSeconds(1f);
            Check(pilot, "ve o motorista de dentro", host != null && host.model != null && !host.model.firstPerson, host != null ? "motorista " + host.displayName : "sem motorista");
            yield return Snap(pilot, "tarde_motorista");
            GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(1f);
            Check(pilot, "de fora a tripulacao some", host != null && host.model.firstPerson, "terceira pessoa " + player.cameraRig.isThirdPerson);
            looking = false;
            limit = Time.time + 12f;
            while (!(player.seat.isSeated && player.seat.index == 1) && Time.time < limit) yield return null;
            yield return new WaitForSeconds(1.5f);
            float kept = player.motor.yaw;
            float heading = apc.transform.eulerAngles.y;
            float swung = 0f;
            float swayed = 0f;
            limit = Time.time + 8f;
            while (Time.time < limit)
            {
                swayed = Mathf.Max(swayed, Mathf.Abs(Mathf.DeltaAngle(kept, player.motor.yaw)));
                swung = Mathf.Max(swung, Mathf.Abs(Mathf.DeltaAngle(heading, apc.transform.eulerAngles.y)));
                yield return null;
            }
            Check(pilot, "mira do artilheiro fica no mundo", player.seat.index == 1 && swung > 40f && swayed < 1f, "casco girou " + swung.ToString("F0") + ", mira andou " + swayed.ToString("F1"));
            pilot.Note("TERRA convidado OK=" + passed + " FALHA=" + failed);
        }
    }
}
