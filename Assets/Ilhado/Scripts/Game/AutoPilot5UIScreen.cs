using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ilhado
{
    public static partial class AutoPilot5UI
    {
        static IEnumerator RunScreen(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            GameSettings.thirdPerson = false;
            Dress(player);
            Scatter(player, "mochila_pequena", "escopeta_pump", "bandagem", "camiseta", "pedra", "chapeu_cowboy");
            yield return new WaitForSeconds(0.8f);
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("ui01_inventario");
            GridView ground = GridOf(InventoryArea.Ground);
            Check(pilot, ground != null && ground.data.itemCount >= 6, $"por perto mostra {(ground != null ? ground.data.itemCount : 0)} itens do chão");
            yield return Clicks(pilot, player);
            yield return Drags(pilot, player);
            yield return Swaps(pilot, player);
            yield return Tabs(pilot);
            yield return Chest(pilot, player);
            Summary(pilot, "uiScreen");
            pilot.Leave();
        }

        static IEnumerator Clicks(AutoPilot pilot, PlayerAgent player)
        {
            InventoryInput.simulatedCtrl = true;
            bool clicked = Click(Box(Item("picareta", InventoryArea.Page)));
            InventoryInput.simulatedCtrl = false;
            yield return new WaitForSeconds(0.5f);
            Check(pilot, clicked && Count(player, "picareta") == 0 && OnGround("picareta") == 1 && Item("picareta", InventoryArea.Ground) != null, "Ctrl+clique largou a picareta e ela apareceu em Por perto");
            int bandages = Count(player, "bandagem");
            InventoryInput.simulatedShift = true;
            clicked = Click(Box(Item("bandagem", InventoryArea.Ground)));
            InventoryInput.simulatedShift = false;
            yield return new WaitForSeconds(0.4f);
            Check(pilot, clicked && Count(player, "bandagem") == bandages + 1 && OnGround("bandagem") == 0, "Shift+clique pegou a bandagem do chão");
            Click(Box(Item("pedra", InventoryArea.Ground)), PointerEventData.InputButton.Left, 2);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, Count(player, "pedra") == 1 && OnGround("pedra") == 0, "duplo clique pegou a pedra do chão");
        }

        static IEnumerator Drags(AutoPilot pilot, PlayerAgent player)
        {
            GridView bag = GridOf(InventoryArea.Page, InventoryPage.Backpack);
            GridView ground = GridOf(InventoryArea.Ground);
            Vector2Int free = FreeCell(bag);
            ItemView pick = Item("picareta", InventoryArea.Ground);
            Vector2Int size = InventoryRules.Footprint(pick.stack, pick.rotated);
            bag.data.TryFindSpot(size.x, size.y, out int x, out int y, out bool turned);
            yield return Drag(pick, CellPoint(bag, x + size.x * 0.5f, y + size.y * 0.5f), pilot, "ui02_arrastando_do_chao");
            bool found = player.inventory.model.TryFind(Id("picareta"), out ItemLocation spot, out ItemStack stack);
            Check(pilot, found && OnGround("picareta") == 0 && spot.page == (byte)InventoryPage.Backpack && spot.x == x && spot.y == y, $"arrastar do chão para a casa ({x},{y}): ficou em {spot}");

            int grenades = Count(player, "granada");
            yield return Drag(Item("granada", InventoryArea.Page), CellPoint(ground, 8.5f, 3.5f), pilot, null);
            yield return new WaitForSeconds(0.3f);
            ItemView grenade = Item("granada", InventoryArea.Ground);
            Check(pilot, OnGround("granada") == grenades && grenade != null && grenade.location.x == 8 && grenade.location.y == 3, "arrastar para Por perto largou as granadas na casa escolhida" + (grenade != null ? $" ({grenade.location.x},{grenade.location.y})" : ""));
            yield return Drag(grenade, CellPoint(ground, 6.5f, 4.5f), pilot, null);
            grenade = Item("granada", InventoryArea.Ground);
            Check(pilot, grenade != null && grenade.location.x == 6 && grenade.location.y == 4 && OnGround("granada") == grenades, "arrumar dentro de Por perto muda só a posição na tela");

            int wood = Count(player, "madeira");
            int stacks = StacksOf(player, "madeira");
            free = FreeCell(bag);
            InventoryInput.simulatedAlt = true;
            yield return Drag(Item("madeira", InventoryArea.Page), CellPoint(bag, free.x + 0.5f, free.y + 0.5f), pilot, null);
            InventoryInput.simulatedAlt = false;
            Check(pilot, Count(player, "madeira") == wood && StacksOf(player, "madeira") == stacks + 1, $"Alt+arrastar dividiu a madeira: {stacks} para {StacksOf(player, "madeira")} pilhas");
        }

        static IEnumerator Swaps(AutoPilot pilot, PlayerAgent player)
        {
            InventoryModel model = player.inventory.model;
            foreach (string id in new[] { "sniper_50", "escopeta_dupla", "machado", "agua", "bandagem", "jaqueta" }) model.Page(InventoryPage.Backpack).PlaceAnywhere(Stack(id, 1));
            model.Page(InventoryPage.Vest).PlaceAnywhere(Stack("picareta", 1));
            yield return new WaitForSeconds(0.3f);
            tally.Clear();
            CountWorld(1);
            int inside = model.Page(InventoryPage.Backpack).count;
            yield return Drag(Item("mochila_pequena", InventoryArea.Ground), ScreenPoint(SlotOf(EquipSlot.Backpack).rectTransform), pilot, "ui03_trocando_mochila");
            string notice = Notice();
            yield return new WaitForSeconds(0.2f);
            pilot.Shot("ui04_mochila_trocada");
            CountWorld(-1);
            Check(pilot, Balanced() && model.Equipped(EquipSlot.Backpack).item == Id("mochila_pequena") && model.Page(InventoryPage.Backpack).width == 5, $"mochila com {inside} pilhas trocada pela pequena arrastando do chão: ficaram {model.Page(InventoryPage.Backpack).count} | \"{notice}\"");
            Click(Box(Item("mochila_viagem", InventoryArea.Ground)), PointerEventData.InputButton.Right);
            yield return null;
            pilot.Shot("ui05_menu_no_chao");
            Press("Equipar");
            yield return new WaitForSeconds(0.4f);
            Check(pilot, model.Equipped(EquipSlot.Backpack).item == Id("mochila_viagem") && model.Page(InventoryPage.Backpack).Count(Id("mochila_pequena")) == 1, "menu Equipar no chão voltou a mochila grande, com a pequena dentro");
            Click(Box(SlotOf(EquipSlot.Shirt).view), PointerEventData.InputButton.Left, 2);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, model.Equipped(EquipSlot.Shirt).isEmpty, $"duplo clique tirou a jaqueta com itens nos bolsos | \"{Notice()}\"");
            Hover(Item("fuzil_ak", InventoryArea.Equipment));
            yield return null;
            pilot.Shot("ui06_dica_da_arma");
        }

        static IEnumerator Tabs(AutoPilot pilot)
        {
            Check(pilot, Press("Fabricação") && Game.ui.inventory.selectedTab == ScreenTab.Crafting, "aba Fabricação");
            yield return new WaitForSeconds(0.3f);
            pilot.Shot("ui10_fabricacao");
            Check(pilot, Press("Grupo") && Game.ui.group.isOpen && !Game.ui.inventory.isOpen, "aba Grupo");
            yield return new WaitForSeconds(0.3f);
            pilot.Shot("ui11_grupo");
            Check(pilot, Press("Mapa") && Game.ui.map.isOpen && !Game.ui.group.isOpen, "aba Mapa");
            yield return new WaitForSeconds(0.5f);
            pilot.Shot("ui12_mapa");
            Check(pilot, Press("Inventário") && Game.ui.inventory.isOpen && Game.ui.inventory.selectedTab == ScreenTab.Inventory && !Game.ui.map.isOpen, "volta para a aba Inventário");
            yield return new WaitForSeconds(0.3f);
            GameInput.SimulatePress(GameButton.Inventory);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, !Game.ui.anyScreenOpen, "tecla do inventário fecha");
            GameInput.SimulatePress(GameButton.Map);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, Game.ui.map.isOpen, "tecla do mapa abre o mapa");
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.2f);
        }

        static IEnumerator Chest(AutoPilot pilot, PlayerAgent player)
        {
            ContainerBase crate = NearestCrate(player);
            if (crate == null)
            {
                pilot.Note("nenhuma caixa neste mapa");
                yield break;
            }
            StandBy(player, crate);
            yield return new WaitForSeconds(0.6f);
            crate.ServerClear();
            crate.ServerAdd(Stack("fuzil_ak", 1, 30));
            crate.ServerAdd(Stack("bandagem", 4));
            crate.ServerAdd(Stack("mochila_pequena", 1));
            crate.ServerAdd(Stack("metal", 7));
            Scatter(player, "agua", "corda");
            crate.RequestOpenRpc();
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("ui20_caixa_e_chao");
            bool opened = Game.ui.inventory.isOpen && Game.ui.inventory.container == crate && GridOf(InventoryArea.Ground) != null;
            Check(pilot, opened, "caixa aberta em cima de Por perto");
            if (!opened) yield break;
            tally.Clear();
            CountWorld(1);
            CountGrid(crate.EnsureGrid(), 1);
            InventoryInput.simulatedCtrl = true;
            Click(Box(Item("metal", InventoryArea.Container)));
            InventoryInput.simulatedCtrl = false;
            yield return new WaitForSeconds(0.5f);
            Check(pilot, OnGround("metal") == 7, "Ctrl+clique num item da caixa larga no chão");
            crate.EnsureGrid().TryFindSpot(1, 1, out int x, out int y, out bool rotated);
            yield return Drag(Item("metal", InventoryArea.Ground), CellPoint(GridOf(InventoryArea.Container), x + 0.5f, y + 0.5f), pilot, null);
            Check(pilot, crate.EnsureGrid().Count(Id("metal")) == 7 && OnGround("metal") == 0, "arrastar do chão para a caixa guarda direto");
            yield return Drag(Item("mochila_pequena", InventoryArea.Container), ScreenPoint(SlotOf(EquipSlot.Backpack).rectTransform), pilot, null);
            Check(pilot, player.inventory.model.Equipped(EquipSlot.Backpack).item == Id("mochila_pequena"), $"mochila trocada pela da caixa | \"{Notice()}\"");
            Press("Pegar tudo");
            yield return new WaitForSeconds(0.5f);
            pilot.Shot("ui21_depois_de_pegar_tudo");
            CountWorld(-1);
            CountGrid(crate.EnsureGrid(), -1);
            Check(pilot, Balanced(), $"caixa, chão e inventário: contagem fechou, sobraram {crate.EnsureGrid().count} pilhas na caixa");
            Game.ui.CloseAll();
        }

        static IEnumerator RunLook(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            GameSettings.thirdPerson = false;
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.4f);
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("v1_pelado");
            Game.ui.CloseAll();
            Dress(player);
            Scatter(player, "mochila_pequena", "escopeta_pump", "bandagem", "camiseta", "pedra", "chapeu_cowboy", "sniper_50", "agua");
            yield return new WaitForSeconds(0.8f);
            float closedStart = Time.realtimeSinceStartup;
            int closedFrames = Time.frameCount;
            yield return new WaitForSeconds(3f);
            pilot.Note($"quadros com o inventário fechado: {(Time.frameCount - closedFrames) / (Time.realtimeSinceStartup - closedStart):0} por segundo");
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("v2_vestido");
            float start = Time.realtimeSinceStartup;
            int frames = Time.frameCount;
            yield return new WaitForSeconds(3f);
            pilot.Note($"quadros com o inventário aberto: {(Time.frameCount - frames) / (Time.realtimeSinceStartup - start):0} por segundo em {Screen.width}x{Screen.height}");
            Game.ui.CloseAll();
            ContainerBase crate = NearestCrate(player);
            if (crate != null)
            {
                StandBy(player, crate);
                yield return new WaitForSeconds(0.6f);
                crate.RequestOpenRpc();
                yield return new WaitForSeconds(0.8f);
                pilot.Shot("v3_caixa");
                Game.ui.CloseAll();
            }
            pilot.Leave();
        }

        static IEnumerator RunHost(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            PlayerAgent guest = null;
            while (guest == null)
            {
                foreach (PlayerAgent candidate in Game.players)
                {
                    if (candidate != player && candidate.IsSpawned && (candidate.transform.position - player.transform.position).sqrMagnitude < 25f) guest = candidate;
                }
                yield return new WaitForSeconds(0.5f);
            }
            yield return new WaitForSeconds(1.5f);
            guest.vitals.godMode = true;
            player.inventory.ServerClear();
            Dress(guest);
            yield return new WaitForSeconds(0.5f);
            Scatter(guest, "mochila_pequena", "bandagem", "chapeu_cowboy", "corda", "agua");
            yield return new WaitForSeconds(0.5f);
            tally.Clear();
            CountWorld(1);
            pilot.Note("kit entregue ao visitante, pilhas no chão: " + WorldItem.all.Count);
            float end = Time.time + 45f;
            while (Time.time < end && guest != null && guest.IsSpawned && guest.inventory.heldSlot.Value != 1) yield return null;
            bool present = guest != null && guest.IsSpawned;
            CountWorld(-1);
            Check(pilot, present && Balanced(), "servidor: contagem do visitante, do anfitrião e do chão fechou depois das trocas dele");
            Check(pilot, present && guest.inventory.model.Equipped(EquipSlot.Backpack).item == Id("mochila_viagem"), "servidor: visitante terminou com a mochila grande");
            Check(pilot, present && Count(guest, "corda") == 1 && OnGround("corda") == 0, "servidor: visitante ficou com uma corda só");
            yield return new WaitForSeconds(3f);
            Summary(pilot, "uiNet anfitrião");
            pilot.Leave();
        }

        static void NoteGround(AutoPilot pilot, PlayerAgent player)
        {
            foreach (WorldItem item in WorldItem.all)
            {
                Vector3 offset = item.transform.position - player.transform.position;
                pilot.Note($"no chão: {item.stack.Value.definition.id} em {offset}, a {offset.magnitude:0.0} m, tapado={GroundLoot.Blocked(player, item.transform.position)}, aberto={Game.ui.inventory.isOpen}, achados={Game.ui.inventory.nearbyItems.count}, itens na tela={GridOf(InventoryArea.Ground)?.data.itemCount}");
            }
        }

        static IEnumerator RunClient(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(1.5f);
            pilot.enabled = false;
            GameInput.ClearSimulation();
            PlayerAgent host = null;
            foreach (PlayerAgent candidate in Game.players)
            {
                if (candidate.OwnerClientId == 0) host = candidate;
            }
            player.motor.Teleport(host.transform.position + Vector3.right * 1.5f + Vector3.up * 0.3f, 0f);
            Physics.SyncTransforms();
            float limit = Time.time + 40f;
            while (Time.time < limit && WorldItem.all.Count < 5) yield return new WaitForSeconds(0.2f);
            yield return new WaitForSeconds(1f);
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.8f);
            GridView ground = GridOf(InventoryArea.Ground);
            Check(pilot, ground != null && ground.data.itemCount >= 5, $"cliente vê {(ground != null ? ground.data.itemCount : 0)} itens por perto");
            NoteGround(pilot, player);
            pilot.Note($"inventário aberto={Game.ui.inventory.isOpen} aba={Game.ui.inventory.selectedTab} achados={Game.ui.inventory.nearbyItems.count}");
            WorldItem rope = null;
            foreach (WorldItem item in WorldItem.all)
            {
                if (item.stack.Value.item == Id("corda")) rope = item;
            }
            GroundItemRef twice = GroundItemRef.Dropped(rope);
            player.inventory.RequestTakeGroundRpc(twice, ItemLocation.AnyInInventory(), 1);
            player.inventory.RequestTakeGroundRpc(twice, ItemLocation.AnyInInventory(), 1);
            yield return new WaitForSeconds(0.8f);
            Check(pilot, Count(player, "corda") == 1, "cliente pediu a corda duas vezes no mesmo quadro: recebeu " + Count(player, "corda"));
            InventoryModel model = player.inventory.model;
            string before = Shape(player);
            ItemView small = Item("mochila_pequena", InventoryArea.Ground);
            bool sent = small != null && Game.ui.inventory.RequestMove(small.location, InventoryRef.AtEquip(EquipSlot.Backpack), false, 1);
            yield return new WaitForSeconds(1.2f);
            Check(pilot, sent && model.Equipped(EquipSlot.Backpack).item == Id("mochila_pequena"), $"cliente trocou a mochila: {before} para {Shape(player)}");
            ItemView large = Item("mochila_viagem", InventoryArea.Page);
            if (large == null) NoteGround(pilot, player);
            Check(pilot, large != null && large.location.page == InventoryPage.Backpack, "a mochila grande, vazia, entrou na pequena e aparece nos bolsos do cliente");
            sent = large != null && Game.ui.inventory.RequestMove(large.location, InventoryRef.AtEquip(EquipSlot.Backpack), false, 1);
            yield return new WaitForSeconds(1.2f);
            Check(pilot, sent && model.Equipped(EquipSlot.Backpack).item == Id("mochila_viagem") && model.Count(Id("mochila_pequena")) == 1, $"cliente vestiu a grande de volta: {Shape(player)}");
            int far = -1;
            GroundLoot loot = GroundLoot.instance;
            for (int i = 0; i < loot.entries.Count && far < 0; i++)
            {
                if (!loot.entries[i].isEmpty && (loot.entries[i].position - player.transform.position).sqrMagnitude > 400f) far = i;
            }
            string shape = Shape(player);
            player.inventory.RequestTakeGroundRpc(GroundItemRef.Loot(far, loot.entries[far].item), ItemLocation.AnyInInventory(), 1);
            yield return new WaitForSeconds(0.8f);
            Check(pilot, !loot.entries[far].isEmpty && Shape(player) == shape, "servidor recusou um item a mais de 20 m");
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.3f);
            player.inventory.RequestSelectRpc(1);
            Summary(pilot, "uiNet cliente");
            yield return new WaitForSeconds(3f);
            pilot.enabled = true;
            pilot.Leave();
        }
    }
}
