using System;
using UnityEngine;

namespace Ilhado
{
    public enum DragonWing : byte
    {
        Folded,
        Glide,
        Raised,
        Low,
        Mantle,
        Dive,
        Brake,
        Perch,
        Sprawl
    }

    public struct DragonPose
    {
        public Vector3 body;
        public Vector3 bodyTurn;
        public Vector3 chestTurn;
        public Vector3 hipsTurn;
        public Vector3 head;
        public Vector3 look;
        public float headRoll;
        public float neckRise;
        public float jaw;
        public float ribs;
        public DragonWing wing;
        public float wingSharp;
        public float flapSize;
        public float flapRate;
        public float cup;
        public float airFront;
        public float airBack;
        public float dangle;
        public float grip;
        public float claws;
        public float hold;
        public float tailLift;
        public float tailCurl;
        public float tailSway;
        public float tailStiff;
        public float sharp;
    }

    public class DragonRig : MonoBehaviour
    {
        public const int body = 0;
        public const int chest = 1;
        public const int hips = 2;
        public const int neck = 3;
        public const int neckCount = 7;
        public const int head = 10;
        public const int jaw = 11;
        public const int tail = 12;
        public const int tailCount = 12;
        public const int rib = 24;
        public const int sideStart = 26;
        public const int sideSize = 23;
        public const int boneCount = 72;
        const int arm = 0;
        const int thigh = 4;
        const int wing = 8;
        const int finger = 11;
        const int wingParts = 7;
        const int wingPoses = 9;
        const int curveSteps = 20;
        const float toeHeight = 0.42f;
        const float tailBend = 0.33f;

        public struct Foot
        {
            public Vector3 planted;
            public Quaternion turn;
            public Vector3 from;
            public Quaternion fromTurn;
            public float clock;
            public float span;
            public bool moving;
            public float lift;
            public bool seeded;
        }

        struct Spring3
        {
            public Vector3 value;
            public Vector3 speed;

            public void Step(Vector3 goal, float frequency, float damping, float dt)
            {
                speed += (frequency * frequency * (goal - value) - 2f * damping * frequency * speed) * dt;
                value += speed * dt;
            }

            public void Snap(Vector3 goal)
            {
                value = goal;
                speed = Vector3.zero;
            }
        }

        public Transform[] bones = new Transform[0];
        public Vector3[] pivots = new Vector3[0];
        public Transform frame;
        public Transform mouth;
        public Transform heart;
        public Vector3 mouthPoint = new Vector3(0f, 6.25f, 14.9f);
        public Vector3 heartPoint = new Vector3(0f, 4.85f, 4.6f);
        public Vector3[] homes = { new Vector3(-2.6f, 0f, 3.05f), new Vector3(2.6f, 0f, 3.05f), new Vector3(-2.5f, 0f, -3.35f), new Vector3(2.5f, 0f, -3.35f) };

        [NonSerialized] public readonly Foot[] feet = new Foot[4];
        [NonSerialized] public readonly Vector3[] grips = new Vector3[4];
        [NonSerialized] public Vector3 gripCenter;
        [NonSerialized] public Vector3 travel;
        [NonSerialized] public bool grounded = true;
        [NonSerialized] public Action<int, Vector3> stepped;

        readonly Vector3[] place = new Vector3[boneCount];
        readonly Quaternion[] turns = new Quaternion[boneCount];
        readonly Quaternion[] wingState = new Quaternion[wingParts * 2];
        readonly Quaternion[] wingBook = new Quaternion[wingPoses * wingParts * 2];
        readonly Vector2[] wingFlex = new Vector2[wingPoses];
        readonly Vector2[] wingCurl = new Vector2[wingPoses];
        readonly Vector3[] tailWay = new Vector3[tailCount];
        readonly Vector3[] curve = new Vector3[curveSteps + 1];
        readonly float[] marks = new float[curveSteps + 1];
        readonly float[] bend = new float[2];
        readonly float[] bendSpeed = new float[2];
        readonly Vector3[] lastTip = new Vector3[2];
        readonly Vector3[] wingUp = new Vector3[2];
        Spring3 bodySpring;
        Spring3 bodyTurnSpring;
        Spring3 chestSpring;
        Spring3 hipsSpring;
        Spring3 headSpring;
        Spring3 lookSpring;
        Vector2 flex;
        Vector2 curl;
        float jawAngle;
        float ribAngle;
        float neckRise = 0.55f;
        float flapPhase;
        float flapSize;
        float airFront;
        float airBack;
        float dangle;
        float gripShare;
        float holdShare;
        float slopePitch;
        float slopeLift;
        float leanRoll;
        float clock;
        bool ready;
        bool primed;

        public Vector3 WingLift(int side) => wingUp[side];
        public float flapPower { get; private set; }
        public float flapPose { get; private set; }
        public float airShare => Mathf.Min(airFront, airBack);
        public Quaternion chestTurn => frame.rotation * turns[chest];

        public static int SideBone(int side, int part) => sideStart + side * sideSize + part;

        public Vector3 BonePoint(int bone, Vector3 restPoint) => frame.TransformPoint(place[bone] + turns[bone] * (restPoint - pivots[bone]));

        public Vector3 BoneWay(int bone, Vector3 way) => frame.TransformDirection(turns[bone] * way);

        void Awake() => Prepare();

        public void Prepare()
        {
            if (ready || pivots.Length != boneCount) return;
            ready = true;
            for (int i = 0; i < boneCount; i++)
            {
                place[i] = pivots[i];
                turns[i] = Quaternion.identity;
            }
            Write(DragonWing.Folded, new Vector3(1.3f, 1.3f, -2.7f), new Vector3(0.55f, 0.15f, 4.5f), new Vector3(1f, 0.55f, 0f), new Vector3(0.02f, -1.5f, -3.4f), new Vector3(0f, -1.12f, -3.5f), new Vector3(-0.03f, -0.78f, -3.6f), new Vector3(-0.06f, -0.46f, -3.6f), new Vector2(7f, 9f), new Vector2(-6f, -14f));
            Write(DragonWing.Glide, new Vector3(3.2f, 0.8f, -1.1f), new Vector3(4.2f, 0.7f, 1.8f), new Vector3(0f, 1f, 0f), new Vector3(3.4f, 0.25f, -0.2f), new Vector3(2.7f, 0.05f, -2.8f), new Vector3(1.4f, -0.12f, -4.2f), new Vector3(-0.3f, -0.25f, -4.4f), new Vector2(5f, 7f), Vector2.zero);
            Write(DragonWing.Raised, new Vector3(2.3f, 2.7f, -0.9f), new Vector3(3.4f, 3f, 1.3f), new Vector3(-0.7f, 0.75f, -0.1f), new Vector3(2.3f, 2.7f, -0.3f), new Vector3(1.9f, 1.7f, -2.4f), new Vector3(1f, 0.7f, -3.9f), new Vector3(-0.1f, -0.2f, -4.4f), new Vector2(-4f, -6f), Vector2.zero);
            Write(DragonWing.Low, new Vector3(3f, -0.6f, -0.1f), new Vector3(3.6f, -1.9f, 2.4f), new Vector3(0.5f, 0.85f, 0.2f), new Vector3(2.6f, -2.2f, 1.2f), new Vector3(2.4f, -2f, -1.8f), new Vector3(1.4f, -1.3f, -3.8f), new Vector3(-0.1f, -0.7f, -4.4f), new Vector2(12f, 16f), Vector2.zero);
            Write(DragonWing.Mantle, new Vector3(2.4f, 2.4f, -0.2f), new Vector3(3.1f, 3.3f, 0.9f), new Vector3(-0.55f, 0.65f, -0.75f), new Vector3(2.6f, 2.4f, 0.2f), new Vector3(3.4f, 0.4f, -0.3f), new Vector3(2.9f, -1.6f, -0.6f), new Vector3(1.5f, -3f, -0.9f), new Vector2(-8f, -10f), Vector2.zero);
            Write(DragonWing.Dive, new Vector3(2.5f, 1f, -1.7f), new Vector3(3f, 0.4f, 3.1f), new Vector3(0.05f, 1f, 0f), new Vector3(1.5f, 0f, -3.2f), new Vector3(1f, -0.1f, -3.7f), new Vector3(0.5f, -0.2f, -4.1f), new Vector3(-0.15f, -0.25f, -4.4f), new Vector2(2f, 3f), new Vector2(-4f, -8f));
            Write(DragonWing.Brake, new Vector3(2.9f, 1.6f, 0.2f), new Vector3(3.9f, 1.7f, 1.2f), new Vector3(-0.25f, 0.8f, -0.5f), new Vector3(3.2f, 1.3f, 0.3f), new Vector3(2.8f, 0.3f, -2.1f), new Vector3(1.6f, -0.8f, -3.6f), new Vector3(-0.1f, -1.5f, -4f), new Vector2(9f, 13f), Vector2.zero);
            Write(DragonWing.Perch, new Vector3(2.2f, 1.9f, -1.6f), new Vector3(1.9f, 2.4f, 2.9f), new Vector3(0.75f, 0.6f, -0.25f), new Vector3(1.6f, -1.6f, -2.6f), new Vector3(1.05f, -1.5f, -3.1f), new Vector3(0.5f, -1.2f, -3.5f), new Vector3(0f, -0.85f, -3.7f), new Vector2(8f, 12f), new Vector2(-3f, -6f));
            Write(DragonWing.Sprawl, new Vector3(3.2f, -0.35f, -1.5f), new Vector3(4.4f, -0.95f, 0.6f), new Vector3(0.12f, 1f, 0f), new Vector3(3.1f, -0.35f, -1.4f), new Vector3(2.1f, -0.35f, -3.3f), new Vector3(0.9f, -0.35f, -4.2f), new Vector3(-0.5f, -0.35f, -4.3f), new Vector2(-2f, -4f), new Vector2(3f, 5f));
            for (int i = 0; i < wingState.Length; i++) wingState[i] = wingBook[(int)DragonWing.Folded * wingParts * 2 + i];
            flex = wingFlex[0];
            curl = wingCurl[0];
        }

        void Write(
            DragonWing pose,
            Vector3 armWay,
            Vector3 foreWay,
            Vector3 up,
            Vector3 first,
            Vector3 second,
            Vector3 third,
            Vector3 fourth,
            Vector2 flexing,
            Vector2 curling)
        {
            wingFlex[(int)pose] = flexing;
            wingCurl[(int)pose] = curling;
            for (int side = 0; side < 2; side++)
            {
                int start = SideBone(side, wing);
                int slot = ((int)pose * 2 + side) * wingParts;
                wingBook[slot] = Aim(armWay, up, pivots[start + 1] - pivots[start], side);
                wingBook[slot + 1] = Aim(foreWay, up, pivots[start + 2] - pivots[start + 1], side);
                wingBook[slot + 2] = wingBook[slot + 1];
                for (int k = 0; k < 4; k++)
                {
                    int bone = SideBone(side, finger + k * 3);
                    wingBook[slot + 3 + k] = Aim(k == 0 ? first : k == 1 ? second : k == 2 ? third : fourth, up, pivots[bone + 1] - pivots[bone], side);
                }
            }
        }

        static Quaternion Aim(Vector3 way, Vector3 up, Vector3 rest, int side)
        {
            if (side == 0)
            {
                way.x = -way.x;
                up.x = -up.x;
            }
            return Quaternion.LookRotation(way, up) * Quaternion.Inverse(Quaternion.LookRotation(rest, Vector3.up));
        }

        public void Drive(in DragonPose pose, float dt)
        {
            Prepare();
            if (!ready || frame == null) return;
            clock += dt;
            if (!primed)
            {
                primed = true;
                bodySpring.Snap(pose.body);
                bodyTurnSpring.Snap(pose.bodyTurn);
                headSpring.Snap(pose.head);
                lookSpring.Snap(pose.look);
                for (int i = 0; i < tailCount; i++) tailWay[i] = frame.TransformDirection(Vector3.back);
            }
            float sharp = pose.sharp > 0f ? pose.sharp : 6f;
            int turnsPerStep = dt > 0.034f ? Mathf.Min(6, Mathf.CeilToInt(dt / 0.034f)) : 1;
            float slice = Mathf.Min(dt, 0.2f) / turnsPerStep;
            for (int i = 0; i < turnsPerStep; i++)
            {
                bodySpring.Step(pose.body, sharp, 0.78f, slice);
                bodyTurnSpring.Step(pose.bodyTurn, sharp, 0.8f, slice);
                chestSpring.Step(pose.chestTurn, sharp, 0.8f, slice);
                hipsSpring.Step(pose.hipsTurn, sharp, 0.8f, slice);
                headSpring.Step(pose.head, sharp * 1.15f, 0.72f, slice);
                lookSpring.Step(pose.look, sharp * 1.3f, 0.85f, slice);
            }
            float ease = 1f - Mathf.Exp(-sharp * 1.4f * dt);
            jawAngle = Mathf.Lerp(jawAngle, pose.jaw, 1f - Mathf.Exp(-14f * dt));
            ribAngle = Mathf.Lerp(ribAngle, pose.ribs, ease);
            neckRise = Mathf.Lerp(neckRise, pose.neckRise, ease);
            airFront = Mathf.MoveTowards(airFront, pose.airFront, dt * 3.4f);
            airBack = Mathf.MoveTowards(airBack, pose.airBack, dt * 3.4f);
            dangle = Mathf.MoveTowards(dangle, pose.dangle, dt * 2.6f);
            gripShare = Mathf.MoveTowards(gripShare, pose.grip, dt * 2.4f);
            holdShare = Mathf.MoveTowards(holdShare, pose.hold, dt * 7f);
            StepFeet(dt);
            Trunk();
            Neck();
            Tail(pose, dt);
            for (int side = 0; side < 2; side++)
            {
                Wing(side, pose, dt);
                Leg(side, true, pose);
                Leg(side, false, pose);
                turns[rib + side] = turns[chest] * Quaternion.Euler(0f, (side == 0 ? -1f : 1f) * ribAngle, 0f);
                place[rib + side] = Follow(chest, rib + side);
            }
            flapPhase = Mathf.Repeat(flapPhase + pose.flapRate * dt * Mathf.PI * 2f, Mathf.PI * 2f);
            flapSize = Mathf.Lerp(flapSize, pose.flapSize, 1f - Mathf.Exp(-5f * dt));
            for (int i = 0; i < boneCount; i++) bones[i].SetLocalPositionAndRotation(place[i], turns[i]);
            if (mouth != null) mouth.SetLocalPositionAndRotation(place[head] + turns[head] * (mouthPoint - pivots[head]), turns[head]);
            if (heart != null) heart.SetLocalPositionAndRotation(place[chest] + turns[chest] * (heartPoint - pivots[chest]), turns[chest]);
        }

        public void Jolt(Vector3 bodyKick, Vector3 turnKick, Vector3 headKick)
        {
            bodySpring.speed += bodyKick;
            bodyTurnSpring.speed += turnKick;
            headSpring.speed += headKick;
        }

        public void RestartFlap(float phase) => flapPhase = phase;

        Vector3 Follow(int parent, int child) => place[parent] + turns[parent] * (pivots[child] - pivots[parent]);

        void Trunk()
        {
            float hold = 1f - Mathf.Max(airFront, airBack) * 0.999f;
            Quaternion slope = Quaternion.Euler(slopePitch * hold, 0f, leanRoll * hold);
            turns[body] = slope * Quaternion.Euler(bodyTurnSpring.value);
            place[body] = pivots[body] + bodySpring.value + Vector3.up * (slopeLift * hold);
            turns[chest] = turns[body] * Quaternion.Euler(chestSpring.value);
            place[chest] = Follow(body, chest);
            turns[hips] = turns[body] * Quaternion.Euler(hipsSpring.value);
            place[hips] = Follow(body, hips);
        }

        void Neck()
        {
            Vector3 start = Follow(chest, neck);
            Vector3 ahead = turns[chest] * new Vector3(0f, neckRise, 1f).normalized;
            Vector3 look = lookSpring.value.sqrMagnitude > 0.001f ? lookSpring.value.normalized : Vector3.forward;
            float length = (pivots[head] - pivots[neck]).magnitude;
            Vector3 way = headSpring.value - start;
            float span = Mathf.Clamp(way.magnitude, length * 0.42f, length * 0.965f);
            Vector3 end = start + (way.sqrMagnitude > 0.001f ? way.normalized : Vector3.forward) * span;
            float size = length;
            for (int pass = 0; pass < 6; pass++)
            {
                float total = Trace(start, ahead * size, end, look * size);
                size *= Mathf.Pow(length / Mathf.Max(0.1f, total), 1.5f);
                size = Mathf.Clamp(size, 0.5f, length * 4f);
            }
            Vector3 up = turns[chest] * Vector3.up;
            int cursor = 0;
            Vector3 from = start;
            for (int i = 0; i < neckCount; i++)
            {
                float mark = marks[curveSteps] * (i + 1) / neckCount;
                while (cursor < curveSteps - 1 && marks[cursor + 1] < mark) cursor++;
                Vector3 to = Vector3.Lerp(curve[cursor], curve[cursor + 1], Mathf.InverseLerp(marks[cursor], marks[cursor + 1], mark));
                Vector3 line = to - from;
                Vector3 axis = line.sqrMagnitude > 0.0001f ? line.normalized : look;
                up = Vector3.ProjectOnPlane(up, axis);
                up = up.sqrMagnitude > 0.0001f ? up.normalized : Vector3.up;
                place[neck + i] = from;
                turns[neck + i] = Quaternion.LookRotation(axis, up);
                from = to;
            }
            Vector3 crest = Vector3.ProjectOnPlane(Vector3.Lerp(up, Vector3.up, 0.75f), look);
            place[head] = from;
            turns[head] = Quaternion.LookRotation(look, crest.sqrMagnitude > 0.01f ? crest : up) * Quaternion.Euler(0f, 0f, bodyTurnSpring.value.z * -0.35f);
            turns[jaw] = turns[head] * Quaternion.Euler(jawAngle, 0f, 0f);
            place[jaw] = Follow(head, jaw);
        }

        float Trace(Vector3 a, Vector3 aWay, Vector3 b, Vector3 bWay)
        {
            float total = 0f;
            curve[0] = a;
            marks[0] = 0f;
            for (int i = 1; i <= curveSteps; i++)
            {
                float t = i / (float)curveSteps;
                float t2 = t * t;
                float t3 = t2 * t;
                curve[i] = a * (2f * t3 - 3f * t2 + 1f) + aWay * (t3 - 2f * t2 + t) + b * (3f * t2 - 2f * t3) + bWay * (t3 - t2);
                total += Vector3.Distance(curve[i], curve[i - 1]);
                marks[i] = total;
            }
            return total;
        }

        void Tail(in DragonPose pose, float dt)
        {
            Quaternion worldTurn = frame.rotation;
            Quaternion lead = worldTurn * turns[hips];
            Vector3 at = frame.TransformPoint(Follow(hips, tail));
            Quaternion back = Quaternion.Inverse(worldTurn);
            float swayClock = clock * 1.35f;
            float stiff = pose.tailStiff > 0f ? pose.tailStiff : 1f;
            for (int i = 0; i < tailCount; i++)
            {
                float share = i / (tailCount - 1f);
                float lift = pose.tailLift * (1f - share * 1.9f);
                float swing = pose.tailCurl + Mathf.Sin(swayClock - i * 0.42f) * pose.tailSway * (0.35f + share);
                Quaternion wanted = lead * Quaternion.Euler(lift + Mathf.Sin(swayClock * 0.7f - i * 0.5f) * pose.tailSway * 0.3f, swing, 0f);
                Vector3 goal = wanted * Vector3.back;
                float rate = Mathf.Lerp(17f, 6.5f, share) * stiff;
                Vector3 way = Vector3.Slerp(tailWay[i], goal, 1f - Mathf.Exp(-rate * dt));
                way = Vector3.RotateTowards(lead * Vector3.back, way, i == 0 ? 0.7f : tailBend, 0f);
                float length = i < tailCount - 1 ? pivots[tail + i].z - pivots[tail + i + 1].z : 1.25f;
                if (grounded && i > 1)
                {
                    Vector3 end = at + way * length;
                    float floor = BossWorld.TerrainHeight(end) + Mathf.Lerp(0.95f, 0.42f, share);
                    if (end.y < floor)
                    {
                        end.y = floor;
                        way = (end - at).normalized;
                    }
                }
                tailWay[i] = way;
                Vector3 up = Vector3.ProjectOnPlane(lead * Vector3.up, way);
                Quaternion turned = Quaternion.LookRotation(-way, up.sqrMagnitude > 0.001f ? up : Vector3.up);
                place[tail + i] = frame.InverseTransformPoint(at);
                turns[tail + i] = back * turned;
                at += way * length;
                lead = turned;
            }
        }

        void Wing(int side, in DragonPose pose, float dt)
        {
            float sign = side == 0 ? -1f : 1f;
            int slot = ((int)pose.wing * 2 + side) * wingParts;
            float rate = pose.wingSharp > 0f ? pose.wingSharp : 5f;
            for (int i = 0; i < wingParts; i++)
            {
                float late = i == 0 ? 1.15f : i < 3 ? 1f : 0.82f;
                wingState[side * wingParts + i] = Quaternion.Slerp(wingState[side * wingParts + i], wingBook[slot + i], 1f - Mathf.Exp(-rate * late * dt));
            }
            if (side == 0)
            {
                float slow = 1f - Mathf.Exp(-rate * dt);
                flex = Vector2.Lerp(flex, wingFlex[(int)pose.wing], slow);
                curl = Vector2.Lerp(curl, wingCurl[(int)pose.wing], slow);
            }
            float phase = flapPhase - 0.35f * Mathf.Sin(flapPhase);
            float beat = Mathf.Sin(phase);
            float push = -Mathf.Cos(phase);
            float first = flapSize * beat;
            float second = flapSize * 1.22f * Mathf.Sin(phase - 0.42f);
            float third = flapSize * 1.38f * Mathf.Sin(phase - 0.92f);
            float upstroke = Mathf.Clamp01(-push) * Mathf.Clamp01(flapSize / 30f);
            flapPower = Mathf.Clamp01(push) * Mathf.Clamp01(flapSize / 34f);
            flapPose = beat;
            int longest = SideBone(side, finger + 3);
            Quaternion reach = Quaternion.AngleAxis(third * sign, Vector3.forward) * wingState[side * wingParts + 4];
            Vector3 tip = reach * (pivots[longest + 1] - pivots[longest]).normalized;
            float speed = dt > 0f && lastTip[side].sqrMagnitude > 0.5f ? Mathf.Clamp(Vector3.Dot(tip - lastTip[side], reach * Vector3.up) / dt * Mathf.Rad2Deg, -700f, 700f) : 0f;
            lastTip[side] = tip;
            float slack = Mathf.Clamp(speed * 0.045f, -19f, 19f) + pose.cup;
            bendSpeed[side] += (170f * (slack - bend[side]) - 15f * bendSpeed[side]) * Mathf.Min(dt, 0.03f);
            bend[side] += bendSpeed[side] * Mathf.Min(dt, 0.03f);
            int start = SideBone(side, wing);
            Quaternion trunk = turns[chest];
            turns[start] = trunk * Quaternion.AngleAxis(first * sign, Vector3.forward) * wingState[side * wingParts];
            place[start] = Follow(chest, start);
            turns[start + 1] = trunk * Quaternion.AngleAxis(second * sign, Vector3.forward) * Quaternion.AngleAxis(upstroke * 16f * sign, Vector3.up) * wingState[side * wingParts + 1];
            place[start + 1] = Follow(start, start + 1);
            turns[start + 2] = turns[start + 1];
            place[start + 2] = Follow(start + 1, start + 2);
            Quaternion hand = trunk * Quaternion.AngleAxis(third * sign, Vector3.forward);
            for (int k = 0; k < 4; k++)
            {
                int bone = SideBone(side, finger + k * 3);
                Vector3 rest = pivots[bone + 1] - pivots[bone];
                Vector3 axis = Vector3.Cross(Vector3.up, rest).normalized;
                float gather = upstroke * (18f - 5f * k) * sign;
                Quaternion turn = hand * wingState[side * wingParts + 3 + k] * Quaternion.AngleAxis(gather, Vector3.up) * Quaternion.AngleAxis(bend[side] * 0.35f, axis);
                turns[bone] = turn;
                place[bone] = place[start + 2];
                turn = turn * Quaternion.AngleAxis(flex.x + bend[side] * 0.7f, axis) * Quaternion.AngleAxis(curl.x * sign, Vector3.up);
                turns[bone + 1] = turn;
                place[bone + 1] = Follow(bone, bone + 1);
                turn = turn * Quaternion.AngleAxis(flex.y + bend[side], axis) * Quaternion.AngleAxis(curl.y * sign, Vector3.up);
                turns[bone + 2] = turn;
                place[bone + 2] = Follow(bone + 1, bone + 2);
            }
            int middle = SideBone(side, finger + 3);
            wingUp[side] = frame.TransformDirection(turns[middle] * Vector3.up) * Mathf.Clamp(-speed * 0.0038f + pose.cup * 0.035f, -0.95f, 0.95f);
        }

        void StepFeet(float dt)
        {
            Vector3 level = frame.parent != null ? frame.parent.position : frame.position;
            Transform root = transform;
            float speed = new Vector2(travel.x, travel.z).magnitude;
            int raised = 0;
            int walking = -1;
            for (int i = 0; i < 4; i++)
            {
                if (!feet[i].moving) continue;
                raised++;
                walking = i;
            }
            float total = 0f;
            for (int i = 0; i < 4; i++)
            {
                Foot foot = feet[i];
                float air = i < 2 ? airFront : airBack;
                Vector3 home = root.TransformPoint(homes[i]);
                Vector3 goal = home + new Vector3(travel.x, 0f, travel.z) * Mathf.Lerp(0.18f, 0.3f, speed / 6f);
                goal.y = SoleHeight(goal, root.position.y);
                Quaternion turn = Quaternion.Euler(0f, root.eulerAngles.y, 0f);
                if (!foot.seeded || air > 0.6f || !grounded)
                {
                    foot.planted = new Vector3(home.x, SoleHeight(home, root.position.y), home.z);
                    foot.turn = turn;
                    foot.moving = false;
                    foot.lift = 0f;
                    foot.seeded = true;
                    feet[i] = foot;
                    continue;
                }
                if (foot.moving)
                {
                    foot.clock += dt;
                    float t = Mathf.Clamp01(foot.clock / foot.span);
                    float ease = t * t * (3f - 2f * t);
                    foot.planted = Vector3.Lerp(foot.from, goal, ease);
                    foot.lift = Mathf.Sin(Mathf.Pow(t, 0.8f) * Mathf.PI) * (0.75f + 0.12f * speed);
                    foot.turn = Quaternion.Slerp(foot.fromTurn, turn, ease);
                    if (t >= 1f)
                    {
                        foot.moving = false;
                        foot.lift = 0f;
                        foot.planted = goal;
                        feet[i] = foot;
                        stepped?.Invoke(i, goal);
                        continue;
                    }
                }
                else
                {
                    float gap = new Vector2(foot.planted.x - goal.x, foot.planted.z - goal.z).magnitude;
                    float limit = speed > 0.6f ? 1.75f : 0.85f;
                    bool paired = raised == 0 || raised == 1 && walking == 3 - i && feet[walking].clock < feet[walking].span * 0.55f;
                    bool urgent = gap > 3.4f && !feet[i ^ 1].moving;
                    if (gap > limit && (paired || urgent) || Quaternion.Angle(foot.turn, turn) > 34f && paired)
                    {
                        foot.moving = true;
                        foot.clock = 0f;
                        foot.span = Mathf.Lerp(0.56f, 0.32f, speed / 5.5f);
                        foot.from = foot.planted;
                        foot.fromTurn = foot.turn;
                        raised++;
                        walking = i;
                    }
                }
                feet[i] = foot;
                total += foot.lift * (i % 2 == 0 ? 1f : -1f);
            }
            float fore = (feet[0].planted.y + feet[1].planted.y) * 0.5f - level.y;
            float hind = (feet[2].planted.y + feet[3].planted.y) * 0.5f - level.y;
            float blend = 1f - Mathf.Exp(-7f * dt);
            slopePitch = Mathf.Lerp(slopePitch, Mathf.Clamp(-Mathf.Atan2(fore - hind, 6.4f) * Mathf.Rad2Deg, -24f, 24f), blend);
            slopeLift = Mathf.Lerp(slopeLift, Mathf.Clamp((fore + hind) * 0.5f, -1.4f, 1.4f), blend);
            leanRoll = Mathf.Lerp(leanRoll, Mathf.Clamp(total * 1.6f, -4f, 4f), blend);
        }

        static float SoleHeight(Vector3 point, float level)
        {
            float floor = BossWorld.TerrainHeight(point);
            point.y = level;
            if (BossWorld.TryElevated(point, 1.5f, floor, out float raised)) floor = raised;
            return Mathf.Clamp(floor, level - 2.2f, level + 2.2f);
        }

        void Leg(int side, bool fore, in DragonPose pose)
        {
            float sign = side == 0 ? -1f : 1f;
            int upper = SideBone(side, fore ? arm : thigh);
            int foot = fore ? side : side + 2;
            int owner = fore ? chest : hips;
            float air = fore ? airFront : airBack;
            Vector3 toeRest = pivots[upper + 3];
            Vector3 ankleRest = pivots[upper + 2];
            Foot step = feet[foot];
            Quaternion toeTurn = Quaternion.Inverse(frame.rotation) * step.turn;
            float swing = step.moving ? Mathf.Sin(Mathf.Clamp01(step.clock / step.span) * Mathf.PI) : 0f;
            toeTurn *= Quaternion.Euler(swing * 26f, 0f, 0f);
            Vector3 toe = frame.InverseTransformPoint(step.planted + Vector3.up * (step.lift + toeHeight));
            Vector3 ankle = toe + toeTurn * (ankleRest - toeRest);
            if (air > 0.001f)
            {
                Vector3 tucked = fore ? new Vector3(sign * 1.75f, 3.5f, 4.1f) : new Vector3(sign * 1.75f, 3.7f, -6.1f);
                Vector3 loose = fore ? new Vector3(sign * 2.3f, 1.9f, 3.1f) : new Vector3(sign * 2.35f, 1.6f, -4.6f);
                Vector3 strike = fore ? new Vector3(sign * 2.35f, 1.75f, 5.1f) : new Vector3(sign * 2.2f, 2.2f, -5.1f);
                Vector3 hang = Vector3.Lerp(Vector3.Lerp(tucked, loose, dangle), strike, pose.claws);
                float drift = Mathf.Sin(clock * 2.1f + foot * 1.7f) * 0.14f;
                Vector3 free = place[owner] + turns[owner] * (hang + new Vector3(0f, drift, drift * 0.5f) - pivots[owner]);
                Quaternion freeTurn = turns[owner] * Quaternion.Euler(fore ? Mathf.Lerp(64f, 24f, pose.claws) : Mathf.Lerp(82f, 52f, dangle), 0f, 0f);
                if (fore && holdShare > 0.001f)
                {
                    float squeeze = Mathf.Sin(clock * 3.1f) * 0.05f;
                    Vector3 clasp = place[owner] + turns[owner] * (new Vector3(sign * (1.28f + squeeze), 2.7f, 6.45f) - pivots[owner]);
                    free = Vector3.Lerp(free, clasp, holdShare);
                    freeTurn = Quaternion.Slerp(freeTurn, turns[owner] * Quaternion.Euler(0f, 0f, sign * -80f) * Quaternion.Euler(22f, 0f, 0f), holdShare);
                }
                ankle = Vector3.Lerp(ankle, free, air);
                toeTurn = Quaternion.Slerp(toeTurn, freeTurn, air);
                toe = ankle + toeTurn * (toeRest - ankleRest);
            }
            if (gripShare > 0.001f)
            {
                Vector3 hold = frame.InverseTransformPoint(grips[foot]);
                Vector3 inward = frame.InverseTransformPoint(new Vector3(gripCenter.x, grips[foot].y, gripCenter.z)) - hold;
                Vector3 climb = Vector3.ProjectOnPlane(turns[owner] * Vector3.forward, inward);
                Quaternion holdTurn = Quaternion.LookRotation(climb.sqrMagnitude > 0.01f ? climb : Vector3.up, -inward);
                toe = Vector3.Lerp(toe, hold - inward.normalized * toeHeight, gripShare);
                toeTurn = Quaternion.Slerp(toeTurn, holdTurn, gripShare);
                ankle = toe + toeTurn * (ankleRest - toeRest);
            }
            Vector3 pole = turns[owner] * (fore ? new Vector3(sign * 0.35f, 0.1f, -1f) : new Vector3(sign * 0.4f, 0.2f, 1f));
            ankle = Reach(upper, owner, ankle, pole);
            toe = ankle + toeTurn * (toeRest - ankleRest);
            place[upper + 2] = ankle;
            turns[upper + 2] = toeTurn;
            place[upper + 3] = toe;
            turns[upper + 3] = toeTurn * Quaternion.Euler(Mathf.Max(air * (1f - pose.claws) * 24f, swing * 14f) + (fore ? holdShare * 30f : 0f), 0f, 0f);
        }

        Vector3 Reach(int upper, int owner, Vector3 goal, Vector3 pole)
        {
            Vector3 origin = Follow(owner, upper);
            Vector3 restUpper = pivots[upper + 1] - pivots[upper];
            Vector3 restLower = pivots[upper + 2] - pivots[upper + 1];
            float first = restUpper.magnitude;
            float second = restLower.magnitude;
            Vector3 way = goal - origin;
            float distance = Mathf.Clamp(way.magnitude, Mathf.Abs(first - second) + 0.08f, (first + second) * 0.992f);
            way = way.sqrMagnitude > 0.0001f ? way.normalized : Vector3.down;
            Vector3 aside = Vector3.ProjectOnPlane(pole, way);
            aside = aside.sqrMagnitude > 0.0001f ? aside.normalized : Vector3.forward;
            float cos = Mathf.Clamp((first * first + distance * distance - second * second) / (2f * first * distance), -1f, 1f);
            Vector3 knee = origin + way * (first * cos) + aside * (first * Mathf.Sqrt(1f - cos * cos));
            Vector3 end = origin + way * distance;
            Vector3 whole = (restUpper + restLower).normalized;
            Vector3 restOut = Vector3.ProjectOnPlane(restUpper, whole).normalized;
            place[upper] = origin;
            turns[upper] = Quaternion.LookRotation(knee - origin, aside) * Quaternion.Inverse(Quaternion.LookRotation(restUpper, restOut));
            place[upper + 1] = knee;
            turns[upper + 1] = Quaternion.LookRotation(end - knee, aside) * Quaternion.Inverse(Quaternion.LookRotation(restLower, restOut));
            return end;
        }
    }
}
