using UnityEngine;

namespace Ilhado
{
    public class GunRecoil
    {
        const float settled = 0.01f;

        float climb;
        float drift;
        float startPitch;
        float startYaw;
        float resumeAt;
        float speed = 9f;
        bool active;

        public bool recovering => active;

        public void Reset()
        {
            active = false;
            climb = 0f;
            drift = 0f;
        }

        public void Kick(PlayerMotor motor, float up, float right, float recovery, float recoverySpeed, float holdUntil)
        {
            if (motor == null) return;
            if (!active)
            {
                active = true;
                climb = 0f;
                drift = 0f;
                startPitch = motor.pitch;
                startYaw = motor.yaw;
            }
            motor.AddRecoil(up, right);
            float share = Mathf.Clamp01(recovery);
            climb += up * share;
            drift += right * share;
            speed = recoverySpeed;
            resumeAt = holdUntil;
        }

        public void Update(PlayerMotor motor, float time, float dt)
        {
            if (!active || motor == null || time < resumeAt) return;
            float raised = Mathf.DeltaAngle(motor.pitch, startPitch);
            float turned = Mathf.DeltaAngle(startYaw, motor.yaw);
            climb = Mathf.Clamp(climb, 0f, Mathf.Max(0f, raised));
            drift = drift > 0f ? Mathf.Clamp(drift, 0f, Mathf.Max(0f, turned)) : Mathf.Clamp(drift, Mathf.Min(0f, turned), 0f);
            float step = 1f - Mathf.Exp(-speed * dt);
            float down = climb * step;
            float back = drift * step;
            motor.AddRecoil(-down, -back);
            climb -= down;
            drift -= back;
            if (climb < settled && Mathf.Abs(drift) < settled) Reset();
        }
    }
}
