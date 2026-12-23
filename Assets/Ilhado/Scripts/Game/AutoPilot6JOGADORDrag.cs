using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot6JOGADORDrag
    {
        static readonly List<RaycastResult> hits = new List<RaycastResult>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => AutoPilot.RegisterMode("jogArrasta", Run);

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            player.vitals.godMode = true;
            if (t > 1f && pilot.Once("arrasta")) pilot.StartCoroutine(Steps(pilot, player));
            if (t > AutoPilot6JOGADOR.AutoPilotDuration() && pilot.Once("fim")) Game.session.Leave();
        }

        static ushort Id(string id) => Game.items.IndexOf(id);

        static IEnumerator Steps(AutoPilot pilot, PlayerAgent player)
        {
            InventoryModel model = player.inventory.model;
            InventoryModel.Grid hands = model.Page(InventoryPage.Hands);
            hands.items.Clear();
            model.equipment[(int)EquipSlot.Mod1] = new ItemStack(Id("mod_calibre"), 1);
            hands.Place(0, 0, false, new ItemStack(Id("mod_calibre"), 1));
            hands.Place(1, 0, false, new ItemStack(Id("mod_coracao"), 1));
            hands.Place(2, 0, false, new ItemStack(Id("mod_coracao"), 1));
            hands.Place(3, 0, false, new ItemStack(Id("mod_calibre"), 1));
            hands.Place(0, 1, false, new ItemStack(Id("mod_tiro_duplo"), 1));
            hands.Place(1, 1, false, new ItemStack(Id("mod_tiro_duplo"), 1));
            player.inventory.ServerSelect(0);
            player.stats.Recalculate(model);
            yield return new WaitForSeconds(0.5f);
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.8f);
            yield return Drag(pilot, At(0, 0), ViewIn(EquipSlot.Mod1), "arrasta_01_slot");
            Expect(pilot, ItemLevels.Level(model.equipment[(int)EquipSlot.Mod1]) == 2 && hands.IndexAt(0, 0) < 0, "arrastar para o espaço de melhoria junta: nível " + ItemLevels.Level(model.equipment[(int)EquipSlot.Mod1]));
            yield return new WaitForSeconds(0.15f);
            pilot.Shot("arrasta_02_depois");
            yield return Drag(pilot, At(1, 0), At(2, 0), "arrasta_03_mochila");
            hands.TryGetAt(2, 0, out GridItem heart);
            Expect(pilot, ItemLevels.Level(heart.stack) == 2 && hands.IndexAt(1, 0) < 0, "arrastar na mochila junta: nível " + ItemLevels.Level(heart.stack));
            hands.SetData(3, 0, 2);
            hands.Place(0, 0, false, new ItemStack(Id("mod_calibre"), 1));
            player.inventory.ServerSelect(1);
            player.inventory.ServerSelect(0);
            yield return new WaitForSeconds(0.5f);
            yield return Drag(pilot, At(0, 0), At(3, 0), "arrasta_04_recusa");
            Expect(pilot, hands.IndexAt(0, 0) >= 0 && hands.IndexAt(3, 0) >= 0, "níveis diferentes não juntam: \"" + Notice() + "\"");
            Click(At(0, 1), PointerEventData.InputButton.Right);
            yield return new WaitForSeconds(0.2f);
            pilot.Shot("arrasta_05_menu");
            bool pressed = Press("Juntar com outra igual");
            yield return new WaitForSeconds(0.5f);
            Expect(pilot, pressed && Count(hands, Id("mod_tiro_duplo")) == 1, "botão direito junta: sobrou " + Count(hands, Id("mod_tiro_duplo")));
            Hover(At(0, 1) ?? At(1, 1));
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("arrasta_06_dica");
            Game.ui.CloseAll();
        }

        static void Expect(AutoPilot pilot, bool right, string what) => AutoPilot6JOGADOR.Expect(pilot, right, what);

        static int Count(InventoryModel.Grid grid, ushort item)
        {
            int count = 0;
            for (int i = 0; i < grid.items.Count; i++)
            {
                if (grid.items[i].stack.item == item) count++;
            }
            return count;
        }

        static ItemView At(int x, int y)
        {
            foreach (ItemView view in Object.FindObjectsByType<ItemView>())
            {
                if (view.isActiveAndEnabled && view.screen != null && view.location.area == InventoryArea.Page && view.location.page == InventoryPage.Hands && view.location.x == x && view.location.y == y) return view;
            }
            return null;
        }

        static ItemView ViewIn(EquipSlot slot)
        {
            foreach (ItemView view in Object.FindObjectsByType<ItemView>())
            {
                if (view.isActiveAndEnabled && view.screen != null && view.location.area == InventoryArea.Equipment && view.location.slot == slot) return view;
            }
            return null;
        }

        internal static Vector2 Point(RectTransform rect) => RectTransformUtility.WorldToScreenPoint(InventoryUi.EventCamera(rect), rect.TransformPoint(rect.rect.center));

        internal static GameObject Hit(Vector2 position, out PointerEventData pointer)
        {
            pointer = new PointerEventData(EventSystem.current) { position = position, button = PointerEventData.InputButton.Left, clickCount = 1 };
            hits.Clear();
            EventSystem.current.RaycastAll(pointer, hits);
            if (hits.Count == 0) return null;
            pointer.pointerCurrentRaycast = hits[0];
            pointer.pointerPressRaycast = hits[0];
            return hits[0].gameObject;
        }

        static void Click(ItemView view, PointerEventData.InputButton button)
        {
            if (view == null) return;
            Click(view.rectTransform, button);
        }

        internal static bool Click(RectTransform target, PointerEventData.InputButton button)
        {
            GameObject hit = Hit(Point(target), out PointerEventData pointer);
            pointer.button = button;
            GameObject handler = hit != null ? ExecuteEvents.GetEventHandler<IPointerClickHandler>(hit) : null;
            if (handler == null) return false;
            ExecuteEvents.Execute(handler, pointer, ExecuteEvents.pointerClickHandler);
            return true;
        }

        static bool Press(string label)
        {
            foreach (UnityEngine.UI.Button button in Object.FindObjectsByType<UnityEngine.UI.Button>())
            {
                TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>();
                if (button.isActiveAndEnabled && text != null && text.text.StartsWith(label)) return Click((RectTransform)button.transform, PointerEventData.InputButton.Left);
            }
            return false;
        }

        static void Hover(ItemView view)
        {
            if (view == null) return;
            Hit(Point(view.rectTransform), out PointerEventData pointer);
            ExecuteEvents.Execute(view.gameObject, pointer, ExecuteEvents.pointerEnterHandler);
        }

        static string Notice()
        {
            foreach (TextMeshProUGUI label in Object.FindObjectsByType<TextMeshProUGUI>())
            {
                if (label.name == "Aviso" && label.isActiveAndEnabled) return label.text;
            }
            return string.Empty;
        }

        static IEnumerator Drag(AutoPilot pilot, ItemView from, ItemView to, string shot)
        {
            if (from == null || to == null)
            {
                Expect(pilot, false, shot + ": item fora da tela");
                yield break;
            }
            Vector2 start = Point(from.rectTransform);
            Vector2 target = Point(to.rectTransform);
            GameObject hit = Hit(start, out PointerEventData pointer);
            GameObject handler = hit != null ? ExecuteEvents.GetEventHandler<IBeginDragHandler>(hit) : null;
            if (handler == null) yield break;
            pointer.pressPosition = start;
            ExecuteEvents.Execute(handler, pointer, ExecuteEvents.beginDragHandler);
            for (int i = 1; i <= 6; i++)
            {
                Hit(Vector2.Lerp(start, target, i / 6f), out PointerEventData move);
                ExecuteEvents.Execute(handler, move, ExecuteEvents.dragHandler);
                yield return null;
            }
            pilot.Shot(shot);
            Hit(target, out PointerEventData end);
            ExecuteEvents.Execute(handler, end, ExecuteEvents.endDragHandler);
            yield return new WaitForSeconds(0.4f);
        }
    }
}
