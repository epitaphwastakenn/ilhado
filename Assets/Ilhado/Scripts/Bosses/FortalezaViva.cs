using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public partial class FortalezaViva : BossBase
    {
        public const int fxStep = 0;
        public const int fxSlam = 1;
        public const int fxRubble = 2;
        public const int fxToll = 3;
        public const int fxFury = 4;
        public const int fxDeath = 5;
        public const int fxFurrow = 6;
        public const int fxBurst = 7;
        public const int fxSoil = 8;
        public const int fxSpark = 9;
        public const int fxCount = 10;

        const byte stateSleep = 2;
        const byte stateRise = 3;
        const byte stateAim = 4;
        const byte stateRear = 5;
        const byte stateSlam = 6;
        const byte stateHaul = 7;
        const byte stateToll = 8;
        const byte stateHeave = 9;
        const byte stateFall = 10;
        const byte stateKneel = 11;
        const byte stateRecall = 12;
        const byte stateGather = 13;
        const byte stateInhale = 14;
        const byte stateBite = 15;
        const byte stateDigest = 16;
        const byte stateSpit = 17;
        const byte stateStun = 18;
        const byte stateLift = 19;
        const byte stateSit = 20;
        const byte stateFury = 21;

        const string moveBolts = "balistas";
        const string moveBridge = "ponte";
        const string moveToll = "sino";
        const string moveCrumble = "desmonte";
        const string moveBreath = "folego";
        const string moveSit = "sentada";

        const float wakeRange = 30f;
        const float sightRange = 95f;
        const float calmSeconds = 6f;
        const float riseSeconds = 3.4f;
        const float furySeconds = 4f;
        const float stunSeconds = 6.5f;
        const float stunBonus = 1.35f;
        const float ringShare = 0.045f;
        const float ringRest = 38f;
        const float boltWidth = 2.2f;
        const float boltSpeed = 95f;
        const float boltFuse = 1.7f;
        const float boltBlast = 2.8f;
        const float ownGoal = 0.028f;
        const float headLine = 1.7f;
        const float boltGirth = 0.42f;
        const float slamWidth = 6.2f;
        const float slamFrom = 7.5f;
        const float slamTo = 16.5f;
        const float waveSpeed = 11.5f;
        const float waveFrom = 7f;
        const float waveReach = 38f;
        const float waveTall = 3f;
        const float waveGap = 25f;
        const float waveTurn = 33f;
        const float fallWidth = 4.8f;
        const float fallSeconds = 0.26f;
        const float slamSeconds = 0.17f;
        const float stoneBlast = 2f;
        const float stoneRest = 2.8f;
        const float stoneWarn = 1.15f;
        const float stoneWidth = 2.6f;
        const float breathAngle = 66f;
        const float breathRange = 27f;
        const float breathSeconds = 3.4f;
        const float digestSeconds = 4.2f;
        const float sitRadius = 8f;
        const float courtPatience = 7f;

        public Color ballistaColor = new Color(1f, 0.5f, 0.14f, 1f);
        public Color tollColor = new Color(1f, 0.74f, 0.26f, 1f);
        public Color stoneColor = new Color(1f, 0.56f, 0.2f, 1f);
        public Color breathColor = new Color(0.8f, 0.93f, 1f, 1f);
        public Color angryColor = new Color(1f, 0.4f, 0.17f, 1f);
        public static string forcedMove;
        public NetworkVariable<double> bellReadyAt = new NetworkVariable<double>(0d);

        readonly List<PlayerAgent> prey = new List<PlayerAgent>(8);
        readonly List<Vector3> spots = new List<Vector3>(8);
        bool unsealed;
        bool stunned;
        bool stonesOut;
        float nextBolts;
        float nextBridge;
        float nextToll;
        float nextCrumble;
        float nextBreath;
        float belowTime;
        float courtTime;
        float lastActive;
        int ownGoals;
        bool primed;
        [System.NonSerialized] public bool startsAsRuin;

        bool halted => !isAlive || stunned;
        bool asleep => animState.Value == stateSleep;
        protected override float bodyClearance => 5.4f;
        protected override bool ShapesFootprint(Collider part) => bridge == null || !part.transform.IsChildOf(bridge);
        protected override bool pushesPlayers => false;
        protected override bool solidInDeath => deathProgress < 0.8f;
        protected override float deathBlast => 1.4f;
        protected override bool flashesWhole => false;
        public override bool isLurking => animState.Value == stateSleep;
        public override bool unmarked => isLurking;
        protected override bool burstsInDeath => false;
        protected override RavagePose ravagePose => new RavagePose(stateRear, stateSlam, fxSlam, 1.6f, SfxId.FortressStep);

        protected override void OnBossSpawned()
        {
            if (IsServer && startsAsRuin) SkipIntro(risenAt);
            FortalezaRuina.Clear();
            ClientAnimate(0.001f);
            if (!IsServer) return;
            StartCoroutine(SentinelWatch());
            StartCoroutine(Opening());
        }

        IEnumerator Opening()
        {
            while (introProgress < risenAt) yield return null;
            PlaySound(SfxId.CastleBell, bellPoint, 1f, 0.8f);
            while (introProgress < 0.86f) yield return null;
            if (isAlive) Roar();
        }

        protected override void OnIdle(bool returningHome)
        {
            if (returningHome || isRampaging) lastActive = Time.time;
            if (returningHome)
            {
                SetAnimState(animMove);
                return;
            }
            if (asleep) return;
            if (Time.time - lastActive > calmSeconds) FallAsleep();
            else SetAnimState(animIdle);
        }

        void FallAsleep()
        {
            aggroRange = wakeRange;
            SetAnimState(stateSleep);
            PlaySound(SfxId.DrawbridgeMove, center, 0.8f, 0.7f);
        }

        void Awaken()
        {
            lastActive = Time.time;
            aggroRange = sightRange;
        }

        protected override IEnumerator MarchStep(Vector3 waypoint, float pace)
        {
            if (asleep) yield return Rise();
            yield return base.MarchStep(waypoint, pace);
        }

        protected override void OnDamaged(DamageInfo info)
        {
            lastActive = Time.time + 8f;
            aggroRange = sightRange;
            if (info.critical && info.source != DamageSource.Debug) NoteCritical(info.point);
        }

        public override void ApplyDamage(DamageInfo info)
        {
            if (stunned && info.source != DamageSource.Debug) info.amount *= stunBonus;
            base.ApplyDamage(info);
        }

        protected override void OnPhaseChanged(int newPhase)
        {
            if (newPhase > 0) nextBreath = 0f;
        }

        protected override void OnBrainFault()
        {
            base.OnBrainFault();
            stunned = false;
            if (stonesOut) GatherStones(true);
        }

        protected override IEnumerator ServerBrain()
        {
            if (!primed)
            {
                primed = true;
                float now = Time.time;
                nextBolts = now;
                nextBridge = now + 2f;
                nextToll = now + 9f;
                nextCrumble = now + 6f;
            }
            if (asleep)
            {
                yield return Rise();
                yield break;
            }
            Awaken();
            if (stunned)
            {
                yield return Stagger();
                yield break;
            }
            if (inPhaseTwo && !unsealed)
            {
                yield return Unseal();
                yield break;
            }
            PlayerAgent foe = target;
            if (foe == null) yield break;
            yield return Decide(foe);
            if (stunned) yield break;
            SetAnimState(animIdle);
            yield return WaitFacingTarget(inPhaseTwo ? 0.2f : 0.45f, 1f);
        }

        IEnumerator Decide(PlayerAgent foe)
        {
            if (forcedMove != null) return Forced(foe);
            if (belowTime > 2.4f && CanRepeat(moveSit)) return SitDown();
            if (courtTime > courtPatience) return Expel();
            float now = Time.time;
            float distance = DistanceToTarget();
            FortalezaPlace place = PlaceOf(foe);
            bool aboard = place >= FortalezaPlace.Court;
            bool onRoof = place == FortalezaPlace.Roof;
            bool ahead = AngleTo(foe.transform.position) < 75f;
            float bolts = now >= nextBolts ? Fresh(moveBolts, onRoof ? 1.4f : aboard ? 5f : distance > 26f ? 4.5f : 2.4f) : 0f;
            float slam = now >= nextBridge && !aboard && distance < 30f ? Fresh(moveBridge, distance < 19f && ahead ? 4f : 1.6f) : 0f;
            float toll = (now >= nextToll || onRoof && now >= nextToll - 9f) && distance < 34f ? Fresh(moveToll, onRoof ? 6f : aboard ? 1.6f : 2.6f) : 0f;
            float crumble = now >= nextCrumble && !aboard && distance > 7f && distance < 25f ? Fresh(moveCrumble, 2.8f) : 0f;
            float breath = unsealed && now >= nextBreath && !aboard && distance < breathRange - 2f ? Fresh(moveBreath, 5f) : 0f;
            float total = bolts + slam + toll + crumble + breath;
            if (total <= 0f || distance > 40f && !aboard) return Approach(distance > 40f ? 3.4f : 1.4f);
            float roll = Random.value * total;
            if ((roll -= bolts) < 0f) return Ballistae(foe);
            if ((roll -= slam) < 0f) return BridgeSlam();
            if ((roll -= toll) < 0f) return Toll();
            if ((roll -= crumble) < 0f) return Crumble(foe);
            return Breathe();
        }

        IEnumerator Forced(PlayerAgent foe)
        {
            switch (forcedMove)
            {
                case moveBolts: return Ballistae(foe);
                case moveBridge: return BridgeSlam();
                case moveToll: return Toll();
                case moveCrumble: return Crumble(foe);
                case moveBreath: return Breathe();
                case moveSit: return SitDown();
                default: return Hold(0.2f);
            }
        }

        IEnumerator Approach(float seconds)
        {
            SetAnimState(animMove);
            float timer = 0f;
            while (timer < seconds && !halted && target != null)
            {
                Vector3 goal = TargetPosition();
                if (PlanarDistance(goal, transform.position) < 15f)
                {
                    FaceTowards(goal, Time.deltaTime);
                    if (AngleTo(goal) < 8f) yield break;
                }
                else MoveTowards(goal, inPhaseTwo ? 1.25f : 1f, Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }
        }

        IEnumerator Rise()
        {
            Awaken();
            SetAnimState(stateRise);
            PlaySound(SfxId.CastleBell, bellPoint, 1f, 0.8f);
            ShakePlayers(transform.position, 70f, 0.35f);
            yield return Wait(riseSeconds * 0.74f);
            Roar();
            yield return Wait(riseSeconds * 0.26f);
            SetAnimState(animIdle);
            nextToll = Mathf.Max(nextToll, Time.time + 6f);
        }

        IEnumerator Ballistae(PlayerAgent foe)
        {
            BeginMove(moveBolts);
            SetAnimState(stateAim);
            int volleys = unsealed ? 2 : 1;
            const float track = 1.25f;
            const float stagger = 0.7f;
            float aim = Mathf.Max(1.05f, LineEscape(boltWidth) + 0.1f);
            for (int v = 0; v < volleys && !halted; v++)
            {
                CollectTargets(prey);
                PlayerAgent first = IsValidTarget(foe) ? foe : target;
                PlayerAgent second = first;
                for (int i = 0; i < prey.Count; i++)
                {
                    if (prey[i] != first && (second == first || Random.value < 0.4f)) second = prey[i];
                }
                prey.Clear();
                if (first == null) break;
                bool swap = transform.InverseTransformPoint(first.transform.position).x > 0f;
                AimRpc(swap ? second.OwnerClientId : first.OwnerClientId, swap ? first.OwnerClientId : second.OwnerClientId, track + stagger + aim + 0.4f);
                StartCoroutine(Shoot(swap ? 1 : 0, first, track, aim));
                StartCoroutine(Shoot(swap ? 0 : 1, second, track + stagger, aim));
                float timer = 0f;
                float whole = track + stagger + aim + 0.35f;
                while (timer < whole && !halted)
                {
                    timer += Time.deltaTime;
                    FaceDirection(TargetPosition() - transform.position, Time.deltaTime, 0.45f);
                    yield return null;
                }
            }
            if (halted) yield break;
            SetAnimState(animIdle);
            nextBolts = Time.time + (unsealed ? 3f : 5f);
            yield return Breather(1.7f, 1.2f);
        }

        IEnumerator Shoot(int side, PlayerAgent victim, float track, float aim)
        {
            yield return Wait(track);
            if (halted || !IsValidTarget(victim)) yield break;
            Vector3 feet = victim.transform.position;
            Vector3 from = MuzzlePoint(side);
            bool high = feet.y > GroundHeight(feet) + 2.5f;
            Vector3 aimed = high ? feet + Vector3.up * headLine : Ground(feet);
            Vector3 way = aimed - from;
            Vector3 flat = new Vector3(way.x, 0f, way.z);
            flat = flat.sqrMagnitude > 0.01f ? flat.normalized : forward;
            Vector3 entry = high ? aimed : Ground(aimed - flat * 4.5f);
            Vector3 end = high ? aimed + way.normalized * 14f : Ground(ClampToLeash(aimed + flat * 13f));
            bool own = HitsSelf(from, high ? end : entry, side, out Vector3 wound);
            float flight = Vector3.Distance(from, entry) / boltSpeed;
            LockRpc((byte)side, entry, end, aim - flight, high);
            if (!high) TelegraphLine(entry, end, boltWidth, aim, ballistaColor);
            PlaySound(SfxId.DrawbridgeMove, from, 0.7f, 1.7f);
            yield return Wait(aim - flight);
            if (halted) yield break;
            if (own)
            {
                from = MuzzlePoint(side);
                BoltRpc((byte)side, from, wound, wound, true, false);
                yield return Wait(Vector3.Distance(from, wound) / boltSpeed);
                if (!isAlive) yield break;
                PlayFx(fxRubble, wound, 1.7f);
                PlaySound(SfxId.BuildBreak, wound, 1f, 0.6f);
                ShakePlayers(wound, 40f, 0.4f);
                PunchRpc(wound, 1f);
                if (high) PierceAir(from, wound);
                ApplyDamage(new DamageInfo(maxHealthValue.Value * ownGoal * Mathf.Max(0.35f, 1f - 0.15f * ownGoals++), wound, end - from, DamageSource.Boss));
                yield break;
            }
            BoltRpc((byte)side, MuzzlePoint(side), entry, end, high, !high);
            yield return Wait(flight);
            if (!isAlive) yield break;
            if (high)
            {
                PierceAir(from, end);
                yield break;
            }
            DamageLine(entry, end, boltWidth, baseDamage * 1.05f, true, 9f);
            FellAlong(entry, end, boltWidth);
            PlayFx(fxFurrow, entry, 1.3f, flat);
            ShakePlayers(aimed, 26f, 0.3f);
            yield return Wait(0.22f);
            if (!isAlive) yield break;
            TelegraphCircle(end, boltBlast, boltFuse, stoneColor);
            yield return Wait(boltFuse);
            if (!isAlive) yield break;
            PlayFx(fxBurst, end + Vector3.up * 0.6f, 1.4f);
            PlaySound(SfxId.IceCrack, end, 1f, 0.7f);
            DamageCircle(end, boltBlast, baseDamage * 0.6f, true, 6f);
        }

        void PierceAir(Vector3 from, Vector3 end)
        {
            CollectTargets(prey);
            Vector3 line = end - from;
            float length = Mathf.Max(0.1f, line.magnitude);
            line /= length;
            for (int i = 0; i < prey.Count; i++)
            {
                Vector3 feet = prey[i].transform.position;
                float tall = prey[i].motor != null ? prey[i].motor.currentEyeHeight + 0.2f : 1.8f;
                float along = Mathf.Clamp(Vector3.Dot(feet + Vector3.up * tall - from, line), 0f, length);
                Vector3 near = from + line * along;
                Vector3 body = new Vector3(feet.x, Mathf.Clamp(near.y, feet.y + 0.2f, feet.y + tall), feet.z);
                if ((near - body).sqrMagnitude > boltGirth * boltGirth) continue;
                HitPlayer(prey[i], baseDamage * 0.85f, from + line * (along - 1f), 7f);
            }
            prey.Clear();
        }

        IEnumerator BridgeSlam()
        {
            BeginMove(moveBridge);
            float chase = 0f;
            SetAnimState(animMove);
            while (chase < 3.2f && !halted && target != null)
            {
                Vector3 goal = TargetPosition();
                float distance = PlanarDistance(goal, transform.position);
                bool lined = AngleTo(goal) < 9f;
                if (distance < 14.5f && lined) break;
                if (distance < 13f) FaceDirection(goal - transform.position, Time.deltaTime, 1.4f);
                else MoveTowards(goal, inPhaseTwo ? 1.35f : 1.15f, Time.deltaTime);
                chase += Time.deltaTime;
                yield return null;
            }
            if (halted) yield break;
            float windup = Mathf.Max(unsealed ? 1.45f : 1.65f, LineEscape(slamWidth) + 0.1f);
            Vector3 way = forward;
            Vector3 from = transform.position + way * slamFrom;
            Vector3 to = transform.position + way * slamTo;
            SetAnimState(stateRear);
            TelegraphLine(from, to, slamWidth, windup);
            PlaySound(SfxId.DrawbridgeMove, center, 1f, 0.8f);
            yield return Hold(windup - slamSeconds);
            if (halted) yield break;
            SetAnimState(stateSlam);
            yield return Wait(slamSeconds);
            if (halted) yield break;
            DamageLine(from, to, slamWidth, baseDamage * 1.2f, true, 11f);
            Vector3 middle = Ground(transform.position + way * 11.5f);
            ImpactWorld(middle, 3f, 1f);
            ImpactWorld(Ground(transform.position + way * 15f), 2.6f, 1f);
            PlayFx(fxSlam, middle, 2.2f, way);
            PlaySound(SfxId.BossSlam, middle, 1f, 0.55f);
            ShakePlayers(middle, 60f, 0.95f);
            RampRpc();
            yield return Ramp(unsealed ? 3f : 3.9f);
            nextBridge = Time.time + (unsealed ? 7f : 9f);
        }

        IEnumerator Ramp(float seconds)
        {
            exposed.Value = true;
            yield return Hold(seconds);
            exposed.Value = false;
            if (halted) yield break;
            SetAnimState(stateHaul);
            PlaySound(SfxId.DrawbridgeMove, center, 1f, 1f);
            yield return Hold(1.3f);
        }

        IEnumerator Toll()
        {
            BeginMove(moveToll);
            const float warning = 2f;
            float interval = unsealed ? 1.6f : 1.8f;
            int count = unsealed ? 5 : 3;
            float step = (Random.value < 0.5f ? -1f : 1f) * waveTurn;
            Vector3 middle = Ground(transform.position);
            byte gaps = PlanGaps(middle, warning, step, out float yaw);
            double start = NetTime() + warning;
            SetAnimState(stateToll);
            TollRpc(middle, yaw, step, (byte)count, gaps, interval, start);
            StartCoroutine(TollRings(middle, yaw, step, count, gaps, interval));
            yield return Hold(warning + (count - 1) * interval + 0.5f);
            if (halted) yield break;
            SetAnimState(animIdle);
            nextToll = Time.time + (unsealed ? 15f : 18f);
            yield return Breather(2.1f, 1.4f);
        }

        byte PlanGaps(Vector3 middle, float warning, float step, out float yaw)
        {
            Vector3 toward = TargetPosition() - middle;
            float bearing = Mathf.Atan2(toward.x, toward.z) * Mathf.Rad2Deg;
            yaw = bearing - Mathf.Sign(step) * Random.Range(30f, 46f);
            CollectTargets(prey);
            bool fair = true;
            for (int i = 0; i < prey.Count; i++)
            {
                Vector3 offset = prey[i].transform.position - middle;
                offset.y = 0f;
                float distance = offset.magnitude;
                if (distance > waveReach + 4f || distance < waveFrom) continue;
                float off = Mathf.Abs(Mathf.DeltaAngle(yaw, Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg)) - waveGap + 4f;
                if (EscapeTime(Mathf.Max(0f, off) * Mathf.Deg2Rad * distance) > warning + (distance - waveFrom) / waveSpeed) fair = false;
            }
            prey.Clear();
            return (byte)(fair ? 1 : 3);
        }

        IEnumerator TollRings(Vector3 middle, float yaw, float step, int count, int gaps, float interval)
        {
            yield return Wait(2f);
            for (int k = 0; k < count && !halted; k++)
            {
                StartCoroutine(TollRing(middle, yaw + step * k, gaps));
                DeafenRiders();
                ShakePlayers(middle, 60f, 0.3f);
                yield return Wait(interval);
            }
        }

        IEnumerator TollRing(Vector3 middle, float yaw, int gaps)
        {
            var struck = new List<PlayerAgent>(4);
            float current = waveFrom;
            while (current < waveReach && isAlive)
            {
                float previous = current;
                current += waveSpeed * Time.deltaTime;
                List<PlayerAgent> players = Game.players;
                for (int i = 0; i < players.Count; i++)
                {
                    PlayerAgent player = players[i];
                    if (player == null || !player.isAlive || struck.Contains(player)) continue;
                    Vector3 feet = player.transform.position;
                    Vector3 offset = feet - middle;
                    offset.y = 0f;
                    float distance = offset.magnitude;
                    if (distance < previous - 0.7f || distance > current + 0.35f || feet.y > GroundHeight(feet) + waveTall) continue;
                    float bearing = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
                    if (InGap(bearing, yaw, gaps, waveGap + 28f / Mathf.Max(4f, distance))) continue;
                    struck.Add(player);
                    HitPlayer(player, baseDamage * 0.72f, middle, 8f);
                }
                yield return null;
            }
        }

        static bool InGap(float bearing, float yaw, int gaps, float half)
        {
            for (int g = 0; g < gaps; g++)
            {
                if (Mathf.Abs(Mathf.DeltaAngle(bearing, yaw + g * 360f / gaps)) <= half) return true;
            }
            return false;
        }

        void DeafenRiders()
        {
            Vector3 point = bellPoint;
            CollectTargets(prey);
            for (int i = 0; i < prey.Count; i++)
            {
                Vector3 offset = prey[i].transform.position + Vector3.up - point;
                if (offset.sqrMagnitude > 4.2f * 4.2f) continue;
                HitPlayer(prey[i], baseDamage * 0.5f, point, 0f);
                prey[i].motor.ServerSoftenLanding();
                offset.y = 0f;
                prey[i].motor.ServerKnock((offset.sqrMagnitude > 0.01f ? offset.normalized : forward) * 10f + Vector3.up * 5f);
            }
            prey.Clear();
        }

        IEnumerator Crumble(PlayerAgent foe)
        {
            BeginMove(moveCrumble);
            float turn = 0f;
            while (turn < 1.2f && !halted && foe != null && AngleTo(foe.transform.position) > 62f)
            {
                turn += Time.deltaTime;
                FaceDirection(foe.transform.position - transform.position, Time.deltaTime, 1.4f);
                yield return null;
            }
            if (halted || foe == null) yield break;
            int leg = transform.InverseTransformPoint(foe.transform.position).x < 0f ? 0 : 1;
            Vector3 hip = transform.TransformPoint(new Vector3(hips[leg].x, 0f, hips[leg].z));
            Vector3 outward = transform.rotation * outs[leg];
            Vector3 way = foe.transform.position - hip;
            way.y = 0f;
            way = way.sqrMagnitude > 0.01f ? way.normalized : outward;
            way = Vector3.RotateTowards(outward, way, 48f * Mathf.Deg2Rad, 0f);
            Vector3 from = Ground(hip + way * 2.5f);
            Vector3 to = Ground(hip + way * 16f);
            float windup = Mathf.Max(unsealed ? 1.5f : 1.75f, LineEscape(fallWidth) + 0.1f);
            HeaveRpc((byte)leg, way, windup);
            SetAnimState(stateHeave);
            TelegraphLine(from, to, fallWidth, windup);
            yield return Hold(windup - fallSeconds);
            if (halted) yield break;
            SetAnimState(stateFall);
            yield return Wait(fallSeconds);
            if (halted) yield break;
            DamageLine(from, to, fallWidth, baseDamage * 1.15f, true, 10f);
            ImpactWorld(Ground(hip + way * 6f), 2.6f, 1f);
            ImpactWorld(Ground(hip + way * 12f), 2.6f, 1f);
            PlayFx(fxSlam, Ground(hip + way * 10f), 2f, way);
            PlaySound(SfxId.BossSlam, to, 1f, 0.5f);
            ShakePlayers(from, 55f, 0.9f);
            PickStones(hip, way);
            float flight = Mathf.Max(1.15f, CircleEscape(stoneBlast));
            stonesOut = true;
            ShatterRpc((byte)leg, way, spots.ToArray(), flight);
            for (int i = 0; i < spots.Count; i++) TelegraphCircle(spots[i], stoneBlast, flight, telegraphColor);
            yield return Wait(flight);
            if (!isAlive) yield break;
            for (int i = 0; i < spots.Count; i++)
            {
                DamageCircle(spots[i], stoneBlast, baseDamage * 0.7f, true, 7f);
                ImpactWorld(spots[i], 1.8f, 0.4f);
                PlayFx(fxRubble, spots[i], 1f);
            }
            PlaySound(SfxId.StalactiteFall, Ground(hip + way * 9f), 1f, 0.8f);
            ShakePlayers(hip, 40f, 0.4f);
            if (halted) yield break;
            SetAnimState(stateKneel);
            exposed.Value = true;
            yield return Hold(unsealed ? stoneRest - 0.6f : stoneRest);
            exposed.Value = false;
            if (halted) yield break;
            SetAnimState(stateRecall);
            Vector3 home = Ground(transform.position + transform.rotation * (hips[leg] + outs[leg] * stance));
            for (int i = 0; i < spots.Count; i++) TelegraphLine(spots[i], home, stoneWidth, stoneWarn, stoneColor);
            CallStonesRpc();
            yield return Hold(stoneWarn);
            if (halted) yield break;
            for (int i = 0; i < spots.Count; i++) DamageLine(spots[i], home, stoneWidth, baseDamage * 0.6f, true, 6f);
            GatherStones(false);
            SetAnimState(stateGather);
            ShakePlayers(home, 35f, 0.35f);
            yield return Hold(1.1f);
            if (halted) yield break;
            SetAnimState(animIdle);
            nextCrumble = Time.time + (unsealed ? 11f : 14f);
            yield return Breather(1.6f, 1.1f);
        }

        void PickStones(Vector3 hip, Vector3 way)
        {
            spots.Clear();
            Vector3 side = Vector3.Cross(Vector3.up, way);
            for (int i = 0; i < stoneCount; i++)
            {
                Vector3 best = Ground(hip + way * (5f + i * 2.4f));
                float room = float.MinValue;
                for (int attempt = 0; attempt < 18 && room < 0f; attempt++)
                {
                    float along = Mathf.Lerp(16f, 5f, i / (float)(stoneCount - 1)) + Random.Range(-2.5f, 3.5f);
                    float across = ((i & 1) == 0 ? 1f : -1f) * Random.Range(3.2f, 8.5f);
                    Vector3 candidate = Ground(ClampToLeash(hip + way * along + side * across));
                    float free = Mathf.Min(PlanarDistance(candidate, transform.position) - 11.5f, OffRamp(candidate) - 4.6f);
                    for (int k = 0; k < spots.Count; k++) free = Mathf.Min(free, PlanarDistance(candidate, spots[k]) - 4.8f);
                    if (free <= room) continue;
                    room = free;
                    best = candidate;
                }
                spots.Add(best);
            }
        }

        float OffRamp(Vector3 point)
        {
            Vector3 inside = transform.InverseTransformPoint(point);
            return new Vector2(inside.x, inside.z - Mathf.Clamp(inside.z, 5f, 14.5f)).magnitude;
        }

        void GatherStones(bool rushed)
        {
            stonesOut = false;
            GatherRpc(rushed);
        }

        IEnumerator Breathe()
        {
            BeginMove(moveBreath);
            yield return Turn(1f, 14f);
            if (halted) yield break;
            const float windup = 1.5f;
            SetAnimState(stateRear);
            TelegraphCone(transform.position + forward * 5f, forward, breathAngle, breathRange, windup, breathColor, breathSeconds);
            PlaySound(SfxId.FortressRoar, center, 0.8f, 1.5f);
            yield return Hold(windup);
            if (halted) yield break;
            SetAnimState(stateInhale);
            PlaySound(SfxId.Whoosh, center, 1f, 0.35f);
            float timer = 0f;
            while (timer < breathSeconds && !halted)
            {
                timer += Time.deltaTime;
                FaceDirection(TargetPosition() - transform.position, Time.deltaTime, 0.16f);
                yield return null;
            }
            if (halted) yield break;
            Vector3 from = transform.position + forward * 7f;
            Vector3 to = transform.position + forward * 13f;
            TelegraphLine(from, to, 5f, LineEscape(5f));
            yield return Hold(LineEscape(5f));
            if (halted) yield break;
            SetAnimState(stateBite);
            PlaySound(SfxId.DrawbridgeMove, center, 1f, 1.5f);
            PlaySound(SfxId.BossSlam, from, 1f, 1.1f);
            DamageLine(from, to, 5f, baseDamage * 1.1f, true, 0f);
            ShakePlayers(from, 45f, 0.6f);
            yield return Hold(0.55f);
            if (halted) yield break;
            nextBreath = Time.time + 17f;
            if (Swallowed() == 0)
            {
                SetAnimState(animIdle);
                yield return Breather(2.4f, 1.8f);
                yield break;
            }
            SetAnimState(stateDigest);
            exposed.Value = true;
            yield return Hold(digestSeconds);
            exposed.Value = false;
            if (halted) yield break;
            yield return Spit(0.55f);
        }

        IEnumerator Expel()
        {
            BeginMove("sopro");
            SetAnimState(stateRear);
            PlaySound(SfxId.FortressRoar, center, 0.7f, 1.7f);
            CourtRpc(1.5f);
            yield return Hold(1.5f);
            if (halted) yield break;
            yield return Spit(0.35f);
        }

        IEnumerator Spit(float share)
        {
            SetAnimState(stateSpit);
            PlaySound(SfxId.FortressRoar, center, 1f, 1.25f);
            yield return Wait(0.35f);
            if (!isAlive) yield break;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || player.motor == null || PlaceOf(player) != FortalezaPlace.Court) continue;
                HitPlayer(player, baseDamage * share, player.transform.position - forward, 0f);
                if (player.isAlive) player.motor.ServerToss(forward * Random.Range(15f, 19f) + transform.right * Random.Range(-3f, 3f) + Vector3.up * 8.5f);
            }
            courtTime = 0f;
            ShakePlayers(center, 45f, 0.5f);
            yield return Hold(0.9f);
            if (halted) yield break;
            SetAnimState(animIdle);
            yield return Breather(1.9f, 1.4f);
        }

        int Swallowed()
        {
            int count = 0;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++) if (players[i] != null && players[i].isAlive && PlaceOf(players[i]) == FortalezaPlace.Court) count++;
            return count;
        }

        IEnumerator SitDown()
        {
            BeginMove(moveSit);
            belowTime = 0f;
            float windup = Mathf.Max(1.9f, CircleEscape(sitRadius));
            SetAnimState(stateLift);
            TelegraphCircle(transform.position, sitRadius, windup);
            PlayFx(fxSoil, center - Vector3.up * 5f, 1.6f);
            PlaySound(SfxId.StalactiteFall, center, 0.9f, 0.6f);
            yield return Hold(windup - slamSeconds);
            if (halted) yield break;
            SetAnimState(stateSit);
            yield return Wait(slamSeconds);
            if (!isAlive) yield break;
            Vector3 middle = Ground(transform.position);
            CrushBelow(middle);
            ImpactWorld(middle, 6f, 1f);
            PlayFx(fxSlam, middle, 3.4f);
            PlaySound(SfxId.BossSlam, middle, 1f, 0.45f);
            ShakePlayers(middle, 70f, 1f);
            exposed.Value = true;
            yield return Hold(unsealed ? 2.2f : 2.9f);
            exposed.Value = false;
            if (halted) yield break;
            SetAnimState(animIdle);
            yield return Hold(0.9f);
        }

        void CrushBelow(Vector3 middle)
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || PlaceOf(player) >= FortalezaPlace.Ramp) continue;
                Vector3 feet = player.transform.position;
                if (PlanarDistance(feet, middle) > sitRadius + 0.4f || feet.y > GroundHeight(feet) + 3f) continue;
                HitPlayer(player, baseDamage * 1.2f, middle, 12f);
            }
        }

        IEnumerator Stagger()
        {
            if (stonesOut) GatherStones(true);
            SetAnimState(stateStun);
            PlayFx(fxSoil, center, 2f);
            yield return Wait(0.55f);
            if (!isAlive) yield break;
            Vector3 middle = Ground(transform.position);
            PlayFx(fxSlam, middle, 3f);
            PlaySound(SfxId.BossSlam, middle, 1f, 0.5f);
            ShakePlayers(middle, 70f, 0.9f);
            exposed.Value = true;
            yield return Wait(stunSeconds);
            exposed.Value = false;
            stunned = false;
            belowTime = 0f;
            courtTime = 0f;
            if (!isAlive) yield break;
            SetAnimState(stateRise);
            yield return Wait(1.6f);
            SetAnimState(animIdle);
        }

        IEnumerator Unseal()
        {
            unsealed = true;
            if (stonesOut) GatherStones(true);
            invulnerable.Value = true;
            SetAnimState(stateFury);
            PlaySound(SfxId.CastleBell, bellPoint, 1f, 1.2f);
            ShakePlayers(transform.position, 80f, 0.5f);
            yield return Wait(0.7f);
            PlayFx(fxRubble, HatPoint(), 2.4f);
            PlaySound(SfxId.BuildBreak, HatPoint(), 1f, 0.5f);
            yield return Wait(0.8f);
            PlayFx(fxFury, GatePoint(), 1.8f, forward);
            PlaySound(SfxId.IceCrack, GatePoint(), 1f, 0.45f);
            ShakePlayers(transform.position, 80f, 0.7f);
            yield return Wait(1f);
            Roar();
            yield return Wait(furySeconds - 2.5f);
            invulnerable.Value = false;
            SetAnimState(animIdle);
            nextBreath = 0f;
        }

        public void ServerRing(PlayerAgent ringer)
        {
            if (!IsServer || !IsSpawned || !isAlive || isIntro || stunned || invulnerable.Value || NetTime() < bellReadyAt.Value) return;
            if (ringer == null || !ringer.isAlive || (ringer.transform.position - bellPoint).sqrMagnitude > 6f * 6f) return;
            bellReadyAt.Value = NetTime() + ringRest + stunSeconds;
            Awaken();
            RungRpc(bellPoint);
            PlayFx(fxToll, bellPoint, 2.6f);
            if (Game.chat != null) Game.chat.ServerAnnounce(ringer.displayName + " tocou o sino da Fortaleza Viva! Ela caiu de joelhos.");
            DamageSystem.Apply(this, new DamageInfo(maxHealthValue.Value * ringShare, bellPoint, Vector3.down, DamageSource.Melee).WithAttacker(AttackerKind.Player, ringer.OwnerClientId, 0), 0f);
            stunned = isAlive;
        }

        IEnumerator SentinelWatch()
        {
            var victims = new List<PlayerAgent>(8);
            while (IsSpawned && isAlive)
            {
                yield return Wait(Random.Range(4.2f, 6f));
                if (!unsealed || halted || isIntro || asleep || target == null) continue;
                byte state = animState.Value;
                if (state == stateToll || state == stateInhale || state == stateFury || state == stateBite) continue;
                CollectTargets(victims);
                for (int i = 0; i < 2 && victims.Count > 0; i++)
                {
                    PlayerAgent victim = victims[Random.Range(0, victims.Count)];
                    if (PlaceOf(victim) >= FortalezaPlace.Ramp) continue;
                    StartCoroutine(Throw(i, PredictSpot(victim, i * 0.5f)));
                    yield return Wait(0.35f);
                }
            }
        }

        Vector3 PredictSpot(PlayerAgent victim, float lead)
        {
            Vector3 drift = victim.motor != null ? victim.motor.velocity : Vector3.zero;
            drift.y = 0f;
            return Ground(ClampToLeash(victim.transform.position + Vector3.ClampMagnitude(drift * lead, 4f)));
        }

        IEnumerator Throw(int hand, Vector3 spot)
        {
            const float splash = 1.9f;
            float flight = Mathf.Max(1.45f, CircleEscape(splash));
            ThrowRpc((byte)hand, spot, flight);
            TelegraphCircle(spot, splash, flight, telegraphColor);
            yield return Wait(flight);
            if (!isAlive) yield break;
            PlayFx(fxRubble, spot, 0.8f);
            PlaySound(SfxId.HammerHit, spot, 0.8f, 0.6f);
            DamageCircle(spot, splash, baseDamage * 0.5f, true, 5f);
        }

        IEnumerator Breather(float seconds, float enragedSeconds)
        {
            exposed.Value = true;
            float rest = inPhaseTwo ? Mathf.Max(minRecoveryEnraged, enragedSeconds) : Mathf.Max(minRecovery, seconds);
            yield return Hold(isTrial ? rest * 1.8f : rest);
            exposed.Value = false;
        }

        IEnumerator Hold(float seconds)
        {
            float timer = 0f;
            while (timer < seconds && !halted)
            {
                timer += Time.deltaTime;
                yield return null;
            }
        }

        IEnumerator Turn(float seconds, float near)
        {
            SetAnimState(animMove);
            float timer = 0f;
            while (timer < seconds && !halted && target != null && AngleTo(TargetPosition()) > near)
            {
                timer += Time.deltaTime;
                FaceDirection(TargetPosition() - transform.position, Time.deltaTime, 1.4f);
                yield return null;
            }
        }

        void ServerWatch(float dt)
        {
            List<PlayerAgent> players = Game.players;
            bool below = false;
            bool court = false;
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i] == null || !players[i].isAlive || !IsValidTarget(players[i])) continue;
                FortalezaPlace place = PlaceOf(players[i]);
                below |= place == FortalezaPlace.Below;
                court |= place == FortalezaPlace.Court;
            }
            bool calm = animState.Value == animIdle || animState.Value == animMove || animState.Value == stateAim || animState.Value == stateToll;
            belowTime = below && calm ? belowTime + dt : Mathf.Max(0f, belowTime - dt * 2f);
            courtTime = court && calm ? courtTime + dt : Mathf.Max(0f, courtTime - dt * 2f);
        }

        double NetTime()
        {
            NetworkManager manager = NetworkManager;
            return manager != null && manager.IsListening ? manager.ServerTime.Time : Time.timeAsDouble;
        }
    }
}
