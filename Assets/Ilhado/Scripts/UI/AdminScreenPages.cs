using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class AdminScreen
    {
        const float playerRowHeight = 156f;
        const float serverRowHeight = 58f;

        sealed class PlayerRow
        {
            public RectTransform rect;
            public TextMeshProUGUI title;
            public TextMeshProUGUI note;
            public Button goTo;
            public Button bring;
            public Button god;
            public Button fly;
            public Button grant;
            public ulong client;
            public TextMeshProUGUI fame;
            public Button clearBounty;
        }

        sealed class SwitchRow
        {
            public MenuToggle toggle;
            public Func<bool> read;
        }

        readonly List<PlayerRow> playerRows = new List<PlayerRow>();
        readonly List<SwitchRow> switches = new List<SwitchRow>();
        RectTransform playersContent;
        PlayerRow everyoneRow;
        float serverY;

        void BuildPlayers(RectTransform body)
        {
            playersArea = UiKit.CreateRect("Jogadores", body);
            UiKit.Stretch(playersArea);
            ScrollRect scroll = UiCoreStyle.ScrollArea(playersArea, "Rolagem", out playersContent);
            UiKit.Stretch((RectTransform)scroll.transform);
            everyoneRow = CreatePlayerRow();
        }

        PlayerRow CreatePlayerRow()
        {
            var row = new PlayerRow { client = AdminSystem.everyone };
            row.rect = UiKit.Panel(playersContent, "Jogador", UiTheme.row, false).rectTransform;
            row.title = UiCoreStyle.Line(UiKit.Label(row.rect, "Nome", string.Empty, UiTheme.bodySize, UiTheme.text));
            row.title.fontStyle = FontStyles.Bold;
            UiCoreStyle.TopLeft(row.title.rectTransform, 16f, 10f, 460f, 30f);
            row.note = UiCoreStyle.Line(UiKit.Label(row.rect, "Estado", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Right));
            UiKit.Place(row.note.rectTransform, Vector2.one, Vector2.one, new Vector2(-16f, -10f), new Vector2(460f, 30f));
            float x = 16f;
            row.goTo = RowButton(row, "Ir até", AdminAction.GoTo, ref x, 104f);
            row.bring = RowButton(row, "Trazer", AdminAction.Bring, ref x, 104f);
            RowButton(row, "Curar", AdminAction.Heal, ref x, 104f);
            RowButton(row, "Matar", AdminAction.Kill, ref x, 104f);
            row.god = RowButton(row, "Modo deus", AdminAction.God, ref x, 140f);
            row.fly = RowButton(row, "Voar", AdminAction.Fly, ref x, 104f);
            row.grant = RowButton(row, "Dar painel", AdminAction.Grant, ref x, 170f);
            x = 16f;
            FameButton(row, "-25", AdminAction.Reputation, -25, ref x, 70f);
            FameButton(row, "+25", AdminAction.Reputation, 25, ref x, 70f);
            FameButton(row, "Zerar", AdminAction.ClearReputation, 1, ref x, 90f);
            row.clearBounty = FameButton(row, "Tirar recompensa", AdminAction.ClearBounty, 1, ref x, 180f);
            row.fame = UiCoreStyle.Line(UiKit.Label(row.rect, "Reputacao", string.Empty, UiTheme.smallSize, UiTheme.textSoft));
            UiCoreStyle.TopLeft(row.fame.rectTransform, x + UiTheme.gapSmall, 102f, 460f, UiTheme.buttonHeight);
            return row;
        }

        static Button FameButton(PlayerRow row, string text, AdminAction action, int amount, ref float x, float width)
        {
            Button button = UiCoreStyle.Button(row.rect, text, text, () => AdminSystem.Ask(action, string.Empty, amount, row.client), UiTheme.smallSize);
            UiCoreStyle.TopLeft((RectTransform)button.transform, x, 102f, width, UiTheme.buttonHeight);
            x += width + UiTheme.gapSmall;
            return button;
        }

        static Button RowButton(PlayerRow row, string text, AdminAction action, ref float x, float width)
        {
            Button button = UiCoreStyle.Button(row.rect, text, text, () => AdminSystem.Ask(action, string.Empty, 1, row.client), UiTheme.smallSize);
            UiCoreStyle.TopLeft((RectTransform)button.transform, x, 50f, width, UiTheme.buttonHeight);
            x += width + UiTheme.gapSmall;
            return button;
        }

        void RefreshPlayers()
        {
            if (page != AdminPage.Players) return;
            bool hosting = Game.isHost;
            List<PlayerAgent> players = Players().OrderBy(player => player != Game.localPlayer).ThenBy(player => player.OwnerClientId).ToList();
            ShowRow(everyoneRow, null, players, hosting, 0);
            for (int i = 0; i < players.Count; i++)
            {
                if (i >= playerRows.Count) playerRows.Add(CreatePlayerRow());
                ShowRow(playerRows[i], players[i], players, hosting, i + 1);
            }
            for (int i = players.Count; i < playerRows.Count; i++) playerRows[i].rect.gameObject.SetActive(false);
            playersContent.sizeDelta = new Vector2(0f, (players.Count + 1) * (playerRowHeight + tileGap));
        }

        void ShowRow(PlayerRow row, PlayerAgent player, List<PlayerAgent> players, bool hosting, int order)
        {
            bool all = player == null;
            bool self = player != null && player == Game.localPlayer;
            row.client = all ? AdminSystem.everyone : player.OwnerClientId;
            row.rect.gameObject.SetActive(true);
            float width = windowWidth - navWidth - UiTheme.gapLarge * 3f - UiCoreStyle.scrollbarSpace;
            UiCoreStyle.TopLeft(row.rect, 0f, order * (playerRowHeight + tileGap), width, playerRowHeight);
            bool host = !all && player.OwnerClientId == Unity.Netcode.NetworkManager.ServerClientId;
            bool admin = !all && AdminSystem.IsAdmin(player);
            InventoryUi.SetText(row.title, all ? "Todos" : UiCoreStyle.Escape(player.displayName) + (self ? " (você)" : string.Empty));
            InventoryUi.SetText(row.note, all ? players.Count + (players.Count == 1 ? " jogador" : " jogadores") : (host ? "Anfitrião · " : admin ? "Admin · " : string.Empty) + (player.isAlive ? Mathf.CeilToInt(player.vitals.health.Value) + " de vida" : "Morto"));
            InventoryUi.SetColor(row.note, admin ? UiTheme.accent : UiTheme.textDim);
            int fame = all ? 0 : player.reputation.Value;
            int prize = all ? players.Sum(one => one.bounty.Value) : player.bounty.Value;
            InventoryUi.SetText(row.fame, all ? "Reputação de todos" : "Reputação " + UiKit.Colored(Reputation.Signed(fame), Reputation.ColorOf(fame)) + " · " + Reputation.TierName(fame) + (prize > 0 ? " · " + UiKit.Colored("Recompensa " + prize, UiTheme.accent) : string.Empty));
            row.clearBounty.interactable = prize > 0;
            row.goTo.interactable = !all && !self;
            row.bring.interactable = all ? players.Count > 1 : !self;
            PaintSwitch(row.god, all ? players.Count > 0 && players.TrueForAll(one => AdminSystem.Has(one, AdminMark.God)) : AdminSystem.Has(player, AdminMark.God));
            PaintSwitch(row.fly, all ? players.Count > 0 && players.TrueForAll(one => AdminSystem.Has(one, AdminMark.Fly)) : AdminSystem.Has(player, AdminMark.Fly));
            row.grant.gameObject.SetActive(hosting && !all && !host);
            UiCoreStyle.SetCaption(row.grant, admin ? "Tirar painel" : "Dar painel");
            PaintSwitch(row.grant, admin);
        }

        static void PaintSwitch(Button button, bool on) => UiCoreStyle.Paint(button, on ? UiTheme.accentFill : UiTheme.button, on ? UiTheme.accentFillHover : UiTheme.buttonHover);

        void BuildServer(RectTransform body)
        {
            serverArea = UiKit.CreateRect("Servidor", body);
            UiKit.Stretch(serverArea);
            AddSwitch("Munição infinita para todos", AdminAction.InfiniteAmmo, () => AdminSystem.endlessAmmo);
            AddSwitch("PvP", AdminAction.Pvp, () => Game.world != null && Game.world.pvp.Value);
            AddSwitch("Todos no mesmo grupo", AdminAction.Coop, () => Game.world != null && Game.world.coop.Value);
            AddButtons("Hora", ("Dia", AdminAction.Day, ""), ("Noite", AdminAction.Night, ""));
            AddButtons("Clima", ("Limpo", AdminAction.Weather, "limpo"), ("Chuva", AdminAction.Weather, "chuva"), ("Tempestade", AdminAction.Weather, "tempestade"), ("Neblina", AdminAction.Weather, "neblina"));
            AddButtons(string.Empty, ("Neve", AdminAction.Weather, "neve"), ("Nevasca", AdminAction.Weather, "nevasca"), ("Areia", AdminAction.Weather, "areia"), ("Calor", AdminAction.Weather, "calor"));
            AddButtons(string.Empty, ("Tornado", AdminAction.Weather, "tornado"), ("Vulcão (só na Ilha)", AdminAction.Weather, "vulcao"));
            AddButtons("Carga aérea", ("Chamar agora", AdminAction.Supply, ""), ("Cair aqui perto", AdminAction.Supply, "perto"));
            AddButtons("Limpar", ("Criaturas a 100 m", AdminAction.ClearEnemies, ""), ("Todos os chefes", AdminAction.ClearBosses, ""));
            AddButtons("Mundo", ("Salvar agora", AdminAction.Save, ""));
        }

        RectTransform ServerRow(string label)
        {
            RectTransform row = UiKit.CreateRect("Linha", serverArea);
            UiCoreStyle.Top(row, serverRowHeight).anchoredPosition = new Vector2(0f, -serverY);
            serverY += serverRowHeight;
            TextMeshProUGUI title = UiCoreStyle.Line(UiKit.Label(row, "Nome", label, UiTheme.bodySize, UiTheme.textSoft));
            UiKit.Stretch(title.rectTransform, 4f, 0f, 0f, 0f);
            return row;
        }

        void AddSwitch(string label, AdminAction action, Func<bool> read)
        {
            RectTransform row = ServerRow(label);
            RectTransform area = UiKit.CreateRect("Chave", row);
            UiKit.Place(area, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(340f, 0f), new Vector2(220f, toolHeight));
            switches.Add(new SwitchRow { toggle = MenuWidgets.ToggleIn(area, value => AdminSystem.Ask(action)), read = read });
        }

        void AddButtons(string label, params (string text, AdminAction action, string id)[] options)
        {
            RectTransform row = ServerRow(label);
            float width = options.Length <= 2 ? 200f : 150f;
            for (int i = 0; i < options.Length; i++)
            {
                (string text, AdminAction action, string id) option = options[i];
                Button button = UiCoreStyle.Button(row, option.text, option.text, () => AdminSystem.Ask(option.action, option.id), UiTheme.smallSize);
                UiKit.Place((RectTransform)button.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(340f + i * (width + UiTheme.gapSmall), 0f), new Vector2(width, UiTheme.buttonHeight));
            }
        }

        void RefreshServer()
        {
            if (page != AdminPage.Server) return;
            foreach (SwitchRow row in switches)
            {
                bool on = row.read();
                if (row.toggle.value != on) row.toggle.Set(on);
            }
        }
    }
}
