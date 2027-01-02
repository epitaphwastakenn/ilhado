using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class MapScreen
    {
        const float auroraWidth = windowWidth - viewSize - UiTheme.gapLarge * 3f;
        const float auroraFloor = 6f;
        const float auroraRow = 24f;
        const float auroraPad = 14f;

        readonly List<Marker> auroraMarkers = new List<Marker>();
        readonly TextMeshProUGUI[] auroraLines = new TextMeshProUGUI[3];
        RectTransform auroraCard;
        TextMeshProUGUI auroraClock;
        TextMeshProUGUI auroraFrom;
        TextMeshProUGUI auroraWords;
        Marker auroraDrop;
        bool auroraShown;
        float auroraNext;
        float auroraHeight;

        public bool showsAurora => auroraShown;
        public int auroraPatrols { get; private set; }

        void BuildAurora(RectTransform side)
        {
            Image back = UiKit.Panel(side, "Escuta", UiTheme.row, false);
            auroraCard = back.rectTransform;
            UiKit.Place(auroraCard, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(auroraWidth, 100f));
            InventoryUi.Frame(auroraCard, UiTheme.border, 1f);
            Image stripe = UiKit.Panel(auroraCard, "Faixa", AuroraNet.tint, false);
            UiCoreStyle.LeftStripe(stripe.rectTransform, 4f);
            TextMeshProUGUI title = AuroraLine("Titulo", UiTheme.smallSize, AuroraNet.tint, -9f, auroraRow);
            title.text = "Escuta da Rede Aurora";
            title.fontStyle = FontStyles.Bold;
            auroraClock = AuroraLine("Tempo", UiTheme.smallSize, UiTheme.text, -9f, auroraRow);
            auroraClock.alignment = TextAlignmentOptions.Right;
            for (int i = 0; i < auroraLines.Length; i++) auroraLines[i] = AuroraLine("Linha", UiTheme.smallSize, UiTheme.text, -37f - i * auroraRow, auroraRow);
            auroraFrom = AuroraLine("Origem", UiTheme.tinySize, AuroraNet.tint, 0f, 20f);
            auroraWords = AuroraLine("Mensagem", UiTheme.smallSize - 1f, UiTheme.textSoft, 0f, 20f);
            auroraWords.textWrappingMode = TextWrappingModes.Normal;
            auroraWords.alignment = TextAlignmentOptions.TopLeft;
            auroraCard.gameObject.SetActive(false);
        }

        TextMeshProUGUI AuroraLine(string name, float size, Color color, float y, float tall)
        {
            TextMeshProUGUI label = UiCoreStyle.Line(UiKit.Label(auroraCard, name, string.Empty, size, color, TextAlignmentOptions.Left));
            UiKit.Place(label.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(auroraPad, y), new Vector2(auroraWidth - auroraPad * 2f, tall));
            return label;
        }

        void SeatAurora(float height)
        {
            auroraHeight = height;
            float floor = height > 0f ? height + UiTheme.gapLarge - auroraFloor : 0f;
            RectTransform list = (RectTransform)listScroll.transform;
            if (list.offsetMin.y != floor) list.offsetMin = new Vector2(list.offsetMin.x, floor);
            if (height > 0f) auroraCard.sizeDelta = new Vector2(auroraWidth, height);
        }

        void UpdateAurora(TerrainGenerator terrain, float time)
        {
            AuroraNet net = AuroraNet.instance;
            bool show = net != null && net.isOn;
            if (show != auroraShown)
            {
                auroraShown = show;
                auroraNext = 0f;
                auroraCard.gameObject.SetActive(show);
            }
            if (!show)
            {
                auroraPatrols = 0;
                if (auroraHeight > 0f) SeatAurora(0f);
                for (int i = 0; i < auroraMarkers.Count; i++) Hide(auroraMarkers[i]);
                return;
            }
            AuroraIntel intel = net.intel.Value;
            if (time >= auroraNext)
            {
                auroraNext = time + 0.5f;
                WriteAurora(net, intel);
            }
            if (auroraDrop == null)
            {
                auroraDrop = CreateMarker(dynamicLayer, MarkStyle.Icon(2), 32f, AuroraNet.tint, string.Empty, "Carga");
                auroraDrop.clamp = true;
                auroraDrop.halo = CreateHalo(auroraDrop, AuroraNet.tint);
                auroraMarkers.Add(auroraDrop);
            }
            if (intel.hasDrop)
            {
                SetMarkerLabel(auroraDrop, "Próxima carga " + AuroraNet.Soon((float)(intel.dropAt - net.clock)));
                auroraDrop.world = intel.drop;
                Place(auroraDrop, terrain);
                Pulse(auroraDrop, time, 1.6f);
            }
            else Hide(auroraDrop);
            auroraPatrols = net.patrols.Count;
            for (int i = 0; i < auroraPatrols; i++)
            {
                if (i + 1 >= auroraMarkers.Count) auroraMarkers.Add(CreateMarker(dynamicLayer, MapIcons.diamondSprite, 26f, AuroraNet.patrolColor, "P", "Polícia"));
                Marker marker = auroraMarkers[i + 1];
                AuroraPatrol squad = net.patrols[i];
                SetMarkerLabel(marker, squad.officers > 1 ? "Polícia (" + squad.officers + ")" : "Polícia");
                marker.world = squad.position;
                Place(marker, terrain);
            }
            for (int i = auroraPatrols + 1; i < auroraMarkers.Count; i++) Hide(auroraMarkers[i]);
        }

        void WriteAurora(AuroraNet net, AuroraIntel intel)
        {
            int left = Mathf.CeilToInt(net.listenLeft);
            auroraClock.text = left / 60 + ":" + (left % 60).ToString("00");
            auroraLines[0].text = Row("Carga", intel.hasDrop ? AuroraNet.Soon((float)(intel.dropAt - net.clock)) : SupplyDropSystem.visible != null && SupplyDropSystem.visible.Count > 0 ? "já está no mapa" : "nada no céu");
            WeatherSystem weather = WeatherSystem.instance;
            string sky = intel.sky != WeatherKind.Clear ? WeatherPlan.Of(intel.sky).title + " " + AuroraNet.Soon((float)(intel.skyAt - net.clock)) : "tempo firme";
            auroraLines[1].text = Row(weather != null && weather.isLive ? "Depois" : "Clima", sky);
            int officers = 0;
            for (int i = 0; i < net.patrols.Count; i++) officers += net.patrols[i].officers;
            auroraLines[2].text = Row("Polícia", officers == 0 ? "ninguém na rua" : Nearest(net));
            AuroraCatch note = net.caught.Value;
            bool heard = note.at > 0d;
            float y = 37f + auroraLines.Length * auroraRow;
            UiKit.SetActive(auroraFrom, heard);
            UiKit.SetActive(auroraWords, heard);
            if (heard)
            {
                string words = AuroraNotes.Write(note.number, intel, net.clock);
                auroraFrom.text = AuroraNotes.Of(note.number).from;
                if (auroraWords.text != words) auroraWords.text = words;
                float room = auroraWidth - auroraPad * 2f;
                float tall = UiCoreStyle.Measure(auroraWords, words, room).y + 3f;
                UiKit.Place(auroraFrom.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(auroraPad, -y - 7f), new Vector2(room, 20f));
                UiKit.Place(auroraWords.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(auroraPad, -y - 28f), new Vector2(room, tall));
                y += 28f + tall;
            }
            SeatAurora(y + 10f);
        }

        static string Row(string name, string text) => UiKit.Colored(name + ":", UiTheme.textDim) + " " + text;

        static string Nearest(AuroraNet net)
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null) return "no mapa";
            float best = float.MaxValue;
            for (int i = 0; i < net.patrols.Count; i++)
            {
                Vector3 way = net.patrols[i].position - player.transform.position;
                way.y = 0f;
                best = Mathf.Min(best, way.magnitude);
            }
            return "a mais perto a " + Mathf.Max(5, Mathf.RoundToInt(best / 5f) * 5) + " m";
        }
    }
}
