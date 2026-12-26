using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FlameReach
    {
        const int turns = 10;
        const float perSize = 640f;
        const float shortest = 45f;
        const float longest = 230f;
        const float airReach = 90f;
        const float slack = 6f;

        sealed class Flame
        {
            public ParticleSystemRenderer renderer;
            public Vector3 position;
            public float reach;
            public bool shown;
        }

        static readonly List<Flame> flames = new List<Flame>(512);
        static readonly List<ParticleSystemRenderer> found = new List<ParticleSystemRenderer>(8);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => flames.Clear();

        public static void Add(ParticleSystem root)
        {
            root.GetComponentsInChildren(true, found);
            for (int i = 0; i < found.Count; i++)
            {
                ParticleSystemRenderer renderer = found[i];
                if (!renderer.enabled) continue;
                float size = renderer.GetComponent<ParticleSystem>().main.startSize.constantMax * renderer.transform.lossyScale.x;
                float reach = renderer.name == "Calor" || renderer.name == "Fumaca" ? airReach : Mathf.Clamp(size * perSize, shortest, longest);
                flames.Add(new Flame { renderer = renderer, position = renderer.transform.position, reach = reach, shown = true });
            }
        }

        public static void Tick(Camera view, float detail)
        {
            Vector3 eye = view.transform.position;
            float gain = Mathf.Max(0.6f, detail);
            for (int i = Time.frameCount % turns; i < flames.Count; i += turns)
            {
                Flame flame = flames[i];
                if (flame.renderer == null)
                {
                    int last = flames.Count - 1;
                    flames[i] = flames[last];
                    flames.RemoveAt(last);
                    continue;
                }
                float limit = (flame.reach + (flame.shown ? slack : 0f)) * gain;
                bool wanted = (flame.position - eye).sqrMagnitude < limit * limit;
                if (wanted == flame.shown) continue;
                flame.shown = wanted;
                flame.renderer.enabled = wanted;
            }
        }
    }
}
