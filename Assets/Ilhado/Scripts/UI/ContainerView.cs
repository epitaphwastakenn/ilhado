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

        public ScrollRect scroll { get; private set; }
        public GridView grid { get; private set; }

        public static ContainerView Create(RectTransform parent, InventoryScreen owner, InventoryGridData data)
        {
            RectTransform rect = UiKit.CreateRect("Recipiente", parent);
            UiKit.Stretch(rect);
            var view = rect.gameObject.AddComponent<ContainerView>();
            view.screen = owner;
            view.Build(rect, data);
            return view;
        }

        void Build(RectTransform rect, InventoryGridData data)
        {
            title = InventoryUi.Text(rect, "", UiTheme.headerSize, UiTheme.text, new Vector2(UiTheme.padding, -10f), new Vector2(400f, 34f));
            title.fontStyle = FontStyles.Bold;
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.overflowMode = TextOverflowModes.Ellipsis;
            info = InventoryUi.Text(rect, "", UiTheme.smallSize, UiTheme.textDim, new Vector2(UiTheme.padding, -44f), new Vector2(400f, 24f));
            info.textWrappingMode = TextWrappingModes.NoWrap;
            takeAllButton = UiKit.Button(rect, "PegarTudo", "Pegar tudo", () => screen.TakeAll(), UiTheme.smallSize);
            UiKit.Place((RectTransform)takeAllButton.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-UiTheme.padding, -16f), new Vector2(150f, 40f));
            scroll = InventoryUi.ScrollArea(rect, "Rolagem", out content);
            UiKit.Stretch((RectTransform)scroll.transform, UiTheme.padding, UiTheme.padding - 4f, 80f, UiTheme.padding);
            grid = GridView.Create(content, "Grade", screen, data, InventoryArea.Container, InventoryPage.Hands);
            grid.rectTransform.anchoredPosition = new Vector2(8f, -8f);
            emptyLabel = UiKit.Label(rect, "Vazio", "Vazio", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(emptyLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 24f), new Vector2(400f, 26f));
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
            content.sizeDelta = new Vector2(0f, grid.size.y + 16f);
            int count = data.itemCount;
            InventoryUi.SetText(info, InventoryText.Size(data.width, data.height) + " · " + (count == 1 ? "1 item" : count + " itens") + " · " + data.usedCells + "/" + data.width * data.height + " casas");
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
