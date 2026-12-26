using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        public bool onLift { get; private set; }

        Vector3 LiftStep(float dt)
        {
            if (CastleLift.all.Count == 0 || localSwimming) return Vector3.zero;
            Vector3 step = CastleLift.Ride(transform.position, localGrounded, dt);
            onLift = step.y != 0f;
            return step;
        }
    }
}
