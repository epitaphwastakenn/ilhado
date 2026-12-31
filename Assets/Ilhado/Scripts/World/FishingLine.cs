using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [DefaultExecutionOrder(600)]
    public class FishingLine : MonoBehaviour
    {
        const float floatRise = 0.02f;
        const float thinnest = 0.004f;
        const float pixelsWide = 1.45f;
        const float plainReach = 6.5f;
        const float mostScale = 2.6f;

        public LineRenderer thread;
        public Transform bobber;

        [System.NonSerialized] public ulong owner;

        PlayerAgent player;
        MeshFilter filter;
        Mesh straight;
        Mesh curved;
        Vector3[] rest;
        Vector3[] bent;
        Vector3 tip;
        Vector3 pullLocal = Vector3.forward;
        Vector3 flyFrom;
        Vector3 surface;
        FishPhase phase;
        float phaseAge;
        float bend;
        float gap;
        float sink;
        float swerve;
        float ringBeat;
        float splashBeat;
        float clickDebt;
        bool started;
        bool dropped;

        public Vector3 bobberPoint => bobber.position;
        public Vector3 tipPoint => tip;
        public float bendNow => bend;
        public bool isVisible => thread.enabled;

        void OnDestroy() => Release();

        void Release()
        {
            if (filter != null && curved != null && filter.sharedMesh == curved) filter.sharedMesh = straight;
            if (curved != null) Destroy(curved);
            curved = null;
            filter = null;
            if (player != null && player.model != null) player.model.SetRodPull(0f, 0f);
        }

        void LateUpdate()
        {
            FishingSystem system = FishingSystem.instance;
            if (player == null) player = Game.FindPlayer(owner);
            if (system == null || player == null || !system.TryLine(owner, out FishingLineState state))
            {
                thread.enabled = false;
                bobber.gameObject.SetActive(false);
                return;
            }
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            bool mine = player == Game.localPlayer;
            FishFight fight = mine && state.phase == FishPhase.Fight ? FishingRod.fight : null;
            float strain = fight != null ? fight.tension : state.strain / 255f;
            if (!started) gap = state.gap;
            if (!started || state.phase != phase) Enter(state.phase);
            phaseAge += dt;
            gap = Mathf.Lerp(gap, fight != null ? fight.gap : state.gap, 1f - Mathf.Exp(-dt * (fight != null ? 30f : 7f)));
            float wanted = phase == FishPhase.Fight ? 0.3f + 0.7f * strain : phase == FishPhase.Bite ? 0.3f + 0.1f * Mathf.Sin(phaseAge * 26f) : phase == FishPhase.Nibble ? 0.12f : phase == FishPhase.Flying ? 0.5f * Mathf.Clamp01(1f - phaseAge * 3f) : 0.04f;
            bend = Mathf.Lerp(bend, wanted, 1f - Mathf.Exp(-dt * 14f));
            player.model?.SetRodPull(phase == FishPhase.Fight ? 0.35f + 0.65f * strain : phase == FishPhase.Bite ? 0.2f : 0f, phase == FishPhase.Flying ? Mathf.Clamp01(1f - phaseAge / 0.45f) : 0f);
            bool held = FindRod(out bool viewed);
            MoveBobber(state, dt, strain);
            if (held)
            {
                Curve();
                tip = filter.transform.TransformPoint(TipLocal());
                if (viewed) tip = player.weapon.RodPointFromView(tip);
            }
            else tip = player.eyePosition + player.transform.forward * 0.8f;
            if (!started) flyFrom = tip;
            started = true;
            Fit();
            DrawThread(strain);
            if (mine) Clicks(fight, dt);
        }

        void Enter(FishPhase next)
        {
            phase = next;
            phaseAge = 0f;
            if (next == FishPhase.Bite)
            {
                WaterFx.SplashAt(surface, 0.34f);
                Sfx.PlayAt(SfxId.Splash, surface, 0.75f, 1.25f, 40f);
            }
            else if (next == FishPhase.Nibble)
            {
                WaterRings.Add(surface, 0.3f);
                Sfx.PlayAt(SfxId.Splash, surface, 0.16f, 1.7f, 20f);
            }
        }

        bool FindRod(out bool viewed)
        {
            viewed = false;
            MeshFilter now = player.weapon != null ? player.weapon.RodFilter(out viewed) : null;
            ItemDefinition rod = Game.items != null ? Game.items.Get(Game.items.IndexOf(FishBook.rodId)) : null;
            if (now == null || rod == null || now.sharedMesh != rod.mesh && now.sharedMesh != curved) return false;
            if (now == filter && curved != null && now.sharedMesh == curved) return true;
            if (filter != null && filter != now && filter.sharedMesh == curved) filter.sharedMesh = straight;
            filter = now;
            if (curved == null)
            {
                straight = rod.mesh;
                curved = Instantiate(straight);
                curved.name = "Vara curvada";
                curved.MarkDynamic();
                rest = straight.vertices;
                bent = new Vector3[rest.Length];
                Bounds bounds = straight.bounds;
                bounds.Expand(1.4f);
                curved.bounds = bounds;
            }
            filter.sharedMesh = curved;
            return true;
        }

        void Curve()
        {
            Vector3 way = filter.transform.InverseTransformPoint(player.weapon.RodPointToView(filter, bobber.position)) - Vector3.up * FishingRod.tipHeight;
            way.y = 0f;
            if (way.sqrMagnitude > 0.0001f) pullLocal = Vector3.Slerp(pullLocal, way.normalized, 0.25f).normalized;
            for (int i = 0; i < rest.Length; i++) bent[i] = Bent(rest[i]);
            curved.vertices = bent;
        }

        Vector3 Bent(Vector3 point)
        {
            float t = Mathf.Clamp01((point.y - FishingRod.bendFrom) / (FishingRod.tipHeight - FishingRod.bendFrom));
            if (t <= 0f) return point;
            float out01 = t * t * (0.7f + 0.3f * t) * bend;
            return point + pullLocal * (out01 * 0.72f) + Vector3.down * (out01 * bend * t * 0.34f);
        }

        Vector3 TipLocal() => Bent(new Vector3(0f, FishingRod.tipHeight, 0.004f));

        void MoveBobber(in FishingLineState state, float dt, float strain)
        {
            bobber.gameObject.SetActive(true);
            ringBeat -= dt;
            splashBeat -= dt;
            if (phase == FishPhase.Flying)
            {
                float t = Mathf.Clamp01(phaseAge / FishingSystem.flySeconds);
                surface = FishingSystem.OnWater(state.spot);
                Vector3 from = started ? flyFrom : tip;
                bobber.position = FishingSpots.Arc(from, surface, t);
                bobber.rotation = Quaternion.Euler(phaseAge * 700f, 40f, 0f);
                if (t < 1f || dropped) return;
                Drop();
                return;
            }
            if (!dropped) Drop();
            Vector3 point = state.spot;
            float deep = 0f;
            float lean = 0f;
            if (phase == FishPhase.Fight)
            {
                Vector3 feet = player.transform.position;
                point = FishingSystem.Surface(feet, state.spot, gap);
                Vector3 side = Vector3.Cross(Vector3.up, (state.spot - feet).normalized);
                swerve = Mathf.Lerp(swerve, Mathf.Sin(phaseAge * 1.7f) * 1.1f + Mathf.Sin(phaseAge * 3.9f + 1.3f) * 0.5f, 1f - Mathf.Exp(-dt * 4f));
                point += side * (swerve * Mathf.Clamp01((gap - FishFight.landGap) / 4f));
                deep = 0.1f + 0.12f * Mathf.Sin(phaseAge * 9f);
                lean = 48f;
                if (ringBeat <= 0f)
                {
                    ringBeat = 0.16f;
                    WaterRings.Add(point, 0.22f + 0.3f * strain);
                }
                if (splashBeat <= 0f)
                {
                    splashBeat = Mathf.Lerp(0.95f, 0.3f, strain) * Random.Range(0.8f, 1.25f);
                    WaterFx.SplashAt(FishingSystem.OnWater(point), Mathf.Lerp(0.2f, 0.62f, strain));
                    Sfx.PlayAt(SfxId.Splash, point, 0.25f + 0.35f * strain, Random.Range(0.95f, 1.3f), 32f);
                }
            }
            else if (phase == FishPhase.Bite) deep = 0.17f + 0.07f * Mathf.Sin(phaseAge * 30f);
            else if (phase == FishPhase.Nibble) deep = 0.085f * Mathf.Abs(Mathf.Sin(phaseAge * 13f));
            else if (ringBeat <= 0f)
            {
                ringBeat = 2.4f;
                WaterRings.Add(surface, 0.1f);
            }
            sink = Mathf.Lerp(sink, deep, 1f - Mathf.Exp(-dt * 18f));
            surface = FishingSystem.OnWater(point);
            bobber.position = surface + Vector3.up * (floatRise - sink);
            Vector3 pull = tip - surface;
            pull.y = 0f;
            Quaternion tilt = pull.sqrMagnitude > 0.01f ? Quaternion.AngleAxis(lean, Vector3.Cross(Vector3.up, pull.normalized)) : Quaternion.identity;
            bobber.rotation = Quaternion.Slerp(bobber.rotation, tilt * Quaternion.Euler(5f * Mathf.Sin(Time.time * 1.9f), 0f, 5f * Mathf.Sin(Time.time * 1.4f + 1f)), 1f - Mathf.Exp(-dt * 9f));
        }

        void Drop()
        {
            dropped = true;
            WaterFx.SplashAt(surface, 0.18f);
            Sfx.PlayAt(SfxId.Splash, surface, 0.4f, 1.55f, 30f);
        }

        void Fit()
        {
            PlayerAgent local = Game.localPlayer;
            Vector3 eye = local != null ? local.eyePosition : tip;
            float away = Vector3.Distance(eye, bobber.position);
            bobber.localScale = Vector3.one * Mathf.Clamp(away / plainReach, 1f, mostScale);
            float pixel = PixelAt1Meter(local) * pixelsWide;
            thread.startWidth = Mathf.Max(thinnest, Vector3.Distance(eye, tip) * pixel);
            thread.endWidth = Mathf.Max(thinnest, away * pixel);
        }

        static float PixelAt1Meter(PlayerAgent local)
        {
            Camera view = local != null && local.cameraRig != null ? local.cameraRig.worldCamera : null;
            if (view == null) return 0.0016f;
            float scale = UniversalRenderPipeline.asset != null ? UniversalRenderPipeline.asset.renderScale : 1f;
            return 2f * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Max(200f, view.pixelHeight * scale);
        }

        void DrawThread(float strain)
        {
            thread.enabled = true;
            Vector3 end = bobber.position + bobber.up * (0.075f * bobber.localScale.y);
            float far = Vector3.Distance(tip, end);
            float slack = phase == FishPhase.Fight ? Mathf.Lerp(0.05f, 0f, strain * 2f) : phase == FishPhase.Bite ? 0.015f : phase == FishPhase.Flying ? -0.04f : 0.085f;
            int count = thread.positionCount;
            for (int i = 0; i < count; i++)
            {
                float t = i / (count - 1f);
                Vector3 point = Vector3.Lerp(tip, end, t) + Vector3.down * (4f * t * (1f - t) * far * slack);
                if (phase == FishPhase.Fight && strain > 0.75f) point += Vector3.up * (Mathf.Sin(t * 19f + Time.time * 70f) * 0.008f * (strain - 0.75f) * 4f * Mathf.Sin(t * Mathf.PI));
                if (t > 0.5f) point.y = Mathf.Max(point.y, Mathf.Min(end.y, surface.y + 0.02f));
                thread.SetPosition(i, point);
            }
        }

        void Clicks(FishFight fight, float dt)
        {
            if (fight == null) return;
            clickDebt += (fight.reeling * 7f + (fight.running && !FishingRod.pulling ? 20f : 0f)) * dt;
            if (clickDebt < 1f) return;
            clickDebt %= 1f;
            Sfx.Play(SfxId.ReelClick, 0.75f, 0.9f + 0.28f * fight.tension);
        }
    }
}
