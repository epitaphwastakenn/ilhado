using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class BladeShield : MonoBehaviour
    {
        static readonly int powerId = Shader.PropertyToID("_Power");

        public Renderer body;
        public Renderer[] slits = new Renderer[0];
        public Light lamp;
        public float lampPower = 1.4f;
        public float calm = 0.5f;

        MaterialPropertyBlock block;
        float level;
        float burst;
        float shown = -1f;
        float share = 1f;
        bool visibleNow = true;
        ShadowCastingMode shade = ShadowCastingMode.On;

        public void Dress(int layer, bool view)
        {
            foreach (Transform part in GetComponentsInChildren<Transform>(true)) part.gameObject.layer = layer;
            if (!view) return;
            share = 0.55f;
            Shade(ShadowCastingMode.Off);
        }

        public void Shade(ShadowCastingMode mode)
        {
            if (shade == mode) return;
            shade = mode;
            body.shadowCastingMode = mode;
            foreach (Renderer slit in slits) slit.shadowCastingMode = mode;
        }

        public void Appear(bool on)
        {
            if (visibleNow == on) return;
            visibleNow = on;
            body.enabled = on;
            foreach (Renderer slit in slits) slit.enabled = on;
            if (!on && lamp != null) lamp.enabled = false;
        }

        public void Surge(float strength) => burst = Mathf.Max(burst, strength);

        public void Step(bool guarding, float window, float dt)
        {
            float goal = guarding ? Mathf.Lerp(0.35f, 1f, window) : 0f;
            level = Mathf.MoveTowards(level, goal, dt * (goal > level ? 14f : 4f));
            burst = Mathf.MoveTowards(burst, 0f, dt * 2f);
            float power = calm + level * 1.5f + burst * 3f + 0.06f * Mathf.Sin(Time.time * 2.1f);
            if (lamp != null)
            {
                float light = (level * 0.5f + burst * 2.4f) * lampPower * share;
                lamp.enabled = visibleNow && light > 0.02f;
                lamp.intensity = light;
            }
            if (!visibleNow || Mathf.Abs(power - shown) < 0.004f) return;
            shown = power;
            if (block == null) block = new MaterialPropertyBlock();
            block.SetFloat(powerId, power);
            foreach (Renderer slit in slits) slit.SetPropertyBlock(block);
        }
    }
}
