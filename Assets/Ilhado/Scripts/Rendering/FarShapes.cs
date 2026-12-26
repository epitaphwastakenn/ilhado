using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FarShapes
    {
        public static readonly float[] outsideSizes = { 0.45f, 1.1f };
        public static readonly float[] insideSizes = { 0.2f, 0.5f };

        const int turns = 12;
        const float outsideFirst = 110f;
        const float outsideSecond = 240f;
        const float insideFirst = 28f;
        const float insideSecond = 55f;

        sealed class Shape
        {
            public Renderer renderer;
            public Bounds bounds;
            public float first;
            public float second;
            public int last;
            public int level;
        }

        static readonly List<Shape> shapes = new List<Shape>(256);

        public static bool suspended;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            shapes.Clear();
            suspended = false;
        }

        public static void Clear() => shapes.Clear();

        public static void Add(Renderer renderer, Mesh mesh, bool inside)
        {
            if (mesh.lodCount < 2) return;
            shapes.Add(new Shape { renderer = renderer, bounds = renderer.bounds, first = inside ? insideFirst : outsideFirst, second = inside ? insideSecond : outsideSecond, last = mesh.lodCount - 1 });
            renderer.forceMeshLod = 0;
        }

        public static void Tick(Camera view, float detail)
        {
            Vector3 eye = view.transform.position;
            for (int i = Time.frameCount % turns; i < shapes.Count; i += turns)
            {
                Shape shape = shapes[i];
                if (shape.renderer == null) continue;
                float away = Mathf.Sqrt(shape.bounds.SqrDistance(eye)) / detail;
                int level = suspended ? 0 : Mathf.Min(shape.last, away > shape.second ? 2 : away > shape.first ? 1 : 0);
                if (level == shape.level) continue;
                shape.level = level;
                shape.renderer.forceMeshLod = (short)level;
            }
        }
    }
}
