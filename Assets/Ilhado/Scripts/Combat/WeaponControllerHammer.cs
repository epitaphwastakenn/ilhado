using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        public float blowLength => Mathf.Min(0.6f, swingDuration * 0.9f);
        public float blowContact => MeleeSwing.Contact(swingDuration);

        public bool StartBlow()
        {
            float time = Time.time;
            if (!IsOwner || heldWeapon == null || knuckled || activeMelee != heldWeapon || swingPending || time < drawUntil || time < nextMeleeTime) return false;
            punchSide = -1;
            meleeStep = (byte)(time - swingStart > blowLength + 0.45f ? 0 : (meleeStep + 1) % 2);
            swingStart = time;
            nextMeleeTime = time + blowLength;
            BeginSwing(swingDuration, true, blowLength);
            swing.Land(MeleeSurface.Metal, 0.03f);
            tapping = true;
            PlayAction(AvatarAction.Swing);
            return true;
        }
    }
}
