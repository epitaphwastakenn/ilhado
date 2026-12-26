using UnityEngine;

namespace Ilhado
{
    public class MagicHandGear : MagicGear
    {
        public Transform core;
        public Transform ring;
        public Transform seal;
        public Vector3 sealAxis = Vector3.up;
        public float bob = 0.004f;

        Vector3 coreRest;
        float turn;
        float shown;

        void Awake()
        {
            if (core != null) coreRest = core.localPosition;
        }

        protected override void Begin(in MagicState state) => shown = 0f;

        protected override void Pose(in MagicState state, float dt)
        {
            float haste = Mathf.Lerp(state.dry ? 0.15f : 1f, 9f, state.power) + flare * 8f;
            turn = Mathf.Repeat(turn + dt * 46f * haste, 360f);
            if (core != null)
            {
                core.localPosition = coreRest + Vector3.forward * (Mathf.Sin(Time.time * 2.1f) * bob);
                core.localScale = Vector3.one * (Mathf.Lerp(0.7f, 1f, state.energy) + 0.14f * state.power - 0.3f * flare);
            }
            if (ring != null) ring.localRotation = Quaternion.AngleAxis(22f * Mathf.Sin(Time.time * 0.9f), Vector3.right) * Quaternion.AngleAxis(turn * 2f, Vector3.forward);
            if (seal == null) return;
            shown = Mathf.Lerp(shown, Mathf.Max(Smooth(state.power), flare), 1f - Mathf.Exp(-13f * dt));
            bool visible = shown > 0.02f;
            if (seal.gameObject.activeSelf != visible) seal.gameObject.SetActive(visible);
            if (!visible) return;
            seal.localRotation = Quaternion.AngleAxis(turn, sealAxis);
            seal.localScale = Vector3.one * (Back(shown) * (1f + 0.5f * flare));
        }
    }
}
