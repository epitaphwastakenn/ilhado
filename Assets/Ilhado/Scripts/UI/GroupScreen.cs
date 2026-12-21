using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class GroupScreen : UiScreen
    {
        const float windowWidth = 1040f;
        const float windowHeight = 790f;
        const float rowHeight = 50f;
        const float inviteCooldown = 6f;

        class Row
        {
            public RectTransform rect;
            public Image background;
            public Image dot;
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
        TextMeshProUGUI groupLabel;
        TextMeshProUGUI closeNote;
        TextMeshProUGUI playersEmpty;
        TextMeshProUGUI invitesEmpty;
        TextMeshProUGUI statusLabel;
        TextMeshProUGUI coopLabel;
        TMP_InputField nameField;
        Button createButton;
        Button leaveButton;
        Button renameButton;
        Button coopButton;
        int nameGroup;
        int signature;
        float nextPoll;
        float statusUntil;

        protected override void Build()
        {
            host = InventoryUi.PrepareHost(this);
            Image background = UiKit.Panel(host, "Fundo", new Color(0.03f, 0.036f, 0.045f, 0.9f));
            UiKit.Stretch(background.rectTransform);
            window = InventoryUi.Window(host, "Grupo", new Vector2(windowWidth, windowHeight));
            window.anchoredPosition = new Vector2(0f, -ScreenTabs.height * 0.5f);
            tabs = ScreenTabs.Create(host, root, ScreenTab.Group);
            TextMeshProUGUI header = InventoryUi.Header(window, "Grupo", 50f);
            header.fontSize = UiTheme.headerSize;
            closeNote = InventoryUi.HeaderNote((RectTransform)header.transform.parent, "", UiTheme.textDim);
            RectTransform left = Box("SeuGrupo", "Seu grupo", new Vector2(16f, -66f), new Vector2(470f, 420f));
            groupLabel = InventoryUi.Text(left, "", UiTheme.bodySize, UiTheme.text, new Vector2(14f, -34f), new Vector2(440f, 30f));
            groupLabel.fontStyle = FontStyles.Bold;
            groupLabel.textWrappingMode = TextWrappingModes.NoWrap;
            groupLabel.overflowMode = TextOverflowModes.Ellipsis;
            createButton = InventoryUi.SmallButton(left, "Criar", "Criar grupo", CreateGroup, new Vector2(14f, -72f), new Vector2(210f, 42f));
            leaveButton = InventoryUi.SmallButton(left, "Sair", "Sair do grupo", LeaveGroup, new Vector2(236f, -72f), new Vector2(210f, 42f));
            nameField = UiKit.InputField(left, "Nome", "Nome do grupo", UiTheme.smallSize + 1f);
            nameField.characterLimit = 20;
            nameField.lineType = TMP_InputField.LineType.SingleLine;
            nameField.richText = false;
            UiKit.Place((RectTransform)nameField.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -122f), new Vector2(300f, 38f));
            nameField.onSubmit.AddListener(SubmitName);
            renameButton = InventoryUi.SmallButton(left, "Renomear", "Renomear", Rename, new Vector2(324f, -122f), new Vector2(122f, 38f));
            membersContent = ListArea(left, -170f);
            RectTransform right = Box("Jogadores", "Jogadores no servidor", new Vector2(502f, -66f), new Vector2(522f, 420f));
            playersContent = ListArea(right, -34f);
            playersEmpty = UiKit.Label(right, "Vazio", "Ninguém mais está online.\nSeus amigos veem este mundo em \"Entrar\" quando estão na mesma rede.", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(playersEmpty.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(460f, 60f));
            RectTransform bottom = Box("Convites", "Convites recebidos", new Vector2(16f, -500f), new Vector2(1008f, 160f));
            invitesContent = ListArea(bottom, -34f);
            invitesEmpty = UiKit.Label(bottom, "Vazio", "Nenhum convite no momento.", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(invitesEmpty.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -14f), new Vector2(600f, 30f));
            RectTransform coop = Box("Coop", "Modo do mundo", new Vector2(16f, -670f), new Vector2(1008f, 72f));
            coopLabel = InventoryUi.Text(coop, "", UiTheme.smallSize, UiTheme.text, new Vector2(14f, -34f), new Vector2(740f, 28f));
            coopLabel.textWrappingMode = TextWrappingModes.NoWrap;
            coopButton = UiKit.Button(coop, "Alternar", "", ToggleCoop, UiTheme.smallSize);
            UiKit.Place((RectTransform)coopButton.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(220f, 44f));
            TextMeshProUGUI hint = UiKit.Label(window, "Dica", "Aliados não se ferem, dividem portas, caixas e território, e aparecem no minimapa e no mapa.", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Left);
            hint.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Place(hint.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(18f, 14f), new Vector2(760f, 28f));
            statusLabel = UiKit.Label(window, "Status", "", UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.Right);
            statusLabel.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Place(statusLabel.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-18f, 14f), new Vector2(400f, 28f));
        }

        RectTransform Box(string name, string title, Vector2 position, Vector2 size)
        {
            Image box = UiKit.Panel(window, name, new Color(0f, 0f, 0f, 0.22f), false);
            RectTransform rect = box.rectTransform;
            UiKit.Place(rect, new Vector2(0f, 1f), new Vector2(0f, 1f), position, size);
            InventoryUi.Frame(rect, UiTheme.border, 1f);
            InventoryUi.SectionLabel(rect, title, new Vector2(14f, -8f), size.x - 28f);
            return rect;
        }

        RectTransform ListArea(RectTransform box, float top)
        {
            ScrollRect scroll = InventoryUi.ScrollArea(box, "Lista", out RectTransform content);
            UiKit.Stretch((RectTransform)scroll.transform, 8f, 6f, -top, 8f);
            return content;
        }

        public static void AddShortcut(Transform header, Vector2 position)
        {
            Button button = UiKit.Button(header, "Grupo", "Grupo", OpenFromAnywhere, UiTheme.smallSize);
            var rect = (RectTransform)button.transform;
            UiKit.Place(rect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), position, new Vector2(104f, 30f));
            UiKit.Outline(rect, UiTheme.border, 1f);
        }

        static void OpenFromAnywhere()
        {
            if (Game.ui != null) Game.ui.OpenGroup();
        }

        protected override void OnOpened()
        {
            closeNote.text = GameInput.KeyLabel(GameButton.Group) + " ou Esc fecha";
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
            if (!ready) groupLabel.text = "Grupos ficam disponíveis dentro de um mundo.";
            else if (myGroup > 0) groupLabel.text = UiCoreStyle.Escape(groups.GroupName(myGroup));
            else groupLabel.text = "Sem grupo. Convide alguém ao lado!";
            groupLabel.color = myGroup > 0 ? UiTheme.good : UiTheme.textDim;
            bool coop = ready && GroupManager.isCoop;
            bool leader = ready && groups.IsLeader(local);
            InventoryUi.SetInteractable(createButton, ready && myGroup == 0);
            InventoryUi.SetInteractable(leaveButton, ready && myGroup > 0 && !coop);
            InventoryUi.SetInteractable(renameButton, leader);
            nameField.interactable = leader;
            if (nameGroup != myGroup || !leader)
            {
                nameGroup = myGroup;
                nameField.SetTextWithoutNotify(myGroup > 0 ? groups.GroupName(myGroup) : string.Empty);
            }
            coopLabel.text = coop ? UiKit.Colored("<b>Co-op ligado:</b>", UiTheme.good) + " todos os jogadores estão no mesmo grupo." : "<b>Livre:</b> cada um escolhe o próprio grupo. Quem não é aliado pode atacar você.";
            coopButton.gameObject.SetActive(ready && Game.isHost);
            coopButton.GetComponentInChildren<TextMeshProUGUI>().text = coop ? "Desligar co-op" : "Juntar todos (co-op)";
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
                bool sameGroup = myGroup > 0 && theirGroup == myGroup;
                bool cooling = invitedAt.TryGetValue(player.OwnerClientId, out float sentAt) && now - sentAt < inviteCooldown;
                if (sameGroup)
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
                row.dot.color = sameGroup ? UiTheme.good : theirGroup > 0 ? UiTheme.info : UiTheme.textDim;
                row.primaryLabel.text = sameGroup ? "Aliado" : cooling ? "Convidado" : "Convidar";
                InventoryUi.SetInteractable(row.primary, ready && !sameGroup && !cooling);
            }
            Trim(memberRows, members);
            Trim(playerRows, others);
            membersContent.sizeDelta = new Vector2(0f, members * (rowHeight + 4f) + 4f);
            playersContent.sizeDelta = new Vector2(0f, others * (rowHeight + 4f) + 4f);
            playersEmpty.enabled = others == 0;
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
            invitesEmpty.enabled = invites == 0;
        }

        Row RowAt(List<Row> rows, int index, RectTransform content, bool withButton)
        {
            while (rows.Count <= index) rows.Add(CreateRow(rows, content, withButton));
            Row row = rows[index];
            if (!row.rect.gameObject.activeSelf) row.rect.gameObject.SetActive(true);
            row.rect.anchoredPosition = new Vector2(0f, -4f - index * (rowHeight + 4f));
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
            row.background = UiKit.Panel(content, "Linha", UiTheme.panelLight);
            row.rect = row.background.rectTransform;
            row.rect.anchorMin = new Vector2(0f, 1f);
            row.rect.anchorMax = new Vector2(1f, 1f);
            row.rect.pivot = new Vector2(0.5f, 1f);
            row.rect.sizeDelta = new Vector2(-8f, rowHeight);
            row.dot = UiKit.Panel(row.rect, "Ponto", UiTheme.textDim, false);
            row.dot.sprite = MapIcons.circleSprite;
            UiKit.Place(row.dot.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(12f, 0f), new Vector2(12f, 12f));
            row.name = InventoryUi.Text(row.rect, "", UiTheme.smallSize + 1f, UiTheme.text, new Vector2(34f, -4f), new Vector2(240f, 24f));
            row.name.fontStyle = FontStyles.Bold;
            row.name.textWrappingMode = TextWrappingModes.NoWrap;
            row.name.overflowMode = TextOverflowModes.Ellipsis;
            row.status = InventoryUi.Text(row.rect, "", UiTheme.tinySize, UiTheme.textDim, new Vector2(34f, -27f), new Vector2(240f, 20f));
            row.status.textWrappingMode = TextWrappingModes.NoWrap;
            row.status.overflowMode = TextOverflowModes.Ellipsis;
            if (!withButton) return row;
            bool invite = owner == inviteRows;
            if (owner == memberRows)
            {
                row.primary = UiKit.Button(row.rect, "Remover", "Remover", () => Kick(row), UiTheme.smallSize);
                row.primaryLabel = row.primary.GetComponentInChildren<TextMeshProUGUI>();
                UiKit.Place((RectTransform)row.primary.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-8f, 0f), new Vector2(104f, 36f));
                return row;
            }
            row.primary = UiKit.Button(row.rect, "Principal", invite ? "Aceitar" : "Convidar", () => PressPrimary(row, invite), UiTheme.smallSize);
            row.primaryLabel = row.primary.GetComponentInChildren<TextMeshProUGUI>();
            UiKit.Place((RectTransform)row.primary.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(invite ? -126f : -8f, 0f), new Vector2(130f, 38f));
            if (invite)
            {
                row.secondary = UiKit.Button(row.rect, "Recusar", "Recusar", () => Decline(row), UiTheme.smallSize);
                UiKit.Place((RectTransform)row.secondary.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-8f, 0f), new Vector2(110f, 38f));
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
