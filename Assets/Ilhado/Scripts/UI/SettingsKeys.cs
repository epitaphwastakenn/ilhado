using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class SettingsKeys
    {
        const float slotHeight = 36f;
        const float slotGap = 6f;
        const float askWidth = 640f;
        const float askButtonWidth = 106f;
        const float padCancelTime = 0.6f;
        const string noPad = "Conecte um controle para trocar os botões.";

        static readonly string[] groupNames = { "Movimento", "Combate", "Ações", "Construção", "Interface", "Atalhos" };

        static readonly Dictionary<string, string> helps = new Dictionary<string, string>
        {
            { "Pular", "No carro é o freio de mão. No helicóptero, sobe." },
            { "Correr", "No helicóptero, acelera." },
            { "Agachar", "Correndo, desliza. No helicóptero, desce." },
            { "Atirar", "No carro, buzina." },
            { "Interagir", "Segure numa porta com cadeado para ver as opções dela. Segure num veículo para trancar ou destrancar." },
            { "Recarregar", "No volante, tranca ou destranca o veículo." },
            { "Largar ou demolir", "Construindo, recolhe móveis e demole peças." },
            { "Lanterna", "No carro, liga os faróis." },
            { "Marcar lugar", "Segure olhando para um lugar e solte. Seu grupo vê a marca no mapa e na bússola por 1 minuto." },
            { "Girar peça", "Só vale construindo, por isso pode dividir a tecla com Inclinar." }
        };

        class Slot
        {
            public Button button;
            public TextMeshProUGUI label;
            public MenuButtonFx fx;
            public Image frame;
            public GameInput.Binding binding;
        }

        class Line
        {
            public OptionRow row;
            public readonly List<Slot> slots = new List<Slot>();
            public Button reset;
        }

        readonly List<Line> keyLines = new List<Line>();
        readonly List<Line> padLines = new List<Line>();
        readonly List<GameInput.Binding> found = new List<GameInput.Binding>();
        readonly StringBuilder builder = new StringBuilder(96);
        SettingsScreen screen;
        OptionPage keyPage;
        OptionPage padPage;
        Image shield;
        TextMeshProUGUI padNote;
        RectTransform askPanel;
        TextMeshProUGUI askLabel;
        Button askAccept;
        Button askCancel;
        Action askAction;
        Line asking;
        Slot listening;
        Slot last;
        bool releasing;
        bool padPresent;
        int startFrame;
        int version = -1;
        float menuHeldAt = -1f;

        public bool busy => listening != null || asking != null || releasing;
        public bool isAsking => asking != null;
        public string askText => asking != null ? askLabel.text : string.Empty;

        public static SettingsKeys Create(SettingsScreen owner, RectTransform window, OptionPage keyboard, OptionPage pad)
        {
            var keys = new SettingsKeys { screen = owner, keyPage = keyboard, padPage = pad };
            keys.shield = UiKit.Panel(window, "Shield", Color.clear);
            UiKit.Stretch(keys.shield.rectTransform, -4000f, -4000f, -4000f, -4000f);
            keys.shield.gameObject.SetActive(false);
            keys.BuildAsk(window);
            return keys;
        }

        void BuildAsk(RectTransform window)
        {
            askPanel = UiKit.CreateRect("Ask", window);
            askLabel = UiCoreStyle.Line(UiKit.Label(askPanel, "Text", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Right));
            UiKit.Stretch(askLabel.rectTransform, 0f, askButtonWidth * 2f + slotGap + UiTheme.gap, 0f, 0f);
            askLabel.enableAutoSizing = true;
            askLabel.fontSizeMin = UiTheme.tinySize;
            askLabel.fontSizeMax = UiTheme.smallSize;
            askAccept = UiCoreStyle.AccentButton(askPanel, "Accept", "Trocar", Accept, UiTheme.smallSize);
            askCancel = UiCoreStyle.Button(askPanel, "Cancel", "Cancelar", Stop, UiTheme.smallSize);
            var right = new Vector2(1f, 0.5f);
            UiKit.Place((RectTransform)askAccept.transform, right, right, new Vector2(-askButtonWidth - slotGap, 0f), new Vector2(askButtonWidth, slotHeight));
            UiKit.Place((RectTransform)askCancel.transform, right, right, Vector2.zero, new Vector2(askButtonWidth, slotHeight));
            askPanel.gameObject.SetActive(false);
        }

        void EnsureLines(bool pad)
        {
            List<Line> lines = pad ? padLines : keyLines;
            if (lines.Count > 0) return;
            OptionPage page = pad ? padPage : keyPage;
            BindGroup? group = null;
            Line current = null;
            foreach (GameInput.Binding binding in GameInput.Bindings)
            {
                if (binding.pad != pad || binding.slot > 1) continue;
                if (group != binding.group)
                {
                    group = binding.group;
                    page.Section(groupNames[(int)binding.group]);
                    if (pad && padNote == null) padNote = page.SectionNote();
                }
                if (current == null || current.row.label.text != binding.label)
                {
                    current = new Line { row = page.Row(binding.label) };
                    lines.Add(current);
                }
                current.slots.Add(new Slot { binding = binding });
            }
            for (int i = 0; i < lines.Count; i++) BuildSlots(lines[i]);
        }

        void BuildSlots(Line line)
        {
            float width = (OptionPage.controlWidth - slotHeight - slotGap * line.slots.Count) / line.slots.Count;
            var left = new Vector2(0f, 0.5f);
            for (int i = 0; i < line.slots.Count; i++)
            {
                Slot slot = line.slots[i];
                slot.button = UiCoreStyle.Button(line.row.control, "Key" + i, string.Empty, () => Listen(line, slot), UiTheme.smallSize);
                UiCoreStyle.Paint(slot.button, UiTheme.slot, UiTheme.slotHover);
                UiKit.Place((RectTransform)slot.button.transform, left, left, new Vector2(i * (width + slotGap), 0f), new Vector2(width, slotHeight));
                slot.label = UiCoreStyle.Line(UiCoreStyle.Caption(slot.button));
                slot.fx = slot.button.GetComponent<MenuButtonFx>();
                slot.fx.accentWidth = 0f;
                slot.frame = InventoryUi.Frame(slot.button.transform, UiTheme.border, 1f);
            }
            line.reset = UiCoreStyle.IconButton(line.row.control, "Reset", UiIcon.Reset, () => ResetLine(line), 20f);
            var right = new Vector2(1f, 0.5f);
            UiKit.Place((RectTransform)line.reset.transform, right, right, Vector2.zero, new Vector2(slotHeight, slotHeight));
            UiCoreStyle.Paint(line.reset, Color.clear, UiTheme.rowHover);
        }

        public void Refresh()
        {
            version = GameInput.bindingsVersion;
            padPresent = Gamepad.current != null;
            if (keyPage.isShown) EnsureLines(false);
            if (padPage.isShown) EnsureLines(true);
            if (padNote != null) padNote.text = padPresent ? string.Empty : "Nenhum controle conectado";
            Relink(keyLines);
            Relink(padLines);
            Paint(keyLines, true);
            Paint(padLines, padPresent);
        }

        static void Relink(List<Line> lines)
        {
            if (lines.Count == 0 || Current(lines[0].slots[0].binding) == lines[0].slots[0].binding) return;
            foreach (Line line in lines)
            {
                foreach (Slot slot in line.slots) slot.binding = Current(slot.binding);
            }
        }

        static GameInput.Binding Current(GameInput.Binding old)
        {
            foreach (GameInput.Binding binding in GameInput.Bindings) if (binding.key == old.key) return binding;
            return old;
        }

        void Paint(List<Line> lines, bool usable)
        {
            for (int i = 0; i < lines.Count; i++)
            {
                Line line = lines[i];
                bool changed = false;
                bool empty = true;
                foreach (Slot slot in line.slots)
                {
                    changed |= slot.binding.changed;
                    empty &= slot.binding.isEmpty;
                }
                line.row.help = !usable ? noPad : helps.TryGetValue(line.row.label.text, out string help) ? help : string.Empty;
                UiKit.SetActive(line.reset, changed && usable);
                for (int k = 0; k < line.slots.Count; k++) Paint(line.slots[k], empty && k == 0, usable);
            }
        }

        void Paint(Slot slot, bool missing, bool usable)
        {
            bool active = slot == listening;
            string text = active ? slot.binding.pad ? "Pressione um botão" : "Pressione uma tecla" : missing ? slot.binding.pad ? "Sem botão" : "Sem tecla" : slot.binding.display;
            if (slot.label.text != text) slot.label.text = text;
            slot.label.fontStyle = active || slot.binding.isEmpty ? FontStyles.Normal : FontStyles.Bold;
            slot.fx.SetColor(active ? UiTheme.accent : missing && slot.binding.changed ? UiTheme.bad : slot.binding.isEmpty ? UiTheme.textDim : UiTheme.text);
            slot.frame.color = active ? UiTheme.accent : UiTheme.border;
            slot.button.interactable = usable;
        }

        void Listen(Line line, Slot slot)
        {
            CloseAsk();
            listening = slot;
            last = slot;
            startFrame = Time.frameCount;
            menuHeldAt = -1f;
            Block(true);
            Refresh();
            screen.Help(slot.binding.pad ? "Segure Menu ou aperte Esc para cancelar" : "Esc cancela  ·  Delete deixa sem tecla", UiTheme.accent);
        }

        void Block(bool value)
        {
            shield.gameObject.SetActive(value);
            if (value) shield.transform.SetAsLastSibling();
            if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = !value;
        }

        public void Stop()
        {
            bool wasBusy = listening != null || asking != null;
            listening = null;
            CloseAsk();
            if (!wasBusy) return;
            Release();
            Refresh();
            screen.Help(string.Empty, UiTheme.textDim);
        }

        void Release()
        {
            releasing = true;
            Block(true);
        }

        public void Abort()
        {
            listening = null;
            CloseAsk();
            releasing = false;
            Block(false);
        }

        public void Tick()
        {
            if (padPresent != (Gamepad.current != null) || version != GameInput.bindingsVersion) Refresh();
            Fade(keyLines);
            Fade(padLines);
            if (releasing)
            {
                if (AnythingHeld()) return;
                releasing = false;
                Block(false);
                if (asking != null) UiCoreStyle.Select(askAccept);
                else if (GameInput.usingPad && last != null) UiCoreStyle.Select(last.button);
                return;
            }
            Keyboard keyboard = Keyboard.current;
            bool escape = keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
            if (asking != null)
            {
                if (escape || Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame) Stop();
                return;
            }
            if (listening == null || Time.frameCount <= startFrame + 1) return;
            if (escape) Stop();
            else if (listening.binding.pad) ListenPad(Gamepad.current);
            else ListenKeyboard(keyboard);
        }

        void ListenKeyboard(Keyboard keyboard)
        {
            if (keyboard != null)
            {
                if (keyboard.deleteKey.wasPressedThisFrame)
                {
                    Apply(listening.binding, string.Empty);
                    return;
                }
                foreach (KeyControl key in keyboard.allKeys)
                {
                    if (key == null || !key.wasPressedThisFrame) continue;
                    if (GameInput.IsReserved(key.keyCode)) screen.Help("Essa tecla já é usada pelo jogo. Escolha outra.", UiTheme.bad);
                    else Propose(listening.binding, "<Keyboard>/" + key.name);
                    return;
                }
            }
            Mouse mouse = Mouse.current;
            if (mouse == null) return;
            foreach (ButtonControl button in new[] { mouse.leftButton, mouse.rightButton, mouse.middleButton, mouse.forwardButton, mouse.backButton })
            {
                if (button == null || !button.wasPressedThisFrame) continue;
                Propose(listening.binding, "<Mouse>/" + button.name);
                return;
            }
        }

        void ListenPad(Gamepad pad)
        {
            if (pad == null) return;
            if (pad.startButton.wasPressedThisFrame) menuHeldAt = Time.unscaledTime;
            if (menuHeldAt >= 0f && pad.startButton.isPressed)
            {
                if (Time.unscaledTime - menuHeldAt > padCancelTime) Stop();
                return;
            }
            if (menuHeldAt >= 0f)
            {
                Propose(listening.binding, "<Gamepad>/start");
                return;
            }
            foreach (string leaf in GameInput.padControls)
            {
                if (leaf == "start" || pad.TryGetChildControl<ButtonControl>(leaf) is not ButtonControl button || !button.wasPressedThisFrame) continue;
                Propose(listening.binding, "<Gamepad>/" + leaf);
                return;
            }
        }

        public void Propose(GameInput.Binding binding, string path)
        {
            Line line = LineOf(binding);
            GameInput.FindConflicts(binding, path, found);
            for (int i = found.Count - 1; i >= 0; i--) if (LineOf(found[i]) == line) found.RemoveAt(i);
            if (found.Count == 0)
            {
                Apply(binding, path);
                return;
            }
            Ask(line, path, GameInput.CanSwap(binding, found[0]) ? binding.path : string.Empty, () => Apply(binding, path));
        }

        void ResetLine(Line line)
        {
            Stop();
            var others = new List<GameInput.Binding>();
            string taken = string.Empty;
            string given = string.Empty;
            foreach (Slot slot in line.slots)
            {
                if (!slot.binding.changed) continue;
                GameInput.FindConflicts(slot.binding, slot.binding.defaultPath, found);
                foreach (GameInput.Binding other in found)
                {
                    if (LineOf(other) == line || others.Contains(other)) continue;
                    others.Add(other);
                    taken = slot.binding.defaultPath;
                    given = GameInput.CanSwap(slot.binding, other) ? slot.binding.path : string.Empty;
                }
            }
            found.Clear();
            found.AddRange(others);
            if (others.Count == 0) ApplyReset(line);
            else Ask(line, taken, given, () => ApplyReset(line));
        }

        void ApplyReset(Line line)
        {
            foreach (Slot slot in line.slots) if (slot.binding.changed) GameInput.ResetBinding(slot.binding);
            Confirmed(line);
        }

        void Apply(GameInput.Binding binding, string path)
        {
            if (path != binding.path) GameInput.Rebind(binding, path);
            Confirmed(LineOf(binding));
        }

        void Confirmed(Line line)
        {
            foreach (GameInput.Binding other in found) Flash(LineOf(other));
            Flash(line);
            found.Clear();
            listening = null;
            CloseAsk();
            Release();
            Refresh();
            screen.Help(string.Empty, UiTheme.textDim);
            Sfx.Play(SfxId.UiConfirm, 0.5f);
        }

        void Ask(Line line, string path, string given, Action accept)
        {
            listening = null;
            asking = line;
            askAction = accept;
            builder.Clear();
            for (int i = 0; i < found.Count; i++) builder.Append(i == 0 ? string.Empty : i == found.Count - 1 ? " e " : ", ").Append(found[i].label);
            string others = builder.ToString();
            string noun = found[0].pad ? "botão" : "tecla";
            askLabel.text = UiKit.Colored("<b>" + GameInput.KeyName(path) + "</b>", UiTheme.accent) + (found[0].pad ? " já é o botão de " : " já é a tecla de ") + "<b>" + others + "</b>";
            UiCoreStyle.SetCaption(askAccept, given.Length > 0 ? "Trocar" : "Usar aqui");
            line.row.control.gameObject.SetActive(false);
            askPanel.SetParent(line.row.rect, false);
            UiKit.Place(askPanel, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-10f, 0f), new Vector2(askWidth, OptionPage.rowHeight));
            askPanel.gameObject.SetActive(true);
            Release();
            Refresh();
            screen.Help(given.Length > 0 ? others + " passa para " + GameInput.KeyName(given) + "." : others + (found.Count > 1 ? " ficam sem " : " fica sem ") + noun + ".", UiTheme.accent);
            Sfx.Play(SfxId.UiError, 0.35f);
        }

        void Accept()
        {
            Action action = askAction;
            askAction = null;
            action?.Invoke();
        }

        void CloseAsk()
        {
            if (asking == null) return;
            asking.row.control.gameObject.SetActive(true);
            asking = null;
            askAction = null;
            askPanel.gameObject.SetActive(false);
        }

        Line LineOf(GameInput.Binding binding)
        {
            foreach (Line line in binding.pad ? padLines : keyLines)
            {
                foreach (Slot slot in line.slots) if (slot.binding.label == binding.label) return line;
            }
            return null;
        }

        static void Flash(Line line)
        {
            if (line != null) line.row.flash = 1f;
        }

        static void Fade(List<Line> lines)
        {
            float step = Mathf.Min(Time.unscaledDeltaTime, 0.05f) * 1.6f;
            for (int i = 0; i < lines.Count; i++)
            {
                OptionRow row = lines[i].row;
                if (row.flash <= 0f) continue;
                row.flash = Mathf.Max(0f, row.flash - step);
                row.Paint();
            }
        }

        static bool AnythingHeld()
        {
            Mouse mouse = Mouse.current;
            if (mouse != null && (mouse.leftButton.isPressed || mouse.rightButton.isPressed || mouse.middleButton.isPressed)) return true;
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.enterKey.isPressed || keyboard.numpadEnterKey.isPressed || keyboard.escapeKey.isPressed || keyboard.spaceKey.isPressed)) return true;
            Gamepad pad = Gamepad.current;
            return pad != null && (pad.buttonSouth.isPressed || pad.buttonEast.isPressed || pad.startButton.isPressed);
        }
    }
}
