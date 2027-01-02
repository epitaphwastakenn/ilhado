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
        const float longest = 200f;
        const float fullShare = 0.58f;
        const float stopShare = 1.02f;
        const float startShare = 1f;

        static readonly float[] perSizes = { 48f, 50f, 66f, 90f, 150f };
        static readonly float[] shortests = { 8f, 10f, 14f, 20f, 28f };
        static readonly int reachId = Shader.PropertyToID("_ShadeReach");
        static readonly int eyeId = Shader.PropertyToID("_ShadeEye");

        sealed class Shape
        {
            public Renderer renderer;
            public ShadowCastingMode style;
            public Vector3 position;
            public float middle;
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

        static float MiddleOf(Vector3 size) => size.x + size.y + size.z - Mathf.Max(size.x, Mathf.Max(size.y, size.z)) - Mathf.Min(size.x, Mathf.Min(size.y, size.z));

        public static void Add(Renderer renderer, bool moving)
        {
            if (renderer == null || renderer.shadowCastingMode == ShadowCastingMode.Off) return;
            Bounds bounds = renderer.bounds;
            float middle = MiddleOf(bounds.size);
            if (!moving && middle * perSizes[0] > longest) return;
            shapes.Add(new Shape { renderer = renderer, style = renderer.shadowCastingMode, position = bounds.center, middle = middle, moving = moving, casting = true });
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
            int level = GraphicsOptions.shadows.value;
            float gain = Mathf.Max(1f, detail / Mathf.Clamp(GraphicsOptions.viewBias * 0.5f, 0.5f, 1.5f));
            float perSize = perSizes[level] * gain;
            float shortest = shortests[level] * gain;
            Shader.SetGlobalVector(reachId, new Vector4(suspended ? 0f : perSize, shortest, fullShare, 0f));
            Shader.SetGlobalVector(eyeId, eye);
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
                    shape.middle = MiddleOf(bounds.size);
                }
                float limit = Mathf.Max(shortest, shape.middle * perSize) * (shape.casting ? stopShare : startShare);
                bool wanted = suspended || (shape.position - eye).sqrMagnitude < limit * limit;
                if (wanted == shape.casting) continue;
                shape.casting = wanted;
                shape.renderer.shadowCastingMode = wanted ? shape.style : ShadowCastingMode.Off;
            }
        }
    }
}
