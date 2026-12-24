using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class BossWeakSpot : MonoBehaviour, IPoolable
    {
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static MaterialPropertyBlock block;

        public Renderer[] renderers = new Renderer[0];
        public Color calmColor = new Color(1f, 0.85f, 0.45f, 0.28f);
        public Color exposedColor = new Color(1f, 0.78f, 0.12f, 0.95f);
        public float visibleRange = 95f;

        float blend;
        float clock;
        bool hidden;

        public void OnSpawned()
        {
            blend = 0f;
            clock = 0f;
            hidden = false;
        }

        public void OnDespawned()
        {
        }

        public void Track(Vector3 center, float radius, bool exposed)
        {
            PlayerAgent local = Game.localPlayer;
            Camera view = local != null && local.cameraRig != null ? local.cameraRig.worldCamera : null;
            if (view == null) return;
            clock += Time.deltaTime;
            blend = Mathf.MoveTowards(blend, exposed ? 1f : 0f, Time.deltaTime * 6f);
            Vector3 toView = view.transform.position - center;
            float distance = toView.magnitude;
            bool unseen = distance >= visibleRange;
            if (unseen && hidden) return;
            hidden = unseen;
            Vector3 direction = distance > 0.01f ? toView / distance : Vector3.up;
            float pulse = Mathf.Sin(clock * 9f) * 0.5f + 0.5f;
            float size = radius * Mathf.Lerp(0.85f, 1.1f + pulse * 0.14f, blend);
            transform.SetPositionAndRotation(center + direction * Mathf.Min(radius * 1.7f, distance * 0.5f), Quaternion.LookRotation(-direction, Vector3.up) * Quaternion.Euler(0f, 0f, clock * Mathf.Lerp(10f, 70f, blend)));
            transform.localScale = Vector3.one * size;
            Color color = Color.Lerp(calmColor, exposedColor, blend);
            color.a *= Mathf.Clamp01((visibleRange - distance) / 15f);
            Paint(color);
        }

        void Paint(Color color)
        {
            if (block == null) block = new MaterialPropertyBlock();
            block.SetColor(baseColorId, color);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null) continue;
                renderers[i].SetPropertyBlock(block);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            block = null;
        }
    }
}
