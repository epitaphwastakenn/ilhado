using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        public float blowLength => swingAnimationLength;
        public float blowContact => swingAnimationLength * swingContact;

        public bool StartBlow()
        {
            float time = Time.time;
            if (!IsOwner || heldWeapon == null || activeMelee != heldWeapon || swingPending || time < drawUntil || time < nextMeleeTime) return false;
            punchSide = -1;
            meleeStep = (byte)(time - swingStart > blowLength + 0.45f ? 0 : (meleeStep + 1) % 2);
            axeInWood = false;
            swingStart = time;
            nextMeleeTime = time + blowLength;
            Sfx.Play(SfxId.Swing, 0.5f, 1f);
            PlayAction(AvatarAction.Swing);
            return true;
        }
    }
}
