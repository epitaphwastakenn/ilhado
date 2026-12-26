using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6VEIC
    {
        static List<Vector3> RoadPath(int from, int to)
        {
            RoadNetwork network = Game.terrain.roadMap;
            var nodes = new List<Vector3>();
            var links = new List<List<int>>();
            var firsts = new List<int>();
            var counts = new List<int>();
            for (int i = 0; i < network.lines.Count; i++)
            {
                RoadLine line = network.lines[i];
                int count = Mathf.Max(1, Mathf.RoundToInt(line.length / 4f));
                firsts.Add(nodes.Count);
                counts.Add(count);
                for (int k = 0; k <= count; k++)
                {
                    nodes.Add(Flat3(line.PointAt(line.length * k / count, out _)));
                    links.Add(new List<int>());
                    if (k == 0) continue;
                    links[nodes.Count - 1].Add(nodes.Count - 2);
                    links[nodes.Count - 2].Add(nodes.Count - 1);
                }
            }
            foreach (RoadJoint joint in network.joints)
            {
                RoadLine main = network.lines[joint.main];
                int near = firsts[joint.main] + Mathf.Clamp(Mathf.RoundToInt(joint.along / main.length * counts[joint.main]), 0, counts[joint.main]);
                int tip = joint.atStart ? firsts[joint.arm] : firsts[joint.arm] + counts[joint.arm];
                links[near].Add(tip);
                links[tip].Add(near);
            }
            var distance = new float[nodes.Count];
            var before = new int[nodes.Count];
            var done = new bool[nodes.Count];
            for (int i = 0; i < nodes.Count; i++)
            {
                distance[i] = float.MaxValue;
                before[i] = -1;
            }
            for (int i = 0; i < network.lines.Count; i++)
            {
                if (network.lines[i].startSite == from) distance[firsts[i]] = 0f;
                if (network.lines[i].endSite == from) distance[firsts[i] + counts[i]] = 0f;
            }
            Bridge(network, firsts, counts, links);
            while (true)
            {
                int best = -1;
                for (int i = 0; i < nodes.Count; i++) if (!done[i] && distance[i] < float.MaxValue && (best < 0 || distance[i] < distance[best])) best = i;
                if (best < 0) break;
                done[best] = true;
                foreach (int next in links[best])
                {
                    float reach = distance[best] + Mathf.Max(0.5f, Vector3.Distance(nodes[next], nodes[best]));
                    if (done[next] || reach >= distance[next]) continue;
                    distance[next] = reach;
                    before[next] = best;
                }
            }
            int target = -1;
            for (int i = 0; i < network.lines.Count; i++)
            {
                for (int end = 0; end < 2; end++)
                {
                    if ((end == 0 ? network.lines[i].startSite : network.lines[i].endSite) != to) continue;
                    int node = end == 0 ? firsts[i] : firsts[i] + counts[i];
                    if (distance[node] < float.MaxValue && (target < 0 || distance[node] < distance[target])) target = node;
                }
            }
            var path = new List<Vector3>();
            for (int i = target; i >= 0; i = before[i]) path.Add(nodes[i]);
            path.Reverse();
            return path;
        }

        static void Bridge(RoadNetwork network, List<int> firsts, List<int> counts, List<List<int>> links)
        {
            for (int s = 0; s < Game.pois.siteList.Count; s++)
            {
                if (Game.pois.siteList[s].cavern != "ponte" && Game.pois.siteList[s].cavern != "vila") continue;
                var ends = new List<int>();
                for (int i = 0; i < network.lines.Count; i++)
                {
                    if (network.lines[i].startSite == s) ends.Add(firsts[i]);
                    if (network.lines[i].endSite == s) ends.Add(firsts[i] + counts[i]);
                }
                foreach (int a in ends) foreach (int b in ends) if (a != b) links[a].Add(b);
            }
        }

        static int SiteOf(string cavern)
        {
            for (int i = 0; i < Game.pois.siteList.Count; i++) if (Game.pois.siteList[i].cavern == cavern) return i;
            return -1;
        }

        public static void RegisterCavern()
        {
            Mode("abismoViagem", CavernDrive);
            Mode("abismoPassos", CavernWalk);
            Mode("abismoTudo", AutoPilot80ALICERCE.Everything);
        }

        public static IEnumerator Travels(AutoPilot pilot, PlayerAgent player)
        {
            yield return Legs(pilot, player);
            yield return Hike(pilot, player);
            End(pilot);
        }

        static IEnumerator CavernDrive(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            yield return Legs(pilot, player);
            End(pilot);
        }

        static IEnumerator Legs(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            yield return new WaitForSeconds(1f);
            string[,] legs = { { "afundado", "vila" }, { "vila", "cidadela" }, { "cidadela", "ferro" } };
            Game.enemies.ServerKillAll(Vector3.zero, 2000f);
            for (int leg = 0; leg < legs.GetLength(0); leg++)
            {
                int from = SiteOf(legs[leg, 0]);
                int to = SiteOf(legs[leg, 1]);
                List<Vector3> path = RoadPath(from, to);
                string name = legs[leg, 0] + " até " + legs[leg, 1];
                if (path.Count < 4)
                {
                    Check(pilot, name, false, "sem caminho de estrada");
                    continue;
                }
                Vector3 start = path[2];
                start.y = Game.terrain.GetHeight(start.x, start.z) + 0.4f;
                Vector3 way = path[Mathf.Min(5, path.Count - 1)] - path[2];
                Vehicle vehicle = VehicleSystem.instance.Spawn("jipe", start, Quaternion.LookRotation(new Vector3(way.x, 0f, way.z)), Swatch.ClothBlue);
                vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
                yield return new WaitForSeconds(1.5f);
                yield return Board(pilot, player, vehicle);
                var ride = new Ride();
                var places = new StringBuilder();
                float before = Time.time;
                yield return Cruise(pilot, player, (VehicleCar)vehicle, path.GetRange(2, path.Count - 3), 220f, ride, places);
                float left = Vector3.Distance(Vector3.ProjectOnPlane(vehicle.transform.position, Vector3.up), path[path.Count - 2]);
                Check(pilot, name, left < 22f && ride.flips == 0, $"{PathLength(path):0} m, " + Tell(ride) + $", falta {left:0} m, altura {vehicle.transform.position.y:0}" + places);
                move = Vector2.zero;
                yield return new WaitForSeconds(0.6f);
                vehicle.Interact(player);
                yield return new WaitForSeconds(0.8f);
                if (player.seat.isSeated) GameInput.SimulatePress(GameButton.Interact);
                yield return new WaitForSeconds(0.8f);
                vehicle.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
        }

        static IEnumerator CavernWalk(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            yield return Hike(pilot, player);
            End(pilot);
        }

        static Vector3 Shore(Vector3 node)
        {
            Vector3 spot = node;
            for (float t = 0f; t < 0.95f; t += 0.02f)
            {
                Vector3 probe = Vector3.Lerp(node, Vector3.zero, t);
                float ground = Game.terrain.GetHeight(probe.x, probe.z);
                if (ground < Game.terrain.seaLevel + 0.4f) break;
                spot = probe;
            }
            return new Vector3(spot.x, 0f, spot.z);
        }

        static IEnumerator Hike(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            yield return new WaitForSeconds(1f);
            Game.enemies.ServerKillAll(Vector3.zero, 2000f);
            var path = new List<Vector3>();
            PoiSite sunken = Game.pois.siteList[SiteOf("afundado")];
            path.AddRange(RoadPath(SiteOf("afundado"), SiteOf("vila")));
            path.RemoveAll(node => (new Vector2(node.x, node.z) - sunken.center).magnitude < sunken.info.radius + 6f);
            path.Insert(0, Shore(path[0]));
            path.AddRange(RoadPath(SiteOf("vila"), SiteOf("cidadela")));
            PoiSite castle = Game.pois.siteList[SiteOf("cidadela")];
            Vector3 heart = castle.info.position;
            path.Add(new Vector3(heart.x, 0f, heart.z) + Quaternion.Euler(0f, castle.yaw, 0f) * Vector3.forward * 40f);
            Vector3 begin = path[0];
            begin.y = Game.terrain.GetHeight(begin.x, begin.z) + 0.3f;
            player.ServerTeleport(begin, 0f);
            yield return new WaitForSeconds(1f);
            pilot.Note($"caminhada de {PathLength(path):0} m, da margem ({begin.y:0.0} m) à cidadela ({heart.y:0.0} m)");
            int at = 1;
            float clock = 0f;
            float still = 0f;
            int stuck = 0;
            Vector3 last = player.transform.position;
            float highest = begin.y;
            while (at < path.Count && clock < 480f && stuck < 24)
            {
                Vector3 here = player.transform.position;
                Vector3 to = path[at] - here;
                to.y = 0f;
                if (to.magnitude < 3f)
                {
                    at++;
                    continue;
                }
                player.motor.Face(Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, 0f);
                move = new Vector2(0f, 1f);
                GameInput.simulatedSprint = true;
                if (player.vitals != null) player.vitals.OwnerSpendStamina(-5f);
                yield return null;
                clock += Time.deltaTime;
                highest = Mathf.Max(highest, player.transform.position.y);
                float gone = Vector3.Distance(player.transform.position, last);
                last = player.transform.position;
                still = gone < 0.6f * Time.deltaTime ? still + Time.deltaTime : 0f;
                if (still < 2f) continue;
                stuck++;
                still = 0f;
                pilot.Note($"   parado em {here:F0}, ponto {at} de {path.Count}");
                for (float side = 0f; side < 1.6f; side += Time.deltaTime)
                {
                    move = new Vector2(stuck % 2 == 0 ? 1f : -1f, -0.2f);
                    yield return null;
                    clock += Time.deltaTime;
                }
                GameInput.SimulatePress(GameButton.Jump);
                last = player.transform.position;
                while (at < path.Count - 1 && (Vector3.ProjectOnPlane(path[at] - last, Vector3.up)).magnitude < 9f) at++;
            }
            move = Vector2.zero;
            GameInput.simulatedSprint = false;
            float left = Vector3.Distance(Vector3.ProjectOnPlane(player.transform.position, Vector3.up), path[path.Count - 1]);
            Check(pilot, "a pé da margem à cidadela", left < 8f && player.transform.position.y > heart.y - 3f, $"{clock:0} s, falta {left:0} m, altura {player.transform.position.y:0.0}, mais alto {highest:0.0}, paradas {stuck}");
            yield return Snap(pilot, "chegada");
        }
    }
}
