using UnityEngine;

namespace Ilhado
{
    public partial class PlayerCameraRig
    {
        const float glideRise = 1.15f;
        const float glideReach = 2.9f;
        const float glideLean = 0.32f;
        const float fallFovKick = 14f;

        float glideView;
        float glideTilt;
        float fallKick;
        SoundLoop fallWind;

        void UpdateGlide(float dt, bool alive)
        {
            PlayerMotor motor = agent.motor;
            bool gliding = alive && motor.isGliding;
            glideView = Mathf.MoveTowards(glideView, gliding ? 1f : 0f, dt * (gliding ? 1.1f : 1.8f));
            float tilt = gliding ? -motor.canopyTurn01 * 30f * glideLean * Mathf.Cos(Mathf.DeltaAngle(motor.canopyHeading, motor.yaw) * Mathf.Deg2Rad) : 0f;
            glideTilt = Mathf.Lerp(glideTilt, tilt, 1f - Mathf.Exp(-5f * dt));
            float rush = alive && !motor.isSeated && !motor.isFlying && !motor.isSwimming ? Mathf.InverseLerp(18f, 44f, -motor.velocity.y) : 0f;
            fallKick = Mathf.Lerp(fallKick, rush * fallFovKick, 1f - Mathf.Exp(-5f * dt));
            if (rush > 0.05f) ShakeAtLeast(rush * 0.22f);
            if (fallWind == null)
            {
                if (rush <= 0f) return;
                fallWind = SoundLoop.Attach(transform, SfxId.ParachuteWind, 0f, 0.6f);
                fallWind.flat = true;
            }
            fallWind.Set(rush > 0.02f, 0.25f + rush * 0.75f, 0.95f + rush * 0.4f);
        }
    }
}
