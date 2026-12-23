using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        const float whirlMass = 1450f;
        const float whirlHoldTime = 3f;
        const float whirlRestTime = 9f;

        float whirlAge;
        float whirlRest;
        float whirlSense;
        bool whirlSheltered;

        const float whirlScars = 0.08f;
        const float whirlDrivenScars = 0.2f;
        const float whirlDrivenReach = 70f;
        const float whirlMercy = 9f;

        bool isWhirlSpared => hasPassengers ? !crashExplodes && Tornado.Near(center, whirlDrivenReach) : Tornado.Near(center, Tornado.reach * 1.6f);

        void WhirlStep()
        {
            if (!Tornado.isLive || isTowed) return;
            Vector3 place = body.position;
            float grip = Tornado.Grip(place);
            float share = Mathf.Min(1f, Mathf.Pow(whirlMass / Mathf.Max(1f, body.mass), 1.3f));
            if (crashExplodes && !isDriven) share *= 0.45f;
            if (grip * share < 0.02f)
            {
                whirlAge = 0f;
                return;
            }
            if (Time.time >= whirlSense)
            {
                whirlSense = Time.time + 0.5f;
                whirlSheltered = DamageSystem.UnderRock(place) || Physics.Raycast(center + up * shape.extents.y, Vector3.up, Tornado.roofReach, Layers.groundMask, QueryTriggerInteraction.Ignore);
            }
            if (whirlSheltered) return;
            if (body.isKinematic)
            {
                if (grip * share < 0.22f) return;
                Wake();
                if (body.isKinematic) return;
            }
            stillTime = 0f;
            Tornado.Compass(place, out Vector3 inward, out Vector3 around, out float gap);
            bool lifted = gap < Tornado.core * 1.05f && Time.time >= whirlRest && share > 0.2f;
            if (!lifted)
            {
                body.AddForce((inward * 9f + around * 7.5f) * (grip * share), ForceMode.Acceleration);
                return;
            }
            whirlAge += Time.fixedDeltaTime;
            if (whirlAge > whirlHoldTime)
            {
                whirlAge = 0f;
                whirlRest = Time.time + whirlRestTime;
                body.linearVelocity = Tornado.Carry(place, 1f, 0f, 0.4f) * Mathf.Lerp(0.55f, 0.95f, share);
                return;
            }
            Vector3 wanted = Tornado.Carry(place, 0f, 1f, 0.15f);
            wanted.y = Mathf.Min(wanted.y, 9f);
            Vector3 change = Vector3.ClampMagnitude((wanted * share - body.linearVelocity) * 2.6f, 24f) + Vector3.up * (9.81f * share);
            body.AddForce(change * Mathf.Lerp(0.5f, 1f, share), ForceMode.Acceleration);
            body.AddTorque((around * 2.2f + Vector3.up * 1.6f) * share, ForceMode.Acceleration);
        }
    }
}
