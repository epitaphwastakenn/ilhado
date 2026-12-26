using UnityEngine;

namespace Ilhado
{
    public enum GlideState : byte
    {
        None,
        Low,
        Good,
        High,
        Over,
        Aside
    }

    public partial class VehicleJet
    {
        const float guideReach = 520f;
        const float guideHeight = 110f;
        const float oldReach = 330f;
        const float oldHeight = 75f;
        const float touchAhead = 15f;
        const float commitHeight = 15f;
        const float overrun = 20f;
        const float steepest = 25f;
        const float lowSlope = 0.07f;
        const float fullSlope = 0.11f;
        const float stopRoom = 10f;
        const float spareRoom = 30f;
        const float overlap = 6f;
        const float hillRoom = 15f;
        const int hillLooks = 14;
        const float gunPause = 3f;
        const float stripBrake = 30f;
        const float throttlePause = 1.2f;
        const float hopTime = 4f;
        const float hopHeight = 3f;

        public GlideState glide { get; private set; }
        public Vector3 touchPoint { get; private set; }
        public float stripYaw => strip.yaw;
        public bool isCommitted { get; private set; }

        AirStrip.Line strip;
        float stripAhead;
        float stripAside;
        float stripHeight;
        float refusedUntil = -10f;
        bool throttleKept;
        bool brakeKept;
        bool rolledOut;

        float touchDistance => stripAhead + touchAhead;

        void DropGuide()
        {
            isGuided = false;
            isCommitted = false;
            glide = GlideState.None;
        }

        void Measure(Vector3 position)
        {
            Quaternion turn = Quaternion.Euler(0f, strip.yaw, 0f);
            Vector3 way = strip.start - position;
            stripAhead = Vector3.Dot(way, turn * Vector3.forward);
            stripAside = -Vector3.Dot(way, turn * Vector3.right);
            stripHeight = position.y - strip.start.y;
            touchPoint = strip.start + turn * Vector3.forward * touchAhead;
        }

        float RunNeeded()
        {
            float low = Mathf.Clamp(stripHeight, 0f, 20f);
            float time = Mathf.Log(1f + 0.42f * low / 2.6f) / 0.42f + Mathf.Max(0f, stripHeight - 20f) / (slowSpeed * 0.45f);
            float extra = Mathf.Max(0f, pace - slowSpeed);
            return time * slowSpeed + extra * extra / (airBrake * 2.2f) + stopRoom;
        }

        GlideState Judge(float spare, bool crooked)
        {
            if (stripAhead < -strip.length) return GlideState.None;
            if (crooked) return GlideState.Aside;
            if (spare < -overlap) return GlideState.Over;
            if (touchDistance > 40f && stripHeight < touchDistance * lowSlope) return GlideState.Low;
            return spare < spareRoom && stripHeight > 4f ? GlideState.High : GlideState.Good;
        }

        static float Off(float a, float b) => Mathf.Abs(Mathf.DeltaAngle(a, b));

        bool Guide(Vector3 position, float viewYaw, float viewClimb, bool able)
        {
            bool was = isGuided;
            if (!was)
            {
                isCommitted = false;
                if (!AirStrip.Nearest(position, heading, out AirStrip.Line line))
                {
                    glide = GlideState.None;
                    return false;
                }
                strip = line;
            }
            Measure(position);
            float spare = stripAhead + strip.length - RunNeeded();
            bool fits = spare > -overlap;
            float turned = Off(heading, strip.yaw);
            float wide = 18f + Mathf.Max(0f, stripAhead) * 0.4f;
            float aside = Mathf.Abs(stripAside);
            glide = Judge(spare, !was && (turned > 45f || aside > wide));
            if (!able)
            {
                if (was) refusedUntil = Time.fixedTime + 1.5f;
                isCommitted = false;
                return false;
            }
            Vector3 way = touchPoint - position;
            float pointing = Off(viewYaw, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
            float viewed = Off(viewYaw, strip.yaw);
            if (was)
            {
                bool near = stripAhead > -strip.length - overrun && turned < 100f && aside < wide * 1.4f + 25f;
                bool kept = near && (isCommitted ? viewClimb < 15f : viewClimb < 8f && (viewed < 75f || pointing < 40f) && fits);
                isCommitted = kept && (isCommitted || stripHeight < commitHeight);
                return kept;
            }
            if (Time.fixedTime < refusedUntil || !fits || isFighting || stripAhead > guideReach || stripHeight > Mathf.Max(guideHeight, touchDistance * 0.36f)) return false;
            bool level = stripAhead < oldReach && stripHeight < oldHeight;
            if (viewClimb > (level ? 1f : -3f)) return false;
            return turned < 45f && viewed < 50f && aside < wide || turned < 70f && pointing < 15f && stripAhead > 150f && aside < stripAhead * 1.2f;
        }

        bool isFighting => armament != null && armament.current != null && Time.time - armament.current.lastShot < gunPause;

        float ClearHills(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            float need = -90f;
            float distance = touchDistance;
            if (terrain == null || !terrain.isGenerated || distance < 60f) return need;
            Vector3 way = touchPoint - position;
            for (int i = 1; i <= hillLooks; i++)
            {
                float share = i / (hillLooks + 1f);
                float left = distance * (1f - share);
                if (left < 30f) break;
                float ground = terrain.GetHeight(position.x + way.x * share, position.z + way.z * share);
                float room = Mathf.Clamp(left * 0.12f - 4f, 1.5f, hillRoom);
                need = Mathf.Max(need, Mathf.Atan2(ground + room - position.y, distance * share) * Mathf.Rad2Deg);
            }
            return Mathf.Min(need, 22f);
        }

        void Glide(Vector3 position, ref float goalYaw, ref float goalClimb, float stick)
        {
            if (Mathf.Abs(stick) < 0.08f)
            {
                float reach = Mathf.Clamp(touchDistance * 0.4f, 40f, 150f);
                float most = Mathf.Lerp(12f, 50f, Mathf.InverseLerp(4f, 20f, stripHeight));
                goalYaw = strip.yaw - Mathf.Clamp(Mathf.Atan2(stripAside, reach) * Mathf.Rad2Deg, -most, most);
            }
            float distance = touchDistance;
            float direct = Mathf.Atan2(Mathf.Max(0f, stripHeight), distance) * Mathf.Rad2Deg;
            if (distance < 25f)
            {
                goalClimb = -Mathf.Clamp(direct * 1.25f, 4f, steepest);
                return;
            }
            float slope = stripHeight / distance;
            if (slope < 0.05f) goalClimb = Mathf.Lerp(8f, 0f, Mathf.InverseLerp(0f, 0.05f, slope));
            else goalClimb = -Mathf.Min(direct * (direct > 9f ? 1.25f : 1f), steepest) * Mathf.InverseLerp(lowSlope, fullSlope, slope);
            goalClimb = Mathf.Max(goalClimb, ClearHills(position));
        }

        bool Hops(float push, float lift) => landedAt > 0f && Time.fixedTime - landedAt < hopTime && altitude < hopHeight && push < 0.1f && lift < 0.05f && GameSettings.safeFlight;

        float GlidePace()
        {
            float distance = touchDistance;
            if (stripHeight > distance * 0.2f) return slowSpeed;
            return Mathf.Lerp(slowSpeed, cruiseSpeed, Mathf.InverseLerp(80f, 420f, distance));
        }

        float Settled(float push, bool powered)
        {
            if (!isDriven)
            {
                throttleKept = false;
                brakeKept = false;
                return push;
            }
            if (input.move.y > -0.05f) brakeKept = false;
            if (input.move.y < 0.05f && Time.fixedTime - landedAt > throttlePause || input.lift > 0.05f) throttleKept = false;
            if (powered && push > 0.05f && !throttleKept) rolledOut = false;
            return throttleKept && GameSettings.safeFlight ? Mathf.Min(push, 0f) : push;
        }

        float StripBrake(Vector3 position, float along)
        {
            if (!rolledOut || along < 4f || !GameSettings.safeFlight || !AirStrip.On(position, heading, out float left) || left > 50f) return 0f;
            return Mathf.Min(stripBrake, along * along / (2f * Mathf.Max(1f, left - 6f)));
        }
    }
}
