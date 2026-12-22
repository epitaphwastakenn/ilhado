using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;

namespace Ilhado
{
    public static partial class GameInput
    {
        public const string noKey = "—";

        static readonly Dictionary<string, string> keyNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "space", "Espaço" },
            { "enter", "Enter" },
            { "tab", "Tab" },
            { "escape", "Esc" },
            { "backspace", "Backspace" },
            { "leftShift", "Shift" },
            { "rightShift", "Shift direito" },
            { "leftCtrl", "Ctrl" },
            { "rightCtrl", "Ctrl direito" },
            { "leftAlt", "Alt" },
            { "rightAlt", "Alt direito" },
            { "leftMeta", "Windows" },
            { "rightMeta", "Windows direito" },
            { "contextMenu", "Menu" },
            { "capsLock", "Caps Lock" },
            { "numLock", "Num Lock" },
            { "scrollLock", "Scroll Lock" },
            { "printScreen", "Print Screen" },
            { "pause", "Pause" },
            { "insert", "Insert" },
            { "delete", "Delete" },
            { "home", "Home" },
            { "end", "End" },
            { "pageUp", "Page Up" },
            { "pageDown", "Page Down" },
            { "upArrow", "Seta ↑" },
            { "downArrow", "Seta ↓" },
            { "leftArrow", "Seta ←" },
            { "rightArrow", "Seta →" },
            { "numpadEnter", "Enter num." },
            { "numpadPlus", "Num +" },
            { "numpadMinus", "Num -" },
            { "numpadMultiply", "Num *" },
            { "numpadDivide", "Num /" },
            { "numpadPeriod", "Num ," },
            { "numpadEquals", "Num =" },
            { "leftButton", "Botão esquerdo" },
            { "rightButton", "Botão direito" },
            { "middleButton", "Botão do meio" },
            { "backButton", "Mouse 4" },
            { "forwardButton", "Mouse 5" }
        };

        static readonly Dictionary<string, string> padNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "buttonSouth", "A" },
            { "buttonEast", "B" },
            { "buttonWest", "X" },
            { "buttonNorth", "Y" },
            { "leftShoulder", "LB" },
            { "rightShoulder", "RB" },
            { "leftTrigger", "LT" },
            { "rightTrigger", "RT" },
            { "leftStickPress", "Analógico esq." },
            { "rightStickPress", "Analógico dir." },
            { "start", "Menu" },
            { "select", "Exibir" },
            { "dpad/up", "Direcional ↑" },
            { "dpad/down", "Direcional ↓" },
            { "dpad/left", "Direcional ←" },
            { "dpad/right", "Direcional →" }
        };

        static readonly Dictionary<string, string> sonyNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "buttonSouth", "Xis" },
            { "buttonEast", "Círculo" },
            { "buttonWest", "Quadrado" },
            { "buttonNorth", "Triângulo" },
            { "leftShoulder", "L1" },
            { "rightShoulder", "R1" },
            { "leftTrigger", "L2" },
            { "rightTrigger", "R2" },
            { "leftStickPress", "L3" },
            { "rightStickPress", "R3" },
            { "start", "Options" },
            { "select", "Share" }
        };

        static readonly Dictionary<string, string> nameCache = new Dictionary<string, string>();

        public static bool usingPad { get; private set; }
        public static IEnumerable<string> padControls => padNames.Keys;

        public static bool IsReserved(Key key) => key >= Key.F1 && key <= Key.F12 || key == Key.PrintScreen || key == Key.LeftMeta || key == Key.RightMeta || key == Key.ContextMenu;

        public static void WatchDevice()
        {
            bool pad = usingPad;
            if (KeyboardOrMouseUsed()) pad = false;
            else if (PadUsed()) pad = true;
            if (pad == usingPad) return;
            usingPad = pad;
            nameCache.Clear();
            bindingsVersion++;
        }

        static bool KeyboardOrMouseUsed()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.anyKey.wasPressedThisFrame) return true;
            Mouse mouse = Mouse.current;
            if (mouse == null) return false;
            return mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame || mouse.delta.ReadValue().sqrMagnitude > 16f;
        }

        static bool PadUsed()
        {
            Gamepad pad = Gamepad.current;
            if (pad == null) return false;
            if (pad.leftStick.ReadValue().sqrMagnitude > 0.25f || pad.rightStick.ReadValue().sqrMagnitude > 0.25f || pad.dpad.ReadValue().sqrMagnitude > 0.25f) return true;
            return Pressed(pad.buttonSouth) || Pressed(pad.buttonEast) || Pressed(pad.buttonWest) || Pressed(pad.buttonNorth) || Pressed(pad.leftShoulder) || Pressed(pad.rightShoulder) || Pressed(pad.leftTrigger) || Pressed(pad.rightTrigger) || Pressed(pad.startButton) || Pressed(pad.selectButton);
        }

        static bool Pressed(ButtonControl button) => button.wasPressedThisFrame;

        public static bool navigating
        {
            get
            {
                Keyboard keyboard = Keyboard.current;
                if (keyboard != null && (keyboard.upArrowKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)) return true;
                Gamepad pad = Gamepad.current;
                return pad != null && (pad.dpad.ReadValue().sqrMagnitude > 0.25f || pad.leftStick.ReadValue().sqrMagnitude > 0.25f);
            }
        }

        public static string KeyName(string path)
        {
            if (string.IsNullOrEmpty(path)) return noKey;
            if (nameCache.TryGetValue(path, out string cached)) return cached;
            string leaf = path.Substring(path.IndexOf('/') + 1);
            string name = path.StartsWith(padPrefix) ? PadName(leaf) : KeyboardName(path, leaf);
            nameCache[path] = name;
            return name;
        }

        static string KeyboardName(string path, string leaf)
        {
            if (keyNames.TryGetValue(leaf, out string known)) return known;
            if (leaf.StartsWith("numpad")) return "Num " + leaf.Substring(6);
            InputControl control = InputSystem.FindControl(path);
            string shown = control != null && !string.IsNullOrEmpty(control.displayName) ? control.displayName : leaf;
            return shown.Length <= 3 ? shown.ToUpperInvariant() : shown;
        }

        static string PadName(string leaf)
        {
            if (Gamepad.current is DualShockGamepad && sonyNames.TryGetValue(leaf, out string sony)) return sony;
            return padNames.TryGetValue(leaf, out string known) ? known : leaf;
        }

        public static bool Writes(GameButton button, string text)
        {
            Ensure();
            foreach (Binding binding in bindings) if (binding.action == buttonActions[(int)button] && !binding.pad && string.Equals(binding.display, text, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        static string LabelOf(InputAction action)
        {
            Ensure();
            Binding fallback = null;
            foreach (Binding binding in bindings)
            {
                if (binding.action != action || binding.isEmpty) continue;
                if (binding.pad == usingPad) return binding.display;
                if (fallback == null) fallback = binding;
            }
            return fallback != null ? fallback.display : noKey;
        }

        public static string FireLabel() => LabelOf(fireAction);
        public static string AimLabel() => LabelOf(aimAction);
        public static string CrouchLabel() => LabelOf(crouchAction);
        public static string SprintLabel() => LabelOf(sprintAction);
        public static string RiseLabel() => KeyLabel(GameButton.Jump);

        public static string KeyLabel(GameButton button)
        {
            Ensure();
            if (button == GameButton.Pause && !usingPad) return keyNames["escape"];
            return LabelOf(buttonActions[(int)button]);
        }

        public static string FillKeys(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf('{') < 0) return text;
            for (int i = 0; i < buttonCount; i++) text = Fill(text, "{" + (GameButton)i + "}", (GameButton)i);
            if (text.Contains("{Fire}")) text = text.Replace("{Fire}", FireLabel());
            if (text.Contains("{Aim}")) text = text.Replace("{Aim}", AimLabel());
            if (text.Contains("{Crouch}")) text = text.Replace("{Crouch}", CrouchLabel());
            if (text.Contains("{Sprint}")) text = text.Replace("{Sprint}", SprintLabel());
            return text;
        }

        static string Fill(string text, string mark, GameButton button) => text.Contains(mark) ? text.Replace(mark, KeyLabel(button)) : text;
    }
}
