using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public static class AutoPilot83CONFERE
    {
        const float skyHeight = 1180f;

        internal static void Register()
        {
            Share();
            AutoPilot83JOGA.Register();
            AutoPilot.RegisterMode("ilhaConfere", (pilot, player, t) => { if (t > 2f && pilot.Once("ilhaConfere")) pilot.StartCoroutine(Run(pilot, player)); });
        }

        static void Share()
        {
            AutoPilot.RegisterMode("ilhaRede", (pilot, player, t) => { if (t > 6f && pilot.Once("ilhaRede")) pilot.StartCoroutine(Compare(pilot, player)); });
            AutoPilot.ShareMode("ilhaRede");
            AutoPilot.RegisterMode("ilhaMemoria", (pilot, player, t) => { if (t > 3f && pilot.Once("ilhaMemoria")) pilot.StartCoroutine(Shelves(pilot)); });
        }

        static IEnumerator Shelves(AutoPilot pilot)
        {
            pilot.Once("timeout");
            foreach (Vector2Int turn in Option("-voltas", "0:5,3:4,1:4,2:4,0:5").Split(',').Select(one => new Vector2Int(int.Parse(one.Split(':')[0]), int.Parse(one.Split(':')[1]))).ToArray())
            {
                LoadPlan plan = new LoadPlan();
                var run = new LoadRun(Game.terrain.GenerateSteps(Game.data.Map(turn.x), 7, turn.y, true, plan, true));
                while (!run.isDone)
                {
                    float until = Time.realtimeSinceStartup + 0.03f;
                    while (!run.isDone && !run.isWaiting && Time.realtimeSinceStartup < until) run.Step();
                    yield return null;
                }
                yield return new WaitForSeconds(2f);
                System.GC.Collect();
                yield return Resources.UnloadUnusedAssets();
                yield return new WaitForSeconds(1f);
                AbismoLibrary[] shelves = Resources.FindObjectsOfTypeAll<AbismoLibrary>();
                pilot.Note($"mapa {turn.x} geracao {turn.y}: bibliotecas {string.Join(" ", shelves.Select(one => one.name + "=" + one.pieces.Length))} malhas {Resources.FindObjectsOfTypeAll<Mesh>().Length} total {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576} MB");
            }
            pilot.Leave();
        }

        static IEnumerator Compare(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            yield return new WaitForSeconds(4f);
            pilot.Note($"{(Game.isServer ? "DONO" : "CONVIDADO")} geracao {Game.terrain.worldGeneration} semente {Game.terrain.seed} peças {Game.pois.siteList.Count(one => one.piece.Length > 0)} {AutoPilot5Gold.Describe()}");
            if (!Game.isServer)
            {
                yield return new WaitForSeconds(5f);
                pilot.Note($"CONVIDADO vê {Object.FindObjectsByType<LootCrate>(FindObjectsSortMode.None).Length} caixas e {Object.FindObjectsByType<Vehicle>(FindObjectsSortMode.None).Length} veículos");
                pilot.Leave();
                yield break;
            }
            bool again = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-loadWorld") >= 0;
            if (!again)
            {
                PoiSite site = Game.pois.siteList.First(one => one.piece.Length > 0);
                player.vitals.godMode = true;
                player.ServerTeleport(site.info.position + Vector3.up * 1.2f, 30f);
                yield return new WaitForSeconds(3f);
            }
            pilot.Note($"DONO caixas {Object.FindObjectsByType<LootCrate>(FindObjectsSortMode.None).Length} de {Game.pois.crateSpots.Count}, veículos {Object.FindObjectsByType<Vehicle>(FindObjectsSortMode.None).Length}, vendedor {Object.FindObjectsByType<Trader>(FindObjectsSortMode.None).Length}, pistas {AirStrip.all.Count}, bombas {Game.pois.fuelPumps.Count}, patrulhas {Object.FindObjectsByType<PolicePatrol>(FindObjectsSortMode.None).Length} em {player.transform.position:0.0} mundo {Game.save.currentWorldName} chão {GroundLoot.instance.serverSpots.Count}");
            yield return new WaitForSeconds(28f);
            pilot.Note("salvou " + Game.save.SaveSilently());
            yield return new WaitForSeconds(2f);
            pilot.Leave();
        }

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length && !args[at + 1].StartsWith("-") ? args[at + 1] : fallback;
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            bool fast = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-soPlano") >= 0;
            int bad = 0;
            foreach (string word in Option("-ilhaConfere", "7").Split(','))
            {
                int seed = int.Parse(word);
                int generation = pilot.worldGeneration > 0 ? pilot.worldGeneration : PieceCatalog.NewestFor(pilot.mapNumber);
                if (Game.terrain.seed != seed || Game.terrain.worldGeneration != generation) Game.terrain.GenerateWorld(Game.terrain.map, seed, generation);
                yield return null;
                Physics.SyncTransforms();
                bad += Judge(pilot, fast);
                if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) continue;
                yield return new WaitForSeconds(0.6f);
                Afloat(pilot);
                pilot.DroneShot("aerea_" + seed, new Vector3(0f, skyHeight, -1f), Vector3.zero, 58f, 3000f);
                if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-chegadas") >= 0 && Option("-chegadaSemente", word) == word) yield return Arrivals(pilot, seed);
            }
            pilot.Note(bad == 0 ? "ILHA TUDO CERTO" : $"ILHA {bad} problemas");
            pilot.Leave();
        }

        static void Afloat(AutoPilot pilot)
        {
            foreach (Renderer one in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                Bounds box = one.bounds;
                if (!one.enabled || box.size.x < 16f || box.size.z < 16f || box.size.x > 90f || box.size.z > 90f || box.max.y < Game.terrain.seaLevel || Game.terrain.GetHeight(box.center.x, box.center.z) > Game.terrain.seaLevel - 1f) continue;
                Transform top = one.transform;
                string path = top.name;
                while (top.parent != null && path.Length < 120)
                {
                    top = top.parent;
                    path = top.name + "/" + path;
                }
                pilot.Note($"  NO MAR {path} material {(one.sharedMaterial != null ? one.sharedMaterial.name : "nenhum")} em {box.center:0} tamanho {box.size:0}");
            }
        }

        static IEnumerator Arrivals(AutoPilot pilot, int seed)
        {
            AutoPilot7ZONAS.SetClock(System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-noite") >= 0, 0.45f);
            string[] wanted = Option("-chegadas", string.Empty).Split(',', System.StringSplitOptions.RemoveEmptyEntries);
            foreach (PoiSite site in Game.pois.siteList.ToArray())
            {
                string name = site.piece.Length > 0 ? site.piece : site.info.kind.ToString();
                if (wanted.Length > 0 && !wanted.Any(one => name.StartsWith(one))) continue;
                Vector3 heart = site.info.position;
                float radius = site.info.radius;
                Vector2 way = site.gates.Count > 0 ? (site.gates[0] - site.center).normalized : site.forward;
                foreach (RoadLine line in Game.pois.roadNetwork.lines)
                {
                    if (line.site >= 0 || line.startSite != site.info.index && line.endSite != site.info.index) continue;
                    Vector2 foot = line.PointAt(line.startSite == site.info.index ? Mathf.Min(line.length, 34f) : Mathf.Max(0f, line.length - 34f), out _);
                    Vector2 door = line.PointAt(line.startSite == site.info.index ? Mathf.Min(line.length, 3f) : Mathf.Max(0f, line.length - 3f), out _);
                    yield return Snap(pilot, $"s{seed}_{name}_estrada", Above(foot, 2.1f), Above(door, 1.6f), 66f);
                    break;
                }
                Vector2 off = site.center + way * (radius * 1.35f) + new Vector2(way.y, -way.x) * (radius * 0.9f);
                yield return Snap(pilot, $"s{seed}_{name}_alto", new Vector3(off.x, heart.y + radius * 1.05f + 8f, off.y), heart, 60f);
            }
        }

        static Vector3 Above(Vector2 point, float raise) => new Vector3(point.x, Game.terrain.GetHeight(point.x, point.y) + raise, point.y);

        static IEnumerator Snap(AutoPilot pilot, string name, Vector3 from, Vector3 to, float field)
        {
            Game.localPlayer.ServerTeleport(from + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(0.9f);
            pilot.DroneShot(name, from, to, field, 1600f);
            yield return null;
        }

        static int Judge(AutoPilot pilot, bool fast)
        {
            PoiGenerator pois = Game.pois;
            TerrainGenerator terrain = Game.terrain;
            IReadOnlyList<PoiSite> sites = pois.siteList;
            var faults = new List<string>();
            foreach (string warning in pois.planWarnings) if (!warning.Contains("estrada")) faults.Add(warning);
            int gates = 0;
            int joined = 0;
            float tightest = float.MaxValue;
            for (int i = 0; i < sites.Count; i++)
            {
                PoiSite site = sites[i];
                for (int j = i + 1; j < sites.Count; j++)
                {
                    float gap = Vector2.Distance(site.center, sites[j].center) - site.info.radius - sites[j].info.radius;
                    tightest = Mathf.Min(tightest, gap);
                    if (gap < 4f) faults.Add($"{site.info.name} e {sites[j].info.name} encostados ({gap:0} m)");
                }
                if (site.piece.Length == 0) continue;
                bool path = PoiPlanner.Spec(site.info.kind, terrain.biome).road > 0;
                if (!path)
                {
                    Ground(site, terrain, faults);
                    continue;
                }
                gates += site.set.gates.Length;
                joined += Mathf.Min(site.gates.Count, site.set.gates.Length);
                if (site.gates.Count < site.set.gates.Length) faults.Add($"{site.info.name}: {site.gates.Count} de {site.set.gates.Length} portões com estrada");
                Ground(site, terrain, faults);
            }
            foreach (RoadLine line in pois.roadNetwork.lines)
            {
                if (line.site >= 0) continue;
                for (int k = 0; k < line.points.Length; k++)
                {
                    for (int i = 0; i < sites.Count; i++)
                    {
                        if (i == line.startSite || i == line.endSite || Vector2.Distance(sites[i].center, line.points[k]) > sites[i].info.radius - 2f) continue;
                        string text = $"estrada por cima de {sites[i].info.name}";
                        if (!faults.Contains(text)) faults.Add(text);
                    }
                }
            }
            int posts = 0;
            int lost = 0;
            var spots = new List<LootSpot>();
            if (!fast)
            {
                var ghosts = new SortedSet<string>();
                foreach (AbismoPost post in AbismoPlaces.posts)
                {
                    posts++;
                    bool stands = Physics.Raycast(post.position + Vector3.up * 1.2f, Vector3.down, out RaycastHit hit, 3f, Layers.groundMask, QueryTriggerInteraction.Ignore) && !Physics.CheckCapsule(hit.point + Vector3.up * 0.5f, hit.point + Vector3.up * 1.5f, 0.3f, Layers.groundMask, QueryTriggerInteraction.Ignore);
                    if (Game.enemies.PrefabFor(post.enemyId) == null) ghosts.Add(post.enemyId);
                    if (stands) continue;
                    lost++;
                    faults.Add($"posto sem chão ou apertado {post.enemyId} em {sites[post.poi].info.name} {AbismoLocal(sites[post.poi], post.position):0.0}");
                }
                if (ghosts.Count > 0) pilot.Note("  inimigos que esta build não tem: " + string.Join(" ", ghosts));
                PoiLootSpots.Collect(pois, terrain, terrain.seed, spots);
                float edge = terrain.boundaryRadius - 1f;
                foreach (var beyond in spots.Select(one => (one.poiIndex, one.position)).Concat(pois.crateSpots.Select(one => (one.poiIndex, one.position))).Concat(pois.doorways.Select(one => (one.poiIndex, one.position))).Where(one => new Vector2(one.position.x, one.position.z).magnitude > edge).GroupBy(one => one.poiIndex))
                {
                    if (beyond.Key >= 0 && beyond.Key < sites.Count) faults.Add($"{sites[beyond.Key].info.name}: {beyond.Count()} saques, caixas ou portas fora da borda do mundo (até {beyond.Max(one => new Vector2(one.position.x, one.position.z).magnitude):0} m de {terrain.boundaryRadius:0})");
                }
            }
            pilot.Note($"SEMENTE {terrain.seed} geracao {terrain.worldGeneration}: {sites.Count} lugares ({sites.Count(one => one.piece.Length > 0)} peças), portões {joined}/{gates}, postos {posts - lost}/{posts}, menor folga {tightest:0} m, estradas {pois.roadNetwork.lines.Count(one => one.site < 0)}, planejado em {pois.planMilliseconds} ms, mundo em {terrain.lastGenerationMilliseconds} ms, problemas {faults.Count}");
            pilot.Note("  onde " + string.Join(" | ", sites.Select(one => $"{(one.piece.Length > 0 ? one.piece : one.info.name)} {one.info.position.x:0},{one.info.position.z:0} h{one.level:0}")));
            pilot.Note("  raios " + string.Join(" ", sites.Where(one => one.piece.Length > 0).Select(one => $"{one.piece.Replace(AbismoLibrary.mirrorSuffix, string.Empty)}={one.info.radius:0}").Distinct()));
            if (!fast)
            {
                pilot.Note($"  SAQUE chão {spots.Count}: " + string.Join(" ", spots.GroupBy(one => one.tag).OrderByDescending(one => one.Count()).Select(one => $"{one.Key}={one.Count()}")));
                pilot.Note($"  SAQUE caixas {pois.crateSpots.Count}: " + string.Join(" ", pois.crateSpots.GroupBy(one => pois.CrateTableId(one)).OrderByDescending(one => one.Count()).Select(one => $"{one.Key}={one.Count()}")));
                pilot.Note("  por lugar " + string.Join(" | ", sites.Where(one => one.piece.Length > 0).Select(one => $"{one.piece} {spots.Count(spot => spot.poiIndex == one.info.index)}+{pois.crateSpots.Count(crate => crate.poiIndex == one.info.index)}")));
            }
            foreach (string warning in pois.planWarnings) if (warning.Contains("estrada")) pilot.Note("  ESTRADA " + warning);
            foreach (string fault in faults) pilot.Note("  PROBLEMA " + fault);
            return faults.Count + (fast ? 0 : AutoPilot84CHAO.Judge(pilot));
        }

        static Vector3 AbismoLocal(PoiSite site, Vector3 point) => Quaternion.Euler(0f, -site.yaw, 0f) * (point - site.info.position);

        static float Off(AbismoSet set, Vector2 local, float height)
        {
            float low = float.MaxValue;
            float high = float.MinValue;
            for (int x = -1; x <= 1; x++)
            {
                for (int z = -1; z <= 1; z++)
                {
                    float wanted = set.StageAt(local.x + x * 2.6f, local.y + z * 2.6f);
                    low = Mathf.Min(low, wanted);
                    high = Mathf.Max(high, wanted);
                }
            }
            return height < low ? low - height : height > high ? height - high : 0f;
        }

        static bool Lidded(PoiSite site, Vector2 point) => Physics.Raycast(new Vector3(point.x, site.level + 90f, point.y), Vector3.down, out RaycastHit lid, 200f, Layers.groundMask, QueryTriggerInteraction.Ignore) && lid.point.y > site.level - 1.2f;

        static void Ground(PoiSite site, TerrainGenerator terrain, List<string> faults)
        {
            AbismoSet set = site.set;
            int wet = 0;
            int cave = 0;
            int open = 0;
            Vector2 hole = Vector2.zero;
            float worst = 0f;
            for (int ring = 1; ring <= 4; ring++)
            {
                for (int k = 0; k < 20; k++)
                {
                    var local = new Vector2(Mathf.Sin(k * Mathf.PI / 10f), Mathf.Cos(k * Mathf.PI / 10f)) * (site.info.radius * 0.19f * ring);
                    Vector2 forward = site.forward;
                    Vector2 point = site.center + new Vector2(forward.y, -forward.x) * local.x + forward * local.y;
                    if (terrain.IsCaveFootprint(point.x, point.y)) cave++;
                    if (set.shores.Length > 0) continue;
                    if (terrain.IsDug(point.x, point.y))
                    {
                        if (terrain.EarthOver(point.x, point.y) || Lidded(site, point)) continue;
                        open++;
                        hole = local;
                        continue;
                    }
                    float height = terrain.GetHeight(point.x, point.y);
                    if (height < terrain.seaLevel + 0.4f && set.ReliefAt(local.x, local.y) > -0.5f && !(set.pits.Length > 0 && Lidded(site, point))) wet++;
                    if (!set.follows || set.sloped) worst = Mathf.Max(worst, Off(set, local, height - site.level));
                }
            }
            if (open > 0) faults.Add($"{site.info.name}: cova sem morro por cima em {open} pontos, um em ({hole.x:0.0}, {hole.y:0.0})");
            if (cave > 0) faults.Add($"{site.info.name} em cima de caverna");
            if (wet > 0) faults.Add($"{site.info.name} com chão na água");
            if (worst > 0.9f && set.pieces.Length == 0) faults.Add($"{site.info.name}: chão {worst:0.0} m fora do desenho");
            if (set.shores.Length == 0) return;
            Vector2 beyond = site.center + site.water * (set.shores[0].size.x + 8f);
            if (terrain.GetHeight(beyond.x, beyond.y) > terrain.seaLevel - 1.4f) faults.Add($"{site.info.name}: mar raso no cais ({terrain.GetHeight(beyond.x, beyond.y) - terrain.seaLevel:0.0} m)");
        }
    }
}
