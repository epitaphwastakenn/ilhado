using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot89COZINHA
    {
        static readonly string[] kitchen = { "mesa_preparo", "fogao_lenha", "fogao", "batedeira", "moinho_mao", "forno_barro", "fogueira" };

        static AutoPilot pilot;
        static PlayerAgent player;
        static int passed;
        static int failed;

        public static void Register()
        {
            Mode("cozinhaProva", Proof);
            Mode("cozinhaFotos", Pictures);
            Mode("cozinhaTela", Screens);
            AutoPilot.RegisterMode("cozinhaRede", (driver, agent, t) => Begin("cozinhaRede", driver, agent, t, Game.isHost ? HostPart : (System.Func<IEnumerator>)GuestPart));
            AutoPilot.ShareMode("cozinhaRede");
        }

        static void Mode(string flag, System.Func<IEnumerator> play) => AutoPilot.RegisterMode(flag, (driver, agent, t) => Begin(flag, driver, agent, t, play));

        static void Begin(string flag, AutoPilot driver, PlayerAgent agent, float t, System.Func<IEnumerator> play)
        {
            if (t < 1.5f || !driver.Once(flag)) return;
            pilot = driver;
            player = agent;
            pilot.Once("timeout");
            pilot.StartCoroutine(Play(play));
        }

        static IEnumerator Play(System.Func<IEnumerator> play)
        {
            yield return play();
            pilot.Note($"cozinha: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static void Check(bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK " : "FALHA ") + text);
        }

        static int Carried(string id) => player.inventory.model.CountInPages(Game.items.IndexOf(id));

        static Vector3 Ground(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static Vector3 Flat(Vector3 near)
        {
            Vector3 best = near;
            float worst = float.MaxValue;
            for (int x = -8; x <= 8; x++)
            {
                for (int z = -8; z <= 8; z++)
                {
                    Vector3 center = Ground(near + new Vector3(x * 12f, 0f, z * 12f));
                    if (center.y < Game.terrain.WaterLevelAt(center.x, center.z) + 1f) continue;
                    if (Physics.CheckSphere(center + Vector3.up * 9.5f, 9f, Layers.worldMask | Layers.defaultMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                    float step = 0f;
                    for (int k = 0; k < 12; k++) step = Mathf.Max(step, Mathf.Abs(Ground(center + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * (k % 2 == 0 ? 3f : 6f)).y - center.y));
                    if (step >= worst) continue;
                    worst = step;
                    best = center;
                }
            }
            return best;
        }

        static List<CookSpot> Furnish(Vector3 site)
        {
            var saves = new List<StructureSave>();
            int place = 0;
            foreach (string id in kitchen)
            {
                BuildPiece piece = Game.data.buildCatalog.Find(id);
                if (piece == null)
                {
                    pilot.Note("sem a peça " + id);
                    continue;
                }
                float health = piece.prefab.GetComponent<StructurePiece>().maxHealth;
                saves.Add(new StructureSave { pieceId = id, position = Ground(site + new Vector3(place * 2.1f - 6.3f, 0f, 2.2f)), rotation = Quaternion.Euler(0f, 180f, 0f), ownerName = player.displayName, health = health, healthMax = health, scale = Vector3.one });
                place++;
            }
            Game.building.RestoreStructures(saves);
            Physics.SyncTransforms();
            return Object.FindObjectsByType<CookSpot>(FindObjectsSortMode.None).Where(spot => (spot.transform.position - site).magnitude < 12f).ToList();
        }

        static IEnumerator Stand(CookSpot spot)
        {
            player.ServerTeleport(Ground(spot.transform.position + spot.transform.forward * 1.6f) + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(0.35f);
        }

        static IEnumerator Proof()
        {
            player.vitals.godMode = true;
            Vector3 site = Flat(player.transform.position);
            player.ServerTeleport(site + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(1f);
            List<CookSpot> spots = Furnish(site);
            yield return new WaitForSeconds(0.6f);
            Check(spots.Count >= 5, $"cozinha montada com {spots.Count} estações que cozinham");
            CraftingDatabase book = Game.data.crafting;
            var dishes = new HashSet<string>();
            foreach (IGrouping<CraftingStationKind, CraftingRecipe> group in book.recipes.Where(recipe => recipe.seconds > 0f).GroupBy(recipe => recipe.station))
            {
                CookSpot spot = spots.FirstOrDefault(entry => entry.station.kind == group.Key);
                if (spot == null)
                {
                    Check(false, "nenhuma estação para " + group.Key);
                    continue;
                }
                yield return Stand(spot);
                if (!spot.station.CanReach(player, CraftingStation.serverTolerance)) pilot.Note($"{spot.name} fora de alcance: jogador {player.transform.position:0.0} olho {player.eyePosition:0.0} estação {spot.station.workPosition:0.0}");
                foreach (CraftingRecipe recipe in group) yield return Cook(spot, recipe, dishes);
            }
            dishes.Remove(Meals.burntId);
            Check(dishes.Count >= 45, $"{dishes.Count} comidas e bebidas diferentes saíram da cozinha");
            yield return Burn(spots);
            yield return Share(site);
            yield return Effects();
            Money();
            Keep(spots);
        }

        static IEnumerator Cook(CookSpot spot, CraftingRecipe recipe, HashSet<string> dishes)
        {
            player.inventory.ServerClear();
            foreach (Ingredient part in recipe.ingredients) DebugCheats.Give(player, part.item.id, part.amount);
            yield return null;
            player.inventory.RequestCraftRpc((ushort)Game.data.crafting.IndexOf(recipe.id), 1);
            yield return null;
            CookSpot used = CookSpot.Nearest(recipe.station, player);
            CookSpot busy = Object.FindObjectsByType<CookSpot>(FindObjectsSortMode.None).FirstOrDefault(entry => !entry.table.Value[0].isEmpty);
            bool started = busy != null && busy.PhaseOf(0) == CookPhase.Working;
            bool spent = recipe.ingredients.All(part => Carried(part.item.id) == 0);
            if (started) busy.ServerHurry(0, CookSpot.SecondsOf(recipe, 1) + 0.1f);
            yield return null;
            bool ready = started && busy.PhaseOf(0) == CookPhase.Ready;
            if (ready) busy.AskCollect();
            yield return null;
            int got = Carried(recipe.result.id);
            bool looks = recipe.result.mesh != null && recipe.result.icon != null && recipe.result.mesh.vertexCount > 40;
            bool right = started && spent && ready && got == recipe.amount && looks;
            Check(right, $"{recipe.id}: {recipe.result.displayName} x{got}" + (right ? "" : $" (começou {started}, gastou {spent}, pronto {ready}, esperado {recipe.amount}, modelo e ícone {looks}, estação {used != null})"));
            if (right) dishes.Add(recipe.result.id);
        }

        static IEnumerator Burn(List<CookSpot> spots)
        {
            CookSpot oven = spots.FirstOrDefault(entry => entry.station.kind == CraftingStationKind.Oven);
            if (oven == null) yield break;
            yield return Stand(oven);
            player.inventory.ServerClear();
            oven.ServerStart(Game.data.crafting.IndexOf("pizza_queijo"), 1, 400.0);
            yield return null;
            Check(oven.PhaseOf(0) == CookPhase.Burnt, "pizza esquecida queima");
            oven.AskCollect();
            yield return null;
            Check(Carried(Meals.burntId) == 1 && Carried("pizza_queijo") == 0, "e sai como " + Game.items.Find(Meals.burntId).displayName);
        }

        static IEnumerator Share(Vector3 site)
        {
            player.ServerTeleport(site + Vector3.up * 0.1f, 0f);
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.4f);
            foreach (ItemDefinition dish in Game.items.items.Where(item => item != null && item.portions > 1))
            {
                bool meshes = dish.portionMeshes.Length == dish.portions - 1 && dish.portionMeshes.All(mesh => mesh != null && mesh.vertexCount > 20) && dish.portionMeshes[dish.portions - 2].vertexCount < dish.mesh.vertexCount;
                WorldItem plate = WorldItem.ServerServe(Game.items.Create(dish.id, 1), Ground(site + Vector3.forward * 1.2f), 0f);
                yield return null;
                int bites = 0;
                while (plate != null && plate.IsSpawned && bites < 10)
                {
                    player.vitals.food.Value = 20f;
                    bool near = plate.ServerReach(player, plate.stack.Value.item);
                    plate.AskBite();
                    yield return null;
                    bites++;
                    if (!near) pilot.Note($"fora de alcance: jogador {player.transform.position:0.0} olho {player.eyePosition:0.0} prato {plate.transform.position:0.0} tapado {GroundLoot.Blocked(player, plate.transform.position)}");
                    if (player.vitals.food.Value < 20f + dish.food - 1f) break;
                    yield return new WaitForSeconds(0.55f);
                }
                Check(meshes && bites == dish.portions && (plate == null || !plate.IsSpawned), $"{dish.displayName} serve {bites} de {dish.portions} porções e some no fim");
            }
        }

        static IEnumerator Effects()
        {
            player.vitals.godMode = false;
            player.vitals.ServerMeal(MealEffect.Vigor, 5f);
            yield return null;
            float walk = player.stats.Get(StatId.MoveSpeedPercent);
            foreach (MealEffect effect in System.Enum.GetValues(typeof(MealEffect)))
            {
                if (effect == MealEffect.None) continue;
                ItemDefinition dish = Game.items.items.FirstOrDefault(item => item != null && item.mealEffect == effect);
                if (dish == null)
                {
                    Check(false, "nenhum prato dá " + effect);
                    continue;
                }
                player.vitals.ServerConsume(dish);
                yield return null;
                bool real = player.vitals.meal == effect;
                if (effect == MealEffect.Swift) real &= player.stats.Get(StatId.MoveSpeedPercent) > walk + 9f;
                if (effect == MealEffect.Hearty) real &= player.stats.Get(StatId.HungerReductionPercent) >= 50f;
                if (effect == MealEffect.Mending)
                {
                    player.vitals.health.Value = 50f;
                    yield return new WaitForSeconds(4f);
                    real &= player.vitals.health.Value >= 51.5f;
                }
                Check(real, $"{dish.displayName} dá {Meals.NameOf(effect)} por {player.vitals.mealRemaining:0} s");
            }
        }

        static void Money()
        {
            var wrong = new List<string>();
            float best = 0f;
            foreach (CraftingRecipe recipe in Game.data.crafting.recipes.Where(recipe => recipe.seconds > 0f))
            {
                float cost = recipe.ingredients.Sum(part => part.item.price * part.amount);
                float income = recipe.result.price * recipe.amount * 0.4f;
                best = Mathf.Max(best, income / Mathf.Max(1f, cost));
                if (income >= cost * 0.95f) wrong.Add(recipe.id + " " + cost + ">" + income.ToString("0"));
            }
            Check(wrong.Count == 0, $"vender comida não imprime moeda: melhor caso devolve {best * 100f:0}% do preço de loja dos ingredientes {string.Join(", ", wrong)}");
            foreach (string id in new[] { "farinha", "massa", "queijo", "pao_com_carne", "pizza_queijo", "pizza_casa", "assado_domingo", "risoto_trufa", "suco_laranja" }) pilot.Note($"preço {id}: {Game.items.Find(id).price}, vende por {Game.items.Find(id).price * 0.4f:0}");
        }

        static void Keep(List<CookSpot> spots)
        {
            CookSpot oven = spots.FirstOrDefault(entry => entry.station.kind == CraftingStationKind.Oven);
            if (oven == null) return;
            oven.ServerStart(Game.data.crafting.IndexOf("pizza_carne"), 1, 5.0);
            var record = new StructureSave();
            oven.ServerCapture(record);
            StructureSave read = JsonUtility.FromJson<StructureSave>(JsonUtility.ToJson(record));
            oven.ServerEmpty(0);
            oven.ServerRestore(read);
            Check(read.cooking.Count == 1 && oven.ResultOf(0) != null && oven.ResultOf(0).id == "pizza_carne" && oven.PhaseOf(0) == CookPhase.Working, "pizza no forno volta com o mundo salvo");
            StructureSave old = JsonUtility.FromJson<StructureSave>("{\"pieceId\":\"fogao\"}");
            Check(old.cooking == null || old.cooking.Count == 0, "mundo antigo carrega sem comida no fogo");
            WorldItem.ServerServe(new ItemStack(Game.items.IndexOf("pizza_queijo"), 1, 2), player.transform.position + Vector3.right, 0f);
            var save = new WorldSave();
            WorldItem.CaptureServed(save);
            Check(save.served.Any(entry => entry.id == "pizza_queijo" && entry.eaten == 2), "prato na mesa vai para o salvamento com as fatias que faltam");
        }

        static IEnumerator HostPart()
        {
            Vector3 site = Flat(player.transform.position);
            player.ServerTeleport(site + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(1f);
            List<CookSpot> spots = Furnish(site);
            CookSpot stove = spots.First(entry => entry.station.kind == CraftingStationKind.Campfire && entry.slots > 1);
            WorldItem pizza = WorldItem.ServerServe(Game.items.Create("pizza_queijo", 1), Ground(stove.transform.position + stove.transform.forward * 2.4f + Vector3.right), 0f);
            stove.ServerStart(Game.data.crafting.IndexOf("moqueca"), 1);
            PlayerAgent guest = null;
            for (float wait = 0f; guest == null && wait < 60f; wait += 0.5f)
            {
                guest = Game.players.FirstOrDefault(agent => agent != null && agent != player && agent.isAlive);
                yield return new WaitForSeconds(0.5f);
            }
            if (guest == null)
            {
                Check(false, "convidado não chegou");
                yield break;
            }
            yield return new WaitForSeconds(3f);
            guest.inventory.ServerClear();
            DebugCheats.Give(guest, "ovo", 2);
            DebugCheats.Give(guest, "queijo", 1);
            guest.ServerTeleport(Ground(stove.transform.position + stove.transform.forward * 1.7f) + Vector3.up * 0.1f, 0f);
            for (float wait = 0f; stove.table.Value[1].isEmpty && wait < 25f; wait += 0.1f) yield return new WaitForSeconds(0.1f);
            Check(!stove.table.Value[1].isEmpty && stove.ResultOf(1).id == "omelete", "convidado pôs a omelete no fogão do anfitrião");
            yield return new WaitForSeconds(2f);
            stove.ServerEmpty(0);
            stove.ServerHurry(1, 30f);
            for (float wait = 0f; pizza != null && pizza.stack.Value.data < 1 && wait < 25f; wait += 0.1f) yield return new WaitForSeconds(0.1f);
            Check(pizza != null && pizza.stack.Value.data >= 1, "convidado comeu uma fatia da pizza da mesa");
            yield return new WaitForSeconds(6f);
        }

        static IEnumerator GuestPart()
        {
            CookSpot stove = null;
            for (float wait = 0f; stove == null && wait < 50f; wait += 0.5f)
            {
                stove = CookSpot.Nearest(CraftingStationKind.Campfire, player);
                if (stove != null && Carried("ovo") < 2) stove = null;
                yield return new WaitForSeconds(0.5f);
            }
            if (stove == null)
            {
                Check(false, "fogão não alcançado");
                yield break;
            }
            Check(stove.ResultOf(0) != null && stove.ResultOf(0).id == "moqueca", "quem entra depois vê a moqueca no fogo");
            player.inventory.RequestCraftRpc((ushort)Game.data.crafting.IndexOf("omelete"), 1);
            for (float wait = 0f; stove.table.Value[1].isEmpty && wait < 5f; wait += 0.1f) yield return new WaitForSeconds(0.1f);
            Check(stove.PhaseOf(1) == CookPhase.Working, "convidado vê a omelete cozinhando");
            for (float wait = 0f; stove.PhaseOf(1) != CookPhase.Ready && wait < 12f; wait += 0.1f) yield return new WaitForSeconds(0.1f);
            stove.AskCollect();
            yield return new WaitForSeconds(1f);
            Check(Carried("omelete") == 1, "convidado pegou a omelete pronta");
            WorldItem pizza = WorldItem.all.FirstOrDefault(item => item.served.Value);
            Check(pizza != null, "convidado vê a pizza servida");
            if (pizza == null) yield break;
            pizza.AskBite();
            yield return new WaitForSeconds(1f);
            Check(pizza.stack.Value.data == 1 && player.vitals.meal == MealEffect.Vigor, "fatia comida pelo convidado, com o efeito nele");
        }

        static IEnumerator Pictures()
        {
            Vector3 site = Flat(player.transform.position);
            player.ServerTeleport(site + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(1f);
            List<CookSpot> spots = Furnish(site);
            yield return new WaitForSeconds(0.6f);
            player.ServerTeleport(Ground(site + Vector3.back * 9f) + Vector3.up * 0.2f, 180f);
            string[] shown = { "pizza_casa", "pao", "moqueca", "ovo_frito", "hamburguer", "panqueca", "massa", "farinha", "manteiga" };
            foreach (CookSpot spot in spots)
            {
                foreach (CraftingRecipe recipe in Game.data.crafting.recipes.Where(entry => entry.seconds > 0f && entry.station == spot.station.kind && shown.Contains(entry.id)))
                {
                    int slot = spot.FreeSlot();
                    if (slot < 0) break;
                    spot.ServerStart(Game.data.crafting.IndexOf(recipe.id), 1, CookSpot.SecondsOf(recipe, 1) * 0.55f);
                }
            }
            yield return new WaitForSeconds(2f);
            pilot.DroneShot("cozinha_geral", site + new Vector3(0f, 3f, -5.5f), site + new Vector3(0f, 0.7f, 2f), 62f, 600f);
            yield return new WaitForSeconds(0.4f);
            for (int round = 0; round < 2; round++)
            {
                foreach (CookSpot spot in spots)
                {
                    Vector3 front = spot.transform.forward * 1.5f + spot.transform.right * 0.5f;
                    pilot.DroneShot((round == 0 ? "fogo_" : "pronto_") + spot.name.Replace("(Clone)", ""), spot.transform.position + front + Vector3.up * 1.5f, spot.transform.position + Vector3.up * 0.65f, 50f, 600f);
                    yield return new WaitForSeconds(0.4f);
                }
                if (round > 0) break;
                foreach (CookSpot spot in spots) for (int i = 0; i < spot.slots; i++) spot.ServerHurry(i, 20f);
                yield return new WaitForSeconds(2.5f);
            }
            foreach (CookSpot spot in spots) for (int i = 0; i < spot.slots; i++) spot.ServerHurry(i, 48f);
            yield return new WaitForSeconds(2.5f);
            CookSpot oven = spots.LastOrDefault(entry => entry.station.kind == CraftingStationKind.Oven);
            if (oven != null) pilot.DroneShot("queimando_forno", oven.transform.position + oven.transform.forward * 1.7f + Vector3.up * 1.2f, oven.transform.position + Vector3.up * 0.6f, 50f, 600f);
            yield return new WaitForSeconds(0.4f);
            string[] menu = Game.data.crafting.recipes.Where(recipe => recipe.seconds > 0f).Select(recipe => recipe.result.id).Concat(new[] { Meals.burntId }).Distinct().ToArray();
            Vector3 row = Ground(site + Vector3.back * 4f);
            for (int i = 0; i < menu.Length; i++) WorldItem.ServerServe(Game.items.Create(menu[i], 1), Ground(row + new Vector3((i % 12 - 5.5f) * 0.46f, 0f, -(i / 12) * 0.46f)) + Vector3.up * 0.02f, 0f);
            yield return new WaitForSeconds(1.2f);
            for (int part = 0; part < 3; part++)
            {
                Vector3 middle = row + new Vector3((part - 1) * 1.9f, 0f, -1.15f);
                pilot.DroneShot("mesa_" + part, middle + new Vector3(0f, 2f, -2f), middle, 48f, 600f);
                yield return new WaitForSeconds(0.4f);
            }
            player.ServerTeleport(site + Vector3.up * 0.2f, 0f);
            foreach (string id in new[] { "pizza_casa", "pao_com_carne", "sorvete", "cafe_quente", "churrasco" })
            {
                player.inventory.ServerClear();
                DebugCheats.Give(player, id, 1);
                player.inventory.RequestBindHotbarRpc(3, Game.items.IndexOf(id));
                player.inventory.RequestSelectRpc(3);
                if (id == "sorvete") player.vitals.ServerConsume(Game.items.Find(id));
                yield return new WaitForSeconds(1.2f);
                pilot.Shot("mao_" + id);
                yield return new WaitForSeconds(0.3f);
            }
        }

        static IEnumerator Screens()
        {
            Vector3 site = Flat(player.transform.position);
            player.ServerTeleport(site + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(1f);
            List<CookSpot> spots = Furnish(site);
            player.inventory.ServerClear();
            foreach ((string id, int amount) in new[] { ("massa", 2), ("molho_tomate", 2), ("queijo", 2), ("carne_crua", 2), ("cogumelo", 3), ("tomate", 2), ("pimenta", 1) }) DebugCheats.Give(player, id, amount);
            yield return new WaitForSeconds(0.6f);
            CookSpot oven = spots.First(entry => entry.station.kind == CraftingStationKind.Oven);
            yield return Stand(oven);
            yield return new WaitForSeconds(1.5f);
            pilot.Shot("descoberta");
            Game.ui.OpenCrafting(oven.station);
            yield return new WaitForSeconds(1f);
            pilot.Shot("livro_forno");
            yield return new WaitForSeconds(0.4f);
            Game.ui.inventory.crafting.PickCategory((int)CraftingCategory.Food);
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("livro_comida");
            yield return new WaitForSeconds(0.4f);
        }
    }
}
