using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80ALICERCE
    {
        public static void Register()
        {
            Mode("abismoPlano", Plans);
            Mode("abismoFotos", Photos);
            Mode("abismoPeca", Piece);
            Mode("abismoPecas", Pieces);
            Mode("abismoOuros", Golds);
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-abismoOuros") >= 0)
            {
                PoiBuild.recordAll = true;
                Deadzone.guestsAllowed = false;
            }
            AutoPilot6VEIC.RegisterCavern();
            AutoPilot80ALICERCERede.Register();
            AutoPilot80ALICERCEEscada.Register();
        }

        static void Mode(string flag, System.Func<AutoPilot, PlayerAgent, IEnumerator> run)
        {
            AutoPilot.RegisterMode(flag, (pilot, player, t) =>
            {
                if (t < 1.5f || !pilot.Once(flag)) return;
                pilot.StartCoroutine(run(pilot, player));
            });
        }

        static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static IEnumerator Plans(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            foreach (string part in Option("-sementes", "7,42,1337,1,2,3,4,5").Split(','))
            {
                if (!int.TryParse(part, out int seed)) continue;
                if (Game.terrain.seed != seed || Game.terrain.biome != Biome.Cavern) Game.terrain.GenerateWorld(Game.data.Map(CavernMap.index), seed, pilot.worldGeneration);
                yield return null;
                Report(pilot, seed);
                yield return null;
            }
            pilot.Leave();
        }

        static void Report(AutoPilot pilot, int seed)
        {
            TerrainGenerator terrain = Game.terrain;
            PoiGenerator pois = Game.pois;
            TerrainShape shape = terrain.shape;
            pilot.Note($"== semente {seed}: {terrain.lastGenerationMilliseconds} ms, giro {shape.cavernTurn:0}, espelho {shape.cavernMirrored}, lugares {pois.pois.Count}, nascimentos {pois.spawnPoints.Count}, clareiras {terrain.buildingSites.Count}, recursos {terrain.resourceNodes.Count}, caixas {pois.crateSpots.Count}, postos {AbismoPlaces.posts.Count}");
            float least = float.MaxValue;
            for (int k = 0; k < 6000; k++)
            {
                float angle = k * 2.39996f;
                float reach = Mathf.Sqrt(k / 6000f) * 588f;
                float x = Mathf.Cos(angle) * reach;
                float z = Mathf.Sin(angle) * reach;
                least = Mathf.Min(least, terrain.CeilingAt(x, z) - terrain.GetHeight(x, z));
            }
            RoadNetwork network = terrain.roadMap;
            float worstGrade = 0f;
            var lines = new System.Text.StringBuilder();
            for (int i = 0; network != null && i < network.lines.Count; i++)
            {
                RoadLine line = network.lines[i];
                float steep = 0f;
                for (float s = 6f; s < line.length - 6f; s += 4f) steep = Mathf.Max(steep, Mathf.Abs(line.HeightAt(s + 6f) - line.HeightAt(s - 6f)) / 12f);
                worstGrade = Mathf.Max(worstGrade, steep);
                lines.Append($"\n   {i} {line.kind} {Name(line.startSite)} > {(line.endSite >= 0 ? Name(line.endSite) : "junta")} {line.length:0} m, rampa {steep * 100f:0}%");
            }
            string reached = string.Empty;
            for (int i = 0; i < pois.siteList.Count; i++)
            {
                PoiSite site = pois.siteList[i];
                bool road = false;
                for (int l = 0; network != null && l < network.lines.Count; l++) road |= network.lines[l].startSite == i || network.lines[l].endSite == i;
                if (!road) reached += " " + site.info.name + ";";
            }
            foreach (CaveLayout cave in terrain.caves) pilot.Note($"   gruta {cave.name}: {cave.mouths.Count} bocas, {cave.chambers.Count} salas, boca em ({cave.mouths[0].position.x:0}, {cave.mouths[0].position.y:0}, {cave.mouths[0].position.z:0})");
            pilot.Note($"   teto folga {least:0} m, estradas {(network != null ? network.lines.Count : 0)} com {(network != null ? network.totalLength : 0f):0} m, pior rampa {worstGrade * 100f:0}%, sem estrada:{reached}{lines}");
            foreach (CavernSite site in shape.cavernSites)
            {
                float low = float.MaxValue;
                float high = float.MinValue;
                for (int k = 0; k < 32; k++)
                {
                    float height = terrain.GetHeight(site.center.x + Mathf.Cos(k * 0.196f) * site.radius * 0.8f, site.center.y + Mathf.Sin(k * 0.196f) * site.radius * 0.8f);
                    low = Mathf.Min(low, height);
                    high = Mathf.Max(high, height);
                }
                pilot.Note($"   {site.id} nível {site.level:0.0} centro {terrain.GetHeight(site.center.x, site.center.y):0.0} borda {low:0.0} a {high:0.0} teto {terrain.CeilingAt(site.center.x, site.center.y):0} direção {site.yaw:0}");
            }
        }

        static string Name(int site) => site >= 0 && site < Game.pois.siteList.Count ? Game.pois.siteList[site].info.name : "-";

        static Vector3 Over(Vector2 point, float up) => new Vector3(point.x, Mathf.Max(Game.terrain.GetHeight(point.x, point.y), 0f) + up, point.y);

        static IEnumerator Golds(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            foreach (string part in Option("-geracoes", "3,2,1").Split(','))
            {
                int generation = int.Parse(part);
                for (int run = 0; run < 9; run++)
                {
                    int map = run / 3;
                    int seed = run % 3 == 0 ? 7 : run % 3 == 1 ? 42 : 1337;
                    Game.terrain.GenerateWorld(Game.data.Map(map), seed, generation);
                    yield return new WaitForSeconds(1.5f);
                    string line = $"OURO{generation} mapa={map} semente={seed} " + AutoPilot5Gold.Describe();
                    pilot.Note(line);
                    Debug.Log(line);
                }
            }
            pilot.Leave();
        }

        public static IEnumerator Everything(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            pilot.Note("MUNDO " + AutoPilot80ALICERCERede.World());
            yield return Album(pilot, player, string.Empty, 0.45f, string.Empty);
            yield return Album(pilot, player, "acdefim", 1.5f, "_noite");
            foreach (string id in Option("-pecas", "cidadela").Split(',')) yield return Inspect(pilot, player, id);
            yield return AutoPilot6VEIC.Travels(pilot, player);
        }

        static float Hour() => float.Parse(Option("-hora", "0.45"), System.Globalization.CultureInfo.InvariantCulture);

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            yield return Album(pilot, player, Option("-so", string.Empty), Hour(), string.Empty);
            pilot.Leave();
        }

        static IEnumerator Album(AutoPilot pilot, PlayerAgent player, string only, float phase, string mark)
        {
            player.vitals.godMode = true;
            TerrainShape shape = Game.terrain.shape;
            if (shape.cavernSites.Count == 0)
            {
                pilot.Note("FALHA este mapa não é o abismo");
                yield break;
            }
            SetPhase(phase);
            yield return new WaitForSeconds(2f);
            Game.dayNight.Refresh();
            var views = new List<(string name, Vector3 eye, Vector3 look, float fov)>();
            void View(string name, Vector3 eye, Vector3 look, float fov = 62f) => views.Add((name, eye, look, fov));
            var veil = new Vector3(0f, 48f, 0f);
            Vector2 At(string id) => shape.TryCavernSite(id, out CavernSite site) ? site.center : Vector2.zero;
            View("a_lago", Over(shape.PlanToWorld(200f, 214f), 2f), veil, 70f);
            View("b_bosque", Over(shape.PlanToWorld(268f, 300f), 2.2f), veil, 66f);
            View("c_cidadela", Over(shape.PlanToWorld(4f, 205f), 3f), Over(At("cidadela"), 26f));
            View("d_cidadela_alto", Over(shape.PlanToWorld(343f, 300f), 60f), Over(At("cidadela"), 6f));
            View("e_ponte", Over(shape.PlanToWorld(101f, 352f), 6f), Over(At("ponte"), 0f) + Vector3.up * 34f, 70f);
            View("f_vila", Over(shape.PlanToWorld(306f, 268f), 22f), Over(At("vila"), 6f));
            View("g_ferro", Over(shape.PlanToWorld(172f, 345f), 30f), Over(At("ferro"), 4f));
            View("h_nadir", Over(shape.PlanToWorld(150f, 285f), 34f), Over(At("nadir"), 6f));
            View("i_afundado", Over(shape.PlanToWorld(205f, 200f), 10f), Over(At("afundado"), 8f));
            View("j_geodo", Over(shape.PlanToWorld(44f, 340f), 26f), Over(shape.PlanToWorld(52f, 470f), 4f));
            View("k_arena", Over(shape.PlanToWorld(66f, 205f), 16f), Over(At("arena"), 2f));
            View("l_alto_norte", new Vector3(0f, 150f, 0f) + Over(shape.PlanToWorld(180f, 330f), 0f), Over(At("cidadela"), -40f), 74f);
            View("m_alto_sul", Over(At("cidadela"), 62f), new Vector3(0f, 30f, 0f), 74f);
            View("n_garganta", Over(shape.PlanToWorld(99f, 560f), 5f), Over(At("ponte"), 0f) + Vector3.up * 30f, 74f);
            foreach (var view in views)
            {
                if (only.Length > 0 && !only.Contains(view.name.Substring(0, 1))) continue;
                player.ServerTeleport(view.eye, 0f);
                yield return new WaitForSeconds(0.7f);
                pilot.DroneShot(view.name + mark, view.eye, view.look, view.fov, 1000f);
                yield return null;
            }
            if (only.Length == 0 || only.Contains("z")) Top(pilot);
            pilot.Note("OK fotos " + (only.Length > 0 ? only : views.Count.ToString()) + mark);
        }

        static readonly Collider[] touched = new Collider[24];

        internal static bool Flat(float radius, out Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            spot = Vector3.zero;
            float best = float.MaxValue;
            for (int k = 0; k < 9000; k++)
            {
                float angle = k * 2.39996f;
                float reach = Mathf.Sqrt(k / 9000f) * 540f;
                var point = new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach);
                point.y = terrain.GetHeight(point.x, point.z);
                if (point.y < terrain.seaLevel + 2f || Game.pois.IsInsidePoi(point, radius + 6f) || terrain.roadMap != null && terrain.roadMap.Near(point.x, point.z, radius)) continue;
                float worst = 0f;
                for (int i = 0; i < 16; i++) worst = Mathf.Max(worst, Mathf.Abs(terrain.GetHeight(point.x + Mathf.Cos(i * 0.3927f) * radius, point.z + Mathf.Sin(i * 0.3927f) * radius) - point.y));
                if (worst >= best) continue;
                best = worst;
                spot = point;
                if (worst < 0.5f) break;
            }
            return best < 0.9f;
        }

        static IEnumerator Piece(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            yield return Inspect(pilot, player, Option("-abismoPeca", string.Empty));
            pilot.Leave();
        }

        static IEnumerator Pieces(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            foreach (string id in Option("-abismoPecas", string.Empty).Split(',')) yield return Inspect(pilot, player, id);
            pilot.Leave();
        }

        static IEnumerator Inspect(AutoPilot pilot, PlayerAgent player, string id)
        {
            player.vitals.godMode = true;
            GameObject prefab = AbismoLibrary.PieceFor(id);
            if (prefab == null)
            {
                pilot.Note("FALHA peça desconhecida \"" + id + "\", prontas: " + (AbismoLibrary.instance != null ? string.Join(", ", System.Array.ConvertAll(AbismoLibrary.instance.pieces, piece => piece.name)) : "nenhuma, rode AbismoBuilder.Run"));
                yield break;
            }
            SetPhase(Hour());
            AbismoSet model = prefab.GetComponent<AbismoSet>();
            bool loose = !AbismoPlaces.TryStand(id, out AbismoStand stand);
            bool level = true;
            if (loose)
            {
                level = Flat(Mathf.Clamp(model.reach * 0.8f, 5f, 60f), out Vector3 spot);
                int firstPost = AbismoPlaces.posts.Count;
                PoiRecord record = Game.pois.BuildExtra("Prova " + id, spot, 77, b => LoadRun.Finish(PoiAbismo.Furnish(b, Game.pois, prefab, spot, 0f, 0)));
                AbismoPlaces.TryStand(id, out stand);
                CastleGarrison.CreateTest(AbismoPlaces.posts.GetRange(firstPost, AbismoPlaces.posts.Count - firstPost));
                pilot.Note("peça solta em " + spot);
            }
            else pilot.Note("peça no lugar dela, em " + stand.position);
            yield return new WaitForSeconds(1f);
            Physics.SyncTransforms();
            int faults = 0;
            void Fault(string text)
            {
                faults++;
                pilot.Note("FALHA " + text);
            }
            foreach (AbismoSet.Spot post in model.posts) if (!loose || post.position.y > 0.5f) Stand(stand, post, "posto", 1.8f, Fault);
            foreach (AbismoSet.Spot crate in model.crates) Stand(stand, crate, "caixa", 0.7f, Fault);
            foreach (AbismoSet.Spot trader in model.traders) if (!loose) Stand(stand, trader, "vendedor", 1.8f, Fault);
            foreach (AbismoSet.Spot loot in model.loots) Stand(stand, loot, "saque", 0.3f, Fault);
            foreach (AbismoSet.Spot leaf in model.leaves) if (leaf.size.x < 0.8f || leaf.size.y < 1.9f) Fault("porta pequena demais em " + leaf.position);
            pilot.Note($"{id}: {model.triangles} triângulos, {model.skins.Length} blocos, alcance {model.reach:0.0} m, {model.posts.Length} postos, {model.crates.Length} caixas, {model.leaves.Length} portas, {model.torches.Length} tochas, falhas {faults}");
            float reach = Mathf.Max(6f, model.reach);
            Vector3 heart = stand.position + Vector3.up * Mathf.Min(reach * 0.45f, 26f);
            player.ServerTeleport(stand.position + Quaternion.Euler(0f, stand.yaw, 0f) * new Vector3(0f, 1f, reach + 4f), stand.yaw + 180f);
            yield return new WaitForSeconds(2.5f);
            for (int i = 0; i < 6; i++)
            {
                Vector3 way = Quaternion.Euler(0f, stand.yaw + i * 60f, 0f) * Vector3.forward;
                Vector3 eye = heart + way * (reach * 1.55f + 5f);
                eye.y = Mathf.Max(Game.terrain.GetHeight(eye.x, eye.z) + 2f, stand.position.y + reach * (i % 2 == 0 ? 0.3f : 0.95f) + 2f);
                pilot.DroneShot($"{id}_fora_{i}", eye, heart, 55f, 900f);
                yield return null;
            }
            foreach (AbismoSet.Spot view in model.views)
            {
                Vector3 eye = stand.World(view.position);
                player.ServerTeleport(eye - Vector3.up * 1.6f, stand.yaw + view.yaw);
                yield return new WaitForSeconds(1.2f);
                pilot.DroneShot($"{id}_dentro_{view.kind}", eye, eye + Quaternion.Euler(6f, stand.yaw + view.yaw, 0f) * Vector3.forward * 5f, 74f, 900f);
            }
            yield return Garrison(pilot, player, stand, model, level);
            pilot.Note(faults == 0 ? "OK peça " + id : "FALHA peça " + id + " com " + faults + " problemas");
        }

        static void Stand(AbismoStand stand, AbismoSet.Spot spot, string kind, float tall, System.Action<string> fault)
        {
            Vector3 point = stand.World(spot.position);
            string where = $"{kind} {spot.kind} em ({spot.position.x:0.0}, {spot.position.y:0.0}, {spot.position.z:0.0})";
            if (!Physics.Raycast(point + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 1.4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) fault(where + " sem chão");
            else if (Mathf.Abs(hit.point.y - point.y) > 0.35f) fault(where + $" a {point.y - hit.point.y:0.00} m do chão");
            int count = Physics.OverlapCapsuleNonAlloc(point + Vector3.up * 0.4f, point + Vector3.up * Mathf.Max(0.41f, tall - 0.3f), 0.24f, touched, Layers.worldMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (touched[i].GetComponentInParent<Unity.Netcode.NetworkObject>() != null) continue;
                fault(where + " encostado ou dentro de parede");
                return;
            }
        }

        static IEnumerator Garrison(AutoPilot pilot, PlayerAgent player, AbismoStand stand, AbismoSet model, bool level)
        {
            if (model.posts.Length == 0) yield break;
            CastleGarrison garrison = null;
            foreach (CastleGarrison one in Object.FindObjectsByType<CastleGarrison>(FindObjectsInactive.Exclude))
            {
                foreach (CastleGarrison.Post post in one.places) if ((post.plan.position - stand.World(model.posts[0].position)).sqrMagnitude < 0.04f) garrison = one;
            }
            if (garrison == null)
            {
                pilot.Note("FALHA sem guarnição para " + stand.id);
                yield break;
            }
            Vector3 gate = stand.World(new Vector3(0f, 0f, Mathf.Max(6f, model.reach) + 3f));
            gate.y = Game.terrain.GetHeight(gate.x, gate.z) + 0.2f;
            player.ServerTeleport(gate, stand.yaw + 180f);
            yield return new WaitForSeconds(6f);
            int standing = 0;
            foreach (CastleGarrison.Post post in garrison.places)
            {
                if (post.enemy == null) continue;
                float gap = Vector3.Distance(post.enemy.transform.position, post.plan.position);
                if (Mathf.Abs(post.enemy.transform.position.y - post.plan.position.y) < 0.6f && gap < 7f) standing++;
                else pilot.Note($"   {post.plan.enemyId} fora do posto por {gap:0.0} m, altura {post.enemy.transform.position.y - post.plan.position.y:0.0}");
            }
            pilot.Note($"guarda de pé no posto {standing} de {garrison.places.Count}, acordados {garrison.awakeCount}");
            if (level) yield return Stairs(pilot, player, garrison);
            else pilot.Note("AVISO peça solta em ladeira, prova de escada dispensada");
        }

        static IEnumerator Stairs(AutoPilot pilot, PlayerAgent player, CastleGarrison garrison)
        {
            var pairs = new List<(int guard, int floor, float drop)>();
            for (int i = 0; i < garrison.places.Count; i++)
            {
                Vector3 high = garrison.places[i].plan.position;
                int best = -1;
                float reach = 34f;
                for (int k = 0; k < garrison.places.Count; k++)
                {
                    Vector3 low = garrison.places[k].plan.position;
                    float drop = high.y - low.y;
                    float gap = new Vector2(high.x - low.x, high.z - low.z).magnitude;
                    if (drop < 3f || drop > 16f || gap >= reach) continue;
                    reach = gap;
                    best = k;
                }
                if (best >= 0) pairs.Add((i, best, high.y - garrison.places[best].plan.position.y));
            }
            pairs.Sort((x, y) => y.drop.CompareTo(x.drop));
            int tried = 0;
            int arrived = 0;
            for (int p = 0; p < pairs.Count && tried < 5; p += Mathf.Max(1, pairs.Count / 9))
            {
                CastleGarrison.Post post = garrison.places[pairs[p].guard];
                Vector3 floor = garrison.places[pairs[p].floor].plan.position;
                player.ServerTeleport(floor + Vector3.up * 0.2f, 0f);
                yield return new WaitForSeconds(5f);
                Enemy guard = post.enemy;
                if (guard == null || !guard.isAlive || guard.isRanged || guard.special is EnemyBehaviourHollowArcher) continue;
                foreach (CastleGarrison.Post other in garrison.places) if (other.enemy != null && other.enemy != guard && (other.enemy.transform.position - floor).sqrMagnitude < 400f) other.enemy.ServerKill();
                tried++;
                float height = guard.transform.position.y - floor.y;
                float clock = 0f;
                guard.leashRange = 0f;
                while (clock < 50f && guard != null && guard.isAlive && Vector3.Distance(guard.transform.position, player.transform.position) > 4f)
                {
                    guard.ServerHunt(player);
                    guard.ServerAlert(player);
                    clock += 0.5f;
                    yield return new WaitForSeconds(0.5f);
                }
                float left = guard != null ? Vector3.Distance(guard.transform.position, player.transform.position) : 99f;
                bool fine = left <= 4f;
                if (fine) arrived++;
                pilot.Note($"   {(fine ? "desceu" : "NAO DESCEU")} {post.plan.enemyId} de {height:0.0} m em {clock:0} s, parou a {left:0.0} m, altura {(guard != null ? guard.transform.position.y - floor.y : 0f):0.0}");
            }
            pilot.Note($"{(tried > 0 && arrived == tried ? "OK" : "FALHA")} guardas que desceram a escada: {arrived} de {tried}");
        }

        internal static void SetPhase(float phase)
        {
            WorldState world = Game.world;
            var anchor = typeof(WorldState).GetField("cycleAnchor", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)?.GetValue(world) as Unity.Netcode.NetworkVariable<double>;
            if (anchor == null) return;
            float wanted = phase < 1f ? world.dayLength.Value * phase : world.dayLength.Value + world.nightLength.Value * (phase - 1f);
            anchor.Value += world.cycleTime - wanted;
        }

        static void Top(AutoPilot pilot)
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
    }
}
