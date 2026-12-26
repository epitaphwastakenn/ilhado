using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class HollowGear : MonoBehaviour
    {
        [Serializable]
        public class Suit
        {
            public Renderer[] plates = new Renderer[0];
            public Renderer edge;
            public Renderer shield;
            public Renderer cracked;
            public Renderer pole;
            public Renderer beacon;
            public Piece[] pieces = new Piece[0];
            public Vector3 board = new Vector3(0.6f, 0.82f, 0.13f);
            public Vector3 boardCenter;
        }

        [Serializable]
        public struct Piece
        {
            public Transform bone;
            public Vector3 center;
            public Vector3 half;
        }

        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static readonly int fadeId = Shader.PropertyToID("_Fade");
        static readonly int glowGainId = Shader.PropertyToID("_GlowGain");
        static MaterialPropertyBlock block;

        public Suit[] suits = new Suit[0];
        public Material fade;
        public Transform skull;
        public Transform arm;
        public BoxCollider board;
        public ParticleSystem flame;
        public TrailRenderer trail;
        public Light lamp;

        public Suit worn { get; private set; }
        public int look { get; private set; }

        Material edgeMaterial;
        Color edgeTone;
        float edgeShown = -1f;
        float fadeShown = -1f;
        ParticleSystem.EmissionModule flameRate;
        float flameBase;
        bool flameKnown;
        float lampPower;

        public void Dress(int chosen)
        {
            look = suits.Length > 0 ? chosen % suits.Length : 0;
            worn = suits.Length > 0 ? suits[look] : null;
            edgeShown = -1f;
            fadeShown = -1f;
            if (worn == null) return;
            if (worn.edge != null)
            {
                edgeMaterial = worn.edge.sharedMaterial;
                edgeTone = edgeMaterial.GetColor(emissionId);
            }
            if (board != null)
            {
                board.size = worn.board;
                board.center = worn.boardCenter;
            }
            if (trail != null)
            {
                trail.emitting = false;
                trail.Clear();
            }
            if (lamp != null)
            {
                if (lampPower <= 0f) lampPower = lamp.intensity;
                lamp.enabled = true;
            }
            if (flame == null) return;
            flameRate = flame.emission;
            if (!flameKnown) flameBase = flameRate.rateOverTimeMultiplier;
            flameKnown = true;
            flameRate.rateOverTimeMultiplier = flameBase;
        }

        public void ShowShield(int state)
        {
            if (worn == null) return;
            if (worn.shield != null) worn.shield.enabled = state == 0;
            if (worn.cracked != null) worn.cracked.enabled = state == 1;
            if (board != null) board.enabled = state < 2;
        }

        public void ShowPole(bool held)
        {
            if (worn == null) return;
            if (worn.pole != null) worn.pole.enabled = held;
            if (worn.beacon != null) worn.beacon.enabled = held;
            if (lamp != null) lamp.enabled = held;
        }

        public void Edge(float power)
        {
            if (worn == null || worn.edge == null || Mathf.Abs(power - edgeShown) < 0.02f) return;
            if (worn.edge.sharedMaterial != edgeMaterial) return;
            edgeShown = power;
            bool lit = power > 0.03f;
            if (worn.edge.enabled != lit) worn.edge.enabled = lit;
            if (!lit) return;
            if (block == null) block = new MaterialPropertyBlock();
            worn.edge.GetPropertyBlock(block);
            block.SetColor(emissionId, edgeTone * power);
            worn.edge.SetPropertyBlock(block);
        }

        public void Trail(bool on)
        {
            if (trail == null || trail.emitting == on) return;
            if (on) trail.Clear();
            trail.emitting = on;
        }

        public void Flame(float power)
        {
            if (flameKnown) flameRate.rateOverTimeMultiplier = flameBase * power;
            if (lamp != null && lamp.enabled) lamp.intensity = lampPower * power * (0.8f + Mathf.PerlinNoise(Time.time * 2.3f, look * 7.1f) * 0.4f);
        }

        public void Quench()
        {
            if (flame != null) flame.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            if (trail != null) trail.emitting = false;
            if (lamp != null) lamp.enabled = false;
        }

        public void Vanish(float amount)
        {
            if (worn == null || Mathf.Abs(amount - fadeShown) < 0.004f) return;
            if (block == null) block = new MaterialPropertyBlock();
            for (int i = 0; i < worn.plates.Length; i++)
            {
                Renderer plate = worn.plates[i];
                if (plate == null || !plate.enabled) continue;
                if (fadeShown < 0f && fade != null) plate.sharedMaterial = fade;
                plate.GetPropertyBlock(block);
                block.SetFloat(fadeId, amount);
                plate.SetPropertyBlock(block);
                if (amount >= 1f) plate.enabled = false;
            }
            fadeShown = amount;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => block = null;
    }
}
