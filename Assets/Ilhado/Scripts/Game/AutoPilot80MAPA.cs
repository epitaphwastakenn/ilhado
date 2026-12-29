using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80MAPA
    {
        const float slabHeight = 420f;
        static Vector2 push;
        static bool floating;

        public static void Register()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-mapaConfere") >= 0 || System.Array.IndexOf(args, "-mapaMargem") >= 0 || System.Array.IndexOf(args, "-prende") >= 0) PoiGenerator.bare = true;
            Mode("mapaConfere", Check);
            Mode("mapaPulo", Leap);
            Mode("mapaSalvo", Saved);
            Mode("mapaMargem", Shores);
            Mode("mapaFotos", Photos);
        }

        static void Mode(string flag, System.Func<AutoPilot, PlayerAgent, IEnumerator> run)
        {
            AutoPilot.RegisterMode(flag, (pilot, player, t) =>
            {
                GameInput.simulatedMove = push;
                if (floating) GameInput.simulatedRise = player.motor.isSwimming;
                if (t < 1.5f || !pilot.Once(flag)) return;
                pilot.Once("timeout");
                pilot.StartCoroutine(run(pilot, player));
            });
        }

        internal static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static string N(float value, string format = "0.0") => value.ToString(format, CultureInfo.InvariantCulture);

        internal static string At(Vector3 point) => $"({N(point.x, "0")}, {N(point.y)}, {N(point.z, "0")})";

        static string Json(Vector3 point) => $"[{N(point.x)},{N(point.y)},{N(point.z)}]";

        static IEnumerator Check(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            foreach (string note in AbismoPreview.notes) if (!note.StartsWith("prévia")) pilot.Note(note);
            bool tryOut = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-mapaProva") >= 0;
            foreach (string part in Option("-sementes", pilot.worldSeed.ToString()).Split(','))
            {
                if (!int.TryParse(part, out int seed)) continue;
                if (Game.terrain.seed != seed || Game.terrain.biome != Biome.Cavern) Game.terrain.GenerateWorld(Game.data.Map(CavernMap.index), seed, 4);
                yield return null;
                yield return new WaitForFixedUpdate();
                List<MapSurvey.Pocket> pockets = Report(pilot, seed);
                if (tryOut) yield return Escape(pilot, player, pockets);
                System.GC.Collect();
                yield return null;
            }
            pilot.Leave();
        }

        static List<MapSurvey.Pocket> Report(AutoPilot pilot, int seed)
        {
            TerrainGenerator terrain = Game.terrain;
            PoiGenerator pois = Game.pois;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var closed = new List<Collider>();
            foreach (WorldDoor door in Object.FindObjectsByType<WorldDoor>(FindObjectsSortMode.None))
            {
                foreach (Collider leaf in door.GetComponentsInChildren<Collider>())
                {
                    if (!leaf.enabled) continue;
                    leaf.enabled = false;
                    closed.Add(leaf);
                }
            }
            Physics.SyncTransforms();
            var survey = new MapSurvey(terrain);
            foreach (AbismoStand stand in AbismoPlaces.stands) survey.MarkFine(new Vector2(stand.position.x, stand.position.z), Mathf.Min(stand.set.reach, 110f) + 3f);
            survey.Scan();
            survey.Join();
            int gate = Gate(survey);
            survey.Explore(gate);
            var json = new StringBuilder();
            json.Append($"{{\"semente\":{seed}");
            float ground = 0f;
            for (int i = 0; i < survey.nodeCount; i++) if (survey.forward[i]) ground += survey.Area(i);
            List<MapSurvey.Pocket> pockets = survey.Pockets(survey.back);
            List<MapSurvey.Pocket> hard = survey.Pockets(survey.easy);
            pilot.Note($"== semente {seed}: mundo em {terrain.lastGenerationMilliseconds} ms, varredura em {watch.ElapsedMilliseconds} ms, {survey.nodeCount} pontos, {survey.pairCount} ligações, portão {(gate >= 0 ? At(survey.Place(gate)) : "FALHA sem portão")}, alcança {ground:0} m2, terreno enchido em {terrain.filledVertices} vértices, {terrain.plugStones} pedras de degrau, {terrain.pocketsLeft} bolsões que o gerador não resolveu");
            foreach (Vector4 spot in terrain.pocketSpots) pilot.Note($"   gerador deixou {At(spot)} saída {N(spot.w)} m, estrada a menos de 3 m {terrain.roadMap.Near(spot.x, spot.z, 3f)}, riacho {terrain.shape.NearStream(spot.x, spot.z, 4f)}, gruta {terrain.IsCaveFootprint(spot.x, spot.z)}, {Place(spot, out _)}");
            Holes(pilot, pockets, "bolsoes", "(a) presos: bolsões sem saída nenhuma", 40, json);
            Holes(pilot, hard, "apertos", "(a) apertos: só se sai escalando pedra íngreme aos pulos", 25, json);
            Columns(pilot, survey, json);
            Roads(pilot, json);
            Small(pilot, survey, json);
            Invaders(pilot, json);
            Reach(pilot, survey, gate, json);
            json.Append("}");
            File.WriteAllText(Path.Combine(pilot.shotFolder, $"mapa_{seed}.json"), json.ToString());
            Probe(pilot, survey);
            Stamp(pilot, seed);
            Draw(pilot, survey, pockets, hard, seed);
            foreach (Collider leaf in closed) if (leaf != null) leaf.enabled = true;
            Physics.SyncTransforms();
            return pockets;
        }

        internal static int Gate(MapSurvey survey)
        {
            if (!Game.terrain.shape.TryCavernSite("vila", out CavernSite town)) return -1;
            Vector2 way = new Vector2(Mathf.Sin(town.yaw * Mathf.Deg2Rad), Mathf.Cos(town.yaw * Mathf.Deg2Rad)) * (town.radius + 6f);
            var point = new Vector3(town.center.x + way.x, 0f, town.center.y + way.y);
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return survey.Nearest(point, 6f);
        }

        internal static string Place(Vector3 point, out bool inside)
        {
            string name = "-";
            float least = float.MaxValue;
            inside = false;
            foreach (PoiSite site in Game.pois.siteList)
            {
                float gap = Vector2.Distance(site.center, new Vector2(point.x, point.z)) - site.info.radius;
                if (gap >= least) continue;
                least = gap;
                inside = gap < 2f;
                name = $"{Name(site)} {(gap < 0f ? "dentro" : "a " + N(gap, "0") + " m")}";
            }
            return name;
        }

        static string Name(PoiSite site) => site.layout.Length > 0 ? site.layout : site.info.name;

        internal static string Around(Vector3 point, float radius)
        {
            var names = new Dictionary<string, int>();
            foreach (Collider body in Physics.OverlapSphere(point + Vector3.up, radius, Layers.groundMask, QueryTriggerInteraction.Ignore))
            {
                string name = Owner(body);
                names.TryGetValue(name, out int count);
                names[name] = count + 1;
            }
            var text = new StringBuilder();
            foreach (KeyValuePair<string, int> pair in names) text.Append(text.Length > 0 ? ", " : string.Empty).Append(pair.Key).Append(pair.Value > 1 ? " x" + pair.Value : string.Empty);
            return text.ToString();
        }

        static string Owner(Collider body)
        {
            var set = body.GetComponentInParent<AbismoSet>();
            if (set != null) return set.id + "/" + body.name;
            var node = body.GetComponentInParent<ResourceNode>();
            return node != null ? "planta " + node.name.Replace("(Clone)", string.Empty) : body.name;
        }

        static void Holes(AutoPilot pilot, List<MapSurvey.Pocket> pockets, string key, string title, int most, StringBuilder json)
        {
            int outside = 0;
            int within = 0;
            int tiny = 0;
            float area = 0f;
            json.Append($",\"{key}\":[");
            var lines = new List<string>();
            for (int i = 0; i < pockets.Count; i++)
            {
                MapSurvey.Pocket pocket = pockets[i];
                pocket.near = Place(pocket.deepest, out pocket.inPlace);
                pocket.around = Around(pocket.deepest, 2.2f);
                if (pocket.area < 1.5f) tiny++;
                else if (pocket.inPlace) within++;
                else outside++;
                area += pocket.area;
                string depth = pocket.depth > 900f ? "sem borda" : N(pocket.depth);
                json.Append(i > 0 ? "," : string.Empty).Append($"{{\"fundo\":{Json(pocket.deepest)},\"m2\":{N(pocket.area)},\"altura\":{(pocket.depth > 900f ? "-1" : N(pocket.depth, "0.00"))},\"saida\":{Json(pocket.exit)},\"entrada\":{Json(pocket.entryFrom)},\"perto\":\"{pocket.near}\",\"cerca\":\"{pocket.around}\",\"dentro\":{(pocket.inPlace ? "true" : "false")}}}");
                lines.Add($"   bolsão {i} {At(pocket.deepest)} {N(pocket.area)} m2, saída {depth} m acima, {pocket.near}, entra de {At(pocket.entryFrom)} para {At(pocket.entryTo)}, cerca: {pocket.around}");
            }
            json.Append("]");
            pilot.Note($"{(outside + within == 0 ? "OK" : "FALHA")} {title}: {outside} no terreno, {within} em lugares, mais {tiny} frestas de até 1 m2, {area:0} m2");
            for (int i = 0; i < lines.Count && i < most; i++) pilot.Note(lines[i]);
        }

        static void Columns(AutoPilot pilot, MapSurvey survey, StringBuilder json)
        {
            json.Append(",\"colunas\":[");
            pilot.Note($"(b) colunas de ar {CavernUpdraft.all.Count}");
            for (int i = 0; i < CavernUpdraft.all.Count; i++)
            {
                CavernUpdraft draft = CavernUpdraft.all[i];
                Vector3 foot = draft.transform.position;
                string cause = Place(foot, out _);
                float low = float.MaxValue;
                float high = float.MinValue;
                for (int k = 0; k < 33; k++)
                {
                    float turn = k * Mathf.PI / 8f;
                    float reach = k == 0 ? 0f : draft.radius * (k > 16 ? 1f : 0.5f);
                    float x = foot.x + Mathf.Cos(turn) * reach;
                    float z = foot.z + Mathf.Sin(turn) * reach;
                    float ground = Physics.Raycast(new Vector3(x, foot.y + 6f, z), Vector3.down, out RaycastHit hit, 30f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.point.y : Game.terrain.GetHeight(x, z);
                    low = Mathf.Min(low, ground);
                    high = Mathf.Max(high, ground);
                }
                var inside = new List<string>();
                foreach (Collider body in Physics.OverlapCapsule(foot + Vector3.up * (draft.radius + 0.6f), foot + Vector3.up * Mathf.Max(draft.radius + 0.7f, draft.height), draft.radius, Layers.groundMask, QueryTriggerInteraction.Ignore)) if (!inside.Contains(Owner(body))) inside.Add(Owner(body));
                int start = survey.Nearest(foot, 5f);
                int[] steps = survey.Steps(start, false);
                int shelf = -1;
                int nodes = 0;
                for (int n = 0; n < survey.nodeCount; n++)
                {
                    Vector3 place = survey.Place(n);
                    float gap = new Vector2(place.x - foot.x, place.z - foot.z).magnitude;
                    float below = foot.y + draft.height - place.y;
                    if (gap > draft.radius + 10f || below > 7f || below < -1.5f || survey.Is(n, MapSurvey.steep)) continue;
                    nodes++;
                    if (shelf < 0 || steps[n] >= 0 && (steps[shelf] < 0 || steps[n] < steps[shelf])) shelf = n;
                }
                string goal = shelf >= 0 ? $"{At(survey.Place(shelf))} {Place(survey.Place(shelf), out _)}" : "nenhum pouso";
                string trip = shelf < 0 ? "-" : steps[shelf] < 0 ? "não há caminho a pé" : $"a pé {steps[shelf] * 0.5f:0} m";
                bool fine = high - low < 0.5f && inside.Count == 0 && shelf >= 0;
                json.Append(i > 0 ? "," : string.Empty).Append($"{{\"pe\":{Json(foot)},\"motivo\":\"{cause}\",\"altura\":{N(draft.height)},\"desnivel\":{N(high - low, "0.00")},\"dentro\":\"{string.Join(", ", inside)}\",\"pouso\":\"{goal}\",\"caminho\":\"{trip}\"}}");
                pilot.Note($"   {(fine ? "OK" : "FALHA")} coluna {i} {cause} {At(foot)} raio {N(draft.radius)} altura {N(draft.height)}, desnível da base {N(high - low, "0.00")}, dentro do cilindro: {(inside.Count == 0 ? "livre" : string.Join(", ", inside))}, pouso {goal} ({nodes}), {trip}");
            }
            json.Append("]");
        }

        static void Reach(AutoPilot pilot, MapSurvey survey, int gate, StringBuilder json)
        {
            int[] steps = survey.Steps(gate, true);
            json.Append(",\"a_pe\":[");
            var far = new StringBuilder();
            string lost = string.Empty;
            bool begun = false;
            foreach (PoiSite site in Game.pois.siteList)
            {
                int best = -1;
                for (int k = 0; k < 48; k++)
                {
                    float turn = k * Mathf.PI / 24f;
                    float reach = site.info.radius * (k % 2 == 0 ? 1f : 0.8f);
                    int node = survey.Nearest(new Vector3(site.center.x + Mathf.Cos(turn) * reach, site.level, site.center.y + Mathf.Sin(turn) * reach), 3f);
                    if (node >= 0 && steps[node] >= 0 && (best < 0 || steps[node] < best)) best = steps[node];
                }
                json.Append(begun ? "," : string.Empty).Append($"{{\"lugar\":\"{Name(site)}\",\"metros\":{(best < 0 ? "-1" : N(best * 0.5f, "0"))}}}");
                begun = true;
                if (best < 0) lost += " " + Name(site);
                else far.Append($" {Name(site)} {N(best * 0.5f, "0")}");
            }
            json.Append("]");
            pilot.Note($"(e) metros a pé, sem pular, do portão da vila:{far}; sem caminho seco:{(lost.Length > 0 ? lost : " nenhum")}");
        }

        static void Roads(AutoPilot pilot, StringBuilder json)
        {
            json.Append(",\"estradas\":[");
            RoadNetwork network = Game.terrain.roadMap;
            int bad = 0;
            int count = 0;
            for (int l = 0; network != null && l < network.lines.Count; l++)
            {
                RoadLine line = network.lines[l];
                for (int end = 0; end < 2; end++)
                {
                    int index = end == 0 ? line.startSite : line.endSite;
                    if (index < 0 || index >= Game.pois.siteList.Count) continue;
                    PoiSite site = Game.pois.siteList[index];
                    Vector2 tip = line.PointAt(end == 0 ? 0f : line.length, out Vector2 tangent);
                    if (end == 0) tangent = -tangent;
                    float worst = 0f;
                    Vector3 where = Vector3.zero;
                    float before = float.NaN;
                    string cause = string.Empty;
                    float deep = site.info.radius > 32f ? 9f : 3f;
                    for (int lane = -1; lane <= 1; lane++, before = float.NaN)
                    for (float s = -14f; s <= deep; s += 0.25f)
                    {
                        Vector2 point = s < 0f ? line.PointAt(end == 0 ? -s : line.length + s, out _) : tip + tangent.normalized * s;
                        point += new Vector2(-tangent.y, tangent.x).normalized * (lane * 1.6f);
                        float expected = float.IsNaN(before) ? Mathf.Max(Game.terrain.GetHeight(point.x, point.y), site.level - 30f) : before;
                        if (!Physics.Raycast(new Vector3(point.x, expected + 2.1f, point.y), Vector3.down, out RaycastHit hit, 12f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                        float rise = Mathf.Abs(hit.point.y - before);
                        if (!float.IsNaN(before) && rise > worst)
                        {
                            worst = rise;
                            where = hit.point;
                            cause = Owner(hit.collider);
                        }
                        before = hit.point.y;
                    }
                    count++;
                    if (worst <= 0.45f) continue;
                    json.Append(bad > 0 ? "," : string.Empty).Append($"{{\"lugar\":\"{Name(site)}\",\"degrau\":{N(worst, "0.00")},\"em\":{Json(where)},\"colisor\":\"{cause}\"}}");
                    bad++;
                    pilot.Note($"   degrau de {N(worst, "0.00")} m onde a estrada {l} encontra {Name(site)} em {At(where)} ({cause})");
                }
            }
            json.Append("]");
            pilot.Note($"{(bad == 0 ? "OK" : "FALHA")} (c) encontros de estrada com degrau: {bad} de {count}");
        }

        static void Invaders(AutoPilot pilot, StringBuilder json)
        {
            json.Append(",\"invasores\":[");
            var touched = new Collider[24];
            var seen = new Dictionary<string, Vector3>();
            var counts = new Dictionary<string, int>();
            bool Piece(Vector3 point, float radius, out string id)
            {
                int hits = Physics.OverlapSphereNonAlloc(point, radius, touched, Layers.groundMask, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < hits; i++)
                {
                    var set = touched[i].GetComponentInParent<AbismoSet>();
                    if (set == null) continue;
                    id = set.id;
                    return true;
                }
                id = null;
                return false;
            }
            void Tell(string id, string what, Vector3 at)
            {
                string key = $"{id} < {what}";
                seen[key] = at;
                counts.TryGetValue(key, out int count);
                counts[key] = count + 1;
            }
            foreach (ResourceNode node in Game.terrain.resourceNodes)
            {
                if (node == null) continue;
                Collider[] bodies = node.GetComponentsInChildren<Collider>();
                string name = node.name.Replace("(Clone)", string.Empty);
                string id = null;
                bool inside = Piece(node.transform.position + Vector3.up * 0.7f, 0.5f, out id);
                for (int b = 0; b < bodies.Length && !inside; b++)
                {
                    Bounds box = bodies[b].bounds;
                    int hits = Physics.OverlapBoxNonAlloc(box.center, box.extents, touched, Quaternion.identity, Layers.groundMask, QueryTriggerInteraction.Ignore);
                    for (int i = 0; i < hits && !inside; i++)
                    {
                        var set = touched[i].GetComponentInParent<AbismoSet>();
                        if (set == null || !Physics.ComputePenetration(bodies[b], bodies[b].transform.position, bodies[b].transform.rotation, touched[i], touched[i].transform.position, touched[i].transform.rotation, out _, out float depth) || depth < 0.05f) continue;
                        inside = true;
                        id = set.id;
                    }
                }
                if (inside) Tell(id, name, node.transform.position);
            }
            foreach (AbismoStand stand in AbismoPlaces.stands)
            {
                float reach = Mathf.Min(stand.set.reach, 100f);
                for (float x = -reach; x <= reach; x += 1f)
                {
                    for (float z = -reach; z <= reach; z += 1f)
                    {
                        if (x * x + z * z > reach * reach) continue;
                        foreach (RaycastHit hit in Physics.RaycastAll(new Vector3(stand.position.x + x, 260f, stand.position.z + z), Vector3.down, 300f, Layers.groundMask, QueryTriggerInteraction.Ignore))
                        {
                            if (hit.normal.y < 0.1f || hit.collider.name.StartsWith("Bloco") || hit.collider.name.StartsWith("Pista") || hit.collider.GetComponentInParent<ChallengeAltar>() != null || hit.collider.GetComponentInParent<AbismoSet>() != null || hit.collider.GetComponentInParent<ResourceNode>() != null || hit.collider.GetComponentInParent<WorldDoor>() != null) continue;
                            if (hit.point.y > Game.terrain.GetHeight(hit.point.x, hit.point.z) - 0.1f && Piece(hit.point, 0.45f, out string id)) Tell(id, hit.collider.name, hit.point);
                        }
                    }
                }
            }
            bool begun = false;
            foreach (KeyValuePair<string, int> pair in counts)
            {
                json.Append(begun ? "," : string.Empty).Append($"{{\"o_que\":\"{pair.Key}\",\"vezes\":{pair.Value},\"em\":{Json(seen[pair.Key])}}}");
                begun = true;
                pilot.Note($"   {pair.Key} x{pair.Value} em {At(seen[pair.Key])}");
            }
            json.Append("]");
            pilot.Note($"{(counts.Count == 0 ? "OK" : "FALHA")} (f) planta ou pedra encostada em peça: {counts.Count} casos");
        }

        static void Small(AutoPilot pilot, MapSurvey survey, StringBuilder json)
        {
            json.Append(",\"pequenos\":[");
            TerrainGenerator terrain = Game.terrain;
            IReadOnlyList<PoiSite> sites = Game.pois.siteList;
            int bad = 0;
            int count = 0;
            for (int s = 0; s < sites.Count; s++)
            {
                PoiSite site = sites[s];
                if (site.info.radius > 32f || site.layout == PoiPlanner.innerTrader) continue;
                count++;
                float radius = site.info.radius;
                var faults = new List<string>();
                float slopeIn = 0f;
                float slopeOut = 0f;
                Vector3 cliff = Vector3.zero;
                int wet = 0;
                var rocks = new Dictionary<string, int>();
                for (float x = -radius - 6f; x <= radius + 6f; x += 1f)
                {
                    for (float z = -radius - 6f; z <= radius + 6f; z += 1f)
                    {
                        float away = Mathf.Sqrt(x * x + z * z);
                        if (away > radius + 6f) continue;
                        var point = new Vector3(site.center.x + x, 0f, site.center.y + z);
                        float ground = terrain.GetHeight(point.x, point.z);
                        Vector3 normal = terrain.GetNormal(point.x, point.z);
                        float slope = Mathf.Acos(Mathf.Clamp01(normal.y)) * Mathf.Rad2Deg;
                        if (away < radius * 0.8f) slopeIn = Mathf.Max(slopeIn, slope);
                        else if (slope > slopeOut)
                        {
                            slopeOut = slope;
                            cliff = new Vector3(point.x, ground, point.z);
                        }
                        if (ground < terrain.WaterLevelAt(point.x, point.z) + 0.2f) wet++;
                        if (away > radius * 0.9f || !Physics.Raycast(new Vector3(point.x, ground + 14f, point.z), Vector3.down, out RaycastHit hit, 13.6f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                        string name = Owner(hit.collider);
                        if (hit.collider.GetComponentInParent<AbismoSet>() != null || !name.StartsWith("Fal") && !name.StartsWith("planta") || name.StartsWith("planta") && away > radius * 0.7f) continue;
                        rocks.TryGetValue(name, out int seen);
                        rocks[name] = seen + 1;
                    }
                }
                if (slopeIn > (site.layout == "moinho" ? 32f : 20f)) faults.Add($"chão inclinado {N(slopeIn, "0")} graus");
                if (slopeOut > 55f && site.cavern != "veu") faults.Add($"penhasco na borda {N(slopeOut, "0")} graus em {At(cliff)}{(Game.terrain.IsCaveFootprint(cliff.x, cliff.z) ? " gruta" : string.Empty)}");
                if (wet > 0 && site.cavern != "veu") faults.Add($"água em {wet} m2");
                foreach (KeyValuePair<string, int> pair in rocks) faults.Add($"{pair.Key} em {pair.Value} m2");
                for (int o = 0; o < sites.Count; o++)
                {
                    if (o == s || sites[o].layout == PoiPlanner.innerTrader) continue;
                    float gap = Vector2.Distance(sites[o].center, site.center) - sites[o].info.radius - radius;
                    if (gap < 0f) faults.Add($"sobre {Name(sites[o])} {N(-gap)} m");
                }
                RoadNetwork network = terrain.roadMap;
                for (int l = 0; network != null && l < network.lines.Count; l++)
                {
                    RoadLine line = network.lines[l];
                    if (line.startSite == s || line.endSite == s || line.site == s) continue;
                    float gap = line.Nearest(site.center, out _) - line.width * 0.5f;
                    if (gap < radius * 0.8f) faults.Add($"estrada {l} a {N(gap)} m do centro");
                }
                int start = survey.Nearest(new Vector3(site.center.x + site.forward.x * radius * 0.9f, site.level, site.center.y + site.forward.y * radius * 0.9f), 5f);
                if (start < 0 || !survey.forward[start]) faults.Add("não se chega a pé");
                else if (!survey.back[start]) faults.Add("não se sai a pé");
                if (faults.Count == 0) continue;
                json.Append(bad > 0 ? "," : string.Empty).Append($"{{\"lugar\":\"{Name(site)}\",\"em\":{Json(site.info.position)},\"faltas\":\"{string.Join("; ", faults)}\"}}");
                bad++;
                pilot.Note($"   {Name(site)} {At(site.info.position)}: {string.Join("; ", faults)}");
            }
            json.Append("]");
            pilot.Note($"{(bad == 0 ? "OK" : "FALHA")} (d) lugares pequenos com falta: {bad} de {count}");
        }

        static void Draw(AutoPilot pilot, MapSurvey survey, List<MapSurvey.Pocket> pockets, List<MapSurvey.Pocket> hard, int seed)
        {
            const int size = 1200;
            var pixels = new Color32[size * size];
            TerrainGenerator terrain = Game.terrain;
            for (int j = 0; j < size; j++)
            {
                for (int i = 0; i < size; i++)
                {
                    float x = i - size * 0.5f;
                    float z = j - size * 0.5f;
                    float ground = terrain.GetHeight(x, z);
                    float light = Mathf.Clamp01(Vector3.Dot(terrain.GetNormal(x, z), new Vector3(-0.45f, 0.75f, 0.48f)));
                    Color color = ground < terrain.WaterLevelAt(x, z) ? new Color(0.15f, 0.3f, 0.5f) : Color.Lerp(new Color(0.25f, 0.25f, 0.25f), new Color(0.75f, 0.72f, 0.65f), ground / 100f) * (0.35f + 0.8f * light);
                    color.a = 1f;
                    pixels[j * size + i] = color;
                }
            }
            void Dot(Vector3 point, int wide, Color32 color)
            {
                for (int j = -wide; j <= wide; j++)
                {
                    for (int i = -wide; i <= wide; i++)
                    {
                        int x = Mathf.RoundToInt(point.x) + size / 2 + i;
                        int z = Mathf.RoundToInt(point.z) + size / 2 + j;
                        if (x >= 0 && z >= 0 && x < size && z < size) pixels[z * size + x] = color;
                    }
                }
            }
            for (int n = 0; n < survey.nodeCount; n++) if (!survey.forward[n] && !survey.Is(n, MapSurvey.steep | MapSurvey.sunk)) Dot(survey.Place(n), 0, new Color32(120, 80, 170, 255));
            RoadNetwork network = terrain.roadMap;
            for (int l = 0; network != null && l < network.lines.Count; l++) for (float s = 0f; s < network.lines[l].length; s += 1f) Dot(new Vector3(network.lines[l].PointAt(s, out _).x, 0f, network.lines[l].PointAt(s, out _).y), 1, new Color32(230, 200, 120, 255));
            foreach (PoiSite site in Game.pois.siteList) for (float turn = 0f; turn < 6.28f; turn += 0.02f) Dot(new Vector3(site.center.x + Mathf.Cos(turn) * site.info.radius, 0f, site.center.y + Mathf.Sin(turn) * site.info.radius), 0, new Color32(90, 220, 120, 255));
            foreach (MapSurvey.Pocket pocket in hard) foreach (int node in pocket.members) Dot(survey.Place(node), 0, new Color32(255, 170, 30, 255));
            foreach (MapSurvey.Pocket pocket in pockets) foreach (int node in pocket.members) Dot(survey.Place(node), 1, new Color32(255, 40, 40, 255));
            foreach (CavernUpdraft draft in CavernUpdraft.all) Dot(draft.transform.position, 4, new Color32(60, 240, 255, 255));
            var image = new Texture2D(size, size, TextureFormat.RGB24, false);
            image.SetPixels32(pixels);
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, $"mapa_{seed}.png"), image.EncodeToPNG());
            Object.Destroy(image);
        }

        static void Stamp(AutoPilot pilot, int seed)
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-mapaCarimbo") < 0) return;
            var text = new StringBuilder();
            foreach (PoiSite site in Game.pois.siteList) text.Append($"lugar {Name(site)} {N(site.center.x)} {N(site.center.y)} {N(site.level)} {N(site.yaw)}\n");
            foreach (Vector4 pillar in Game.terrain.cavernPillars) text.Append($"pilar {N(pillar.x)} {N(pillar.z)} {N(pillar.w)}\n");
            foreach (Vector4 arch in Game.terrain.cavernArches) text.Append($"arco {N(arch.x)} {N(arch.z)} {N(arch.w)}\n");
            File.WriteAllText(Path.Combine(pilot.shotFolder, $"carimbo_{seed}.txt"), text.ToString());
            using (var writer = new BinaryWriter(File.Create(Path.Combine(pilot.shotFolder, $"altura_{seed}.bin")))) for (int j = 0; j < 600; j++) for (int i = 0; i < 600; i++) writer.Write(Game.terrain.GetHeight(i * 2f - 600f, j * 2f - 600f));
        }

        static void Probe(AutoPilot pilot, MapSurvey survey)
        {
            foreach (string part in Option("-mapaSonda", string.Empty).Split(';'))
            {
                string[] pair = part.Split(',');
                if (pair.Length < 2) continue;
                float x = float.Parse(pair[0], CultureInfo.InvariantCulture);
                float z = float.Parse(pair[1], CultureInfo.InvariantCulture);
                var text = new StringBuilder($"sonda ({N(x)}, {N(z)}) terreno {N(Game.terrain.GetHeight(x, z))}:");
                bool backs = Physics.queriesHitBackfaces;
                Physics.queriesHitBackfaces = true;
                float from = 262f;
                for (int k = 0; k < 24 && Physics.Raycast(new Vector3(x, from, z), Vector3.down, out RaycastHit hit, from + 40f, Layers.groundMask, QueryTriggerInteraction.Ignore); k++)
                {
                    text.Append($" {N(hit.point.y)}/{N(hit.normal.y, "0.00")}{(hit.collider.name.StartsWith("Bloco") ? "t" : string.Empty)}");
                    from = hit.point.y - 0.02f;
                }
                Physics.queriesHitBackfaces = backs;
                text.Append(" | pontos");
                for (int n = 0; n < survey.nodeCount; n++)
                {
                    Vector3 place = survey.Place(n);
                    if (Mathf.Abs(place.x - x) < 0.3f && Mathf.Abs(place.z - z) < 0.3f) text.Append($" {N(place.y)}{(survey.forward[n] ? "F" : "-")}{(survey.back[n] ? "B" : "-")}{(survey.easy[n] ? "E" : "-")}{(survey.Is(n, MapSurvey.steep) ? "s" : string.Empty)}");
                }
                pilot.Note(text.ToString());
            }
        }

        static IEnumerator Escape(AutoPilot pilot, PlayerAgent player, List<MapSurvey.Pocket> pockets)
        {
            int stuck = 0;
            int tried = 0;
            pockets.Sort((a, b) => a.inPlace != b.inPlace ? a.inPlace.CompareTo(b.inPlace) : b.area.CompareTo(a.area));
            Time.timeScale = 3f;
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-mapaNado") >= 0) pockets.RemoveAll(pocket => pocket.deepest.y > Game.terrain.seaLevel);
            for (int i = 0; i < pockets.Count && tried < 40; i++)
            {
                MapSurvey.Pocket pocket = pockets[i];
                if (pocket.depth > 900f || pocket.area < 1.5f) continue;
                tried++;
                bool free = false;
                float best = 0f;
                for (int turn = 0; turn < 9 && !free; turn++)
                {
                    player.ServerTeleport(pocket.deepest + Vector3.up * 0.2f, 0f);
                    yield return new WaitForSeconds(0.5f);
                    Vector3 way = pocket.exit - pocket.deepest;
                    float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg + (turn + 1) / 2 * (turn % 2 == 0 ? 40f : -40f);
                    player.motor.Face(yaw, 0f);
                    push = Vector2.up;
                    for (float clock = 0f; clock < 4.5f; clock += Time.deltaTime)
                    {
                        if (player.motor.isGrounded) GameInput.SimulatePress(GameButton.Jump);
                        player.vitals.ServerHeal(1000f);
                        best = Mathf.Max(best, player.transform.position.y - pocket.deepest.y);
                        yield return null;
                    }
                    push = Vector2.zero;
                    Vector3 gone = player.transform.position - pocket.deepest;
                    free = gone.y > pocket.exit.y - pocket.deepest.y - 0.3f || new Vector2(gone.x, gone.z).magnitude > Mathf.Sqrt(pocket.area) + 6f;
                }
                if (!free && pocket.deepest.y < Game.terrain.seaLevel) yield return Swim(pilot, player, pocket, done => free = done);
                if (!free) stuck++;
                pilot.Note($"   {(free ? "sai pulando" : "PRESO")} bolsão {i} {At(pocket.deepest)}, subiu {N(best)} de {N(pocket.exit.y - pocket.deepest.y)} m, {pocket.near}");
            }
            Time.timeScale = 1f;
            pilot.Note($"{(stuck == 0 ? "OK" : "FALHA")} prova com o jogador: preso em {stuck} de {tried} bolsões");
        }

        static IEnumerator Swim(AutoPilot pilot, PlayerAgent player, MapSurvey.Pocket pocket, System.Action<bool> tell)
        {
            Vector3 heart = Game.pois.Nearest(pocket.deepest).position;
            float turnOf = 0f;
            floating = true;
            foreach (AbismoStand stand in AbismoPlaces.stands) if (Vector3.Distance(stand.position, heart) < 1f) turnOf = stand.yaw;
            for (int side = 0; side < 4; side++)
            {
                Vector3 shore = heart + Quaternion.Euler(0f, turnOf + side * 90f, 0f) * Vector3.forward * 16f;
                player.ServerTeleport(new Vector3(pocket.center.x, Game.terrain.seaLevel - 1.2f, pocket.center.z), 0f);
                yield return new WaitForSeconds(0.5f);
                for (int leg = 0; leg < 2; leg++)
                {
                    Vector3 goal = leg == 0 ? heart : shore;
                    for (float clock = 0f; clock < 9f; clock += Time.deltaTime)
                    {
                        Vector3 way = goal - player.transform.position;
                        way.y = 0f;
                        if (way.magnitude < 0.8f) break;
                        player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 0f);
                        push = Vector2.up;
                        player.vitals.ServerHeal(1000f);
                        yield return null;
                    }
                    Vector3 local = Quaternion.Euler(0f, -turnOf, 0f) * (player.transform.position - heart);
                    pilot.Note($"   nado {side}.{leg} parou em {At(local)} da peça, tocando {Around(player.transform.position - Vector3.up * 0.4f, 0.7f)}");
                }
                push = Vector2.zero;
                if (player.transform.position.y < pocket.exit.y - 0.3f) continue;
                pilot.Note($"   nadou até o meio e subiu a escada para {At(player.transform.position)}");
                tell(true);
                yield break;
            }
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            WorldState world = Game.world;
            world.cycleAnchor.Value += world.cycleTime - world.dayLength.Value * 0.45f;
            var spots = new List<Vector3>();
            foreach (string part in Option("-mapaOlha", string.Empty).Split(';'))
            {
                string[] pair = part.Split(',');
                if (pair.Length < 2) continue;
                float x = float.Parse(pair[0], CultureInfo.InvariantCulture);
                float z = float.Parse(pair[1], CultureInfo.InvariantCulture);
                spots.Add(new Vector3(x, Game.terrain.GetHeight(x, z), z));
            }
            int most = int.Parse(Option("-mapaPedras", "6"));
            IReadOnlyList<Vector3> plugs = Game.terrain.plugSpots;
            for (int i = 0; i < plugs.Count && i < most; i++) spots.Add(plugs[i * plugs.Count / Mathf.Min(most, plugs.Count)]);
            for (int i = 0; i < spots.Count; i++)
            {
                Vector3 eye = spots[i];
                float best = -1f;
                for (int k = 0; k < 24; k++)
                {
                    Vector3 way = Quaternion.Euler(-24f - k / 12 * 24f, k * 30f, 0f) * Vector3.forward;
                    Vector3 from = spots[i] + Vector3.up * 1.2f;
                    float clear = Physics.SphereCast(from, 0.4f, way, out RaycastHit hit, 17f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.distance - 0.5f : 17f;
                    if (clear <= best + 0.5f) continue;
                    best = clear;
                    eye = from + way * clear;
                }
                player.ServerTeleport(eye + Vector3.up, 0f);
                yield return new WaitForSeconds(i == 0 ? 4f : 0.8f);
                pilot.DroneShot($"olha_{i:00}", eye, spots[i] + Vector3.up * 0.5f, 72f, 1000f);
                pilot.Note($"foto {i} {At(spots[i])}");
                yield return null;
            }
            pilot.Leave();
        }

        static void Basins(AutoPilot pilot, AbismoStand stand, int seed)
        {
            const float step = 0.3f;
            const int half = 200;
            const int side = half * 2 + 1;
            float feet = Game.terrain.seaLevel - 1.45f;
            var state = new byte[side * side];
            Vector3 Place(int x, int z, float y)
            {
                Vector3 place = stand.World(new Vector3((x - half) * step, 0f, (z - half) * step));
                place.y = y;
                return place;
            }
            bool Fits(Vector3 foot) => !Physics.CheckCapsule(foot + Vector3.up * 0.4f, foot + Vector3.up * 1.45f, 0.35f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            for (int x = 0; x < side; x++)
            {
                for (int z = 0; z < side; z++)
                {
                    Vector3 foot = Place(x, z, feet);
                    if (Game.terrain.GetHeight(foot.x, foot.z) < feet && Game.terrain.WaterLevelAt(foot.x, foot.z) > feet + 1f && Fits(foot)) state[x * side + z] = 1;
                }
            }
            bool Leaves(int x, int z)
            {
                for (int turn = 0; turn < 8; turn++)
                {
                    float angle = turn * Mathf.PI * 0.25f;
                    Vector3 near = Place(x, z, feet + 1.1f) + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 0.5f;
                    float ground = Game.terrain.GetHeight(near.x, near.z);
                    if (Physics.Raycast(near, Vector3.down, out RaycastHit hit, 1.2f, Layers.groundMask, QueryTriggerInteraction.Ignore)) ground = Mathf.Max(ground, hit.point.y);
                    if (ground > feet - 0.05f && ground < feet + 0.42f && Fits(new Vector3(near.x, ground + 0.4f, near.z))) return true;
                }
                return false;
            }
            var open = new Queue<int>();
            int closed = 0;
            for (int start = 0; start < state.Length; start++)
            {
                if (state[start] != 1) continue;
                int count = 0;
                bool exit = false;
                Vector2 sum = Vector2.zero;
                state[start] = 2;
                open.Enqueue(start);
                while (open.Count > 0)
                {
                    int cell = open.Dequeue();
                    int x = cell / side;
                    int z = cell % side;
                    count++;
                    sum += new Vector2(x - half, z - half) * step;
                    if (x == 0 || z == 0 || x == side - 1 || z == side - 1) exit = true;
                    if (!exit && Leaves(x, z)) exit = true;
                    if (x > 0 && state[cell - side] == 1) { state[cell - side] = 2; open.Enqueue(cell - side); }
                    if (x < side - 1 && state[cell + side] == 1) { state[cell + side] = 2; open.Enqueue(cell + side); }
                    if (z > 0 && state[cell - 1] == 1) { state[cell - 1] = 2; open.Enqueue(cell - 1); }
                    if (z < side - 1 && state[cell + 1] == 1) { state[cell + 1] = 2; open.Enqueue(cell + 1); }
                }
                if (exit) continue;
                closed++;
                pilot.Note($"   bolsão sem saída em ({sum.x / count:0.0}, {sum.y / count:0.0}), {count * step * step:0.0} m²");
            }
            pilot.Note($"{(closed == 0 ? "OK" : "FALHA")} água do afundado na semente {seed}: {closed} bolsões sem saída");
        }

        static IEnumerator Shores(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            float[] turns = { 52f, 92f, 128f, -48f };
            foreach (string part in Option("-sementes", pilot.worldSeed.ToString()).Split(','))
            {
                if (!int.TryParse(part, out int seed)) continue;
                if (Game.terrain.seed != seed || Game.terrain.biome != Biome.Cavern) Game.terrain.GenerateWorld(Game.data.Map(CavernMap.index), seed, 4);
                yield return new WaitForFixedUpdate();
                if (!AbismoPlaces.TryStand("afundado", out AbismoStand stand)) continue;
                Time.timeScale = 3f;
                floating = true;
                int fine = 0;
                int tried = 0;
                foreach (float turn in turns)
                {
                    Vector3 Spot(float along, float side)
                    {
                        Vector3 place = stand.World(Quaternion.Euler(0f, turn, 0f) * new Vector3(side, 0f, along));
                        place.y = Game.terrain.seaLevel - 1.2f;
                        return place;
                    }
                    for (int side = -1; side <= 1; side += 2)
                    {
                        for (float along = 44.5f; along < 49f; along += 0.75f)
                        {
                            Vector3 start = Spot(along, side * 5.6f);
                            if (Game.terrain.GetHeight(start.x, start.z) > Game.terrain.seaLevel - 1.6f || Physics.CheckCapsule(start + Vector3.up * 0.4f, start + Vector3.up * 1.4f, 0.36f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                            tried++;
                            player.ServerTeleport(start, 0f);
                            yield return new WaitForSeconds(0.5f);
                            Vector3[] legs = { Spot(54f, side * 7f), Spot(54f, 0f), Spot(40f, 0f) };
                            for (int leg = 0; leg < legs.Length; leg++)
                            {
                                for (float clock = 0f; clock < 9f; clock += Time.deltaTime)
                                {
                                    Vector3 way = legs[leg] - player.transform.position;
                                    way.y = 0f;
                                    if (way.magnitude < 0.8f) break;
                                    player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 0f);
                                    push = Vector2.up;
                                    player.vitals.ServerHeal(1000f);
                                    yield return null;
                                }
                            }
                            push = Vector2.zero;
                            bool dry = player.transform.position.y > stand.position.y - 0.6f;
                            if (dry) fine++;
                            else Debug.Log($"[Margem] parou em {At(stand.Local(player.transform.position))}, escada {turn:0}, lado {side}");
                            if (!dry) pilot.Note($"   semente {seed}, escada {turn:0}, lado {side}, a {N(along)} m: parou em {At(stand.Local(player.transform.position))}");
                        }
                    }
                }
                int free = 0;
                for (int corner = 0; corner < 8; corner++)
                {
                    float east = (corner & 1) == 0 ? 1f : -1f;
                    float north = (corner & 2) == 0 ? 1f : -1f;
                    bool turned = (corner & 4) != 0;
                    Vector3 Pool(float x, float z) => stand.World(new Vector3(east * (turned ? z : x), 0f, north * (turned ? x : z)));
                    Vector3 start = Pool(9.4f, 9.4f);
                    start.y = Game.terrain.seaLevel - 1.2f;
                    player.ServerTeleport(start, 0f);
                    yield return new WaitForSeconds(0.5f);
                    foreach (Vector3 goal in new[] { Pool(5.6f, 6.6f), Pool(3.4f, 7.4f), Pool(3f, 13.4f) })
                    {
                        for (float clock = 0f; clock < 9f; clock += Time.deltaTime)
                        {
                            Vector3 way = goal - player.transform.position;
                            way.y = 0f;
                            if (way.magnitude < 0.5f) break;
                            player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 0f);
                            push = Vector2.up;
                            player.vitals.ServerHeal(1000f);
                            yield return null;
                        }
                    }
                    push = Vector2.zero;
                    if (player.transform.position.y > stand.position.y - 0.2f) free++;
                    else pilot.Note($"   canto {east:0} {north:0}: parou em {At(stand.Local(player.transform.position))}");
                }
                pilot.Note($"{(free == 8 ? "OK" : "FALHA")} pátio alagado na semente {seed}: saiu nadando e subiu em {free} de 8 tentativas");
                Basins(pilot, stand, seed);
                Time.timeScale = 1f;
                Debug.Log($"[Margem] semente {seed}: {fine} de {tried}");
                pilot.Note($"{(fine == tried ? "OK" : "FALHA")} margem do afundado na semente {seed}: nadou e subiu a escada em {fine} de {tried} pontos");
            }
            pilot.Leave();
        }

        static IEnumerator Saved(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            yield return new WaitForSeconds(3f);
            WorldSave save = Game.save.current;
            pilot.Note($"mundo salvo {save.seed}, revisão {save.mapRevision}, refeito {save.refitted}, portas salvas {save.doors.Count} de {save.doorCount}, portas do mapa {Game.pois.doorways.Count}, caixas salvas {save.crates.Count}, caixas do mapa {Game.pois.crateSpots.Count}");
            string source = Option("-mapaOriginal", string.Empty);
            WorldSave before = source.Length > 0 && File.Exists(source) ? JsonUtility.FromJson<WorldSave>(File.ReadAllText(source)) : null;
            int bad = 0;
            foreach (PlayerSave entry in save.players)
            {
                PlayerSave old = before != null ? before.players.Find(other => other.name == entry.name) : null;
                player.ServerTeleport(Game.save.SafePosition(player, entry.position), 0f);
                yield return new WaitForSeconds(2.5f);
                Vector3 rest = player.transform.position;
                float sunk = Mathf.Abs(rest.y - entry.position.y);
                bool inside = Physics.CheckCapsule(rest + Vector3.up * 0.5f, rest + Vector3.up * 1.4f, 0.3f, Layers.groundMask, QueryTriggerInteraction.Ignore);
                push = Vector2.up;
                float far = 0f;
                for (int side = 0; side < 4; side++)
                {
                    player.motor.Face(side * 90f, 0f);
                    yield return new WaitForSeconds(0.8f);
                    far = Mathf.Max(far, Vector3.Distance(player.transform.position, rest));
                }
                push = Vector2.zero;
                bool fine = !inside && sunk < 2.5f && far > 1.5f;
                if (!fine) bad++;
                pilot.Note($"{(fine ? "OK" : "FALHA")} jogador {save.players.IndexOf(entry)}: antes {(old != null ? At(old.position) : "?")}, agora {At(entry.position)}, parou em {At(rest)}, andou {N(far)} m, {Place(rest, out _)}");
            }
            foreach (Vehicle vehicle in Object.FindObjectsByType<Vehicle>(FindObjectsSortMode.None))
            {
                VehicleSave entry = save.vehicles.Find(other => other.spot == vehicle.spotKey);
                if (entry == null) continue;
                VehicleSave old = before != null ? before.vehicles.Find(other => other.spot == entry.spot) : null;
                bool level = vehicle.transform.up.y > 0.7f && Mathf.Abs(vehicle.transform.position.y - entry.position.y) < 1.5f;
                if (!level) bad++;
                pilot.Note($"{(level ? "OK" : "FALHA")} {entry.kind}: antes {(old != null ? At(old.position) : "?")}, agora {At(vehicle.transform.position)}, em pé {N(vehicle.transform.up.y, "0.00")}, em volta: {Around(vehicle.transform.position, 2f)}");
            }
            int opened = 0;
            for (int i = 0; i < Game.pois.doorways.Count; i++) if (WorldDoors.instance != null && WorldDoors.instance.StateOf(i) != WorldDoors.closed) opened++;
            int emptied = 0;
            foreach (LootCrate crate in Object.FindObjectsByType<LootCrate>(FindObjectsSortMode.None)) if (crate.isLooted) emptied++;
            pilot.Note($"{(opened + emptied == 0 ? "OK" : "FALHA")} portas abertas {opened}, caixas já abertas {emptied}");
            if (Option("-mapaCaixas", "0") == "1" && AbismoPlaces.TryStand("ponte", out AbismoStand bridge))
                foreach (LootCrate crate in Object.FindObjectsByType<LootCrate>(FindObjectsSortMode.None))
                {
                    Vector3 local = bridge.Local(crate.transform.position);
                    if (new Vector2(local.x, local.z).magnitude < 60f) pilot.Note(string.Format(CultureInfo.InvariantCulture, "CAIXA {0:0.0000} {1:0.0000} {2:0.0000} local {3:0.00} {4:0.00} {5:0.00} aberta {6}", crate.transform.position.x, crate.transform.position.y, crate.transform.position.z, local.x, local.y, local.z, crate.isLooted));
                }
            pilot.Note($"{(bad == 0 ? "OK" : "FALHA")} mundo salvo: {bad} coisas fora do lugar");
            Game.save.SaveWorld();
            yield return new WaitForSeconds(2f);
            pilot.Leave();
        }

        static IEnumerator Leap(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Application.targetFrameRate = 60;
            var root = new GameObject("Rampas de prova");
            float[] slopes = { 48f, 56f, 64f, 72f, 78f, 81f, 84f, 87f };
            float[] ledges = { 1.2f, 1.4f, 1.55f, 1.65f, 1.8f };
            BoxCollider Slab(Vector3 center, Vector3 size, Quaternion turn)
            {
                var slab = new GameObject("Laje") { layer = Layers.world };
                slab.transform.SetParent(root.transform, false);
                slab.transform.SetPositionAndRotation(center, turn);
                var box = slab.AddComponent<BoxCollider>();
                box.size = size;
                return box;
            }
            Slab(new Vector3(0f, slabHeight - 1f, 0f), new Vector3(200f, 2f, 40f), Quaternion.identity);
            for (int i = 0; i < slopes.Length; i++)
            {
                Quaternion turn = Quaternion.Euler(-slopes[i], 0f, 0f);
                Slab(new Vector3(-80f + i * 12f, slabHeight, 8f) + turn * new Vector3(0f, -1f, 12f), new Vector3(10f, 2f, 30f), turn);
            }
            for (int i = 0; i < ledges.Length; i++) Slab(new Vector3(20f + i * 12f, slabHeight + ledges[i] * 0.5f, 13f), new Vector3(10f, ledges[i], 10f), Quaternion.identity);
            Physics.SyncTransforms();
            for (int i = 0; i < slopes.Length + ledges.Length; i++)
            {
                float x = i < slopes.Length ? -80f + i * 12f : 20f + (i - slopes.Length) * 12f;
                player.ServerTeleport(new Vector3(x, slabHeight + 0.1f, 5f), 0f);
                yield return new WaitForSeconds(0.6f);
                player.motor.Face(0f, 0f);
                push = Vector2.up;
                float best = 0f;
                for (float clock = 0f; clock < 5f; clock += Time.deltaTime)
                {
                    if (player.motor.isGrounded) GameInput.SimulatePress(GameButton.Jump);
                    best = Mathf.Max(best, player.transform.position.y - slabHeight);
                    yield return null;
                }
                pilot.Note(i < slopes.Length ? $"rampa de {slopes[i]:0} graus: subiu {N(best, "0.00")} m em 5 s, ficou em {N(player.transform.position.y - slabHeight, "0.00")}, em z {N(player.transform.position.z)}" : $"degrau de {N(ledges[i - slopes.Length], "0.00")}: chegou a {N(best, "0.00")}, ficou em {N(player.transform.position.y - slabHeight, "0.00")}, em z {N(player.transform.position.z)}, vontade {GameInput.move}, livre {GameInput.gameplayEnabled}");
                push = Vector2.zero;
            }
            pilot.Leave();
        }
    }
}
