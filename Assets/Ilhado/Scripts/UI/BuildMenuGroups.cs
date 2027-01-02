using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class BuildMenu
    {
        const float smallWidth = 117f;
        const float smallHeight = 152f;
        const int smallColumns = 8;
        const int tierTabs = 3;

        static readonly string[] tabNames = { "Madeira", "Pedra", "Metal", "Defesa", "Decoração", "Fazenda" };

        static BuildGroup GroupOfTab(int tab) => tab < tierTabs ? BuildGroup.None : tab == tierTabs ? BuildGroup.Defense : tab == tierTabs + 1 ? BuildGroup.Decoration : BuildGroup.Farm;

        int CurrentTab() => group == BuildGroup.None ? (int)tier : group == BuildGroup.Defense ? tierTabs : group == BuildGroup.Decoration ? tierTabs + 1 : tierTabs + 2;

        public void SelectTab(int tab)
        {
            if (CurrentTab() == tab) return;
            group = GroupOfTab(tab);
            if (tab < tierTabs) tier = (BuildTier)tab;
            Refresh();
            Sfx.Play(SfxId.UiMove, 0.4f);
        }

        bool HasGroup(BuildGroup wanted)
        {
            for (int i = 0; i < cards.Count; i++)
            {
                if (cards[i].group == wanted) return true;
            }
            return false;
        }

        void RefreshTabs()
        {
            int current = CurrentTab();
            float x = 8f;
            for (int i = 0; i < tabs.Length; i++)
            {
                bool used = i < tierTabs || HasGroup(GroupOfTab(i));
                if (tabs[i].rect.gameObject.activeSelf != used) tabs[i].rect.gameObject.SetActive(used);
                tabs[i].SetSelected(current == i);
                if (!used) continue;
                tabs[i].rect.anchoredPosition = new Vector2(x, 0f);
                x += 154f;
            }
        }

        Vector2 SlotPosition(int slot)
        {
            if (group == BuildGroup.None) return new Vector2(slot % columns * (cardWidth + cardGap), -(slot / columns) * (cardHeight + cardGap));
            return new Vector2(slot % smallColumns * (smallWidth + cardGap), -(slot / smallColumns) * (smallHeight + cardGap));
        }

        float GridHeight()
        {
            int across = group == BuildGroup.None ? columns : smallColumns;
            float height = group == BuildGroup.None ? cardHeight : smallHeight;
            int rows = Mathf.Max(1, (shown.Count + across - 1) / across);
            return rows * height + (rows - 1) * cardGap;
        }

        string NoteText(Card card)
        {
            if (group == BuildGroup.None) return card != null && builtFor != null ? BuildText.LevelNote(builtFor.pieces[card.pieceIndex]) ?? metalNote : metalNote;
            BuildPiece piece = card != null && builtFor != null ? builtFor.pieces[card.pieceIndex] : null;
            if (piece != null && !string.IsNullOrEmpty(piece.description)) return piece.description;
            if (group == BuildGroup.Farm) return "Aponte para onde a peça vai. Cercas e píer emendam sozinhos.";
            return "Clique para colocar o que está na mochila ou para ver a receita.";
        }

        Card CreateGroupCard(int index, BuildPiece piece)
        {
            Card card = CreateCard(index, piece.id, piece.displayName, piece.tier, piece.maxHealth, piece.icon);
            card.group = piece.group;
            card.rect.sizeDelta = new Vector2(smallWidth, smallHeight);
            UiKit.Place(card.icon.rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -8f), new Vector2(76f, 76f));
            UiKit.Place(card.title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -86f), new Vector2(smallWidth - 8f, 38f));
            card.title.enableAutoSizing = true;
            card.title.fontSizeMin = UiTheme.tinySize * 0.85f;
            card.title.fontSizeMax = UiTheme.smallSize;
            UiKit.Place(card.cost.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 8f), new Vector2(smallWidth - 6f, 20f));
            card.cost.alignment = TextAlignmentOptions.Bottom;
            card.life.enabled = false;
            if (piece.group != BuildGroup.Farm) return card;
            UiKit.Place(card.icon.rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -5f), new Vector2(74f, 74f));
            UiKit.Place(card.title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -78f), new Vector2(smallWidth - 8f, 30f));
            UiKit.Place(card.cost.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 5f), new Vector2(smallWidth - 4f, 40f));
            card.cost.enableAutoSizing = true;
            card.cost.fontSizeMin = UiTheme.tinySize * 0.7f;
            card.cost.fontSizeMax = UiTheme.tinySize;
            return card;
        }

        bool UpdateStock(Card card, PlayerInventory inventory)
        {
            BuildPiece piece = builtFor != null ? builtFor.pieces[card.pieceIndex] : null;
            int have = piece != null && piece.item != null ? InventoryBridge.Count(inventory, InventoryBridge.ItemIndex(piece.item)) : 0;
            InventoryUi.SetText(card.cost, have > 0 ? "<color=" + goodHex + ">Você tem " + have + "</color>" : "<color=" + dimHex + ">Fabricar</color>");
            return have > 0;
        }

        void ChooseStored(PlayerAgent player, Card card)
        {
            BuildPiece piece = builtFor.pieces[card.pieceIndex];
            Sfx.Play(SfxId.UiConfirm, 0.6f);
            Close();
            if (card.affordable)
            {
                player.buildTool.Select(card.pieceIndex);
                return;
            }
            if (Game.ui != null) Game.ui.OpenRecipe(piece.item);
        }
    }
}
