using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class AttachmentGear : MonoBehaviour
    {
        const float legLength = 0.178f;
        const float shortestLeg = 0.55f;
        const float longestLeg = 3.2f;

        public Transform[] legs = new Transform[0];
        public Vector3[] foldedEulers = new Vector3[0];
        public Vector3[] openEulers = new Vector3[0];
        public float unfoldTime = 0.22f;
        public Transform tube;
        public Vector3 tubeTravel = new Vector3(0f, 0f, 0.075f);
        public Transform mouth;
        public Transform emitter;
        public Renderer[] renderers = new Renderer[0];

        float open;
        bool visible = true;

        public float opened => open;

        void Awake() => PoseLegs();

        public virtual void Show(bool value)
        {
            if (visible == value) return;
            visible = value;
            for (int i = 0; i < renderers.Length; i++) renderers[i].enabled = value;
        }

        public virtual void Shade(ShadowCastingMode mode)
        {
            for (int i = 0; i < renderers.Length; i++) renderers[i].shadowCastingMode = mode;
        }

        public void Unfold(bool wanted, float dt)
        {
            float target = wanted ? 1f : 0f;
            if (legs.Length == 0 || open == target) return;
            open = Mathf.MoveTowards(open, target, dt / unfoldTime);
            PoseLegs();
        }

        public void Plant(float dt)
        {
            for (int i = 0; i < legs.Length; i++)
            {
                Transform leg = legs[i];
                float wanted = 1f;
                if (open > 0.5f && Physics.Raycast(leg.position, -leg.up, out RaycastHit ground, legLength * longestLeg, Layers.worldMask | Layers.structureMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) wanted = Mathf.Clamp(ground.distance / legLength, shortestLeg, longestLeg);
                float size = Mathf.Lerp(leg.localScale.y, wanted, 1f - Mathf.Exp(-12f * dt));
                leg.localScale = new Vector3(1f, size, 1f);
            }
        }

        void PoseLegs()
        {
            float eased = open * open * (3f - 2f * open);
            for (int i = 0; i < legs.Length; i++) legs[i].localRotation = Quaternion.Slerp(Quaternion.Euler(foldedEulers[i]), Quaternion.Euler(openEulers[i]), eased);
        }

        public void Cycle(float slide)
        {
            if (tube != null) tube.localPosition = tubeTravel * slide;
        }
    }
}
