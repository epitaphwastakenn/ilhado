using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AbismoReach
    {
        public const float detailReach = 72f;
        public const float furnitureReach = 46f;
        public const float roomReach = 20f;
        public const float flameReach = 360f;

        const int turns = 8;
        const float slack = 4f;

        sealed class Layer
        {
            public Renderer renderer;
            public Bounds bounds;
            public float reach;
            public bool shown;
        }

        static readonly List<Layer> layers = new List<Layer>(512);

        public static bool suspended;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            layers.Clear();
            suspended = false;
        }

        public static void Clear() => layers.Clear();

        public static int count => layers.Count;

        public static void Add(Renderer renderer, Bounds room, float reach)
        {
            layers.Add(new Layer { renderer = renderer, bounds = room, reach = reach, shown = true });
        }

        public static void Tick(Camera view, float detail)
        {
            if (layers.Count == 0) return;
            Vector3 eye = view.transform.position;
            for (int i = Time.frameCount % turns; i < layers.Count; i += turns)
            {
                Layer layer = layers[i];
                if (layer.renderer == null) continue;
                float away = Mathf.Sqrt(layer.bounds.SqrDistance(eye)) / Mathf.Max(0.4f, detail);
                bool wanted = suspended || away < layer.reach + (layer.shown ? slack : 0f);
                if (wanted == layer.shown) continue;
                layer.shown = wanted;
                layer.renderer.enabled = wanted;
            }
        }
    }
}
