using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public enum LandingState : byte
    {
        None,
        Clear,
        Slope,
        Blocked,
        Water
    }

    public partial class VehicleHeli
    {
        static readonly int presenceId = Shader.PropertyToID("_Presence");
        static readonly int colorId = Shader.PropertyToID("_Color");
        static readonly int centerId = Shader.PropertyToID("_Center");
        static readonly int headingId = Shader.PropertyToID("_Heading");
        static readonly int closeId = Shader.PropertyToID("_Close");
        static readonly int normalId = Shader.PropertyToID("_Normal");
        static readonly int washId = Shader.PropertyToID("_PlantWash");

        static readonly Color guideClear = new Color(0.42f, 1f, 0.55f, 1f);
        static readonly Color guideSlope = new Color(1f, 0.78f, 0.25f, 1f);
        static readonly Color guideBlocked = new Color(1f, 0.33f, 0.26f, 1f);

        public Transform mast;
        public Transform hub;
        public Transform[] blades = new Transform[0];
        public Renderer[] bladeSkins = new Renderer[0];
        public MeshRenderer disc;
        public Transform tailHub;
        public Renderer[] tailSkins = new Renderer[0];
        public MeshRenderer tailDisc;
        public Transform[] sticks = new Transform[0];
        public Transform[] levers = new Transform[0];
        public Transform[] horizons = new Transform[0];
        public Transform[] needles = new Transform[0];
        public Transform bobble;
        public Renderer[] navigation = new Renderer[0];
        public Renderer beacon;
        public Renderer strobe;
        public Renderer lens;
        public Renderer screen;
        public LampShade landingShade;
        public float landingPower = 60f;
        public Material lampLit;
        public Material lampGlow;
        public Light beaconLight;
        public MeshRenderer guide;
        public ParticleSystem dust;
        public ParticleSystem spray;
        public HeliSound sound;
        public float guideRadius = 3.4f;
        public float guideHeight = 24f;
        public float washHeight = 11f;

        public LandingState landing { get; private set; }

        MaterialPropertyBlock discBlock;
        MaterialPropertyBlock guideBlock;
        readonly float[] needleShown = new float[4];
        float hubAngle;
        float tailAngle;
        float discAngle;
        float discShown = -1f;
        bool bladesHidden;
        Vector2 stickShown;
        Vector2 nod;
        Vector2 nodSpeed;
        Vector3 nodVelocity;
        float leverShown;
        float surveyTimer;
        float guideShown;
        float guideColorBlend;
        Color guideTint = guideClear;
        float landingTimer;
        bool wasLanded = true;
        bool smallShown = true;
        bool washing;
        bool panesClear;

        public override void OnNetworkDespawn()
        {
            if (washing) Shader.SetGlobalVector(washId, Vector4.zero);
            washing = false;
            DespawnRotor();
            base.OnNetworkDespawn();
        }

        protected override void OnDriverChanged(PlayerAgent next)
        {
            base.OnDriverChanged(next);
            if (next != null && next.isLocal) HudFlight.Show(this);
        }

        bool Near(float range)
        {
            PlayerAgent local = Game.localPlayer;
            return local != null && (local.transform.position - transform.position).sqrMagnitude < range * range;
        }

        protected override void Animate(float step)
        {
            bool gone = isRotorGone;
            float goal = gone ? 0f : engineOn ? 1f : isGliding ? 0.74f : 0f;
            if (gone) rotor = Mathf.Min(rotor, 0.62f);
            rotor = Mathf.MoveTowards(rotor, goal, step / (gone ? 5f : goal > rotor ? spoolSeconds : isRunnable ? 8f : 3f));
            bool near = Near(110f);
            if (!simulates || body.isKinematic) Watch(step, near);
            if (rotorShield != null && rotorShield.enabled && isWreck) rotorShield.enabled = false;
            TurnRotors(step, near);
            Lamps(near);
            HideSmall();
            ClearPanes();
            if (near)
            {
                Controls(step);
                Gauges(step);
                Nod(step);
            }
            Wash(near);
            Guide(step);
            Alerts();
            if (sound != null) sound.Tick(this, step);
            if (wasLanded != isLandedShown)
            {
                wasLanded = isLandedShown;
                if (wasLanded && near) Sfx.PlayAt(SfxId.StepMetal, transform.position, 0.9f, 0.62f);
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

        void Watch(float step, bool near)
        {
            surveyTimer -= step;
            if (surveyTimer > 0f || rotor < 0.05f && altitude < 0.2f && surveyTimer > -1f) return;
            surveyTimer = near ? 0.05f : 0.5f;
            Survey(transform.position, near ? 40f : 4f);
        }

        void TurnRotors(float step, bool near)
        {
            float speed = rotor * rotor * (3f - 2f * rotor);
            hubAngle = Mathf.Repeat(hubAngle + speed * 1130f * step, 360f);
            tailAngle = Mathf.Repeat(tailAngle + speed * 1870f * step, 360f);
            discAngle = Mathf.Repeat(discAngle + (180f + speed * 430f) * step, 360f);
            if (hub != null) hub.localRotation = Quaternion.Euler(0f, hubAngle, 0f);
            if (tailHub != null) tailHub.localRotation = Quaternion.Euler(tailAngle, 0f, 0f);
            float blur = isRotorGone ? 0f : Mathf.InverseLerp(0.4f, 0.8f, rotor);
            if (Mathf.Abs(blur - discShown) > 0.004f || blur != discShown && (blur == 0f || blur == 1f))
            {
                discShown = blur;
                if (discBlock == null) discBlock = new MaterialPropertyBlock();
                discBlock.SetFloat(presenceId, blur);
                ShowDisc(disc, blur);
                ShowDisc(tailDisc, blur);
            }
            bool hide = blur > 0.72f;
            if (hide != bladesHidden)
            {
                bladesHidden = hide;
                for (int i = 0; i < bladeSkins.Length; i++) bladeSkins[i].shadowCastingMode = hide ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
                for (int i = 0; i < tailSkins.Length; i++) tailSkins[i].enabled = !hide;
            }
            if (disc != null && blur > 0f) disc.transform.localRotation = Quaternion.Euler(0f, discAngle, 0f);
            if (tailDisc != null && blur > 0f) tailDisc.transform.localRotation = Quaternion.Euler(discAngle * 1.7f, 0f, 0f) * Quaternion.Euler(0f, 0f, 90f);
            if (!near) return;
            float load = isLandedShown ? 0f : Mathf.Clamp01(0.6f + (velocity.y + 2f) * 0.06f);
            float droop = Mathf.Lerp(3.4f, -0.6f - load * 2.6f, speed);
            for (int i = 0; i < blades.Length; i++) blades[i].localRotation = Quaternion.Euler(0f, i * 360f / blades.Length, 0f) * Quaternion.Euler(droop, 0f, 0f);
            if (mast != null) mast.localRotation = Quaternion.Euler(stickShown.y * 3.2f, 0f, -stickShown.x * 3.2f);
        }

        void ShowDisc(MeshRenderer target, float blur)
        {
            if (target == null) return;
            if (target.enabled != blur > 0f) target.enabled = blur > 0f;
            target.SetPropertyBlock(discBlock);
        }

        void Controls(float step)
        {
            VehicleMotion state = motion.Value;
            float ease = 1f - Mathf.Exp(-9f * step);
            Vector3 local = Quaternion.Inverse(transform.rotation) * Vector3.up;
            Vector2 wanted = isDriven ? new Vector2(state.steer01 * 0.75f + local.x * 1.1f, state.power01 * 0.75f - local.z * 1.1f) : Vector2.zero;
            stickShown = Vector2.Lerp(stickShown, Vector2.ClampMagnitude(wanted, 1f), ease);
            float lift = simulates && isDriven ? input.lift : Mathf.Clamp(velocity.y / 6f, -1f, 1f);
            leverShown = Mathf.Lerp(leverShown, isDriven ? lift + (isLandedShown ? -0.4f : 0.2f) : -0.5f, ease);
            for (int i = 0; i < sticks.Length; i++) sticks[i].localRotation = Quaternion.Euler(stickShown.y * 9f, 0f, -stickShown.x * 11f);
            for (int i = 0; i < levers.Length; i++) levers[i].localRotation = Quaternion.Euler(-leverShown * 7f, 0f, 0f);
        }

        void Nod(float step)
        {
            if (bobble == null || step <= 0f) return;
            Vector3 change = Vector3.ClampMagnitude((velocity - nodVelocity) / step, 22f);
            nodVelocity = velocity;
            Vector3 felt = Quaternion.Inverse(transform.rotation) * (change + Vector3.up * 9.8f);
            float buzz = rotor * 60f;
            var pull = new Vector2(-felt.z * 78f + Mathf.Sin(Time.time * 61f) * buzz, felt.x * 78f + Mathf.Cos(Time.time * 53f) * buzz);
            float dt01 = Mathf.Min(step, 0.04f);
            nodSpeed += (pull - nod * 210f - nodSpeed * 5.5f) * dt01;
            nod = Vector2.ClampMagnitude(nod + nodSpeed * dt01, 24f);
            bobble.localRotation = Quaternion.Euler(nod.x, 0f, nod.y);
        }

        void Gauges(float step)
        {
            Quaternion level = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            for (int i = 0; i < horizons.Length; i++) horizons[i].rotation = level;
            float ease = 1f - Mathf.Exp(-7f * step);
            Needle(0, Mathf.Clamp01(altitude / 120f), ease);
            Needle(1, Mathf.Clamp01(new Vector2(velocity.x, velocity.z).magnitude / 36f), ease);
            Needle(2, rotor * 0.86f + (rotor > 0.9f ? Mathf.PerlinNoise(Time.time * 3f, 0.5f) * 0.02f : 0f), ease);
            Needle(3, engineOn || lights.Value ? fuel01 : 0f, ease);
        }

        void Needle(int index, float value, float ease)
        {
            needleShown[index] = Mathf.Lerp(needleShown[index], value, ease);
            Quaternion turn = Quaternion.Euler(30f, 0f, 0f) * Quaternion.Euler(0f, 0f, -Mathf.Lerp(-135f, 135f, needleShown[index]));
            for (int i = index; i < needles.Length; i += 4) needles[i].localRotation = turn;
        }

        void Lamps(bool near)
        {
            bool on = isRunnable && (engineOn || lights.Value || rotor > 0.2f);
            for (int i = 0; i < navigation.Length; i++) Glow(navigation[i], on);
            float clock = Time.time + NetworkObjectId * 0.31f;
            float flash = Mathf.Repeat(clock, 1.15f);
            bool red = on && flash < 0.13f;
            float blink = Mathf.Repeat(clock + 0.5f, 1.3f);
            Glow(beacon, red);
            Glow(strobe, on && (blink < 0.05f || blink > 0.14f && blink < 0.19f));
            Glow(lens, isRunnable && lights.Value);
            if (screen != null && screen.enabled != on) screen.enabled = on;
            if (lights.Value) AimLandingLight();
            if (beaconLight == null) return;
            bool lit = red && near && Game.world != null && Game.world.isNight;
            if (beaconLight.enabled != lit) beaconLight.enabled = lit;
        }

        void AimLandingLight()
        {
            if (landingShade == null || landingShade.target == null) return;
            float steep = Mathf.Lerp(24f, 50f, Mathf.InverseLerp(2f, 26f, altitude));
            float reach = Mathf.Clamp((altitude + 0.8f) / Mathf.Sin(steep * Mathf.Deg2Rad), 4f, 60f);
            landingShade.transform.localRotation = Quaternion.Euler(steep, 0f, 0f);
            landingShade.target.range = Mathf.Max(landingShade.target.range, reach * 1.8f);
            landingShade.target.intensity = landingPower * Mathf.Max(1f, reach * reach / 30f) * landingShade.gain;
        }

        void Glow(Renderer lamp, bool on)
        {
            if (lamp == null) return;
            Material wanted = on ? lampGlow : lampLit;
            if (lamp.sharedMaterial != wanted) lamp.sharedMaterial = wanted;
        }

        void Wash(bool near)
        {
            float height = Mathf.Clamp01(1f - altitude / washHeight);
            float strength = near ? height * Mathf.InverseLerp(0.35f, 0.9f, rotor) * (isLandedShown ? 0.45f : 1f) : 0f;
            float gust = overWater ? 0f : strength;
            if (gust > 0f || washing)
            {
                washing = gust > 0f;
                Shader.SetGlobalVector(washId, new Vector4(groundPoint.x, groundPoint.y, groundPoint.z, gust));
            }
            Blow(dust, gust, 34f);
            Blow(spray, overWater ? strength : 0f, 46f);
        }

        void Blow(ParticleSystem system, float strength, float most)
        {
            if (system == null) return;
            ParticleSystem.EmissionModule emission = system.emission;
            if (strength <= 0.02f)
            {
                if (system.isEmitting) system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                return;
            }
            system.transform.SetPositionAndRotation(groundPoint + Vector3.up * 0.12f, Quaternion.identity);
            emission.rateOverTime = strength * most;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.radius = 1.7f + altitude * 0.32f;
            ParticleSystem.MainModule main = system.main;
            main.startSpeed = new ParticleSystem.MinMaxCurve(4f + strength * 3f, 8f + strength * 6f);
            if (system == dust) TintDust(ref main);
            if (!system.isPlaying || !system.isEmitting) system.Play(true);
        }

        void TintDust(ref ParticleSystem.MainModule main)
        {
            TerrainGenerator terrain = Game.terrain;
            Color ground = Palette.ColorOf(Swatch.Concrete);
            float amount = 0.45f;
            if (terrain != null && terrain.isGenerated && groundPoint.y < terrain.GetHeight(groundPoint.x, groundPoint.z) + 0.15f && terrain.TrySwatchAt(groundPoint.x, groundPoint.z, out Swatch swatch))
            {
                ground = Palette.ColorOf(swatch);
                amount = 0.8f;
            }
            Color dusty = Palette.ColorOf(Swatch.StoneDust);
            Color light = Color.Lerp(ground, dusty, 0.35f);
            Color dark = Color.Lerp(ground, dusty, 0.1f) * 0.86f;
            light.a = amount;
            dark.a = amount * 0.8f;
            main.startColor = new ParticleSystem.MinMaxGradient(light, dark);
        }

        void Guide(float step)
        {
            bool mine = drivenHere && simulates && isRunnable;
            bool show = mine && guidesLanding && !isLanded && !isRotorGone && altitude < guideHeight && altitude > 0.12f;
            guideShown = Mathf.MoveTowards(guideShown, show ? 1f : 0f, step * 3.5f);
            if (guide == null) return;
            if (guideShown <= 0f)
            {
                landing = LandingState.None;
                if (guide.enabled) guide.enabled = false;
                return;
            }
            landingTimer -= step;
            if (landingTimer <= 0f)
            {
                landingTimer = 0.12f;
                landing = JudgeLanding();
            }
            Color wanted = landing == LandingState.Clear ? guideClear : landing == LandingState.Slope ? guideSlope : guideBlocked;
            guideTint = Color.Lerp(guideTint, wanted, 1f - Mathf.Exp(-10f * step));
            if (guideBlock == null) guideBlock = new MaterialPropertyBlock();
            Vector3 ahead = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            Vector3 center = groundPoint + ahead * 0.1f;
            float close = 1f + Mathf.Clamp(altitude - 0.2f, 0f, guideHeight) * 0.11f;
            float fade = Mathf.Clamp01((guideHeight - altitude) / 6f) * Mathf.InverseLerp(0.25f, 1.1f, altitude);
            guideBlock.SetColor(colorId, guideTint);
            guideBlock.SetVector(centerId, new Vector4(center.x, center.y, center.z, guideRadius));
            guideBlock.SetVector(headingId, new Vector4(ahead.x, ahead.z, 0f, 0f));
            Vector3 slope = groundNormal.y > 0.6f ? groundNormal : Vector3.up;
            guideBlock.SetVector(normalId, slope);
            guideBlock.SetFloat(closeId, close);
            guideBlock.SetFloat(presenceId, guideShown * fade);
            guide.SetPropertyBlock(guideBlock);
            float span = guideRadius * close * 2f + 3.2f;
            guide.transform.SetPositionAndRotation(center, Quaternion.FromToRotation(Vector3.up, slope));
            guide.transform.localScale = new Vector3(span * 1.15f, 3.6f, span * 1.15f);
            if (!guide.enabled) guide.enabled = true;
        }

        LandingState JudgeLanding()
        {
            if (overWater) return LandingState.Water;
            Vector3 center = groundPoint;
            if (Crowded(center + Vector3.up * 1.2f, 2.6f, Layers.vehicleMask, this)) return LandingState.Blocked;
            Quaternion turn = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            if (Physics.CheckBox(center + Vector3.up * 3.3f, new Vector3(3f, 0.45f, 3f), turn, groundLayers, QueryTriggerInteraction.Ignore)) return LandingState.Blocked;
            float low = center.y;
            float high = center.y;
            for (int i = 0; i < 4; i++)
            {
                Vector3 spot = transform.position + turn * new Vector3((i & 1) == 0 ? -skids.x : skids.x, 0f, (i & 2) == 0 ? skids.y : skids.z);
                float height = SpotHeight(spot, center.y);
                low = Mathf.Min(low, height);
                high = Mathf.Max(high, height);
            }
            bool crowded = high - low > 1.3f;
            for (int i = 0; i < 8 && !crowded; i++)
            {
                Vector3 spot = transform.position + Quaternion.Euler(0f, i * 45f, 0f) * new Vector3(0f, 0f, rotorRadius * 0.9f);
                if (SpotHeight(spot, center.y) > center.y + 2.6f) crowded = true;
            }
            if (crowded) return LandingState.Blocked;
            return high - low > 0.62f ? LandingState.Slope : LandingState.Clear;
        }

        float SpotHeight(Vector3 spot, float fallback)
        {
            Vector3 origin = new Vector3(spot.x, transform.position.y + 1.4f, spot.z);
            return Physics.Raycast(origin, Vector3.down, out RaycastHit hit, altitude + 12f, groundLayers, QueryTriggerInteraction.Ignore) ? hit.point.y : fallback - 3f;
        }
    }
}
