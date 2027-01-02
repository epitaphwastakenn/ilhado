using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PieceHooks
    {
        public struct Hook
        {
            public string tag;
            public Vector3 position;
            public float yaw;
            public Vector3 size;
            public int site;
        }

        public const string prefix = "gancho_";

        static readonly List<Hook> hooks = new List<Hook>();

        public static IReadOnlyList<Hook> all => hooks;
        public static int version { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear()
        {
            hooks.Clear();
            version++;
        }

        public static AbismoSet.Spot[] Mark(AbismoSet.Spot[] spots) => System.Array.ConvertAll(spots, spot => new AbismoSet.Spot { kind = prefix + spot.kind, position = spot.position, yaw = spot.yaw, size = spot.size });

        public static bool Add(AbismoSet.Spot spot, Vector3 position, float yaw, int site)
        {
            if (spot.kind == null || !spot.kind.StartsWith(prefix)) return false;
            hooks.Add(new Hook { tag = spot.kind.Substring(prefix.Length), position = position, yaw = yaw, size = spot.size, site = site });
            version++;
            return true;
        }

        public static bool TryFind(string tag, out Hook hook)
        {
            for (int i = 0; i < hooks.Count; i++)
            {
                if (hooks[i].tag != tag) continue;
                hook = hooks[i];
                return true;
            }
            hook = default;
            return false;
        }

        public static void Collect(string tag, List<Hook> into)
        {
            for (int i = 0; i < hooks.Count; i++) if (hooks[i].tag == tag) into.Add(hooks[i]);
        }

        public static bool Inside(string tag, Vector3 point)
        {
            for (int i = 0; i < hooks.Count; i++)
            {
                if (hooks[i].tag != tag) continue;
                Vector3 local = Quaternion.Euler(0f, -hooks[i].yaw, 0f) * (point - hooks[i].position);
                if (Mathf.Abs(local.x) <= hooks[i].size.x && Mathf.Abs(local.z) <= hooks[i].size.y && local.y > -0.6f && local.y < 3.6f) return true;
            }
            return false;
        }
    }
}
