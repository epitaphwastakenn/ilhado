using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Ilhado
{
    public static partial class AutoPilot6UI
    {
        static readonly string[] fresh = { "cajado_julgamento", "railgun", "lanca_chamas", "minigun", "bazuca_quadrupla", "canhao_orbital", "celula_trilho", "combustivel", "foguete", "galao_gasolina", "kit_reparo", "tocha_parede", "lampiao_teto", "braseiro", "ensopado", "milho_assado", "coco", "mascara_gas" };

        static void RegisterFinal()
        {
            if (!Has("-uiFinal")) return;
            GameInput.KeepBindingsInSession();
            AutoPilot.RegisterMode("uiFinal", (pilot, player, t) => { if (t > 1f && pilot.Once("uiFinal")) pilot.StartCoroutine(RunFinal(pilot, player)); });
        }

        static IEnumerator RunFinal(AutoPilot pilot, PlayerAgent player)
        {
            UiRoot ui = Game.ui;
            AddDevices();
            player.vitals.godMode = true;
            pilot.GiveKit(player);
            yield return new WaitForSeconds(0.8f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(0.6f);
            foreach (string id in fresh) if (id != Deadzone.maskId) DebugCheats.Give(player, id, 1);
            yield return new WaitForSeconds(0.8f);
            yield return RunHelp(pilot, ui);
            ui.OpenInventory();
            yield return Capture(pilot, "f02_inventario_novo", 0.9f);
            ui.ShowTab(ScreenTab.Crafting);
            yield return new WaitForSeconds(0.6f);
            for (int i = 1; i < CraftingGuide.categoryCount; i++)
            {
                ui.inventory.crafting.PickCategory(i);
                yield return Capture(pilot, "f1" + i + "_" + (CraftingCategory)i, 0.4f);
                CheckTexts(pilot, ui.inventory.crafting, "fabricação " + CraftingGuide.NameOf((CraftingCategory)i));
            }
            ui.inventory.crafting.ClearFilters();
            ui.CloseAll();
            yield return new WaitForSeconds(0.3f);
            yield return RunTips(pilot);
            yield return RunShop(pilot, player, ui);
            yield return RunMap(pilot, ui);
            yield return RunZone(pilot, player);
            yield return RunHeli(pilot, player, ui);
            pilot.Note($"resultado uiFinal: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static IEnumerator RunHelp(AutoPilot pilot, UiRoot ui)
        {
            yield return Tap(Key.F1);
            foreach (string command in new[] { "/ajuda", "/perfis", "/clima" })
            {
                Game.chat.Send(command, ChatChannel.Global);
                yield return new WaitForSeconds(0.4f);
            }
            yield return Capture(pilot, "f00_ajuda", 0.5f);
            ui.hud.chat.Open();
            yield return Capture(pilot, "f01_chat_ajuda", 0.5f);
            ui.hud.chat.Cancel();
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator RunTips(AutoPilot pilot)
        {
            var layer = (RectTransform)Game.ui.popupsCanvas.transform;
            ItemTooltip probe = ItemTooltip.Create(layer);
            float tallest = 0f;
            string tallestId = null;
            var bad = new List<string>();
            foreach (ItemDefinition definition in Game.items.items)
            {
                if (definition == null) continue;
                probe.ShowItem(probe, definition, new ItemStack(Game.items.IndexOf(definition), 1, 0), TooltipContext.Shop, Vector2.zero);
                var panel = (RectTransform)probe.transform;
                if (panel.sizeDelta.y > tallest)
                {
                    tallest = panel.sizeDelta.y;
                    tallestId = definition.id;
                }
                if (definition.icon == null || string.IsNullOrEmpty(definition.displayName) || string.IsNullOrEmpty(definition.description) || definition.maxStack < 1) bad.Add(definition.id);
            }
            Check(pilot, bad.Count == 0, "todo item tem ícone, nome, descrição e pilha " + string.Join(", ", bad));
            Check(pilot, tallest < layer.rect.height, $"dica mais alta: {tallestId} {tallest:0} de {layer.rect.height:0}");
            probe.Hide();
            for (int page = 0; page * 3 < fresh.Length; page++)
            {
                var shown = new List<ItemTooltip>();
                for (int i = 0; i < 3 && page * 3 + i < fresh.Length; i++)
                {
                    ItemDefinition definition = Game.items.Find(fresh[page * 3 + i]);
                    ItemTooltip tip = ItemTooltip.Create(layer);
                    tip.ShowItem(tip, definition, new ItemStack(Game.items.IndexOf(definition), 1, definition.weapon != null ? definition.weapon.magazineSize : 0), TooltipContext.Shop, new Vector2(Screen.width * (0.06f + 0.31f * i), Screen.height * 0.9f));
                    shown.Add(tip);
                }
                yield return Capture(pilot, "f2" + page + "_dicas", 0.2f);
                foreach (ItemTooltip tip in shown) Object.Destroy(tip.gameObject);
            }
            Object.Destroy(probe.gameObject);
        }

        static IEnumerator RunShop(AutoPilot pilot, PlayerAgent player, UiRoot ui)
        {
            pilot.TeleportNear(player, PoiKind.Trader, 5f);
            yield return new WaitForSeconds(2f);
            Trader trader = Nearest<Trader>(player);
            if (trader == null) yield break;
            Vector3 front = trader.transform.position + trader.transform.forward * 2.2f;
            player.motor.Teleport(new Vector3(front.x, player.transform.position.y + 0.1f, front.z), Quaternion.LookRotation(-trader.transform.forward).eulerAngles.y);
            yield return new WaitForSeconds(1.2f);
            ui.OpenTrader(trader);
            yield return new WaitForSeconds(0.5f);
            var scroll = ui.trader.GetComponentInChildren<ScrollRect>();
            for (int i = 0; i < 5; i++)
            {
                scroll.verticalNormalizedPosition = 1f - i * 0.25f;
                yield return Capture(pilot, "f3" + i + "_loja", 0.3f);
                CheckTexts(pilot, ui.trader, "loja " + i);
            }
            foreach (Button tab in ui.trader.GetComponentsInChildren<Button>()) if (tab.GetComponentInChildren<TextMeshProUGUI>() != null && tab.GetComponentInChildren<TextMeshProUGUI>().text == "Vender") tab.onClick.Invoke();
            yield return Capture(pilot, "f36_vender", 0.4f);
            CheckTexts(pilot, ui.trader, "vender");
            ui.CloseAll();
        }

        static IEnumerator RunMap(AutoPilot pilot, UiRoot ui)
        {
            ui.OpenMap();
            yield return Capture(pilot, "f40_mapa", 1.2f);
            for (int i = 1; i < 4; i++)
            {
                Named(ui.map.transform, "Mais").onClick.Invoke();
                yield return Capture(pilot, "f4" + i + "_mapa_perto", 1.1f);
            }
            ui.CloseAll();
        }

        static IEnumerator RunZone(AutoPilot pilot, PlayerAgent player)
        {
            if (!Deadzone.exists)
            {
                pilot.Note("sem Zona Morta neste mapa");
                yield break;
            }
            Vector3 away = (player.transform.position - Deadzone.center).normalized;
            foreach (float distance in new[] { Deadzone.radius + 14f, Deadzone.radius * 0.82f })
            {
                Vector3 at = Deadzone.center + new Vector3(away.x, 0f, away.z).normalized * distance;
                at.y = Game.terrain.GetHeight(at.x, at.z) + 0.3f;
                player.motor.Teleport(at, Quaternion.LookRotation(-away).eulerAngles.y);
                yield return Capture(pilot, distance > Deadzone.radius ? "f50_zona_perto" : "f51_zona_dentro", 3.2f);
                CheckOverlaps(pilot, distance > Deadzone.radius ? "Zona Morta à frente" : "dentro da Zona Morta");
            }
        }

        static IEnumerator RunHeli(AutoPilot pilot, PlayerAgent player, UiRoot ui)
        {
            VehicleHeli heli = Nearest<VehicleHeli>(player);
            if (heli == null)
            {
                pilot.Note("sem helicóptero no mapa");
                yield break;
            }
            player.motor.Teleport(heli.transform.position - heli.transform.right * 2.6f + Vector3.up * 0.4f, heli.transform.eulerAngles.y + 90f);
            yield return new WaitForSeconds(1.5f);
            player.seat.RequestEnterRpc(heli.NetworkObjectId);
            yield return Capture(pilot, "f60_heli_ligando", 2f);
            CheckOverlaps(pilot, "helicóptero ligando");
            for (float until = Time.time + 12f; Time.time < until;)
            {
                GameInput.simulatedRise = true;
                yield return null;
            }
            GameInput.simulatedRise = false;
            yield return Capture(pilot, "f61_heli_voando", 0.6f);
            CheckOverlaps(pilot, "helicóptero voando");
            ui.OpenMap();
            yield return Capture(pilot, "f62_heli_mapa", 1f);
            ui.CloseAll();
        }
    }
}
