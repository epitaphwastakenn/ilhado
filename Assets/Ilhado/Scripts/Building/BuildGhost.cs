using UnityEngine;

namespace Ilhado
{
    public class BuildGhost : MonoBehaviour
    {
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");

        public Renderer[] renderers = new Renderer[0];
        public Transform[] stilts = new Transform[0];
        public GameObject[] lowParts = new GameObject[0];
        public GameObject[] tallParts = new GameObject[0];
        public float pulseSpeed = 5.5f;
        public float pulseAmount = 0.28f;

        MaterialPropertyBlock block;
        Material current;
        Color baseColor = Color.white;
        float flashTime = -10f;

        void Awake()
        {
            if (renderers == null || renderers.Length == 0) renderers = GetComponentsInChildren<Renderer>(true);
            if (stilts == null) stilts = new Transform[0];
        }

        public void SetMaterial(Material material)
        {
            if (material == null || material == current) return;
            current = material;
            baseColor = material.HasProperty(baseColorId) ? material.GetColor(baseColorId) : Color.white;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null) renderers[i].sharedMaterial = material;
            }
        }

        public void Flash() => flashTime = Time.time;

        public void Pulse(float time)
        {
            if (current == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            float wave = 1f + Mathf.Sin(time * pulseSpeed) * pulseAmount;
            float flash = Mathf.Clamp01(1f - (time - flashTime) / 0.25f);
            Color color = Color.Lerp(baseColor, Color.white, flash * 0.6f);
            color.a = Mathf.Clamp01(baseColor.a * wave + flash * 0.35f);
            block.SetColor(baseColorId, color);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null) renderers[i].SetPropertyBlock(block);
            }
        }
    }
}
