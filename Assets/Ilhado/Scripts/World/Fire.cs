using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class Fire
    {
        public static Action<Vector3, float, ulong> igniteArea;
        public static Action<Component, float, float, ulong> igniteTarget;

        public static void ServerIgniteArea(Vector3 position, float radius, ulong attackerClientId)
        {
            if (Game.isServer) igniteArea?.Invoke(position, radius, attackerClientId);
        }

        public static void ServerIgniteTarget(Component target, float damagePerSecond, float seconds, ulong attackerClientId)
        {
            if (Game.isServer && target != null) igniteTarget?.Invoke(target, damagePerSecond, seconds, attackerClientId);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            igniteArea = null;
            igniteTarget = null;
        }
    }
}
