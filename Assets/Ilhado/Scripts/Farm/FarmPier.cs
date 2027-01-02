using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class FarmPier : FarmPart
    {
        public const string id = "pier";
        public const string stairsId = "pier_escada";
        public const float deckHeight = 0.9f;
        public const float deepest = 12f;

        static readonly List<FarmPier> piers = new List<FarmPier>();

        public bool isStairs;
        public Vector3[] moorings = new Vector3[0];

        public static IReadOnlyList<FarmPier> all => piers;
        public override bool standsAlone => true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => piers.Clear();

        public override void OnNetworkSpawn() => piers.Add(this);

        public override void OnNetworkDespawn() => piers.Remove(this);

        public static bool FindMooring(Vector3 position, float radius, out Vector3 mooring)
        {
            mooring = position;
            float closest = radius * radius;
            bool found = false;
            foreach (FarmPier pier in piers)
            {
                for (int i = 0; i < pier.moorings.Length; i++)
                {
                    Vector3 point = pier.transform.TransformPoint(pier.moorings[i]);
                    float away = (point - position).sqrMagnitude;
                    if (away > closest) continue;
                    closest = away;
                    mooring = point;
                    found = true;
                }
            }
            return found;
        }
    }
}
