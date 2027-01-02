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
        public const float duskReach = 620f;
        public const float duskNear = 16f;
        public const float nearReach = 32f;

        const int turns = 8;
        const float slack = 4f;

        sealed class Layer
        {
            public Renderer renderer;
            public Renderer other;
            public Bounds bounds;
            public float reach;
            public bool shown;
            public bool dusk;
            public float near;
        }

        static readonly List<Layer> layers = new List<Layer>(512);

        public static bool suspended;
        public static event System.Action<Camera> settled;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            layers.Clear();
            suspended = false;
            settled = null;
        }

        public static void Clear() => layers.Clear();

        public static int count => layers.Count;

        public static void Add(Renderer renderer, Bounds room, float reach)
        {
            layers.Add(new Layer { renderer = renderer, bounds = room, reach = reach, shown = true });
        }

        public static void AddPair(Renderer near, Renderer far, Bounds room)
        {
            if (far == null)
            {
                Add(near, room, detailReach);
                return;
            }
            far.enabled = false;
            layers.Add(new Layer { renderer = near, other = far, bounds = room, reach = nearReach, shown = true });
        }

        public static void AddDusk(Renderer renderer, Bounds room, float near = duskNear)
        {
            renderer.enabled = false;
            layers.Add(new Layer { renderer = renderer, bounds = room, reach = duskReach, dusk = true, near = near });
        }

        public static void Settle(Camera view, float detail)
        {
            for (int start = 0; start < turns; start++) Tick(view, detail, start);
            settled?.Invoke(view);
        }

        public static void Tick(Camera view, float detail) => Tick(view, detail, Time.frameCount % turns);

        static void Tick(Camera view, float detail, int start)
        {
            if (layers.Count == 0) return;
            Vector3 eye = view.transform.position;
            bool night = Game.dayNight != null && Game.dayNight.isNight;
            for (int i = start; i < layers.Count; i += turns)
            {
                Layer layer = layers[i];
                if (layer.renderer == null) continue;
                float plain = Mathf.Sqrt(layer.bounds.SqrDistance(eye));
                float away = plain / Mathf.Max(0.4f, detail);
                bool wanted = suspended || away < layer.reach + (layer.shown ? slack : 0f);
                if (layer.dusk) wanted &= night && plain > layer.near + (layer.shown ? 0f : slack);
                if (wanted == layer.shown) continue;
                layer.shown = wanted;
                VistaFade.Show(layer.renderer, wanted);
                if (layer.other != null) VistaFade.Show(layer.other, !wanted, true);
            }
        }
    }
}
