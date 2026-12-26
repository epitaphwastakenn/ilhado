using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class GaleaoMaldito : BossBase
    {
        public const int fxMuzzle = 0;
        public const int fxFurrow = 1;
        public const int fxBurst = 2;
        public const int fxAnchor = 3;
        public const int fxSlam = 4;
        public const int fxCrash = 5;
        public const int fxSpirit = 6;
        public const int fxFury = 7;
        public const int fxDeath = 8;
        public const int fxGhost = 9;
        public const int fxCount = 10;

        public const byte stateAim = 2;
        public const byte stateFire = 3;
        public const byte stateHoist = 4;
        public const byte stateHaul = 5;
        public const byte stateRear = 6;
        public const byte statePlunge = 7;
        public const byte stateBoard = 8;
        public const byte stateHeel = 9;
        public const byte stateCapsize = 10;
        public const byte stateHull = 11;
        public const byte stateGather = 12;
        public const byte stateBreach = 13;
        public const byte stateFury = 14;
        public const byte stateStagger = 15;

        const string moveBroadside = "bordada";
        const string moveAnchor = "ancora";
        const string moveBoarding = "abordagem";
        const string moveWhirl = "redemoinho";
        const float hullSide = 3.7f;
        const float bowReach = 12.6f;
        const float gunSpacing = 3.5f;
        const float laneFan = 0.115f;
        const float boardingStrip = 3.3f;
        const float hookReach = 2.3f;
        const float reelStop = 5.6f;

        public float laneLength = 36f;
        public float laneWidth = 2f;
        public float shotSpeed = 46f;
        public float anchorWidth = 3.2f;
        public float anchorSpeed = 52f;
        public float reelSpeed = 8.5f;
        public float anchorShare = 0.03f;
        public float boardingLength = 20f;
        public float whirlRadius = 24f;
        public float whirlSeconds = 9.6f;
        public float whirlEye = 7.5f;
        public float slamRadius = 5.4f;
        public float breachRadius = 9.5f;
        public float combatRange = 17f;

        public NetworkVariable<bool> starboard = new NetworkVariable<bool>(true);
        public NetworkVariable<double> whirlStart = new NetworkVariable<double>(-1d);
        public NetworkVariable<Vector3> whirlSpot = new NetworkVariable<Vector3>();

        readonly List<PlayerAgent> hooked = new List<PlayerAgent>(4);
        readonly List<PlayerAgent> drawn = new List<PlayerAgent>(8);
        readonly Vector3[] laneFrom = new Vector3[8];
        readonly Vector3[] laneWay = new Vector3[8];
        bool primed;
        bool enraged;
        float anchorReady;
        float boardingReady;
        float whirlReady;
        float anchorLife;
        bool anchorSnapped;

        [System.NonSerialized] public string drill;

        public bool anchorBreakable { get; private set; }
        public float anchorHealth => Mathf.Max(0f, anchorLife);

        protected override bool keeled => true;
        protected override bool ownsHeight => true;
        protected override bool pushesPlayers => false;
        protected override Vector2 keelHalf => new Vector2(3.5f, 10.8f);
        protected override float keelThrust => enraged ? 7f : 5.5f;
        protected override RavagePose ravagePose => new RavagePose(stateAim, stateFire, fxBurst, 2f, SfxId.GalleonCannon);

        float Hit(float factor) => baseDamage * factor;

        Vector3 GunSide(bool right) => right ? transform.right : -transform.right;

        protected override void OnBossSpawned()
        {
            if (IsServer) KeelSettle();
            Awaken();
        }

        protected override void Update()
        {
            base.Update();
            if (IsSpawned && IsServer) KeelTick(Time.deltaTime);
        }

        protected override void OnBrainFault()
        {
            base.OnBrainFault();
            anchorBreakable = false;
            hooked.Clear();
            whirlStart.Value = -1d;
            AnchorHomeRpc();
        }

        protected override void OnDied(string killerName)
        {
            anchorBreakable = false;
            hooked.Clear();
            whirlStart.Value = -1d;
            AnchorHomeRpc();
        }

        protected override IEnumerator ServerBrain()
        {
            if (!primed)
            {
                primed = true;
                anchorReady = Time.time + 6f;
                boardingReady = Time.time + 3f;
            }
            if (!enraged && inPhaseTwo)
            {
                enraged = true;
                yield return Enrage();
                yield return Whirlpool();
                yield break;
            }
            PlayerAgent prey = target;
            if (prey == null) yield break;
            yield return Decide(prey);
        }

        IEnumerator Decide(PlayerAgent prey)
        {
            float now = Time.time;
            float distance = PlanarDistance(transform.position, prey.transform.position);
            if (drill != null) return Drill(prey);
            if (distance > 46f) return Pursue(prey, 2.5f);
            if (enraged && now >= whirlReady && distance < whirlRadius && CanRepeat(moveWhirl)) return Whirlpool();
            float broadside = Fresh(moveBroadside, 3f);
            float anchor = now >= anchorReady ? Fresh(moveAnchor, distance > 12f ? 3f : 1.6f) : 0f;
            float boarding = now >= boardingReady ? Fresh(moveBoarding, distance < 24f ? 2.8f : 1f) : 0f;
            float roll = Random.value * (broadside + anchor + boarding);
            if ((roll -= anchor) < 0f) return ThrowAnchor(prey);
            if ((roll -= boarding) < 0f) return Boarding(prey);
            return broadside > 0f ? Broadside(prey) : Circle(prey, 1.5f, 1.5f, combatRange, 40f);
        }

        IEnumerator Drill(PlayerAgent prey)
        {
            switch (drill)
            {
                case moveBroadside: return Broadside(prey);
                case moveAnchor: return ThrowAnchor(prey);
                case moveBoarding: return Boarding(prey);
                case moveWhirl: return Whirlpool();
                default: return Circle(prey, 2f, 2f, combatRange, 40f);
            }
        }

        IEnumerator Pursue(PlayerAgent prey, float seconds)
        {
            SetAnimState(animMove);
            float time = 0f;
            while (time < seconds && isAlive && IsValidTarget(prey))
            {
                time += Time.deltaTime;
                SailTowards(prey.transform.position, 1.25f, Time.deltaTime);
                if (PlanarDistance(prey.transform.position, transform.position) < 28f) break;
                yield return null;
            }
        }

        IEnumerator Circle(PlayerAgent prey, float least, float most, float range, float tolerance)
        {
            SetAnimState(animMove);
            float time = 0f;
            float hand = 0f;
            while (time < most && isAlive && prey != null && prey.isAlive)
            {
                float dt = Time.deltaTime;
                time += dt;
                Vector3 offset = transform.position - prey.transform.position;
                offset.y = 0f;
                float distance = Mathf.Max(0.5f, offset.magnitude);
                Vector3 radial = offset / distance;
                Vector3 tangent = Vector3.Cross(Vector3.up, radial);
                if (hand == 0f) hand = Vector3.Dot(tangent, forward) >= 0f ? 1f : -1f;
                Vector3 heading = tangent * hand + radial * Mathf.Clamp((range - distance) / 9f, -1.3f, 1.1f);
                SailOn(heading.normalized, moveSpeed * (enraged ? 1.18f : 1f), dt);
                float abeam = Mathf.Abs(Vector3.Dot(forward, -radial));
                if (time >= least && abeam < Mathf.Sin(tolerance * Mathf.Deg2Rad) && distance > 7f && distance < range + 9f) break;
                yield return null;
            }
        }

        IEnumerator PointSide(PlayerAgent prey, float seconds)
        {
            float time = 0f;
            while (time < seconds && isAlive && prey != null && prey.isAlive)
            {
                float dt = Time.deltaTime;
                time += dt;
                Vector3 way = DesertBossKit.PlanarDirection(transform.position, prey.transform.position, transform.right);
                if (Mathf.Abs(Vector3.Dot(way, forward)) < 0.3f) break;
                Vector3 heading = Vector3.Cross(Vector3.up, way);
                SailOn(Vector3.Dot(heading, forward) >= 0f ? heading : -heading, moveSpeed * 0.2f, dt);
                yield return null;
            }
        }

        IEnumerator PointBow(PlayerAgent prey, float seconds, float tolerance)
        {
            SetAnimState(animMove);
            float time = 0f;
            while (time < seconds && isAlive && prey != null && prey.isAlive)
            {
                float dt = Time.deltaTime;
                time += dt;
                Vector3 way = prey.transform.position - transform.position;
                way.y = 0f;
                float distance = way.magnitude;
                bool close = distance < 15f;
                SailOn(way.normalized, moveSpeed * (close ? 0.22f : 0.6f), dt);
                if (AngleTo(prey.transform.position) < tolerance && distance > 9f) break;
                yield return null;
            }
        }

        IEnumerator HeaveTo(float seconds)
        {
            float time = 0f;
            while (isAlive && (time < seconds || sailPace > 0.5f) && time < 2.5f)
            {
                time += Time.deltaTime;
                yield return null;
            }
        }

        IEnumerator Enrage()
        {
            Roar();
            SetAnimState(stateFury);
            FuryRpc();
            PlaySound(SfxId.GalleonBell, center, 1f, 0.85f);
            ShakePlayers(transform.position, 70f, 0.6f);
            yield return Wait(2.4f);
        }

        void PickSide(PlayerAgent prey)
        {
            Vector3 way = prey != null ? prey.transform.position - transform.position : transform.right;
            bool right = Vector3.Dot(transform.right, way) >= 0f;
            if (starboard.Value != right) starboard.Value = right;
        }

        IEnumerator Broadside(PlayerAgent prey)
        {
            yield return Circle(prey, 0.9f, 5.5f, combatRange, 24f);
            yield return PointSide(prey, 2f);
            if (!isAlive || prey == null) yield break;
            BeginMove(moveBroadside);
            PickSide(prey);
            SetAnimState(stateAim);
            PlaySound(SfxId.GalleonCreak, center, 1f, 0.9f);
            yield return HeaveTo(0.7f);
            if (!isAlive) yield break;
            int ranks = enraged ? 3 : 2;
            bool both = enraged && Flanked(!starboard.Value);
            float windup = Mathf.Max(enraged ? 1.35f : 1.55f, LineEscape(laneWidth));
            float pause = enraged ? 1.1f : 1.35f;
            int shown = 0;
            int fired = 0;
            float time = 0f;
            while (fired < ranks && isAlive)
            {
                if (shown < ranks && time >= shown * pause) MarkRank(shown++, windup, both);
                if (time >= windup + fired * pause) FireRank(fired++, both);
                time += Time.deltaTime;
                yield return null;
            }
            yield return Wait(0.9f);
            SetAnimState(animIdle);
            yield return Recover(2.1f, 1.5f);
        }

        int Lanes(int rank, bool right)
        {
            bool upper = (rank & 1) == 1;
            int count = upper ? 6 : 5;
            Vector3 outward = GunSide(right);
            for (int i = 0; i < count; i++)
            {
                float slot = i - (count - 1) * 0.5f;
                laneWay[i] = (outward + forward * (slot * laneFan)).normalized;
                laneFrom[i] = Ground(transform.position + outward * hullSide + forward * (slot * gunSpacing));
            }
            return count;
        }

        bool Flanked(bool right)
        {
            CollectTargets(drawn);
            bool found = false;
            Vector3 outward = GunSide(right);
            for (int i = 0; i < drawn.Count; i++)
            {
                Vector3 way = drawn[i].transform.position - transform.position;
                found |= Vector3.Dot(way, outward) > 4f && way.sqrMagnitude < laneLength * laneLength;
            }
            drawn.Clear();
            return found;
        }

        void MarkRank(int rank, float windup, bool both)
        {
            MarkSide(rank, windup, starboard.Value);
            if (both) MarkSide(rank, windup, !starboard.Value);
        }

        void MarkSide(int rank, float windup, bool right)
        {
            int count = Lanes(rank, right);
            for (int i = 0; i < count; i++) TelegraphLine(laneFrom[i], laneFrom[i] + laneWay[i] * laneLength, laneWidth, windup, telegraphColor, laneLength / shotSpeed * 0.7f);
        }

        void FireRank(int rank, bool both)
        {
            SetAnimState(stateFire);
            ShakePlayers(transform.position, 60f, 0.45f);
            FireSide(rank, starboard.Value);
            if (both) FireSide(rank, !starboard.Value);
        }

        void FireSide(int rank, bool right)
        {
            int count = Lanes(rank, right);
            var from = new Vector3[count];
            var way = new Vector3[count];
            var reach = new float[count];
            for (int i = 0; i < count; i++)
            {
                from[i] = laneFrom[i];
                way[i] = laneWay[i];
                reach[i] = LaneReach(from[i], way[i], laneLength);
            }
            BarrageRpc(from, way, reach, (byte)rank, right);
            StartCoroutine(Barrage(from, way, reach));
        }

        float LaneReach(Vector3 from, Vector3 way, float length)
        {
            const float stride = 3f;
            Vector3 last = from + Vector3.up * 1.15f;
            for (float along = 0f; along < length; along += stride)
            {
                Vector3 next = from + way * Mathf.Min(length, along + stride);
                next.y = GroundHeight(next) + 1.15f;
                if (Physics.Linecast(last, next, out RaycastHit hit, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore))
                {
                    BossSurface kind = BossWorld.Classify(hit.collider);
                    if (kind == BossSurface.Tree)
                    {
                        ResourceNode node = BossWorld.NodeOf(hit.collider);
                        if (node != null && Game.resources != null) Game.resources.ServerFell(node.nodeId, way);
                    }
                    else if (kind != BossSurface.Terrain && kind != BossSurface.Ignore) return Mathf.Max(1.5f, PlanarDistance(from, hit.point));
                }
                last = next;
            }
            return length;
        }

        IEnumerator Barrage(Vector3[] from, Vector3[] way, float[] reach)
        {
            float travelled = 0f;
            while (travelled < laneLength && isAlive)
            {
                float next = Mathf.Min(laneLength, travelled + shotSpeed * Time.deltaTime);
                for (int i = 0; i < from.Length; i++)
                {
                    if (travelled >= reach[i]) continue;
                    float end = Mathf.Min(next, reach[i]);
                    DamageLine(from[i] + way[i] * travelled, from[i] + way[i] * end, laneWidth, Hit(0.8f), true, 7f);
                    if (end < reach[i] || reach[i] >= laneLength - 0.1f) continue;
                    ImpactWorld(Ground(from[i] + way[i] * reach[i]), 1.6f, 0.4f);
                }
                travelled = next;
                yield return null;
            }
        }

        IEnumerator ThrowAnchor(PlayerAgent prey)
        {
            yield return PointBow(prey, 4.5f, 9f);
            if (!isAlive || prey == null || !prey.isAlive) yield break;
            if (AngleTo(prey.transform.position) > 38f)
            {
                anchorReady = Time.time + 3f;
                yield break;
            }
            BeginMove(moveAnchor);
            SetAnimState(stateHoist);
            PlaySound(SfxId.GalleonChain, BowPoint(), 1f, 1f);
            yield return HeaveTo(0.45f);
            if (!isAlive || prey == null) yield break;
            Vector3 from = BowPoint();
            Vector3 way = DesertBossKit.PlanarDirection(from, PredictTargetPosition(0.35f), forward);
            way = Vector3.RotateTowards(forward, way, 24f * Mathf.Deg2Rad, 0f);
            float length = Mathf.Clamp(PlanarDistance(from, prey.transform.position) + 5f, 13f, 32f);
            Vector3 to = Ground(from + way * length);
            float windup = Mathf.Max(enraged ? 1.3f : 1.5f, LineEscape(anchorWidth));
            float flight = length / anchorSpeed;
            float pace = enraged ? reelSpeed * 1.2f : reelSpeed;
            TelegraphLine(from, to, anchorWidth, windup, telegraphColor, flight + 0.45f + length / pace);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAnimState(stateHaul);
            hooked.Clear();
            anchorSnapped = false;
            anchorLife = Mathf.Max(60f, maxHealthValue.Value * anchorShare);
            AnchorThrowRpc(from, to, flight);
            float time = 0f;
            float before = 0f;
            while (time < flight && isAlive)
            {
                time += Time.deltaTime;
                float now = Mathf.Clamp01(time / flight) * length;
                Hook(from + way * before, from + way * now, anchorWidth * 0.5f, true);
                before = now;
                yield return null;
            }
            if (!isAlive) yield break;
            DamageCircle(to, 2.6f, Hit(0.55f), true, 0f);
            ImpactWorld(to, 2.2f, 0.45f);
            PlayFx(fxAnchor, to, 1.2f);
            PlaySound(SfxId.BossSlam, to, 0.9f, 1.15f);
            ShakePlayers(to, 30f, 0.4f);
            anchorBreakable = true;
            yield return Wait(0.45f);
            AnchorReelRpc(pace);
            float gap = length;
            float tug = 0f;
            while (gap > reelStop && isAlive && !anchorSnapped)
            {
                gap = Mathf.Max(reelStop, gap - pace * Time.deltaTime);
                Vector3 anchor = from + way * gap;
                Hook(anchor, anchor, hookReach, false);
                tug -= Time.deltaTime;
                if (tug <= 0f)
                {
                    tug = 0.1f;
                    Drag(anchor, -way, pace);
                }
                yield return null;
            }
            anchorBreakable = false;
            if (!isAlive) yield break;
            if (anchorSnapped)
            {
                hooked.Clear();
                SetAnimState(stateStagger);
                yield return Recover(3.6f, 2.8f);
                SetAnimState(animIdle);
                anchorReady = Time.time + 12f;
                yield break;
            }
            AnchorHomeRpc();
            bool caught = Caught(from);
            hooked.Clear();
            if (caught)
            {
                yield return Plunge(from, way);
                if (!isAlive) yield break;
            }
            SetAnimState(animIdle);
            anchorReady = Time.time + (enraged ? 9f : 12f);
            yield return Recover(caught ? 2.4f : 1.8f, caught ? 1.7f : 1.3f);
        }

        IEnumerator Plunge(Vector3 from, Vector3 way)
        {
            Vector3 impact = Ground(from + way * 3.4f);
            float windup = Mathf.Max(1.5f, CircleEscape(slamRadius));
            SetAnimState(stateRear);
            PlaySound(SfxId.GalleonCreak, center, 1f, 0.7f);
            TelegraphCircle(impact, slamRadius, windup);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAnimState(statePlunge);
            yield return Wait(0.1f);
            DamageCircle(impact, slamRadius, Hit(1.2f), false, 9f);
            ImpactWorld(impact, slamRadius, 0.8f);
            PlayFx(fxSlam, impact, 1.5f);
            PlaySound(SfxId.BossSlam, impact, 1f, 0.8f);
            ShakePlayers(impact, 50f, 0.7f);
            WaveRpc(impact, 5f, 13f);
            yield return Wait(0.6f);
        }

        Vector3 BowPoint() => Ground(transform.position + forward * bowReach);

        void Hook(Vector3 a, Vector3 c, float reach, bool hurts)
        {
            CollectTargets(drawn);
            for (int i = 0; i < drawn.Count; i++)
            {
                PlayerAgent player = drawn[i];
                if (hooked.Contains(player) || hooked.Count >= 4) continue;
                Vector3 feet = player.transform.position;
                if (TundraBossKit.SegmentDistance(feet, a, c) > reach + 0.4f || feet.y > Mathf.Max(a.y, c.y) + 3.5f) continue;
                if (hurts) HitPlayer(player, Hit(0.55f), a, 0f);
                if (!player.isAlive) continue;
                hooked.Add(player);
                HookedRpc(player.OwnerClientId);
            }
            drawn.Clear();
        }

        void Drag(Vector3 anchor, Vector3 home, float pace)
        {
            for (int i = hooked.Count - 1; i >= 0; i--)
            {
                PlayerAgent player = hooked[i];
                if (player == null || !player.isAlive || player.motor == null)
                {
                    hooked.RemoveAt(i);
                    continue;
                }
                Vector3 way = anchor + home * 0.8f - player.transform.position;
                way.y = 0f;
                if (way.magnitude > 6.5f)
                {
                    hooked.RemoveAt(i);
                    continue;
                }
                player.motor.ServerKnock(Vector3.ClampMagnitude(home * pace + way * 2.6f, 13.5f));
            }
        }

        bool Caught(Vector3 bow)
        {
            for (int i = 0; i < hooked.Count; i++)
            {
                if (hooked[i] != null && hooked[i].isAlive && PlanarDistance(hooked[i].transform.position, bow) < 12.5f) return true;
            }
            return false;
        }

        public void ServerHurtAnchor(DamageInfo info)
        {
            if (!IsServer || !anchorBreakable || info.amount <= 0f) return;
            anchorLife -= info.amount;
            AnchorHitRpc(info.point);
            if (anchorLife > 0f) return;
            anchorBreakable = false;
            anchorSnapped = true;
            AnchorSnapRpc(info.point);
            ApplyDamage(new DamageInfo(maxHealthValue.Value * anchorShare, info.point, info.direction, info.source).WithAttacker(info.attackerKind, info.attackerClientId, info.weaponItem));
        }

        IEnumerator Boarding(PlayerAgent prey)
        {
            yield return Circle(prey, 0.8f, 5f, 12f, 26f);
            yield return PointSide(prey, 2f);
            if (!isAlive || prey == null) yield break;
            BeginMove(moveBoarding);
            PickSide(prey);
            SetAnimState(stateBoard);
            PlaySound(SfxId.GhostWail, center, 1f, 0.7f);
            yield return HeaveTo(0.4f);
            if (!isAlive || prey == null) yield break;
            bool right = starboard.Value;
            float ahead = Vector3.Dot(prey.transform.position - transform.position, forward);
            bool fromStern = ahead > 0f;
            float windup = Mathf.Max(enraged ? 1.4f : 1.6f, LineEscape(boardingStrip));
            float beat = enraged ? 0.36f : 0.44f;
            yield return Sweep(right, fromStern, windup, beat);
            if (enraged && isAlive) yield return Sweep(right, !fromStern, windup, beat);
            yield return Wait(0.5f);
            SetAnimState(animIdle);
            boardingReady = Time.time + (enraged ? 7f : 10f);
            yield return Recover(2f, 1.4f);
        }

        IEnumerator Sweep(bool right, bool fromStern, float windup, float beat)
        {
            const int strips = 6;
            const float swing = 0.62f;
            Vector3 outward = GunSide(right);
            var from = new Vector3[strips];
            for (int i = 0; i < strips; i++)
            {
                float slot = (i - (strips - 1) * 0.5f) * (fromStern ? 1f : -1f);
                from[i] = Ground(transform.position + outward * hullSide + forward * (slot * boardingStrip));
                TelegraphLine(from[i], from[i] + outward * boardingLength, boardingStrip, windup + i * beat, telegraphColor, swing * 0.4f);
            }
            BoardRpc(from, outward, windup, beat, swing);
            float time = 0f;
            float last = windup + (strips - 1) * beat + swing;
            while (time < last && isAlive)
            {
                float before = time;
                time += Time.deltaTime;
                for (int i = 0; i < strips; i++)
                {
                    float start = windup + i * beat;
                    float a = Mathf.Clamp01((before - start) / swing);
                    float c = Mathf.Clamp01((time - start) / swing);
                    if (c <= a) continue;
                    DamageLine(from[i] + outward * (a * boardingLength), from[i] + outward * (c * boardingLength), boardingStrip, Hit(0.75f), true, 6f);
                }
                yield return null;
            }
        }

        IEnumerator Whirlpool()
        {
            BeginMove(moveWhirl);
            PickSide(target);
            SetAnimState(stateHeel);
            PlaySound(SfxId.GalleonCreak, center, 1f, 0.6f);
            yield return HeaveTo(0.5f);
            if (!isAlive) yield break;
            Vector3 middle = Ground(transform.position);
            Vector3 outward = GunSide(starboard.Value);
            Vector3 far = Ground(middle + outward * 21f);
            float width = 13f;
            float windup = Mathf.Max(2.3f, LineEscape(width));
            TelegraphLine(middle, far, width, windup);
            yield return Wait(windup - 0.55f);
            if (!isAlive) yield break;
            SetAnimState(stateCapsize);
            PlaySound(SfxId.GalleonRoar, center, 0.9f, 0.7f);
            yield return Wait(0.55f);
            if (!isAlive) yield break;
            DamageLine(middle, far, width, Hit(1.15f), true, 9f);
            ImpactWorld(Ground(middle + outward * 9f), 7f, 0.9f);
            FellAlong(middle, far, 5f);
            PlayFx(fxCrash, Ground(middle + outward * 7f), 1.4f, outward);
            PlayFx(fxCrash, Ground(middle + outward * 15f), 1.2f, outward);
            PlaySound(SfxId.BossSlam, middle, 1f, 0.6f);
            ShakePlayers(middle, 70f, 0.9f);
            WaveRpc(Ground(middle + outward * 8f), 8f, 15f);
            yield return Wait(0.8f);
            if (!isAlive) yield break;
            SetAnimState(stateHull);
            whirlSpot.Value = middle;
            whirlStart.Value = ServerNow();
            HazardZone(middle, whirlEye, whirlSeconds, 11f, 20f, spiritColor);
            yield return Swallow(middle);
            if (!isAlive) yield break;
            whirlStart.Value = -1d;
            SetAnimState(stateGather);
            float rise = Mathf.Max(2.5f, BodyCircleEscape(breachRadius, 0f));
            TelegraphCircle(middle, breachRadius, rise);
            PlaySound(SfxId.GalleonCreak, middle, 1f, 0.55f);
            yield return Wait(rise - 0.35f);
            if (!isAlive) yield break;
            SetAnimState(stateBreach);
            yield return Wait(0.35f);
            if (!isAlive) yield break;
            DamageCircle(middle, breachRadius, Hit(1.25f), true, 10f);
            ImpactWorld(middle, breachRadius, 1f);
            PlayFx(fxSlam, middle, 2.4f);
            PlaySound(SfxId.BossSlam, middle, 1f, 0.55f);
            PlaySound(SfxId.GalleonRoar, middle, 1f, 1f);
            ShakePlayers(middle, 80f, 0.9f);
            WaveRpc(middle, 9f, 17f);
            yield return Wait(1.7f);
            SetAnimState(animIdle);
            whirlReady = Time.time + 30f;
            yield return Recover(3.2f, 2.8f);
        }

        IEnumerator Swallow(Vector3 middle)
        {
            const int tolls = 4;
            float spin = starboard.Value ? 1f : -1f;
            float time = 0f;
            float tug = 0f;
            int rung = 0;
            while (time < whirlSeconds && isAlive)
            {
                float dt = Time.deltaTime;
                time += dt;
                transform.rotation = Quaternion.AngleAxis(-34f * spin * dt * Mathf.Clamp01(time), Vector3.up) * transform.rotation;
                if (rung < tolls && time >= 1.4f + rung * 1.95f)
                {
                    rung++;
                    TollRpc(middle);
                    Undertow(middle, whirlRadius, 6.5f, 9f, Hit(0.7f), telegraphColor);
                }
                tug -= dt;
                if (tug <= 0f)
                {
                    tug = 0.12f;
                    Swirl(middle, spin, Mathf.Clamp01(time / 1.2f));
                }
                yield return null;
            }
        }

        void Swirl(Vector3 middle, float spin, float share)
        {
            CollectTargets(drawn);
            for (int i = 0; i < drawn.Count; i++)
            {
                PlayerAgent player = drawn[i];
                Vector3 way = middle - player.transform.position;
                way.y = 0f;
                float distance = way.magnitude;
                if (distance > whirlRadius || distance < 5f || player.motor == null) continue;
                way /= distance;
                float pull = Mathf.Lerp(4f, 2.4f, distance / whirlRadius) * share;
                player.motor.ServerKnock(way * pull + Vector3.Cross(Vector3.up, way) * (1.5f * spin * share));
            }
            drawn.Clear();
        }

        protected override IEnumerator Ravage(Vector3 point)
        {
            Vector3 way = point - transform.position;
            way.y = 0f;
            bool right = Vector3.Dot(transform.right, way) >= 0f;
            if (starboard.Value != right) starboard.Value = right;
            SetAnimState(stateAim);
            float blow = 6.5f;
            float windup = Mathf.Max(1.7f, CircleEscape(blow));
            TelegraphCircle(point, blow, windup);
            float time = 0f;
            Vector3 heading = Vector3.Cross(way.sqrMagnitude > 0.5f ? way.normalized : forward, Vector3.up) * (right ? 1f : -1f);
            while (time < windup && isAlive)
            {
                time += Time.deltaTime;
                SailOn(heading, 0f, Time.deltaTime);
                yield return null;
            }
            if (!isAlive) yield break;
            SetAnimState(stateFire);
            Vector3 from = Ground(transform.position + GunSide(right) * hullSide);
            Vector3 lane = point - from;
            lane.y = 0f;
            float reach = Mathf.Max(2f, lane.magnitude);
            lane = lane.sqrMagnitude > 0.01f ? lane.normalized : GunSide(right);
            var starts = new[] { from - forward * 3.5f, from, from + forward * 3.5f };
            BarrageRpc(starts, new[] { (point - starts[0]).normalized, lane, (point - starts[2]).normalized }, new[] { reach, reach, reach }, 0, right);
            yield return Wait(reach / shotSpeed);
            if (!isAlive) yield break;
            RavageBlow(point, blow, ravagePose);
            yield return Wait(1f);
            SetAnimState(animIdle);
        }

        protected override IEnumerator Vault()
        {
            yield break;
        }

        double ServerNow()
        {
            NetworkManager manager = NetworkManager;
            return manager != null && manager.IsListening ? manager.ServerTime.Time : Time.timeAsDouble;
        }
    }
}
