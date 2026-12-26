using UnityEngine;

namespace Ilhado
{
    public struct StagPose
    {
        public float neckLow;
        public float neckHigh;
        public float head;
        public float jaw;
        public float ears;
        public float tail;
        public float pitch;
        public float roll;
        public float lift;
        public float reach;
        public float gaze;
        public float sharpness;
        public Vector4 freed;
        public Vector3 frontLeft;
        public Vector3 frontRight;
        public Vector3 hind;
        public float frontFold;

        public static StagPose Mix(StagPose a, StagPose b, float t)
        {
            return new StagPose
            {
                neckLow = Mathf.Lerp(a.neckLow, b.neckLow, t),
                neckHigh = Mathf.Lerp(a.neckHigh, b.neckHigh, t),
                head = Mathf.Lerp(a.head, b.head, t),
                jaw = Mathf.Lerp(a.jaw, b.jaw, t),
                ears = Mathf.Lerp(a.ears, b.ears, t),
                tail = Mathf.Lerp(a.tail, b.tail, t),
                pitch = Mathf.Lerp(a.pitch, b.pitch, t),
                roll = Mathf.Lerp(a.roll, b.roll, t),
                lift = Mathf.Lerp(a.lift, b.lift, t),
                reach = Mathf.Lerp(a.reach, b.reach, t),
                gaze = Mathf.Lerp(a.gaze, b.gaze, t),
                sharpness = Mathf.Lerp(a.sharpness, b.sharpness, t),
                freed = Vector4.Lerp(a.freed, b.freed, t),
                frontLeft = Vector3.Lerp(a.frontLeft, b.frontLeft, t),
                frontRight = Vector3.Lerp(a.frontRight, b.frontRight, t),
                hind = Vector3.Lerp(a.hind, b.hind, t),
                frontFold = Mathf.Lerp(a.frontFold, b.frontFold, t)
            };
        }
    }

    public class StagBody : MonoBehaviour
    {
        [System.Serializable]
        public class Leg
        {
            public Transform upper;
            public Transform middle;
            public Transform lower;
            public Transform hoof;
            public Vector3 sole;
            public bool front;
            public float side;
        }

        sealed class Step
        {
            public Vector3 hip;
            public Vector3 upperRest;
            public Vector3 middleRest;
            public Vector3 lowerRest;
            public Vector3 soleRest;
            public Quaternion upperBack;
            public Quaternion middleBack;
            public float upperLength;
            public float middleLength;
            public float reach;
            public Vector3 plant;
            public Vector3 from;
            public Vector3 now;
            public float swing = -1f;
            public float swingTime = 0.5f;
            public float raise;
            public float fold;
            public float tilt;
            public float lean;
            public bool wasSwing;
            public float freed;
            public Vector3 aim;
        }

        const float trotAt = 5.2f;
        const float gallopAt = 14f;
        const float restless = 0.75f;

        public Transform frame;
        public Transform core;
        public Transform hips;
        public Transform chest;
        public Transform neckLow;
        public Transform neckHigh;
        public Transform head;
        public Transform jaw;
        public Transform earLeft;
        public Transform earRight;
        public Transform tail;
        public Transform antlers;
        public Leg[] legs = new Leg[0];
        public float walkStride = 7.4f;
        public float trotStride = 10.6f;
        public float gallopStride = 22f;
        public float hoofLift = 1.15f;
        public float spine = 3.9f;
        public float hindHip = -2.1f;

        [System.NonSerialized] public bool grounded = true;
        [System.NonSerialized] public System.Action<int, Vector3, float> landed;

        readonly Step[] steps = { new Step(), new Step(), new Step(), new Step() };
        readonly float[] offsets = new float[4];
        Vector3 coreRest;
        Transform root;
        bool ready;
        float cycle;
        float moving;
        float slope;
        float heightNow;
        float bankNow;
        float drop;
        float idleClock;
        float nextTwitch;
        float twitch;
        int twitchSide;
        float gazeYaw;
        float gazePitch;
        Quaternion headNow = Quaternion.identity;
        bool headKnown;
        StagPose pose;
        bool posed;

        public float gait => moving;
        public float phase => cycle;
        public Vector3 Sole(int index) => legs[index].hoof.TransformPoint(steps[index].soleRest);
        public bool Swings(int index) => steps[index].swing >= 0f || steps[index].freed > 0.05f;

        void Awake() => Prepare();

        void Prepare()
        {
            if (ready || core == null || legs.Length < 4) return;
            ready = true;
            coreRest = core.localPosition;
            for (int i = 0; i < 4; i++)
            {
                Leg leg = legs[i];
                Step step = steps[i];
                step.upperRest = leg.middle.localPosition;
                step.middleRest = leg.lower.localPosition;
                step.lowerRest = leg.hoof.localPosition;
                step.hip = frame.InverseTransformPoint(leg.upper.position);
                step.soleRest = leg.sole - frame.InverseTransformPoint(leg.hoof.position);
                step.upperLength = step.upperRest.magnitude;
                step.middleLength = step.middleRest.magnitude;
                step.reach = step.upperLength + step.middleLength;
                step.upperBack = Quaternion.Inverse(Facing(step.upperRest, Vector3.right));
                step.middleBack = Quaternion.Inverse(Facing(step.middleRest, Vector3.right));
            }
        }

        static Quaternion Facing(Vector3 along, Vector3 side) => Quaternion.LookRotation(along, Vector3.Cross(along, side));

        public void Plant(Transform owner)
        {
            Prepare();
            root = owner;
            for (int i = 0; i < 4; i++)
            {
                Step step = steps[i];
                step.plant = Neutral(i, 0f, Vector3.zero, 0f);
                step.now = step.plant;
                step.swing = -1f;
                step.fold = 0f;
                step.tilt = 0f;
                step.raise = 0f;
                step.wasSwing = false;
                step.freed = 0f;
            }
            heightNow = 0f;
            slope = 0f;
            drop = 0f;
            headKnown = false;
            posed = false;
            moving = 0f;
        }

        Vector3 Neutral(int index, float ahead, Vector3 velocity, float turnRate)
        {
            Vector3 local = legs[index].sole;
            local.x *= Mathf.Lerp(1f, 0.82f, Mathf.Clamp01(velocity.magnitude / gallopAt));
            Vector3 place = root.position + velocity * ahead + Quaternion.Euler(0f, root.eulerAngles.y + turnRate * ahead, 0f) * local;
            return Level(place);
        }

        Vector3 Level(Vector3 place)
        {
            if (!grounded)
            {
                place.y = root.position.y;
                return place;
            }
            place.y = root.position.y;
            float high = BossWorld.SurfaceHeight(place, 1.5f);
            place.y = Mathf.Clamp(high, root.position.y - 2.6f, root.position.y + 2.6f);
            return place;
        }

        void Rhythm(float speed, out float stride, out float duty)
        {
            float trot = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(trotAt * 0.75f, trotAt * 1.25f, speed));
            float gallop = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(gallopAt * 0.75f, gallopAt * 1.25f, speed));
            stride = Mathf.Lerp(Mathf.Lerp(Mathf.Lerp(4.2f, walkStride, Mathf.InverseLerp(0.5f, 3.5f, speed)), trotStride, trot), Mathf.Lerp(trotStride, gallopStride, Mathf.InverseLerp(10f, 26f, speed)), gallop);
            duty = Mathf.Lerp(Mathf.Lerp(0.64f, 0.43f, trot), 0.2f, gallop);
            offsets[0] = Mathf.Lerp(Mathf.Lerp(0.25f, 0.5f, trot), 0.44f, gallop);
            offsets[1] = Mathf.Lerp(Mathf.Lerp(0.75f, 1f, trot), 0.56f, gallop);
            offsets[2] = Mathf.Lerp(Mathf.Lerp(0f, 0f, trot), 0f, gallop);
            offsets[3] = Mathf.Lerp(0.5f, 0.12f, gallop);
        }

        public void Tick(Vector3 velocity, float turnRate, StagPose wanted, Vector3? focus, float dt)
        {
            Prepare();
            if (!ready || root == null || dt <= 0f) return;
            velocity.y = 0f;
            float speed = velocity.magnitude;
            float turning = Mathf.Abs(turnRate) * Mathf.Deg2Rad * spine * 0.55f;
            float pace = Mathf.Max(speed, turning);
            moving = Mathf.MoveTowards(moving, Mathf.Clamp01((pace - 0.25f) / 1.6f), dt * 3f);
            if (!posed) pose = wanted;
            posed = true;
            pose = StagPose.Mix(pose, wanted, 1f - Mathf.Exp(-Mathf.Max(1f, wanted.sharpness) * dt));
            idleClock += dt;
            Rhythm(pace, out float stride, out float duty);
            float period = stride / Mathf.Max(0.4f, pace);
            bool walks = pace > 0.35f;
            if (walks) cycle = Mathf.Repeat(cycle + dt / period, 1f);
            for (int i = 0; i < 4; i++) Advance(i, walks, duty, period, velocity, turnRate, pace, dt);
            if (!walks) Settle(velocity, turnRate);
            Trunk(speed, pace, turnRate, dt);
            Neck(focus, pace, turnRate, dt);
            for (int i = 0; i < 4; i++) Solve(i, pace);
            Fringe(pace, dt);
        }

        void Advance(int index, bool walks, float duty, float period, Vector3 velocity, float turnRate, float pace, float dt)
        {
            Step step = steps[index];
            float place = Mathf.Repeat(cycle - offsets[index], 1f);
            bool wantsSwing = walks && place >= duty;
            Vector3 rest = Neutral(index, 0f, velocity, turnRate);
            if (step.swing < 0f && Flat(step.plant - rest) > 9f) step.plant = step.now = rest;
            if (step.swing < 0f && wantsSwing && !step.wasSwing) Lift(step, Mathf.Clamp((1f - duty) * period * Mathf.Clamp01((1f - place) / Mathf.Max(0.05f, 1f - duty) + 0.05f), 0.14f, 1.1f));
            step.wasSwing = wantsSwing;
            float reach = Mathf.InverseLerp(2f, gallopAt, pace);
            if (step.swing < 0f)
            {
                step.now = step.plant;
                float gone = walks ? Mathf.Clamp01(place / Mathf.Max(0.05f, duty)) : 0f;
                float push = Mathf.Clamp01((gone - 0.7f) / 0.3f);
                step.tilt = Mathf.MoveTowards(step.tilt, push * push * (legs[index].front ? 26f : 34f), dt * 240f);
                step.fold = Mathf.MoveTowards(step.fold, 0f, dt * 6f);
                step.raise = 0f;
                return;
            }
            step.swing += dt / step.swingTime;
            float left = Mathf.Max(0f, 1f - step.swing) * step.swingTime;
            float stance = walks ? duty * period : 0f;
            Vector3 goal = Neutral(index, left + stance * 0.5f, velocity, turnRate);
            Vector3 ahead = Vector3.ClampMagnitude(goal - rest, step.reach * (legs[index].front ? 0.72f : 0.66f));
            goal = Level(rest + ahead);
            float t = Mathf.Clamp01(step.swing);
            float eased = Mathf.SmoothStep(0f, 1f, Mathf.Pow(t, 0.92f));
            Vector3 spot = Vector3.Lerp(step.from, goal, eased);
            float arc = Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.82f));
            step.raise = arc * hoofLift * (legs[index].front ? 1.12f : 0.92f) * Mathf.Lerp(0.72f, 1.7f, reach);
            spot.y = Mathf.Lerp(step.from.y, goal.y, eased) + step.raise;
            step.now = spot;
            step.fold = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 1.12f)) * Mathf.Lerp(0.8f, 1.25f, reach);
            step.tilt = Mathf.Lerp(38f, -9f, Mathf.SmoothStep(0f, 1f, t * 1.15f)) + arc * 26f;
            if (step.swing < 1f) return;
            step.swing = -1f;
            step.plant = goal;
            step.now = goal;
            if (step.freed < 0.3f) landed?.Invoke(index, goal, pace);
        }

        static void Lift(Step step, float seconds)
        {
            step.from = step.now;
            step.swing = 0f;
            step.swingTime = seconds;
        }

        void Settle(Vector3 velocity, float turnRate)
        {
            int worst = -1;
            float most = restless;
            for (int i = 0; i < 4; i++)
            {
                if (steps[i].swing >= 0f) return;
                if (steps[i].freed > 0.2f) continue;
                float away = Flat(steps[i].plant - Neutral(i, 0f, velocity, turnRate));
                if (away <= most) continue;
                most = away;
                worst = i;
            }
            if (worst >= 0) Lift(steps[worst], Mathf.Lerp(0.62f, 0.4f, Mathf.InverseLerp(1f, 4f, most)));
        }

        static float Flat(Vector3 way) => new Vector2(way.x, way.z).magnitude;

        void Trunk(float speed, float pace, float turnRate, float dt)
        {
            float front = (steps[0].plant.y + steps[1].plant.y) * 0.5f;
            float back = (steps[2].plant.y + steps[3].plant.y) * 0.5f;
            float level = Mathf.Min((front + back) * 0.5f, Mathf.Min(front, back) + 1.1f) - root.position.y;
            float calm = 1f - Mathf.Exp(-5f * dt);
            heightNow = Mathf.Lerp(heightNow, grounded ? Mathf.Clamp(level, -2.2f, 1.2f) : 0f, calm);
            slope = Mathf.Lerp(slope, grounded ? Mathf.Clamp(-Mathf.Atan2(front - back, spine * 1.05f) * Mathf.Rad2Deg * 0.72f, -22f, 22f) : 0f, calm);
            bankNow = Mathf.Lerp(bankNow, Mathf.Clamp(-turnRate * Mathf.Clamp01(speed / 9f) * 0.09f, -7f, 7f), 1f - Mathf.Exp(-4f * dt));
            float trot = Mathf.InverseLerp(trotAt * 0.75f, trotAt * 1.25f, pace);
            float gallop = Mathf.InverseLerp(gallopAt * 0.75f, gallopAt * 1.25f, pace);
            float turn = cycle * Mathf.PI * 2f;
            float bob = Mathf.Lerp(Mathf.Sin(turn * 2f + 0.5f) * 0.1f, Mathf.Sin(turn * 2f - 1.1f) * 0.24f, trot);
            bob = Mathf.Lerp(bob, Mathf.Sin(turn - 2.5f) * 0.62f, gallop) * moving;
            float rock = Mathf.Lerp(Mathf.Sin(turn * 2f - 0.6f) * 0.7f, Mathf.Sin(turn * 2f) * 0.5f, trot);
            rock = Mathf.Lerp(rock, Mathf.Sin(turn - 0.9f) * 6.5f, gallop) * moving;
            float sway = Mathf.Sin(turn + 0.4f) * Mathf.Lerp(0.15f, 0.04f, trot) * moving;
            float breath = Mathf.Sin(idleClock * 1.35f);
            float weight = Mathf.Sin(idleClock * 0.37f) * (1f - moving);
            Quaternion lean = Quaternion.Euler(slope + rock + pose.pitch, 0f, bankNow + pose.roll + weight * 0.9f);
            Vector3 pivot = new Vector3(0f, coreRest.y, hindHip);
            Vector3 middle = coreRest + new Vector3(sway + weight * 0.12f, bob + breath * 0.035f * (1f - moving) + pose.lift + heightNow, pose.reach);
            Vector3 turned = pivot + Quaternion.Euler(pose.pitch, 0f, 0f) * (coreRest - pivot) - coreRest;
            drop = Mathf.Lerp(drop, Strain(middle + turned, lean), 1f - Mathf.Exp(-14f * dt));
            core.localPosition = middle + turned - Vector3.up * drop;
            core.localRotation = lean;
            float twist = Mathf.Sin(turn + 0.2f) * Mathf.Lerp(2.6f, 1.2f, trot) * moving * (1f - gallop);
            float curl = Mathf.Clamp(turnRate * 0.06f, -5f, 5f);
            float gather = Mathf.Sin(turn + 0.7f) * 9f * gallop * moving;
            hips.localRotation = Quaternion.Euler(gather, -twist - curl, twist * 0.8f);
            chest.localRotation = Quaternion.Euler(-gather * 0.7f + breath * 0.5f * (1f - moving), twist * 0.8f + curl, -twist * 0.7f);
        }

        float Strain(Vector3 place, Quaternion lean)
        {
            float need = 0f;
            Quaternion yaw = Quaternion.Euler(0f, root.eulerAngles.y, 0f);
            for (int i = 0; i < 4; i++)
            {
                Step step = steps[i];
                if (step.freed > 0.4f) continue;
                Vector3 hip = root.position + yaw * (place + lean * (step.hip - coreRest));
                float tall = step.reach * 0.985f + step.lowerRest.magnitude + 0.6f;
                Vector3 way = step.now - hip;
                float across = Flat(way);
                float allowed = Mathf.Sqrt(Mathf.Max(1f, tall * tall - across * across));
                need = Mathf.Max(need, hip.y - step.now.y - allowed);
            }
            return Mathf.Clamp(need, 0f, 2.4f);
        }

        void Neck(Vector3? focus, float pace, float turnRate, float dt)
        {
            float turn = cycle * Mathf.PI * 2f;
            float gallop = Mathf.InverseLerp(gallopAt * 0.75f, gallopAt * 1.25f, pace);
            float nod = Mathf.Lerp(Mathf.Sin(turn * 2f + 2.2f) * 3.4f, Mathf.Sin(turn + 1.9f) * 8f, gallop) * moving;
            float breath = Mathf.Sin(idleClock * 1.35f - 0.7f);
            float yaw = 0f;
            float pitch = 0f;
            if (focus.HasValue && pose.gaze > 0.01f)
            {
                Vector3 way = Quaternion.Inverse(Quaternion.Euler(0f, root.eulerAngles.y, 0f)) * (focus.Value - head.position);
                yaw = Mathf.Clamp(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -82f, 82f) * pose.gaze;
                pitch = Mathf.Clamp(-Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg - 24f, -26f, 26f) * pose.gaze;
            }
            else yaw = Mathf.Clamp(turnRate * 0.35f, -24f, 24f);
            gazeYaw = Mathf.Lerp(gazeYaw, yaw, 1f - Mathf.Exp(-3.2f * dt));
            gazePitch = Mathf.Lerp(gazePitch, pitch, 1f - Mathf.Exp(-3.2f * dt));
            float level = -(slope + pose.pitch * 0.55f);
            neckLow.localRotation = Quaternion.Euler(pose.neckLow + nod * 0.6f + breath * 0.7f + level * 0.45f, gazeYaw * 0.3f, -gazeYaw * 0.06f);
            neckHigh.localRotation = Quaternion.Euler(pose.neckHigh + nod * 0.55f + breath * 0.4f, gazeYaw * 0.3f, -gazeYaw * 0.05f);
            Quaternion goal = Quaternion.Euler(0f, root.eulerAngles.y + gazeYaw, 0f) * Quaternion.Euler(pose.head + gazePitch, 0f, bankNow * 0.6f + gazeYaw * 0.05f);
            headNow = headKnown ? Quaternion.Slerp(headNow, goal, 1f - Mathf.Exp(-Mathf.Max(7f, pose.sharpness * 1.4f) * dt)) : goal;
            headKnown = true;
            head.rotation = headNow;
            jaw.localRotation = Quaternion.Euler(pose.jaw + breath * 0.6f, 0f, 0f);
        }

        void Solve(int index, float pace)
        {
            Leg leg = legs[index];
            Step step = steps[index];
            float wanted = index == 0 ? pose.freed.x : index == 1 ? pose.freed.y : index == 2 ? pose.freed.z : pose.freed.w;
            step.freed = wanted;
            Quaternion yaw = Quaternion.Euler(0f, root.eulerAngles.y, 0f);
            Vector3 right = yaw * Vector3.right;
            Vector3 hip = leg.upper.position;
            Vector3 sole = step.now;
            float tilt = step.tilt;
            float fold = step.fold;
            if (step.freed > 0.001f)
            {
                Vector3 air = index == 0 ? pose.frontLeft : index == 1 ? pose.frontRight : pose.hind;
                Vector3 loose = frame.TransformPoint(leg.sole + air);
                sole = Vector3.Lerp(sole, loose, step.freed);
                fold = Mathf.Lerp(fold, pose.frontFold, step.freed);
                tilt = Mathf.Lerp(tilt, 30f * pose.frontFold, step.freed);
            }
            Vector3 way = sole - hip;
            Vector3 flat = Quaternion.Inverse(yaw) * way;
            float swept = Mathf.Atan2(flat.z - (leg.sole.z - step.hip.z), Mathf.Max(0.5f, -flat.y)) * Mathf.Rad2Deg;
            float bent = Mathf.Clamp01(1f - way.magnitude / (step.reach + step.lowerRest.magnitude));
            float shin = leg.front ? -swept * 0.86f + fold * 74f + bent * 38f : -swept * 0.8f - fold * 16f - bent * 44f;
            Quaternion lower = yaw * Quaternion.Euler(shin, 0f, 0f);
            Quaternion hoof = yaw * Quaternion.Euler(Mathf.Lerp(tilt, shin * 0.7f + tilt * 0.4f, step.raise > 0.05f || step.freed > 0.3f ? 0.6f : 0f), 0f, 0f);
            Vector3 ankle = sole - hoof * step.soleRest;
            Vector3 knee = ankle - lower * step.lowerRest;
            Vector3 line = knee - hip;
            float a = step.upperLength;
            float b = step.middleLength;
            float span = Mathf.Clamp(line.magnitude, Mathf.Abs(a - b) * 1.05f + 0.05f, (a + b) * 0.998f);
            Vector3 along = line.sqrMagnitude > 0.0001f ? line.normalized : Vector3.down;
            Vector3 pole = yaw * (leg.front ? Vector3.back : Vector3.forward);
            pole -= along * Vector3.Dot(pole, along);
            pole = pole.sqrMagnitude > 0.0001f ? pole.normalized : yaw * Vector3.up;
            float x = (a * a - b * b + span * span) / (2f * span);
            float h = Mathf.Sqrt(Mathf.Max(0f, a * a - x * x));
            Vector3 joint = hip + along * x + pole * h;
            Vector3 end = hip + along * span;
            Vector3 side = Vector3.Cross(along, pole);
            if (Vector3.Dot(side, right) < 0f) side = -side;
            leg.upper.rotation = Facing(joint - hip, side) * step.upperBack;
            leg.middle.rotation = Facing(end - joint, side) * step.middleBack;
            leg.lower.rotation = Quaternion.FromToRotation(lower * step.lowerRest, ankle - end) * lower;
            leg.hoof.rotation = hoof;
        }

        void Fringe(float pace, float dt)
        {
            if (idleClock > nextTwitch)
            {
                nextTwitch = idleClock + Random.Range(0.8f, 3.4f);
                twitch = 1f;
                twitchSide = Random.value < 0.5f ? -1 : 1;
            }
            twitch = Mathf.MoveTowards(twitch, 0f, dt * 3.2f);
            float flick = Mathf.Sin(twitch * Mathf.PI * 3f) * twitch * 26f;
            if (earLeft != null) earLeft.localRotation = Quaternion.Euler(0f, -pose.ears + (twitchSide < 0 ? flick : 0f), pose.ears * 0.4f);
            if (earRight != null) earRight.localRotation = Quaternion.Euler(0f, pose.ears - (twitchSide > 0 ? flick : 0f), -pose.ears * 0.4f);
            float swish = Mathf.Sin(idleClock * 2.6f) * 7f + Mathf.Sin(cycle * Mathf.PI * 4f) * 6f * moving;
            if (tail != null) tail.localRotation = Quaternion.Euler(-pose.tail - Mathf.Clamp01(pace / gallopAt) * 34f, swish, 0f);
        }
    }
}
