using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        const float idleDelay = 0.8f;

        static readonly HandShape waistShape = new HandShape(9f, 15f, 5f, 11f, new Vector3(4f, 6f, -6f), 0f);
        static readonly HandShape foldShape = new HandShape(24f, 30f, 20f, 26f, new Vector3(-2f, -16f, 6f), 0f);
        static readonly HandShape claspShape = new HandShape(36f, 40f, 32f, 36f, new Vector3(-2f, -30f, 12f), 0f);
        static readonly HandShape limpShape = new HandShape(18f, 26f, 12f, 22f, new Vector3(0f, -10f, 4f), 0f);
        static readonly HandShape chinShape = new HandShape(64f, 72f, 30f, 38f, new Vector3(-4f, -18f, -6f), -12f);
        static readonly HandShape beltShape = new HandShape(30f, 34f, 26f, 30f, new Vector3(2f, 10f, -10f), 0f);
        static readonly HandShape twitchShape = new HandShape(12f, 22f, 4f, 12f, new Vector3(2f, 8f, -6f), 0f);

        struct IdlePose
        {
            public Vector3 hips;
            public Vector3 hipsTurn;
            public Vector3 torsoTurn;
            public Vector3 headTurn;
            public Vector3 right;
            public Vector3 left;
            public Vector3 rightBend;
            public Vector3 leftBend;
            public float rightWeight;
            public float leftWeight;
            public Vector3 footRight;
            public Vector3 footLeft;
            public float toeRight;
            public float toeLeft;
            public HandShape handRight;
            public HandShape handLeft;
            public Vector3 fingersRight;
            public Vector3 fingersLeft;
            public Vector3 palmRight;
            public Vector3 palmLeft;

            public void Hands(HandShape right, HandShape left)
            {
                handRight = right;
                handLeft = left;
            }

            public void Lay(Vector3 fingers, Vector3 palm)
            {
                fingersRight = fingers;
                palmRight = palm;
                fingersLeft = new Vector3(-fingers.x, fingers.y, fingers.z);
                palmLeft = new Vector3(-palm.x, palm.y, palm.z);
            }
        }

        float stillTime;
        float idleBlend;
        float idleClock;
        IdlePose idle;

        public float idleAmount => idleBlend;

        public void ShowIdle()
        {
            stillTime = idleDelay;
        }

        void UpdateIdle(float dt)
        {
            int style = profile[Trait.Pose];
            bool calm = style != 0 && !handOnHolster && holdStyle == HoldStyle.None && !actionActive && fistsRaised < 0.05f && inputGrounded && !inputCrouching && !inputSprinting && !inputAiming && !swimming && gaitAmount < 0.06f && proneBlend <= 0f && slideBlend <= 0f && Mathf.Abs(lean) < 0.05f && limpBlend < 0.1f;
            stillTime = calm ? stillTime + dt : 0f;
            idleBlend = stillTime > idleDelay ? Approach(idleBlend, 1f, 5f, dt) : Settle(Approach(idleBlend, 0f, 15f, dt), false);
            if (idleBlend <= 0f)
            {
                idleClock = 0f;
                return;
            }
            idleClock += dt;
            idle = IdleFor(style, idleClock);
        }

        static float Wave(float time, float period, float offset = 0f) => Mathf.Sin((time / period + offset) * tau);

        static float Pulse(float time, float period, float length)
        {
            float t = Mathf.Repeat(time, period);
            return t < length ? Mathf.Sin(t / length * Mathf.PI) : 0f;
        }

        static float Hold(float time, float period, float length, float edge)
        {
            float t = Mathf.Repeat(time, period);
            return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / edge)) * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((length - t) / edge));
        }

        static float Look(float time, float seed, float range) => (Mathf.PerlinNoise(time * 0.35f + seed, seed * 3.1f) - 0.5f) * 2f * range;

        static IdlePose IdleFor(int style, float t)
        {
            var pose = new IdlePose { rightBend = new Vector3(0.4f, -0.3f, -1f), leftBend = new Vector3(-0.4f, -0.3f, -1f) };
            float breath = Wave(t, 3.4f);
            switch (style)
            {
                case 1:
                    float shift = Mathf.SmoothStep(-1f, 1f, Mathf.PingPong(t / 7f, 1f));
                    pose.hips = new Vector3(shift * 0.022f, -0.006f, 0.015f);
                    pose.hipsTurn = new Vector3(0f, shift * 3f, -shift * 2f);
                    pose.torsoTurn = new Vector3(-7f + breath * 1.2f, shift * 3f, shift * 2.5f);
                    pose.headTurn = new Vector3(-5f + breath, Look(t, 1.3f, 22f), shift * 2f);
                    pose.right = new Vector3(0.25f, 0.925f, -0.045f);
                    pose.left = new Vector3(-0.25f, 0.925f, -0.045f);
                    pose.rightBend = new Vector3(1f, 0.05f, -0.75f);
                    pose.leftBend = new Vector3(-1f, 0.05f, -0.75f);
                    pose.Lay(new Vector3(-0.09f, -0.42f, 0.9f), new Vector3(-0.97f, 0f, -0.14f));
                    pose.Hands(waistShape, waistShape);
                    pose.rightWeight = pose.leftWeight = 1f;
                    pose.footRight = new Vector3(0.055f, 0f, 0.02f);
                    pose.footLeft = new Vector3(-0.055f, 0f, 0.02f);
                    break;
                case 2:
                    pose.hips = new Vector3(0f, -0.012f, 0f);
                    pose.torsoTurn = new Vector3(-3f + breath * 1.4f, 4f, 0f);
                    pose.headTurn = new Vector3(3f, -8f + Look(t, 2.1f, 14f), -3f + 5f * Pulse(t, 6.5f, 0.9f));
                    pose.right = new Vector3(-0.075f, 1.165f + breath * 0.004f, 0.245f);
                    pose.left = new Vector3(0.075f, 1.105f + breath * 0.004f, 0.242f);
                    pose.rightBend = new Vector3(1f, -0.75f, 0.15f);
                    pose.leftBend = new Vector3(-1f, -0.75f, 0.15f);
                    pose.Hands(foldShape, foldShape);
                    pose.rightWeight = pose.leftWeight = 1f;
                    pose.footRight = new Vector3(0.06f, 0f, 0f);
                    pose.footLeft = new Vector3(-0.06f, 0f, 0.03f);
                    break;
                case 3:
                    float fidget = Wave(t, 1.9f);
                    pose.hips = new Vector3(0.012f * Wave(t, 5.2f), -0.022f, -0.012f);
                    pose.hipsTurn = new Vector3(4f, -6f, 0f);
                    pose.torsoTurn = new Vector3(8f + breath, -5f, 1.5f * Wave(t, 5.2f));
                    pose.headTurn = new Vector3(9f - 11f * Pulse(t, 5.5f, 1.4f), -16f + 26f * Pulse(t, 5.5f, 1.4f), -7f);
                    pose.right = new Vector3(0.035f, 0.955f + fidget * 0.008f, 0.225f);
                    pose.left = new Vector3(-0.035f, 0.94f - fidget * 0.008f, 0.23f);
                    pose.rightBend = new Vector3(0.75f, -0.7f, -0.55f);
                    pose.leftBend = new Vector3(-0.75f, -0.7f, -0.55f);
                    pose.Hands(claspShape, claspShape);
                    pose.rightWeight = pose.leftWeight = 1f;
                    pose.footRight = new Vector3(-0.035f, 0.012f, 0.035f);
                    pose.footLeft = new Vector3(0.02f, 0f, -0.01f);
                    pose.toeRight = 14f + 8f * Wave(t, 2.6f);
                    break;
                case 4:
                    float hop = Mathf.Abs(Wave(t, 0.62f));
                    float jitter = Wave(t, 0.31f);
                    pose.hips = new Vector3(0.012f * Wave(t, 1.24f), -0.045f + hop * 0.05f, 0f);
                    pose.torsoTurn = new Vector3(6f, 7f * Wave(t, 1.24f), 2f * jitter);
                    pose.headTurn = new Vector3(-3f + 3f * jitter, Mathf.Sign(Wave(t, 3.1f)) * 24f * Mathf.Abs(Wave(t, 3.1f)), 5f * Wave(t, 1.24f));
                    pose.right = new Vector3(0.23f, 1.12f + 0.05f * Wave(t, 0.62f), 0.2f);
                    pose.left = new Vector3(-0.23f, 1.12f - 0.05f * Wave(t, 0.62f), 0.2f);
                    pose.rightBend = new Vector3(0.7f, -0.8f, -0.6f);
                    pose.leftBend = new Vector3(-0.7f, -0.8f, -0.6f);
                    pose.Hands(fistShape, fistShape);
                    pose.rightWeight = pose.leftWeight = 1f;
                    pose.toeRight = pose.toeLeft = hop * 16f;
                    pose.footRight = new Vector3(0.03f, hop * 0.016f, 0f);
                    pose.footLeft = new Vector3(-0.03f, hop * 0.016f, 0f);
                    break;
                case 5:
                    pose.hips = new Vector3(0f, 0.004f, 0f);
                    pose.torsoTurn = new Vector3(-6f + breath * 0.8f, 0f, 0f);
                    pose.headTurn = new Vector3(-1f, 38f * Mathf.SmoothStep(-1f, 1f, Mathf.PingPong(t / 4.2f, 1f)), 0f);
                    pose.right = new Vector3(0.05f, 0.985f, -0.215f);
                    pose.left = new Vector3(-0.045f, 0.965f, -0.225f);
                    pose.rightBend = new Vector3(1f, -0.1f, -0.75f);
                    pose.leftBend = new Vector3(-1f, -0.1f, -0.75f);
                    pose.Hands(waistShape, waistShape);
                    pose.rightWeight = pose.leftWeight = 1f;
                    pose.footRight = new Vector3(0.045f, 0f, 0f);
                    pose.footLeft = new Vector3(-0.045f, 0f, 0f);
                    break;
                case 6:
                    float lurch = Wave(t, 3.7f);
                    pose.hips = new Vector3(lurch * 0.035f, -0.03f, 0f);
                    pose.hipsTurn = new Vector3(0f, lurch * 8f, 4f);
                    pose.torsoTurn = new Vector3(11f + 3f * Wave(t, 2.3f), lurch * 9f, 7f + lurch * 4f);
                    pose.headTurn = new Vector3(-9f, lurch * 11f, 19f + 4f * Wave(t, 1.7f));
                    pose.right = new Vector3(0.21f, 1.285f + 0.03f * Wave(t, 2.1f), 0.47f);
                    pose.left = new Vector3(-0.17f, 1.2f + 0.035f * Wave(t, 2.6f, 0.3f), 0.455f);
                    pose.rightBend = new Vector3(0.6f, -0.9f, 0f);
                    pose.leftBend = new Vector3(-0.6f, -0.9f, 0f);
                    pose.Hands(limpShape, limpShape);
                    pose.Lay(new Vector3(0f, -0.6f, 0.8f), new Vector3(0f, -0.8f, -0.6f));
                    pose.rightWeight = pose.leftWeight = 1f;
                    pose.footRight = new Vector3(0.015f, 0f, -0.075f);
                    pose.footLeft = new Vector3(-0.015f, 0f, 0.05f);
                    break;
                case 7:
                    const float beat = 0.96f;
                    float sway = Wave(t, beat * 2f);
                    float bounce = Mathf.Abs(Wave(t, beat * 2f, 0.25f));
                    pose.hips = new Vector3(sway * 0.05f, -0.055f + bounce * 0.045f, 0f);
                    pose.hipsTurn = new Vector3(0f, sway * 13f, sway * 6f);
                    pose.torsoTurn = new Vector3(2f, -sway * 17f, -sway * 9f);
                    pose.headTurn = new Vector3(-3f + 6f * bounce, sway * 10f, sway * 9f);
                    pose.right = new Vector3(0.27f + 0.05f * sway, 1.17f + 0.17f * Wave(t, beat * 2f, 0.12f), 0.25f);
                    pose.left = new Vector3(-0.27f + 0.05f * sway, 1.17f - 0.17f * Wave(t, beat * 2f, 0.12f), 0.25f);
                    pose.rightBend = new Vector3(0.9f, -0.7f, -0.3f);
                    pose.leftBend = new Vector3(-0.9f, -0.7f, -0.3f);
                    pose.Hands(looseFist, looseFist);
                    pose.rightWeight = pose.leftWeight = 1f;
                    pose.toeRight = Mathf.Max(0f, sway) * 26f;
                    pose.toeLeft = Mathf.Max(0f, -sway) * 26f;
                    pose.footRight = new Vector3(0.04f, Mathf.Max(0f, sway) * 0.026f, 0f);
                    pose.footLeft = new Vector3(-0.04f, Mathf.Max(0f, -sway) * 0.026f, 0f);
                    break;
                case 8:
                    float tap = Pulse(t, 4.6f, 0.5f);
                    pose.hips = new Vector3(-0.02f, -0.01f, 0f);
                    pose.hipsTurn = new Vector3(0f, 5f, 2f);
                    pose.torsoTurn = new Vector3(3f + breath, 6f, -2f);
                    pose.headTurn = new Vector3(5f - 12f * Pulse(t, 7f, 2.6f), 4f + 18f * Pulse(t, 7f, 2.6f), 7f);
                    pose.right = new Vector3(0.065f, 1.375f + tap * 0.012f, 0.272f + tap * 0.02f);
                    pose.left = new Vector3(0.09f, 1.09f, 0.238f);
                    pose.rightBend = new Vector3(0.35f, -1f, 0.35f);
                    pose.leftBend = new Vector3(-0.8f, -0.8f, 0.1f);
                    pose.Hands(chinShape, foldShape);
                    pose.rightWeight = pose.leftWeight = 1f;
                    pose.footRight = new Vector3(0.03f, 0f, 0.045f);
                    break;
                case 9:
                    pose.hips = new Vector3(0.032f, -0.022f, 0.018f);
                    pose.hipsTurn = new Vector3(-4f, -7f, -4.5f);
                    pose.torsoTurn = new Vector3(-9f + breath, 3f, 7f);
                    pose.headTurn = new Vector3(3f, 9f + Look(t, 5.7f, 16f), 5f);
                    pose.right = new Vector3(0.128f, 0.915f, 0.212f);
                    pose.left = new Vector3(-0.128f, 0.915f, 0.212f);
                    pose.rightBend = new Vector3(1f, -0.15f, -0.5f);
                    pose.leftBend = new Vector3(-1f, -0.15f, -0.5f);
                    pose.Hands(beltShape, beltShape);
                    pose.Lay(new Vector3(-0.42f, -0.88f, 0.12f), new Vector3(-0.2f, 0f, -1f));
                    pose.rightWeight = pose.leftWeight = 1f;
                    pose.footLeft = new Vector3(-0.045f, 0f, 0.115f);
                    pose.toeLeft = -9f + 13f * Mathf.Max(0f, Wave(t, 1.05f));
                    break;
                case 10:
                    float puff = Wave(t, 1.9f);
                    float wipe = Hold(t, 9f, 2.1f, 0.45f);
                    float across = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1.65f, Mathf.Repeat(t, 9f)));
                    pose.hips = new Vector3(0.02f, -0.04f + puff * 0.004f, -0.03f);
                    pose.hipsTurn = new Vector3(5f, -4f, 3f);
                    pose.torsoTurn = new Vector3(9f + puff * 3.2f, 5f, -4f);
                    pose.headTurn = new Vector3(8f + puff * 3f - wipe * 7f, -5f + wipe * 9f, 5f + wipe * 3f);
                    pose.right = Vector3.Lerp(new Vector3(0.262f, 0.735f, 0.12f), Vector3.Lerp(new Vector3(0.01f, 1.735f, 0.275f), new Vector3(0.215f, 1.715f, 0.205f), across), wipe);
                    pose.left = new Vector3(-0.085f, 0.965f + puff * 0.003f, -0.212f);
                    pose.rightBend = Vector3.Lerp(new Vector3(0.35f, -0.2f, -1f), new Vector3(1f, 0.25f, 0.3f), wipe);
                    pose.leftBend = new Vector3(-1f, -0.1f, -0.65f);
                    pose.Hands(foldShape, foldShape);
                    pose.rightWeight = pose.leftWeight = 1f;
                    pose.footRight = new Vector3(0.045f, 0f, 0.05f);
                    pose.footLeft = new Vector3(-0.03f, 0f, -0.02f);
                    break;
                case 12:
                    float swayed = Mathf.SmoothStep(-1f, 1f, Mathf.PingPong(t / 9f, 1f)) * 0.25f + 0.75f;
                    pose.hips = new Vector3(0.026f * swayed, -0.008f, 0.004f);
                    pose.hipsTurn = new Vector3(0f, -7f * swayed, 4.5f * swayed);
                    pose.torsoTurn = new Vector3(-2.5f + breath * 1.1f, 6f * swayed, -5.5f * swayed);
                    pose.headTurn = new Vector3(-2f, Look(t, 11.8f, 16f), 3.5f * swayed);
                    pose.right = new Vector3(0.246f, 0.93f, -0.02f);
                    pose.left = new Vector3(-0.312f, 0.705f + breath * 0.003f, 0.035f);
                    pose.rightBend = new Vector3(1f, 0f, -0.7f);
                    pose.leftBend = new Vector3(-0.35f, -0.2f, -1f);
                    pose.Hands(waistShape, limpShape);
                    pose.fingersRight = new Vector3(-0.09f, -0.42f, 0.9f);
                    pose.palmRight = new Vector3(-0.97f, 0f, -0.14f);
                    pose.rightWeight = 1f;
                    pose.leftWeight = 0.7f;
                    pose.footRight = new Vector3(-0.012f, 0f, -0.012f);
                    pose.footLeft = new Vector3(-0.012f, 0f, 0.055f);
                    break;
                case 11:
                    float twitch = 0.014f * Wave(t, 0.23f) * Pulse(t, 2.9f, 0.7f);
                    pose.hips = new Vector3(0f, -0.055f, -0.015f);
                    pose.hipsTurn = new Vector3(5f, 0f, 0f);
                    pose.torsoTurn = new Vector3(4f + breath, 0f, 0f);
                    pose.headTurn = new Vector3(4f, Look(t, 9.4f, 9f), 0f);
                    pose.right = new Vector3(0.4f, 0.905f + twitch, 0.06f);
                    pose.left = new Vector3(-0.4f, 0.905f - twitch, 0.06f);
                    pose.rightBend = new Vector3(0.9f, 0.1f, -0.8f);
                    pose.leftBend = new Vector3(-0.9f, 0.1f, -0.8f);
                    pose.Hands(twitchShape, twitchShape);
                    pose.rightWeight = pose.leftWeight = 1f;
                    pose.footRight = new Vector3(0.105f, 0f, -0.03f);
                    pose.footLeft = new Vector3(-0.105f, 0f, 0.035f);
                    break;
            }
            return pose;
        }

        void PoseIdleBody()
        {
            if (idleBlend <= 0f) return;
            hips.localPosition += idle.hips * idleBlend;
            hips.localRotation *= Quaternion.Euler(idle.hipsTurn * idleBlend);
            torso.localRotation *= Quaternion.Euler(idle.torsoTurn * idleBlend);
        }

        void PoseIdleHead()
        {
            if (idleBlend <= 0f) return;
            head.localRotation = Quaternion.Slerp(Quaternion.identity, head.localRotation, 1f - idleBlend * 0.6f) * Quaternion.Euler(idle.headTurn * idleBlend);
        }

        Vector3 OnBody(Vector3 point)
        {
            CharacterMorph morph = CharacterMorph.For(profile);
            if (point.y < 1.4f) point = morph.Point(point, new PieceSkin { torso = 1f });
            return transform.InverseTransformPoint(torso.TransformPoint(point - hipsRest - torsoRest));
        }

        void PoseIdleArms()
        {
            if (idleBlend <= 0f) return;
            poseGrip = Vector3.Lerp(poseGrip, OnBody(idle.right), idleBlend * idle.rightWeight);
            poseLeft = Vector3.Lerp(poseLeft, OnBody(idle.left), idleBlend * idle.leftWeight);
            poseRightBend = Vector3.Lerp(poseRightBend, idle.rightBend, idleBlend * idle.rightWeight);
            poseLeftBend = Vector3.Lerp(poseLeftBend, idle.leftBend, idleBlend * idle.leftWeight);
        }

        void PoseIdleLeg(float side, ref Vector3 target, ref float footPitch)
        {
            if (idleBlend <= 0f) return;
            target += (side > 0f ? idle.footRight : idle.footLeft) * idleBlend;
            float toe = side > 0f ? idle.toeRight : idle.toeLeft;
            footPitch += toe * idleBlend;
        }
    }
}
