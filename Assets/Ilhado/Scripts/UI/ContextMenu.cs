using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public class ContextMenu : MonoBehaviour, IPointerDownHandler
    {
        const float width = 260f;
        const float titleHeight = 38f;
        const float itemHeight = 36f;
        const float hintHeight = 44f;

        readonly List<Button> buttons = new List<Button>();
        readonly List<TextMeshProUGUI> labels = new List<TextMeshProUGUI>();
        readonly List<Action> actions = new List<Action>();
        RectTransform layer;
        RectTransform panel;
        Image accent;
        TextMeshProUGUI title;
        TextMeshProUGUI hint;
        Camera eventCamera;
        int count;

        public bool isOpen { get; private set; }

        public static ContextMenu Create(RectTransform layer)
        {
            Image blocker = UiKit.Panel(layer, "MenuContexto", new Color(0f, 0f, 0f, 0f));
            UiKit.Stretch(blocker.rectTransform);
            var menu = blocker.gameObject.AddComponent<ContextMenu>();
            menu.Setup(layer, blocker.rectTransform);
            return menu;
        }

        void Setup(RectTransform parent, RectTransform root)
        {
            layer = parent;
            Image background = UiKit.Panel(root, "Painel", new Color(0.06f, 0.065f, 0.075f, 0.98f));
            panel = background.rectTransform;
            panel.anchorMin = new Vector2(0.5f, 0.5f);
            panel.anchorMax = new Vector2(0.5f, 0.5f);
            panel.pivot = new Vector2(0f, 1f);
            panel.sizeDelta = new Vector2(width, titleHeight);
            accent = UiKit.Panel(panel, "Faixa", UiTheme.accent, false);
            accent.rectTransform.anchorMin = new Vector2(0f, 0f);
            accent.rectTransform.anchorMax = new Vector2(0f, 1f);
            accent.rectTransform.pivot = new Vector2(0f, 0.5f);
            accent.rectTransform.anchoredPosition = Vector2.zero;
            accent.rectTransform.sizeDelta = new Vector2(3f, 0f);
            InventoryUi.Frame(panel, UiTheme.border, 2f);
            title = UiKit.Label(panel, "Titulo", "", UiTheme.smallSize, UiTheme.text);
            title.fontStyle = FontStyles.Bold;
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.overflowMode = TextOverflowModes.Ellipsis;
            UiKit.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -2f), new Vector2(width - 28f, titleHeight - 4f));
            Image line = UiKit.Panel(panel, "Linha", UiTheme.border, false);
            UiKit.Place(line.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(10f, -titleHeight + 1f), new Vector2(width - 20f, 1f));
            hint = UiKit.Label(panel, "DicaTeclas", "", UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.Left);
            hint.richText = true;
            gameObject.SetActive(false);
        }

        public void Begin(string heading, Color color)
        {
            count = 0;
            actions.Clear();
            title.text = heading;
            title.color = color;
            accent.color = color;
            hint.text = "";
        }

        public void SetHint(string text)
        {
            hint.text = text;
        }

        public void Add(string text, Action action)
        {
            if (count >= buttons.Count) CreateButton();
            labels[count].text = text;
            actions.Add(action);
            count++;
        }

        void CreateButton()
        {
            int index = buttons.Count;
            Button button = UiKit.Button(panel, "Opcao", "", () => Choose(index), UiTheme.smallSize);
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(1f, 1f, 1f, 0f);
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.1f);
            colors.selectedColor = new Color(1f, 1f, 1f, 0f);
            colors.pressedColor = InventoryUi.WithAlpha(UiTheme.accent, 0.35f);
            button.colors = colors;
            var navigation = new Navigation { mode = Navigation.Mode.None };
            button.navigation = navigation;
            TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>();
            label.alignment = TextAlignmentOptions.Left;
            UiKit.Stretch(label.rectTransform, 18f, 10f, 0f, 0f);
            buttons.Add(button);
            labels.Add(label);
        }

        public void Show(Vector2 screenPosition)
        {
            if (count == 0)
            {
                Close();
                return;
            }
            for (int i = 0; i < buttons.Count; i++)
            {
                bool active = i < count;
                if (buttons[i].gameObject.activeSelf != active) buttons[i].gameObject.SetActive(active);
                if (!active) continue;
                UiKit.Place((RectTransform)buttons[i].transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(4f, -titleHeight - 4f - i * itemHeight), new Vector2(width - 8f, itemHeight - 2f));
            }
            bool hinted = hint.text.Length > 0;
            hint.enabled = hinted;
            if (hinted) UiKit.Place(hint.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -titleHeight - 6f - count * itemHeight), new Vector2(width - 30f, hintHeight - 4f));
            panel.sizeDelta = new Vector2(width, titleHeight + 10f + count * itemHeight + (hinted ? hintHeight : 0f));
            isOpen = true;
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            transform.SetAsLastSibling();
            if (eventCamera == null) eventCamera = InventoryUi.EventCamera(layer);
            if (InventoryUi.ScreenToLocal(layer, screenPosition, eventCamera, out Vector2 local)) InventoryUi.PlacePopup(panel, layer, local, new Vector2(4f, 4f));
        }

        void Choose(int index)
        {
            Action action = index < actions.Count ? actions[index] : null;
            Close();
            if (action != null) action();
        }

        public void Close()
        {
            if (!isOpen) return;
            isOpen = false;
            actions.Clear();
            gameObject.SetActive(false);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.pointerCurrentRaycast.gameObject == gameObject) Close();
        }
    }
}
