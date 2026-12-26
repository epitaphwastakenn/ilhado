using UnityEngine;

namespace Ilhado
{
    public sealed class MeleeFists
    {
        public struct Hand
        {
            public Vector3 position;
            public Vector3 elbow;
            public float roll;

            public Hand(float x, float y, float z, float elbowX, float elbowY, float elbowZ, float roll)
            {
                position = new Vector3(x, y, z);
                elbow = new Vector3(elbowX, elbowY, elbowZ);
                this.roll = roll;
            }

            public static Hand Mix(Hand a, Hand b, float k) => new Hand { position = Vector3.LerpUnclamped(a.position, b.position, k), elbow = Vector3.LerpUnclamped(a.elbow, b.elbow, k), roll = Mathf.LerpUnclamped(a.roll, b.roll, k) };

            public Hand Side(int side) => new Hand { position = new Vector3(position.x * side, position.y, position.z), elbow = new Vector3(elbow.x * side, elbow.y, elbow.z), roll = roll * side };

            public void Solve(int side, out Quaternion palm, out Quaternion forearm)
            {
                Vector3 ahead = (position - elbow).normalized;
                palm = Quaternion.LookRotation(ahead, Vector3.up) * Quaternion.Euler(0f, 0f, roll);
                Vector3 drawn = CharacterLook.viewElbow;
                drawn.x *= side;
                forearm = Quaternion.FromToRotation(drawn, new Vector3(0f, -0.06f, -1f));
            }
        }

        struct Glide
        {
            Vector3 position;
            Vector3 speed;
            Vector3 elbow;
            Vector3 elbowSpeed;
            float roll;
            float rollSpeed;
            public Hand last;

            public void Catch(Hand target)
            {
                position = last.position - target.position;
                elbow = last.elbow - target.elbow;
                roll = last.roll - target.roll;
                speed = elbowSpeed = Vector3.zero;
                rollSpeed = 0f;
            }

            public Hand Ease(Hand target, float pace, float dt)
            {
                float fade = Mathf.Exp(-pace * dt);
                Vector3 pull = (speed + position * pace) * dt;
                position = (position + pull) * fade;
                speed = (speed - pull * pace) * fade;
                pull = (elbowSpeed + elbow * pace) * dt;
                elbow = (elbow + pull) * fade;
                elbowSpeed = (elbowSpeed - pull * pace) * fade;
                float turn = (rollSpeed + roll * pace) * dt;
                roll = (roll + turn) * fade;
                rollSpeed = (rollSpeed - turn * pace) * fade;
                last = new Hand { position = target.position + position, elbow = target.elbow + elbow, roll = target.roll + roll };
                return last;
            }
        }

        const float windShare = 0.36f;
        const float stayShare = 0.12f;

        static readonly Hand down = new Hand(0.2f, -0.46f, 0.22f, 0.3f, -0.7f, 0f, -20f);
        static readonly Hand lead = new Hand(0.118f, -0.108f, 0.415f, 0.235f, -0.42f, 0.13f, -28f);
        static readonly Hand rear = new Hand(0.142f, -0.126f, 0.365f, 0.27f, -0.42f, 0.08f, -24f);
        static readonly Hand cocked = new Hand(0.185f, -0.15f, 0.29f, 0.33f, -0.34f, -0.08f, -6f);
        static readonly Hand thrown = new Hand(0.016f, -0.032f, 0.6f, 0.2f, -0.24f, 0.2f, 84f);
        static readonly Hand past = new Hand(-0.012f, -0.05f, 0.62f, 0.17f, -0.23f, 0.22f, 92f);
        static readonly Hand cover = new Hand(0.1f, -0.1f, 0.35f, 0.22f, -0.38f, 0.1f, -34f);

        public Hand right;
        public Hand left;
        public float strain { get; private set; }

        Glide rightGlide;
        Glide leftGlide;
        int serial = -1;
        int stage = -1;
        bool shown;
        bool raised;
        float clock;

        public void Forget()
        {
            shown = false;
            stage = -1;
        }

        public void Step(MeleeSwing swing, int hand, bool up, float dt)
        {
            clock += dt;
            float wind = swing.contact * windShare;
            float stay = swing.contact + swing.length * stayShare;
            int now = !swing.active || hand < 0 ? 0 : swing.elapsed < wind ? 1 : swing.elapsed < stay ? 2 : 3;
            Hand punch = now == 1 ? cocked : now == 2 ? Drive(swing, wind, stay) : hand == 1 || !up ? rear : lead;
            Hand other = now == 1 || now == 2 ? cover : hand == 1 ? lead : rear;
            if (!up) punch = other = down;
            float breath = Mathf.Sin(clock * 2.6f) * 0.004f;
            if (now == 0 || now == 3) punch.position.y += breath;
            other.position.y -= breath;
            if (!shown)
            {
                shown = true;
                rightGlide.last = down;
                leftGlide.last = down.Side(-1);
                serial = swing.serial - 1;
            }
            bool turned = serial != swing.serial || raised != up || now == 3 && stage == 2 || now == 0 && stage > 0;
            serial = swing.serial;
            raised = up;
            stage = now;
            Hand rightTarget = hand == 0 ? other : punch;
            Hand leftTarget = (hand == 0 ? punch : other).Side(-1);
            if (turned)
            {
                rightGlide.Catch(rightTarget);
                leftGlide.Catch(leftTarget);
            }
            float quick = now == 1 || now == 2 ? 5f / wind : up ? 15f : 9f;
            float calm = now == 1 || now == 2 ? 24f : up ? 14f : 9f;
            right = rightGlide.Ease(rightTarget, hand == 0 ? calm : quick, dt);
            left = leftGlide.Ease(leftTarget, hand == 0 ? quick : calm, dt);
            strain = Mathf.MoveTowards(strain, now == 2 ? 0.8f : 0f, dt * 12f);
        }

        static Hand Drive(MeleeSwing swing, float wind, float stay)
        {
            if (swing.elapsed < swing.contact)
            {
                float k = Mathf.InverseLerp(wind, swing.contact, swing.elapsed);
                Hand thrust = Hand.Mix(cocked, thrown, Mathf.Pow(k, 1.35f));
                thrust.roll = Mathf.Lerp(cocked.roll, thrown.roll, k * k * k);
                return thrust;
            }
            float past01 = Mathf.InverseLerp(swing.contact, stay, swing.elapsed);
            past01 = past01 * (2f - past01);
            return swing.struck ? Hand.Mix(thrown, cocked, past01 * 0.16f) : Hand.Mix(thrown, past, past01);
        }
    }
}
