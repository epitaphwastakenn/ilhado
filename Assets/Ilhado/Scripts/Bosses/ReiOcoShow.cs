using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum HollowLine : byte
    {
        Arrive,
        Blade,
        Decree,
        Chain,
        Kneel,
        Empty,
        Wear,
        Again,
        End,
        Betrayed
    }

    public partial class ReiOco
    {
        struct Flight
        {
            public bool on;
            public Vector3 from;
            public Vector3 far;
            public Vector3 back;
            public Vector3 mouth;
            public double start;
            public bool turned;
            public bool passed;
            public float scrape;
        }

        struct Leash
        {
            public bool on;
            public Vector3 end;
            public ulong prey;
            public float age;
        }

        static readonly string[] decrees = { "Ninguém chega.", "Vai e volta.", "Que o chão caia.", "Ninguém parte.", "De joelhos.", "Não há ninguém aqui dentro.", "Este aqui me serve.", "Nada termina.", "Então termina.", "Nem ela me obedece." };

        static readonly Vector3 emberHome = new Vector3(0f, 0.2f, -0.1f);
        static readonly Vector3 emberCaptive = new Vector3(0f, -0.35f, 0.62f);

        const float leashLife = 1.25f;
        const float spinRate = 1180f;
        const float bladeMiddle = 2.7f;

        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int leanId = Shader.PropertyToID("_Lean");
        static readonly int warmId = Shader.PropertyToID("_Warm");
        static readonly int jointAId = Shader.PropertyToID("_JointA");
        static readonly int jointBId = Shader.PropertyToID("_JointB");
        static readonly int jointLifeId = Shader.PropertyToID("_JointLife");
        static readonly int fromId = Shader.PropertyToID("_From");
        static readonly int toId = Shader.PropertyToID("_To");
        static readonly int reachId = Shader.PropertyToID("_Reach");
        static readonly int sagId = Shader.PropertyToID("_Sag");
        static readonly int waveId = Shader.PropertyToID("_Wave");
        static readonly int heatId = Shader.PropertyToID("_Heat");
        static readonly int sweepId = Shader.PropertyToID("_Sweep");
        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        int hints;

        public Renderer faceFlame;
        public Renderer emberFlame;
        public Renderer[] candleFlames = new Renderer[0];
        public Renderer[] pieceFlames = new Renderer[0];
        public Renderer[] glowParts = new Renderer[0];
        public Renderer threads;
        public Renderer[] chains = new Renderer[0];
        public Renderer wheel;
        public HollowCape cape;
        public Light aura;
        public ParticleSystem motes;
        public ParticleSystem scrapes;
        public GameObject boardPrefab;
        public GameObject discPrefab;
        public Color royalColor = new Color(1f, 0.78f, 0.36f, 1f);

        readonly Matrix4x4[] jointA = new Matrix4x4[16];
        readonly Matrix4x4[] jointB = new Matrix4x4[16];
        readonly Vector4[] jointLife = new Vector4[16];
        readonly Leash[] leashes = new Leash[3];
        readonly bool[] spoken = new bool[10];
        MaterialPropertyBlock paint;
        Flight flight;
        float swordTurn;
        Vector3 flameLean;
        Vector3 lastHelm;
        float warmth;
        float faceLevel = 1f;
        float glowLevel = -1f;
        float stringLife;
        float snuffed;
        bool scraping;

        bool shows => BossFx.canRender;

        void WakeShow()
        {
            paint = new MaterialPropertyBlock();
            for (int i = 0; i < chains.Length; i++)
            {
                if (chains[i] != null) chains[i].enabled = false;
            }
            if (wheel != null) wheel.enabled = false;
            WakeSkin();
        }

        void ClearShow()
        {
            flight.on = false;
            for (int i = 0; i < leashes.Length; i++) leashes[i].on = false;
        }

        void Emit(int index, Vector3 position, float scale)
        {
            if (fx != null && index < fx.Length) BossFx.Spawn(fx[index], position, Quaternion.identity, scale);
        }

        void Clang(Vector3 position, float pitch, float volume) => BossFx.Sound(SfxId.HollowFall, position, volume, pitch * Random.Range(0.95f, 1.05f), 110f);

        void Footfall(Vector3 point, float strength)
        {
            Vector3 floor = Ground(point);
            Emit(fxStep, floor, 0.8f + 0.7f * strength);
            BossFx.Sound(SfxId.KingStep, floor, 0.45f + 0.5f * strength, Random.Range(0.92f, 1.06f), 110f);
            BossFx.Shake(floor, 34f, 0.05f + 0.12f * strength);
            Jolt(0.12f + 0.2f * strength);
        }

        void OnAct(HollowAct entered)
        {
            if (entered == HollowAct.Throw) BossFx.Sound(SfxId.KingBlade, worldSpot[boneHand + 1], 1f, 0.95f, 150f);
            else if (entered == HollowAct.Slam) BossFx.Sound(SfxId.HollowSwing, worldSpot[boneSword], 1f, 0.6f, 120f);
        }

        void OnMark(string mark)
        {
            Vector3 chest = worldSpot[boneChest] + Vector3.up;
            switch (mark)
            {
                case "solta":
                    Jolt(0.5f);
                    break;
                case "pega":
                    BossFx.Sound(SfxId.HollowShield, worldSpot[boneHand + 1], 1f, 0.75f, 130f);
                    Emit(fxSpark, worldSpot[boneSword], 1.8f);
                    Jolt(0.9f);
                    break;
                case "crava":
                    Emit(fxSlam, Ground(worldSpot[boneSword]), 1.2f);
                    BossFx.Sound(SfxId.BossSlam, worldSpot[boneSword], 0.8f, 0.95f, 150f);
                    BossFx.Sound(SfxId.HollowShield, worldSpot[boneSword], 1f, 0.6f, 120f);
                    BossFx.Shake(transform.position, 45f, 0.35f);
                    Jolt(1f);
                    break;
                case "fura":
                    Emit(fxShatter, chest + transform.forward, 2f);
                    Jolt(2.2f);
                    break;
                case "joelho":
                    Clang(chest, 0.72f, 1f);
                    Emit(fxStep, Ground(transform.position), 2f);
                    BossFx.Shake(transform.position, 40f, 0.32f);
                    Jolt(1.1f);
                    break;
                case "arranca":
                    BossFx.Sound(SfxId.KingBlade, worldSpot[boneSword], 0.9f, 1.2f, 120f);
                    Emit(fxSpark, worldSpot[boneSword], 1.6f);
                    Jolt(0.8f);
                    break;
                case "puxa":
                    BossFx.Sound(SfxId.KingChain, worldSpot[boneHand], 0.8f, 0.9f, 120f);
                    Jolt(0.4f);
                    break;
                case "joga":
                    BossFx.Sound(SfxId.KingChain, worldSpot[boneHand], 1f, 1.1f, 140f);
                    Jolt(0.6f);
                    break;
                case "corta":
                    Jolt(0.8f);
                    break;
                case "bate":
                    Emit(fxSlam, Ground(transform.position + transform.forward * 7f), 2.2f);
                    Jolt(1.5f);
                    break;
                case "ruge":
                    Emit(fxFlare, worldSpot[boneHelm] + Vector3.up, 2.6f);
                    Jolt(1.4f);
                    break;
            }
        }

        void Say(HollowLine line, float chance = 1f)
        {
            if (!IsServer || !IsSpawned || chance < 1f && spoken[(int)line] && Random.value > chance) return;
            spoken[(int)line] = true;
            SayRpc(line);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SayRpc(HollowLine line)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || PlanarDistance(local.transform.position, transform.position) > 80f || (int)line >= decrees.Length) return;
            GameEvents.Proclaim(decrees[(int)line], royalColor);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SwordRpc(Vector3 from, Vector3 far, Vector3 back, Vector3 mouth, double start, Vector3 times)
        {
            flightOut = times.x;
            flightTurn = times.y;
            flightBack = times.z;
            flight = new Flight { on = true, from = from, far = far, back = back, mouth = mouth, start = start };
            swordTurn = 40f;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BoardRpc(Vector3 center, float yaw, double start, byte falls, byte parity, Vector2 beat)
        {
            if (!shows || boardPrefab == null) return;
            GameObject made = Pools.Spawn(boardPrefab, center, Quaternion.identity);
            HollowBoard board = made != null ? made.GetComponent<HollowBoard>() : null;
            if (board != null) board.Begin(this, center, yaw, start, falls, parity, beat);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void KneelRpc(Vector3 center, float seconds)
        {
            PlayerAgent local = Game.localPlayer;
            bool near = local != null && local.isAlive && PlanarDistance(local.transform.position, center) < kneelRadius + 3f;
            if (near && hints < 4)
            {
                hints++;
                GameEvents.Notify("De joelhos! Agache para a lâmina passar por cima.", royalColor);
            }
            BossFx.Sound(SfxId.HollowCall, center + Vector3.up * 5f, 0.9f, 0.62f, 90f);
            if (!shows || discPrefab == null) return;
            GameObject made = Pools.Spawn(discPrefab, center, Quaternion.identity);
            HollowDisc disc = made != null ? made.GetComponent<HollowDisc>() : null;
            if (disc != null) disc.Begin(transform, center, kneelRadius, kneelHeight, seconds);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ChainRpc(byte index, Vector3 end, ulong prey)
        {
            if (index < leashes.Length) leashes[index] = new Leash { on = true, end = end, prey = prey };
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void DeedRpc(byte piece, HollowDeed kind, Vector3 point, Vector3 axis, double from, float lead, ulong prey)
        {
            if (piece >= pieceCount) return;
            ref Piece held = ref pieces[piece];
            held.deed = kind;
            held.point = point;
            held.axis = axis.sqrMagnitude > 0.001f ? axis.normalized : Vector3.forward;
            held.from = from;
            held.lead = lead;
            held.prey = prey;
            held.cried = false;
            held.startPosition = held.position;
            held.startRotation = held.rotation;
            PlayerAgent local = Game.localPlayer;
            if (kind == HollowDeed.Hunt && local != null && local.OwnerClientId == prey) GameEvents.Notify("O peitoral quer vestir você. Não fique embaixo dele!", royalColor);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void WornRpc(FixedString64Bytes name)
        {
            PlayerAgent local = Game.localPlayer;
            bool inside = local != null && local.OwnerClientId == captive.Value;
            if (local == null || PlanarDistance(local.transform.position, transform.position) > 90f) return;
            if (!inside) GameEvents.Notify("O Rei vestiu " + name + "! Batam nele para soltar.", royalColor);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void GloatRpc(FixedString64Bytes name)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || PlanarDistance(local.transform.position, transform.position) > 90f) return;
            GameEvents.Notify((name.Length > 0 ? name + " acertou a mão do Rei: " : "Na mão! ") + "a espada voltou contra ele!", royalColor);
        }

        void FlySword(float dt)
        {
            bool flying = false;
            if (flight.on)
            {
                float time = (float)(NetTime() - flight.start);
                float total = flightOut + flightTurn + flightBack;
                if (isDead || time > total + 0.03f || shownState != (int)HollowAct.Throw && time > 0.4f) flight.on = false;
                else if (time >= 0f)
                {
                    flying = true;
                    GlideSword(time, total, dt);
                }
            }
            if (wheel != null && wheel.enabled != (flying && shows)) wheel.enabled = flying && shows;
            Scrape(flying, dt);
        }

        void GlideSword(float time, float total, float dt)
        {
            Vector3 here = Course(flight.from, flight.far, flight.back, flight.mouth, time);
            Vector3 next = Course(flight.from, flight.far, flight.back, flight.mouth, Mathf.Min(total, time + 0.03f));
            Vector3 before = Course(flight.from, flight.far, flight.back, flight.mouth, Mathf.Max(0f, time - 0.03f));
            Vector3 way = next - before;
            way.y = 0f;
            way = way.sqrMagnitude > 0.0001f ? way.normalized : transform.forward;
            float height = 5.2f;
            float join = Mathf.Clamp01(time / 0.16f);
            float leave = Mathf.Clamp01((total - time) / 0.14f);
            Vector3 middle = Ground(here) + Vector3.up * height;
            Vector3 hand = worldSpot[boneHand + 1] + worldTurn[boneHand + 1] * new Vector3(0f, -0.72f, 0.3f);
            middle = Vector3.Lerp(hand, middle, Mathf.SmoothStep(0f, 1f, join) * Mathf.SmoothStep(0f, 1f, leave));
            swordTurn += spinRate * dt;
            Vector3 axis = Vector3.Cross(Vector3.up, way);
            Vector3 tip = Quaternion.AngleAxis(swordTurn, axis) * way;
            Quaternion facing = Quaternion.LookRotation(axis, tip) * Quaternion.identity;
            worldTurn[boneSword] = facing;
            worldSpot[boneSword] = middle - tip * bladeMiddle;
            if (wheel != null)
            {
                Transform disc = wheel.transform;
                disc.SetPositionAndRotation(middle, Quaternion.LookRotation(axis, way) * Quaternion.Euler(90f, 0f, 0f));
                float size = 5.75f * Mathf.Min(join, leave);
                disc.localScale = new Vector3(-size, size, size);
                wheel.GetPropertyBlock(paint);
                paint.SetFloat(sweepId, Mathf.Repeat(-swordTurn - 180f, 360f));
                wheel.SetPropertyBlock(paint);
            }
            if (!flight.turned && time > flightOut)
            {
                flight.turned = true;
                BossFx.Sound(SfxId.KingBlade, middle, 1f, 1.15f, 150f);
            }
            PlayerAgent local = Game.localPlayer;
            if (local != null && !flight.passed && time > 0.1f && PlanarDistance(local.transform.position, here) < 7f)
            {
                flight.passed = true;
                BossFx.Sound(SfxId.Whoosh, middle, 1f, 0.45f, 60f);
                BossFx.Shake(here, 16f, 0.35f);
            }
            if (flight.passed && time > flightOut && time < flightOut + 0.1f) flight.passed = false;
            flight.scrape -= dt;
            if (flight.scrape > 0f) return;
            flight.scrape = 0.06f;
            Emit(fxSpark, Ground(here) + Vector3.up * 0.2f, 0.9f);
        }

        void Scrape(bool flying, float dt)
        {
            if (scrapes == null) return;
            Vector3 tip = worldSpot[boneSword] + worldTurn[boneSword] * new Vector3(0f, 8.3f, 0f);
            bool dragging = shows && !flying && !isDead && shownState == animMove && velocity.sqrMagnitude > 1f && tip.y < Ground(tip).y + 0.7f;
            if (dragging) scrapes.transform.position = new Vector3(tip.x, Ground(tip).y + 0.1f, tip.z);
            if (dragging == scraping) return;
            scraping = dragging;
            ParticleSystem.EmissionModule emission = scrapes.emission;
            emission.enabled = dragging;
            if (dragging && !scrapes.isPlaying) scrapes.Play(true);
        }

        void TickShow(float dt, bool dead)
        {
            if (!shows || paint == null) return;
            TickSkin(dt);
            TickFlames(dt, dead);
            TickThreads(dt, dead);
            TickLeashes(dt, dead);
            DriveCape(dead);
        }

        void DriveCape(bool dead)
        {
            if (cape == null) return;
            bool whole = !dead && !isIntro && !apart;
            Vector3 hips = worldSpot[boneHips];
            cape.Shield(0, worldSpot[boneChest] + worldTurn[boneChest] * new Vector3(0f, 1.7f, 0f), hips, 1.52f, 1.5f);
            cape.Shield(1, hips, hips + worldTurn[boneHips] * new Vector3(0f, -2.2f, 0f), 1.5f, 2.02f);
            for (int i = 0; i < 2; i++)
            {
                cape.Shield(2 + i, worldSpot[boneThigh + i], worldSpot[boneShin + i], whole ? 0.9f : 0f, 0.95f);
                cape.Shield(4 + i, worldSpot[boneShin + i], worldSpot[boneFoot + i], whole ? 0.95f : 0f, 0.8f);
            }
            cape.Drive(worldSpot[boneChest], worldTurn[boneChest], this, dead ? Mathf.Clamp01((deathClock - (deathDuration - 1.3f)) / 1.2f) : 0f);
        }

        void TickFlames(float dt, bool dead)
        {
            Vector3 helm = worldSpot[boneHelm];
            Vector3 speed = dt > 0f ? (helm - lastHelm) / dt : Vector3.zero;
            lastHelm = helm;
            if (speed.sqrMagnitude > 1600f) speed = Vector3.zero;
            Vector3 lean = Vector3.ClampMagnitude(-speed * 0.055f, 0.75f);
            flameLean = Vector3.Lerp(flameLean, lean, 1f - Mathf.Exp(-9f * dt));
            bool full = shownState == (int)HollowAct.Full && !dead;
            warmth = Mathf.MoveTowards(warmth, full ? 1f : 0f, dt * 1.8f);
            float level = lightFlame;
            float ember = lightEmber;
            if (isIntro) level = ember = Mathf.Clamp01((introProgress * introDuration - introCrownAt) * 2.4f) * (1f + 1.6f * Mathf.Clamp01(1.6f - (introProgress * introDuration - introCrownAt)));
            else if (!dead && courtStart.Value >= 0d)
            {
                float time = (float)(NetTime() - courtStart.Value);
                float lit = Mathf.Clamp01((time - riseFrom) * 1.6f);
                if (shownState == (int)HollowAct.Court) level = ember = lit * 1.35f;
                if (shownState == (int)HollowAct.Full) level = 1.7f;
            }
            else if (!dead && inPhaseTwo) level *= 1.18f;
            if (dead) level = Mathf.Min(level, Mathf.Clamp01((deathCrownAt - 0.4f - deathClock) * 0.6f)) + 0f;
            faceLevel = Mathf.Lerp(faceLevel, level, 1f - Mathf.Exp(-14f * dt));
            Light(faceFlame, faceLevel, flameLean, warmth);
            float heart = dead ? Mathf.Clamp01(1f - deathClock * 0.6f) * 0.6f : full ? 1.9f : ember;
            Light(emberFlame, heart, flameLean * 0.4f, warmth);
            if (emberFlame != null) emberFlame.transform.localPosition = Vector3.Lerp(emberHome, emberCaptive, warmth);
            float candles = dead ? Mathf.Clamp01((deathCrownAt + 0.35f - deathClock) * 2f) : isIntro ? Mathf.Clamp01((introProgress * introDuration - 3.4f) * 1.5f) : Mathf.Clamp(0.75f + 0.35f * faceLevel, 0f, 1.5f);
            for (int i = 0; i < candleFlames.Length; i++) Light(candleFlames[i], candles, flameLean * 1.3f, warmth);
            for (int i = 0; i < pieceFlames.Length; i++)
            {
                int p = i + 1;
                float glow = pieces[p].glow;
                float health = glow > 0f ? PieceHealth(p) : 0f;
                Light(pieceFlames[i], glow * (health > 0f ? 0.45f + 0.95f * health : 0f), Vector3.ClampMagnitude(-pieces[p].drift * 0.07f, 1.1f), 0f);
            }
            if (dead && deathClock > deathAt[pieceCrown] && faceFlame != null) faceFlame.transform.position = worldSpot[boneCrown] - Vector3.up * 1.35f;
            if (aura != null)
            {
                aura.intensity = Mathf.Max(0f, faceLevel) * (6f + Mathf.Sin(clock * 11f) * 0.5f + Mathf.Sin(clock * 23f) * 0.3f);
                aura.color = Color.Lerp(new Color(0.66f, 0.87f, 1f, 1f), new Color(1f, 0.74f, 0.42f, 1f), warmth);
                aura.enabled = faceLevel > 0.03f;
            }
            float shine = dead ? Mathf.Lerp(1.1f, 0f, Mathf.Clamp01(deathClock / 3f)) : 0.72f + 0.38f * faceLevel;
            if (Mathf.Abs(shine - glowLevel) < 0.04f) return;
            glowLevel = shine;
            for (int i = 0; i < glowParts.Length; i++)
            {
                if (glowParts[i] == null) continue;
                glowParts[i].GetPropertyBlock(paint);
                paint.SetColor(emissionId, new Color(shine, shine, shine, 1f));
                glowParts[i].SetPropertyBlock(paint);
            }
        }

        void Light(Renderer flame, float power, Vector3 lean, float warm)
        {
            if (flame == null) return;
            bool on = power > 0.02f;
            if (flame.enabled != on) flame.enabled = on;
            if (!on) return;
            flame.GetPropertyBlock(paint);
            paint.SetFloat(powerId, power);
            paint.SetVector(leanId, lean);
            paint.SetFloat(warmId, warm);
            flame.SetPropertyBlock(paint);
        }

        void Join(int index, int a, int b, float life, float loose)
        {
            jointA[index] = Matrix4x4.TRS(worldSpot[a], worldTurn[a], Vector3.one);
            jointB[index] = Matrix4x4.TRS(worldSpot[b], worldTurn[b], Vector3.one);
            jointLife[index] = new Vector4(life, loose, 0f, 0f);
        }

        void TickThreads(float dt, bool dead)
        {
            if (threads == null) return;
            bool scattered = !dead && courtStart.Value >= 0d && courtBlend > 0f;
            float body = dead || isIntro ? 0f : 1f;
            if (isIntro) body = Mathf.Clamp01((introProgress * introDuration - introCrownAt) * 1.5f);
            if (dead) body = Mathf.Clamp01(1f - deathClock * 0.6f);
            float loose = lightLoose * 0.6f;
            Join(0, boneChest, boneHips, body * Bond(pieceChest), loose);
            for (int i = 0; i < 2; i++)
            {
                Join(1 + i, boneUpper + i, boneLower + i, body * Bond(pieceArmLeft + i), loose);
                Join(3 + i, boneChest, boneUpper + i, body * Bond(pieceArmLeft + i) * (scattered ? Docked(pieceArmLeft + i) : 1f), loose);
                Join(5 + i, boneThigh + i, boneShin + i, body * Bond(pieceBootLeft + i), loose);
            }
            Join(7, boneHelm, boneCrown, body, loose);
            float time = scattered ? (float)(NetTime() - courtStart.Value) : 0f;
            for (int p = 1; p < pieceCount; p++)
            {
                int bone = p == pieceArmLeft || p == pieceArmRight ? boneUpper + p - pieceArmLeft : p == pieceBootLeft || p == pieceBootRight ? boneThigh + p - pieceBootLeft : rootOf[p];
                bool tied = scattered && !pieces[p].broken && !pieces[p].docked && time > riseFrom + riseStep * p;
                float life = tied ? Mathf.Clamp01((time - riseFrom - riseStep * p) * 1.4f) * 0.8f : 0f;
                Join(7 + p, boneHelm, bone, life, 1.3f);
            }
            threads.GetPropertyBlock(paint);
            paint.SetMatrixArray(jointAId, jointA);
            paint.SetMatrixArray(jointBId, jointB);
            paint.SetVectorArray(jointLifeId, jointLife);
            threads.SetPropertyBlock(paint);
            threads.bounds = new Bounds(transform.position + Vector3.up * 6f, new Vector3(46f, 34f, 46f));
        }

        float Bond(int p) => courtStart.Value < 0d ? 1f : pieces[p].broken ? 0f : 1f;

        float Docked(int p) => pieces[p].docked ? 1f : 0f;

        void TickLeashes(float dt, bool dead)
        {
            Vector3 hand = worldSpot[boneHand] + worldTurn[boneHand] * new Vector3(0f, -0.5f, 0f);
            bool winding = shownState == (int)HollowAct.ChainWindup && !dead;
            for (int i = 0; i < chains.Length; i++)
            {
                Renderer chain = chains[i];
                if (chain == null) continue;
                ref Leash leash = ref leashes[i];
                float reach = 1f;
                float sag = 0f;
                float wave = 0f;
                float heat = 1f;
                Vector3 end;
                if (leash.on && !dead)
                {
                    leash.age += dt;
                    float pull = Mathf.Clamp01((leash.age - 0.62f) / 0.55f);
                    PlayerAgent prey = leash.prey != DamageInfo.noClient ? Game.FindPlayer(leash.prey) : null;
                    end = prey != null ? prey.transform.position + Vector3.up * 1f : leash.end;
                    reach = Mathf.Clamp01(leash.age / 0.13f);
                    if (prey == null) reach *= 1f - pull;
                    wave = Mathf.Clamp01(1f - leash.age / 0.5f) * 0.7f;
                    heat = 1.2f;
                    if (leash.age > leashLife || prey != null && leash.age > 0.9f && PlanarDistance(end, hand) < 6f) leash.on = false;
                }
                else if (winding && i == 0)
                {
                    float spin = actClock * 860f;
                    end = hand + Quaternion.Euler(0f, spin, 14f) * Vector3.forward * Mathf.Lerp(2f, 5.4f, Mathf.Clamp01(actClock / 0.7f));
                    sag = -0.5f;
                    heat = Mathf.Clamp01(actClock);
                }
                else
                {
                    if (chain.enabled) chain.enabled = false;
                    continue;
                }
                if (!chain.enabled) chain.enabled = true;
                chain.GetPropertyBlock(paint);
                paint.SetVector(fromId, hand);
                paint.SetVector(toId, end);
                paint.SetFloat(reachId, reach);
                paint.SetFloat(sagId, sag);
                paint.SetFloat(waveId, wave);
                paint.SetFloat(heatId, heat);
                chain.SetPropertyBlock(paint);
                chain.bounds = new Bounds((hand + end) * 0.5f, new Vector3(Mathf.Abs(hand.x - end.x) + 4f, Mathf.Abs(hand.y - end.y) + 4f, Mathf.Abs(hand.z - end.z) + 4f));
            }
        }
    }
}
