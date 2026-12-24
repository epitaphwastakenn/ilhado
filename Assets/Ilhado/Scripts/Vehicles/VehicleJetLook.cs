using UnityEngine;

namespace Ilhado
{
    public partial class VehicleJet
    {
        const float gearSeconds = 1.5f;
        const float bayHold = 1.6f;
        const float gunSwing = 9f;
        const float groundCrash = 24f;
        const float airCrash = 22f;
        const float gunFocus = 420f;

        public Transform canopy;
        public float canopyOpen = 38f;
        public Transform[] legs = new Transform[0];
        public Vector3[] legFolds = new Vector3[0];
        public Transform[] stabs = new Transform[0];
        public Transform[] flaps = new Transform[0];
        public Transform[] rudders = new Transform[0];
        public Transform[] flames = new Transform[0];
        public Light flameLight;
        public ParticleSystem[] burners = new ParticleSystem[0];
        public Transform[] bayDoors = new Transform[0];
        public int bayStation = -1;
        public TrailRenderer[] vapors = new TrailRenderer[0];
        public Transform stick;
        public Transform lever;
        public Renderer[] navigation = new Renderer[0];
        public Renderer beacon;
        public Renderer strobe;
        public Renderer screen;
        public Material lampLit;
        public Material lampGlow;
        public ParticleSystem touchDust;
        public JetSound sound;

        public float gearOut { get; private set; } = 1f;
        public float burn { get; private set; }

        Renderer[][] legSkins;
        Quaternion[] legRests;
        Quaternion[] stabRests;
        Quaternion[] flapRests;
        Quaternion[] rudderRests;
        float canopyShown;
        float surveyTimer;
        float pitchShown;
        float rollShown;
        float yawShown;
        float flapShown;
        float bayUntil = -10f;
        float bayShown;
        bool legsShown = true;
        bool smallShown = true;
        bool panesClear;

        static Quaternion[] Rests(Transform[] parts)
        {
            var rests = new Quaternion[parts.Length];
            for (int i = 0; i < parts.Length; i++) rests[i] = parts[i] != null ? parts[i].localRotation : Quaternion.identity;
            return rests;
        }

        public override void OnNetworkSpawn()
        {
            if (legSkins == null)
            {
                legSkins = new Renderer[legs.Length][];
                for (int i = 0; i < legs.Length; i++) legSkins[i] = legs[i].GetComponentsInChildren<Renderer>(true);
                legRests = Rests(legs);
                stabRests = Rests(stabs);
                flapRests = Rests(flaps);
                rudderRests = Rests(rudders);
            }
            base.OnNetworkSpawn();
            if (IsServer)
            {
                altitude = Mathf.Max(0f, transform.position.y - LandUnder(transform.position));
                isLanded = altitude < 2.5f;
            }
            gearOut = isLandedShown ? 1f : 0f;
        }

        protected override void OnDriverChanged(PlayerAgent next)
        {
            base.OnDriverChanged(next);
            if (next != null && next.isLocal) HudJet.Show(this);
        }

        protected bool Near(float range)
        {
            PlayerAgent local = Game.localPlayer;
            return local != null && (local.transform.position - transform.position).sqrMagnitude < range * range;
        }

        protected override void Animate(float step)
        {
            if (!simulates || body.isKinematic) Watch(step);
            if (IsServer) KeepHome();
            crashSpeed = isLandedShown ? groundCrash : airCrash;
            Alerts();
            if (drivenHere) SwitchSafety();
            if (drivenHere) AimGun();
            if (sound != null) sound.Tick(this, step);
            if (!CombatLibrary.canRender) return;
            bool near = Near(260f);
            Gear(step);
            Canopy(step);
            Flames(step, near);
            Surfaces(step, near);
            Bay(step);
            Lamps(near);
            Vapor(near);
            HideSmall();
            ClearPanes();
        }

        void AimGun()
        {
            PlayerAgent local = Game.localPlayer;
            if (armament == null || local == null || local.cameraRig == null || local.motor == null) return;
            Vector3 eye = local.cameraRig.transform.position;
            Vector3 forward = Quaternion.Euler(local.motor.pitch, local.motor.yaw, 0f) * Vector3.forward;
            float skip = Mathf.Max(0f, Vector3.Dot(transform.position + transform.forward * 8f - eye, forward));
            Vector3 from = eye + forward * skip;
            float reach = Physics.Raycast(from, forward, out RaycastHit hit, gunFocus, Layers.shootMask, QueryTriggerInteraction.Ignore) ? hit.distance : gunFocus;
            Vector3 point = from + forward * reach;
            for (int i = 0; i < armament.stations.Length; i++)
            {
                VehicleStation station = armament.stations[i];
                if (station.kind != VehicleWeaponKind.Gun || station.seat != 0 || station.muzzles.Length == 0) continue;
                Transform muzzle = station.muzzles[0];
                muzzle.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(point - muzzle.position, transform.up), gunSwing);
            }
        }

        void Watch(float step)
        {
            surveyTimer -= step;
            if (surveyTimer <= 0f)
            {
                surveyTimer = 0.12f;
                altitude = Mathf.Max(0f, transform.position.y - LandUnder(transform.position));
            }
            heading = transform.eulerAngles.y;
            climb = -Mathf.DeltaAngle(0f, transform.eulerAngles.x);
            bank = -Mathf.DeltaAngle(0f, transform.eulerAngles.z);
            pace = speed;
            isStalling = motion.Value.Has(VehicleMotion.flagStall);
            isBoosting = motion.Value.Has(VehicleMotion.flagSlide);
        }

        void Gear(float step)
        {
            bool down = isLandedShown || isTowed || !isRunnable || speed < gearSpeed + 3f && altitude < approachHeight + 14f;
            gearOut = Mathf.MoveTowards(gearOut, down ? 1f : 0f, step / gearSeconds);
            float ease = gearOut * gearOut * (3f - 2f * gearOut);
            for (int i = 0; i < legs.Length; i++) legs[i].localRotation = Quaternion.Euler(legFolds[i] * (1f - ease)) * legRests[i];
            bool show = gearOut > 0.02f;
            if (show == legsShown) return;
            legsShown = show;
            for (int i = 0; i < legSkins.Length; i++)
            {
                for (int k = 0; k < legSkins[i].Length; k++) legSkins[i][k].enabled = show;
            }
        }

        void Canopy(float step)
        {
            if (canopy == null) return;
            bool open = isRunnable && isLandedShown && !hasPassengers && !isTowed && speed < 1f;
            canopyShown = Mathf.MoveTowards(canopyShown, open ? 1f : 0f, step * 0.9f);
            canopy.localRotation = Quaternion.Euler(-canopyOpen * Mathf.SmoothStep(0f, 1f, canopyShown), 0f, 0f);
        }

        void Flames(float step, bool near)
        {
            float power = motion.Value.power01;
            float goal = !engineOn ? 0f : isBoosting ? 1f : 0.12f + power * 0.42f;
            burn = Mathf.MoveTowards(burn, goal, step * 2.2f);
            for (int i = 0; i < flames.Length; i++)
            {
                bool show = burn > 0.02f;
                if (flames[i].gameObject.activeSelf != show) flames[i].gameObject.SetActive(show);
                if (!show) continue;
                float flicker = 1f + Mathf.Sin(Time.time * 71f + i * 2.1f) * 0.07f + Mathf.PerlinNoise(Time.time * 23f, i * 3.7f) * 0.16f;
                float wide = Mathf.Lerp(0.55f, 1.05f, burn);
                flames[i].localScale = new Vector3(wide, wide, Mathf.Lerp(0.1f, burners.Length > 0 ? 0.62f : 1.15f, burn) * flicker);
            }
            bool blaze = near && burn > 0.62f;
            for (int i = 0; i < burners.Length; i++)
            {
                if (burners[i] == null || burners[i].isEmitting == blaze) continue;
                if (blaze) burners[i].Play(true);
                else burners[i].Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            if (flameLight == null) return;
            bool lit = near && burn > 0.3f;
            if (flameLight.enabled != lit) flameLight.enabled = lit;
            if (lit) flameLight.intensity = burn * 7f;
        }

        void Surfaces(float step, bool near)
        {
            if (!near) return;
            Vector3 around = transform.InverseTransformDirection(spin);
            float ease = 1f - Mathf.Exp(-8f * step);
            bool air = !isLandedShown;
            Vector2 held = drivenHere ? input.move : Vector2.zero;
            pitchShown = Mathf.Lerp(pitchShown, Mathf.Clamp(air ? around.x * 16f : 0f, -16f, 16f), ease);
            rollShown = Mathf.Lerp(rollShown, Mathf.Clamp(air ? around.z * 9f : -held.x * 10f, -16f, 16f), ease);
            yawShown = Mathf.Lerp(yawShown, Mathf.Clamp(air ? -around.y * 14f : -held.x * 22f, -22f, 22f), ease);
            float brakes = gearOut * (engineOn || air ? 18f : 0f);
            flapShown = Mathf.Lerp(flapShown, brakes, ease);
            for (int i = 0; i < stabs.Length; i++) stabs[i].localRotation = Quaternion.Euler(pitchShown + ((i & 1) == 0 ? rollShown : -rollShown) * 0.6f, 0f, 0f) * stabRests[i];
            for (int i = 0; i < flaps.Length; i++) flaps[i].localRotation = Quaternion.Euler(flapShown + ((i & 1) == 0 ? rollShown : -rollShown), 0f, 0f) * flapRests[i];
            for (int i = 0; i < rudders.Length; i++) rudders[i].localRotation = Quaternion.Euler(0f, yawShown, 0f) * rudderRests[i];
            if (stick != null) stick.localRotation = Quaternion.Euler(pitchShown * 0.7f, 0f, rollShown * 0.8f);
            if (lever != null) lever.localRotation = Quaternion.Euler(Mathf.Lerp(-18f, 24f, burn), 0f, 0f);
        }

        void Bay(float step)
        {
            if (bayDoors.Length == 0) return;
            bool chosen = armament != null && armament.localSeat == 0 && armament.currentIndex == bayStation && !isLandedShown && armament.RoundsLeft(bayStation) > 0;
            bayShown = Mathf.MoveTowards(bayShown, chosen || Time.time < bayUntil ? 1f : 0f, step * 2f);
            for (int i = 0; i < bayDoors.Length; i++) bayDoors[i].localRotation = Quaternion.Euler(0f, 0f, (i == 0 ? -1f : 1f) * 82f * Mathf.SmoothStep(0f, 1f, bayShown));
        }

        public override void OnShown(int station, Vector3 muzzle, Vector3 direction)
        {
            if (station == bayStation) bayUntil = Time.time + bayHold;
        }

        void Lamps(bool near)
        {
            bool on = isRunnable && (engineOn || lights.Value);
            for (int i = 0; i < navigation.Length; i++) Glow(navigation[i], on);
            float clock = Time.time + NetworkObjectId * 0.31f;
            float blink = Mathf.Repeat(clock + 0.5f, 1.3f);
            Glow(beacon, on && Mathf.Repeat(clock, 1.15f) < 0.13f);
            Glow(strobe, on && (blink < 0.05f || blink > 0.14f && blink < 0.19f));
            if (screen != null && screen.enabled != on) screen.enabled = on;
        }

        void Glow(Renderer lamp, bool on)
        {
            if (lamp == null) return;
            Material wanted = on ? lampGlow : lampLit;
            if (lamp.sharedMaterial != wanted) lamp.sharedMaterial = wanted;
        }

        void Vapor(bool near)
        {
            float hard = Mathf.Abs(transform.InverseTransformDirection(spin).x) + Mathf.Abs(spin.y);
            bool trail = !isLandedShown && isRunnable && speed > 38f && (hard > 0.55f || isBoosting);
            for (int i = 0; i < vapors.Length; i++)
            {
                if (vapors[i] != null && vapors[i].emitting != trail) vapors[i].emitting = trail;
            }
        }

        void HideSmall()
        {
            bool show = Near(90f);
            if (show == smallShown || detailed.Length == 0) return;
            smallShown = show;
            for (int i = 0; i < detailed.Length; i++)
            {
                if (detailed[i] != null) detailed[i].forceRenderingOff = !show;
            }
        }

        void ClearPanes()
        {
            PlayerAgent local = Game.localPlayer;
            bool clear = local != null && local.seat != null && local.seat.isSeated && local.seat.vehicle == this && local.cameraRig != null && !local.cameraRig.isThirdPerson;
            if (clear == panesClear) return;
            panesClear = clear;
            for (int i = 0; i < panes.Length; i++)
            {
                if (panes[i] != null) panes[i].forceRenderingOff = clear;
            }
        }
    }
}
