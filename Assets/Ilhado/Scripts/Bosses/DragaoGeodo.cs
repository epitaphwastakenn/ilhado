using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum DragonAct : byte
    {
        Idle,
        Walk,
        BreathWindup,
        Breath,
        GustWindup,
        Gust,
        TakeOff,
        Fly,
        Aim,
        Dive,
        Climb,
        Land,
        Tired,
        Crash,
        Downed,
        SlamWindup,
        Slam,
        Cling,
        Sing,
        Roar,
        Snatch,
        Carry
    }

    public partial class DragaoGeodo : BossBase
    {
        public const byte spireKind = 4;
        public const byte sproutKind = 3;
        public const int fxSlam = 0;
        public const int fxErupt = 1;
        public const int fxShatter = 2;
        public const int fxStep = 3;
        public const int fxDeath = 4;
        public const int fxGust = 5;
        public const int fxBurst = 6;
        public const int fxGlass = 7;
        public const int fxScar = 8;
        public const int fxSplinter = 9;
        public const int fxDrop = 10;

        const string moveBreath = "sopro";
        const string moveCage = "jaula";
        const string moveGust = "vendaval";
        const string moveDive = "rasante";
        const string moveSong = "canto";
        const int crystalLimit = 34;
        const float bodyLift = 6f;

        public float breathWidth = 3.4f;
        public float breathWindup = 1.8f;
        public float breathPace = 0.17f;
        public float breathDamage = 0.95f;
        public float tileLength = 2.9f;
        public float cageRadius = 6.6f;
        public float cageBlast = 5.2f;
        public float gustAngle = 74f;
        public float gustRange = 30f;
        public float gustNear = 7.5f;
        public float gustWindup = 2.6f;
        public float gustBeat = 0.82f;
        public float gustDamage = 0.42f;
        public float gustPush = 13f;
        public float cruiseSpeed = 17f;
        public float cruiseHeight = 12f;
        public float diveSpeed = 29f;
        public float diveWidth = 7f;
        public float diveReach = 21f;
        public float diveRunUp = 25f;
        public float diveDamage = 1.15f;
        public float strainShare = 0.18f;
        public float downedTime = 5.4f;
        public float spireShare = 0.085f;
        public float spireRadius = 7.2f;
        public float perchHeight = 11f;
        public float perchReach = 5.3f;
        public float fallRadius = 2.7f;
        public float fallDamage = 0.72f;
        public float burstRadius = 3.6f;
        public float burstDamage = 0.7f;
        public float wallHealth = 120f;
        public float sproutHealth = 50f;
        public float wallLife = 27f;
        public float sproutLife = 17f;

        public readonly NetworkVariable<byte> strain = new NetworkVariable<byte>();
        public readonly NetworkVariable<Vector3> spire = new NetworkVariable<Vector3>();

        readonly List<Vector3> path = new List<Vector3>(16);
        readonly List<PlayerAgent> caught = new List<PlayerAgent>(8);
        Vector3 flight;
        bool flying;
        bool introduced;
        bool enraged;
        bool fallen;
        bool neverDived = true;
        float strainValue;
        float diveReady;
        float songReady;
        float gustReady;
        float loiterAngle;
        int loiterWay = 1;

        protected override bool ownsHeight => flying;
        protected override bool pushesPlayers => !flying;
        protected override bool fliesMarch => true;
        protected override bool Blinks(Renderer part) => false;
        public bool isFlying => flying;

        [System.NonSerialized] public bool scripted;
        [System.NonSerialized] public string forcedMove;
        [System.NonSerialized] public PlayerAgent forcedPrey;

        protected override RavagePose ravagePose => new RavagePose((byte)DragonAct.SlamWindup, (byte)DragonAct.Slam, fxErupt, 2f, SfxId.DragonCrystal);

        void SetAct(DragonAct value) => SetAnimState((byte)value);

        protected override void OnDied(string killerName)
        {
            RemoveCrystals();
            LetGo(true);
            if (flying) StartCoroutine(FallDead());
        }

        IEnumerator FallDead()
        {
            float speed = Mathf.Max(0f, -flight.y);
            Vector3 drift = new Vector3(flight.x, 0f, flight.z) * 0.45f;
            while (IsSpawned)
            {
                Vector3 here = transform.position;
                float floor = GroundHeight(here);
                if (here.y <= floor + 0.02f) break;
                speed += 24f * Time.deltaTime;
                here += drift * Time.deltaTime;
                here.y = Mathf.Max(floor, here.y - speed * Time.deltaTime);
                transform.position = here;
                yield return null;
            }
            flying = false;
            Vector3 ground = Ground(transform.position);
            PlayFx(fxSlam, ground, 2.6f);
            PlaySound(SfxId.BossSlam, ground, 1f, 0.6f);
            ShakePlayers(ground, 80f, 0.8f);
        }

        protected override void OnDamaged(DamageInfo info)
        {
            if (!flying || fallen || animState.Value == (byte)DragonAct.Cling || animState.Value == (byte)DragonAct.Sing) return;
            strainValue += info.amount / Mathf.Max(1f, maxHealthValue.Value * strainShare * (held != null ? freeShare : 1f));
            byte shown = (byte)Mathf.RoundToInt(Mathf.Clamp01(strainValue) * 255f);
            if (shown / 24 != strain.Value / 24 || shown == 255) strain.Value = shown;
            if (strainValue >= 1f) fallen = true;
        }

        protected override void OnBrainFault()
        {
            base.OnBrainFault();
            LetGo(true);
            fallen = false;
            flight = Vector3.zero;
            if (!flying) return;
            flying = false;
            SnapToSurface();
        }

        protected override void OnIdle(bool returningHome)
        {
            if (!flying)
            {
                base.OnIdle(returningHome);
                return;
            }
            SetAct(DragonAct.Fly);
            Loiter(transform.position, 14f, Time.deltaTime);
        }

        protected override IEnumerator Vault()
        {
            if (flying) yield break;
            yield return base.Vault();
        }

        protected override IEnumerator MarchStep(Vector3 waypoint, float pace)
        {
            float away = PlanarDistance(transform.position, waypoint);
            if (!flying && away > 60f)
            {
                yield return TakeOff(false);
                yield break;
            }
            if (!flying)
            {
                yield return base.MarchStep(waypoint, pace);
                yield break;
            }
            if (away < 24f)
            {
                yield return Touchdown(waypoint);
                yield break;
            }
            SetAct(DragonAct.Fly);
            float timer = 0f;
            while (timer < 0.4f && isAlive && target == null)
            {
                float dt = Time.deltaTime;
                Vector3 way = TundraBossKit.PlanarDirection(transform.position, waypoint, forward);
                Vector3 goal = transform.position + way * 24f;
                goal.y = CruiseLevel(transform.position, way, cruiseHeight + 6f);
                Steer(goal, cruiseSpeed * 0.85f, 14f, dt);
                timer += dt;
                yield return null;
            }
        }

        protected override IEnumerator ServerBrain()
        {
            if (!introduced)
            {
                introduced = true;
                diveReady = Time.time + 7f;
                yield return Wait(0.4f);
            }
            if (flying)
            {
                if (target != null) yield return DiveAttack(target, true);
                else yield return Touchdown(transform.position);
                yield break;
            }
            if (strain.Value != 0) strain.Value = 0;
            if (scripted)
            {
                yield return Script();
                yield break;
            }
            if (inPhaseTwo && !enraged)
            {
                enraged = true;
                yield return Song();
                yield break;
            }
            PlayerAgent prey = target;
            if (prey == null || !prey.isAlive) yield break;
            float now = Time.time;
            float distance = DistanceToTarget();
            float breath = Fresh(moveBreath, distance > 8f && distance < 38f ? 3f : distance < 50f ? 0.7f : 0f);
            float cage = enraged ? Fresh(moveCage, distance > 10f && distance < 40f ? 2.4f : 0f) : 0f;
            float gust = now >= gustReady ? Fresh(moveGust, distance < 30f ? (WallsStanding() > 2 ? 4.2f : 2f) : 0f) : 0f;
            float dive = now >= diveReady ? Fresh(moveDive, distance > 26f ? 4.5f : 3f) * (neverDived ? 2.5f : 1f) : 0f;
            float song = enraged && now >= songReady ? Fresh(moveSong, 3f) : 0f;
            float walk = distance > 38f ? 1.2f : distance > 26f ? 0.5f : 0f;
            float roll = Random.value * (breath + cage + gust + dive + song + walk);
            if ((roll -= breath) < 0f) yield return BreathAttack(prey);
            else if ((roll -= cage) < 0f) yield return CageAttack(prey);
            else if ((roll -= gust) < 0f) yield return GustAttack(prey);
            else if ((roll -= dive) < 0f) yield return DiveAttack(prey, false);
            else if ((roll -= song) < 0f) yield return Song();
            else
            {
                yield return Pursue(prey, 17f, 3f);
                yield break;
            }
            if (!isAlive) yield break;
            SetAct(DragonAct.Idle);
            yield return Prowl(enraged ? Random.Range(0.2f, 0.5f) : Random.Range(0.5f, 1.1f));
        }

        IEnumerator Script()
        {
            string move = forcedMove;
            forcedMove = null;
            PlayerAgent prey = forcedPrey != null ? forcedPrey : target;
            if (prey == null || string.IsNullOrEmpty(move))
            {
                SetAct(DragonAct.Idle);
                yield return Wait(0.1f);
                yield break;
            }
            enraged = inPhaseTwo;
            if (move == moveBreath) yield return BreathAttack(prey);
            else if (move == moveCage) yield return CageAttack(prey);
            else if (move == moveGust) yield return GustAttack(prey);
            else if (move == moveDive) yield return DiveAttack(prey, false);
            else if (move == moveSong) yield return Song();
            else if (move == moveSnatch) yield return SnatchAlone(prey);
            else if (move == "anda") yield return Pursue(prey, 9f, 6f);
            SetAct(DragonAct.Idle);
        }

        IEnumerator Prowl(float seconds)
        {
            float timer = 0f;
            float side = Random.value < 0.5f ? -1f : 1f;
            while (timer < seconds && isAlive && target != null)
            {
                Vector3 goal = target.transform.position;
                float distance = PlanarDistance(goal, transform.position);
                if (distance > 24f) MoveTowards(goal, enraged ? 1.25f : 1f, Time.deltaTime);
                else FaceDirection(Quaternion.Euler(0f, side * 6f, 0f) * (goal - transform.position), Time.deltaTime, 0.8f);
                SetAct(distance > 24f ? DragonAct.Walk : DragonAct.Idle);
                timer += Time.deltaTime;
                yield return null;
            }
            SetAct(DragonAct.Idle);
        }

        IEnumerator Pursue(PlayerAgent prey, float range, float maxTime)
        {
            SetAct(DragonAct.Walk);
            float timer = 0f;
            while (isAlive && timer < maxTime && prey != null && prey.isAlive && target == prey)
            {
                Vector3 goal = prey.transform.position;
                if (PlanarDistance(transform.position, goal) <= range) break;
                MoveTowards(goal, enraged ? 1.3f : 1.05f, Time.deltaTime);
                BreakCrystalsAt(transform.position + forward * 3.5f, radius * 0.8f);
                timer += Time.deltaTime;
                yield return null;
            }
            SetAct(DragonAct.Idle);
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

        IEnumerator BreathAttack(PlayerAgent prey)
        {
            BeginMove(moveBreath);
            SetAct(DragonAct.BreathWindup);
            yield return Turn(prey.transform.position - transform.position, 0.45f, 2f);
            if (!isAlive) yield break;
            Vector3 aim = IsValidTarget(prey) ? prey.transform.position : transform.position + forward * 16f;
            PathArc(aim);
            yield return Exhale(Mathf.Max(breathWindup, LineEscape(breathWidth)), breathPace);
            if (!isAlive) yield break;
            if (enraged && Random.value < 0.45f && IsValidTarget(prey))
            {
                SetAct(DragonAct.BreathWindup);
                yield return Turn(prey.transform.position - transform.position, 0.3f, 2.4f);
                if (!isAlive) yield break;
                PathArc(prey.transform.position);
                yield return Exhale(Mathf.Max(1.2f, LineEscape(breathWidth) + 0.1f), breathPace * 0.85f);
                if (!isAlive) yield break;
            }
            yield return Rest(2f, 1.5f);
        }

        IEnumerator CageAttack(PlayerAgent prey)
        {
            BeginMove(moveCage);
            SetAct(DragonAct.BreathWindup);
            yield return Turn(prey.transform.position - transform.position, 0.45f, 2f);
            if (!isAlive) yield break;
            Vector3 middle = Keep(IsValidTarget(prey) ? prey.transform.position : transform.position + forward * 18f);
            PathCage(middle);
            float windup = Mathf.Max(breathWindup, LineEscape(breathWidth));
            float pace = breathPace * 0.72f;
            float whole = windup + pace * (path.Count - 1);
            float strike = whole + 2.3f;
            TelegraphCircle(middle, cageBlast, strike, telegraphColor);
            StartCoroutine(CageBlast(middle, strike));
            yield return Exhale(windup, pace);
            if (!isAlive) yield break;
            SetAct(DragonAct.Idle);
            yield return Wait(Mathf.Max(0.2f, strike - whole));
            if (!isAlive) yield break;
            yield return Rest(2f, 1.5f);
        }

        IEnumerator CageBlast(Vector3 middle, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!IsSpawned || !isAlive) yield break;
            DamageCircle(middle, cageBlast, baseDamage * 1.1f, true, 9f);
            PlayFx(fxErupt, middle, 2.6f);
            PlaySound(SfxId.DragonCrystal, middle, 1f, 0.6f);
            ShakePlayers(middle, 45f, 0.6f);
            Plant(sproutKind, middle, Random.Range(0f, 360f));
        }

        void PathArc(Vector3 aim)
        {
            path.Clear();
            Vector3 here = transform.position;
            float reach = Mathf.Clamp(PlanarDistance(here, aim), 11f, 27f);
            Vector3 way = TundraBossKit.PlanarDirection(here, aim, forward);
            float side = Random.value < 0.5f ? -1f : 1f;
            int tiles = 8;
            float step = tileLength / reach * Mathf.Rad2Deg;
            for (int i = 0; i <= tiles; i++)
            {
                float angle = side * step * (i - tiles * 0.5f);
                float bow = Mathf.Abs(i - tiles * 0.5f) / (tiles * 0.5f);
                path.Add(Keep(here + TundraBossKit.Rotate(way, angle) * (reach - bow * bow * 2.4f)));
            }
        }

        void PathCage(Vector3 middle)
        {
            path.Clear();
            Vector3 way = TundraBossKit.PlanarDirection(middle, transform.position, -forward);
            float side = Random.value < 0.5f ? -1f : 1f;
            const float gap = 74f;
            int tiles = Mathf.Max(8, Mathf.RoundToInt(cageRadius * Mathf.Deg2Rad * (360f - gap) / tileLength));
            float gapAt = Random.Range(70f, 180f) * side;
            for (int i = 0; i <= tiles; i++)
            {
                float angle = gapAt + side * (gap * 0.5f + (360f - gap) * i / tiles);
                path.Add(Keep(middle + TundraBossKit.Rotate(way, angle) * cageRadius));
            }
        }

        IEnumerator Exhale(float windup, float pace)
        {
            for (int i = 0; i + 1 < path.Count; i++) TelegraphLine(path[i], path[i + 1], breathWidth, windup + pace * i, telegraphColor);
            BreathRpc(path.ToArray(), windup, pace);
            float started = Time.time;
            float clock = 0f;
            int struck = 0;
            bool blowing = false;
            while (isAlive && struck < path.Count - 1)
            {
                clock = Time.time - started;
                float at = Mathf.Max(0f, (clock - windup) / pace);
                int cursor = Mathf.Clamp(Mathf.FloorToInt(at), 0, path.Count - 2);
                Vector3 contact = Vector3.Lerp(path[cursor], path[cursor + 1], at - cursor);
                FaceDirection(contact - transform.position, Time.deltaTime, blowing ? 2.4f : 1.1f);
                if (!blowing && clock >= windup - 0.12f)
                {
                    blowing = true;
                    SetAct(DragonAct.Breath);
                }
                while (struck < path.Count - 1 && clock >= windup + pace * struck)
                {
                    Vector3 from = path[struck];
                    Vector3 to = path[struck + 1];
                    DamageLine(from, to, breathWidth, baseDamage * breathDamage, true, 7f);
                    Vector3 middle = Ground((from + to) * 0.5f);
                    Vector3 along = to - from;
                    Plant((byte)Random.Range(0, 3), middle, Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg + 90f);
                    PlayFx(fxErupt, middle, 1f);
                    if (struck % 2 == 0) PlaySound(SfxId.DragonCrystal, middle, 0.9f, Random.Range(0.85f, 1.1f));
                    ShakePlayers(middle, 26f, 0.22f);
                    ImpactWorld(middle, breathWidth * 0.5f, 0.45f);
                    struck++;
                }
                yield return null;
            }
            yield return Wait(0.25f);
        }

        IEnumerator GustAttack(PlayerAgent prey)
        {
            BeginMove(moveGust);
            SetAct(DragonAct.GustWindup);
            yield return Turn(prey.transform.position - transform.position, 0.5f, 2.2f);
            if (!isAlive) yield break;
            Vector3 way = forward;
            Vector3 origin = transform.position + way * gustNear;
            float windup = Mathf.Max(gustWindup, ConeEscape(gustAngle, gustRange) - 0.15f);
            TelegraphCone(origin, way, gustAngle, gustRange, windup, telegraphColor, gustBeat * 2f + 0.2f);
            GustRpc(origin, way, windup);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAct(DragonAct.Gust);
            for (int beat = 0; beat < 3 && isAlive; beat++)
            {
                Blow(origin, way, beat);
                yield return Wait(gustBeat);
            }
            if (!isAlive) yield break;
            gustReady = Time.time + 9f;
            SetAct(DragonAct.Slam);
            Vector3 paws = Ground(transform.position + way * 3f);
            PlayFx(fxSlam, paws, 1.3f);
            ShakePlayers(paws, 40f, 0.4f);
            yield return Wait(0.45f);
            yield return Rest(2.1f, 1.5f);
        }

        void Blow(Vector3 origin, Vector3 way, int beat)
        {
            Vector3 chest = transform.position + Vector3.up * 5f;
            TundraBossKit.CollectPlayers(origin, gustRange + 1f, caught);
            for (int i = 0; i < caught.Count; i++)
            {
                PlayerAgent player = caught[i];
                Vector3 feet = player.transform.position;
                if (!TundraBossKit.InCone(origin, way, gustAngle, gustRange, feet) || Vector3.Dot(feet - origin, way) < 0f) continue;
                if (Mathf.Abs(feet.y - origin.y) > 9f || Sheltered(origin, player) || !HasLineOfFire(chest, player)) continue;
                Vector3 push = TundraBossKit.PlanarDirection(transform.position, feet, way);
                HitPlayer(player, baseDamage * gustDamage, origin, 0f);
                TundraBossKit.Knock(player, push * gustPush + Vector3.up * 3.5f);
            }
            for (int i = crystals.Count - 1; i >= 0; i--)
            {
                GeodeCrystalState crystal = crystals[i];
                if (crystal.kind == spireKind || !TundraBossKit.InCone(origin, way, gustAngle + 10f, gustRange, crystal.position)) continue;
                HurtCrystalAt(i, beat == 2 ? 999f : 26f);
            }
            PlaySound(SfxId.DragonWing, chest, 1f, 0.8f + beat * 0.06f);
            PlayFx(fxGust, Ground(transform.position + way * 5f), 1.7f, way);
            ShakePlayers(origin, 45f, 0.35f);
        }

        bool Sheltered(Vector3 origin, PlayerAgent player)
        {
            Vector3 feet = player.transform.position;
            float range = PlanarDistance(origin, feet);
            for (int i = 0; i < crystals.Count; i++)
            {
                GeodeCrystalState crystal = crystals[i];
                float away = PlanarDistance(origin, crystal.position);
                if (away > range + 0.5f || PlanarDistance(crystal.position, feet) > 9f) continue;
                if (TundraBossKit.SegmentDistance(crystal.position, origin, feet) < (crystal.kind < sproutKind ? 1.75f : crystal.kind == sproutKind ? 1f : 3f)) return true;
            }
            return false;
        }

        IEnumerator Rest(float seconds, float enragedSeconds)
        {
            SetAct(DragonAct.Tired);
            yield return Recover(seconds, enragedSeconds);
        }

        Vector3 Keep(Vector3 position) => Ground(ClampToLeash(TundraBossKit.Bounded(position)));

        protected override IEnumerator Ravage(Vector3 point)
        {
            if (flying) yield return Touchdown(point);
            yield return base.Ravage(point);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BreathRpc(Vector3[] points, float windup, float pace) => BeginBreath(points, windup, pace);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void GustRpc(Vector3 origin, Vector3 way, float windup) => BeginGust(origin, way, windup);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void StalactiteRpc(Vector3 point, float delay, float drop) => BeginStalactite(point, delay, drop);
    }
}
