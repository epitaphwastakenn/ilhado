using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class GolemCrystal : NetworkBehaviour, IDamageable
    {
        public Transform visual;
        public Transform tether;
        public Transform tetherOrigin;
        public Renderer[] glowRenderers = new Renderer[0];
        public float tetherWidth = 0.7f;
        public float spinSpeed = 18f;

        public NetworkVariable<float> health = new NetworkVariable<float>(1f);
        public NetworkVariable<float> healthMax = new NetworkVariable<float>(1f);
        public NetworkVariable<ulong> ownerId = new NetworkVariable<ulong>(ulong.MaxValue);

        GolemGelo golem;
        float flash;
        float glowLevel = -1f;
        MaterialPropertyBlock block;

        public bool isAlive => health.Value > 0f;
        public float health01 => healthMax.Value > 0f ? Mathf.Clamp01(health.Value / healthMax.Value) : 0f;

        public void ServerSetup(GolemGelo boss, float maxHealth)
        {
            if (!IsServer || !IsSpawned) return;
            golem = boss;
            float value = Mathf.Max(1f, maxHealth);
            healthMax.Value = value;
            health.Value = value;
            ownerId.Value = boss != null ? boss.NetworkObjectId : ulong.MaxValue;
        }

        public override void OnNetworkSpawn()
        {
            health.OnValueChanged += OnHealthChanged;
            if (tether != null) tether.gameObject.SetActive(false);
        }

        public override void OnNetworkDespawn()
        {
            health.OnValueChanged -= OnHealthChanged;
        }

        public void ApplyDamage(DamageInfo info)
        {
            if (!IsServer || !IsSpawned || !isAlive) return;
            float amount = info.amount;
            if (float.IsNaN(amount) || float.IsInfinity(amount) || amount <= 0f) return;
            if (info.source == DamageSource.Debug) amount = Mathf.Max(amount, health.Value);
            float remaining = health.Value - amount;
            health.Value = Mathf.Max(0f, remaining);
            if (remaining > 0f) return;
            if (golem != null) golem.ServerCrystalBroken(this);
            if (IsSpawned) NetworkObject.Despawn(true);
        }

        void OnHealthChanged(float previous, float current)
        {
            if (current >= previous) return;
            flash = 1f;
            Sfx.PlayAt(SfxId.IceCrack, transform.position + Vector3.up * 2f, 0.55f, Random.Range(1.2f, 1.6f));
        }

        void Update()
        {
            if (!IsSpawned) return;
            float dt = Time.deltaTime;
            flash = Mathf.MoveTowards(flash, 0f, dt * 5f);
            if (visual != null)
            {
                float size = Mathf.Lerp(0.72f, 1f, health01) * (1f + flash * 0.12f);
                visual.localScale = Vector3.one * size;
                visual.localRotation = Quaternion.Euler(0f, Time.time * spinSpeed, Mathf.Sin(Time.time * 1.3f) * 2f + flash * 6f);
            }
            UpdateGlow();
            UpdateTether();
        }

        void UpdateGlow()
        {
            if (glowRenderers == null || glowRenderers.Length == 0) return;
            float level = 1.6f + Mathf.Sin(Time.time * 4f) * 0.4f + flash * 3f;
            if (Mathf.Abs(level - glowLevel) < 0.03f) return;
            glowLevel = level;
            if (block == null) block = new MaterialPropertyBlock();
            TundraBossKit.Glow(glowRenderers, block, new Color(level, level, level, 1f));
        }

        void UpdateTether()
        {
            if (tether == null) return;
            GolemGelo boss = ResolveGolem();
            bool linked = boss != null && boss.isAlive && boss.invulnerable.Value;
            if (tether.gameObject.activeSelf != linked) tether.gameObject.SetActive(linked);
            if (!linked) return;
            Vector3 from = tetherOrigin != null ? tetherOrigin.position : transform.position + Vector3.up * 3f;
            Vector3 to = boss.coreWorld;
            Vector3 delta = to - from;
            float length = delta.magnitude;
            if (length < 0.1f) return;
            float width = tetherWidth * (0.75f + 0.25f * Mathf.Sin(Time.time * 9f + transform.position.x)) * (1f + flash);
            tether.SetPositionAndRotation(from, Quaternion.LookRotation(delta / length));
            tether.localScale = new Vector3(width, width, length);
        }

        GolemGelo ResolveGolem()
        {
            if (golem != null) return golem;
            NetworkManager network = NetworkManager;
            if (network == null || network.SpawnManager == null || ownerId.Value == ulong.MaxValue) return null;
            if (!network.SpawnManager.SpawnedObjects.TryGetValue(ownerId.Value, out NetworkObject networkObject) || networkObject == null) return null;
            golem = networkObject.GetComponent<GolemGelo>();
            return golem;
        }
    }
}
