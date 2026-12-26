using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace Ilhado
{
    public partial class MedusaLume : BossBase
    {
        public const int fxToll = 0;
        public const int fxPulse = 1;
        public const int fxBolt = 2;
        public const int fxPop = 3;
        public const int fxShed = 4;
        public const int fxFury = 5;
        public const int fxBreak = 6;
        public const int fxDeath = 7;
        public const int fxCount = 8;

        public const byte stateReach = 2;
        public const byte stateDance = 3;
        public const byte stateInhale = 4;
        public const byte stateRelease = 5;
        public const byte stateStrike = 6;
        public const byte stateBrood = 7;
        public const byte stateToll = 8;
        public const byte stateShuffle = 9;
        public const byte stateChoir = 10;
        public const byte stateBlast = 11;
        public const byte stateTired = 12;
        public const byte stateFury = 13;
        public const byte stateStunned = 14;

        const string moveDance = "ciranda";
        const string moveTide = "mare";
        const string moveBrood = "ninhada";
        const string moveChoir = "tres_sinos";

        const float calmBeat = 2.15f;
        const float furyBeat = 1.6f;
        const float tideRadius = 34f;
        const float tideHang = 1.95f;
        const float tideLift = 16.1f;
        const float tideFloor = 0.7f;
        const float tideSky = 1.2f;
        const float tideRoof = 12f;
        const float shadeRadius = 6.4f;
        const float tollSeconds = 1.5f;
        const float shuffleSeconds = 3.6f;
        const float choirSeconds = 6.8f;
        const float breakShare = 0.085f;
        const float mirrorShare = 0.028f;
        const int broodLimit = 10;
        const float linkReach = 11.5f;
        const float linkWarn = 1.15f;
        const float linkThick = 0.8f;
        const float backlash = 0.011f;

        public MedusaSkin skin;
        public GameObject mirrorPrefab;
        public GameObject floorPrefab;
        public GameObject sheetPrefab;
        public GameObject armsPrefab;
        public GameObject arcPrefab;
        public GameObject spawnlingPrefab;
        public Color lumeColor = new Color(0.42f, 0.86f, 1f, 1f);
        public Color veilColor = new Color(0.62f, 0.46f, 1f, 1f);
        public Color warnColor = new Color(1f, 0.38f, 0.74f, 1f);
        public float preferredRange = 13f;

        public NetworkVariable<MedusaDance> dance = new NetworkVariable<MedusaDance>();
        public NetworkVariable<MedusaTide> tide = new NetworkVariable<MedusaTide>();
        public NetworkVariable<MedusaChoir> choir = new NetworkVariable<MedusaChoir>();
        public NetworkVariable<double> furyAt = new NetworkVariable<double>(-1d);

        [System.NonSerialized] public string wantedMove;
        [System.NonSerialized] public int wantedTide = -1;

        readonly MedusaCarousel carousel = new MedusaCarousel();
        readonly List<PlayerAgent> marks = new List<PlayerAgent>(8);
        readonly List<ulong> wrong = new List<ulong>(8);
        readonly List<MedusaSpawnling> brood = new List<MedusaSpawnling>(broodLimit);
        readonly List<MedusaSpawnling> linkTails = new List<MedusaSpawnling>(broodLimit);
        readonly List<MedusaSpawnling> linkHeads = new List<MedusaSpawnling>(broodLimit);
        readonly float[] mirrorHealth = new float[2];
        NetworkTransform mover;
        Coroutine broodRoutine;
        bool enraged;
        bool primed;
        bool rested;
        bool singing;
        bool choirBroken;
        bool airNext;
        float choirHurt;
        float danceReady;
        float tideReady;
        float broodReady;
        float choirReady;
        float orbit = 1f;
        byte tideSerial;
        byte choirSerial;

        public MedusaCarousel wheel => carousel;
        protected override bool pushesPlayers => false;
        protected override bool floats => true;
        protected override bool breaksGround => false;
        public override bool unmarked => animState.Value >= stateToll && animState.Value <= stateChoir;

        protected override RavagePose ravagePose => new RavagePose(stateInhale, stateRelease, fxPulse, 2.2f, SfxId.MedusaPulse);

        protected override void OnBossSpawned()
        {
            if (IsServer) SnapToSurface();
            BeginView();
        }

        public override void OnNetworkDespawn()
        {
            EndView();
            if (IsServer) ScatterBrood();
            base.OnNetworkDespawn();
        }

        public override void OnDestroy()
        {
            EndView();
            base.OnDestroy();
        }

        protected override void OnBrainFault()
        {
            base.OnBrainFault();
            burrowed = false;
            singing = false;
            dance.Value = default;
            tide.Value = default;
            choir.Value = default;
        }

        protected override void OnDied(string killerName)
        {
            singing = false;
            dance.Value = default;
            tide.Value = default;
            choir.Value = default;
            ScatterBrood();
        }

        double NetTime()
        {
            NetworkManager manager = NetworkManager;
            return manager != null && manager.IsListening ? manager.ServerTime.Time : Time.timeAsDouble;
        }

        float Phase(double now)
        {
            double born = spawnedAt.Value;
            double fury = furyAt.Value;
            if (fury <= 0d || now < fury) return (float)((now - born) / calmBeat % 1000d);
            return (float)(((fury - born) / calmBeat + (now - fury) / furyBeat) % 1000d);
        }

        float Hit(float factor) => baseDamage * factor;

        void Swim(Vector3 goal, float pace, float dt) => MoveTowards(goal, pace * MedusaShape.Thrust(Phase(NetTime())), dt);

        protected override IEnumerator ServerBrain()
        {
            if (invulnerable.Value) invulnerable.Value = false;
            if (burrowed) burrowed = false;
            if (!primed)
            {
                primed = true;
                broodReady = Time.time + 8f;
            }
            if (!enraged && inPhaseTwo)
            {
                enraged = true;
                yield return Enrage();
                yield break;
            }
            PlayerAgent prey = target;
            if (prey == null) yield break;
            yield return Decide(prey);
        }

        IEnumerator Decide(PlayerAgent prey)
        {
            float now = Time.time;
            if (!string.IsNullOrEmpty(wantedMove)) return Wanted(prey);
            if (!rested)
            {
                rested = true;
                return Drift(prey, enraged ? 1.5f : 2.2f);
            }
            if (enraged && now >= choirReady && CanRepeat(moveChoir)) return Choir();
            float danceWeight = now >= danceReady ? Fresh(moveDance, 3f) : 0f;
            float tideWeight = now >= tideReady ? Fresh(moveTide, 3f) : 0f;
            float broodWeight = now >= broodReady && brood.Count < 4 ? Fresh(moveBrood, 2.4f) : 0f;
            float roll = Random.value * (danceWeight + tideWeight + broodWeight);
            if (danceWeight + tideWeight + broodWeight <= 0f) return Drift(prey, 1.2f);
            if ((roll -= danceWeight) < 0f) return Dance(prey);
            if ((roll -= tideWeight) < 0f) return Tide(prey);
            return Shed();
        }

        IEnumerator Wanted(PlayerAgent prey)
        {
            string move = wantedMove;
            wantedMove = null;
            if (move == moveDance) return Dance(prey);
            if (move == moveTide) return Tide(prey);
            if (move == moveBrood) return Shed();
            return move == moveChoir ? Choir() : Drift(prey, 3f);
        }

        IEnumerator Enrage()
        {
            SetAnimState(stateFury);
            furyAt.Value = NetTime() + 0.6d;
            Roar();
            PlayFx(fxFury, center, 1f);
            PlaySound(SfxId.CastleBell, center, 1f, 0.6f);
            ShakePlayers(transform.position, 80f, 0.65f);
            yield return Wait(2.3f);
            SetAnimState(animIdle);
            choirReady = 0f;
        }

        IEnumerator Drift(PlayerAgent prey, float seconds)
        {
            SetAnimState(animMove);
            if (Random.value < 0.3f) orbit = -orbit;
            float timer = 0f;
            while (timer < seconds && isAlive && prey != null && prey.isAlive)
            {
                float dt = Time.deltaTime;
                timer += dt;
                Vector3 hub = prey.transform.position;
                Vector3 away = DesertBossKit.PlanarDirection(hub, transform.position, -forward);
                Swim(hub + DesertBossKit.Rotate(away, 34f * orbit) * preferredRange, 1f, dt);
                yield return null;
            }
            SetAnimState(animIdle);
        }

        protected override IEnumerator MarchStep(Vector3 waypoint, float pace)
        {
            float timer = 0f;
            while (timer < 0.4f && isAlive && target == null)
            {
                Swim(waypoint, pace * 1.15f, Time.deltaTime);
                OnIdle(true);
                timer += Time.deltaTime;
                yield return null;
            }
        }

        IEnumerator Approach(PlayerAgent prey, float range, float seconds)
        {
            SetAnimState(animMove);
            float timer = 0f;
            while (timer < seconds && isAlive && prey != null && prey.isAlive && PlanarDistance(prey.transform.position, transform.position) > range)
            {
                timer += Time.deltaTime;
                Swim(prey.transform.position, 1.35f, Time.deltaTime);
                yield return null;
            }
            SetAnimState(animIdle);
        }

        IEnumerator Rest(float calm, float furious)
        {
            SetAnimState(stateTired);
            yield return Recover(calm, furious);
            SetAnimState(animIdle);
            rested = false;
        }

        IEnumerator Dance(PlayerAgent prey)
        {
            yield return Approach(prey, 14f, 3f);
            if (!isAlive) yield break;
            BeginMove(moveDance);
            float windup = Mathf.Max(enraged ? 1.9f : 2.1f, CircleEscape(MedusaCarousel.hub));
            float seconds = enraged ? 9.4f : 7.4f;
            Vector3 middle = Ground(transform.position);
            var plan = new MedusaDance { start = NetTime() + windup, center = middle, turn = Random.Range(0f, 360f), way = Random.value < 0.5f ? -1f : 1f, seconds = seconds, flip = enraged ? seconds * 0.5f : 0f, arms = (byte)(enraged ? 5 : 4), seed = (byte)Random.Range(1, 250) };
            dance.Value = plan;
            carousel.Load(plan);
            SetAnimState(stateReach);
            TelegraphCircle(middle, MedusaCarousel.hub, windup, warnColor);
            PlaySound(SfxId.MedusaPulse, center, 1f, 0.8f);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAnimState(stateDance);
            PlaySound(SfxId.MedusaBolt, middle, 1f, 0.6f);
            ShakePlayers(middle, 45f, 0.35f);
            while (isAlive && NetTime() < plan.start + plan.seconds)
            {
                Sweep(plan);
                yield return null;
            }
            dance.Value = default;
            if (!isAlive) yield break;
            yield return Rest(2.9f, 2.2f);
            danceReady = Time.time + (enraged ? 7f : 10f);
        }

        void Sweep(MedusaDance plan)
        {
            float elapsed = (float)(NetTime() - plan.start);
            if (elapsed < 0.2f || elapsed > plan.seconds - 0.1f) return;
            CollectTargets(marks);
            for (int i = 0; i < marks.Count; i++)
            {
                PlayerAgent player = marks[i];
                Vector3 feet = player.transform.position;
                float slack = player.IsOwner ? 0.08f : 0.2f;
                if (InGrace(player)) continue;
                bool inside = PlanarDistance(feet, plan.center) < MedusaCarousel.hub - 0.35f - slack && Above(feet) < 4f;
                if (!inside && !carousel.Touches(feet, GroundHeight(feet), elapsed, slack)) continue;
                if (!HitPlayer(player, Hit(inside ? 0.6f : 0.85f), plan.center, inside ? 9f : 5f)) continue;
                PlayFx(fxBolt, feet + Vector3.up, 0.8f);
                PlaySound(SfxId.MedusaBolt, feet, 0.8f, 1.25f);
            }
            marks.Clear();
        }

        IEnumerator Tide(PlayerAgent prey)
        {
            yield return Approach(prey, 17f, 2.2f);
            if (!isAlive) yield break;
            BeginMove(moveTide);
            int waves = enraged ? 2 : 1;
            bool air = wantedTide >= 0 ? wantedTide == 1 : airNext ? Random.value < 0.8f : Random.value < 0.25f;
            for (int wave = 0; wave < waves && isAlive; wave++)
            {
                float windup = wave == 0 ? 1.8f : 1.2f;
                double now = NetTime();
                Vector3 middle = Ground(transform.position);
                tideSerial = (byte)(tideSerial % 250 + 1);
                tide.Value = new MedusaTide { warn = now, pulse = now + windup, strike = now + windup + tideHang, center = middle, radius = tideRadius, air = air, serial = tideSerial };
                SetAnimState(stateInhale);
                yield return Wait(windup);
                if (!isAlive) yield break;
                SetAnimState(stateRelease);
                LiftAll(middle);
                yield return Wait(tideHang - 0.14f);
                if (!isAlive) yield break;
                wrong.Clear();
                CollectTargets(marks);
                for (int i = 0; i < marks.Count; i++) if (Struck(marks[i], middle, air)) wrong.Add(marks[i].OwnerClientId);
                yield return Wait(0.14f);
                if (!isAlive) yield break;
                SetAnimState(stateStrike);
                CollectTargets(marks);
                for (int i = 0; i < marks.Count; i++) if (wrong.Contains(marks[i].OwnerClientId) && Struck(marks[i], middle, air)) HitPlayer(marks[i], Hit(1.15f), middle, 5f);
                marks.Clear();
                airNext = !air;
                air = !air;
                yield return Wait(0.65f);
            }
            tide.Value = default;
            if (!isAlive) yield break;
            yield return Rest(2.9f, 2.2f);
            tideReady = Time.time + (enraged ? 6f : 9f);
        }

        void LiftAll(Vector3 middle)
        {
            CollectTargets(marks);
            for (int i = 0; i < marks.Count; i++)
            {
                PlayerAgent player = marks[i];
                if (player.motor == null || PlanarDistance(player.transform.position, middle) > tideRadius || Roofed(player)) continue;
                player.motor.ServerLumeLift(tideLift, tideHang + 0.55f);
            }
            marks.Clear();
        }

        static bool Roofed(PlayerAgent player) => Physics.Raycast(player.transform.position + Vector3.up * 1.2f, Vector3.up, tideRoof, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore);

        bool Struck(PlayerAgent player, Vector3 middle, bool air)
        {
            if (player == null || !player.isAlive || player.motor == null || player.motor.isSeated) return false;
            Vector3 feet = player.transform.position;
            if (PlanarDistance(feet, middle) > tideRadius || Roofed(player)) return false;
            float height = Above(feet);
            return air ? height > tideSky : height < tideFloor;
        }

        float Above(Vector3 feet)
        {
            float floor = GroundHeight(feet);
            if (Physics.Raycast(feet + Vector3.up * 0.3f, Vector3.down, out RaycastHit hit, 9f, Layers.groundMask, QueryTriggerInteraction.Ignore)) floor = Mathf.Max(floor, hit.point.y);
            return feet.y - floor;
        }
    }
}
