using UnityEngine;

namespace Ilhado
{
    public static class MeleeMoves
    {
        public struct Frame
        {
            public Vector3 grip;
            public Quaternion rotation;
            public float turn;
            public float support;
            public float slide;
            public float weight;
            public float spin;
            public float lean;
            public bool both;
        }

        static Frame Pose(float x, float y, float z, float lift, float yaw, float roll, float turn = 0)
        {
            return new Frame { grip = new Vector3(x, y, z), rotation = Quaternion.Euler(-lift, yaw, roll), turn = turn };
        }

        static Frame Mix(Frame a, Frame b, float k)
        {
            return new Frame
            {
                grip = Vector3.Lerp(a.grip, b.grip, k),
                rotation = Quaternion.Slerp(a.rotation, b.rotation, k),
                turn = Mathf.Lerp(a.turn, b.turn, k),
                weight = Mathf.Lerp(a.weight, b.weight, k),
                lean = Mathf.Lerp(a.lean, b.lean, k)
            };
        }

        public static Frame Blend(Frame a, Frame b, float k) => Mix(a, b, k);

        static Frame Hit(float length, float edge, float depth, float lift, float yaw, float roll, float turn)
        {
            Frame frame = Pose(0, 0, depth, lift, yaw, roll, turn);
            var tip = frame.rotation * new Vector3(0, -edge, length);
            frame.grip.x = -tip.x;
            frame.grip.y = -tip.y;
            return frame;
        }

        static Frame Arc(float t, Frame rest, Frame draw, Frame strike, Frame follow, float stop, float wind)
        {
            const float contact = WeaponController.swingContact;
            strike.weight = 1;
            draw.weight = .75f;
            follow.weight = .85f;
            if (t < wind) return Mix(rest, draw, Mathf.SmoothStep(0, 1, t / wind));
            if (t < contact)
            {
                float k = (t - wind) / (contact - wind);
                return Mix(draw, strike, k * k * (1.5f - .5f * k));
            }
            if (t < contact + stop) return strike;
            if (t < .69f)
            {
                float k = Mathf.InverseLerp(contact + stop, .69f, t);
                return Mix(strike, follow, k * (2 - k));
            }
            return Mix(follow, rest, Mathf.SmoothStep(0, 1, (t - .69f) / .31f));
        }

        public static Frame Sample(string id, float t, int step, float sprint, float low, bool wood)
        {
            bool knife = id == "faca";
            bool axe = id == "machado" || id == "machado_pedra";
            bool pick = id == "picareta" || id == "picareta_pedra";
            bool hammer = id == "martelo";
            bool bat = id == "taco";
            float side = step == 1 ? -1 : 1;
            float support = bat ? .107f : pick || axe ? .137f : 0;
            float slide = pick || axe ? .14f : bat ? .06f : hammer ? .045f : 0;
            Frame rest, draw, strike, follow;
            float wind = .21f;
            float stop = .045f;
            if (pick || axe)
            {
                rest = pick ? Pose(.148f, -.24f, .429f, 43, -2, -29) : Pose(.16f, -.247f, .427f, 42, 1, -36);
                draw = pick ? Pose(.155f * side, .002f, .393f, 95, 13 * side, 0, 13 * side) : Pose(.164f * side, -.029f, .393f, 77, 42 * side, -16 * side, 24 * side);
                strike = pick ? Hit(.455f, .235f, .485f, 48, -6 * side, -4 * side, -8 * side) : Hit(.52f, .128f, .48f, 33, -15 * side, -18 * side, -19 * side);
                follow = pick ? Pose(-.042f * side, -.185f, .48f, 22, -9 * side, 0, -12 * side) : Pose(-.105f * side, -.2f, .45f, wood ? 24 : 8, -36 * side, -22 * side, -29 * side);
                wind = .235f;
                stop = wood && axe ? .135f : .065f;
            }
            else if (bat)
            {
                rest = Pose(.152f, -.234f, .414f, 43, 6, -33);
                draw = Pose(.168f * side, -.088f, .39f, 32, 98 * side, -62 * side, 45 * side);
                strike = Hit(.578f, 0, .47f, 11, -5 * side, -76 * side, -13 * side);
                follow = Pose(-.22f * side, -.118f, .36f, 6, -91 * side, -76 * side, -49 * side);
                wind = .218f;
            }
            else if (hammer)
            {
                rest = Pose(.204f, -.178f, .385f, 53, -6, -26);
                draw = Pose(.172f, -.101f, .372f, 76, 17 * side, -12, 5 * side);
                strike = Hit(.265f, .08f, .51f, 39, -20, -12, -6);
                follow = Pose(.088f, -.14f, .488f, 25, -23, -12, -7);
                wind = .25f;
                stop = .055f;
            }
            else
            {
                rest = knife ? Pose(.184f, -.153f, .342f, 43, -13, -35) : Pose(.202f, -.212f, .397f, 40, -5, -38);
                draw = Pose((knife ? .187f : .207f) * side, knife ? -.084f : -.036f, .369f, knife ? 23 : 48, (knife ? 48 : 62) * side, -52 * side, (knife ? 18 : 33) * side);
                strike = knife ? Hit(.198f, .011f, .527f, 19, -24 * side, -64 * side, -14 * side) : Hit(.403f, .036f, .51f, 19, -15 * side, -42 * side, -22 * side);
                follow = Pose(-.172f * side, knife ? -.13f : -.182f, .393f, knife ? -3 : -14, -59 * side, -59 * side, -31 * side);
                wind = knife ? .167f : .202f;
            }
            Frame run = support > 0 ? Pose(.085f, -.26f, .373f, 22, -45, -38) : Pose(.158f, -.232f, .328f, knife ? 19 : 27, -49, -51);
            rest = Mix(rest, run, sprint);
            Frame swing = Arc(t, rest, draw, strike, follow, stop, wind);
            if (low > 0 || knife && step == 2)
            {
                bool thrust = knife && step == 2;
                Frame guard = Mix(rest, Pose(.172f, -.184f, .38f, 16, -18, -54), low);
                var jab = Arc(t, guard, Pose(.19f, -.138f, .305f, 15, -13, -39, 9),
                    Hit((knife ? .224f : .36f) + slide, 0, support > 0 ? .48f : .549f, 12, -12, -40, -13),
                    Pose(.06f, -.079f, .487f, 8, -15, -33, -9), .05f, .197f);
                swing = Mix(swing, jab, thrust ? 1 : low);
            }
            swing.support = support;
            swing.both = support > 0;
            swing.slide = slide;
            return swing;
        }

        public static bool View(ViewModel view, Frame frame)
        {
            var root = view.transform;
            float sway = 1 - frame.weight;
            root.localPosition = frame.grip + root.localPosition * sway;
            root.localRotation = Quaternion.Slerp(Quaternion.identity, root.localRotation, sway) * frame.rotation;
            view.weaponPivot.localRotation = Quaternion.Euler(90, 0, 0);
            view.weaponPivot.localPosition = Vector3.forward * frame.slide;
            Arm(view.rightArm, root, Vector3.zero, 1);
            if (!frame.both) return false;
            Arm(view.leftArm, root, Vector3.forward * frame.support, -1);
            return true;
        }

        static void Arm(Transform arm, Transform root, Vector3 local, int side)
        {
            var hand = root.localPosition + root.localRotation * local;
            var elbow = new Vector3(side * .322f, -.405f, .06f);
            var axis = new Vector3(.16f * side, -.26f, -1);
            arm.localPosition = local;
            arm.localRotation = Quaternion.Inverse(root.localRotation) * Quaternion.FromToRotation(axis, elbow - hand);
        }
    }

    public partial class CharacterModel
    {
        internal byte meleeStep;
        internal bool axeInWood;
        internal MeleeAct meleeAct;
        MeleeMoves.Frame swingFrame;
        readonly MeleePoser meleePoser = new MeleePoser();
        bool spun;

        bool artful => meleeAct != null && meleeAct.art != null && holdStyle == HoldStyle.Melee && MeleeArts.Of(heldItem) == meleeAct.art;

        void SampleSwing(float dt)
        {
            if (artful)
            {
                swingFrame = meleePoser.Step(meleeAct, true, sprintBlend, Mathf.Max(proneBlend, swimBlend), dt);
                return;
            }
            float t = actionActive && currentAction == AvatarAction.Swing ? actionProgress : 0;
            swingFrame = MeleeMoves.Sample(heldItem.id, t, meleeStep, sprintBlend, Mathf.Max(proneBlend, swimBlend), axeInWood);
        }

        void UndoSpin()
        {
            if (!spun) return;
            spun = false;
            if (!tilted) transform.localRotation = Quaternion.identity;
        }

        void SpinBody()
        {
            if (!artful || tilted || Mathf.Abs(swingFrame.spin) < 0.01f) return;
            spun = true;
            transform.localRotation = Quaternion.Euler(0f, flipping ? -swingFrame.spin : swingFrame.spin, 0f);
        }

        void AlignHands(ref Vector3 rightWorld)
        {
            float reach = (armLengths.x + armLengths.y + handLength) * .998f;
            Vector3 right = armRight.position;
            Vector3 left = armLeft.position - transform.rotation * itemRotation * poseLeftItem;
            rightWorld = right + Vector3.ClampMagnitude(rightWorld - right, reach);
            if (!poseLeftOnItem) return;
            rightWorld = left + Vector3.ClampMagnitude(rightWorld - left, reach);
            if ((rightWorld - right).sqrMagnitude <= reach * reach) return;
            Vector3 center = (right + left) * .5f;
            Vector3 axis = right - center;
            float radius = Mathf.Sqrt(Mathf.Max(0, reach * reach - axis.sqrMagnitude));
            rightWorld = center + Vector3.ClampMagnitude(Vector3.ProjectOnPlane(rightWorld - center, axis), radius);
        }

        void SolveArm(Transform upper, Transform lower, Vector3 palm, Vector3 bend)
        {
            Vector2 lengths = armLengths;
            if (holdStyle == HoldStyle.Melee) lengths.y += handLength;
            else palm = WristTarget(upper, palm);
            SolveTwoBone(upper, lower, palm, transform.TransformDirection(bend), lengths, false);
        }

        void ApplySwing()
        {
            var grip = swingFrame.grip;
            bool both = swingFrame.both;
            float weight = swingFrame.weight;
            float low = Mathf.Max(proneBlend, swimBlend);
            grip.x = grip.x * (both ? .72f : 1) - .085f;
            float overhead = Mathf.Clamp01((swingFrame.rotation * Vector3.forward).y * 3 - 2);
            grip.y += overhead * weight * .164f * (1 - low) + swimBlend * .186f;
            grip.y += Mathf.Lerp(-.045f, .142f, weight) + .135f * low * (1 - weight);
            grip.z = grip.z * (both ? .65f : .84f) + .025f;
            grip.y += .024f * gaitAmount * Mathf.Sin(gaitPhase * tau) * (1 - weight);
            var aim = Quaternion.Slerp(Quaternion.identity, poseAim, Mathf.Lerp(.35f, 1, weight));
            poseGrip = poseChest + aim * grip;
            poseRotation = aim * swingFrame.rotation;
            poseRightBend = new Vector3(.63f, -.6f, -.55f);
            if (heldFilter != null) heldFilter.transform.localPosition = Vector3.forward * swingFrame.slide;
            if (!both) return;
            poseLeftOnItem = true;
            poseLeftItem = Vector3.forward * swingFrame.support;
            poseLeftBend = new Vector3(-.64f, -.7f, -.36f);
        }
    }
}
