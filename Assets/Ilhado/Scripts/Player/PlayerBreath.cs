using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(PlayerAgent))]
    public class PlayerBreath : NetworkBehaviour
    {
        const float syncStep = 0.02f;

        public float holdSeconds = 40f;
        public float recoverSeconds = 3.5f;
        public float drownInterval = 1f;
        public float drownDamage = 8f;
        public float mouthDrop = 0.06f;

        public NetworkVariable<float> breath = new NetworkVariable<float>(1f);

        PlayerAgent agent;
        float air = 1f;
        float shown = 1f;
        float drownClock;
        bool warned;
        bool hinted;

        public float breath01 => shown;
        public float serverAir => air;
        public bool isSubmerged => agent != null && agent.isAlive && agent.motor != null && agent.motor.isSwimming && agent.motor.eyeDepth > mouthDrop;

        void Awake()
        {
            agent = GetComponent<PlayerAgent>();
        }

        public override void OnNetworkSpawn()
        {
            if (IsServer) breath.Value = 1f;
            air = 1f;
            shown = breath.Value;
        }

        void Update()
        {
            if (!IsSpawned) return;
            float dt = Time.deltaTime;
            if (IsServer) ServerTick(dt);
            Predict(dt);
            if (IsOwner) Warn();
        }

        void ServerTick(float dt)
        {
            bool under = isSubmerged;
            if (!agent.isAlive) air = 1f;
            else air = Mathf.Clamp01(air + (under ? -dt / Mathf.Max(1f, holdSeconds) : dt / Mathf.Max(0.1f, recoverSeconds)));
            if (Mathf.Abs(breath.Value - air) >= syncStep || air <= 0f && breath.Value > 0f || air >= 1f && breath.Value < 1f) breath.Value = air;
            if (!under || air > 0f)
            {
                drownClock = 0f;
                return;
            }
            drownClock += dt;
            if (drownClock < drownInterval) return;
            drownClock -= drownInterval;
            agent.vitals.ApplyDamage(new DamageInfo(drownDamage, agent.eyePosition, Vector3.zero, DamageSource.Drown));
        }

        void Predict(float dt)
        {
            float rate = isSubmerged ? 1f / Mathf.Max(1f, holdSeconds) : 1f / Mathf.Max(0.1f, recoverSeconds);
            shown = Mathf.MoveTowards(shown, breath.Value, dt * Mathf.Max(rate, Mathf.Abs(breath.Value - shown) * 4f));
        }

        void Warn()
        {
            if (!hinted && agent.isAlive && agent.motor.isSwimming && WaterRules.Deep(transform.position, 2.4f))
            {
                hinted = true;
                GameEvents.Notify("Segure " + GameInput.CrouchLabel() + " para mergulhar e " + GameInput.KeyLabel(GameButton.Jump) + " para subir", UiTheme.info);
            }
            if (shown > 0.4f) warned = false;
            if (warned || shown > 0.25f || !isSubmerged) return;
            warned = true;
            GameEvents.Notify("Você está ficando sem ar. Suba!", UiTheme.bad);
        }
    }
}
