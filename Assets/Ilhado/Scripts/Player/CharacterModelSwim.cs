using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        public bool diving { get; set; }
        public float strokePhase { get; set; }
        public float swimEffort { get; set; }

        static readonly Vector3 floatHead = new Vector3(0f, 1.6f, 0f);
        static readonly Vector3 diveHead = new Vector3(0f, 0.62f, 0.02f);
        const float treadPitch = 14f;
        const float cruisePitch = 72f;
        const float hoverPitch = 48f;
        const float divePitch = 86f;

        float cruiseBlend;
        float diveBlend;
        float crawlBlend;
        float swimPitch = treadPitch;
        float swimRoll;
        Quaternion swimFrame = Quaternion.identity;

        void UpdateSwimBlends(float dt)
        {
            cruiseBlend = Approach(cruiseBlend, swimming ? Smooth(swimEffort * 1.4f) : 0f, 4.5f, dt);
            diveBlend = Approach(diveBlend, diving ? 1f : 0f, 5f, dt);
            crawlBlend = Approach(crawlBlend, swimming && !diving && inputSprinting ? 1f : 0f, 4f, dt);
            if (swimBlend <= 0.001f)
            {
                swimPitch = treadPitch;
                swimRoll = 0f;
                return;
            }
            float planar = new Vector2(smoothedVelocity.x, smoothedVelocity.z).magnitude;
            float slope = Mathf.Atan2(-smoothedVelocity.y, Mathf.Max(0.4f, planar)) * Mathf.Rad2Deg;
            float backwards = Mathf.Clamp01(-smoothedVelocity.z / 1.5f);
            float surface = Mathf.Lerp(treadPitch, cruisePitch, cruiseBlend * (1f - backwards * 0.8f));
            float below = Mathf.Lerp(hoverPitch, divePitch + slope * 0.85f, cruiseBlend * (1f - backwards * 0.7f));
            swimPitch = Mathf.Lerp(swimPitch, Mathf.Lerp(surface, below, diveBlend), 1f - Mathf.Exp(-6f * dt));
            float turn = Mathf.Clamp(-smoothedVelocity.x * 7f, -28f, 28f) * cruiseBlend;
            swimRoll = Mathf.Lerp(swimRoll, turn + Mathf.Sin(strokePhase * tau) * 16f * crawlBlend, 1f - Mathf.Exp(-9f * dt));
        }

        void PoseSwimBody()
        {
            if (swimBlend <= 0.001f) return;
            swimFrame = Quaternion.Euler(swimPitch, 0f, 0f) * Quaternion.Euler(0f, swimRoll, 0f);
            float neck = torsoRest.y + headRest.y + 0.08f;
            Vector3 headAt = Vector3.Lerp(floatHead, diveHead, diveBlend);
            headAt.y += Mathf.Sin(clock * 1.7f) * 0.018f - Pulse(0.55f, 0.3f) * 0.035f * cruiseBlend * (1f - diveBlend);
            Vector3 hipsAt = headAt - swimFrame * (Vector3.up * neck);
            hips.localPosition = Vector3.Lerp(hips.localPosition, hipsAt, swimBlend);
            hips.localRotation = Quaternion.Slerp(hips.localRotation, swimFrame, swimBlend);
            float arch = Mathf.Lerp(4f, -9f, cruiseBlend) + Pulse(0.62f, 0.3f) * 9f * cruiseBlend * (1f - crawlBlend);
            torso.localRotation = Quaternion.Slerp(torso.localRotation, Quaternion.Euler(arch - hurtFlinch * 10f, 0f, 0f), swimBlend);
        }

        void PoseSwimHead()
        {
            if (swimBlend <= 0.001f || head == null) return;
            float lift = Mathf.Clamp(pitchSmoothed - swimPitch + 6f, -78f, 24f);
            float side = crawlBlend * Mathf.Sin(strokePhase * tau) * 14f;
            head.localRotation = Quaternion.Slerp(head.localRotation, Quaternion.Euler(lift, side, 0f), swimBlend);
        }

        void PoseSwimArms(Vector3 shoulderLeft, Vector3 shoulderRight)
        {
            if (swimBlend <= 0.001f) return;
            bool gun = holdStyle == HoldStyle.Rifle || holdStyle == HoldStyle.Pistol;
            bool aimed = gun && aimBlend > 0.35f && !diving;
            if (!aimed)
            {
                poseLeftOnItem = false;
                poseLeft = Vector3.Lerp(poseLeft, shoulderLeft + SwimHand(-1f), swimBlend);
                poseLeftBend = Vector3.Lerp(poseLeftBend, swimFrame * new Vector3(-1f, -0.15f, -0.45f), swimBlend);
            }
            if (actionActive || aimed) return;
            if (holdStyle == HoldStyle.None)
            {
                poseGrip = Vector3.Lerp(poseGrip, shoulderRight + SwimHand(1f), swimBlend);
                poseRightBend = Vector3.Lerp(poseRightBend, swimFrame * new Vector3(1f, -0.15f, -0.45f), swimBlend);
                return;
            }
            Vector3 tucked = Vector3.Lerp(new Vector3(0.1f, -0.2f, 0.3f), new Vector3(0.06f, -0.3f, 0.22f), cruiseBlend);
            poseGrip = Vector3.Lerp(poseGrip, shoulderRight + swimFrame * tucked, swimBlend);
            Quaternion carried = swimFrame * (gun ? Quaternion.Euler(-62f, -8f, 0f) : Quaternion.Euler(-78f, 0f, -12f));
            poseRotation = Quaternion.Slerp(poseRotation, carried, swimBlend);
            poseRightBend = Vector3.Lerp(poseRightBend, swimFrame * new Vector3(0.9f, -0.4f, -0.3f), swimBlend);
        }

        Vector3 SwimHand(float side)
        {
            float scull = clock * 2.6f + (side < 0f ? 0f : 0.7f);
            Vector3 idle = new Vector3(side * (0.36f + 0.11f * Mathf.Cos(scull)), -0.17f + 0.045f * Mathf.Sin(scull * 2f), 0.26f + 0.07f * Mathf.Sin(scull));
            Vector3 frog = Breaststroke(strokePhase, side);
            float turn = (strokePhase + (side < 0f ? 0.5f : 0f)) * tau;
            var crawl = new Vector3(side * (0.05f + 0.07f * Mathf.Max(0f, -Mathf.Sin(turn))), Mathf.Cos(turn) * 0.5f + 0.02f, Mathf.Sin(turn) * 0.34f + 0.03f);
            Vector3 moving = Vector3.Lerp(frog, crawl, crawlBlend);
            return Quaternion.Slerp(Quaternion.identity, swimFrame, Mathf.Max(cruiseBlend, diveBlend * 0.6f)) * Vector3.Lerp(idle, moving, cruiseBlend);
        }

        static Vector3 Breaststroke(float phase, float side)
        {
            var chest = new Vector3(side * 0.02f - side * 0.06f, 0.04f, 0.25f);
            var ahead = new Vector3(side * -0.06f, 0.52f, 0.05f);
            var wide = new Vector3(side * 0.34f, 0.28f, 0.1f);
            var back = new Vector3(side * 0.24f, -0.14f, 0.22f);
            if (phase < 0.3f) return Vector3.Lerp(chest, ahead, Smooth(phase / 0.3f));
            if (phase < 0.52f) return Vector3.Lerp(ahead, wide, Smooth((phase - 0.3f) / 0.22f));
            if (phase < 0.74f) return Vector3.Slerp(wide, back, Smooth((phase - 0.52f) / 0.22f));
            return Vector3.Lerp(back, chest, Smooth((phase - 0.74f) / 0.26f));
        }

        void PoseSwimLeg(float side, Vector3 rest, ref Vector3 target, ref Vector3 bend, ref float footPitch)
        {
            if (swimBlend <= 0.001f) return;
            float reach = (legLengths.x + legLengths.y) * 0.97f;
            float beat = clock * Mathf.Lerp(5.2f, 9.5f, cruiseBlend) + (side < 0f ? 0f : Mathf.PI);
            float egg = clock * 3.4f + (side < 0f ? 0f : 2.4f);
            var tread = new Vector3(side * (0.13f + 0.07f * Mathf.Cos(egg)), -reach * 0.86f + 0.05f * Mathf.Sin(egg), 0.05f + 0.13f * Mathf.Sin(egg));
            var flutter = new Vector3(side * 0.03f, -reach * 0.985f, Mathf.Sin(beat) * 0.13f);
            float tuck = Pulse(0.02f, 0.26f);
            float kick = Pulse(0.36f, 0.16f);
            var frog = new Vector3(side * (0.04f + 0.13f * tuck + 0.24f * kick), -reach * (0.985f - 0.36f * tuck - 0.07f * kick), 0.03f + 0.05f * tuck);
            float flutterShare = Mathf.Max(crawlBlend, diveBlend * 0.55f);
            Vector3 moving = Vector3.Lerp(frog, flutter, flutterShare);
            Vector3 local = Vector3.Lerp(tread, moving, cruiseBlend);
            Vector3 hip = hips.localPosition + hips.localRotation * rest;
            target = Vector3.Lerp(target, hip + swimFrame * local, swimBlend);
            bend = Vector3.Lerp(bend, swimFrame * new Vector3(side * Mathf.Lerp(0.7f, 0.25f, flutterShare), 0f, 1f), swimBlend);
            footPitch = Mathf.Lerp(footPitch, swimPitch + Mathf.Lerp(18f, 62f, cruiseBlend), swimBlend);
        }

        float Pulse(float center, float width)
        {
            float gap = Mathf.Abs(Mathf.Repeat(strokePhase - center + 0.5f, 1f) - 0.5f);
            return Smooth(1f - gap / width);
        }
    }
}
