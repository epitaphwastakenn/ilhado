using System;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class SwellPart
    {
        public Transform shape;
        public Renderer skin;
        public float lag;
        public float seconds = 0.5f;
        public Vector3 from = Vector3.one * 0.2f;
        public Vector3 to = Vector3.one;
        public float ease = 3f;
        public float turn;
        public Vector3 drift;
        public Color color = Color.white;
        public float fade = 1.5f;
        public float attack;
        public bool peaks;
        public bool distorts;
        public bool grows = true;
    }

    public class BladeSwell : MonoBehaviour, IPoolable
    {
        static readonly int colorId = Shader.PropertyToID("_BaseColor");
        static readonly int strengthId = Shader.PropertyToID("_Strength");

        public SwellPart[] parts = new SwellPart[0];
        public ParticleSystem[] systems = new ParticleSystem[0];
        public Light lamp;
        public float lampPower = 3f;
        public float lampSeconds = 0.4f;
        public float lifetime = 1.4f;

        MaterialPropertyBlock block;
        float age;
        float size = 1f;
        float force = 1f;

        public void OnSpawned()
        {
            age = 0f;
            size = 1f;
            force = 1f;
            foreach (SwellPart part in parts) part.skin.enabled = false;
            if (lamp != null) lamp.enabled = false;
        }

        public void OnDespawned()
        {
            foreach (ParticleSystem system in systems) system.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Play(float scale, float strength)
        {
            size = scale;
            force = strength;
            age = 0f;
            foreach (ParticleSystem system in systems)
            {
                system.Clear(false);
                system.Play(false);
            }
            Shape();
        }

        public void Retint(int index, Color color)
        {
            if (index >= 0 && index < parts.Length) parts[index].color = color;
        }

        void Update()
        {
            age += Time.deltaTime;
            if (age >= lifetime)
            {
                Pools.Despawn(gameObject);
                return;
            }
            Shape();
        }

        void Shape()
        {
            if (block == null) block = new MaterialPropertyBlock();
            foreach (SwellPart part in parts)
            {
                float k = (age - part.lag) / part.seconds;
                bool shown = k >= 0f && k < 1f;
                if (part.skin.enabled != shown) part.skin.enabled = shown;
                if (!shown) continue;
                float reach = 1f - Mathf.Pow(1f - k, part.ease);
                Vector3 scale = Vector3.LerpUnclamped(part.from, part.to, reach);
                part.shape.localScale = part.grows ? scale * size : scale;
                if (part.turn != 0f) part.shape.localRotation = Quaternion.Euler(0f, part.turn * k, 0f);
                if (part.drift != Vector3.zero) part.shape.localPosition = part.drift * (part.grows ? k * size : k);
                float alpha = part.peaks ? Mathf.Sin(Mathf.PI * Mathf.Pow(k, 0.7f)) : Mathf.Pow(1f - k, part.fade);
                if (part.attack > 0f) alpha *= Mathf.Clamp01(k / part.attack);
                if (part.distorts) block.SetFloat(strengthId, part.color.a * alpha * force);
                else
                {
                    Color color = part.color;
                    color.a *= alpha * force;
                    block.SetColor(colorId, color);
                }
                part.skin.SetPropertyBlock(block);
                block.Clear();
            }
            if (lamp == null) return;
            float glow = Mathf.Clamp01(1f - age / lampSeconds);
            lamp.enabled = glow > 0.01f;
            lamp.intensity = lampPower * glow * glow * force;
        }
    }
}
