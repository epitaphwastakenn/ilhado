using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6VEIC
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterRoutes()
        {
            Mode("estradasViagem", Trip);
            Mode("estradasPasseio", Walk);
            Mode("estradasRede", Together);
        }

        static List<Vector3> Route(Vector3 from, float most, out string goal)
        {
            RoadNetwork network = Game.terrain.roadMap;
            var nodes = new List<Vector3>();
            var owners = new List<int>();
            var firsts = new List<int>();
            for (int i = 0; i < network.lines.Count; i++)
            {
                RoadLine line = network.lines[i];
                int count = Mathf.Max(1, Mathf.RoundToInt(line.length / 4f));
                firsts.Add(nodes.Count);
                for (int k = 0; k <= count; k++)
                {
                    nodes.Add(Flat3(line.PointAt(line.length * k / count, out _)));
                    owners.Add(i);
                }
            }
            firsts.Add(nodes.Count);
            from.y = 0f;
            var distance = new float[nodes.Count];
            var before = new int[nodes.Count];
            var done = new bool[nodes.Count];
            int start = 0;
            for (int i = 0; i < nodes.Count; i++)
            {
                distance[i] = float.MaxValue;
                before[i] = -1;
                if ((nodes[i] - from).sqrMagnitude < (nodes[start] - from).sqrMagnitude) start = i;
            }
            distance[start] = 0f;
            while (true)
            {
                int best = -1;
                for (int i = 0; i < nodes.Count; i++)
                {
                    if (!done[i] && distance[i] < float.MaxValue && (best < 0 || distance[i] < distance[best])) best = i;
                }
                if (best < 0) break;
                done[best] = true;
                for (int i = 0; i < nodes.Count; i++)
                {
                    if (done[i]) continue;
                    float gap = Vector3.Distance(nodes[i], nodes[best]);
                    bool linked = owners[i] == owners[best] ? Mathf.Abs(i - best) == 1 : gap < 5f;
                    if (!linked || distance[best] + gap >= distance[i]) continue;
                    distance[i] = distance[best] + gap;
                    before[i] = best;
                }
            }
            int target = -1;
            goal = "nada";
            IReadOnlyList<PoiSite> sites = Game.pois.siteList;
            for (int i = 0; i < network.lines.Count; i++)
            {
                RoadLine line = network.lines[i];
                if (line.site >= 0) continue;
                for (int end = 0; end < 2; end++)
                {
                    int site = end == 0 ? line.startSite : line.endSite;
                    int node = end == 0 ? firsts[i] : firsts[i + 1] - 1;
                    if (site < 0 || distance[node] > most || target >= 0 && distance[node] <= distance[target]) continue;
                    PoiKind kind = sites[site].info.kind;
                    if (kind != PoiKind.Village && kind != PoiKind.Military && kind != PoiKind.Trader) continue;
                    target = node;
                    goal = sites[site].info.name;
                }
            }
            var path = new List<Vector3>();
            for (int i = target; i >= 0; i = before[i]) path.Add(nodes[i]);
            path.Reverse();
            return path;
        }

        static VehicleCar PatrolCar(bool indoors)
        {
            VehicleCar found = null;
            foreach (Vehicle vehicle in Vehicle.all)
            {
                if (!vehicle.isPatrol || vehicle is not VehicleCar car) continue;
                bool roofed = Physics.Raycast(car.transform.position + Vector3.up * 2f, Vector3.up, 4f, Layers.worldMask, QueryTriggerInteraction.Ignore);
                if (roofed == indoors || found == null) found = car;
            }
            return found;
        }

        static IEnumerator Straight(VehicleCar car, float reach, float pace, float limit)
        {
            Vector3 origin = car.transform.position;
            Vector3 way = car.transform.forward;
            float end = Time.time + limit;
            while (Vector3.Dot(car.transform.position - origin, way) < reach && Time.time < end)
            {
                float turn = Vector3.SignedAngle(Vector3.ProjectOnPlane(car.transform.forward, Vector3.up), way, Vector3.up);
                move = new Vector2(Mathf.Clamp(turn / 16f, -1f, 1f), car.forwardSpeed < pace ? 1f : 0f);
                yield return null;
            }
        }

        static IEnumerator Cruise(AutoPilot pilot, PlayerAgent player, VehicleCar car, List<Vector3> path, float limit, Ride ride, StringBuilder places)
        {
            float start = Time.time;
            float slowed = 0f;
            float backing = 0f;
            float nextShot = 3f;
            int taken = 0;
            int at = 0;
            Vector3 last = car.transform.position;
            while (Time.time - start < limit && at < path.Count - 1)
            {
                Vector3 position = car.transform.position;
                position.y = 0f;
                float ahead = Mathf.Clamp(4.5f + car.speed * 0.55f, 5f, 14f);
                while (at < path.Count - 1 && (path[at] - position).magnitude < ahead) at++;
                Vector3 to = path[at] - position;
                float turn = Vector3.SignedAngle(Vector3.ProjectOnPlane(car.transform.forward, Vector3.up), to, Vector3.up);
                float bend = 0f;
                for (int k = at; k < Mathf.Min(path.Count - 1, at + 6); k++) bend = Mathf.Max(bend, Vector3.Angle(to, path[k + 1] - path[k]));
                float want = Mathf.Lerp(17f, 5f, Mathf.Clamp01(Mathf.Max(bend, Mathf.Abs(turn) * 1.5f) / 70f));
                move = new Vector2(Mathf.Clamp(turn / 15f, -1f, 1f), car.forwardSpeed < want ? 1f : car.forwardSpeed > want + 2.5f ? -0.7f : 0f);
                slowed = car.speed < 0.8f && Time.time - start > 2f ? slowed + Time.deltaTime : 0f;
                if (slowed > 1.2f)
                {
                    backing = 1.5f;
                    slowed = 0f;
                    ride.stuck += 1.2f;
                    places.Append(" preso em ").Append(car.transform.position.ToString("F0"));
                }
                if (backing > 0f)
                {
                    backing -= Time.deltaTime;
                    move = new Vector2(-Mathf.Sign(turn), -1f);
                }
                ride.distance += Vector3.Distance(car.transform.position, last);
                last = car.transform.position;
                ride.top = Mathf.Max(ride.top, car.speed);
                ride.tilt = Mathf.Max(ride.tilt, Vector3.Angle(car.transform.up, Vector3.up));
                if (car.groundedWheels == 0) ride.air += Time.deltaTime;
                if (car.isTipped) ride.flips++;
                ride.frames++;
                if (Time.time - start > nextShot && taken < 9)
                {
                    if (taken == 4) GameInput.SimulatePress(GameButton.Perspective);
                    yield return Snap(pilot, "v1" + taken + "_viagem");
                    taken++;
                    nextShot += 5f;
                }
                yield return null;
            }
            ride.seconds = Time.time - start;
            move = Vector2.zero;
        }

        static IEnumerator Trip(AutoPilot pilot, PlayerAgent player)
        {
            yield return Travel(pilot, player);
            End(pilot);
        }

        static IEnumerator Walk(AutoPilot pilot, PlayerAgent player)
        {
            yield return Stroll(pilot, player);
            End(pilot);
        }

        public static IEnumerator Travel(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            yield return new WaitForSeconds(1f);
            VehicleCar car = PatrolCar(true);
            Check(pilot, "viatura na garagem", car != null, "veiculos " + Vehicle.all.Count);
            if (car == null || Game.terrain.roadMap == null) yield break;
            Game.enemies.ServerKillAll(car.transform.position, 400f);
            car.ServerSetup(car.maxHealth, car.tankLiters);
            yield return Board(pilot, player, car);
            yield return Snap(pilot, "v00_garagem");
            Vector3 origin = car.transform.position;
            yield return Straight(car, 9.5f, 4f, 9f);
            Check(pilot, "viatura sai da garagem", Vector3.Distance(origin, car.transform.position) > 8f, Vector3.Distance(origin, car.transform.position).ToString("F1") + " m, vida " + car.health.Value.ToString("F0"));
            yield return Snap(pilot, "v01_saida");
            List<Vector3> path = Route(car.transform.position, 1000f, out string goal);
            pilot.Note("rota ate " + goal + ": " + PathLength(path).ToString("F0") + " m");
            var ride = new Ride();
            var places = new StringBuilder();
            yield return Cruise(pilot, player, car, path, 85f, ride, places);
            float left = path.Count > 0 ? Vector3.Distance(Vector3.ProjectOnPlane(car.transform.position, Vector3.up), path[path.Count - 1]) : 999f;
            Check(pilot, "viagem de viatura", left < 20f && ride.flips == 0 && ride.stuck < 3f, Tell(ride) + ", falta " + left.ToString("F0") + " m, vida " + car.health.Value.ToString("F0") + places);
            yield return Snap(pilot, "v02_chegada");
        }

        static bool Stand(PoiLootRoom room, float side, out Vector3 spot)
        {
            Quaternion turn = Quaternion.Euler(0f, room.yaw, 0f);
            for (float inset = 0.55f; inset < 1.8f; inset += 0.2f)
            {
                for (float slide = 0f; slide < 2.4f; slide += 0.3f)
                {
                    var local = new Vector3(side * Mathf.Max(0f, room.half.x - inset - slide), 0f, side * Mathf.Max(0f, room.half.y - inset));
                    spot = room.center + turn * local;
                    if (!Physics.CheckCapsule(spot + Vector3.up * 0.45f, spot + Vector3.up * 1.5f, 0.36f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) return true;
                }
            }
            spot = room.center;
            return false;
        }

        static IEnumerator Rooms(AutoPilot pilot, PlayerAgent player, string prefix)
        {
            IReadOnlyList<PoiLootRoom> rooms = Game.pois.lootRooms;
            int shown = 0;
            for (int i = 0; i < rooms.Count && shown < 9; i++)
            {
                if (rooms[i].outdoor || rooms[i].tag != LootTag.Police && rooms[i].tag != LootTag.Armory) continue;
                for (float side = -1f; side <= 1f; side += 2f)
                {
                    if (!Stand(rooms[i], side, out Vector3 spot)) continue;
                    Vector3 look = rooms[i].center - spot;
                    player.motor.Teleport(spot + Vector3.up * 0.05f, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
                    yield return new WaitForSeconds(0.5f);
                    yield return Snap(pilot, prefix + shown + (side < 0f ? "a_" : "b_") + rooms[i].tag);
                }
                shown++;
            }
        }

        public static IEnumerator Stroll(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            yield return new WaitForSeconds(1f);
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            yield return Rooms(pilot, player, "p1");
            RoadNetwork network = Game.terrain.roadMap;
            var stops = new List<Vector3>();
            var looks = new List<Vector3>();
            VehicleCar curb = PatrolCar(false);
            if (curb != null)
            {
                Vector3 side = curb.transform.right;
                stops.Add(curb.transform.position + side * 9f - curb.transform.forward * 5f);
                looks.Add(curb.transform.position);
                stops.Add(curb.transform.position - side * 5f + curb.transform.forward * 4f);
                looks.Add(curb.transform.position);
            }
            for (int i = 0; network != null && i < network.joints.Count && stops.Count < 5; i++)
            {
                RoadJoint joint = network.joints[i];
                RoadLine main = network.lines[joint.main];
                if (main.site >= 0 || main.kind != RoadClass.Highway || network.lines[joint.arm].kind != RoadClass.Highway && stops.Count > 3) continue;
                Vector2 tangent = main.Direction(joint.along);
                Vector2 side = new Vector2(tangent.y, -tangent.x) * joint.side;
                stops.Add(Flat3(joint.point - side * 1.5f - tangent * 15f));
                looks.Add(Flat3(joint.point + side * 6f));
            }
            for (int i = 0; network != null && i < network.caps.Count && stops.Count < 7; i++)
            {
                if (network.caps[i].radius <= 0f) continue;
                stops.Add(Flat3(network.caps[i].point - network.caps[i].outward * 9f));
                looks.Add(Flat3(network.caps[i].point));
            }
            for (int i = 0; network != null && i < network.lines.Count && stops.Count < 9; i++)
            {
                RoadLine line = network.lines[i];
                if (line.site >= 0 || line.kind != RoadClass.Highway || line.startSite < 0 || Game.pois.siteList[line.startSite].streets == null) continue;
                stops.Add(Flat3(line.PointAt(Mathf.Min(line.length * 0.6f, 46f), out _)));
                looks.Add(Flat3(line.PointAt(12f, out _)));
            }
            for (int night = 0; night < 2; night++)
            {
                if (night == 1)
                {
                    Game.world.SkipToNight();
                    yield return new WaitForSeconds(3f);
                    yield return Rooms(pilot, player, "p3");
                }
                for (int i = 0; i < stops.Count; i++)
                {
                    Vector3 stop = stops[i];
                    stop.y = Game.terrain.GetHeight(stop.x, stop.z) + 0.4f;
                    Vector3 look = looks[i] - stops[i];
                    player.motor.Teleport(stop, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
                    yield return new WaitForSeconds(0.9f);
                    if (i % 2 == 1) GameInput.SimulatePress(GameButton.Perspective);
                    yield return new WaitForSeconds(0.7f);
                    yield return Snap(pilot, (night == 0 ? "p2" : "p4") + i + "_fora");
                    if (i % 2 == 1) GameInput.SimulatePress(GameButton.Perspective);
                }
            }
            Noon();
            yield return new WaitForSeconds(1f);
        }

        static string Signature()
        {
            var text = new StringBuilder();
            RoadNetwork network = Game.terrain.roadMap;
            double sum = 0d;
            for (int i = 0; network != null && i < network.lines.Count; i++)
            {
                for (int k = 0; k < network.lines[i].heights.Length; k++) sum += network.lines[i].heights[k] * (k % 7 + 1);
            }
            int solid = 0;
            foreach (MeshCollider part in Object.FindObjectsByType<MeshCollider>(FindObjectsInactive.Exclude))
            {
                if (part.name == "PistaColisor") solid++;
            }
            text.Append("linhas=").Append(network != null ? network.lines.Count : 0).Append(" metros=").Append((network != null ? network.totalLength : 0f).ToString("F2")).Append(" alturas=").Append(sum.ToString("F2")).Append(" pistas=").Append(solid).Append(" caixas=").Append(Game.pois.crateSpots.Count).Append(" vagas=").Append(Game.pois.vehicleSpots.Count);
            int patrols = 0;
            int dressed = 0;
            foreach (Vehicle vehicle in Vehicle.all)
            {
                if (!vehicle.isPatrol) continue;
                patrols++;
                bool whole = false;
                foreach (MeshFilter part in vehicle.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (part.name == "Pintura") whole = part.sharedMesh != null && part.sharedMesh.vertexCount > 0 && part.gameObject.activeInHierarchy;
                }
                if (whole) dressed++;
            }
            text.Append(" viaturas=").Append(patrols).Append(" vestidas=").Append(dressed);
            return text.ToString();
        }

        static IEnumerator Together(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            yield return new WaitForSeconds(3f);
            pilot.Note("ASSINATURA " + Signature());
            if (player.IsServer)
            {
                VehicleCar garage = PatrolCar(true);
                if (garage != null) Game.enemies.ServerKillAll(garage.transform.position, 400f);
                float limit = Time.time + 90f;
                while (Time.time < limit && (garage == null || garage.driver == null || garage.driver == player)) yield return null;
                Check(pilot, "cliente dirige a viatura", garage != null && garage.driver != null && garage.driver != player, garage != null ? "dono " + garage.OwnerClientId : "sem viatura");
                Vector3 before = garage != null ? garage.transform.position : Vector3.zero;
                yield return new WaitForSeconds(9f);
                Check(pilot, "servidor ve a viatura sair", garage != null && Vector3.Distance(before, garage.transform.position) > 7f, garage != null ? Vector3.Distance(before, garage.transform.position).ToString("F1") + " m" : "-");
                yield return new WaitForSeconds(6f);
                End(pilot);
                yield break;
            }
            VehicleCar car = PatrolCar(true);
            Check(pilot, "viatura existe no cliente", car != null, "veiculos " + Vehicle.all.Count);
            if (car != null)
            {
                player.motor.Teleport(car.transform.TransformPoint(new Vector3(-1.9f, 0.2f, 0.2f)), car.transform.eulerAngles.y + 90f);
                yield return new WaitForSeconds(1.5f);
                yield return Take(pilot, player, car);
                Vector3 origin = car.transform.position;
                yield return Straight(car, 9.5f, 4f, 9f);
                move = Vector2.zero;
                Check(pilot, "cliente sai da garagem", Vector3.Distance(origin, car.transform.position) > 8f, Vector3.Distance(origin, car.transform.position).ToString("F1") + " m");
                yield return new WaitForSeconds(3f);
            }
            End(pilot);
        }
    }
}
