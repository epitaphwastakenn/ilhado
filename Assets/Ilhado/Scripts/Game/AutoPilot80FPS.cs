using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Profiling;
using Unity.Profiling.LowLevel;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public static class AutoPilot80FPS
    {
        struct Stop
        {
            public string name;
            public Vector3 point;
            public float yaw;
            public float pitch;
            public bool shelf;
        }

        sealed class Pack
        {
            public readonly List<Renderer> all = new List<Renderer>();
            public int seen;
            public int casters;
            public long triangles;
        }

        static readonly string[] counterNames = { "Draw Calls Count", "SetPass Calls Count", "Triangles Count", "Shadow Casters Count", "CPU Main Thread Frame Time", "GPU Frame Time" };
        static readonly string[] counterLabels = { "desenhos", "trocas", "tri", "sombras", "principal", "placa" };

        static AutoPilot pilot;
        static PlayerAgent player;

        internal static void Register()
        {
            AutoPilot.RegisterMode("fps80", (current, agent, t) =>
            {
                if (t < 3f || !current.Once("fps80")) return;
                pilot = current;
                player = agent;
                pilot.Once("timeout");
                current.StartCoroutine(Run());
            });
        }

        static bool Has(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        static void Tell(string text)
        {
            pilot.Note(text);
            File.AppendAllText(Path.Combine(pilot.shotFolder, "fps.txt"), System.DateTime.Now.ToString("HH:mm:ss") + " " + text + "\n");
        }

        static float Toward(Vector3 from, Vector3 to) => Mathf.Atan2(to.x - from.x, to.z - from.z) * Mathf.Rad2Deg;

        static Vector3 On(float angle, float reach, float up)
        {
            Vector2 point = Game.terrain.shape.PlanToWorld(angle, reach);
            return new Vector3(point.x, Mathf.Max(Game.terrain.GetHeight(point.x, point.y), Game.terrain.seaLevel) + up, point.y);
        }

        static Vector3 Heart(string id) => Game.terrain.shape.TryCavernSite(id, out CavernSite site) ? new Vector3(site.center.x, site.level, site.center.y) : Vector3.zero;

        static void Inside(List<Stop> stops, string id, string name)
        {
            if (!AbismoPlaces.TryStand(id, out AbismoStand stand)) return;
            foreach (AbismoSet.Area area in stand.set.areas.Where(one => !one.open).OrderByDescending(one => one.size.x * one.size.z).Take(1))
            {
                Vector3 point = stand.World(area.position + Quaternion.Euler(0f, area.yaw, 0f) * new Vector3(0f, 0.3f, area.size.z * -0.3f));
                stops.Add(new Stop { name = name + " " + area.name, point = point, yaw = stand.yaw + area.yaw });
            }
        }

        static List<Stop> Stops()
        {
            var stops = new List<Stop>();
            if (Game.terrain.shape.cavernSites.Count == 0)
            {
                stops.Add(new Stop { name = "campo", point = AutoPilot71FOGO.Field(out float _) + Vector3.up * 0.3f });
                PoiInfo town = Game.pois.pois.Where(one => one.kind == PoiKind.Town).OrderByDescending(one => one.radius).First();
                Vector3 street = town.position + Vector3.forward * town.radius * 0.3f;
                street.y = Game.terrain.SurfaceHeight(street.x, street.z) + 0.3f;
                stops.Add(new Stop { name = "cidade", point = street, yaw = 180f });
                return stops;
            }
            void Add(string name, Vector3 point, Vector3 look, bool shelf, float pitch = 2f) => stops.Add(new Stop { name = name, point = point, yaw = Toward(point, look), pitch = pitch, shelf = shelf });
            Add("inicio", player.transform.position, Vector3.zero, false);
            Add("lago", On(200f, 214f, 0.4f), Vector3.zero, false);
            Add("bosque", On(268f, 300f, 0.4f), Vector3.zero, false);
            Add("cidadela fora", On(343f, 300f, 58f), Heart("cidadela"), true, 8f);
            Inside(stops, "cidadela", "cidadela dentro");
            Vector3 village = Heart("vila");
            Vector3 lane = village;
            for (int k = 0; k < 60; k++)
            {
                lane = village + Quaternion.Euler(0f, k * 47f, 0f) * Vector3.forward * (6f + k * 0.5f);
                lane.y = Game.terrain.SurfaceHeight(lane.x, lane.z) + 0.3f;
                if (!Physics.CheckSphere(lane + Vector3.up * 2.4f, 1.9f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore) && !Physics.Raycast(lane + Vector3.up * 2f, Vector3.up, 30f, Layers.worldMask)) break;
            }
            Add("vila", lane, village, false);
            Inside(stops, "afundado", "afundado dentro");
            Add("nadir fora", On(150f, 285f, 32f), Heart("nadir"), true, 6f);
            DeadzoneSet set = Deadzone.set;
            if (set != null) foreach (DeadzoneSet.Area area in set.areas.Where(one => !one.open).OrderByDescending(one => one.size.x * one.size.z).Take(1)) stops.Add(new Stop { name = "nadir dentro " + area.name, point = Deadzone.World(area.position + Quaternion.Euler(0f, area.yaw, 0f) * new Vector3(area.size.x * 0.3f, 0.3f, area.size.z * 0.3f)), yaw = 200f });
            Add("vista sul", On(180f, 330f, 148f), Heart("cidadela"), true, 14f);
            return stops;
        }

        static IEnumerator Stand(Stop stop)
        {
            if (stop.shelf)
            {
                var shelf = new GameObject("Prateleira") { layer = Layers.world };
                shelf.transform.position = stop.point - Vector3.up * 0.5f;
                shelf.AddComponent<BoxCollider>().size = new Vector3(4f, 0.6f, 4f);
                Physics.SyncTransforms();
            }
            player.motor.Teleport(stop.point, stop.yaw);
            player.motor.Face(stop.yaw, stop.pitch);
            yield return Wait(3f);
        }

        static IEnumerator Read(int frames, double[] sums)
        {
            var recorders = new ProfilerRecorder[counterNames.Length];
            for (int i = 0; i < recorders.Length; i++) recorders[i] = ProfilerRecorder.StartNew(ProfilerCategory.Render, counterNames[i]);
            for (int i = 0; i < sums.Length; i++) sums[i] = 0d;
            for (int f = 0; f < 3; f++) yield return null;
            for (int f = 0; f < frames; f++)
            {
                yield return null;
                for (int i = 0; i < recorders.Length; i++) if (recorders[i].Valid) sums[i] += recorders[i].LastValue / (double)frames;
            }
            for (int i = 0; i < recorders.Length; i++) recorders[i].Dispose();
        }

        static IEnumerator Run()
        {
            player.vitals.godMode = true;
            AutoPilot71FOGO.Adopt(pilot, player);
            AutoPilot71MASCARA.Clock(false, 0.4f);
            GraphicsOptions.sync.Set(0);
            Game.pixels.SetPreset(Game.pixels.presetLabels.Length - 1);
            yield return Wait(2f);
            Tell($"tela {Screen.width}x{Screen.height} qualidade {GraphicsOptions.current} mapa {Game.terrain.biome} gerado {Game.terrain.lastGenerationMilliseconds} ms");
            if (Has("-pecas")) Pieces();
            Tell("MUNDO " + AutoPilot80ALICERCERede.World());
            if (Has("-picos"))
            {
                yield return Peaks();
                Tell("FIM");
                pilot.Leave();
                yield break;
            }
            List<Stop> stops = Stops();
            string only = Option("-lugares", string.Empty);
            if (only.Length > 0) stops = stops.Where(one => only.Split(',').Any(name => one.name.StartsWith(name))).ToList();
            foreach (string hour in Option("-horas", "dia").Split(','))
            {
                AutoPilot71MASCARA.Clock(hour == "noite", 0.4f);
                yield return Wait(1f);
                foreach (Stop stop in stops)
                {
                    yield return Stand(stop);
                    if (Has("-fotos"))
                    {
                        pilot.Shot(hour + "_" + stop.name.Replace(' ', '_'));
                        yield return Wait(0.4f);
                        player.motor.Face(stop.yaw + 130f, stop.pitch);
                        yield return Wait(0.8f);
                        pilot.Shot(hour + "_" + stop.name.Replace(' ', '_') + "_costas");
                        yield return Wait(0.4f);
                        player.motor.Face(stop.yaw, stop.pitch);
                        yield return Wait(0.6f);
                    }
                    if (Has("-censo")) yield return Census(hour + " " + stop.name);
                    if (Has("-marcas")) yield return AutoPilot72FPS.MarksAt(pilot, player, stop.name, stop.point);
                    if (Has("-tempo")) yield return Spin(hour + " " + stop.name, stop);
                    if (Has("-corta")) yield return Cut(hour + " " + stop.name, stop);
                }
            }
            Tell("FIM");
            pilot.Leave();
        }

        static List<Vector3> Tour()
        {
            var left = new List<Vector3>();
            foreach (DeadzoneSet.Area area in Deadzone.set.areas) if (!area.open) left.Add(Deadzone.World(area.position + Vector3.up * 0.3f));
            var tour = new List<Vector3>();
            Vector3 at = left[0];
            while (left.Count > 0)
            {
                int best = 0;
                for (int i = 1; i < left.Count; i++) if ((left[i] - at).sqrMagnitude < (left[best] - at).sqrMagnitude) best = i;
                at = left[best];
                left.RemoveAt(best);
                tour.Add(at);
            }
            return tour;
        }

        static IEnumerator Peaks()
        {
            const float limit = 35f;
            bool explain = Has("-explica");
            EnemyNav.fewSplit = int.Parse(Option("-partes", EnemyNav.fewSplit.ToString()));
            Game.enemies.nav.Clear();
            float length = float.Parse(Option("-volta", "60"), System.Globalization.CultureInfo.InvariantCulture);
            List<Vector3> tour = Tour();
            player.motor.Teleport(tour[0], 0f);
            float placed = Time.realtimeSinceStartup;
            float near = -1f;
            float all = -1f;
            while (Time.realtimeSinceStartup - placed < 12f)
            {
                yield return null;
                float passed = Time.realtimeSinceStartup - placed;
                if (near < 0f && Game.enemies.nav.Ready(tour[0], 0)) near = passed;
                if (all < 0f && passed > 1f && Game.enemies.nav.idle) all = passed;
            }
            Tell($"CHEGADA caminho perto em {near:0.0}s | todos em {all:0.0}s");
            var timed = new List<ProfilerRecorderHandle>();
            if (explain) ProfilerRecorderHandle.GetAvailable(timed);
            timed = timed.Where(one => ProfilerRecorderHandle.GetDescription(one).UnitType == ProfilerMarkerDataUnit.TimeNanoseconds).ToList();
            string[] names = timed.Select(one => ProfilerRecorderHandle.GetDescription(one).Name).ToArray();
            ProfilerRecorderOptions options = ProfilerRecorderOptions.SumAllSamplesInFrame | ProfilerRecorderOptions.WrapAroundWhenCapacityReached | ProfilerRecorderOptions.StartImmediately | ProfilerRecorderOptions.CollectOnlyOnCurrentThread;
            ProfilerRecorder[] recorders = timed.Select(one => new ProfilerRecorder(one, 1, options)).ToArray();
            List<ProfilerRecorderHandle> roads = timed.Where(one => ProfilerRecorderHandle.GetDescription(one).Name.Contains("Nav")).ToList();
            ProfilerRecorder[] everywhere = roads.Select(one => new ProfilerRecorder(one, 1, ProfilerRecorderOptions.SumAllSamplesInFrame | ProfilerRecorderOptions.WrapAroundWhenCapacityReached | ProfilerRecorderOptions.StartImmediately)).ToArray();
            int building = 0;
            int buildingPeaks = 0;
            bool busy = false;
            int works = 0;
            ProfilerRecorder waste = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            yield return Wait(1f);
            var times = new List<float>(16384);
            var worst = new List<string>();
            Vector3 at = tour[0];
            int next = 1;
            float rest = 1f;
            float yaw = 0f;
            int collections = System.GC.CollectionCount(0);
            int crowd = Game.enemies.active.Count;
            float began = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - began < length && next < tour.Count)
            {
                yield return null;
                float dt = Time.unscaledDeltaTime;
                float ms = dt * 1000f;
                times.Add(ms);
                if (busy) building++;
                if (ms > limit)
                {
                    if (busy) buildingPeaks++;
                    string line = $"PICO {Time.realtimeSinceStartup - began:0.0}s | {ms:0} ms | parada {next} de {tour.Count} | bichos {crowd} para {Game.enemies.active.Count} | coletas {System.GC.CollectionCount(0) - collections} | lixo {waste.LastValue / 1024} kB | obra {(busy ? "sim" : "nao")} {Game.enemies.nav.jobSeconds * 1000f:0} | prontas {Game.enemies.nav.builds - works}";
                    if (explain) line += " | " + string.Join(" ; ", Enumerable.Range(0, everywhere.Length).Where(i => everywhere[i].Valid && everywhere[i].Count > 0 && everywhere[i].GetSample(0).Value > 1000000).Select(i => $"{ProfilerRecorderHandle.GetDescription(roads[i]).Name} {everywhere[i].GetSample(0).Value / 1e6:0.0}"));
                    if (explain) line += " | " + string.Join(" ; ", Enumerable.Range(0, recorders.Length).Where(i => recorders[i].Valid && recorders[i].Count > 0).Select(i => (i, value: recorders[i].GetSample(0))).OrderByDescending(one => one.value.Value).Take(34).Select(one => $"{names[one.i]} {one.value.Value / 1e6:0.0}x{one.value.Count}"));
                    worst.Add(line);
                }
                collections = System.GC.CollectionCount(0);
                crowd = Game.enemies.active.Count;
                busy = Game.enemies.nav.jobSeconds > 0f;
                works = Game.enemies.nav.builds;
                yaw += 60f * dt;
                rest -= dt;
                if (rest <= 0f)
                {
                    at = Vector3.MoveTowards(at, tour[next], 7f * Mathf.Min(dt, 0.1f));
                    player.motor.Teleport(at, yaw);
                    if ((at - tour[next]).sqrMagnitude < 0.01f)
                    {
                        next++;
                        rest = 1f;
                    }
                }
                player.motor.Face(yaw, 2f);
            }
            foreach (ProfilerRecorder one in recorders) one.Dispose();
            foreach (ProfilerRecorder one in everywhere) one.Dispose();
            waste.Dispose();
            int count = times.Count;
            times.Sort();
            EnemyNav nav = Game.enemies.nav;
            Tell($"VOLTA quadros {count} | paradas {next} de {tour.Count} | mediana {times[count / 2]:0.0} | p99 {times[count * 99 / 100]:0.0} | p999 {times[count * 999 / 1000]:0.0} | pior {times[count - 1]:0} | acima de 35 {times.Count(one => one > 35f)} | de 50 {times.Count(one => one > 50f)} | de 90 {times.Count(one => one > 90f)} | piores {string.Join(" ", times.Skip(Mathf.Max(0, count - 8)).Select(one => one.ToString("0")))}");
            Tell($"CAMINHO coleta {nav.worstCollect:0.0} | partida {nav.worstStart:0.0} | junta {nav.worstMerge:0.0} | rota {nav.worstQuery:0.0} | obras {nav.builds} | lentos {nav.slowSteps} | obra mais longa {nav.worstBuild * 1000f:0} ms | quadros com obra {building} de {count} | picos com obra {buildingPeaks} de {worst.Count}");
            foreach (string line in worst.Take(60)) Tell(line);
            yield return Roads(tour);
        }

        static IEnumerator Roads(List<Vector3> tour)
        {
            foreach (Vector3 point in tour.Take(4))
            {
                player.motor.Teleport(point, 0f);
                yield return Wait(1f);
                float began = Time.realtimeSinceStartup;
                while (!Game.enemies.nav.idle && Time.realtimeSinceStartup - began < 25f) yield return null;
                float took = Time.realtimeSinceStartup - began;
                for (int size = 0; size < 3; size++)
                {
                    int hits = 0;
                    int whole = 0;
                    double heights = 0d;
                    double lengths = 0d;
                    var corners = new Vector3[64];
                    for (int x = -20; x <= 20; x += 2)
                    {
                        for (int z = -20; z <= 20; z += 2)
                        {
                            if (!Game.enemies.nav.Sample(point + new Vector3(x, 0f, z), 1.2f, size, out Vector3 spot)) continue;
                            hits++;
                            heights += spot.y;
                            if (x % 10 != 0 || z % 10 != 0) continue;
                            yield return null;
                            if (Game.enemies.nav.FindRoute(point, spot, size, corners, out int count) != NavRoute.Complete) continue;
                            whole++;
                            for (int i = 1; i < count; i++) lengths += Vector3.Distance(corners[i - 1], corners[i]);
                        }
                    }
                    Tell($"MALHA corpo {size} | pronta em {took:0.0}s | pontos {hits} | altura {heights:0.0} | rotas {whole} | metros {lengths:0.0}");
                }
            }
        }

        static void Pieces()
        {
            foreach (var group in AbismoPlaces.stands.GroupBy(one => one.set.name))
            {
                AbismoSet set = group.First().set;
                foreach (var layer in set.skins.Where(one => one.renderer != null).GroupBy(one => (one.layer, one.renderer.sharedMaterial.name)))
                {
                    Mesh[] meshes = layer.Select(one => one.renderer.GetComponent<MeshFilter>().sharedMesh).ToArray();
                    Tell($"PECA {group.Key} x{group.Count()} | camada {layer.Key.layer} {layer.Key.name} | {meshes.Length} blocos | {meshes.Sum(one => (long)one.GetIndexCount(0) / 3)} tri | niveis {meshes.Min(one => one.lodCount)} a {meshes.Max(one => one.lodCount)} | legivel {meshes.Count(one => one.isReadable)}");
                }
            }
        }

        static IEnumerator Spin(string label, Stop stop)
        {
            const float seconds = 3f;
            var times = new List<float>(4096);
            var recorders = new ProfilerRecorder[counterNames.Length];
            var sums = new double[counterNames.Length];
            for (int i = 0; i < recorders.Length; i++) recorders[i] = ProfilerRecorder.StartNew(ProfilerCategory.Render, counterNames[i]);
            float yaw = stop.yaw;
            for (float until = Time.realtimeSinceStartup + seconds; Time.realtimeSinceStartup < until;)
            {
                yaw += 360f / seconds * Time.unscaledDeltaTime;
                player.motor.Face(yaw, stop.pitch);
                yield return null;
                times.Add(Time.unscaledDeltaTime * 1000f);
                for (int i = 0; i < recorders.Length; i++) if (recorders[i].Valid) sums[i] += recorders[i].LastValue;
            }
            int count = times.Count;
            times.Sort();
            string line = $"TEMPO {label} | quadros {count} | mediana {times[count / 2]:0.00} | rapido {times[count / 10]:0.00} | p99 {times[count * 99 / 100]:0.0} | pior {times[count - 1]:0.0}";
            for (int i = 0; i < recorders.Length; i++)
            {
                line += $" | {counterLabels[i]} " + (i < 4 ? (sums[i] / count).ToString("0") : (sums[i] / count / 1e6).ToString("0.00"));
                recorders[i].Dispose();
            }
            Tell(line);
        }

        static IEnumerator Cut(string label, Stop stop)
        {
            Renderer[] woven = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include).Where(one => one.sharedMaterial != null && one.sharedMaterial.shader.name == "Ilhado/AbismoMatter").ToArray();
            Material plain = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include).Where(one => one.sharedMaterial != null && one.sharedMaterial.name.StartsWith("PaletteLit")).Select(one => one.sharedMaterial).FirstOrDefault();
            Material matter = woven.Length > 0 ? woven[0].sharedMaterial : null;
            AbismoWaters[] waters = Object.FindObjectsByType<AbismoWaters>(FindObjectsInactive.Include);
            Tell($"CORTE {label} | {woven.Length} malhas com materia | liso {(plain != null ? plain.name : "nada")} | {waters.Length} aguas");
            var times = new List<float>[] { new List<float>(), new List<float>(), new List<float>() };
            float yaw = stop.yaw;
            for (int round = 0; round < 18; round++)
            {
                int mode = round % 3;
                if (plain != null) foreach (Renderer one in woven) one.sharedMaterial = mode == 1 ? plain : matter;
                WaterTouch.muted = mode == 2;
                foreach (AbismoWaters water in waters) water.gameObject.SetActive(mode != 2);
                yield return Wait(0.4f);
                for (float time = 0f; time < 1.5f; time += Time.unscaledDeltaTime)
                {
                    yaw += 240f * Time.unscaledDeltaTime;
                    player.motor.Face(yaw, stop.pitch);
                    yield return null;
                    times[mode].Add(Time.unscaledDeltaTime * 1000f);
                }
            }
            foreach (List<float> one in times) one.Sort();
            Tell($"CUSTO {label} | normal {times[0][times[0].Count / 2]:0.00} | sem materia {times[1][times[1].Count / 2]:0.00} | sem agua {times[2][times[2].Count / 2]:0.00} | rapidos {times[0][times[0].Count / 10]:0.00} {times[1][times[1].Count / 10]:0.00} {times[2][times[2].Count / 10]:0.00}");
        }

        static string Trim(string name) => name.Split('(')[0].TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9', ' ', '_');

        static string KeyOf(Renderer one)
        {
            if (one is ParticleSystemRenderer) return "particulas " + Trim(one.name);
            Transform parent = one.transform.parent;
            Transform above = parent != null ? parent.parent : null;
            return Trim(one.transform.root.name) + " > " + (above != null ? Trim(above.name) + " > " : string.Empty) + (parent != null ? Trim(parent.name) + " > " : string.Empty) + Trim(one.name);
        }

        static void Summary(string label, string title, System.Func<Renderer, string> key)
        {
            foreach (var group in Object.FindObjectsByType<Renderer>().Where(one => one.enabled && one.isVisible).GroupBy(key).OrderByDescending(one => one.Count()).Take(34)) Tell($"{title} {label} | {group.Count()} | projetam {group.Count(one => one.shadowCastingMode != ShadowCastingMode.Off)} | {group.Key}");
        }

        static string Branch(Transform one)
        {
            var names = new List<string>();
            for (Transform at = one.parent; at != null; at = at.parent) names.Add(Trim(at.name));
            names.Reverse();
            return string.Join(" > ", names.Take(3));
        }

        static IEnumerator Census(string label)
        {
            Time.timeScale = 0f;
            yield return Wait(0.3f);
            var whole = new double[counterNames.Length];
            yield return Read(8, whole);
            var packs = new Dictionary<string, Pack>();
            int seen = 0;
            int casters = 0;
            foreach (Renderer one in Object.FindObjectsByType<Renderer>())
            {
                if (!one.enabled || !one.gameObject.activeInHierarchy) continue;
                string key = KeyOf(one);
                if (!packs.TryGetValue(key, out Pack pack)) packs[key] = pack = new Pack();
                pack.all.Add(one);
                if (!one.isVisible) continue;
                seen++;
                pack.seen++;
                if (one.shadowCastingMode != ShadowCastingMode.Off)
                {
                    casters++;
                    pack.casters++;
                }
                Mesh mesh = one is SkinnedMeshRenderer skin ? skin.sharedMesh : one.TryGetComponent(out MeshFilter filter) ? filter.sharedMesh : null;
                for (int i = 0; mesh != null && i < mesh.subMeshCount; i++) pack.triangles += (long)mesh.GetIndexCount(i) / 3;
            }
            int lamps = 0;
            int shaded = 0;
            foreach (Light lamp in Object.FindObjectsByType<Light>())
            {
                if (!lamp.isActiveAndEnabled) continue;
                lamps++;
                if (lamp.shadows != LightShadows.None) shaded++;
            }
            Tell($"LUGAR {label} | vistos {seen} | projetam {casters} | desenhos {whole[0]:0} | trocas {whole[1]:0} | tri {whole[2] / 1000d:0} mil | sombras {whole[3]:0} | luzes {lamps} com sombra {shaded} | alcance {player.cameraRig.worldCamera.farClipPlane:0} | bichos {Object.FindObjectsByType<Enemy>().Length}");
            if (Has("-soma"))
            {
                Summary(label, "NOME", one => Trim(one.name));
                Summary(label, "RAMO", one => Branch(one.transform));
                Summary(label, "TINTA", one => one.sharedMaterial != null ? one.sharedMaterial.name : "nada");
                Time.timeScale = 1f;
                yield break;
            }
            var without = new double[counterNames.Length];
            List<KeyValuePair<string, Pack>> chosen = packs.Where(one => one.Value.seen > 0).OrderByDescending(one => one.Value.seen).Take(16).Union(packs.Where(one => one.Value.seen > 0).OrderByDescending(one => one.Value.triangles).Take(10)).ToList();
            foreach (KeyValuePair<string, Pack> pair in chosen)
            {
                foreach (Renderer one in pair.Value.all) if (one != null) one.forceRenderingOff = true;
                yield return Read(3, without);
                foreach (Renderer one in pair.Value.all) if (one != null) one.forceRenderingOff = false;
                Tell($"PESO {label} | {pair.Key} | vistos {pair.Value.seen} de {pair.Value.all.Count} | projetam {pair.Value.casters} | malha {pair.Value.triangles / 1000} mil | custa desenhos {whole[0] - without[0]:0} tri {(whole[2] - without[2]) / 1000d:0} mil sombras {whole[3] - without[3]:0}");
            }
            Time.timeScale = 1f;
        }
    }
}
