using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public static class AutoPilot83ILHA
    {
        static readonly PoiKind[] wanted = { PoiKind.Town, PoiKind.Village, PoiKind.Farm, PoiKind.Military, PoiKind.Airfield, PoiKind.DeadZone };

        internal static void Register()
        {
            Mode("mapaFotos", Album);
            Mode("mapaMede", Weigh);
            Mode("mapaLugares", Places);
            Mode("mapaCosta", Coast);
            Mode("mapaMalhas", Sizes);
            AutoPilot83CONFERE.Register();
            AutoPilot85TRAJES.Register();
            AutoPilot87ROUPA.Register();
            string sheets = Option("-materiaPasta", string.Empty);
            if (sheets.Length > 0 && Resources.Load<Material>(TownMatter.resourcePath) is Material worn)
            {
                var skin = new Material(worn);
                AbismoPreview.Tune(skin, sheets);
                TownMatter.Wear(skin);
            }
            if (Has("-mapaCosta")) PoiPlanner.surveys = new List<string>();
        }

        static void Mode(string name, System.Func<AutoPilot, PlayerAgent, IEnumerator> body) => AutoPilot.RegisterMode(name, (pilot, player, t) => { if (t > 2f && pilot.Once(name)) pilot.StartCoroutine(body(pilot, player)); });

        static bool Has(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static void Still(PlayerAgent player)
        {
            player.vitals.godMode = true;
            Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            float share = float.Parse(Option("-hora", "0.35"), CultureInfo.InvariantCulture);
            Game.world.cycleAnchor.Value = Unity.Netcode.NetworkManager.Singleton.ServerTime.Time - Game.world.dayLength.Value * share;
        }

        static Vector3 Ground(Vector3 point, float up)
        {
            float height = Mathf.Max(Game.terrain.GetHeight(point.x, point.z), Game.terrain.seaLevel);
            if (Physics.Raycast(new Vector3(point.x, height + 1.9f, point.z), Vector3.down, out RaycastHit hit, 3f, Layers.groundMask, QueryTriggerInteraction.Ignore)) height = hit.point.y;
            return new Vector3(point.x, height + up, point.z);
        }

        static Vector3 Turn(float yaw, float reach) => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * reach;

        static IEnumerator Visit(PlayerAgent player, Vector3 spot)
        {
            player.ServerTeleport(Ground(spot, 0.1f), 0f);
            yield return new WaitForSeconds(2.5f);
            Still(player);
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)) foreach (Renderer item in enemy.GetComponentsInChildren<Renderer>()) item.enabled = false;
        }

        static IEnumerator Album(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            Still(player);
            string only = Option("-mapaSo", string.Empty);
            foreach (PoiKind kind in wanted)
            {
                if (only.Length > 0 && !only.Contains(kind.ToString()) || !Game.pois.TryFind(kind, out PoiInfo info)) continue;
                PoiSite site = Game.pois.siteList[info.index];
                Vector3 heart = info.position;
                yield return Visit(player, heart + Turn(site.yaw, info.radius * 0.5f));
                float wide = info.radius;
                pilot.DroneShot($"{kind}_1alto", heart + Turn(site.yaw + 35f, wide * 0.95f) + Vector3.up * wide * 0.5f, heart, 55f, 990f);
                pilot.DroneShot($"{kind}_2baixo", heart + Turn(site.yaw - 50f, wide * 0.55f) + Vector3.up * 9f, heart + Turn(site.yaw + 90f, wide * 0.12f), 60f, 990f);
                List<PoiDoorway> doors = Game.pois.doorways.Where(door => door.poiIndex == info.index && !door.interior).OrderBy(door => (door.position - heart).sqrMagnitude).ToList();
                for (int i = 0; i < Mathf.Min(3, doors.Count); i++)
                {
                    PoiDoorway door = doors[i * Mathf.Max(1, doors.Count / 3)];
                    Vector3 outward = door.rotation * Vector3.forward;
                    if (Physics.Raycast(door.position + Vector3.up * 1.6f, outward, 5f, Layers.groundMask)) outward = -outward;
                    Vector3 eye = Ground(door.position + outward * 9f + Vector3.Cross(outward, Vector3.up) * 5f, 1.7f);
                    yield return Visit(player, eye);
                    pilot.DroneShot($"{kind}_{3 + i}rua", eye, door.position + Vector3.up * 2.1f, 68f, 990f);
                }
                if (doors.Count > 0)
                {
                    PoiDoorway door = doors[0];
                    Vector3 inward = door.rotation * Vector3.forward;
                    if (!Physics.Raycast(door.position + Vector3.up * 1.6f, inward, 7f, Layers.groundMask)) inward = -inward;
                    pilot.DroneShot($"{kind}_6dentro", door.position + inward * 0.6f + Vector3.up * 1.7f, door.position + inward * 5f + Vector3.up * 1.1f, 75f, 990f);
                }
                if (site.gates.Count > 0)
                {
                    Vector3 gate = Ground(new Vector3(site.gates[0].x, 0f, site.gates[0].y), 1.7f);
                    yield return Visit(player, gate);
                    pilot.DroneShot($"{kind}_7estrada", gate + (gate - heart).normalized * 6f, heart + Vector3.up * 2f, 62f, 990f);
                }
            }
            pilot.Note("OK fotos");
            pilot.Leave();
        }

        static IEnumerator Weigh(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            Still(player);
            Application.targetFrameRate = -1;
            QualitySettings.vSyncCount = 0;
            Material matter = TownMatter.For(Game.terrain.biome);
            Material plain = Game.pois.material;
            var worn = Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include).Where(one => matter != null && one.sharedMaterial == matter).ToList();
            long corners = worn.Select(one => one.GetComponent<MeshFilter>()).Where(one => one != null && one.sharedMesh != null).Select(one => one.sharedMesh).Distinct().Sum(mesh => (long)mesh.vertexCount);
            pilot.Note($"MEMORIA vestidos={worn.Count} vertices={corners} extra={corners * 4 / 1048576f:0.0} MB total={UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576} MB placa={UnityEngine.Profiling.Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576} MB processo={System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1048576} MB geracao={Game.terrain.lastGenerationMilliseconds} ms");
            foreach (PoiKind kind in new[] { PoiKind.Town, PoiKind.Military })
            {
                if (worn.Count == 0 || !Game.pois.TryFind(kind, out PoiInfo info)) continue;
                yield return Visit(player, info.position + Turn(Game.pois.siteList[info.index].yaw, info.radius * 0.8f));
                player.ServerTeleport(player.transform.position, Game.pois.siteList[info.index].yaw + 180f);
                yield return new WaitForSeconds(3f);
                var sums = new double[4];
                for (int round = 0; round < 8; round++)
                {
                    bool dressed = round % 2 == 0;
                    foreach (MeshRenderer one in worn) if (one != null) one.sharedMaterial = dressed ? matter : plain;
                    yield return new WaitForSeconds(0.7f);
                    double cpu = 0;
                    double gpu = 0;
                    int count = 0;
                    var timing = new FrameTiming[1];
                    float until = Time.realtimeSinceStartup + 2f;
                    while (Time.realtimeSinceStartup < until)
                    {
                        FrameTimingManager.CaptureFrameTimings();
                        yield return null;
                        cpu += Time.unscaledDeltaTime * 1000.0;
                        if (FrameTimingManager.GetLatestTimings(1, timing) > 0) gpu += timing[0].gpuFrameTime;
                        count++;
                    }
                    sums[dressed ? 0 : 2] += cpu / count * 0.25;
                    sums[dressed ? 1 : 3] += gpu / count * 0.25;
                }
                foreach (MeshRenderer one in worn) if (one != null) one.sharedMaterial = matter;
                pilot.Note($"QUADRO {kind}: com materia {sums[0]:0.00} ms (placa {sums[1]:0.00}), sem {sums[2]:0.00} ms (placa {sums[3]:0.00})");
            }
            pilot.Leave();
        }

        static IEnumerator Places(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            foreach (string note in AbismoPreview.notes) pilot.Note(note);
            pilot.Note($"geracao {Game.terrain.worldGeneration}, {Game.pois.siteList.Count} lugares, {Game.pois.roadNetwork.lines.Count} estradas, gerado em {Game.terrain.lastGenerationMilliseconds} ms");
            foreach (PoiSite town in Game.pois.siteList.Where(one => one.info.kind == PoiKind.Town)) pilot.Note($"cidade {town.info.name}: caixas {Game.pois.crateSpots.Count(one => one.poiIndex == town.info.index)}, saques {(GroundLoot.instance != null ? GroundLoot.instance.serverSpots.Count(one => one.poiIndex == town.info.index) : 0)}, veículos {Game.pois.vehicleSpots.Count(one => one.poi == town.info.index)}");
            int built = 0;
            foreach (PoiSite site in Game.pois.siteList)
            {
                if (site.piece.Length == 0) continue;
                built++;
                int index = site.info.index;
                int arms = Game.pois.roadNetwork.lines.Count(line => line.site < 0 && (line.startSite == index || line.endSite == index));
                List<PoiCrateSpot> crates = Game.pois.crateSpots.Where(one => one.poiIndex == index).ToList();
                string missing = string.Join(" ", crates.Select(one => Game.pois.CrateTableId(one)).Where(id => Game.data.FindLoot(id) == null).Distinct());
                List<AbismoPost> posts = AbismoPlaces.posts.Where(one => one.poi == index).ToList();
                string strange = string.Join(" ", posts.Where(one => Game.enemies.PrefabFor(one.enemyId) == null).Select(one => one.enemyId).Distinct());
                Vector3 sea = site.set.shores.Length > 0 ? new Vector3(site.water.x, 0f, site.water.y) * (site.set.shores[0].size.x + 6f) : Vector3.zero;
                bool fine = arms > 0 && missing.Length == 0 && strange.Length == 0 && Game.pois.pois[index].name == site.info.name;
                pilot.Note($"{(fine ? "OK   " : "FALHA")} {site.info.name} peça={site.piece} em {site.info.position:0.0} raio={site.info.radius:0} virada={site.yaw:0} estradas={arms}/{site.set.gates.Length} portas={Game.pois.doorways.Count(one => one.poiIndex == index)} caixas={crates.Count} ({string.Join(" ", crates.Select(one => one.table).Distinct())}) postos={posts.Count} ({string.Join(" ", posts.Select(one => one.enemyId).Distinct())}) veiculos={Game.pois.vehicleSpots.Count(one => one.poi == index)} bombas={Game.pois.fuelPumps.Count} salas={Game.pois.lootRooms.Count(one => one.poiIndex == index)} fundo={(sea == Vector3.zero ? 0f : Game.terrain.GetHeight(site.info.position.x + sea.x, site.info.position.z + sea.z) - Game.terrain.seaLevel):0.0} {missing}{strange}");
                float worst = 0f;
                for (int k = 0; k < 24; k++)
                {
                    Vector3 rim = site.info.position + Turn(k * 15f, site.info.radius * 0.8f);
                    Vector3 inside = Quaternion.Euler(0f, -site.yaw, 0f) * (rim - site.info.position);
                    if (site.set.shores.Length == 0) worst = Mathf.Max(worst, Mathf.Abs(Game.terrain.GetHeight(rim.x, rim.z) - site.level - site.set.ReliefAt(inside.x, inside.z)));
                }
                pilot.Note($"{(worst < (site.set.pits.Length > 0 ? 1f : 0.4f) || site.set.follows ? "OK   " : "FALHA")} chão nivelado, maior desvio {worst:0.00} m");
                foreach (Vector2 gate in site.gates)
                {
                    float step = 0f;
                    var foot = new Vector2(site.info.position.x, site.info.position.z);
                    Vector2 way = (gate - foot).normalized;
                    float before = Game.terrain.GetHeight(gate.x - way.x * 8f, gate.y - way.y * 8f);
                    for (float d = -7f; d <= 14f; d += 1f)
                    {
                        float height = Game.terrain.GetHeight(gate.x + way.x * d, gate.y + way.y * d);
                        step = Mathf.Max(step, Mathf.Abs(height - before));
                        before = height;
                    }
                    pilot.Note($"{(step < 0.6f ? "OK   " : "FALHA")} portão em {gate:0}, maior degrau {step:0.00} m por metro");
                }
            }
            foreach (PolicePatrol patrol in Object.FindObjectsByType<PolicePatrol>(FindObjectsSortMode.None)) pilot.Note($"OK    patrulha em {patrol.center:0} com {patrol.nodeCount} pontos e {patrol.postCount} postos");
            foreach (CastleGarrison garrison in Object.FindObjectsByType<CastleGarrison>(FindObjectsSortMode.None)) pilot.Note($"OK    guarnição {garrison.name}: {garrison.places.Count} postos");
            pilot.Note($"OK    portas de verdade {Object.FindObjectsByType<WorldDoor>(FindObjectsSortMode.None).Count(door => Game.pois.siteList.Any(one => one.piece.Length > 0 && (one.info.position - door.transform.position).magnitude < one.info.radius))}, sons {Object.FindObjectsByType<AbismoHum>(FindObjectsSortMode.None).Length}, luzes {Object.FindObjectsByType<PoiLamp>(FindObjectsSortMode.None).Length}");
            pilot.Note($"{(built > 0 ? "OK   " : "AVISO")} {built} peças no mapa");
            Still(player);
            foreach (PoiSite site in Game.pois.siteList)
            {
                if (site.piece.Length == 0) continue;
                float wide = site.info.radius;
                yield return Visit(player, site.info.position + Turn(site.yaw, wide * 0.6f));
                int guards = Object.FindObjectsByType<Enemy>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Count(one => (one.transform.position - site.info.position).magnitude < wide + 20f);
                pilot.Note($"{site.info.name}: {guards} inimigos perto");
                for (int k = 0; k < 3; k++) pilot.DroneShot($"{site.piece}_{k}", site.info.position + Turn(site.yaw + 40f + k * 120f, wide * 1.35f) + Vector3.up * wide * 0.6f, site.info.position, 58f, 990f);
                Vector3 gate = site.gates.Count > 0 ? Ground(new Vector3(site.gates[0].x, 0f, site.gates[0].y), 1.7f) : site.info.position;
                yield return Visit(player, gate);
                pilot.DroneShot($"{site.piece}_portao", gate + (gate - site.info.position).normalized * 9f + Vector3.up, site.info.position + Vector3.up * 2f, 62f, 990f);
            }
            if (Game.pois != null && Game.localPlayer != null) pilot.Note("OK fim");
            pilot.Leave();
        }

        static IEnumerator Sizes(AutoPilot pilot, PlayerAgent player)
        {
            var seen = new HashSet<Mesh>();
            var sums = new Dictionary<string, Vector3>();
            foreach (MeshRenderer one in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
            {
                if (one.sharedMaterial == null || !one.sharedMaterial.shader.name.EndsWith("Matter") || !one.TryGetComponent(out MeshFilter filter) || filter.sharedMesh == null || !seen.Add(filter.sharedMesh)) continue;
                Mesh mesh = filter.sharedMesh;
                string label = $"{one.sharedMaterial.shader.name} {(mesh.name == "Conjunto" ? "junto" : "solto")} {string.Join(",", mesh.GetVertexAttributes().Select(item => item.attribute + ":" + item.format + "x" + item.dimension))}";
                int stride = Enumerable.Range(0, mesh.vertexBufferCount).Sum(mesh.GetVertexBufferStride);
                sums.TryGetValue(label, out Vector3 sum);
                sums[label] = sum + new Vector3(1f, mesh.vertexCount, mesh.vertexCount * (stride / 1048576f));
            }
            foreach (KeyValuePair<string, Vector3> pair in sums) pilot.Note($"MALHAS {pair.Key}: {pair.Value.x} malhas, {pair.Value.y:0} vertices, {pair.Value.z:0.0} MB");
            yield return null;
            pilot.Leave();
        }

        static IEnumerator Coast(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            string[] seeds = Option("-mapaCosta", "7").Split(',');
            foreach (string seed in seeds)
            {
                PoiPlanner.surveys.Clear();
                Game.terrain.GenerateWorld(Game.terrain.map, int.Parse(seed), pilot.worldGeneration);
                yield return null;
                foreach (string line in PoiPlanner.surveys) pilot.Note(line);
                foreach (PoiInfo info in Game.pois.pois) if (info.radius > 45f) pilot.Note($"  {info.kind} {info.name} {info.position:0} raio {info.radius:0}");
            }
            pilot.Leave();
        }
    }
}
