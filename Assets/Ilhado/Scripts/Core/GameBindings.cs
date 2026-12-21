using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ilhado
{
    public static partial class GameInput
    {
        public sealed class Binding
        {
            public InputAction action;
            public int index;
            public string label;
            public string key => "Ilhado.Controls." + action.name + "." + index;
            public string path => action.bindings[index].effectivePath;
            public string defaultPath => action.bindings[index].path;
            public bool pad => path.StartsWith("<Gamepad>");
            public string display => path switch
            {
                "<Keyboard>/upArrow" => "Seta para cima",
                "<Keyboard>/downArrow" => "Seta para baixo",
                "<Keyboard>/leftArrow" => "Seta para a esquerda",
                "<Keyboard>/rightArrow" => "Seta para a direita",
                "<Mouse>/leftButton" => "Mouse esquerdo",
                "<Mouse>/rightButton" => "Mouse direito",
                "<Mouse>/middleButton" => "Mouse central",
                _ => action.GetBindingDisplayString(index)
            };
            public void Set(string value)
            {
                action.ApplyBindingOverride(index, value);
                PlayerPrefs.SetString(key, value);
            }
            public void Clear()
            {
                action.RemoveBindingOverride(index);
                PlayerPrefs.DeleteKey(key);
            }
        }

        static readonly List<Binding> bindings = new List<Binding>();
        static readonly string[] spareKeys = { "h", "j", "k", "u", "o", "x", "comma", "period", "semicolon", "capsLock", "leftAlt", "rightCtrl" };
        static bool repairNotice;
        public static int bindingsVersion { get; private set; }
        public static IReadOnlyList<Binding> Bindings { get { Ensure(); return bindings; } }
        public static string FireLabel() { Ensure(); return fireAction.GetBindingDisplayString(0); }
        public static string AimLabel() { Ensure(); return aimAction.GetBindingDisplayString(0); }
        public static string KeyLabel(GameButton button)
        {
            Ensure();
            return buttonActions[(int)button].GetBindingDisplayString(0);
        }

        public static string FillKeys(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf('{') < 0) return text;
            for (GameButton button = GameButton.Jump; button <= GameButton.Prone; button++)
            {
                string mark = "{" + button + "}";
                if (text.Contains(mark)) text = text.Replace(mark, KeyLabel(button));
            }
            return text;
        }

        static void LoadBindings()
        {
            string[] directions = { "Frente", "Trás", "Esquerda", "Direita" };
            for (int i = 0; i < 4; i++)
            {
                Register(moveAction, i + 1, directions[i]);
                Register(moveAction, i + 6, directions[i] + " (2)");
            }
            RegisterButtons(sprintAction, "Correr");
            RegisterButtons(crouchAction, "Agachar");
            RegisterButtons(fireAction, "Atirar");
            RegisterButtons(aimAction, "Mirar");
            string[] labels = { "Pular", "Recarregar", "Interagir", "Inventário", "Mapa", "Chat", "Pausa", "Perspectiva", "Construir", "Largar", "Lanterna", "Grupo", "Girar peça" };
            string[] extraLabels = { "Inclinar para a esquerda", "Inclinar para a direita", "Deitar" };
            for (int i = 0; i < buttonActions.Length; i++)
                RegisterButtons(buttonActions[i], i < labels.Length ? labels[i] : i < labels.Length + hotbarCount ? "Atalho " + (i - labels.Length + 1) : extraLabels[i - labels.Length - hotbarCount]);
            RepairBindings();
        }

        static void RegisterButtons(InputAction action, string label)
        {
            for (int i = 0; i < action.bindings.Count; i++)
            {
                if (action.bindings[i].path == "<Keyboard>/escape") continue;
                bool pad = action.bindings[i].path.StartsWith("<Gamepad>");
                Register(action, i, label + (pad || i == 0 ? "" : " (" + (i + 1) + ")"));
            }
        }

        static void Register(InputAction action, int index, string label)
        {
            var binding = new Binding { action = action, index = index, label = label };
            bindings.Add(binding);
            if (PlayerPrefs.HasKey(binding.key)) action.ApplyBindingOverride(index, PlayerPrefs.GetString(binding.key));
        }

        public static bool RepairBindings()
        {
            Ensure();
            bool repaired = false;
            for (Binding clash = FindClash(); clash != null; clash = FindClash())
            {
                clash.Clear();
                repaired = true;
            }
            if (!repaired) return false;
            repairNotice = true;
            bindingsVersion++;
            PlayerPrefs.Save();
            return true;
        }

        public static bool TakeRepairNotice()
        {
            Ensure();
            bool pending = repairNotice;
            repairNotice = false;
            return pending;
        }

        static Binding FindClash()
        {
            for (int i = 0; i < bindings.Count; i++)
            {
                Binding candidate = bindings[i];
                if (!SamePath(candidate.path, candidate.defaultPath) && !IsFree(candidate.path, candidate)) return candidate;
            }
            return null;
        }

        public static void Rebind(Binding binding, string path)
        {
            string previous = binding.path;
            binding.Set(path);
            foreach (Binding other in bindings)
            {
                if (other == binding || SharesKey(binding, other) || !SamePath(other.path, path)) continue;
                string target = IsFree(previous, other) ? previous : FreePath(other, previous);
                other.Set(target);
                if (target != previous) GameEvents.Notify(other.label + " passou para a tecla " + other.display, UiTheme.accent);
            }
            bindingsVersion++;
            PlayerPrefs.Save();
        }

        static bool SamePath(string a, string b) => string.Equals(a, b, System.StringComparison.OrdinalIgnoreCase);

        static bool IsFree(string path, Binding owner)
        {
            foreach (Binding other in bindings) if (other != owner && !SharesKey(owner, other) && SamePath(other.path, path)) return false;
            return true;
        }

        static string FreePath(Binding binding, string fallback)
        {
            if (IsFree(binding.defaultPath, binding)) return binding.defaultPath;
            if (binding.pad) return fallback;
            foreach (string spare in spareKeys) if (IsFree("<Keyboard>/" + spare, binding)) return "<Keyboard>/" + spare;
            return fallback;
        }

        static bool SharesKey(Binding a, Binding b) => IsRotate(a) && IsLean(b) || IsLean(a) && IsRotate(b);

        static bool IsRotate(Binding binding) => binding.action == buttonActions[(int)GameButton.Rotate];

        static bool IsLean(Binding binding) => binding.action == buttonActions[(int)GameButton.LeanLeft] || binding.action == buttonActions[(int)GameButton.LeanRight];

        public static void ResetBindings()
        {
            foreach (var binding in Bindings)
            {
                binding.Clear();
            }
            bindingsVersion++;
            PlayerPrefs.Save();
        }
    }
}
