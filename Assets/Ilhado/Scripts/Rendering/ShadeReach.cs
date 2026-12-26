using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class ShadeReach
    {
        const int turns = 16;
        const float perSize = 60f;
        const float shortest = 10f;
        const float longest = 120f;
        const float slack = 1.08f;

        sealed class Shape
        {
            public Renderer renderer;
            public ShadowCastingMode style;
            public Vector3 position;
            public float reach;
            public bool moving;
            public bool casting;
        }

        static readonly List<Shape> shapes = new List<Shape>(1024);
        static readonly List<Renderer> found = new List<Renderer>(16);

        public static bool suspended;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            shapes.Clear();
            suspended = false;
        }

        static float ReachOf(Vector3 size)
        {
            float middle = size.x + size.y + size.z - Mathf.Max(size.x, Mathf.Max(size.y, size.z)) - Mathf.Min(size.x, Mathf.Min(size.y, size.z));
            return Mathf.Max(shortest, middle * perSize);
        }

        public static void Add(Renderer renderer, bool moving)
        {
            if (renderer == null || renderer.shadowCastingMode == ShadowCastingMode.Off) return;
            Bounds bounds = renderer.bounds;
            float reach = ReachOf(bounds.size);
            if (!moving && reach > longest) return;
            shapes.Add(new Shape { renderer = renderer, style = renderer.shadowCastingMode, position = bounds.center, reach = reach, moving = moving, casting = true });
        }

        public static void AddAll(GameObject root)
        {
            root.GetComponentsInChildren(true, found);
            for (int i = 0; i < found.Count; i++) if (found[i] is MeshRenderer) Add(found[i], false);
            found.Clear();
        }

        public static void Tick(Camera view, float detail)
        {
            Vector3 eye = view.transform.position;
            float gain = Mathf.Max(0.8f, detail);
            for (int i = Time.frameCount % turns; i < shapes.Count; i += turns)
            {
                Shape shape = shapes[i];
                if (shape.renderer == null)
                {
                    int last = shapes.Count - 1;
                    shapes[i] = shapes[last];
                    shapes.RemoveAt(last);
                    continue;
                }
                if (shape.moving)
                {
                    if (!shape.renderer.gameObject.activeInHierarchy) continue;
                    Bounds bounds = shape.renderer.bounds;
                    shape.position = bounds.center;
                    shape.reach = ReachOf(bounds.size);
                }
                float limit = shape.reach * gain * (shape.casting ? slack : 1f);
                bool wanted = suspended || (shape.position - eye).sqrMagnitude < limit * limit;
                if (wanted == shape.casting) continue;
                shape.casting = wanted;
                shape.renderer.shadowCastingMode = wanted ? shape.style : ShadowCastingMode.Off;
            }
        }
    }
}
