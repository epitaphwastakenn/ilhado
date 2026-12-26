using UnityEngine;

namespace Ilhado
{
    public struct MeleeGrip
    {
        const float palmSlant = 20f;
        const float palmFlex = 24f;
        const float easyBend = 34f;
        const float stiffBend = 60f;
        const float rollPace = 46f;

        static readonly Vector3 restHand = new Vector3(0.19f, -0.22f, 0.44f);
        static readonly Vector3 restElbow = new Vector3(0.385f, -0.375f, 0.03f);
        static readonly Vector3 restElbowLeft = new Vector3(-0.2f, -0.52f, 0.08f);
        static readonly Vector3 followRight = new Vector3(0.42f, 0.42f, 0.3f);
        static readonly Vector3 crossing = new Vector3(-0.45f, -0.75f, 0.85f);
        static readonly Vector3 followLeft = new Vector3(0.5f, 0.3f, 0.3f);

        public Quaternion palm;
        public Quaternion forearm;
        float roll;
        bool ready;

        public static Vector3 Elbow(Vector3 hand, int side, Vector3 shift)
        {
            Vector3 moved = hand - new Vector3(side > 0 ? restHand.x : 0.02f, restHand.y, restHand.z);
            if (side < 0) return restElbowLeft + Vector3.Scale(moved, followLeft) + shift;
            return restElbow + Vector3.Scale(moved, followRight) + crossing * Mathf.Max(0f, 0.07f - hand.x) + shift;
        }

        public void Forget() => ready = false;

        public void Solve(Vector3 hand, Quaternion handle, Vector3 elbow, int side, float dt)
        {
            Vector3 axis = handle * Vector3.forward;
            Vector3 edge = handle * Vector3.down;
            Vector3 ahead = (hand - elbow).normalized;
            Vector3 level = Vector3.ProjectOnPlane(ahead, axis);
            float sure = Mathf.Clamp01(level.magnitude * 1.8f);
            float turned = level.sqrMagnitude > 0.000001f ? Vector3.SignedAngle(edge, level, axis) : 0f;
            turned -= palmFlex * Mathf.Sin(turned * Mathf.Deg2Rad);
            roll = ready ? roll + Mathf.DeltaAngle(roll, turned) * (1f - Mathf.Exp(-rollPace * sure * sure * dt)) : turned;
            ready = true;
            Vector3 front = Quaternion.AngleAxis(roll, axis) * edge;
            float cock = Mathf.Atan2(Vector3.Dot(ahead, axis), Mathf.Max(0.12f, Vector3.Dot(ahead, front))) * Mathf.Rad2Deg;
            palm = Quaternion.LookRotation(front, axis) * Quaternion.Euler(-Mathf.Clamp(cock * 0.55f, -palmSlant, palmSlant), 0f, 0f);
            Vector3 reach = Quaternion.Inverse(palm) * ahead;
            float bend = Vector3.Angle(Vector3.forward, reach);
            if (bend > easyBend) reach = Vector3.RotateTowards(Vector3.forward, reach, (easyBend + (stiffBend - easyBend) * (1f - Mathf.Exp((easyBend - bend) / (stiffBend - easyBend)))) * Mathf.Deg2Rad, 0f);
            Vector3 drawn = CharacterLook.viewElbow;
            drawn.x *= side;
            forearm = Quaternion.FromToRotation(drawn, -reach);
        }
    }
}
