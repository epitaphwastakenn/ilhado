using UnityEngine;

namespace Ilhado
{
    public class MagicOrbGear : MagicGear
    {
        static readonly int strengthId = Shader.PropertyToID("_Strength");

        public Transform orb;
        public Transform lens;
        public Renderer lensRenderer;
        public Transform disc;
        public Renderer discRenderer;
        public Transform bits;
        public float size = 0.05f;
        public float lensScale = 4f;

        MaterialPropertyBlock shape;
        Vector3 rest;
        float grown;
        float turn;

        void Awake() => rest = orb.localPosition;

        protected override void Begin(in MagicState state) => grown = 0f;

        protected override void Struck(in MagicState state) => grown = -0.35f;

        protected override void Pose(in MagicState state, float dt)
        {
            float wanted = Mathf.Lerp(0.42f, 1f, state.energy) + 0.22f * state.power;
            grown = Mathf.MoveTowards(grown, wanted, dt * (grown < wanted ? 1.5f + 2f * state.power : 3f));
            float whole = Mathf.Max(0f, grown);
            turn += dt * Mathf.Lerp(70f, 620f, state.power);
            float jitter = state.power * state.power * 0.0035f;
            orb.localPosition = rest + new Vector3(Mathf.Sin(Time.time * 1.1f) * 0.004f, Mathf.Sin(Time.time * 1.7f) * 0.007f + state.power * 0.018f, 0f) + Random.insideUnitSphere * jitter;
            float radius = size * whole * (1f + 0.04f * Mathf.Sin(Time.time * 9f));
            lens.localScale = Vector3.one * Mathf.Max(0.0001f, radius * lensScale);
            disc.localScale = Vector3.one * Mathf.Max(0.0001f, radius);
            disc.localRotation = Quaternion.Euler(24f + 5f * Mathf.Sin(Time.time * 0.8f), 0f, 14f) * Quaternion.Euler(0f, turn, 0f);
            bits.localRotation = Quaternion.Euler(-12f, 0f, 20f) * Quaternion.Euler(0f, -turn * 0.55f, 0f);
            bits.localScale = Vector3.one * Mathf.Max(0.0001f, whole * Mathf.Lerp(1f, 0.7f, state.power));
            if (shape == null) shape = new MaterialPropertyBlock();
            shape.SetFloat(strengthId, Mathf.Clamp01(whole * 1.6f) * (0.8f + 0.7f * state.power));
            lensRenderer.SetPropertyBlock(shape);
            discRenderer.SetPropertyBlock(shape);
        }
    }
}
