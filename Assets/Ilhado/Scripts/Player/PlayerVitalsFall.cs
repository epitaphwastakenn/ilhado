using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerVitals
    {
        public const float fallSafeHeight = 4.5f;
        public const float fallMaxHeight = 12f;
        public const float fallMaxDamage = 25f;
        public const float fallLethalHeight = 30f;
        public const float waterSafeHeight = 20f;
        public const float waterWorstHeight = 48f;
        public const float waterWorstDamage = 70f;

        float lastFallReport = -100f;

        public static float FallDamage(float height, float vitality = 100f)
        {
            if (float.IsNaN(height) || height <= fallSafeHeight) return 0f;
            if (height <= fallMaxHeight)
            {
                float t = (height - fallSafeHeight) / (fallMaxHeight - fallSafeHeight);
                return fallMaxDamage * t * (0.6f + 0.4f * t);
            }
            float deep = (height - fallMaxHeight) / (fallLethalHeight - fallMaxHeight);
            if (deep >= 1f) return vitality * 2f;
            return Mathf.Lerp(fallMaxDamage, Mathf.Max(fallMaxDamage, vitality), deep * (0.75f + 0.25f * deep));
        }

        public static float WaterDamage(float height)
        {
            if (float.IsNaN(height) || height <= waterSafeHeight) return 0f;
            return waterWorstDamage * Mathf.Pow(Mathf.InverseLerp(waterSafeHeight, waterWorstHeight, height), 1.3f);
        }

        public static float LandingDamage(float height, float wet, float vitality) => Mathf.Max(FallDamage(height * (1f - wet), vitality), WaterDamage(height) * wet);

        [Rpc(SendTo.Server)]
        public void ReportFallRpc(float height, float wet, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || !alive.Value) return;
            if (float.IsNaN(height) || float.IsInfinity(height) || float.IsNaN(wet)) return;
            if (Time.time - lastFallReport < 0.25f) return;
            lastFallReport = Time.time;
            if (agent != null && agent.stats != null && agent.stats.Has(StatId.NoFallDamage)) return;
            wet = Mathf.Clamp01(wet);
            float damage = LandingDamage(height, wet, ComputeMaxHealth() + temporaryHealth.Value);
            if (damage < 0.5f || godMode) return;
            ApplyDamage(new DamageInfo(damage, transform.position, Vector3.down, DamageSource.Fall));
            if (height * (1f - wet) >= fallMaxHeight - 0.01f) ServerBreakLeg(brokenLegSeconds);
        }
    }
}
