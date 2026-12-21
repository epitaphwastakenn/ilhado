using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilotT
    {
        struct CaveStop
        {
            public CaveLayout cave;
            public Vector3 outside;
            public float inwardYaw;
            public Vector3[] path;
            public Vector3 chamber;
            public Vector3 deep;
            public bool hasDeep;
            public Vector3 lookOut;
            public float outwardYaw;
        }

        struct Viewpoint
        {
            public string name;
            public Vector3 position;
            public float yaw;
            public float pitchUp;
            public bool walk;
        }

        const float stepSeconds = 3.2f;
        const float tourStart = 7f;
        const float climbEnd = 30f;
        const float caveStart = 6f;
        const float caveStep = 19f;
        const float quickCaveStep = 8.2f;
        const float quickWalkEnd = 7.6f;
        static readonly bool caveQuick = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-caveQuick") >= 0;
        static float CaveStepSeconds => caveQuick ? quickCaveStep : caveStep;

        static List<Viewpoint> viewpoints;
        static Vector3 peak;
        static readonly List<float> frameTimes = new List<float>(512);
        static float worstFps;
        static float fpsSum;
        static int fpsSamples;
        static float walkStartHeight;
        static float climbHighest;
        static Vector3 walkStart;
        static List<CaveStop> caveStops;
        static int walkIndex;
        static float walkBest;
        static float walkProgress;
        static string walkResult;
        static float caveFpsSum;
        static int caveFpsSamples;
        static Enemy caveEnemy;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            viewpoints = null;
            caveStops = null;
            caveEnemy = null;
            caveFpsSum = 0f;
            caveFpsSamples = 0;
            frameTimes.Clear();
            worstFps = float.MaxValue;
            fpsSum = 0f;
            fpsSamples = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("terrainTour", Run);
            AutoPilot.RegisterMode("caveTour", RunCaves);
        }

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return;
            if (t > 0.5f && pilot.Once("terrainGodMode") && player.vitals != null) player.vitals.godMode = true;
            if (t > 0.5f && pilot.Once("terrainUncapped"))
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
            }
            if (t > 1f && pilot.Once("terrainStats")) NoteStats(pilot, terrain);
            if (t > 2f && pilot.Once("terrainFirstPerson") && player.cameraRig != null && player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            if (t > 3f && pilot.Once("terrainOverview")) Overview(pilot, terrain);
            if (t > 4f && pilot.Once("terrainPlan")) viewpoints = PlanViewpoints(terrain, pilot.worldSeed);
            if (viewpoints == null || t < tourStart) return;
            int index = Mathf.FloorToInt((t - tourStart) / stepSeconds);
            float local = t - tourStart - index * stepSeconds;
            if (index >= viewpoints.Count)
            {
                Finish(pilot, player, t, index - viewpoints.Count, local);
                return;
            }
            Viewpoint view = viewpoints[index];
            if (pilot.Once("terrainGo" + index))
            {
                player.ServerTeleport(view.position, view.yaw);
                walkStart = view.position;
                walkStartHeight = view.position.y;
            }
            if (local > 0.35f && pilot.Once("terrainPitch" + index) && player.motor != null) player.motor.AddRecoil(view.pitchUp, 0f);
            if (view.walk && local > 0.4f)
            {
                GameInput.simulatedMove = new Vector2(0f, 1f);
                GameInput.simulatedSprint = true;
            }
            if (local > 1.2f && local < 2.6f) frameTimes.Add(Time.unscaledDeltaTime);
            if (local > 2.6f && pilot.Once("terrainShot" + index))
            {
                frameTimes.Sort();
                float fps = frameTimes.Count > 0 ? 1f / Mathf.Max(0.0001f, frameTimes[frameTimes.Count / 2]) : 0f;
                frameTimes.Clear();
                worstFps = Mathf.Min(worstFps, fps);
                fpsSum += fps;
                fpsSamples++;
                pilot.Shot($"tt{index:00}_{view.name}");
                Vector3 position = player.transform.position;
                string walked = view.walk ? $" caminhou {Vector3.Distance(Flat(position), Flat(walkStart)):0.0} m e subiu {position.y - walkStartHeight:0.0} m" : string.Empty;
                pilot.Note($"vista {view.name}: fps={fps:0} pos=({position.x:0},{position.y:0.0},{position.z:0}){walked}");
            }
            if (view.walk && local > 2.9f) GameInput.simulatedSprint = false;
        }

        static void Finish(AutoPilot pilot, PlayerAgent player, float t, int stage, float local)
        {
            float after = stage * stepSeconds + local;
            if (after > 0.2f && pilot.Once("terrainFogShots")) FogShots(pilot, Game.terrain);
            if (after > 0.6f && pilot.Once("terrainMapOpen") && Game.ui != null) Game.ui.OpenMap();
            if (after > 2.2f && pilot.Once("terrainMapShot")) pilot.Shot("tt90_mapa");
            if (after > 2.6f && pilot.Once("terrainMapClose") && Game.ui != null) Game.ui.CloseAll();
            if (after > 3.2f && after < climbEnd) Climb(pilot, player, after);
            if (after > climbEnd && pilot.Once("terrainClimbShot"))
            {
                pilot.Shot("tt85_escalada");
                Vector3 position = player.transform.position;
                pilot.Note($"escalada: subiu de {walkStartHeight:0.0} m para {position.y:0.0} m (maximo {climbHighest:0.0} m, pico {peak.y:0.0} m), faltam {Vector3.Distance(Flat(position), Flat(peak)):0} m ate o pico");
            }
            if (after > climbEnd + 0.3f && pilot.Once("terrainNight") && Game.world != null) Game.world.SkipToNight();
            if (after > climbEnd + 9f && pilot.Once("terrainNightView") && viewpoints.Count > 0) player.ServerTeleport(viewpoints[0].position, viewpoints[0].yaw);
            if (after > climbEnd + 11.4f && pilot.Once("terrainNightShot")) pilot.Shot("tt95_noite");
            if (after > climbEnd + 12f && pilot.Once("terrainSummary")) pilot.Note($"fps por vista: pior={worstFps:0} media={(fpsSamples > 0 ? fpsSum / fpsSamples : 0f):0}");
            if (after > climbEnd + 12.5f) pilot.Leave();
        }

        static void Climb(AutoPilot pilot, PlayerAgent player, float after)
        {
            TerrainGenerator terrain = Game.terrain;
            if (pilot.Once("terrainClimbStart"))
            {
                Vector3 toCenter = Flat(-peak).sqrMagnitude > 1f ? Flat(-peak).normalized : Vector3.back;
                Vector3 start = peak + toCenter * 230f;
                start.y = Mathf.Max(terrain.GetHeight(start.x, start.z), terrain.seaLevel + 0.2f) + 0.4f;
                Vector3 look = peak - start;
                player.ServerTeleport(start, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
                walkStartHeight = start.y;
                climbHighest = start.y;
                return;
            }
            if (after < 4f || player.motor == null || player.cameraRig == null) return;
            Vector3 position = player.transform.position;
            climbHighest = Mathf.Max(climbHighest, position.y);
            Vector3 toPeak = Flat(peak - position);
            if (toPeak.sqrMagnitude < 9f) return;
            Vector3 forward = Flat(player.transform.forward);
            float yawDelta = Mathf.DeltaAngle(Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg, Mathf.Atan2(toPeak.x, toPeak.z) * Mathf.Rad2Deg);
            player.motor.AddRecoil(0f, yawDelta * 0.2f);
            GameInput.simulatedMove = new Vector2(0f, 1f);
            GameInput.simulatedSprint = after < climbEnd - 0.5f;
        }

        static void RunCaves(AutoPilot pilot, PlayerAgent player, float t)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return;
            if (t > 0.5f && pilot.Once("caveSetup"))
            {
                pilot.GiveKit(player);
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
                NoteCaves(pilot, terrain);
                CheckClearance(pilot, terrain);
                caveStops = PlanCaveStops(terrain);
            }
            if (t > 1.5f && pilot.Once("caveFirstPerson") && player.cameraRig != null && player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            if (t > 2f && pilot.Once("caveFlashlight")) player.flashlight.Value = true;
            if (caveStops == null || t < caveStart) return;
            int index = Mathf.FloorToInt((t - caveStart) / CaveStepSeconds);
            float local = t - caveStart - index * CaveStepSeconds;
            if (index >= caveStops.Count)
            {
                if (caveQuick) pilot.Leave();
                else FinishCaves(pilot, player, terrain, t - caveStart - caveStops.Count * CaveStepSeconds);
                return;
            }
            VisitCave(pilot, player, terrain, index, local);
        }

        static void NoteCaves(AutoPilot pilot, TerrainGenerator terrain)
        {
            pilot.Note($"cavernas: {terrain.caves.Count} geracao={terrain.lastGenerationMilliseconds} ms triangulos={terrain.caveTriangleCount} minerios={terrain.caveNodeCount} caixas={terrain.caveCrateCount} luzes={terrain.caveLightCount}");
            for (int i = 0; i < terrain.caves.Count; i++)
            {
                CaveLayout cave = terrain.caves[i];
                float length = 0f;
                for (int k = 0; k < cave.tunnels.Count; k++)
                {
                    Vector3[] points = cave.tunnels[k].points;
                    for (int p = 1; p < points.Length; p++) length += Vector3.Distance(points[p - 1], points[p]);
                }
                string chambers = string.Empty;
                for (int k = 0; k < cave.chambers.Count; k++)
                {
                    CaveChamber chamber = cave.chambers[k];
                    chambers += $" {(chamber.pocket ? "bolsao" : chamber.theme.ToString())} {chamber.radiusX * 2f:0}x{chamber.radiusZ * 2f:0}m";
                }
                CaveMouth mouth = cave.mouths[0];
                pilot.Note($"caverna {i} '{cave.name}' rocha={cave.rock} entradas={cave.mouths.Count} tuneis={cave.tunnels.Count} comprimento={length:0} m entrada=({mouth.position.x:0},{mouth.position.y:0.0},{mouth.position.z:0}) camaras:{chambers}");
            }
        }

        static List<CaveStop> PlanCaveStops(TerrainGenerator terrain)
        {
            var list = new List<CaveStop>();
            for (int i = 0; i < terrain.caves.Count && i < 9; i++)
            {
                CaveLayout cave = terrain.caves[i];
                CaveMouth mouth = cave.mouths[0];
                CaveTunnel tunnel = cave.tunnels[mouth.tunnel];
                var path = new Vector3[tunnel.points.Length];
                for (int k = 0; k < path.Length; k++) path[k] = new Vector3(tunnel.points[k].x, terrain.GetHeight(tunnel.points[k].x, tunnel.points[k].z), tunnel.points[k].z);
                var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
                Vector3 outside = path[0] + outward * 5f;
                outside.y = Mathf.Max(terrain.GetHeight(outside.x, outside.z), terrain.seaLevel + 0.2f) + 0.4f;
                var stop = new CaveStop { cave = cave, outside = outside, inwardYaw = Yaw(-outward), outwardYaw = Yaw(outward), path = path };
                stop.chamber = Ground(terrain, cave.chambers[0].center);
                for (int k = 1; k < cave.chambers.Count; k++)
                {
                    if (cave.chambers[k].pocket && stop.hasDeep) continue;
                    stop.deep = Ground(terrain, cave.chambers[k].center);
                    stop.hasDeep = true;
                    if (!cave.chambers[k].pocket) break;
                }
                int open = 0;
                for (int k = 0; k < path.Length; k++)
                {
                    if (Vector3.Distance(Flat(path[k]), Flat(mouth.position)) < 1f) open = k;
                }
                stop.lookOut = path[Mathf.Min(path.Length - 1, open + 7)] + Vector3.up * 0.4f;
                list.Add(stop);
            }
            return list;
        }

        static Vector3 Ground(TerrainGenerator terrain, Vector3 point) => new Vector3(point.x, terrain.GetHeight(point.x, point.z) + 0.4f, point.z);

        static float Yaw(Vector3 direction) => Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        static void VisitCave(AutoPilot pilot, PlayerAgent player, TerrainGenerator terrain, int index, float local)
        {
            CaveStop stop = caveStops[index];
            CaveMouth mouth = stop.cave.mouths[0];
            string tag = $"c{index:00}";
            var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
            if (!caveQuick && local > 0.05f && pilot.Once(tag + "a"))
            {
                Vector3 camera = mouth.trench + outward * 13f + new Vector3(-outward.z, 0f, outward.x) * 4f;
                camera.y = Mathf.Max(terrain.GetHeight(camera.x, camera.z) + 3.5f, mouth.position.y + 3.5f);
                pilot.DroneShot(tag + "_a_entrada", camera, mouth.position + Vector3.up * 2.4f, 62f, 900f);
            }
            if (!caveQuick && local > 0.1f && pilot.Once(tag + "b"))
            {
                Vector3 middle = (mouth.position + stop.cave.chambers[0].center) * 0.5f;
                middle.y = terrain.SurfaceHeight(middle.x, middle.z);
                Vector3 camera = mouth.position + outward * 38f + Vector3.up * 34f;
                camera.y = Mathf.Max(camera.y, terrain.SurfaceHeight(camera.x, camera.z) + 12f);
                pilot.DroneShot(tag + "_b_aereo", camera, middle, 62f, 900f);
            }
            if (local > 0.2f && pilot.Once(tag + "go"))
            {
                player.ServerTeleport(stop.outside, stop.inwardYaw);
                walkIndex = 0;
                walkBest = float.MaxValue;
                walkProgress = local;
                walkResult = null;
            }
            float walkEnd = caveQuick ? quickWalkEnd : 10.5f;
            if (local > 0.9f && local < walkEnd) WalkCave(player, stop, local);
            if (!caveQuick && local > 4.4f && pilot.Once(tag + "c")) pilot.Shot(tag + "_c_entrando");
            if (local > walkEnd && pilot.Once(tag + "walk"))
            {
                GameInput.simulatedMove = Vector2.zero;
                GameInput.simulatedSprint = false;
                Vector3 position = player.transform.position;
                float remaining = Vector3.Distance(Flat(position), Flat(stop.path[stop.path.Length - 1]));
                bool inside = terrain.IsInsideCave(position + Vector3.up);
                pilot.Note($"caverna {index} caminhada: {(walkResult ?? $"nao chegou (faltam {remaining:0.0} m)")} dentro={inside} altura={position.y - terrain.GetHeight(position.x, position.z):0.00} m do chao");
            }
            if (caveQuick) return;
            if (local > 10.8f && pilot.Once(tag + "chamber")) player.ServerTeleport(stop.chamber, stop.outwardYaw + 180f);
            if (local > 11.4f && local < 12.4f) frameTimes.Add(Time.unscaledDeltaTime);
            if (local > 12.5f && pilot.Once(tag + "d"))
            {
                frameTimes.Sort();
                float fps = frameTimes.Count > 0 ? 1f / Mathf.Max(0.0001f, frameTimes[frameTimes.Count / 2]) : 0f;
                frameTimes.Clear();
                worstFps = Mathf.Min(worstFps, fps);
                caveFpsSum += fps;
                caveFpsSamples++;
                pilot.Shot(tag + "_d_camara");
                float darkness = Game.dayNight != null ? Game.dayNight.caveDarkness : -1f;
                pilot.Note($"caverna {index} camara: fps={fps:0} escuridao={darkness:0.00} dentro={terrain.IsInsideCave(player.transform.position + Vector3.up)}");
            }
            if (local > 12.7f && pilot.Once(tag + "turn") && player.motor != null) player.motor.AddRecoil(0f, 165f);
            if (local > 13.7f && pilot.Once(tag + "e")) pilot.Shot(tag + "_e_camara2");
            if (stop.hasDeep && local > 14f && pilot.Once(tag + "deep")) player.ServerTeleport(stop.deep, stop.outwardYaw + 150f);
            if (stop.hasDeep && local > 15.2f && pilot.Once(tag + "f")) pilot.Shot(tag + "_f_fundo");
            if (local > 15.5f && pilot.Once(tag + "out")) player.ServerTeleport(stop.lookOut, stop.outwardYaw);
            if (local > 16.4f && pilot.Once(tag + "pitch") && player.motor != null) player.motor.AddRecoil(4f, 0f);
            if (local > 17f && pilot.Once(tag + "g")) pilot.Shot(tag + "_g_saida");
        }

        static void WalkCave(PlayerAgent player, CaveStop stop, float local)
        {
            if (player.motor == null) return;
            Vector3 position = player.transform.position;
            Vector3[] path = stop.path;
            int closest = walkIndex;
            float best = float.MaxValue;
            for (int k = walkIndex; k < Mathf.Min(path.Length, walkIndex + 14); k++)
            {
                float distance = Flat(path[k] - position).sqrMagnitude;
                if (distance >= best) continue;
                best = distance;
                closest = k;
            }
            walkIndex = closest;
            float remaining = Flat(path[path.Length - 1] - position).magnitude;
            if (remaining < walkBest - 0.4f)
            {
                walkBest = remaining;
                walkProgress = local;
            }
            if (remaining < 2.5f)
            {
                walkResult ??= $"chegou a camara em {local - 0.9f:0.0} s";
                GameInput.simulatedMove = Vector2.zero;
                GameInput.simulatedSprint = false;
                return;
            }
            if (walkResult == null && local - walkProgress > 2.5f) walkResult = $"travou a {remaining:0.0} m da camara (ponto {closest}/{path.Length}) {Blocker(player)}";
            Vector3 target = path[Mathf.Min(path.Length - 1, closest + 3)];
            Vector3 forward = Flat(player.transform.forward);
            Vector3 toTarget = Flat(target - position);
            float delta = Mathf.DeltaAngle(Yaw(forward), Yaw(toTarget));
            player.motor.AddRecoil(0f, delta * 0.3f);
            GameInput.simulatedMove = new Vector2(0f, 1f);
            GameInput.simulatedSprint = true;
        }

        static void CheckClearance(AutoPilot pilot, TerrainGenerator terrain)
        {
            Physics.SyncTransforms();
            var hits = new Collider[16];
            int samples = 0;
            int blocked = 0;
            int approach = 0;
            string details = string.Empty;
            for (int c = 0; c < terrain.caves.Count; c++)
            {
                CaveLayout cave = terrain.caves[c];
                for (int t = 0; t < cave.tunnels.Count; t++)
                {
                    Vector3[] points = cave.tunnels[t].points;
                    for (int k = -6; k < points.Length; k++)
                    {
                        Vector3 point = k >= 0 ? points[k] : Approach(cave, t, -k);
                        if (k < 0 && point == Vector3.zero) continue;
                        float floor = k >= 0 ? terrain.GetHeight(point.x, point.z) : terrain.SurfaceHeight(point.x, point.z);
                        samples++;
                        int count = Physics.OverlapCapsuleNonAlloc(new Vector3(point.x, floor + 0.62f, point.z), new Vector3(point.x, floor + 1.5f, point.z), 0.36f, hits, Layers.groundMask, QueryTriggerInteraction.Ignore);
                        for (int h = 0; h < count; h++)
                        {
                            Collider hit = hits[h];
                            if (hit == null || hit.transform.parent != null && hit.transform.parent.name == "Terreno") continue;
                            if (k < 0) approach++;
                            else blocked++;
                            if (blocked + approach <= 6) details += $" [{cave.name} tunel {t} ponto {k}: {hit.transform.parent?.name}/{hit.name} ({hit.GetType().Name})]";
                            break;
                        }
                    }
                }
            }
            pilot.Note($"folga dos tuneis: {blocked} pontos bloqueados dentro, {approach} na aproximacao aberta, de {samples}{details}");
        }

        static Vector3 Approach(CaveLayout cave, int tunnel, int step)
        {
            for (int m = 0; m < cave.mouths.Count; m++)
            {
                CaveMouth mouth = cave.mouths[m];
                if (mouth.tunnel != tunnel) continue;
                var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
                return mouth.trench + outward * (step * 1.6f);
            }
            return Vector3.zero;
        }

        static string Blocker(PlayerAgent player)
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 position = player.transform.position;
            Vector3 forward = Flat(player.transform.forward).normalized;
            string ground = $"pe={position.y:0.00} chao={terrain.GetHeight(position.x, position.z):0.00} superficie={terrain.SurfaceHeight(position.x, position.z):0.00}";
            if (!Physics.CapsuleCast(position + Vector3.up * 0.5f, position + Vector3.up * 1.5f, 0.35f, forward, out RaycastHit hit, 2.5f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return ground + " sem obstaculo a frente";
            Transform node = hit.collider.transform;
            string path = node.name;
            for (int depth = 0; depth < 3 && node.parent != null; depth++)
            {
                node = node.parent;
                path = node.name + "/" + path;
            }
            return $"{ground} bloqueio={path} ({hit.collider.GetType().Name}) em ({hit.point.x:0.0},{hit.point.y:0.00},{hit.point.z:0.0}) normal=({hit.normal.x:0.00},{hit.normal.y:0.00},{hit.normal.z:0.00})";
        }

        static void FinishCaves(AutoPilot pilot, PlayerAgent player, TerrainGenerator terrain, float after)
        {
            CaveStop first = caveStops.Count > 0 ? caveStops[0] : default;
            bool any = caveStops.Count > 0;
            Vector3 aside = new Vector3(1f, 0f, 0.35f).normalized;
            if (any && after > 0.2f && pilot.Once("caveBuildGo")) player.ServerTeleport(first.chamber, Yaw(aside));
            if (any && after > 0.9f && pilot.Once("caveBuildIn")) BuildTest(pilot, player, first.chamber + aside * 4f, "fundacao dentro da caverna");
            if (any && after > 1.6f && pilot.Once("caveBuildInShot")) pilot.Shot("c80_construcao_dentro");
            Vector3 roof = first.chamber + aside * 2f;
            if (any && after > 1.9f && pilot.Once("caveRoofGo"))
            {
                Vector3 stand = roof - aside * 4f;
                stand.y = terrain.SurfaceHeight(stand.x, stand.z) + 0.4f;
                player.ServerTeleport(stand, Yaw(aside));
            }
            if (any && after > 2.6f && pilot.Once("caveBuildRoof"))
            {
                Vector3 top = roof;
                top.y = terrain.SurfaceHeight(roof.x, roof.z);
                BuildTest(pilot, player, top, "fundacao no teto da caverna");
            }
            if (any && after > 3.3f && pilot.Once("caveBuildRoofShot")) pilot.Shot("c81_construcao_teto");
            if (any && after > 3.6f && pilot.Once("caveEnemyGo"))
            {
                player.ServerTeleport(first.chamber - aside * 2f, Yaw(aside));
                MapDefinition map = terrain.map;
                if (Game.enemies != null && map != null && map.campEnemies != null && map.campEnemies.Length > 0) caveEnemy = Game.enemies.ServerSpawn(map.campEnemies[0], first.chamber + aside * 6f, 1f);
                pilot.Note(caveEnemy != null ? $"inimigo {map.campEnemies[0]} criado na caverna" : "inimigo nao criado");
            }
            if (any && after > 7.5f && pilot.Once("caveEnemyCheck"))
            {
                if (caveEnemy != null)
                {
                    Vector3 position = caveEnemy.transform.position;
                    pilot.Note($"inimigo na caverna: dentro={terrain.IsInsideCave(position + Vector3.up)} altura={position.y - terrain.GetHeight(position.x, position.z):0.00} m do chao, teto a {terrain.SurfaceHeight(position.x, position.z) - position.y:0.0} m");
                }
                pilot.Shot("c82_inimigo");
            }
            if (any && after > 8f && pilot.Once("caveSave"))
            {
                Vector3 position = player.transform.position;
                if (Game.save != null) Game.save.SaveWorld();
                Vector3 restored = position;
                Physics.SyncTransforms();
                if (restored.y < terrain.GetHeight(restored.x, restored.z) - 0.5f) restored.y = terrain.GetHeight(restored.x, restored.z) + 0.2f;
                if (Physics.Raycast(restored + Vector3.up * 0.6f, Vector3.down, out RaycastHit hit, 120f, Layers.groundMask, QueryTriggerInteraction.Ignore) && restored.y - hit.point.y > 2.5f) restored = hit.point;
                pilot.Note($"salvo dentro da caverna em y={position.y:0.00}; posicao restaurada y={restored.y:0.00} (chao {terrain.GetHeight(position.x, position.z):0.00}, superficie {terrain.SurfaceHeight(position.x, position.z):0.00}) dentro={terrain.IsInsideCave(restored + Vector3.up)}");
            }
            if (after > 8.5f && pilot.Once("caveMapOpen") && Game.ui != null) Game.ui.OpenMap();
            if (after > 10f && pilot.Once("caveMapShot")) pilot.Shot("c90_mapa");
            if (after > 10.4f && pilot.Once("caveMapClose") && Game.ui != null) Game.ui.CloseAll();
            if (after > 10.8f && pilot.Once("caveNight") && Game.world != null) Game.world.SkipToNight();
            if (any && after > 20f && pilot.Once("caveNightGo"))
            {
                player.ServerTeleport(first.lookOut, first.outwardYaw + 180f);
                player.flashlight.Value = true;
            }
            if (after > 22f && pilot.Once("caveNightShot")) pilot.Shot("c95_noite_lanterna");
            if (after > 22.3f && pilot.Once("caveNightDark")) player.flashlight.Value = false;
            if (after > 23.6f && pilot.Once("caveNightShot2")) pilot.Shot("c96_noite_sem_lanterna");
            if (after > 24f && pilot.Once("caveSummary")) pilot.Note($"fps nas cavernas: pior={worstFps:0} media={(caveFpsSamples > 0 ? caveFpsSum / caveFpsSamples : 0f):0}");
            if (after > 24.5f) pilot.Leave();
        }

        static void BuildTest(AutoPilot pilot, PlayerAgent player, Vector3 point, string label)
        {
            BuildingSystem building = Game.building;
            BuildCatalog catalog = Game.data != null ? Game.data.buildCatalog : null;
            BuildPiece piece = catalog != null ? catalog.Find("fundacao_madeira") : null;
            if (building == null || piece == null)
            {
                pilot.Note(label + ": construcao indisponivel");
                return;
            }
            Physics.SyncTransforms();
            var ray = new Ray(point + Vector3.up * 1.6f, Vector3.down);
            if (!building.TrySnap(piece, ray, player.transform.eulerAngles.y, out Vector3 position, out Quaternion rotation))
            {
                pilot.Note(label + ": sem encaixe");
                return;
            }
            bool built = building.ServerBuild(piece, position, rotation, player, out string reason);
            TerrainGenerator terrain = Game.terrain;
            pilot.Note($"{label}: {(built ? "construiu" : "recusado (" + reason + ")")} y={position.y:0.00} chao={terrain.GetHeight(point.x, point.z):0.00} superficie={terrain.SurfaceHeight(point.x, point.z):0.00}");
        }

        static Vector3 Flat(Vector3 point) => new Vector3(point.x, 0f, point.z);

        static void NoteStats(AutoPilot pilot, TerrainGenerator terrain)
        {
            int land = 0;
            int gentle = 0;
            int steep = 0;
            float highest = float.MinValue;
            float limit = terrain.boundaryRadius;
            for (float z = -limit; z <= limit; z += 5f)
            {
                for (float x = -limit; x <= limit; x += 5f)
                {
                    float height = terrain.GetHeight(x, z);
                    if (height <= terrain.seaLevel + 0.25f) continue;
                    land++;
                    float up = terrain.GetNormal(x, z).y;
                    if (up > Mathf.Cos(12f * Mathf.Deg2Rad)) gentle++;
                    if (up < Mathf.Cos(50f * Mathf.Deg2Rad)) steep++;
                    highest = Mathf.Max(highest, height);
                }
            }
            float share = land > 0 ? 100f * gentle / land : 0f;
            float cliffs = land > 0 ? 100f * steep / land : 0f;
            pilot.Note($"terreno: geracao={terrain.lastGenerationMilliseconds} ms blocos={terrain.terrainChunkCount} triangulos={terrain.terrainTriangleCount} terra={land * 25f / 1e6f:0.00} km2 abaixo12graus={share:0.0}% acima50graus={cliffs:0.0}% pico={highest:0.0} m lagos={terrain.shape.pondCount}");
        }

        static void Overview(AutoPilot pilot, TerrainGenerator terrain)
        {
            float radius = terrain.islandRadius;
            pilot.DroneShot("tt_mapa_topo", new Vector3(0f, radius * 2.4f, -1f), Vector3.zero, 50f, radius * 4f);
            pilot.DroneShot("tt_mapa_obliquo", new Vector3(0f, radius * 0.9f, -radius * 1.35f), new Vector3(0f, 0f, -radius * 0.1f), 55f, radius * 4f);
            pilot.DroneShot("tt_mapa_obliquo2", new Vector3(radius * 1.3f, radius * 0.75f, radius * 0.5f), new Vector3(0f, 0f, 0f), 55f, radius * 4f);
        }

        static List<Viewpoint> PlanViewpoints(TerrainGenerator terrain, int seed)
        {
            var list = new List<Viewpoint>();
            float limit = terrain.islandRadius;
            peak = Vector3.zero;
            peak.y = float.MinValue;
            Vector3 steepest = Vector3.zero;
            float steepestUp = 1f;
            for (float z = -limit; z <= limit; z += 6f)
            {
                for (float x = -limit; x <= limit; x += 6f)
                {
                    float height = terrain.GetHeight(x, z);
                    if (height > peak.y) peak = new Vector3(x, height, z);
                    if (height < terrain.seaLevel + 18f) continue;
                    float up = terrain.GetNormal(x, z).y;
                    if (up < steepestUp)
                    {
                        steepestUp = up;
                        steepest = new Vector3(x, height, z);
                    }
                }
            }
            Vector3 toCenter = Flat(-peak);
            if (toCenter.sqrMagnitude < 1f) toCenter = Vector3.back;
            toCenter.Normalize();
            Vector3 side = new Vector3(-toCenter.z, 0f, toCenter.x);
            AddGround(list, terrain, "pico_da_planicie", peak + toCenter * 420f, peak, 4f, false);
            AddGround(list, terrain, "pico_de_lado", peak + side * 380f + toCenter * 160f, peak, 4f, false);
            AddGround(list, terrain, "subida_do_pico", peak + toCenter * 170f, peak, 6f, true);
            AddGround(list, terrain, "cume", peak + toCenter * 6f, peak + toCenter * 300f, -14f, false);
            AddGround(list, terrain, "cume_lado", peak - side * 6f, peak - side * 300f, -12f, false);
            Vector3 down = terrain.GetNormal(steepest.x, steepest.z);
            Vector3 away = Flat(down).sqrMagnitude > 0.001f ? Flat(down).normalized : toCenter;
            AddGround(list, terrain, "penhasco", steepest + away * 55f, steepest, 10f, false);
            for (int i = 0; i < Mathf.Min(2, terrain.shape.pondCount); i++)
            {
                TerrainPond pond = terrain.shape.Pond(i);
                Vector3 center = new Vector3(pond.center.x, 0f, pond.center.y);
                Vector3 outward = Flat(center).sqrMagnitude > 1f ? Flat(center).normalized : Vector3.forward;
                AddGround(list, terrain, "lago" + i, center + outward * (pond.radius + 16f), center, -4f, false);
            }
            Vector3 beach = BeachPoint(terrain, Mathf.Atan2(peak.z, peak.x) + Mathf.PI * 0.6f);
            AddGround(list, terrain, "praia", beach, new Vector3(peak.x, peak.y * 0.5f, peak.z), 2f, false);
            if (FindGorge(terrain, out Vector3 gorge, out Vector3 along)) AddGround(list, terrain, "garganta", gorge, gorge + along * 60f, 6f, false);
            AddFeature(list, terrain, "geleira", new[] { Swatch.GlacierIce, Swatch.GlacierBlue }, 10f);
            AddFeature(list, terrain, "dunas", new[] { Swatch.DuneShadow, Swatch.DuneLight }, 1f);
            AddFeature(list, terrain, "selva", new[] { Swatch.JungleGrass, Swatch.JungleGrassDark }, 3f);
            AddFeature(list, terrain, "rocha", new[] { Swatch.RedRock, Swatch.RedRockDark, Swatch.SlateRock, Swatch.SlateDark, Swatch.Basalt, Swatch.BasaltDark }, 6f);
            var random = new System.Random(seed * 17 + 3);
            int added = 0;
            for (int attempt = 0; attempt < 200 && added < 4; attempt++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float distance = limit * (0.15f + 0.6f * (float)random.NextDouble());
                var point = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                float height = terrain.GetHeight(point.x, point.z);
                if (height < terrain.seaLevel + 1.5f || terrain.GetNormal(point.x, point.z).y < 0.85f) continue;
                float yaw = (float)random.NextDouble() * 360f;
                Vector3 look = point + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 50f;
                AddGround(list, terrain, "paisagem" + added, point, look, 3f, false);
                added++;
            }
            return list;
        }

        static void AddGround(List<Viewpoint> list, TerrainGenerator terrain, string name, Vector3 position, Vector3 look, float pitchUp, bool walk)
        {
            position = terrain.ClampToBounds(position);
            position.y = Mathf.Max(terrain.GetHeight(position.x, position.z), terrain.seaLevel + 0.2f) + 0.4f;
            Vector3 direction = look - position;
            float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            list.Add(new Viewpoint { name = name, position = position, yaw = yaw, pitchUp = pitchUp, walk = walk });
        }

        static void AddFeature(List<Viewpoint> list, TerrainGenerator terrain, string name, Swatch[] targets, float minHeight)
        {
            float limit = terrain.islandRadius * 0.95f;
            int best = 0;
            Vector3 found = Vector3.zero;
            for (float z = -limit; z <= limit; z += 16f)
            {
                for (float x = -limit; x <= limit; x += 16f)
                {
                    int score = 0;
                    for (int dz = -2; dz <= 2; dz++)
                    {
                        for (int dx = -2; dx <= 2; dx++)
                        {
                            if (terrain.TrySwatchAt(x + dx * 4f, z + dz * 4f, out Swatch swatch) && System.Array.IndexOf(targets, swatch) >= 0) score++;
                        }
                    }
                    if (score <= best || terrain.GetHeight(x, z) < terrain.seaLevel + minHeight) continue;
                    best = score;
                    found = new Vector3(x, terrain.GetHeight(x, z), z);
                }
            }
            if (best < 10) return;
            Vector3 stand = found;
            float standScore = float.MinValue;
            for (int k = 0; k < 8; k++)
            {
                Vector3 direction = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward;
                Vector3 candidate = found + direction * 40f;
                float height = terrain.GetHeight(candidate.x, candidate.z) - terrain.seaLevel;
                float score = (height > 1f ? 10f : -10f) + terrain.GetNormal(candidate.x, candidate.z).y * 5f - Mathf.Abs(height - (found.y - terrain.seaLevel)) * 0.05f;
                if (score <= standScore) continue;
                standScore = score;
                stand = candidate;
            }
            AddGround(list, terrain, name, stand, found + Vector3.up * 4f, 2f, false);
        }

        static bool FindGorge(TerrainGenerator terrain, out Vector3 gorge, out Vector3 along)
        {
            gorge = Vector3.zero;
            along = Vector3.forward;
            float best = 0f;
            float limit = terrain.islandRadius * 0.75f;
            for (float z = -limit; z <= limit; z += 12f)
            {
                for (float x = -limit; x <= limit; x += 12f)
                {
                    float height = terrain.GetHeight(x, z);
                    if (height > terrain.seaLevel + 8f || height < terrain.seaLevel - 8f) continue;
                    float highest = float.MinValue;
                    float lowest = float.MaxValue;
                    float lowAngle = 0f;
                    int dry = 0;
                    for (int k = 0; k < 8; k++)
                    {
                        float angle = k * Mathf.PI * 0.25f;
                        float ring = terrain.GetHeight(x + Mathf.Cos(angle) * 40f, z + Mathf.Sin(angle) * 40f);
                        if (ring > terrain.seaLevel) dry++;
                        if (ring > highest) highest = ring;
                        if (ring < lowest)
                        {
                            lowest = ring;
                            lowAngle = angle;
                        }
                    }
                    float score = highest - height;
                    if (dry < 5 || score <= best) continue;
                    best = score;
                    gorge = new Vector3(x, height, z);
                    along = new Vector3(Mathf.Cos(lowAngle), 0f, Mathf.Sin(lowAngle));
                }
            }
            return best > 25f;
        }

        static Vector3 BeachPoint(TerrainGenerator terrain, float angle)
        {
            for (int k = 0; k < 24; k++)
            {
                float a = angle + k * 0.26f;
                var direction = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                for (float r = terrain.boundaryRadius; r > 40f; r -= 2f)
                {
                    Vector3 point = direction * r;
                    float height = terrain.GetHeight(point.x, point.z) - terrain.seaLevel;
                    if (height < 0.4f) continue;
                    if (height > 1.6f || terrain.GetNormal(point.x, point.z).y < 0.95f) break;
                    return point - direction * 6f;
                }
            }
            return Vector3.zero;
        }

        static void FogShots(AutoPilot pilot, TerrainGenerator terrain)
        {
            Vector3 toCenter = Flat(-peak);
            if (toCenter.sqrMagnitude < 1f) toCenter = Vector3.back;
            toCenter.Normalize();
            Vector3 side = new Vector3(-toCenter.z, 0f, toCenter.x);
            Vector3 low = peak + toCenter * 520f + side * 120f;
            low.y = terrain.GetHeight(low.x, low.z) + 90f;
            FogShot(pilot, "tt80_aereo_neblina", low, peak + Vector3.down * 30f, 60f);
            Vector3 high = peak - toCenter * 40f + Vector3.up * 40f;
            FogShot(pilot, "tt81_vista_do_pico", high, toCenter * 300f, 65f);
        }

        static void FogShot(AutoPilot pilot, string name, Vector3 position, Vector3 target, float fieldOfView)
        {
            Camera source = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : Camera.main;
            var holder = new GameObject("FogCamera");
            var drone = holder.AddComponent<Camera>();
            if (source != null) drone.CopyFrom(source);
            drone.transform.SetPositionAndRotation(position, Quaternion.LookRotation(target - position));
            drone.fieldOfView = fieldOfView;
            drone.nearClipPlane = 0.2f;
            drone.farClipPlane = source != null ? source.farClipPlane : 1600f;
            drone.enabled = false;
            holder.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            var texture = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32);
            var image = new Texture2D(1600, 900, TextureFormat.RGB24, false);
            RenderTexture active = RenderTexture.active;
            try
            {
                drone.targetTexture = texture;
                drone.Render();
                RenderTexture.active = texture;
                image.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
                File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + ".png"), image.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = active;
                drone.targetTexture = null;
                texture.Release();
                Object.Destroy(texture);
                Object.Destroy(image);
                Object.Destroy(holder);
            }
        }
    }
}
