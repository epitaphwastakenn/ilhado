using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class AdminScreen
    {
        const float vultoRowHeight = 64f;
        const float vultoHintHeight = 28f;
        const float vultoGoneSeconds = 120f;
        const int vultoCleanFrames = 6;

        static readonly string[] vultoNames = { "Qualquer", "Vulto", "Janela", "Raio", "Luneta", "Sacada", "Montanha", "Caverna", "Encontro" };
        static readonly string[] vultoHints = { "O que der certo primeiro, onde a pessoa estiver.", "Bem perto, entre árvores, esquinas e portas.", "Pela janela de uma casa, vista do lado de fora.", "Em lugar aberto, só com raios no céu.", "De longe, com mira de 4x ou mais.", "Na sacada de um prédio, vista da rua ou de outro prédio.", "No topo de um morro, contra o céu.", "Na boca de uma caverna sem base por perto.", "Logo atrás da pessoa. Quando ela virar e olhar, começa." };

        sealed class VultoRow
        {
            public RectTransform rect;
            public TextMeshProUGUI title;
            public TextMeshProUGUI state;
            public Button send;
            public Button cancel;
            public ulong client;
        }

        readonly List<VultoRow> vultoRows = new List<VultoRow>();
        RectTransform vultoArea;
        RectTransform vultoContent;
        MenuChoice vultoChoice;
        TextMeshProUGUI vultoHint;
        TextMeshProUGUI vultoHeading;
        TextMeshProUGUI vultoFooter;
        Keyboard listened;
        string heardWord;
        int cleanFrames;
        bool bare;

        public static bool canOpen => AdminSystem.localAdmin || VultoKey.present;

        static float vultoWidth => windowWidth - navWidth - UiTheme.gapLarge * 3f;

        void BuildVulto(RectTransform side, RectTransform body, TextMeshProUGUI heading, TextMeshProUGUI footer)
        {
            vultoHeading = heading;
            vultoFooter = footer;
            UiListButton button = UiListButton.Create(side, "Outra", "???", () => ShowPage(AdminPage.Vulto));
            button.icon.enabled = false;
            UiKit.Stretch(button.label.rectTransform, 20f, 14f, 0f, 0f);
            nav.Add(button);
            vultoArea = UiKit.CreateRect("Outra", body);
            UiKit.Stretch(vultoArea);
            RectTransform kinds = UiKit.CreateRect("Tipos", vultoArea);
            UiCoreStyle.Top(kinds, toolHeight);
            vultoChoice = MenuWidgets.ChoiceIn(kinds, vultoNames, value => HintVulto(), vultoWidth);
            vultoHint = UiCoreStyle.Line(UiKit.Label(vultoArea, "Onde", string.Empty, UiTheme.smallSize, UiTheme.textDim));
            UiCoreStyle.Top(vultoHint.rectTransform, vultoHintHeight).anchoredPosition = new Vector2(0f, -(toolHeight + UiTheme.gapTiny));
            vultoHint.rectTransform.offsetMin += new Vector2(4f, 0f);
            RectTransform list = UiKit.CreateRect("Lista", vultoArea);
            UiKit.Stretch(list, 0f, 0f, toolHeight + vultoHintHeight + UiTheme.gap, 0f);
            ScrollRect scroll = UiCoreStyle.ScrollArea(list, "Rolagem", out vultoContent);
            UiKit.Stretch((RectTransform)scroll.transform);
            vultoChoice.Set(0);
            HintVulto();
            VultoOrders.changed += MarkStale;
        }

        void HintVulto() => vultoHint.text = vultoHints[Mathf.Max(0, vultoChoice.value)];

        VultoRow CreateVultoRow()
        {
            var row = new VultoRow();
            row.rect = UiKit.Panel(vultoContent, "Jogador", UiTheme.row, false).rectTransform;
            float width = vultoWidth - UiCoreStyle.scrollbarSpace;
            row.title = UiCoreStyle.Line(UiKit.Label(row.rect, "Nome", string.Empty, UiTheme.bodySize, UiTheme.text));
            row.title.fontStyle = FontStyles.Bold;
            UiCoreStyle.TopLeft(row.title.rectTransform, 16f, 0f, 330f, vultoRowHeight);
            row.state = UiCoreStyle.Line(UiKit.Label(row.rect, "Estado", string.Empty, UiTheme.smallSize, UiTheme.textDim));
            UiCoreStyle.TopLeft(row.state.rectTransform, 362f, 0f, width - 362f - 292f, vultoRowHeight);
            float top = (vultoRowHeight - UiTheme.buttonHeight) * 0.5f;
            row.send = UiCoreStyle.Button(row.rect, "Mandar", "Mandar", () => VultoOrders.Ask(VultoAction.Force, (VultoKind)Mathf.Max(0, vultoChoice.value), row.client), UiTheme.smallSize);
            UiCoreStyle.TopLeft((RectTransform)row.send.transform, width - 280f, top, 130f, UiTheme.buttonHeight);
            row.cancel = UiCoreStyle.Button(row.rect, "Cancelar", "Cancelar", () => VultoOrders.Ask(VultoAction.Cancel, VultoKind.Any, row.client), UiTheme.smallSize);
            UiCoreStyle.TopLeft((RectTransform)row.cancel.transform, width - 142f, top, 130f, UiTheme.buttonHeight);
            return row;
        }

        AdminPage AllowedPage(AdminPage wanted)
        {
            if (!AdminSystem.localAdmin) return AdminPage.Vulto;
            return wanted == AdminPage.Vulto && !VultoKey.unlocked ? AdminPage.Items : wanted;
        }

        void ShowVulto()
        {
            bare = !AdminSystem.localAdmin;
            bool shown = page == AdminPage.Vulto && VultoKey.unlocked;
            int last = nav.Count - 1;
            for (int i = 0; i < last; i++) nav[i].rect.gameObject.SetActive(!bare);
            nav[last].rect.gameObject.SetActive(VultoKey.unlocked);
            UiCoreStyle.TopLeft(nav[last].rect, 0f, (bare ? 0 : last) * (UiTheme.buttonLarge + UiTheme.gapTiny), navWidth, UiTheme.buttonLarge);
            vultoArea.gameObject.SetActive(shown);
            vultoFooter.gameObject.SetActive(!bare && page != AdminPage.Vulto);
            vultoHeading.text = bare ? "Painel" : "Painel de admin";
            if (shown) VultoOrders.Ask(VultoAction.Status);
        }

        void RefreshVulto()
        {
            if (listened != Keyboard.current) ListenKeys(true);
            if (bare != !AdminSystem.localAdmin) ShowPage(page);
            if (page != AdminPage.Vulto || !VultoKey.unlocked) return;
            int count = 0;
            foreach (PlayerAgent player in Players().OrderBy(player => player != Game.localPlayer).ThenBy(player => player.OwnerClientId))
            {
                ShowVultoRow(count++, player.OwnerClientId, UiCoreStyle.Escape(player.displayName) + (player == Game.localPlayer ? " (você)" : string.Empty), true);
            }
            foreach (KeyValuePair<ulong, VultoReport> pair in VultoOrders.all)
            {
                if (Game.FindPlayer(pair.Key) != null || Time.realtimeSinceStartup - pair.Value.since > vultoGoneSeconds) continue;
                ShowVultoRow(count++, pair.Key, UiCoreStyle.Escape(pair.Value.name) + " (saiu)", false);
            }
            for (int i = count; i < vultoRows.Count; i++) vultoRows[i].rect.gameObject.SetActive(false);
            vultoContent.sizeDelta = new Vector2(0f, count * (vultoRowHeight + tileGap));
        }

        void ShowVultoRow(int order, ulong client, string title, bool here)
        {
            if (order >= vultoRows.Count) vultoRows.Add(CreateVultoRow());
            VultoRow row = vultoRows[order];
            row.client = client;
            row.rect.gameObject.SetActive(true);
            UiCoreStyle.TopLeft(row.rect, 0f, order * (vultoRowHeight + tileGap), vultoWidth - UiCoreStyle.scrollbarSpace, vultoRowHeight);
            InventoryUi.SetText(row.title, title);
            bool sending = VultoOrders.IsSending(client);
            bool known = VultoOrders.all.TryGetValue(client, out VultoReport report);
            InventoryUi.SetText(row.state, sending ? "mandando" : known ? VultoLine(report) : string.Empty);
            InventoryUi.SetColor(row.state, sending || !known ? UiTheme.textDim : report.state == VultoState.Waiting ? UiTheme.accent : report.state == VultoState.Happened ? UiTheme.good : UiTheme.textDim);
            InventoryUi.SetInteractable(row.send, here && !sending);
            InventoryUi.SetInteractable(row.cancel, here && !sending && known && report.state == VultoState.Waiting);
        }

        static string VultoLine(VultoReport report)
        {
            float age = Mathf.Max(0f, Time.realtimeSinceStartup - report.since);
            string kind = vultoNames[Mathf.Clamp((int)report.kind, 0, vultoNames.Length - 1)] + " · ";
            if (report.state == VultoState.Waiting)
            {
                int left = Mathf.CeilToInt(Mathf.Max(0f, VultoOrders.waitSeconds - age));
                return kind + "esperando, " + left / 60 + ":" + (left % 60).ToString("00");
            }
            int minutes = Mathf.FloorToInt(age / 60f);
            string ago = minutes < 1 ? "agora há pouco" : "há " + minutes + " min";
            return kind + (report.state == VultoState.Happened ? "aconteceu " : "desistiu ") + ago;
        }

        void ListenKeys(bool on)
        {
            if (listened != null) listened.onTextInput -= HearKey;
            listened = on ? Keyboard.current : null;
            if (listened != null) listened.onTextInput += HearKey;
            VultoKey.Forget();
        }

        void HearKey(char letter)
        {
            if (!isOpen) return;
            string word = VultoKey.Hear(letter);
            if (word == null) return;
            heardWord = word;
            cleanFrames = vultoCleanFrames;
            if (page == AdminPage.Vulto) ShowPage(page);
            else ShowVulto();
        }

        void LateUpdate()
        {
            if (cleanFrames <= 0) return;
            cleanFrames--;
            int index = search.text.LastIndexOf(heardWord, StringComparison.OrdinalIgnoreCase);
            if (index >= 0)
            {
                search.text = search.text.Remove(index, heardWord.Length);
                search.caretPosition = index;
            }
            if (cleanFrames == 0) heardWord = null;
        }
    }
}
