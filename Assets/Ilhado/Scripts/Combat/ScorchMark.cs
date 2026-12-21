using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class ScorchMark : MonoBehaviour, IPoolable
    {
        static readonly int fadeId = Shader.PropertyToID("_Fade");
        static readonly int heatId = Shader.PropertyToID("_Heat");
        static MaterialPropertyBlock block;

        public Renderer mark;
        public float lifetime = 60f;
        public float fadeSeconds = 14f;
        public float heatSeconds = 6f;

        float age;
        float nextPaint;

        public void OnSpawned()
        {
            age = 0f;
            nextPaint = 0f;
            Paint();
            Pools.DespawnAfter(gameObject, lifetime);
        }

        public void OnDespawned() { }

        void Update()
        {
            age += Time.deltaTime;
            if (age < nextPaint) return;
            nextPaint = age + (age < heatSeconds ? 0.05f : 0.4f);
            Paint();
        }

        void Paint()
        {
            if (mark == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            float cool = Mathf.Clamp01(1f - age / heatSeconds);
            block.SetFloat(fadeId, Mathf.Clamp01(Mathf.Min(age / 0.12f + 0.3f, (lifetime - age) / fadeSeconds)));
            block.SetFloat(heatId, cool * cool);
            mark.SetPropertyBlock(block);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            block = null;
        }
    }
}
