using UnityEngine;

namespace Ilhado
{
    public class BladeCharm : MonoBehaviour
    {
        const float pace = 1f / 90f;
        const float gravity = 9.81f;

        public float length = 0.08f;
        public float drag = 1.8f;
        public float weight = 1f;
        public float swing = 150f;

        Vector3 pin;
        Vector3 bob;
        Vector3 before;
        bool ready;

        public float speed { get; private set; }

        public void Settle()
        {
            ready = false;
            speed = 0f;
            transform.localRotation = Quaternion.identity;
        }

        public void Swing(float dt)
        {
            Transform holder = transform.parent;
            if (holder == null || dt <= 0f) return;
            Vector3 now = transform.position;
            if (!ready || (now - pin).sqrMagnitude > 2.25f)
            {
                ready = true;
                pin = now;
                bob = before = now + holder.TransformVector(Vector3.down).normalized * length;
                speed = 0f;
            }
            dt = Mathf.Min(dt, 0.045f);
            int steps = Mathf.Clamp(Mathf.CeilToInt(dt / pace), 1, 4);
            float step = dt / steps;
            float keep = Mathf.Exp(-drag * step);
            Vector3 from = pin;
            Vector3 relative = bob - pin;
            for (int i = 1; i <= steps; i++)
            {
                Vector3 anchor = Vector3.Lerp(from, now, i / (float)steps);
                Vector3 motion = (bob - before) * keep;
                before = bob;
                bob += motion + Vector3.down * (gravity * weight * step * step);
                Vector3 line = bob - anchor;
                float reach = line.magnitude;
                bob = anchor + (reach > 0.0001f ? line / reach : Vector3.down) * length;
            }
            pin = now;
            speed = ((bob - now) - relative).magnitude / dt;
            Vector3 local = holder.InverseTransformVector(bob - now);
            if (local.sqrMagnitude < 0.0000001f) return;
            Quaternion turn = Quaternion.FromToRotation(Vector3.down, local);
            transform.localRotation = Quaternion.RotateTowards(Quaternion.identity, turn, swing);
        }
    }
}
