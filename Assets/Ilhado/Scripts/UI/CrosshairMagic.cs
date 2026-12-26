using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class Crosshair
    {
        const float pipGap = 17f;
        const float pipDrop = -30f;

        RectTransform pipRoot;
        CanvasGroup pipGroup;
        RectTransform[] pips;
        Image[] pipFills;
        float[] pipPop;
        int pipsLit;

        void BuildPips()
        {
            pipRoot = UiKit.CreateRect("Lumes", center);
            UiKit.Place(pipRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, pipDrop), Vector2.zero);
            pipGroup = pipRoot.gameObject.AddComponent<CanvasGroup>();
            pipGroup.alpha = 0f;
            pips = new RectTransform[MagicRules.maxOrbs];
            pipFills = new Image[MagicRules.maxOrbs];
            pipPop = new float[MagicRules.maxOrbs];
            for (int i = 0; i < pips.Length; i++)
            {
                pips[i] = UiKit.CreateRect("Lume" + i, pipRoot);
                UiKit.Place(pips[i], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2((i - 1) * pipGap, i == 1 ? -3f : 0f), Vector2.zero);
                pips[i].localRotation = Quaternion.Euler(0f, 0f, 45f);
                Image back = UiKit.Panel(pips[i], "Fundo", shadow, false);
                UiKit.Place(back.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10f, 10f));
                pipFills[i] = UiKit.Panel(pips[i], "Luz", Color.white, false);
                UiKit.Place(pipFills[i].rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(7f, 7f));
            }
        }

        void ShowPips(WeaponController weapon, WeaponDefinition definition, float dt)
        {
            bool magical = definition != null && definition.isMagic;
            bool shows = magical && weapon.isWeaving && (definition.magic != MagicKind.Lume || weapon.magic01 > 0.05f);
            float alpha = Mathf.MoveTowards(pipGroup.alpha, shows ? 1f : 0f, dt * (shows ? 9f : 5f));
            if (!Mathf.Approximately(alpha, pipGroup.alpha)) pipGroup.alpha = alpha;
            if (alpha <= 0f || !magical)
            {
                pipsLit = 0;
                return;
            }
            bool triple = definition.magic == MagicKind.Lume;
            int lit = triple ? weapon.magicOrbsShown : weapon.magic01 >= 1f ? 1 : 0;
            Color tone = HudWeapon.ToneOf(definition.magic);
            bool lost = definition.magic == MagicKind.Fall && !weapon.fallAims;
            for (int i = 0; i < pips.Length; i++)
            {
                bool used = triple || i == 1;
                if (pips[i].gameObject.activeSelf != used) pips[i].gameObject.SetActive(used);
                if (!used) continue;
                bool on = triple ? i < lit : lit > 0;
                if (on && lit > pipsLit && (!triple || i >= pipsLit)) pipPop[i] = 1f;
                pipPop[i] = Mathf.MoveTowards(pipPop[i], 0f, dt * 4.5f);
                float size = (on ? 1f : 0.7f) + 0.85f * pipPop[i] * pipPop[i];
                pips[i].localScale = new Vector3(size, size, 1f);
                pipFills[i].color = lost ? UiTheme.bad : on ? Color.Lerp(tone, Color.white, 0.25f + 0.75f * pipPop[i]) : new Color(1f, 1f, 1f, 0.28f);
            }
            pipsLit = lit;
        }
    }
}
