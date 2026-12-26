using UnityEngine;

namespace Ilhado
{
    public static partial class MeleeMoves
    {
        public struct Frame
        {
            public Vector3 grip;
            public Quaternion rotation;
            public Vector3 rightElbow;
            public Vector3 leftElbow;
            public float turn;
            public float lean;
            public float hips;
            public float step;
            public float support;
            public float slide;
            public float weight;
            public float spin;
            public bool both;
            public bool body;
        }

        public static Frame Pose(float x, float y, float z, float lift, float yaw, float roll) => new Frame { grip = new Vector3(x, y, z), rotation = Quaternion.Euler(-lift, yaw, roll) };

        public static Frame Blend(Frame a, Frame b, float k) => Curve(a, b, Vector3.zero, k, k);

        public static Frame Curve(Frame a, Frame b, Vector3 bow, float move, float turn)
        {
            return new Frame
            {
                grip = Vector3.LerpUnclamped(a.grip, b.grip, move) + bow * (4f * move * (1f - move)),
                rotation = Quaternion.SlerpUnclamped(a.rotation, b.rotation, turn),
                rightElbow = Vector3.LerpUnclamped(a.rightElbow, b.rightElbow, move),
                leftElbow = Vector3.LerpUnclamped(a.leftElbow, b.leftElbow, move),
                turn = Mathf.LerpUnclamped(a.turn, b.turn, move),
                lean = Mathf.LerpUnclamped(a.lean, b.lean, move),
                hips = Mathf.LerpUnclamped(a.hips, b.hips, move),
                step = Mathf.LerpUnclamped(a.step, b.step, move),
                support = Mathf.LerpUnclamped(a.support, b.support, move),
                slide = Mathf.LerpUnclamped(a.slide, b.slide, move),
                weight = Mathf.LerpUnclamped(a.weight, b.weight, move),
                spin = Mathf.LerpUnclamped(a.spin, b.spin, move),
                both = a.both || b.both,
                body = a.body || b.body
            };
        }

        public static Frame Land(Frame frame, float edge, float length, Vector3 target)
        {
            frame.grip = target - frame.rotation * new Vector3(0f, -edge, length + frame.slide);
            return frame;
        }
    }

    public struct MeleeGlide
    {
        Vector3 grip;
        Vector3 gripSpeed;
        Vector3 turn;
        Vector3 turnSpeed;
        Vector3 right;
        Vector3 rightSpeed;
        Vector3 left;
        Vector3 leftSpeed;
        Vector4 body;
        Vector4 bodySpeed;
        Vector3 hold;
        Vector3 holdSpeed;
        MeleeMoves.Frame last;
        Vector3 lastGripSpeed;
        Vector3 lastTurnSpeed;
        bool ready;

        public void Snap(MeleeMoves.Frame frame)
        {
            this = default;
            last = frame;
            ready = true;
        }

        public void Catch(MeleeMoves.Frame target, float momentum = 1f)
        {
            if (!ready) return;
            grip = last.grip - target.grip;
            gripSpeed = Vector3.ClampMagnitude(lastGripSpeed * momentum, 3.2f);
            turn = Turn(last.rotation * Quaternion.Inverse(target.rotation));
            turnSpeed = Vector3.ClampMagnitude(lastTurnSpeed * momentum, 16f);
            right = last.rightElbow - target.rightElbow;
            left = last.leftElbow - target.leftElbow;
            rightSpeed = leftSpeed = Vector3.zero;
            body = new Vector4(last.turn - target.turn, last.lean - target.lean, last.hips - target.hips, last.step - target.step);
            bodySpeed = Vector4.zero;
            hold = new Vector3(last.support - target.support, last.slide - target.slide, last.weight - target.weight);
            holdSpeed = Vector3.zero;
        }

        public void Throw(float pace, float spring)
        {
            gripSpeed = grip * (-pace * spring);
            turnSpeed = turn * (-pace * spring * 1.08f);
        }

        public MeleeMoves.Frame Ease(MeleeMoves.Frame target, float pace, float dt)
        {
            Calm(ref grip, ref gripSpeed, pace, dt);
            Calm(ref turn, ref turnSpeed, pace, dt);
            Calm(ref right, ref rightSpeed, pace, dt);
            Calm(ref left, ref leftSpeed, pace, dt);
            Calm(ref hold, ref holdSpeed, pace, dt);
            float fade = Mathf.Exp(-pace * dt);
            Vector4 pull = (bodySpeed + body * pace) * dt;
            body = (body + pull) * fade;
            bodySpeed = (bodySpeed - pull * pace) * fade;
            MeleeMoves.Frame frame = target;
            frame.grip += grip;
            float angle = turn.magnitude;
            if (angle > 0.0001f) frame.rotation = Quaternion.AngleAxis(angle * Mathf.Rad2Deg, turn / angle) * frame.rotation;
            frame.rightElbow += right;
            frame.leftElbow += left;
            frame.turn += body.x;
            frame.lean += body.y;
            frame.hips += body.z;
            frame.step += body.w;
            frame.support += hold.x;
            frame.slide += hold.y;
            frame.weight = Mathf.Clamp01(frame.weight + hold.z);
            if (ready && dt > 0.0001f)
            {
                lastGripSpeed = (frame.grip - last.grip) / dt;
                lastTurnSpeed = Turn(frame.rotation * Quaternion.Inverse(last.rotation)) / dt;
            }
            last = frame;
            ready = true;
            return frame;
        }

        static void Calm(ref Vector3 value, ref Vector3 speed, float pace, float dt)
        {
            float fade = Mathf.Exp(-pace * dt);
            Vector3 pull = (speed + value * pace) * dt;
            value = (value + pull) * fade;
            speed = (speed - pull * pace) * fade;
        }

        static Vector3 Turn(Quaternion delta)
        {
            if (delta.w < 0f) delta = new Quaternion(-delta.x, -delta.y, -delta.z, -delta.w);
            var axis = new Vector3(delta.x, delta.y, delta.z);
            float sine = axis.magnitude;
            return sine < 0.00001f ? Vector3.zero : axis * (2f * Mathf.Atan2(sine, delta.w) / sine);
        }
    }
}
