using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80ROCHA
    {
        public static void Register() => AutoPilot.RegisterMode("rochaFotos", (pilot, player, t) => { if (t > 1.5f && pilot.Once("rochaFotos")) pilot.StartCoroutine(Run(pilot, player)); });

        static readonly float[][] tunnels =
        {
            new[] { -10.6f, -31.2f, -15f, -32f, -20.5f, -30.2f, -24.6f, -24f, -26f, -14f, -28f, -4f, -30.6f, 5f, -32f, 12f, -33f, 21f },
            new[] { -18.8f, 2.6f, -22f, 2.8f, -26f, 4.2f, -29.6f, 6f },
            new[] { -44.9f, 7.4f, -42f, 8f, -38f, 11.5f, -33f, 17f },
            new[] { -19.8f, 25.2f, -22.4f, 25f, -26f, 23.6f, -33f, 21f }
        };

        static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static float Number(string key, float fallback) => float.Parse(Option(key, fallback.ToString(CultureInfo.InvariantCulture)), CultureInfo.InvariantCulture);

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            Game.ui.hud.gameObject.SetActive(false);
            string parts = Option("-partes", "mrgo");
            AutoPilot7ZONAS.SetClock(Option("-hora", "d") == "n", Number("-relogio", 0.45f));
            yield return new WaitForSeconds(1.5f);
            if (parts.Contains("s")) yield return Profiles(pilot);
            if (parts.Contains("m")) yield return Mine(pilot, player);
            if (parts.Contains("r")) yield return Rivers(pilot, player);
            if (parts.Contains("c")) yield return Culverts(pilot, player);
            if (parts.Contains("g")) yield return Hollows(pilot, player);
            if (parts.Contains("f")) yield return Cliffs(pilot, player);
            if (parts.Contains("o")) yield return Survey(pilot, player);
            if (parts.Contains("x")) yield return Crossed(pilot, player);
            if (parts.Contains("e")) yield return Roads(pilot, player);
            if (parts.Contains("v")) yield return Gaps(pilot, player);
            if (parts.Contains("p")) yield return Points(pilot, player);
            pilot.Note("OK fotos da rocha");
            pilot.Leave();
        }

        static IEnumerator Profiles(AutoPilot pilot)
        {
            foreach (string part in Option("-sementes", "7,42,1337,1").Split(','))
            {
                int seed = int.Parse(part);
                if (Game.terrain.seed != seed) Game.terrain.GenerateWorld(Game.data.Map(CavernMap.index), seed, pilot.worldGeneration);
                yield return null;
                TerrainGenerator terrain = Game.terrain;
                IReadOnlyList<CavernRiver> rivers = terrain.shape.cavernRivers;
                for (int r = 0; r < rivers.Count; r++)
                {
                    CavernRiver river = rivers[r];
                    var hidden = new System.Text.StringBuilder();
                    float from = -1f;
                    float peak = 0f;
                    int road = 0;
                    int proud = 0;
                    int count = 0;
                    for (float at = river.along[river.first]; at < river.along[river.last]; at += 1.25f)
                    {
                        int index = System.Array.BinarySearch(river.along, at);
                        if (index < 0) index = ~index - 1;
                        index = Mathf.Clamp(index, 0, river.line.Length - 2);
                        float t = Mathf.InverseLerp(river.along[index], river.along[index + 1], at);
                        Vector2 spot = Vector2.Lerp(river.line[index], river.line[index + 1], t);
                        Vector2 way = (river.line[index + 1] - river.line[index]).normalized;
                        float level = river.LevelAt(index, t);
                        float ground = terrain.GetHeight(spot.x, spot.y);
                        bool buried = ground > level - 0.05f;
                        if (buried && from < 0f) from = at;
                        if (buried)
                        {
                            peak = Mathf.Max(peak, ground - level);
                            if (terrain.roadMap != null && terrain.roadMap.Near(spot.x, spot.y, 1.4f)) road++;
                        }
                        if (!buried && from >= 0f)
                        {
                            hidden.Append($" [{at - from:0} m em {spot.x:0},{spot.y:0} chao +{peak:0.0} estrada {road * 1.25f:0} m]");
                            from = -1f;
                            peak = 0f;
                            road = 0;
                        }
                        float reach = river.HalfAt(index, t) + 3f;
                        bool open = terrain.GetHeight(spot.x - way.y * reach, spot.y + way.x * reach) < level - 0.1f || terrain.GetHeight(spot.x + way.y * reach, spot.y - way.x * reach) < level - 0.1f;
                        if (open) proud++;
                        count++;
                    }
                    if (Option("-detalhe", string.Empty) == r.ToString())
                    {
                        var text = new System.Text.StringBuilder();
                        for (int i = river.first; i <= river.last; i++) text.Append($" {river.along[i]:0}:{river.levels[i]:0.0}/{terrain.shape.Sample(river.line[i].x, river.line[i].y):0.0}/{terrain.GetHeight(river.line[i].x, river.line[i].y):0.0}{(terrain.roadMap != null && terrain.roadMap.Near(river.line[i].x, river.line[i].y, 1.4f) ? "E" : string.Empty)}");
                        pilot.Note("perfil" + text);
                    }
                    var blocks = new System.Text.StringBuilder();
                    string last = null;
                    Game.terrain.shape.TryCavernSite("ponte", out CavernSite bridge);
                    for (float at = river.along[river.first]; at < river.along[river.last]; at += 0.5f)
                    {
                        int index = System.Array.BinarySearch(river.along, at);
                        if (index < 0) index = ~index - 1;
                        index = Mathf.Clamp(index, 0, river.line.Length - 2);
                        float t = Mathf.InverseLerp(river.along[index], river.along[index + 1], at);
                        Vector2 spot = Vector2.Lerp(river.line[index], river.line[index + 1], t);
                        Collider[] met = Physics.OverlapSphere(new Vector3(spot.x, river.LevelAt(index, t) + 0.6f, spot.y), 0.4f, Layers.worldMask, QueryTriggerInteraction.Ignore);
                        string name = null;
                        for (int k = 0; k < met.Length; k++) if (!met[k].name.StartsWith("Bloco") && !met[k].name.StartsWith("Chunk")) name = met[k].transform.parent != null ? met[k].transform.parent.name + "/" + met[k].name : met[k].name;
                        if (name == last) continue;
                        Vector2 local = spot - bridge.center;
                        float turn = bridge.yaw * Mathf.Deg2Rad;
                        blocks.Append($" [{at:0} {name ?? "livre"} {spot.x:0},{spot.y:0} ponte {local.x * Mathf.Cos(turn) - local.y * Mathf.Sin(turn):0.0},{local.x * Mathf.Sin(turn) + local.y * Mathf.Cos(turn):0.0}]");
                        last = name;
                    }
                    pilot.Note($"rio {r} batidas{blocks}");
                    pilot.Note($"rio {r} semente {seed}: nasce {river.levels[river.first]:0.0}, {river.along[river.last] - river.along[river.first]:0} m, corte {river.deepest:0.0}, margem aberta {proud}/{count}, enterrado{hidden}");
                }
                pilot.Note($"semente {seed}: grutas {terrain.caves.Count}, quedas {terrain.cavernFalls.Count}");
            }
        }

        static IEnumerator Points(AutoPilot pilot, PlayerAgent player)
        {
            string[] list = Option("-pontos", string.Empty).Split(';');
            for (int i = 0; i < list.Length; i++)
            {
                string[] n = list[i].Split(',');
                if (n.Length < 7) continue;
                float[] v = System.Array.ConvertAll(n, one => float.TryParse(one, NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ? value : 0f);
                var eye = new Vector3(v[1], v[2], v[3]);
                var look = new Vector3(v[4], v[5], v[6]);
                if (n[0].StartsWith("z"))
                {
                    eye = Deadzone.World(eye);
                    look = Deadzone.World(look);
                }
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "p_" + n[0], eye, look, 1.4f);
            }
        }

        static IEnumerator Mine(AutoPilot pilot, PlayerAgent player)
        {
            if (Deadzone.set == null)
            {
                pilot.Note("FALHA sem zona");
                yield break;
            }
            const float eye = -13.4f;
            for (int k = 0; k < tunnels.Length; k++)
            {
                float[] line = tunnels[k];
                for (int i = 0; i + 3 < line.Length; i += 2)
                {
                    var from = new Vector3(line[i], eye, line[i + 1]);
                    var to = new Vector3(line[i + 2], eye, line[i + 3]);
                    Vector3 way = (to - from).normalized;
                    var side = new Vector3(way.z, 0f, -way.x);
                    yield return AutoPilot7ZONAS.Gaze(pilot, player, $"m{k}_{i / 2}_a", Deadzone.World(from + way * 0.6f), Deadzone.World(from + way * 4f + side * 2.4f + Vector3.up * 0.2f), 0.7f);
                    yield return AutoPilot7ZONAS.Gaze(pilot, player, $"m{k}_{i / 2}_b", Deadzone.World((from + to) * 0.5f), Deadzone.World((from + to) * 0.5f - way * 1.4f - side * 2.4f + Vector3.up * 0.5f), 0.7f);
                }
            }
            for (int i = 0; i < 6; i++)
            {
                float turn = i * Mathf.PI / 3f;
                var heart = new Vector3(-33f, eye, 20f);
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "m9_salao" + i, Deadzone.World(heart), Deadzone.World(heart + new Vector3(Mathf.Sin(turn) * 8f, 1.2f, Mathf.Cos(turn) * 8f)), 0.8f);
            }
        }

        static Vector3 Ground(float x, float z, float up) => new Vector3(x, Mathf.Max(Game.terrain.SurfaceHeight(x, z), Game.terrain.seaLevel) + up, z);

        static Vector3 Floor(float x, float z, float up) => new Vector3(x, Mathf.Max(Game.terrain.GetHeight(x, z), Game.terrain.seaLevel) + up, z);

        static IEnumerator Rivers(AutoPilot pilot, PlayerAgent player)
        {
            float stride = Number("-passo", 12f);
            IReadOnlyList<Vector2[]> streams = Game.terrain.shape.cavernStreams;
            for (int s = 0; s < streams.Count; s++)
            {
                Vector2[] line = streams[s];
                float run = stride;
                int shot = 0;
                for (int i = 1; i + 6 < line.Length; i++)
                {
                    run += Vector2.Distance(line[i], line[i - 1]);
                    if (run < stride) continue;
                    if (Game.terrain.GetHeight(line[i].x, line[i].y) < Game.terrain.seaLevel - 1.6f) break;
                    run = 0f;
                    Vector2 way = (line[i + 1] - line[i - 1]).normalized;
                    var side = new Vector2(-way.y, way.x) * (shot % 2 == 0 ? 6.2f : -6.2f);
                    Vector2 stand = line[i] + side;
                    Vector2 ahead = line[Mathf.Min(line.Length - 1, i + 4)];
                    Vector2 look = line[i] + (ahead - line[i]).normalized * 5f;
                    Vector3 eye = Ground(stand.x, stand.y, 1.7f);
                    pilot.Note($"rio {s} foto {shot:00}: olho {eye.x:0.0},{eye.y:0.0},{eye.z:0.0}");
                    yield return AutoPilot7ZONAS.Gaze(pilot, player, $"r{s}_{shot:00}", eye, Ground(look.x, look.y, 0.4f), 0.5f);
                    shot++;
                }
            }
            yield return Culverts(pilot, player);
            IReadOnlyList<CavernCascade> falls = Game.terrain.cavernFalls;
            for (int i = 0; i < falls.Count; i++)
            {
                var inward = new Vector3(falls[i].inward.x, 0f, falls[i].inward.y);
                var side = new Vector3(-inward.z, 0f, inward.x);
                Vector3 eye = falls[i].foot + inward * 15f + side * 9f;
                yield return AutoPilot7ZONAS.Gaze(pilot, player, $"r{i}_z_pe", Ground(eye.x, eye.z, 1.7f), falls[i].foot + Vector3.up * 1.5f, 1f);
                yield return AutoPilot7ZONAS.Gaze(pilot, player, $"r{i}_z_pe_perto", Ground(falls[i].foot.x + inward.x * 8f - side.x * 4f, falls[i].foot.z + inward.z * 8f - side.z * 4f, 1.7f), falls[i].foot + inward * 3f, 1f);
                eye = falls[i].lip + inward * 34f + side * 12f;
                yield return AutoPilot7ZONAS.Gaze(pilot, player, $"r{i}_z_topo", eye - Vector3.up * 6f, falls[i].lip, 1f);
            }
        }

        static IEnumerator Culverts(AutoPilot pilot, PlayerAgent player)
        {
            IReadOnlyList<Vector4> mouths = CavernCulverts.mouths;
            for (int i = 0; i < mouths.Count; i++)
            {
                var foot = new Vector3(mouths[i].x, mouths[i].y, mouths[i].z);
                Vector3 outward = Quaternion.Euler(0f, mouths[i].w, 0f) * Vector3.forward;
                Vector3 side = Quaternion.Euler(0f, 90f, 0f) * outward;
                Vector3 eye = foot + outward * 7f + side * 5f;
                yield return AutoPilot7ZONAS.Gaze(pilot, player, $"c{i:00}", new Vector3(eye.x, Mathf.Max(Game.terrain.GetHeight(eye.x, eye.z) + 1.7f, foot.y + 1.7f), eye.z), foot + Vector3.up * 0.7f, 0.7f);
            }
        }

        static IEnumerator Hollows(AutoPilot pilot, PlayerAgent player)
        {
            IReadOnlyList<CaveLayout> caves = Game.terrain.caves;
            for (int c = 0; c < caves.Count; c++)
            {
                CaveLayout cave = caves[c];
                for (int m = 0; m < cave.mouths.Count && m < 1; m++)
                {
                    Vector3 mouth = cave.mouths[m].position;
                    var outward = new Vector3(cave.mouths[m].outward.x, 0f, cave.mouths[m].outward.y);
                    Vector3 stand = mouth + outward * 9f;
                    yield return AutoPilot7ZONAS.Gaze(pilot, player, $"g{c}_boca{m}", Floor(stand.x, stand.z, 1.7f), mouth + Vector3.up * 1.6f, 0.8f);
                    stand = mouth - outward * 6f;
                    Vector3 deep = mouth - outward * 14f;
                    yield return AutoPilot7ZONAS.Gaze(pilot, player, $"g{c}_dentro{m}", Floor(stand.x, stand.z, 1.7f), Floor(deep.x, deep.z, 1.5f), 0.8f);
                }
                for (int k = 0; k < cave.chambers.Count && k < 2; k++)
                {
                    Vector3 heart = cave.chambers[k].center;
                    for (int i = 0; i < 2; i++)
                    {
                        Vector3 eye = Floor(heart.x, heart.z, 1.7f);
                        yield return AutoPilot7ZONAS.Gaze(pilot, player, $"g{c}_sala{k}_{i}", eye, eye + new Vector3(i == 0 ? 6f : -6f, 1f, i == 0 ? 3f : -4f), 0.8f);
                    }
                }
            }
        }

        static IEnumerator Cliffs(AutoPilot pilot, PlayerAgent player)
        {
            var random = new System.Random(77);
            int taken = 0;
            int wanted = Mathf.RoundToInt(Number("-falesias", 12f));
            for (int k = 0; k < 4000 && taken < wanted; k++)
            {
                float turn = (float)random.NextDouble() * Mathf.PI * 2f;
                float reach = 180f + (float)random.NextDouble() * 370f;
                float x = Mathf.Cos(turn) * reach;
                float z = Mathf.Sin(turn) * reach;
                float here = Game.terrain.GetHeight(x, z);
                if (here < Game.terrain.seaLevel + 1f || Game.terrain.GetNormal(x, z).y < 0.9f) continue;
                float yaw = (float)random.NextDouble() * Mathf.PI * 2f;
                var way = new Vector3(Mathf.Cos(yaw), 0f, Mathf.Sin(yaw));
                Vector3 eye = Ground(x, z, 1.7f);
                if (!Physics.Raycast(eye, way, out RaycastHit hit, 14f, Layers.worldMask, QueryTriggerInteraction.Ignore) || hit.distance < 4f || !hit.collider.name.StartsWith("Falésia")) continue;
                pilot.Note($"falésia {taken:00}: olho {eye.x:0.0},{eye.y:0.0},{eye.z:0.0} alvo {hit.point.x:0.0},{hit.point.y:0.0},{hit.point.z:0.0}");
                yield return AutoPilot7ZONAS.Gaze(pilot, player, $"f_{taken:00}", eye, hit.point + Vector3.up * 1.2f, 0.7f);
                taken++;
            }
        }

        static IEnumerator Crossed(AutoPilot pilot, PlayerAgent player)
        {
            var counts = new Dictionary<string, int>();
            var spots = new List<Gap>();
            int props = 0;
            int hanging = 0;
            foreach (Collider body in Object.FindObjectsByType<Collider>(FindObjectsSortMode.None))
            {
                if (body.isTrigger || body.transform.parent == null || body.transform.parent.name != "Props" || body.name.StartsWith("Orelhas")) continue;
                props++;
                Bounds box = body.bounds;
                Vector3 foot = body.transform.position;
                float ground = Game.terrain.SurfaceHeight(foot.x, foot.z);
                if (foot.y > Game.terrain.seaLevel + 0.4f && (foot.y > ground + 0.35f || box.min.y > ground + 0.3f))
                {
                    bool held = Physics.Raycast(foot + Vector3.up * 0.6f, Vector3.down, out RaycastHit under, 1.6f, Layers.worldMask, QueryTriggerInteraction.Ignore) && under.collider != body;
                    if (!held && !Physics.CheckSphere(foot, 0.6f, Layers.worldMask & ~(1 << body.gameObject.layer), QueryTriggerInteraction.Ignore))
                    {
                        hanging++;
                        spots.Add(new Gap { foot = foot, size = 10f + foot.y - ground, name = "no ar " + body.name });
                    }
                }
                foreach (Collider other in Physics.OverlapSphere(foot + Vector3.up * 0.9f, 0.2f, Layers.worldMask, QueryTriggerInteraction.Ignore))
                {
                    if (other == body || other.transform.parent != null && other.transform.parent.name == "Props" || other.name.StartsWith("Bloco") || other.name.StartsWith("Chunk") || other.transform.IsChildOf(body.transform) || body.transform.IsChildOf(other.transform)) continue;
                    string key = body.name + " em " + (other.transform.parent != null ? other.transform.parent.name + "/" : string.Empty) + other.name;
                    counts.TryGetValue(key, out int n);
                    counts[key] = n + 1;
                    spots.Add(new Gap { foot = foot, size = 90f, name = key });
                    break;
                }
            }
            pilot.Note($"props {props}, no ar {hanging}, atravessados {spots.Count - hanging}");
            foreach (KeyValuePair<string, int> pair in counts) pilot.Note($"   {pair.Value} x {pair.Key}");
            spots.Sort((a, b) => b.size.CompareTo(a.size));
            for (int i = 0; i < spots.Count && i < 24; i++)
            {
                Vector3 away = new Vector3(-spots[i].foot.x, 0f, -spots[i].foot.z).normalized;
                Vector3 eye = spots[i].foot + away * 5.5f;
                pilot.Note($"   x{i:00} {spots[i].name} {spots[i].size:0.0} em {spots[i].foot.x:0.0},{spots[i].foot.y:0.0},{spots[i].foot.z:0.0}");
                yield return AutoPilot7ZONAS.Gaze(pilot, player, $"x{i:00}", new Vector3(eye.x, Mathf.Max(spots[i].foot.y, Game.terrain.SurfaceHeight(eye.x, eye.z)) + 1.7f, eye.z), spots[i].foot + Vector3.up * 0.8f, 0.7f);
            }
        }

        static bool Surface(Vector2 point, float height, out float y)
        {
            y = 0f;
            bool found = false;
            foreach (RaycastHit hit in Physics.RaycastAll(new Vector3(point.x, height + 3f, point.y), Vector3.down, 7f, Layers.worldMask, QueryTriggerInteraction.Ignore))
            {
                if (!hit.collider.name.StartsWith("Pista") || found && hit.point.y < y) continue;
                y = hit.point.y;
                found = true;
            }
            return found;
        }

        static IEnumerator Roads(AutoPilot pilot, PlayerAgent player)
        {
            var found = new List<Gap>();
            int checks = 0;
            int bare = 0;
            foreach (RoadLine line in Game.terrain.roadMap.lines)
            {
                for (float s = 3f; s < line.length - 3f; s += 3f)
                {
                    Vector2 point = line.PointAt(s, out Vector2 tangent);
                    var side = new Vector2(-tangent.y, tangent.x);
                    float half = line.WidthAt(s) * 0.5f;
                    float middle = Game.terrain.GetHeight(point.x, point.y);
                    for (int k = -1; k <= 1; k++)
                    {
                        Vector2 edge = point + side * (k * (half - 0.15f));
                        checks++;
                        if (!Surface(edge, middle, out float y))
                        {
                            bare++;
                            continue;
                        }
                        float ground = Game.terrain.GetHeight(edge.x, edge.y);
                        Vector2 beside = point + side * (k * (half + 0.7f));
                        float outside = Game.terrain.GetHeight(beside.x, beside.y);
                        float bad = Mathf.Max(ground - y - 0.02f, y - outside - 0.45f);
                        if (k == 0) bad = Mathf.Max(ground - y - 0.02f, y - ground - 0.4f);
                        if (bad < 0.12f) continue;
                        bool known = false;
                        var foot = new Vector3(edge.x, y, edge.y);
                        for (int i = 0; i < found.Count; i++) known |= (found[i].foot - foot).sqrMagnitude < 100f;
                        if (known) continue;
                        Vector2 eye = edge + side * ((k == 0 ? 1 : k) * 4.5f) - tangent * 4f;
                        found.Add(new Gap { eye = Ground(eye.x, eye.y, 1.6f), foot = foot, size = bad, name = $"{line.kind} chao {ground - y:+0.00;-0.00} fora {outside - y:+0.00;-0.00}" });
                    }
                }
            }
            found.Sort((a, b) => b.size.CompareTo(a.size));
            pilot.Note($"estradas: {checks} medidas, {bare} sem pista, {found.Count} trechos ruins");
            for (int i = 0; i < found.Count && i < 12; i++)
            {
                pilot.Note($"   estrada {i}: {found[i].size:0.00} em {found[i].foot.x:0.0},{found[i].foot.y:0.0},{found[i].foot.z:0.0} {found[i].name}");
                yield return AutoPilot7ZONAS.Gaze(pilot, player, $"e{i:00}", found[i].eye, found[i].foot, 0.7f);
            }
            float left = 60f;
            int shot = 0;
            foreach (RoadLine line in Game.terrain.roadMap.lines)
            {
                for (float s = 6f; s < line.length - 12f && shot < 30; s += 6f)
                {
                    left += 6f;
                    if (left < 90f) continue;
                    left = 0f;
                    Vector2 point = line.PointAt(s, out Vector2 tangent);
                    Vector2 stand = point + new Vector2(-tangent.y, tangent.x) * (line.WidthAt(s) * 0.5f + 2f);
                    Vector2 look = line.PointAt(Mathf.Min(line.length, s + 9f), out _);
                    yield return AutoPilot7ZONAS.Gaze(pilot, player, $"ez{shot:00}", Ground(stand.x, stand.y, 1.7f), Ground(look.x, look.y, 0.2f), 0.6f);
                    shot++;
                }
            }
        }

        struct Gap
        {
            public Vector3 eye;
            public Vector3 foot;
            public float size;
            public string name;
        }

        static IEnumerator Gaps(AutoPilot pilot, PlayerAgent player)
        {
            string only = Option("-lugar", string.Empty);
            int keep = Mathf.RoundToInt(Number("-porlugar", 4f));
            IReadOnlyList<PoiSite> sites = Game.pois.siteList;
            for (int n = 0; n < sites.Count; n++)
            {
                PoiSite site = sites[n];
                string label = site.cavern.Length > 0 ? site.cavern : site.info.kind + site.layout;
                if (only.Length > 0 && !only.Contains(label)) continue;
                var random = new System.Random(900 + n);
                var found = new List<Gap>();
                Vector3 center = site.info.position;
                float radius = site.info.radius;
                player.ServerTeleport(center + Vector3.up * 3f, 0f);
                yield return new WaitForSeconds(0.5f);
                int walls = 0;
                for (int k = 0; k < 900; k++)
                {
                    float turn = (float)random.NextDouble() * Mathf.PI * 2f;
                    float reach = Mathf.Sqrt((float)random.NextDouble()) * (radius + 8f);
                    float x = center.x + Mathf.Cos(turn) * reach;
                    float z = center.z + Mathf.Sin(turn) * reach;
                    float floor = Game.terrain.GetHeight(x, z);
                    var stand = new Vector3(x, floor, z);
                    if (Physics.CheckSphere(stand + Vector3.up * 1.2f, 0.5f, Layers.worldMask, QueryTriggerInteraction.Ignore) || Physics.Raycast(stand + Vector3.up * 1.2f, Vector3.up, 14f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                    for (int d = 0; d < 8; d++)
                    {
                        Vector3 way = Quaternion.Euler(0f, d * 45f + k * 7f, 0f) * Vector3.forward;
                        if (!Physics.Raycast(stand + Vector3.up * 1.2f, way, out RaycastHit hit, 7f, Layers.worldMask, QueryTriggerInteraction.Ignore) || hit.distance < 1.6f || Mathf.Abs(hit.normal.y) > 0.35f || hit.collider.name.StartsWith("Falésia") || hit.collider.name.StartsWith("Bloco")) continue;
                        walls++;
                        Vector3 near = hit.point - way * 0.8f;
                        float ground = Game.terrain.GetHeight(near.x, near.z);
                        float size = 0f;
                        for (float h = 0.06f; h < 1.1f; h += 0.08f)
                        {
                            if (Physics.Raycast(new Vector3(near.x, ground + h, near.z), way, 1.7f, Layers.worldMask, QueryTriggerInteraction.Ignore)) break;
                            size = h;
                        }
                        if (size < 0.13f) continue;
                        bool known = false;
                        for (int i = 0; i < found.Count; i++) known |= (found[i].foot - hit.point).sqrMagnitude < 9f;
                        if (known) continue;
                        Vector3 back = -way * 3.2f + Quaternion.Euler(0f, 90f, 0f) * way * 1.4f;
                        Vector3 eye = hit.point + back;
                        eye.y = Game.terrain.GetHeight(eye.x, eye.z) + 1.5f;
                        found.Add(new Gap { eye = eye, foot = new Vector3(hit.point.x, Game.terrain.GetHeight(hit.point.x, hit.point.z) + 0.3f, hit.point.z), size = size, name = hit.collider.transform.parent != null ? hit.collider.transform.parent.name + "/" + hit.collider.name : hit.collider.name });
                    }
                }
                found.Sort((a, b) => b.size.CompareTo(a.size));
                pilot.Note($"lugar {n} {label} raio {radius:0}: {walls} paredes, {found.Count} vãos");
                for (int i = 0; i < found.Count && i < keep; i++)
                {
                    pilot.Note($"   vão {i}: {found[i].size:0.00} m em {found[i].foot.x:0.0},{found[i].foot.y:0.0},{found[i].foot.z:0.0} {found[i].name}");
                    yield return AutoPilot7ZONAS.Gaze(pilot, player, $"v{n:00}_{label}_{i}", found[i].eye, found[i].foot, 0.7f);
                }
            }
        }

        static IEnumerator Survey(AutoPilot pilot, PlayerAgent player)
        {
            var random = new System.Random(Mathf.RoundToInt(Number("-sorteio", 5f)));
            int wanted = Mathf.RoundToInt(Number("-olhos", 32f));
            int taken = 0;
            for (int k = 0; k < 6000 && taken < wanted; k++)
            {
                float turn = (float)random.NextDouble() * Mathf.PI * 2f;
                float reach = Mathf.Sqrt((float)random.NextDouble()) * 560f;
                float yaw = (float)random.NextDouble() * Mathf.PI * 2f;
                float x = Mathf.Cos(turn) * reach;
                float z = Mathf.Sin(turn) * reach;
                float here = Game.terrain.GetHeight(x, z);
                if (here < Game.terrain.seaLevel + 0.6f || Game.terrain.GetNormal(x, z).y < 0.86f) continue;
                Vector3 eye = Ground(x, z, 1.7f);
                if (Physics.CheckSphere(eye, 0.8f, Layers.worldMask, QueryTriggerInteraction.Ignore) || Physics.Raycast(eye, Vector3.up, 6f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                var way = new Vector3(Mathf.Cos(yaw), 0f, Mathf.Sin(yaw));
                if (Physics.Raycast(eye, way, 5f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                pilot.Note($"olho {taken:00}: {eye.x:0.0},{eye.y:0.0},{eye.z:0.0} para {eye.x + way.x * 8f:0.0},{eye.y - 1f:0.0},{eye.z + way.z * 8f:0.0}");
                yield return AutoPilot7ZONAS.Gaze(pilot, player, $"o_{taken:00}", eye, eye + way * 8f + Vector3.down, 0.6f);
                taken++;
            }
        }
    }
}
