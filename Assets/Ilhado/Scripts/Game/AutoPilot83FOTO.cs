using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    public static class AutoPilot83FOTO
    {
        sealed class View
        {
            public string name;
            public Vector3 eye;
            public Vector3 look;
            public float field;
        }

        sealed class Near
        {
            public Mark goal;
            public int count;
        }

        struct Mark
        {
            public string name;
            public Vector3 spot;
            public Vector3 half;
            public float yaw;

            public float size => Mathf.Max(half.x, Mathf.Max(half.y, half.z));

            public bool Holds(Vector3 point)
            {
                Vector3 local = Quaternion.Euler(0f, -yaw, 0f) * (point - spot);
                return Mathf.Abs(local.x) < half.x + 0.12f && Mathf.Abs(local.y) < half.y + 0.12f && Mathf.Abs(local.z) < half.z + 0.12f;
            }
        }

        sealed class Order
        {
            public readonly Dictionary<string, string> words = new Dictionary<string, string>();
            public readonly List<View> views = new List<View>();
            public readonly List<Near> nears = new List<Near>();
            public readonly List<Mark> marks = new List<Mark>();

            public string Word(string key, string fallback) => words.TryGetValue(key, out string value) && value.Length > 0 ? value : fallback;

            public float Number(string key, float fallback) => words.TryGetValue(key, out string value) && value.Length > 0 ? float.Parse(value, CultureInfo.InvariantCulture) : fallback;
        }

        const int width = 1600;
        const int height = 900;
        const int sample = 5;
        const float eyeHeight = 1.65f;
        const float stepTime = 0.1f;
        const float longStep = 0.29f;
        const int settleFrames = 16;

        static readonly Dictionary<string, string> stamps = new Dictionary<string, string>();
        static readonly Dictionary<string, string> digests = new Dictionary<string, string>();
        static readonly Dictionary<string, int> versions = new Dictionary<string, int>();
        static readonly Dictionary<int, int> siteVersions = new Dictionary<int, int>();
        static readonly Dictionary<int, AbismoSet.Spot[]> sitePits = new Dictionary<int, AbismoSet.Spot[]>();
        static readonly List<GameObject> hidden = new List<GameObject>();
        static readonly string[] restless = { "Star", "Dust", "Shaft", "Draft", "Fall", "Mist", "Water", "Lake", "Sea", "Foam", "Ring" };
        static readonly List<Renderer> calmed = new List<Renderer>();
        static readonly List<Task> writing = new List<Task>();
        static string folder;
        static string stageKey = string.Empty;
        static int version;
        static bool onStage;
        static volatile bool ownerPlays;
        static RenderTexture texture;
        static Texture2D image;

        public static void Register() => AutoPilot.RegisterMode("fotografo", (pilot, player, t) => { if (t > 0.3f && pilot.Once("fotografo")) pilot.StartCoroutine(Serve(pilot, player)); });

        public static void Boot()
        {
            if (Option("-fotografo", string.Empty).Length == 0) return;
            AbismoJoin.apart = true;
            LampDirector.haste = 24;
        }

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static string Text(float value) => value.ToString("0.000", CultureInfo.InvariantCulture);

        static string Text(Vector3 value) => Text(value.x) + ";" + Text(value.y) + ";" + Text(value.z);

        static void State(string word)
        {
            string path = Path.Combine(folder, "vivo.txt");
            string text = $"pid={System.Diagnostics.Process.GetCurrentProcess().Id}\nmapa={Option("-map", "0")}\nsemente={Option("-seed", "0")}\nestado={word}\nquando={System.DateTimeOffset.UtcNow.ToUnixTimeSeconds()}\nmemoria={System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1048576}\n";
            try
            {
                File.WriteAllText(path + ".tmp", text);
                if (File.Exists(path)) File.Delete(path);
                File.Move(path + ".tmp", path);
            }
            catch (IOException exception)
            {
                Debug.LogWarning(exception.Message);
            }
        }

        static void WatchOwner()
        {
            string[] places = Option("-cede", string.Empty).Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (places.Length == 0) return;
            foreach (System.Diagnostics.Process other in System.Diagnostics.Process.GetProcessesByName("Ilhado"))
            {
                try
                {
                    string path = other.MainModule.FileName.Replace('\\', '/');
                    foreach (string place in places) if (path.IndexOf(place, System.StringComparison.OrdinalIgnoreCase) >= 0) ownerPlays = true;
                }
                catch (System.Exception)
                {
                }
                finally
                {
                    other.Dispose();
                }
            }
        }

        static void Quit(string reason)
        {
            Task.WaitAll(writing.ToArray());
            Debug.Log("FOTOGRAFO fechou: " + reason);
            File.WriteAllText(Path.Combine(folder, "fechou.txt"), reason);
            File.Delete(Path.Combine(folder, "vivo.txt"));
            File.Delete(Path.Combine(folder, "fecha"));
            System.Diagnostics.Process.GetCurrentProcess().Kill();
        }

        static IEnumerator Serve(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            folder = Option("-fotografo", ".");
            float limit = Number(Option("-ocioso", "600"));
            player.vitals.godMode = true;
            texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            image = new Texture2D(width, height, TextureFormat.RGB24, false);
            QualitySettings.vSyncCount = 0;
            foreach (string note in AbismoPreview.notes) Debug.Log("FOTOGRAFO " + note);
            float used = Time.realtimeSinceStartup;
            float looked = 0f;
            Task watch = null;
            Rest(true);
            State("livre");
            while (true)
            {
                if (File.Exists(Path.Combine(folder, "fecha"))) Quit("pedido");
                if (ownerPlays) Quit("jogo do dono abriu");
                if (Time.realtimeSinceStartup - used > limit) Quit("ocioso");
                if (Time.realtimeSinceStartup - looked > 5f && (watch == null || watch.IsCompleted))
                {
                    looked = Time.realtimeSinceStartup;
                    watch = Task.Run(WatchOwner);
                }
                string[] waiting = Directory.GetFiles(folder, "*.pedido");
                if (waiting.Length == 0)
                {
                    yield return null;
                    continue;
                }
                System.Array.Sort(waiting, string.CompareOrdinal);
                string path = waiting[0];
                string answerPath = Path.ChangeExtension(path, ".resposta");
                State("ocupado");
                Rest(false);
                var answer = new StringBuilder();
                IEnumerator work = Work(player, File.ReadAllLines(path), answer);
                while (true)
                {
                    bool more;
                    try
                    {
                        more = work.MoveNext();
                    }
                    catch (System.Exception exception)
                    {
                        Debug.LogException(exception);
                        answer.Append("erro=").Append(exception.GetType().Name).Append(' ').Append(exception.Message.Replace('\n', ' ')).Append('\n');
                        stageKey = string.Empty;
                        break;
                    }
                    if (!more) break;
                    yield return work.Current;
                }
                Time.captureDeltaTime = 0f;
                while (writing.Exists(task => !task.IsCompleted)) yield return null;
                foreach (Task task in writing) if (task.IsFaulted) answer.Append("erro=gravar ").Append(task.Exception.InnerException.Message).Append('\n');
                writing.Clear();
                File.Delete(path);
                File.WriteAllText(answerPath + ".tmp", answer.ToString());
                if (File.Exists(answerPath)) File.Delete(answerPath);
                File.Move(answerPath + ".tmp", answerPath);
                used = Time.realtimeSinceStartup;
                if (Directory.GetFiles(folder, "*.pedido").Length > 0) continue;
                Rest(true);
                State("livre");
            }
        }

        static void Rest(bool on)
        {
            Application.targetFrameRate = on ? 8 : 400;
            Time.timeScale = on ? 0f : 1f;
            Camera view = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : null;
            if (view != null) view.enabled = !on;
            AudioListener.volume = 0f;
        }

        static Order Read(string[] lines)
        {
            var order = new Order();
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0) continue;
                string[] fields = line.Split(';');
                int need = fields[0] == "vista" ? 9 : fields[0] == "perto" ? 10 : fields[0] == "alvo" ? 9 : 0;
                if (need > 0 && fields.Length != need) throw new System.FormatException($"linha {i + 1} com {fields.Length} campos, esperava {need}: {line}");
                if (fields[0] == "vista") order.views.Add(new View { name = fields[1], eye = Point(fields, 2), look = Point(fields, 5), field = Number(fields[8]) });
                else if (fields[0] == "perto") order.nears.Add(new Near { goal = Aim(fields), count = (int)Number(fields[9]) });
                else if (fields[0] == "alvo") order.marks.Add(Aim(fields));
                else
                {
                    int cut = line.IndexOf('=');
                    if (cut < 1) throw new System.FormatException($"linha {i + 1} desconhecida: {line}");
                    order.words[line.Substring(0, cut)] = line.Substring(cut + 1);
                }
            }
            return order;
        }

        static Mark Aim(string[] fields) => new Mark { name = fields[1], spot = Point(fields, 2), half = Point(fields, 5), yaw = Number(fields[8]) };

        static Vector3 Point(string[] fields, int at) => new Vector3(Number(fields[at]), Number(fields[at + 1]), Number(fields[at + 2]));

        static string Digest(FileInfo info)
        {
            string key = info.FullName + "|" + info.Length + "|" + info.LastWriteTimeUtc.Ticks;
            if (digests.TryGetValue(key, out string known)) return known;
            using (var maker = System.Security.Cryptography.MD5.Create()) known = System.BitConverter.ToString(maker.ComputeHash(File.ReadAllBytes(info.FullName)));
            digests[key] = known;
            return known;
        }

        static bool Fresh(string folderPath, string id, bool twin)
        {
            string file = Path.Combine(folderPath, id + ".bytes");
            var info = new FileInfo(file);
            if (!info.Exists) return false;
            string label = twin ? id + AbismoLibrary.mirrorSuffix : id;
            string stamp = Digest(info);
            if (stamps.TryGetValue(label, out string before) && before == stamp) return false;
            AbismoPreview.Load(file, id, twin, Game.pois);
            stamps[label] = stamp;
            versions[label] = ++version;
            return true;
        }

        static int LoadTree(string folderPath, string root, bool twin)
        {
            var seen = new HashSet<string>();
            var open = new Queue<string>();
            open.Enqueue(root);
            int newest = 0;
            while (open.Count > 0)
            {
                string id = open.Dequeue();
                if (string.IsNullOrEmpty(id) || !seen.Add(id)) continue;
                bool mirrored = twin && AbismoLibrary.HasTwin(id);
                Fresh(folderPath, id, mirrored);
                string label = mirrored ? id + AbismoLibrary.mirrorSuffix : id;
                AbismoSet set = AbismoLibrary.SetFor(label);
                if (set == null) continue;
                newest = Mathf.Max(newest, versions.TryGetValue(label, out int own) ? own : 0);
                foreach (AbismoSet.Spot child in set.pieces)
                {
                    open.Enqueue(child.kind);
                    for (int k = 2; k < 10 && (AbismoLibrary.PieceFor(child.kind + "_" + k) != null || File.Exists(Path.Combine(folderPath, child.kind + "_" + k + ".bytes"))); k++) open.Enqueue(child.kind + "_" + k);
                }
                foreach (AbismoSet.Spot child in set.movers) open.Enqueue(child.kind);
                foreach (AbismoSet.Spot child in set.lifts)
                {
                    if (!string.IsNullOrEmpty(child.kind)) open.Enqueue(child.kind);
                    else foreach (string part in AbismoLift.parts) open.Enqueue(part);
                }
            }
            return newest;
        }

        static float Relief(AbismoSet.Spot[] pits, float x, float z)
        {
            float depth = 0f;
            foreach (AbismoSet.Spot pit in pits)
            {
                float share = DeadzoneGround.Pit(new DeadzoneSet.Spot { position = pit.position, yaw = pit.yaw, size = pit.size }, x, z);
                if (Mathf.Abs(share) > Mathf.Abs(depth)) depth = share;
            }
            return depth;
        }

        static bool SamePits(AbismoSet.Spot[] a, AbismoSet.Spot[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i].position != b[i].position || a[i].size != b[i].size || a[i].yaw != b[i].yaw) return false;
            return true;
        }

        static void Scenery(bool shown)
        {
            if (shown)
            {
                foreach (GameObject item in hidden) if (item != null) item.SetActive(true);
                hidden.Clear();
            }
            else if (hidden.Count == 0 && Game.terrain.propsRoot != null)
            {
                foreach (Transform item in Game.terrain.propsRoot)
                {
                    if (!item.gameObject.activeSelf) continue;
                    item.gameObject.SetActive(false);
                    hidden.Add(item.gameObject);
                }
            }
            foreach (GrassField grass in Object.FindObjectsByType<GrassField>(FindObjectsInactive.Exclude)) grass.enabled = shown;
        }

        static void LeaveStage()
        {
            if (!onStage) return;
            onStage = false;
            stageKey = string.Empty;
            Game.pois.ClearLoose();
            Game.pois.WakeAround();
            Game.terrain.ClearStage();
            Scenery(true);
        }

        static bool InWorld(string id, out AbismoStand stand)
        {
            stand = default;
            foreach (AbismoStand one in AbismoPlaces.stands)
            {
                if (one.id != id || one.poi < 0 || one.set == null) continue;
                stand = one;
                return true;
            }
            return false;
        }

        static bool Place(Order order, out AbismoStand stand, out string where)
        {
            string id = order.Word("peca", string.Empty);
            string source = order.Word("pasta", string.Empty);
            string stage = order.Word("palco", "auto");
            where = "mundo";
            if (stage != "sim" && InWorld(id, out stand))
            {
                LeaveStage();
                int poi = stand.poi;
                AbismoStand top = AbismoPlaces.stands.Find(one => one.poi == poi);
                if (!sitePits.ContainsKey(poi)) sitePits[poi] = AbismoLibrary.SetFor(top.set.name).pits;
                bool twin = top.set.name.EndsWith(AbismoLibrary.mirrorSuffix);
                int newest = Mathf.Max(LoadTree(source, top.id, twin), LoadTree(source, id, stand.set.name.EndsWith(AbismoLibrary.mirrorSuffix)));
                siteVersions.TryGetValue(poi, out int built);
                if (newest > built)
                {
                    AbismoSet.Spot[] old = sitePits[poi];
                    AbismoSet.Spot[] now = AbismoLibrary.SetFor(top.set.name).pits;
                    if (!SamePits(old, now)) Game.terrain.Retouch(top.position, top.yaw, Game.pois.siteList[poi].info.radius + 12f, (x, z) => Relief(now, x, z) - Relief(old, x, z));
                    sitePits[poi] = now;
                    Game.pois.Rebuild(poi);
                    siteVersions[poi] = version;
                }
                return InWorld(id, out stand);
            }
            stand = default;
            if (stage == "nao") return false;
            where = "palco";
            int loaded = LoadTree(source, id, false);
            GameObject prefab = AbismoLibrary.PieceFor(id);
            if (prefab == null) return false;
            var set = prefab.GetComponent<AbismoSet>();
            float reach = Mathf.Max(order.Number("raio", 0f), set.reach);
            float flat = Mathf.Ceil((reach * 1.3f + 9f) / 12f) * 12f;
            string water = order.Word("agua", string.Empty);
            string key = id + "|" + loaded + "|" + flat + "|" + water;
            if (key != stageKey)
            {
                Game.pois.ClearLoose();
                if (!onStage) Scenery(false);
                onStage = true;
                Game.pois.WakeAround();
                Game.terrain.ClearStage();
                float level = water.Length > 0 ? Game.terrain.seaLevel - Number(water) : float.NaN;
                Vector3 spot = Game.terrain.FindStage(flat, level, Game.pois);
                if (water.Length > 0) spot.y = level;
                Game.terrain.Stage(spot, flat, 18f, set.StageAt);
                Game.pois.ClearAround(spot, flat + 20f);
                Game.pois.RaiseLoose("Palco " + id, prefab, spot);
                stageKey = key;
            }
            foreach (AbismoStand one in AbismoPlaces.stands)
            {
                if (one.poi >= 0 || one.id != id) continue;
                stand = one;
                return true;
            }
            return false;
        }

        static IEnumerator Work(PlayerAgent player, string[] lines, StringBuilder answer)
        {
            Order order = Read(lines);
            float began = Time.realtimeSinceStartup;
            foreach (EnemyCamp camp in Object.FindObjectsByType<EnemyCamp>(FindObjectsInactive.Exclude)) camp.enabled = false;
            Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            if (WeatherSystem.instance != null && WeatherSystem.instance.isLive) WeatherSystem.instance.ServerBegin(WeatherKind.Clear, 0f, 0f, 0f);
            if (!Place(order, out AbismoStand stand, out string where))
            {
                answer.Append("erro=peça sem lugar no mundo e sem arquivo .bytes: ").Append(order.Word("peca", string.Empty)).Append('\n');
                yield break;
            }
            int shownPoi = stand.poi;
            AbismoPreview.Sweep(id => AbismoPlaces.stands.Exists(one => one.id == id && one.poi >= 0 && one.poi != shownPoi));
            answer.Append("lugar=").Append(where).Append(' ').Append(Text(stand.position)).Append('\n');
            answer.Append("raio=").Append(Text(stand.set.reach)).Append('\n');
            answer.Append("plano=").Append(where == "palco" ? stageKey.Split('|')[2] : "mundo").Append('\n');
            answer.Append("montar=").Append(Text(Time.realtimeSinceStartup - began)).Append('\n');
            bool twice = order.Word("dupla", "0") == "1";
            float hour = order.Number("hora", 0.45f);
            string output = order.Word("saida", ".");
            Directory.CreateDirectory(output);
            Time.captureDeltaTime = stepTime;
            if (twice) Calm();
            float side = stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
            yield return null;
            Physics.SyncTransforms();
            foreach (Near near in order.nears)
            {
                List<View> found = Around(near, stand, side);
                if (found.Count == 0) answer.Append("aviso=sem ponto livre para ver ").Append(near.goal.name).Append(" de perto\n");
                order.views.AddRange(found);
            }
            if (order.Word("chegadas", "0") == "1" && where == "mundo") order.views.InsertRange(0, Arrivals(stand, side));
            player.motor.pinned = false;
            for (int i = 0; i < order.views.Count; i++)
            {
                View view = order.views[i];
                Vector3 look = stand.World(new Vector3(side * view.look.x, view.look.y, view.look.z));
                Vector3 first = stand.World(new Vector3(side * view.eye.x, view.eye.y, view.eye.z));
                if (new Vector2(first.x - stand.position.x, first.z - stand.position.z).magnitude > stand.set.reach || view.name.StartsWith("0")) first.y = Mathf.Max(first.y, Game.terrain.GetHeight(first.x, first.z) + eyeHeight);
                string state = "ruim";
                string reason = string.Empty;
                Vector3 eye = first;
                Vector3 kept = first;
                int tries = 0;
                foreach (Vector3 candidate in Spots(first, look))
                {
                    string fault = Blocked(candidate, look, view.field);
                    if (fault != null)
                    {
                        if (reason.Length == 0) reason = fault;
                        continue;
                    }
                    eye = candidate;
                    Vector3 way = look - eye;
                    GameInput.ClearSimulation();
                    int least = settleFrames + (i == 0 ? 10 : 0);
                    EnclosureProbe shelter = Game.dayNight.shelter;
                    for (int f = 0; f < least + 16; f++)
                    {
                        if (f >= least && Mathf.Abs(shelter.indoor - shelter.target) < 0.01f) break;
                        if (f == 0 || !player.motor.isPlaced || (player.transform.position + Vector3.up * eyeHeight - eye).sqrMagnitude > 0.0004f) player.motor.Teleport(eye - Vector3.up * eyeHeight, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                        if (f == 1) Hour(hour);
                        yield return null;
                    }
                    foreach (Renderer item in player.GetComponentsInChildren<Renderer>()) item.forceRenderingOff = true;
                    foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsInactive.Exclude))
                        foreach (Renderer item in enemy.GetComponentsInChildren<Renderer>()) item.enabled = false;
                    Shoot(eye, look, view.field);
                    fault = Dull();
                    tries++;
                    if (fault == null)
                    {
                        state = (eye - first).sqrMagnitude < 0.0001f ? "ok" : "movida";
                        break;
                    }
                    if (reason.Length == 0 || tries == 1) reason = fault;
                    kept = eye;
                    if (tries >= 3) break;
                }
                if (tries == 0)
                {
                    Shoot(first, look, view.field);
                    eye = first;
                }
                else if (state == "ruim") eye = kept;
                string file = Path.Combine(output, order.Word("prefixo", order.Word("peca", string.Empty) + "_") + view.name);
                Save(file + ".jpg");
                if (twice && state != "ruim")
                {
                    Hush(true);
                    Shoot(eye, look, view.field);
                    Save(file + "_calmo.jpg");
                    byte[] calm = image.GetRawTextureData();
                    byte[] moving = Beyond(stand, eye, look, view.field);
                    for (int again = 0; again < 2; again++)
                    {
                        Time.captureDeltaTime = longStep;
                        for (int f = 0; f < 4; f++) yield return null;
                        Shoot(eye, look, view.field);
                        Compare(calm, image.GetRawTextureData(), moving);
                    }
                    Hush(false);
                    Time.captureDeltaTime = stepTime;
                    string target = file + "_mexe.png";
                    writing.Add(Task.Run(() => File.WriteAllBytes(target, ImageConversion.EncodeArrayToPNG(Flip(moving, width / 4), GraphicsFormat.R8_UNorm, (uint)width / 4, (uint)height / 4))));
                }
                Vector3 local = stand.Local(eye);
                answer.Append("vista;").Append(view.name).Append(';').Append(state).Append(';').Append(state == "ok" ? string.Empty : reason).Append(';').Append(Path.GetFileName(file)).Append(".jpg;");
                answer.Append(Text(new Vector3(local.x * side, local.y, local.z))).Append(';').Append(Text(view.look)).Append(';').Append(Text(view.field)).Append(';').Append(Seen(order.marks, stand, side, eye, look, view.field)).Append('\n');
            }
            if (twice) foreach (AbismoSpin spin in Object.FindObjectsByType<AbismoSpin>(FindObjectsInactive.Include)) spin.Hold(false);
            if (Game.pixels.sourceCamera != player.cameraRig.worldCamera) answer.Append("erro=a luz do jogo não seguiu a câmera do jogador\n");
            answer.Append($"lampadas=sombra {LampDirector.current.shadowedCount} de {LampDirector.current.visibleCount}\n");
            answer.Append("total=").Append(Text(Time.realtimeSinceStartup - began)).Append('\n');
            answer.Append("ok=1\n");
        }

        static void Calm()
        {
            foreach (PoiLamp lamp in Object.FindObjectsByType<PoiLamp>(FindObjectsInactive.Exclude)) lamp.flicker = 0f;
            foreach (AbismoSpin spin in Object.FindObjectsByType<AbismoSpin>(FindObjectsInactive.Exclude)) spin.Hold(true);
        }

        static void Hush(bool on)
        {
            foreach (Renderer item in calmed) if (item != null) item.forceRenderingOff = false;
            calmed.Clear();
            if (!on) return;
            foreach (Renderer item in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude)) if (item is ParticleSystemRenderer || Restless(item.sharedMaterial)) calmed.Add(item);
            foreach (GroundLootView loot in Object.FindObjectsByType<GroundLootView>(FindObjectsInactive.Exclude)) calmed.AddRange(loot.GetComponentsInChildren<Renderer>());
            foreach (WorldItem loot in Object.FindObjectsByType<WorldItem>(FindObjectsInactive.Exclude)) calmed.AddRange(loot.GetComponentsInChildren<Renderer>());
            if (Game.terrain.water != null) calmed.Add(Game.terrain.water);
            foreach (Renderer item in calmed) item.forceRenderingOff = true;
        }

        static bool Restless(Material material)
        {
            if (material == null || material.shader == null) return false;
            string name = material.shader.name;
            foreach (string end in restless) if (name.EndsWith(end)) return true;
            return false;
        }

        static void Hour(float phase)
        {
            AutoPilot6VEIC.CastleHour(phase);
            if (Game.dayNight != null) Game.dayNight.Refresh();
        }

        static byte[] Beyond(AbismoStand stand, Vector3 eye, Vector3 look, float field)
        {
            int across = width / 4;
            int down = height / 4;
            var mask = new byte[across * down];
            Bounds room = default;
            foreach (AbismoStand one in AbismoPlaces.stands)
            {
                if (one.set == null || one.poi != stand.poi || one.set != stand.set && (one.position - stand.position).magnitude > stand.set.reach) continue;
                foreach (AbismoSet.Skin skin in one.set.skins)
                {
                    if (skin.renderer == null) continue;
                    if (room.size == Vector3.zero) room = skin.renderer.bounds;
                    else room.Encapsulate(skin.renderer.bounds);
                }
            }
            room.Expand(0.6f);
            Quaternion turn = Quaternion.LookRotation((look - eye).sqrMagnitude > 0.01f ? look - eye : Vector3.forward);
            float rise = Mathf.Tan(field * 0.5f * Mathf.Deg2Rad);
            float wide = rise * width / height;
            for (int y = 0; y < down; y++)
            {
                for (int x = 0; x < across; x++)
                {
                    Vector3 way = turn * new Vector3(((x + 0.5f) / across * 2f - 1f) * wide, ((y + 0.5f) / down * 2f - 1f) * rise, 1f);
                    if (!room.Contains(eye) && !room.IntersectRay(new Ray(eye, way))) mask[y * across + x] = 128;
                }
            }
            return mask;
        }

        static byte[] Flip(byte[] pixels, int across)
        {
            var turned = new byte[pixels.Length];
            int rows = pixels.Length / across;
            for (int y = 0; y < rows; y++) System.Buffer.BlockCopy(pixels, y * across, turned, (rows - 1 - y) * across, across);
            return turned;
        }

        static void Compare(byte[] before, byte[] after, byte[] moving)
        {
            int across = width / 4;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int at = (y * width + x) * 3;
                    int gap = Mathf.Max(Mathf.Abs(before[at] - after[at]), Mathf.Max(Mathf.Abs(before[at + 1] - after[at + 1]), Mathf.Abs(before[at + 2] - after[at + 2])));
                    int cell = y / 4 * across + x / 4;
                    if (gap > 8 && cell < moving.Length) moving[cell] = 255;
                }
            }
        }

        static void Shoot(Vector3 eye, Vector3 look, float field)
        {
            Camera source = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : Camera.main;
            var holder = new GameObject("DroneCamera");
            var drone = holder.AddComponent<Camera>();
            if (source != null) drone.CopyFrom(source);
            drone.transform.SetPositionAndRotation(eye, Quaternion.LookRotation((look - eye).sqrMagnitude > 0.01f ? look - eye : Vector3.forward));
            drone.fieldOfView = field;
            drone.nearClipPlane = 0.2f;
            drone.farClipPlane = 990f;
            drone.enabled = false;
            holder.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            RenderTexture active = RenderTexture.active;
            AbismoReach.Settle(drone, 1.4f);
            drone.targetTexture = texture;
            drone.Render();
            RenderTexture.active = texture;
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            RenderTexture.active = active;
            drone.targetTexture = null;
            Object.Destroy(holder);
        }

        static void Save(string path)
        {
            byte[] pixels = image.GetRawTextureData();
            writing.Add(Task.Run(() => File.WriteAllBytes(path, ImageConversion.EncodeArrayToJPG(pixels, GraphicsFormat.R8G8B8_SRGB, width, height, 0, 93))));
        }

        static string Dull()
        {
            var pixels = image.GetRawTextureData<byte>();
            var bins = new int[4096];
            int total = 0;
            long light = 0;
            for (int y = sample; y < height; y += sample)
            {
                for (int x = sample; x < width; x += sample)
                {
                    int at = (y * width + x) * 3;
                    bins[(pixels[at] >> 4) << 8 | (pixels[at + 1] >> 4) << 4 | pixels[at + 2] >> 4]++;
                    light += pixels[at] + pixels[at + 1] + pixels[at + 2];
                    total++;
                }
            }
            if (light / (total * 3f) < 5f) return "quase toda preta";
            int top = 0;
            for (int i = 1; i < bins.Length; i++) if (bins[i] > bins[top]) top = i;
            int red = (top >> 8) * 16 + 8;
            int green = (top >> 4 & 15) * 16 + 8;
            int blue = (top & 15) * 16 + 8;
            float room = Mathf.Clamp(Mathf.Max(red, Mathf.Max(green, blue)) * 0.28f, 6f, 22f);
            int same = 0;
            int edges = 0;
            for (int y = sample; y < height; y += sample)
            {
                for (int x = sample; x < width; x += sample)
                {
                    int at = (y * width + x) * 3;
                    if (Mathf.Abs(pixels[at] - red) < room && Mathf.Abs(pixels[at + 1] - green) < room && Mathf.Abs(pixels[at + 2] - blue) < room) same++;
                    int back = at - sample * 3;
                    int gap = Mathf.Abs(pixels[at] - pixels[back]) + Mathf.Abs(pixels[at + 1] - pixels[back + 1]) + Mathf.Abs(pixels[at + 2] - pixels[back + 2]);
                    if (gap > 6 + (pixels[at] + pixels[at + 1] + pixels[at + 2]) / 10) edges++;
                }
            }
            float share = same / (float)total;
            return share > 0.88f && edges < total * 0.05f ? $"quase uma cor só ({share * 100f:0}%)" : null;
        }

        static string Blocked(Vector3 eye, Vector3 look, float field)
        {
            if (Physics.CheckSphere(eye, 0.12f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return "dentro de parede ou móvel";
            Quaternion turn = Quaternion.LookRotation((look - eye).sqrMagnitude > 0.01f ? look - eye : Vector3.forward);
            float rise = Mathf.Tan(field * 0.5f * Mathf.Deg2Rad);
            float wide = rise * width / height;
            int near = 0;
            for (int i = -3; i <= 3; i++)
            {
                for (int j = -2; j <= 2; j++)
                {
                    Vector3 way = turn * new Vector3(i / 3f * 0.9f * wide, j / 2f * 0.9f * rise, 1f).normalized;
                    if (Physics.Raycast(eye, way, 0.7f, Layers.groundMask, QueryTriggerInteraction.Ignore)) near++;
                }
            }
            return near > 14 ? "colada em parede ou móvel" : null;
        }

        static IEnumerable<Vector3> Spots(Vector3 eye, Vector3 look)
        {
            yield return eye;
            Vector3 ahead = look - eye;
            float far = ahead.magnitude;
            ahead.y = 0f;
            ahead = ahead.sqrMagnitude > 0.01f ? ahead.normalized : Vector3.forward;
            var across = new Vector3(ahead.z, 0f, -ahead.x);
            for (float reach = 0.5f; reach < 3.4f; reach += 0.6f)
            {
                if (reach < far * 0.7f) yield return eye + ahead * reach;
                yield return eye + across * reach;
                yield return eye - across * reach;
                yield return eye - ahead * reach;
                yield return eye + Vector3.up * reach * 0.6f;
                if (reach < far * 0.7f) yield return eye + (ahead + across) * reach * 0.7f;
                if (reach < far * 0.7f) yield return eye + (ahead - across) * reach * 0.7f;
            }
        }

        static List<View> Around(Near near, AbismoStand stand, float side)
        {
            var good = new List<KeyValuePair<float, View>>();
            Vector3 goal = near.goal.spot;
            float ideal = Mathf.Clamp(near.goal.size * 1.5f + 1.5f, 1.9f, 14f);
            for (int a = 0; a < 24; a++)
            {
                float turn = near.goal.yaw + a * 15f;
                for (int d = 0; d < 5; d++)
                {
                    float away = ideal * (0.7f + d * 0.25f);
                    var eye = new Vector3(goal.x + Mathf.Sin(turn * Mathf.Deg2Rad) * away, goal.y + 0.5f, goal.z + Mathf.Cos(turn * Mathf.Deg2Rad) * away);
                    Vector3 world = stand.World(new Vector3(side * eye.x, eye.y, eye.z));
                    Vector3 target = stand.World(new Vector3(side * goal.x, goal.y, goal.z));
                    if (!Physics.Raycast(world, Vector3.down, out RaycastHit floor, 6f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    world.y = floor.point.y + 1.6f;
                    if (Blocked(world, target, 66f) != null || !Clear(world, near.goal, stand, side)) continue;
                    Vector3 local = stand.Local(world);
                    float cost = Mathf.Abs(away - ideal) + Mathf.Abs(Mathf.DeltaAngle(near.goal.yaw, turn)) * 0.012f + Mathf.Abs(floor.point.y - (target.y - 0.6f)) * 0.3f;
                    good.Add(new KeyValuePair<float, View>(cost, new View { eye = new Vector3(local.x * side, local.y, local.z), look = goal, field = 66f }));
                }
            }
            good.Sort((x, y) => x.Key.CompareTo(y.Key));
            var chosen = new List<View>();
            for (float apart = 60f; apart > 10f && chosen.Count < near.count; apart -= 25f)
            {
                foreach (KeyValuePair<float, View> pair in good)
                {
                    if (chosen.Count >= near.count) break;
                    Vector3 way = pair.Value.eye - goal;
                    if (chosen.Exists(one => Vector2.Angle(new Vector2(way.x, way.z), new Vector2(one.eye.x - goal.x, one.eye.z - goal.z)) < apart)) continue;
                    pair.Value.name = near.goal.name + "_" + chosen.Count;
                    chosen.Add(pair.Value);
                }
            }
            return chosen;
        }

        static List<View> Arrivals(AbismoStand stand, float side)
        {
            var views = new List<View>();
            PoiSite site = Game.pois.siteList[stand.poi];
            float reach = site.info.radius;
            Vector3 heart = site.info.position + Vector3.up * 3f;
            void Add(string name, Vector3 eye, Vector3 look, float field)
            {
                Vector3 from = stand.Local(eye);
                Vector3 to = stand.Local(look);
                views.Add(new View { name = name, eye = new Vector3(from.x * side, from.y, from.z), look = new Vector3(to.x * side, to.y, to.z), field = field });
            }
            Vector3 Floor(Vector2 point, float up) => new Vector3(point.x, Mathf.Max(Game.terrain.GetHeight(point.x, point.y), Game.terrain.seaLevel) + up, point.y);
            int gate = 0;
            foreach (RoadLine line in Game.pois.roadNetwork.lines)
            {
                if (line.site >= 0 || line.startSite != stand.poi && line.endSite != stand.poi) continue;
                bool starts = line.startSite == stand.poi;
                int last = line.points.Length - 1;
                foreach (float back in new[] { 55f, 14f })
                {
                    float at = starts ? back : line.along[last] - back;
                    int k = 0;
                    while (k < last && line.along[k] < at) k++;
                    Vector2 point = line.points[k];
                    Vector2 mouth = line.points[starts ? 0 : last];
                    Add($"e{gate}_{back:0}", Floor(point, eyeHeight), Floor(mouth, 2f) + (new Vector3(site.center.x - mouth.x, 0f, site.center.y - mouth.y)).normalized * 10f, 70f);
                }
                gate++;
            }
            for (int i = 0; i < 4; i++)
            {
                float turn = (site.yaw + 45f + i * 90f) * Mathf.Deg2Rad;
                var way = new Vector2(Mathf.Sin(turn), Mathf.Cos(turn));
                Add("m" + i, Floor(site.center + way * (reach + 14f), eyeHeight), heart, 75f);
                Vector2 rim = site.center + way * (reach + 1f);
                var along = new Vector2(way.y, -way.x);
                Add("b" + i, Floor(rim - along * 14f + way * 4f, 4f), Floor(rim + along * 12f - way * 3f, 0f), 70f);
            }
            var far = new List<KeyValuePair<float, Vector3>>();
            for (int i = 0; i < 24; i++)
            {
                float turn = i * 15f * Mathf.Deg2Rad;
                Vector3 eye = Floor(site.center + new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)) * (reach + 170f), 3f);
                float worst = 0f;
                for (float share = 0.05f; share < 0.8f; share += 0.05f) worst = Mathf.Max(worst, Game.terrain.GetHeight(Mathf.Lerp(eye.x, heart.x, share), Mathf.Lerp(eye.z, heart.z, share)) - Mathf.Lerp(eye.y, heart.y, share));
                far.Add(new KeyValuePair<float, Vector3>(worst, eye));
            }
            far.Sort((a, b) => a.Key.CompareTo(b.Key));
            Add("l0", far[0].Value, heart, 45f);
            KeyValuePair<float, Vector3> other = far.Find(one => Vector3.Angle(one.Value - heart, far[0].Value - heart) > 80f);
            if (other.Value != Vector3.zero) Add("l1", other.Value + Vector3.up * 14f, heart, 45f);
            for (int i = 0; i < 2; i++)
            {
                float turn = (site.yaw + 30f + i * 180f) * Mathf.Deg2Rad;
                Add("a" + i, heart + new Vector3(Mathf.Sin(turn) * reach * 1.25f, reach * 0.95f, Mathf.Cos(turn) * reach * 1.25f), heart, 60f);
            }
            return views;
        }

        static bool Clear(Vector3 eye, Mark goal, AbismoStand stand, float side)
        {
            Vector3 way = stand.World(new Vector3(side * goal.spot.x, goal.spot.y, goal.spot.z)) - eye;
            if (!Physics.Raycast(eye, way.normalized, out RaycastHit hit, way.magnitude, Layers.groundMask, QueryTriggerInteraction.Ignore)) return true;
            Vector3 local = stand.Local(hit.point);
            return goal.Holds(new Vector3(side * local.x, local.y, local.z));
        }

        static string Seen(List<Mark> marks, AbismoStand stand, float side, Vector3 eye, Vector3 look, float field)
        {
            Quaternion back = Quaternion.Inverse(Quaternion.LookRotation((look - eye).sqrMagnitude > 0.01f ? look - eye : Vector3.forward));
            float rise = Mathf.Tan(field * 0.5f * Mathf.Deg2Rad);
            float wide = rise * width / height;
            var found = new List<KeyValuePair<float, string>>();
            foreach (Mark mark in marks)
            {
                Vector3 spot = stand.World(new Vector3(side * mark.spot.x, mark.spot.y, mark.spot.z));
                Vector3 local = back * (spot - eye);
                if (local.z < 0.4f || local.z > 40f || Mathf.Abs(local.x / local.z) > wide * 0.97f || Mathf.Abs(local.y / local.z) > rise * 0.97f || !Clear(eye, mark, stand, side)) continue;
                found.Add(new KeyValuePair<float, string>(local.z / Mathf.Max(0.3f, mark.size), mark.name));
            }
            found.Sort((a, b) => a.Key.CompareTo(b.Key));
            var names = new List<string>();
            foreach (KeyValuePair<float, string> pair in found) if (!names.Contains(pair.Value)) names.Add(pair.Value);
            return string.Join("|", names);
        }
    }
}
