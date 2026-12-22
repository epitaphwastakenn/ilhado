using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public enum ScreenTab
    {
        Inventory,
        Crafting,
        Group,
        Map
    }

    [NoAutoStaticsCleanup]
    public class ScreenTabs : MonoBehaviour
    {
        public const float height = 62f;
        const float side = 22f;
        const float capHeight = 26f;

        public static readonly Color backdrop = new Color(0.03f, 0.036f, 0.045f, 0.975f);

        static readonly string[] names = { "Inventário", "Fabricação", "Grupo", "Mapa" };
        static readonly GameButton[] keys = { GameButton.Inventory, GameButton.Inventory, GameButton.Group, GameButton.Map };

        readonly InventoryUi.TabButton[] tabs = new InventoryUi.TabButton[4];
        readonly Image[] caps = new Image[4];
        readonly TextMeshProUGUI[] capLabels = new TextMeshProUGUI[4];
        UiRoot root;
        UiCoins coins;
        int shownBindings = -1;

        public static ScreenTabs Create(RectTransform host, UiRoot owner, ScreenTab selected)
        {
            Image bar = UiKit.Panel(host, "Abas", new Color(0.055f, 0.065f, 0.08f, 0.98f));
            RectTransform rect = UiCoreStyle.Top(bar.rectTransform, height);
            UiCoreStyle.Bottom(UiKit.Panel(rect, "Linha", UiTheme.border, false).rectTransform, 1f);
            var view = bar.gameObject.AddComponent<ScreenTabs>();
            view.root = owner;
            view.Build(rect);
            view.Select(selected);
            return view;
        }

        void Build(RectTransform rect)
        {
            for (int i = 0; i < tabs.Length; i++)
            {
                ScreenTab target = (ScreenTab)i;
                tabs[i] = InventoryUi.Tab(rect, names[i], () => root.ShowTab(target), UiTheme.bodySize);
                tabs[i].label.alignment = TextAlignmentOptions.Left;
                UiKit.Stretch(tabs[i].label.rectTransform, side, 0f, 0f, 0f);
                if (i == (int)ScreenTab.Crafting) continue;
                caps[i] = UiCoreStyle.KeyCap(tabs[i].rect, out capLabels[i]);
                capLabels[i].color = UiTheme.textDim;
            }
            Button close = UiCoreStyle.IconButton(rect, "Fechar", UiIcon.Close, Close, 20f);
            UiCoreStyle.Paint(close, Color.clear, UiTheme.rowHover);
            var right = new Vector2(1f, 0.5f);
            UiKit.Place((RectTransform)close.transform, right, right, new Vector2(-14f, 0f), new Vector2(UiTheme.buttonHeight, UiTheme.buttonHeight));
            coins = UiCoins.Create(rect);
            UiKit.Place(coins.rect, right, right, new Vector2(-78f, 0f), coins.rect.sizeDelta);
        }

        void Close()
        {
            var screen = GetComponentInParent<UiScreen>();
            if (screen != null) screen.Close();
        }

        void Arrange()
        {
            shownBindings = GameInput.bindingsVersion;
            float x = 16f;
            for (int i = 0; i < tabs.Length; i++)
            {
                float width = side * 2f + UiCoreStyle.Measure(tabs[i].label, names[i]).x;
                if (caps[i] != null)
                {
                    string key = GameInput.KeyLabel(keys[i]);
                    capLabels[i].text = key;
                    float capWidth = Mathf.Max(capHeight, UiCoreStyle.Measure(capLabels[i], key).x + 14f);
                    var left = new Vector2(0f, 0.5f);
                    UiKit.Place(caps[i].rectTransform, left, left, new Vector2(width - side + 10f, 0f), new Vector2(capWidth, capHeight));
                    width += capWidth + 10f;
                }
                UiKit.Place(tabs[i].rect, Vector2.zero, Vector2.zero, new Vector2(x, 0f), new Vector2(width, height));
                x += width + UiTheme.gapTiny;
            }
        }

        public void Select(ScreenTab selected)
        {
            for (int i = 0; i < tabs.Length; i++) tabs[i].SetSelected(i == (int)selected);
        }

        public void Refresh()
        {
            if (shownBindings != GameInput.bindingsVersion) Arrange();
            RefreshCoins();
        }

        public void RefreshCoins() => coins.Refresh();
    }
}
