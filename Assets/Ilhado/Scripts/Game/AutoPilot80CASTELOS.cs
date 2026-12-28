using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80CASTELOS
    {
        const float reliefReach = 110f;
        const float reliefStep = 1f;
        const float eyeHeight = 1.6f;
        static readonly string[] castles = { "ponte", "afundado" };

        public static void Register()
        {
            Mode("castelosRelevo", Relief);
            Mode("castelosTudo", Everything);
        }

        static void Mode(string flag, System.Func<AutoPilot, PlayerAgent, IEnumerator> run)
        {
            AutoPilot.RegisterMode(flag, (pilot, player, t) =>
            {
                if (t > 1.5f && pilot.Once(flag)) pilot.StartCoroutine(run(pilot, player));
            });
        }

        static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static IEnumerator Everything(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            string parts = Option("-castelosPartes", "marcas,album,rotas,elevador,cripta,carro,guarda");
            AutoPilot6VEIC.CastleHour(Number(Option("-hora", "0.45")));
            foreach (string id in Option("-castelosPecas", "ponte,afundado").Split(','))
            {
                if (!AbismoPlaces.TryStand(id, out AbismoStand stand))
                {
                    pilot.Note("FALHA castelo sem lugar: " + id);
                    continue;
                }
                pilot.Note($"== {id}: {stand.set.triangles} triângulos, {stand.set.skins.Length} blocos, {stand.set.GetComponentsInChildren<Collider>().Length} colisores, {stand.set.posts.Length} postos, {stand.set.crates.Length} caixas, {stand.set.pits.Length} covas, {stand.set.movers.Length} móveis, {stand.set.pockets.Length} bolsas, {stand.set.lifts.Length} elevadores");
                player.ServerTeleport(stand.World(new Vector3(0f, 0.3f, 60f)), stand.yaw + 180f);
                yield return new WaitForSeconds(3f);
                Physics.SyncTransforms();
                if (parts.Contains("marcas")) Marks(pilot, stand);
                if (parts.Contains("malha")) yield return Mesh(pilot, player, stand);
                if (parts.Contains("guarda")) yield return Guard(pilot, player, stand);
                Game.enemies.ServerKillAll(Vector3.zero, 3000f);
                if (parts.Contains("album")) yield return Album(pilot, player, stand);
                if (parts.Contains("rotas")) yield return Routes(pilot, player, stand);
                if (parts.Contains("elevador") && id == "ponte") yield return Lift(pilot, player);
                if (parts.Contains("carro") && id == "ponte") yield return AutoPilot6VEIC.BridgeDrive(pilot, player, stand);
                if (parts.Contains("cripta") && id == "afundado") yield return Crypt(pilot, player, stand);
            }
            pilot.Leave();
        }

        static List<string[]> Lines(string kind, string id)
        {
            var lines = new List<string[]>();
            string path = Path.Combine(Option("-castelosListas", "Logs"), kind + "_" + id + ".txt");
            string wanted = Option("-castelosSo", string.Empty);
            if (!File.Exists(path)) return lines;
            foreach (string line in File.ReadAllLines(path))
            {
                string[] fields = line.Split(';');
                if (fields.Length < 4) continue;
                if (wanted.Length > 0 && System.Array.IndexOf(wanted.Split(','), fields[0]) < 0) continue;
                lines.Add(fields);
            }
            return lines;
        }

        static void Marks(AutoPilot pilot, AbismoStand stand)
        {
            int faults = 0;
            void Look(AbismoSet.Spot spot, string kind, float tall)
            {
                Vector3 point = stand.World(spot.position);
                string where = $"{kind} {spot.kind} em ({spot.position.x:0.0}, {spot.position.y:0.0}, {spot.position.z:0.0})";
                string fault = null;
                if (!Physics.Raycast(point + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 1.4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) fault = " sem chão";
                else if (Mathf.Abs(hit.point.y - point.y) > 0.35f) fault = $" a {point.y - hit.point.y:0.00} m do chão ({hit.collider.name})";
                else if (Physics.CheckCapsule(point + Vector3.up * 0.4f, point + Vector3.up * Mathf.Max(0.41f, tall - 0.3f), 0.22f, Layers.worldMask, QueryTriggerInteraction.Ignore)) fault = " encostado ou dentro de parede";
                if (fault == null) return;
                faults++;
                pilot.Note("FALHA " + where + fault);
            }
            foreach (AbismoSet.Spot post in stand.set.posts) Look(post, "posto", 1.8f);
            foreach (AbismoSet.Spot crate in stand.set.crates) Look(crate, "caixa", 0.7f);
            foreach (AbismoSet.Spot loot in stand.set.loots) Look(loot, "saque", 0.3f);
            foreach (AbismoSet.Spot paper in stand.set.papers) pilot.Note($"papel {paper.kind} em ({paper.position.x:0.0}, {paper.position.y:0.0}, {paper.position.z:0.0})");
            pilot.Note($"{(faults == 0 ? "OK" : "FALHA")} marcas de {stand.id}: {faults} erradas");
        }

        static IEnumerator Album(AutoPilot pilot, PlayerAgent player, AbismoStand stand)
        {
            List<string[]> views = Lines("vistas", stand.id);
            foreach (string[] view in views)
            {
                Vector3 eye = stand.World(new Vector3(Number(view[1]), Number(view[2]), Number(view[3])));
                Vector3 look = stand.World(new Vector3(Number(view[4]), Number(view[5]), Number(view[6])));
                Vector3 way = look - eye;
                player.ServerTeleport(eye - Vector3.up * eyeHeight, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                yield return new WaitForSeconds(1.2f);
                pilot.DroneShot(stand.id + "_" + view[0], eye, look, Number(view[7]), 990f);
                yield return null;
            }
            pilot.Note($"OK álbum {stand.id}: {views.Count}");
        }

        static IEnumerator Routes(AutoPilot pilot, PlayerAgent player, AbismoStand stand)
        {
            foreach (string[] route in Lines("rotas", stand.id))
            {
                var points = new List<Vector3>();
                for (int i = 1; i + 2 < route.Length; i += 3) points.Add(stand.World(new Vector3(Number(route[i]), Number(route[i + 1]), Number(route[i + 2]))));
                int from = Mathf.Max(0, points.Count - 70);
                player.ServerTeleport(points[from] + Vector3.up * 0.15f, 0f);
                yield return new WaitForSeconds(0.8f);
                float began = Time.time;
                int stuckAt = -1;
                for (int i = from + 1; i < points.Count && stuckAt < 0; i++)
                {
                    float still = 0f;
                    float best = float.MaxValue;
                    while (true)
                    {
                        Vector3 gap = points[i] - player.transform.position;
                        float flat = new Vector2(gap.x, gap.z).magnitude;
                        if (flat < 0.55f && Mathf.Abs(gap.y) < 1.4f) break;
                        if (flat < best - 0.05f)
                        {
                            best = flat;
                            still = 0f;
                        }
                        still += Time.deltaTime;
                        if (still > 3f)
                        {
                            stuckAt = i;
                            break;
                        }
                        player.motor.Face(Mathf.Atan2(gap.x, gap.z) * Mathf.Rad2Deg, 4f);
                        GameInput.simulatedMove = new Vector2(0f, 1f);
                        yield return null;
                    }
                }
                GameInput.simulatedMove = Vector2.zero;
                Vector3 local = stand.Local(player.transform.position);
                if (stuckAt < 0) pilot.Note($"OK rota {stand.id} {route[0]}: {points.Count - from} pontos em {Time.time - began:0} s, chegou a {local.y:0.0} m");
                else
                {
                    pilot.Note($"FALHA rota {stand.id} {route[0]}: parou em ({local.x:0.0}, {local.y:0.0}, {local.z:0.0}) indo ao ponto {stuckAt} de {points.Count} {stand.Local(points[stuckAt])}");
                    pilot.Shot("parou_" + stand.id + "_" + route[0]);
                    yield return null;
                }
            }
        }

        static IEnumerator Lift(AutoPilot pilot, PlayerAgent player)
        {
            if (CastleLift.all.Count == 0)
            {
                pilot.Note("FALHA sem elevador");
                yield break;
            }
            CastleLift lift = CastleLift.all[0];
            pilot.Note($"elevador: topo {lift.topLevel:0.0}, fundo {lift.bottomLevel:0.0}, chão embaixo {Game.terrain.GetHeight(lift.transform.position.x, lift.transform.position.z):0.0}");
            player.ServerTeleport(lift.transform.position + lift.transform.forward * 3f + Vector3.up * 0.4f, lift.transform.eulerAngles.y);
            for (float wait = 0f; wait < 90f && (lift.isMoving || Mathf.Abs(lift.floorLevel - lift.topLevel) > 0.05f); wait += Time.deltaTime) yield return null;
            player.ServerTeleport(new Vector3(lift.transform.position.x, lift.floorLevel + 0.1f, lift.transform.position.z), lift.transform.eulerAngles.y);
            yield return new WaitForSeconds(0.6f);
            float worst = 0f;
            float loose = 0f;
            bool low = false;
            bool back = false;
            bool shot = false;
            for (float ride = 0f; ride < 80f && !back; ride += Time.deltaTime)
            {
                float gap = player.transform.position.y - lift.floorLevel;
                worst = Mathf.Max(worst, Mathf.Abs(gap));
                if (!player.motor.isGrounded) loose += Time.deltaTime;
                if (Mathf.Abs(gap) > 1.5f) break;
                if (!shot && lift.isMoving && lift.floorLevel < Mathf.Lerp(lift.topLevel, lift.bottomLevel, 0.4f))
                {
                    shot = true;
                    pilot.Shot("elevador_meio");
                }
                if (!low && Mathf.Abs(lift.floorLevel - lift.bottomLevel) < 0.03f)
                {
                    low = true;
                    pilot.Shot("elevador_fundo");
                }
                back = low && Mathf.Abs(lift.floorLevel - lift.topLevel) < 0.03f;
                yield return null;
            }
            pilot.Note($"{(low && back && worst < 0.5f ? "OK" : "FALHA")} elevador: desceu {low}, subiu {back}, maior folga do pé ao piso {worst:0.00} m, sem chão por {loose:0.0} s");
            player.motor.Face(lift.transform.eulerAngles.y, 0f);
            for (float step = 0f; step < 1.4f; step += Time.deltaTime)
            {
                GameInput.simulatedMove = new Vector2(0f, 1f);
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            Vector3 out_ = Quaternion.Inverse(lift.transform.rotation) * (player.transform.position - lift.transform.position);
            pilot.Note($"{(out_.z > 1.5f && Mathf.Abs(player.transform.position.y - lift.topLevel) < 0.6f ? "OK" : "FALHA")} saída do elevador em cima: andou {out_.z:0.0} m, altura {player.transform.position.y - lift.topLevel:0.00}");
        }

        static IEnumerator Swim(AutoPilot pilot, PlayerAgent player, AbismoStand stand, Vector3[] points, string name)
        {
            float began = Time.time;
            for (int i = 0; i < points.Length; i++)
            {
                Vector3 goal = stand.World(points[i]);
                float wait = 0f;
                while (wait < 9f)
                {
                    Vector3 gap = goal - (player.transform.position + Vector3.up * 0.5f);
                    if (gap.magnitude < 0.9f) break;
                    float flat = new Vector2(gap.x, gap.z).magnitude;
                    player.motor.Face(Mathf.Atan2(gap.x, gap.z) * Mathf.Rad2Deg, Mathf.Clamp(-Mathf.Atan2(gap.y, Mathf.Max(0.05f, flat)) * Mathf.Rad2Deg, -80f, 80f));
                    GameInput.simulatedMove = new Vector2(0f, 1f);
                    GameInput.simulatedCrouch = gap.y < -0.6f;
                    GameInput.simulatedRise = gap.y > 0.6f;
                    wait += Time.deltaTime;
                    yield return null;
                }
                if (wait < 9f) continue;
                Vector3 local = stand.Local(player.transform.position);
                pilot.Note($"FALHA mergulho {name}: parou em ({local.x:0.0}, {local.y:0.0}, {local.z:0.0}) indo a {points[i]}");
                pilot.Shot("parou_mergulho_" + name);
                break;
            }
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedCrouch = false;
            GameInput.simulatedRise = false;
            pilot.Note($"mergulho {name}: {Time.time - began:0} s");
        }

        static IEnumerator Crypt(AutoPilot pilot, PlayerAgent player, AbismoStand stand)
        {
            player.ServerTeleport(stand.World(new Vector3(0f, -4.6f, 3f)), stand.yaw + 180f);
            yield return new WaitForSeconds(1.5f);
            yield return Swim(pilot, player, stand, new[] { new Vector3(0f, -5.6f, -4f), new Vector3(0f, -6.0f, -12f), new Vector3(0f, -5.6f, -26f) }, "salao");
            pilot.Shot("mergulho_salao");
            yield return null;
            player.ServerTeleport(stand.World(new Vector3(17.5f, -4.6f, -18f)), stand.yaw + 180f);
            yield return new WaitForSeconds(1.5f);
            pilot.Note($"na capela: nadando {player.motor.isSwimming}, mergulhado {player.motor.isDiving}, olho a {player.motor.eyeDepth:0.00} m");
            yield return Swim(pilot, player, stand, new[] { new Vector3(17.5f, -6.4f, -26.4f), new Vector3(17.5f, -7.9f, -25.6f), new Vector3(17.5f, -9.1f, -23.8f), new Vector3(17.5f, -11.2f, -20.6f), new Vector3(17.5f, -12.9f, -18f), new Vector3(17.5f, -13.2f, -16.2f), new Vector3(17.5f, -12.9f, -14.4f) }, "cripta");
            pilot.Shot("cripta_embaixo");
            yield return null;
            GameInput.simulatedRise = true;
            yield return new WaitForSeconds(2.2f);
            GameInput.simulatedRise = false;
            yield return new WaitForSeconds(0.6f);
            bool head = player.motor.eyeDepth < 0.05f;
            pilot.Note($"{(head ? "OK" : "FALHA")} cabeça fora d'água na cripta: olho a {player.motor.eyeDepth:0.00} m, altura {stand.Local(player.transform.position).y:0.0}");
            pilot.Shot("cripta_boiando");
            yield return null;
            player.motor.Face(stand.yaw, 0f);
            for (float step = 0f; step < 4.5f; step += Time.deltaTime)
            {
                GameInput.simulatedMove = new Vector2(0f, 1f);
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            yield return new WaitForSeconds(0.5f);
            Vector3 dry = stand.Local(player.transform.position);
            bool out_ = !player.motor.isSwimming && !player.motor.isInWater && Mathf.Abs(dry.y + 11.4f) < 0.5f;
            pilot.Note($"{(out_ ? "OK" : "FALHA")} seco na cripta: nadando {player.motor.isSwimming}, na água {player.motor.isInWater}, em ({dry.x:0.0}, {dry.y:0.0}, {dry.z:0.0})");
            float dropped = ItemPrefabs.GroundPoint(player.transform.position).y - player.transform.position.y;
            pilot.Note($"{(Mathf.Abs(dropped) < 0.5f ? "OK" : "FALHA")} item solto na cripta cai a {dropped:0.00} m do pé");
            pilot.Shot("cripta_seco");
            yield return null;
        }

        static IEnumerator Mesh(AutoPilot pilot, PlayerAgent player, AbismoStand stand)
        {
            var corners = new Vector3[256];
            foreach (float z in new[] { 0f, 24f, -24f, 0f })
            {
                Vector3 goal = stand.World(new Vector3(1.5f, 0.1f, z));
                player.ServerTeleport(goal, stand.yaw);
                yield return new WaitForSeconds(16f);
                int bad = 0;
                var targets = new List<Vector3>();
                foreach (AbismoSet.Spot post in stand.set.posts) targets.Add(post.position);
                foreach (float side in new[] { 1f, -1f }) foreach (Vector3 spot in new[] { new Vector3(0f, 0.1f, 12f), new Vector3(0f, 0.1f, 28.7f), new Vector3(0f, 0.1f, 33f), new Vector3(0f, 7.2f, 15f), new Vector3(0f, 7.2f, 31f) }) targets.Add(new Vector3(0f, spot.y, spot.z * side));
                targets.Add(new Vector3(20f, -42f, -10f));
                targets.Add(new Vector3(-20f, -42f, -10f));
                foreach (Vector3 target in targets)
                {
                    if (Mathf.Abs(target.z - z) > 45f) continue;
                    string fault = null;
                    int count = 0;
                    yield return null;
                    NavRoute route = Game.enemies.nav.FindRoute(stand.World(target), goal, 0, corners, out count);
                    if (route != NavRoute.Complete) fault = route + (count > 0 ? " até " + stand.Local(corners[count - 1]) : "");
                    if (fault == null) continue;
                    bad++;
                    pilot.Note($"FALHA malha z {z}: de {target} {fault}");
                }
                pilot.Note($"malha z {z}: {bad} de {targets.Count} ruins");
            }
        }

        static IEnumerator Guard(AutoPilot pilot, PlayerAgent player, AbismoStand stand)
        {
            CastleGarrison garrison = null;
            foreach (CastleGarrison one in Object.FindObjectsByType<CastleGarrison>(FindObjectsInactive.Exclude))
            {
                foreach (CastleGarrison.Post post in one.places) if ((post.plan.position - stand.World(stand.set.posts[0].position)).sqrMagnitude < 0.04f) garrison = one;
            }
            if (garrison == null)
            {
                pilot.Note("FALHA sem guarnição em " + stand.id);
                yield break;
            }
            Vector3 gate = stand.World(new Vector3(0f, 0.2f, stand.id == "ponte" ? 34f : 22f));
            player.ServerTeleport(gate, stand.yaw + 180f);
            yield return new WaitForSeconds(5f);
            int standing = 0;
            int awake = 0;
            foreach (CastleGarrison.Post post in garrison.places)
            {
                if (post.enemy == null) continue;
                awake++;
                Vector3 off = post.enemy.transform.position - post.plan.position;
                if (Mathf.Abs(off.y) < 0.7f) standing++;
                else pilot.Note($"   {post.plan.enemyId} longe do posto {stand.Local(post.plan.position)}: {off.magnitude:0.0} m, altura {off.y:0.0}");
            }
            pilot.Note($"{(standing == awake ? "OK" : "FALHA")} guarda de {stand.id}: {standing} de {awake} acordados no andar certo, {garrison.places.Count} postos");
            var climbers = new List<Enemy>();
            foreach (CastleGarrison.Post post in garrison.places) if (post.enemy != null && !post.enemy.isRanged && Mathf.Abs(post.plan.position.y - gate.y) > 2f) climbers.Add(post.enemy);
            foreach (Enemy climber in climbers) climber.leashRange = 0f;
            var starts = climbers.ConvertAll(climber => climber.transform.position);
            for (float wait = 0f; wait < 45f; wait += 0.5f)
            {
                foreach (Enemy climber in climbers)
                {
                    if (climber == null || !climber.isAlive) continue;
                    climber.ServerHunt(player);
                    if (wait == 0f) climber.ServerAlert(player);
                }
                yield return new WaitForSeconds(0.5f);
            }
            for (int i = 0; i < climbers.Count; i++)
            {
                if (climbers[i] == null) continue;
                Vector3 now = climbers[i].transform.position;
                bool came = Vector3.Distance(now, player.transform.position) < 9f;
                pilot.Note($"{(came ? "OK" : "aviso")} {climbers[i].name} saiu de {stand.Local(starts[i])} e está em {stand.Local(now)}, a {Vector3.Distance(now, player.transform.position):0.0} m");
            }
            pilot.Shot("guarda_" + stand.id);
            yield return null;
        }

        static IEnumerator Relief(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            foreach (string part in Option("-sementes", "7,42,1337,5").Split(','))
            {
                if (!int.TryParse(part, out int seed)) continue;
                if (Game.terrain.seed != seed || Game.terrain.biome != Biome.Cavern) Game.terrain.GenerateWorld(Game.data.Map(CavernMap.index), seed, pilot.worldGeneration);
                yield return null;
                TerrainShape shape = Game.terrain.shape;
                foreach (string id in castles)
                {
                    if (!shape.TryCavernSite(id, out CavernSite site)) continue;
                    WriteRelief(pilot, id, seed, site);
                    pilot.Note($"relevo {id} semente {seed} nível {site.level:0.00} direção {site.yaw:0} espelho {shape.cavernMirrored} água {Game.terrain.seaLevel - site.level:0.00}");
                }
                yield return null;
            }
            pilot.Leave();
        }

        static void WriteRelief(AutoPilot pilot, string id, int seed, CavernSite site)
        {
            int count = Mathf.RoundToInt(reliefReach * 2f / reliefStep) + 1;
            Quaternion turn = Quaternion.Euler(0f, site.yaw, 0f);
            var text = new StringBuilder();
            text.Append($"{count} {reliefStep.ToString(CultureInfo.InvariantCulture)} {reliefReach.ToString(CultureInfo.InvariantCulture)}\n");
            for (int j = 0; j < count; j++)
            {
                for (int i = 0; i < count; i++)
                {
                    Vector3 local = turn * new Vector3(i * reliefStep - reliefReach, 0f, j * reliefStep - reliefReach);
                    float height = Game.terrain.GetHeight(site.center.x + local.x, site.center.y + local.z) - site.level;
                    text.Append(height.ToString("0.00", CultureInfo.InvariantCulture)).Append(i < count - 1 ? ' ' : '\n');
                }
            }
            File.WriteAllText(Path.Combine(pilot.shotFolder, $"relevo_{id}_{seed}.txt"), text.ToString());
        }
    }
}
