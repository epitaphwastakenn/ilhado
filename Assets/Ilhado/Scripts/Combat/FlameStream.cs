using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(120)]
    public class FlameStream : MonoBehaviour
    {
        public ParticleSystem[] flow = new ParticleSystem[0];
        public Light mouthLamp;
        public float mouthLight = 3.4f;
        public Light bodyLamp;
        public float bodyLight = 5f;
        public float bodyReach = 4.6f;

        WeaponController owner;
        float strength;
        bool flowing;
        float flicker = 1f;

        public void Bind(WeaponController controller)
        {
            owner = controller;
            for (int i = 0; i < flow.Length; i++) flow[i].Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            mouthLamp.enabled = false;
            bodyLamp.enabled = false;
            flowing = false;
        }

        void LateUpdate()
        {
            if (owner == null) return;
            float dt = Time.deltaTime;
            bool live = owner.isStreaming;
            strength = Mathf.MoveTowards(strength, live ? 1f : 0f, dt * (live ? 7f : 3.4f));
            if (live || strength > 0f) owner.AimStream(transform);
            if (live != flowing) Flow(live);
            bool lit = strength > 0.01f;
            mouthLamp.enabled = lit;
            bodyLamp.enabled = lit;
            if (!lit) return;
            flicker = Mathf.Lerp(flicker, Random.Range(0.74f, 1.2f), 1f - Mathf.Exp(-22f * dt));
            mouthLamp.intensity = mouthLight * strength * flicker;
            bodyLamp.intensity = bodyLight * strength * flicker;
            float reach = Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, bodyReach + 0.8f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? Mathf.Max(0.3f, hit.distance - 0.8f) : bodyReach;
            bodyLamp.transform.position = transform.position + transform.forward * reach + Vector3.up * 0.3f;
            if (live) FxLights.Submit(bodyLamp.transform.position, 9f, bodyLamp.color, 1.6f * strength * flicker);
        }

        void Flow(bool on)
        {
            flowing = on;
            for (int i = 0; i < flow.Length; i++)
            {
                if (on) flow[i].Play(false);
                else flow[i].Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }
}
