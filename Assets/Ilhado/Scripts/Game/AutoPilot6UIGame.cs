using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public static partial class AutoPilot6UI
    {
        static readonly List<RectTransform> parts = new List<RectTransform>();
        static readonly Vector3[] corners = new Vector3[4];

        static Rect Box(RectTransform rect)
        {
            rect.GetWorldCorners(corners);
            Camera camera = InventoryUi.EventCamera(rect);
            Vector2 low = RectTransformUtility.WorldToScreenPoint(camera, corners[0]);
            Vector2 high = RectTransformUtility.WorldToScreenPoint(camera, corners[2]);
            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        static bool Visible(RectTransform rect)
        {
            if (rect == null || !rect.gameObject.activeInHierarchy) return false;
            for (Transform at = rect; at != null; at = at.parent)
            {
                if (at.TryGetComponent(out CanvasGroup group) && group.alpha < 0.05f) return false;
                if (at.TryGetComponent(out Canvas canvas) && !canvas.enabled) return false;
            }
            return true;
        }

        static void AddPart(Component element, params string[] paths)
        {
            foreach (string path in paths)
            {
                Transform found = element.transform.Find(path);
                if (found != null && Visible((RectTransform)found)) parts.Add((RectTransform)found);
            }
        }

        static void CheckOverlaps(AutoPilot pilot, string moment)
        {
            Canvas.ForceUpdateCanvases();
            Hud hud = Game.ui.hud;
            parts.Clear();
            AddPart(hud.compass, "Strip", "Clock", "Status", "Boss");
            AddPart(hud.omen, "Root");
            AddPart(hud.banner, "Root");
            AddPart(hud.minimap, "Root");
            AddPart(hud.hotbar, "Bar");
            AddPart(hud.breath, "Breath");
            AddPart(hud.prompt, "BuildHint", "Interaction", "Progress");
            AddPart(hud.bars, "Panel");
            AddPart(hud.status, "BrokenLeg");
            AddPart(hud.weaponPanel, "Panel");
            AddPart(hud.weather, "Clima");
            AddPart(hud.vehicle, "Panel", "Hints");
            foreach (Transform gain in hud.gains.transform.Find("Column")) if (Visible((RectTransform)gain)) parts.Add((RectTransform)gain);
            AddPart(hud.groupHints, "Invite", "Hint", "AimInvite");
            foreach (Transform notice in hud.notifications.transform.Find("Column")) if (Visible((RectTransform)notice)) parts.Add((RectTransform)notice);
            foreach (Transform line in hud.chat.transform.Find("Area/Lines")) if (line.name.StartsWith("Line") && Visible((RectTransform)line)) parts.Add((RectTransform)line);
            var clashes = new List<string>();
            for (int i = 0; i < parts.Count; i++)
            {
                for (int k = i + 1; k < parts.Count; k++)
                {
                    Rect a = Box(parts[i]);
                    Rect b = Box(parts[k]);
                    float width = Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin);
                    float height = Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin);
                    if (width > 2f && height > 2f) clashes.Add($"{parts[i].name}/{parts[k].name} {width:0}x{height:0}");
                }
            }
            Check(pilot, clashes.Count == 0, $"{moment}: {parts.Count} partes na tela sem se cobrir {string.Join(", ", clashes)}");
        }

        static void CheckTexts(AutoPilot pilot, Component screen, string moment)
        {
            Canvas.ForceUpdateCanvases();
            var cut = new List<string>();
            foreach (TextMeshProUGUI text in screen.GetComponentsInChildren<TextMeshProUGUI>())
            {
                if (!text.enabled || text.text.Length == 0 || text.GetComponentInParent<TMP_InputField>() != null) continue;
                text.ForceMeshUpdate();
                if (text.isTextTruncated || text.isTextOverflowing) cut.Add(text.name + "=" + text.GetParsedText());
            }
            Check(pilot, cut.Count == 0, $"{moment}: textos inteiros {string.Join(" | ", cut)}");
        }

        static IEnumerator Capture(AutoPilot pilot, string name, float wait = 0.5f)
        {
            yield return new WaitForSeconds(wait);
            pilot.Shot(name);
        }

        static IEnumerator RunGame(AutoPilot pilot, PlayerAgent player)
        {
            UiRoot ui = Game.ui;
            Hud hud = ui.hud;
            AddDevices();
            yield return Capture(pilot, "g00_chegada", 1.4f);
            CheckOverlaps(pilot, "chegada");
            pilot.GiveKit(player);
            yield return new WaitForSeconds(0.6f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(1.2f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            yield return Capture(pilot, "g01_arma", 1.2f);
            GameInput.SimulatePress(GameButton.Hotbar1 + 2);
            yield return Capture(pilot, "g02_item", 1f);
            player.vitals.ServerBreakLeg(30f);
            hud.chat.AddLocal("Fulano: alguém viu o comerciante?", UiTheme.text);
            hud.chat.AddLocal("Beltrano: perto do farol, vou levar metal", UiTheme.text);
            GameEvents.RaiseNightOmen("Algo antigo acordou debaixo da areia");
            yield return new WaitForSeconds(1.5f);
            hud.banner.Show("REI GOSMA DESPERTOU", "Derrote-o para conseguir uma relíquia!", UiTheme.bad);
            for (int i = 0; i < 3; i++) GameEvents.Notify(i == 0 ? "+4 Madeira" : i == 1 ? "Sua cama foi destruída" : "Você está com fome. Procure comida!", i == 1 ? UiTheme.bad : UiTheme.text);
            yield return Capture(pilot, "g03_avisos", 1.6f);
            CheckOverlaps(pilot, "perna, chat, presságio, faixa e avisos");
            yield return new WaitForSeconds(9f);
            pilot.Shot("g04_faixa_depois");
            CheckOverlaps(pilot, "faixa depois do presságio");
            yield return RunInvite(pilot);
            pilot.GoToBuildSite(player);
            yield return new WaitForSeconds(1.5f);
            pilot.BuildTestBase(player);
            BuildCatalog catalog = Game.data.buildCatalog;
            for (int i = 0; i < catalog.pieces.Length; i++)
            {
                if (catalog.pieces[i].kind != PieceKind.Foundation) continue;
                player.buildTool.Select(i);
                break;
            }
            yield return Capture(pilot, "g05_construindo", 1.2f);
            CheckOverlaps(pilot, "modo de construção");
            ui.OpenBuildMenu();
            yield return Capture(pilot, "g06_menu_construcao");
            CheckTexts(pilot, ui.buildMenu, "menu de construção");
            ui.CloseAll();
            player.buildTool.Cancel();
            pilot.TeleportNear(player, PoiKind.Trader, 5f);
            yield return new WaitForSeconds(2f);
            Trader trader = Nearest<Trader>(player);
            if (trader != null)
            {
                Vector3 front = trader.transform.position + trader.transform.forward * 2.2f;
                player.motor.Teleport(new Vector3(front.x, player.transform.position.y + 0.1f, front.z), Quaternion.LookRotation(-trader.transform.forward).eulerAngles.y);
                yield return Capture(pilot, "g07_dica_interagir", 1.2f);
                ui.OpenTrader(trader);
                yield return Capture(pilot, "g08_comerciante");
                CheckTexts(pilot, ui.trader, "comerciante");
                Named(ui.trader.transform, "Aba").onClick.Invoke();
                foreach (Button tab in ui.trader.GetComponentsInChildren<Button>()) if (tab.GetComponentInChildren<TextMeshProUGUI>().text == "Vender") tab.onClick.Invoke();
                yield return Capture(pilot, "g09_vender");
                ui.CloseAll();
            }
            yield return RunTabs(pilot, player);
            yield return RunPause(pilot, player);
            yield return RunBoss(pilot, player);
            pilot.Note($"resultado uiGame: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static List<T> Hidden<T>(string field) => (List<T>)typeof(GroupManager).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Game.groups);

        static IEnumerator RunInvite(AutoPilot pilot)
        {
            UiRoot ui = Game.ui;
            GameInput.SimulatePress(GameButton.Hotbar1 + 3);
            Hidden<int>("localInvites").Add(7);
            Hidden<string>("localInviters").Add("Fulano");
            Hidden<float>("localExpiry").Add(Time.unscaledTime + 120f);
            yield return Capture(pilot, "g04_convite", 0.8f);
            CheckOverlaps(pilot, "convite de grupo");
            ui.OpenInventory();
            yield return Capture(pilot, "g04_convite_com_tela", 0.8f);
            ui.CloseAll();
            yield return Capture(pilot, "g04_convite_de_volta", 0.6f);
            CheckOverlaps(pilot, "convite depois da tela");
            Hidden<int>("localInvites").Clear();
            Hidden<string>("localInviters").Clear();
            Hidden<float>("localExpiry").Clear();
            yield return new WaitForSeconds(0.4f);
        }

        static T Nearest<T>(PlayerAgent player) where T : Component
        {
            T best = null;
            float distance = float.MaxValue;
            foreach (T candidate in Object.FindObjectsByType<T>())
            {
                float next = (candidate.transform.position - player.transform.position).sqrMagnitude;
                if (next >= distance) continue;
                distance = next;
                best = candidate;
            }
            return best;
        }

        static IEnumerator RunTabs(AutoPilot pilot, PlayerAgent player)
        {
            UiRoot ui = Game.ui;
            ui.OpenInventory();
            yield return Capture(pilot, "g10_inventario", 0.9f);
            CheckTexts(pilot, ui.inventory, "inventário");
            GameEvents.Notify("O jogo foi salvo", UiTheme.good);
            yield return Capture(pilot, "g11_aviso_com_tela", 0.6f);
            ui.ShowTab(ScreenTab.Crafting);
            yield return Capture(pilot, "g12_fabricacao", 0.9f);
            CheckTexts(pilot, ui.inventory.crafting, "fabricação");
            ui.ShowTab(ScreenTab.Group);
            yield return Capture(pilot, "g13_grupo_sem");
            Game.groups.RequestCreateGroupRpc();
            yield return Capture(pilot, "g14_grupo", 0.9f);
            CheckTexts(pilot, ui.group, "grupo");
            ui.ShowTab(ScreenTab.Map);
            yield return Capture(pilot, "g15_mapa", 1f);
            CheckTexts(pilot, ui.map, "mapa");
            ui.CloseAll();
        }

        static IEnumerator RunPause(AutoPilot pilot, PlayerAgent player)
        {
            UiRoot ui = Game.ui;
            ui.OpenPause();
            yield return Capture(pilot, "g20_pausa");
            CheckTexts(pilot, ui.pause, "pausa");
            ui.OpenSettings();
            ui.settings.ShowPage(SettingsPage.Video);
            yield return Capture(pilot, "g21_config_no_jogo");
            ui.settings.PageOf(SettingsPage.Video).scroll.verticalNormalizedPosition = 0f;
            yield return Capture(pilot, "g22_config_fim", 0.2f);
            CheckTexts(pilot, ui.settings, "configurações");
            ui.CloseAll();
        }

        static IEnumerator RunBoss(AutoPilot pilot, PlayerAgent player)
        {
            UiRoot ui = Game.ui;
            pilot.TeleportNear(player, PoiKind.BossArena, 30f);
            yield return new WaitForSeconds(1.5f);
            pilot.CallBoss(player);
            yield return Capture(pilot, "g30_chefe", 1.6f);
            CheckOverlaps(pilot, "chefe com faixa");
            GameEvents.RaiseNightOmen("Ele não volta mais para a arena");
            yield return new WaitForSeconds(5f);
            pilot.Shot("g31_chefe_pressagio");
            CheckOverlaps(pilot, "chefe com presságio");
            player.vitals.godMode = false;
            pilot.KillPlayer(player);
            yield return Capture(pilot, "g32_morte", 2f);
            CheckTexts(pilot, ui.death, "morte");
            yield return Capture(pilot, "g33_renascer", 5f);
            player.RequestRespawnRpc(false);
            yield return new WaitForSeconds(1f);
        }
    }
}
