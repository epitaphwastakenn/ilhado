using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class EquipmentView
    {
        const float badgeHeight = 44f;

        Image setBadge;
        TextMeshProUGUI setName;
        Image[] setPips;
        InventoryHover setHover;
        ClothingSet shownSet;
        ItemStack[] shownEquipment;

        void BuildSetBadge(RectTransform frame)
        {
            setBadge = UiKit.Panel(frame, "Conjunto", new Color(0.03f, 0.05f, 0.08f, 0.62f), false);
            UiKit.Place(setBadge.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(frame.sizeDelta.x, badgeHeight));
            setBadge.raycastTarget = true;
            setName = UiKit.Label(setBadge.rectTransform, "Nome", string.Empty, UiTheme.tinySize, UiTheme.accent, TextAlignmentOptions.Top);
            setName.fontStyle = FontStyles.Bold;
            UiKit.Stretch(setName.rectTransform, 4f, 4f, 6f, 0f);
            setPips = new Image[4];
            for (int i = 0; i < setPips.Length; i++)
            {
                setPips[i] = UiKit.Panel(setBadge.rectTransform, "Peca" + i, UiTheme.good, false);
                UiKit.Place(setPips[i].rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2((i - 1.5f) * 26f, 9f), new Vector2(22f, 5f));
            }
            setHover = InventoryHover.Attach(setBadge.gameObject, 0);
            setHover.entered = (source, eventData) => ShowSetTip(eventData.position);
            setHover.exited = source => screen.HideTooltip(source);
            setBadge.gameObject.SetActive(false);
        }

        void ShowSetTip(Vector2 position)
        {
            if (shownSet != null) screen.ShowTip(setHover, InventoryText.SetTip(shownSet, shownEquipment), UiTheme.accent, position);
        }

        public void HoverSet() => ShowSetTip(RectTransformUtility.WorldToScreenPoint(InventoryUi.EventCamera(body), setBadge.rectTransform.position));

        void ShowSet(ItemStack[] equipment)
        {
            shownSet = null;
            shownEquipment = equipment;
            int most = ClothingSets.halfPieces - 1;
            foreach (ClothingSet set in ClothingSets.all)
            {
                int worn = ClothingSets.Worn(set, equipment);
                if (worn <= most) continue;
                most = worn;
                shownSet = set;
            }
            setBadge.gameObject.SetActive(shownSet != null);
            if (shownSet == null) return;
            InventoryUi.SetText(setName, shownSet.name);
            for (int i = 0; i < setPips.Length; i++) setPips[i].color = i < most ? UiTheme.good : new Color(1f, 1f, 1f, 0.16f);
        }
    }
}
