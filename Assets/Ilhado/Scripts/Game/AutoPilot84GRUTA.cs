using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot83JOGA
    {
        const string den = "ninho_e";
        const float gunRange = 26f;

        static float hurt;
        static float walked;

        static List<(string label, Vector3 point)> DenRoute(AbismoStand stand)
        {
            var route = new List<(string, Vector3)>();
            string path = Path.Combine(Option("-rotas", "."), den + ".txt");
            if (!File.Exists(path)) return route;
            float side = stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
            foreach (string line in File.ReadAllLines(path))
            {
                string[] parts = line.Split(';');
                for (int i = 1; i + 2 < parts.Length; i += 3) route.Add((parts[0], stand.World(new Vector3(side * Number(parts[i]), Number(parts[i + 1]), Number(parts[i + 2])))));
                if (parts[0] == "sala saida") break;
            }
            return route;
        }

        static void Feel()
        {
            player.vitals.godMode = false;
            float full = player.vitals.maxHealth;
            float missing = full - player.vitals.health.Value;
            if (missing <= 0.01f) return;
            hurt += missing;
            player.vitals.health.Value = full;
        }

        static Enemy Threat()
        {
            Enemy found = null;
            float best = gunRange;
            foreach (Enemy enemy in Game.enemies.active)
            {
                if (enemy == null || !enemy.isAlive) continue;
                Vector3 chest = enemy.transform.position + Vector3.up * 0.7f;
                float away = (chest - player.eyePosition).magnitude;
                if (away >= best || Physics.Linecast(player.eyePosition, chest, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                best = away;
                found = enemy;
            }
            return found;
        }

        static IEnumerator Fight()
        {
            float quiet = 0f;
            Enemy first = Threat();
            string name = first != null ? first.enemyId : "nada";
            float life = first != null ? first.health.Value : 0f;
            float since = Time.time;
            for (float t = 0f; t < 40f && quiet < 0.8f; t += Time.deltaTime)
            {
                Feel();
                Enemy threat = Threat();
                GameInput.simulatedMove = Vector2.zero;
                if (threat == null)
                {
                    quiet += Time.deltaTime;
                    GameInput.simulatedFire = false;
                }
                else
                {
                    quiet = 0f;
                    Aim(threat.transform.position + Vector3.up * 0.7f);
                    if ((threat.transform.position - player.transform.position).magnitude < 3f) GameInput.simulatedMove = Vector2.down;
                    GameInput.simulatedFire = Time.frameCount % 8 < 4;
                    if (Time.frameCount % 8 == 0) GameInput.simulatedFireFrame = Time.frameCount;
                }
                yield return null;
            }
            GameInput.simulatedFire = false;
            GameInput.simulatedMove = Vector2.zero;
            Enemy still = Threat();
            if (still == null) yield break;
            Say($"    briga de {Time.time - since:0} s com {name} (vida {life:0}) não acabou: {still.enemyId} vida {still.health.Value:0} a {(still.transform.position - player.transform.position).magnitude:0.0} m, arma {player.inventory.heldStack.definition?.id} carga {player.inventory.heldStack.data}");
            still.ServerKill();
        }

        static IEnumerator Stroll(Vector3 goal)
        {
            float stuck = 0f;
            Vector3 last = player.transform.position;
            for (float t = 0f; t < 25f; t += Time.deltaTime)
            {
                Feel();
                Vector3 way = goal - player.transform.position;
                float rise = Mathf.Abs(way.y);
                way.y = 0f;
                reached = way.magnitude < 0.45f && rise < 1.6f;
                if (reached) break;
                if (Threat() != null)
                {
                    yield return Fight();
                    last = player.transform.position;
                    continue;
                }
                player.motor.Face(Heading(way), 0f);
                GameInput.simulatedMove = Vector2.up;
                yield return null;
                float moved = (player.transform.position - last).magnitude;
                walked += moved;
                stuck = moved < 0.01f ? stuck + Time.deltaTime : 0f;
                if (stuck > 1.2f) GameInput.SimulatePress(GameButton.Jump);
                last = player.transform.position;
            }
            GameInput.simulatedMove = Vector2.zero;
        }

        static void Arm()
        {
            player.inventory.ServerClear();
            foreach (string id in new[] { Option("-arma", "carabina_9mm") }) player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), 1, 20));
            ushort ammo = Game.items.IndexOf(Game.items.Find(Option("-arma", "carabina_9mm")).weapon.ammoItem);
            for (int i = 0; i < 12; i++) player.inventory.ServerAdd(new ItemStack(ammo, 30));
            ushort gun = Game.items.IndexOf(Option("-arma", "carabina_9mm"));
            for (int i = 0; i < 10; i++)
            {
                player.inventory.ServerSelect(i);
                if (player.inventory.heldStack.item == gun) break;
            }
            Say($"  arma na mão: {player.inventory.heldStack.definition?.id}, tecla {player.inventory.heldSlot.Value}");
            if (AdminSystem.instance != null) AdminSystem.instance.infiniteAmmo.Value = true;
        }

        static CastleGarrison DenGarrison() => Object.FindObjectsByType<CastleGarrison>(FindObjectsSortMode.None).FirstOrDefault(one => one.name.EndsWith("Gruta Verde"));

        static IEnumerator DenRun()
        {
            yield return new WaitForSeconds(2f);
            if (!AbismoPlaces.TryStand(den, out AbismoStand stand))
            {
                Check(false, "sem Gruta Verde neste mundo");
                End();
                yield break;
            }
            List<(string label, Vector3 point)> route = DenRoute(stand);
            CastleGarrison guard = DenGarrison();
            Check(route.Count > 40 && guard != null, $"rota {route.Count} pontos, guarnição {(guard != null ? guard.places.Count : 0)} postos, noite={Game.world.isNight}");
            if (guard == null) yield break;
            float side = stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
            Vector3 Here(float x, float y, float z) => stand.World(new Vector3(side * x, y, z));
            int gate = DoorBy(Here(4.4f, 0.1f, 10.7f));
            Calm();
            Vector3 front = Here(4.4f, 0.1f, 12.2f);
            player.ServerTeleport(front, 0f);
            yield return new WaitForSeconds(1f);
            Aim(Game.pois.DoorAt(gate).center);
            yield return new WaitForSeconds(0.4f);
            string outside = player.interactor.currentPrompt;
            Game.pois.DoorAt(gate).Interact(player);
            WorldDoors.instance.RequestToggleRpc((ushort)gate);
            yield return new WaitForSeconds(0.8f);
            Check(WorldDoors.instance.states[gate] == WorldDoors.closed, $"porta {gate} por fora: aviso [{outside}], estado {WorldDoors.instance.states[gate]}");
            player.ServerTeleport(route[0].point + Vector3.up * 0.1f, 0f);
            Arm();
            float real = Time.realtimeSinceStartup;
            for (float t = 0f; t < 20f; t += Time.deltaTime)
            {
                Feel();
                yield return null;
            }
            int awake = guard.awakeCount;
            var stray = new List<string>();
            foreach (CastleGarrison.Post post in guard.places)
            {
                if (post.enemy == null) continue;
                float off = (post.enemy.transform.position - post.plan.position).magnitude;
                if (post.plan.position.y < stand.position.y - 0.5f && (Mathf.Abs(post.enemy.transform.position.y - post.plan.position.y) > 1.6f && post.enemy.enemyId != "morcegao" || off > 9f && post.enemy.enemyId != "morcegao")) stray.Add($"{post.enemy.enemyId} {Quaternion.Euler(0f, -stand.yaw, 0f) * (post.enemy.transform.position - stand.position):0.0}");
            }
            Check(awake > 12 && awake <= 24 && stray.Count == 0, $"acordados na chegada {awake} de {guard.places.Count}, fora do posto: {string.Join(" ", stray)}");
            Say($"  espera de 20 s levou {Time.realtimeSinceStartup - real:0} s reais");
            hurt = walked = 0f;
            float began = Time.time;
            string room = string.Empty;
            int alive = guard.places.Count(one => one.enemy != null && one.enemy.isAlive);
            int most = 0;
            var lost = new List<string>();
            foreach ((string label, Vector3 point) in route)
            {
                yield return Stroll(point);
                if (!reached)
                {
                    lost.Add($"{label} {Quaternion.Euler(0f, -stand.yaw, 0f) * (point - stand.position):0.0}");
                    player.ServerTeleport(point + Vector3.up * 0.1f, 0f);
                    yield return new WaitForSeconds(0.2f);
                }
                most = Mathf.Max(most, guard.places.Count(one => one.enemy != null && one.enemy.target == player));
                if (!label.StartsWith("sala ") || label == room) continue;
                room = label;
                Say($"  {Time.time - began:0} s {label}: vivos {guard.places.Count(one => one.enemy != null && one.enemy.isAlive)}, dano levado {hurt:0}, andou {walked:0} m");
            }
            int left = guard.places.Count(one => one.enemy != null && one.enemy.isAlive);
            Check(lost.Count == 0, $"percurso: {route.Count - lost.Count} de {route.Count} pontos a pé, {Time.time - began:0} s, {walked:0} m, dano {hurt:0}, no máximo {most} atrás do jogador; perdeu: {string.Join(" | ", lost.Take(6))}");
            Check(left <= 6, $"sobraram vivos {left}: {string.Join(" ", guard.places.Where(one => one.enemy != null && one.enemy.isAlive).Select(one => $"{one.enemy.enemyId} {Quaternion.Euler(0f, -stand.yaw, 0f) * (one.enemy.transform.position - stand.position):0.0}"))}");
            Calm();
            LootCrate hoard = NearCrate(Here(7.6f, -8.4f, -12.7f), 2.5f);
            Check(hoard != null && hoard.tableId.EndsWith(DenLoot.hoard), $"baú final {(hoard != null ? hoard.tableId + " " + hoard.style : "não existe")}");
            player.ServerTeleport(Here(4.4f, 0.1f, 9.4f), 0f);
            yield return new WaitForSeconds(1f);
            Aim(Game.pois.DoorAt(gate).center);
            yield return new WaitForSeconds(0.4f);
            string inside = player.interactor.currentPrompt;
            Game.pois.DoorAt(gate).Interact(player);
            yield return new WaitForSeconds(1.2f);
            Check(WorldDoors.instance.states[gate] == WorldDoors.opened, $"porta {gate} por dentro: aviso [{inside}], estado {WorldDoors.instance.states[gate]}");
            yield return Stroll(Here(4.4f, 0f, 13.4f));
            Check(reached, "saiu pela porta do atalho");
            yield return new WaitForSeconds(270f);
            Check(guard.awakeCount == 0, $"com o jogador na porta por 4,5 min, renasceram {guard.awakeCount} (tem de ser 0)");
            player.ServerTeleport(stand.position + Quaternion.Euler(0f, stand.yaw, 0f) * new Vector3(0f, 20f, 90f), 0f);
            player.vitals.godMode = true;
            yield return new WaitForSeconds(300f);
            player.ServerTeleport(route[0].point + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(15f);
            Check(guard.awakeCount > 12, $"5 min depois de ir embora, voltaram {guard.awakeCount}");
            End();
        }

        static float Mean(LootTable table, int rolls = 4000)
        {
            if (table == null) return 0f;
            var list = new List<ItemStack>();
            long total = 0;
            for (int i = 0; i < rolls; i++)
            {
                list.Clear();
                table.Roll(list, 0f);
                foreach (ItemStack stack in list) if (!stack.isEmpty && stack.definition.id == "coin") total += stack.amount;
            }
            return total / (float)rolls;
        }

        static IEnumerator DenGold()
        {
            yield return new WaitForSeconds(4f);
            GroundLoot loot = GroundLoot.instance;
            var tags = new Dictionary<LootTag, float>();
            var tables = new Dictionary<string, float>();
            var lines = new List<(float sum, string text)>();
            for (int poi = 0; poi < Game.pois.siteList.Count; poi++)
            {
                PoiSite site = Game.pois.siteList[poi];
                if (site.piece.Length == 0) continue;
                float floor = 0f, boxes = 0f, foes = 0f;
                int spots = 0, crates = 0, posts = 0;
                foreach (LootSpot spot in loot.serverSpots.Where(one => one.poiIndex == poi))
                {
                    if (!tags.TryGetValue(spot.tag, out float mean)) tags[spot.tag] = mean = Mean(loot.TableFor(spot.tag));
                    floor += mean * (spot.tag == LootTag.Gold ? 1f : loot.fillChance);
                    spots++;
                }
                foreach (PoiCrateSpot crate in Game.pois.crateSpots.Where(one => one.poiIndex == poi))
                {
                    string id = Game.pois.CrateTableId(crate);
                    if (!tables.TryGetValue(id, out float mean)) tables[id] = mean = Mean(Game.data.FindLoot(id));
                    boxes += mean;
                    crates++;
                }
                foreach (AbismoPost post in AbismoPlaces.posts.Where(one => one.poi == poi))
                {
                    GameObject prefab = Game.enemies.PrefabFor(post.enemyId);
                    if (prefab == null) continue;
                    Enemy enemy = prefab.GetComponent<Enemy>();
                    foes += (enemy.coinMin + enemy.coinMax) * 0.5f;
                    posts++;
                }
                lines.Add((floor + boxes + foes, $"{Piece(site)} raio {site.info.radius:0}: {floor + boxes + foes:0} moedas (chão {floor:0} em {spots} pontos, {crates} caixas {boxes:0}, {posts} inimigos {foes:0})"));
            }
            foreach ((float sum, string text) in lines.OrderByDescending(one => one.sum)) Say(text);
            foreach (string id in new[] { "ilha_crate_tesouro", "ilha_crate_tesouro_final" })
            {
                var list = new List<ItemStack>();
                int heavy = 0;
                for (int i = 0; i < 8000; i++)
                {
                    list.Clear();
                    Game.data.FindLoot(id).Roll(list, 50f);
                    if (list.Any(one => !one.isEmpty && (one.definition.rarity >= Rarity.Legendary || one.definition.id == "c4"))) heavy++;
                }
                Check(heavy == 0, $"{id}: {heavy} de 8000 com lendária ou C4, média {Mean(Game.data.FindLoot(id)):0} moedas");
            }
            End();
        }

        static IEnumerator DenKeep()
        {
            yield return new WaitForSeconds(3f);
            int phase = int.Parse(Option("-fase", "1"));
            string path = Path.Combine(Option("-troca", "."), "gruta.txt");
            AbismoPlaces.TryStand(den, out AbismoStand stand);
            float side = stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
            Vector3 Here(float x, float y, float z) => stand.World(new Vector3(side * x, y, z));
            int gate = DoorBy(Here(4.4f, 0.1f, 10.7f));
            Vector3 spot = Here(7.6f, -8.35f, -10.6f);
            if (phase == 1)
            {
                player.ServerTeleport(Here(4.4f, 0.1f, 9.4f), 0f);
                yield return new WaitForSeconds(1f);
                WorldDoors.instance.ServerToggle(gate, player);
                player.ServerTeleport(spot, 0f);
                yield return new WaitForSeconds(2f);
                Calm();
                LootCrate crate = NearCrate(Here(7.6f, -8.4f, -12.7f), 2.5f);
                crate.ServerOpen(player);
                yield return new WaitForSeconds(1f);
                File.WriteAllText(path, Text(player.transform.position));
                player.vitals.godMode = false;
                Check(Game.save.SaveSilently() && WorldDoors.instance.states[gate] == WorldDoors.opened && crate.isLooted, $"salvou na câmara em {player.transform.position:0.0}, porta {WorldDoors.instance.states[gate]}, baú aberto={crate.isLooted}");
            }
            else
            {
                Vector3 was = Point(File.ReadAllText(path));
                yield return new WaitForSeconds(3f);
                LootCrate crate = NearCrate(Here(7.6f, -8.4f, -12.7f), 2.5f);
                Check((player.transform.position - was).magnitude < 1.2f && player.isAlive, $"reabriu a {(player.transform.position - was).magnitude:0.0} m de onde salvou, vivo={player.isAlive}");
                Check(WorldDoors.instance.states[gate] == WorldDoors.opened, $"atalho continua aberto: {WorldDoors.instance.states[gate]}");
                Check(crate != null && crate.isLooted, $"baú final continua aberto: {crate != null && crate.isLooted}");
            }
            End();
        }

        static readonly (string name, float ex, float ey, float ez, float lx, float ly, float lz, float fov)[] denViews =
        {
            ("chegada", -9f, 1.8f, 27f, -0.5f, 3f, 8f, 62f), ("lado", 22f, 3.2f, 21f, 4f, 3f, 2f, 62f), ("costas", -25f, 3f, -22f, 0f, 3f, 0f, 62f), ("alto", 1.5f, 10.4f, -4f, 8.4f, 7f, -2.4f, 66f),
            ("boca", -2.4f, 1.75f, 16.6f, -2.3f, 1.5f, 5f, 60f), ("garganta", -2.4f, 1.8f, 2.4f, -2.4f, -3.2f, -7f, 74f), ("jardim", -6.2f, -2.5f, -8.2f, -11.4f, -3.6f, -3.6f, 74f), ("bercario", -7f, -2.5f, 0.2f, -12f, -3.7f, 4.6f, 74f),
            ("ossario", 1f, -6.7f, -1.6f, -4f, -7.7f, -6.6f, 74f), ("salao", 3.4f, -6.7f, 0.4f, 9.4f, -5.6f, -4.4f, 78f), ("salao_alto", 4.6f, 1.7f, 4.7f, 8.4f, -6.6f, -4.4f, 78f), ("camara", 8f, -6.7f, -9.8f, 7.4f, -7.8f, -12.8f, 78f)
        };

        static IEnumerator DenPhotos()
        {
            yield return new WaitForSeconds(3f);
            Time.captureDeltaTime = 0f;
            AbismoPlaces.TryStand(den, out AbismoStand stand);
            float side = stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
            Vector3 Here(float x, float y, float z) => stand.World(new Vector3(side * x, y, z));
            foreach (string hour in new[] { "dia", "noite" })
            {
                AutoPilot80ALICERCE.SetPhase(hour == "dia" ? 0.4f : 1.5f);
                yield return new WaitForSeconds(2f);
                Game.dayNight.Refresh();
                foreach (var view in denViews)
                {
                    Vector3 eye = Here(view.ex, view.ey, view.ez);
                    Vector3 look = Here(view.lx, view.ly, view.lz);
                    player.ServerTeleport(eye - Vector3.up * 1.6f, Heading(look - eye));
                    yield return new WaitForSeconds(2.4f);
                    pilot.DroneShot($"{hour}_{view.name}", eye, look, view.fov, 1000f);
                    yield return null;
                }
            }
            AutoPilot80ALICERCE.SetPhase(0.4f);
            foreach (Vector4 place in new[] { new Vector4(-12f, 9f, 0f, 60f), new Vector4(-15f, 8f, -20f, 40f), new Vector4(0f, 9f, -8f, 200f) })
            {
                Vector3 foot = Here(place.x, place.y, place.z);
                if (Physics.Raycast(foot + Vector3.up * 3f, Vector3.down, out RaycastHit ground, 20f, Layers.groundMask, QueryTriggerInteraction.Ignore)) foot = ground.point + Vector3.up * 0.1f;
                player.ServerTeleport(foot, stand.yaw + place.w);
                yield return new WaitForSeconds(6f);
                player.motor.Face(stand.yaw + place.w, 14f);
                yield return new WaitForSeconds(0.5f);
                GrassField grass = Object.FindAnyObjectByType<GrassField>();
                Say($"grama em {place.x} {place.z}: {(grass != null ? grass.drawnTufts : -1)} tufos");
                yield return Snap($"grama_{place.x}_{place.z}");
            }
            End();
        }

        static string DenCrowd(Vector3 center) => string.Join("|", Game.enemies.active.Where(one => one != null && one.isAlive && (one.transform.position - center).magnitude < 26f).OrderBy(one => one.NetworkObjectId).Select(one => $"{one.NetworkObjectId}:{one.enemyId}"));

        static IEnumerator DenHost()
        {
            for (float until = Time.realtimeSinceStartup + 150f; Other() == null && Time.realtimeSinceStartup < until;) yield return null;
            PlayerAgent guest = Other();
            if (guest == null || !AbismoPlaces.TryStand(den, out AbismoStand stand))
            {
                Check(false, "convidado não entrou ou sem gruta");
                End();
                yield break;
            }
            float side = stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
            Vector3 Here(float x, float y, float z) => stand.World(new Vector3(side * x, y, z));
            guest.vitals.godMode = true;
            yield return Await("c_mundo", 150f);
            Check(heard == Counts(), $"mesmo mundo: anfitrião [{Counts()}], convidado [{heard}]");
            player.ServerTeleport(Here(5f, -8.3f, 0.6f), 0f);
            guest.ServerTeleport(Here(4.4f, -8.3f, -1.2f), 0f);
            yield return new WaitForSeconds(12f);
            Signal("h_bando", Text(stand.position));
            yield return Await("c_bando");
            string mine = DenCrowd(stand.position);
            Check(mine.Length > 0 && heard == mine, $"mesmos inimigos: anfitrião {mine.Split('|').Length}, convidado {(heard ?? string.Empty).Split('|').Length}, iguais={heard == mine}");
            Calm();
            int gate = DoorBy(Here(4.4f, 0.1f, 10.7f));
            guest.ServerTeleport(Here(4.4f, 0.1f, 12.2f), 0f);
            yield return new WaitForSeconds(2f);
            Signal("h_fora", gate.ToString());
            yield return Await("c_fora");
            Check(WorldDoors.instance.states[gate] == WorldDoors.closed, $"convidado por fora não abre: [{heard}]");
            guest.ServerTeleport(Here(4.4f, 0.1f, 9.5f), 0f);
            yield return new WaitForSeconds(2f);
            Signal("h_dentro", gate.ToString());
            yield return Await("c_dentro");
            Check(WorldDoors.instance.states[gate] == WorldDoors.opened && heard != null && heard.EndsWith("1"), $"convidado por dentro abre: aqui {WorldDoors.instance.states[gate]}, convidado [{heard}]");
            LootCrate crate = NearCrate(Here(7.6f, -8.4f, -12.7f), 2.5f);
            guest.ServerTeleport(Here(7.6f, -8.3f, -11.2f), 0f);
            yield return new WaitForSeconds(2f);
            Calm();
            Signal("h_bau", Text(crate.transform.position));
            yield return Await("c_bau");
            Check(crate.opened.Value, $"baú final aberto pelo convidado: {crate.opened.Value}, convidado [{heard}]");
            Signal("h_fim", "fim");
            yield return new WaitForSeconds(2f);
            End();
        }

        static IEnumerator DenGuest()
        {
            yield return new WaitForSeconds(6f);
            Signal("c_mundo", Counts());
            yield return Await("h_bando", 150f);
            if (heard != null) Signal("c_bando", DenCrowd(Point(heard)));
            foreach (string step in new[] { "fora", "dentro" })
            {
                yield return Await("h_" + step);
                if (heard == null) continue;
                int door = int.Parse(heard);
                yield return new WaitForSeconds(1f);
                Aim(Game.pois.DoorAt(door).center);
                yield return new WaitForSeconds(0.5f);
                string prompt = player.interactor.currentPrompt;
                Game.pois.DoorAt(door).Interact(player);
                yield return new WaitForSeconds(1.5f);
                Signal("c_" + step, $"aviso {prompt}, estado {WorldDoors.instance.states[door]}");
            }
            yield return Await("h_bau");
            if (heard != null)
            {
                LootCrate crate = NearCrate(Point(heard), 2f);
                if (crate != null) Aim(crate.transform.position + Vector3.up * 0.3f);
                yield return new WaitForSeconds(0.6f);
                if (crate != null) crate.Interact(player);
                yield return new WaitForSeconds(2f);
                Signal("c_bau", $"caixa={crate != null}, aberta={crate != null && crate.isLooted}");
                Game.ui.CloseAll();
            }
            yield return Await("h_fim", 60f);
            End();
        }
    }
}
