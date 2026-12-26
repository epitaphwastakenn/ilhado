using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class DragaoGeodo
    {
        struct Falling
        {
            public Transform transform;
            public Vector3 point;
            public float drop;
            public float bornAt;
            public float strikeAt;
            public float fall;
            public bool loose;
        }

        const float bodyStart = -20f;
        const float bodyEnd = 17f;

        static readonly Color shelterColor = new Color(0.25f, 0.95f, 1f, 1f);
        static readonly int glowId = Shader.PropertyToID("_Glow");
        static readonly int heartId = Shader.PropertyToID("_Heart");
        static readonly int eyesId = Shader.PropertyToID("_Eyes");
        static readonly int beatId = Shader.PropertyToID("_Beat");
        static readonly int beatGainId = Shader.PropertyToID("_BeatGain");
        static readonly int waveAtId = Shader.PropertyToID("_WaveAt");
        static readonly int waveGainId = Shader.PropertyToID("_WaveGain");
        static readonly int furyId = Shader.PropertyToID("_Fury");
        static readonly int turnId = Shader.PropertyToID("_Turn");
        static readonly int fillId = Shader.PropertyToID("_Fill");
        static readonly int sweepId = Shader.PropertyToID("_Sweep");
        static readonly int sweepGainId = Shader.PropertyToID("_SweepGain");
        static readonly int strainId = Shader.PropertyToID("_Strain");
        static readonly int billowLeftId = Shader.PropertyToID("_BillowLeft");
        static readonly int billowRightId = Shader.PropertyToID("_BillowRight");
        static readonly int fromId = Shader.PropertyToID("_From");
        static readonly int toId = Shader.PropertyToID("_To");
        static readonly int strengthId = Shader.PropertyToID("_Strength");

        public Renderer hide;
        public Renderer glass;
        public Renderer[] ribbons = new Renderer[0];
        public ParticleSystem inhale;
        public ParticleSystem[] exhale = new ParticleSystem[0];
        public ParticleSystem[] breathHit = new ParticleSystem[0];
        public ParticleSystem[] gustFlow = new ParticleSystem[0];
        public ParticleSystem[] wingTips = new ParticleSystem[0];
        public ParticleSystem motes;
        public ParticleSystem glassRain;
        public Light heartLamp;
        public Light mouthLamp;
        public Collider[] wingBlocks = new Collider[0];
        public GameObject stalactitePrefab;
        public GameObject roofDust;
        public GameObject heartPrefab;
        public GameObject bloomPrefab;

        readonly List<Falling> fallings = new List<Falling>(32);
        readonly List<Vector3> breathPath = new List<Vector3>(16);
        MaterialPropertyBlock hideBlock;
        MaterialPropertyBlock glassBlock;
        MaterialPropertyBlock ribbonBlock;
        Vector3 breathPoint;
        float breathClock;
        float breathLead;
        float breathPaceShown;
        bool breathing;
        float breathPower;
        bool blowing;
        bool inhaling;
        float gustClock = -1f;
        float gustLead;
        int gustBeats;
        float glowNow = 1f;
        float heartNow = 1f;
        float eyesNow = 1f;
        float fillNow = 0.1f;
        float furyNow;
        float strainNow;
        float sweepAt = 9f;
        float sweepGain;
        float waveAt = -100f;
        float waveGain;
        float blinkAt;
        float lastFlap;
        bool flying01;
        bool tipsOn;
        Transform looseHeart;
        Vector3 heartFrom;
        float heartClock;
        Renderer heartSkin;
        MaterialPropertyBlock heartBlock;
        SoundLoop breathVoice;
        SoundLoop humVoice;
        float seenLife = -1f;
        float flare;
        bool toldGust;
        bool toldSpire;

        void PrepareEffects()
        {
            hideBlock = new MaterialPropertyBlock();
            glassBlock = new MaterialPropertyBlock();
            ribbonBlock = new MaterialPropertyBlock();
            for (int i = 0; i < ribbons.Length; i++)
            {
                ribbons[i].enabled = false;
                ribbons[i].localBounds = new Bounds(Vector3.zero, Vector3.one * 4000f);
            }
            Flow(inhale, false);
            for (int i = 0; i < exhale.Length; i++) Flow(exhale[i], false);
            for (int i = 0; i < breathHit.Length; i++) Flow(breathHit[i], false);
            for (int i = 0; i < wingTips.Length; i++) Flow(wingTips[i], false);
            if (mouthLamp != null) mouthLamp.intensity = 0f;
            BlockWings(false);
            if (!BossFx.canRender) return;
            breathVoice = SoundLoop.Attach(bodyRig.mouth, SfxId.DragonBreath, 140f);
            breathVoice.fadeIn = 0.08f;
            breathVoice.fadeOut = 0.4f;
            humVoice = SoundLoop.Attach(bodyRig.heart, SfxId.CrystalHum, 75f);
            humVoice.fadeIn = 0.6f;
        }

        static void Flow(ParticleSystem system, bool on)
        {
            if (system == null) return;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = on;
            if (on && !system.isPlaying) system.Play(false);
        }

        void BlockWings(bool on)
        {
            for (int i = 0; i < wingBlocks.Length; i++)
            {
                if (wingBlocks[i] != null) wingBlocks[i].enabled = on;
            }
        }

        void LocalFx(int index, Vector3 position, float scale) => LocalFx(index, position, scale, Quaternion.identity);

        void LocalFx(int index, Vector3 position, float scale, Quaternion turn)
        {
            if (fx != null && index < fx.Length) BossFx.Spawn(fx[index], position, turn, scale);
        }

        void Bloom(Vector3 center, float ring, int count, float scale)
        {
            if (bloomPrefab == null || !BossFx.canRender) return;
            float start = Random.Range(0f, 360f);
            for (int i = 0; i < count; i++)
            {
                Vector3 way = Quaternion.Euler(0f, start + 360f * i / count + Random.Range(-14f, 14f), 0f) * Vector3.forward;
                Vector3 point = Ground(center + way * (ring * Random.Range(0.75f, 1.15f)));
                BossFx.Spawn(bloomPrefab, point, Quaternion.FromToRotation(Vector3.up, (Vector3.up + way * 0.5f).normalized) * Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), scale * Random.Range(0.7f, 1.3f));
            }
        }

        void SweepWings(float gain)
        {
            sweepAt = -0.15f;
            sweepGain = gain;
        }

        void OnStep(int foot, Vector3 point)
        {
            if (!isAlive) return;
            float speed = new Vector2(velocity.x, velocity.z).magnitude;
            LocalFx(fxStep, point, 1.1f + 0.08f * speed);
            Bloom(point, 0.9f, 2, 0.3f);
            BossFx.Sound(SfxId.BossSlam, point, 0.2f + 0.03f * speed, Random.Range(1.25f, 1.45f), 80f);
            BossFx.Shake(point, 26f + speed * 2f, 0.1f + 0.012f * speed);
        }

        void OnActStarted(DragonAct act)
        {
            Vector3 middle = transform.position + Vector3.up * bodyLift;
            switch (act)
            {
                case DragonAct.GustWindup:
                    Tell(ref toldGust, "Vendaval! Saia da frente ou se esconda atrás de um cristal.");
                    TundraBossKit.Sound(SfxId.DragonRoar, middle, 0.7f, 0.8f);
                    break;
                case DragonAct.TakeOff:
                    TundraBossKit.Sound(SfxId.DragonWing, middle, 0.6f, 1.25f);
                    break;
                case DragonAct.Climb:
                    bodyRig.RestartFlap(1.45f);
                    SweepWings(2f);
                    break;
                case DragonAct.Land:
                    bodyRig.RestartFlap(1.2f);
                    break;
                case DragonAct.Carry:
                    bodyRig.RestartFlap(1.45f);
                    SweepWings(2.4f);
                    break;
                case DragonAct.Slam:
                    Bloom(transform.position, 5.6f, 9, 0.55f);
                    bodyRig.Jolt(Vector3.down * 7f, Vector3.right * 34f, Vector3.down * 9f);
                    break;
                case DragonAct.Downed:
                    bodyRig.Jolt(Vector3.down * 10f, new Vector3(0f, 0f, 60f), Vector3.down * 16f);
                    if (glassRain != null) glassRain.Play(true);
                    break;
                case DragonAct.Crash:
                    if (glassRain != null) glassRain.Play(true);
                    break;
                case DragonAct.Sing:
                    Tell(ref toldSpire, "Quebre o obelisco para derrubar o dragão!");
                    SweepWings(3f);
                    waveAt = bodyStart;
                    waveGain = 2.6f;
                    break;
                case DragonAct.Cling:
                    bodyRig.Jolt(Vector3.forward * 5f, Vector3.zero, Vector3.zero);
                    break;
                case DragonAct.Tired:
                    tiredSide = -tiredSide;
                    TundraBossKit.Sound(SfxId.EnemyGrowl, middle, 0.8f, 0.45f);
                    break;
            }
        }

        void Tell(ref bool told, string text)
        {
            PlayerAgent player = Game.localPlayer;
            if (told || Game.ui == null || player == null || !player.isAlive || PlanarDistance(player.transform.position, transform.position) > 70f) return;
            told = true;
            Game.ui.Notify(text, captiveColor);
        }

        void BeginBreath(Vector3[] points, float windup, float pace)
        {
            if (points == null || points.Length < 2) return;
            breathPath.Clear();
            breathPath.AddRange(points);
            breathPoint = points[0];
            breathClock = 0f;
            breathLead = windup;
            breathPaceShown = Mathf.Max(0.02f, pace);
            breathing = true;
            blowing = false;
        }

        void BeginGust(Vector3 origin, Vector3 way, float windup)
        {
            gustClock = 0f;
            gustLead = windup;
            gustBeats = 0;
            for (int i = 0; i < gustFlow.Length; i++) gustFlow[i].transform.SetPositionAndRotation(origin + Vector3.up * 2.6f - way * 4f, Quaternion.LookRotation(way));
            MarkShelters(origin, way, windup + gustBeat * 2f);
        }

        void MarkShelters(Vector3 origin, Vector3 way, float seconds)
        {
            BossFx library = BossFx.instance;
            if (!BossFx.canRender || library == null || library.telegraphLine == null) return;
            for (int i = 0; i < crystals.Count; i++)
            {
                GeodeCrystalState crystal = crystals[i];
                if (Vector3.Dot(crystal.position - origin, way) < 1f || !TundraBossKit.InCone(origin, way, gustAngle, gustRange - 3f, crystal.position)) continue;
                Vector3 behind = TundraBossKit.PlanarDirection(origin, crystal.position, way);
                float width = crystal.kind < sproutKind ? 3f : crystal.kind == sproutKind ? 1.7f : 5.4f;
                var data = new BossTelegraphData { shape = BossTelegraphShape.Line, origin = Ground(crystal.position + behind * 1.1f), target = Ground(crystal.position + behind * 5.2f), size = width, seconds = seconds, color = shelterColor };
                GameObject spawned = Pools.Spawn(library.telegraphLine, data.origin, Quaternion.identity);
                if (spawned != null && spawned.TryGetComponent(out BossTelegraph mark)) mark.Show(data);
            }
        }

        void BeginStalactite(Vector3 point, float delay, float drop)
        {
            Vector3 roof = point + Vector3.up * drop;
            GameObject made = BossFx.canRender ? BossFx.Spawn(stalactitePrefab, roof + Vector3.up * 3.6f, Quaternion.Euler(0f, point.x * 57f, 0f), 1f) : null;
            if (made != null) made.transform.localScale = Vector3.one * 0.02f;
            fallings.Add(new Falling { transform = made != null ? made.transform : null, point = point, drop = drop, bornAt = Time.time, strikeAt = Time.time + delay, fall = Mathf.Sqrt(drop / 116f) });
            if (roofDust != null) BossFx.Spawn(roofDust, roof, Quaternion.identity, 1f);
        }

        void TickEffects(DragonAct act, float dt)
        {
            TickBreath(dt);
            TickGust(dt);
            TickFallings();
            TickFlight(act);
            TickHeart(dt);
            if (!BossFx.canRender) return;
            Hum(act);
            Paint(act, dt);
        }

        void Hum(DragonAct act)
        {
            if (humVoice == null) return;
            float charge = act == DragonAct.BreathWindup ? Mathf.Clamp01(actClock / 1.8f) : act == DragonAct.GustWindup ? Mathf.Clamp01(actClock / Mathf.Max(0.5f, gustLead)) : act == DragonAct.Sing ? 0.9f : act == DragonAct.Aim || act == DragonAct.Carry ? 0.5f : 0f;
            humVoice.Set(isAlive && !isIntro, 0.4f + 1.3f * charge * charge, 0.78f + 0.55f * charge);
        }

        void TickBreath(float dt)
        {
            bool alive = isAlive;
            if (breathing)
            {
                breathClock += dt;
                float at = (breathClock - breathLead) / breathPaceShown;
                int tiles = breathPath.Count - 1;
                if (at >= tiles + 0.4f || !alive) breathing = false;
                else
                {
                    int cursor = Mathf.Clamp(Mathf.FloorToInt(at), 0, tiles - 1);
                    breathPoint = Vector3.LerpUnclamped(breathPath[cursor], breathPath[cursor + 1], Mathf.Clamp01(at - cursor));
                }
            }
            bool blow = breathing && breathClock >= breathLead - 0.14f;
            bool draw = breathing && !blow && breathClock > 0.25f;
            if (draw != inhaling)
            {
                inhaling = draw;
                Flow(inhale, draw);
            }
            if (blow != blowing)
            {
                blowing = blow;
                for (int i = 0; i < exhale.Length; i++) Flow(exhale[i], blow);
                for (int i = 0; i < breathHit.Length; i++) Flow(breathHit[i], blow);
                if (breathVoice != null) breathVoice.Set(blow, 1f, 1f);
            }
            breathPower = Mathf.MoveTowards(breathPower, blow ? 1f : 0f, dt * (blow ? 9f : 6f));
            if (breathing && !blow)
            {
                float u = Mathf.Clamp01(breathClock / Mathf.Max(0.1f, breathLead - 0.1f));
                waveAt = Mathf.Lerp(bodyStart, bodyEnd, u * u * (3f - 2f * u));
                waveGain = 0.6f + 2.4f * u;
            }
            else if (blow) waveGain = Mathf.MoveTowards(waveGain, 1.6f, dt * 4f);
            else if (act01Sing) waveAt += dt * 34f;
            else waveGain = Mathf.MoveTowards(waveGain, 0f, dt * 3f);
            bool lit = breathPower > 0.01f && BossFx.canRender;
            Vector3 mouth = MouthPoint();
            for (int i = 0; i < ribbons.Length; i++)
            {
                if (ribbons[i].enabled != lit) ribbons[i].enabled = lit;
                if (!lit) continue;
                ribbonBlock.SetVector(fromId, mouth);
                ribbonBlock.SetVector(toId, breathPoint + Vector3.up * 0.3f);
                ribbonBlock.SetFloat(strengthId, breathPower);
                ribbons[i].SetPropertyBlock(ribbonBlock);
            }
            if (!blow) return;
            Vector3 way = breathPoint - mouth;
            Quaternion turn = way.sqrMagnitude > 0.01f ? Quaternion.LookRotation(way) : transform.rotation;
            for (int i = 0; i < exhale.Length; i++) exhale[i].transform.SetPositionAndRotation(mouth, turn);
            for (int i = 0; i < breathHit.Length; i++) breathHit[i].transform.position = breathPoint + Vector3.up * 0.4f;
        }

        bool act01Sing => shownAct == DragonAct.Sing;

        Vector3 MouthPoint() => bodyRig.mouth != null ? bodyRig.mouth.position : transform.position + forward * 12f + Vector3.up * 8f;

        void TickGust(float dt)
        {
            if (gustClock < 0f) return;
            gustClock += dt;
            if (!isAlive || gustClock > gustLead + gustBeat * 3f + 0.5f)
            {
                gustClock = -1f;
                return;
            }
            if (gustBeats >= 3 || gustClock < gustLead + gustBeats * gustBeat) return;
            gustBeats++;
            SweepWings(2.6f);
            for (int i = 0; i < gustFlow.Length; i++) gustFlow[i].Play(false);
            TundraBossKit.Sound(SfxId.DragonWing, transform.position + Vector3.up * 8f, 1f, 0.85f + 0.05f * gustBeats);
        }

        void TickFallings()
        {
            float now = Time.time;
            for (int i = fallings.Count - 1; i >= 0; i--)
            {
                Falling falling = fallings[i];
                float left = falling.strikeAt - now;
                if (!falling.loose && left < falling.fall)
                {
                    falling.loose = true;
                    if (i % 2 == 0) TundraBossKit.Sound(SfxId.StalactiteFall, falling.point + Vector3.up * falling.drop * 0.4f, 0.7f, Random.Range(0.9f, 1.15f));
                    fallings[i] = falling;
                }
                if (falling.transform != null)
                {
                    float t = Mathf.Clamp01(1f - left / falling.fall);
                    float grown = Mathf.Clamp01((now - falling.bornAt) / 0.7f);
                    float shiver = falling.loose ? 0f : 0.12f * grown;
                    falling.transform.localScale = Vector3.one * Mathf.Max(0.02f, 1f - Mathf.Pow(1f - grown, 3f));
                    falling.transform.position = falling.point + new Vector3(Mathf.Sin(now * 47f + i) * shiver, falling.drop * (1f - t * t) + 3.6f, Mathf.Cos(now * 41f + i) * shiver);
                }
                if (left > 0f) continue;
                if (falling.transform != null) Pools.Despawn(falling.transform.gameObject);
                fallings.RemoveAt(i);
                LocalFx(fxDrop, falling.point + Vector3.up * 0.3f, 1f);
                if (i % 2 == 0) BossFx.Sound(SfxId.RockBreak, falling.point, 0.8f, Random.Range(0.8f, 1f), 90f);
            }
        }

        void TickFlight(DragonAct act)
        {
            bool aloft = isIntro && !introLanded || act >= DragonAct.Fly && act <= DragonAct.Land || act == DragonAct.Crash || act == DragonAct.Snatch || act == DragonAct.Carry;
            bool open = aloft || act == DragonAct.GustWindup || act == DragonAct.Gust || act == DragonAct.Cling || act == DragonAct.Sing;
            if (open != flying01)
            {
                flying01 = open;
                BlockWings(open && isAlive);
            }
            bool tips = aloft && isAlive;
            if (tips != tipsOn)
            {
                tipsOn = tips;
                for (int i = 0; i < wingTips.Length; i++) Flow(wingTips[i], tips);
            }
            float flap = bodyRig.flapPose;
            if (aloft && isAlive && lastFlap < 0.55f && flap >= 0.55f && bodyRig.flapPower >= 0f && act != DragonAct.Dive && act != DragonAct.Snatch && !isIntro) Beat(act);
            lastFlap = flap;
        }

        void Beat(DragonAct act)
        {
            Vector3 middle = transform.position + Vector3.up * bodyLift;
            float strong = act == DragonAct.Fly ? 0.55f : 1f;
            TundraBossKit.Sound(SfxId.DragonWing, middle, 0.75f * strong + 0.15f, Random.Range(0.85f, 1f));
            float floor = GroundHeight(middle);
            if (transform.position.y - floor < 11f) LocalFx(fxGust, new Vector3(middle.x, floor, middle.z), 1.3f * strong + 0.6f);
        }

        void Paint(DragonAct act, float dt)
        {
            float t = actClock;
            float fill = 0.1f;
            float heart = 1f;
            float glow = 0.9f;
            float eyes = 1.15f;
            switch (act)
            {
                case DragonAct.GustWindup:
                    fill = Mathf.Lerp(0.05f, 1.15f, t / Mathf.Max(0.5f, gustLead));
                    heart = 1.7f;
                    break;
                case DragonAct.Gust:
                    fill = 1.2f;
                    heart = 1.6f;
                    break;
                case DragonAct.BreathWindup:
                    heart = 1.2f + 1.6f * Mathf.Clamp01(t / 1.6f);
                    fill = 0.3f;
                    eyes = 1.7f;
                    break;
                case DragonAct.Breath:
                    heart = 2f;
                    fill = 0.4f;
                    eyes = 1.9f;
                    break;
                case DragonAct.TakeOff:
                    fill = Mathf.Lerp(0.1f, 0.75f, t);
                    break;
                case DragonAct.Climb:
                case DragonAct.Fly:
                case DragonAct.Land:
                    fill = 0.85f;
                    break;
                case DragonAct.Aim:
                    fill = 1.2f;
                    eyes = 2.2f;
                    glow = 1.3f;
                    break;
                case DragonAct.Dive:
                    fill = 1.2f;
                    eyes = 2.2f;
                    glow = 1.4f;
                    break;
                case DragonAct.Snatch:
                    fill = 1.2f;
                    eyes = 2.4f;
                    glow = 1.4f;
                    break;
                case DragonAct.Carry:
                    fill = 1f;
                    heart = 2.6f;
                    glow = 1.1f;
                    eyes = 1.8f;
                    break;
                case DragonAct.Tired:
                    heart = 2.4f;
                    glow = 0.62f;
                    eyes = 0.65f;
                    fill = 0f;
                    break;
                case DragonAct.Crash:
                    glow = 0.8f;
                    fill = 0.25f;
                    break;
                case DragonAct.Downed:
                    heart = 2.7f;
                    glow = 0.4f;
                    eyes = 0.35f;
                    fill = 0f;
                    break;
                case DragonAct.Cling:
                    fill = 0.55f;
                    glow = 1.2f;
                    break;
                case DragonAct.Sing:
                    fill = 1.2f;
                    glow = 1.7f;
                    eyes = 2f;
                    break;
                case DragonAct.Roar:
                    fill = 0.8f;
                    glow = 1.4f;
                    heart = 1.6f;
                    break;
            }
            float turn = 0f;
            if (!isAlive)
            {
                float still = Mathf.Clamp01((deathClock - deathTurn) / (deathStill - deathTurn));
                turn = still;
                glow = Mathf.Lerp(1.2f, 0.9f, still) + 4.5f * Mathf.Clamp01((deathClock - deathStill) / (deathBreak - deathStill));
                heart = 3f;
                eyes = 2f * (1f - still);
                fill = 1f - still;
            }
            if (isIntro)
            {
                fill = introProgress < introHang ? introProgress / introHang : 1.2f;
                eyes = 2.4f;
                glow = 1.3f;
            }
            if (isAlive && Time.time > blinkAt)
            {
                eyes = 0.08f;
                if (Time.time > blinkAt + 0.13f) blinkAt = Time.time + Random.Range(2.2f, 5.5f);
            }
            float ease = 1f - Mathf.Exp(-6f * dt);
            glowNow = Mathf.Lerp(glowNow, glow, ease);
            heartNow = Mathf.Lerp(heartNow, heart, ease);
            eyesNow = Mathf.Lerp(eyesNow, eyes, 1f - Mathf.Exp(-22f * dt));
            fillNow = Mathf.Lerp(fillNow, fill, 1f - Mathf.Exp(-(act == DragonAct.GustWindup ? 14f : 4.5f) * dt));
            furyNow = Mathf.MoveTowards(furyNow, inPhaseTwo && isAlive ? 1f : 0f, dt * 0.7f);
            strainNow = Mathf.Lerp(strainNow, strain.Value / 255f, 1f - Mathf.Exp(-3.5f * dt));
            float life = health.Value;
            if (seenLife >= 0f && life < seenLife - 0.01f) flare = Mathf.Min(1.5f, flare + 0.7f);
            seenLife = life;
            flare = Mathf.MoveTowards(flare, 0f, dt * 6f);
            sweepAt += dt * 2.6f;
            sweepGain = Mathf.MoveTowards(sweepGain, 0f, dt * 1.1f);
            float beat = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(beatPhase), 3f);
            hideBlock.SetFloat(glowId, glowNow + flare * 1.5f);
            hideBlock.SetFloat(heartId, heartNow + flare * 1.2f);
            hideBlock.SetFloat(eyesId, eyesNow);
            hideBlock.SetFloat(beatId, beatPhase);
            hideBlock.SetFloat(beatGainId, 0.55f + 0.3f * heartNow);
            hideBlock.SetFloat(waveAtId, waveAt);
            hideBlock.SetFloat(waveGainId, waveGain);
            hideBlock.SetFloat(furyId, furyNow);
            hideBlock.SetFloat(turnId, turn);
            if (hide != null) hide.SetPropertyBlock(hideBlock);
            glassBlock.SetFloat(fillId, fillNow);
            glassBlock.SetFloat(sweepId, sweepAt);
            glassBlock.SetFloat(sweepGainId, sweepGain);
            glassBlock.SetFloat(strainId, strainNow);
            glassBlock.SetFloat(turnId, turn);
            glassBlock.SetFloat(furyId, furyNow);
            glassBlock.SetVector(billowLeftId, bodyRig.WingLift(0));
            glassBlock.SetVector(billowRightId, bodyRig.WingLift(1));
            if (glass != null) glass.SetPropertyBlock(glassBlock);
            if (heartLamp != null) heartLamp.intensity = (1.6f + 2.6f * heartNow * (0.6f + 0.4f * beat)) * (deathBroken ? 0f : 1f);
            if (mouthLamp != null) mouthLamp.intensity = breathPower * 16f + (breathing && !blowing ? 5f * Mathf.Clamp01(breathClock / Mathf.Max(0.1f, breathLead)) : 0f);
        }

        void BreakBody()
        {
            Vector3 middle = transform.position + Vector3.up * bodyLift;
            for (int i = 0; i < DragonRig.boneCount; i += 3)
            {
                Vector3 point = bodyRig.bones[i].position;
                LocalFx(fxSplinter, point, 2f + (i % 4) * 0.35f, Quaternion.Euler(0f, i * 41f, 0f));
            }
            LocalFx(fxDeath, middle, 3.2f);
            LocalFx(fxBurst, middle, 4.5f);
            TundraBossKit.Sound(SfxId.CrystalBreak, middle, 1f, 0.42f);
            TundraBossKit.Sound(SfxId.DragonCrystal, middle, 1f, 0.6f);
            BossFx.Shake(middle, 110f, 1f);
            if (hide != null) hide.enabled = false;
            if (glass != null) glass.enabled = false;
            Flow(motes, false);
            if (heartLamp != null) heartLamp.intensity = 0f;
            if (mouthLamp != null) mouthLamp.intensity = 0f;
            if (heartPrefab == null || !BossFx.canRender) return;
            heartFrom = bodyRig.heart.position;
            heartClock = 0f;
            GameObject made = BossFx.Spawn(heartPrefab, heartFrom, transform.rotation, 1f);
            looseHeart = made != null ? made.transform : null;
            heartSkin = made != null ? made.GetComponentInChildren<MeshRenderer>() : null;
            if (heartBlock == null) heartBlock = new MaterialPropertyBlock();
        }

        void TickHeart(float dt)
        {
            if (looseHeart == null) return;
            heartClock += dt;
            float beat = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(heartClock * 7.5f), 4f);
            float sink = Smooth((heartClock - 2.4f) / 0.9f);
            Vector3 hover = heartFrom + Vector3.up * (0.6f * Smooth(heartClock / 1.2f) + 0.14f * Mathf.Sin(heartClock * 2.2f));
            looseHeart.position = Vector3.Lerp(hover, Ground(transform.position) + Vector3.up * 0.8f, sink * sink);
            PlayerAgent viewer = Game.localPlayer;
            Vector3 facing = viewer != null ? TundraBossKit.PlanarDirection(looseHeart.position, viewer.transform.position, forward) : forward;
            looseHeart.rotation = Quaternion.LookRotation(facing) * Quaternion.Euler(0f, 26f * Mathf.Sin(heartClock * 1.7f), 0f);
            looseHeart.localScale = Vector3.one * (Mathf.Lerp(5.6f, 1.1f, sink) * (1f + 0.14f * beat));
            if (heartSkin != null)
            {
                heartBlock.SetFloat(glowId, 1.3f + 1.5f * beat);
                heartBlock.SetFloat(heartId, 2f + 2.4f * beat);
                heartBlock.SetFloat(beatId, Mathf.PI * 0.5f);
                heartSkin.SetPropertyBlock(heartBlock);
            }
            if (sink < 1f) return;
            LocalFx(fxBurst, looseHeart.position, 0.8f);
            TundraBossKit.Sound(SfxId.DragonCrystal, looseHeart.position, 0.8f, 1.4f);
            Pools.Despawn(looseHeart.gameObject);
            looseHeart = null;
        }

        void ClearEffects()
        {
            if (looseHeart != null) Pools.Despawn(looseHeart.gameObject);
            looseHeart = null;
            for (int i = 0; i < fallings.Count; i++)
            {
                if (fallings[i].transform != null) Pools.Despawn(fallings[i].transform.gameObject);
            }
            fallings.Clear();
        }
    }
}
