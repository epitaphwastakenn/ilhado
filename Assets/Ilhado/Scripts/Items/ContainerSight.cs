using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class ContainerSight
    {
        const int blockMask = Layers.worldMask | Layers.defaultMask | Layers.structureMask | (1 << Layers.pane);

        static readonly RaycastHit[] hits = new RaycastHit[24];

        static readonly Vector3[] probes =
        {
            new Vector3(0f, 0.6f, 0f),
            new Vector3(0f, 0f, 0.7f),
            new Vector3(0f, 0f, -0.7f),
            new Vector3(0.75f, 0.6f, 0.6f),
            new Vector3(-0.75f, 0.6f, 0.6f),
            new Vector3(0.75f, 0.6f, -0.6f),
            new Vector3(-0.75f, 0.6f, -0.6f),
            new Vector3(0.75f, -0.4f, 0.6f),
            new Vector3(-0.75f, -0.4f, 0.6f),
            new Vector3(0.75f, -0.4f, -0.6f),
            new Vector3(-0.75f, -0.4f, -0.6f)
        };

        public static bool Sees(PlayerAgent player, ContainerBase container)
        {
            if (player == null || container == null) return false;
            return Sees(player.eyePosition, container) || !player.isLocal && Sees(player.transform.position + Vector3.up * 1.6f, container);
        }

        public static bool Sees(Vector3 eye, ContainerBase container) => TryFindVisible(eye, container, out _);

        public static bool TryFindVisible(Vector3 eye, ContainerBase container, out Vector3 point)
        {
            Bounds box = container.sightBox;
            Transform self = container.transform;
            for (int i = 0; i < probes.Length; i++)
            {
                point = self.TransformPoint(box.center + Vector3.Scale(box.extents, probes[i]));
                if (Clear(point, eye, self)) return true;
            }
            point = eye;
            return false;
        }

        static bool Clear(Vector3 from, Vector3 eye, Transform self)
        {
            Vector3 delta = eye - from;
            float length = delta.magnitude;
            if (length < 0.05f) return true;
            int count = Physics.RaycastNonAlloc(from, delta / length, hits, length, blockMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (!hits[i].collider.transform.IsChildOf(self)) return false;
            }
            count = Physics.RaycastNonAlloc(eye, delta / -length, hits, length, Layers.structureMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (!hits[i].collider.transform.IsChildOf(self)) return false;
            }
            return true;
        }
    }
}
