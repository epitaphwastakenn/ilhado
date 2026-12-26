using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot76SUPER
    {
        public static void Register()
        {
            AutoPilot.RegisterMode("super76", (pilot, player, t) => { if (t > 2f && pilot.Once("super76")) pilot.StartCoroutine(Solo(pilot, player)); });
            AutoPilot.RegisterMode("super76Rede", (pilot, player, t) => { if (t > 2f && pilot.Once("super76Rede")) pilot.StartCoroutine(Game.isHost ? NetHost(pilot, player) : NetGuest(pilot, player)); });
            AutoPilot.ShareMode("super76Rede");
        }

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static string SuperId => "super_reliquia_" + Game.world.map.id;

        static int Count(PlayerAgent player, string id) => player.inventory.ServerCount(Game.items.IndexOf(id));

        static CraftingStation Bench(PlayerAgent player)
        {
            var host = new GameObject("BancadaDeTeste");
            host.transform.position = player.transform.position + new Vector3(1.2f, 0f, 0.4f);
            return host.AddComponent<CraftingStation>();
        }

        static void CompareStats(AutoPilot pilot, PlayerAgent player, ItemDefinition item, string when)
        {
            var wrong = item.effects.Where(effect => Mathf.Abs(player.stats.Get(effect.stat) - effect.value) > 0.01f).Select(effect => effect.stat + "=" + player.stats.Get(effect.stat)).ToArray();
            Check(pilot, wrong.Length == 0, $"{when}: {item.effects.Length} efeitos de {item.displayName} nas estatísticas, vida máxima {player.vitals.maxHealth} {string.Join(" ", wrong)}");
        }

        static IEnumerator Solo(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            PlayerInventory inventory = player.inventory;
            CraftingDatabase crafting = Game.data.crafting;
            ItemDefinition super = Game.items.Find(SuperId);
            int recipeIndex = crafting.IndexOf(SuperId);
            Check(pilot, super != null && recipeIndex >= 0 && super.icon != null && super.mesh != null && super.isSuperRelic, "item, receita, malha e ícone de " + SuperId);
            if (super == null || recipeIndex < 0)
            {
                pilot.Leave();
                yield break;
            }
            string[] pieces = crafting.Get(recipeIndex).ingredients.Select(ingredient => ingredient.item.id).ToArray();
            Check(pilot, pieces.OrderBy(id => id).SequenceEqual(Game.world.map.bosses.Select(boss => "reliquia_" + boss).OrderBy(id => id)), "pede exatamente as relíquias dos chefes do mapa: " + string.Join(", ", pieces));
            Check(pilot, Game.data.shops.All(shop => !shop.Sells(super) && !shop.Buys(super)), "nenhum comerciante vende nem compra a super");
            BagOrder(pilot);
            inventory.ServerClear();
            DebugCheats.Give(player, "mochila_viagem", 1);
            yield return new WaitForSeconds(0.3f);
            for (int i = 1; i < pieces.Length; i++) DebugCheats.Give(player, pieces[i], 1);
            CraftingStation bench = Bench(player);
            yield return new WaitForSeconds(0.5f);
            Check(pilot, !inventory.model.equipment[(int)EquipSlot.Relic].isEmpty || Count(player, pieces[1]) == 1, "relíquias na mochila");
            inventory.RequestCraftRpc((ushort)recipeIndex, 1);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, Count(player, SuperId) == 0 && pieces.Skip(1).All(id => Count(player, id) == 1), "faltando uma o anfitrião recusa e não gasta nada");
            Game.ui.OpenCrafting(bench);
            yield return new WaitForSeconds(0.4f);
            Game.ui.inventory.crafting.Reveal(recipeIndex);
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("a_guia_faltando");
            Check(pilot, Game.ui.inventory.crafting.selectedRow != null && Game.ui.inventory.crafting.selectedRow.resultItem == Game.items.IndexOf(SuperId) && Game.ui.inventory.crafting.visibleRows.Count(row => row.category == CraftingCategory.Relics) == 1, "guia mostra só a super deste mapa: " + Game.ui.inventory.crafting.selectedRow.MissingText(1));
            DebugCheats.Give(player, pieces[0], 1);
            yield return new WaitForSeconds(0.5f);
            ItemStack worn = inventory.model.equipment[(int)EquipSlot.Relic];
            if (worn.isEmpty) inventory.model.ToggleEquip(FindOf(inventory.model, Game.items.IndexOf(pieces[0])));
            yield return new WaitForSeconds(0.4f);
            worn = inventory.model.equipment[(int)EquipSlot.Relic];
            Game.ui.inventory.crafting.Reveal(recipeIndex);
            yield return new WaitForSeconds(0.5f);
            pilot.Shot("b_guia_pronta");
            Check(pilot, !worn.isEmpty && Game.ui.inventory.crafting.selectedRow.craftable == 1, "com " + ItemText.NameOf(worn.item) + " equipada o guia dá como pronta");
            bench.gameObject.SetActive(false);
            inventory.RequestCraftRpc((ushort)recipeIndex, 1);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, Count(player, SuperId) == 0, "longe da bancada o anfitrião recusa");
            bench.gameObject.SetActive(true);
            inventory.RequestCraftRpc((ushort)recipeIndex, 5);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, Count(player, SuperId) == 1 && pieces.All(id => Count(player, id) == 0), "fabricou uma e gastou todas as relíquias, inclusive a equipada");
            if (inventory.model.equipment[(int)EquipSlot.Relic].isEmpty) inventory.model.ToggleEquip(FindOf(inventory.model, Game.items.IndexOf(SuperId)));
            yield return new WaitForSeconds(0.6f);
            Check(pilot, inventory.visuals.Value.relic == Game.items.IndexOf(SuperId), "super equipada e visível para os outros");
            CompareStats(pilot, player, super, "equipada");
            Check(pilot, BareHead(player, out string crown), "nada desenhado sobre a cabeça com a super: " + crown);
            Game.ui.ShowTab(ScreenTab.Inventory);
            yield return new WaitForSeconds(1f);
            pilot.Shot("c_mochila");
            Game.ui.inventory.Close();
            yield return new WaitForSeconds(0.5f);
            pilot.Note("texto: " + InventoryText.Stats(super).Replace("\n", " | "));
            yield return Pictures(pilot, player, bench);
            InventorySave saved = JsonUtility.FromJson<InventorySave>(JsonUtility.ToJson(inventory.ServerCapture()));
            Game.save.CapturePlayer(player);
            inventory.ServerClear();
            yield return new WaitForSeconds(0.4f);
            Check(pilot, !player.stats.Has(super.effects[0].stat) && player.avatar.model.parts.All(part => part.group != CharacterPartGroup.Relic || part.renderer == null || !part.renderer.enabled), "sem a super os efeitos somem");
            inventory.ServerRestore(saved);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, saved.items.Any(entry => entry.id == SuperId) && inventory.model.equipment[(int)EquipSlot.Relic].item == Game.items.IndexOf(SuperId), "salvou por id e voltou equipada");
            CompareStats(pilot, player, super, "depois de carregar");
            player.vitals.godMode = false;
            Vector3 fell = player.transform.position;
            player.vitals.ServerKill(new DamageInfo(99999f, fell, Vector3.down, DamageSource.Debug));
            yield return new WaitForSeconds(2.5f);
            DeathBag bag = Object.FindObjectsByType<DeathBag>().FirstOrDefault(found => found.BelongsTo(player));
            Check(pilot, bag != null && bag.EnsureGrid().Count(Game.items.IndexOf(SuperId)) == 1 && Count(player, SuperId) == 0, "ao morrer a super cai na sacola de quem morreu");
            Object.Destroy(bench.gameObject);
            pilot.Note("fim super76");
            pilot.Leave();
        }

        static bool BareHead(PlayerAgent player, out string detail)
        {
            CharacterModel model = player.avatar.model;
            int drawn = model.parts.Count(part => part.group == CharacterPartGroup.Relic && part.renderer != null && part.renderer.enabled);
            int floating = model.GetComponentsInChildren<Transform>(true).Count(part => part.name.StartsWith("SuperReliquia") || part.name == "RelicOrb");
            float name = player.avatar.nameAnchor != null ? player.avatar.nameAnchor.localPosition.y : 0f;
            detail = $"{drawn} peças de relíquia à vista, {floating} no modelo, nome a {name:0.00} m (normal {player.avatar.nameHeight:0.00})";
            return drawn == 0 && floating == 0 && name <= player.avatar.nameHeight + 0.02f;
        }

        static ItemLocation FindOf(InventoryModel model, ushort item)
        {
            for (int page = 0; page < model.pages.Length; page++)
            {
                foreach (GridItem found in model.pages[page].items) if (found.stack.item == item) return ItemLocation.AtPage((InventoryPage)page, found.x, found.y);
            }
            return ItemLocation.none;
        }

        static void BagOrder(AutoPilot pilot)
        {
            string[] bosses = Game.world.map.bosses;
            int worst = 0;
            bool whole = true;
            var bag = new List<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                string last = null;
                var seen = bosses.ToDictionary(id => id, id => -1);
                int turn = 0;
                for (int round = 0; round < 6; round++)
                {
                    BossBag.Fill(bag, bosses, seed, round, last);
                    whole &= bag.Distinct().Count() == bosses.Length;
                    foreach (string id in bag)
                    {
                        worst = Mathf.Max(worst, turn - seen[id]);
                        seen[id] = turn++;
                        last = id;
                    }
                }
            }
            Check(pilot, whole, $"sorteio de chefes: cada volta de {bosses.Length} traz todos, no pior caso o mesmo chefe demora {worst} aparições");
        }

        static IEnumerator Pictures(AutoPilot pilot, PlayerAgent player, CraftingStation bench)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) yield break;
            if (!player.cameraRig.isThirdPerson) player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("d_terceira_pessoa");
            Vector3 feet = player.transform.position;
            Vector3 ahead = player.transform.forward;
            Vector3 side = player.transform.right;
            pilot.DroneShot("e_perto", feet + ahead * 3.2f + side * 1.2f + Vector3.up * 2f, feet + Vector3.up * 1.85f, 48f, 600f);
            yield return new WaitForSeconds(1.5f);
            pilot.DroneShot("f_cabeca", feet + ahead * 1.9f + side * 0.6f + Vector3.up * 2.6f, feet + Vector3.up * 2.5f, 48f, 600f);
            pilot.DroneShot("g_longe", feet + ahead * 45f + Vector3.up * 3f, feet + Vector3.up * 2f, 30f, 600f);
            WorldItem.ServerSpawn(Game.items.Create(SuperId, 1), feet + ahead * 1.4f + Vector3.up * 0.6f);
            yield return new WaitForSeconds(1.2f);
            pilot.DroneShot("h_no_chao", feet + ahead * 3.2f + Vector3.up * 1.1f, feet + ahead * 1.4f + Vector3.up * 0.2f, 40f, 600f);
            float hours = Game.world.hours;
            pilot.Note($"hora {hours:0.0}");
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.4f);
        }

        static PlayerAgent Other(PlayerAgent player) => Game.players.FirstOrDefault(found => found != null && found != player && found.IsSpawned);

        static IEnumerator NetHost(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            DebugCheats.Give(player, SuperId, 1);
            yield return new WaitForSeconds(0.5f);
            if (player.inventory.model.equipment[(int)EquipSlot.Relic].isEmpty) player.inventory.model.ToggleEquip(FindOf(player.inventory.model, Game.items.IndexOf(SuperId)));
            float limit = Time.time + 70f;
            while (Other(player) == null && Time.time < limit) yield return null;
            PlayerAgent guest = Other(player);
            if (guest == null)
            {
                Check(pilot, false, "visitante não entrou");
                yield break;
            }
            yield return new WaitForSeconds(4f);
            guest.vitals.godMode = true;
            guest.inventory.ServerClear();
            guest.inventory.ServerAdd(Game.items.Create("mochila_viagem", 1));
            Ingredient[] ingredients = Game.data.crafting.Get(Game.data.crafting.IndexOf(SuperId)).ingredients;
            foreach (Ingredient ingredient in ingredients) guest.inventory.ServerAddOrDrop(Game.items.Create(ingredient.item.id, 1));
            CraftingStation bench = Bench(guest);
            limit = Time.time + 70f;
            while (Count(guest, SuperId) == 0 && Time.time < limit)
            {
                bench.transform.position = guest.transform.position + new Vector3(1.2f, 0f, 0.4f);
                yield return null;
            }
            Check(pilot, Count(guest, SuperId) == 1 && ingredients.All(ingredient => Count(guest, ingredient.item.id) == 0), "visitante fabricou na bancada, validado aqui");
            limit = Time.time + 10f;
            while (guest.inventory.visuals.Value.relic != Game.items.IndexOf(SuperId) && Time.time < limit) yield return null;
            yield return new WaitForSeconds(0.6f);
            Check(pilot, BareHead(guest, out string crown), "anfitrião não vê nada sobre a cabeça do visitante: " + crown);
            CompareStats(pilot, guest, Game.items.Find(SuperId), "visitante no anfitrião");
            yield return new WaitForSeconds(6f);
            pilot.Leave();
        }

        static IEnumerator NetGuest(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 40f;
            while ((Other(player) == null || Other(player).inventory.visuals.Value.relic != Game.items.IndexOf(SuperId)) && Time.time < limit) yield return null;
            yield return new WaitForSeconds(1f);
            string crown = "sem anfitrião";
            Check(pilot, Other(player) != null && Other(player).inventory.visuals.Value.relic == Game.items.IndexOf(SuperId) && BareHead(Other(player), out crown), "visitante recebe a super do anfitrião e não vê nada sobre a cabeça dele: " + crown);
            CraftingRecipe recipe = Game.data.crafting.Get(Game.data.crafting.IndexOf(SuperId));
            while (recipe.MaxCraftable(player.inventory.model, Game.items) < 1 && Time.time < limit) yield return null;
            Check(pilot, recipe.MaxCraftable(player.inventory.model, Game.items) == 1, "visitante recebeu todas as relíquias e a receita conta a equipada");
            player.inventory.RequestCraftRpc((ushort)Game.data.crafting.IndexOf(SuperId), 1);
            yield return new WaitForSeconds(1.5f);
            ItemLocation at = FindOf(player.inventory.model, Game.items.IndexOf(SuperId));
            if (!at.isNone) player.inventory.RequestUseRpc(at);
            yield return new WaitForSeconds(1.5f);
            CompareStats(pilot, player, Game.items.Find(SuperId), "no próprio visitante");
        }
    }
}
