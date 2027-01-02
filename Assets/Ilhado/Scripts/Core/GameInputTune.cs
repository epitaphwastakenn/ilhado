using UnityEngine;

namespace Ilhado
{
    public static partial class GameInput
    {
        public static float simulatedTune;

        public static float tuneAxis { get { Ensure(); return Mathf.Clamp(moveAction.ReadValue<Vector2>().x + lookStickAction.ReadValue<Vector2>().x + simulatedTune, -1f, 1f); } }
        public static float tuneDrag { get { Ensure(); return lookMouseAction.ReadValue<Vector2>().x; } }

        public static string TurnKeys()
        {
            Ensure();
            return usingPad ? "Analógico" : MovePart(1, string.Empty) + " " + MovePart(3, string.Empty);
        }
    }
}
