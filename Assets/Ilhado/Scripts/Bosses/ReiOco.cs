using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum HollowAct : byte
    {
        Idle,
        Walk,
        ThrowWindup,
        Throw,
        Catch,
        Struck,
        DecreeWindup,
        Decree,
        DecreeEnd,
        ChainWindup,
        ChainCast,
        ChainPull,
        KneelWindup,
        Kneel,
        KneelEnd,
        SlamWindup,
        Slam,
        Roar,
        Collapse,
        Court,
        Mend,
        Rise,
        Full
    }

    public partial class ReiOco : BossBase, IGripHolder
    {
        public const int fxSpark = 0;
        public const int fxSlam = 1;
        public const int fxStep = 2;
        public const int fxFlare = 3;
        public const int fxShatter = 4;
        public const int fxIgnite = 5;
        public const int fxDeath = 6;
        public const int fxSnuff = 7;
        public const int fxCount = 8;

        const string moveThrow = "espada";
        const string moveDecree = "decreto";
        const string moveChain = "correntes";
        const string moveKneel = "joelhos";
        const string moveCourt = "desmonte";

        public float throwWindup = 1.7f;
        public float throwAgain = 1.15f;
        public float laneWidth = 3.6f;
        public float laneLength = 34f;
        public float laneSpread = 34f;
        public float flightOut = 0.85f;
        public float flightTurn = 0.4f;
        public float flightBack = 0.95f;
        public float throwDamage = 1.1f;
        public float fumbleShare = 0.03f;
        public float fumbleWound = 0.04f;
        public float decreeWindup = 1.6f;
        public float decreeFirst = 1.75f;
        public float decreeBeat = 1.55f;
        public float decreeBeatEnraged = 1.32f;
        public int decreeFalls = 3;
        public int decreeFallsEnraged = 5;
        public float decreeDamage = 0.95f;
        public float tileSize = 5f;
        public int tileCount = 12;
        public float pitSeconds = 0.5f;
        public float chainWindup = 1.35f;
        public float chainWidth = 2.6f;
        public float chainRange = 46f;
        public float chainNear = 13f;
        public float chainDamage = 0.35f;
        public float chainPullSeconds = 0.62f;
        public float chainPullTo = 7.5f;
        public float kneelWindup = 1.65f;
        public float kneelWindupEnraged = 1.4f;
        public float kneelRadius = 13.5f;
        public float kneelHeight = 1.42f;
        public float kneelDamage = 1.27f;
        public float softBonus = 1.35f;
        public float enragedSpeed = 1.18f;

        public NetworkVariable<float> tempo = new NetworkVariable<float>(1f);
        public NetworkVariable<double> courtStart = new NetworkVariable<double>(-1d);
        public NetworkVariable<double> mendStart = new NetworkVariable<double>(-1d);
        public NetworkVariable<ulong> plateState = new NetworkVariable<ulong>(0ul);
        public NetworkVariable<ulong> captive = new NetworkVariable<ulong>(DamageInfo.noClient);

        readonly List<PlayerAgent> nearby = new List<PlayerAgent>(8);
        readonly List<PlayerAgent> struck = new List<PlayerAgent>(8);
        readonly List<PlayerAgent> hooked = new List<PlayerAgent>(8);
        readonly List<Vector3> ends = new List<Vector3>(4);
        bool introduced;
        bool enraged;
        float nextCourt;
        float softUntil;
        float handDamage;
        bool handWatched;
        bool fumbled;
        PlayerAgent handHero;
        Vector3 boardCenter;
        float boardYaw;
        float boardFall = -10f;
        float boardShown = -10f;
        int boardParity;
        float kneelAt = -10f;

        [System.NonSerialized] public string scripted;
        [System.NonSerialized] public bool testFumble;

        float speedScale => enraged ? enragedSpeed : 1f;
        HollowAct act => (HollowAct)animState.Value;
        public bool inCourt => act == HollowAct.Court;
        public Transform gripPoint => captiveSeat;
        public string gripHint => "Você está dentro do Rei! Ataque a chama";
        public float struggle01 => struggleState.Value / 255f;
        public float patience01 => Mathf.Clamp01(1f - (float)(NetTime() - fullStart.Value - 1d) / captiveSeconds);

        protected override RavagePose ravagePose => new RavagePose((byte)HollowAct.SlamWindup, (byte)HollowAct.Slam, fxSlam, 2.6f, SfxId.KingBlade);

        protected override bool pushesPlayers => act != HollowAct.Court && act != HollowAct.Full && act != HollowAct.Mend && act != HollowAct.Collapse;

        protected override bool ShapesFootprint(Collider part) => IsLegPart(part);

        protected override bool burstsInDeath => false;

        protected override Vector3 chestCenter => transform.position + transform.forward * 3.4f;

        void Play(HollowAct value, float pace = 1f)
        {
            if (!IsServer || !IsSpawned) return;
            if (tempo.Value != pace) tempo.Value = pace;
            SetAnimState((byte)value);
        }

        void PlayFor(HollowAct value, float seconds) => Play(value, ClipSeconds(value) / Mathf.Max(0.1f, seconds));

        protected override void OnBossSpawned()
        {
            WakeBody();
            ClientAnimate(0f);
        }

        public override void ApplyDamage(DamageInfo info)
        {
            if (Time.time < softUntil && info.source != DamageSource.Debug) info.amount *= softBonus;
            base.ApplyDamage(info);
        }

        protected override void OnDamaged(DamageInfo info)
        {
            if (handWatched && info.critical && info.source != DamageSource.Poison && info.source != DamageSource.Fire) StrikeHand(info);
            if (captive.Value != DamageInfo.noClient) struggle += info.amount;
        }

        void StrikeHand(DamageInfo info)
        {
            handDamage += info.amount;
            PlayerAgent hero = DamageSystem.Attacker(info);
            if (hero != null) handHero = hero;
            if (fumbled || handDamage < maxHealthValue.Value * fumbleShare) return;
            fumbled = true;
            handWatched = false;
            PlayFx(fxShatter, info.point, 1.2f);
            PlaySound(SfxId.HollowShield, info.point, 1f, 0.8f);
        }

        protected override void OnDied(string killerName)
        {
            Release(false);
            Say(HollowLine.End);
            if (courtStart.Value >= 0d) courtStart.Value = -1d;
        }

        protected override void OnBrainFault()
        {
            base.OnBrainFault();
            Release(false);
            handWatched = false;
            if (courtStart.Value >= 0d) courtStart.Value = -1d;
            if (mendStart.Value >= 0d) mendStart.Value = -1d;
            if (tempo.Value != 1f) tempo.Value = 1f;
        }

        protected override void OnMarchStart()
        {
            Release(false);
        }

        protected override IEnumerator ServerBrain()
        {
            if (invulnerable.Value) invulnerable.Value = false;
            if (!introduced)
            {
                introduced = true;
                Play(HollowAct.Roar);
                yield return Wait(0.5f);
                Say(HollowLine.Arrive);
                Roar();
                yield return Wait(1.3f);
            }
            if (inPhaseTwo && !enraged)
            {
                enraged = true;
                nextCourt = 0f;
            }
            PlayerAgent prey = target;
            if (prey == null || !prey.isAlive) yield break;
            if (enraged && Time.time >= nextCourt)
            {
                yield return Court();
                yield break;
            }
            if (!string.IsNullOrEmpty(scripted))
            {
                yield return Rehearse(prey);
                yield break;
            }
            float distance = DistanceToTarget();
            PlayerAgent farthest = Farthest(out float far);
            float throwWeight = Fresh(moveThrow, distance > 7f && distance < laneLength + 4f ? 3f : 0.6f);
            float decreeWeight = Fresh(moveDecree, distance < 25f ? 2.4f : 0.4f);
            float chainWeight = Fresh(moveChain, far > chainNear && far < chainRange ? 3f : 0f);
            float kneelWeight = Fresh(moveKneel, distance < kneelRadius - 1.5f ? distance < 8f ? 4f : 2.4f : 0f);
            float walkWeight = distance > 30f ? 3f : distance > 20f ? 0.7f : 0f;
            float roll = Random.value * (throwWeight + decreeWeight + chainWeight + kneelWeight + walkWeight);
            if ((roll -= throwWeight) < 0f) yield return Throw(prey, enraged ? 2 : 1);
            else if ((roll -= decreeWeight) < 0f) yield return Decree();
            else if ((roll -= chainWeight) < 0f) yield return Chains(farthest);
            else if ((roll -= kneelWeight) < 0f)
            {
                BeginMove(moveKneel);
                yield return Behead();
            }
            else
            {
                yield return Pursue(prey, 13f, 3f);
                yield break;
            }
            Play(HollowAct.Idle);
            yield return WaitFacingTarget(enraged ? Random.Range(0.15f, 0.35f) : Random.Range(0.35f, 0.7f), 0.8f);
        }

        IEnumerator Rehearse(PlayerAgent prey)
        {
            string wanted = scripted;
            scripted = null;
            switch (wanted)
            {
                case moveThrow: return Throw(prey, 1);
                case moveDecree: return Decree();
                case moveChain: return Chains(prey);
                case moveCourt: return Court();
                default:
                    BeginMove(moveKneel);
                    return Behead();
            }
        }

        PlayerAgent Farthest(out float distance)
        {
            distance = 0f;
            PlayerAgent best = null;
            CollectTargets(nearby);
            for (int i = 0; i < nearby.Count; i++)
            {
                float away = PlanarDistance(nearby[i].transform.position, transform.position);
                if (away <= distance || nearby[i].motor != null && nearby[i].motor.isSeated) continue;
                distance = away;
                best = nearby[i];
            }
            nearby.Clear();
            return best;
        }

        IEnumerator Pursue(PlayerAgent prey, float range, float maxTime)
        {
            Play(HollowAct.Walk);
            float timer = 0f;
            while (isAlive && timer < maxTime && prey != null && prey.isAlive && target == prey)
            {
                Vector3 goal = prey.transform.position;
                if (PlanarDistance(transform.position, goal) <= range) break;
                MoveTowards(goal, speedScale, Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }
            Play(HollowAct.Idle);
        }

        IEnumerator Turn(Vector3 direction, float seconds, float turnScale)
        {
            float timer = 0f;
            while (isAlive && timer < seconds)
            {
                FaceDirection(direction, Time.deltaTime, turnScale);
                timer += Time.deltaTime;
                yield return null;
            }
        }

        IEnumerator Track(PlayerAgent prey, float seconds, float turnScale)
        {
            float timer = 0f;
            while (isAlive && timer < seconds)
            {
                if (prey != null && prey.isAlive) FaceDirection(prey.transform.position - transform.position, Time.deltaTime, turnScale);
                timer += Time.deltaTime;
                yield return null;
            }
        }

        Vector3 Keep(Vector3 position) => Ground(ClampToLeash(TundraBossKit.Bounded(position)));

        public double NetTime()
        {
            NetworkManager manager = NetworkManager;
            return manager != null && manager.IsListening ? manager.ServerTime.Time : Time.timeAsDouble;
        }

        static bool Spared(PlayerAgent player) => player.motor != null && (player.motor.isCrouching || player.motor.isProne || player.motor.isSliding);

        public override void OnNetworkDespawn()
        {
            ClearShow();
            base.OnNetworkDespawn();
        }

        public override void OnDestroy()
        {
            ClearShow();
            base.OnDestroy();
        }
    }
}
