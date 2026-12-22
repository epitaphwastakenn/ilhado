using UnityEngine;

namespace Ilhado
{
    public abstract partial class BossBase
    {
        const float footSlopeLimit = 0.9f;
        const float raisedFoot = 1.1f;

        const float legTurnLimit = 40f;
        const float legSlopeLimit = 3f;
        const float paceLimit = 9f;

        readonly float[] footSlopes = new float[8];
        readonly float[] footLevels = new float[8];
        readonly int[] footFrames = new int[8];
        readonly float[] sideGait = new float[2];
        readonly float[] sideBlend = new float[2];
        bool legsKnown;
        float turnBlend;
        protected float footPush;
        Vector3 legRestLeft;
        Vector3 legRestRight;

        protected float turnStep => turnBlend;
        float turnRate => weightShift * 110f;

        protected float FootSlope(int index, Vector3 foot, float limit = footSlopeLimit)
        {
            float level = transform.position.y;
            bool grounded = !isAirborne && !isIntro;
            float goal = grounded ? Mathf.Clamp(SoleLevel(foot, limit) - level, -limit, limit) : 0f;
            float held = grounded && footFrames[index] == Time.frameCount - 1 ? footSlopes[index] + footLevels[index] - level : footSlopes[index];
            footFrames[index] = grounded ? Time.frameCount : 0;
            footLevels[index] = level;
            footSlopes[index] = Mathf.MoveTowards(Mathf.Clamp(held, -limit, limit), goal, Time.deltaTime * limit * 5f);
            return footSlopes[index];
        }

        float SoleLevel(Vector3 foot, float limit)
        {
            float floor = GroundHeight(foot);
            foot.y = transform.position.y;
            return BossWorld.TryElevated(foot, limit, floor, out float raised) ? raised : floor;
        }

        protected float TurnPace(bool free, float reach, float dt)
        {
            turnBlend = Mathf.MoveTowards(turnBlend, free ? Mathf.Clamp01(Mathf.Abs(turnRate) / 40f) : 0f, dt * 4f);
            return Mathf.Abs(turnRate) * Mathf.Deg2Rad * reach * turnBlend;
        }

        protected void TrackSides(float reach, float cycleLength, float dt)
        {
            float ahead = Vector3.Dot(velocity, transform.forward);
            float turn = turnRate * Mathf.Deg2Rad * reach;
            for (int i = 0; i < 2; i++)
            {
                float pace = Mathf.Clamp(i == 0 ? ahead + turn : ahead - turn, -paceLimit, paceLimit);
                sideGait[i] = Mathf.Repeat(sideGait[i] + pace * dt / cycleLength, 1f);
                sideBlend[i] = Mathf.MoveTowards(sideBlend[i], Mathf.Clamp01(Mathf.Abs(pace) / 2.5f), dt * 4f);
            }
        }

        protected float LegStep(int side, int index, float offset, out float raise)
        {
            float place = StepAt(sideGait[side] + ((index + side) % 2) * 0.5f + offset, out float lifted);
            float tap = Mathf.Max(0f, Mathf.Sin(clock * 0.9f + (index + side * 4) * 2.4f) - 0.92f) * 4f;
            raise = Mathf.Lerp(tap, lifted, sideBlend[side]);
            return place * sideBlend[side];
        }

        static float StepAt(float cycle, out float raise)
        {
            cycle = Mathf.Repeat(cycle, 1f);
            raise = cycle < 0.5f ? 0f : Mathf.Sin((cycle - 0.5f) * Mathf.PI * 2f);
            return cycle < 0.5f ? 1f - cycle * 4f : -Mathf.Cos((cycle - 0.5f) * Mathf.PI * 2f);
        }

        protected void StepFeet(float phase, out float left, out float right)
        {
            left = StepAt(phase / (Mathf.PI * 2f) + 0.75f, out float raiseLeft);
            right = StepAt(phase / (Mathf.PI * 2f) + 0.25f, out float raiseRight);
            footPush = raiseLeft - raiseRight;
        }

        protected void PlantLeg(int index, Transform leg, Vector3 tip, float raise, float weight)
        {
            if (weight <= 0f) return;
            Vector3 axis = leg.forward;
            Vector3 arm = leg.TransformVector(tip);
            Vector3 across = arm - axis * Vector3.Dot(axis, arm);
            float side = Vector3.Cross(axis, across).y;
            float reach = Mathf.Sqrt(across.y * across.y + side * side);
            if (reach < 0.01f) return;
            Vector3 foot = leg.position + arm;
            float need = transform.position.y + FootSlope(index, foot, legSlopeLimit) + raise - leg.position.y - arm.y + across.y;
            float centre = Mathf.Atan2(side, across.y) * Mathf.Rad2Deg;
            float turn = LegTurn(need / reach, centre);
            if (!isAirborne && !isIntro) turn = LegTurn((need + GroundHeight(leg.position + Quaternion.AngleAxis(turn, axis) * arm) - GroundHeight(foot)) / reach, centre);
            leg.rotation = Quaternion.AngleAxis(turn * weight, axis) * leg.rotation;
        }

        static float LegTurn(float drop, float centre)
        {
            float spread = Mathf.Acos(Mathf.Clamp(drop, -1f, 1f)) * Mathf.Rad2Deg;
            float first = Mathf.DeltaAngle(0f, centre + spread);
            float second = Mathf.DeltaAngle(0f, centre - spread);
            return Mathf.Clamp(Mathf.Abs(first) < Mathf.Abs(second) ? first : second, -legTurnLimit, legTurnLimit);
        }

        protected void PlantFeet(Transform legLeft, Transform legRight, Transform footLeft, Transform footRight, float ankle, float push)
        {
            if (visual == null || rig == null || legLeft == null || legRight == null || footLeft == null || footRight == null) return;
            if (!legsKnown)
            {
                legsKnown = true;
                legRestLeft = legLeft.localPosition;
                legRestRight = legRight.localPosition;
            }
            legLeft.localPosition = legRestLeft;
            legRight.localPosition = legRestRight;
            Vector3 place = visual.localPosition;
            float left = rig.InverseTransformPoint(footLeft.position).y - place.y - ankle;
            float right = rig.InverseTransformPoint(footRight.position).y - place.y - ankle;
            float low = Mathf.Min(left, right);
            bool leftDown = left - low < raisedFoot;
            bool rightDown = right - low < raisedFoot;
            float needLeft = FootSlope(0, footLeft.position) - left;
            float needRight = FootSlope(1, footRight.position) - right;
            float lift = leftDown && rightDown ? Mathf.Min(needLeft, needRight) : leftDown ? needLeft : needRight;
            visual.localPosition = new Vector3(place.x, lift, place.z);
            legLeft.localPosition = legRestLeft + Vector3.up * ((leftDown ? needLeft - lift : 0f) + Mathf.Max(0f, push));
            legRight.localPosition = legRestRight + Vector3.up * ((rightDown ? needRight - lift : 0f) + Mathf.Max(0f, -push));
            Flatten(footLeft);
            Flatten(footRight);
        }

        void Flatten(Transform foot)
        {
            Vector3 ahead = Vector3.ProjectOnPlane(foot.parent.forward, rig.up);
            if (ahead.sqrMagnitude > 0.0001f) foot.rotation = Quaternion.LookRotation(ahead, rig.up);
        }
    }
}
