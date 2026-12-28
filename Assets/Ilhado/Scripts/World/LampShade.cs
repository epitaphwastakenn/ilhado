using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class LampShade : MonoBehaviour
    {
        public static readonly List<LampShade> all = new List<LampShade>();

        const float smallest = 0.0004f;

        public Light target;
        public float nearPlane = 0.22f;
        public bool beacon;
        public bool wild;
        public bool small;

        [System.NonSerialized] public float gain = 1f;

        internal Transform body;
        internal Vector3 position;
        internal Vector3 probePosition;
        internal Vector3 probeForward;
        internal float distance;
        internal float score;
        internal float spread = 1f;
        internal float safeRange = 1.1f;
        internal float wallRange = 1000f;
        internal float nearest = 1f;
        internal bool snug;
        internal bool roomed;
        internal float probeTime = -1000f;
        internal float sightTime;
        internal float weighTime;
        internal float worth;
        internal float sight = 1f;
        internal float eyeLight = 1f;
        internal float loan;
        internal float heldIntensity;
        internal bool probed;
        internal bool lit;
        internal bool open;
        internal bool sheltered;
        internal bool seen;
        internal bool fresh;
        internal bool wanted;
        internal bool holding;

        float writtenRange = -1f;
        bool steered;

        public float strength { get; private set; }
        public float range { get; private set; }
        public bool isShadowed => holding;
        public bool isLit => target != null && target.isActiveAndEnabled && strength > 0.01f && range > 0.1f;
        internal float safeShare => Mathf.Clamp01(safeRange / Mathf.Max(0.1f, range));

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => all.Clear();

        public static LampShade Of(Light light, Transform body = null)
        {
            if (light == null) return null;
            if (!light.TryGetComponent(out LampShade shade)) shade = light.gameObject.AddComponent<LampShade>();
            shade.target = light;
            shade.body = body;
            shade.Learn();
            return shade;
        }

        void OnEnable()
        {
            if (target == null) target = GetComponent<Light>();
            Learn();
            all.Add(this);
        }

        void OnDisable()
        {
            all.Remove(this);
            holding = false;
            seen = false;
            if (target != null) target.shadows = LightShadows.None;
        }

        public void Shine(float intensity, float reach)
        {
            if (steered && reach == range && Mathf.Abs(intensity - strength) < smallest) return;
            steered = true;
            strength = intensity;
            range = reach;
            Apply();
        }

        internal void Learn()
        {
            if (steered || target == null) return;
            if (Mathf.Abs(target.range - writtenRange) > 0.001f) range = target.range;
            strength = target.intensity / Mathf.Max(0.05f, gain);
        }

        internal void Bare()
        {
            holding = false;
            spread = 1f;
            gain = 1f;
            if (target != null) target.shadows = LightShadows.None;
            Apply();
        }

        internal void Apply()
        {
            if (target == null) return;
            writtenRange = Mathf.Max(0.05f, range * spread);
            target.range = writtenRange;
            if (steered) target.intensity = strength * gain;
        }
    }
}
