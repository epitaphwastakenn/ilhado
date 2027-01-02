using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class GrassField
    {
        const float mowCell = 0.5f;
        const float mowSeconds = 1500f;
        const float mowPause = 0.16f;
        const float mownSize = 0.3f;
        const int mownLimit = 60000;

        static readonly Dictionary<long, float> mown = new Dictionary<long, float>();
        static readonly HashSet<long> mownChunks = new HashSet<long>();

        float mowAt;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetMown()
        {
            mown.Clear();
            mownChunks.Clear();
        }

        public static int Mow(Vector3 center, Quaternion rotation, Vector2 half)
        {
            if (mown.Count > mownLimit) mown.Clear();
            Vector3 right = Vector3.ProjectOnPlane(rotation * Vector3.right, Vector3.up).normalized;
            Vector3 ahead = Vector3.Cross(right, Vector3.up);
            int fresh = 0;
            for (float x = -half.x; x <= half.x; x += mowCell * 0.8f)
            {
                for (float z = -half.y; z <= half.y; z += mowCell * 0.8f)
                {
                    Vector3 spot = center + right * x + ahead * z;
                    long key = Key(Mathf.FloorToInt(spot.x / mowCell), Mathf.FloorToInt(spot.z / mowCell));
                    bool known = mown.TryGetValue(key, out float when) && Time.time - when < mowSeconds;
                    mown[key] = Time.time;
                    if (known) continue;
                    fresh++;
                    mownChunks.Add(Key(Mathf.FloorToInt(spot.x / chunkSize), Mathf.FloorToInt(spot.z / chunkSize)));
                }
            }
            return fresh;
        }

        static bool IsMown(float x, float z) => mown.Count > 0 && mown.TryGetValue(Key(Mathf.FloorToInt(x / mowCell), Mathf.FloorToInt(z / mowCell)), out float when) && Time.time - when < mowSeconds;

        void WatchMown()
        {
            if (mownChunks.Count == 0 || Time.time < mowAt) return;
            mowAt = Time.time + mowPause;
            foreach (long key in mownChunks)
            {
                if (chunks.TryGetValue(key, out Chunk chunk)) chunk.version = -1;
                farMown.Add(Key(Mathf.FloorToInt((int)(key >> 32) * chunkSize / farSize), Mathf.FloorToInt((int)key * chunkSize / farSize)));
            }
            mownChunks.Clear();
            cursor = 0;
        }
    }
}
