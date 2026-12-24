using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        const float wardMargin = 5f;
        const float wardLead = 0.3f;

        bool nearWard;

        void FeelWard(Vector3 position) => nearWard = !isChampion && Deadzone.Sealed(position, wardMargin);

        bool IsWarded(Vector3 point) => !isChampion && Deadzone.Sealed(point, 0f);

        bool IsBarred(Vector3 position, Vector3 step)
        {
            if (!nearWard || step.sqrMagnitude < 0.0000001f) return false;
            return !Deadzone.Sealed(position, 0f) && Deadzone.Sealed(position + step + step.normalized * wardLead, 0f);
        }

        void Withdraw()
        {
            if (returning || leashRange <= 0f) return;
            LoseTarget();
            returning = true;
        }
    }
}
