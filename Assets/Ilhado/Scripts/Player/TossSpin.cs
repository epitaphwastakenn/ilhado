using UnityEngine;

namespace Ilhado
{
    public struct TossSpin
    {
        const float airLeast = 0.3f;
        const float settleTime = 0.26f;
        const float lieTime = 0.5f;
        const float riseTime = 0.38f;
        const float longest = 14f;

        public bool active { get; private set; }
        public bool isDown { get; private set; }
        public float flail { get; private set; }

        Vector3 axis;
        float rate;
        float age;
        float angle;
        float grounded;
        float downAge;
        float from;
        float to;
        float flat;

        public void Begin(Vector3 velocity)
        {
            var course = new Vector3(velocity.x, 0f, velocity.z);
            active = true;
            isDown = false;
            axis = course.sqrMagnitude > 0.01f ? Vector3.Cross(Vector3.up, course.normalized) : Vector3.right;
            rate = 330f + velocity.magnitude * 9f;
            age = 0f;
            angle = 0f;
            grounded = 0f;
            downAge = 0f;
            flat = 0f;
            flail = 1f;
        }

        public void End()
        {
            active = false;
            isDown = false;
        }

        public void Tick(float step, bool touching)
        {
            if (!active) return;
            age += step;
            if (age > longest)
            {
                End();
                return;
            }
            if (!isDown)
            {
                angle += rate * step;
                grounded = touching && age > airLeast ? grounded + step : 0f;
                if (grounded < 0.09f) return;
                isDown = true;
                from = angle;
                to = Mathf.Ceil((angle - 90f) / 180f) * 180f + 90f;
                return;
            }
            downAge += step;
            float settle = Ease(downAge / settleTime);
            float rise = Ease((downAge - settleTime - lieTime) / riseTime);
            bool faceDown = Mathf.Repeat(to, 360f) < 180f;
            angle = Mathf.Lerp(from, to, settle) + rise * (faceDown ? -90f : 90f);
            flat = settle * (1f - rise);
            flail = 1f - settle;
            if (rise >= 1f) End();
        }

        public void Place(Transform root, Transform part, float middle, float thickness)
        {
            Vector3 pivot = root.position + Vector3.up * middle;
            Quaternion turn = Quaternion.AngleAxis(angle, axis);
            Vector3 position = pivot + turn * (part.position - pivot) + Vector3.down * (Mathf.Max(0f, middle - thickness) * flat);
            part.SetPositionAndRotation(position, turn * part.rotation);
        }

        static float Ease(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }
    }
}
