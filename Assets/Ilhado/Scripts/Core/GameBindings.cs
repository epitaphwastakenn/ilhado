using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ilhado
{
    public enum BindContext
    {
        Always,
        Foot,
        Build,
        Vehicle
    }

    public enum BindGroup
    {
        Movement,
        Combat,
        Actions,
        Building,
        Interface,
        Shortcuts
    }

    public static partial class GameInput
    {
        const string padPrefix = "<Gamepad>";
        const string padSlot = "Gamepad";
        const string clearedKey = "-";
        const int keySlots = 2;

        public sealed class Binding
        {
            public InputAction action;
            public int index;
            public int slot;
            public bool pad;
            public string label;
            public BindGroup group;
            public BindContext context;
            public string key => "Ilhado.Controls." + action.name + "." + index;
            public string path => action.bindings[index].effectivePath ?? string.Empty;
            public string defaultPath => action.bindings[index].path ?? string.Empty;
            public bool isEmpty => path.Length == 0;
            public bool changed => !SamePath(path, defaultPath);
            public string display => KeyName(path);

            public void Set(string value)
            {
                if (SamePath(value, defaultPath))
                {
                    Clear();
                    return;
                }
                action.ApplyBindingOverride(index, value);
                WriteKey(key, value.Length > 0 ? value : clearedKey);
            }

            public void Clear()
            {
                action.RemoveBindingOverride(index);
                WriteKey(key, null);
            }
        }

        static readonly List<Binding> bindings = new List<Binding>();
        static readonly List<Binding> conflicts = new List<Binding>();
        static readonly string[] spareKeys = { "h", "j", "k", "u", "o", "x", "comma", "period", "semicolon", "capsLock", "leftAlt", "rightCtrl" };
        static readonly string[] directionNames = { "Frente", "Trás", "Esquerda", "Direita" };
        static Dictionary<string, string> sessionKeys;
        static bool repairNotice;

        public static int bindingsVersion { get; private set; }
        public static IReadOnlyList<Binding> Bindings { get { Ensure(); return bindings; } }

        public static void KeepBindingsInSession()
        {
            sessionKeys = new Dictionary<string, string>();
            DisposeActions();
        }

        public static void ReloadBindings()
        {
            DisposeActions();
            Ensure();
            bindingsVersion++;
        }

        static string ReadKey(string key)
        {
            if (sessionKeys != null) return sessionKeys.TryGetValue(key, out string kept) ? kept : null;
            return Prefs.HasKey(key) ? Prefs.GetString(key) : null;
        }

        static void WriteKey(string key, string value)
        {
            if (sessionKeys != null)
            {
                if (value == null) sessionKeys.Remove(key);
                else sessionKeys[key] = value;
                return;
            }
            if (value == null) Prefs.DeleteKey(key);
            else Prefs.SetString(key, value);
        }

        static void SaveKeys()
        {
            bindingsVersion++;
            nameCache.Clear();
            if (sessionKeys == null) Prefs.Save();
        }

        static void LoadBindings()
        {
            for (int i = 0; i < directionNames.Length; i++)
            {
                Register(moveAction, i + 1, 0, false, directionNames[i], BindGroup.Movement, BindContext.Always);
                Register(moveAction, i + 6, 1, false, directionNames[i], BindGroup.Movement, BindContext.Always);
            }
            Register(GameButton.Jump, "Pular", BindGroup.Movement);
            Register(sprintAction, "Correr", BindGroup.Movement);
            Register(crouchAction, "Agachar", BindGroup.Movement);
            Register(GameButton.Prone, "Deitar", BindGroup.Movement);
            Register(GameButton.LeanLeft, "Inclinar para a esquerda", BindGroup.Movement, BindContext.Foot);
            Register(GameButton.LeanRight, "Inclinar para a direita", BindGroup.Movement, BindContext.Foot);
            Register(fireAction, "Atirar", BindGroup.Combat);
            Register(aimAction, "Mirar", BindGroup.Combat);
            Register(GameButton.Reload, "Recarregar", BindGroup.Combat);
            Register(GameButton.Launcher, "Lança-granadas", BindGroup.Combat);
            Register(GameButton.Interact, "Interagir", BindGroup.Actions);
            Register(GameButton.Drop, "Largar ou demolir", BindGroup.Actions);
            Register(GameButton.Flashlight, "Lanterna", BindGroup.Actions);
            Register(GameButton.Perspective, "Trocar câmera", BindGroup.Actions);
            Register(GameButton.Mark, "Marcar lugar", BindGroup.Actions);
            Register(GameButton.Whistle, "Assobiar para a montaria", BindGroup.Actions);
            Register(GameButton.Build, "Menu de construção", BindGroup.Building);
            Register(GameButton.Rotate, "Girar peça", BindGroup.Building, BindContext.Build);
            Register(GameButton.Inventory, "Inventário", BindGroup.Interface);
            Register(GameButton.Map, "Mapa", BindGroup.Interface);
            Register(GameButton.Group, "Grupo", BindGroup.Interface);
            Register(GameButton.Chat, "Chat", BindGroup.Interface);
            Register(GameButton.Pause, "Pausa", BindGroup.Interface);
            Register(acceptAction, "Aceitar convite", BindGroup.Interface);
            Register(declineAction, "Recusar convite", BindGroup.Interface);
            for (int i = 0; i < hotbarCount; i++) Register(GameButton.Hotbar1 + i, "Atalho " + (i + 1), BindGroup.Shortcuts);
            MakeRoom(acceptAction);
            MakeRoom(declineAction);
            MakeRoom(buttonActions[(int)GameButton.Launcher]);
            MakeRoom(buttonActions[(int)GameButton.Mark]);
            MakeRoom(buttonActions[(int)GameButton.Whistle]);
            RepairBindings();
        }

        static void Register(GameButton button, string label, BindGroup group, BindContext context = BindContext.Always)
        {
            Register(buttonActions[(int)button], label, group, context);
        }

        static void Register(InputAction action, string label, BindGroup group, BindContext context = BindContext.Always)
        {
            int keys = 0;
            int pads = 0;
            for (int i = 0; i < action.bindings.Count; i++)
            {
                InputBinding source = action.bindings[i];
                if (source.path == escapePath) continue;
                bool pad = source.groups == padSlot || source.path.StartsWith(padPrefix);
                Register(action, i, pad ? pads++ : keys++, pad, label, group, context);
            }
        }

        static void Register(
            InputAction action,
            int index,
            int slot,
            bool pad,
            string label,
            BindGroup group,
            BindContext context
        )
        {
            var binding = new Binding { action = action, index = index, slot = slot, pad = pad, label = label, group = group, context = context };
            bindings.Add(binding);
            string saved = ReadKey(binding.key);
            if (saved != null) action.ApplyBindingOverride(index, saved == clearedKey ? string.Empty : saved);
        }

        static void MakeRoom(InputAction action)
        {
            foreach (Binding binding in bindings)
            {
                if (binding.action != action || binding.changed || IsFree(binding.path, binding)) continue;
                binding.Set(FreePath(binding));
            }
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
            SaveKeys();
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
                if (candidate.changed && !IsFree(candidate.path, candidate)) return candidate;
            }
            return null;
        }

        public static void FindConflicts(Binding binding, string path, List<Binding> results)
        {
            results.Clear();
            if (string.IsNullOrEmpty(path)) return;
            foreach (Binding other in bindings) if (Collides(binding, other, path)) results.Add(other);
        }

        public static bool CanSwap(Binding binding, Binding other) => !binding.isEmpty && other.slot < keySlots && TakenBy(binding.path, other, binding) == null;

        public static void Rebind(Binding binding, string path)
        {
            string previous = binding.path;
            FindConflicts(binding, path, conflicts);
            binding.Set(path);
            foreach (Binding other in conflicts) other.Set(other.slot < keySlots && IsFree(previous, other) ? previous : string.Empty);
            conflicts.Clear();
            SaveKeys();
        }

        public static void ResetBinding(Binding binding)
        {
            string path = binding.defaultPath;
            if (IsFree(path, binding)) binding.Clear();
            else Rebind(binding, path);
            SaveKeys();
        }

        public static void ResetBindings()
        {
            foreach (Binding binding in Bindings) binding.Clear();
            SaveKeys();
        }

        public static void ResetBindings(bool pad)
        {
            foreach (Binding binding in Bindings) if (binding.pad == pad) binding.Clear();
            SaveKeys();
        }

        static bool SamePath(string a, string b) => string.Equals(a, b, System.StringComparison.OrdinalIgnoreCase);

        static bool Overlaps(BindContext a, BindContext b) => a == BindContext.Always || b == BindContext.Always || a == b;

        static bool Collides(Binding owner, Binding other, string path) => other != owner && Overlaps(owner.context, other.context) && SamePath(other.path, path);

        static bool IsFree(string path, Binding owner) => TakenBy(path, owner, null) == null;

        static Binding TakenBy(string path, Binding owner, Binding ignored)
        {
            if (string.IsNullOrEmpty(path)) return null;
            foreach (Binding other in bindings) if (other != ignored && Collides(owner, other, path)) return other;
            return null;
        }

        static string FreePath(Binding binding)
        {
            if (binding.pad) return string.Empty;
            foreach (string spare in spareKeys) if (IsFree("<Keyboard>/" + spare, binding)) return "<Keyboard>/" + spare;
            return string.Empty;
        }
    }
}
