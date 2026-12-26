using UnityEngine;

namespace Ilhado
{
    public partial class FireView
    {
        const float selfRise = 5f;
        const float selfFall = 2.2f;
        const float selfFull = 2.4f;
        const float beatPeriod = 0.72f;
        const float handNear = 0.17f;

        BurnClose close;
        ViewModel hands;
        SoundLoop blaze;
        SoundLoop crackle;
        bool kindled;
        bool recorded;
        float selfGoal;
        float selfUntil;
        float selfEyes;
        float beat;
        float cooling;

        public float selfPower { get; private set; }
        public float selfBurst { get; private set; }
        public float selfPulse { get; private set; }
        public float selfRemaining { get; private set; }
        public float selfEyes01 => selfEyes;
        public bool isSelfBurning => kindled;
        public int handFlames => close != null ? close.licks.particleCount : 0;

        static bool IsSelf(Unity.Netcode.NetworkObject body)
        {
            PlayerAgent player = Game.localPlayer;
            return player != null && player.NetworkObject == body && player.isAlive;
        }

        void Kindle(BodyBurn burn, float now, float strength)
        {
            float left = Mathf.Max(0f, burn.until - now);
            if (kindled && burn.until > selfUntil + 1.2f) selfBurst = Mathf.Max(selfBurst, 0.5f);
            selfUntil = burn.until;
            selfRemaining = left;
            selfGoal = Mathf.Max(selfGoal, strength * Mathf.Lerp(0.45f, 1f, Mathf.Clamp01(left / selfFull)));
        }

        void UpdateSelf(float dt)
        {
            bool burning = selfGoal > 0f;
            if (!burning && !kindled && selfPower <= 0f)
            {
                if (cooling > 0f && (cooling -= dt) <= 0f && close != null) close.gameObject.SetActive(false);
                return;
            }
            cooling = 0.8f;
            if (burning && !kindled)
            {
                selfBurst = 1f;
                beat = 0f;
                if (FireAudio.Recorded(SfxId.BurnStart)) Sfx.Play(SfxId.BurnStart);
                else Sfx.Play(SfxId.FlamerStart, 0.8f, 0.78f);
            }
            if (!burning && kindled)
            {
                selfRemaining = 0f;
                PlayerMotor motor = Game.localPlayer != null ? Game.localPlayer.motor : null;
                SfxId end = motor != null && (motor.isSwimming || motor.isDiving || motor.isInWater) ? SfxId.BurnWater : SfxId.BurnStop;
                if (FireAudio.Recorded(end)) Sfx.Play(end);
                else Sfx.Play(SfxId.FlamerStop, 0.8f, 0.85f);
            }
            kindled = burning;
            selfPower = Mathf.MoveTowards(selfPower, selfGoal, dt * (selfGoal > selfPower ? selfRise : selfFall));
            selfBurst = Mathf.MoveTowards(selfBurst, 0f, dt * 1.6f);
            selfGoal = 0f;
            PlayerAgent player = Game.localPlayer;
            bool eyes = player != null && player.cameraRig != null && player.cameraRig.isActive && !player.cameraRig.isThirdPerson && !player.cameraRig.isDeathCamera;
            selfEyes = Mathf.MoveTowards(selfEyes, eyes ? 1f : 0f, dt * 6f);
            Beat(dt);
            Hear();
            BurnHands(player, eyes, dt);
        }

        void Beat(float dt)
        {
            beat += dt / beatPeriod;
            if (beat >= 1f)
            {
                beat -= Mathf.Floor(beat);
                if (selfPower > 0.25f) FireAudio.PlayThump(0.5f * selfPower);
            }
            float second = Mathf.Repeat(beat - 0.24f, 1f);
            selfPulse = Mathf.Clamp01(Mathf.Exp(-5.2f * beat) + 0.55f * Mathf.Exp(-6.5f * second)) * 2f - 1f;
        }

        void Hear()
        {
            if (blaze == null)
            {
                recorded = FireAudio.Recorded(SfxId.BurnLoop);
                blaze = SoundLoop.Attach(transform, recorded ? SfxId.BurnLoop : SfxId.FlamerLoop);
                crackle = SoundLoop.Attach(transform, SfxId.FireCrackle);
                blaze.flat = crackle.flat = true;
            }
            bool loud = selfPower > 0.02f;
            blaze.Set(loud, 0.75f * selfPower * (0.85f + 0.15f * selfPulse) + 0.25f * selfBurst, recorded ? 0.92f + 0.08f * selfPower : 0.62f + 0.1f * selfPower);
            crackle.Set(loud, 0.9f * selfPower, 1.08f);
        }

        void BurnHands(PlayerAgent player, bool eyes, float dt)
        {
            if (close == null)
            {
                FireLibrary library = FireLibrary.instance;
                if (library == null || library.closeFire == null || player == null || player.cameraRig == null || player.cameraRig.worldCamera == null) return;
                if (!Instantiate(library.closeFire, player.cameraRig.worldCamera.transform, false).TryGetComponent(out close)) return;
                hands = player.cameraRig.GetComponentInChildren<ViewModel>(true);
            }
            if (!close.gameObject.activeSelf) close.gameObject.SetActive(true);
            bool lit = eyes && selfPower > 0.02f;
            if (close.glow.enabled != lit) close.glow.enabled = lit;
            if (lit) close.glow.intensity = close.glowPower * selfPower * (0.72f + 0.5f * Mathf.PerlinNoise(Time.time * 7.3f, 3.1f) + 0.35f * Mathf.PerlinNoise(Time.time * 17f, 9.4f) + 0.2f * selfPulse);
            bool sparkling = lit && selfPower > 0.15f;
            if (close.sparks.isEmitting != sparkling)
            {
                if (sparkling) close.sparks.Play(false);
                else close.sparks.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
            if (!lit || hands == null || !hands.isActiveAndEnabled) return;
            LickArm(hands.rightArmRenderer, hands.rightForearm, hands.rightHandShown, 1f, dt);
            LickArm(hands.leftArmRenderer, hands.leftForearm, hands.leftHandShown, -1f, dt);
            if (player.weapon == null || player.weapon.aimBlend < 0.2f) Lick(hands.weaponRenderer, hands.weaponRenderer.transform, hands.weaponRenderer.enabled, 0f, 5f, 0.055f, dt);
        }

        static bool InSight(Vector3 local) => local.z > handNear && Mathf.Abs(local.y) < local.z * 0.56f && Mathf.Abs(local.x) < local.z * 0.95f;

        void LickArm(MeshRenderer rigid, Transform forearm, bool shown, float side, float dt) => Lick(rigid, rigid != null && !rigid.enabled && forearm != null ? forearm : rigid != null ? rigid.transform : null, shown, side, 38f, 0.09f, dt);

        static Vector3 Skin(MeshRenderer skin, bool jointed, float side)
        {
            if (side == 0f)
            {
                Bounds box = skin.localBounds;
                return box.center + Vector3.Scale(box.extents, new Vector3(Random.Range(-0.6f, 0.6f), Random.Range(0f, 0.7f), Random.Range(-0.7f, 0.25f)));
            }
            Vector3 along = CharacterLook.viewElbow.normalized;
            Vector3 around = Vector3.ProjectOnPlane(Random.onUnitSphere + Vector3.up * 0.5f, along).normalized;
            Vector3 spot = (jointed ? Vector3.zero : CharacterLook.viewWrist) + along * Random.Range(-0.07f, 0.34f) + around * 0.038f;
            spot.x *= side;
            return spot;
        }

        void Lick(MeshRenderer skin, Transform place, bool shown, float side, float rate, float width, float dt)
        {
            if (skin == null || place == null || !shown || !skin.gameObject.activeInHierarchy) return;
            int count = Count(rate * selfPower * dt);
            if (count == 0) return;
            Transform view = close.transform;
            Vector3 up = view.InverseTransformDirection(Vector3.up);
            for (int i = 0; i < count; i++)
            {
                Vector3 local = Vector3.zero;
                for (int attempt = 0; attempt < 4 && !InSight(local); attempt++) local = view.InverseTransformPoint(place.TransformPoint(Skin(skin, place != skin.transform, side)));
                if (!InSight(local)) continue;
                local *= 0.95f;
                float size = width * Random.Range(0.7f, 1.5f) * (0.6f + 0.4f * selfPower) * Mathf.Clamp(local.z / 0.42f, 0.6f, 1.4f);
                var emit = new ParticleSystem.EmitParams { position = local - up * (size * 0.35f), startLifetime = Random.Range(0.3f, 0.55f), startSize3D = new Vector3(size, size * 2f, size), startColor = airborne, velocity = up * Random.Range(0.05f, 0.18f), applyShapeToPosition = false };
                close.licks.Emit(emit, 1);
            }
        }
    }
}
