using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class NearbyView : MonoBehaviour
    {
        TextMeshProUGUI info;
        TextMeshProUGUI emptyLabel;
        RectTransform content;

        public RectTransform rectTransform { get; private set; }
        public ScrollRect scroll { get; private set; }
        public GridView grid { get; private set; }

        public static NearbyView Create(RectTransform column, InventoryScreen owner, InventoryGridData data)
        {
            var view = column.gameObject.AddComponent<NearbyView>();
            view.Build(column, owner, data);
            return view;
        }

        void Build(RectTransform column, InventoryScreen owner, InventoryGridData data)
        {
            rectTransform = column;
            TextMeshProUGUI header = InventoryUi.Header(column, "Por perto");
            info = InventoryUi.HeaderNote((RectTransform)header.transform.parent, "", UiTheme.textDim);
            scroll = InventoryUi.ScrollArea(column, "Chao", out content);
            UiKit.Stretch((RectTransform)scroll.transform, 10f, 8f, InventoryUi.headerHeight + 10f, 10f);
            grid = GridView.Create(content, "Grade", owner, data, InventoryArea.Ground, InventoryPage.Hands);
            grid.rectTransform.anchoredPosition = new Vector2(8f, -8f);
            emptyLabel = UiKit.Label(scroll.viewport, "Vazio", "Nada no chão aqui perto.\nArraste um item para cá para largar.", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Stretch(emptyLabel.rectTransform, 40f, 40f, 0f, 0f);
        }

        public int VisibleRows()
        {
            float height = scroll.viewport.rect.height - 16f + UiTheme.slotSpacing;
            return Mathf.Clamp(Mathf.FloorToInt(height / InventoryUi.pitch), 3, 32);
        }

        public void Render()
        {
            grid.Render();
            content.sizeDelta = new Vector2(0f, grid.size.y + 16f);
            int count = grid.data.itemCount;
            InventoryUi.SetText(info, count == 0 ? "no chão, até 3 m" : count == 1 ? "1 item no chão" : count + " itens no chão");
            bool empty = count == 0;
            if (emptyLabel.enabled != empty) emptyLabel.enabled = empty;
        }
    }
}
