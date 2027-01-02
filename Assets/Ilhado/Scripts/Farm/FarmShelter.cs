using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class FarmShelter : MonoBehaviour
    {
        static readonly List<FarmShelter> shelters = new List<FarmShelter>();

        public Vector3[] points = new Vector3[0];
        public Bounds room;
        public bool holdsBirds;

        public static IReadOnlyList<FarmShelter> all => shelters;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => shelters.Clear();

        Door door;

        public bool isShut => door == null || !door.open.Value;

        void Awake() => door = GetComponent<Door>();

        void OnEnable() => shelters.Add(this);

        void OnDisable() => shelters.Remove(this);

        public bool Holds(Vector3 point) => room.Contains(transform.InverseTransformPoint(point));

        public Vector3 Point(int index) => points.Length == 0 ? transform.position : transform.TransformPoint(points[Mathf.Abs(index) % points.Length]);

        public static FarmShelter Nearest(Vector3 position, float radius, bool birds = false)
        {
            FarmShelter best = null;
            float closest = radius * radius;
            foreach (FarmShelter shelter in shelters)
            {
                float away = (shelter.transform.position - position).sqrMagnitude;
                if (away > closest || shelter.holdsBirds != birds) continue;
                closest = away;
                best = shelter;
            }
            return best;
        }

        public static FarmShelter AviaryAt(Vector3 point)
        {
            foreach (FarmShelter shelter in shelters)
            {
                if (shelter.holdsBirds && shelter.Holds(point)) return shelter;
            }
            return null;
        }
    }
}
