using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct AbismoPost
    {
        public string enemyId;
        public Vector3 position;
        public float yaw;
        public float leash;
        public float sturdy;
        public int poi;
    }

    public struct AbismoStand
    {
        public string id;
        public AbismoSet set;
        public Vector3 position;
        public float yaw;
        public int poi;

        public Vector3 Local(Vector3 point) => Quaternion.Euler(0f, -yaw, 0f) * (point - position);

        public Vector3 World(Vector3 local) => position + Quaternion.Euler(0f, yaw, 0f) * local;
    }

    [NoAutoStaticsCleanup]
    public static class AbismoPlaces
    {
        public static readonly List<AbismoStand> stands = new List<AbismoStand>();
        public static readonly List<AbismoPost> posts = new List<AbismoPost>();
        public static readonly List<SecretPlace> papers = new List<SecretPlace>();
        public static readonly List<LootSpot> loots = new List<LootSpot>();
        public static int raised;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Clear();

        public static void Clear()
        {
            stands.Clear();
            posts.Clear();
            papers.Clear();
            loots.Clear();
        }

        public static bool TryStand(string id, out AbismoStand stand)
        {
            for (int i = 0; i < stands.Count; i++)
            {
                if (stands[i].id != id) continue;
                stand = stands[i];
                return true;
            }
            stand = default;
            return false;
        }
    }
}
