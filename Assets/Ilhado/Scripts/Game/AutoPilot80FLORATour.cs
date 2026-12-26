using System.Collections;
using System.Collections.Generic;
using System.Text;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80FLORATour
    {
        struct Aim
        {
            public string file;
            public string title;
            public float away;
            public float look;
            public float eye;
            public int skip;
        }

        static readonly Aim[] aims =
        {
            new Aim { file = "geodo", title = "Geodo Azul", away = 15f, look = 2.8f, eye = 1.7f },
            new Aim { file = "geodo_rosa", title = "Geodo Rosa", away = 13f, look = 2.4f, eye = 1.7f },
            new Aim { file = "arco", title = "Arco de Cristal", away = 24f, look = 5f, eye = 1.7f },
            new Aim { file = "cranio", title = "Cranio Colossal", away = 13f, look = 1.8f, eye = 1.7f },
            new Aim { file = "costelas", title = "Costelas Colossais", away = 15f, look = 2.6f, eye = 2.6f, skip = 2 },
            new Aim { file = "escada", title = "Cogumelo Escada", away = 15f, look = 5f, eye = 1.7f },
            new Aim { file = "mesa", title = "Cogumelo Mesa Alto", away = 14f, look = 2.8f, eye = 1.7f },
            new Aim { file = "guarda", title = "Cogumelo Guarda Antigo", away = 17f, look = 8f, eye = 1.7f },
            new Aim { file = "pagode", title = "Cogumelo Pagode", away = 17f, look = 7f, eye = 1.7f, skip = 1 },
            new Aim { file = "veu", title = "Cogumelo de Veu", away = 11f, look = 3.6f, eye = 1.7f },
            new Aim { file = "trombeta", title = "Cogumelo Trombeta", away = 8f, look = 2f, eye = 1.7f, skip = 2 },
            new Aim { file = "salgueiro", title = "Salgueiro de Lume", away = 14f, look = 4.5f, eye = 1.7f, skip = 1 },
            new Aim { file = "candeia", title = "Arvore Candeia", away = 13f, look = 3.6f, eye = 1.7f, skip = 1 },
            new Aim { file = "trilho", title = "Carrinho de Mina", away = 9f, look = 0.8f, eye = 1.7f },
            new Aim { file = "marco", title = "Marco de Vela", away = 6.5f, look = 1.2f, eye = 1.6f, skip = 3 },
            new Aim { file = "vitoria", title = "Vitoria de Lume em Flor", away = 8f, look = 0.3f, eye = 1.7f },
            new Aim { file = "cristais", title = "Cristais Rosa Gigantes", away = 15f, look = 2.8f, eye = 1.7f },
            new Aim { file = "cortina", title = "Cortina de Folhas", away = 15f, look = -2f, eye = 1.7f },
            new Aim { file = "orelhas", title = "Orelhas de Pau Gigantes", away = 13f, look = 0.4f, eye = 1.7f },
            new Aim { file = "veio", title = "Veio", away = 10f, look = 0f, eye = 1.7f },
            new Aim { file = "ruina", title = "Arco em Ruina", away = 11f, look = 2.4f, eye = 1.7f },
            new Aim { file = "elmo", title = "Elmo de Pedra", away = 8f, look = 1.2f, eye = 1.7f }
        };

        static readonly List<Obstacle> obstacles = new List<Obstacle>();

        static void SetClock(bool night, float phase)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        public static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            TerrainGenerator terrain = Game.terrain;
            Census(pilot, terrain);
            AutoPilot80FLORAChart.Draw(pilot, terrain);
            Footing(pilot, terrain);
            if (!AutoPilot80FLORA.Asked("-semProva")) yield return Proof(pilot, player, terrain);
            if (SprigField.current != null) SprigField.current.cullByView = false;
            string only = AutoPilot80FLORA.Option("-so");
            var times = new List<bool>();
            if (!AutoPilot80FLORA.Asked("-soNoite")) times.Add(false);
            if (!AutoPilot80FLORA.Asked("-soDia")) times.Add(true);
            foreach (bool night in times)
            {
                string mark = night ? "n" : "d";
                SetClock(night, 0.5f);
                yield return new WaitForSeconds(1f);
                Game.dayNight.Refresh();
                for (int k = 0; k < 3; k++)
                {
                    if (only != null && !only.Contains("bosque")) break;
                    if (Glade(terrain, k, out Vector3 point, out Vector3 target)) yield return Take(pilot, player, $"{mark}_bosque{k}", point, target);
                }
                for (int k = 0; k < 4 && Game.pois != null; k++)
                {
                    if (only != null && !only.Contains("nascer")) break;
                    Vector3 point = Game.pois.RandomSpawnPoint();
                    point.y = terrain.GetHeight(point.x, point.z) + 1.7f;
                    yield return Take(pilot, player, $"{mark}_nascer{k}", point, point + new Vector3(-point.x, 6f, -point.z).normalized * 40f);
                }
                foreach (Aim aim in aims)
                {
                    if (only != null && !only.Contains(aim.file)) continue;
                    if (!Frame(terrain, aim, out Vector3 eye, out Vector3 target)) pilot.Note("sem quadro para " + aim.file);
                    else yield return Take(pilot, player, $"{mark}_{aim.file}", eye, target);
                }
                for (int k = 0; k < 4; k++)
                {
                    if (only != null && !only.Contains("vista")) break;
                    if (Vista(terrain, k, out Vector3 eye, out Vector3 target)) yield return Take(pilot, player, $"{mark}_vista{k}", eye, target);
                }
            }
            CavernLume lume = CavernLume.current;
            SprigField sprigs = SprigField.current;
            pilot.Note($"OK passeio: pocas={(lume != null ? lume.poolCount : 0)} halos={(lume != null ? lume.haloCount : 0)} rasteiras={(sprigs != null ? sprigs.planted : 0)} tipos={(sprigs != null ? sprigs.kindCount : 0)} desenhadasAgora={(sprigs != null ? sprigs.drawn : 0)}");
            pilot.Leave();
        }

        static void Say(AutoPilot pilot, bool good, string text) => pilot.Note((good ? "OK " : "FALHA ") + text);

        static ResourceNode Nearest(TerrainGenerator terrain, Vector3 from, ResourceKind kind, string title)
        {
            ResourceNode best = null;
            float least = float.MaxValue;
            IReadOnlyList<ResourceNode> nodes = terrain.resourceNodes;
            for (int i = 0; i < nodes.Count; i++)
            {
                ResourceNode node = nodes[i];
                if (node == null || node.kind != kind || node.isDepleted || title != null && !node.name.StartsWith(title)) continue;
                float gap = (node.transform.position - from).sqrMagnitude;
                if (gap >= least) continue;
                least = gap;
                best = node;
            }
            return best;
        }

        static IEnumerator Proof(AutoPilot pilot, PlayerAgent player, TerrainGenerator terrain)
        {
            Vector3 heart = terrain.shape.TryCavernSite("bosque", out CavernSite grove) ? new Vector3(grove.center.x, 0f, grove.center.y) : player.transform.position;
            var tasks = new[] { (ResourceKind.Wood, "Cogumelo Guarda", "machado", "madeira"), (ResourceKind.Wood, "Salgueiro", "machado", "madeira"), (ResourceKind.Stone, null, "picareta", "pedra"), (ResourceKind.Metal, null, "picareta", "metal"), (ResourceKind.Berry, null, null, "frutinhas") };
            foreach ((ResourceKind kind, string title, string tool, string item) in tasks)
            {
                ResourceNode node = Nearest(terrain, heart, kind, title);
                if (node == null)
                {
                    Say(pilot, false, "nenhum recurso " + kind + " " + title);
                    continue;
                }
                Vector3 side = node.transform.position + new Vector3(0f, 0f, -2.6f);
                side.y = terrain.GetHeight(side.x, side.z) + 0.2f;
                player.ServerTeleport(side, 0f);
                yield return new WaitForSeconds(0.6f);
                ushort id = Game.items.IndexOf(item);
                int before = player.inventory.ServerCount(id);
                WeaponDefinition weapon = tool != null ? Game.items.Find(tool).weapon : null;
                int hits = 0;
                CavernLume lume = CavernLume.current;
                while (hits < 80 && Game.resources.ServerHit(node.nodeId, weapon, player)) hits++;
                int gained = player.inventory.ServerCount(id) - before;
                Say(pilot, hits > 0 && gained > 0, $"colheita {node.name}: {gained} de {item} em {hits} golpes, vida {node.maxHealth:0}");
                if (title == "Cogumelo Guarda")
                {
                    yield return new WaitForSeconds(0.9f);
                    yield return new WaitForEndOfFrame();
                    Vector3 at = node.transform.position + Vector3.up * 4f;
                    pilot.DroneShot("p_queda", at + new Vector3(16f, 1f, -16f), at, 60f, 1000f);
                }
            }
            yield return new WaitForSeconds(2.5f);
            yield return Stand(pilot, player, terrain, "Cogumelo Mesa Alto");
            yield return Stand(pilot, player, terrain, "Cogumelo Escada");
            Geodes(pilot, terrain);
        }

        static IEnumerator Stand(AutoPilot pilot, PlayerAgent player, TerrainGenerator terrain, string title)
        {
            Transform root = terrain.propsRoot;
            Transform found = null;
            for (int i = 0; i < root.childCount && found == null; i++)
            {
                if (root.GetChild(i).name.StartsWith(title)) found = root.GetChild(i);
            }
            if (found == null)
            {
                Say(pilot, false, "nenhum " + title);
                yield break;
            }
            var levels = new List<float>();
            float reach = found.GetComponent<LODGroup>().size * 0.5f * found.localScale.x;
            Vector3 best = Vector3.zero;
            for (float x = -reach; x <= reach; x += 0.5f)
            {
                for (float z = -reach; z <= reach; z += 0.5f)
                {
                    var from = new Vector3(found.position.x + x, found.position.y + 40f, found.position.z + z);
                    foreach (RaycastHit hit in Physics.RaycastAll(from, Vector3.down, 60f, Layers.groundMask, QueryTriggerInteraction.Ignore))
                    {
                        if (!hit.collider.transform.IsChildOf(found) || hit.normal.y < 0.75f) continue;
                        levels.Add(hit.point.y - found.position.y);
                        if (hit.point.y > best.y) best = hit.point;
                    }
                }
            }
            levels.Sort();
            float widest = levels.Count > 0 ? levels[0] : 99f;
            for (int i = 1; i < levels.Count; i++) widest = Mathf.Max(widest, levels[i] - levels[i - 1]);
            player.ServerTeleport(best + Vector3.up * 0.4f, 0f);
            yield return new WaitForSeconds(1.6f);
            float drift = player.transform.position.y - best.y;
            Say(pilot, Mathf.Abs(drift) < 0.35f, $"{title}: em pé no topo a {best.y - found.position.y:0.0} m do chão (desvio {drift:0.00}), {levels.Count} pontos de apoio, maior degrau {widest:0.00} m");
        }

        static void Geodes(AutoPilot pilot, TerrainGenerator terrain)
        {
            Transform root = terrain.propsRoot;
            int seen = 0;
            int open = 0;
            var text = new StringBuilder();
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                if (child.name != "Geodo Rosa" && child.name != "Geodo Violeta" && child.name != "Geodo Azul") continue;
                seen++;
                Vector3 inside = child.position + Vector3.up;
                inside.y = Mathf.Max(inside.y, terrain.GetHeight(inside.x, inside.z) + 1f);
                Vector3 outside = child.position + child.forward * 13f;
                outside.y = terrain.GetHeight(outside.x, outside.z) + 1f;
                bool free = !Physics.CapsuleCast(outside - Vector3.up * 0.25f, outside + Vector3.up * 0.75f, 0.35f, (inside - outside).normalized, out RaycastHit hit, (inside - outside).magnitude, Layers.groundMask, QueryTriggerInteraction.Ignore);
                bool closed = Physics.Raycast(inside, -child.forward, 14f, Layers.groundMask, QueryTriggerInteraction.Ignore);
                if (free && closed) open++;
                else text.Append($" [{child.name} em {child.position.x:0},{child.position.z:0}: {(free ? "sem fundo" : "barrado por " + hit.collider.name)}]");
            }
            Say(pilot, seen > 0 && open == seen, $"geodos com entrada livre e fundo sólido: {open} de {seen}{text}");
        }

        static IEnumerator Take(AutoPilot pilot, PlayerAgent player, string file, Vector3 eye, Vector3 target)
        {
            Vector3 way = target - eye;
            float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            float pitch = -Mathf.Asin(Mathf.Clamp(way.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
            player.ServerTeleport(eye - Vector3.up * 1.62f, yaw);
            yield return null;
            player.motor.Face(yaw, pitch);
            yield return new WaitForSeconds(1.5f);
            yield return new WaitForEndOfFrame();
            pilot.DroneShot(file, eye, target, 68f, 1000f);
        }

        static void Census(AutoPilot pilot, TerrainGenerator terrain)
        {
            var counts = new SortedDictionary<string, int>();
            Transform root = terrain.propsRoot;
            for (int i = 0; i < root.childCount; i++)
            {
                string name = root.GetChild(i).name;
                counts.TryGetValue(name, out int count);
                counts[name] = count + 1;
            }
            var builder = new StringBuilder("censo: ");
            foreach (KeyValuePair<string, int> pair in counts) builder.Append(pair.Key).Append('=').Append(pair.Value).Append(", ");
            pilot.Note(builder.ToString());
            var kinds = new int[4];
            var health = new float[4];
            IReadOnlyList<ResourceNode> nodes = terrain.resourceNodes;
            for (int i = 0; i < nodes.Count; i++)
            {
                if (nodes[i] == null) continue;
                kinds[(int)nodes[i].kind]++;
                health[(int)nodes[i].kind] += nodes[i].maxHealth;
            }
            pilot.Note($"recursos: madeira={kinds[0]} (vida {health[0]:0}) pedra={kinds[1]} metal={kinds[2]} frutinhas={kinds[3]} instancias={terrain.scatterInstanceCount} rasteiras={terrain.scatterDecorCount} pecas={terrain.featureCount} soma={terrain.scatterChecksum:X8} dispersao={terrain.scatterMilliseconds} ms mundo={terrain.lastGenerationMilliseconds} ms");
        }

        static void Footing(AutoPilot pilot, TerrainGenerator terrain)
        {
            int looked = 0;
            int floating = 0;
            int drowned = 0;
            int onRoad = 0;
            var examples = new StringBuilder();
            Transform root = terrain.propsRoot;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                if (!child.TryGetComponent(out MeshFilter filter) || filter.sharedMesh == null || !filter.sharedMesh.isReadable || !child.TryGetComponent(out LODGroup _)) continue;
                string name = child.name;
                if (name.StartsWith("Cortina") || name.StartsWith("Orelhas") || name.StartsWith("Veio") || name.StartsWith("Raizes") || name.StartsWith("Vitoria")) continue;
                looked++;
                Vector3[] points = filter.sharedMesh.vertices;
                float bottom = filter.sharedMesh.bounds.min.y;
                float collar = Mathf.Max(0.12f, filter.sharedMesh.bounds.size.y * 0.06f);
                var lowest = new float[8];
                for (int k = 0; k < 8; k++) lowest[k] = float.MaxValue;
                for (int p = 0; p < points.Length; p++)
                {
                    if (points[p].y > Mathf.Max(0f, bottom) + collar) continue;
                    Vector3 spot = child.TransformPoint(points[p]);
                    int sector = Mathf.FloorToInt((Mathf.Atan2(points[p].z, points[p].x) / (Mathf.PI * 2f) + 1f) * 8f) % 8;
                    lowest[sector] = Mathf.Min(lowest[sector], spot.y - terrain.GetHeight(spot.x, spot.z));
                }
                int filled = 0;
                int hanging = 0;
                float worst = 0f;
                for (int k = 0; k < 8; k++)
                {
                    if (lowest[k] == float.MaxValue) continue;
                    filled++;
                    if (lowest[k] < 0.06f) continue;
                    hanging++;
                    worst = Mathf.Max(worst, lowest[k]);
                }
                if (hanging * 3 > filled)
                {
                    floating++;
                    if (floating <= 14) examples.Append($" [{name} {worst:0.00} m em {child.position.x:0},{child.position.z:0}]");
                }
                if (terrain.GetHeight(child.position.x, child.position.z) < terrain.seaLevel) drowned++;
                if (terrain.PaintAt(child.position.x, child.position.z) != GroundStyle.None && !name.StartsWith("Arco de Cristal")) onRoad++;
            }
            pilot.Note($"{(floating == 0 ? "OK" : "FALHA ")} apoio: vistos={looked} flutuando={floating} naAgua={drowned} naEstradaOuPatio={onRoad}{examples}");
        }

        static bool Frame(TerrainGenerator terrain, Aim aim, out Vector3 eye, out Vector3 target)
        {
            eye = target = Vector3.zero;
            Transform root = terrain.propsRoot;
            int skip = aim.skip;
            float best = 0f;
            int seen = 0;
            if (aim.title.StartsWith("Cortina") || aim.title.StartsWith("Orelhas") || aim.title.StartsWith("Veio")) return Wall(terrain, aim, out eye, out target);
            for (int i = 0; i < root.childCount && seen < 7; i++)
            {
                Transform child = root.GetChild(i);
                if (!child.name.StartsWith(aim.title)) continue;
                if (skip-- > 0) continue;
                seen++;
                Vector3 middle = child.position + Vector3.up * aim.look;
                float front = child.eulerAngles.y;
                for (int k = 0; k < 24; k++)
                {
                    float angle = (front + k * 15f) * Mathf.Deg2Rad;
                    float x = child.position.x + Mathf.Sin(angle) * aim.away;
                    float z = child.position.z + Mathf.Cos(angle) * aim.away;
                    float ground = Mathf.Max(terrain.GetHeight(x, z), terrain.seaLevel + 0.1f);
                    var place = new Vector3(x, ground + aim.eye, z);
                    terrain.QueryObstacles(new Vector3(x, ground, z), 1.4f, obstacles);
                    if (obstacles.Count > 0 || Mathf.Abs(ground - child.position.y) > aim.away * 0.4f && !child.name.StartsWith("Cortina") && !child.name.StartsWith("Orelhas")) continue;
                    Vector3 way = middle - place;
                    float clear = 1f;
                    if (Physics.Raycast(place, way.normalized, out RaycastHit hit, way.magnitude, Layers.groundMask, QueryTriggerInteraction.Ignore) && !hit.collider.transform.IsChildOf(child)) clear = hit.distance / way.magnitude;
                    float score = clear * (1f + 0.35f * Mathf.Cos(k * 15f * Mathf.Deg2Rad)) + 0.1f * Openness(place, way);
                    if (score <= best) continue;
                    best = score;
                    eye = place;
                    target = middle;
                }
            }
            return best > 0.55f;
        }

        static bool Wall(TerrainGenerator terrain, Aim aim, out Vector3 eye, out Vector3 target)
        {
            eye = target = Vector3.zero;
            Transform root = terrain.propsRoot;
            float best = 0f;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                if (!child.name.StartsWith(aim.title)) continue;
                Vector3 out01 = new Vector3(child.forward.x, 0f, child.forward.z).normalized;
                Vector3 middle = child.position + Vector3.up * aim.look;
                Vector3 place = middle + Quaternion.AngleAxis(24f, Vector3.up) * out01 * aim.away + Vector3.up * 1.4f;
                if (place.y < terrain.GetHeight(place.x, place.z) + 1.2f) continue;
                Vector3 way = middle - place;
                bool clear = !Physics.Raycast(place, way.normalized, out RaycastHit hit, way.magnitude * 0.9f, Layers.groundMask, QueryTriggerInteraction.Ignore) || hit.collider.transform.IsChildOf(child);
                if (!clear) continue;
                int company = 0;
                for (int k = 0; k < root.childCount; k += 1)
                {
                    if ((root.GetChild(k).position - child.position).sqrMagnitude < 13f * 13f) company++;
                }
                if (company <= best) continue;
                best = company;
                eye = place;
                target = middle;
            }
            return best > 0f;
        }

        static float Openness(Vector3 eye, Vector3 way)
        {
            float sum = 0f;
            for (int k = -2; k <= 2; k++)
            {
                Vector3 ray = Quaternion.AngleAxis(k * 14f, Vector3.up) * way.normalized;
                sum += Physics.Raycast(eye, ray, out RaycastHit hit, 40f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.distance / 40f : 1f;
            }
            return sum / 5f;
        }

        static bool Glade(TerrainGenerator terrain, int index, out Vector3 eye, out Vector3 target)
        {
            eye = target = Vector3.zero;
            if (!terrain.shape.TryCavernSite("bosque", out CavernSite site)) return false;
            float best = 0f;
            for (int i = 0; i < 700; i++)
            {
                float angle = i * 2.39996f + index * 1.7f;
                float reach = site.radius * 0.95f * Mathf.Sqrt((i + 0.5f) / 700f);
                float x = site.center.x + Mathf.Cos(angle) * reach;
                float z = site.center.y + Mathf.Sin(angle) * reach;
                if ((i + index) % 3 != 0 || !terrain.IsLand(x, z)) continue;
                float ground = terrain.GetHeight(x, z);
                terrain.QueryObstacles(new Vector3(x, ground, z), 1.6f, obstacles);
                if (obstacles.Count > 0 || terrain.GetNormal(x, z).y < 0.94f) continue;
                var place = new Vector3(x, ground + 1.7f, z);
                float turn = i * 0.77f;
                var way = new Vector3(Mathf.Cos(turn), 0.09f, Mathf.Sin(turn));
                terrain.QueryObstacles(place + way * 17f, 11f, obstacles);
                float score = Openness(place, way) * (0.4f + Mathf.Min(obstacles.Count, 12) * 0.07f);
                if (score <= best) continue;
                best = score;
                eye = place;
                target = place + way * 20f;
            }
            return best > 0f;
        }

        static bool Vista(TerrainGenerator terrain, int index, out Vector3 eye, out Vector3 target)
        {
            eye = target = Vector3.zero;
            string[] ids = { "bosque", "geodo", "veu", "vila" };
            if (!terrain.shape.TryCavernSite(ids[index], out CavernSite site)) return false;
            float best = 0f;
            for (int i = 0; i < 1600; i++)
            {
                float angle = i * 2.39996f;
                float reach = site.radius + 60f + 170f * ((i * 0.618034f) % 1f);
                float x = site.center.x + Mathf.Cos(angle) * reach;
                float z = site.center.y + Mathf.Sin(angle) * reach;
                if (x * x + z * z > 575f * 575f || !terrain.IsLand(x, z) || terrain.GetNormal(x, z).y < 0.88f) continue;
                float ground = terrain.GetHeight(x, z);
                float drop = ground - site.level;
                if (drop < 9f) continue;
                terrain.QueryObstacles(new Vector3(x, ground, z), 2f, obstacles);
                if (obstacles.Count > 0) continue;
                var place = new Vector3(x, ground + 1.8f, z);
                var middle = new Vector3(site.center.x, site.level + 6f, site.center.y);
                Vector3 way = middle - place;
                float clear = Physics.Raycast(place, way.normalized, out RaycastHit hit, way.magnitude, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.distance / way.magnitude : 1f;
                float score = clear * Mathf.Min(drop, 45f);
                if (score <= best) continue;
                best = score;
                eye = place;
                target = middle;
            }
            return best > 0f;
        }
    }
}
