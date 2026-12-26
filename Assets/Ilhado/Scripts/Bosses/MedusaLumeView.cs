using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class MedusaLume
    {
        struct Gesture
        {
            public float hold;
            public float squeeze;
            public float lift;
            public float glow;
            public float ember;
            public float guide;
            public float angle;
            public float curl;
            public float veilGuide;
            public float veilAngle;
            public float spin;
            public float tremble;
            public float slump;
        }

        const int threadCount = MedusaShape.lobes * 2;
        const int veilCount = 5;
        const float roseRadius = 14.5f;
        const float viewRange = 260f;
        static readonly float[] threadLengths = { 8.8f, 5.2f, 7.6f, 6.1f };

        readonly Vector4[] ripples = { new Vector4(0f, 0f, 0f, 9f), new Vector4(0f, 0f, 0f, 9f), new Vector4(0f, 0f, 0f, 9f), new Vector4(0f, 0f, 0f, 9f) };
        readonly Vector3[] rims = new Vector3[threadCount];
        readonly MedusaMirror[] mirrors = new MedusaMirror[2];
        readonly LumeFloor[] mirrorRoses = new LumeFloor[2];
        readonly float[] mirrorPresence = new float[2];
        MedusaStrands threads;
        MedusaStrands veils;
        LumeFloor rose;
        LumeFloor field;
        LumeFloor sheet;
        MedusaArms arms;
        Gesture gesture = new Gesture { glow = 1f, ember = 1f };
        Vector4 squeezes;
        float squeezeNow;
        float squeezeSpeed;
        Vector3 shear;
        Vector3 shearSpeed;
        Vector3 lastVelocity;
        Vector2 tilt;
        Vector2 tiltSpeed;
        Vector2 swing;
        Vector2 swingSpeed;
        float bob;
        float bobSpeed;
        float spinAngle;
        float fury01;
        float presence = 1f;
        float beam;
        float roseSpread = roseRadius;
        float roseDrop = 7f;
        float fieldFlash;
        float sheetFlash;
        float lastPhase;
        float introHeight = 38f;
        int introTolls;
        int deathStep;
        int choirTolls;
        byte pulsedTide;
        byte struckTide;
        byte warnedTide;
        byte endedChoir;
        byte openedChoir;
        byte endedTide;
        byte brokenShown;
        bool viewing;
        int rippleCursor;
        int layerShown;

        protected override bool Blinks(Renderer part) => skin == null || !skin.Owns(part);

        void BeginView()
        {
            if (viewing) return;
            viewing = true;
            lastPhase = Phase(NetTime());
            squeezes = Vector4.zero;
            introHeight = Mathf.Clamp(Headroom() - 12f, 6f, 38f);
            pulsedTide = tide.Value.serial;
            struckTide = tide.Value.serial;
            warnedTide = tide.Value.serial;
            endedChoir = 0;
            SpawnMirrors();
            if (!BossFx.canRender) return;
            threads = new MedusaStrands(threadCount);
            veils = new MedusaStrands(veilCount * 2) { weight = 3.6f, drag = 2.8f, drift = 2.3f, floorGap = 0.35f, wakeSide = 0.66f };
            for (int i = 0; i < threadCount; i++) threads.lengths[i] = threadLengths[i % threadLengths.Length];
            for (int i = 0; i < veilCount; i++)
            {
                veils.lengths[i] = 7.4f;
                veils.lengths[i + veilCount] = 5f;
            }
            rose = Make(floorPrefab);
            field = Make(floorPrefab);
            sheet = Make(sheetPrefab);
            if (rose != null) rose.Use(LumeFloor.Kind.Rose, Ink(0.34f, 0.24f, 1f), Ink(0.1f, 0.5f, 0.95f), Ink(1f, 0.7f, 0.3f));
            if (armsPrefab != null) arms = Instantiate(armsPrefab).GetComponent<MedusaArms>();
            if (!isIntro || skin == null) return;
            presence = 0f;
            skin.Paint(Look(lastPhase), threads.packed, veils.packed);
        }

        static Color Ink(float r, float g, float b) => new Color(r, g, b, 1f);

        static LumeFloor Make(GameObject prefab) => prefab != null ? Instantiate(prefab).GetComponent<LumeFloor>() : null;

        float Headroom() => Physics.Raycast(transform.position + Vector3.up * 9f, Vector3.up, out RaycastHit hit, 60f, Layers.worldMask, QueryTriggerInteraction.Ignore) ? hit.distance : 60f;

        void SpawnMirrors()
        {
            if (mirrorPrefab == null) return;
            for (int i = 0; i < mirrors.Length; i++)
            {
                GameObject made = Instantiate(mirrorPrefab, transform.position + Vector3.down * 200f, transform.rotation);
                mirrors[i] = made.GetComponent<MedusaMirror>();
                mirrors[i].Bind(this, i);
                made.SetActive(false);
                if (!BossFx.canRender) continue;
                mirrorRoses[i] = Make(floorPrefab);
                if (mirrorRoses[i] != null) mirrorRoses[i].Use(LumeFloor.Kind.Rose, Ink(0.34f, 0.24f, 1f), Ink(0.1f, 0.5f, 0.95f), Ink(1f, 0.7f, 0.3f));
            }
        }

        void EndView()
        {
            if (!viewing) return;
            viewing = false;
            for (int i = 0; i < mirrors.Length; i++)
            {
                if (mirrors[i] != null) Destroy(mirrors[i].gameObject);
                if (mirrorRoses[i] != null) Destroy(mirrorRoses[i].gameObject);
            }
            if (rose != null) Destroy(rose.gameObject);
            if (field != null) Destroy(field.gameObject);
            if (sheet != null) Destroy(sheet.gameObject);
            if (arms != null) Destroy(arms.gameObject);
        }

        protected override void OnHitShown(Vector3 point, bool critical)
        {
            if (skin == null) return;
            Vector3 local = skin.bulk.InverseTransformPoint(point);
            if (critical || (local - new Vector3(0f, -0.6f, 0f)).sqrMagnitude < 5f)
            {
                Toll(new Vector2(local.z, -local.x).normalized * 26f, 0.35f);
                BossFx.Sound(SfxId.CastleBell, point, 0.55f, Random.Range(1.25f, 1.4f), 120f);
                return;
            }
            rippleCursor = (rippleCursor + 1) % ripples.Length;
            ripples[rippleCursor] = new Vector4(local.x, local.y, local.z, 0f);
            Vector3 away = -local.normalized;
            shearSpeed += new Vector3(away.x, 0f, away.z) * 1.1f;
        }

        void Toll(Vector2 push, float glow)
        {
            swingSpeed += push;
            gesture.ember = Mathf.Min(2.4f, gesture.ember + glow);
        }

        protected override void ClientAnimate(float dt)
        {
            if (animState.Value == animDead || skin == null) return;
            Animate(animState.Value, dt);
        }

        Gesture Wish(byte state)
        {
            float time = animStateTime;
            var wish = new Gesture { glow = 1f, ember = 1f, spin = 5f };
            switch (state)
            {
                case stateReach:
                    wish.hold = 0.85f;
                    wish.squeeze = -0.4f;
                    wish.lift = -0.7f;
                    wish.glow = 1.3f;
                    wish.guide = 7f * MedusaShape.Ease(0f, 1.2f, time);
                    wish.angle = Mathf.Lerp(12f, 46f, MedusaShape.Ease(0f, 1.5f, time));
                    wish.curl = 54f;
                    wish.veilGuide = 2.4f;
                    wish.veilAngle = 24f;
                    wish.spin = 14f;
                    break;
                case stateDance:
                    wish.hold = 0.8f;
                    wish.squeeze = -0.3f + 0.12f * Mathf.Sin(time * 5f);
                    wish.lift = -0.5f;
                    wish.glow = 1.5f;
                    wish.ember = 1.6f;
                    wish.guide = 4f;
                    wish.angle = 42f + 6f * Mathf.Sin(time * 1.9f);
                    wish.curl = 48f;
                    wish.veilGuide = 2f;
                    wish.veilAngle = 16f;
                    break;
                case stateInhale:
                    float charge = MedusaShape.Ease(0f, 1.6f, time);
                    wish.hold = 1f;
                    wish.squeeze = 0.35f + 0.65f * charge;
                    wish.lift = 1.5f * charge;
                    wish.glow = Mathf.Lerp(0.55f, 1.7f, charge * charge);
                    wish.ember = 1f + charge;
                    wish.guide = 5f * charge;
                    wish.angle = -9f;
                    wish.curl = -16f;
                    wish.veilGuide = 4f * charge;
                    wish.veilAngle = -6f;
                    wish.spin = 5f + 60f * charge;
                    wish.tremble = charge;
                    break;
                case stateRelease:
                    float loose = MedusaShape.Ease(0.35f, 1.4f, time);
                    wish.hold = 1f;
                    wish.squeeze = Mathf.Lerp(-0.62f, -0.2f, loose);
                    wish.lift = Mathf.Lerp(2.2f, 0.9f, loose);
                    wish.glow = Mathf.Lerp(2f, 1.1f, loose);
                    wish.ember = 1.8f;
                    wish.guide = Mathf.Lerp(9f, 1.2f, loose);
                    wish.angle = 84f;
                    wish.curl = 26f;
                    wish.veilGuide = Mathf.Lerp(5f, 0.8f, loose);
                    wish.veilAngle = 46f;
                    wish.spin = 22f;
                    break;
                case stateStrike:
                    wish.hold = 0.8f;
                    wish.squeeze = 0.4f;
                    wish.glow = 1.8f;
                    wish.ember = 2f;
                    wish.tremble = 0.6f;
                    break;
                case stateBrood:
                    wish.hold = 1f;
                    wish.squeeze = 0.32f + 0.5f * Mathf.Sin(time * 15f);
                    wish.lift = 0.6f;
                    wish.glow = 1.3f;
                    wish.guide = 1.5f;
                    wish.angle = 34f;
                    wish.spin = 80f;
                    break;
                case stateToll:
                    wish.hold = 0.9f;
                    wish.squeeze = 0.6f;
                    wish.glow = Mathf.Lerp(1f, 0.08f, MedusaShape.Ease(0.1f, 0.9f, time));
                    wish.ember = Mathf.Lerp(2f, 0.1f, MedusaShape.Ease(0.3f, 1.1f, time));
                    break;
                case stateShuffle:
                    wish.hold = 0.6f;
                    wish.squeeze = 0.42f;
                    wish.glow = 1.35f;
                    wish.ember = 0.6f;
                    wish.spin = 120f;
                    break;
                case stateChoir:
                    float swell = MedusaShape.Ease(0f, choirSeconds, time);
                    wish.hold = 0.75f;
                    wish.squeeze = -0.12f - 0.22f * swell + 0.2f * Mathf.Sin(time * Mathf.Lerp(4f, 11f, swell));
                    wish.lift = -0.8f;
                    wish.glow = 0.95f + 1.1f * swell * swell;
                    wish.ember = 0.8f + swell;
                    wish.spin = 10f + 30f * swell;
                    wish.tremble = swell * 0.7f;
                    wish.guide = 1.7f * MedusaShape.Ease(0.1f, 0.9f, time);
                    wish.angle = 9f;
                    wish.veilGuide = 1.5f * MedusaShape.Ease(0.1f, 0.9f, time);
                    wish.veilAngle = 7f;
                    break;
                case stateBlast:
                    wish.hold = 1f;
                    wish.squeeze = -0.65f;
                    wish.lift = 0.8f;
                    wish.glow = Mathf.Lerp(3.2f, 0.5f, MedusaShape.Ease(0.05f, 0.9f, time));
                    wish.ember = 2f;
                    wish.guide = 8f;
                    wish.angle = 80f;
                    wish.curl = 20f;
                    wish.veilGuide = 5f;
                    wish.veilAngle = 48f;
                    break;
                case stateTired:
                    wish.hold = 0.85f;
                    wish.squeeze = -0.42f + 0.05f * Mathf.Sin(time * 2.4f);
                    wish.lift = -4.2f;
                    wish.glow = 0.55f + 0.08f * Mathf.Sin(time * 3.1f);
                    wish.ember = 1.9f + 0.3f * Mathf.Sin(time * 6f);
                    wish.veilGuide = 3f;
                    wish.veilAngle = 40f;
                    wish.spin = 3f;
                    wish.slump = 5f;
                    break;
                case stateStunned:
                    wish.hold = 1f;
                    wish.squeeze = -0.55f + 0.04f * Mathf.Sin(time * 3f);
                    wish.lift = -4.4f + 0.5f * Mathf.Exp(-time * 2.4f) * Mathf.Sin(time * 9f);
                    wish.glow = 0.3f + 0.12f * Mathf.PerlinNoise(time * 5f, 0.4f);
                    wish.ember = 2.2f;
                    wish.veilGuide = 2.6f;
                    wish.veilAngle = 50f;
                    wish.spin = 0f;
                    wish.slump = 13f;
                    break;
                case stateFury:
                    float rage = MedusaShape.Ease(0.1f, 0.8f, time);
                    wish.hold = 1f;
                    wish.squeeze = Mathf.Lerp(0.9f, -0.5f, MedusaShape.Ease(0.55f, 0.8f, time)) + 0.1f * Mathf.Sin(time * 20f);
                    wish.lift = 1.4f * rage;
                    wish.glow = 1f + 1.6f * rage;
                    wish.ember = 2f;
                    wish.guide = 6f * rage;
                    wish.angle = 78f;
                    wish.curl = 40f;
                    wish.veilGuide = 4f * rage;
                    wish.veilAngle = 44f;
                    wish.spin = 90f;
                    wish.tremble = 1f;
                    break;
            }
            return wish;
        }

        static void Spring(ref float value, ref float speed, float goal, float force, float damp, float dt)
        {
            speed += ((goal - value) * force - speed * damp) * dt;
            value += speed * dt;
        }

        void Animate(byte state, float dt)
        {
            dt = Mathf.Min(dt, 0.05f);
            double now = NetTime();
            float phase = Phase(now);
            Gesture wish = Wish(state);
            float ease = 1f - Mathf.Exp(-6.5f * dt);
            gesture.hold = Mathf.Lerp(gesture.hold, wish.hold, ease);
            gesture.squeeze = Mathf.Lerp(gesture.squeeze, wish.squeeze, 1f - Mathf.Exp(-16f * dt));
            gesture.lift = Mathf.Lerp(gesture.lift, wish.lift, 1f - Mathf.Exp((wish.lift < gesture.lift ? -3.4f : -4.6f) * dt));
            gesture.glow = Mathf.Lerp(gesture.glow, wish.glow, 1f - Mathf.Exp(-9f * dt));
            gesture.ember = Mathf.Lerp(gesture.ember, wish.ember, 1f - Mathf.Exp(-3.6f * dt));
            gesture.guide = Mathf.Lerp(gesture.guide, wish.guide, ease);
            gesture.angle = Mathf.Lerp(gesture.angle, wish.guide > 0.01f ? wish.angle : gesture.angle, ease);
            gesture.curl = Mathf.Lerp(gesture.curl, wish.curl, ease);
            gesture.veilGuide = Mathf.Lerp(gesture.veilGuide, wish.veilGuide, ease);
            gesture.veilAngle = Mathf.Lerp(gesture.veilAngle, wish.veilGuide > 0.01f ? wish.veilAngle : gesture.veilAngle, ease);
            gesture.spin = Mathf.Lerp(gesture.spin, wish.spin, ease);
            gesture.tremble = Mathf.Lerp(gesture.tremble, wish.tremble, ease);
            gesture.slump = Mathf.Lerp(gesture.slump, wish.slump, ease);
            fury01 = Mathf.MoveTowards(fury01, inPhaseTwo ? 1f : 0f, dt * 0.8f);
            float natural = MedusaShape.Contraction(phase) * (state == animMove ? 1f : 0.82f);
            float goal = Mathf.Lerp(natural, gesture.squeeze, gesture.hold);
            Spring(ref squeezeNow, ref squeezeSpeed, goal, 420f, 30f, dt);
            squeezes.x = squeezeNow;
            squeezes.y = Mathf.Lerp(squeezes.y, squeezes.x, 1f - Mathf.Exp(-dt / 0.055f));
            squeezes.z = Mathf.Lerp(squeezes.z, squeezes.y, 1f - Mathf.Exp(-dt / 0.055f));
            squeezes.w = Mathf.Lerp(squeezes.w, squeezes.z, 1f - Mathf.Exp(-dt / 0.055f));
            Move(phase, dt);
            Pose(dt);
            headCenter = singing || state == stateChoir || state == stateShuffle || state == stateToll ? new Vector3(0f, -400f, 0f) : transform.InverseTransformPoint(skin.heart + Vector3.up * 0.9f);
            bool counted = Mathf.Floor(phase - 0.12f) > Mathf.Floor(lastPhase - 0.12f);
            lastPhase = phase;
            if (BossFx.canRender) Show(state, now, phase, dt, counted);
            else ShowMirrors(state, now, dt);
        }

        void Move(float phase, float dt)
        {
            Vector3 speed = velocity;
            speed.y = 0f;
            Vector3 push = dt > 0f ? Vector3.ClampMagnitude((speed - lastVelocity) / dt, 26f) : Vector3.zero;
            lastVelocity = speed;
            float thrust = MedusaShape.Thrust(phase);
            Spring(ref bob, ref bobSpeed, (thrust - 1f) * 0.62f * (1f - gesture.hold * 0.75f), 9f, 3.2f, dt);
            Vector3 along = visual.InverseTransformDirection(speed);
            Vector3 jolt = visual.InverseTransformDirection(push);
            var wishTilt = new Vector2(Mathf.Clamp(along.z * 2.3f * (0.7f + 0.3f * thrust) + jolt.z * 0.25f, -20f, 20f), Mathf.Clamp(-along.x * 2.3f * (0.7f + 0.3f * thrust) - jolt.x * 0.25f, -20f, 20f));
            wishTilt.x += gesture.slump;
            wishTilt.y += gesture.slump * 0.6f;
            Spring(ref tilt.x, ref tiltSpeed.x, wishTilt.x, 20f, 5.5f, dt);
            Spring(ref tilt.y, ref tiltSpeed.y, wishTilt.y, 20f, 5.5f, dt);
            Vector3 lag = -along * 0.085f - jolt * 0.022f;
            shearSpeed += ((lag - shear) * 46f - shearSpeed * 6.4f) * dt;
            shear += shearSpeed * dt;
            shear.y = 0f;
            shear = Vector3.ClampMagnitude(shear, 1.7f);
            var drive = new Vector2(jolt.z * 5f, -jolt.x * 5f);
            swingSpeed += (drive - swing * 13f - swingSpeed * 0.9f) * dt;
            swing += swingSpeed * dt;
            swing = Vector2.ClampMagnitude(swing, 42f);
            spinAngle = Mathf.Repeat(spinAngle + gesture.spin * dt, 360f);
        }

        void Pose(float dt)
        {
            float shake = gesture.tremble * 0.07f;
            var jitter = new Vector3(Mathf.Sin(clock * 47f), Mathf.Sin(clock * 53f + 1f), Mathf.Cos(clock * 43f)) * shake;
            skin.bulk.localPosition = Vector3.up * (bob + gesture.lift) + jitter;
            skin.bulk.localRotation = Quaternion.Euler(tilt.x, 0f, tilt.y) * Quaternion.Euler(0f, spinAngle, 0f);
            Quaternion back = Quaternion.Euler(0f, -spinAngle, 0f);
            skin.bell.localRotation = back * Quaternion.Euler(swing.x - tilt.x * 0.55f, 0f, swing.y - tilt.y * 0.55f);
            skin.tower.localRotation = back * Quaternion.Euler(Mathf.Sin(clock * 0.7f) * 1.6f + shear.z * 1.4f, Mathf.Sin(clock * 0.31f) * 5f, Mathf.Cos(clock * 0.6f) * 1.6f - shear.x * 1.4f);
            skin.lume.localRotation = Quaternion.Euler(-swing.x * 0.4f, clock * 34f, -swing.y * 0.4f);
            skin.lume.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(clock * 6f) + 0.22f * Mathf.Max(0f, gesture.ember - 1f));
        }

        MedusaLook Look(float phase)
        {
            for (int i = 0; i < ripples.Length; i++) ripples[i].w += Time.deltaTime;
            float beat = Mathf.Repeat(phase, 1f);
            Vector3 local = Quaternion.Euler(0f, -spinAngle, 0f) * shear;
            return new MedusaLook { squeeze = squeezes, shear = local, glow = gesture.glow, fury = fury01, presence = presence, flash = isFlashing ? 0.7f : 0f, beat = beat * 1.55f - 0.08f, beatPower = (1f - gesture.hold * 0.6f) * Mathf.Clamp01(1.4f - beat * 1.3f), ember = gesture.ember, beam = beam, spread = roseSpread, drop = roseDrop, turn = -spinAngle * Mathf.Deg2Rad, rippleA = ripples[0], rippleB = ripples[1], rippleC = ripples[2], rippleD = ripples[3] };
        }

        void Strands(float dt)
        {
            Matrix4x4 bulk = skin.bulk.localToWorldMatrix;
            Quaternion turn = skin.bulk.rotation;
            Vector3 local = Quaternion.Euler(0f, -spinAngle, 0f) * shear;
            for (int i = 0; i < threadCount; i++)
            {
                float angle = i * Mathf.PI * 2f / threadCount;
                var way = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                Vector3 rim = i % 2 == 0 ? way * 5.5f + Vector3.up * -0.38f : way * 6.42f + Vector3.up * -1.22f;
                rims[i] = bulk.MultiplyPoint3x4(MedusaShape.Bend(rim, squeezes, local));
                threads.roots[i] = rims[i];
                threads.outward[i] = turn * way;
            }
            for (int i = 0; i < veilCount * 2; i++)
            {
                bool inner = i < veilCount;
                float angle = (i % veilCount + (inner ? 0.5f : 1f)) * Mathf.PI * 2f / veilCount;
                var way = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                float open = 1f + 0.12f * gesture.veilGuide * 0.3f - 0.16f * Mathf.Max(0f, squeezes.z);
                veils.roots[i] = bulk.MultiplyPoint3x4(way * ((inner ? 2.7f : 3.5f) * open) + local * 0.4f + Vector3.up * 0.15f);
                veils.outward[i] = turn * way;
            }
            float jet = Mathf.Clamp(squeezeSpeed * 0.9f, 0f, 9f);
            threads.jet = jet;
            threads.guide = gesture.guide;
            threads.guideAngle = gesture.angle;
            threads.guideCurl = gesture.curl;
            veils.jet = jet * 0.8f;
            veils.guide = gesture.veilGuide;
            veils.guideAngle = gesture.veilAngle;
            threads.Step(dt, skin.bulk.position);
            veils.Step(dt, skin.bulk.position);
            Matrix4x4 frame = visual.worldToLocalMatrix;
            threads.Pack(frame, 1f);
            veils.Pack(frame, 1f);
        }

        float ViewDistance()
        {
            PlayerAgent local = Game.localPlayer;
            Camera view = local != null && local.cameraRig != null ? local.cameraRig.worldCamera : null;
            return view != null ? Vector3.Distance(view.transform.position, transform.position) : 0f;
        }
    }
}
