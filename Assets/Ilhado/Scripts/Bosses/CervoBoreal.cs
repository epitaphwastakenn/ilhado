using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum CervoAction : byte
    {
        Idle,
        Walk,
        DashWindup,
        Dash,
        Brake,
        CurtainWindup,
        Curtain,
        StompWindup,
        Stomp,
        Channel,
        CrownWindup,
        Crown,
        Recover,
        Rear,
        Bellow
    }

    public partial class CervoBoreal : BossBase
    {
        struct Echo
        {
            public Vector3 from;
            public Vector3 to;
            public float start;
            public float seconds;
        }

        const int fxImpact = 0;
        const int fxStomp = 1;
        const int fxFlare = 2;
        const int fxRod = 3;
        const string moveEcho = "eco";
        const string moveCurtain = "cortinas";
        const string moveRods = "hastes";
        const string moveCrown = "coroa";
        const int maxRods = 6;

        public StagBody body;
        public StagLook look;
        public Vector3 headOffset = new Vector3(0f, 0.2f, 0.7f);
        public Color auroraColor = new Color(0.3f, 1f, 0.66f, 1f);
        public Color echoColor = new Color(0.72f, 0.3f, 1f, 1f);
        public Color boltColor = new Color(0.55f, 1f, 0.86f, 1f);
        public float strollRange = 17f;
        public float dashWindup = 1.5f;
        public float chainWindup = 1.3f;
        public float dashSpeed = 30f;
        public float dashMin = 22f;
        public float dashMax = 46f;
        public float dashOvershoot = 13f;
        public float dashWidth = 6.4f;
        public float dashDamage = 1.1f;
        public float dashPush = 9f;
        public float echoDelay = 1.4f;
        public float echoGap = 0.55f;
        public float echoDamage = 0.75f;
        public float curtainWindup = 1.6f;
        public float curtainWarn = 1.7f;
        public float curtainDepart = 21f;
        public float curtainSpeed = 6.2f;
        public float curtainHalf = 23f;
        public float curtainGap = 2.6f;
        public float curtainSlide = 1.3f;
        public float curtainStagger = 1.9f;
        public float curtainDamage = 0.85f;
        public float curtainCooldown = 15f;
        public float rodRadius = 1.7f;
        public float rodRing = 8.5f;
        public float rodWindup = 1.15f;
        public float rodDamage = 0.5f;
        public float boltWidth = 1.5f;
        public float boltWarn = 1.2f;
        public float boltDamage = 0.7f;
        public float rodCooldown = 9f;
        public float crownWarn = 2.4f;
        public float crownFirst = 5.2f;
        public float crownSecond = 4.6f;
        public float crownSpin = 23f;
        public float crownNear = 3.2f;
        public float crownFar = 31f;
        public float crownWide = 1.1f;
        public float crownDamage = 0.8f;
        public float crownCooldown = 30f;
        public int crownArms = 5;

        public NetworkVariable<double> crownStart = new NetworkVariable<double>(-1d);
        public NetworkVariable<Vector4> crownPlan = new NetworkVariable<Vector4>();
        public NetworkVariable<Vector3> crownCenter = new NetworkVariable<Vector3>();

        [System.NonSerialized] public string demand;

        readonly List<PlayerAgent> nearby = new List<PlayerAgent>();
        readonly List<Echo> echoes = new List<Echo>(4);
        readonly List<StagWall> walls = new List<StagWall>(4);
        readonly Vector3[] rodPlaces = new Vector3[maxRods];
        bool introduced;
        bool enraged;
        float nextCurtain;
        float nextRods;
        float nextCrown;
        float busyUntil;
        float side = 1f;

        double NetTime() => NetworkManager != null && NetworkManager.IsListening ? NetworkManager.ServerTime.Time : Time.timeAsDouble;

        protected override RavagePose ravagePose => new RavagePose((byte)CervoAction.StompWindup, (byte)CervoAction.Stomp, fxStomp, 1.8f, SfxId.IceCrack);

        protected override bool growsFootprint => false;

        protected override bool Blinks(Renderer part) => look == null || part == look.body || part == look.horns;

        void SetAction(CervoAction value) => SetAnimState((byte)value);

        protected override IEnumerator ServerBrain()
        {
            if (!introduced)
            {
                introduced = true;
                nextCurtain = Time.time + 7f;
                nextRods = Time.time + 2f;
            }
            if (inPhaseTwo && !enraged && walls.Count == 0 && Time.time >= busyUntil)
            {
                yield return Enrage();
                yield break;
            }
            PlayerAgent prey = target;
            if (prey == null || !prey.isAlive) yield break;
            if (!string.IsNullOrEmpty(demand))
            {
                string asked = demand;
                demand = null;
                if (asked == moveEcho) yield return EchoCharge(prey);
                else if (asked == moveCurtain) yield return Curtains(prey);
                else if (asked == moveRods) yield return Rods(prey);
                else if (asked == moveCrown) yield return Crown();
                else yield return Wait(0.4f);
                yield break;
            }
            if (Time.time < busyUntil || inPhaseTwo && !enraged)
            {
                yield return Stroll(prey, Mathf.Clamp(busyUntil - Time.time, 0.2f, 1.2f));
                yield break;
            }
            float distance = DistanceToTarget();
            float echoWeight = Fresh(moveEcho, distance >= 9f && distance <= dashMax ? 3f : 0.7f);
            float curtainWeight = Time.time >= nextCurtain ? Fresh(moveCurtain, 2.8f) : 0f;
            float rodWeight = Time.time >= nextRods && distance < 38f ? Fresh(moveRods, 2.6f) : 0f;
            float crownWeight = enraged && Time.time >= nextCrown && distance < crownFar - 3f ? Fresh(moveCrown, 4f) : 0f;
            float roll = Random.value * (echoWeight + curtainWeight + rodWeight + crownWeight + 0.6f);
            if ((roll -= echoWeight) < 0f) yield return EchoCharge(prey);
            else if ((roll -= curtainWeight) < 0f) yield return Curtains(prey);
            else if ((roll -= rodWeight) < 0f) yield return Rods(prey);
            else if ((roll -= crownWeight) < 0f) yield return Crown();
            yield return Stroll(prey, enraged ? Random.Range(0.5f, 1f) : Random.Range(0.9f, 1.8f));
        }

        IEnumerator Enrage()
        {
            enraged = true;
            SetAction(CervoAction.Rear);
            PlaySound(SfxId.StagCall, transform.position + Vector3.up * 11f, 1f, 0.72f);
            yield return Wait(1.35f);
            if (!isAlive) yield break;
            Roar();
            PlayFx(fxFlare, transform.position + Vector3.up * 9f, 1.6f);
            yield return Wait(0.75f);
            SetAction(CervoAction.Stomp);
            PlayFx(fxStomp, transform.position + forward * 2f, 2f);
            ShakePlayers(transform.position, 60f, 0.6f);
            yield return Wait(0.6f);
            yield return Crown();
        }

        IEnumerator Stroll(PlayerAgent prey, float seconds)
        {
            if (!enraged && Random.value < 0.25f && DistanceToTarget() < 26f)
            {
                SetAction(CervoAction.Idle);
                yield return WaitFacingTarget(Mathf.Min(seconds, 1.3f), 0.7f);
                yield break;
            }
            SetAction(CervoAction.Walk);
            if (Random.value < 0.3f) side = -side;
            float timer = 0f;
            while (isAlive && IsValidTarget(prey) && timer < seconds)
            {
                Vector3 offset = TundraBossKit.Planar(transform.position - prey.transform.position);
                Vector3 radial = offset.sqrMagnitude > 0.01f ? offset.normalized : -forward;
                Vector3 tangent = Vector3.Cross(Vector3.up, radial) * side;
                float error = Mathf.Clamp((offset.magnitude - strollRange) / 8f, -1f, 1f);
                Vector3 desired = tangent * (1f - Mathf.Abs(error) * 0.6f) - radial * error;
                float hurry = offset.magnitude > 32f ? 1.5f : enraged ? 0.85f : 0.68f;
                MoveTowards(transform.position + desired.normalized * 10f, hurry, Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }
            SetAction(CervoAction.Idle);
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

        Vector3 Keep(Vector3 position) => Ground(ClampToLeash(TundraBossKit.Bounded(position)));

        IEnumerator EchoCharge(PlayerAgent prey)
        {
            BeginMove(moveEcho);
            echoes.Clear();
            int runs = enraged ? 2 : 1;
            for (int run = 0; run < runs && isAlive; run++)
            {
                if (run > 0 && (prey == null || !prey.isAlive)) break;
                yield return Dash(prey, Mathf.Max(run == 0 ? dashWindup : chainWindup, LineEscape(dashWidth)));
            }
            if (!isAlive) yield break;
            float now = Time.time;
            float free = now + echoDelay;
            for (int i = 0; i < echoes.Count; i++) free = Haunt(echoes[i], Mathf.Max(free, now + echoDelay));
            for (int i = 0; i < echoes.Count; i++) free = Haunt(echoes[i], free);
            busyUntil = free - 0.9f;
            SetAction(CervoAction.Recover);
            yield return Recover(2.4f, 1.8f);
        }

        IEnumerator Dash(PlayerAgent prey, float windup)
        {
            Vector3 start = transform.position;
            Vector3 goal = TundraBossKit.Predict(prey, 0.35f, 3.5f);
            Vector3 aim = TundraBossKit.PlanarDirection(start, goal, forward);
            float length = Mathf.Clamp(TundraBossKit.PlanarDistance(start, goal) + dashOvershoot, dashMin, dashMax);
            Vector3 end = Keep(start + aim * length);
            aim = TundraBossKit.PlanarDirection(start, end, aim);
            float duration = Mathf.Max(0.25f, TundraBossKit.PlanarDistance(start, end) / dashSpeed);
            SetAction(CervoAction.DashWindup);
            TelegraphLine(start, end + aim * 3f, dashWidth, windup, telegraphColor, duration);
            yield return Turn(aim, windup, 2.6f);
            if (!isAlive) yield break;
            SetAction(CervoAction.Dash);
            SnapFace(transform.position + aim);
            PlaySound(SfxId.StagDash, start + Vector3.up * 5f, 1f, 0.9f);
            PlayFx(fxImpact, start, 1.1f, aim);
            var struck = new List<PlayerAgent>(4);
            float elapsed = 0f;
            bool crashed = false;
            BeginCharge();
            while (isAlive && elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float share = Mathf.Clamp01(elapsed / duration);
                if (!ChargeTo(Vector3.Lerp(start, end, share), RamDamage(0.8f)))
                {
                    crashed = true;
                    break;
                }
                Trample(transform.position, aim, struck, dashDamage);
                yield return null;
            }
            echoes.Add(new Echo { from = start, to = transform.position, seconds = Mathf.Max(0.3f, TundraBossKit.PlanarDistance(start, transform.position) / dashSpeed) });
            SetAction(CervoAction.Brake);
            PlayFx(fxImpact, transform.position + aim * 2f, crashed ? 1.9f : 1.3f, aim);
            ShakePlayers(transform.position, crashed ? 45f : 30f, crashed ? 0.6f : 0.35f);
            yield return Wait(0.5f);
        }

        void Trample(Vector3 place, Vector3 aim, List<PlayerAgent> struck, float factor)
        {
            Vector3 nose = place + aim * 4.5f;
            Vector3 rump = place - aim * 3f;
            TundraBossKit.CollectPlayers(place, 12f, nearby);
            for (int i = 0; i < nearby.Count; i++)
            {
                PlayerAgent player = nearby[i];
                Vector3 feet = player.transform.position;
                if (struck.Contains(player) || TundraBossKit.SegmentDistance(feet, rump, nose) > dashWidth * 0.5f || Mathf.Abs(feet.y - place.y) > 4.5f) continue;
                struck.Add(player);
                Vector3 along = rump + aim * Mathf.Clamp(Vector3.Dot(TundraBossKit.Planar(feet - rump), aim), 0f, 7.5f);
                HitPlayer(player, baseDamage * factor, new Vector3(along.x, feet.y, along.z), dashPush);
            }
        }

        float Haunt(Echo echo, float start)
        {
            float wait = start - Time.time;
            GhostRpc(echo.from, echo.to, NetTime() + wait, echo.seconds);
            StartCoroutine(HauntRoutine(echo, wait));
            return start + echo.seconds + echoGap;
        }

        IEnumerator HauntRoutine(Echo echo, float wait)
        {
            Vector3 aim = TundraBossKit.PlanarDirection(echo.from, echo.to, Vector3.forward);
            float warn = Mathf.Max(echoDelay, LineEscape(dashWidth));
            if (wait > warn) yield return new WaitForSeconds(wait - warn);
            if (!isAlive) yield break;
            float left = Mathf.Min(wait, warn);
            TelegraphLine(echo.from, echo.to + aim * 3f, dashWidth, left, echoColor, echo.seconds);
            yield return new WaitForSeconds(left);
            var struck = new List<PlayerAgent>(4);
            float elapsed = 0f;
            while (isAlive && elapsed < echo.seconds)
            {
                elapsed += Time.deltaTime;
                Vector3 place = Vector3.Lerp(echo.from, echo.to, Mathf.Clamp01(elapsed / echo.seconds));
                place.y = GroundHeight(place);
                Trample(place, aim, struck, echoDamage);
                yield return null;
            }
        }

        IEnumerator Curtains(PlayerAgent prey)
        {
            BeginMove(moveCurtain);
            SetAction(CervoAction.CurtainWindup);
            yield return WaitFacingTarget(curtainWindup * 0.55f, 0.8f);
            if (!isAlive) yield break;
            PlayFx(fxFlare, transform.position + Vector3.up * 13f, 1.4f);
            Vector3 middle = Keep(TundraBossKit.Predict(prey, 0.5f, 3f));
            Vector3 way = TundraBossKit.PlanarDirection(transform.position, middle, forward);
            float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg + 90f + Random.Range(-18f, 18f);
            double start = NetTime() + curtainWarn;
            float leave = (curtainDepart * 2f + 2f) / curtainSpeed;
            Raise(middle, yaw, start);
            Raise(middle, yaw + 180f, start + curtainStagger);
            float last = curtainStagger;
            if (enraged)
            {
                Raise(middle, yaw + 90f, start + curtainStagger * 2.1f);
                Raise(middle, yaw + 270f, start + curtainStagger * 3.1f);
                last = curtainStagger * 3.1f;
            }
            busyUntil = Time.time + curtainWarn + last + leave * 0.62f;
            yield return Wait(curtainWindup * 0.45f);
            SetAction(CervoAction.Curtain);
            yield return Wait(2.2f);
            SetAction(CervoAction.Recover);
            yield return Recover(2.6f, 1.9f);
            nextCurtain = Time.time + curtainCooldown;
        }

        void Raise(Vector3 middle, float yaw, double start)
        {
            float slide = curtainSlide * (Random.value < 0.5f ? -1f : 1f);
            float half = curtainDepart / curtainSpeed;
            float shift = Random.Range(4.6f, 8.2f) * (Random.value < 0.5f ? -1f : 1f) - slide * half;
            var wall = new StagWall
            {
                center = middle,
                yaw = yaw,
                depart = curtainDepart,
                speed = curtainSpeed,
                half = curtainHalf,
                gaps = new Vector3(shift - 13f, shift, shift + 13f),
                gapHalf = curtainGap,
                slide = slide,
                warn = curtainWarn,
                start = start
            };
            CurtainRpc(wall);
            StartCoroutine(CurtainRoutine(wall));
        }

        IEnumerator CurtainRoutine(StagWall wall)
        {
            walls.Add(wall);
            var struck = new List<PlayerAgent>(4);
            Vector3 heading = wall.heading;
            Vector3 across = wall.across;
            float before = -wall.depart;
            while (isAlive)
            {
                float time = (float)(NetTime() - wall.start);
                if (time > wall.travel) break;
                if (time > 0f)
                {
                    float place = wall.Place(time);
                    for (int i = 0; i < Game.players.Count; i++)
                    {
                        PlayerAgent player = Game.players[i];
                        if (player == null || !player.isAlive || struck.Contains(player)) continue;
                        Vector3 feet = player.transform.position;
                        Vector3 offset = feet - wall.center;
                        float ahead = offset.x * heading.x + offset.z * heading.z;
                        if (ahead < before - 0.5f || ahead > place + 0.5f) continue;
                        if (feet.y > GroundHeight(feet) + 9f) continue;
                        if (wall.Open(offset.x * across.x + offset.z * across.z, time, 0f)) continue;
                        struck.Add(player);
                        HitPlayer(player, baseDamage * curtainDamage, feet - heading, 6f);
                    }
                    before = place;
                }
                yield return null;
            }
            walls.RemoveAll(item => item.start == wall.start && item.yaw == wall.yaw);
        }

        IEnumerator Rods(PlayerAgent prey)
        {
            BeginMove(moveRods);
            int count = enraged ? 6 : 5;
            float ring = enraged ? rodRing + 1.2f : rodRing;
            float windup = Mathf.Max(rodWindup, CircleEscape(rodRadius));
            float turn = Random.Range(0f, 360f);
            Vector3 middle = Keep(TundraBossKit.Predict(prey, 0.4f, 2.5f) + TundraBossKit.Rotate(Vector3.forward, turn * 1.7f) * Random.Range(2.8f, 4.4f));
            for (int i = 0; i < count; i++)
            {
                rodPlaces[i] = Keep(middle + TundraBossKit.Rotate(Vector3.forward, turn + i * 360f / count) * ring);
                TelegraphCircle(rodPlaces[i], rodRadius, windup);
            }
            int rounds = enraged ? 3 : 2;
            float roundTime = Mathf.Max(boltWarn, LineEscape(boltWidth)) + 0.75f;
            SetAction(CervoAction.StompWindup);
            RodsRpc(CopyRods(count), windup, 0.35f + rounds * roundTime + 0.25f);
            yield return WaitFacingTarget(windup - 0.12f, 1.2f);
            if (!isAlive) yield break;
            SetAction(CervoAction.Stomp);
            yield return Wait(0.12f);
            PlayFx(fxStomp, transform.position + forward * 2.4f - transform.right * 0.8f, 1.2f);
            PlaySound(SfxId.IceCrack, transform.position, 1f, 0.55f);
            for (int i = 0; i < count; i++) DamageCircle(rodPlaces[i], rodRadius, baseDamage * rodDamage, true, 7f);
            yield return Wait(0.35f);
            SetAction(CervoAction.Channel);
            for (int round = 0; round < rounds && isAlive; round++) yield return Discharge(count, round, roundTime);
            if (!isAlive) yield break;
            SetAction(CervoAction.Recover);
            yield return Recover(2.2f, 1.6f);
            nextRods = Time.time + rodCooldown;
        }

        Vector3[] CopyRods(int count)
        {
            var copy = new Vector3[count];
            System.Array.Copy(rodPlaces, copy, count);
            return copy;
        }

        static int Links(int count, int round) => round == 2 ? count / 2 + count : count;

        static void Link(int count, int round, int index, out int a, out int b)
        {
            if (round == 0)
            {
                a = index;
                b = (index + 1) % count;
                return;
            }
            if (round == 1)
            {
                a = index;
                b = (index + 2) % count;
                return;
            }
            if (index < count / 2)
            {
                a = index;
                b = (index + count / 2) % count;
                return;
            }
            a = index - count / 2;
            b = (a + 1) % count;
        }

        IEnumerator Discharge(int count, int round, float roundTime)
        {
            float warn = roundTime - 0.75f;
            int links = Links(count, round);
            for (int i = 0; i < links; i++)
            {
                Link(count, round, i, out int a, out int b);
                TelegraphLine(rodPlaces[a], rodPlaces[b], boltWidth, warn, telegraphColor, 0.12f);
            }
            DischargeRpc((byte)count, (byte)round, warn);
            yield return Wait(warn);
            if (!isAlive) yield break;
            for (int i = 0; i < links; i++)
            {
                Link(count, round, i, out int a, out int b);
                DamageLine(rodPlaces[a], rodPlaces[b], boltWidth, baseDamage * boltDamage, true, 5f);
            }
            ShakePlayers(rodPlaces[0], 28f, 0.25f);
            yield return Wait(0.75f);
        }

        IEnumerator Crown()
        {
            BeginMove(moveCrown);
            var plan = new StagReign { angle = Random.Range(0f, 360f), spin = crownSpin * (Random.value < 0.5f ? -1f : 1f), first = crownFirst, second = crownSecond };
            SetAction(CervoAction.CrownWindup);
            crownCenter.Value = Ground(transform.position);
            crownPlan.Value = plan.packed;
            double start = NetTime() + crownWarn;
            crownStart.Value = start;
            PlaySound(SfxId.StagAurora, transform.position + Vector3.up * 14f, 1f, 0.6f);
            yield return Wait(crownWarn);
            if (!isAlive) yield break;
            SetAction(CervoAction.Crown);
            PlayFx(fxFlare, transform.position + Vector3.up * 14f, 2.2f);
            ShakePlayers(transform.position, 50f, 0.3f);
            Vector3 middle = crownCenter.Value;
            while (isAlive)
            {
                float time = (float)(NetTime() - start);
                if (time >= plan.seconds) break;
                Reap(middle, plan.Angle(time));
                yield return null;
            }
            crownStart.Value = -1d;
            nextCrown = Time.time + crownCooldown;
            SetAction(CervoAction.Recover);
            yield return Recover(3f, 2.4f);
        }

        void Reap(Vector3 middle, float angle)
        {
            float sector = 360f / crownArms;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.isAlive || InGrace(player)) continue;
                Vector3 offset = TundraBossKit.Planar(player.transform.position - middle);
                float distance = offset.magnitude;
                if (distance < crownNear || distance > crownFar || player.transform.position.y > middle.y + 11f) continue;
                float at = Mathf.Repeat(Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg - angle + sector * 0.5f, sector) - sector * 0.5f;
                if (Mathf.Abs(at) > 60f || Mathf.Abs(Mathf.Sin(at * Mathf.Deg2Rad)) * distance > crownWide + 0.35f) continue;
                Vector3 push = Vector3.Cross(Vector3.up, offset.normalized) * Mathf.Sign(at == 0f ? 1f : at);
                HitPlayer(player, baseDamage * crownDamage, player.transform.position - push, 6f);
            }
        }

        protected override void OnBrainFault()
        {
            base.OnBrainFault();
            crownStart.Value = -1d;
        }

        protected override void OnDied(string killerName) => crownStart.Value = -1d;

        public bool SafeStep(Vector3 feet, out Vector3 move)
        {
            move = Vector3.zero;
            float now = (float)NetTime();
            if (crownStart.Value > 0d)
            {
                var plan = new StagReign(crownPlan.Value);
                float time = (float)(NetTime() - crownStart.Value);
                Vector3 offset = TundraBossKit.Planar(feet - crownCenter.Value);
                float sector = 360f / crownArms;
                float angle = plan.Angle(Mathf.Max(0f, time) + 0.25f);
                float at = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
                float middle = angle + (Mathf.Floor(Mathf.Repeat(at - angle, 360f) / sector) + 0.5f) * sector;
                float radius = Mathf.Clamp(offset.magnitude, 7f, 10f);
                Vector3 safe = crownCenter.Value + Quaternion.Euler(0f, middle, 0f) * Vector3.forward * radius;
                move = TundraBossKit.Planar(safe - feet);
                return true;
            }
            float soonest = float.MaxValue;
            for (int i = 0; i < walls.Count; i++)
            {
                StagWall wall = walls[i];
                float time = (float)(NetTime() - wall.start);
                Vector3 offset = feet - wall.center;
                float ahead = offset.x * wall.heading.x + offset.z * wall.heading.z;
                float arrive = (ahead + wall.depart) / wall.speed;
                if (arrive - time < -0.15f || arrive - time > soonest || Mathf.Abs(ahead) > wall.depart) continue;
                soonest = arrive - time;
                float across = offset.x * wall.across.x + offset.z * wall.across.z;
                move = wall.across * (wall.NearestGap(across, Mathf.Max(0f, arrive)) - across);
            }
            return soonest < 6f && now > 0f;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void GhostRpc(Vector3 from, Vector3 to, double start, float seconds)
        {
            StagFx library = StagFx.instance;
            if (library == null || library.ghost == null || !BossFx.canRender) return;
            StagGhost ghost = Pools.Spawn(library.ghost, from, Quaternion.identity);
            if (ghost != null) ghost.Run(from, to, (float)(start - NetTime()), seconds);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void CurtainRpc(StagWall wall)
        {
            StagFx library = StagFx.instance;
            if (library == null || library.curtain == null || !BossFx.canRender) return;
            StagCurtain curtain = Pools.Spawn(library.curtain, wall.center, Quaternion.identity);
            if (curtain != null) curtain.Launch(wall, (float)(NetTime() - wall.start));
        }
    }
}
