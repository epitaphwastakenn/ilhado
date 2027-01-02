using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class SurgeLog
    {
        public static Action<string, string, Vector3, float> heard;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => heard = null;

        public static void Note(string what, string name, Vector3 place, float size) => heard?.Invoke(what, name, place, size);
    }
}
