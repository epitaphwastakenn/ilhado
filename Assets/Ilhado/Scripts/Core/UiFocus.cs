using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class UiFocus
    {
        static readonly List<object> owners = new List<object>();

        public static bool inGame;
        public static bool typing;
        public static bool captive;

        public static bool isActive => owners.Count > 0;
        public static bool gameplayBlocked => owners.Count > 0 || typing || captive;

        public static void Push(object owner)
        {
            if (owner == null || owners.Contains(owner)) return;
            owners.Add(owner);
            Apply();
        }

        public static void Pop(object owner)
        {
            if (owners.Remove(owner)) Apply();
        }

        public static bool Has(object owner) => owners.Contains(owner);

        public static void SetInGame(bool value)
        {
            inGame = value;
            Apply();
        }

        public static void Apply()
        {
            bool locked = inGame && owners.Count == 0;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            owners.Clear();
            inGame = false;
            typing = false;
            captive = false;
        }
    }
}
