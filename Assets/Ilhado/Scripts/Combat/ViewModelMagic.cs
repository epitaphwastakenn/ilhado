using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class ViewModel
    {
        struct PalmPose
        {
            public Vector3 point;
            public Vector3 fingers;
            public Vector3 facing;

            public PalmPose(Vector3 point, Vector3 fingers, Vector3 facing)
            {
                this.point = point;
                this.fingers = fingers;
                this.facing = facing;
            }

            public static PalmPose Mix(in PalmPose a, in PalmPose b, float t) => new PalmPose(Vector3.LerpUnclamped(a.point, b.point, t), Vector3.Lerp(a.fingers, b.fingers, t), Vector3.Lerp(a.facing, b.facing, t));
        }

        struct PalmSpring
        {
            PalmPose now;
            Vector3 pointSpeed;
            Vector3 fingersSpeed;
            Vector3 facingSpeed;

            public PalmPose pose => now;

            public void Jump(in PalmPose target)
            {
                now = target;
                pointSpeed = Vector3.zero;
                fingersSpeed = Vector3.zero;
                facingSpeed = Vector3.zero;
            }

            public void Follow(in PalmPose target, float stiffness, float damping, float dt)
            {
                StepSpring(ref now.point, ref pointSpeed, target.point, stiffness, damping, dt);
                StepSpring(ref now.fingers, ref fingersSpeed, target.fingers, stiffness, damping, dt);
                StepSpring(ref now.facing, ref facingSpeed, target.facing, stiffness, damping, dt);
            }
        }

        const int fistShape = 0;
        const int cupShape = 1;
        const int castShape = 2;
        const float palmReach = 0.046f;
        const float palmLift = 0.012f;
        const float wristLimit = 72f;
        const float shaftSize = 0.0145f;
        const float bookScale = 0.86f;
        const float stockSize = 0.0185f;
        const float forendSize = 0.0245f;
        const float knobSize = 0.0115f;

        static readonly Vector3 staffBase = new Vector3(0.2f, -0.172f, 0.385f);
        static readonly Vector3 staffTurn = new Vector3(3f, -4f, 8f);
        static readonly Vector3 tomeBase = new Vector3(0f, -0.1f, 0.52f);
        static readonly Vector3 orbBase = new Vector3(0.2f, -0.178f, 0.395f);
        static readonly Vector3 orbTurn = new Vector3(4f, -6f, 15f);
        static readonly Vector3 leftElbow = new Vector3(-0.27f, -0.5f, 0.06f);
        static readonly Vector3 rightElbow = new Vector3(0.36f, -0.46f, 0.02f);
        static readonly Vector3 bookSpot = new Vector3(-0.075f, -0.002f, 0f);
        static readonly Vector3 bookTurn = new Vector3(-48f, 8f, 2f);

        static readonly PalmPose staffLow = new PalmPose(new Vector3(-0.42f, -0.2f, 0.02f), new Vector3(0.35f, 0.3f, 0.9f), new Vector3(0.3f, 1f, -0.2f));
        static readonly PalmPose staffFeed = new PalmPose(new Vector3(-0.125f, 0.095f, 0.16f), new Vector3(0.5f, 0.24f, 0.83f), new Vector3(0.3f, 0.92f, -0.2f));
        static readonly PalmPose staffPush = new PalmPose(new Vector3(-0.2f, 0.115f, 0.25f), new Vector3(0.2f, 0.62f, 0.76f), new Vector3(0.15f, 0.7f, 0.2f));
        static readonly PalmPose tomeIdle = new PalmPose(new Vector3(0.152f, 0.012f, -0.03f), new Vector3(-0.5f, 0.28f, 0.82f), new Vector3(-0.35f, -0.9f, 0.05f));
        static readonly PalmPose tomeRaise = new PalmPose(new Vector3(0.19f, 0.135f, 0.03f), new Vector3(-0.12f, 0.93f, 0.34f), new Vector3(-0.15f, -0.25f, 1f));
        static readonly PalmPose tomeDrop = new PalmPose(new Vector3(0.12f, -0.02f, 0.11f), new Vector3(-0.35f, -0.12f, 0.93f), new Vector3(-0.1f, -1f, -0.1f));
        static readonly PalmPose orbRest = new PalmPose(new Vector3(-0.375f, 0.018f, 0.07f), new Vector3(0.3f, 0.12f, 0.94f), new Vector3(0.1f, 1f, -0.18f));
        static readonly PalmPose orbGather = new PalmPose(new Vector3(-0.335f, 0.032f, 0.055f), new Vector3(0.42f, 0.16f, 0.89f), new Vector3(0.22f, 1f, -0.1f));
        static readonly PalmPose orbPush = new PalmPose(new Vector3(-0.29f, 0.075f, 0.23f), new Vector3(0.18f, 0.72f, 0.66f), new Vector3(0.05f, -0.4f, 1f));

        PalmSpring leftSpring;
        PalmSpring rightSpring;
        Vector3 bookPoint;
        Vector3 bookPointSpeed;
        Vector3 bookEuler;
        Vector3 bookEulerSpeed;
        int leftShape;
        int rightShape;
        bool magicHidden;
        bool palmHidden;

        public Transform magicHand { get; private set; }
        public Transform magicPalm { get; private set; }
        public bool hidesMagic => magicHidden;
        public bool hidesPalm => palmHidden;

        MagicKind magicKind => mode == HoldMode.Magic && weapon.heldWeapon != null ? weapon.heldWeapon.magic : MagicKind.None;

        bool fineGun => mode == HoldMode.Gun && weapon.heldWeapon != null && weapon.heldWeapon.magic != MagicKind.None;
        bool fineHands => mode == HoldMode.Magic || fineGun;

        float HandleOf(int side)
        {
            if (!fineGun) return handleSize;
            return side > 0 ? stockSize : reload.left.weight > 0.5f ? knobSize : forendSize;
        }

        void PoseFineGun()
        {
            Bend(1, Quaternion.identity);
            Bend(-1, Quaternion.identity);
            if (swimArms || weapon.heldWeapon.reloadStyle != ReloadStyle.Pour || reload.left.weight <= 0.4f) return;
            leftShape = cupShape;
            Quaternion before = leftArm.localRotation;
            Vector3 spot = leftArm.localPosition;
            Quaternion inverse = Quaternion.Inverse(transform.localRotation);
            PlacePalm(leftArm, -1, new PalmPose(spot, inverse * ReloadMotion.pourFingers, reload.left.up), leftElbow);
            float sure = Smooth((reload.left.weight - 0.4f) / 0.5f);
            leftArm.SetLocalPositionAndRotation(Vector3.Lerp(spot, leftArm.localPosition, sure), Quaternion.Slerp(before, leftArm.localRotation, sure));
        }

        static float Pulse(float age, float peak, float end)
        {
            if (age <= 0f || age >= end) return 0f;
            return age < peak ? Smooth(age / peak) : 1f - Smooth((age - peak) / (end - peak));
        }

        internal void ReadyMagic()
        {
            if (magicHand != null) return;
            magicHand = new GameObject("MagicHand") { layer = Layers.viewModel }.transform;
            magicHand.SetParent(transform, false);
            magicPalm = new GameObject("MagicPalm") { layer = Layers.viewModel }.transform;
            magicPalm.SetParent(transform, false);
        }

        void BeginMagic()
        {
            ReadyMagic();
            handleSize = shaftSize;
            switch (magicKind)
            {
                case MagicKind.Lume:
                    leftSpring.Jump(staffLow);
                    break;
                case MagicKind.Fall:
                    rightSpring.Jump(new PalmPose(tomeIdle.point + new Vector3(0.1f, -0.3f, -0.1f), tomeIdle.fingers, tomeIdle.facing));
                    bookPoint = bookSpot + new Vector3(-0.08f, -0.26f, -0.08f);
                    bookEuler = bookTurn + new Vector3(34f, 26f, 12f);
                    bookPointSpeed = Vector3.zero;
                    bookEulerSpeed = Vector3.zero;
                    break;
                case MagicKind.Void:
                    leftSpring.Jump(new PalmPose(orbRest.point + new Vector3(-0.1f, -0.3f, -0.08f), orbRest.fingers, orbRest.facing));
                    break;
            }
        }

        Vector3 MagicBase()
        {
            switch (magicKind)
            {
                case MagicKind.Fall: return tomeBase;
                case MagicKind.Void: return orbBase;
                default: return staffBase;
            }
        }

        Vector3 MagicTurn()
        {
            switch (magicKind)
            {
                case MagicKind.Fall: return Vector3.zero;
                case MagicKind.Void: return orbTurn;
                default: return staffTurn;
            }
        }

        void MagicPose(ref Vector3 position, ref Vector3 rotation)
        {
            float time = Time.time;
            float power = Smooth(weapon.magic01);
            float age = weapon.castAge;
            float aim = Smooth(weapon.aimBlend);
            float dry = weapon.fizzleAge < 0.3f ? Mathf.Sin(weapon.fizzleAge * 62f) * (1f - weapon.fizzleAge / 0.3f) : 0f;
            switch (magicKind)
            {
                case MagicKind.Lume:
                    bool strong = weapon.castPower > 0;
                    float strike = Pulse(age, strong ? 0.07f : 0.05f, strong ? 0.46f : 0.3f) * (strong ? 1f : 0.62f);
                    float drift = 1f - Mathf.Max(power, strike);
                    position += new Vector3(-0.035f, 0.012f, -0.035f) * power + new Vector3(-0.05f, -0.03f, 0.1f) * strike + new Vector3(-0.02f, 0.012f, 0.02f) * aim;
                    position += new Vector3(Mathf.Sin(time * 0.9f) * 0.004f, Mathf.Sin(time * 1.4f) * 0.006f, 0f) * drift + Tremble(time, 0.0018f * power * power);
                    rotation += new Vector3(-8f, -3f, 5f) * power + new Vector3(30f, -7f, 2f) * strike + new Vector3(Mathf.Sin(time * 1.1f) * 1.1f, 0f, Mathf.Sin(time * 0.8f) * 1.4f + dry * 5f) * drift;
                    break;
                case MagicKind.Fall:
                    float slam = Pulse(age, 0.1f, 0.5f);
                    position += new Vector3(0f, -0.006f, 0f) * power + new Vector3(0f, -0.022f, 0.012f) * slam + new Vector3(dry * 0.004f, Mathf.Sin(time * 1.3f) * 0.003f, 0f) + new Vector3(0f, -0.012f, 0f) * aim;
                    rotation += new Vector3(3f * slam, 0f, dry * 2.4f) + new Vector3(Mathf.Sin(time * 0.9f) * 0.5f, Mathf.Sin(time * 0.6f) * 0.5f, 0f);
                    break;
                case MagicKind.Void:
                    float shove = Pulse(age, 0.08f, 0.5f);
                    position += new Vector3(-0.03f, 0.014f, -0.02f) * power + new Vector3(0.012f, -0.02f, -0.02f) * shove + Tremble(time, 0.0016f * power) + new Vector3(0f, Mathf.Sin(time * 1.2f) * 0.004f, 0f);
                    rotation += new Vector3(-6f, 0f, 12f) * power + new Vector3(9f, 5f, -10f) * shove + new Vector3(0f, 0f, dry * 4f);
                    break;
            }
        }

        void PoseMagic(float dt)
        {
            MagicKind kind = magicKind;
            leftShape = fistShape;
            rightShape = fistShape;
            if (fineGun) PoseFineGun();
            if (kind == MagicKind.None) return;
            ReadyMagic();
            float power = Smooth(weapon.magic01);
            float age = weapon.castAge;
            float time = Time.time;
            switch (kind)
            {
                case MagicKind.Lume:
                    bool strong = weapon.castPower > 0;
                    float push = strong ? Pulse(age, 0.08f, 0.42f) : 0f;
                    PalmPose feed = PalmPose.Mix(staffLow, staffFeed, power);
                    feed.point += new Vector3(Mathf.Sin(time * 2.1f), Mathf.Sin(time * 2.9f), 0f) * (0.004f * power) + Tremble(time, 0.0016f * power * power);
                    leftSpring.Follow(PalmPose.Mix(feed, staffPush, push), 210f, 23f, dt);
                    leftShape = push > 0.3f ? castShape : cupShape;
                    if (!swimArms) PlacePalm(leftArm, -1, leftSpring.pose, leftElbow);
                    GripShaft(dt);
                    magicHand.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                    break;
                case MagicKind.Fall:
                    PoseTome(power, age, time, dt);
                    leftShape = cupShape;
                    rightShape = castShape;
                    break;
                case MagicKind.Void:
                    PoseOrb(power, age, time, dt);
                    leftShape = Pulse(age, 0.08f, 0.4f) > 0.35f ? castShape : cupShape;
                    break;
            }
            if (swimArms) leftShape = fistShape;
        }

        void PoseTome(float power, float age, float time, float dt)
        {
            float slam = Pulse(age, 0.09f, 0.55f);
            Vector3 spot = bookSpot + new Vector3(0f, -0.012f * power - 0.014f * slam, 0.006f * power) + new Vector3(Mathf.Sin(time * 0.8f) * 0.002f, Mathf.Sin(time * 1.5f) * 0.0035f, 0f);
            Vector3 turn = bookTurn + new Vector3(-7f * power + 13f * slam + Mathf.Sin(time * 1.1f) * 0.8f, -5f * power, Mathf.Sin(time * 0.9f) * 1.1f);
            StepSpring(ref bookPoint, ref bookPointSpeed, spot, 170f, 21f, dt);
            StepSpring(ref bookEuler, ref bookEulerSpeed, turn, 170f, 19f, dt);
            Quaternion lean = Quaternion.Euler(bookEuler);
            magicPalm.SetLocalPositionAndRotation(bookPoint, lean);
            magicPalm.localScale = Vector3.one * bookScale;
            var under = new PalmPose(bookPoint + lean * new Vector3(-0.018f, -0.019f, -0.052f), lean * new Vector3(0.34f, 0.02f, 0.94f), lean * new Vector3(-0.05f, 1f, 0f));
            if (!swimArms) PlacePalm(leftArm, -1, under, leftElbow);
            PalmPose idle = tomeIdle;
            idle.point += new Vector3(Mathf.Sin(time * 0.7f) * 0.006f, Mathf.Sin(time * 1.2f + 1f) * 0.006f, Mathf.Sin(time * 0.5f) * 0.008f);
            PalmPose wanted = PalmPose.Mix(idle, tomeRaise, power);
            wanted.point += Tremble(time, 0.0014f * power);
            rightSpring.Follow(PalmPose.Mix(wanted, tomeDrop, Pulse(age, 0.085f, 0.6f)), 260f, 25f, dt);
            PalmPose hand = rightSpring.pose;
            PlacePalm(rightArm, 1, hand, rightElbow);
            magicHand.SetLocalPositionAndRotation(hand.point, Quaternion.LookRotation(hand.fingers, Vector3.ProjectOnPlane(hand.facing, hand.fingers)));
        }

        void PoseOrb(float power, float age, float time, float dt)
        {
            float shove = Pulse(age, 0.085f, 0.5f);
            PalmPose rest = orbRest;
            rest.point += new Vector3(Mathf.Sin(time * 0.8f) * 0.004f, Mathf.Sin(time * 1.3f) * 0.005f, 0f);
            PalmPose wanted = PalmPose.Mix(rest, orbGather, power);
            wanted.point += Tremble(time, 0.0022f * power * power);
            leftSpring.Follow(PalmPose.Mix(wanted, orbPush, shove), 230f, 23f, dt);
            PalmPose hand = leftSpring.pose;
            Quaternion level = Quaternion.Inverse(baseRotationNow);
            Quaternion lean = Quaternion.Inverse(Quaternion.Euler(MagicTurn()));
            hand.point = lean * hand.point;
            hand.fingers = lean * hand.fingers;
            hand.facing = lean * hand.facing;
            if (!swimArms) PlacePalm(leftArm, -1, hand, leftElbow);
            GripShaft(dt);
            magicHand.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            magicPalm.localScale = Vector3.one;
            magicPalm.SetLocalPositionAndRotation(hand.point, Quaternion.Slerp(level, Quaternion.LookRotation(hand.fingers, Vector3.ProjectOnPlane(hand.facing, hand.fingers)), 0.35f));
            if (muzzle != null) muzzle.SetLocalPositionAndRotation(hand.point + level * new Vector3(0f, 0.09f, 0.03f), level);
        }

        void PlacePalm(Transform arm, int side, in PalmPose pose, Vector3 elbow)
        {
            if (arm == null) return;
            Vector3 drawn = CharacterLook.viewElbow.normalized;
            Vector3 wrist = CharacterLook.viewWrist;
            drawn.x *= side;
            wrist.x *= side;
            Vector3 along = -drawn;
            Vector3 up = Vector3.ProjectOnPlane(Vector3.up, along).normalized;
            Vector3 center = wrist + along * palmReach + up * palmLift;
            Quaternion turn = Quaternion.LookRotation(pose.fingers, Vector3.ProjectOnPlane(pose.facing, pose.fingers)) * Quaternion.Inverse(Quaternion.LookRotation(along, up));
            Vector3 spot = pose.point - turn * center;
            arm.SetLocalPositionAndRotation(spot, turn);
            Vector3 joint = Quaternion.Inverse(transform.localRotation) * (elbow - transform.localPosition);
            Vector3 reach = Quaternion.Inverse(turn) * (joint - (spot + turn * wrist)).normalized;
            float bend = Vector3.Angle(drawn, reach);
            if (bend > wristLimit) reach = Vector3.RotateTowards(drawn, reach, wristLimit * Mathf.Deg2Rad, 0f);
            Bend(side, Quaternion.FromToRotation(drawn, reach));
        }

        void GripShaft(float dt)
        {
            ref MeleeGrip grip = ref grips[1];
            Vector3 hand = transform.localPosition;
            grip.Solve(hand, transform.localRotation * Quaternion.LookRotation(staffLean, Vector3.back), MeleeGrip.Elbow(hand, 1, Vector3.zero), 1, dt);
            rightArm.SetLocalPositionAndRotation(Vector3.zero, Quaternion.Inverse(transform.localRotation) * grip.palm);
            Bend(1, grip.forearm);
        }
    }
}
