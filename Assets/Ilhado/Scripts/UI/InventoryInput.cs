using UnityEngine.InputSystem;

namespace Ilhado
{
    public static class InventoryInput
    {
        public static bool shiftHeld
        {
            get
            {
                Keyboard keyboard = Keyboard.current;
                return keyboard != null && keyboard.shiftKey.isPressed;
            }
        }

        public static bool ctrlHeld
        {
            get
            {
                Keyboard keyboard = Keyboard.current;
                return keyboard != null && keyboard.ctrlKey.isPressed;
            }
        }
    }
}
