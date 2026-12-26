using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Profiling;
using Unity.Profiling.LowLevel;
using Unity.Profiling.LowLevel.Unsafe;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot72FPS
    {
        struct Stop
        {
            public string name;
            public Vector3 point;
            public bool held;
        }

        static readonly string[] counterNames = { "Draw Calls Count", "SetPass Calls Count", "Triangles Count", "Shadow Casters Count", "CPU Main Thread Frame Time", "CPU Render Thread Frame Time", "GPU Frame Time" };
        static readonly string[] counterLabels = { "desenhos", "trocas", "tri", "sombras", "principal", "desenho", "placa" };
        static readonly List<float> times = new List<float>(8192);
        static AutoPilot pilot;
        static PlayerAgent player;
        static bool running;

        internal static void Register()
        {
            running = false;
            AutoPilot.RegisterMode("base72", (current, agent, t) =>
            {
                if (t < 3f || running) return;
                running = true;
                pilot = current;
                player = agent;
                pilot.Once("timeout");
                current.StartCoroutine(Fortress());
            });
            AutoPilot.RegisterMode("salva72", (current, agent, t) =>
            {
                if (t < 3f || running) return;
                running = true;
                pilot = current;
                player = agent;
                pilot.Once("timeout");
                current.StartCoroutine(Saves());
            });
            AutoPilot.RegisterMode("fps72", (current, agent, t) =>
            {
                if (t < 3f || running) return;
                running = true;
                pilot = current;
                player = agent;
                pilot.Once("timeout");
                current.StartCoroutine(Run());
            });
        }

        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        static extern System.IntPtr GetCurrentThread();

        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        static extern bool QueryThreadCycleTime(System.IntPtr thread, out ulong cycles);

        static ulong Cycles() => QueryThreadCycleTime(GetCurrentThread(), out ulong cycles) ? cycles : 0;

        static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        static bool Has(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static void Tell(string text)
        {
            pilot.Note(text);
            File.AppendAllText(Path.Combine(pilot.shotFolder, "fps.txt"), System.DateTime.Now.ToString("HH:mm:ss.fff") + " " + text + "\n");
        }

        static IEnumerator Sample(string label, Stop stop, float settle, float seconds)
        {
            float yaw = 0f;
            for (float until = Time.realtimeSinceStartup + settle; Time.realtimeSinceStartup < until;)
            {
                Turn(stop, ref yaw, 40f);
                yield return null;
            }
            var recorders = new ProfilerRecorder[counterNames.Length];
            var sums = new double[counterNames.Length];
            for (int i = 0; i < recorders.Length; i++) recorders[i] = ProfilerRecorder.StartNew(ProfilerCategory.Render, counterNames[i]);
            times.Clear();
            yaw = 0f;
            var work = new List<float>(4096);
            ulong before = Cycles();
            for (float until = Time.realtimeSinceStartup + seconds; Time.realtimeSinceStartup < until;)
            {
                Turn(stop, ref yaw, 360f / seconds);
                yield return null;
                times.Add(Time.unscaledDeltaTime);
                ulong after = Cycles();
                work.Add((after - before) / 1e6f);
                before = after;
                for (int i = 0; i < recorders.Length; i++) if (recorders[i].Valid) sums[i] += recorders[i].LastValue;
            }
            int count = times.Count;
            float total = times.Sum();
            times.Sort();
            string line = $"MEDIDA {label} | {stop.name} | foco {(Application.isFocused ? 1 : 0)} | bichos {Object.FindObjectsByType<Enemy>().Length} | prova {Probe():0.00} | fps {count / total:0} | mediana {times[count / 2] * 1000f:0.00} | p95 {times[Mathf.Min(count - 1, count * 95 / 100)] * 1000f:0.00} | p99 {times[Mathf.Min(count - 1, count * 99 / 100)] * 1000f:0.00} | pior {times[count - 1] * 1000f:0.0}";
            for (int i = 0; i < recorders.Length; i++)
            {
                line += $" | {counterLabels[i]} " + (!recorders[i].Valid ? "?" : i < 4 ? (sums[i] / count).ToString("0") : (sums[i] / count / 1e6).ToString("0.00"));
                recorders[i].Dispose();
            }
            work.Sort();
            Tell(line + $" | ciclos {work[count / 2]:0.000} | ciclos25 {work[count / 4]:0.000}");
        }

        static double Probe()
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            float sum = 0f;
            for (int i = 0; i < 400000; i++) sum += Mathf.Sqrt(i + sum);
            return sum > 0f ? watch.Elapsed.TotalMilliseconds : 0d;
        }

        static void Turn(Stop stop, ref float yaw, float speed)
        {
            yaw += speed * Time.unscaledDeltaTime;
            if (stop.held && player.transform.position.y < stop.point.y - 3f) player.motor.Teleport(stop.point, yaw);
            player.motor.Face(yaw, stop.held ? 22f : 3f);
        }

        static void Place(List<Stop> stops, PoiKind kind, string name)
        {
            PoiInfo best = default;
            foreach (PoiInfo poi in Game.pois.pois) if (poi.kind == kind && poi.radius > best.radius) best = poi;
            if (best.radius <= 0f) return;
            stops.Add(new Stop { name = name, point = Dry(best.position, best.radius * 0.35f) });
        }

        static Vector3 Dry(Vector3 middle, float reach)
        {
            for (int k = 0; k < 40; k++)
            {
                Vector3 spot = middle + Quaternion.Euler(0f, k * 47f, 0f) * Vector3.forward * (reach * (0.2f + k / 40f));
                spot.y = Game.terrain.SurfaceHeight(spot.x, spot.z) + 0.2f;
                if (!Physics.CheckCapsule(spot + Vector3.up * 0.6f, spot + Vector3.up * 1.6f, 0.5f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) return spot;
            }
            middle.y = Game.terrain.SurfaceHeight(middle.x, middle.z) + 0.2f;
            return middle;
        }

        static Vector3 Cave()
        {
            Vector3 middle = Game.terrain.caves[0].chambers[0].center;
            middle.y = Game.terrain.GetHeight(middle.x, middle.z) + 0.3f;
            return middle;
        }

        static List<Stop> Stops()
        {
            var stops = new List<Stop>();
            stops.Add(new Stop { name = "campo", point = Dry(AutoPilot71FOGO.Field(out float _), 2f) });
            Place(stops, PoiKind.Town, "cidade");
            Place(stops, PoiKind.Military, "militar");
            Place(stops, PoiKind.Airfield, "base aérea");
            DeadzoneSet set = Deadzone.set;
            if (set != null)
            {
                if (set.entries.Length > 0) stops.Add(new Stop { name = "zona portaria", point = Dry(Deadzone.World(set.entries[0].position + Quaternion.Euler(0f, set.entries[0].yaw, 0f) * Vector3.forward * 14f), 2f) });
                int inside = 0;
                foreach (DeadzoneSet.Area area in set.areas.OrderByDescending(one => one.size.x * one.size.z).Take(4)) stops.Add(new Stop { name = "zona dentro " + ++inside + " " + area.name, point = Deadzone.World(area.position + Quaternion.Euler(0f, area.yaw, 0f) * new Vector3(area.size.x * 0.3f, 0.2f, area.size.z * 0.3f)) });
            }
            if (Game.terrain.caves.Count > 0) stops.Add(new Stop { name = "caverna", point = Cave() });
            stops.Add(new Stop { name = "do alto", point = new Vector3(0f, Game.terrain.SurfaceHeight(0f, 0f) + 110f, -Game.terrain.islandRadius * 0.45f), held = true });
            return stops;
        }

        static IEnumerator Run()
        {
            player.vitals.godMode = true;
            AutoPilot71FOGO.Adopt(pilot, player);
            AutoPilot71MASCARA.Clock(false, 0.4f);
            GraphicsOptions.sync.Set(0);
            int full = Game.pixels.presetLabels.Length - 1;
            Game.pixels.SetPreset(Has("-comFiltro") ? 0 : full);
            yield return Wait(2f);
            Tell($"tela {Screen.width}x{Screen.height} modo {Screen.fullScreenMode} filtro {Game.pixels.presetLabel} imagem {Game.pixels.presetName} qualidade {GraphicsOptions.current} sincronia {QualitySettings.vSyncCount} geracao {Game.terrain.lastGenerationMilliseconds} ms placa {SystemInfo.graphicsDeviceName} {SystemInfo.graphicsDeviceType}");
            List<Stop> stops = Stops();
            if (Has("-tela"))
            {
                foreach (string place in new[] { "cidade", "zona portaria" })
                {
                    Stop stop = stops.First(one => one.name == place);
                    player.motor.Teleport(stop.point, 0f);
                    yield return Wait(2f);
                    for (int preset = 0; preset < Game.pixels.presetLabels.Length; preset++)
                    {
                        Game.pixels.SetPreset(preset);
                        yield return Wait(0.6f);
                        pilot.Shot($"tela_{place.Split(' ')[0]}_{preset}");
                        yield return Wait(0.3f);
                    }
                    Game.ui.OpenInventory();
                    yield return Wait(0.8f);
                    pilot.Shot($"tela_{place.Split(' ')[0]}_mochila");
                    yield return Wait(0.3f);
                    Game.ui.CloseAll();
                    yield return Wait(0.5f);
                }
                Tell($"câmera da tela {(Game.pixels.screenCamera.enabled ? "ligada" : "desligada")}");
                Tell("FIM");
                pilot.Leave();
                yield break;
            }
            if (Has("-formas"))
            {
                yield return Shapes(stops);
                Tell("FIM");
                pilot.Leave();
                yield break;
            }
            if (Has("-malha"))
            {
                yield return Mesh(stops);
                Tell("FIM");
                pilot.Leave();
                yield break;
            }
            if (Has("-video"))
            {
                Stop street = stops.First(one => one.name == "cidade");
                player.motor.Teleport(street.point, 0f);
                yield return Wait(2f);
                GraphicsOptions.sync.Set(1);
                yield return Sample("sincronizado sem limite", street, 0.8f, 2f);
                GraphicsOptions.frameLimit.Set(4);
                yield return Sample("sincronizado limite " + GraphicsOptions.frameLimit.choice, street, 0.8f, 3f);
                GraphicsOptions.ResetDefaults();
                GraphicsOptions.sync.Set(0);
                foreach (int share in new[] { 5, 2, 0 })
                {
                    GraphicsOptions.scale.Set(share);
                    yield return Sample("mundo a " + GraphicsOptions.scale.choice, street, 0.8f, 2f);
                    player.motor.Face(20f, 2f);
                    yield return Wait(0.5f);
                    pilot.Shot("video_escala_" + share);
                    yield return Wait(0.3f);
                }
                GraphicsOptions.scale.Set(5);
                foreach (GraphicsPreset level in new[] { GraphicsPreset.High, GraphicsPreset.Low, GraphicsPreset.Minimal })
                {
                    GraphicsOptions.Select(level);
                    player.motor.Face(20f, 2f);
                    yield return Wait(1.5f);
                    pilot.Shot("video_nivel_" + level);
                    yield return Wait(0.3f);
                }
                Game.ui.OpenSettings();
                Game.ui.settings.ShowPage(SettingsPage.Video);
                yield return Wait(1f);
                pilot.Shot("video_tela");
                yield return Wait(0.4f);
                Tell("FIM");
                pilot.Leave();
                yield break;
            }
            if (Has("-contato"))
            {
                AutoPilot71MASCARA.Calm();
                foreach (Stop stop in stops.Where(one => one.name == "campo" || one.name == "cidade" || one.name.StartsWith("zona dentro 1")))
                {
                    player.motor.Teleport(stop.point, 0f);
                    player.motor.Face(20f, 8f);
                    yield return Wait(2f);
                    Time.timeScale = 0f;
                    int kept = GraphicsOptions.occlusion.value;
                    for (int level = 0; level < 4; level++)
                    {
                        GraphicsOptions.occlusion.Set(level);
                        yield return Wait(0.5f);
                        pilot.Shot($"contato_{stop.name.Split(' ')[0]}_{level}");
                        yield return Wait(0.3f);
                    }
                    GraphicsOptions.occlusion.Set(kept);
                    Time.timeScale = 1f;
                }
                Tell("FIM");
                pilot.Leave();
                yield break;
            }
            if (Has("-luneta"))
            {
                yield return Scope();
                Tell("FIM");
                pilot.Leave();
                yield break;
            }
            if (Has("-curto"))
            {
                string[] few = { "campo", "cidade", "zona portaria", "zona dentro 1", "zona dentro 3" };
                foreach (Stop stop in stops.Where(one => few.Any(start => one.name.StartsWith(start))))
                {
                    player.motor.Teleport(stop.point, 0f);
                    yield return Sample("curto", stop, 2.5f, 3f);
                }
                Tell("FIM");
                pilot.Leave();
                yield break;
            }
            if (Has("-album"))
            {
                yield return Album(stops);
                Tell("FIM");
                pilot.Leave();
                yield break;
            }
            if (Has("-cortes"))
            {
                yield return Compare(stops);
                Tell("FIM");
                pilot.Leave();
                yield break;
            }
            if (Has("-quem"))
            {
                yield return Census(stops);
                Tell("FIM");
                pilot.Leave();
                yield break;
            }
            if (Has("-marcas"))
            {
                yield return Marks(stops);
                Tell("FIM");
                pilot.Leave();
                yield break;
            }
            foreach (Stop stop in stops)
            {
                player.motor.Teleport(stop.point, 0f);
                yield return Sample("base", stop, 3f, 4f);
            }
            foreach (Stop stop in stops.Take(2))
            {
                player.motor.Teleport(stop.point, 0f);
                yield return Sample("volta", stop, 3f, 4f);
            }
            AutoPilot71MASCARA.Calm();
            yield return Wait(1f);
            foreach (Stop stop in stops.Where(one => one.name == "cidade" || one.name.StartsWith("zona dentro 1")))
            {
                player.motor.Teleport(stop.point, 0f);
                yield return Sample("sem bichos", stop, 2f, 4f);
            }
            if (Has("-separar")) yield return Split(stops);
            Stop town = stops.First(one => one.name == "cidade");
            AutoPilot71MASCARA.Clock(true, 0.4f);
            player.motor.Teleport(town.point, 0f);
            yield return Sample("noite", town, 3f, 4f);
            Tell("FIM");
            pilot.Leave();
        }

        static BuildPiece PieceOf(PieceKind kind)
        {
            foreach (BuildPiece piece in Game.data.buildCatalog.pieces) if (piece != null && piece.kind == kind && piece.mount == MountKind.Floor) return piece;
            return null;
        }

        static IEnumerator Fortress()
        {
            player.vitals.godMode = true;
            GraphicsOptions.sync.Set(0);
            AutoPilot71FOGO.Adopt(pilot, player);
            Vector3 site = AutoPilot71FOGO.Field(out float _);
            float top = site.y + 1f;
            player.motor.Teleport(site + new Vector3(-22f, 3f, -22f), 45f);
            yield return Wait(2f);
            var empty = new Stop { name = "sem base", point = site + new Vector3(-22f, 3f, -22f) };
            yield return Sample("fortaleza", empty, 2f, 4f);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            int asked = 0;
            for (int x = 0; x < 10; x++)
            {
                for (int z = 0; z < 10; z++)
                {
                    Vector3 cell = new Vector3(site.x + x * 3f, top, site.z + z * 3f);
                    for (int floor = 0; floor < 3; floor++)
                    {
                        Vector3 level = cell + Vector3.up * (floor * BuildingSystem.storeyHeight);
                        Place(floor == 0 ? PieceKind.Foundation : PieceKind.Floor, level, 0f, ref asked);
                        if (x % 2 == 0) Place(z % 5 == 2 ? PieceKind.Doorway : PieceKind.Wall, level + new Vector3(-1.5f, 0f, 0f), 90f, ref asked);
                    }
                }
                yield return null;
            }
            double building = watch.Elapsed.TotalMilliseconds;
            yield return Wait(3f);
            Tell($"fortaleza: {Game.building.count} peças de {asked}, montar {building:0} ms");
            var full = new Stop { name = "com base", point = empty.point };
            yield return Sample("fortaleza", full, 2f, 6f);
            float worst = 0f;
            System.GC.Collect();
            yield return Wait(0.5f);
            System.Reflection.FieldInfo due = typeof(SaveSystem).GetField("nextAutosave", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var saves = new List<float>();
            for (int round = 0; round < 6; round++)
            {
                due.SetValue(Game.save, 0f);
                worst = 0f;
                for (int i = 0; i < 12; i++)
                {
                    yield return null;
                    worst = Mathf.Max(worst, Time.unscaledDeltaTime * 1000f);
                }
                saves.Add(worst);
                yield return Wait(0.6f);
            }
            saves.Sort();
            Tell($"salvar com a base: pior quadro mediano {saves[saves.Count / 2]:0.0} ms, menor {saves[0]:0.0} ms");
            watch.Restart();
            Vector3 heart = new Vector3(site.x + 13f, top + 1f, site.z + 13f);
            DamageSystem.Explode(heart, 8f, 60f, 4000f, new DamageInfo(60f, heart, Vector3.up, DamageSource.Explosion));
            double blast = watch.Elapsed.TotalMilliseconds;
            worst = 0f;
            for (float until = Time.realtimeSinceStartup + 4f; Time.realtimeSinceStartup < until;)
            {
                yield return null;
                worst = Mathf.Max(worst, Time.unscaledDeltaTime * 1000f);
            }
            Tell($"explosão na base: {blast:0} ms na hora, pior quadro depois {worst:0} ms, sobraram {Game.building.count} peças");
            Tell("FIM");
            pilot.Leave();
        }

        static void Place(PieceKind kind, Vector3 position, float yaw, ref int asked)
        {
            BuildPiece piece = PieceOf(kind);
            if (piece == null) return;
            asked++;
            Game.building.ServerSpawnFor(piece, position, Quaternion.Euler(0f, yaw, 0f), player);
        }

        static IEnumerator Saves()
        {
            player.vitals.godMode = true;
            string folder = Game.save.savesFolder;
            yield return Wait(2f);
            Game.save.autosaveInterval = 2f;
            typeof(SaveSystem).GetField("nextAutosave", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(Game.save, 0f);
            int read = 0;
            int broken = 0;
            int most = 0;
            float worst = 0f;
            var stamps = new HashSet<long>();
            float next = 0f;
            float raise = 0f;
            for (float until = Time.realtimeSinceStartup + 40f; Time.realtimeSinceStartup < until;)
            {
                yield return null;
                worst = Mathf.Max(worst, Time.unscaledDeltaTime);
                if (Time.realtimeSinceStartup > raise)
                {
                    raise = Time.realtimeSinceStartup + 5f;
                    player.motor.Teleport(Dry(Quaternion.Euler(0f, raise * 40f, 0f) * Vector3.forward * (90f + raise), 6f), 0f);
                    pilot.Raise(player);
                }
                if (Time.realtimeSinceStartup < next || !Directory.Exists(folder)) continue;
                next = Time.realtimeSinceStartup + 0.05f;
                foreach (string path in Directory.GetFiles(folder, "*.json"))
                {
                    string text;
                    try
                    {
                        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) using (var reader = new StreamReader(stream)) text = reader.ReadToEnd();
                    }
                    catch (IOException)
                    {
                        continue;
                    }
                    read++;
                    stamps.Add(File.GetLastWriteTimeUtc(path).Ticks);
                    try
                    {
                        WorldSave save = JsonUtility.FromJson<WorldSave>(text);
                        if (save == null || save.players.Count == 0 || !text.TrimEnd().EndsWith("}")) broken++;
                        else most = Mathf.Max(most, save.structures.Count);
                    }
                    catch (System.Exception)
                    {
                        broken++;
                    }
                }
            }
            Tell($"{(broken == 0 && stamps.Count > 10 ? "OK" : "FALHA")} salvar em segundo plano: {stamps.Count} salvamentos, {read} leituras, {broken} pela metade, até {most} peças de {Game.building.count}, pior quadro {worst * 1000f:0} ms");
            while (Time.realtimeSinceStartup % 2f > 0.05f) yield return null;
            int pieces = Game.building.count;
            Tell($"saindo com {pieces} peças");
            pilot.Leave();
        }

        static IEnumerator Album(List<Stop> stops)
        {
            var moments = new (string name, bool night, float phase)[] { ("dia", false, 0.4f), ("tarde", false, 0.97f), ("noite", true, 0.4f), ("aurora", true, 0.97f) };
            string[] wanted = { "campo", "cidade", "base aérea", "zona portaria", "zona dentro 1", "zona dentro 2", "zona dentro 3" };
            foreach ((string name, bool night, float phase) in moments)
            {
                AutoPilot71MASCARA.Clock(night, phase);
                yield return Wait(4f);
                foreach (Stop stop in stops.Where(one => wanted.Any(start => one.name.StartsWith(start)) && (name == "dia" || name == "noite" || !one.name.StartsWith("zona dentro"))))
                {
                    AutoPilot71MASCARA.Clock(night, phase);
                    AutoPilot71MASCARA.Calm();
                    player.motor.Teleport(stop.point, 0f);
                    player.motor.Face(20f, 2f);
                    yield return Wait(2.2f);
                    string title = name + "_" + stop.name.Split(' ')[0] + (stop.name.Contains(' ') ? "_" + string.Join("", stop.name.Split(' ').Skip(1).Take(2)) : string.Empty);
                    pilot.Shot(title);
                    yield return Wait(0.3f);
                    if (name != "dia" && name != "noite") continue;
                    player.motor.Face(200f, 2f);
                    yield return null;
                    yield return null;
                    pilot.Shot(title + "_giro0");
                    yield return Wait(1f);
                    pilot.Shot(title + "_giro1");
                    yield return Wait(0.3f);
                }
            }
        }

        static IEnumerator Compare(List<Stop> stops)
        {
            SightReach sight = GraphicsApplier.current.sight;
            var places = stops.Where(one => one.name == "campo" || one.name == "cidade" || one.name == "zona portaria" || Has("-longe") && (one.name == "militar" || one.name == "base aérea")).ToList();
            DeadzoneSet set = Deadzone.set;
            foreach (DeadzoneSet.Area area in set.areas.Where(one => Has("-nevoa") == one.open).OrderByDescending(one => (one.open && Has("-nevoa") ? 1e6f : 0f) + one.size.x * one.size.z).Take(Has("-longe") ? 0 : 14)) places.Add(new Stop { name = "sala " + area.name, point = Deadzone.World(area.position + Quaternion.Euler(0f, area.yaw, 0f) * new Vector3(area.size.x * 0.3f, 0.2f, area.size.z * 0.3f)) });
            foreach (Stop stop in places)
            {
                player.motor.Teleport(stop.point, 0f);
                yield return Wait(1.6f);
                Vector3 inward = Deadzone.center - player.transform.position;
                float yaw = Mathf.Atan2(inward.x, inward.z) * Mathf.Rad2Deg;
                for (int side = 0; side < (Has("-nevoa") ? 4 : 2); side++)
                {
                    player.motor.Face(yaw + side * (Has("-nevoa") ? 90f : 180f) + (Has("-nevoa") ? 30f : 0f), Has("-nevoa") ? -8f : 1f);
                    yield return Wait(0.35f);
                    Time.timeScale = 0f;
                    string title = stop.name.Replace(' ', '_') + "_" + side;
                    foreach (bool off in new[] { true, false })
                    {
                        sight.suspended = off && !Has("-longe");
                        FarShapes.suspended = off;
                        for (int i = 0; i < 16; i++) yield return null;
                        using ProfilerRecorder count = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
                        times.Clear();
                        for (int i = 0; i < 24; i++)
                        {
                            yield return null;
                            times.Add(Time.unscaledDeltaTime);
                        }
                        times.Sort();
                        Tell($"CORTE {title} | {(off ? "antes" : "depois")} | {times[12] * 1000f:0.00} ms | tri {count.LastValue} | alcance {player.cameraRig.worldCamera.farClipPlane:0} | escuro {Deadzone.DarknessAt(player.cameraRig.worldCamera.transform.position):0.00} | névoa {RenderSettings.fogDensity:0.0000}");
                        pilot.Shot(title + (off ? "_antes" : "_depois"));
                        yield return Wait(0.25f);
                    }
                    Time.timeScale = 1f;
                }
            }
        }

        static IEnumerator Scope()
        {
            AutoPilot71MASCARA.Calm();
            Vector3 stand = new Vector3(0f, Game.terrain.SurfaceHeight(0f, 0f) + 60f, -Game.terrain.islandRadius * 0.3f);
            GameObject perch = GameObject.CreatePrimitive(PrimitiveType.Cube);
            perch.layer = Layers.world;
            perch.transform.position = stand;
            perch.transform.localScale = new Vector3(6f, 1f, 6f);
            Vector3 far = stand + Vector3.forward * 380f;
            GameObject shelf = Object.Instantiate(perch);
            shelf.transform.position = far;
            player.motor.Teleport(stand + Vector3.up * 0.8f, 0f);
            yield return AutoPilot71FOGO.Hold("rifle_caca");
            Enemy target = Game.enemies.ServerSpawn("cacador", far + Vector3.up * 0.7f, 1f, true);
            yield return Wait(1.5f);
            Camera view = player.cameraRig.worldCamera;
            foreach (bool aim in new[] { false, true })
            {
                GameInput.simulatedAim = aim;
                for (float until = Time.realtimeSinceStartup + 2f; Time.realtimeSinceStartup < until;)
                {
                    if (target != null)
                    {
                        Vector3 way = target.center - view.transform.position;
                        player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Asin(way.normalized.y) * Mathf.Rad2Deg);
                    }
                    yield return null;
                }
                bool seen = target != null && target.GetComponentsInChildren<Renderer>().Any(one => one.enabled && one.isVisible);
                float away = target != null ? Vector3.Distance(target.transform.position, view.transform.position) : -1f;
                Tell($"{(seen == aim ? "OK" : "FALHA")} luneta {(aim ? "mirando" : "sem mirar")}: criatura a {away:0} m, zoom {view.fieldOfView:0.0}, alcance {view.layerCullDistances[Layers.enemy]:0} m, desenhada {seen}");
                pilot.Shot("luneta_" + (aim ? "mira" : "olho"));
                yield return Wait(0.4f);
            }
            GameInput.simulatedAim = false;
        }

        static IEnumerator Shapes(List<Stop> stops)
        {
            AutoPilot71MASCARA.Calm();
            Stop field = stops.First(one => one.name == "campo");
            string[] kinds = { "cacador", "policial", "bandido", "lobo", "mumia", "zumbi" };
            foreach (float away in new[] { 26f, 57f })
            {
                Vector3 stand = field.point + Vector3.up * 40f;
                GameObject shelf = GameObject.CreatePrimitive(PrimitiveType.Cube);
                shelf.layer = Layers.world;
                shelf.transform.position = stand + Vector3.forward * 30f;
                shelf.transform.localScale = new Vector3(40f, 1f, 80f);
                player.motor.Teleport(stand + Vector3.up * 0.8f, 0f);
                yield return Wait(0.5f);
                var made = new List<Enemy>();
                for (int i = 0; i < kinds.Length; i++)
                {
                    Enemy one = Game.enemies.ServerSpawn(kinds[i], stand + new Vector3((i - 2.5f) * 1.8f, 0.7f, away), 1f, true);
                    if (one != null) made.Add(one);
                    else Tell("sem " + kinds[i]);
                }
                yield return Wait(1.2f);
                player.motor.Face(0f, 0f);
                Time.timeScale = 0f;
                yield return Wait(0.4f);
                foreach (bool full in new[] { true, false })
                {
                    float threshold = QualitySettings.meshLodThreshold;
                    var kept = new List<(Renderer, short)>();
                    foreach (Enemy one in made)
                    {
                        if (one == null) continue;
                        foreach (Renderer skin in one.GetComponentsInChildren<Renderer>())
                        {
                            kept.Add((skin, skin.forceMeshLod));
                            if (full) skin.forceMeshLod = 0;
                        }
                    }
                    yield return Wait(0.3f);
                    using (ProfilerRecorder count = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count"))
                    {
                        yield return null;
                        yield return null;
                        Tell($"FORMAS a {away} m {(full ? "inteiras" : "leves")}: {count.LastValue} triângulos, níveis {string.Join(" ", kept.Select(one => one.Item2).Distinct())}");
                    }
                    pilot.Shot($"formas_{away:0}_{(full ? "antes" : "depois")}");
                    yield return Wait(0.4f);
                    foreach ((Renderer skin, short level) in kept) if (skin != null) skin.forceMeshLod = level;
                }
                Time.timeScale = 1f;
                foreach (Enemy one in made) if (one != null) one.NetworkObject.Despawn(true);
                Object.Destroy(shelf);
                yield return Wait(0.5f);
            }
        }

        static IEnumerator Mesh(List<Stop> stops)
        {
            EnemyNav nav = Game.enemies.nav;
            string[] wanted = { "campo", "cidade", "zona portaria", "zona dentro 1", "zona dentro 3" };
            var corners = new Vector3[256];
            foreach (Stop stop in stops.Where(one => wanted.Any(name => one.name.StartsWith(name))))
            {
                player.motor.Teleport(stop.point, 0f);
                nav.ResetStats();
                int begun = nav.builds;
                float start = Time.realtimeSinceStartup;
                float near = 0f;
                float worst = 0f;
                yield return Wait(0.5f);
                worst = 0f;
                while (Time.realtimeSinceStartup - start < 12f)
                {
                    bool ready = nav.Ready(stop.point, 0) & nav.Ready(stop.point, 1) & nav.Ready(stop.point, 2);
                    if (ready && near == 0f) near = Time.realtimeSinceStartup - start;
                    if (ready && nav.idle) break;
                    yield return null;
                    worst = Mathf.Max(worst, Time.unscaledDeltaTime * 1000f);
                }
                float whole = Time.realtimeSinceStartup - start;
                string line = $"MALHA {stop.name} | perto {near:0.00} s | tudo {whole:0.00} s | montagens {nav.builds - begun} | fontes {nav.sourceCount} | coleta {nav.worstCollect:0.0} | juntar {nav.worstMerge:0.0} | disparo {nav.worstStart:0.0} | montar {nav.worstBuild:0.00} s | pior quadro {worst:0} ms";
                var random = new System.Random(7);
                for (int size = 0; size < 3; size++)
                {
                    int found = 0;
                    int full = 0;
                    int part = 0;
                    for (int i = 0; i < 160; i++)
                    {
                        Vector3 goal = stop.point + new Vector3((float)random.NextDouble() * 70f - 35f, 0f, (float)random.NextDouble() * 70f - 35f);
                        if (Physics.Raycast(goal + Vector3.up * 2.4f, Vector3.down, out RaycastHit hit, 12f, Layers.groundMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) goal.y = hit.point.y;
                        if (!nav.Sample(goal, 1.2f, size, out Vector3 close)) continue;
                        found++;
                        NavRoute route;
                        while ((route = nav.FindRoute(stop.point, close, size, corners, out int _)) == NavRoute.Busy) yield return null;
                        if (route == NavRoute.Complete) full++;
                        else if (route == NavRoute.Partial) part++;
                    }
                    line += $" | corpo {size}: chão {found} rota {full} meia {part}";
                }
                Tell(line + $" | rota média {nav.averageQuery:0.00} pior {nav.worstQuery:0.0} ms");
            }
        }

        static IEnumerator Census(List<Stop> stops)
        {
            string[] wanted = { "campo", "cidade", "zona portaria", "zona dentro 1", "zona dentro 3" };
            foreach (Stop stop in stops.Where(one => wanted.Any(name => one.name.StartsWith(name))))
            {
                player.motor.Teleport(stop.point, 0f);
                yield return Sample("base", stop, 3f, 2f);
                player.motor.Face(0f, 3f);
                yield return Wait(0.5f);
                var groups = new Dictionary<string, (int count, long tris, int casters, int skinned)>();
                foreach (Renderer one in Object.FindObjectsByType<Renderer>())
                {
                    if (!one.enabled || !one.isVisible) continue;
                    Mesh mesh = one is SkinnedMeshRenderer skin ? skin.sharedMesh : one.TryGetComponent(out MeshFilter filter) ? filter.sharedMesh : null;
                    long tris = 0;
                    for (int i = 0; mesh != null && i < mesh.subMeshCount; i++) tris += (long)mesh.GetIndexCount(i) / 3;
                    Transform root = one.transform.root;
                    Transform parent = one.transform.parent;
                    string key = root.name + " > " + (parent == null || parent == root ? string.Empty : parent.name.Split('(')[0].TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9', ' ', '_')) + " [" + one.GetType().Name + "]";
                    groups.TryGetValue(key, out var known);
                    groups[key] = (known.count + 1, known.tris + tris, known.casters + (one.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off ? 1 : 0), known.skinned + (one is SkinnedMeshRenderer ? 1 : 0));
                }
                foreach (var pair in groups.OrderByDescending(one => one.Value.count).Take(28)) Tell($"QUEM {stop.name} | {pair.Value.count} | tri {pair.Value.tris} | sombra {pair.Value.casters} | {pair.Key}");
                foreach (var pair in groups.OrderByDescending(one => one.Value.tris).Take(10)) Tell($"PESO {stop.name} | {pair.Value.count} | tri {pair.Value.tris} | sombra {pair.Value.casters} | {pair.Key}");
                foreach (Light lamp in Object.FindObjectsByType<Light>()) if (lamp.enabled && lamp.shadows != LightShadows.None && lamp.isActiveAndEnabled) Tell($"LUZ {stop.name} | {lamp.type} alcance {lamp.range:0} a {Vector3.Distance(lamp.transform.position, player.transform.position):0} m | {lamp.transform.root.name} > {lamp.name}");
            }
        }

        internal static IEnumerator MarksAt(AutoPilot current, PlayerAgent agent, string name, Vector3 point)
        {
            pilot = current;
            player = agent;
            yield return Marks(new List<Stop> { new Stop { name = "campo " + name, point = point } });
        }

        static IEnumerator Marks(List<Stop> stops)
        {
            var handles = new List<ProfilerRecorderHandle>();
            string[] wanted = { "campo", "cidade", "zona dentro 1" };
            foreach (Stop stop in stops.Where(one => wanted.Any(name => one.name.StartsWith(name))))
            {
                player.motor.Teleport(stop.point, 0f);
                yield return Sample("base", stop, 4f, 3f);
                handles.Clear();
                ProfilerRecorderHandle.GetAvailable(handles);
                var timed = new List<ProfilerRecorderHandle>();
                foreach (ProfilerRecorderHandle handle in handles) if (ProfilerRecorderHandle.GetDescription(handle).UnitType == ProfilerMarkerDataUnit.TimeNanoseconds) timed.Add(handle);
                var found = new List<(string name, double ms, double calls)>();
                const int batch = 120;
                const int frames = 40;
                for (int from = 0; from < timed.Count; from += batch)
                {
                    int size = Mathf.Min(batch, timed.Count - from);
                    var recorders = new ProfilerRecorder[size];
                    var sums = new double[size];
                    var calls = new double[size];
                    ProfilerRecorderOptions options = ProfilerRecorderOptions.SumAllSamplesInFrame | ProfilerRecorderOptions.WrapAroundWhenCapacityReached | ProfilerRecorderOptions.StartImmediately | ProfilerRecorderOptions.CollectOnlyOnCurrentThread;
                    for (int i = 0; i < size; i++) recorders[i] = new ProfilerRecorder(timed[from + i], 1, options);
                    yield return null;
                    yield return null;
                    for (int frame = 0; frame < frames; frame++)
                    {
                        player.motor.Face(from * 3f, 3f);
                        for (int i = 0; i < size; i++)
                        {
                            if (!recorders[i].Valid || recorders[i].Count == 0) continue;
                            ProfilerRecorderSample sample = recorders[i].GetSample(0);
                            sums[i] += sample.Value;
                            calls[i] += sample.Count;
                        }
                        yield return null;
                    }
                    for (int i = 0; i < size; i++)
                    {
                        ProfilerRecorderDescription about = ProfilerRecorderHandle.GetDescription(timed[from + i]);
                        if (sums[i] > 0d) found.Add((about.Category.Name + "/" + about.Name, sums[i] / frames / 1e6, calls[i] / frames));
                        recorders[i].Dispose();
                    }
                }
                Tell($"marcas {stop.name}: {timed.Count} possíveis, {found.Count} usadas");
                foreach ((string name, double ms, double calls) in found.OrderByDescending(one => one.ms).Take(130)) Tell($"MARCA {stop.name} | {ms:0.000} | {calls:0.0} | {name}");
            }
        }

        static IEnumerator Split(List<Stop> stops)
        {
            string[] wanted = { "campo", "cidade", "zona portaria", "zona dentro 1" };
            foreach (Stop stop in stops.Where(one => wanted.Any(name => one.name.StartsWith(name))))
            {
                player.motor.Teleport(stop.point, 0f);
                yield return Wait(2f);
                foreach (GraphicsPreset preset in new[] { GraphicsPreset.Low, GraphicsPreset.Medium, GraphicsPreset.Ultra, GraphicsPreset.High })
                {
                    GraphicsOptions.Select(preset);
                    yield return Sample("qualidade " + preset, stop, 1.2f, 2f);
                }
                foreach (GraphicsOption option in GraphicsOptions.all.Where(one => one.followsPreset))
                {
                    if (option.value == option.levels[0]) continue;
                    option.Set(option.levels[0]);
                    yield return Sample("sem " + option.key, stop, 0.8f, 2f);
                    GraphicsOptions.Select(GraphicsPreset.High);
                }
                Game.pixels.SetPreset(0);
                yield return Sample("filtro 540p", stop, 0.8f, 2f);
                Game.pixels.SetPreset(Game.pixels.presetLabels.Length - 1);
                Time.timeScale = 0f;
                yield return Sample("tempo parado", stop, 0.8f, 2f);
                Time.timeScale = 1f;
            }
        }
    }
}
