using System.Collections.Generic;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot4PB
    {
        struct View
        {
            public string name;
            public Vector3 eye;
            public Vector3 look;
            public float fov;
        }

        static readonly List<Vector2Int> queue = new List<Vector2Int>();
        static readonly List<View> views = new List<View>();
        static readonly List<string> stuck = new List<string>();
        static int queueIndex;
        static int viewIndex;
        static float nextTime;
        static bool generated;
        static int totalWrong;
        static int routeIndex;
        static int pointIndex;
        static float pointTime;
        static float walkStart;
        static float worstHeight;
        static int levelsReached;
        static int shotLevel;
        static float progressTime;
        static float progressBest;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            queue.Clear();
            views.Clear();
            stuck.Clear();
            queueIndex = 0;
            viewIndex = 0;
            nextTime = 0f;
            generated = false;
            totalWrong = 0;
            routeIndex = -1;
            pointIndex = 0;
            pointTime = 0f;
            walkStart = 0f;
            worstHeight = 0f;
            levelsReached = 0;
            shotLevel = -1;
            progressTime = 0f;
            progressBest = float.MaxValue;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-towns") >= 0 || System.Array.IndexOf(args, "-towerWalk") >= 0) PoiBuild.recordAll = true;
            AutoPilot.RegisterMode("towns", RunTowns);
            AutoPilot.RegisterMode("towerWalk", RunWalk);
            AutoPilot.RegisterMode("townNight", RunNight);
        }

        static List<int> Numbers(string key)
        {
            var result = new List<int>();
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, key);
            if (index < 0 || index + 1 >= args.Length) return result;
            foreach (string part in args[index + 1].Split(','))
            {
                if (int.TryParse(part, out int value)) result.Add(value);
            }
            return result;
        }

        static void RunTowns(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 1.5f) return;
            if (pilot.Once("townsSetup"))
            {
                player.vitals.godMode = true;
                List<int> maps = Numbers("-townMaps");
                List<int> seeds = Numbers("-townSeeds");
                if (maps.Count == 0) maps.Add(pilot.mapNumber);
                if (seeds.Count == 0) seeds.Add(pilot.worldSeed);
                for (int m = 0; m < maps.Count; m++)
                {
                    for (int s = 0; s < seeds.Count; s++) queue.Add(new Vector2Int(maps[m], seeds[s]));
                }
                nextTime = t;
            }
            if (t < nextTime) return;
            if (viewIndex < views.Count)
            {
                View view = views[viewIndex++];
                pilot.DroneShot(view.name, view.eye, view.look, view.fov, 1200f);
                return;
            }
            if (queueIndex >= queue.Count)
            {
                if (pilot.Once("townsEnd")) pilot.Note($"RESULTADO objetos de rua errados={totalWrong}");
                pilot.Leave();
                return;
            }
            Vector2Int run = queue[queueIndex];
            if (!generated)
            {
                if (Game.terrain.map != Game.data.Map(run.x) || Game.terrain.seed != run.y) Game.terrain.GenerateWorld(Game.data.Map(run.x), run.y, pilot.worldGeneration);
                generated = true;
                nextTime = t + 0.6f;
                return;
            }
            generated = false;
            queueIndex++;
            views.Clear();
            viewIndex = 0;
            Inspect(pilot, run);
        }

        static void Inspect(AutoPilot pilot, Vector2Int run)
        {
            IReadOnlyList<PoiSite> sites = Game.pois.siteList;
            string label = $"m{run.x}_s{run.y}";
            var names = new StringBuilder($"{label}:");
            var villages = new List<bool[]>();
            var villageNames = new List<string>();
            bool closeups = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-townClose") >= 0;
            for (int i = 0; i < sites.Count; i++)
            {
                PoiSite site = sites[i];
                if (site.info.kind != PoiKind.Town && site.info.kind != PoiKind.Village && site.info.kind != PoiKind.Farm) continue;
                int buildings = Buildings(site);
                names.Append($" [{site.info.name}: {(site.info.kind == PoiKind.Village ? PoiVillage.TradeOf(Game.terrain.biome, site.ordinal) + "/" : string.Empty)}{site.layout} construcoes={buildings} saidas={site.gates.Count}]");
                if (site.info.kind == PoiKind.Village)
                {
                    villages.Add(Raster(site));
                    villageNames.Add(site.info.name);
                }
                Queue(site, label, closeups);
            }
            pilot.Note(names.ToString());
            float worst = 0f;
            for (int a = 0; a < villages.Count; a++)
            {
                for (int c = a + 1; c < villages.Count; c++) worst = Mathf.Max(worst, Similarity(villages[a], villages[c]));
            }
            pilot.Note($"{label}: semelhanca maxima entre vilas (IoU, 8 orientacoes)={worst:0.00}");
            Towers(pilot, label);
            Audit(pilot, label);
        }

        static void Queue(PoiSite site, string label, bool closeups)
        {
            float radius = site.info.radius;
            Vector3 center = site.info.position;
            Quaternion turn = Quaternion.Euler(0f, site.yaw, 0f);
            string kind = site.info.kind == PoiKind.Town ? "cidade" : site.info.kind == PoiKind.Village ? "vila" : "fazenda";
            string name = $"{label}_{kind}{site.ordinal}";
            views.Add(new View { name = name + "_topo", eye = center + Vector3.up * radius * 2.6f - turn * Vector3.forward * 0.5f, look = center, fov = 46f });
            views.Add(new View { name = name + "_aereo", eye = center + turn * new Vector3(-radius * 0.75f, radius * 0.75f, -radius * 1.15f), look = center, fov = 55f });
            if (!closeups || site.streets == null) return;
            for (int i = 0; i < site.streets.lines.Count && i < 4; i++)
            {
                StreetLine line = site.streets.lines[i];
                if (line.length < 12f) continue;
                Vector3 eye = Ground(center + turn * line.Point(line.length - 2f, 1f, 1), 1.75f);
                Vector3 look = Ground(center + turn * line.Point(0f, 0f, 1), 2.4f);
                views.Add(new View { name = $"{name}_rua{i}", eye = eye, look = look, fov = 70f });
            }
            IReadOnlyList<TowerRoute> routes = PoiTower.routes;
            for (int r = 0; r < routes.Count; r++)
            {
                TowerRoute route = routes[r];
                if (route.poiIndex != site.info.index) continue;
                Quaternion facing = Quaternion.Euler(0f, route.yaw, 0f);
                float reach = route.floors > 3 ? 27f : 17f;
                views.Add(new View { name = $"{name}_predio{r}_frente", eye = Ground(route.center + facing * new Vector3(reach * 0.35f, 0f, route.depth * 0.5f + reach * 0.7f), 1.75f), look = route.center + Vector3.up * route.floors * 1.45f, fov = 75f });
                views.Add(new View { name = $"{name}_predio{r}_tras", eye = route.center + facing * new Vector3(-reach, route.floors * 3.1f + 7f, -reach), look = route.center + Vector3.up * route.floors * 2f, fov = 60f });
                if (route.floors < 4) continue;
                float roof = route.roofY - route.center.y;
                views.Add(new View { name = $"{name}_predio{r}_vista", eye = route.center + facing * new Vector3(0f, roof + 1.7f, route.depth * 0.5f - 1.2f), look = route.center + facing * new Vector3(0f, roof - 8f, 60f), fov = 80f });
                views.Add(new View { name = $"{name}_predio{r}_terraco", eye = route.center + facing * new Vector3(route.width * 0.5f - 0.8f, roof + 2.6f, route.depth * 0.5f - 0.8f), look = route.center + facing * new Vector3(-2f, roof + 0.6f, -3f), fov = 80f });
                views.Add(new View { name = $"{name}_predio{r}_corredor", eye = route.center + facing * new Vector3(0.6f, PoiTower.storey + 1.65f, route.depth * 0.5f - 0.7f), look = route.center + facing * new Vector3(0f, PoiTower.storey + 1.1f, -4f), fov = 84f });
                views.Add(new View { name = $"{name}_predio{r}_escada", eye = route.center + facing * new Vector3(0.9f, PoiTower.storey * 2f + 1.6f, 1.2f), look = route.center + facing * new Vector3(-0.6f, PoiTower.storey * 2f + 1f, -5f), fov = 84f });
                views.Add(new View { name = $"{name}_predio{r}_sala", eye = route.center + facing * new Vector3(-2.2f, PoiTower.storey * 2f + 1.7f, 1.4f), look = route.center + facing * new Vector3(-6.5f, PoiTower.storey * 2f + 0.8f, 5f), fov = 88f });
            }
        }

        static Vector3 Ground(Vector3 point, float lift)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z) + lift;
            return point;
        }

        static int Buildings(PoiSite site)
        {
            IReadOnlyList<PoiRecord> records = Game.pois.buildRecords;
            var groups = new HashSet<int>();
            for (int i = 0; i < records.Count; i++)
            {
                if (records[i].poiIndex != site.info.index) continue;
                for (int r = 0; r < records[i].rooms.Count; r++) groups.Add(records[i].Root(records[i].rooms[r].group));
            }
            return groups.Count;
        }

        const int grid = 50;

        static bool[] Raster(PoiSite site)
        {
            var cells = new bool[grid * grid];
            IReadOnlyList<PoiRecord> records = Game.pois.buildRecords;
            Quaternion back = Quaternion.Inverse(Quaternion.Euler(0f, site.yaw, 0f));
            for (int i = 0; i < records.Count; i++)
            {
                if (records[i].poiIndex != site.info.index) continue;
                foreach (PoiRoomRecord room in records[i].rooms)
                {
                    for (float x = -room.half.x; x <= room.half.x; x += 1f)
                    {
                        for (float z = -room.half.y; z <= room.half.y; z += 1f)
                        {
                            Vector3 p = back * (room.center + room.rotation * new Vector3(x, 0f, z) - site.info.position);
                            int cx = Mathf.FloorToInt(p.x / 2f) + grid / 2;
                            int cz = Mathf.FloorToInt(p.z / 2f) + grid / 2;
                            if (cx >= 0 && cz >= 0 && cx < grid && cz < grid) cells[cz * grid + cx] = true;
                        }
                    }
                }
            }
            return cells;
        }

        static float Similarity(bool[] a, bool[] c)
        {
            float best = 0f;
            for (int turn = 0; turn < 8; turn++)
            {
                int both = 0;
                int any = 0;
                for (int z = 0; z < grid; z++)
                {
                    for (int x = 0; x < grid; x++)
                    {
                        int u = (turn & 1) == 0 ? x : grid - 1 - x;
                        int v = (turn & 2) == 0 ? z : grid - 1 - z;
                        bool other = (turn & 4) == 0 ? c[v * grid + u] : c[u * grid + v];
                        bool mine = a[z * grid + x];
                        if (mine && other) both++;
                        if (mine || other) any++;
                    }
                }
                best = Mathf.Max(best, any > 0 ? both / (float)any : 0f);
            }
            return best;
        }

        static void Towers(AutoPilot pilot, string label)
        {
            IReadOnlyList<TowerRoute> routes = PoiTower.routes;
            var line = new StringBuilder($"{label}: predios={routes.Count}");
            for (int i = 0; i < routes.Count; i++)
            {
                int rooms = 0;
                int doors = 0;
                foreach (PoiLootRoom room in Game.pois.lootRooms)
                {
                    if (Flat(room.center - routes[i].center).magnitude < routes[i].width * 0.6f) rooms++;
                }
                foreach (PoiDoorway door in Game.pois.doorways)
                {
                    if (Flat(door.position - routes[i].center).magnitude < routes[i].width * 0.6f) doors++;
                }
                line.Append($" ({routes[i].floors} andares, {routes[i].roofY - routes[i].groundY + 2.7f:0.0} m, comodos de saque={rooms}, portas={doors})");
            }
            pilot.Note(line.ToString());
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        static void Audit(AutoPilot pilot, string label)
        {
            IReadOnlyList<StreetProp> props = PoiStreets.audit;
            var counts = new SortedDictionary<string, int>();
            int wrong = 0;
            for (int i = 0; i < props.Count; i++)
            {
                StreetProp prop = props[i];
                counts[prop.kind] = counts.TryGetValue(prop.kind, out int count) ? count + 1 : 1;
                PoiSite site = Game.pois.siteList[prop.poi];
                string problem = Problem(site, prop);
                if (problem == null) continue;
                wrong++;
                if (wrong <= 6) pilot.Note($"{label}: {site.info.name} {prop.kind} {problem} em {prop.position:F1}");
            }
            totalWrong += wrong;
            var line = new StringBuilder($"{label}: auditoria de rua");
            foreach (KeyValuePair<string, int> pair in counts) line.Append($" {pair.Key}={pair.Value}");
            pilot.Note(line.Append($" errados={wrong}").ToString());
        }

        static string Problem(PoiSite site, StreetProp prop)
        {
            Quaternion back = Quaternion.Inverse(Quaternion.Euler(0f, site.yaw, 0f));
            Vector3 local = back * (prop.position - site.info.position);
            Vector3 forward = back * prop.forward;
            var spot = new Vector2(local.x, local.z);
            var facing = new Vector2(forward.x, forward.z).normalized;
            var across = new Vector2(facing.y, -facing.x);
            StreetPlan plan = site.streets;
            string door = DoorBlocked(site, prop);
            if (door != null) return door;
            switch (prop.kind)
            {
                case "poste":
                    {
                        if (plan.Distance(spot) < 0.05f) return "base dentro da pista";
                        Vector2 head = spot + facing * 1.8f;
                        return plan.Distance(head) < -0.9f || InSquare(site, head) ? null : $"braco nao aponta para a rua ({plan.Distance(head):0.00} m)";
                    }
                case "carro":
                    {
                        float best = float.MaxValue;
                        float align = 0f;
                        for (int i = 0; i < plan.lines.Count; i++)
                        {
                            float outside = float.MinValue;
                            for (int k = 0; k < 4; k++) outside = Mathf.Max(outside, plan.lines[i].Distance(spot + facing * ((k & 1) == 0 ? -prop.half.y : prop.half.y) + across * ((k & 2) == 0 ? -prop.half.x : prop.half.x)) - plan.lines[i].half);
                            if (outside >= best) continue;
                            best = outside;
                            align = Vector2.Dot(facing, plan.lines[i].direction);
                        }
                        if (best > 0.02f) return $"fora da pista {best:0.00} m";
                        return Mathf.Abs(align) < 0.99f ? "atravessado na rua" : null;
                    }
                default:
                    {
                        if (InSquare(site, spot)) return Vector2.Dot(facing, (SquareCenter(site) - spot).normalized) > 0.5f ? null : "banco de costas para a praca";
                        return plan.Distance(spot + facing * 3f) < plan.Distance(spot) - 0.5f ? null : "banco de costas para a rua";
                    }
            }
        }

        static Vector2 SquareCenter(PoiSite site)
        {
            StreetPlan plan = site.streets;
            return site.info.kind == PoiKind.Town ? new Vector2(plan.plaza * 18.4f, plan.plazaZ) : plan.focus;
        }

        static bool InSquare(PoiSite site, Vector2 spot)
        {
            Vector2 delta = spot - SquareCenter(site);
            if (site.info.kind == PoiKind.Town) return Mathf.Abs(delta.x) < 12.1f && Mathf.Abs(delta.y) < 14.1f;
            return delta.magnitude < site.streets.focusHalf.magnitude;
        }

        static string DoorBlocked(PoiSite site, StreetProp prop)
        {
            IReadOnlyList<PoiRecord> records = Game.pois.buildRecords;
            for (int i = 0; i < records.Count; i++)
            {
                if (records[i].poiIndex != site.info.index) continue;
                foreach (PoiOpeningRecord opening in records[i].openings)
                {
                    if (opening.kind != OpeningKind.Door || Mathf.Abs(opening.bottom - prop.position.y) > 2f) continue;
                    Vector3 delta = Flat(prop.position - opening.center);
                    float ahead = Vector3.Dot(delta, opening.outward);
                    float side = Mathf.Abs(Vector3.Dot(delta, Vector3.Cross(Vector3.up, opening.outward)));
                    if (ahead > -0.5f && ahead < 1.9f + prop.half.x && side < opening.width * 0.5f + 0.1f) return "na frente de uma porta";
                }
            }
            return null;
        }

        static void RunWalk(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 2f || player.motor == null) return;
            IReadOnlyList<TowerRoute> routes = PoiTower.routes;
            if (pilot.Once("walkSetup"))
            {
                player.vitals.godMode = true;
                pilot.Note($"predios para subir: {routes.Count}");
                routeIndex = -1;
                NextRoute(player, routes, t);
                if (player.cameraRig != null && player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            }
            if (routeIndex >= routes.Count)
            {
                GameInput.simulatedMove = Vector2.zero;
                pilot.Leave();
                return;
            }
            if (t < walkStart) return;
            TowerRoute route = routes[routeIndex];
            Vector3 position = player.transform.position;
            Vector3 target = route.points[pointIndex];
            Vector3 delta = Flat(target - position);
            float distance = delta.magnitude;
            if (distance < progressBest - 0.15f)
            {
                progressBest = distance;
                progressTime = t;
            }
            if (t - progressTime > 0.9f && t - pointTime < 6f)
            {
                GameInput.SimulatePress(GameButton.Interact);
                progressTime = t;
            }
            bool arrived = distance < 0.35f;
            bool late = t - pointTime > 6f;
            if (arrived || late)
            {
                float height = position.y - target.y;
                if (route.levels[pointIndex] >= 0) worstHeight = Mathf.Max(worstHeight, Mathf.Abs(height));
                if (late) stuck.Add($"ponto {pointIndex}/{route.points.Count} andar {route.levels[pointIndex]} faltou {distance:0.00} m, altura {height:0.00}");
                if (late) player.ServerTeleport(target + Vector3.up * 0.1f, player.transform.eulerAngles.y);
                if (!late && Mathf.Abs(height) < 0.5f) levelsReached = Mathf.Max(levelsReached, route.levels[pointIndex]);
                if (route.levels[pointIndex] > shotLevel && routeIndex == 0)
                {
                    shotLevel = route.levels[pointIndex];
                    pilot.Shot($"b{routeIndex}_andar{shotLevel}");
                }
                pointIndex++;
                pointTime = t;
                progressTime = t;
                progressBest = float.MaxValue;
                if (pointIndex < route.points.Count) return;
                pilot.Shot($"b{routeIndex}_topo");
                pilot.Note($"predio {routeIndex} ({Game.pois.pois[route.poiIndex].name}, {route.floors} andares): a pe ate o andar {levelsReached}/{route.floors} e terraco, subiu {position.y - route.groundY:0.0} m em {t - walkStart:0.0} s, maior erro de altura={worstHeight:0.00} m, travas={stuck.Count} {(levelsReached == route.floors && stuck.Count == 0 ? "OK" : "FALHOU")}");
                for (int i = 0; i < stuck.Count && i < 8; i++) pilot.Note("   trava: " + stuck[i]);
                NextRoute(player, routes, t);
                return;
            }
            Vector3 forward = Flat(player.transform.forward);
            float turn = Mathf.DeltaAngle(Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg, Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg);
            player.motor.AddRecoil(0f, turn * 0.35f);
            Vector3 heading = Quaternion.Inverse(player.transform.rotation) * delta.normalized;
            GameInput.simulatedMove = new Vector2(heading.x, heading.z) * (distance < 0.8f ? 0.6f : 1f);
        }

        static void NextRoute(PlayerAgent player, IReadOnlyList<TowerRoute> routes, float t)
        {
            routeIndex++;
            GameInput.simulatedMove = Vector2.zero;
            if (routeIndex >= routes.Count) return;
            TowerRoute route = routes[routeIndex];
            Vector3 start = route.points[0];
            start.y = route.groundY + 0.2f;
            player.ServerTeleport(start, route.yaw + 180f);
            pointIndex = 1;
            walkStart = t + 0.8f;
            pointTime = walkStart;
            progressTime = walkStart;
            progressBest = float.MaxValue;
            worstHeight = 0f;
            levelsReached = 0;
            shotLevel = -1;
            stuck.Clear();
        }

        static void RunNight(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 1.5f) return;
            if (pilot.Once("nightSetup"))
            {
                player.vitals.godMode = true;
                Game.world.SkipToNight();
                if (Game.pois.TryFind(PoiKind.Town, out PoiInfo town)) player.ServerTeleport(Ground(town.position, 0.4f), Game.pois.siteList[town.index].yaw);
            }
            if (t < 11f) return;
            if (pilot.Once("nightDark")) Darken();
            if (t < 12f) return;
            if (pilot.Once("nightShots"))
            {
                pilot.Shot("n0_jogador");
                foreach (PoiSite site in Game.pois.siteList)
                {
                    if (site.info.kind != PoiKind.Town) continue;
                    Quaternion turn = Quaternion.Euler(0f, site.yaw, 0f);
                    pilot.DroneShot("n1_rua", Ground(site.info.position + turn * new Vector3(1f, 0f, -40f), 1.75f), Ground(site.info.position + turn * new Vector3(0f, 0f, 20f), 2f), 70f, 900f);
                    pilot.DroneShot("n2_aereo", site.info.position + turn * new Vector3(-40f, 45f, -70f), site.info.position, 60f, 900f);
                }
                int on = 0;
                foreach (PoiLamp lamp in Object.FindObjectsByType<PoiLamp>())
                {
                    if (lamp.lamp != null && lamp.lamp.enabled) on++;
                }
                pilot.Note($"luzes de poste acesas perto do jogador={on} fps={1f / Mathf.Max(0.0001f, Time.smoothDeltaTime):0}");
            }
            if (t > 14f) pilot.Leave();
        }

        static void Darken()
        {
            Game.dayNight.enabled = false;
            RenderSettings.ambientSkyColor *= 0.1f;
            RenderSettings.ambientEquatorColor *= 0.1f;
            RenderSettings.ambientGroundColor *= 0.1f;
            RenderSettings.fogColor *= 0.1f;
            foreach (Light light in Object.FindObjectsByType<Light>())
            {
                if (light.type == LightType.Directional) light.intensity *= 0.05f;
            }
            foreach (PoiLamp lamp in Object.FindObjectsByType<PoiLamp>())
            {
                if (!lamp.nightOnly || lamp.lamp == null || lamp.spinner != null) continue;
                lamp.enabled = false;
                lamp.lamp.intensity = 7f;
                lamp.lamp.range = 18f;
            }
        }
    }
}
