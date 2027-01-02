using UnityEngine;

namespace Ilhado
{
    public partial class VehicleBoat
    {
        const float seenRange = 140f;

        public Transform wheel;
        public Transform lever;
        public Transform motorBody;
        public Transform propeller;
        public Transform rudder;
        public Transform oarLeft;
        public Transform oarRight;
        public Transform boom;
        public Transform jib;
        public Transform sheet;
        public Transform boomEnd;
        public GameObject[] sailOpen = new GameObject[0];
        public GameObject[] sailFurled = new GameObject[0];
        public MeshFilter[] cloths = new MeshFilter[0];
        public Transform compass;
        public Transform radar;
        public Transform dialSpeed;
        public Transform dialFuel;
        public Transform vane;
        public GameObject clamp;
        public ParticleSystem bowFx;
        public ParticleSystem bowTwin;
        public ParticleSystem washFx;
        public float wheelTurns = 1.3f;
        public SfxId wakeUp = SfxId.EngineStart;
        public SfxId hush = SfxId.EngineStop;

        public override SfxId startSound => wakeUp;
        public override SfxId stopSound => hush;
        public override SfxId hornSound => kind == BoatBook.trawler ? SfxId.BoatHornBig : SfxId.BoatHornSmall;

        public BoatWake wake;
        public BoatSkin skin;

        float spinPhase;
        float boomYaw;
        float sheetReach;
        float clothBeat;
        float flapBeat;
        float splashBeat;
        ParticleSystem[] bowParts;
        ParticleSystem[] washParts;
        float oarSplash;
        float shownStroke;
        float shownPower;
        int shownSail = -1;
        Mesh[] clothMeshes;
        Vector3[][] clothRest;
        Vector3[][] clothShape;
        SoundLoop wash;
        SoundLoop sailHum;
        float groanBeat = 3f;

        void PrepareLook()
        {
            clothMeshes = new Mesh[cloths.Length];
            clothRest = new Vector3[cloths.Length][];
            clothShape = new Vector3[cloths.Length][];
        }

        void SwapHelm(bool rowing)
        {
            if (rowing == helmSwapped || oarLeft == null || seats.Length < 2) return;
            helmSwapped = rowing;
            VehicleSeat a = seats[0];
            VehicleSeat b = seats[1];
            (a.anchor, b.anchor) = (b.anchor, a.anchor);
            (a.handLeft, b.handLeft) = (b.handLeft, a.handLeft);
            (a.handRight, b.handRight) = (b.handRight, a.handRight);
            (a.footLeft, b.footLeft) = (b.footLeft, a.footLeft);
            (a.footRight, b.footRight) = (b.footRight, a.footRight);
            (a.door, b.door) = (b.door, a.door);
        }

        bool helmSwapped;

        void ShowMotor()
        {
            if (skin != null && Game.terrain != null) skin.Show(Game.terrain.biome);
            bool row = spec.kind == BoatBook.row;
            if (motorBody != null) motorBody.gameObject.SetActive(!row || motorFitted.Value);
            if (clamp != null) clamp.SetActive(!row || motorFitted.Value);
            bool oars = !row || !motorFitted.Value;
            SwapHelm(row && !motorFitted.Value);
            if (oarLeft != null) oarLeft.gameObject.SetActive(oars);
            if (oarRight != null) oarRight.gameObject.SetActive(oars);
        }

        protected override void Animate(float step)
        {
            if (!simulates) RideAlong();
            VehicleMotion state = motion.Value;
            steerShown = Mathf.Lerp(steerShown, simulates ? steer : state.steer01, 1f - Mathf.Exp(-9f * step));
            shownPower = Mathf.Lerp(shownPower, simulates ? isSail ? sailSet : throttle : state.power01, 1f - Mathf.Exp(-6f * step));
            sailShown = isSail && isRunnable ? Mathf.Clamp01(shownPower) : 0f;
            if (!simulates && isRow) Row(Mathf.Abs(state.power01) > 0.1f ? state.power01 : 0f, step);
            ShowRope();
            if (!CombatLibrary.canRender) return;
            PlayerAgent local = Game.localPlayer;
            bool near = local != null && (local.transform.position - transform.position).sqrMagnitude < seenRange * seenRange;
            if (wake != null) wake.Tick(this, near && !isWreck && isAfloat && !isTipped, step);
            if (!near) return;
            Machinery(step, state);
            if (isSail) Canvas(step);
            Spray(step, state);
            Groan(step);
        }

        void Machinery(float step, VehicleMotion state)
        {
            if (wheel != null) wheel.localRotation = spec.kind == BoatBook.ski ? Quaternion.Euler(0f, steerShown * 28f, 0f) : Quaternion.Euler(0f, 0f, -steerShown * 360f * wheelTurns * 0.5f);
            if (lever != null) lever.localRotation = Quaternion.Euler(shownPower * 32f, 0f, 0f);
            if (motorBody != null) motorBody.localRotation = Quaternion.Euler(0f, -steerShown * 30f, 0f);
            if (rudder != null) rudder.localRotation = Quaternion.Euler(0f, -steerShown * 34f, 0f);
            if (propeller != null && engineOn)
            {
                spinPhase = Mathf.Repeat(spinPhase + (220f + Mathf.Abs(shownPower) * 1500f) * Mathf.Sign(shownPower + 0.01f) * step, 360f);
                propeller.localRotation = Quaternion.Euler(0f, 0f, spinPhase);
            }
            if (compass != null) compass.localRotation = Quaternion.Euler(0f, -transform.eulerAngles.y, 0f);
            if (radar != null && engineOn) radar.localRotation = Quaternion.Euler(0f, Mathf.Repeat(Time.time * 110f, 360f), 0f);
            if (dialSpeed != null) dialSpeed.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(120f, -120f, Mathf.Clamp01(speed / (spec.top * 1.15f))));
            if (dialFuel != null) dialFuel.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(60f, -60f, fuel01));
            if (vane != null)
            {
                Vector3 wind = SeaWind.Now();
                vane.rotation = transform.rotation * Quaternion.Euler(0f, Mathf.Atan2(wind.x, wind.z) * Mathf.Rad2Deg - transform.eulerAngles.y, 0f);
            }
            if (winch != null && netDown.Value) winch.localRotation = Quaternion.Euler(Mathf.Repeat(Time.time * 26f, 360f), 0f, 0f);
            if (netBody != null && netBody.gameObject.activeSelf != netDown.Value) netBody.gameObject.SetActive(netDown.Value);
            if (isRow) Oars();
        }

        void Oars()
        {
            float before = shownStroke;
            shownStroke = stroke;
            bool rowing = Mathf.Abs(shownPower) > 0.05f || Mathf.Abs(steerShown) > 0.2f && isDriven;
            float cycle = stroke * Mathf.PI * 2f;
            float way = shownPower < -0.05f ? -1f : 1f;
            float sweep = rowing || stroke > 0.01f ? -Mathf.Cos(cycle) * 30f * way : 0f;
            float dip = rowing || stroke > 0.01f ? Mathf.Sin(cycle) * 13f : -7f;
            float left = Mathf.Abs(shownPower) > 0.05f ? 1f : -Mathf.Sign(steerShown);
            float right = Mathf.Abs(shownPower) > 0.05f ? 1f : Mathf.Sign(steerShown);
            if (oarLeft != null) oarLeft.localRotation = Quaternion.Euler(0f, sweep * -left, dip);
            if (oarRight != null) oarRight.localRotation = Quaternion.Euler(0f, sweep * right, -dip);
            if (!rowing || before >= 0.1f || stroke < 0.1f) return;
            Sfx.PlayAt(SfxId.OarStroke, transform.position, 0.7f, Random.Range(0.94f, 1.06f), 30f);
            float aside = spec.beam * 0.5f + 1.05f;
            WaterFx.Splash(transform.TransformPoint(new Vector3(-aside, 0f, 0.3f)), 0.16f);
            WaterFx.Splash(transform.TransformPoint(new Vector3(aside, 0f, 0.3f)), 0.16f);
        }

        void Canvas(float step)
        {
            int open = sailShown > 0.06f ? 1 : 0;
            if (open != shownSail)
            {
                if (shownSail >= 0) Sfx.PlayAt(SfxId.SailHoist, transform.position, 0.8f);
                shownSail = open;
                for (int i = 0; i < sailOpen.Length; i++) if (sailOpen[i] != null) sailOpen[i].SetActive(open == 1);
                for (int i = 0; i < sailFurled.Length; i++) if (sailFurled[i] != null) sailFurled[i].SetActive(open == 0);
            }
            Vector3 wind = Quaternion.Inverse(Quaternion.Euler(0f, transform.eulerAngles.y, 0f)) * SeaWind.Now();
            float angle = Vector3.Angle(Vector3.forward, wind);
            float side = wind.x >= 0f ? 1f : -1f;
            bool luffing = angle >= ironsAngle;
            float wanted = luffing ? Mathf.Sin(Time.time * 2.6f) * 7f : -side * Mathf.Lerp(78f, 12f, Mathf.Clamp01(angle / ironsAngle));
            boomYaw = Mathf.Lerp(boomYaw, open == 1 ? wanted : 0f, 1f - Mathf.Exp(-1.8f * step));
            if (boom != null) boom.localRotation = Quaternion.Euler(0f, boomYaw, 0f);
            if (jib != null) jib.localRotation = Quaternion.Euler(0f, boomYaw * 0.35f, 0f);
            if (sheet != null && boomEnd != null)
            {
                Vector3 way = boomEnd.position - sheet.position;
                if (sheetReach <= 0f) sheetReach = Mathf.Max(0.1f, sheet.GetComponent<MeshFilter>().sharedMesh.bounds.size.y);
                sheet.rotation = Quaternion.FromToRotation(Vector3.up, way);
                sheet.localScale = new Vector3(1f, way.magnitude / sheetReach, 1f);
            }
            if (open == 0) return;
            clothBeat += step * (luffing ? 9f : 2.2f);
            flapBeat -= step;
            if (luffing && flapBeat <= 0f)
            {
                flapBeat = Random.Range(0.5f, 1.1f);
                Sfx.PlayAt(SfxId.SailFlap, transform.position + Vector3.up * 3f, 0.6f, Random.Range(0.92f, 1.08f));
            }
            float belly = luffing ? 0.06f : 0.16f * Mathf.Lerp(0.5f, 1f, PolarAt(angle));
            for (int i = 0; i < cloths.Length; i++) Fill(i, side * belly, luffing ? 0.14f : 0.018f);
        }

        void Fill(int index, float belly, float flutter)
        {
            MeshFilter cloth = cloths[index];
            if (cloth == null) return;
            if (clothMeshes[index] == null)
            {
                Mesh source = cloth.sharedMesh;
                if (source == null || !source.isReadable) return;
                clothMeshes[index] = Instantiate(source);
                clothMeshes[index].MarkDynamic();
                clothRest[index] = source.vertices;
                clothShape[index] = source.vertices;
                cloth.sharedMesh = clothMeshes[index];
            }
            Bounds room = clothMeshes[index].bounds;
            Vector3[] rest = clothRest[index];
            Vector3[] shape = clothShape[index];
            Vector3 low = index == 0 ? room.min : room.min;
            float tall = Mathf.Max(0.1f, room.size.y);
            float deep = Mathf.Max(0.1f, room.size.z);
            for (int i = 0; i < rest.Length; i++)
            {
                float v = Mathf.Clamp01((rest[i].y - low.y) / tall);
                float u = Mathf.Clamp01((room.max.z - rest[i].z) / deep);
                float hold = Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI) * Mathf.Sin(Mathf.Clamp01(v * 0.86f + 0.1f) * Mathf.PI);
                float wave = Mathf.Sin(clothBeat - u * 6.5f + v * 2.1f) * u * (1f - v * 0.5f) * flutter;
                shape[i].x = rest[i].x + (hold * belly + wave) * deep * sailShown;
            }
            clothMeshes[index].vertices = shape;
            clothMeshes[index].RecalculateNormals();
        }

        void Spray(float step, VehicleMotion state)
        {
            bool wet = isAfloat && !state.Has(VehicleMotion.flagAir) && !isWreck;
            float pace = Mathf.Clamp01((speed - 2.5f) / 14f);
            Flow(bowFx, bowParts ??= Parts(bowFx), wet && pace > 0.06f, pace * 90f, Mathf.Clamp01(pace - 0.2f) * 26f);
            Flow(washFx, washParts ??= Parts(washFx), wet && engineOn && Mathf.Abs(shownPower) > 0.08f, Mathf.Abs(shownPower) * (18f + pace * 60f), Mathf.Abs(shownPower) * pace * 20f);
            splashBeat -= step;
            if (wet && speed > 1.2f && splashBeat <= 0f)
            {
                splashBeat = Mathf.Lerp(0.5f, 0.12f, pace);
                WaterRings.Add(Bow, 0.3f + pace * 0.7f);
            }
            if (wash == null && speed > 1f) wash = SoundLoop.Attach(transform, SfxId.WakeLoop, 45f);
            if (wash != null) wash.Set(wet && speed > 0.8f, Mathf.Lerp(0.12f, 0.6f, Mathf.Clamp01(speed / 14f)), Mathf.Lerp(0.8f, 1.25f, Mathf.Clamp01(speed / 20f)));
        }

        static ParticleSystem[] Parts(ParticleSystem system) => system != null ? system.GetComponentsInChildren<ParticleSystem>(true) : new ParticleSystem[0];

        static void Flow(ParticleSystem system, ParticleSystem[] parts, bool on, float drops, float mist)
        {
            if (system == null) return;
            for (int i = 0; i < parts.Length; i++)
            {
                ParticleSystem.EmissionModule emission = parts[i].emission;
                emission.rateOverTimeMultiplier = parts[i].name == "Nevoa" ? mist : drops;
            }
            if (system.isEmitting == on) return;
            if (on) system.Play(true);
            else system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        void Groan(float step)
        {
            bool afloat = isAfloat && !isWreck;
            if (isSail)
            {
                if (sailHum == null && sailShown > 0.06f) sailHum = SoundLoop.Attach(transform, SfxId.SailWind, 40f);
                if (sailHum != null) sailHum.Set(afloat && sailShown > 0.06f, Mathf.Lerp(0.25f, 0.8f, Mathf.Clamp01(speed / 9f)), Mathf.Lerp(0.9f, 1.15f, Mathf.Clamp01(speed / 9f)));
            }
            groanBeat -= step;
            if (groanBeat > 0f) return;
            groanBeat = Random.Range(5f, 13f);
            if (!afloat) return;
            bool wooden = isSail || spec.kind == BoatBook.row || spec.kind == BoatBook.trawler;
            if (wooden && Random.value < 0.45f) Sfx.PlayAt(SfxId.HullCreak, transform.position, 0.5f, spec.kind == BoatBook.row ? 1.35f : spec.kind == BoatBook.trawler ? 0.85f : 1f);
            else if (speed < 2f) Sfx.PlayAt(SfxId.HullSlap, transform.position, 0.45f, spec.kind == BoatBook.trawler ? 0.8f : 1.1f);
        }

        void ShowSlam(float pace)
        {
            float power = Mathf.Clamp01((pace - 1.5f) / 7f) * Mathf.Clamp(spec.beam / 2.4f, 0.4f, 1.1f);
            WaterFx.Splash(transform.TransformPoint(new Vector3(spec.beam * 0.5f, 0f, spec.length * 0.28f)), 0.3f + power * 0.6f);
            WaterFx.Splash(transform.TransformPoint(new Vector3(-spec.beam * 0.5f, 0f, spec.length * 0.28f)), 0.3f + power * 0.6f);
            Sfx.PlayAt(power > 0.45f ? SfxId.SplashBig : SfxId.Splash, transform.position, 0.4f + power * 0.5f, Random.Range(0.9f, 1.1f));
            Sfx.PlayAt(SfxId.HullSlap, transform.position, 0.4f + power * 0.5f, spec.kind == BoatBook.trawler ? 0.75f : 1f);
            Rattle(0.05f + power * 0.3f);
        }
    }
}
