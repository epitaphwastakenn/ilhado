using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerVitals
    {
        public float maxTemporaryHealth = 60f;
        public float temporaryHealthSeconds = 60f;

        const float restoredHealthPerSecond = 40f / 60f;

        public NetworkVariable<float> temporaryHealth = new NetworkVariable<float>(0f);
        public NetworkVariable<double> numbUntil = new NetworkVariable<double>(0.0);

        public float effectiveHealth => health.Value + temporaryHealth.Value + hollowGuard.Value;
        public float numbRemaining => IsSpawned && NetworkManager != null ? Mathf.Max(0f, (float)(numbUntil.Value - NetworkManager.ServerTime.Time)) : 0f;
        public bool isNumb => numbUntil.Value > 0.0 && alive.Value && numbRemaining > 0f;

        float reliefFade;
        float reliefDebt;

        public void ServerRelieve(float extraHealth, float seconds)
        {
            if (!IsServer || !alive.Value) return;
            if (extraHealth > 0f && !float.IsNaN(extraHealth))
            {
                temporaryHealth.Value = Mathf.Min(Mathf.Max(maxTemporaryHealth, temporaryHealth.Value), temporaryHealth.Value + extraHealth);
                reliefFade = temporaryHealth.Value / Mathf.Max(1f, temporaryHealthSeconds);
                reliefDebt = 0f;
            }
            if (seconds <= 0f || float.IsNaN(seconds)) return;
            double until = NetworkManager.ServerTime.Time + seconds;
            if (until > numbUntil.Value) numbUntil.Value = until;
        }

        public void ServerRestoreRelief(float extraHealth, float seconds)
        {
            ServerRelieve(extraHealth, seconds);
            reliefFade = Mathf.Max(reliefFade, restoredHealthPerSecond);
        }

        float AbsorbDamage(float amount)
        {
            float absorbed = Mathf.Min(temporaryHealth.Value, amount);
            if (absorbed <= 0f) return amount;
            temporaryHealth.Value -= absorbed;
            return amount - absorbed;
        }

        void FadeRelief(float dt)
        {
            if (temporaryHealth.Value <= 0f) return;
            reliefDebt += reliefFade * dt;
            if (reliefDebt < 0.5f && reliefDebt < temporaryHealth.Value) return;
            temporaryHealth.Value = Mathf.Max(0f, temporaryHealth.Value - reliefDebt);
            reliefDebt = 0f;
        }

        void ClearRelief()
        {
            temporaryHealth.Value = 0f;
            numbUntil.Value = 0.0;
            reliefFade = 0f;
            reliefDebt = 0f;
        }
    }
}
