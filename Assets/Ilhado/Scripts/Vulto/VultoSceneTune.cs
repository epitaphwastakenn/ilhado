using UnityEngine;

namespace Ilhado
{
    internal sealed class VultoSceneTune
    {
        public float standoff = 3.3f;
        public float eyeHeight = 1.70f;
        public float stageFov = 45f;
        public float stillSeconds = 0.7f;
        public float breakSeconds = 5.3f;
        public float dollyFrom = 0.9f;
        public float dollySeconds = 3.3f;
        public float dimFrom = 0.5f;
        public float dimSeconds = 3.2f;
        public float goneFrom = 2.1f;
        public float emptySeconds = 1.3f;

        public Vector4 breakTime = new Vector4(0f, 0.85f, 0.16f, 0.34f);
        public Vector4 breakPlate = new Vector4(0.085f, 0.075f, 0.30f, 0.45f);
        public Vector4 breakShard = new Vector4(0.25f, 0.95f, 1.6f, 0.07f);
        public float breakThick = 0.45f;
        public float breakEnd = 4.3f;
        public float breakDim = 0.075f;
        public float breakGlint = 0.85f;
        public float breakGap = 0.022f;
        public float breakNight = 4.5f;
        public float shards = 3000f;
        public float plates = 190f;

        public float faceDistance = 0.56f;
        public float comePace = 0.74f;
        public float stareSeconds = 1.7f;
        public float shakePace = 1f;
        public float shakeSize = 1.22f;
        public float eyeLock = 0.96f;
        public float afterShake = 0.9f;

        public Vector3 lampPlace = new Vector3(-1.6f, 1.80f, 0.15f);
        public Vector4 lampTint = new Vector4(1.0f, 0.965f, 0.91f, 0.12f);
        public float lampPower = 3.6f;
        public float lampFar = 8f;
        public Vector3 rimPlace = new Vector3(1.0f, 1.95f, 1.1f);
        public Vector4 rimTint = new Vector4(0.70f, 0.82f, 1f, 0f);
        public float rimPower = 0.95f;
        public float fillPower = 0.004f;
        public float clothLift = 2.5f;
        public Vector4 look = new Vector4(1f, 0.035f, 0.5f, 0.32f);

        public float rainFrom = 3.5f;
        public float rainLight = 0.26f;
        public float rainDoor = 0.6f;
        public float rainSound = 0.5f;

        public float leavePace = 0.84f;
        public Vector2 leaveGoal = new Vector2(-0.42f, 4.05f);
        public Vector2 leaveDim = new Vector2(0.18f, 0.96f);
        public float darkSeconds = 0.75f;

        public float doorFov = 43f;
        public float doorPitch = 3.2f;
        public Vector2 doorMan = new Vector2(-1.12f, 4.75f);
        public Vector2 doorPlace = new Vector2(1.42f, 4.18f);
        public float doorSkew = -13f;
        public float doorWidth = 1.8f;
        public float doorHeight = 2.75f;
        public float doorPower = 13f;
        public float doorBend = 0.72f;
        public float doorBack = 38f;
        public float openSeconds = 1.9f;
        public float turnFrom = 0.75f;
        public float glanceFrom = 0.55f;
        public float glanceSeconds = 1.9f;
        public float enterPace = 0.86f;
        public float enterDepth = 1.2f;
        public float closeSeconds = 0.85f;
        public Vector4 beam = new Vector4(0.13f, 1.8f, 0.52f, 0f);
        public Vector4 mirror = new Vector4(0.15f, 0.18f, 0.035f, 0f);
        public Vector4 glare = new Vector4(0.0009f, 2500f, 0.0001f, 0f);
        public Vector3 source = new Vector3(3.4f, 1.9f, 0.10f);
        public float pool;
        public float lastDark = 3f;
        public Vector4 mist = new Vector4(0.0024f, 14f, 7f, 0.7f);
        public float ripple = 0.09f;
        public float rippleLight = 2.6f;
        public float rainGlow = 0.45f;
        public float faceFov = 40f;
        public float pushFov = 41f;
        public float hushSeconds = 0.5f;
        public float leftSeconds = 1.5f;
    }
}
