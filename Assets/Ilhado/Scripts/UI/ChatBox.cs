using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public class ChatBox : MonoBehaviour, IHudElement
    {
        public int visibleLines = 8;
        public int openLines = 14;
        public float fadeAfter = 10f;
        public float fadeTime = 1f;
        public float width = 560f;
        public int maxLength = 160;
        public string groupPrefix = "/g ";

        static readonly Color[] nameColors =
        {
            new Color32(120, 200, 255, 255),
            new Color32(150, 230, 130, 255),
            new Color32(255, 170, 110, 255),
            new Color32(220, 150, 255, 255),
            new Color32(255, 220, 120, 255),
            new Color32(120, 230, 210, 255),
            new Color32(255, 140, 170, 255),
            new Color32(190, 200, 255, 255)
        };

        class Line
        {
            public RectTransform rect;
            public CanvasGroup group;
            public TextMeshProUGUI label;
            public float time;
            public bool used;
        }

        Hud hud;
        HudSlot slot;
        RectTransform area;
        RectTransform linesRoot;
        TMP_InputField input;
        TextMeshProUGUI channelLabel;
        Image channelBadge;
        readonly List<Line> order = new List<Line>();
        int openFrame = -100;
        bool pendingHide;
        bool groupChannel;

        public bool isOpen { get; private set; }
        public int closeFrame { get; private set; } = -100;
        public bool closedRecently => Time.frameCount - closeFrame <= 1;

        public void Build(Hud owner)
        {
            hud = owner;
            area = UiKit.CreateRect("Area", transform);
            UiKit.Place(area, Vector2.zero, Vector2.zero, new Vector2(HudStack.edge, HudStack.edge), new Vector2(width, 40f));
            slot = hud.stack.Add(HudZone.Vitals, area, 100);
            slot.Show(true, 0f);
            linesRoot = UiKit.CreateRect("Lines", area);
            UiKit.Place(linesRoot, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(width, 0f));
            var layout = linesRoot.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.LowerLeft;
            layout.spacing = 3f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            var fitter = linesRoot.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            for (int i = 0; i < Mathf.Max(visibleLines, openLines); i++) order.Add(CreateLine(i));
            BuildInput();
            GameEvents.chatReceived += OnChatReceived;
            GameEvents.sessionEnded += ClearHistory;
        }

        void OnDestroy()
        {
            GameEvents.chatReceived -= OnChatReceived;
            GameEvents.sessionEnded -= ClearHistory;
            if (isOpen) UiFocus.typing = false;
        }

        Line CreateLine(int index)
        {
            Image back = UiKit.Panel(linesRoot, "Line" + index, InventoryUi.WithAlpha(UiTheme.panel, 0.62f), false);
            var padding = back.gameObject.AddComponent<HorizontalLayoutGroup>();
            padding.padding = new RectOffset(9, 9, 3, 4);
            padding.childControlWidth = true;
            padding.childControlHeight = true;
            padding.childForceExpandWidth = false;
            padding.childForceExpandHeight = true;
            TextMeshProUGUI label = UiKit.Label(back.transform, "Text", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left);
            var line = new Line { label = label, rect = back.rectTransform };
            line.group = back.gameObject.AddComponent<CanvasGroup>();
            line.group.blocksRaycasts = false;
            back.gameObject.SetActive(false);
            return line;
        }

        void BuildInput()
        {
            input = UiKit.InputField(area, "Input", "Mensagem   ·   /g fala só com o grupo", UiTheme.smallSize);
            var inputRect = (RectTransform)input.transform;
            UiKit.Place(inputRect, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(width, 38f));
            input.characterLimit = maxLength;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.richText = false;
            input.restoreOriginalTextOnEscape = false;
            input.onFocusSelectAll = false;
            if (input.textViewport != null) input.textViewport.offsetMin = new Vector2(92f, input.textViewport.offsetMin.y);
            channelBadge = UiKit.Panel(inputRect, "Channel", UiTheme.panelHeader, false);
            UiKit.Place(channelBadge.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(4f, 0f), new Vector2(80f, 30f));
            channelLabel = UiKit.Label(channelBadge.rectTransform, "Text", "Todos", UiTheme.tinySize, UiTheme.text, TextAlignmentOptions.Center);
            channelLabel.fontStyle = FontStyles.Bold;
            UiKit.Stretch(channelLabel.rectTransform);
            input.onSubmit.AddListener(OnSubmit);
            input.onEndEdit.AddListener(OnEndEdit);
            input.onValueChanged.AddListener(OnValueChanged);
            input.gameObject.SetActive(false);
        }

        public bool CanOpen() => !isOpen && input != null && hud != null && hud.isVisible && !closedRecently;

        public void Open()
        {
            if (!CanOpen()) return;
            isOpen = true;
            openFrame = Time.frameCount;
            pendingHide = false;
            UiFocus.typing = true;
            input.gameObject.SetActive(true);
            input.SetTextWithoutNotify(string.Empty);
            SetChannel(false);
            RaiseLines(true);
            UiCoreStyle.Select(input);
            input.ActivateInputField();
        }

        public void Cancel()
        {
            Close();
        }

        void Close()
        {
            if (!isOpen) return;
            isOpen = false;
            closeFrame = Time.frameCount;
            UiFocus.typing = false;
            RaiseLines(false);
            if (input != null && input.isFocused) input.DeactivateInputField();
            pendingHide = true;
        }

        void RaiseLines(bool typing) => linesRoot.anchoredPosition = new Vector2(0f, typing ? 44f : 0f);

        void OnSubmit(string text)
        {
            if (!isOpen) return;
            string message = text != null ? text.Trim() : string.Empty;
            if (message.Length == 0 && Time.frameCount <= openFrame + 2) return;
            Close();
            if (message.Length > 0) Send(message);
        }

        void OnEndEdit(string text)
        {
            if (!isOpen || input == null) return;
            if (input.wasCanceled) Close();
        }

        void OnValueChanged(string value)
        {
            if (!isOpen) return;
            if (Time.frameCount <= openFrame + 2 && GameInput.Writes(GameButton.Chat, value))
            {
                input.SetTextWithoutNotify(string.Empty);
                value = string.Empty;
            }
            SetChannel(IsGroupMessage(value));
        }

        bool IsGroupMessage(string value) => !string.IsNullOrEmpty(value) && value.StartsWith(groupPrefix, StringComparison.OrdinalIgnoreCase);

        void SetChannel(bool group)
        {
            if (group == groupChannel) return;
            groupChannel = group;
            channelLabel.text = group ? "Grupo" : "Todos";
            channelBadge.color = group ? new Color(0.18f, 0.42f, 0.2f, 1f) : UiTheme.panelHeader;
        }

        void Send(string message)
        {
            ChatChannel channel = ChatChannel.Global;
            if (IsGroupMessage(message))
            {
                channel = ChatChannel.Group;
                message = message.Substring(groupPrefix.Length).Trim();
                if (message.Length == 0) return;
                PlayerAgent player = Game.localPlayer;
                if (player == null || player.groupId.Value == 0)
                {
                    AddLocal(GameInput.FillKeys("Você não está em um grupo. Aperte {Group} para convidar alguém."), UiTheme.bad);
                    return;
                }
            }
            if (Game.chat == null)
            {
                AddLocal("O chat não está disponível agora.", UiTheme.bad);
                return;
            }
            Game.chat.Send(message, channel);
        }

        public void AddLocal(string text, Color color)
        {
            Push(UiKit.Colored(UiCoreStyle.Escape(text), color));
        }

        void OnChatReceived(ChatEntry entry)
        {
            if (hud == null || hud.headless) return;
            Push(Format(entry));
        }

        string Format(ChatEntry entry)
        {
            string text = entry.text.ToString();
            if (entry.channel == ChatChannel.System) return UiKit.Colored(GameInput.FillKeys(text), UiTheme.accent);
            string sender = entry.sender.ToString();
            string name = "<b>" + UiKit.Colored(UiCoreStyle.Escape(sender), NameColor(sender)) + ":</b> ";
            string body = UiCoreStyle.Escape(text);
            if (entry.channel == ChatChannel.Group) return UiKit.Colored("[Grupo] ", UiTheme.good) + name + UiKit.Colored(body, new Color(0.8f, 1f, 0.8f, 1f));
            return name + body;
        }

        static Color NameColor(string sender)
        {
            PlayerAgent local = Game.localPlayer;
            if (local != null && local.displayName == sender) return UiTheme.accent;
            int hash = 0;
            for (int i = 0; i < sender.Length; i++) hash = hash * 31 + sender[i];
            return nameColors[(hash & int.MaxValue) % nameColors.Length];
        }

        void Push(string formatted)
        {
            if (order.Count == 0 || hud == null || hud.headless) return;
            Line line = order[0];
            order.RemoveAt(0);
            order.Add(line);
            line.label.text = formatted;
            line.time = Time.unscaledTime;
            line.used = true;
            line.rect.SetAsLastSibling();
        }

        void ClearHistory()
        {
            Close();
            for (int i = 0; i < order.Count; i++)
            {
                Line line = order[i];
                line.used = false;
                line.label.text = string.Empty;
                if (line.rect.gameObject.activeSelf) line.rect.gameObject.SetActive(false);
            }
        }

        void Update()
        {
            if (pendingHide)
            {
                pendingHide = false;
                EventSystem system = EventSystem.current;
                if (system != null && system.currentSelectedGameObject == input.gameObject) UiCoreStyle.ClearSelection();
                input.SetTextWithoutNotify(string.Empty);
                input.gameObject.SetActive(false);
            }
            if (isOpen)
            {
                if (hud == null || !hud.isVisible) Close();
                else if (Time.frameCount > openFrame + 1 && !input.isFocused)
                {
                    UiCoreStyle.Select(input);
                    input.ActivateInputField();
                }
            }
            UpdateLines();
        }

        void UpdateLines()
        {
            float now = Time.unscaledTime;
            int limit = isOpen ? openLines : visibleLines;
            int rank = 0;
            for (int i = order.Count - 1; i >= 0; i--)
            {
                Line line = order[i];
                bool show = false;
                float alpha = 1f;
                if (line.used && rank < limit)
                {
                    if (isOpen) show = true;
                    else
                    {
                        float age = now - line.time;
                        show = age < fadeAfter;
                        alpha = Mathf.Clamp01((fadeAfter - age) / Mathf.Max(0.01f, fadeTime));
                    }
                }
                if (line.used) rank++;
                if (line.rect.gameObject.activeSelf != show) line.rect.gameObject.SetActive(show);
                if (show && !Mathf.Approximately(line.group.alpha, alpha)) line.group.alpha = alpha;
            }
        }
    }
}
