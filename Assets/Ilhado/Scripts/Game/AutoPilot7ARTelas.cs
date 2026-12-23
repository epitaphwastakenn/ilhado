using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7AR
    {
        static readonly Vector2Int[] screenSizes = { new Vector2Int(1366, 768), new Vector2Int(2560, 1080), new Vector2Int(1920, 1080) };
        static readonly List<TextMeshProUGUI> labels = new List<TextMeshProUGUI>();
        static readonly List<Rect> labelBoxes = new List<Rect>();
        static readonly Vector3[] labelCorners = new Vector3[4];

        static bool Asked(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static bool Seen(RectTransform rect)
        {
            for (Transform at = rect; at != null; at = at.parent)
            {
                if (at.TryGetComponent(out CanvasGroup group) && group.alpha < 0.05f) return false;
                if (at.TryGetComponent(out Canvas canvas) && !canvas.enabled) return false;
            }
            return true;
        }

        static Rect PixelBox(RectTransform rect, Camera camera, Bounds bounds)
        {
            Vector2 low = RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(bounds.min));
            Vector2 high = RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(bounds.max));
            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        static Rect Overlap(Rect a, Rect b) => Rect.MinMaxRect(Mathf.Max(a.xMin, b.xMin), Mathf.Max(a.yMin, b.yMin), Mathf.Min(a.xMax, b.xMax), Mathf.Min(a.yMax, b.yMax));

        static void Inspect(AutoPilot pilot, Component root, string moment)
        {
            Canvas.ForceUpdateCanvases();
            labels.Clear();
            labelBoxes.Clear();
            Camera camera = Game.pixels.screenCamera;
            var frame = new Rect(0f, 0f, camera.pixelWidth, camera.pixelHeight);
            foreach (TextMeshProUGUI text in root.GetComponentsInChildren<TextMeshProUGUI>())
            {
                if (!text.enabled || text.color.a < 0.05f || text.text.Length == 0 || !Seen(text.rectTransform)) continue;
                text.ForceMeshUpdate();
                if (text.textInfo.characterCount == 0 || text.GetParsedText().Trim().Length == 0) continue;
                Rect box = PixelBox(text.rectTransform, camera, text.textBounds);
                Rect clipped = Overlap(box, frame);
                foreach (UnityEngine.UI.RectMask2D mask in text.GetComponentsInParent<UnityEngine.UI.RectMask2D>())
                {
                    ((RectTransform)mask.transform).GetWorldCorners(labelCorners);
                    Vector2 low = RectTransformUtility.WorldToScreenPoint(camera, labelCorners[0]);
                    Vector2 high = RectTransformUtility.WorldToScreenPoint(camera, labelCorners[2]);
                    clipped = Overlap(clipped, Rect.MinMaxRect(low.x, low.y, high.x, high.y));
                }
                if (clipped.width < 3f || clipped.height < 3f) continue;
                string shownText = text.GetParsedText().Replace("\n", " ");
                if (text.isTextTruncated || text.isTextOverflowing && text.overflowMode != TextOverflowModes.Overflow) pilot.Note($"CORTADO {moment}: {text.name}={shownText}");
                if (box.xMin < -2f || box.yMin < -2f || box.xMax > frame.width + 2f || box.yMax > frame.height + 2f) pilot.Note($"FORA {moment}: {text.name}={shownText}");
                if (text.fontSize * text.canvas.scaleFactor < 9.5f) pilot.Note($"MIUDO {moment}: {text.fontSize * text.canvas.scaleFactor:0.0} px {text.name}={shownText}");
                for (int i = 0; i < labels.Count; i++)
                {
                    Rect cross = Overlap(labelBoxes[i], clipped);
                    if (cross.width > 4f && cross.height > 4f) pilot.Note($"SOBREPOE {moment}: {labels[i].GetParsedText().Replace("\n", " ")} X {shownText} ({cross.width:0}x{cross.height:0})");
                }
                labels.Add(text);
                labelBoxes.Add(clipped);
            }
        }

        static IEnumerator Resize(AutoPilot pilot, Vector2Int size)
        {
            Screen.SetResolution(size.x, size.y, FullScreenMode.Windowed);
            float limit = Time.realtimeSinceStartup + 3f;
            while ((Screen.width != size.x || Screen.height != size.y) && Time.realtimeSinceStartup < limit) yield return null;
            typeof(AutoPilot).GetField("capture", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(pilot, null);
            yield return new WaitForSecondsRealtime(1.2f);
        }

        static IEnumerator Everywhere(AutoPilot pilot, string name, Component root)
        {
            foreach (Vector2Int size in screenSizes)
            {
                if (Screen.width != size.x || Screen.height != size.y) yield return Resize(pilot, size);
                Inspect(pilot, root, name + " " + size.y + (size.x > 2000 ? "w" : string.Empty));
                pilot.Shot($"{name}_{(size.x > 2000 ? "21x9" : size.y.ToString())}");
                yield return null;
            }
        }

        static IEnumerator Single(AutoPilot pilot, string name, Component root)
        {
            yield return new WaitForSecondsRealtime(0.35f);
            Inspect(pilot, root, name);
            pilot.Shot(name);
            yield return null;
        }

        static void AuditItems(AutoPilot pilot)
        {
            foreach (ItemDefinition item in Game.items.items)
            {
                if (item == null) continue;
                if (item.icon == null) pilot.Note("SEM ICONE " + item.id);
                if (string.IsNullOrWhiteSpace(item.description)) pilot.Note("SEM DESCRICAO " + item.id + " " + item.displayName);
                Debug.Log($"[Telas] item {item.id} | {item.category} | {item.rarity} | {item.displayName} | {item.description}");
            }
            foreach (BuildPiece piece in Game.data.buildCatalog.pieces)
            {
                if (piece.icon == null) pilot.Note("PECA SEM ICONE " + piece.id);
                Debug.Log($"[Telas] peca {piece.id} | {piece.group} | {piece.tier} | {piece.displayName} | {piece.description}");
            }
            foreach (Vehicle vehicle in VehicleSystem.instance.prefabs)
            {
                Debug.Log($"[Telas] veiculo {vehicle.kind} | {vehicle.displayName}");
                if (vehicle.armament == null) continue;
                foreach (VehicleStation station in vehicle.armament.stations) Debug.Log($"[Telas] estacao {vehicle.kind} | {station.title} | {station.ammo} | {station.capacity}");
            }
        }

        static IEnumerator Screens(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            UiRoot ui = Game.ui;
            Noon();
            AutoPilot5ST.FreezeEnemies();
            player.vitals.godMode = true;
            AuditItems(pilot);
            if (Asked("-soBancada")) yield return BenchNames(pilot, player);
            else if (!Asked("-soVeiculos")) yield return Menus(pilot, player);
            if (!Asked("-soTelas")) yield return Rides(pilot, player);
            End(pilot);
        }

        static IEnumerator Menus(AutoPilot pilot, PlayerAgent player)
        {
            UiRoot ui = Game.ui;
            player.inventory.ServerClear();
            yield return null;
            DebugCheats.Give(player, "mochila_paraquedas", 1);
            yield return new WaitForSeconds(0.4f);
            uint fitted = 0;
            foreach (string id in new[] { "mira_holografica", "supressor", "lanca_granadas", "mira_laser" }) fitted = Attachments.Install(Game.items.Find("fuzil_m4"), fitted, Attachments.Find(id));
            player.inventory.ServerAdd(Game.items.Create("fuzil_m4", 1, 30, fitted));
            foreach (string id in new[] { "smg", "awp", "espada_longa", "granada", "compensador", "quebra_chamas", "luneta", "empunhadura_vertical", "bipe", "sofa", "sentinela", "gerador", "municao_30mm", "madeira", "metal", "analgesico" }) DebugCheats.Give(player, id, id == "madeira" || id == "metal" ? 60 : id == "granada" ? 3 : 1);
            yield return new WaitForSeconds(1f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            yield return new WaitForSeconds(1.5f);
            yield return Everywhere(pilot, "a1_hud_lancador", ui.hud);
            ui.OpenInventory();
            yield return new WaitForSeconds(0.8f);
            yield return Everywhere(pilot, "a2_inventario", ui.inventory);
            foreach (string id in new[] { "fuzil_m4", "espada_longa", "mochila_paraquedas", "compensador", "sentinela", "analgesico" })
            {
                ItemDefinition item = Game.items.Find(id);
                ui.inventory.ShowTooltip(pilot, item, Game.items.Create(id, 1, 30, id == "fuzil_m4" ? fitted : 0), default, new Vector2(Screen.width * 0.4f, Screen.height * 0.6f));
                yield return Single(pilot, "a3_dica_" + id, ui.inventory);
                ui.inventory.HideTooltip(pilot);
            }
            ui.ShowTab(ScreenTab.Crafting);
            yield return new WaitForSeconds(0.6f);
            CraftingScreen crafting = ui.inventory.crafting;
            foreach (CraftingCategory category in System.Enum.GetValues(typeof(CraftingCategory)))
            {
                crafting.PickCategory((int)category);
                yield return new WaitForSeconds(0.4f);
                if (category == CraftingCategory.Decoration || category == CraftingCategory.All) yield return Everywhere(pilot, "b1_fabricar_" + category, ui.inventory);
                else yield return Single(pilot, "b1_fabricar_" + category, ui.inventory);
            }
            ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
            CraftingStation bench = new GameObject("BancadaDeTeste").AddComponent<CraftingStation>();
            bench.transform.position = player.transform.position + new Vector3(1.6f, 0f, 0.6f);
            bench.kind = CraftingStationKind.WeaponBench;
            ui.OpenAttachments(bench);
            yield return new WaitForSeconds(0.9f);
            for (int i = 0; i < ui.attachments.gunCount; i++)
            {
                ui.attachments.PickGun(i);
                yield return new WaitForSeconds(0.7f);
                if (i == 0) yield return Everywhere(pilot, "c1_bancada", ui.attachments);
                else yield return Single(pilot, "c1_bancada_" + i, ui.attachments);
            }
            ui.attachments.PickGun(0);
            foreach (AttachSlot slot in System.Enum.GetValues(typeof(AttachSlot)))
            {
                ui.attachments.PickSlot(slot);
                yield return Single(pilot, "c2_bancada_" + slot, ui.attachments);
            }
            ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
            ui.OpenCrafting(bench);
            yield return Single(pilot, "c3_bancada_fabricar", ui.inventory);
            ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
            ui.OpenBuildMenu();
            yield return new WaitForSeconds(0.5f);
            for (int tab = 0; tab < 5; tab++)
            {
                ui.buildMenu.SelectTab(tab);
                yield return new WaitForSeconds(0.3f);
                yield return Everywhere(pilot, "d1_construir_" + tab, ui.buildMenu);
            }
            ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
            ui.ToggleAdmin();
            yield return new WaitForSeconds(0.6f);
            foreach (AdminPage page in System.Enum.GetValues(typeof(AdminPage)))
            {
                ui.admin.ShowPage(page);
                yield return new WaitForSeconds(0.4f);
                yield return Everywhere(pilot, "e1_painel_" + page, ui.admin);
            }
            ui.admin.Close();
            yield return new WaitForSeconds(0.3f);
            ui.OpenSettings();
            ui.settings.ShowPage(SettingsPage.Keys);
            yield return new WaitForSeconds(0.5f);
            for (int step = 0; step < 4; step++)
            {
                ui.settings.PageOf(SettingsPage.Keys).scroll.verticalNormalizedPosition = 1f - step / 3f;
                yield return Single(pilot, "f1_teclas_" + step, ui.settings);
            }
            ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
            Trader trader = Object.FindAnyObjectByType<Trader>();
            if (trader != null)
            {
                Vector3 front = trader.transform.position + trader.transform.forward * 2f;
                player.ServerTeleport(front + Vector3.up * 0.1f, trader.transform.eulerAngles.y + 180f);
                yield return new WaitForSeconds(2f);
                ui.OpenTrader(trader);
                yield return new WaitForSeconds(0.6f);
                yield return Everywhere(pilot, "g1_loja", ui.trader);
                UnityEngine.UI.ScrollRect scroll = ui.trader.GetComponentInChildren<UnityEngine.UI.ScrollRect>();
                for (int step = 1; step < 6; step++)
                {
                    scroll.verticalNormalizedPosition = 1f - step / 5f;
                    yield return Single(pilot, "g2_loja_" + step, ui.trader);
                }
                ui.CloseAll();
            }
            player.vitals.godMode = false;
            player.vitals.health.Value = 70f;
            player.vitals.ServerBreakLeg(30f);
            player.vitals.ServerConsume(Game.items.Find("analgesico"));
            yield return new WaitForSeconds(0.8f);
            yield return Everywhere(pilot, "h1_vida_temporaria", ui.hud);
            player.vitals.ServerConsume(Game.items.Find("kit_medico"));
            player.vitals.godMode = true;
            ChallengeAltar altar = ChallengeAltar.all.Count > 0 ? ChallengeAltar.all[0] : null;
            if (altar != null)
            {
                player.ServerTeleport(altar.transform.position + altar.transform.rotation * Quaternion.Euler(0f, 60f, 0f) * Vector3.forward * 3f, 0f);
                yield return new WaitForSeconds(2.5f);
                Face(player, altar.transform.position + Vector3.up * 0.9f);
                yield return new WaitForSeconds(0.6f);
                yield return Everywhere(pilot, "h2_altar", ui.hud);
            }
            AdminSystem.Ask(AdminAction.Weather, "tornado");
            yield return new WaitForSeconds(2.5f);
            yield return Everywhere(pilot, "h3_tornado_aviso", ui.hud);
            yield return new WaitForSeconds(16f);
            yield return Everywhere(pilot, "h4_tornado_painel", ui.hud);
            WeatherSystem.instance.now.Value = default;
            Noon();
        }

        static IEnumerator BenchNames(AutoPilot pilot, PlayerAgent player)
        {
            UiRoot ui = Game.ui;
            player.inventory.ServerClear();
            yield return null;
            DebugCheats.Give(player, "mochila_militar", 1);
            yield return new WaitForSeconds(0.4f);
            foreach (string id in new[] { "smg_militar", "escopeta_dupla", "revolver", "madeira", "metal" }) DebugCheats.Give(player, id, 20);
            yield return new WaitForSeconds(0.8f);
            CraftingStation bench = new GameObject("BancadaDeTeste").AddComponent<CraftingStation>();
            bench.transform.position = player.transform.position + new Vector3(1.6f, 0f, 0.6f);
            bench.kind = CraftingStationKind.WeaponBench;
            ui.OpenAttachments(bench);
            yield return new WaitForSeconds(0.9f);
            for (int i = 0; i < ui.attachments.gunCount; i++)
            {
                ui.attachments.PickGun(i);
                yield return Single(pilot, "c9_bancada_" + i, ui.attachments);
            }
            ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
            ui.OpenRecipe(Game.items.Find("machado"));
            yield return new WaitForSeconds(0.8f);
            yield return Single(pilot, "c9_receita", ui.inventory);
            ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator Rides(AutoPilot pilot, PlayerAgent player)
        {
            UiRoot ui = Game.ui;
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            string[] kinds = Asked("-soPoucos") ? new[] { "tanque", "caminhao_misseis", "f18" } : new[] { "tanque", "apc", "caminhao_misseis", "f16", "f18", "b2", "heli_militar", "trator", "colheitadeira" };
            foreach (string kind in kinds)
            {
                Vehicle made = Make(kind, start + way * 30f + Vector3.up * 0.1f, yaw);
                if (made == null)
                {
                    pilot.Note("SEM VEICULO " + kind);
                    continue;
                }
                yield return new WaitForSeconds(0.8f);
                for (int seat = 0; seat < Mathf.Min(made.seats.Length, 2); seat++)
                {
                    yield return Board(pilot, player, made, seat);
                    player.motor.Face(yaw, 2f);
                    yield return new WaitForSeconds(1.2f);
                    if (seat == 0 && (kind == "tanque" || kind == "f18") || seat == 1 && kind == "tanque") yield return Everywhere(pilot, $"i_{kind}_{seat}", ui.hud);
                    else yield return Single(pilot, $"i_{kind}_{seat}", ui.hud);
                    if (seat == 1 && made.armament != null)
                    {
                        aiming = true;
                        yield return new WaitForSeconds(0.8f);
                        yield return Single(pilot, $"i_{kind}_{seat}_mirando", ui);
                        aiming = false;
                        yield return new WaitForSeconds(0.4f);
                        ui.CloseAll();
                        yield return new WaitForSeconds(0.3f);
                    }
                    if (player.seat.isSeated) player.seat.ServerLeave(made.CurrentPose());
                    yield return new WaitForSeconds(0.4f);
                }
                made.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.3f);
            }
            Noon();
            WeatherSystem.instance.now.Value = default;
            yield return HangScreens(pilot, player, start, way, yaw);
            yield return JetScreens(pilot, player, start, way, yaw);
        }

        static IEnumerator HangScreens(AutoPilot pilot, PlayerAgent player, Vector3 start, Vector3 way, float yaw)
        {
            var heli = Make("heli_carga", start + way * 30f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
            Vehicle prey = Make("carro", start + way * 62f + Vector3.up * 0.1f, yaw + 40f);
            yield return new WaitForSeconds(0.8f);
            yield return Board(pilot, player, heli);
            yield return Until(() => heli.spool > 0.99f, 8f);
            yield return Hover(player, heli, prey, 7.5f, 24f);
            yield return Until(() => heli.target == prey, 4f);
            yield return Everywhere(pilot, "j1_gancho_mira", Game.ui.hud);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Until(() => heli.cargo == prey, 2f);
            rise = true;
            yield return Until(() => heli.altitude > 24f, 10f);
            rise = false;
            yield return Single(pilot, "j2_gancho_carga", Game.ui.hud);
            Drone(pilot, "j3_gancho_fora", heli, new Vector3(16f, 1f, 12f), 56f);
            player.seat.ServerLeave(heli.CurrentPose());
            yield return new WaitForSeconds(0.2f);
            heli.NetworkObject.Despawn(true);
            if (prey.IsSpawned) prey.NetworkObject.Despawn(true);
        }

        static IEnumerator JetScreens(AutoPilot pilot, PlayerAgent player, Vector3 start, Vector3 way, float yaw)
        {
            DebugCheats.Give(player, "mochila_paraquedas", 1);
            Vehicle jet = Make("f16", start + way * 6f + Vector3.up * 0.1f, yaw);
            yield return new WaitForSeconds(0.8f);
            yield return Board(pilot, player, jet);
            player.motor.Face(yaw, -14f);
            move = new Vector2(0f, 1f);
            yield return Until(() => jet.transform.position.y > start.y + 90f, 25f);
            player.motor.Face(yaw, 0f);
            yield return new WaitForSeconds(1f);
            yield return Everywhere(pilot, "k1_caca_voando", Game.ui.hud);
            Drone(pilot, "k2_caca_fora", jet, new Vector3(-9f, 3f, 14f), 50f);
            move = Vector2.zero;
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.5f);
            yield return Single(pilot, "k3_ejetar_aviso", Game.ui.hud);
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => !player.seat.isSeated, 3f);
            yield return Until(() => player.motor.canOpenCanopy, 8f);
            yield return Everywhere(pilot, "k4_paraquedas_aviso", Game.ui.hud);
            GameInput.SimulatePress(GameButton.Jump);
            yield return new WaitForSeconds(1.6f);
            yield return Everywhere(pilot, "k5_paraquedas", Game.ui.hud);
        }
    }
}
