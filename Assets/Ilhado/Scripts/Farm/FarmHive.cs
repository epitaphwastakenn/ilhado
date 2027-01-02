using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class FarmHive : FarmPart
    {
        public const string honeyId = "mel";
        const float honeySeconds = 420f;

        static readonly List<FarmHive> hives = new List<FarmHive>();

        float made;
        float nextTick;

        public static IReadOnlyList<FarmHive> all => hives;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => hives.Clear();

        public override void OnNetworkSpawn() => hives.Add(this);

        public override void OnNetworkDespawn() => hives.Remove(this);

        public static bool IsNear(Vector3 position, float radius)
        {
            foreach (FarmHive hive in hives)
            {
                if ((hive.transform.position - position).sqrMagnitude <= radius * radius) return true;
            }
            return false;
        }

        public void ServerAge(float seconds) => made += seconds;

        void Update()
        {
            if (!IsSpawned || !IsServer || Time.time < nextTick) return;
            nextTick = Time.time + 5f;
            made += 5f * (Weather.isRaining || Game.world != null && Game.world.isNight ? 0.4f : 1f);
            if (made < honeySeconds || piece == null || piece.storage == null || Game.items == null) return;
            made = 0f;
            ushort item = Game.items.IndexOf(honeyId);
            if (item != 0) piece.storage.ServerAdd(new ItemStack(item, 1));
        }

        public override void ServerCapture(StructureSave save) => save.farmAmount = made;

        public override void ServerPrepare(StructureSave state, bool fresh) => made = fresh ? honeySeconds * 0.5f : state.farmAmount;
    }
}
