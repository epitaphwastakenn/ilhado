using System.Collections.Generic;
using UnityEngine.Scripting;

namespace Ilhado
{
    public sealed class LoadMemory
    {
        const ulong millisecond = 1000000;
        const long roomBytes = 96L << 20;
        const long tightBytes = 288L << 20;

        long floor;
        bool sweeping;
        bool holding;

        public void Hold()
        {
            floor = System.GC.GetTotalMemory(false);
            sweeping = false;
            if (!GarbageCollector.isIncremental || GarbageCollector.GCMode != GarbageCollector.Mode.Enabled) return;
            holding = true;
            GarbageCollector.GCMode = GarbageCollector.Mode.Manual;
        }

        public void Sweep()
        {
            if (!holding) return;
            long grown = System.GC.GetTotalMemory(false) - floor;
            if (!sweeping && grown < roomBytes) return;
            sweeping = GarbageCollector.CollectIncremental((grown > tightBytes ? 14ul : 4ul) * millisecond);
            if (!sweeping) floor = System.GC.GetTotalMemory(false);
        }

        public void Release()
        {
            if (!holding) return;
            holding = false;
            GarbageCollector.GCMode = GarbageCollector.Mode.Enabled;
        }

        public static IEnumerator<LoadPause> Collect()
        {
            if (!GarbageCollector.isIncremental)
            {
                System.GC.Collect();
                yield break;
            }
            while (GarbageCollector.CollectIncremental(10 * millisecond)) yield return LoadPause.nextFrame;
        }
    }
}
