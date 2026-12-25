using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class GroupScreen : UiScreen
    {
        const float windowWidth = 1080f;
        const float windowHeight = 720f + ReputationBar.height;
        const float rowHeight = 54f;
        const float inviteCooldown = 6f;
        const float columnGap = 24f;
        const float coopHeight = 58f;
        const int shownInvites = 2;
        const float bodyTop = UiCoreStyle.headerHeight + ReputationBar.height + UiTheme.gapLarge;

        class Row
        {
            public RectTransform rect;
            public Image background;
            public Image dot;
            public Image skull;
            public TextMeshProUGUI name;
            public TextMeshProUGUI status;
            public Button primary;
            public TextMeshProUGUI primaryLabel;
            public Button secondary;
            public ulong clientId;
            public int groupId;
            public string playerName;
        }

        readonly List<Row> memberRows = new List<Row>();
        readonly List<Row> playerRows = new List<Row>();
        readonly List<Row> inviteRows = new List<Row>();
        readonly List<string> memberNames = new List<string>();
        readonly Dictionary<ulong, float> invitedAt = new Dictionary<ulong, float>();
        RectTransform host;
        RectTransform window;
        ScreenTabs tabs;
        RectTransform membersContent;
        RectTransform playersContent;
        RectTransform invitesContent;
        RectTransform invitesBox;
        RectTransform playersBox;
        RectTransform nameRow;
        TextMeshProUGUI groupLabel;
        TextMeshProUGUI aloneLabel;
        TextMeshProUGUI playersEmpty;
        TextMeshProUGUI statusLabel;
        TextMeshProUGUI coopLabel;
        TMP_InputField nameField;
        Button createButton;
        Button leaveButton;
        Button renameButton;
        RectTransform coopRow;
        MenuToggle coopToggle;
        ReputationBar reputation;
        int nameGroup;
        int signature;
        float nextPoll;
        float statusUntil;

        protected override void Build()
        {
            host = InventoryUi.PrepareHost(this);
            Image background = UiKit.Panel(host, "Fundo", ScreenTabs.backdrop);
            UiKit.Stretch(background.rectTransform);
            window = InventoryUi.Window(host, "Grupo", new Vector2(windowWidth, windowHeight));
            window.anchoredPosition = new Vector2(0f, -ScreenTabs.height * 0.5f);
            tabs = ScreenTabs.Create(host, root, ScreenTab.Group);
            groupLabel = UiCoreStyle.Header(window, "Grupo");
            groupLabel.fontStyle = FontStyles.Bold;
            groupLabel.characterSpacing = 0f;
            var header = (RectTransform)groupLabel.transform.parent;
            UiKit.Stretch(groupLabel.rectTransform, UiTheme.gapLarge, 220f, 0f, 2f);
            createButton = HeaderButton(header, UiCoreStyle.AccentButton(header, "Criar", "Criar grupo", CreateGroup, UiTheme.smallSize));
            leaveButton = HeaderButton(header, UiCoreStyle.Button(header, "Sair", "Sair do grupo", LeaveGroup, UiTheme.smallSize));
            float column = (windowWidth - UiTheme.gapLarge * 2f - columnGap) * 0.5f;
            float height = windowHeight - bodyTop - coopHeight - UiTheme.gapLarge;
            reputation = ReputationBar.Create(window);
            UiCoreStyle.TopLeft(reputation.rect, 2f, UiCoreStyle.headerHeight, windowWidth - 4f, ReputationBar.height);
            RectTransform left = Box("SeuGrupo", "Membros", UiTheme.gapLarge, 0f, column, height);
            membersContent = ListArea(left, 34f, rowHeight);
            nameRow = UiKit.CreateRect("Nome", left);
            UiCoreStyle.Bottom(nameRow, UiTheme.buttonHeight);
            nameField = UiKit.InputField(nameRow, "Campo", "Nome do grupo", UiTheme.smallSize);
            nameField.characterLimit = 20;
            nameField.lineType = TMP_InputField.LineType.SingleLine;
            nameField.richText = false;
            UiKit.Stretch((RectTransform)nameField.transform, 0f, 138f);
            nameField.onSubmit.AddListener(SubmitName);
            renameButton = UiCoreStyle.Button(nameRow, "Renomear", "Renomear", Rename, UiTheme.smallSize);
            var right = new Vector2(1f, 0.5f);
            UiKit.Place((RectTransform)renameButton.transform, right, right, Vector2.zero, new Vector2(130f, UiTheme.buttonHeight));
            aloneLabel = Empty(left, "Você está sem grupo.");
            invitesBox = Box("Convites", "Convites", UiTheme.gapLarge + column + columnGap, 0f, column, 34f + shownInvites * (rowHeight + 4f));
            invitesContent = ListArea(invitesBox, 34f, 0f);
            playersBox = Box("Jogadores", "No servidor", UiTheme.gapLarge + column + columnGap, 0f, column, height);
            playersContent = ListArea(playersBox, 34f, 0f);
            playersEmpty = Empty(playersBox, "Ninguém mais está online.");
            coopRow = UiKit.CreateRect("Coop", window);
            UiCoreStyle.Bottom(coopRow, coopHeight);
            UiKit.Panel(coopRow, "Fundo", UiTheme.panelInset, false);
            UiKit.Stretch((RectTransform)coopRow.GetChild(0), 2f, 2f, 0f, 2f);
            coopLabel = UiCoreStyle.Line(UiKit.Label(coopRow, "Texto", "", UiTheme.smallSize, UiTheme.textDim));
            UiKit.Stretch(coopLabel.rectTransform, UiTheme.gapLarge, 420f);
            RectTransform control = UiKit.CreateRect("Chave", coopRow);
            UiKit.Place(control, right, right, new Vector2(-UiTheme.gapLarge, 0f), new Vector2(180f, UiTheme.buttonHeight));
            coopToggle = MenuWidgets.ToggleIn(control, value => ToggleCoop());
            statusLabel = UiCoreStyle.Line(UiKit.Label(coopRow, "Status", "", UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.Right));
            UiKit.Place(statusLabel.rectTransform, right, right, new Vector2(-216f, 0f), new Vector2(400f, 28f));
        }

        static Button HeaderButton(RectTransform header, Button button)
        {
            var right = new Vector2(1f, 0.5f);
            UiKit.Place((RectTransform)button.transform, right, right, new Vector2(-UiTheme.gapSmall, 1f), new Vector2(160f, UiTheme.buttonSmall));
            return button;
        }

        RectTransform Box(
            string name,
            string title,
            float x,
            float y,
            float width,
            float height)
        {
            RectTransform rect = UiKit.CreateRect(name, window);
            UiCoreStyle.TopLeft(rect, x, bodyTop + y, width, height);
            UiCoreStyle.Section(rect, "Secao", title, 0f, width);
            return rect;
        }

        static TextMeshProUGUI Empty(RectTransform box, string text)
        {
            TextMeshProUGUI label = UiKit.Label(box, "Vazio", text, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Top);
            UiKit.Stretch(label.rectTransform, 10f, 10f, 52f, 0f);
            return label;
        }

        static RectTransform ListArea(RectTransform box, float top, float bottom)
        {
            ScrollRect scroll = UiCoreStyle.ScrollArea(box, "Lista", out RectTransform content);
            UiKit.Stretch((RectTransform)scroll.transform, 0f, 0f, top, bottom);
            UiKit.Stretch(scroll.viewport);
            return content;
        }

        protected override void OnOpened()
        {
            nameGroup = 0;
            InventoryUi.FitWindow(window, host, new Vector2(windowWidth, windowHeight), 40f + ScreenTabs.height);
            signature = 0;
            nextPoll = 0f;
            tabs.Refresh();
            Poll();
            if (!root.switchingTab) Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        protected override void OnClosed()
        {
            if (!root.switchingTab) Sfx.Play(SfxId.UiClose, 0.45f);
        }

        void Update()
        {
            if (!isOpen) return;
            InventoryUi.FitWindow(window, host, new Vector2(windowWidth, windowHeight), 40f + ScreenTabs.height);
            if (statusUntil > 0f && Time.unscaledTime > statusUntil)
            {
                statusUntil = 0f;
                statusLabel.text = "";
            }
            if (Time.unscaledTime >= nextPoll) Poll();
        }

        void Poll()
        {
            nextPoll = Time.unscaledTime + 0.25f;
            reputation.Refresh();
            int current = ComputeSignature();
            if (current == signature) return;
            signature = current;
            Refresh();
        }

        static GroupManager Groups()
        {
            GroupManager groups = Game.groups;
            return groups != null && groups.IsSpawned ? groups : null;
        }

        int ComputeSignature()
        {
            unchecked
            {
                int hash = 17;
                GroupManager groups = Groups();
                PlayerAgent local = Game.localPlayer;
                hash = hash * 31 + (groups != null ? 1 : 2);
                hash = hash * 31 + (local != null && local.IsSpawned ? local.groupId.Value + 3 : 1);
                hash = hash * 31 + (GroupManager.isCoop ? 5 : 3);
                if (groups != null)
                {
                    for (int i = 0; i < groups.roster.Count; i++) hash = hash * 31 + groups.roster[i].GetHashCode();
                    for (int i = 0; i < groups.groupList.Count; i++) hash = (hash * 31 + groups.groupList[i].name.GetHashCode()) * 31 + groups.groupList[i].leader.GetHashCode();
                }
                for (int i = 0; i < Game.players.Count; i++)
                {
                    PlayerAgent player = Game.players[i];
                    if (player == null || !player.IsSpawned) continue;
                    hash = hash * 31 + (int)player.OwnerClientId;
                    hash = hash * 31 + player.groupId.Value;
                    hash = hash * 31 + player.playerName.Value.GetHashCode();
                    hash = hash * 31 + (player.isAlive ? 7 : 11);
                    hash = hash * 31 + player.bounty.Value;
                }
                if (groups != null && groups.pendingInvites != null)
                {
                    IReadOnlyList<int> invites = groups.pendingInvites;
                    for (int i = 0; i < invites.Count; i++) hash = hash * 31 + invites[i];
                }
                float now = Time.unscaledTime;
                foreach (KeyValuePair<ulong, float> pair in invitedAt)
                {
                    if (now - pair.Value < inviteCooldown) hash = hash * 31 + (int)pair.Key + 101;
                }
                return hash == 0 ? 1 : hash;
            }
        }

        void Refresh()
        {
            GroupManager groups = Groups();
            PlayerAgent local = Game.localPlayer;
            bool ready = groups != null && local != null && local.IsSpawned;
            int myGroup = ready ? local.groupId.Value : 0;
            groupLabel.text = myGroup > 0 ? UiCoreStyle.Escape(groups.GroupName(myGroup)) : "Sem grupo";
            bool coop = ready && GroupManager.isCoop;
            bool leader = ready && groups.IsLeader(local);
            UiKit.SetActive(createButton, ready && myGroup == 0);
            UiKit.SetActive(leaveButton, ready && myGroup > 0 && !coop);
            UiKit.SetActive(nameRow, leader);
            aloneLabel.enabled = myGroup == 0;
            if (nameGroup != myGroup || !leader)
            {
                nameGroup = myGroup;
                nameField.SetTextWithoutNotify(myGroup > 0 ? groups.GroupName(myGroup) : string.Empty);
            }
            bool host = ready && Game.isHost;
            UiKit.SetActive(coopRow, host || coop);
            UiKit.SetActive(coopToggle.button, host);
            coopToggle.Set(coop);
            coopLabel.text = UiKit.Colored("<b>Co-op</b>", UiTheme.text) + "   todo mundo no mesmo grupo, sem dano entre vocês";
            int members = 0;
            if (ready && myGroup > 0)
            {
                groups.CopyMembers(myGroup, memberNames);
                for (int i = 0; i < memberNames.Count; i++)
                {
                    string name = memberNames[i];
                    PlayerAgent agent = Game.FindPlayerByName(name);
                    bool self = agent == local;
                    Row member = RowAt(memberRows, members, membersContent, true);
                    members++;
                    member.playerName = name;
                    string suffix = NetText.SameName(groups.LeaderOf(myGroup), name) ? self ? "(você, líder)" : "(líder)" : self ? "(você)" : string.Empty;
                    member.name.text = suffix.Length == 0 ? UiCoreStyle.Escape(name) : UiCoreStyle.Escape(name) + "  <color=" + InventoryUi.Hex(UiTheme.textDim) + ">" + suffix + "</color>";
                    member.status.text = agent == null ? "Desconectado" : agent.isAlive ? "Vivo" : "Morto";
                    member.status.color = agent == null ? UiTheme.textDim : agent.isAlive ? UiTheme.good : UiTheme.bad;
                    member.dot.color = agent == null || !agent.isAlive ? UiTheme.textDim : groups.ColorOf(agent);
                    member.primary.gameObject.SetActive(leader && !self && !coop);
                    Wanted(member, agent);
                }
            }
            int others = 0;
            float now = Time.unscaledTime;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.IsSpawned) continue;
                int theirGroup = player.groupId.Value;
                if (player == local) continue;
                Row row = RowAt(playerRows, others, playersContent, true);
                others++;
                row.clientId = player.OwnerClientId;
                row.playerName = player.displayName;
                row.name.text = UiCoreStyle.Escape(player.displayName);
                bool entering = !player.isIdentified;
                if (entering) row.name.text = "Alguém chegando";
                bool sameGroup = myGroup > 0 && theirGroup == myGroup;
                bool cooling = invitedAt.TryGetValue(player.OwnerClientId, out float sentAt) && now - sentAt < inviteCooldown;
                if (entering)
                {
                    row.status.text = "Carregando o mundo...";
                    row.status.color = UiTheme.textDim;
                }
                else if (sameGroup)
                {
                    row.status.text = "No seu grupo";
                    row.status.color = UiTheme.good;
                }
                else if (theirGroup > 0 && groups != null)
                {
                    row.status.text = UiCoreStyle.Escape(groups.GroupName(theirGroup));
                    row.status.color = UiTheme.textDim;
                }
                else
                {
                    row.status.text = "Sem grupo";
                    row.status.color = UiTheme.textDim;
                }
                Wanted(row, player);
                row.dot.color = sameGroup ? UiTheme.good : theirGroup > 0 ? UiTheme.info : UiTheme.textDim;
                row.primaryLabel.text = sameGroup ? "Aliado" : cooling ? "Convidado" : "Convidar";
                InventoryUi.SetInteractable(row.primary, ready && !entering && !sameGroup && !cooling);
            }
            Trim(memberRows, members);
            Trim(playerRows, others);
            membersContent.sizeDelta = new Vector2(0f, members * (rowHeight + 4f) + 4f);
            playersContent.sizeDelta = new Vector2(0f, others * (rowHeight + 4f) + 4f);
            int invites = 0;
            if (ready && groups.pendingInvites != null)
            {
                IReadOnlyList<int> pending = groups.pendingInvites;
                for (int i = 0; i < pending.Count; i++)
                {
                    int id = pending[i];
                    if (id <= 0 || id == myGroup) continue;
                    Row row = RowAt(inviteRows, invites, invitesContent, true);
                    invites++;
                    row.groupId = id;
                    row.name.text = UiCoreStyle.Escape(groups.GroupName(id));
                    row.status.text = UiCoreStyle.Escape(groups.PendingInviter(id)) + " te convidou";
                    row.status.color = UiTheme.textDim;
                    row.dot.color = UiTheme.accent;
                    row.primaryLabel.text = "Aceitar";
                    InventoryUi.SetInteractable(row.primary, true);
                }
            }
            Trim(inviteRows, invites);
            invitesContent.sizeDelta = new Vector2(0f, invites * (rowHeight + 4f) + 4f);
            UiKit.SetActive(invitesBox, invites > 0);
            float used = invites > 0 ? 34f + Mathf.Min(invites, shownInvites) * (rowHeight + 4f) + UiTheme.gapLarge : 0f;
            float all = windowHeight - bodyTop - coopHeight - UiTheme.gapLarge;
            playersBox.anchoredPosition = new Vector2(playersBox.anchoredPosition.x, -bodyTop - used);
            playersBox.sizeDelta = new Vector2(playersBox.sizeDelta.x, all - used);
            playersEmpty.enabled = others == 0;
        }

        static void Wanted(Row row, PlayerAgent player)
        {
            int prize = player != null && player.isIdentified ? player.bounty.Value : 0;
            row.skull.enabled = prize > 0;
            row.dot.enabled = prize <= 0;
            if (prize <= 0) return;
            row.status.text = "Recompensa: " + InventoryUi.Thousands(prize) + " moedas";
            row.status.color = UiTheme.accent;
        }

        Row RowAt(List<Row> rows, int index, RectTransform content, bool withButton)
        {
            while (rows.Count <= index) rows.Add(CreateRow(rows, content, withButton));
            Row row = rows[index];
            if (!row.rect.gameObject.activeSelf) row.rect.gameObject.SetActive(true);
            row.rect.anchoredPosition = new Vector2(0f, -index * (rowHeight + 4f));
            return row;
        }

        static void Trim(List<Row> rows, int used)
        {
            for (int i = used; i < rows.Count; i++)
            {
                if (rows[i].rect.gameObject.activeSelf) rows[i].rect.gameObject.SetActive(false);
            }
        }

        Row CreateRow(List<Row> owner, RectTransform content, bool withButton)
        {
            var row = new Row();
            row.background = UiKit.Panel(content, "Linha", UiTheme.row);
            row.rect = UiCoreStyle.Top(row.background.rectTransform, rowHeight);
            row.dot = UiKit.Panel(row.rect, "Ponto", UiTheme.textDim, false);
            row.dot.sprite = MapIcons.circleSprite;
            UiKit.Place(row.dot.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(16f, 0f), new Vector2(12f, 12f));
            row.skull = UiKit.Icon(row.rect, "Caveira", UiIcons.Get(UiIcon.Skull));
            row.skull.color = UiTheme.accent;
            row.skull.enabled = false;
            UiKit.Place(row.skull.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(22f, 0f), new Vector2(26f, 26f));
            row.name = InventoryUi.Text(row.rect, "", UiTheme.smallSize, UiTheme.text, new Vector2(42f, -7f), new Vector2(240f, 22f));
            row.name.fontStyle = FontStyles.Bold;
            row.name.textWrappingMode = TextWrappingModes.NoWrap;
            row.name.overflowMode = TextOverflowModes.Ellipsis;
            row.status = InventoryUi.Text(row.rect, "", UiTheme.tinySize, UiTheme.textDim, new Vector2(42f, -29f), new Vector2(240f, 20f));
            row.status.textWrappingMode = TextWrappingModes.NoWrap;
            row.status.overflowMode = TextOverflowModes.Ellipsis;
            if (!withButton) return row;
            bool invite = owner == inviteRows;
            if (owner == memberRows)
            {
                row.primary = UiCoreStyle.Button(row.rect, "Remover", "Remover", () => Kick(row), UiTheme.smallSize);
                row.primaryLabel = row.primary.GetComponentInChildren<TextMeshProUGUI>();
                UiKit.Place((RectTransform)row.primary.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-10f, 0f), new Vector2(110f, UiTheme.buttonSmall));
                return row;
            }
            row.primary = UiCoreStyle.Button(row.rect, "Principal", invite ? "Aceitar" : "Convidar", () => PressPrimary(row, invite), UiTheme.smallSize);
            row.primaryLabel = row.primary.GetComponentInChildren<TextMeshProUGUI>();
            UiKit.Place((RectTransform)row.primary.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(invite ? -126f : -10f, 0f), new Vector2(130f, UiTheme.buttonSmall));
            if (invite)
            {
                row.secondary = UiCoreStyle.Button(row.rect, "Recusar", "Recusar", () => Decline(row), UiTheme.smallSize);
                UiKit.Place((RectTransform)row.secondary.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-10f, 0f), new Vector2(110f, UiTheme.buttonSmall));
            }
            return row;
        }

        void PressPrimary(Row row, bool invite)
        {
            GroupManager groups = Groups();
            if (groups == null) return;
            if (invite)
            {
                groups.AcceptInvite(row.groupId);
                Status("Entrando em " + groups.GroupName(row.groupId) + "...");
                Sfx.Play(SfxId.UiConfirm, 0.6f);
            }
            else
            {
                groups.RequestInviteRpc(row.clientId);
                invitedAt[row.clientId] = Time.unscaledTime;
                Status("Convite enviado para " + row.playerName);
                Sfx.Play(SfxId.Notify, 0.55f);
            }
            signature = 0;
            Poll();
        }

        void Decline(Row row)
        {
            GroupManager groups = Groups();
            if (groups != null) groups.DeclineInvite(row.groupId);
            Status("Convite recusado");
            Sfx.Play(SfxId.UiMove, 0.4f);
            signature = 0;
            Poll();
        }

        void Kick(Row row)
        {
            GroupManager groups = Groups();
            if (groups == null || root == null) return;
            string name = row.playerName;
            root.Confirm("Remover do grupo?", UiCoreStyle.Escape(name) + " deixa de ser aliado e perde o acesso às portas e caixas do grupo.", "Remover", () => ConfirmKick(name));
        }

        static void ConfirmKick(string name)
        {
            GroupManager groups = Groups();
            if (groups != null) groups.RequestKickRpc(NetText.ToFixed32(name));
        }

        void SubmitName(string value)
        {
            Rename();
        }

        void Rename()
        {
            GroupManager groups = Groups();
            if (groups == null || !groups.IsLeader(Game.localPlayer)) return;
            string name = NetText.Clean(nameField.text, 20);
            if (name == groups.GroupName(Game.localPlayer.groupId.Value)) return;
            groups.RequestRenameRpc(NetText.ToFixed32(name));
            Sfx.Play(SfxId.UiConfirm, 0.6f);
        }

        void ToggleCoop()
        {
            GroupManager groups = Groups();
            if (groups == null || !Game.isHost) return;
            groups.RequestCoopRpc(!GroupManager.isCoop);
            Sfx.Play(SfxId.UiConfirm, 0.6f);
        }

        void CreateGroup()
        {
            GroupManager groups = Groups();
            if (groups == null) return;
            groups.RequestCreateGroupRpc();
            Status("Criando grupo...");
            Sfx.Play(SfxId.UiConfirm, 0.6f);
        }

        void LeaveGroup()
        {
            GroupManager groups = Groups();
            if (groups == null) return;
            groups.RequestLeaveRpc();
            Status("Você saiu do grupo");
            Sfx.Play(SfxId.UiMove, 0.5f);
        }

        void Status(string text)
        {
            statusLabel.text = text;
            statusUntil = Time.unscaledTime + 3f;
        }
    }
}
