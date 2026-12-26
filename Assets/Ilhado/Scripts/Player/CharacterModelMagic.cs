using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        struct PalmHold
        {
            public Vector3 spot;
            public Vector3 fingers;
            public Vector3 facing;

            public PalmHold(Vector3 spot, Vector3 fingers, Vector3 facing)
            {
                this.spot = spot;
                this.fingers = fingers;
                this.facing = facing;
            }

            public static PalmHold Mix(in PalmHold a, in PalmHold b, float t) => new PalmHold(Vector3.Lerp(a.spot, b.spot, t), Vector3.Lerp(a.fingers, b.fingers, t), Vector3.Lerp(a.facing, b.facing, t));
        }

        static readonly HandShape cradleShape = new HandShape(15f, 20f, 9f, 15f, new Vector3(2f, 20f, -10f), 6f);
        static readonly HandShape spellShape = new HandShape(-6f, 14f, -20f, 4f, new Vector3(6f, 22f, -14f), -10f);
        static readonly Vector3 staffShaft = new Vector3(0f, 0.79f, 0.61f);

        PalmHold leftPalm;
        PalmHold rightPalm;
        float leftPalmTurn;
        float rightPalmTurn;
        float magicBlend;

        public float magicPower { get; set; }
        bool holdsMagic => heldGun != null && heldGun.isMagic;
        bool holdsTome => holdsMagic && heldGun.magic == MagicKind.Fall;
        public bool palmFree => holdsMagic && !isDead && !seated && proneBlend < 0.35f && swimBlend < 0.35f && glideBlend < 0.35f;

        void FitMagicMesh()
        {
            magicBlend = 0f;
            if (holdsTome && heldFilter != null) heldFilter.sharedMesh = null;
        }

        static float CastPulse(float age, float peak, float end)
        {
            if (age <= 0f || age >= end) return 0f;
            return age < peak ? Smooth(age / peak) : 1f - Smooth((age - peak) / (end - peak));
        }

        void PoseMagicHands(float dt)
        {
            magicBlend = palmFree ? Mathf.MoveTowards(magicBlend, 1f, dt * 5f) : Mathf.MoveTowards(magicBlend, 0f, dt * 6f);
            float power = Smooth(magicPower);
            float strike = CastPulse(cycleTime, 0.09f, 0.55f);
            float run = sprintBlend * (1f - power) * (1f - strike);
            leftPalmTurn = 0f;
            rightPalmTurn = 0f;
            poseRightBend = new Vector3(0.7f, -0.6f, -0.25f);
            poseLeftBend = new Vector3(-0.6f, -0.8f, -0.2f);
            switch (heldGun.magic)
            {
                case MagicKind.Lume:
                    PoseLume(power, strike, run);
                    break;
                case MagicKind.Fall:
                    PoseFall(power, strike, run);
                    break;
                case MagicKind.Void:
                    PoseVoid(power, strike, run);
                    break;
            }
        }

        void PoseLume(float power, float strike, float run)
        {
            Vector3 rest = poseChest + new Vector3(0.23f, -0.25f + 0.04f * run, 0.21f + 0.05f * run);
            Vector3 raised = poseChest + poseAim * new Vector3(0.27f, 0.02f, 0.25f);
            Vector3 thrust = poseChest + poseAim * new Vector3(0.14f, 0.02f, 0.47f);
            poseGrip = Vector3.Lerp(Vector3.Lerp(rest, raised, power), thrust, strike) + Shiver(0.004f * power * power);
            Quaternion upright = Quaternion.Euler(-29f + 22f * run, 5f, -15f);
            Quaternion lifted = Quaternion.Euler(pitchSmoothed * 0.4f - 20f, 4f, -17f);
            Quaternion aimed = Quaternion.Euler(pitchSmoothed + 24f, 0f, -4f);
            poseRotation = Quaternion.Slerp(Quaternion.Slerp(upright, lifted, power), aimed, strike);
            if (power <= 0.01f) return;
            Vector3 heart = poseGrip + poseRotation * heldGun.muzzleTip;
            leftPalm = new PalmHold(heart + new Vector3(-0.17f, -0.17f, 0.03f), new Vector3(0.45f, 0.75f, 0.45f), new Vector3(0.8f, 0.45f, 0.1f));
            Reach(leftPalm, -1f, power, ref poseLeft);
            poseLeftBend = Vector3.Lerp(new Vector3(-0.25f, -0.25f, -1f), new Vector3(-0.7f, -0.9f, 0.05f), power);
            leftPalmTurn = power;
        }

        void PoseFall(float power, float strike, float run)
        {
            float sway = Mathf.Sin(clock * 1.3f) * 0.006f;
            leftPalm = new PalmHold(poseChest + new Vector3(-0.2f, -0.2f + 0.02f * power - 0.03f * strike + sway - 0.03f * run, 0.31f), new Vector3(0.5f, 0.1f, 0.86f), new Vector3(0.05f, 1f, -0.2f));
            var idle = new PalmHold(poseChest + new Vector3(0.05f, -0.1f + sway, 0.31f), new Vector3(-0.55f, -0.1f, 0.82f), new Vector3(-0.2f, -1f, -0.1f));
            var raised = new PalmHold(poseChest + new Vector3(0.36f, 0.4f, 0.2f) + Shiver(0.004f * power), new Vector3(0.2f, 0.95f, 0.15f), new Vector3(-0.15f, -0.15f, 1f));
            var dropped = new PalmHold(poseChest + poseAim * new Vector3(0.12f, -0.08f, 0.46f), new Vector3(-0.1f, -0.15f, 1f), new Vector3(0f, -1f, -0.1f));
            rightPalm = PalmHold.Mix(PalmHold.Mix(idle, raised, power), dropped, strike);
            Reach(leftPalm, -1f, magicBlend, ref poseLeft);
            Reach(rightPalm, 1f, magicBlend, ref poseGrip);
            poseLeftBend = new Vector3(-0.75f, -1f, -0.15f);
            poseRightBend = Vector3.Lerp(new Vector3(0.75f, -0.9f, -0.15f), new Vector3(1f, -0.35f, -0.1f), power);
            leftPalmTurn = magicBlend;
            rightPalmTurn = magicBlend;
        }

        void PoseVoid(float power, float strike, float run)
        {
            Vector3 rest = poseChest + new Vector3(0.22f, -0.24f + 0.03f * run, 0.21f);
            Vector3 fed = poseChest + new Vector3(0.13f, -0.09f, 0.27f);
            poseGrip = Vector3.Lerp(rest, fed, power) + new Vector3(0.05f, -0.03f, -0.03f) * strike + Shiver(0.004f * power);
            poseRotation = Quaternion.Slerp(Quaternion.Euler(-14f + 14f * run, 8f, -20f), Quaternion.Euler(-4f, -16f, 24f), power);
            var idle = new PalmHold(poseChest + new Vector3(-0.27f, -0.19f + Mathf.Sin(clock * 1.4f) * 0.007f, 0.27f), new Vector3(0.25f, 0.1f, 0.95f), new Vector3(0.1f, 1f, 0f));
            var drawn = new PalmHold(poseChest + new Vector3(-0.22f, -0.15f, 0.2f), new Vector3(0.45f, 0.15f, 0.87f), new Vector3(0.25f, 1f, 0f));
            var pushed = new PalmHold(poseChest + poseAim * new Vector3(-0.14f, 0.02f, 0.5f), poseAim * new Vector3(0.05f, 0.95f, 0.3f), poseAim * new Vector3(0f, -0.25f, 1f));
            leftPalm = PalmHold.Mix(PalmHold.Mix(idle, drawn, power), pushed, strike);
            Reach(leftPalm, -1f, magicBlend, ref poseLeft);
            poseLeftBend = new Vector3(-0.8f, -0.9f, -0.2f);
            leftPalmTurn = magicBlend;
        }

        void Reach(in PalmHold palm, float side, float amount, ref Vector3 target)
        {
            Transform arm = side < 0f ? armLeft : armRight;
            Vector3 shoulder = transform.InverseTransformPoint(arm.position);
            Vector3 wrist = palm.spot - palm.fingers.normalized * handLength;
            Vector3 way = wrist - shoulder;
            target = Vector3.Lerp(target, wrist + way.normalized * handLength, amount);
        }

        void LayMagic()
        {
            if (!holdsMagic || magicBlend <= 0f) return;
            if (leftPalmTurn > 0f) TurnPalm(forearmLeft, handLeft, leftPalm, -1f, leftPalmTurn * magicBlend);
            if (rightPalmTurn > 0f) TurnPalm(forearmRight, handRight, rightPalm, 1f, rightPalmTurn * magicBlend);
        }

        void TurnPalm(Transform forearm, Transform hand, in PalmHold palm, float side, float amount)
        {
            if (forearm == null || hand == null) return;
            Vector3 up = -(transform.rotation * palm.fingers).normalized;
            Vector3 right = Vector3.ProjectOnPlane(transform.rotation * palm.facing * -side, up).normalized;
            Quaternion wanted = Quaternion.LookRotation(Vector3.Cross(right, up), up);
            Vector3 along = (hand.position - forearm.position).normalized;
            Vector3 flat = Vector3.ProjectOnPlane(forearm.right, along);
            Vector3 aimed = Vector3.ProjectOnPlane(right, along);
            float twist = aimed.sqrMagnitude > 0.05f ? Mathf.Clamp(Vector3.SignedAngle(flat, aimed, along), -150f, 150f) : 0f;
            forearm.rotation = Quaternion.AngleAxis(twist * 0.6f * amount, along) * forearm.rotation;
            hand.rotation = Quaternion.Slerp(hand.rotation, wanted, amount);
        }

        HandShape MagicLeftShape()
        {
            float strike = heldGun.magic == MagicKind.Void ? CastPulse(cycleTime, 0.09f, 0.55f) : 0f;
            return HandShape.Lerp(cradleShape, spellShape, strike);
        }

        public bool TryPalm(out Vector3 palm, out Quaternion facing)
        {
            facing = transform.rotation;
            Transform hand = flipping ? handRight : handLeft;
            palm = transform.position + Vector3.up;
            if (hand == null || !palmFree) return false;
            palm = hand.position - hand.up * handLength + hand.right * ((flipping ? -1f : 1f) * 0.02f);
            return true;
        }
    }
}
