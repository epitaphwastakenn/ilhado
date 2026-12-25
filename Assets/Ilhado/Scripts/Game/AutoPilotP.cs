using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilotP
    {
        static readonly List<Vector2Int> checkQueue = new List<Vector2Int>();
        static readonly StringBuilder checkReport = new StringBuilder();
        static int checkIndex;
        static float checkNext;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            checkQueue.Clear();
            checkReport.Clear();
            checkIndex = 0;
            checkNext = 0f;
            shots.Clear();
            shotIndex = 0;
            exhibitIndex = 0;
            exhibits.Clear();
            stands.Clear();
            perfTimes.Clear();
            perfAllocs.Clear();
            perfIndex = 0;
            perfNext = 0f;
            perfSkip = 0;
            if (perfRecorder.Valid) perfRecorder.Dispose();
            perfRecorder = default;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-poiCheck") >= 0 || System.Array.IndexOf(args, "-kitShow") >= 0 || System.Array.IndexOf(args, "-poiTour") >= 0) PoiBuild.recordAll = true;
            AutoPilot.RegisterMode("poiCheck", RunCheck);
            RegisterShowModes();
            AutoPilot74CASAS.Register();
            AutoPilot75COLISAO.Register();
            AutoPilot76LODGRAN.Register();
        }

        static void RegisterShowModes()
        {
            AutoPilot.RegisterMode("kitShow", RunShow);
            AutoPilot.RegisterMode("poiTour", RunTour);
            AutoPilot.RegisterMode("poiMap", RunMap);
            AutoPilot.RegisterMode("poiPerf", RunPerf);
        }

        static readonly List<float> perfTimes = new List<float>(8192);
        static readonly List<long> perfAllocs = new List<long>(8192);
        static int perfIndex;
        static float perfNext;
        static int perfSkip;
        static Unity.Profiling.ProfilerRecorder perfRecorder;

        static void RunPerf(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 3f || Game.pois == null || Game.terrain == null) return;
            IReadOnlyList<PoiInfo> list = Game.pois.pois;
            if (pilot.Once("perfStart"))
            {
                player.vitals.godMode = true;
                pilot.Note($"geracao={Game.terrain.lastGenerationMilliseconds}ms pois={list.Count}");
                perfRecorder = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory, "GC Allocated In Frame");
                perfNext = t;
                perfSkip = 20;
            }
            if (perfSkip > 0) perfSkip--;
            else
            {
                perfTimes.Add(Time.unscaledDeltaTime);
                perfAllocs.Add(perfRecorder.Valid ? perfRecorder.LastValue : -1L);
            }
            if (t < perfNext) return;
            if (perfIndex < list.Count && perfIndex < 24)
            {
                PoiInfo poi = list[perfIndex];
                Vector3 away = new Vector3(-poi.position.x, 0f, -poi.position.z);
                if (away.sqrMagnitude < 1f) away = Vector3.back;
                away.Normalize();
                Vector3 position = poi.position + away * (poi.radius * 0.6f);
                position.y = Game.terrain.GetHeight(position.x, position.z) + 0.3f;
                Vector3 look = poi.position - position;
                player.ServerTeleport(position, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
                perfIndex++;
                perfNext = t + 2.5f;
                perfSkip = 20;
                return;
            }
            if (!pilot.Once("perfReport")) return;
            perfTimes.Sort();
            int count = perfTimes.Count;
            float sum = 0f;
            for (int i = 0; i < count; i++) sum += perfTimes[i];
            float average = count > 0 ? sum / count : 0f;
            float low = count > 0 ? perfTimes[Mathf.Min(count - 1, Mathf.FloorToInt(count * 0.99f))] : 0f;
            float worst = count > 0 ? perfTimes[count - 1] : 0f;
            perfAllocs.Sort();
            long median = perfAllocs.Count > 0 ? perfAllocs[perfAllocs.Count / 2] : 0L;
            long total = 0L;
            for (int i = 0; i < perfAllocs.Count; i++) total += perfAllocs[i];
            if (perfRecorder.Valid) perfRecorder.Dispose();
            pilot.Note($"perf frames={count} fpsMedio={(average > 0f ? 1f / average : 0f):0.0} fps1pct={(low > 0f ? 1f / low : 0f):0.0} piorMs={worst * 1000f:0.0} allocMedianaBytes={median} allocMedioBytes={(perfAllocs.Count > 0 ? total / perfAllocs.Count : 0L)}");
            pilot.Leave();
        }

        static void RunMap(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 2f) return;
            if (pilot.Once("mapShots"))
            {
                player.vitals.godMode = true;
                float radius = Game.terrain.islandRadius;
                pilot.DroneShot("m00_topo", new Vector3(0f, radius * 2.3f, -1f), Vector3.zero, 52f, radius * 4f);
                pilot.DroneShot("m01_sul", new Vector3(0f, radius * 0.75f, -radius * 1.15f), new Vector3(0f, 0f, -radius * 0.1f), 55f, radius * 4f);
                pilot.DroneShot("m02_leste", new Vector3(radius * 1.1f, radius * 0.6f, 0f), new Vector3(radius * 0.15f, 0f, 0f), 55f, radius * 4f);
                var counts = new Dictionary<PoiKind, int>();
                IReadOnlyList<PoiInfo> list = Game.pois.pois;
                for (int i = 0; i < list.Count; i++) counts[list[i].kind] = counts.TryGetValue(list[i].kind, out int c) ? c + 1 : 1;
                var line = new StringBuilder($"pois={list.Count} geracao={Game.terrain.lastGenerationMilliseconds}ms estradas={Game.terrain.roadSegments.Count}");
                foreach (KeyValuePair<PoiKind, int> pair in counts) line.Append(' ').Append(pair.Key).Append('=').Append(pair.Value);
                pilot.Note(line.ToString());
                return;
            }
            if (t > 6f) pilot.Leave();
        }

        struct ShotRequest
        {
            public string name;
            public Vector3 position;
            public Vector3 target;
            public float fov;
        }

        static readonly List<ShotRequest> shots = new List<ShotRequest>();
        static int shotIndex;
        static int exhibitIndex;
        static readonly List<PoiExhibit> exhibits = new List<PoiExhibit>();
        static readonly List<Vector3> stands = new List<Vector3>();

        static void RunCheck(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 1f) return;
            if (pilot.Once("checkSetup"))
            {
                checkQueue.Clear();
                checkReport.Clear();
                checkQueue.Add(new Vector2Int(pilot.mapNumber, pilot.worldSeed));
                string[] args = System.Environment.GetCommandLineArgs();
                List<int> maps = Numbers(args, "-checkMaps");
                List<int> seeds = Numbers(args, "-checkSeeds");
                if (maps.Count == 0) maps.Add(pilot.mapNumber);
                for (int m = 0; m < maps.Count; m++)
                {
                    for (int s = 0; s < seeds.Count; s++)
                    {
                        var entry = new Vector2Int(maps[m], seeds[s]);
                        if (!checkQueue.Contains(entry)) checkQueue.Add(entry);
                    }
                }
                checkIndex = 0;
                checkNext = t;
            }
            if (checkIndex >= checkQueue.Count)
            {
                if (pilot.Once("checkWrite")) File.WriteAllText(Path.Combine(pilot.shotFolder, "poicheck.txt"), checkReport.ToString());
                pilot.Leave();
                return;
            }
            if (t < checkNext) return;
            Vector2Int run = checkQueue[checkIndex];
            if (checkIndex > 0 || Game.terrain.map != Game.data.Map(run.x) || Game.terrain.seed != run.y)
            {
                if (pilot.Once("regen" + checkIndex))
                {
                    Game.terrain.GenerateWorld(Game.data.Map(run.x), run.y, pilot.worldGeneration);
                    checkNext = t + 1f;
                    return;
                }
            }
            checkIndex++;
            checkNext = t + 0.5f;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            List<PoiIssue> issues = PoiValidator.Run(Game.pois, Game.terrain);
            string summary = PoiValidator.Summary(issues);
            int parts = 0;
            int triangles = 0;
            IReadOnlyList<PoiRecord> records = Game.pois.buildRecords;
            for (int i = 0; i < records.Count; i++)
            {
                parts += records[i].parts.Count;
                if (records[i].opaque != null) triangles += (int)records[i].opaque.GetIndexCount(0) / 3;
            }
            string header = $"mapa={run.x} semente={run.y} pois={Game.pois.pois.Count} geracao={Game.terrain.lastGenerationMilliseconds}ms validacao={watch.ElapsedMilliseconds}ms pecas={parts} triangulos={triangles}";
            pilot.Note(header + " " + summary);
            checkReport.AppendLine("##### " + header);
            checkReport.AppendLine(PoiValidator.Report(issues, CheckLines()));
        }

        static void RunShow(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 1.5f) return;
            if (pilot.Once("showSetup"))
            {
                player.vitals.godMode = true;
                exhibits.Clear();
                stands.Clear();
                PoiShowcase.Fill(exhibits, Game.terrain.biome);
                Stands(Game.terrain, exhibits.Count);
                pilot.Note($"exposicao: {exhibits.Count} pecas, {stands.Count} clareiras");
                exhibitIndex = 0;
                shots.Clear();
                shotIndex = 0;
                return;
            }
            if (exhibitIndex < exhibits.Count)
            {
                if (exhibitIndex < stands.Count)
                {
                    PoiExhibit exhibit = exhibits[exhibitIndex];
                    Vector3 stand = stands[exhibitIndex];
                    PoiRecord record = Game.pois.BuildExtra(exhibit.name, stand, 4242 + exhibitIndex * 31, exhibit.build);
                    QueueExhibit(exhibit, stand, record, exhibitIndex);
                }
                exhibitIndex++;
                return;
            }
            if (pilot.Once("showDock")) pilot.Note("pier: " + Dock());
            if (pilot.Once("showCheck"))
            {
                List<PoiIssue> issues = PoiValidator.Run(Game.pois, Game.terrain);
                File.WriteAllText(Path.Combine(pilot.shotFolder, "kitcheck.txt"), PoiValidator.Report(issues, 400));
                pilot.Note(PoiValidator.Summary(issues));
            }
            if (shotIndex < shots.Count)
            {
                ShotRequest shot = shots[shotIndex++];
                pilot.DroneShot(shot.name, shot.position, shot.target, shot.fov, 1200f);
                return;
            }
            pilot.Leave();
        }

        static int CheckLines()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, "-checkLines");
            return at >= 0 && at + 1 < args.Length && int.TryParse(args[at + 1], out int lines) ? lines : 40;
        }

        static void RunTour(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 1.5f) return;
            if (pilot.Once("tourSetup"))
            {
                player.vitals.godMode = true;
                shots.Clear();
                shotIndex = 0;
                IReadOnlyList<PoiRecord> records = Game.pois.buildRecords;
                string[] args = System.Environment.GetCommandLineArgs();
                int only = System.Array.IndexOf(args, "-tourOnly");
                string filter = only >= 0 && only + 1 < args.Length ? "," + args[only + 1] + "," : string.Empty;
                for (int i = 0; i < records.Count; i++)
                {
                    if (filter.Length > 0 && !filter.Contains("," + records[i].kind + ",")) continue;
                    QueuePoi(records[i], i);
                }
                pilot.Note($"tour: {shots.Count} fotos");
                List<PoiIssue> issues = PoiValidator.Run(Game.pois, Game.terrain);
                File.WriteAllText(Path.Combine(pilot.shotFolder, "poicheck.txt"), PoiValidator.Report(issues, 400));
                pilot.Note(PoiValidator.Summary(issues));
                return;
            }
            if (shotIndex < shots.Count)
            {
                ShotRequest shot = shots[shotIndex++];
                pilot.DroneShot(shot.name, shot.position, shot.target, shot.fov, 1200f);
                return;
            }
            pilot.Leave();
        }

        static string Dock()
        {
            TerrainGenerator terrain = Game.terrain;
            float sea = terrain.seaLevel;
            for (int ray = 0; ray < 36; ray++)
            {
                float angle = (ray * 10f + 5f) * Mathf.Deg2Rad;
                var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                float waterline = -1f;
                for (float distance = terrain.islandRadius * 0.5f; distance < terrain.boundaryRadius; distance += 0.5f)
                {
                    Vector3 point = direction * distance;
                    if (terrain.GetHeight(point.x, point.z) >= sea - 0.05f) continue;
                    waterline = distance;
                    break;
                }
                if (waterline < 0f) continue;
                float shore = -1f;
                for (float back = 1f; back < 25f; back += 0.5f)
                {
                    Vector3 point = direction * (waterline - back);
                    if (terrain.GetHeight(point.x, point.z) < sea + 0.35f) continue;
                    shore = waterline - back;
                    break;
                }
                if (shore < 0f) continue;
                Vector3 far = direction * (waterline + 12f);
                if (terrain.GetHeight(far.x, far.z) > sea - 0.1f) continue;
                Vector3 side = Vector3.Cross(Vector3.up, direction);
                Vector3 beside = direction * (shore - 3f) + side * 4f;
                if (terrain.GetHeight(beside.x, beside.z) < sea + 0.3f) continue;
                float length = Mathf.Clamp(waterline - shore + 10f, 10f, 18f);
                float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
                Vector3 start = direction * shore;
                var stand = new Vector3(start.x, terrain.GetHeight(start.x, start.z), start.z);
                var exhibit = new PoiExhibit { name = "pier", radius = 14f, build = b =>
                {
                    PoiStructures.Dock(b, Vector3.zero, yaw, length, 2.4f);
                    Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
                    PoiVehicles.Boat(b, turn * new Vector3(2.7f, 0f, length - 3.5f), yaw + 8f, Swatch.ClothBlue, true);
                    PoiStructures.FishRack(b, turn * new Vector3(-4.5f, 0f, -3.0f), yaw + 90f);
                    PoiFurniture.NetPile(b, PoiProps.Settle(b, turn * new Vector3(3.4f, 0f, -2.4f)));
                    PoiVehicles.Boat(b, turn * new Vector3(4.6f, 0f, -0.6f), yaw + 100f, Swatch.ClothRed, false);
                    PoiProps.Barrels(b, turn * new Vector3(-2.6f, 0f, -1.6f), 2);
                } };
                PoiRecord record = Game.pois.BuildExtra(exhibit.name, stand, 777, exhibit.build);
                QueueExhibit(exhibit, stand + direction * (length * 0.5f), record, 90);
                return stand.ToString("F0") + " comprimento " + length.ToString("F1");
            }
            return "sem costa";
        }

        static void Stands(TerrainGenerator terrain, int count)
        {
            IReadOnlyList<Vector2> sites = terrain.buildingSites;
            for (int i = 0; i < sites.Count && stands.Count < count; i++)
            {
                Vector2 site = sites[i];
                stands.Add(new Vector3(site.x, terrain.GetHeight(site.x, site.y), site.y));
            }
        }

        static void QueueExhibit(PoiExhibit exhibit, Vector3 stand, PoiRecord record, int index)
        {
            string label = $"k{index:00}_{exhibit.name}";
            float reach = exhibit.radius;
            Vector3 away = new Vector3(0.62f, 0f, 0.78f).normalized;
            shots.Add(new ShotRequest { name = label + "_a", position = stand + away * reach * 1.25f + Vector3.up * reach * 0.85f, target = stand + Vector3.up * 1.2f, fov = 55f });
            Vector3 low = stand + new Vector3(-0.35f, 0f, 0.94f) * (reach * 0.95f + 3f);
            low.y = Game.terrain.GetHeight(low.x, low.z) + 1.7f;
            shots.Add(new ShotRequest { name = label + "_b", position = low, target = stand + Vector3.up * 1.8f, fov = 65f });
            Vector3 back = stand + new Vector3(0.7f, 0f, -0.7f) * (reach * 0.9f + 3f);
            back.y = Game.terrain.GetHeight(back.x, back.z) + 2.2f;
            shots.Add(new ShotRequest { name = label + "_c", position = back, target = stand + Vector3.up * 1.6f, fov = 65f });
            if (record != null) Interiors(record, label, 3);
        }

        static void QueuePoi(PoiRecord record, int index)
        {
            if (record.poiIndex < 0 || record.poiIndex >= Game.pois.pois.Count) return;
            PoiInfo poi = Game.pois.pois[record.poiIndex];
            string label = $"p{index:00}_{Slug(poi.name)}";
            Vector3 center = poi.position;
            center.y = Game.terrain.GetHeight(center.x, center.z);
            Vector3 away = new Vector3(center.x, 0f, center.z);
            if (away.sqrMagnitude < 1f) away = Vector3.back;
            away = Quaternion.Euler(0f, 35f, 0f) * away.normalized;
            float reach = Mathf.Max(16f, poi.radius);
            shots.Add(new ShotRequest { name = label + "_a", position = center + away * reach * 1.1f + Vector3.up * reach * 0.8f, target = center, fov = 55f });
            Vector3 ground = center + away * (reach * 0.8f);
            ground.y = Game.terrain.GetHeight(ground.x, ground.z) + 1.7f;
            shots.Add(new ShotRequest { name = label + "_b", position = ground, target = center + Vector3.up * 2f, fov = 70f });
            if (poi.kind == PoiKind.Town || poi.kind == PoiKind.Village) Streets(poi, label);
            Interiors(record, label, poi.kind == PoiKind.Town ? 4 : 2);
        }

        static void Streets(PoiInfo poi, string label)
        {
            PoiSite site = null;
            IReadOnlyList<PoiSite> sites = Game.pois.siteList;
            for (int i = 0; i < sites.Count; i++)
            {
                if (sites[i].info.index == poi.index) site = sites[i];
            }
            if (site == null) return;
            Quaternion turn = Quaternion.Euler(0f, site.yaw, 0f);
            Vector3 center = poi.position;
            float reach = poi.radius;
            shots.Add(new ShotRequest { name = label + "_c", position = center + turn * new Vector3(-reach * 0.9f, reach * 0.55f, -reach * 0.9f), target = center, fov = 55f });
            shots.Add(new ShotRequest { name = label + "_d", position = center + turn * new Vector3(reach * 0.9f, reach * 0.55f, reach * 0.9f), target = center, fov = 55f });
            Vector3[] eyes = { new Vector3(1.2f, 1.7f, -reach + 8f), new Vector3(-1.5f, 1.7f, reach - 10f), new Vector3(-12f, 2f, -9f), new Vector3(-40f, 1.8f, 30f) };
            Vector3[] looks = { new Vector3(0f, 2f, 0f), new Vector3(0f, 2f, 0f), new Vector3(-30f, 3f, 6f), new Vector3(30f, 2f, 36f) };
            int count = poi.kind == PoiKind.Town ? 4 : 2;
            for (int i = 0; i < count; i++)
            {
                Vector3 eye = center + turn * eyes[i];
                eye.y = Game.terrain.GetHeight(eye.x, eye.z) + eyes[i].y;
                Vector3 look = center + turn * looks[i];
                shots.Add(new ShotRequest { name = $"{label}_s{i}", position = eye, target = look, fov = 72f });
            }
        }

        static void Interiors(PoiRecord record, string label, int limit)
        {
            int taken = 0;
            for (int o = 0; o < record.openings.Count && taken < limit; o++)
            {
                PoiOpeningRecord opening = record.openings[o];
                if (opening.kind != OpeningKind.Door) continue;
                bool hasRoom = false;
                Vector3 target = Vector3.zero;
                float best = 0.2f;
                for (int r = 0; r < record.rooms.Count; r++)
                {
                    if (!record.Joined(record.rooms[r].group, opening.group)) continue;
                    Vector3 delta = record.rooms[r].center - opening.center;
                    delta.y = 0f;
                    float inward = Vector3.Dot(delta, -opening.outward);
                    if (inward < best || delta.magnitude > 14f) continue;
                    best = inward;
                    hasRoom = true;
                    target = record.rooms[r].center;
                }
                if (!hasRoom) continue;
                Vector3 eye = opening.center - opening.outward * (opening.thickness * 0.5f + 0.35f) + Vector3.up * 1.6f;
                Vector3 look = target + Vector3.up * 0.9f - opening.outward * 1.2f;
                shots.Add(new ShotRequest { name = $"{label}_i{taken}", position = eye, target = look, fov = 84f });
                Vector3 corner = target + Vector3.Cross(Vector3.up, opening.outward) * 0.6f - opening.outward * 0.4f + Vector3.up * 1.7f;
                shots.Add(new ShotRequest { name = $"{label}_j{taken}", position = corner, target = opening.center + Vector3.up * 1.0f, fov = 84f });
                taken++;
            }
        }

        static string Slug(string text)
        {
            if (string.IsNullOrEmpty(text)) return "poi";
            var builder = new StringBuilder();
            foreach (char c in text.ToLowerInvariant())
            {
                if (c >= 'a' && c <= 'z' || c >= '0' && c <= '9') builder.Append(c);
                else if (c == ' ' && builder.Length > 0 && builder[builder.Length - 1] != '_') builder.Append('_');
            }
            return builder.Length > 0 ? builder.ToString() : "poi";
        }

        static List<int> Numbers(string[] args, string key)
        {
            var result = new List<int>();
            int index = System.Array.IndexOf(args, key);
            if (index < 0 || index + 1 >= args.Length) return result;
            string[] parts = args[index + 1].Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                if (int.TryParse(parts[i], out int value)) result.Add(value);
            }
            return result;
        }
    }
}
