using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Unity.Netcode;
using Unity.Profiling;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot83PORTO
    {
        struct Stop
        {
            public string name;
            public Vector3 point;
            public bool inside;
        }

        static readonly string[] counterNames = { "Draw Calls Count", "SetPass Calls Count", "Triangles Count", "Shadow Casters Count" };
        static readonly Vector2[] lap = { new Vector2(0f, 106f), new Vector2(0f, 34f), new Vector2(-93.5f, 34f), new Vector2(-93.5f, -22f), new Vector2(93.5f, -22f), new Vector2(93.5f, 34f), new Vector2(25.5f, 34f), new Vector2(25.5f, -22f), new Vector2(-25.5f, -22f), new Vector2(-25.5f, 34f), new Vector2(0f, 34f), new Vector2(0f, 81.5f), new Vector2(66f, 81.5f) };

        static AbismoStand stand;
        static float side = 1f;

        internal static void Register()
        {
            Mode("portoMede", Measure);
            Mode("portoDirige", Drive);
            Mode("portoVida", Life);
            Mode("portoGuarda", Keep);
            Mode("portoRede", Share);
            AutoPilot.ShareMode("portoRede");
        }

        static void Mode(string name, System.Func<AutoPilot, PlayerAgent, IEnumerator> body) => AutoPilot.RegisterMode(name, (pilot, player, t) => { if (t > 2.5f && pilot.Once(name)) pilot.StartCoroutine(Begin(pilot, player, body)); });

        static IEnumerator Begin(AutoPilot pilot, PlayerAgent player, System.Func<AutoPilot, PlayerAgent, IEnumerator> body)
        {
            pilot.Once("timeout");
            foreach (string note in AbismoPreview.notes) if (note.Contains("FALHA")) pilot.Note(note);
            if (AbismoPlaces.TryStand("porto", out stand)) side = stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
            else stand = default;
            pilot.Note(stand.set != null ? $"porto em {stand.position} giro {stand.yaw:0} espelhado {side < 0f}" : "sem o porto novo");
            if (Game.isServer) player.vitals.godMode = true;
            yield return body(pilot, player);
            pilot.Leave();
        }

        static void Check(AutoPilot pilot, bool fine, string text) => pilot.Note((fine ? "OK    " : "FALHA ") + text);

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static void Hour(float share)
        {
            float wanted = share < 1f ? Game.world.dayLength.Value * share : Game.world.dayLength.Value + Game.world.nightLength.Value * (share - 1f);
            Game.world.cycleAnchor.Value += Game.world.cycleTime - wanted;
        }

        static Vector3 Spot(float x, float z, float y = 0.3f) => stand.World(new Vector3(x * side, y, z));

        static void Dodge(List<Vector3> path)
        {
            for (int i = 1; i + 1 < path.Count; i++)
            {
                Vector3 course = (path[i + 1] - path[i - 1]).normalized;
                Vector3 across = Vector3.Cross(Vector3.up, course);
                for (int k = 0; k < 11; k++)
                {
                    Vector3 at = path[i] + across * ((k + 1) / 2 * (k % 2 == 0 ? -0.35f : 0.35f));
                    if (Physics.CheckBox(at + Vector3.up * (stand.position.y + 1.3f), new Vector3(1.5f, 0.6f, 4.5f), Quaternion.LookRotation(course), ~0, QueryTriggerInteraction.Ignore)) continue;
                    path[i] = at;
                    break;
                }
            }
        }

        static Vector3 Flat(Vector2 at)
        {
            Vector3 world = Spot(at.x, at.y);
            return new Vector3(world.x, 0f, world.z);
        }

        static bool Room(string piece, string name, out Vector3 point)
        {
            point = Vector3.zero;
            if (!AbismoPlaces.TryStand(piece, out AbismoStand home)) return false;
            foreach (AbismoSet.Area area in home.set.areas.Where(one => name.Length == 0 ? !one.open : one.name.EndsWith(name)).OrderByDescending(one => one.size.x * one.size.z)) return Clear(home.World(area.position), out point);
            return false;
        }

        static bool Clear(Vector3 center, out Vector3 point)
        {
            for (int k = 0; k < 60; k++)
            {
                point = center + Quaternion.Euler(0f, k * 137.5f, 0f) * Vector3.forward * (k * 0.06f) + Vector3.up * 0.15f;
                if (!Physics.CheckCapsule(point + Vector3.up * 0.45f, point + Vector3.up * 1.6f, 0.38f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) return true;
            }
            point = center + Vector3.up * 0.15f;
            return true;
        }

        static List<Stop> Stops()
        {
            var stops = new List<Stop>();
            if (stand.set != null)
            {
                stops.Add(new Stop { name = "praca", point = Spot(0f, 20f) });
                stops.Add(new Stop { name = "avenida", point = Spot(-1.5f, 64f) });
                stops.Add(new Stop { name = "cais", point = Spot(24f, -44f) });
                if (Room("hotel", "saguao", out Vector3 lobby)) stops.Add(new Stop { name = "hotel", point = lobby, inside = true });
                if (Room("navio", string.Empty, out Vector3 hold)) stops.Add(new Stop { name = "navio", point = hold, inside = true });
                if (AbismoPlaces.TryStand("balneario", out AbismoStand resort))
                {
                    Clear(resort.World(new Vector3(12f, 0.3f, -14f)), out Vector3 pool);
                    Clear(resort.World(new Vector3(-6f, 0.3f, 30f)), out Vector3 front);
                    stops.Add(new Stop { name = "piscina", point = pool });
                    stops.Add(new Stop { name = "resort", point = front });
                }
                return stops;
            }
            PoiInfo town = Game.pois.pois.Where(one => one.kind == PoiKind.Town).OrderByDescending(one => one.radius).First();
            foreach ((string name, Vector3 offset) in new[] { ("praca", Vector3.forward * 0.12f), ("avenida", Vector3.forward * 0.4f), ("cais", Vector3.back * 0.4f) })
            {
                Vector3 street = town.position + offset * town.radius;
                street.y = Game.terrain.SurfaceHeight(street.x, street.z);
                Clear(street, out street);
                stops.Add(new Stop { name = name, point = street });
            }
            foreach (PoiLootRoom room in Game.pois.lootRooms.Where(one => one.poiIndex == Game.pois.pois.ToList().IndexOf(town) && !one.outdoor).OrderByDescending(one => one.half.x * one.half.y).Take(2))
            {
                Clear(room.center, out Vector3 place);
                stops.Add(new Stop { name = stops.Count == 3 ? "hotel" : "navio", point = place, inside = true });
            }
            return stops;
        }

        static IEnumerator Measure(AutoPilot pilot, PlayerAgent player)
        {
            Application.targetFrameRate = -1;
            QualitySettings.vSyncCount = 0;
            for (int hour = 0; hour < 2; hour++)
            {
                Hour(hour == 0 ? 0.45f : 1.5f);
                foreach (Stop stop in Stops())
                {
                    player.motor.Teleport(stop.point, 0f);
                    Game.enemies.ServerKillAll(Vector3.zero, 3000f);
                    float began = Time.realtimeSinceStartup;
                    while (Time.realtimeSinceStartup - began < 3.5f)
                    {
                        player.motor.Face((Time.realtimeSinceStartup - began) * 110f, 2f);
                        yield return null;
                    }
                    Game.enemies.ServerKillAll(Vector3.zero, 3000f);
                    ProfilerRecorder[] recorders = counterNames.Select(one => ProfilerRecorder.StartNew(ProfilerCategory.Render, one)).ToArray();
                    var sums = new double[counterNames.Length];
                    var times = new List<float>(4096);
                    var timing = new FrameTiming[1];
                    double card = 0;
                    double main = 0;
                    int read = 0;
                    const float seconds = 6f;
                    began = Time.realtimeSinceStartup;
                    while (Time.realtimeSinceStartup - began < seconds)
                    {
                        player.motor.Face((Time.realtimeSinceStartup - began) / seconds * 360f, 2f);
                        FrameTimingManager.CaptureFrameTimings();
                        yield return null;
                        times.Add(Time.unscaledDeltaTime * 1000f);
                        if (FrameTimingManager.GetLatestTimings(1, timing) > 0)
                        {
                            card += timing[0].gpuFrameTime;
                            main += timing[0].cpuMainThreadFrameTime;
                            read++;
                        }
                        for (int i = 0; i < recorders.Length; i++) if (recorders[i].Valid) sums[i] += recorders[i].LastValue;
                    }
                    foreach (ProfilerRecorder one in recorders) one.Dispose();
                    float mean = times.Average();
                    times.Sort();
                    pilot.Note(string.Format(CultureInfo.InvariantCulture, "QUADRO {0} {1} | medio {2:0.00} | mediana {3:0.00} | p95 {4:0.00} | placa {5:0.00} | principal {6:0.00} | desenhos {7:0} | trocas {8:0} | tri {9:0} mil | sombras {10:0} | luzes {11} com sombra {12} | camadas {13}", hour == 0 ? "dia" : "noite", stop.name, mean, times[times.Count / 2], times[times.Count * 95 / 100], card / Mathf.Max(1, read), main / Mathf.Max(1, read), sums[0] / times.Count, sums[1] / times.Count, sums[2] / times.Count / 1000.0, sums[3] / times.Count, LampDirector.current != null ? LampDirector.current.visibleCount : 0, LampDirector.current != null ? LampDirector.current.shadowedCount : 0, AbismoReach.count));
                    if (Option("-portoFoto", string.Empty).Length > 0) pilot.Shot($"{(hour == 0 ? "dia" : "noite")}_{stop.name}");
                    yield return null;
                }
            }
        }

        static IEnumerator Drive(AutoPilot pilot, PlayerAgent player)
        {
            Hour(0.45f);
            Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            for (int way = 0; way < 2; way++)
            {
                Vector2[] corners = way == 0 ? lap : lap.Reverse().ToArray();
                var path = new List<Vector3>();
                for (int i = 0; i + 1 < corners.Length; i++)
                {
                    Vector2 run = corners[i + 1] - corners[i];
                    Vector2 course = run.normalized;
                    bool ring = Mathf.Abs(Mathf.Abs(corners[i].x) - 25.5f) < 0.1f && Mathf.Abs(run.x) < 0.1f;
                    float aside = ring ? Mathf.Sign(-corners[i].x) * 0.7f : 0f;
                    for (float d = i == 0 ? 0f : 6f; d <= run.magnitude - 6f; d += 4f) path.Add(Flat(corners[i] + course * d + Vector2.right * aside));
                    if (i + 2 >= corners.Length) continue;
                    Vector2 next = (corners[i + 2] - corners[i + 1]).normalized;
                    for (int k = 1; k < 4; k++)
                    {
                        float t = k / 4f;
                        Vector2 at = corners[i + 1] - course * (6f * (1f - t) * (1f - t)) + next * (6f * t * t);
                        path.Add(Flat(at));
                    }
                }
                Dodge(path);
                yield return AutoPilot6VEIC.CityDrive(pilot, player, way == 0 ? "carro" : "caminhao", path, stand.position.y + 0.8f);
            }
        }

        static IEnumerator Life(AutoPilot pilot, PlayerAgent player)
        {
            Hour(0.45f);
            int blocked = 0;
            foreach (LootSpot spot in GroundLoot.instance.serverSpots.Where(one => one.poiIndex == stand.poi)) blocked += Covered(pilot, "saque " + spot.tag, spot.position);
            foreach (PoiCrateSpot crate in Game.pois.crateSpots.Where(one => one.poiIndex == stand.poi)) blocked += Covered(pilot, "caixa " + crate.table, crate.position + Quaternion.Euler(0f, crate.yaw, 0f) * Vector3.back * 0.9f);
            Check(pilot, blocked == 0, $"{blocked} saques debaixo de veículo");
            foreach (Vehicle car in Vehicle.all) if ((car.transform.position - stand.position).magnitude < 130f) pilot.Note($"{car.kind} em {stand.Local(car.transform.position):0.0} pede reparo {car.health.Value:0}/{car.maxHealth:0} inclinado {Vector3.Angle(car.transform.up, Vector3.up):0}");
            foreach (string id in new[] { "navio", "hotel", "hospital", "mercado", "prefeitura", "delegacia", "porto_capitania", "porto_armazem" })
            {
                if (!Option("-portoSo", id).Contains(id) || !AbismoPlaces.TryStand(id, out AbismoStand home)) continue;
                Vector3 gate = Spot(0f, -30f);
                player.ServerTeleport(home.World(Vector3.up * 1f), 0f);
                float limit = Time.time + 40f;
                yield return new WaitForSeconds(3f);
                while (Time.time < limit && !Game.enemies.nav.idle) yield return null;
                Game.enemies.ServerKillAll(Vector3.zero, 3000f);
                var corners = new Vector3[128];
                var lost = new List<string>();
                int reached = 0;
                var spots = new List<Vector3>();
                foreach (AbismoSet.Area area in home.set.areas)
                {
                    if (!Game.enemies.nav.Sample(home.World(area.position), 2.5f, 0, out Vector3 place))
                    {
                        lost.Add(area.name + " (sem chão)");
                        continue;
                    }
                    spots.Add(place);
                }
                Vector3 origin = spots.Count > 0 ? spots.OrderBy(one => (one - gate).sqrMagnitude).First() : home.position;
                var linked = new List<Vector3>();
                foreach (Vector3 place in spots)
                {
                    NavRoute route = NavRoute.Busy;
                    int ends = 0;
                    for (int k = 0; k < 40 && route == NavRoute.Busy; k++)
                    {
                        yield return null;
                        route = Game.enemies.nav.FindRoute(origin, place, 0, corners, out ends);
                    }
                    if (route == NavRoute.Complete) linked.Add(place);
                    else lost.Add($"{home.Local(place):0.0} {route} de {home.Local(origin):0.0} para em {home.Local(ends > 0 ? corners[Mathf.Min(ends, corners.Length) - 1] : origin):0.0}");
                }
                reached = linked.Count;
                Check(pilot, lost.Count == 0, $"{id}: inimigo alcança {reached} de {home.set.areas.Length} salas {string.Join(", ", lost.Distinct())}");
                Vector3 low = linked.OrderBy(one => one.y).FirstOrDefault();
                Vector3 high = linked.OrderByDescending(one => one.y).FirstOrDefault();
                if (high == Vector3.zero || high.y - low.y < 2f) continue;
                Clear(high, out Vector3 feet);
                player.ServerTeleport(feet, 0f);
                yield return new WaitForSeconds(1f);
                Enemy hunter = Game.enemies.ServerSpawnGuest(AbismoPlaces.posts[0].enemyId, low + Vector3.up * 0.1f, player, 90f, true);
                float start = Time.time;
                float best = 999f;
                float climbed = 0f;
                bool level = false;
                while (hunter != null && hunter.isAlive && Time.time - start < 60f && best > 2.5f && !level)
                {
                    best = Mathf.Min(best, Vector3.Distance(hunter.transform.position, player.transform.position));
                    level = Mathf.Abs(hunter.transform.position.y - player.transform.position.y) < 1f && best < 9f;
                    climbed = Mathf.Max(climbed, hunter.transform.position.y - low.y);
                    yield return null;
                }
                Check(pilot, best <= 2.5f || level, $"{id}: inimigo subiu {climbed:0.0} de {high.y - low.y:0.0} m e chegou a {best:0.0} m em {Time.time - start:0} s{(best > 2.5f && !level && hunter != null ? $", parou em {home.Local(hunter.transform.position):0.0}" : string.Empty)}");
                Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            }
        }

        static int Covered(AutoPilot pilot, string label, Vector3 point)
        {
            foreach (Collider body in Physics.OverlapSphere(point + Vector3.up * 0.45f, 0.3f, ~0, QueryTriggerInteraction.Ignore))
            {
                Vehicle car = body.GetComponentInParent<Vehicle>();
                if (car == null) continue;
                pilot.Note($"coberto por {car.kind}: {label} em {stand.Local(point):0.0}");
                return 1;
            }
            return 0;
        }

        static IEnumerator Keep(AutoPilot pilot, PlayerAgent player)
        {
            string path = Path.Combine(Option("-pastaDados", "."), "porto_guarda.txt");
            string wanted = Option("-portoGuarda", "navio");
            yield return new WaitForSeconds(2f);
            if (File.Exists(path))
            {
                float[] was = File.ReadAllText(path).Split(';').Select(one => float.Parse(one, CultureInfo.InvariantCulture)).ToArray();
                var before = new Vector3(was[0], was[1], was[2]);
                Check(pilot, (player.transform.position - before).magnitude < 0.6f, $"voltou em {stand.Local(player.transform.position):0.0}, tinha saído de {stand.Local(before):0.0}");
                Check(pilot, Game.pois.doorways.Count == (int)was[3] && AbismoPlaces.stands.Count == (int)was[4], $"portas {Game.pois.doorways.Count} de {was[3]}, peças {AbismoPlaces.stands.Count} de {was[4]}");
                Check(pilot, WorldDoors.instance.states[(int)was[5]] == WorldDoors.opened, "porta aberta continua aberta");
            }
            if (wanted == "fim") yield break;
            Room(wanted, string.Empty, out Vector3 spot);
            player.ServerTeleport(spot, 90f);
            yield return new WaitForSeconds(4f);
            Vector3 stay = player.transform.position;
            int door = Enumerable.Range(0, Game.pois.doorways.Count).OrderBy(i => (Game.pois.doorways[i].position - stay).sqrMagnitude).First();
            WorldDoors.instance.states[door] = WorldDoors.opened;
            yield return new WaitForSeconds(1f);
            Game.save.SaveWorld();
            yield return new WaitForSecondsRealtime(1.5f);
            File.WriteAllText(path, string.Join(";", new[] { stay.x, stay.y, stay.z, Game.pois.doorways.Count, AbismoPlaces.stands.Count, door }.Select(one => one.ToString("R", CultureInfo.InvariantCulture))));
            pilot.Note($"gravado dentro de {wanted} em {stand.Local(stay):0.0}");
        }

        static IEnumerator Share(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(5f);
            int hash = 17;
            foreach (PoiDoorway door in Game.pois.doorways) hash = WorldNoise.Combine(hash, Mathf.RoundToInt(door.position.x * 100f) ^ Mathf.RoundToInt(door.position.z * 100f) * 31 ^ Mathf.RoundToInt(door.position.y * 100f) * 977);
            foreach (AbismoStand one in AbismoPlaces.stands) hash = WorldNoise.Combine(hash, WorldNoise.StableHash(one.set.name) ^ Mathf.RoundToInt(one.position.x * 100f) ^ Mathf.RoundToInt(one.yaw * 10f));
            Collider[] bodies = Physics.OverlapSphere(stand.position, 130f, Layers.worldMask, QueryTriggerInteraction.Ignore);
            double sum = bodies.Where(one => one.GetComponentInParent<NetworkObject>() == null).Sum(one => (double)(one.bounds.center.x + one.bounds.center.y * 3f + one.bounds.center.z * 7f));
            pilot.Note($"MUNDO marca {hash} peças {AbismoPlaces.stands.Count} portas {Game.pois.doorways.Count} corpos {bodies.Count(one => one.GetComponentInParent<NetworkObject>() == null)} soma {sum:0.0}");
            if (Game.isServer)
            {
                float limit = Time.time + 80f;
                while (Game.players.Count < 2 && Time.time < limit) yield return null;
                yield return new WaitForSeconds(9f);
                PlayerAgent guest = Game.players.Find(one => one != null && one != player);
                Room("navio", string.Empty, out Vector3 spot);
                player.ServerTeleport(spot, 0f);
                if (guest != null)
                {
                    guest.vitals.godMode = true;
                    guest.ServerTeleport(spot + Vector3.up * 0.1f, 0f);
                }
                for (int i = 0; i < Game.pois.doorways.Count; i += 5) WorldDoors.instance.states[i] = WorldDoors.opened;
                yield return new WaitForSeconds(4f);
                Check(pilot, guest != null, "convidado no navio");
            }
            else yield return new WaitForSeconds(10f);
            int open = 0;
            for (int i = 0; i < WorldDoors.instance.states.Count; i++) if (WorldDoors.instance.states[i] == WorldDoors.opened) open++;
            var loot = GroundLoot.instance.entries;
            int lootHash = 17;
            int full = 0;
            for (int i = 0; i < loot.Count; i++)
            {
                if (loot[i].isEmpty) continue;
                full++;
                lootHash = WorldNoise.Combine(lootHash, loot[i].GetHashCode());
            }
            pilot.Note($"ESTADO portas abertas {open}, saques {full} marca {lootHash}, veículos {Vehicle.all.Count}, eu em {stand.Local(player.transform.position):0.0}, outro em {string.Join(" ", Game.players.Where(one => one != null && one != player).Select(one => stand.Local(one.transform.position).ToString("0.0")))}");
            yield return new WaitForSeconds(Game.isServer ? 12f : 2f);
        }
    }
}
