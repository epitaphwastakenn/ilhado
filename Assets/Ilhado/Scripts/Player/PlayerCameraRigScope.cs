using UnityEngine;

namespace Ilhado
{
    public partial class PlayerCameraRig
    {
        public float scopeExitSpeed = 5f;
        public Transform viewModelMirror;

        bool chosenThirdPerson;
        float scopeSlide;
        float scopeEase;
        bool handKnown;
        bool leftHand;

        public float zoomShare => isThirdPerson ? Mathf.Lerp(thirdPersonAdsShare, 1f, scopeEase) : 1f;

        bool ScopeOpen() => agent != null && agent.weapon != null && agent.weapon.scopeView;

        float FirstPersonRoll() => -agent.motor.lean * leanRoll + agent.motor.slideBlend * slideRoll + agent.motor.slideRush * slideRushRoll + agent.motor.limpWave * limpRoll + glideTilt;

        void ApplyHand()
        {
            bool left = agent.isLeftHanded;
            if (handKnown && leftHand == left) return;
            handKnown = true;
            leftHand = left;
            shoulderSide = left ? -1f : 1f;
            if (viewModelMirror != null) viewModelMirror.localScale = new Vector3(shoulderSide, 1f, 1f);
        }

        void UpdateScopeSlide(float dt, bool alive)
        {
            WeaponController weapon = agent.weapon;
            float target = !alive || weapon == null || !weapon.holdsScope ? 0f : weapon.scopeView ? 1f : Mathf.Clamp01(weapon.aimBlend / weapon.scopeThreshold);
            scopeSlide = target >= scopeSlide ? target : Mathf.MoveTowards(scopeSlide, target, scopeExitSpeed * dt);
            scopeEase = scopeSlide * scopeSlide * (3f - 2f * scopeSlide);
        }
    }
}
