using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        public bool detached { get; set; }
        public bool pinned { get; set; }

        void Hang()
        {
            horizontalVelocity = Vector3.zero;
            verticalVelocity = 0f;
            localVelocity = Vector3.zero;
            speed01 = 0f;
            localGrounded = false;
            localSprinting = false;
            fallPeak = transform.position.y;
            transform.rotation = Quaternion.Euler(0f, localYaw, 0f);
            UpdateBody(Time.deltaTime);
            WriteFlags();
        }

        internal void Spare()
        {
            detached = pinned = false;
            softLanding = true;
            fallPeak = transform.position.y;
        }
    }
}
