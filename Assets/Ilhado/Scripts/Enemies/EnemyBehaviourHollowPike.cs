using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourHollowPike : EnemyBehaviourHollow
    {
        public float shaftHeight = 1.05f;

        public override HollowRank rank => HollowRank.Spear;

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (phase.Value == opened || phase.Value == dazed) return amount * 1.25f;
            if (!striking) return amount;
            HollowBlow blow = blows[phase.Value - firstBlow];
            return blow.quake && phaseClock / BlowTime(phase.Value - firstBlow) > blow.hit.y ? amount * 1.35f : amount;
        }
    }
}
