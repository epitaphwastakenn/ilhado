using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilotX
    {
        struct Scene
        {
            public string name;
            public string bossId;
            public float duration;
        }

        static readonly List<Scene> scenes = new List<Scene>();
        static readonly List<StructurePiece> baseline = new List<StructurePiece>();
        static int sceneIndex;
        static float sceneStart;
        static bool prepared;
        static Vector3 focus;
        static Vector3 bossStart;
        static Vector3 viewSide;
        static float peakLift;
        static float worstFrame;
        static float frameSum;
        static int frameCount;
        static int felledAtStart;
        static int lastShotFrame = -10;
        static int quietFrame = -10;
        static float worstAt;
        static int spikes;
        static int lastFelled;
        static int fellShots;
        static float fellShotAt = -1f;
        static readonly float[] arenaMarks = { 3.6f, 8f };
        static readonly float[] sceneMarks = { 1.2f, 7f, 13f, 19f, 25f, 31f, 37f };
        static readonly System.Diagnostics.Stopwatch watch = new System.Diagnostics.Stopwatch();
        static readonly Collider[] touching = new Collider[64];
        static float clipCheckAt;
        static float worstClip;
        static string worstClipWhat;
        static int clipSamples;
        static int clipHits;
        static float worstLow;
        static int lowHits;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            scenes.Clear();
            baseline.Clear();
            sceneIndex = 0;
            sceneStart = 0f;
            prepared = false;
            worstFrame = 0f;
            frameSum = 0f;
            frameCount = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("bossWorld", Run);
        }

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t > 1.5f && pilot.Once("xKit")) pilot.GiveKit(player);
            if (t > 3f && pilot.Once("xEquip")) pilot.EquipAll(player);
            if (t < 5f) return;
            if (pilot.Once("xPlan")) Plan(pilot);
            if (BossAlive() != null && Time.frameCount - lastShotFrame > 2 && Time.frameCount > quietFrame)
            {
                float frame = Time.unscaledDeltaTime;
                if (frame > worstFrame) worstAt = t;
                if (frame > 0.05f && spikes++ < 12)
                {
                    BossBase spiking = BossAlive();
                    pilot.Note($"  pico {frame * 1000f:0}ms aos {t:0.0}s: {spiking.bossId} estado {spiking.animState.Value} no ar {spiking.isAirborne}");
                }
                worstFrame = Mathf.Max(worstFrame, frame);
                frameSum += frame;
                frameCount++;
            }
            if (sceneIndex >= scenes.Count)
            {
                if (pilot.Once("xSummary")) Summary(pilot);
                if (t > sceneStart + 2f) pilot.Leave();
                return;
            }
            Scene scene = scenes[sceneIndex];
            if (!prepared)
            {
                prepared = true;
                sceneStart = t;
                peakLift = 0f;
                worstClip = 0f;
                worstClipWhat = null;
                clipSamples = 0;
                clipHits = 0;
                worstLow = 0f;
                lowHits = 0;
                clipCheckAt = 0f;
                fellShots = 0;
                fellShotAt = -1f;
                lastFelled = Game.resources != null ? Game.resources.depletedNodes.Count : 0;
                watch.Restart();
                Prepare(pilot, player, scene);
                watch.Stop();
                quietFrame = Time.frameCount + 4;
                pilot.Note($"  preparo de {scene.name} levou {watch.Elapsed.TotalMilliseconds:0}ms");
                return;
            }
            float local = t - sceneStart;
            Tick(pilot, player, scene, local);
            if (local < scene.duration) return;
            watch.Restart();
            Finish(pilot, scene);
            watch.Stop();
            pilot.Note($"  morte e baú levaram {watch.Elapsed.TotalMilliseconds:0}ms");
            quietFrame = Time.frameCount + 4;
            sceneIndex++;
            prepared = false;
            sceneStart = t;
        }

        static void Plan(AutoPilot pilot)
        {
            scenes.Clear();
            string filter = Argument("-bossScene");
            string[] ids = BossIds(pilot.mapNumber);
            Add(filter, "arena", ids[0], 9f);
            Add(filter, "vila", ids[0], 30f);
            Add(filter, "vila", ids.Length > 2 ? ids[2] : ids[0], 30f);
            Add(filter, "vila", ids[1], 26f);
            Add(filter, "base", ids.Length > 1 ? ids[1] : ids[0], 40f);
            Add(filter, "floresta", ids.Length > 2 ? ids[2] : ids[0], 28f);
            if (ids.Length > 3) Add(filter, "floresta", ids[3], 24f);
            pilot.Note("cenas de chefes: " + scenes.Count);
        }

        static void Add(string filter, string name, string bossId, float duration)
        {
            if (!string.IsNullOrEmpty(filter) && !filter.Contains(name)) return;
            scenes.Add(new Scene { name = name, bossId = bossId, duration = duration });
        }

        static string[] BossIds(int map)
        {
            switch (map)
            {
                case 1: return new[] { "golem_gelo", "lobo_alfa", "yeti_tita", "cervo_boreal" };
                case 2: return new[] { "mecha_bandido", "escorpiao_imperador", "verme_areia", "farao_lich" };
                case 3: return new[] { "dragao_geodo", "rei_oco", "medusa_lume", "fortaleza_viva" };
                default: return new[] { "arvore_ancia", "caranguejo_colossal", "rei_gosma", "galeao_maldito" };
                case 3: return Game.world != null && Game.world.map != null && Game.world.map.bosses.Length > 0 ? Game.world.map.bosses : new[] { "rei_oco" };
            }
        }

        static void Prepare(AutoPilot pilot, PlayerAgent player, Scene scene)
        {
            switch (scene.name)
            {
                case "arena":
                    PrepareArena(pilot, player, scene);
                    break;
                case "vila":
                    PrepareVillage(pilot, player, scene);
                    break;
                case "base":
                    PrepareBase(pilot, player, scene);
                    break;
                default:
                    PrepareForest(pilot, player, scene);
                    break;
            }
        }

        static void PrepareArena(AutoPilot pilot, PlayerAgent player, Scene scene)
        {
            focus = Game.pois.bossArena;
            Vector3 stand = focus + new Vector3(0f, 0f, -26f);
            stand.y = BossWorld.SurfaceHeight(stand, 4f) + 0.3f;
            player.ServerTeleport(stand, 0f);
            BossBase boss = Game.bosses.ServerSpawnDebug(scene.bossId, focus);
            bossStart = boss != null ? boss.transform.position : focus;
            viewSide = new Vector3(0.7f, 0f, -0.7f);
            pilot.Note($"arena: {scene.bossId} em {Describe(boss)} (centro {focus})");
        }

        static void PrepareVillage(AutoPilot pilot, PlayerAgent player, Scene scene)
        {
            if (!FindSettlement(out PoiInfo poi) || !FindRoof(poi, out Vector3 roof))
            {
                pilot.Note("vila: nenhum telhado encontrado");
                return;
            }
            focus = roof;
            Vector3 inward = poi.position - roof;
            inward.y = 0f;
            inward = inward.sqrMagnitude > 1f ? inward.normalized : Vector3.forward;
            Vector3 spawn = roof + inward * (poi.radius + 16f);
            player.ServerTeleport(roof + Vector3.up * 0.4f, 0f);
            BossBase boss = Game.bosses.ServerSpawnDebug(scene.bossId, spawn, poi.position);
            bossStart = boss != null ? boss.transform.position : spawn;
            viewSide = Vector3.Cross(Vector3.up, (bossStart - roof).normalized);
            if (viewSide.sqrMagnitude < 0.01f) viewSide = Vector3.right;
            pilot.Note($"vila {poi.name} ({poi.kind}): jogador no telhado {roof.y - BossWorld.TerrainHeight(roof):0.0}m, {scene.bossId} em {Describe(boss)}");
        }

        static void PrepareBase(AutoPilot pilot, PlayerAgent player, Scene scene)
        {
            if (!FindClearing(out Vector3 site))
            {
                pilot.Note("base: nenhuma clareira livre");
                return;
            }
            focus = site;
            Vector3 forward = Vector3.forward;
            Vector3 right = Vector3.right;
            Vector3 origin = site;
            player.ServerTeleport(new Vector3(origin.x, BossWorld.TerrainHeight(origin) + 0.4f, origin.z) - forward * 6f, 0f);
            Physics.SyncTransforms();
            int placed = 0;
            placed += Place(pilot, player, "fundacao_madeira", origin, 0f);
            placed += Place(pilot, player, "fundacao_madeira", origin + right * 3f, 0f);
            placed += Place(pilot, player, "fundacao_madeira", origin + forward * 3f, 0f);
            placed += Place(pilot, player, "fundacao_madeira", origin + right * 3f + forward * 3f, 0f);
            placed += Place(pilot, player, "fundacao_metal", origin - right * 3f, 0f);
            player.ServerTeleport(new Vector3(origin.x + 1.5f, BossWorld.TerrainHeight(origin) + 1.2f, origin.z + 1.5f), 0f);
            Physics.SyncTransforms();
            Vector3 c00 = origin;
            Vector3 c10 = origin + right * 3f;
            Vector3 c01 = origin + forward * 3f;
            Vector3 c11 = origin + right * 3f + forward * 3f;
            Vector3 cm = origin - right * 3f;
            placed += Place(pilot, player, "parede_madeira", c00 - forward * 1.4f, 0f);
            placed += Place(pilot, player, "parede_madeira", c10 - forward * 1.4f, 0f);
            placed += Place(pilot, player, "parede_madeira", c10 + right * 1.4f, 90f);
            placed += Place(pilot, player, "parede_madeira", c11 + right * 1.4f, 90f);
            placed += Place(pilot, player, "parede_pedra", c01 + forward * 1.4f, 0f);
            placed += Place(pilot, player, "batente_madeira", c11 + forward * 1.4f, 0f);
            placed += Place(pilot, player, "parede_madeira", c01 - right * 1.4f, 90f);
            placed += Place(pilot, player, "parede_metal", c00 - right * 1.4f, 90f);
            placed += Place(pilot, player, "parede_metal", cm - forward * 1.4f, 0f);
            placed += Place(pilot, player, "parede_metal", cm + forward * 1.4f, 0f);
            placed += Place(pilot, player, "parede_metal", cm - right * 1.4f, 90f);
            Physics.SyncTransforms();
            placed += Place(pilot, player, "piso_madeira", c00, 0f);
            placed += Place(pilot, player, "piso_madeira", c10, 0f);
            placed += Place(pilot, player, "piso_madeira", c01, 0f);
            placed += Place(pilot, player, "piso_madeira", c11, 0f);
            placed += Place(pilot, player, "piso_metal", cm, 0f);
            CaptureBase();
            Vector3 spawn = site + right * 1.5f + forward * 30f;
            BossBase boss = Game.bosses.ServerSpawnDebug(scene.bossId, spawn);
            bossStart = boss != null ? boss.transform.position : spawn;
            viewSide = Vector3.right;
            pilot.Note($"base em {site}: {placed} peças construídas ({baseline.Count} vivas), {scene.bossId} em {Describe(boss)}");
        }

        static void PrepareForest(AutoPilot pilot, PlayerAgent player, Scene scene)
        {
            if (!FindForest(out Vector3 grove, out int trees))
            {
                pilot.Note("floresta: nenhum bosque encontrado");
                return;
            }
            focus = grove;
            Vector3 across = grove.x * grove.x + grove.z * grove.z > 1f ? new Vector3(-grove.x, 0f, -grove.z).normalized : Vector3.forward;
            Vector3 stand = grove + across * 26f;
            stand.y = BossWorld.SurfaceHeight(stand, 3f) + 0.4f;
            player.ServerTeleport(stand, 0f);
            Vector3 spawn = grove - across * 26f;
            BossBase boss = Game.bosses.ServerSpawnDebug(scene.bossId, spawn);
            bossStart = boss != null ? boss.transform.position : spawn;
            viewSide = Vector3.Cross(Vector3.up, across);
            felledAtStart = Game.resources != null ? Game.resources.depletedNodes.Count : 0;
            pilot.Note($"floresta em {grove}: {trees} árvores, {scene.bossId} em {Describe(boss)}");
        }

        static void Tick(AutoPilot pilot, PlayerAgent player, Scene scene, float local)
        {
            BossBase boss = BossAlive();
            if (boss != null && !boss.isAirborne)
            {
                Vector3 position = boss.transform.position;
                float lift = position.y - boss.hoverHeight - BossWorld.TerrainHeight(position);
                if (lift > peakLift + 0.05f)
                {
                    bool report = Mathf.Floor(lift) > Mathf.Floor(peakLift) && lift > 1f;
                    peakLift = lift;
                    if (report) pilot.Note($"  {scene.bossId} de pé a {lift:0.0}m sobre o terreno em {Round(position)}");
                }
            }
            string label = $"x{pilot.mapNumber}_{sceneIndex}_{scene.name}_{Short(scene.bossId)}";
            if (boss != null && local >= clipCheckAt && local > 3f)
            {
                clipCheckAt = local + 0.5f;
                MeasureClipping(boss);
            }
            if (Game.resources != null && boss != null)
            {
                int felled = Game.resources.depletedNodes.Count;
                if (felled > lastFelled && fellShots < 3 && fellShotAt < 0f) fellShotAt = local + 0.6f;
                lastFelled = Mathf.Max(lastFelled, felled);
                if (fellShotAt > 0f && local >= fellShotAt)
                {
                    fellShotAt = -1f;
                    fellShots++;
                    Vector3 at = boss.transform.position;
                    at.y = Mathf.Max(at.y, BossWorld.TerrainHeight(at));
                    float size = Mathf.Max(boss.height, boss.radius * 2f);
                    Vector3 side = Quaternion.Euler(0f, 50f, 0f) * -boss.transform.forward;
                    pilot.DroneShot($"{label}_queda{fellShots}", at + side * (size * 1.3f + 10f) + Vector3.up * (size * 0.5f + 3f), at + Vector3.up * size * 0.3f, 60f, 900f);
                    lastShotFrame = Time.frameCount;
                }
            }
            float[] marks = scene.name == "arena" ? arenaMarks : sceneMarks;
            for (int i = 0; i < marks.Length; i++)
            {
                if (local < marks[i] || marks[i] > scene.duration || !pilot.Once(label + "_" + i)) continue;
                Frame(pilot, label + "_" + i, boss, scene);
                if (scene.name == "base") pilot.Note($"  t={local:0}s peças vivas: {AliveBase()}/{baseline.Count}");
                if (scene.name == "floresta" && Game.resources != null) pilot.Note($"  t={local:0}s árvores derrubadas: {Game.resources.depletedNodes.Count - felledAtStart}");
            }
        }

        static void Frame(AutoPilot pilot, string name, BossBase boss, Scene scene)
        {
            Vector3 subject = boss != null ? boss.transform.position : bossStart;
            subject.y = Mathf.Max(subject.y, BossWorld.TerrainHeight(subject));
            float size = boss != null ? Mathf.Max(boss.height, boss.radius * 2f) : 12f;
            Vector3 middle = Vector3.Lerp(subject, focus, scene.name == "arena" ? 0.25f : 0.4f);
            float span = Mathf.Max(BossBase.PlanarDistance(subject, focus) * 0.9f, size * 1.6f) + (scene.name == "base" ? 4f : 14f);
            Vector3 camera = middle + viewSide * span + Vector3.up * (size * 0.65f + span * 0.42f);
            Vector3 look = middle + Vector3.up * (size * 0.35f);
            pilot.DroneShot(name, camera, look, 55f, 900f);
            lastShotFrame = Time.frameCount;
            if (boss == null) return;
            Vector3 near = subject - viewSide * (size * 1.5f + 9f) + (subject - focus).normalized * size * 0.4f + Vector3.up * (size * 0.55f + 4f);
            pilot.DroneShot(name + "p", near, subject + Vector3.up * size * 0.4f, 60f, 900f);
        }

        static void Finish(AutoPilot pilot, Scene scene)
        {
            BossBase boss = BossAlive();
            string where = boss != null ? Describe(boss) : "morto/ausente";
            pilot.Note($"fim {scene.name} {scene.bossId}: chefe {where}, maior altura sobre o terreno {peakLift:0.0}m");
            pilot.Note($"  interpenetração com paredes/telhados: {clipHits}/{clipSamples} amostras acima de 0.25m, pior {worstClip:0.00}m{(worstClipWhat != null ? " em " + worstClipWhat : string.Empty)}");
            pilot.Note($"  pisando sobre objetos baixos (cercas, carros, varandas): {lowHits}/{clipSamples} amostras, pior {worstLow:0.00}m");
            if (scene.name == "base") pilot.Note($"  base: {AliveBase()}/{baseline.Count} peças sobreviveram");
            if (scene.name == "floresta" && Game.resources != null) pilot.Note($"  árvores derrubadas: {Game.resources.depletedNodes.Count - felledAtStart}");
            if (boss == null) return;
            boss.ServerKill();
            BossChest[] chests = Object.FindObjectsByType<BossChest>();
            for (int i = 0; i < chests.Length; i++)
            {
                Vector3 spot = chests[i].transform.position;
                if (BossBase.PlanarDistance(spot, boss.transform.position) < 30f) pilot.Note($"  baú em {Round(spot)}, {spot.y - BossWorld.TerrainHeight(spot):0.00}m sobre o terreno");
            }
        }

        static void Summary(AutoPilot pilot)
        {
            float average = frameCount > 0 ? frameSum / frameCount : 0f;
            pilot.Note($"quadros com chefe: {frameCount}, médio {average * 1000f:0.0}ms ({(average > 0f ? 1f / average : 0f):0} fps), pior {worstFrame * 1000f:0.0}ms aos {worstAt:0.0}s");
        }

        static void MeasureClipping(BossBase boss)
        {
            if (boss.isAirborne || boss.animState.Value == BossBase.animDead) return;
            Physics.SyncTransforms();
            clipSamples++;
            float sampleWorst = 0f;
            float sampleLow = 0f;
            string sampleWhat = null;
            float feet = boss.transform.position.y - boss.hoverHeight;
            float step = Mathf.Clamp(boss.height * 0.12f, 0.9f, 1.6f) + boss.hoverHeight;
            Collider[] parts = boss.GetComponentsInChildren<Collider>();
            for (int i = 0; i < parts.Length; i++)
            {
                Collider part = parts[i];
                if (part == null || !part.enabled || part.isTrigger) continue;
                Bounds bounds = part.bounds;
                int count = Physics.OverlapBoxNonAlloc(bounds.center, bounds.extents, touching, Quaternion.identity, BossWorld.surfaceMask, QueryTriggerInteraction.Ignore);
                for (int k = 0; k < count; k++)
                {
                    Collider other = touching[k];
                    if (!BossWorld.IsStatic(BossWorld.Classify(other))) continue;
                    if (!Physics.ComputePenetration(part, part.transform.position, part.transform.rotation, other, other.transform.position, other.transform.rotation, out _, out float depth)) continue;
                    float top = other.bounds.max.y - feet;
                    if (top < step + 0.2f)
                    {
                        sampleLow = Mathf.Max(sampleLow, depth);
                        continue;
                    }
                    if (depth <= sampleWorst) continue;
                    sampleWorst = depth;
                    sampleWhat = $"{part.name} x {(other.transform.parent != null ? other.transform.parent.name + "/" : string.Empty)}{other.name} (topo {top:0.0}m acima dos pés)";
                }
            }
            if (sampleWorst > 0.25f) clipHits++;
            if (sampleLow > 0.25f) lowHits++;
            worstLow = Mathf.Max(worstLow, sampleLow);
            if (sampleWorst <= worstClip) return;
            worstClip = sampleWorst;
            worstClipWhat = sampleWhat;
        }

        static BossBase BossAlive()
        {
            IReadOnlyList<BossBase> list = BossBase.all;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null && list[i].IsSpawned && list[i].isAlive) return list[i];
            }
            return null;
        }

        static string Describe(BossBase boss)
        {
            if (boss == null) return "falhou";
            Vector3 position = boss.transform.position;
            float lift = position.y - boss.hoverHeight - BossWorld.TerrainHeight(position);
            Vector2 foot = boss.footprintHalf;
            return $"{Round(position)} (altura {lift:0.0}m, corpo {foot.x * 2f:0.0}x{foot.y * 2f:0.0}m)";
        }

        static string Round(Vector3 value) => $"({value.x:0},{value.y:0.0},{value.z:0})";

        static string Short(string id)
        {
            int cut = id.IndexOf('_');
            return cut > 0 ? id.Substring(0, cut) : id;
        }

        static bool FindSettlement(out PoiInfo found)
        {
            found = default;
            if (Game.pois == null) return false;
            foreach (string name in new[] { "Village", "Town", "Military", "Cabin", "Camp" })
            {
                if (!System.Enum.TryParse(name, out PoiKind kind)) continue;
                IReadOnlyList<PoiInfo> list = Game.pois.pois;
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].kind != kind || !FindRoof(list[i], out _)) continue;
                    found = list[i];
                    return true;
                }
            }
            return false;
        }

        static bool FindRoof(PoiInfo poi, out Vector3 roof)
        {
            roof = poi.position;
            float best = float.MaxValue;
            float reach = Mathf.Max(10f, poi.radius);
            for (float x = -reach; x <= reach; x += 2f)
            {
                for (float z = -reach; z <= reach; z += 2f)
                {
                    if (x * x + z * z > reach * reach) continue;
                    Vector3 point = poi.position + new Vector3(x, 0f, z);
                    if (!RoofAt(point, out float top)) continue;
                    if (!RoofAt(point + new Vector3(1.6f, 0f, 0f), out float a) || !RoofAt(point - new Vector3(1.6f, 0f, 0f), out float b)) continue;
                    if (!RoofAt(point + new Vector3(0f, 0f, 1.6f), out float c) || !RoofAt(point - new Vector3(0f, 0f, 1.6f), out float d)) continue;
                    if (Mathf.Max(Mathf.Abs(a - top), Mathf.Abs(b - top), Mathf.Abs(c - top), Mathf.Abs(d - top)) > 1.4f) continue;
                    float score = Mathf.Sqrt(x * x + z * z) - top * 0.5f;
                    if (score >= best) continue;
                    best = score;
                    roof = new Vector3(point.x, top, point.z);
                }
            }
            return best < float.MaxValue;
        }

        static bool RoofAt(Vector3 point, out float top)
        {
            float floor = BossWorld.TerrainHeight(point);
            top = floor;
            if (!BossWorld.TryElevated(new Vector3(point.x, floor, point.z), 12f, floor + 2.6f, out float height)) return false;
            if (height - floor > 8.5f) return false;
            top = height;
            return true;
        }

        static bool FindClearing(out Vector3 site)
        {
            site = Vector3.zero;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || Game.pois == null) return false;
            Vector3 arena = Game.pois.bossArena;
            float best = float.MaxValue;
            IReadOnlyList<Vector2> clearings = terrain.buildingSites;
            for (int i = 0; i < clearings.Count; i++)
            {
                var point = new Vector3(clearings[i].x, 0f, clearings[i].y);
                point.y = terrain.GetHeight(point.x, point.z);
                if (Game.pois.IsInsidePoi(point, 25f) || BossBase.PlanarDistance(point, arena) < 70f) continue;
                if (terrain.GetNormal(point.x, point.z).y < 0.95f || !terrain.IsLand(point.x, point.z)) continue;
                float score = BossBase.PlanarDistance(point, arena);
                if (score >= best) continue;
                best = score;
                site = point;
            }
            if (best < float.MaxValue) return true;
            for (int attempt = 0; attempt < 400; attempt++)
            {
                float angle = attempt * 2.399f;
                float distance = terrain.islandRadius * (0.2f + 0.6f * ((attempt * 0.618f) % 1f));
                var point = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                point.y = terrain.GetHeight(point.x, point.z);
                if (!terrain.IsLand(point.x, point.z) || Game.pois.IsInsidePoi(point, 25f) || BossBase.PlanarDistance(point, arena) < 70f) continue;
                if (terrain.GetNormal(point.x, point.z).y < 0.97f) continue;
                site = point;
                return true;
            }
            return false;
        }

        static bool FindForest(out Vector3 grove, out int trees)
        {
            grove = Vector3.zero;
            trees = 0;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || Game.pois == null) return false;
            Vector3 arena = Game.pois.bossArena;
            var cells = new Dictionary<long, int>();
            IReadOnlyList<ResourceNode> nodes = terrain.resourceNodes;
            for (int i = 0; i < nodes.Count; i++)
            {
                ResourceNode node = nodes[i];
                if (node == null || node.kind != ResourceKind.Wood || node.isDepleted) continue;
                Vector3 p = node.transform.position;
                long key = ((long)Mathf.FloorToInt(p.x / 26f) << 32) ^ (uint)Mathf.FloorToInt(p.z / 26f);
                cells.TryGetValue(key, out int count);
                cells[key] = count + 1;
            }
            long bestKey = 0;
            foreach (KeyValuePair<long, int> pair in cells)
            {
                var center = new Vector3(((int)(pair.Key >> 32) + 0.5f) * 26f, 0f, ((int)(pair.Key & 0xffffffff) + 0.5f) * 26f);
                if (Game.pois.IsInsidePoi(center, 30f) || BossBase.PlanarDistance(center, arena) < 60f || !terrain.IsLand(center.x, center.z)) continue;
                if (terrain.GetNormal(center.x, center.z).y < 0.9f) continue;
                if (pair.Value <= trees || (pair.Value == trees && pair.Key > bestKey)) continue;
                trees = pair.Value;
                bestKey = pair.Key;
                grove = center;
            }
            if (trees == 0) return false;
            grove.y = terrain.GetHeight(grove.x, grove.z);
            return true;
        }

        static int Place(AutoPilot pilot, PlayerAgent player, string id, Vector3 point, float yaw)
        {
            BuildingSystem building = Game.building;
            BuildCatalog catalog = Game.data != null ? Game.data.buildCatalog : null;
            BuildPiece piece = catalog != null ? catalog.Find(id) : null;
            if (building == null || piece == null)
            {
                pilot.Note("peça indisponível: " + id);
                return 0;
            }
            var ray = new Ray(new Vector3(point.x, BossWorld.TerrainHeight(point) + 12f, point.z), Vector3.down);
            if (!building.TrySnap(piece, ray, yaw, out Vector3 position, out Quaternion rotation))
            {
                pilot.Note("sem encaixe para " + id);
                return 0;
            }
            if (building.ServerBuild(piece, position, rotation, player, out string reason))
            {
                Physics.SyncTransforms();
                return 1;
            }
            pilot.Note($"recusado {id}: {reason}");
            return 0;
        }

        static void CaptureBase()
        {
            baseline.Clear();
            if (Game.building == null) return;
            IReadOnlyList<StructurePiece> all = Game.building.structures;
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i] != null && all[i].isAlive && BossBase.PlanarDistance(all[i].transform.position, focus) < 12f) baseline.Add(all[i]);
            }
        }

        static int AliveBase()
        {
            int alive = 0;
            for (int i = 0; i < baseline.Count; i++)
            {
                if (baseline[i] != null && baseline[i].IsSpawned && baseline[i].isAlive) alive++;
            }
            return alive;
        }

        static string Argument(string key)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
        }
    }
}
