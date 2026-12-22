using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot6CAVERNAS
    {
        struct View
        {
            public string name;
            public Vector3 eye;
            public Vector3 target;
            public float lens;
        }

        static readonly List<View> views = new List<View>();
        static readonly bool nightOnly = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-bocaNoite") >= 0;
        static int next;
        static float nightFrom;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            views.Clear();
            next = 0;
            nightFrom = 0f;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register() => AutoPilot.RegisterMode("caveMouths", Run);

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return;
            if (t > 0.4f && pilot.Once("mouthsPlan"))
            {
                if (player.vitals != null) player.vitals.godMode = true;
                pilot.Note($"cavernas={terrain.caves.Count} geracao={terrain.lastGenerationMilliseconds} ms cavernasMs={terrain.caveMilliseconds} triangulos={terrain.caveTriangleCount} (pedras {terrain.caveRockTriangles}, objetos {terrain.caveDecorTriangles}) minerios={terrain.caveNodeCount} caixas={terrain.caveCrateCount} luzes={terrain.caveLightCount}");
                CheckHoles(pilot, terrain);
                CheckPassage(pilot, terrain);
                CheckRoof(pilot, terrain);
                Plan(terrain);
                if (nightOnly && Game.world != null) Game.world.SkipToNight();
                else SetPhase(0.36f);
                nightFrom = nightOnly ? t + 12f : t + 4f;
            }
            if (t < 1.5f || t < nightFrom) return;
            if (next >= views.Count)
            {
                pilot.Leave();
                return;
            }
            View view = views[next++];
            pilot.DroneShot(view.name, view.eye, view.target, view.lens, 900f);
        }

        static void SetPhase(float phase)
        {
            WorldState world = Game.world;
            var anchor = typeof(WorldState).GetField("cycleAnchor", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).GetValue(world) as NetworkVariable<double>;
            if (anchor != null) anchor.Value += world.cycleTime - world.dayLength.Value * phase;
        }

        static void Plan(TerrainGenerator terrain)
        {
            views.Clear();
            int number = 0;
            for (int c = 0; c < terrain.caves.Count; c++)
            {
                CaveLayout cave = terrain.caves[c];
                for (int m = 0; m < cave.mouths.Count; m++)
                {
                    CaveMouth mouth = cave.mouths[m];
                    var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
                    var side = new Vector3(-outward.z, 0f, outward.x);
                    string tag = $"m{number++:00}_";
                    Vector3 door = Vector3.Lerp(mouth.position, mouth.trench, 0.5f);
                    door.y = mouth.position.y + 2f;
                    Add(tag + "a40", Eye(terrain, mouth.trench + outward * 40f), door, 50f);
                    Add(tag + "b15", Eye(terrain, mouth.trench + outward * 15f), door, 60f);
                    Add(tag + "c05", Eye(terrain, mouth.trench + outward * 5f), door, 70f);
                    Add(tag + "d_lado", Eye(terrain, mouth.trench + outward * 6f + side * 9f), door, 65f);
                    Add(tag + "e_beira", Eye(terrain, mouth.trench + outward * 1f - side * 0.6f), mouth.position + Vector3.up * mouth.height, 72f);
                    Vector3 high = mouth.trench + outward * 9f + side * 13f;
                    high.y = Mathf.Max(terrain.SurfaceHeight(high.x, high.z) + 9f, mouth.position.y + 13f);
                    Add(tag + "f_cima", high, door, 55f);
                    CaveTunnel tunnel = cave.tunnels[mouth.tunnel];
                    int open = Nearest(tunnel, mouth.position);
                    Add(tag + "g_sair5", Inside(terrain, tunnel, open + 3), mouth.trench + Vector3.up * 1.4f, 70f);
                    Add(tag + "h_sair12", Inside(terrain, tunnel, open + 8), Inside(terrain, tunnel, open), 70f);
                    Add(tag + "i_dentro", Inside(terrain, tunnel, open + 1), Inside(terrain, tunnel, open + 9), 75f);
                }
            }
        }

        static int Nearest(CaveTunnel tunnel, Vector3 point)
        {
            int best = 0;
            for (int k = 1; k < tunnel.points.Length; k++)
            {
                if ((tunnel.points[k] - point).sqrMagnitude < (tunnel.points[best] - point).sqrMagnitude) best = k;
            }
            return best;
        }

        static void Add(string name, Vector3 eye, Vector3 target, float lens)
        {
            if (nightOnly && !name.Contains("b15") && !name.Contains("c05") && !name.Contains("sair5")) return;
            views.Add(new View { name = name, eye = eye, target = target, lens = lens });
        }

        static Vector3 Eye(TerrainGenerator terrain, Vector3 point) => new Vector3(point.x, Mathf.Max(terrain.SurfaceHeight(point.x, point.z), terrain.seaLevel) + 1.7f, point.z);

        static Vector3 Inside(TerrainGenerator terrain, CaveTunnel tunnel, int index)
        {
            Vector3 point = tunnel.points[Mathf.Clamp(index, 0, tunnel.points.Length - 1)];
            return new Vector3(point.x, terrain.GetHeight(point.x, point.z) + 1.7f, point.z);
        }

        static void CheckHoles(AutoPilot pilot, TerrainGenerator terrain)
        {
            Physics.SyncTransforms();
            int rays = 0;
            int holes = 0;
            string details = string.Empty;
            for (int c = 0; c < terrain.caves.Count; c++)
            {
                CaveLayout cave = terrain.caves[c];
                for (int t = 0; t < cave.tunnels.Count; t++)
                {
                    Vector3[] points = cave.tunnels[t].points;
                    for (int k = 0; k < points.Length; k += 3)
                    {
                        var from = new Vector3(points[k].x, terrain.GetHeight(points[k].x, points[k].z) + 1.6f, points[k].z);
                        for (int d = 0; d < 96; d++)
                        {
                            float up = 1f - 2f * (d + 0.5f) / 96f;
                            float flat = Mathf.Sqrt(1f - up * up);
                            var direction = new Vector3(Mathf.Cos(d * 2.39996f) * flat, up, Mathf.Sin(d * 2.39996f) * flat);
                            rays++;
                            if (!Leaks(terrain, cave, from, direction)) continue;
                            holes++;
                            if (holes <= 5) details += $" [{cave.name} tunel {t} ponto {k} direcao {direction}]";
                        }
                    }
                }
            }
            pilot.Note($"{(holes == 0 ? "OK" : "FALHA")} frestas: {holes} de {rays} raios{details}");
        }

        static void CheckPassage(AutoPilot pilot, TerrainGenerator terrain)
        {
            var hits = new Collider[16];
            int spots = 0;
            int blocked = 0;
            float steepest = 0f;
            string where = string.Empty;
            string details = string.Empty;
            for (int c = 0; c < terrain.caves.Count; c++)
            {
                CaveLayout cave = terrain.caves[c];
                for (int m = 0; m < cave.mouths.Count; m++)
                {
                    CaveMouth mouth = cave.mouths[m];
                    CaveTunnel tunnel = cave.tunnels[mouth.tunnel];
                    float previous = float.NaN;
                    string profile = string.Empty;
                    float sharp = 0f;
                    for (int k = -7; k < tunnel.points.Length; k++)
                    {
                        Vector2 way = tunnel.Direction(Mathf.Max(0, k));
                        Vector3 axis = k < 0 ? tunnel.points[0] + new Vector3(way.x, 0f, way.y) * (k * 1.6f) : tunnel.points[k];
                        for (int lane = -1; lane <= 1; lane++)
                        {
                            var point = new Vector3(axis.x - way.y * lane * 1.15f, 0f, axis.z + way.x * lane * 1.15f);
                            float floor = k < 0 ? terrain.SurfaceHeight(point.x, point.z) : terrain.GetHeight(point.x, point.z);
                            if (lane == 0)
                            {
                                if (k < 12) profile += $" {floor - tunnel.points[0].y:0.0}/{terrain.SurfaceHeight(point.x, point.z) - tunnel.points[0].y:0.0}";
                                if (!float.IsNaN(previous) && k < 12) sharp = Mathf.Max(sharp, Mathf.Abs(floor - previous) / 1.6f);
                                if (!float.IsNaN(previous) && Mathf.Abs(floor - previous) / 1.6f > steepest)
                                {
                                    steepest = Mathf.Abs(floor - previous) / 1.6f;
                                    where = $"{cave.name} boca {m} ponto {k}";
                                }
                                previous = floor;
                            }
                            spots++;
                            int count = Physics.OverlapCapsuleNonAlloc(new Vector3(point.x, floor + 0.75f, point.z), new Vector3(point.x, floor + 1.75f, point.z), 0.36f, hits, Layers.worldMask, QueryTriggerInteraction.Ignore);
                            for (int h = 0; h < count; h++)
                            {
                                if (hits[h].transform.parent != null && hits[h].transform.parent.name == "Terreno") continue;
                                if (hits[h].GetComponentInParent<ResourceNode>() != null) continue;
                                blocked++;
                                if (blocked <= 6) details += $" [{cave.name} boca {m} ponto {k} faixa {lane}: {hits[h].name}]";
                                break;
                            }
                        }
                    }
                    if (sharp > 0.9f) pilot.Note($"ladeira {cave.name} boca {m}:{profile}");
                }
            }
            pilot.Note($"{(blocked == 0 ? "OK" : "FALHA")} passagem: {blocked} de {spots} pontos bloqueados, rampa maxima {Mathf.Atan(steepest) * Mathf.Rad2Deg:0} graus em {where}{details}");
        }

        static void CheckRoof(AutoPilot pilot, TerrainGenerator terrain)
        {
            int spots = 0;
            int open = 0;
            float thinnest = float.MaxValue;
            string details = string.Empty;
            for (int c = 0; c < terrain.caves.Count; c++)
            {
                CaveLayout cave = terrain.caves[c];
                for (int m = 0; m < cave.mouths.Count; m++)
                {
                    CaveTunnel tunnel = cave.tunnels[cave.mouths[m].tunnel];
                    int first = Nearest(tunnel, cave.mouths[m].position) + 4;
                    for (int k = first; k < tunnel.points.Length; k++)
                    {
                        if (cave.Depth(tunnel.points[k].x, tunnel.points[k].z) < 5f) continue;
                        Vector2 way = tunnel.Direction(k);
                        for (int lane = -2; lane <= 2; lane++)
                        {
                            float x = tunnel.points[k].x - way.y * lane * tunnel.halfWidths[k] * 0.55f;
                            float z = tunnel.points[k].z + way.x * lane * tunnel.halfWidths[k] * 0.55f;
                            float top = terrain.SurfaceHeight(x, z);
                            spots++;
                            float cover = cave.Distance(new Vector3(x, top, z));
                            thinnest = Mathf.Min(thinnest, cover);
                            if (cover > 0.8f && top > terrain.GetHeight(x, z) + 2f) continue;
                            open++;
                            if (open <= 5) details += $" [{cave.name} boca {m} ponto {k}]";
                        }
                    }
                }
            }
            pilot.Note($"{(open == 0 ? "OK" : "FALHA")} teto: {open} de {spots} pontos com teto fino ou aberto, menor cobertura {thinnest:0.0} m{details}");
        }

        static bool Leaks(TerrainGenerator terrain, CaveLayout cave, Vector3 from, Vector3 direction)
        {
            float reach = Physics.Raycast(from, direction, out RaycastHit hit, 60f, Layers.worldMask, QueryTriggerInteraction.Ignore) ? hit.distance : 60f;
            for (float along = 0f; along < reach; along += 0.5f)
            {
                Vector3 point = from + direction * along;
                if (point.y > terrain.SurfaceHeight(point.x, point.z) + 0.3f) return false;
                if (cave.Distance(point) > 1.6f && point.y < terrain.SurfaceHeight(point.x, point.z) - 1f) return true;
            }
            return false;
        }
    }
}
