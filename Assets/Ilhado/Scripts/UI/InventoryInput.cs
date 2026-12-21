using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class InventoryInput
    {
        public static bool simulatedShift;
        public static bool simulatedCtrl;
        public static bool simulatedAlt;

        public static bool shiftHeld
        {
            get
            {
                Keyboard keyboard = Keyboard.current;
                return simulatedShift || keyboard != null && keyboard.shiftKey.isPressed;
            }
        }

        public static bool ctrlHeld
        {
            get
            {
                Keyboard keyboard = Keyboard.current;
                return simulatedCtrl || keyboard != null && keyboard.ctrlKey.isPressed;
            }
        }

        public static bool altHeld
        {
            get
            {
                Keyboard keyboard = Keyboard.current;
                return simulatedAlt || keyboard != null && keyboard.altKey.isPressed;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            simulatedShift = false;
            simulatedCtrl = false;
            simulatedAlt = false;
        }
    }
}
