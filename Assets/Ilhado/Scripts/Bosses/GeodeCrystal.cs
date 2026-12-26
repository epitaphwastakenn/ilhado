using System;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public struct GeodeCrystalState : INetworkSerializeByMemcpy, IEquatable<GeodeCrystalState>
    {
        public double born;
        public Vector3 position;
        public float yaw;
        public ushort id;
        public byte kind;
        public byte health;
        public byte alarm;

        public bool Equals(GeodeCrystalState other) => id == other.id && kind == other.kind && health == other.health && alarm == other.alarm && position == other.position && yaw == other.yaw && born == other.born;

        public override bool Equals(object obj) => obj is GeodeCrystalState other && Equals(other);

        public override int GetHashCode() => id << 8 ^ health ^ kind << 24 ^ alarm << 16;
    }

    public class GeodeCrystal : MonoBehaviour, IDamageable, IPoolable
    {
        static readonly int glowId = Shader.PropertyToID("_Glow");
        static readonly int heartId = Shader.PropertyToID("_Heart");
        static MaterialPropertyBlock block;

        public Transform body;
        public Renderer[] renderers = new Renderer[0];
        public Collider[] blockers = new Collider[0];
        public Light lamp;
        public float growTime = 0.4f;
        public float halfWidth = 1.7f;
        public float restGlow = 0.8f;
        public float lampPower = 3f;
        public float depth = 0.6f;

        [NonSerialized] public DragaoGeodo owner;
        [NonSerialized] public ushort id;
        [NonSerialized] public byte kind;

        float shownGlow = -1f;
        float flash;
        float shake;
        float alarmAge;
        byte lastHealth;
        bool solid;

        public bool isAlive => owner != null && gameObject.activeSelf;

        public void ApplyDamage(DamageInfo info)
        {
            if (owner != null) owner.ServerHurtCrystal(id, info);
        }

        public void OnSpawned()
        {
            flash = 0f;
            shake = 0f;
            alarmAge = 0f;
            shownGlow = -1f;
            lastHealth = 255;
            SetSolid(false);
        }

        public void OnDespawned()
        {
            owner = null;
            SetSolid(false);
        }

        void SetSolid(bool value)
        {
            solid = value;
            for (int i = 0; i < blockers.Length; i++) blockers[i].enabled = value;
        }

        public void Show(in GeodeCrystalState state, double now, float pulse)
        {
            float age = Mathf.Max(0f, (float)(now - state.born));
            float t = Mathf.Clamp01(age / growTime);
            float grown = 1f - Mathf.Pow(1f - t, 3f);
            float spring = t < 1f ? Mathf.Sin(t * Mathf.PI) * 0.16f : 0f;
            if (state.health < lastHealth)
            {
                flash = 1f;
                shake = 1f;
                lastHealth = state.health;
                TundraBossKit.Sound(SfxId.DragonCrystal, transform.position + Vector3.up, 0.35f, Random.Range(1.3f, 1.7f));
            }
            float dt = Time.deltaTime;
            flash = Mathf.MoveTowards(flash, 0f, dt * 5f);
            shake = Mathf.MoveTowards(shake, 0f, dt * 3f);
            float alarm = 0f;
            if (state.alarm > 0)
            {
                alarmAge += dt;
                alarm = Mathf.Clamp01(alarmAge / 1.4f);
                shake = Mathf.Max(shake, alarm * 0.6f);
            }
            if (body != null)
            {
                float wide = grown * (1f + alarm * 0.12f + flash * 0.05f);
                body.localScale = new Vector3(wide, Mathf.Max(0.02f, grown + spring), wide);
                body.localPosition = new Vector3(Mathf.Sin(Time.time * 53f + id) * shake * 0.06f, -depth * (1f - grown), Mathf.Cos(Time.time * 47f + id) * shake * 0.06f);
            }
            float glow = restGlow * (0.85f + 0.3f * pulse) + (1f - t) * 3.5f + flash * 2.2f + alarm * alarm * 6f + alarm * Mathf.Abs(Mathf.Sin(alarmAge * (7f + alarm * 16f))) * 1.6f;
            if (Mathf.Abs(glow - shownGlow) > 0.025f && BossFx.canRender)
            {
                shownGlow = glow;
                if (block == null) block = new MaterialPropertyBlock();
                block.SetFloat(glowId, glow);
                block.SetFloat(heartId, glow);
                for (int i = 0; i < renderers.Length; i++) renderers[i].SetPropertyBlock(block);
                if (lamp != null) lamp.intensity = lampPower * glow;
            }
            if (!solid && age > growTime * 0.6f && !Crowded()) SetSolid(true);
        }

        bool Crowded()
        {
            float reach = halfWidth + 0.75f;
            Vector3 here = transform.position;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.isAlive) continue;
                Vector3 feet = player.transform.position;
                if (feet.y > here.y + 6f && kind != DragaoGeodo.spireKind) continue;
                if (BossBase.PlanarDistance(feet, here) < reach) return true;
            }
            return false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => block = null;
    }
}
