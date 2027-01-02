using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class BoatCleat : MonoBehaviour
    {
        static readonly List<BoatCleat> cleats = new List<BoatCleat>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cleats.Clear();
        }

        void OnEnable() => cleats.Add(this);

        void OnDisable() => cleats.Remove(this);

        public static bool Nearest(Vector3 from, float reach, out Vector3 point)
        {
            point = from;
            float best = reach * reach;
            bool found = false;
            for (int i = 0; i < cleats.Count; i++)
            {
                float away = (cleats[i].transform.position - from).sqrMagnitude;
                if (away >= best) continue;
                best = away;
                point = cleats[i].transform.position;
                found = true;
            }
            return found;
        }
    }
}
