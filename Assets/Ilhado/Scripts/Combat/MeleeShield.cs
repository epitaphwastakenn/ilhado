using UnityEngine;

namespace Ilhado
{
    public sealed class MeleeShield
    {
        enum Stage
        {
            Rest,
            Guard,
            Cover,
            Open,
            Chamber,
            Bash,
            Return
        }

        sealed class Set
        {
            public MeleeMoves.Frame rest;
            public MeleeMoves.Frame run;
            public MeleeMoves.Frame low;
            public MeleeMoves.Frame guard;
            public MeleeMoves.Frame cover;
            public MeleeMoves.Frame open;
            public MeleeMoves.Frame chamber;
            public MeleeMoves.Frame reach;
            public MeleeMoves.Frame draw;
        }

        static readonly Vector3 wristToElbow = new Vector3(-0.36f, -0.05f, -0.1f);

        static readonly Set view = new Set
        {
            rest = Hold(-0.2f, -0.29f, 0.46f, -12f, -44f, 12f),
            run = Hold(-0.24f, -0.36f, 0.38f, -26f, -62f, 26f),
            low = Hold(-0.27f, -0.33f, 0.4f, -12f, -56f, 22f),
            guard = Hold(-0.035f, -0.14f, 0.5f, -4f, -9f, 3f),
            cover = Hold(-0.12f, -0.23f, 0.46f, -8f, -28f, 9f),
            open = Hold(-0.27f, -0.32f, 0.38f, -16f, -58f, 20f),
            chamber = Hold(-0.14f, -0.23f, 0.29f, -8f, -26f, 12f, new Vector3(0.02f, -0.12f, -0.08f)),
            reach = Hold(0.05f, -0.11f, 0.66f, 3f, 4f, -4f, new Vector3(0.1f, -0.36f, -0.34f)),
            draw = Hold(-0.34f, -0.62f, 0.3f, -40f, -70f, 40f)
        };

        static readonly Set world = new Set
        {
            rest = Carry(-0.37f, -0.3f, 0.2f, new Vector3(-0.76f, 0.06f, 0.64f), new Vector3(-0.7f, -0.45f, -0.55f)),
            run = Carry(-0.36f, -0.24f, 0.24f, new Vector3(-0.86f, 0.1f, 0.5f), new Vector3(-0.6f, -0.4f, -0.7f)),
            low = Carry(-0.3f, -0.12f, 0.36f, new Vector3(-0.5f, 0.2f, 0.84f), new Vector3(-0.9f, -0.2f, -0.2f)),
            guard = Carry(-0.08f, -0.04f, 0.25f, new Vector3(0f, 0.05f, 1f), new Vector3(-0.62f, -0.12f, 0.78f)),
            cover = Carry(-0.14f, -0.06f, 0.24f, new Vector3(-0.2f, 0.06f, 0.97f), new Vector3(-0.72f, -0.25f, 0.6f)),
            open = Carry(-0.42f, -0.12f, 0.12f, new Vector3(-0.9f, 0.1f, 0.4f), new Vector3(-0.6f, -0.5f, -0.6f)),
            chamber = Carry(-0.16f, -0.05f, 0.14f, new Vector3(-0.2f, 0.04f, 0.96f), new Vector3(-0.8f, -0.2f, 0.4f)),
            reach = Carry(0.05f, 0.03f, 0.4f, new Vector3(0.04f, 0.02f, 1f), new Vector3(-0.72f, -0.2f, 0.62f)),
            draw = Carry(-0.34f, -0.45f, 0.05f, new Vector3(-0.9f, 0f, 0.3f), new Vector3(-0.6f, -0.3f, -0.7f))
        };

        MeleeGlide glide;
        Stage stage;
        int serial = -1;
        bool ready;
        float clock;

        static MeleeMoves.Frame Hold(float x, float y, float z, float pitch, float yaw, float roll, Vector3 elbow = default) => new MeleeMoves.Frame { grip = new Vector3(x, y, z), rotation = Quaternion.Euler(pitch, yaw, roll), leftElbow = elbow };

        static MeleeMoves.Frame Carry(float x, float y, float z, Vector3 face, Vector3 bend) => new MeleeMoves.Frame { grip = new Vector3(x, y, z), rotation = Quaternion.LookRotation(face, Vector3.up), leftElbow = bend };

        public static Vector3 Elbow(MeleeMoves.Frame frame) => frame.grip + frame.rotation * wristToElbow + frame.leftElbow;

        public static Quaternion Strap(Quaternion board) => Quaternion.LookRotation(board * Vector3.up, board * Vector3.left);

        public void Forget() => ready = false;

        public MeleeMoves.Frame Step(MeleeAct act, bool outside, float sprint, float low, float dt)
        {
            clock += dt;
            Set set = outside ? world : view;
            MeleeMove move = act.move;
            MeleeMoves.Frame rest = MeleeMoves.Blend(MeleeMoves.Blend(set.rest, set.run, sprint), set.low, low);
            Stage now = Now(act, move);
            MeleeMoves.Frame target = rest;
            float pace = 12f;
            switch (now)
            {
                case Stage.Guard:
                    target = set.guard;
                    target.grip += new Vector3(-0.006f, -0.014f, -0.085f) * act.shock;
                    target.rotation *= Quaternion.Euler(-13f * act.shock, 0f, 6f * act.shock);
                    pace = 26f;
                    break;
                case Stage.Cover:
                    target = set.cover;
                    pace = 15f;
                    break;
                case Stage.Open:
                    target = set.open;
                    pace = 13f;
                    break;
                case Stage.Chamber:
                    target = set.chamber;
                    pace = Mathf.Clamp(5.6f / Mathf.Max(0.05f, move.wind * act.length), 14f, 60f);
                    break;
                case Stage.Bash:
                    target = Ram(set, move, act.progress);
                    pace = 48f;
                    break;
                default:
                    if (!outside && stage == Stage.Rest) target = Breathe(rest);
                    break;
            }
            if (!ready)
            {
                ready = true;
                glide.Snap(set.draw);
                glide.Catch(target, 0f);
            }
            else if (now != stage || serial != act.serial) glide.Catch(target, now == Stage.Guard ? 0.25f : 0.7f);
            stage = now;
            serial = act.serial;
            return glide.Ease(target, pace, dt);
        }

        static Stage Now(MeleeAct act, MeleeMove move)
        {
            if (move == null) return act.guarding ? Stage.Guard : Stage.Rest;
            if (act.charging) return Stage.Cover;
            if (move.bash) return act.progress < move.wind ? Stage.Chamber : act.progress < move.follow ? Stage.Bash : Stage.Return;
            return act.progress < move.wind ? Stage.Cover : act.progress < move.next ? Stage.Open : Stage.Return;
        }

        static MeleeMoves.Frame Ram(Set set, MeleeMove move, float t)
        {
            float k = Mathf.InverseLerp(move.wind, move.contact, t);
            MeleeMoves.Frame frame = MeleeMoves.Curve(set.chamber, set.reach, new Vector3(0f, 0.02f, 0f), k * k * (2f - k), k);
            if (t <= move.contact) return frame;
            float after = Mathf.InverseLerp(move.contact, move.follow, t);
            frame.grip += Vector3.forward * (0.03f * Mathf.Sin(after * Mathf.PI));
            return frame;
        }

        MeleeMoves.Frame Breathe(MeleeMoves.Frame frame)
        {
            float slow = clock * 1.55f + 0.9f;
            frame.grip += new Vector3(Mathf.Sin(slow * 0.5f) * 0.002f, Mathf.Sin(slow) * 0.003f, 0f);
            frame.rotation *= Quaternion.Euler(Mathf.Sin(slow - 0.5f) * 0.6f, 0f, Mathf.Sin(slow * 0.5f) * 0.7f);
            return frame;
        }
    }
}
