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

        public static readonly Color backdrop = new Color(0.03f, 0.036f, 0.045f, 0.975f);

        static readonly string[] names = { "Inventário", "Fabricação", "Grupo", "Mapa" };
        static readonly GameButton[] keys = { GameButton.Inventory, GameButton.Inventory, GameButton.Group, GameButton.Map };

        readonly InventoryUi.TabButton[] tabs = new InventoryUi.TabButton[4];
        UiRoot root;
        TextMeshProUGUI coins;
        TextMeshProUGUI closeNote;
        ushort coinItem;

        public static ScreenTabs Create(RectTransform host, UiRoot owner, ScreenTab selected)
        {
            Image bar = UiKit.Panel(host, "Abas", new Color(0.055f, 0.065f, 0.08f, 0.98f));
            RectTransform rect = bar.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, height);
            Image line = UiKit.Panel(rect, "Linha", UiTheme.border, false);
            line.rectTransform.anchorMin = Vector2.zero;
            line.rectTransform.anchorMax = new Vector2(1f, 0f);
            line.rectTransform.pivot = new Vector2(0.5f, 0f);
            line.rectTransform.sizeDelta = new Vector2(0f, 1f);
            var view = bar.gameObject.AddComponent<ScreenTabs>();
            view.root = owner;
            view.Build(rect);
            view.Select(selected);
            return view;
        }

        void Build(RectTransform rect)
        {
            float x = 24f;
            for (int i = 0; i < tabs.Length; i++)
            {
                ScreenTab target = (ScreenTab)i;
                tabs[i] = InventoryUi.Tab(rect, names[i], () => root.ShowTab(target), UiTheme.bodySize + 3f);
                float width = 190f;
                UiKit.Place(tabs[i].rect, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(x, 0f), new Vector2(width, height));
                x += width + 6f;
            }
            coins = UiKit.Label(rect, "Moedas", "", UiTheme.bodySize, InventoryUi.coinColor, TextAlignmentOptions.Right);
            coins.fontStyle = FontStyles.Bold;
            coins.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Place(coins.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-224f, 0f), new Vector2(300f, 34f));
            closeNote = UiKit.Label(rect, "Fechar", "", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Right);
            closeNote.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Place(closeNote.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-26f, 0f), new Vector2(180f, 30f));
        }

        public void Select(ScreenTab selected)
        {
            for (int i = 0; i < tabs.Length; i++) tabs[i].SetSelected(i == (int)selected);
        }

        public void Refresh()
        {
            string dim = InventoryUi.Hex(UiTheme.textDim);
            for (int i = 0; i < tabs.Length; i++)
            {
                bool keyed = i != (int)ScreenTab.Crafting;
                InventoryUi.SetText(tabs[i].label, keyed ? names[i] + "  <size=15><color=" + dim + ">" + GameInput.KeyLabel(keys[i]) + "</color></size>" : names[i]);
            }
            InventoryUi.SetText(closeNote, "<b>Esc</b> fecha");
            RefreshCoins();
        }

        public void RefreshCoins()
        {
            if (coinItem == 0 && Game.items != null) coinItem = Game.items.IndexOf("coin");
            InventoryUi.SetText(coins, "● " + InventoryUi.Coins(InventoryBridge.Count(InventoryBridge.LocalInventory(), coinItem)));
        }
    }
}
