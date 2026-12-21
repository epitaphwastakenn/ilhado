using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public class ServerRowClick : MonoBehaviour, IPointerClickHandler
    {
        public ServerListView list;
        public int index;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (list != null && eventData.button == PointerEventData.InputButton.Left && eventData.clickCount >= 2) list.Join(index);
        }
    }

    public class ServerListView : MonoBehaviour
    {
        public const float rowHeight = 62f;
        public const float rowSpacing = 6f;

        class Row
        {
            public GameObject root;
            public CanvasGroup group;
            public Image background;
            public Image ping;
            public TextMeshProUGUI title;
            public TextMeshProUGUI details;
            public TextMeshProUGUI players;
            public TextMeshProUGUI pingLabel;
            public TextMeshProUGUI reason;
            public Button join;
            public LanServer server;
        }

        readonly List<Row> rows = new List<Row>();
        readonly StringBuilder builder = new StringBuilder(160);
        RectTransform content;
        TextMeshProUGUI emptyLabel;
        int shownVersion = -1;
        int shownStage = -1;

        public int count { get; private set; }
        public RectTransform rectTransform => (RectTransform)transform;

        public static LanDiscovery discovery => Game.session != null ? Game.session.discovery : null;

        public static ServerListView Create(Transform parent, string name, bool withEmptyState)
        {
            RectTransform content = UiKit.ScrollList(parent, name, out ScrollRect scroll, rowSpacing);
            scroll.scrollSensitivity = 40f;
            var view = scroll.gameObject.AddComponent<ServerListView>();
            view.content = content;
            if (!withEmptyState) return view;
            view.emptyLabel = UiKit.Label(scroll.transform, "Empty", string.Empty, UiTheme.bodySize - 1f, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Stretch(view.emptyLabel.rectTransform, 40f, 40f, 16f, 16f);
            return view;
        }

        void OnEnable()
        {
            shownVersion = -1;
            shownStage = -1;
        }

        void Update()
        {
            LanDiscovery source = discovery;
            if (source == null) return;
            if (source.version != shownVersion)
            {
                shownVersion = source.version;
                Render(source.servers);
            }
            if (emptyLabel != null && count == 0) ShowSearching(source.searchSeconds);
        }

        public void Join(int index)
        {
            if (index < 0 || index >= count) return;
            LanServer server = rows[index].server;
            SessionManager session = Game.session;
            if (session == null || server == null) return;
            if (!server.compatible)
            {
                if (UpdateManager.instance != null && UpdateManager.IsNewerHost(server.info.version))
                {
                    UpdateManager.OfferFor(server.info.version);
                    return;
                }
                GameEvents.Notify("Esse servidor usa a versão " + ReadableVersion(server.info.version) + " e você tem a " + Application.version + ". Usem a mesma versão do jogo.", UiTheme.bad);
                return;
            }
            Sfx.Play(SfxId.UiConfirm, 0.6f);
            session.Join(server.address, server.info.gamePort);
        }

        void ShowSearching(float seconds)
        {
            int stage = seconds < 5f ? Mathf.FloorToInt(seconds * 2.5f) % 3 : 3;
            if (stage == shownStage) return;
            shownStage = stage;
            emptyLabel.text = stage < 3 ? "Procurando servidores" + new string('.', stage + 1) : "Nenhum servidor aberto por enquanto. A lista se atualiza sozinha.\n" + UiKit.Colored("Quem hospeda precisa estar com o mundo aberto, na mesma rede (Radmin VPN ou Wi-Fi). Se o Windows perguntar, permita o Ilhado no firewall.", UiTheme.textDim);
        }

        void Render(IReadOnlyList<LanServer> servers)
        {
            count = servers.Count;
            while (rows.Count < count) rows.Add(CreateRow(rows.Count));
            for (int i = 0; i < rows.Count; i++)
            {
                Row row = rows[i];
                bool show = i < count;
                if (row.root.activeSelf != show) row.root.SetActive(show);
                if (show) Fill(row, servers[i]);
            }
            shownStage = -1;
            if (emptyLabel != null) emptyLabel.gameObject.SetActive(count == 0);
        }

        void Fill(Row row, LanServer server)
        {
            row.server = server;
            LanServerInfo info = server.info;
            bool available = server.compatible && !server.full;
            builder.Clear();
            builder.Append("Jogo de ").Append(UiCoreStyle.Escape(string.IsNullOrEmpty(info.hostName) ? "alguém" : info.hostName));
            row.title.text = builder.ToString();
            MapDefinition map = Game.data != null ? Game.data.Map(info.mapIndex) : null;
            builder.Clear();
            builder.Append(UiCoreStyle.Escape(info.worldName)).Append("  ·  ").Append(map != null ? map.displayName : "Mapa ?").Append("  ·  Dia ").Append(info.day);
            if (info.coop) builder.Append("  ·  ").Append(UiKit.Colored("Co-op", UiTheme.good));
            else builder.Append(info.pvp ? "  ·  PvP" : "  ·  Sem PvP");
            row.details.text = builder.ToString();
            row.players.text = info.players + "/" + info.maxPlayers;
            row.pingLabel.text = server.ping < 0 ? "..." : server.ping < 1 ? "<1 ms" : server.ping + " ms";
            row.ping.color = server.ping < 0 ? UiTheme.textDim : server.ping < 80 ? UiTheme.good : server.ping < 180 ? UiTheme.accent : UiTheme.bad;
            row.group.alpha = available ? 1f : 0.5f;
            bool update = !server.compatible && UpdateManager.instance != null && UpdateManager.IsNewerHost(info.version);
            if (row.join.gameObject.activeSelf != (available || update)) row.join.gameObject.SetActive(available || update);
            UiCoreStyle.SetCaption(row.join, update ? "Atualizar" : "Entrar");
            row.reason.text = available || update ? string.Empty : !server.compatible ? "Versão " + ReadableVersion(info.version) + "\n(você: " + Application.version + ")" : "Lotado";
        }

        static string ReadableVersion(string version)
        {
            int dash = version != null ? version.IndexOf('-') : -1;
            return dash >= 0 && dash + 1 < version.Length ? UiCoreStyle.Escape(version.Substring(dash + 1)) : "desconhecida";
        }

        Row CreateRow(int index)
        {
            var row = new Row();
            row.background = UiKit.Panel(content, "Server", UiTheme.slot);
            RectTransform rect = row.background.rectTransform;
            rect.sizeDelta = new Vector2(0f, rowHeight);
            row.root = rect.gameObject;
            row.group = row.root.AddComponent<CanvasGroup>();
            var click = row.root.AddComponent<ServerRowClick>();
            click.list = this;
            click.index = index;
            row.title = UiCoreStyle.Line(UiKit.Label(rect, "Title", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.TopLeft));
            row.title.fontStyle = FontStyles.Bold;
            UiKit.Stretch(row.title.rectTransform, 14f, 316f, 7f, 28f);
            row.details = UiCoreStyle.Line(UiKit.Label(rect, "Details", string.Empty, UiTheme.smallSize - 1f, UiTheme.textDim, TextAlignmentOptions.BottomLeft));
            UiKit.Stretch(row.details.rectTransform, 14f, 316f, 30f, 7f);
            var right = new Vector2(1f, 0.5f);
            row.players = UiCoreStyle.Line(UiKit.Label(rect, "Players", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            row.players.fontStyle = FontStyles.Bold;
            UiKit.Place(row.players.rectTransform, right, right, new Vector2(-244f, 0f), new Vector2(64f, 40f));
            row.ping = UiKit.Panel(rect, "PingDot", UiTheme.good, false);
            row.ping.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(row.ping.rectTransform, right, right, new Vector2(-226f, 0f), new Vector2(10f, 10f));
            row.pingLabel = UiCoreStyle.Line(UiKit.Label(rect, "Ping", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Left));
            UiKit.Place(row.pingLabel.rectTransform, right, right, new Vector2(-148f, 0f), new Vector2(72f, 40f));
            row.join = UiCoreStyle.AccentButton(rect, "Join", "Entrar", () => Join(index), UiTheme.smallSize + 1f);
            UiKit.Place((RectTransform)row.join.transform, right, right, new Vector2(-8f, 0f), new Vector2(130f, 42f));
            row.reason = UiKit.Label(rect, "Reason", string.Empty, UiTheme.tinySize, UiTheme.bad, TextAlignmentOptions.Center);
            UiKit.Place(row.reason.rectTransform, right, right, new Vector2(-8f, 0f), new Vector2(136f, 44f));
            return row;
        }
    }
}
