using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80MUNDO
    {
        struct View
        {
            public string name;
            public Vector3 eye;
            public Vector3 look;
            public float fov;
        }

        public static void Register()
        {
            Mode("mundoFotos", Photos);
            Mode("mundoCorrente", Drafts);
            Mode("mundoAtaque", Strikes);
            Mode("mundoTravessia", Crossing);
            Mode("mundoPasseio", Tour);
            Mode("mundoTudo", Photos, Strikes, Drafts);
        }

        static IEnumerator Sequence(AutoPilot pilot, PlayerAgent player, System.Func<AutoPilot, PlayerAgent, IEnumerator>[] runs)
        {
            pilot.Once("timeout");
            for (int i = 0; i < runs.Length; i++) yield return runs[i](pilot, player);
            pilot.Leave();
        }

        static void Mode(string flag, params System.Func<AutoPilot, PlayerAgent, IEnumerator>[] runs)
        {
            AutoPilot.RegisterMode(flag, (pilot, player, t) =>
            {
                if (t < 1.5f || !pilot.Once(flag)) return;
                pilot.StartCoroutine(Sequence(pilot, player, runs));
            });
        }

        static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static void SetPhase(float phase)
        {
            WorldState world = Game.world;
            float wanted = phase < 1f ? world.dayLength.Value * phase : world.dayLength.Value + world.nightLength.Value * (phase - 1f);
            world.cycleAnchor.Value += world.cycleTime - wanted;
        }

        static Vector3 On(float angle, float reach, float up)
        {
            Vector2 point = Game.terrain.shape.PlanToWorld(angle, reach);
            return new Vector3(point.x, Mathf.Max(Game.terrain.GetHeight(point.x, point.y), Game.terrain.seaLevel) + up, point.y);
        }

        static Vector3 Heart(string id, float up) => Game.terrain.shape.TryCavernSite(id, out CavernSite site) ? new Vector3(site.center.x, site.level + up, site.center.y) : Vector3.up * up;

        static List<View> Views()
        {
            var views = new List<View>();
            void Add(string name, Vector3 eye, Vector3 look, float fov) => views.Add(new View { name = name, eye = eye, look = look, fov = fov });
            var veil = new Vector3(0f, 52f, 0f);
            Add("a_lago", On(200f, 214f, 2f), veil, 70f);
            Add("b_bosque", On(268f, 300f, 2.2f), veil, 66f);
            Add("c_falesia", On(4f, 205f, 3f), Heart("cidadela", 26f), 62f);
            Add("d_cidadela", On(343f, 300f, 60f), Heart("cidadela", 6f), 62f);
            Add("e_ponte", On(101f, 352f, 6f), Heart("ponte", -14f), 70f);
            Add("f_vila", On(306f, 268f, 22f), Heart("vila", 6f), 62f);
            Add("g_ferro", On(172f, 345f, 30f), Heart("ferro", 4f), 62f);
            Add("h_nadir", On(150f, 285f, 34f), Heart("nadir", 6f), 62f);
            Add("i_afundado", On(205f, 200f, 10f), Heart("afundado", 8f), 62f);
            Add("j_geodo", On(44f, 340f, 26f), On(52f, 470f, 4f), 62f);
            Add("k_arena", On(66f, 205f, 16f), Heart("arena", 2f), 62f);
            Add("l_vista_sul", On(180f, 330f, 150f), Heart("cidadela", -40f), 74f);
            Add("m_vista_norte", Heart("cidadela", 74f), new Vector3(0f, 30f, 0f), 74f);
            Add("n_garganta", On(99f, 560f, 5f), Heart("ponte", -18f), 74f);
            Add("v_veu_frente", On(300f, 175f, 8f), new Vector3(0f, 56f, 0f), 52f);
            Add("w_veu_lado", On(250f, 165f, 5f), new Vector3(0f, 60f, 0f), 56f);
            Add("y_veu_baixo", On(255f, 150f, 2f), new Vector3(0f, 120f, 0f), 82f);
            IReadOnlyList<CavernCascade> falls = Game.terrain.cavernFalls;
            for (int i = 0; i < falls.Count; i++)
            {
                var inward = new Vector3(falls[i].inward.x, 0f, falls[i].inward.y);
                Vector3 eye = falls[i].foot + inward * 68f;
                eye.y = Mathf.Max(Game.terrain.GetHeight(eye.x, eye.z), 0f) + 4f;
                Add("q" + i + "_queda", eye, falls[i].foot + Vector3.up * 32f, 68f);
            }
            IReadOnlyList<Vector4> arches = Game.terrain.cavernArches;
            for (int i = 0; i < arches.Count; i++)
            {
                var center = new Vector3(arches[i].x, arches[i].y, arches[i].z);
                Vector3 away = new Vector3(center.x, 0f, center.z).normalized;
                Vector3 eye = center + away * (arches[i].w > 0f ? 26f : 48f);
                eye.y = Mathf.Max(Game.terrain.GetHeight(eye.x, eye.z), 0f) + (arches[i].w > 0f ? 1.7f : 4f);
                Add("r" + i + "_arco", eye, arches[i].w > 0f ? new Vector3(0f, 44f, 0f) : center, 70f);
            }
            IReadOnlyList<CavernDraft> drafts = Game.terrain.shape.cavernDrafts;
            for (int i = 0; i < drafts.Count && i < 3; i++)
            {
                var foot = new Vector3(drafts[i].center.x, 0f, drafts[i].center.y);
                foot.y = Mathf.Max(Game.terrain.GetHeight(foot.x, foot.z), 0f);
                Vector3 eye = foot - new Vector3(foot.x, 0f, foot.z).normalized * 24f;
                eye.y = Mathf.Max(Game.terrain.GetHeight(eye.x, eye.z), 0f) + 1.8f;
                Add("s" + i + "_corrente", eye, foot + Vector3.up * 13f, 70f);
            }
            return views;
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            if (Game.terrain.shape.cavernSites.Count == 0)
            {
                pilot.Note("FALHA este mapa não é o abismo");
                yield break;
            }
            string only = Option("-vistas", string.Empty);
            foreach (string part in Option("-horas", "0.45").Split(','))
            {
                float phase = float.Parse(part, CultureInfo.InvariantCulture);
                string prefix = phase < 1f ? "d_" : "n_";
                SetPhase(phase);
                yield return new WaitForSeconds(3f);
                if (only.Length == 0 || only.Contains("1"))
                {
                    pilot.Shot(prefix + "0_primeiro_olhar");
                    yield return new WaitForSeconds(0.6f);
                }
                List<View> views = Views();
                for (int i = 0; i < views.Count; i++)
                {
                    View view = views[i];
                    if (only.Length > 0 && !only.Contains(view.name.Substring(0, 1))) continue;
                    Vector3 way = view.look - view.eye;
                    player.ServerTeleport(view.eye, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                    yield return new WaitForSeconds(0.6f);
                    pilot.DroneShot(prefix + view.name, view.eye, view.look, view.fov, 1000f);
                    yield return null;
                }
            }
            if (only.Length == 0 || only.Contains("z")) Map(pilot);
            pilot.Note("OK fotos do mundo");
        }

        static void Map(AutoPilot pilot)
        {
            Texture2D map = Game.terrain.BuildMapTexture(1024);
            var shown = RenderTexture.GetTemporary(1024, 1024, 0);
            Graphics.Blit(map, shown);
            var active = RenderTexture.active;
            RenderTexture.active = shown;
            var image = new Texture2D(1024, 1024, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, 1024, 1024), 0, 0);
            RenderTexture.active = active;
            RenderTexture.ReleaseTemporary(shown);
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(pilot.shotFolder, "z_mapa.png"), image.EncodeToPNG());
            Object.Destroy(image);
        }

        static IEnumerator Drafts(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = false;
            int fine = 0;
            int count = CavernUpdraft.all.Count;
            for (int i = 0; i < count; i++)
            {
                CavernUpdraft draft = CavernUpdraft.all[i];
                Vector3 foot = draft.transform.position;
                player.ServerTeleport(foot + Vector3.up * 0.3f, 0f);
                yield return new WaitForSeconds(0.4f);
                player.vitals.ServerHeal(1000f);
                yield return null;
                float from = player.transform.position.y;
                float health = player.vitals.health.Value;
                float peak = from;
                float took = 0f;
                bool still = false;
                for (float t = 0f; t < 12f; t += Time.deltaTime)
                {
                    peak = Mathf.Max(peak, player.transform.position.y);
                    if (took <= 0f && player.transform.position.y > foot.y + draft.height - 1.6f) took = t;
                    if (took > 0f && t > took + 1.2f)
                    {
                        still = player.motor.inDraft;
                        break;
                    }
                    yield return null;
                }
                float hover = player.transform.position.y - foot.y;
                float best = float.MinValue;
                Vector3 shelf = foot;
                for (int k = 0; k < 24; k++)
                {
                    Vector3 spot = foot + Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward * (draft.radius + 7f);
                    float ground = Game.terrain.GetHeight(spot.x, spot.z);
                    if (ground <= best || ground > foot.y + draft.height + 1f) continue;
                    best = ground;
                    shelf = spot;
                }
                Vector3 way = shelf - foot;
                player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 0f);
                GameInput.simulatedMove = Vector2.up;
                yield return new WaitForSeconds(2.2f);
                GameInput.simulatedMove = Vector2.zero;
                yield return new WaitForSeconds(1.2f);
                float end = player.transform.position.y;
                bool okay = took > 0f && still && end > foot.y + draft.height * 0.45f && player.vitals.health.Value > health - 1f;
                if (okay) fine++;
                string over = Physics.SphereCast(foot + Vector3.up * 1.4f, 0.5f, Vector3.up, out RaycastHit roof, draft.height, Layers.groundMask, QueryTriggerInteraction.Ignore) ? $"{roof.collider.name} a {roof.distance + 1.4f:0.0} m" : "livre";
                string foe = "ninguém";
                float close = 70f;
                foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None))
                {
                    float gap = Vector3.Distance(enemy.transform.position, player.transform.position);
                    if (gap >= close) continue;
                    close = gap;
                    foe = $"{enemy.name} a {gap:0} m";
                }
                pilot.Note($"{(okay ? "OK    " : "FALHA ")}corrente {i} em ({foot.x:0}, {foot.y:0}, {foot.z:0}) altura {draft.height:0.0}: subiu {peak - from:0.0} m em {took:0.0} s, parou em {hover:0.0}, terminou {end - foot.y:0.0} m acima do pé, patamar {best - foot.y:0.0}, vida {health:0} > {player.vitals.health.Value:0}, coluna {over}, perto {foe}");
            }
            pilot.Note($"{(fine == count ? "OK" : "FALHA")} correntes {fine} de {count}");
        }

        static IEnumerator Strikes(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            SetPhase(float.Parse(Option("-hora", "0.45"), CultureInfo.InvariantCulture));
            Vector3 target = On(285f, 262f, 0f);
            Vector3 eye = target + (On(300f, 236f, 0f) - target).normalized * 46f;
            eye.y = Mathf.Max(Game.terrain.GetHeight(eye.x, eye.z), 0f) + 2.2f;
            player.ServerTeleport(eye, 0f);
            yield return new WaitForSeconds(2f);
            string which = Option("-golpes", "aot");
            if (which.Contains("a"))
            {
                AirstrikeSystem.instance.ServerLaunch(player.OwnerClientId, player.transform.position, target);
                float start = Time.time;
                float[] marks = { 1.2f, 2.6f, 4.4f, 5.2f, 5.7f, 6.4f, 7.2f, 8.6f, 11f };
                for (int i = 0; i < marks.Length; i++)
                {
                    while (Time.time - start < marks[i]) yield return null;
                    Vector3 look = target + Vector3.up * (marks[i] < 5f ? 70f : 14f);
                    pilot.DroneShot($"ataque_{i}_{marks[i]:0.0}".Replace(',', '.'), eye, look, 78f, 1000f);
                }
                yield return new WaitForSeconds(3f);
            }
            if (which.Contains("o"))
            {
                OrbitalSystem.instance.ServerLaunch(player.OwnerClientId, target);
                float start = Time.time;
                float[] marks = { 4.6f, 6.3f, 6.9f, 9f, 12f, 14.5f, 20f, 30f };
                for (int i = 0; i < marks.Length; i++)
                {
                    while (Time.time - start < marks[i]) yield return null;
                    pilot.DroneShot($"orbital_{i}_{marks[i]:0.0}".Replace(',', '.'), eye, target + Vector3.up * (i % 2 == 0 ? 90f : 40f), 84f, 1000f);
                }
            }
            if (which.Contains("t"))
            {
                Vector3 spot = On(285f, 262f, 0f);
                string refusal = MoleSystem.instance.Survey(spot, player.transform.position, out Vector3 floor, out CaveLayout cave, out MoleRoute route);
                pilot.Note($"{(refusal == null ? "OK    " : "FALHA ")}toupeira em chão aberto: {(refusal ?? "aceita")}, entrada ({route.breach.x:0}, {route.breach.y:0}), percurso {route.run:0.0} m, nota {route.score:0.0}");
                if (refusal == null)
                {
                    MoleData mole = MoleSystem.instance.ServerLaunch(player.OwnerClientId, cave, floor, route);
                    MolePath path = MoleSystem.instance.PathOf(mole);
                    float start = Time.time;
                    float end = MolePlan.EndOf(mole, path.run);
                    float[] marks = { 18.5f, 20.3f, 21.2f, 22.5f, 24.5f, end - 0.8f, end + 0.4f, end + 3f };
                    Vector3 side = Vector3.Cross(Vector3.up, new Vector3(path.direction.x, 0f, path.direction.z).normalized);
                    Vector3 stand = Vector3.Lerp(path.start, path.end, 0.45f) + side * 15f;
                    stand.y = Mathf.Max(Game.terrain.GetHeight(stand.x, stand.z), 0f) + 3.4f;
                    for (int i = 0; i < marks.Length; i++)
                    {
                        while (Time.time - start < marks[i]) yield return null;
                        pilot.DroneShot($"toupeira_{i}_{marks[i]:0.0}".Replace(',', '.'), stand, Vector3.Lerp(path.start, path.end, 0.45f) + Vector3.up * 0.6f, 62f, 1000f);
                    }
                }
            }
            pilot.Note("OK ataques");
        }

        static IEnumerator Crossing(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            foreach (string part in Option("-sementes", "7,42,1337,1").Split(','))
            {
                if (!int.TryParse(part, out int seed)) continue;
                if (Game.terrain.seed != seed || Game.terrain.biome != Biome.Cavern) Game.terrain.GenerateWorld(Game.data.Map(CavernMap.index), seed, pilot.worldGeneration);
                yield return null;
                Physics.SyncTransforms();
                Walk(pilot, seed);
                yield return null;
            }
        }

        static void Walk(AutoPilot pilot, int seed)
        {
            const float step = 2.5f;
            const int side = 496;
            const float origin = -side * step * 0.5f;
            TerrainGenerator terrain = Game.terrain;
            var heights = new float[side * side];
            var open = new bool[side * side];
            var solid = new Collider[4];
            for (int j = 0; j < side; j++)
            {
                for (int i = 0; i < side; i++)
                {
                    float x = origin + (i + 0.5f) * step;
                    float z = origin + (j + 0.5f) * step;
                    int cell = j * side + i;
                    if (x * x + z * z > 612f * 612f) continue;
                    float floor = Mathf.Max(terrain.GetHeight(x, z), terrain.seaLevel - 0.6f);
                    heights[cell] = floor;
                    open[cell] = Physics.OverlapCapsuleNonAlloc(new Vector3(x, floor + 0.75f, z), new Vector3(x, floor + 1.5f, z), 0.3f, solid, Layers.worldMask, QueryTriggerInteraction.Ignore) == 0;
                }
            }
            var reach = new bool[side * side];
            var queue = new Queue<int>();
            terrain.shape.TryCavernSite("vila", out CavernSite town);
            Seed(new Vector3(town.center.x, town.level, town.center.y), side, origin, step, open, reach, queue);
            IReadOnlyList<CavernDraft> drafts = terrain.shape.cavernDrafts;
            int[] dx = { 1, -1, 0, 0, 1, 1, -1, -1 };
            int[] dz = { 0, 0, 1, -1, 1, -1, 1, -1 };
            bool more = true;
            while (more)
            {
                while (queue.Count > 0)
                {
                    int cell = queue.Dequeue();
                    int ci = cell % side;
                    int cj = cell / side;
                    for (int k = 0; k < 8; k++)
                    {
                        int ni = ci + dx[k];
                        int nj = cj + dz[k];
                        if (ni < 0 || nj < 0 || ni >= side || nj >= side) continue;
                        int next = nj * side + ni;
                        if (reach[next] || !open[next]) continue;
                        float climb = heights[cell] - heights[next];
                        if (climb > (k < 4 ? 2.45f : 3.4f)) continue;
                        reach[next] = true;
                        queue.Enqueue(next);
                    }
                }
                more = false;
                for (int d = 0; d < drafts.Count; d++)
                {
                    int foot = Cell(drafts[d].center.x, drafts[d].center.y, side, origin, step);
                    if (foot < 0 || reach[foot]) continue;
                    bool lands = false;
                    for (int k = 0; k < 16; k++)
                    {
                        float angle = k * 0.3927f;
                        int top = Cell(drafts[d].center.x + Mathf.Cos(angle) * 13f, drafts[d].center.y + Mathf.Sin(angle) * 13f, side, origin, step);
                        lands |= top >= 0 && reach[top] && heights[top] < drafts[d].top + 1f;
                    }
                    if (!lands) continue;
                    reach[foot] = true;
                    queue.Enqueue(foot);
                    more = true;
                }
            }
            int total = 0;
            int lost = 0;
            var seen = new bool[side * side];
            var pits = new System.Text.StringBuilder();
            int found = 0;
            for (int cell = 0; cell < open.Length; cell++)
            {
                if (!open[cell]) continue;
                total++;
                if (reach[cell] || seen[cell]) continue;
                int size = 0;
                Vector3 sum = Vector3.zero;
                queue.Enqueue(cell);
                seen[cell] = true;
                while (queue.Count > 0)
                {
                    int now = queue.Dequeue();
                    size++;
                    sum += new Vector3(origin + (now % side + 0.5f) * step, heights[now], origin + (now / side + 0.5f) * step);
                    for (int k = 0; k < 4; k++)
                    {
                        int ni = now % side + dx[k];
                        int nj = now / side + dz[k];
                        if (ni < 0 || nj < 0 || ni >= side || nj >= side) continue;
                        int next = nj * side + ni;
                        if (seen[next] || reach[next] || !open[next]) continue;
                        seen[next] = true;
                        queue.Enqueue(next);
                    }
                }
                lost += size;
                Vector3 middle = sum / size;
                if (size < 3 || new Vector2(middle.x, middle.z).magnitude > 585f) continue;
                found++;
                if (found <= 14) pits.Append($"\n      bolsão de {size * 6.25f:0} m² em ({middle.x:0}, {middle.y:0}, {middle.z:0}) {CavernRegions.At(middle)}");
            }
            var sites = new System.Text.StringBuilder();
            int away = 0;
            foreach (CavernSite site in terrain.shape.cavernSites)
            {
                bool okay = false;
                for (int k = 0; k < 40 && !okay; k++)
                {
                    float angle = k * 0.63f;
                    int cell = Cell(site.center.x + Mathf.Cos(angle) * site.radius * 0.5f, site.center.y + Mathf.Sin(angle) * site.radius * 0.5f, side, origin, step);
                    okay = cell >= 0 && reach[cell];
                }
                if (okay) continue;
                away++;
                sites.Append(" " + site.id);
            }
            pilot.Note($"{(away == 0 && found == 0 ? "OK   " : "VER  ")} semente {seed}: de {total * 6.25f / 10000f:0.0} ha livres, {lost * 6.25f:0} m² não voltam para a vila a pé; lugares fora de alcance {away}{sites}; bolsões {found}{pits}");
        }

        static int Cell(float x, float z, int side, float origin, float step)
        {
            int i = Mathf.FloorToInt((x - origin) / step);
            int j = Mathf.FloorToInt((z - origin) / step);
            return i < 0 || j < 0 || i >= side || j >= side ? -1 : j * side + i;
        }

        static void Seed(Vector3 heart, int side, float origin, float step, bool[] open, bool[] reach, Queue<int> queue)
        {
            for (int k = 0; k < 400; k++)
            {
                float angle = k * 2.4f;
                float away = Mathf.Sqrt(k) * 3f;
                int cell = Cell(heart.x + Mathf.Cos(angle) * away, heart.z + Mathf.Sin(angle) * away, side, origin, step);
                if (cell < 0 || !open[cell]) continue;
                reach[cell] = true;
                queue.Enqueue(cell);
                return;
            }
        }
    }
}
