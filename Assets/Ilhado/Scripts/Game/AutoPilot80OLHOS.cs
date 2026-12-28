using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80OLHOS
    {
        const float eyeHeight = 1.6f;

        [System.Serializable]
        sealed class Finding
        {
            public int id;
            public string classe;
            public int gravidade;
            public float[] p;
            public float[] olho;
            public float tamanho;
            public string texto;
        }

        [System.Serializable]
        sealed class View
        {
            public string nome;
            public float[] olho;
            public float[] alvo;
        }

        [System.Serializable]
        sealed class Report
        {
            public string peca;
            public Finding[] achados;
            public View[] vistas;
        }

        public static void Register()
        {
            AutoPilot.RegisterMode("olhos", (pilot, player, t) =>
            {
                if (t > 1.5f && pilot.Once("olhos")) pilot.StartCoroutine(Run(pilot, player));
            });
        }

        static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static Vector3 Point(float[] values, bool mirrored) => new Vector3(mirrored ? -values[0] : values[0], values[1], values[2]);

        static Transform Place(string piece, out bool mirrored)
        {
            mirrored = false;
            string id = piece.Substring(piece.LastIndexOf('/') + 1);
            if (AbismoPlaces.TryStand(id, out AbismoStand stand))
            {
                mirrored = stand.set.name.Contains(AbismoLibrary.mirrorSuffix);
                return stand.set.transform;
            }
            foreach (DeadzoneSet set in Object.FindObjectsByType<DeadzoneSet>(FindObjectsInactive.Exclude))
            {
                string name = set.name.Replace("(Clone)", string.Empty).Trim();
                if (name == id || name == "Zona_" + id) return set.transform;
            }
            return null;
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            AutoPilot6VEIC.CastleHour(Number(Option("-hora", "0.45")));
            string folder = Option("-olhosPasta", "Logs/detector");
            string parts = Option("-olhosPartes", "salas,achados");
            foreach (string piece in Option("-olhos", "capela").Split(','))
            {
                string path = Path.Combine(folder, piece + ".json");
                if (!File.Exists(path))
                {
                    pilot.Note("FALHA sem " + path);
                    continue;
                }
                var report = JsonUtility.FromJson<Report>(File.ReadAllText(path));
                if (report.achados == null) report.achados = new Finding[0];
                if (report.vistas == null) report.vistas = new View[0];
                Transform place = Place(report.peca, out bool mirrored);
                if (place == null)
                {
                    pilot.Note("FALHA peça fora deste mundo: " + report.peca);
                    continue;
                }
                player.ServerTeleport(place.position + Vector3.up * 30f, 0f);
                yield return new WaitForSeconds(3f);
                Game.enemies.ServerKillAll(Vector3.zero, 3000f);
                if (Option("-olhosPortas", "0") == "1") OpenDoors(place.position, Number(Option("-olhosRaio", "120")), true);
                if (Option("-olhosTerreno", "0") == "1") Ground(pilot, piece, place, mirrored);
                if (Option("-olhosIntrusos", "0") == "1") Intruders(pilot, piece, place);
                if (parts.Contains("salas")) yield return Rooms(pilot, player, piece, report, place, mirrored);
                if (parts.Contains("achados")) yield return Findings(pilot, player, piece, report, place, mirrored);
                if (Option("-olhosRio", "0") == "1" && Option("-olhosRioSo", piece) == piece) yield return River(pilot, player, piece, place);
                if (parts.Contains("arredor")) yield return Around(pilot, player, piece, place);
            }
            if (Option("-olhosVeu", "0") == "1") yield return Veil(pilot, player);
            pilot.Leave();
        }

        static IEnumerator Veil(AutoPilot pilot, PlayerAgent player)
        {
            if (Game.terrain == null || Game.terrain.shape == null || !Game.terrain.shape.TryCavernSite("veu", out CavernSite site))
            {
                pilot.Note("FALHA mundo sem o Véu");
                yield break;
            }
            foreach (string text in Option("-olhosVeuHoras", "0.3,0.72").Split(','))
            {
                float hour = Number(text);
                AutoPilot6VEIC.CastleHour(hour);
                yield return new WaitForSeconds(2.5f);
                Vector3 sun = RenderSettings.sun != null ? RenderSettings.sun.transform.forward : Vector3.down;
                Vector2 away = new Vector2(sun.x, sun.z).sqrMagnitude > 0.0001f ? new Vector2(sun.x, sun.z).normalized : Vector2.right;
                var side = new Vector3(-away.y, 0f, away.x);
                foreach (float reach in new[] { 125f, 170f })
                {
                    Vector2 spot = site.center + away * reach;
                    Vector3 feet = OnGround(new Vector3(spot.x, 0f, spot.y), 0f);
                    string tag = $"veu_h{Mathf.RoundToInt(hour * 100):000}_{reach:000}";
                    yield return Shoot(pilot, player, tag + "_chao", feet - side * 6f + Vector3.up * eyeHeight, feet + side * 8f, 75f, 1.5f, false);
                    yield return Shoot(pilot, player, tag + "_linha", feet + Vector3.up * eyeHeight, OnGround(new Vector3(spot.x - away.x * 40f, 0f, spot.y - away.y * 40f), 1f), 75f, 0.6f, false);
                    pilot.Note($"{tag}: chão em {feet.x:0} {feet.y:0.0} {feet.z:0}");
                }
            }
            pilot.Note("OK vistas do Véu");
        }

        static void Intruders(AutoPilot pilot, string piece, Transform place)
        {
            var own = new HashSet<Renderer>(place.GetComponentsInChildren<Renderer>());
            Bounds area = new Bounds(place.position, Vector3.zero);
            foreach (Renderer shown in own) if (shown.bounds.size.magnitude < 60f) area.Encapsulate(shown.bounds);
            area.Expand(new Vector3(-2f, 0f, -2f));
            int found = 0;
            foreach (Renderer other in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (own.Contains(other) || other is ParticleSystemRenderer || other.bounds.size.magnitude < 1.2f || other.bounds.size.magnitude > 40f) continue;
                if (!area.Intersects(other.bounds) || other.GetComponentInParent<PlayerAgent>() != null) continue;
                string path = other.name;
                for (Transform up = other.transform.parent; up != null; up = up.parent) path = up.name + "/" + path;
                Vector3 local = place.InverseTransformPoint(other.bounds.center);
                if (found++ < 40) pilot.Note($"INTRUSO {piece}: {path} em {local.x:0.0},{local.y:0.0},{local.z:0.0} tamanho {other.bounds.size.x:0.0}x{other.bounds.size.y:0.0}x{other.bounds.size.z:0.0}");
            }
            pilot.Note($"INTRUSOS {piece}: {found}");
        }

        static void Ground(AutoPilot pilot, string piece, Transform place, bool mirrored)
        {
            pilot.Note($"TERRENO {piece} espelhado={mirrored} yaw={place.eulerAngles.y:0.0} passo 4 m, x de -64 a 64 nas colunas, z de 64 a -64 nas linhas, altura em dm sobre o nível da peça");
            var line = new System.Text.StringBuilder();
            for (int j = 16; j >= -16; j--)
            {
                line.Clear();
                line.Append($"T z={j * 4,4}:");
                for (int i = -16; i <= 16; i++)
                {
                    Vector3 world = place.TransformPoint(new Vector3(mirrored ? -i * 4f : i * 4f, 0f, j * 4f));
                    float height = Game.terrain.GetHeight(world.x, world.z) - place.position.y;
                    line.Append(' ').Append(Mathf.Clamp(Mathf.RoundToInt(height * 10f), -999, 999).ToString().PadLeft(4));
                }
                pilot.Note(line.ToString());
            }
        }

        static IEnumerator Rooms(AutoPilot pilot, PlayerAgent player, string piece, Report report, Transform place, bool mirrored)
        {
            string wanted = Option("-olhosSo", string.Empty);
            bool doors = Option("-olhosPortas", "0") == "1";
            float reach = Number(Option("-olhosRaio", "120"));
            int taken = 0;
            Vector3 before = Vector3.positiveInfinity;
            foreach (View view in report.vistas)
            {
                if (wanted.Length > 0 && !view.nome.StartsWith(wanted)) continue;
                Vector3 eye = place.TransformPoint(Point(view.olho, mirrored));
                Vector3 look = place.TransformPoint(Point(view.alvo, mirrored));
                if (doors) OpenDoors(place.position, reach, !view.nome.StartsWith("fachada"));
                bool moved = (eye - before).sqrMagnitude > 0.01f;
                before = eye;
                yield return Shoot(pilot, player, piece + "_" + view.nome, eye, look, 74f, moved ? 1.1f : 0f, false);
                taken++;
            }
            pilot.Note($"OK {piece}: {taken} vistas de salas e fachadas");
        }

        static IEnumerator River(AutoPilot pilot, PlayerAgent player, string piece, Transform place)
        {
            float reach = Number(Option("-olhosRioRaio", "150"));
            float stride = Number(Option("-olhosRioPasso", "15"));
            var heart = new Vector2(place.position.x, place.position.z);
            TerrainGenerator terrain = Game.terrain;
            IReadOnlyList<CavernRiver> rivers = terrain.shape.cavernRivers;
            int shot = 0;
            for (int r = 0; r < rivers.Count; r++)
            {
                CavernRiver river = rivers[r];
                float run = stride;
                int count = 0, dry = 0, loose = 0;
                string state = "ok";
                var notes = new System.Text.StringBuilder();
                for (float at = river.along[river.first]; at < river.along[river.last]; at += 1.25f)
                {
                    int index = System.Array.BinarySearch(river.along, at);
                    if (index < 0) index = ~index - 1;
                    index = Mathf.Clamp(index, 0, river.line.Length - 2);
                    float t = Mathf.InverseLerp(river.along[index], river.along[index + 1], at);
                    Vector2 spot = Vector2.Lerp(river.line[index], river.line[index + 1], t);
                    if ((spot - heart).magnitude > reach) continue;
                    Vector2 way = (river.line[index + 1] - river.line[index]).normalized;
                    var side = new Vector2(-way.y, way.x);
                    float level = river.LevelAt(index, t);
                    float half = river.HalfAt(index, t);
                    float ground = terrain.GetHeight(spot.x, spot.y);
                    float bank = Mathf.Min(terrain.GetHeight(spot.x + side.x * (half + 3f), spot.y + side.y * (half + 3f)), terrain.GetHeight(spot.x - side.x * (half + 3f), spot.y - side.y * (half + 3f)));
                    Vector3 local = place.InverseTransformPoint(new Vector3(spot.x, level, spot.y));
                    count++;
                    string now = ground > level - 0.05f ? "seco" : bank < level - 0.1f ? "solto" : "ok";
                    if (now == "seco") dry++;
                    if (now == "solto") loose++;
                    if (now != state) notes.Append($" {now}@{local.x:0},{local.z:0}({ground - level:0.0}/{bank - level:0.0})");
                    state = now;
                    run += 1.25f;
                    if (run < stride) continue;
                    run = 0f;
                    Vector2 stand = spot + side * (shot % 2 == 0 ? 1f : -1f) * (half + 5f);
                    Vector2 look = spot + way * 7f;
                    var eye = new Vector3(stand.x, Mathf.Max(terrain.GetHeight(stand.x, stand.y), level) + 1.7f, stand.y);
                    pilot.Note($"rio {r} foto {shot:00}: ponte {local.x:0.0},{local.y:0.0},{local.z:0.0} {now}");
                    yield return Shoot(pilot, player, $"{piece}_rio{r}_{shot:00}", eye, new Vector3(look.x, level + 0.2f, look.y), 74f, 1.1f, false);
                    shot++;
                }
                if (count > 0) pilot.Note($"rio {r} perto da {piece}: {count} pontos de 1,25 m, seco {dry}, margem abaixo da agua {loose}:{notes}");
            }
            if (terrain.roadMap == null) yield break;
            int bad = 0, checks = 0;
            foreach (RoadLine line in terrain.roadMap.lines)
            {
                float run = 20f;
                for (float s = 2f; s < line.length - 2f; s += 2f)
                {
                    Vector2 point = line.PointAt(s, out Vector2 tangent);
                    if ((point - heart).magnitude > reach) continue;
                    var side = new Vector2(-tangent.y, tangent.x);
                    float half = line.WidthAt(s) * 0.5f;
                    float middle = terrain.GetHeight(point.x, point.y);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Vector2 edge = point + side * (k * (half - 0.15f));
                        checks++;
                        if (!Paving(edge, middle, out float y)) continue;
                        float ground = terrain.GetHeight(edge.x, edge.y);
                        if (ground - y < 0.12f && y - ground < 0.5f) continue;
                        bad++;
                        Vector3 local = place.InverseTransformPoint(new Vector3(edge.x, y, edge.y));
                        if (bad <= 30) pilot.Note($"estrada {line.index} ruim em ponte {local.x:0.0},{local.y:0.0},{local.z:0.0}: chao {ground - y:+0.00;-0.00}");
                    }
                    run += 2f;
                    if (run < 20f) continue;
                    run = 0f;
                    Vector2 stand = point + side * (half + 2.5f) - tangent * 5f;
                    var eye = new Vector3(stand.x, Mathf.Max(terrain.GetHeight(stand.x, stand.y), middle) + 1.7f, stand.y);
                    yield return Shoot(pilot, player, $"{piece}_estrada{line.index}_{s:000}", eye, new Vector3(point.x + tangent.x * 6f, middle + 0.3f, point.y + tangent.y * 6f), 74f, 1.1f, false);
                    if (Option("-olhosVolta", "0") == "1") yield return Shoot(pilot, player, $"{piece}_estrada{line.index}_{s:000}v", eye + new Vector3(tangent.x, 0f, tangent.y) * 10f, new Vector3(point.x - tangent.x * 6f, middle + 0.3f, point.y - tangent.y * 6f), 74f, 0.6f, false);
                }
            }
            pilot.Note($"estradas perto da {piece}: {checks} bordas medidas, {bad} ruins");
        }

        static bool Paving(Vector2 point, float height, out float y)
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

        static Vector3 OnGround(Vector3 point, float above) => new Vector3(point.x, Game.terrain.GetHeight(point.x, point.z) + above, point.z);

        static IEnumerator Around(AutoPilot pilot, PlayerAgent player, string piece, Transform place)
        {
            Vector3 center = place.position;
            float far = Number(Option("-olhosLonge", "40"));
            float size = 0f;
            foreach (MeshRenderer shown in place.GetComponentsInChildren<MeshRenderer>())
            {
                Vector3 offset = shown.bounds.center - center;
                size = Mathf.Max(size, new Vector2(offset.x, offset.z).magnitude);
            }
            far = Mathf.Max(far, Mathf.Min(size, 70f) + 20f);
            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45f * Mathf.Deg2Rad;
                Vector3 eye = OnGround(center + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * far, eyeHeight);
                yield return Shoot(pilot, player, $"{piece}_a{Mathf.RoundToInt(far)}_{i + 1}", eye, OnGround(center, 2.5f), 74f, 1.1f, false);
            }
            Vector2 flat = new Vector2(center.x, center.z);
            Vector2 best = flat;
            Vector2 way = Vector2.right;
            float nearest = float.MaxValue;
            foreach (RoadSegment road in Game.terrain.roadSegments)
            {
                Vector2 line = road.end - road.start;
                float t = line.sqrMagnitude > 0.01f ? Mathf.Clamp01(Vector2.Dot(flat - road.start, line) / line.sqrMagnitude) : 0f;
                Vector2 spot = road.start + line * t;
                float distance = (spot - flat).sqrMagnitude;
                if (distance >= nearest) continue;
                nearest = distance;
                best = spot;
                way = line.sqrMagnitude > 0.01f ? line.normalized : Vector2.right;
            }
            if (nearest > 220f * 220f)
            {
                pilot.Note($"{piece}: sem estrada a menos de 220 m");
                yield break;
            }
            pilot.Note($"{piece}: estrada mais perto a {Mathf.Sqrt(nearest):0} m");
            Vector2[] stops = { best + way * 30f, best, best - way * 30f, Vector2.Lerp(best, flat, 0.5f), Vector2.Lerp(best, flat, 0.8f) };
            for (int i = 0; i < stops.Length; i++)
            {
                Vector3 eye = OnGround(new Vector3(stops[i].x, 0f, stops[i].y), eyeHeight);
                yield return Shoot(pilot, player, $"{piece}_estrada_{i + 1}", eye, OnGround(center, 2.5f), 74f, 1.1f, false);
            }
        }

        static void OpenDoors(Vector3 center, float reach, bool open)
        {
            WorldDoors all = WorldDoors.instance;
            if (all == null || Game.pois == null) return;
            for (int i = 0; i < Game.pois.doorways.Count; i++)
            {
                if (!all.Has(i) || all.states[i] == WorldDoors.broken) continue;
                if ((Game.pois.doorways[i].position - center).sqrMagnitude > reach * reach) continue;
                byte wanted = open ? WorldDoors.opened : WorldDoors.closed;
                if (all.states[i] != wanted) all.states[i] = wanted;
            }
        }

        static IEnumerator Findings(AutoPilot pilot, PlayerAgent player, string piece, Report report, Transform place, bool mirrored)
        {
            int limit = Mathf.RoundToInt(Number(Option("-olhosMax", "60")));
            int least = Mathf.RoundToInt(Number(Option("-olhosGrave", "3")));
            float near = Number(Option("-olhosPerto", "1.5"));
            string classes = Option("-olhosClasses", string.Empty);
            string ids = Option("-olhosIds", string.Empty);
            bool lit = Option("-olhosLuz", "1") == "1";
            var chosen = new List<Finding>();
            if (ids.Length > 0)
            {
                var set = new HashSet<string>(ids.Split(','));
                foreach (Finding finding in report.achados) if (set.Contains(finding.id.ToString())) chosen.Add(finding);
            }
            else
            {
                var queues = new Dictionary<string, Queue<Finding>>();
                foreach (Finding finding in report.achados)
                {
                    if (finding.gravidade < least || classes.Length > 0 && !classes.Contains(finding.classe)) continue;
                    if (!queues.TryGetValue(finding.classe, out Queue<Finding> queue)) queues.Add(finding.classe, queue = new Queue<Finding>());
                    queue.Enqueue(finding);
                }
                bool more = true;
                while (more && chosen.Count < limit)
                {
                    more = false;
                    foreach (Queue<Finding> queue in queues.Values)
                    {
                        if (queue.Count == 0 || chosen.Count >= limit) continue;
                        chosen.Add(queue.Dequeue());
                        more = true;
                    }
                }
            }
            foreach (Finding finding in chosen)
            {
                Vector3 target = place.TransformPoint(Point(finding.p, mirrored));
                Vector3 seen = finding.olho != null && finding.olho.Length == 3 ? place.TransformPoint(Point(finding.olho, mirrored)) : target + new Vector3(1f, 1f, 1f);
                Vector3 way = seen - target;
                float far = Mathf.Min(way.magnitude, Mathf.Max(near, Mathf.Min(finding.tamanho, 4f)));
                yield return Shoot(pilot, player, $"{piece}_{finding.classe}_{finding.id:0000}", target + way.normalized * far, target, 66f, 1.1f, lit);
                pilot.Note($"{piece} #{finding.id} {finding.classe} g{finding.gravidade}: {finding.texto}");
            }
            pilot.Note($"OK {piece}: {chosen.Count} achados fotografados de {report.achados.Length}");
        }

        static IEnumerator Shoot(AutoPilot pilot, PlayerAgent player, string name, Vector3 eye, Vector3 look, float width, float wait, bool lit)
        {
            Vector3 way = look - eye;
            float back = Number(Option("-olhosAtras", "0"));
            if (wait > 0f || back > 0f)
            {
                var flat = new Vector3(way.x, 0f, way.z);
                if (flat.sqrMagnitude < 0.0001f) flat = Vector3.forward;
                player.ServerTeleport(eye - Vector3.up * eyeHeight - flat.normalized * back, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                yield return new WaitForSeconds(Mathf.Max(wait, 0.2f));
            }
            GameObject lamp = null;
            if (lit)
            {
                lamp = new GameObject("LanternaDosOlhos");
                lamp.transform.position = eye;
                var light = lamp.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 9f;
                light.intensity = 2.2f;
                light.shadows = LightShadows.None;
            }
            pilot.DroneShot(name, eye, look, width, 990f);
            if (lamp != null) Object.Destroy(lamp);
            yield return null;
        }
    }
}
