using System;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public struct DriftLayer
    {
        public ParticleSystem system;
        public float share;
        public float limit;
        public Vector2 rise;
    }

    [DefaultExecutionOrder(420)]
    [DisallowMultipleComponent]
    public sealed class EffectDrift : MonoBehaviour
    {
        const float stir = 0.02f;
        const float quickness = 11f;

        public Transform air;
        public DriftLayer[] layers = new DriftLayer[0];

        Vector3 last;
        Vector3 wind;
        Vector3 blown;
        bool tracked;

        void OnEnable()
        {
            tracked = false;
            Level();
        }

        void Level()
        {
            if (air != null) air.rotation = Quaternion.identity;
        }

        void LateUpdate()
        {
            Level();
            Vector3 position = transform.position;
            Vector3 moved = position - last;
            last = position;
            float dt = Time.deltaTime;
            if (!tracked || dt <= 0f)
            {
                tracked = true;
                return;
            }
            wind = Vector3.Lerp(wind, Vector3.ClampMagnitude(moved / -dt, 30f), 1f - Mathf.Exp(-quickness * dt));
            if (wind.sqrMagnitude < stir) wind = Vector3.zero;
            if (wind == blown || wind != Vector3.zero && (wind - blown).sqrMagnitude < stir) return;
            blown = wind;
            float scale = Mathf.Max(0.01f, transform.lossyScale.y);
            for (int i = 0; i < layers.Length; i++) Blow(in layers[i], scale);
        }

        void Blow(in DriftLayer layer, float scale)
        {
            if (layer.share <= 0f) return;
            Vector3 slip = Vector3.ClampMagnitude(wind * layer.share, layer.limit) / scale;
            ParticleSystem.VelocityOverLifetimeModule velocity = layer.system.velocityOverLifetime;
            velocity.x = new ParticleSystem.MinMaxCurve(slip.x, slip.x);
            velocity.y = new ParticleSystem.MinMaxCurve(layer.rise.x + slip.y, layer.rise.y + slip.y);
            velocity.z = new ParticleSystem.MinMaxCurve(slip.z, slip.z);
        }
    }
}
