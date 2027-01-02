using UnityEngine;

namespace Ilhado
{
    public partial class PlayerCameraRig
    {
        float mountView;

        void UpdateMount(float dt)
        {
            bool mounted = agent.seat != null && agent.seat.isMounted;
            mountView = Mathf.MoveTowards(mountView, mounted ? 1f : 0f, dt * 2.5f);
        }

        Vector3 MountOffset(Vector3 offset, float aim)
        {
            if (mountView <= 0f || agent.motor == null) return offset;
            float ease = mountView * mountView * (3f - 2f * mountView) * (1f - aim * 0.75f);
            float pace = agent.motor.mountPace01;
            return Vector3.Lerp(offset, new Vector3(offset.x * 0.45f, offset.y + 0.3f, offset.z * Mathf.Lerp(1.65f, 1.95f, pace)), ease);
        }
    }
}
