using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PoiDoorHook
    {
        public static Func<int, bool> isFree = AlwaysFree;

        static bool AlwaysFree(int doorwayId) => true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            isFree = AlwaysFree;
        }
    }
}
