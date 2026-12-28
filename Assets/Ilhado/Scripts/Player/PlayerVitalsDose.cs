using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerVitals
    {
        public const float doseSeconds = 6f;
        const float doseDelay = 5f;
        const float doseStep = 0.02f;
        const float doseBite = 4f;

        public NetworkVariable<float> dose = new NetworkVariable<float>(0f);

        float doseLevel;
        float doseDebt;
        float doseAge;

        public float dose01 => dose.Value;
        public bool isIrradiated => dose.Value >= 0.999f;

        void TickDose(float dt)
        {
            bool inside = Deadzone.Irradiates(transform.position);
            float exposure = inside ? Deadzone.Exposure01(transform.position) : 0f;
            bool masked = inside && Deadzone.Wearing(agent);
            if (masked) agent.inventory.ServerWearMask(dt);
            if (inside && !masked) doseLevel += dt / (doseSeconds / Mathf.Lerp(0.55f, 1.25f, exposure) + doseDelay);
            else doseLevel -= dt / (inside ? 8f : 14f);
            doseLevel = Mathf.Clamp01(doseLevel);
            if (Mathf.Abs(dose.Value - doseLevel) >= doseStep || doseLevel <= 0f && dose.Value > 0f || doseLevel >= 1f && dose.Value < 1f) dose.Value = doseLevel;
            if (!inside || masked || doseLevel < 1f)
            {
                doseDebt = 0f;
                doseAge = 0f;
                return;
            }
            doseAge += dt;
            doseDebt += ComputeMaxHealth() * Mathf.Lerp(0.105f, 0.45f, doseAge / 12f) * Mathf.Lerp(0.8f, 1f, exposure) * dt;
            if (doseDebt < doseBite) return;
            float amount = Mathf.Floor(doseDebt);
            doseDebt -= amount;
            ApplyDamage(new DamageInfo(amount, transform.position + Vector3.up, Vector3.zero, DamageSource.Radiation));
        }

        void ClearDose()
        {
            doseLevel = 0f;
            doseDebt = 0f;
            doseAge = 0f;
            dose.Value = 0f;
        }
    }
}
