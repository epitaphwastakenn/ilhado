using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ilhado
{
    public enum DropKind
    {
        None,
        Grid,
        Equipment,
        Hotbar,
        Ground
    }

    public struct DropPlan
    {
        public DropKind kind;
        public GridView grid;
        public InventorySlot slot;
        public int x;
        public int y;
        public int width;
        public int height;
        public bool valid;
        public bool merge;
        public int level;
        public bool rotated;
        public string refusal;
    }

    public class DragController : MonoBehaviour
    {
        InventoryScreen screen;
        RectTransform layer;
        ItemView ghost;
        TextMeshProUGUI hint;
        RectTransform hintPlate;
        ItemView sourceView;
        GameObject lastHit;
        GridView previewGrid;
        InventorySlot previewSlot;
        DropPlan plan;
        Vector2 pointer;
        Vector2 hintAnchor;
        bool sourceRotated;

        public bool isDragging { get; private set; }
        public InventoryRef source { get; private set; }
        public ItemStack stack { get; private set; }
        public int amount { get; private set; }
        public bool rotated { get; private set; }
        public int sourceIndex { get; private set; }

        public void Initialize(InventoryScreen owner, RectTransform dragLayer)
        {
            screen = owner;
            layer = dragLayer;
            ghost = ItemView.Create(layer, "Arrastando");
            ghost.SetGhost();
            var center = new Vector2(0.5f, 0.5f);
            ghost.rectTransform.anchorMin = center;
            ghost.rectTransform.anchorMax = center;
            ghost.rectTransform.pivot = center;
            ghost.gameObject.SetActive(false);
            hintPlate = UiKit.Panel(layer, "DicaArraste", UiTheme.panelSolid, false).rectTransform;
            hintPlate.anchorMin = center;
            hintPlate.anchorMax = center;
            hintPlate.pivot = center;
            hint = UiKit.Label(hintPlate, "Texto", "", UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Center);
            hint.fontStyle = FontStyles.Bold;
            hint.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(hint.rectTransform);
            hintPlate.gameObject.SetActive(false);
        }

        public bool Begin(ItemView view, PointerEventData eventData, bool half)
        {
            if (isDragging || view == null || eventData.button != PointerEventData.InputButton.Left) return false;
            if (!screen.TryGetStack(view.location, out ItemStack found, out bool foundRotated, out int index)) return false;
            stack = found;
            amount = half && found.amount > 1 ? found.amount / 2 : found.amount;
            source = view.location;
            sourceView = view;
            sourceRotated = foundRotated;
            rotated = foundRotated;
            sourceIndex = index;
            isDragging = true;
            view.SetDimmed(true);
            pointer = eventData.position;
            ghost.gameObject.SetActive(true);
            ghost.transform.SetAsLastSibling();
            hintPlate.SetAsLastSibling();
            BindGhost();
            Track(eventData.pointerCurrentRaycast.gameObject);
            Sfx.Play(SfxId.UiMove, 0.35f);
            return true;
        }

        public void Drag(PointerEventData eventData)
        {
            if (!isDragging) return;
            pointer = eventData.position;
            MoveGhost();
            Track(eventData.pointerCurrentRaycast.gameObject);
        }

        public void End(PointerEventData eventData)
        {
            if (!isDragging) return;
            pointer = eventData.position;
            Track(eventData.pointerCurrentRaycast.gameObject);
            DropPlan final = plan;
            Finish();
            Apply(final);
        }

        public void Cancel()
        {
            if (isDragging) Finish();
        }

        public void Tick()
        {
            if (!isDragging) return;
            if (sourceView == null || !sourceView.isActiveAndEnabled)
            {
                Finish();
                return;
            }
            if (GameInput.RawPressed(GameButton.Reload) || GameInput.RawPressed(GameButton.Rotate)) Rotate();
            screen.AutoScroll(pointer);
        }

        void Rotate()
        {
            Vector2Int size = InventoryRules.Footprint(stack, false);
            if (size.x == size.y) return;
            rotated = !rotated;
            BindGhost();
            Track(lastHit);
            Sfx.Play(SfxId.UiMove, 0.3f, 1.25f);
        }

        void BindGhost()
        {
            Vector2Int size = InventoryRules.Footprint(stack, rotated);
            ghost.Bind(source, stack.WithAmount(amount), rotated, new Vector2(GridView.Extent(size.x), GridView.Extent(size.y)));
            ghost.SetHotkey(0);
            MoveGhost();
        }

        void MoveGhost()
        {
            if (!InventoryUi.ScreenToLocal(layer, pointer, screen.uiCamera, out Vector2 local)) return;
            ghost.rectTransform.anchoredPosition = local;
            float half = ghost.rectTransform.sizeDelta.y * 0.5f;
            hintAnchor = local + new Vector2(0f, -half - 24f);
            PlaceHint();
        }

        void PlaceHint()
        {
            float room = Mathf.Max(0f, (layer.rect.width - hintPlate.sizeDelta.x) * 0.5f - 8f);
            float middle = layer.rect.center.x;
            hintPlate.anchoredPosition = new Vector2(Mathf.Clamp(hintAnchor.x, middle - room, middle + room), hintAnchor.y);
        }

        void Track(GameObject hit)
        {
            lastHit = hit;
            plan = Evaluate(hit);
            ShowPlan();
        }

        DropPlan Evaluate(GameObject hit)
        {
            var result = new DropPlan { kind = DropKind.None, rotated = rotated };
            if (hit == null) return result;
            if (hit == screen.groundTarget)
            {
                result.kind = DropKind.Ground;
                result.valid = source.area != InventoryArea.Ground;
                return result;
            }
            InventorySlot slot = hit.GetComponentInParent<InventorySlot>();
            if (slot != null)
            {
                result.slot = slot;
                if (slot.isHotbar)
                {
                    result.kind = DropKind.Hotbar;
                    result.valid = !stack.isEmpty && source.area != InventoryArea.Container && source.area != InventoryArea.Ground && InventoryModel.CanUseKey(stack.definition, slot.hotkey, out string refusal);
                    return result;
                }
                result.kind = DropKind.Equipment;
                result.valid = screen.CanEquipTo(source, stack, slot.slot);
                result.level = result.valid && ItemLevels.CanFuse(slot.stack, stack) ? ItemLevels.Level(stack) + 1 : 0;
                return result;
            }
            GridView grid = hit.GetComponentInParent<GridView>();
            if (grid == null && hit.GetComponentInParent<NearbyView>() != null)
            {
                result.kind = DropKind.Ground;
                result.valid = source.area != InventoryArea.Ground;
                return result;
            }
            if (grid == null || !grid.data.exists) return result;
            InventoryGridData data = grid.data;
            result.kind = DropKind.Grid;
            result.grid = grid;
            int ignore = SameGrid(grid) && amount >= stack.amount ? sourceIndex : -1;
            if (grid.TryGetCell(pointer, screen.uiCamera, out Vector2Int cell))
            {
                int under = data.EntryAt(cell.x, cell.y);
                if (under >= 0 && under != ignore && !(grid.area == InventoryArea.Ground && source.area == InventoryArea.Ground) && data.TryGet(under, out InventoryEntry entry) && InventoryRules.CanCombine(entry.stack, stack))
                {
                    result.merge = true;
                    result.level = ItemLevels.CanFuse(entry.stack, stack) ? ItemLevels.Level(stack) + 1 : 0;
                    result.x = entry.x;
                    result.y = entry.y;
                    result.width = entry.width;
                    result.height = entry.height;
                    result.rotated = entry.rotated;
                    result.valid = screen.CanPlaceInto(source, grid);
                    return result;
                }
                if (under >= 0 && under != ignore && grid.area != InventoryArea.Ground && data.TryGet(under, out InventoryEntry other) && ItemLevels.SameMod(stack.definition, other.stack, stack)) result.refusal = ItemLevels.Refusal(stack.definition, other.stack, stack);
            }
            Vector2Int size = InventoryRules.Footprint(stack, rotated);
            Vector2Int topLeft = grid.TopLeftFor(pointer, screen.uiCamera, size.x, size.y);
            result.x = topLeft.x;
            result.y = topLeft.y;
            result.width = size.x;
            result.height = size.y;
            result.valid = data.CanPlace(topLeft.x, topLeft.y, size.x, size.y, ignore) && screen.CanPlaceInto(source, grid);
            if (!result.valid && grid.area == InventoryArea.Ground && source.area != InventoryArea.Ground) result.kind = DropKind.Ground;
            if (result.kind == DropKind.Ground)
            {
                result.valid = true;
                result.grid = null;
            }
            return result;
        }

        bool SameGrid(GridView grid)
        {
            if (grid.area != InventoryArea.Page) return source.area == grid.area;
            return source.area == InventoryArea.Page && source.page == grid.page;
        }

        void ShowPlan()
        {
            if (previewGrid != null && previewGrid != plan.grid)
            {
                previewGrid.HidePreview();
                previewGrid = null;
            }
            if (previewSlot != null && previewSlot != plan.slot)
            {
                previewSlot.SetDropState(0);
                previewSlot = null;
            }
            string text = "";
            Color color = UiTheme.text;
            switch (plan.kind)
            {
                case DropKind.Grid:
                    previewGrid = plan.grid;
                    plan.grid.ShowPreview(plan.x, plan.y, plan.width, plan.height, plan.valid);
                    if (plan.merge)
                    {
                        text = plan.level > 0 ? "Juntar: nível " + plan.level : "Juntar";
                        color = UiTheme.good;
                    }
                    else if (plan.grid.area == InventoryArea.Ground && source.area != InventoryArea.Ground)
                    {
                        text = "Largar no chão";
                        color = UiTheme.accent;
                    }
                    else if (!plan.valid && plan.refusal != null)
                    {
                        text = plan.refusal;
                        color = UiTheme.bad;
                    }
                    break;
                case DropKind.Equipment:
                    previewSlot = plan.slot;
                    plan.slot.SetDropState(plan.valid ? 1 : 2);
                    text = plan.valid ? plan.level > 0 ? "Juntar: nível " + plan.level : plan.slot.stack.isEmpty ? "Equipar" : "Trocar" : "Não serve aqui";
                    color = plan.valid ? UiTheme.good : UiTheme.bad;
                    break;
                case DropKind.Hotbar:
                    previewSlot = plan.slot;
                    plan.slot.SetDropState(plan.valid ? 1 : 2);
                    text = plan.slot.caption;
                    color = plan.valid ? UiTheme.accent : UiTheme.bad;
                    break;
                case DropKind.Ground:
                    text = plan.valid ? "Largar no chão" : "Já está no chão";
                    color = plan.valid ? UiTheme.accent : UiTheme.bad;
                    break;
            }
            InventoryUi.SetText(hint, text);
            hint.color = color;
            bool show = text.Length > 0;
            if (hintPlate.gameObject.activeSelf != show) hintPlate.gameObject.SetActive(show);
            if (!show) return;
            hintPlate.sizeDelta = new Vector2(Mathf.Ceil(hint.GetPreferredValues(text).x) + 20f, 28f);
            PlaceHint();
        }

        void Apply(DropPlan target)
        {
            switch (target.kind)
            {
                case DropKind.Grid:
                    if (!target.valid)
                    {
                        screen.Feedback(target.refusal ?? "Não cabe aqui", true);
                        return;
                    }
                    InventoryRef destination = target.grid.Ref(target.x, target.y);
                    if (destination.Equals(source) && target.rotated == sourceRotated) return;
                    screen.RequestMove(source, destination, target.rotated, amount);
                    return;
                case DropKind.Equipment:
                    if (!target.valid)
                    {
                        screen.Feedback("Esse item não vai nesse espaço", true);
                        return;
                    }
                    screen.RequestMove(source, InventoryRef.AtEquip(target.slot.slot), false, amount);
                    return;
                case DropKind.Hotbar:
                    if (target.valid) screen.RequestBind(target.slot.hotkey, stack.item);
                    else screen.Feedback(source.area == InventoryArea.Container || source.area == InventoryArea.Ground || InventoryModel.CanUseKey(stack.definition, target.slot.hotkey, out string reason) ? "Pegue o item antes de criar o atalho" : reason, true);
                    return;
                case DropKind.Ground:
                    if (target.valid) screen.RequestDrop(source, amount);
                    return;
            }
        }

        void Finish()
        {
            isDragging = false;
            if (sourceView != null) sourceView.SetDimmed(false);
            sourceView = null;
            lastHit = null;
            if (ghost != null && ghost.gameObject.activeSelf) ghost.gameObject.SetActive(false);
            if (hintPlate != null && hintPlate.gameObject.activeSelf) hintPlate.gameObject.SetActive(false);
            if (previewGrid != null) previewGrid.HidePreview();
            if (previewSlot != null) previewSlot.SetDropState(0);
            previewGrid = null;
            previewSlot = null;
            plan = default;
        }
    }
}
