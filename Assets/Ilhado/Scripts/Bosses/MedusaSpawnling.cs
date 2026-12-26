using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class MedusaSpawnling : NetworkBehaviour, IDamageable
    {
        const int threads = 6;
        const float settleSeconds = 1.1f;

        static readonly int squeezeId = Shader.PropertyToID("_Squeeze");
        static readonly int moodId = Shader.PropertyToID("_Mood");
        static readonly int beatId = Shader.PropertyToID("_Beat");
        static readonly int heartId = Shader.PropertyToID("_Heart");
        static readonly int nodesId = Shader.PropertyToID("_Nodes");

        public Transform bulk;
        public Renderer[] jellies = new Renderer[0];
        public Renderer strands;
        public float rimRadius = 0.52f;
        public float speed = 2.7f;
        public float lifetime = 15f;
        public float touchRadius = 1.2f;

        public NetworkVariable<float> health = new NetworkVariable<float>(1f);
        public NetworkVariable<bool> armed = new NetworkVariable<bool>(false);

        MedusaLume boss;
        MaterialPropertyBlock block;
        MaterialPropertyBlock strandBlock;
        MedusaStrands sim;
        Vector3 from;
        Vector3 landing;
        Vector3 velocity;
        float age;
        float phase;
        float flash;
        float sway;
        bool popped;

        public bool isAlive => health.Value > 0f && !popped;
        public Vector3 core => transform.position + Vector3.up * 0.35f;
        public float ageNow => age;

        public void ServerLaunch(MedusaLume owner, Vector3 start, Vector3 end, float toughness, float beat)
        {
            boss = owner;
            from = start;
            landing = end;
            phase = beat;
            health.Value = Mathf.Max(1f, toughness);
            transform.position = start;
        }

        public override void OnNetworkSpawn()
        {
            health.OnValueChanged += OnHealthChanged;
            if (!IsServer) phase = Mathf.Repeat(NetworkObjectId * 0.317f, 1f);
        }

        public override void OnNetworkDespawn()
        {
            health.OnValueChanged -= OnHealthChanged;
            if (!BossFx.canRender || !NetworkManager.IsListening || NetworkManager.ShutdownInProgress) return;
            MedusaLume.ShowPop(core);
        }

        void OnHealthChanged(float previous, float current)
        {
            if (current < previous) flash = 1f;
        }

        public void ApplyDamage(DamageInfo info)
        {
            if (!IsServer || !IsSpawned || !isAlive) return;
            float amount = info.amount;
            if (float.IsNaN(amount) || float.IsInfinity(amount) || amount <= 0f) return;
            health.Value = Mathf.Max(0f, health.Value - amount);
            if (health.Value > 0f) return;
            popped = true;
            if (boss != null) boss.ServerSpawnlingBroken(this, info);
            else NetworkObject.Despawn(true);
        }

        public void ServerPop()
        {
            if (!IsServer || !IsSpawned) return;
            popped = true;
            NetworkObject.Despawn(true);
        }

        void Update()
        {
            if (!IsSpawned) return;
            float dt = Time.deltaTime;
            age += dt;
            phase += dt * 0.62f;
            if (IsServer) Drift(dt);
            if (BossFx.canRender) Animate(dt);
        }

        void Drift(float dt)
        {
            if (popped) return;
            if (boss == null || !boss.isAlive || age > lifetime)
            {
                ServerPop();
                return;
            }
            if (age < settleSeconds)
            {
                float t = MedusaShape.Ease(0f, 1f, age / settleSeconds);
                Vector3 path = Vector3.Lerp(from, landing, t);
                path.y += Mathf.Sin(t * Mathf.PI) * 1.4f;
                transform.position = path;
                velocity = Vector3.zero;
                return;
            }
            if (!armed.Value) armed.Value = true;
            PlayerAgent prey = boss.NearestPrey(transform.position, 60f);
            Vector3 position = transform.position;
            Vector3 wish = Vector3.zero;
            if (prey != null)
            {
                Vector3 chest = prey.transform.position + Vector3.up * 1.05f;
                Vector3 way = chest - core;
                if (way.magnitude < touchRadius)
                {
                    boss.ServerSpawnlingTouch(this, prey);
                    return;
                }
                wish = way.normalized;
            }
            wish += boss.Spread(this) * 0.9f;
            float pace = speed * MedusaShape.Thrust(phase);
            velocity = Vector3.Lerp(velocity, Vector3.ClampMagnitude(wish, 1f) * pace, 1f - Mathf.Exp(-3.2f * dt));
            Vector3 next = position + velocity * dt;
            float floor = boss.GroundHeight(next);
            next.y = Mathf.Clamp(next.y, floor + 0.75f, floor + 6f);
            if (Physics.Linecast(core, next + Vector3.up * 0.35f, DamageSystem.coverMask, QueryTriggerInteraction.Ignore)) next = position + Vector3.up * (1.6f * dt);
            transform.position = next;
        }

        void Animate(float dt)
        {
            flash = Mathf.MoveTowards(flash, 0f, dt * 5f);
            if (block == null)
            {
                block = new MaterialPropertyBlock();
                strandBlock = new MaterialPropertyBlock();
                sim = new MedusaStrands(threads) { weight = 2.2f, drag = 3.2f, drift = 1.1f };
                for (int i = 0; i < threads; i++) sim.lengths[i] = i % 2 == 0 ? 1.25f : 0.9f;
            }
            float c = MedusaShape.Contraction(phase);
            var squeeze = new Vector4(c, MedusaShape.Contraction(phase - 0.03f), MedusaShape.Contraction(phase - 0.06f), MedusaShape.Contraction(phase - 0.09f));
            sway = Mathf.Sin(age * 1.3f + phase) * 9f;
            float grown = Mathf.Clamp01(age / 0.6f);
            bulk.localScale = Vector3.one * (grown * (2f - grown) * (1f + flash * 0.14f));
            bulk.localRotation = Quaternion.Euler(sway, age * 26f, sway * 0.6f);
            bulk.localPosition = Vector3.up * (0.12f * c);
            float urge = armed.Value ? 1.15f + 0.35f * Mathf.Sin(age * 5.5f) : 0.7f;
            var mood = new Vector4(urge, 0.55f, 1f, flash);
            block.SetVector(squeezeId, squeeze);
            block.SetVector(moodId, mood);
            block.SetVector(beatId, new Vector4(Mathf.Repeat(phase, 1f) * 1.6f, 0.8f, 0f, 0f));
            Vector3 center = core;
            block.SetVector(heartId, new Vector4(center.x, center.y, center.z, 0.7f));
            for (int i = 0; i < jellies.Length; i++) jellies[i].SetPropertyBlock(block);
            for (int i = 0; i < threads; i++)
            {
                float angle = i * Mathf.PI * 2f / threads;
                var out01 = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                sim.outward[i] = bulk.TransformDirection(out01);
                sim.roots[i] = bulk.TransformPoint(out01 * (rimRadius * (1f - 0.3f * squeeze.w)));
            }
            sim.jet = Mathf.Max(0f, c) * 3f;
            sim.Step(dt, transform.position);
            sim.Pack(transform.worldToLocalMatrix, grown);
            strandBlock.SetVector(moodId, mood);
            strandBlock.SetVectorArray(nodesId, sim.packed);
            strands.SetPropertyBlock(strandBlock);
        }
    }
}
