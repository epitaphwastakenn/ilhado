using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        public float slideStartSpeed = 4.6f;
        public float slideEndSpeed = 4.4f;
        public float slideBoost = 1.35f;
        public float slideGain = 1.5f;
        public float slideHold = 2.5f;
        public float slideEase = 0.65f;
        public float slideHoldLoss = 0.09f;
        public float slidePush = 46f;
        public float slideFriction = 5.6f;
        public float slideSteer = 78f;
        public float slideMaxSpeed = 14f;
        public float slideJumpCap = 12f;
        public float slideJumpCarry = 1.5f;
        public float slideCarry = 0.55f;
        public float carryFriction = 9f;
        public float slideRest = 2.6f;
        public float slideChainLoss = 0.86f;
        public float slideStaminaCost = 12f;
        public float slideDescent = 0.2f;

        public event System.Action slid;

        public float slideRush { get; private set; }
        public float slideClock => slideTime;
        public bool slideBoosted => boosted;
        bool slidRecently => Time.time - lastSlideTime < 0.2f;

        float slideTime;
        float lastSlideTime = -10f;
        float lastBoostTime = -10f;
        float momentumUntil;
        float scrapeClock;
        float slidePeak;
        bool boosted;

        void ResetSlide()
        {
            slideBlend = 0f;
            slideRush = 0f;
            slideTime = 0f;
            momentumUntil = 0f;
            boosted = false;
        }

        bool ShouldSlide(bool crouchPressed)
        {
            if (!CanSlide()) return false;
            float speed = horizontalVelocity.magnitude;
            if (speed < slideStartSpeed * 0.92f) return false;
            if (crouchPressed && localSprinting) return true;
            if (stance == PlayerStance.Crouching && speed <= crouchSpeed * 1.2f) return false;
            SenseGround();
            return Descent(horizontalVelocity / speed) > slideDescent;
        }

        bool CanSlide()
        {
            if (localSwimming || isInWater || isLimping || slowMultiplier < 0.55f) return false;
            if (agent != null && agent.vitals != null && agent.vitals.currentStamina <= slideStaminaCost) return false;
            return agent == null || agent.buildTool == null || !agent.buildTool.isActive;
        }

        float Descent(Vector3 direction) => direction.x * groundNormal.x + direction.z * groundNormal.z;

        float SlideCurve(float time)
        {
            if (time < slideHold) return 1f - slideHoldLoss * (time / slideHold) * (time / slideHold);
            float end = Mathf.Clamp01((time - slideHold) / slideEase);
            return (1f - slideHoldLoss) * (1f - Smooth01(end));
        }

        void StartSlide(bool landing)
        {
            float speed = horizontalVelocity.magnitude;
            if (speed < 0.01f) return;
            boosted = Time.time - lastBoostTime > slideRest;
            if (!boosted) horizontalVelocity *= slideChainLoss;
            slideTime = 0f;
            slidePeak = Mathf.Min(sprintSpeed * slideBoost * SlideScale(), speed / slowMultiplier * slideGain);
            stance = PlayerStance.Sliding;
            lastSlideTime = Time.time;
            localSprinting = false;
            scrapeClock = 0.5f;
            if (agent != null && agent.vitals != null) agent.vitals.OwnerSpendStamina(boosted ? slideStaminaCost : slideStaminaCost * 0.5f);
            Sfx.Play(SfxId.Slide, landing ? 0.95f : 0.8f, Random.Range(0.95f, 1.05f));
            if (boosted)
            {
                Sfx.Play(SfxId.SlideWind, 0.8f, Random.Range(0.96f, 1.04f));
                if (agent != null && agent.cameraRig != null) agent.cameraRig.AddLandingDip(5f);
            }
            slid?.Invoke();
        }

        void EndSlide()
        {
            if (stance != PlayerStance.Sliding) return;
            lastSlideTime = Time.time;
            if (boosted) lastBoostTime = Time.time;
            boosted = false;
            KeepMomentum(slideCarry);
            if (!crouchWasHeld && Fits(standHeight)) stance = PlayerStance.Standing;
            else stance = Fits(crouchHeight) ? PlayerStance.Crouching : PlayerStance.Prone;
        }

        void KeepMomentum(float seconds)
        {
            momentumUntil = Mathf.Max(momentumUntil, Time.time + seconds);
        }

        bool CarryMomentum(float dt, Vector3 wishDirection, float wishSpeed)
        {
            float speed = horizontalVelocity.magnitude;
            if (Time.time > momentumUntil || speed <= wishSpeed + 0.05f || wishSpeed < 0.1f || Vector3.Dot(horizontalVelocity, wishDirection) < speed * 0.5f) return false;
            Vector3 heading = Vector3.RotateTowards(horizontalVelocity / speed, wishDirection, 200f * Mathf.Deg2Rad * dt, 0f);
            horizontalVelocity = heading * Mathf.MoveTowards(speed, wishSpeed, carryFriction * dt);
            return true;
        }

        void SlideStep(float dt, Vector3 wishDirection)
        {
            SenseGround();
            lastSlideTime = Time.time;
            float speed = horizontalVelocity.magnitude;
            Vector3 heading = speed > 0.01f ? horizontalVelocity / speed : transform.forward;
            float descent = Descent(heading);
            slideTime += dt * Mathf.Clamp(1f - descent * 3.2f, 0f, 2.4f);
            float slow = slowMultiplier;
            float floor = boosted ? slidePeak * SlideCurve(slideTime) * slow : 0f;
            Vector3 pull = new Vector3(groundNormal.x, 0f, groundNormal.z) * (Mathf.Abs(gravity) * groundNormal.y);
            float drag = slideFriction * (boosted && slideTime < slideHold ? 0.35f : 1f);
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity + pull * dt, Vector3.zero, drag * dt);
            if (wishDirection.sqrMagnitude > 0.01f) horizontalVelocity = Vector3.RotateTowards(horizontalVelocity, wishDirection * horizontalVelocity.magnitude, slideSteer * Mathf.Deg2Rad * dt, 0f);
            speed = horizontalVelocity.magnitude;
            if (speed > 0.01f)
            {
                float target = speed < floor ? Mathf.MoveTowards(speed, floor, slidePush * dt) : boosted && descent < 0.06f ? Mathf.MoveTowards(speed, floor, slidePush * 0.3f * dt) : speed;
                horizontalVelocity *= target / speed;
            }
            horizontalVelocity = Vector3.ClampMagnitude(horizontalVelocity, slideMaxSpeed * SlideScale() * slow);
            Scrape(dt);
            if (horizontalVelocity.magnitude < slideEndSpeed) EndSlide();
        }

        void Scrape(float dt)
        {
            scrapeClock -= dt;
            if (scrapeClock > 0f || !localGrounded) return;
            scrapeClock = 0.42f;
            Sfx.Play(SfxId.Slide, Mathf.Clamp01(horizontalVelocity.magnitude / 14f) * 0.55f, Random.Range(0.86f, 0.98f));
        }

        void TrackRush(float dt, bool sliding, float speed)
        {
            float target = sliding ? Mathf.InverseLerp(sprintSpeed * 0.8f, sprintSpeed * slideBoost, speed) : 0f;
            slideRush = Mathf.MoveTowards(slideRush, target, dt * (target > slideRush ? 7f : 2.6f));
        }

        float SlideScale() => agent != null && agent.stats != null ? Mathf.Max(1f, agent.stats.Multiplier(StatId.MoveSpeedPercent)) : 1f;
    }
}
