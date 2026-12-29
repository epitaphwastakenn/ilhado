using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AirPockets
    {
        struct Pocket
        {
            public Vector3 center;
            public Quaternion turn;
            public Vector2 half;
            public float level;
            public float top;
        }

        const float poolDepth = 5f;

        static readonly List<Pocket> pockets = new List<Pocket>();

        public static int count => pockets.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => pockets.Clear();

        public static void Clear() => pockets.Clear();

        public static void Add(Vector3 foot, float yaw, Vector3 size) => pockets.Add(new Pocket { center = foot, turn = Quaternion.Euler(0f, -yaw, 0f), half = new Vector2(size.x * 0.5f, size.z * 0.5f), level = foot.y, top = foot.y + size.y });

        public static int Rooms(float sea, Vector4[] rooms, Vector4[] turns)
        {
            int used = 0;
            for (int i = 0; i < pockets.Count && used < rooms.Length; i++)
            {
                Pocket pocket = pockets[i];
                if (pocket.level > sea || pocket.top < sea) continue;
                float angle = -pocket.turn.eulerAngles.y * Mathf.Deg2Rad;
                rooms[used] = new Vector4(pocket.center.x, pocket.center.z, pocket.half.x, pocket.half.y);
                turns[used++] = new Vector4(Mathf.Cos(angle), Mathf.Sin(angle), 0f, 0f);
            }
            return used;
        }

        public static bool LevelAt(Vector3 point, out float level)
        {
            for (int i = 0; i < pockets.Count; i++)
            {
                Pocket pocket = pockets[i];
                if (point.y > pocket.top || point.y < pocket.level - poolDepth) continue;
                Vector3 local = pocket.turn * (point - pocket.center);
                if (Mathf.Abs(local.x) > pocket.half.x || Mathf.Abs(local.z) > pocket.half.y) continue;
                level = pocket.level;
                return true;
            }
            level = 0f;
            return false;
        }

        public static bool IsDry(Vector3 point) => pockets.Count > 0 && LevelAt(point, out float level) && point.y >= level;
    }
}
