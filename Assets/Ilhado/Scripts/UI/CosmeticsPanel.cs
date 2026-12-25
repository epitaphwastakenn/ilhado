using System;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [DisallowMultipleComponent]
    public sealed class CosmeticsPanel : MonoBehaviour
    {
        const float barHeight = 38f;
        const float rowHeight = 36f;
        const float rowGap = 3f;
        const float inset = 5f;

        static bool opened;

        readonly Button[] rows = new Button[Cosmetics.slotCount];
        readonly Image[] rowIcons = new Image[Cosmetics.slotCount];
        readonly Image[] barIcons = new Image[Cosmetics.slotCount];
        readonly TextMeshProUGUI[] names = new TextMeshProUGUI[Cosmetics.slotCount];
        readonly UiSwitch[] switches = new UiSwitch[Cosmetics.slotCount];

        RectTransform rect;
        RectTransform list;
        Image chevron;
        CharacterProfile shown;
        bool known;

        public event Action changed;
        public event Action resized;

        public float height => barHeight + (opened ? rows.Length * (rowHeight + rowGap) + inset : 0f);
        public bool isOpen => opened;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => opened = false;

        public static CosmeticsPanel Create(RectTransform frame)
        {
            var panel = UiKit.Panel(frame, "Cosmeticos", new Color(0.06f, 0.07f, 0.085f, 0.94f)).gameObject.AddComponent<CosmeticsPanel>();
            panel.Build();
            return panel;
        }

        void Build()
        {
            rect = (RectTransform)transform;
            Button bar = UiCoreStyle.Button(rect, "Barra", string.Empty, () => Open(!opened));
            var barRect = (RectTransform)bar.transform;
            barRect.anchorMin = new Vector2(0f, 1f);
            barRect.anchorMax = Vector2.one;
            barRect.pivot = new Vector2(0.5f, 1f);
            barRect.anchoredPosition = Vector2.zero;
            barRect.sizeDelta = new Vector2(0f, barHeight);
            TextMeshProUGUI title = UiCoreStyle.Line(UiKit.Label(barRect, "Titulo", "Cosméticos", UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left));
            title.fontStyle = FontStyles.Bold;
            UiKit.Stretch(title.rectTransform, 12f, 170f, 0f, 0f);
            var middle = new Vector2(1f, 0.5f);
            for (int i = 0; i < barIcons.Length; i++)
            {
                barIcons[i] = UiKit.Icon(barRect, "Icone" + i, UiIcons.Of((CosmeticSlot)i));
                UiKit.Place(barIcons[i].rectTransform, middle, middle, new Vector2(-38f - (barIcons.Length - 1 - i) * 25f, 0f), new Vector2(20f, 20f));
            }
            chevron = UiKit.Icon(barRect, "Seta", UiIcons.Get(UiIcon.Up));
            UiKit.Place(chevron.rectTransform, middle, middle, new Vector2(-10f, 0f), new Vector2(18f, 18f));
            list = UiKit.CreateRect("Lista", rect);
            UiKit.Stretch(list, inset, inset, barHeight + rowGap, 0f);
            for (int i = 0; i < rows.Length; i++) BuildRow(i);
            Fit();
        }

        void BuildRow(int index)
        {
            Button row = UiCoreStyle.Button(list, "Espaco" + (CosmeticSlot)index, string.Empty, () => Press((CosmeticSlot)index));
            var rowRect = (RectTransform)row.transform;
            rowRect.anchorMin = new Vector2(0f, 1f);
            rowRect.anchorMax = Vector2.one;
            rowRect.pivot = new Vector2(0.5f, 1f);
            rowRect.anchoredPosition = new Vector2(0f, -index * (rowHeight + rowGap));
            rowRect.sizeDelta = new Vector2(0f, rowHeight);
            rows[index] = row;
            rowIcons[index] = UiKit.Icon(rowRect, "Icone", UiIcons.Of((CosmeticSlot)index));
            UiKit.Place(rowIcons[index].rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(9f, 0f), new Vector2(22f, 22f));
            names[index] = UiKit.Label(rowRect, "Nome", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left);
            CreatorStyle.FitText(names[index], UiTheme.tinySize * 0.85f, UiTheme.smallSize);
            UiKit.Stretch(names[index].rectTransform, 40f, 64f, 0f, 0f);
            switches[index] = UiSwitch.Create(rowRect);
        }

        public Button RowFor(CosmeticSlot slot) => rows[(int)slot];

        public void Open(bool on)
        {
            opened = on;
            Fit();
            resized?.Invoke();
        }

        void Fit()
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, height);
            UiKit.SetActive(list, opened);
            chevron.sprite = UiIcons.Get(opened ? UiIcon.Down : UiIcon.Up);
        }

        void Press(CosmeticSlot slot)
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || player.profile.Value[Cosmetics.TraitOf(slot)] == 0) return;
            player.SwitchCosmetic(slot, Cosmetics.IsOff(player.shownProfile, slot));
            Watch();
        }

        void Update() => Watch();

        void Watch()
        {
            CharacterProfile now = InventoryBridge.LocalProfile();
            if (known && now.Equals(shown)) return;
            bool first = !known;
            known = true;
            shown = now;
            for (int i = 0; i < rows.Length; i++) Paint((CosmeticSlot)i);
            if (!first) changed?.Invoke();
        }

        void Paint(CosmeticSlot slot)
        {
            int index = (int)slot;
            Trait trait = Cosmetics.TraitOf(slot);
            int picked = shown[trait];
            bool on = Cosmetics.Worn(shown, slot) > 0;
            TraitOptions options = CharacterTraits.Of(trait);
            names[index].text = picked > 0 ? options.names[picked] : options.title + ": nenhum";
            names[index].color = on ? UiTheme.text : UiTheme.textDim;
            rows[index].interactable = picked > 0;
            UiKit.SetActive(switches[index].rect, picked > 0);
            switches[index].Set(on);
            Color tint = on ? UiTheme.accent : picked > 0 ? UiTheme.textDim : InventoryUi.WithAlpha(UiTheme.textDim, 0.35f);
            rowIcons[index].color = tint;
            barIcons[index].color = tint;
        }
    }
}
