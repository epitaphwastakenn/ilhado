using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerVitals
    {
        public const float hollowDelay = 10f;

        public NetworkVariable<float> hollowGuard = new NetworkVariable<float>(0f);
        public NetworkVariable<double> hollowReturn = new NetworkVariable<double>(0.0);

        float hollowHurt = -100f;
        float hollowWorn;

        public float hollowMax => alive.Value && agent != null && agent.stats != null ? agent.stats.Get(StatId.HollowGuard) : 0f;
        public float hollowWait => IsSpawned && NetworkManager != null ? Mathf.Clamp((float)(hollowReturn.Value - NetworkManager.ServerTime.Time), 0f, hollowDelay) : 0f;

        static bool HollowStops(DamageSource source)
        {
            switch (source)
            {
                case DamageSource.Hunger:
                case DamageSource.Thirst:
                case DamageSource.Drown:
                case DamageSource.Radiation:
                case DamageSource.Debug: return false;
                default: return true;
            }
        }

        float AbsorbHollow(DamageInfo info, float amount)
        {
            if (!HollowStops(info.source)) return amount;
            hollowHurt = Time.time;
            float max = hollowMax;
            if (max <= 0f) return amount;
            hollowReturn.Value = NetworkManager.ServerTime.Time + hollowDelay;
            float held = hollowGuard.Value;
            if (held <= 0f) return amount;
            float taken = Mathf.Min(held, amount);
            hollowGuard.Value = held - taken;
            bool broke = hollowGuard.Value <= 0.01f;
            if (broke) hollowGuard.Value = 0f;
            Vector3 point = info.point;
            if ((point - transform.position).sqrMagnitude > 9f || point == Vector3.zero) point = transform.position + Vector3.up * 1.2f - info.direction * 0.4f;
            HollowRpc(point, info.direction, broke ? HollowGuardEvent.Broken : HollowGuardEvent.Held);
            return amount - taken;
        }

        void TickHollow()
        {
            float max = hollowMax;
            if (max <= 0f)
            {
                hollowWorn = 0f;
                if (hollowGuard.Value != 0f) hollowGuard.Value = 0f;
                return;
            }
            if (hollowWorn <= 0f)
            {
                hollowWorn = max;
                hollowHurt = Mathf.Max(hollowHurt, Time.time - hollowDelay + 1.5f);
                hollowReturn.Value = NetworkManager.ServerTime.Time + hollowDelay - (Time.time - hollowHurt);
            }
            if (hollowGuard.Value > max) hollowGuard.Value = max;
            if (hollowGuard.Value >= max || Time.time - hollowHurt < hollowDelay) return;
            hollowGuard.Value = max;
            HollowRpc(transform.position + Vector3.up * 1.2f, Vector3.zero, HollowGuardEvent.Ready);
        }

        void ClearHollow()
        {
            if (hollowGuard.Value != 0f) hollowGuard.Value = 0f;
            hollowWorn = 0f;
            hollowHurt = Time.time;
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void HollowRpc(Vector3 point, Vector3 direction, HollowGuardEvent what)
        {
            if (agent == null) return;
            if (IsOwner) GameEvents.RaiseGuardStruck(direction, what);
            HollowGuardView.Show(agent, point, what);
        }
    }
}
