using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class HudWeapon
    {
        Image crystalTrack;
        Image crystalFill;
        int shownCrystal = -1;

        void BuildCrystal()
        {
            crystalTrack = UiKit.Bar(panel, "Cristal", OverCrystal.glow, out crystalFill);
            UiKit.Stretch(crystalFill.rectTransform);
            RectTransform line = crystalTrack.rectTransform;
            line.anchorMin = new Vector2(0f, 1f);
            line.anchorMax = new Vector2(1f, 1f);
            line.pivot = new Vector2(0.5f, 1f);
            line.anchoredPosition = new Vector2(0f, -nameHeight - 1f);
            line.sizeDelta = new Vector2(-32f, 4f);
            crystalTrack.gameObject.SetActive(false);
        }

        void ShowCrystal(WeaponController weapon)
        {
            bool show = weapon.hasCrystal;
            if (crystalTrack.gameObject.activeSelf != show) crystalTrack.gameObject.SetActive(show);
            if (!show)
            {
                shownCrystal = -1;
                return;
            }
            int wear = weapon.crystalWorn;
            if (wear == shownCrystal) return;
            shownCrystal = wear;
            crystalFill.fillAmount = OverCrystal.Left01(wear);
            crystalFill.color = OverCrystal.Tone(wear);
        }
    }
}
