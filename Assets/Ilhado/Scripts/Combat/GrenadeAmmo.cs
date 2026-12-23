using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class GrenadeAmmo
    {
        static ushort[] indexes;
        static ItemDatabase seen;

        public static ushort[] Indexes()
        {
            if (indexes != null && seen == Game.items) return indexes;
            seen = Game.items;
            var found = new List<ushort>();
            if (seen == null) return indexes = found.ToArray();
            for (int i = 1; i < seen.count; i++)
            {
                if (Fits(seen.Get(i))) found.Add((ushort)i);
            }
            return indexes = found.ToArray();
        }

        public static bool Fits(ItemDefinition item)
        {
            if (item == null || item.category != ItemCategory.Explosive || item.spawnPrefab == null) return false;
            return item.spawnPrefab.TryGetComponent(out Explosive explosive) && explosive.kind == ExplosiveKind.Grenade;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            indexes = null;
            seen = null;
        }
    }
}
