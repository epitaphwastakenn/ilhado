using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        const float flySpeed = 14f;
        const float flySprint = 48f;
        const float flySharpness = 9f;
        const float flyCeiling = 420f;

        bool flying;
        Vector3 flyVelocity;

        public bool isFlying => flying;

        bool FlyStep(float dt, bool alive)
        {
            if (!alive || !AdminSystem.Has(agent, AdminMark.Fly))
            {
                if (flying) EndFlight();
                return false;
            }
            if (!flying)
            {
                flying = true;
                flyVelocity = Vector3.zero;
                EndGlide();
                ResetStance();
            }
            Look(dt);
            ApplyRecoil(dt, true);
            ParkBody(true);
            Vector2 input = GameInput.move;
            Quaternion view = Quaternion.Euler(localPitch, localYaw, 0f);
            Vector3 wish = view * new Vector3(input.x, 0f, input.y);
            wish.y += (GameInput.riseHeld ? 1f : 0f) - (GameInput.crouchHeld ? 1f : 0f);
            wish = Vector3.ClampMagnitude(wish, 1f) * (GameInput.sprintHeld ? flySprint : flySpeed);
            flyVelocity = Vector3.Lerp(flyVelocity, wish, 1f - Mathf.Exp(-flySharpness * dt));
            Vector3 next = transform.position + flyVelocity * dt;
            if (Game.terrain != null && Game.terrain.isGenerated)
            {
                next = Game.terrain.ClampToBounds(next);
                float top = Game.terrain.hasCeiling ? Mathf.Min(flyCeiling, Game.terrain.CeilingAt(next.x, next.z) - 1.5f) : flyCeiling;
                next.y = Mathf.Clamp(next.y, Game.terrain.GetHeight(next.x, next.z) + 0.1f, top);
            }
            transform.SetPositionAndRotation(next, Quaternion.Euler(0f, localYaw, 0f));
            horizontalVelocity = Vector3.zero;
            verticalVelocity = 0f;
            localVelocity = Vector3.zero;
            speed01 = 0f;
            localGrounded = true;
            localSprinting = false;
            localSwimming = false;
            diving = false;
            diveIntent = false;
            isInWater = false;
            launched = false;
            airTime = 0f;
            fallPeak = next.y;
            lastDownSpeed = 0f;
            currentEyeHeight = Mathf.Lerp(currentEyeHeight, EyeHeightOf(stance), 1f - Mathf.Exp(-12f * dt));
            WriteFlags();
            return true;
        }

        void EndFlight()
        {
            flying = false;
            flyVelocity = Vector3.zero;
            ParkBody(false);
            Physics.SyncTransforms();
            localGrounded = false;
            fallPeak = transform.position.y;
            KeepAboveTerrain();
        }
    }
}
