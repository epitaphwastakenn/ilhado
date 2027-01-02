using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public interface IAnimalTrough
    {
        Vector3 mouth { get; }
        bool isWater { get; }
        bool isNest { get; }
        bool Offers(AnimalKind kind);
        bool ServerTake(AnimalKind kind);
        bool ServerLay(string itemId, int amount);
    }

    [NoAutoStaticsCleanup]
    public static class AnimalTroughs
    {
        static readonly List<IAnimalTrough> list = new List<IAnimalTrough>();

        public static IReadOnlyList<IAnimalTrough> all => list;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => list.Clear();

        public static void Add(IAnimalTrough trough)
        {
            if (trough != null && !list.Contains(trough)) list.Add(trough);
        }

        public static void Remove(IAnimalTrough trough) => list.Remove(trough);

        public static IAnimalTrough NearestFood(Vector3 point, float range, AnimalKind kind) => Nearest(point, range, kind, false, false);

        public static IAnimalTrough NearestWater(Vector3 point, float range, AnimalKind kind) => Nearest(point, range, kind, false, true);

        public static IAnimalTrough NearestNest(Vector3 point, float range) => Nearest(point, range, null, true, false);

        static IAnimalTrough Nearest(Vector3 point, float range, AnimalKind kind, bool nest, bool water)
        {
            IAnimalTrough best = null;
            float limit = range * range;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                IAnimalTrough trough = list[i];
                if (trough == null || trough is Object thing && thing == null)
                {
                    list.RemoveAt(i);
                    continue;
                }
                if (trough.isNest != nest || trough.isWater != water) continue;
                float distance = (trough.mouth - point).sqrMagnitude;
                if (distance >= limit || !nest && !trough.Offers(kind)) continue;
                limit = distance;
                best = trough;
            }
            return best;
        }
    }
}
