using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class GroupKeys
    {
        static InputAction accept;
        static InputAction decline;
        static int simulated;

        public static bool acceptPressed => Pressed(1);
        public static bool declinePressed => Pressed(2);
        public static string acceptLabel { get { Ensure(); return accept.GetBindingDisplayString(0); } }
        public static string declineLabel { get { Ensure(); return decline.GetBindingDisplayString(0); } }

        public static void Simulate(bool accepting) => simulated |= accepting ? 1 : 2;

        static bool Pressed(int bit)
        {
            Ensure();
            if ((simulated & bit) != 0)
            {
                simulated &= ~bit;
                return true;
            }
            InputAction action = bit == 1 ? accept : decline;
            return action.WasPressedThisFrame() && !(UiFocus.isActive && action.activeControl != null && action.activeControl.device is Gamepad);
        }

        static void Ensure()
        {
            if (accept != null) return;
            accept = Create("GroupAccept", "<Keyboard>/y", "<Gamepad>/dpad/right");
            decline = Create("GroupDecline", "<Keyboard>/n", "<Gamepad>/leftShoulder");
        }

        static InputAction Create(string name, string keyboard, string gamepad)
        {
            var action = new InputAction(name, InputActionType.Button, keyboard);
            action.AddBinding(gamepad);
            action.Enable();
            return action;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            accept?.Dispose();
            decline?.Dispose();
            accept = null;
            decline = null;
            simulated = 0;
        }
    }
}
