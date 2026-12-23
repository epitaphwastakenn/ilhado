using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot6CLIMA
    {
        static AutoPilot pilot;
        static PlayerAgent player;
        static bool running;
        static int good;
        static int bad;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            pilot = null;
            player = null;
            running = false;
            good = 0;
            bad = 0;
            forced.Clear();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            Mode("climaFotos", Photos);
            Mode("climaPassagem", Passage);
            Mode("climaProva", Prove);
            Mode("climaRaio", Lightning);
            Mode("climaRede", Hosted);
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-climaRede") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var watcher = new GameObject("[Cliente CLIMA]");
            Object.DontDestroyOnLoad(watcher);
            watcher.AddComponent<ClientWatch>();
        }

        class ClientWatch : MonoBehaviour
        {
            bool started;

            void Update()
            {
                if (started || Game.localPlayer == null || !Game.worldReady || Game.isServer) return;
                started = true;
                StartCoroutine(Joined(FindAnyObjectByType<AutoPilot>()));
            }
        }

        static void Mode(string flag, System.Func<IEnumerator> script) => AutoPilot.RegisterMode(flag, (current, agent, t) => Drive(current, agent, t, script));

        static void Drive(AutoPilot current, PlayerAgent agent, float t, System.Func<IEnumerator> script)
        {
            if (t < 1.5f || running) return;
            running = true;
            pilot = current;
            player = agent;
            agent.vitals.godMode = true;
            Adjust();
            current.StartCoroutine(Guard(script()));
        }

        static IEnumerator Guard(IEnumerator script)
        {
            yield return script;
            if (good + bad > 0) Note($"CLIMA total: {good} OK, {bad} FALHA");
            Note("CLIMA concluido");
            if (pilot != null) pilot.Leave();
        }

        static void Note(string text)
        {
            if (pilot != null) pilot.Note(text);
            else Lab.Write(text);
        }

        static void Snap(string name)
        {
            if (pilot != null) pilot.Shot(name);
            else Lab.Photo(name);
        }

        static void Check(bool condition, string text)
        {
            if (condition) good++;
            else bad++;
            Note((condition ? "OK " : "FALHA ") + text);
        }

        static readonly Dictionary<string, string> forced = new Dictionary<string, string>();

        static string Option(string flag, string fallback)
        {
            if (forced.TryGetValue(flag, out string chosen)) return chosen;
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static WeatherSystem weather => WeatherSystem.instance;

        static float[] Numbers(string text)
        {
            string[] parts = text.Split(',');
            var values = new float[parts.Length];
            for (int i = 0; i < parts.Length; i++) values[i] = float.Parse(parts[i], System.Globalization.CultureInfo.InvariantCulture);
            return values;
        }

        static object Shaped(System.Type type, float[] v)
        {
            if (type == typeof(Color)) return new Color(v[0], v[1], v[2], v.Length > 3 ? v[3] : 1f);
            return v[0];
        }

        static void Adjust() => Adjust(Option("-climaAjuste", null));

        internal static void Adjust(string path)
        {
            if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path)) return;
            int count = 0;
            foreach (string raw in System.IO.File.ReadAllLines(path))
            {
                string line = raw.Trim();
                int equal = line.IndexOf('=');
                if (equal < 0 || line.StartsWith("#")) continue;
                string[] key = line.Substring(0, equal).Trim().Split('.');
                float[] values = Numbers(line.Substring(equal + 1).Trim());
                if (key[0] == "tom" && System.Enum.TryParse(key[1], out WeatherKind kind))
                {
                    object tone = WeatherLook.tones[(int)kind];
                    System.Reflection.FieldInfo field = tone.GetType().GetField(key[2]);
                    if (field == null) continue;
                    field.SetValue(tone, Shaped(field.FieldType, values));
                    WeatherLook.tones[(int)kind] = (WeatherLook.Tone)tone;
                    count++;
                }
                else if (key[0] == "mat" && weather.look != null)
                {
                    Material material = weather.look.Find(key[1]);
                    if (material == null || !material.HasProperty(key[2])) continue;
                    if (values.Length == 1) material.SetFloat(key[2], values[0]);
                    else if (key[2].EndsWith("Tint")) material.SetColor(key[2], (Color)Shaped(typeof(Color), values));
                    else material.SetVector(key[2], new Vector4(values[0], values[1], values.Length > 2 ? values[2] : 0f, values.Length > 3 ? values[3] : 0f));
                    count++;
                }
            }
            Note("ajustes aplicados: " + count);
        }

        static void SetClock(string hour)
        {
            WorldState world = Game.world;
            float phase = hour == "tarde" ? 0.9f : hour == "manha" ? 0.12f : 0.42f;
            float time = hour == "noite" ? world.dayLength.Value + 0.5f * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        internal static void Force(WeatherKind kind, float age, float strength = 1f, float heading = 35f)
        {
            weather.ServerBegin(kind == WeatherKind.Clear ? WeatherKind.Fog : kind, strength, 400f, heading);
            if (kind == WeatherKind.Clear) weather.now.Value = default;
            else weather.now.Value = new WeatherNow { kind = kind, start = weather.clock - age, duration = 400f, strength = strength, heading = heading };
        }

        static Vector3 Grounded(Vector3 point)
        {
            point.y = Game.terrain.SurfaceHeight(point.x, point.z);
            return point;
        }

        static float YawTo(Vector3 from, Vector3 to) => Mathf.Atan2(to.x - from.x, to.z - from.z) * Mathf.Rad2Deg;

        internal static bool Seat(string place, out Vector3 position, out float yaw)
        {
            position = Vector3.zero;
            yaw = 0f;
            TerrainGenerator terrain = Game.terrain;
            switch (place)
            {
                case "cidade":
                    if (!Game.pois.TryFind(PoiKind.Town, out PoiInfo town)) return false;
                    position = Grounded(town.position + new Vector3(0.6f, 0f, -1f).normalized * (town.radius * 0.62f));
                    yaw = YawTo(position, town.position);
                    return true;
                case "vila":
                    if (!Game.pois.TryFind(PoiKind.Village, out PoiInfo village)) return false;
                    position = Grounded(village.position + new Vector3(-0.4f, 0f, -1f).normalized * (village.radius * 0.8f));
                    yaw = YawTo(position, village.position);
                    return true;
                case "dentro":
                case "porta": return Indoors(place == "porta", out position, out yaw);
                case "caverna":
                case "gruta":
                    if (terrain.caves.Count == 0) return false;
                    CaveMouth mouth = terrain.caves[0].mouths[0];
                    var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y).normalized;
                    position = mouth.position + outward * (place == "gruta" ? 15f : -7f);
                    position.y = (place == "gruta" ? terrain.SurfaceHeight(position.x, position.z) : terrain.GetHeight(position.x, position.z)) + 0.1f;
                    yaw = Mathf.Atan2(outward.x, outward.z) * Mathf.Rad2Deg + (place == "gruta" ? 180f : 0f);
                    return true;
                case "praia":
                    for (float r = terrain.islandRadius * 0.6f; r < terrain.boundaryRadius; r += 1.5f)
                    {
                        Vector3 at = Quaternion.Euler(0f, 200f, 0f) * Vector3.forward * r;
                        if (terrain.GetHeight(at.x, at.z) > terrain.seaLevel + 0.9f) continue;
                        position = Grounded(at);
                        yaw = 200f + 38f;
                        return true;
                    }
                    return false;
                case "mirante":
                    float best = -1f;
                    for (int i = 0; i < 900; i++)
                    {
                        Vector2 spot = Random.insideUnitCircle * (terrain.islandRadius * 0.6f);
                        float height = terrain.SurfaceHeight(spot.x, spot.y);
                        if (height < best || terrain.GetNormal(spot.x, spot.y).y < 0.86f) continue;
                        best = height;
                        position = new Vector3(spot.x, height, spot.y);
                    }
                    yaw = 35f + 180f;
                    return true;
                case "mata":
                    float thickest = -1f;
                    for (int i = 0; i < 600; i++)
                    {
                        Vector2 spot = Random.insideUnitCircle * (terrain.islandRadius * 0.75f);
                        float forest = terrain.ForestAt(spot.x, spot.y);
                        if (forest <= thickest || terrain.SurfaceHeight(spot.x, spot.y) < terrain.seaLevel + 2f || terrain.GetNormal(spot.x, spot.y).y < 0.95f || Physics.CheckSphere(Grounded(new Vector3(spot.x, 0f, spot.y)) + Vector3.up * 1.6f, 1.1f, Layers.groundMask)) continue;
                        thickest = forest;
                        position = Grounded(new Vector3(spot.x, 0f, spot.y));
                    }
                    yaw = 60f;
                    return true;
                default:
                    foreach (Vector2 site in terrain.buildingSites)
                    {
                        var center = new Vector3(site.x, 0f, site.y);
                        if (Game.pois.IsSafeZone(center)) continue;
                        position = Grounded(center + Vector3.back * 6f);
                        yaw = 10f;
                        return true;
                    }
                    return false;
            }
        }

        static bool Indoors(bool door, out Vector3 position, out float yaw)
        {
            position = Vector3.zero;
            yaw = 0f;
            float best = 0f;
            foreach (PoiLootRoom room in Game.pois.lootRooms)
            {
                if (room.outdoor || room.half.x < 1.6f || room.half.y < 1.6f || !WeatherSystem.Covered(room.center + Vector3.up * 1.6f)) continue;
                foreach (PoiDoorway doorway in Game.pois.doorways)
                {
                    if (doorway.poiIndex != room.poiIndex) continue;
                    Vector3 offset = doorway.position - room.center;
                    if (Mathf.Abs(offset.y) > 1.2f || offset.magnitude > Mathf.Max(room.half.x, room.half.y) + 1f) continue;
                    offset.y = 0f;
                    Vector3 beyond = doorway.position + offset.normalized * 3f + Vector3.up * 1.6f;
                    if (WeatherSystem.Covered(beyond)) continue;
                    float score = room.half.x * room.half.y;
                    if (score <= best) continue;
                    best = score;
                    position = door ? doorway.position - offset.normalized * 1.6f : room.center - offset.normalized * Mathf.Min(1.2f, room.half.x * 0.5f);
                    position.y = room.center.y + 0.1f;
                    yaw = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
                }
            }
            return best > 0f;
        }

        internal static void OpenDoors(Vector3 around)
        {
            WorldDoors doors = WorldDoors.instance;
            if (doors == null) return;
            for (int id = 0; id < doors.states.Count; id++)
            {
                WorldDoor door = Game.pois.DoorAt(id);
                if (door != null && (door.transform.position - around).sqrMagnitude < 64f) doors.states[id] = WorldDoors.opened;
            }
        }

        static IEnumerator Photos()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-climaPrimeira") >= 0 && player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-climaTerceira") >= 0 && !player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            float age = float.Parse(Option("-climaIdade", "90"), System.Globalization.CultureInfo.InvariantCulture);
            int index = 0;
            foreach (string place in Option("-climaLugares", "cidade").Split(','))
            {
                if (!Seat(place, out Vector3 position, out float yaw))
                {
                    Note("sem lugar: " + place);
                    continue;
                }
                player.motor.Teleport(position + Vector3.up * 0.25f, yaw);
                OpenDoors(position);
                Force(WeatherKind.Clear, 0f);
                yield return new WaitForSeconds(3f);
                foreach (string hour in Option("-climaHoras", "dia").Split(','))
                {
                    SetClock(hour);
                    foreach (string name in Option("-climaTipos", "chuva").Split(','))
                    {
                        if (!WeatherPlan.TryParse(name, out WeatherKind kind)) continue;
                        Force(kind, age);
                        yield return new WaitForSeconds(2.6f);
                        Snap($"{index:00}_{place}_{hour}_{name}");
                        index++;
                        yield return new WaitForSeconds(0.25f);
                    }
                }
                Note($"{place}: exposto={Weather.exposure01:0.00} dentro={Game.dayNight.indoor:0.00} caverna={Game.dayNight.caveDarkness:0.00} desenhos={(weather.look != null && weather.look.roofs != null ? weather.look.roofs.drawCount : -1)} neblina={RenderSettings.fogDensity:0.0000}");
            }
        }

        static IEnumerator Passage()
        {
            string name = Option("-climaTipos", "areia").Split(',')[0];
            WeatherPlan.TryParse(name, out WeatherKind kind);
            if (!Seat(Option("-climaLugares", "mirante").Split(',')[0], out Vector3 position, out float yaw)) yield break;
            SetClock(Option("-climaHoras", "dia").Split(',')[0]);
            Force(WeatherKind.Clear, 0f);
            player.motor.Teleport(position + Vector3.up * 0.25f, yaw);
            yield return new WaitForSeconds(3f);
            weather.ServerBegin(kind, 1f, 62f, 35f);
            float step = float.Parse(Option("-climaPasso", "4"), System.Globalization.CultureInfo.InvariantCulture);
            for (float age = 0.5f; age < 115f; age += age < 62f ? step : step * 2f)
            {
                while (weather.age < age) yield return null;
                Snap($"p_{name}_{Mathf.RoundToInt(age * 10f):0000}");
                Note($"t={weather.age:0.0} intensidade={Weather.intensity01:0.00} cobertura={WeatherLook.cover:0.00} aqui={WeatherLook.thick:0.00} neblina={RenderSettings.fogDensity:0.0000}");
            }
        }

        static ResourceNode TreeNear(Vector3 around, float reach)
        {
            var plants = new List<BurnPlant>();
            FireSystem.instance.plants.Near(around, reach, plants);
            ResourceNode best = null;
            float tallest = 0f;
            foreach (BurnPlant plant in plants)
            {
                if (plant.node.kind != ResourceKind.Wood || plant.height < tallest || (plant.position - around).magnitude < 9f || plant.node.isDepleted) continue;
                tallest = plant.height;
                best = plant.node;
            }
            return best;
        }

        static IEnumerator Lightning()
        {
            string hour = Option("-climaHoras", "noite").Split(',')[0];
            if (!Seat(Option("-climaLugares", "mata").Split(',')[0], out Vector3 position, out _)) yield break;
            ResourceNode tree = TreeNear(position, 70f);
            if (tree == null)
            {
                Note("sem árvore");
                yield break;
            }
            Vector3 foot = tree.transform.position;
            Vector3 stand = foot;
            for (int i = 0; i < 24; i++)
            {
                Vector3 candidate = Grounded(foot + Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward * 24f);
                if (candidate.y < Game.terrain.seaLevel + 0.5f || Physics.Linecast(candidate + Vector3.up * 1.7f, foot + Vector3.up * 4f, Layers.groundMask)) continue;
                stand = candidate;
                break;
            }
            player.motor.Teleport(stand + Vector3.up * 0.2f, YawTo(stand, foot));
            player.motor.AddRecoil(9f, 0f);
            SetClock(hour);
            Force(WeatherKind.Storm, 70f);
            yield return new WaitForSeconds(3f);
            weather.ServerStrike(tree);
            float begun = Time.time;
            float[] moments = { 0.9f, 1.5f, 1.72f, 1.76f, 1.8f, 1.86f, 1.94f, 2.05f, 2.3f, 2.8f, 4f, 7f, 11f };
            for (int i = 0; i < moments.Length; i++)
            {
                while (Time.time - begun < moments[i]) yield return null;
                Snap($"raio_{i:00}_{Mathf.RoundToInt(moments[i] * 100f):0000}");
            }
            Note($"raios={weather.strikeCount} queimando={FireSystem.Charred(tree.nodeId)}");
        }

        static IEnumerator Prove()
        {
            Biome biome = Game.terrain.biome;
            WeatherKind[] kinds = System.Array.FindAll(WeatherPlan.KindsFor(biome), one => one != WeatherKind.Tornado);
            var counts = new int[9];
            bool mildOnly = true;
            for (int i = 0; i < 4000; i++)
            {
                WeatherKind picked = WeatherPlan.Pick(biome, WeatherKind.Clear, false, true, (i + 0.5f) / 4000f);
                counts[(int)picked]++;
                if (WeatherPlan.Of(WeatherPlan.Pick(biome, WeatherKind.Clear, true, true, (i + 0.5f) / 4000f)).severe) mildOnly = false;
            }
            int allowed = 0;
            foreach (WeatherKind kind in kinds) allowed += counts[(int)kind];
            allowed += counts[(int)WeatherKind.Tornado];
            string shares = string.Empty;
            foreach (WeatherKind kind in kinds) shares += $" {kind}={counts[(int)kind] / 40f:0}%";
            Check(allowed == 4000 && mildOnly, $"sorteio do bioma {biome}:{shares}; primeiro dia sem evento severo={mildOnly}");
            Seat("campo", out Vector3 field, out float yaw);
            bool sheltered = Seat("dentro", out Vector3 room, out float roomYaw);
            SetClock("dia");
            foreach (WeatherKind kind in kinds)
            {
                WeatherTraits traits = WeatherPlan.Of(kind);
                Force(kind, 60f);
                player.motor.Teleport(field + Vector3.up * 0.2f, yaw);
                yield return new WaitForSeconds(2.4f);
                while (weather.strength < 0.999f) yield return null;
                float hunger = WeatherSystem.HungerFor(player);
                float thirst = WeatherSystem.ThirstFor(player);
                Check(Weather.kind == kind && Weather.intensity01 > 0.98f && Mathf.Abs(Weather.visionScale - traits.vision) < 0.02f && Mathf.Abs(Weather.noiseScale - traits.noise) < 0.02f && Mathf.Abs(Weather.fireSpreadScale - traits.fire) < 0.03f, $"{traits.title}: visao x{Weather.visionScale:0.00} som x{Weather.noiseScale:0.00} fogo x{Weather.fireSpreadScale:0.00} aderencia x{Weather.gripScale:0.00} planta x{Weather.growthScale:0.0} voo {Weather.flightShake:0.00}");
                Check(Weather.exposure01 > 0.98f && Mathf.Abs(Weather.strideScale - traits.stride) < 0.02f && Mathf.Abs(hunger - traits.hunger) < 0.03f && Mathf.Abs(thirst - traits.thirst) < 0.03f, $"  ao relento: passo x{Weather.strideScale:0.00} fome x{hunger:0.00} sede x{thirst:0.00}");
                if (!sheltered) continue;
                player.motor.Teleport(room, roomYaw);
                yield return new WaitForSeconds(2.4f);
                hunger = WeatherSystem.HungerFor(player);
                thirst = WeatherSystem.ThirstFor(player);
                Check(Weather.exposure01 < 0.02f && Weather.strideScale > 0.99f && hunger < 1.02f && thirst < 1.02f, $"  sob um teto: exposicao {Weather.exposure01:0.00} passo x{Weather.strideScale:0.00} fome x{hunger:0.00} sede x{thirst:0.00}");
            }
            if (biome == Biome.Desert) yield return ProveShade();
            if (Game.terrain.caves.Count > 0 && Seat("caverna", out Vector3 cave, out float caveYaw))
            {
                player.motor.Teleport(cave, caveYaw);
                yield return new WaitForSeconds(2.4f);
                Check(Weather.exposure01 < 0.02f, $"na caverna: exposicao {Weather.exposure01:0.00}");
            }
            player.motor.Teleport(field + Vector3.up * 0.2f, yaw);
            Force(kinds[0], 47f, 0.8f, 123f);
            yield return new WaitForSeconds(0.5f);
            WorldSave captured = null;
            System.Action<WorldSave> capture = save => captured = save;
            Game.save.capturing += capture;
            Game.save.SaveSilently();
            Game.save.capturing -= capture;
            string state = captured != null ? captured.weatherState : null;
            Force(WeatherKind.Clear, 0f);
            yield return new WaitForSeconds(0.4f);
            bool cleared = Weather.kind == WeatherKind.Clear && Weather.visionScale == 1f && Weather.strideScale == 1f;
            weather.ServerRestore(state, false);
            yield return new WaitForSeconds(0.4f);
            Check(cleared && Weather.kind == kinds[0] && Mathf.Abs(weather.age - 48f) < 1.5f && Mathf.Abs(weather.now.Value.heading - 123f) < 0.1f, $"salvo e retomado: {state} -> {Weather.kind} idade {weather.age:0.0}");
            weather.now.Value = default;
            weather.ServerRestore(null, false);
            double wait = weather.nextEventAt - weather.clock;
            Check(wait > 100.0 && wait < 280.0, $"mundo antigo sem clima salvo: primeiro evento em {wait:0} s");
            yield return ProveLightning(field, yaw);
        }

        static IEnumerator ProveShade()
        {
            Force(WeatherKind.Heat, 60f);
            BurnPlant best = default;
            foreach (ResourceNode node in Game.terrain.resourceNodes)
            {
                if (node.kind != ResourceKind.Wood || !FireSystem.instance.plants.TryGet(node.nodeId, out BurnPlant plant) || plant.height < 3.5f || plant.crown < best.crown) continue;
                best = plant;
            }
            if (best.node == null) yield break;
            Vector3 toSun = -Game.dayNight.sun.transform.forward;
            Vector3 middle = best.position + Vector3.up * (best.height * 0.76f);
            Vector3 spot = middle - toSun * ((middle.y - best.position.y - 1.6f) / Mathf.Max(0.2f, toSun.y));
            player.motor.Teleport(Grounded(spot) + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(2.6f);
            float shaded = Weather.exposure01;
            Snap("sombra");
            player.motor.Teleport(Grounded(spot + new Vector3(best.crown + 9f, 0f, best.crown + 9f)) + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(2.6f);
            Check(shaded < 0.05f, $"sombra da copa de {best.node.name}: exposicao {shaded:0.00}, ao lado {Weather.exposure01:0.00}");
        }

        static IEnumerator ProveLightning(Vector3 field, float yaw)
        {
            if (Game.terrain.biome != Biome.Island) yield break;
            Force(WeatherKind.Storm, 60f);
            ResourceNode tree = TreeNear(field, 90f);
            if (tree == null) yield break;
            Vector3 foot = tree.transform.position;
            Vector3 near = Grounded(foot + Vector3.right * 2.4f);
            Enemy victim = Game.enemies.ServerSpawn("gosma", near, 1f);
            Enemy far = Game.enemies.ServerSpawn("gosma", Grounded(foot + Vector3.right * 14f), 1f);
            yield return new WaitForSeconds(0.3f);
            float before = victim != null ? victim.health.Value : 0f;
            float beforeFar = far != null ? far.health.Value : 0f;
            int strikes = weather.strikeCount;
            double called = weather.clock;
            Check(weather.ServerStrike(tree), "raio marcado na árvore " + tree.name);
            double waited = 0.0;
            while (!FireSystem.Charred(tree.nodeId) && waited < 5.0)
            {
                yield return null;
                waited = weather.clock - called;
            }
            Check(waited > WeatherSystem.omenSeconds - 0.05 && waited < 4.0, $"aviso de {waited:0.00} s antes do raio");
            float after = victim != null && victim.IsSpawned ? victim.health.Value : 0f;
            float afterFar = far != null && far.IsSpawned ? far.health.Value : 0f;
            Check(weather.strikeCount > strikes && FireSystem.Charred(tree.nodeId), "raio caiu e a árvore pegou fogo");
            Check(after < before && Mathf.Approximately(afterFar, beforeFar), $"dano perto {before - after:0.0}, a 14 m {beforeFar - afterFar:0.0}");
        }

        static IEnumerator Hosted()
        {
            SetClock("dia");
            WeatherKind kind = WeatherPlan.KindsFor(Game.terrain.biome)[1];
            Force(kind, 5f);
            for (int i = 0; i < 9; i++)
            {
                yield return new WaitForSeconds(8f);
                Note($"anfitriao t={weather.clock:0.0} {Weather.kind} {Weather.intensity01:0.000} idade {weather.age:0.0} rumo {weather.now.Value.heading:0}");
            }
        }

        static IEnumerator Joined(AutoPilot client)
        {
            for (int i = 0; i < 6; i++)
            {
                yield return new WaitForSeconds(7f);
                if (weather == null) client.Note("cliente sem sistema de clima");
                else client.Note($"cliente t={weather.clock:0.0} {Weather.kind} {Weather.intensity01:0.000} idade {weather.age:0.0} rumo {weather.now.Value.heading:0} passo x{Weather.strideScale:0.00} exposto {Weather.exposure01:0.00}");
            }
        }
    }
}
