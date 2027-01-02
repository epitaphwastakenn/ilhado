using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class FarmNest : FarmPart, IAnimalTrough
    {
        static readonly List<FarmNest> nests = new List<FarmNest>();

        public Vector3[] places = new Vector3[0];

        public static IReadOnlyList<FarmNest> all => nests;
        public Vector3 mouth => places.Length > 0 ? transform.TransformPoint(places[0]) : transform.position;
        public bool isWater => false;
        public bool isNest => true;
        public bool isFull => piece == null || piece.storage == null || !piece.storage.EnsureGrid().TryFindSpot(1, 1, out _, out _, out _);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => nests.Clear();

        public override void OnNetworkSpawn()
        {
            nests.Add(this);
            AnimalTroughs.Add(this);
        }

        public override void OnNetworkDespawn()
        {
            nests.Remove(this);
            AnimalTroughs.Remove(this);
        }

        public bool Offers(AnimalKind kind) => false;

        public bool ServerTake(AnimalKind kind) => false;

        public bool ServerLay(string itemId, int amount)
        {
            if (!IsServer || !isUsable || piece.storage == null || Game.items == null) return false;
            ushort item = Game.items.IndexOf(itemId);
            return item != 0 && piece.storage.ServerAdd(new ItemStack(item, amount)) < amount;
        }

        public Vector3 SleepPoint(int index) => places.Length == 0 ? transform.position : transform.TransformPoint(places[Mathf.Abs(index) % places.Length]);

        public static FarmNest Nearest(Vector3 position, float radius)
        {
            FarmNest best = null;
            float closest = radius * radius;
            foreach (FarmNest nest in nests)
            {
                float away = (nest.transform.position - position).sqrMagnitude;
                if (away > closest || nest.isFull) continue;
                closest = away;
                best = nest;
            }
            return best;
        }
    }
}
