using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [DisallowMultipleComponent]
    public class CropScarecrow : MonoBehaviour
    {
        static readonly List<CropScarecrow> guards = new List<CropScarecrow>();

        public float radius = 14f;

        StructurePiece piece;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => guards.Clear();

        void Awake() => piece = GetComponentInParent<StructurePiece>();

        void OnEnable() => guards.Add(this);

        void OnDisable() => guards.Remove(this);

        public static bool Guards(Vector3 spot)
        {
            for (int i = 0; i < guards.Count; i++)
            {
                CropScarecrow guard = guards[i];
                if (guard == null || guard.piece != null && (!guard.piece.IsSpawned || !guard.piece.isAlive)) continue;
                Vector3 away = guard.transform.position - spot;
                if (away.x * away.x + away.z * away.z < guard.radius * guard.radius && Mathf.Abs(away.y) < 8f) return true;
            }
            return false;
        }
    }
}
