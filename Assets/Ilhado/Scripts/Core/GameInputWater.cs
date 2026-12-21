using UnityEngine.InputSystem;

namespace Ilhado
{
    public static partial class GameInput
    {
        public static bool simulatedRise;

        public static bool riseHeld => gameplayEnabled && (simulatedRise || RawHeld(GameButton.Jump));

        public static string CrouchLabel()
        {
            Ensure();
            return crouchAction.GetBindingDisplayString(0);
        }
    }
}
