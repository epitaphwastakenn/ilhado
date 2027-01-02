using UnityEngine;

namespace Ilhado
{
    public partial class SupplyDropSystem
    {
        const float planRetry = 12f;

        Vector3 planned;
        bool hasPlan;
        float nextPlan;

        public bool ServerForecast(out Vector3 spot, out float seconds)
        {
            spot = planned;
            seconds = nextDay > 0f && Game.world != null ? Mathf.Max(0f, (nextDay - worldDays) * Game.world.cycleLength) : 0f;
            if (!restored || nextDay <= 0f || isBusy) return false;
            if (hasPlan) return true;
            if (Time.unscaledTime < nextPlan) return false;
            nextPlan = Time.unscaledTime + planRetry;
            hasPlan = SupplySpots.Choose(out planned);
            spot = planned;
            return hasPlan;
        }

        public void ServerPlan(Vector3 spot)
        {
            planned = spot;
            hasPlan = true;
        }

        bool TakePlan(out Vector3 spot)
        {
            spot = planned;
            if (!hasPlan) return false;
            hasPlan = false;
            return SupplySpots.Refuse(planned, true, out spot) == null;
        }
    }
}
