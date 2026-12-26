using System;
using System.Buffers;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class StashShelf
    {
        static readonly List<Action> holders = new List<Action>();

        public static void Add(Action forget)
        {
            lock (holders) holders.Add(forget);
        }

        public static void Drop()
        {
            lock (holders)
            {
                for (int i = 0; i < holders.Count; i++) holders[i]();
                holders.Clear();
            }
        }
    }

    public static class Stash<T>
    {
        const int longest = 1 << 21;
        const int spare = 4;

        static volatile ArrayPool<T> pool;

        static ArrayPool<T> Open()
        {
            ArrayPool<T> fresh = ArrayPool<T>.Create(longest, spare);
            pool = fresh;
            StashShelf.Add(() => pool = null);
            return fresh;
        }

        public static T[] Rent(int length) => (pool ?? Open()).Rent(length);

        public static void Return(T[] array) => pool?.Return(array);
    }
}
