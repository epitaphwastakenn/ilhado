using UnityEngine;

namespace Ilhado
{
    public partial class StructurePiece
    {
        public bool ServerBatter(float share, float floor)
        {
            if (!IsServer || !isAlive) return false;
            float least = fullHealth * floor;
            if (health.Value <= least) return false;
            lastDamageTime = Time.time;
            health.Value = Mathf.Max(least, health.Value - fullHealth * share);
            return true;
        }
    }
}
