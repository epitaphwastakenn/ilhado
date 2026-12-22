using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class GroupKeys
    {
        static int simulated;

        public static bool acceptPressed => Pressed(1);
        public static bool declinePressed => Pressed(2);
        public static string acceptLabel => GameInput.acceptLabel;
        public static string declineLabel => GameInput.declineLabel;

        public static void Simulate(bool accepting) => simulated |= accepting ? 1 : 2;

        static bool Pressed(int bit)
        {
            if ((simulated & bit) != 0)
            {
                simulated &= ~bit;
                return true;
            }
            return bit == 1 ? GameInput.acceptPressed : GameInput.declinePressed;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => simulated = 0;
    }
}
