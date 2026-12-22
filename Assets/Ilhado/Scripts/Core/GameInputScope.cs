using UnityEngine;
using UnityEngine.InputSystem;

namespace Ilhado
{
    public static partial class GameInput
    {
        public static int simulatedZoom;

        public static int zoomStep
        {
            get
            {
                if (!gameplayEnabled) return 0;
                if (simulatedZoom != 0)
                {
                    int step = simulatedZoom;
                    simulatedZoom = 0;
                    return step;
                }
                float wheel = scroll;
                if (wheel != 0f) return wheel > 0f ? 1 : -1;
                Gamepad pad = Gamepad.current;
                if (pad == null) return 0;
                return (pad.rightShoulder.wasPressedThisFrame ? 1 : 0) - (pad.leftShoulder.wasPressedThisFrame ? 1 : 0);
            }
        }
    }
}
