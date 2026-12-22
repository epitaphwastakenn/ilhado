using System.Collections;
using System.Collections.Generic;
using Unity.Netcode.Components;
using UnityEngine;

namespace Ilhado
{
    public class VermeAreia : BossBase
    {
        public const int fxSand = 0;
        public const int fxEruption = 1;
        public const int fxSpit = 2;
        public const int fxFury = 3;
        public const int fxDeath = 4;
        public const int fxCount = 5;

        const byte stateTunnel = 2;
        const byte stateRumble = 3;
        const byte stateErupt = 4;
        const byte stateLeapWarn = 5;
        const byte stateLeap = 6;
        const byte stateRise = 7;
        const byte stateRear = 8;
        const byte stateSpit = 9;
        const byte stateDive = 10;
        const byte stateFury = 11;
        const float trailStep = 0.3f;
        const float spitAngle = 36f;
        const float spitRange = 28f;
        const float neckTurn = 32f;
        const float lowestLook = 0.42f;
        const string moveErupt = "erupcao";
        const string moveLeap = "mergulho";
        const string moveSpit = "cuspe";

        public Transform head;
        public Transform[] jaws = new Transform[0];
        public Transform[] segments = new Transform[0];
        public Transform dune;
        public Transform[] sprays = new Transform[0];
        public GameObject furyGlow;
        public Color sandColor = new Color(0.95f, 0.72f, 0.35f, 1f);
        public float neckGap = 2.4f;
        public float spacing = 1.8f;
        public float depth = 10f;
        public float tunnelSpeed = 13f;
        public float tunnelTurn = 140f;
        public float eruptRadius = 6f;
        public float riseHeight = 16f;
        public float leapWidth = 7f;
        public float leapLength = 34f;
        public float standHeight = 12f;
        public float spitSpeed = 30f;
        public float spitGravity = 1f;

        readonly List<Vector3> trail = new List<Vector3>();
        readonly List<Quaternion> jawRest = new List<Quaternion>();
        readonly Vector3[] neck = new Vector3[16];
        NetworkTransform mover;
        Vector3 heading = Vector3.forward;
        Vector3 introPoint;
        bool enraged;
        bool primed;
        bool introBurst;
        float spitReady;
        float leapReady;
        float jawOpen;
        float rearBlend;
        float idleHeight;

        bool fury => inPhaseTwo;
        float bodyLength => neckGap + Mathf.Max(0, segments.Length - 1) * spacing + 2f;
        float girth => Mathf.Max(2f, radius * 0.85f);

        protected override bool ownsHeight => true;

        protected override void OnBossSpawned()
        {
            Vector3 flat = DesertBossKit.Planar(transform.forward);
            heading = flat.sqrMagnitude > 0.01f ? flat.normalized : Vector3.forward;
            if (!IsServer) return;
            introPoint = OpenGround(transform.position, girth, standHeight + 3f);
            transform.position = introPoint + Vector3.down * depth;
        }

        protected override void AnimateIntro(float progress)
        {
            if (rig != null)
            {
                rig.localPosition = Vector3.zero;
                rig.localRotation = Quaternion.identity;
            }
            if (!IsServer) return;
            if (!introBurst && progress > 0.05f)
            {
                introBurst = true;
                PlayFx(fxEruption, introPoint, 2.4f);
                PlaySound(SfxId.BossSlam, introPoint, 1f, 0.6f);
                ImpactWorld(introPoint, eruptRadius * 0.6f, 0.6f);
            }
            float eased = 1f - (1f - progress) * (1f - progress);
            transform.position = introPoint + Vector3.up * Mathf.Lerp(-depth, standHeight, eased);
        }

        protected override IEnumerator Ravage(Vector3 point)
        {
            Vector3 spot = OpenGround(point, girth * 1.6f, riseHeight + 3f);
            if (PlanarDistance(spot, point) > 14f) spot = Ground(point);
            float strikeAt = Time.time + Mathf.Max(1.6f, CircleEscape(eruptRadius));
            SetAnimState(stateRumble);
            TelegraphCircle(spot, eruptRadius, strikeAt - Time.time, telegraphColor);
            ShakePlayers(spot, 34f, 0.4f);
            PlaySound(SfxId.Burrow, spot, 1f, 0.7f);
            yield return Tunnel(null, spot, strikeAt - Time.time, Pace() * 1.6f);
            while (Time.time < strikeAt && isAlive) yield return null;
            if (isAlive) yield return Erupt(spot);
        }

        protected override IEnumerator ServerBrain()
        {
            if (!primed)
            {
                primed = true;
                float now = Time.time;
                spitReady = now + 5f;
                leapReady = now + 9f;
            }
            if (transform.position.y > GroundHeight(transform.position) + 2f)
            {
                yield return Dive(transform.position, 1.1f);
                yield break;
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
            float leapWeight = now >= leapReady ? Fresh(moveLeap, 3f) : 0f;
            float spitWeight = now >= spitReady ? Fresh(moveSpit, 3f) : 0f;
            float eruptWeight = Fresh(moveErupt, 2f);
            float roll = Random.value * (leapWeight + spitWeight + eruptWeight);
            if ((roll -= leapWeight) < 0f) return LeapAttack(prey);
            if ((roll -= spitWeight) < 0f || eruptWeight <= 0f) return SpitAttack(prey);
            return EruptAttack(prey);
        }

        IEnumerator Enrage()
        {
            Vector3 spot = Surface(transform.position, standHeight + 3f);
            ImpactWorld(spot, girth, 0.6f);
            SetAnimState(stateRise);
            PlayFx(fxEruption, spot, 1.5f);
            PlaySound(SfxId.Burrow, spot, 1f, 0.6f);
            Vector3 top = spot + Vector3.up * standHeight;
            yield return Move(transform.position, top, 1f);
            Roar();
            SetAnimState(stateFury);
            PlayFx(fxFury, top, 2.5f);
            ShakePlayers(spot, 70f, 0.65f);
            yield return Wait(2.2f);
            yield return Dive(top, 1.1f);
            spitReady = Time.time + 2f;
        }

        IEnumerator EruptAttack(PlayerAgent prey)
        {
            BeginMove(moveErupt);
            yield return Tunnel(prey, transform.position, 3.2f, Pace());
            if (!isAlive) yield break;
            if (!IsValidTarget(prey)) prey = target;
            if (prey == null) yield break;
            Vector3 point = OpenGround(DesertBossKit.Predict(prey, 0.3f, 3f), girth * 1.6f, riseHeight + 3f);
            float strikeAt = Time.time + Mathf.Max(1.4f, CircleEscape(eruptRadius));
            SetAnimState(stateRumble);
            TelegraphCircle(point, eruptRadius, strikeAt - Time.time, telegraphColor);
            ShakePlayers(point, 28f, 0.4f);
            PlaySound(SfxId.Burrow, point, 1f, 0.7f);
            yield return Tunnel(null, point, strikeAt - Time.time, Pace() * 2.2f);
            while (Time.time < strikeAt && isAlive) yield return null;
            if (isAlive) yield return Erupt(point);
        }

        IEnumerator Erupt(Vector3 point)
        {
            Vector3 ground = point;
            ground.y = GroundHeight(point);
            Vector3 below = ground + Vector3.down * depth;
            SetAnimState(stateErupt);
            if (PlanarDistance(transform.position, ground) > 3f) Place(below);
            ImpactWorld(ground, eruptRadius * 0.75f, 1f);
            DamageCircle(ground, eruptRadius, Hit(1.15f), true, 10f);
            PlayFx(fxEruption, ground, eruptRadius / 4f);
            ShakePlayers(ground, 48f, 0.75f);
            PlaySound(SfxId.BossSlam, ground, 1f, 0.7f);
            Vector3 top = ground + Vector3.up * riseHeight;
            yield return Move(transform.position, top, 0.6f);
            SetAnimState(stateRear);
            yield return Recover(2.4f, 1.7f);
            if (!isAlive) yield break;
            SetAnimState(stateErupt);
            Vector3 away = DesertBossKit.PlanarDirection(ground, arena + DesertBossKit.Rotate(Vector3.forward, Random.Range(0f, 360f)) * 8f, heading);
            heading = away;
            Vector3 land = OpenGround(ground + away * 17f, girth, 6f);
            Vector3 control = top + away * 8f + Vector3.up * 5f;
            control.y = ClearControl(top, land + Vector3.down * depth, control.y);
            yield return Curve(top, control, land + Vector3.down * depth, 1.6f);
            if (!isAlive) yield break;
            ImpactWorld(land, girth, 0.5f);
            PlayFx(fxSand, land, 2.2f);
            PlaySound(SfxId.Burrow, land, 0.8f, 0.9f);
            yield return Tunnel(null, land + away * 14f, 0.9f, Pace());
        }

        IEnumerator LeapAttack(PlayerAgent prey)
        {
            BeginMove(moveLeap);
            Vector3 through = ClampToLeash(prey.transform.position);
            Vector3 direction = DesertBossKit.PlanarDirection(transform.position, through, heading);
            float half = leapLength * 0.5f;
            Vector3 a = OpenGround(through - direction * half, girth, 8f);
            Vector3 b = OpenGround(through + direction * half, girth, 8f);
            yield return Tunnel(null, a, 2.6f, Pace() * 1.6f);
            if (!isAlive) yield break;
            a = Surface(transform.position, 8f);
            Vector3 groundB = b;
            float warn = Mathf.Max(1.5f, LineEscape(leapWidth));
            float duration = enraged ? 1.8f : 2f;
            Vector3 middle = (a + groundB) * 0.5f;
            Vector3 cap = DesertBossKit.PlanarDirection(a, groundB, heading) * (leapWidth * 0.5f);
            SetAnimState(stateLeapWarn);
            TelegraphLine(a - cap, middle, leapWidth, warn, telegraphColor, duration * 0.5f);
            TelegraphLine(middle, groundB + cap, leapWidth, warn + duration * 0.5f, telegraphColor, duration * 0.5f);
            ShakePlayers(a, 30f, 0.4f);
            PlaySound(SfxId.Burrow, a, 1f, 0.55f);
            yield return Wait(warn);
            if (!isAlive) yield break;
            SetAnimState(stateLeap);
            ImpactWorld(a, girth, 0.8f);
            DamageCircle(a, leapWidth * 0.5f, Hit(1f), true, 6f);
            PlayFx(fxEruption, a, 1.3f);
            PlaySound(SfxId.Whoosh, a, 1f, 0.4f);
            ShakePlayers(a, 40f, 0.55f);
            Vector3 control = middle + Vector3.up * (enraged ? 13f : 11f);
            Vector3 start = transform.position;
            Vector3 end = groundB + Vector3.down * depth;
            control.y = ClearControl(start, end, control.y);
            FellAlong(a, middle, leapWidth * 0.5f);
            float time = 0f;
            bool halfway = false;
            while (time < duration && isAlive)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);
                transform.position = DesertBossKit.Bezier(start, control, end, t);
                if (!halfway && t >= 0.5f)
                {
                    halfway = true;
                    DamageLine(a, middle, leapWidth, Hit(1.1f), true, 8f);
                    PlayFx(fxSand, middle, 2.2f);
                    FellAlong(middle, groundB, leapWidth * 0.5f);
                }
                yield return null;
            }
            if (!isAlive) yield break;
            DamageLine(middle, groundB, leapWidth, Hit(1.1f), true, 8f);
            ImpactWorld(groundB, girth, 1f);
            DamageCircle(groundB, leapWidth * 0.5f, Hit(1.1f), true, 8f);
            PlayFx(fxEruption, groundB, 1.4f);
            ShakePlayers(groundB, 45f, 0.65f);
            PlaySound(SfxId.BossSlam, groundB, 1f, 0.9f);
            heading = direction;
            yield return Tunnel(null, b + direction * 6f, 0.8f, Pace());
            if (isAlive) yield return Rest();
            leapReady = Time.time + (enraged ? 9f : 13f);
        }

        IEnumerator Rest()
        {
            Vector3 spot = Surface(transform.position, standHeight + 3f);
            ImpactWorld(spot, girth, 0.6f);
            SetAnimState(stateRise);
            PlayFx(fxEruption, spot, 1f);
            PlaySound(SfxId.Burrow, spot, 0.9f, 0.9f);
            Vector3 top = spot + Vector3.up * standHeight;
            yield return Move(transform.position, top, 0.8f);
            if (!isAlive) yield break;
            SetAnimState(stateRear);
            yield return Recover(2.4f, 1.7f);
            if (isAlive) yield return Dive(top, 1.1f);
        }

        IEnumerator SpitAttack(PlayerAgent prey)
        {
            BeginMove(moveSpit);
            Vector3 from = DesertBossKit.PlanarDirection(prey.transform.position, transform.position, -heading);
            Vector3 spot = OpenGround(prey.transform.position + from * 18f, girth * 2f, standHeight + 3f);
            yield return Tunnel(null, spot, 3f, Pace() * 1.3f);
            if (!isAlive) yield break;
            spot = Surface(transform.position, standHeight + 3f);
            ImpactWorld(spot, girth, 0.6f);
            SetAnimState(stateRise);
            PlayFx(fxEruption, spot, 1.1f);
            PlaySound(SfxId.Burrow, spot, 1f, 0.9f);
            ShakePlayers(spot, 30f, 0.35f);
            Vector3 top = spot + Vector3.up * standHeight;
            yield return Move(transform.position, top, 0.9f);
            int volleys = enraged ? 2 : 1;
            for (int i = 0; i < volleys && isAlive; i++)
            {
                if (!IsValidTarget(prey)) prey = target;
                if (prey == null) break;
                SetAnimState(stateRear);
                Vector3 aim = DesertBossKit.Predict(prey, 0.2f, 2f);
                Vector3 direction = DesertBossKit.PlanarDirection(spot, aim, heading);
                heading = direction;
                float windup = Mathf.Max(1.3f, ConeEscape(spitAngle, spitRange));
                TelegraphCone(spot, direction, spitAngle, spitRange, windup, telegraphColor, 0.6f);
                PlaySound(SfxId.EnemyGrowl, top, 1f, 0.4f);
                yield return Wait(windup);
                if (!isAlive) yield break;
                SetAnimState(stateSpit);
                Vector3 mouth = top + direction * 2.6f + Vector3.down * 0.8f;
                var volley = new BossVolley
                {
                    origin = mouth,
                    direction = Lob(mouth, aim + Vector3.up, spitSpeed, spitGravity),
                    count = enraged ? 7 : 6,
                    spreadDegrees = 26f,
                    speed = spitSpeed,
                    damage = Hit(0.5f),
                    gravity = spitGravity,
                    color = sandColor,
                    size = 1.2f,
                    splashRadius = 1.6f,
                    lifetime = 4f,
                    knockback = 3f
                };
                FireVolley(volley);
                PlayFx(fxSpit, mouth, 1.6f, direction);
                PlaySound(SfxId.Spit, mouth, 1f, 0.55f);
                yield return Wait(0.5f);
                SetAnimState(stateRear);
                yield return Recover(2f, 1.3f);
            }
            if (!isAlive) yield break;
            yield return Dive(top, 1.1f);
            spitReady = Time.time + (enraged ? 7f : 10f);
        }

        IEnumerator Dive(Vector3 top, float seconds)
        {
            SetAnimState(stateDive);
            Vector3 land = OpenGround(top + heading * 12f, girth, 6f);
            Vector3 control = top + heading * 6f + Vector3.up * 3f;
            control.y = ClearControl(transform.position, land + Vector3.down * depth, control.y);
            yield return Curve(transform.position, control, land + Vector3.down * depth, seconds);
            if (!isAlive) yield break;
            ImpactWorld(land, girth, 0.5f);
            PlayFx(fxSand, land, 2f);
            PlaySound(SfxId.Burrow, land, 0.8f, 0.9f);
            yield return Tunnel(null, land + heading * 12f, 0.8f, Pace());
        }

        IEnumerator Tunnel(PlayerAgent prey, Vector3 fallback, float seconds, float pace)
        {
            SetAnimState(stateTunnel);
            float time = 0f;
            while (time < seconds && isAlive)
            {
                float dt = Time.deltaTime;
                time += dt;
                Vector3 goal = IsValidTarget(prey) ? prey.transform.position : fallback;
                Vector3 here = transform.position;
                Vector3 offset = DesertBossKit.Planar(goal - here);
                float distance = offset.magnitude;
                float floor = GroundHeight(here) - depth;
                if (distance < 1.2f && Mathf.Abs(here.y - floor) < 0.5f) break;
                if (distance > 0.01f)
                {
                    float wanted = Vector3.SignedAngle(heading, offset, Vector3.up);
                    heading = DesertBossKit.Rotate(heading, Mathf.Clamp(wanted, -tunnelTurn * dt, tunnelTurn * dt)).normalized;
                }
                Vector3 next = ClampToLeash(here + heading * Mathf.Min(distance, pace * dt));
                Vector3 allowed = BurrowStep(here, next);
                if ((allowed - next).sqrMagnitude > 0.0001f) heading = DesertBossKit.Rotate(heading, tunnelTurn * dt * 1.5f).normalized;
                next = allowed;
                next.y = Mathf.MoveTowards(here.y, GroundHeight(next) - depth, Mathf.Max(pace, 12f) * dt);
                transform.position = next;
                yield return null;
            }
        }

        IEnumerator Move(Vector3 from, Vector3 to, float seconds)
        {
            float time = 0f;
            while (time < seconds && isAlive)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / seconds);
                transform.position = Vector3.LerpUnclamped(from, to, 1f - (1f - t) * (1f - t));
                yield return null;
            }
        }

        IEnumerator Curve(Vector3 from, Vector3 control, Vector3 to, float seconds)
        {
            float time = 0f;
            while (time < seconds && isAlive)
            {
                time += Time.deltaTime;
                transform.position = DesertBossKit.Bezier(from, control, to, Mathf.Clamp01(time / seconds));
                yield return null;
            }
        }

        Vector3 Surface(Vector3 position, float column)
        {
            Vector3 spot = OpenGround(position, girth * 2f, column);
            if (PlanarDistance(spot, position) > 0.5f) Place(spot + Vector3.down * depth);
            return spot;
        }

        float ClearControl(Vector3 start, Vector3 end, float controlHeight)
        {
            float wanted = controlHeight;
            float scan = Mathf.Max(start.y, end.y, controlHeight) + 30f;
            Vector3 side = Vector3.Cross(Vector3.up, DesertBossKit.PlanarDirection(start, end, heading)) * girth * 0.8f;
            for (int i = 2; i <= 19; i++)
            {
                float t = i / 20f;
                Vector3 point = Vector3.Lerp(start, end, t);
                float top = BossWorld.ObstacleTop(point, scan, GroundHeight(point));
                top = Mathf.Max(top, BossWorld.ObstacleTop(point + side, scan, GroundHeight(point + side)));
                top = Mathf.Max(top, BossWorld.ObstacleTop(point - side, scan, GroundHeight(point - side)));
                float weight = 2f * t * (1f - t);
                float need = (top + girth + 0.5f - (1f - t) * (1f - t) * start.y - t * t * end.y) / weight;
                wanted = Mathf.Max(wanted, need);
            }
            return Mathf.Min(wanted, controlHeight + 25f);
        }

        void Place(Vector3 position)
        {
            if (mover == null) mover = GetComponent<NetworkTransform>();
            if (mover != null && IsSpawned) mover.Teleport(position, transform.rotation, transform.localScale);
            else transform.position = position;
        }

        static Vector3 Lob(Vector3 from, Vector3 to, float speed, float gravityScale)
        {
            Vector3 flat = DesertBossKit.Planar(to - from);
            float distance = flat.magnitude;
            if (distance < 0.5f) return (to - from).normalized;
            float g = gravityAcceleration * Mathf.Max(0.01f, gravityScale);
            float height = to.y - from.y;
            float v2 = speed * speed;
            float root = v2 * v2 - g * (g * distance * distance + 2f * height * v2);
            float angle = root >= 0f ? Mathf.Atan((v2 - Mathf.Sqrt(root)) / (g * distance)) : 45f * Mathf.Deg2Rad;
            Vector3 direction = flat / distance;
            return (direction * Mathf.Cos(angle) + Vector3.up * Mathf.Sin(angle)).normalized;
        }

        float Pace() => tunnelSpeed * (enraged ? 1.3f : 1f);

        float Hit(float factor) => baseDamage * factor;

        protected override void OnIdle(bool returningHome)
        {
            SetAnimState(stateTunnel);
            Vector3 position = transform.position;
            position.y = Mathf.MoveTowards(idleHeight, GroundHeight(position) - depth, 14f * Time.deltaTime);
            transform.position = position;
        }

        protected override void OnDied(string killerName)
        {
            if (transform.position.y < GroundHeight(transform.position) + 1f) transform.position = Ground(transform.position) + Vector3.up * 1.6f;
        }

        protected override void ClientAnimate(float dt)
        {
            if (animState.Value == animDead) return;
            byte state = animState.Value;
            idleHeight = transform.position.y;
            RecordTrail(transform.position);
            bool standing = state == stateRear || state == stateSpit || state == stateFury || (state == stateRise && animStateTime > 0.7f) || (isIntro && introProgress > 0.8f);
            rearBlend = Mathf.MoveTowards(rearBlend, standing ? 1f : 0f, dt * 2.5f);
            AimHead(dt, false);
            PlaceSegments(0f);
            AnimateJaws(state, dt);
            AnimateDune();
            bool glowing = fury;
            if (furyGlow != null && furyGlow.activeSelf != glowing) furyGlow.SetActive(glowing);
        }

        protected override void AnimateDeath(float progress)
        {
            if (rig != null)
            {
                rig.localPosition = Vector3.zero;
                rig.localRotation = Quaternion.identity;
                rig.localScale = Vector3.one;
            }
            float dt = Time.deltaTime;
            if (IsServer)
            {
                Vector3 position = transform.position;
                float floor = GroundHeight(position) + 1.6f;
                if (Mathf.Abs(position.y - floor) > 0.01f) transform.position = new Vector3(position.x, Mathf.MoveTowards(position.y, floor, 14f * dt), position.z);
            }
            RecordTrail(transform.position);
            rearBlend = Mathf.MoveTowards(rearBlend, 0f, dt * 2f);
            PlaceSegments(Mathf.Min(1.4f, progress * 3f));
            AimHead(dt, true);
            AnimateJaws(animDead, dt);
            if (dune != null && dune.gameObject.activeSelf) dune.gameObject.SetActive(false);
            if (furyGlow != null && furyGlow.activeSelf) furyGlow.SetActive(false);
        }

        void RecordTrail(Vector3 position)
        {
            if (trail.Count == 0 || (trail[trail.Count - 1] - position).sqrMagnitude > 8f * 8f)
            {
                trail.Clear();
                float length = bodyLength + 6f;
                for (float d = length; d > 0f; d -= trailStep * 2f) trail.Add(position + Vector3.down * d);
                trail.Add(position);
                return;
            }
            if ((trail[trail.Count - 1] - position).sqrMagnitude >= trailStep * trailStep) trail.Add(position);
            float keep = bodyLength + 8f;
            float total = 0f;
            for (int i = trail.Count - 1; i > 0; i--)
            {
                total += Vector3.Distance(trail[i], trail[i - 1]);
                if (total <= keep) continue;
                if (i > 1) trail.RemoveRange(0, i - 1);
                break;
            }
        }

        Vector3 TrailPoint(Vector3 headPosition, float distance)
        {
            Vector3 previous = headPosition;
            float walked = 0f;
            for (int i = trail.Count - 1; i >= 0; i--)
            {
                Vector3 point = trail[i];
                float step = Vector3.Distance(previous, point);
                if (step < 0.0001f) continue;
                if (walked + step >= distance) return Vector3.Lerp(previous, point, (distance - walked) / step);
                walked += step;
                previous = point;
            }
            return previous + Vector3.down * (distance - walked);
        }

        float BendNeck()
        {
            if (head == null || rearBlend <= 0f) return 0f;
            Vector3 top = transform.position;
            float floor = GroundHeight(top);
            float share = DesertBossKit.Smooth(rearBlend) * Mathf.InverseLerp(4f, 9f, top.y - floor);
            if (share <= 0f) return 0f;
            var root = new Vector3(top.x, floor - 2f, top.z);
            Vector3 back = -head.forward;
            Vector3 point = top + back * neckGap;
            for (int i = 0; i < neck.Length; i++)
            {
                neck[i] = point;
                Vector3 goal = point.y > root.y + 1f ? (root - point).normalized : Vector3.down;
                if (Vector3.Dot(goal, back) < -0.9f) goal = (goal - DesertBossKit.Planar(head.forward).normalized * 0.4f).normalized;
                back = Vector3.RotateTowards(back, goal, neckTurn * Mathf.Deg2Rad, 0f);
                point += back * spacing;
            }
            return share;
        }

        void PlaceSegments(float sag)
        {
            Vector3 headPosition = transform.position;
            float bend = sag > 0f ? 0f : BendNeck();
            Vector3 face = heading;
            if (rearBlend > 0f && head != null)
            {
                Vector3 look = DesertBossKit.Planar(head.forward);
                if (look.sqrMagnitude > 0.01f) face = Vector3.Slerp(heading, look.normalized, rearBlend);
            }
            Vector3 wing = Vector3.Cross(Vector3.up, face).normalized;
            Vector3 ahead = headPosition;
            int spray = 0;
            float previousClearance = headPosition.y - GroundHeight(headPosition);
            for (int i = 0; i < segments.Length; i++)
            {
                Transform segment = segments[i];
                Vector3 point = TrailPoint(headPosition, neckGap + i * spacing);
                if (bend > 0f && i < neck.Length) point = Vector3.Lerp(point, neck[i], bend);
                Vector3 toward = ahead - point;
                point += wing * (Mathf.Sin(clock * 2.1f - i * 0.6f) * 0.3f * rearBlend);
                if (sag > 0f)
                {
                    float floor = GroundHeight(point) + 0.8f;
                    if (point.y > floor) point.y = Mathf.Max(floor, point.y - sag * (point.y - floor));
                }
                float clearance = point.y - GroundHeight(point);
                if (spray < sprays.Length && (clearance > 0f) != (previousClearance > 0f) && sprays[spray] != null)
                {
                    float k = Mathf.Abs(previousClearance) / Mathf.Max(0.0001f, Mathf.Abs(previousClearance) + Mathf.Abs(clearance));
                    sprays[spray].position = Ground(Vector3.Lerp(ahead, point, k));
                    if (!sprays[spray].gameObject.activeSelf) sprays[spray].gameObject.SetActive(true);
                    spray++;
                }
                previousClearance = clearance;
                if (segment != null)
                {
                    Vector3 direction = toward.sqrMagnitude > 0.0001f ? toward.normalized : Vector3.up;
                    Vector3 crest = rearBlend > 0f ? Vector3.Cross(direction, wing) : direction.y > 0.97f ? -face : direction.y < -0.97f ? face : Vector3.up;
                    segment.SetPositionAndRotation(point, Quaternion.LookRotation(direction, crest));
                }
                ahead = point;
            }
            for (int i = spray; i < sprays.Length; i++)
            {
                if (sprays[i] != null && sprays[i].gameObject.activeSelf) sprays[i].gameObject.SetActive(false);
            }
        }

        void AimHead(float dt, bool dead)
        {
            if (head == null) return;
            Vector3 headPosition = transform.position;
            Vector3 motion = headPosition - TrailPoint(headPosition, 1.4f);
            Vector3 lookDirection = motion.sqrMagnitude > 0.0001f ? motion.normalized : Vector3.up;
            if (rearBlend > 0.001f)
            {
                PlayerAgent prey = target;
                Vector3 focus = prey != null ? prey.transform.position + Vector3.up : headPosition + heading * 10f + Vector3.down * 6f;
                Vector3 toward = focus - headPosition;
                if (toward.sqrMagnitude > 0.01f) lookDirection = Vector3.Slerp(lookDirection, Level(toward.normalized), rearBlend);
            }
            Vector3 flat = DesertBossKit.Planar(lookDirection);
            if (dead) lookDirection = flat.sqrMagnitude > 0.01f ? Vector3.Slerp(lookDirection, flat.normalized, 0.8f) : heading;
            Vector3 front = flat.sqrMagnitude > 0.01f ? flat.normalized : heading;
            Vector3 up = lookDirection.y > 0.97f ? -front : lookDirection.y < -0.97f ? front : Vector3.up;
            Quaternion wanted = Quaternion.LookRotation(lookDirection, up) * Quaternion.Euler(0f, 0f, Mathf.Sin(clock * 1.7f) * 6f);
            float rate = velocity.sqrMagnitude > 4f ? 18f : 6f;
            head.rotation = Quaternion.Slerp(head.rotation, wanted, 1f - Mathf.Exp(-rate * dt));
            if (!IsServer && flat.sqrMagnitude > 0.01f) heading = flat.normalized;
        }

        Vector3 Level(Vector3 direction)
        {
            if (direction.y >= -lowestLook) return direction;
            Vector3 flat = DesertBossKit.Planar(direction);
            flat = flat.sqrMagnitude > 0.0025f ? flat.normalized : heading;
            return flat * Mathf.Sqrt(1f - lowestLook * lowestLook) + Vector3.down * lowestLook;
        }

        void AnimateJaws(byte state, float dt)
        {
            if (jawRest.Count != jaws.Length)
            {
                jawRest.Clear();
                for (int i = 0; i < jaws.Length; i++) jawRest.Add(jaws[i] != null ? jaws[i].localRotation : Quaternion.identity);
            }
            float time = animStateTime;
            float wanted = 0.12f + Mathf.Sin(clock * 2.3f) * 0.08f + roarBlend * 0.8f;
            float rate = 6f;
            switch (state)
            {
                case stateRumble:
                case stateLeapWarn:
                    wanted = 0.25f + Mathf.Sin(clock * 20f) * 0.1f;
                    break;
                case stateErupt:
                case stateLeap:
                    wanted = time < 0.9f ? 1f : 0.45f;
                    rate = 14f;
                    break;
                case stateRise:
                    wanted = 0.6f;
                    break;
                case stateRear:
                    wanted = 0.25f + DesertBossKit.Smooth(time / 0.9f) * 0.55f + Mathf.Sin(clock * 26f) * 0.05f;
                    break;
                case stateSpit:
                    wanted = 1f;
                    rate = 24f;
                    break;
                case stateFury:
                    wanted = 0.85f + Mathf.Sin(clock * 30f) * 0.15f;
                    rate = 16f;
                    break;
                case animDead:
                    wanted = 0.7f;
                    rate = 3f;
                    break;
            }
            if (isIntro) wanted = Mathf.Max(wanted, 0.9f);
            jawOpen = Mathf.Lerp(jawOpen, Mathf.Clamp01(wanted), 1f - Mathf.Exp(-rate * dt));
            for (int i = 0; i < jaws.Length; i++)
            {
                if (jaws[i] == null) continue;
                float wobble = Mathf.Sin(clock * 7f + i * 1.7f) * 3f;
                jaws[i].localRotation = jawRest[i] * Quaternion.Euler(-(jawOpen * 48f + wobble), 0f, 0f);
            }
        }

        void AnimateDune()
        {
            if (dune == null) return;
            Vector3 position = transform.position;
            float ground = GroundHeight(position);
            bool show = position.y < ground - 1.5f && !BossWorld.TryElevated(new Vector3(position.x, ground, position.z), 6f, ground + 0.4f, out _);
            if (dune.gameObject.activeSelf != show) dune.gameObject.SetActive(show);
            if (!show) return;
            dune.SetPositionAndRotation(new Vector3(position.x, ground, position.z), Quaternion.LookRotation(heading.sqrMagnitude > 0.01f ? heading : Vector3.forward, Vector3.up));
            dune.localScale = Vector3.one * (1f + Mathf.Sin(clock * 8f) * 0.06f);
        }
    }
}
