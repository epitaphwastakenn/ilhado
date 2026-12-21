using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5UI
    {
        static bool Shown(string recipe, out CraftingRow found)
        {
            found = null;
            foreach (CraftingRow row in Game.ui.inventory.crafting.visibleRows)
            {
                if (row.recipe.id == recipe) found = row;
            }
            return found != null;
        }

        static IEnumerator RunBoth(AutoPilot pilot, PlayerAgent player)
        {
            InventoryScreen screen = Game.ui.inventory;
            CraftingScreen crafting = screen.crafting;
            player.vitals.godMode = true;
            GameSettings.thirdPerson = false;
            player.inventory.ServerClear();
            DebugCheats.Give(player, "mochila_viagem", 1);
            DebugCheats.Give(player, "pano", 9);
            yield return new WaitForSeconds(0.6f);
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.5f);
            Check(pilot, screen.selectedTab == ScreenTab.Inventory && !crafting.isShown, "Tab abre no inventário, fabricação escondida");
            float clicked = Time.realtimeSinceStartup;
            Press("Fabricação");
            float built = Time.realtimeSinceStartup;
            yield return null;
            pilot.Note($"primeira ida para Fabricação: clique {(built - clicked) * 1000f:0.0} ms, quadro inteiro {(Time.realtimeSinceStartup - clicked) * 1000f:0.0} ms");
            for (int i = 0; i < 2; i++)
            {
                Press("Inventário");
                yield return new WaitForSeconds(0.3f);
                clicked = Time.realtimeSinceStartup;
                Press("Fabricação");
                built = Time.realtimeSinceStartup;
                yield return null;
                pilot.Note($"outra ida para Fabricação: clique {(built - clicked) * 1000f:0.0} ms, quadro inteiro {(Time.realtimeSinceStartup - clicked) * 1000f:0.0} ms");
            }
            crafting.ClearFilters();
            yield return new WaitForSeconds(0.3f);
            Check(pilot, crafting.isShown && Shown("bandagem", out CraftingRow row) && row.craftable == 4, "aba Fabricação: 9 panos dão 4 bandagens");
            pilot.Shot("b1_fabricacao");
            Shown("bandagem", out row);
            UiCoreStyle.Select(row);
            row.OnSelect(null);
            crafting.details.craft.onClick.Invoke();
            yield return new WaitForSeconds(0.4f);
            Check(pilot, Count(player, "bandagem") == 1 && Count(player, "pano") == 7 && row.craftable == 3, $"fabricou na aba: {Count(player, "bandagem")} bandagem, {Count(player, "pano")} panos, ainda dá para {row.craftable}");
            int far = -1;
            for (int i = 0; i < Game.data.crafting.count; i++)
            {
                if (Game.data.crafting.Get(i).id == "picareta") far = i;
            }
            InventoryBridge.Craft(far, 1);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, Notice().StartsWith("Chegue perto"), $"recusa do servidor aparece embaixo do botão: \"{Notice()}\"");
            pilot.Shot("b3_recusa");
            Press("Inventário");
            yield return new WaitForSeconds(0.4f);
            Check(pilot, !crafting.isShown && screen.selectedTab == ScreenTab.Inventory && Item("bandagem", InventoryArea.Page) != null, "voltando, a bandagem está desenhada nos bolsos");
            pilot.Shot("b2_inventario_depois");
            InventoryInput.simulatedCtrl = true;
            Click(Box(Item("pano", InventoryArea.Page)));
            InventoryInput.simulatedCtrl = false;
            yield return new WaitForSeconds(0.5f);
            Press("Fabricação");
            yield return new WaitForSeconds(0.3f);
            Check(pilot, OnGround("pano") == 7 && Shown("bandagem", out row) && row.craftable == 0, "larguei o pano com Ctrl+clique: a fabricação já mostra que falta");
            foreach (string next in new[] { "Grupo", "Mapa" })
            {
                Press(next);
                yield return new WaitForSeconds(0.3f);
                Check(pilot, !screen.isOpen && !crafting.isShown && !Game.ui.hud.notifications.raised, $"aba {next} fecha a fabricação e devolve os avisos ao lugar");
                Press("Fabricação");
                yield return new WaitForSeconds(0.3f);
                Check(pilot, screen.isOpen && crafting.isShown && screen.selectedTab == ScreenTab.Crafting, $"de {next} direto para Fabricação");
            }
            ContainerBase crate = NearestCrate(player);
            if (crate != null)
            {
                Game.ui.CloseAll();
                StandBy(player, crate);
                yield return new WaitForSeconds(0.6f);
                Game.ui.OpenInventory();
                Press("Fabricação");
                yield return null;
                crate.RequestOpenRpc();
                yield return new WaitForSeconds(0.8f);
                Check(pilot, screen.container == crate && screen.selectedTab == ScreenTab.Inventory && !crafting.isShown, "abrir uma caixa com a fabricação aberta vai para o inventário com a caixa");
                Press("Fabricação");
                yield return new WaitForSeconds(0.3f);
                Press("Inventário");
                yield return new WaitForSeconds(0.3f);
                Check(pilot, screen.container == crate && GridOf(InventoryArea.Container) != null, "ida e volta pela fabricação mantém a caixa aberta");
            }
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.3f);
            Check(pilot, !crafting.isShown && !Game.ui.hud.notifications.raised && !Game.ui.hud.notifications.lowered, "fechar esconde tudo e os avisos voltam ao lugar");
            Summary(pilot, "uiBoth");
            pilot.Leave();
        }
    }
}
