using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot83PRENDE
    {
        const float frame = 0.02f;
        static Vector2 push;
        static bool rising;

        public static void Register()
        {
            AutoPilot.RegisterMode("prende", (pilot, player, t) =>
            {
                GameInput.simulatedMove = push;
                GameInput.simulatedRise = rising;
                if (t < 1.5f || !pilot.Once("prende")) return;
                pilot.Once("timeout");
                pilot.StartCoroutine(Run(pilot, player));
            });
        }

        static string N(float value, string format = "0.0") => value.ToString(format, CultureInfo.InvariantCulture);

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            foreach (string note in AbismoPreview.notes) if (!note.StartsWith("prévia")) pilot.Note(note);
            int most = int.Parse(AutoPilot80MAPA.Option("-provar", "80"));
            bool all = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-detalhe") >= 0;
            float least = float.Parse(AutoPilot80MAPA.Option("-minimo", "0"), CultureInfo.InvariantCulture);
            foreach (string where in AutoPilot80MAPA.Option("-mapas", System.Array.IndexOf(Game.data.maps, Game.terrain.map).ToString()).Split(','))
            {
                foreach (string part in AutoPilot80MAPA.Option("-sementes", pilot.worldSeed.ToString()).Split(','))
                {
                    if (!int.TryParse(where, out int map) || !int.TryParse(part, out int seed)) continue;
                    if (Game.terrain.seed != seed || Game.terrain.map != Game.data.Map(map)) Game.terrain.GenerateWorld(Game.data.Map(map), seed, pilot.worldGeneration);
                    yield return null;
                    yield return new WaitForFixedUpdate();
                    var watch = System.Diagnostics.Stopwatch.StartNew();
                    string laps = AutoPilot80MAPA.Option("-nada", string.Empty);
                    if (laps.Length > 0) yield return Laps(pilot, player, laps);
                    if (laps.Length > 0 && most == 0) continue;
                    List<Collider> leaves = OpenDoors();
                    var fine = new List<Vector3>();
                    foreach (PoiSite site in Game.pois.siteList) fine.Add(new Vector3(site.center.x, Mathf.Min(site.info.radius, 110f) + 3f, site.center.y));
                    foreach (AbismoStand stand in AbismoPlaces.stands) if (stand.set != null) fine.Add(new Vector3(stand.position.x, Mathf.Min(stand.set.reach, 110f) + 3f, stand.position.z));
                    MapSurvey survey = null;
                    List<MapSurvey.Pocket> pockets = null;
                    for (int pass = 0; pass < 2; pass++)
                    {
                        survey = new MapSurvey(Game.terrain);
                        foreach (Vector3 circle in fine) survey.MarkFine(new Vector2(circle.x, circle.z), circle.y);
                        survey.Scan();
                        survey.Join();
                        survey.Explore(Home(survey));
                        pockets = survey.Pockets(survey.back);
                        if (pockets.Count == 0) break;
                        foreach (MapSurvey.Pocket pocket in pockets) fine.Add(new Vector3(pocket.center.x, Mathf.Min(Mathf.Sqrt(pocket.area), 40f) + 5f, pocket.center.z));
                        yield return null;
                    }
                    pockets.RemoveAll(pocket => pocket.area < least);
                    float ground = 0f;
                    for (int i = 0; i < survey.nodeCount; i++) if (survey.forward[i]) ground += survey.Area(i);
                    int inside = 0;
                    int wet = 0;
                    var lines = new List<string>();
                    foreach (MapSurvey.Pocket pocket in pockets)
                    {
                        pocket.near = AutoPilot80MAPA.Place(pocket.deepest, out pocket.inPlace);
                        bool water = pocket.deepest.y < Game.terrain.WaterLevelAt(pocket.deepest.x, pocket.deepest.z) - 1f;
                        if (pocket.inPlace) inside++;
                        if (water) wet++;
                        lines.Add($"{(water ? "água" : "seco")} {AutoPilot80MAPA.At(pocket.deepest)} {N(pocket.area, "0.00")} m2, saída {(pocket.depth > 900f ? "sem borda" : N(pocket.depth, "0.00"))} m acima, {pocket.near}{Local(pocket.deepest)}, cerca: {AutoPilot80MAPA.Around(pocket.deepest, 1.6f)}");
                    }
                    foreach (Collider leaf in leaves) if (leaf != null) leaf.enabled = true;
                    Physics.SyncTransforms();
                    string count = $"{pockets.Count} suspeitas ({inside} em lugares, {wet} na água), alcança {ground:0} m2, varredura {watch.ElapsedMilliseconds / 1000f:0} s";
                    int stuck = 0;
                    for (int i = 0; i < pockets.Count; i++)
                    {
                        string verdict = string.Empty;
                        if (i < most)
                        {
                            bool free = false;
                            yield return Try(player, survey, pockets[i], done => free = done);
                            verdict = free ? "jogador saiu: " : "JOGADOR PRESO: ";
                            if (!free) stuck++;
                        }
                        if (all || !verdict.StartsWith("jogador")) pilot.Note($"   {verdict}{lines[i]}");
                    }
                    pilot.Note($"{(stuck == 0 ? "OK" : "FALHA")} prende mapa {map} semente {seed}: jogador preso em {stuck} de {Mathf.Min(most, pockets.Count)} provadas, {count}, tudo {watch.ElapsedMilliseconds / 1000f:0} s");
                    survey = null;
                    System.GC.Collect();
                    yield return null;
                }
            }
            pilot.Leave();
        }

        static IEnumerator Laps(AutoPilot pilot, PlayerAgent player, string text)
        {
            string[] halves = text.Split(':');
            AbismoStand stand = AbismoPlaces.stands.Find(one => one.id == halves[0] && one.set != null);
            if (stand.set == null) yield break;
            float side = stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
            Time.captureDeltaTime = frame;
            string[] laps = halves[1].Split(';');
            int passed = 0;
            foreach (string lap in laps)
            {
                var stops = new List<Vector3>();
                foreach (string pair in lap.Split('>'))
                {
                    string[] xz = pair.Split(',');
                    stops.Add(stand.World(new Vector3(float.Parse(xz[0], CultureInfo.InvariantCulture) * side, 0f, float.Parse(xz[1], CultureInfo.InvariantCulture))));
                }
                float level = Game.terrain.WaterLevelAt(stops[0].x, stops[0].z);
                player.ServerTeleport(new Vector3(stops[0].x, level - 1.2f, stops[0].z), 0f);
                yield return new WaitForSeconds(0.4f);
                int stop = 1;
                string trail = string.Empty;
                float clock = 0f;
                while (stop < stops.Count && clock < 14f)
                {
                    Vector3 way = stops[stop] - player.transform.position;
                    way.y = 0f;
                    if (way.magnitude < 0.6f)
                    {
                        trail += $" {N(player.transform.position.y - level, "0.0")}";
                        stop++;
                        clock = 0f;
                        continue;
                    }
                    player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 0f);
                    push = Vector2.up;
                    rising = player.motor.isSwimming;
                    player.vitals.ServerHeal(1000f);
                    yield return null;
                    clock += Time.deltaTime;
                }
                push = Vector2.zero;
                rising = false;
                float above = player.transform.position.y - level;
                bool fine = stop == stops.Count && above > 1.8f;
                if (fine) passed++;
                else pilot.Note($"FALHA nada {lap}: parou no ponto {stop} de {stops.Count - 1}, pés {N(above, "0.00")} m acima da água, alturas{trail}");
            }
            Time.captureDeltaTime = 0f;
            pilot.Note($"{(passed == laps.Length ? "OK" : "FALHA")} prende nadando em {halves[0]}: saiu da água em {passed} de {laps.Length} trajetos");
        }

        static List<Collider> OpenDoors()
        {
            var leaves = new List<Collider>();
            foreach (WorldDoor door in Object.FindObjectsByType<WorldDoor>(FindObjectsSortMode.None))
            {
                foreach (Collider leaf in door.GetComponentsInChildren<Collider>())
                {
                    if (!leaf.enabled) continue;
                    leaf.enabled = false;
                    leaves.Add(leaf);
                }
            }
            Physics.SyncTransforms();
            return leaves;
        }

        static int Home(MapSurvey survey)
        {
            int gate = Game.terrain.biome == Biome.Cavern ? AutoPilot80MAPA.Gate(survey) : -1;
            if (gate >= 0) return gate;
            int best = -1;
            int most = 0;
            IReadOnlyList<Vector3> spots = Game.pois.spawnPoints;
            for (int i = 0; i < 6 && i < spots.Count; i++)
            {
                int node = survey.Nearest(spots[i * spots.Count / Mathf.Min(6, spots.Count)], 4f);
                if (node < 0) continue;
                bool[] seen = survey.Flood(node, true, MapSurvey.Effort.Jump);
                int count = 0;
                for (int k = 0; k < seen.Length; k++) if (seen[k]) count++;
                if (count <= most) continue;
                most = count;
                best = node;
            }
            return best;
        }

        static string Local(Vector3 point)
        {
            foreach (AbismoStand stand in AbismoPlaces.stands)
            {
                if (stand.set == null) continue;
                Vector3 local = stand.Local(point);
                if (new Vector2(local.x, local.z).magnitude > stand.set.reach + 4f || Mathf.Abs(local.y) > 90f) continue;
                float side = stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
                return $" [{stand.id} {N(local.x * side)} {N(local.y)} {N(local.z)}]";
            }
            return string.Empty;
        }

        static IEnumerator Try(PlayerAgent player, MapSurvey survey, MapSurvey.Pocket pocket, System.Action<bool> tell)
        {
            Time.captureDeltaTime = frame;
            bool free = false;
            Vector3 start = pocket.deepest;
            float level = Game.terrain.WaterLevelAt(start.x, start.z);
            foreach (int node in pocket.members) if (survey.Is(node, MapSurvey.swim) && Vector3.Distance(survey.Place(node), pocket.center) < Vector3.Distance(start, pocket.center) + (start.y < level - 1.5f ? 100f : 0f)) start = survey.Place(node);
            Vector3 first = start;
            List<int> low = pocket.members.FindAll(node => survey.Place(node).y < first.y + 0.6f);
            if (low.Count == 0) low = pocket.members;
            for (int turn = 0; turn < 28 && !free; turn++)
            {
                push = Vector2.zero;
                if (turn >= 10) start = survey.Place(low[(turn - 10) * low.Count / 18]);
                if (turn >= 10 && first.y < level - 1f && !survey.Is(survey.Nearest(start, 0.5f), MapSurvey.swim)) start = first;
                player.ServerTeleport(start + Vector3.up * 0.06f, 0f);
                yield return new WaitForSeconds(0.3f);
                Vector3 way = pocket.exit - start;
                float yaw = turn == 0 ? Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg : (turn - 1) * (turn < 10 ? 40f : 140f) + (turn < 10 ? 0f : 20f);
                player.motor.Face(yaw, 0f);
                push = Vector2.up;
                float far = 0f;
                float moved = 0f;
                for (float clock = 0f; clock < 3.2f && !free; clock += Time.deltaTime)
                {
                    rising = player.motor.isSwimming;
                    if (player.motor.isGrounded) GameInput.SimulatePress(GameButton.Jump);
                    player.vitals.ServerHeal(1000f);
                    yield return null;
                    float gone = Vector3.Distance(player.transform.position, start);
                    if (gone > far + 0.1f)
                    {
                        far = gone;
                        moved = clock;
                    }
                    if (clock > moved + 1.2f) break;
                    if (gone < 1.2f || !player.motor.isGrounded && !player.motor.isSwimming) continue;
                    int node = survey.Nearest(player.transform.position, 0.5f);
                    free = node >= 0 && survey.back[node] || gone > Mathf.Sqrt(pocket.area) * 1.5f + 8f;
                }
            }
            push = Vector2.zero;
            rising = false;
            Time.captureDeltaTime = 0f;
            tell(free);
        }
    }
}
