using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class ContainerView : MonoBehaviour
    {
        InventoryScreen screen;
        TextMeshProUGUI title;
        TextMeshProUGUI info;
        TextMeshProUGUI emptyLabel;
        Button takeAllButton;
        RectTransform content;
        string shownTitle;
        float gridScale = 1f;

        public RectTransform rectTransform { get; private set; }
        public ScrollRect scroll { get; private set; }
        public GridView grid { get; private set; }
        public float preferredHeight => InventoryUi.headerHeight + 20f + grid.size.y * gridScale + 16f;

        public static ContainerView Create(RectTransform column, InventoryScreen owner, InventoryGridData data)
        {
            var view = column.gameObject.AddComponent<ContainerView>();
            view.screen = owner;
            view.Build(column, data);
            return view;
        }

        void Build(RectTransform column, InventoryGridData data)
        {
            rectTransform = column;
            title = InventoryUi.Header(column, "");
            title.overflowMode = TextOverflowModes.Ellipsis;
            var header = (RectTransform)title.transform.parent;
            UiKit.Stretch(title.rectTransform, UiTheme.padding + 2f, 280f, 0f, 0f);
            info = UiKit.Label(header, "Nota", "", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Right);
            info.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(info.rectTransform, UiTheme.padding, 148f, 0f, 0f);
            takeAllButton = UiKit.Button(header, "PegarTudo", "Pegar tudo", () => screen.TakeAll(), UiTheme.smallSize);
            UiKit.Place((RectTransform)takeAllButton.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-6f, 0f), new Vector2(130f, 32f));
            UiKit.Outline((RectTransform)takeAllButton.transform, InventoryUi.WithAlpha(UiTheme.accent, 0.6f), 1f);
            scroll = InventoryUi.ScrollArea(column, "Rolagem", out content);
            UiKit.Stretch((RectTransform)scroll.transform, 10f, 8f, InventoryUi.headerHeight + 10f, 10f);
            grid = GridView.Create(content, "Grade", screen, data, InventoryArea.Container, InventoryPage.Hands);
            grid.rectTransform.anchoredPosition = new Vector2(8f, -8f);
            emptyLabel = UiKit.Label(scroll.viewport, "Vazio", "Vazio", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Stretch(emptyLabel.rectTransform);
        }

        public void Measure()
        {
            float room = scroll.viewport.rect.width - 16f;
            gridScale = room > 1f && grid.size.x > room ? room / grid.size.x : 1f;
            if (!Mathf.Approximately(grid.rectTransform.localScale.x, gridScale)) grid.rectTransform.localScale = new Vector3(gridScale, gridScale, 1f);
        }

        public void Render(string heading)
        {
            if (shownTitle != heading)
            {
                shownTitle = heading;
                title.text = heading;
            }
            InventoryGridData data = grid.data;
            grid.Render();
            content.sizeDelta = new Vector2(0f, grid.size.y * gridScale + 16f);
            int count = data.itemCount;
            InventoryUi.SetText(info, data.usedCells + "/" + data.width * data.height + " casas");
            InventoryUi.SetInteractable(takeAllButton, count > 0);
            bool empty = count == 0;
            if (emptyLabel.enabled != empty) emptyLabel.enabled = empty;
        }

        public void Release()
        {
            grid.ReleaseAll();
        }
    }
}
