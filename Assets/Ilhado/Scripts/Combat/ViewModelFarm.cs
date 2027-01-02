using UnityEngine;

namespace Ilhado
{
    public partial class ViewModel
    {
        const float hoeSeconds = 0.4f;
        const float sowSeconds = 0.26f;
        const float pourSeconds = 0.5f;

        float canTilt;

        void PoseFarm(float dt, ref Vector3 targetPosition, ref Vector3 targetRotation)
        {
            ItemDefinition item = weapon != null ? weapon.heldItem : null;
            bool pouring = FarmRules.IsCan(item) && FarmHand.workAge < pourSeconds && (FarmHand.lastWork == FarmFx.Water || FarmHand.lastWork == FarmFx.Fill);
            canTilt = Mathf.MoveTowards(canTilt, pouring ? 1f : 0f, dt * 5f);
            if (item == null) return;
            if (canTilt > 0f && FarmRules.IsCan(item))
            {
                float pour = Smooth(canTilt);
                bool fill = FarmHand.lastWork == FarmFx.Fill;
                targetRotation += (fill ? new Vector3(30f, 0f, 0f) : new Vector3(34f, -6f, 8f)) * pour;
                targetPosition += (fill ? new Vector3(0f, -0.14f, 0.08f) : new Vector3(-0.05f, 0.05f, 0.06f)) * pour;
                targetPosition.x += Mathf.Sin(Time.time * 9f) * 0.01f * pour;
                return;
            }
            if (FarmRules.IsHoe(item) && FarmHand.lastWork == FarmFx.Till)
            {
                float chop = FarmHand.workAge / hoeSeconds;
                if (chop >= 1f) return;
                targetRotation += Keyframes(chop, 0.32f, 0.58f, new Vector3(-42f, 8f, 6f), new Vector3(44f, -6f, -4f));
                targetPosition += Keyframes(chop, 0.32f, 0.58f, new Vector3(0.01f, 0.1f, -0.06f), new Vector3(-0.03f, -0.12f, 0.12f));
                return;
            }
            float sow = FarmHand.workAge / sowSeconds;
            if (sow >= 1f) return;
            float dip = Mathf.Sin(sow * Mathf.PI);
            targetPosition += new Vector3(-0.03f, -0.09f, 0.08f) * dip;
            targetRotation += new Vector3(22f, -6f, 0f) * dip;
        }
    }
}
