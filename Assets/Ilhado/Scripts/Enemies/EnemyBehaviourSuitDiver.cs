using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(UndeadBody))]
    public class EnemyBehaviourSuitDiver : EnemyBehaviour
    {
        const byte slamming = 1;
        const byte prying = 2;
        const byte sweeping = 3;
        const byte whirling = 4;
        const byte throwing = 5;
        const byte flooding = 6;
        const byte flooded = 16;
        const int wallMask = Layers.worldMask | Layers.structureMask;

        public float slamRange = 3.5f;
        public float slamAhead = 2f;
        public float slamRadius = 2.2f;
        public float slamDamage = 44f;
        public float slamTime = 1f;
        public float pryTime = 1.55f;
        public float sweepRadius = 3.3f;
        public float sweepDamage = 30f;
        public float sweepTime = 1.35f;
        public float sweepMoment = 0.6f;
        public float sweepEnd = 0.86f;
        public float leapOver = 0.38f;
        public Vector2 closePause = new Vector2(1.2f, 2.2f);
        public Vector2 throwRange = new Vector2(4.6f, 13f);
        public Vector2 throwPause = new Vector2(6f, 9f);
        public float whirlTime = 1.15f;
        public float throwSpeed = 18f;
        public float throwDamage = 28f;
        public float reelSpeed = 20f;
        public float hookWidth = 0.85f;
        public float floodTime = 3.2f;
        public float suit = 0.55f;
        public float bareSuit = 0.8f;
        public float eyeWound = 1.7f;
        public float glassHealth = 300f;
        public float rageSpeed = 1.4f;
        public Vector3 helmet = new Vector3(0f, 0.31f, 0f);
        public float helmetRadius = 0.34f;
        public float windowDepth = 0.3f;
        public Transform anchor;
        public Transform[] hose = new Transform[0];
        public Transform[] tentacles = new Transform[0];
        public Transform eye;
        public GameObject pane;
        public GameObject shards;
        public GameObject[] cracks = new GameObject[0];
        public GameObject[] links = new GameObject[0];
        public ParticleSystem gush;
        public ParticleSystem drip;
        public GameObject slamVfx;
        public GameObject paneVfx;
        public GameObject strikeVfx;
        public Color dangerColor = new Color(1f, 0.55f, 0.18f, 1f);
        public Color sweepColor = new Color(0.45f, 1f, 0.9f, 1f);

        readonly NetworkVariable<byte> glass = new NetworkVariable<byte>(0);
        readonly HashSet<ulong> struck = new HashSet<ulong>();

        UndeadBody body;
        SphereCollider headShell;
        Vector3 anchorHome;
        Vector3 hoseSwing;
        Vector3 hoseSpeed;
        Vector3 lastVelocity;
        Vector3 shank = Vector3.down;
        Vector3 throwOrigin;
        Vector3 throwDirection;
        Vector3 eyeTurn;
        Vector3 eyeGoal;
        float throwReach;
        float throwShown;
        float throwFar;
        float throwClock;
        float baseSpeed;
        float closeWait = 0.8f;
        float throwWait = 3f;
        float glassHurt;
        float cryTimer;
        float eyeTimer;
        float anger;
        bool swept;
        bool reeling;
        bool thrown;
        bool shownReeling;
        bool slamNext = true;

        byte act => (byte)(phase.Value & 15);
        bool open => phase.Value >= flooded;
        float pace => open ? 0.8f : 1f;

        public byte glassStage => glass.Value;
        public override bool isBusy => act != 0;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<UndeadBody>();
            headShell = enemy.headHit as SphereCollider;
            baseSpeed = enemy.moveSpeed;
            Slim(0.54f, 2f);
            anchorHome = anchor.localPosition;
        }

        public override void Enlarge(float scale)
        {
            slamRadius *= scale * 0.85f;
            slamAhead *= scale;
            sweepRadius *= scale * 0.9f;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            phase.OnValueChanged += OnPhase;
            glass.OnValueChanged += OnGlass;
            body.Dress(enemy);
            enemy.moveSpeed = open ? baseSpeed * rageSpeed : baseSpeed;
            ShowGlass(glass.Value);
            if (IsServer && Game.world != null && Game.world.map != null) enemy.lootTableId = Game.world.map.id + "_" + PoiDeadZone.caseTable;
        }

        public override void OnNetworkDespawn()
        {
            phase.OnValueChanged -= OnPhase;
            glass.OnValueChanged -= OnGlass;
            base.OnNetworkDespawn();
        }

        void Step(byte value) => Enter((byte)(value | (open ? flooded : 0)));

        void OnPhase(byte previous, byte current)
        {
            byte now = (byte)(current & 15);
            if (now == prying && (previous & 15) == slamming) ShowSlam();
            enemy.moveSpeed = current >= flooded ? baseSpeed * rageSpeed : baseSpeed;
            if (now != throwing) thrown = false;
        }

        void OnGlass(byte previous, byte current)
        {
            ShowGlass(current);
            if (current <= previous) return;
            Vector3 window = body.head.TransformPoint(helmet + Vector3.forward * windowDepth);
            if (current < 3)
            {
                Sfx.PlayAt(SfxId.PortholeCrack, window, 1f, Random.Range(0.95f, 1.05f));
                return;
            }
            Sfx.PlayAt(SfxId.PortholeBreak, window, 1f, 1f);
            if (LocalNear(70f)) BossFx.Spawn(paneVfx, window, transform.rotation, 1f);
            BossFx.Shake(window, 14f, 0.25f);
        }

        void ShowGlass(byte stage)
        {
            if (pane != null) pane.SetActive(stage < 3);
            if (shards != null) shards.SetActive(stage >= 3);
            for (int i = 0; i < cracks.Length; i++) cracks[i].SetActive(stage < 3 && stage > i);
        }

        void ShowSlam()
        {
            Vector3 point = GroundBelow(transform.TransformPoint(new Vector3(0f, 0.4f, slamAhead)));
            BossFx.Spawn(slamVfx, point + Vector3.up * 0.1f, Quaternion.identity, 1.1f);
            BossFx.Shake(point, 22f, 0.5f);
            Sfx.PlayAt(SfxId.AnchorSlam, point, 1f, Random.Range(0.95f, 1.05f));
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (closeWait > 0f) closeWait -= dt;
            if (throwWait > 0f) throwWait -= dt;
            if (cryTimer > 0f) cryTimer -= dt;
            PlayerAgent target = enemy.target;
            switch (act)
            {
                case slamming:
                    if (target != null && phaseClock < slamTime * pace * 0.45f) enemy.Face(target.transform.position - position);
                    if (phaseClock < slamTime * pace) return true;
                    Slam();
                    Step(prying);
                    return true;
                case prying:
                    if (phaseClock >= pryTime * pace) Rest();
                    return true;
                case sweeping:
                    if (!swept && phaseClock >= sweepTime * pace * sweepMoment) Sweep(position);
                    if (phaseClock >= sweepTime * pace) Rest();
                    return true;
                case whirling:
                    if (target != null) enemy.Face(target.transform.position - position);
                    if (phaseClock >= whirlTime * pace) Hurl(target, position);
                    return true;
                case throwing:
                    enemy.Face(throwDirection);
                    Fly(dt, position);
                    return true;
                case flooding:
                    if (phaseClock < floodTime) return true;
                    CryRpc(SfxId.DiverRoar, 1f, 1.12f);
                    throwWait = 1.5f;
                    Rest();
                    return true;
            }
            if (target == null || enemy.isStaggered) return false;
            float distance = Planar(target.transform.position, position);
            float rise = Mathf.Abs(target.transform.position.y - position.y);
            bool sees = rise < 2.4f && enemy.Reaches(target);
            if (!sees) return false;
            if (closeWait <= 0f && distance <= slamRange)
            {
                Vector3 way = target.transform.position - position;
                if (slamNext)
                {
                    enemy.FaceNow(way);
                    Step(slamming);
                    WarnRpc(GroundBelow(position + Flat(way).normalized * slamAhead) + Vector3.up * 0.05f, slamRadius, slamTime * pace, dangerColor);
                }
                else
                {
                    swept = false;
                    Step(sweeping);
                    WarnRpc(GroundBelow(position) + Vector3.up * 0.05f, sweepRadius, sweepTime * pace * sweepMoment, sweepColor);
                }
                CryRpc(SfxId.AnchorSwing, 1f, slamNext ? 0.86f : 1f);
                slamNext = Random.value < 0.3f ? slamNext : !slamNext;
                return true;
            }
            if (throwWait > 0f || distance < throwRange.x || distance > throwRange.y) return false;
            Step(whirling);
            throwWait = Random.Range(throwPause.x, throwPause.y) * pace;
            CryRpc(SfxId.ChainRattle, 1f, 0.9f);
            return true;
        }

        void Rest()
        {
            closeWait = Random.Range(closePause.x, closePause.y) * pace;
            Step(0);
        }

        void Slam()
        {
            Vector3 point = GroundBelow(transform.position + enemy.facing * slamAhead);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - point;
                float distance = Flat(offset).magnitude;
                if (distance > slamRadius || Mathf.Abs(offset.y) > 1.8f || !enemy.Reaches(player)) continue;
                Vector3 push = distance > 0.1f ? Flat(offset) / distance : enemy.facing;
                if (enemy.Hurt(player, slamDamage * Mathf.Lerp(1f, 0.6f, distance / slamRadius), push, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(push * 5f + Vector3.up * 3f);
            }
        }

        void Sweep(Vector3 position)
        {
            swept = true;
            CryRpc(SfxId.AnchorSwing, 1f, 1.15f);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 feet = player.transform.position;
                Vector3 offset = feet - position;
                if (Flat(offset).magnitude > sweepRadius || Mathf.Abs(offset.y) > 1.6f || !enemy.Reaches(player)) continue;
                if (feet.y - GroundBelow(feet).y > leapOver) continue;
                Vector3 push = (Flat(offset).normalized * 0.7f + Vector3.Cross(Vector3.up, Flat(offset).normalized) * -0.7f).normalized;
                if (enemy.Hurt(player, sweepDamage, push, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(push * 5.5f + Vector3.up * 2f);
            }
        }

        void Hurl(PlayerAgent target, Vector3 position)
        {
            if (target == null)
            {
                Rest();
                return;
            }
            Vector3 origin = position + Vector3.up * 1.25f;
            Vector3 aim = target.transform.position + Vector3.up * 0.95f + Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * (Planar(target.transform.position, position) / throwSpeed * 0.6f), 2f);
            Vector3 way = (aim - origin).normalized;
            float reach = throwRange.y + 0.5f;
            if (Physics.SphereCast(origin, 0.2f, way, out RaycastHit hit, reach, wallMask, QueryTriggerInteraction.Ignore)) reach = Mathf.Max(0.8f, hit.distance);
            struck.Clear();
            throwOrigin = origin;
            throwDirection = way;
            throwReach = reach;
            throwFar = 0f;
            reeling = false;
            Step(throwing);
            ThrowRpc(origin, way, reach);
        }

        void Fly(float dt, Vector3 position)
        {
            if (reeling)
            {
                throwFar -= reelSpeed * dt;
                if (throwFar <= 0.4f) Rest();
                return;
            }
            float before = throwFar;
            throwFar = Mathf.Min(throwReach, throwFar + throwSpeed * dt);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 chest = player.transform.position + Vector3.up * 0.95f;
                float along = Vector3.Dot(chest - throwOrigin, throwDirection);
                if (along < before - 0.5f || along > throwFar + 0.6f) continue;
                Vector3 miss = chest - throwOrigin - throwDirection * along;
                if (Flat(miss).magnitude > hookWidth || Mathf.Abs(miss.y) > 1.25f || Physics.Linecast(throwOrigin + throwDirection * Mathf.Clamp(along, 0f, Mathf.Max(0f, throwReach - 0.1f)), chest, wallMask, QueryTriggerInteraction.Ignore)) continue;
                Vector3 home = Flat(position - player.transform.position);
                float gap = home.magnitude;
                if (enemy.Hurt(player, throwDamage, throwDirection, DamageSource.Melee))
                {
                    player.vitals.ApplySlow(45f, 1.1f);
                    if (player.motor != null && gap > 2.6f) player.motor.ServerKnock(home / gap * Mathf.Min(13f, (gap - 2.2f) * 2.7f) + Vector3.up * 1.2f);
                }
                throwFar = Mathf.Max(0.8f, along);
                closeWait = 0.5f;
                Reel(true);
                return;
            }
            if (throwFar >= throwReach) Reel(false);
        }

        void Reel(bool flesh)
        {
            reeling = true;
            ReelRpc(throwFar, flesh);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ThrowRpc(Vector3 origin, Vector3 direction, float reach)
        {
            thrown = true;
            shownReeling = false;
            throwOrigin = origin;
            throwDirection = direction;
            throwReach = reach;
            throwShown = 0f;
            throwClock = 0f;
            Sfx.PlayAt(SfxId.AnchorSwing, origin, 1f, 1.2f);
            Sfx.PlayAt(SfxId.ChainRattle, origin, 1f, 1.1f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ReelRpc(float distance, bool flesh)
        {
            shownReeling = true;
            throwShown = distance;
            Vector3 point = throwOrigin + throwDirection * distance;
            Sfx.PlayAt(flesh ? SfxId.ImpactFlesh : SfxId.AnchorSlam, point, 1f, flesh ? 0.7f : 1.25f);
            Sfx.PlayAt(SfxId.ChainRattle, transform.position, 1f, 0.95f);
            if (!flesh && LocalNear(60f)) BossFx.Spawn(strikeVfx, point, Quaternion.LookRotation(-throwDirection), 1f);
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (cryTimer <= 0f && enemy.health.Value > amount)
            {
                cryTimer = Random.Range(2.5f, 4.5f);
                CryRpc(SfxId.DrownedIdle, 1f, 0.62f);
            }
            if (open) return amount * (info.critical ? eyeWound : bareSuit) * (act == flooding ? 1.25f : 1f);
            if (!info.critical) return amount * suit;
            glassHurt += amount;
            byte stage = (byte)Mathf.Min(3, Mathf.FloorToInt(glassHurt / glassHealth * 3f));
            if (stage > glass.Value) glass.Value = stage;
            if (stage < 3) return amount * 0.8f;
            Enter(flooding | flooded);
            CryRpc(SfxId.DiverRoar, 1f, 0.92f);
            return Mathf.Min(amount, enemy.health.Value - 1f);
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => act == 0 ? next : EnemyAnim.Idle;

        protected override void ShowPhase(byte value)
        {
            bool pouring = (value & 15) == flooding;
            if (gush != null)
            {
                if (pouring && !gush.isPlaying) gush.Play();
                else if (!pouring && gush.isPlaying) gush.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
            if (drip != null && value >= flooded && !drip.isPlaying) drip.Play();
        }

        protected override void Animate(float dt)
        {
            byte now = act;
            Track();
            Look(dt);
            Tentacle(dt, now);
            Hose(dt);
            if (look.isDead)
            {
                body.Fall(dt);
                Hang(transform.right + transform.forward * 0.35f + Vector3.down * Mathf.Clamp01(0.7f - look.deathSeconds * 0.6f), 5f, dt);
                Chain(false);
                if (gush != null && gush.isPlaying && look.deathSeconds > 1.6f) gush.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                return;
            }
            float speed01 = Mathf.Clamp01(look.planarVelocity.magnitude / Mathf.Max(0.1f, enemy.moveSpeed));
            anger = Mathf.MoveTowards(anger, speed01 > 0.55f ? 1f : 0f, dt * 1.6f);
            UndeadPose pose = body.Walk(speed01, anger * (open ? 0.5f : 0.25f));
            pose.jaw = Vector3.zero;
            pose.head.z *= 0.5f;
            pose.armR = Vector3.Lerp(pose.armR, new Vector3(16f - pose.hips.x - pose.torso.x - pose.chest.x, 0f, 14f), 0.8f);
            pose.foreR = new Vector3(-10f, 0f, 0f);
            pose.gripR = 1f;
            float sharpness = 9f;
            float t = 0f;
            Vector3 goal = Drag();
            float swing = 12f;
            switch (now)
            {
                case slamming:
                    t = Mathf.Clamp01(phaseAge / (slamTime * pace));
                    Raise(ref pose, t);
                    goal = transform.TransformDirection(new Vector3(0.1f, 0.75f, -0.75f).normalized);
                    sharpness = 13f;
                    break;
                case prying:
                    t = Mathf.Clamp01(phaseAge / (pryTime * pace));
                    Crash(ref pose, t);
                    goal = transform.TransformDirection(Vector3.Slerp(new Vector3(0f, -0.55f, 0.85f), new Vector3(0f, -0.9f, 0.4f), Mathf.Clamp01((t - 0.55f) * 3f)).normalized);
                    sharpness = phaseAge < 0.16f ? 45f : 9f;
                    swing = 40f;
                    break;
                case sweeping:
                    t = Mathf.Clamp01(phaseAge / (sweepTime * pace));
                    Spin(ref pose, t);
                    Vector3 outward = Flat(anchor.parent.position - transform.position);
                    goal = (outward.sqrMagnitude > 0.01f ? outward.normalized : transform.right) + Vector3.down * 0.62f;
                    sharpness = 40f;
                    swing = 40f;
                    break;
                case whirling:
                    t = Mathf.Clamp01(phaseAge / (whirlTime * pace));
                    Whirl(ref pose, t);
                    goal = Quaternion.Euler(0f, phaseAge * Mathf.Lerp(360f, 1080f, t), 0f) * Vector3.forward + Vector3.down * 0.12f;
                    sharpness = 14f;
                    swing = 60f;
                    break;
                case throwing:
                    Cast(ref pose, shownReeling);
                    goal = throwDirection;
                    sharpness = shownReeling ? 14f : 30f;
                    swing = 60f;
                    break;
                case flooding:
                    Kneel(ref pose);
                    goal = Vector3.down + transform.forward * 0.3f;
                    sharpness = 9f;
                    break;
                default:
                    Lash(ref pose, look.windup01, look.strike01);
                    if (look.strike01 > 0f) sharpness = 26f;
                    break;
            }
            body.Flinch(ref pose);
            if (now != 0) body.Blaze(now == slamming || now == sweeping || now == whirling ? t : 0f);
            if (now != sweeping && Mathf.Abs(body.current.hips.y) > 180f) body.current.hips.y = Mathf.DeltaAngle(0f, body.current.hips.y);
            body.Show(pose, sharpness, dt);
            Hang(goal, swing, dt);
            Chain(now == throwing && thrown);
            if (now == throwing && thrown) Soar(dt);
        }

        void Track()
        {
            Transform head = body.head;
            enemy.headCenter = transform.InverseTransformPoint(head.TransformPoint(helmet + Vector3.forward * windowDepth));
            if (headShell == null) return;
            headShell.center = transform.InverseTransformPoint(head.TransformPoint(helmet));
            headShell.radius = helmetRadius;
        }

        void Look(float dt)
        {
            eyeTimer -= dt;
            if (eyeTimer <= 0f)
            {
                eyeTimer = Random.Range(0.25f, 1.6f);
                eyeGoal = new Vector3(Random.Range(-16f, 16f), Random.Range(-26f, 26f), Random.Range(-14f, 14f));
                PlayerAgent local = Game.localPlayer;
                if (local != null && Random.value < 0.75f)
                {
                    Vector3 way = body.head.InverseTransformDirection(local.eyePosition - eye.position);
                    if (way.z > 0.1f) eyeGoal = new Vector3(Mathf.Clamp(-Mathf.Atan2(way.y, way.z) * Mathf.Rad2Deg, -20f, 20f), Mathf.Clamp(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -30f, 30f), 0f);
                }
            }
            if (look.isDead) eyeGoal = new Vector3(24f, 0f, 60f);
            eyeTurn = Vector3.Lerp(eyeTurn, eyeGoal, 1f - Mathf.Exp(-16f * dt));
            eye.localRotation = Quaternion.Euler(eyeTurn);
        }

        void Tentacle(float dt, byte now)
        {
            float reach = now == 0 ? look.windup01 * -46f + look.strike01 * 34f : now == flooding ? -18f : 0f;
            float pull = now == throwing && shownReeling ? 26f : 0f;
            float blend = 1f - Mathf.Exp(-(look.strike01 > 0f ? 30f : 9f) * dt);
            float rate = look.isDead ? 0f : 1f;
            for (int i = 0; i < tentacles.Length; i++)
            {
                float wave = Mathf.Sin(Time.time * 2.3f - i * 1.1f + body.seed) * rate;
                float roll = Mathf.Cos(Time.time * 1.7f - i * 0.9f + body.seed) * rate;
                Quaternion goal = Quaternion.Euler(wave * (6f + i * 7f) + reach * (0.5f + i * 0.4f) + pull, wave * 5f, roll * (5f + i * 6f));
                tentacles[i].localRotation = Quaternion.Slerp(tentacles[i].localRotation, goal, blend);
            }
        }

        void Hose(float dt)
        {
            float step = Mathf.Min(dt, 0.04f);
            Vector3 velocity = transform.InverseTransformDirection(look.planarVelocity);
            Vector3 jolt = step > 0f ? Vector3.ClampMagnitude((velocity - lastVelocity) / step, 24f) : Vector3.zero;
            lastVelocity = velocity;
            hoseSpeed += (-hoseSwing * 40f - hoseSpeed * 5f + new Vector3(jolt.z, 0f, -jolt.x) * 11f) * step;
            hoseSwing = Vector3.ClampMagnitude(hoseSwing + hoseSpeed * step, 32f);
            float sway = Mathf.Sin(Time.time * 1.1f + body.seed) * 4f;
            Quaternion upright = Quaternion.Slerp(Quaternion.identity, Quaternion.Inverse(body.head.rotation) * transform.rotation, look.isDead ? 0f : 0.75f);
            for (int i = 0; i < hose.Length; i++) hose[i].localRotation = (i == 0 ? upright : Quaternion.identity) * Quaternion.Euler(hoseSwing.x * (0.3f + i * 0.25f), 0f, hoseSwing.z * (0.3f + i * 0.25f) + sway * (i + 1) * 0.5f);
        }

        Vector3 Drag()
        {
            float high = anchor.parent.TransformPoint(anchorHome).y - transform.position.y - 0.1f;
            float down = Mathf.Clamp(high / 0.98f, 0.25f, 1f);
            return Vector3.down * down - transform.forward * Mathf.Sqrt(1f - down * down);
        }

        void Hang(Vector3 goal, float sharpness, float dt)
        {
            goal = goal.normalized;
            float high = anchor.parent.TransformPoint(anchorHome).y - transform.position.y + (act == prying ? 0.1f : -0.08f);
            float steep = Mathf.Clamp(high / 0.98f, 0f, 1f);
            if (-goal.y > steep)
            {
                Vector3 level = Flat(goal);
                level = level.sqrMagnitude > 0.0001f ? level.normalized : transform.forward;
                goal = level * Mathf.Sqrt(1f - steep * steep) + Vector3.down * steep;
            }
            shank = Vector3.Slerp(shank.sqrMagnitude > 0.01f ? shank : Vector3.down, goal.normalized, 1f - Mathf.Exp(-sharpness * dt)).normalized;
            Vector3 side = Vector3.Cross(shank, transform.forward);
            if (side.sqrMagnitude < 0.02f) side = Vector3.Cross(shank, transform.up);
            anchor.SetPositionAndRotation(anchor.parent.TransformPoint(anchorHome), Quaternion.LookRotation(side.normalized, -shank));
        }

        void Soar(float dt)
        {
            throwClock += dt;
            throwShown = shownReeling ? Mathf.Max(0f, throwShown - reelSpeed * dt) : Mathf.Min(throwReach, throwShown + throwSpeed * dt);
            Vector3 hand = anchor.parent.TransformPoint(anchorHome);
            Vector3 tip = throwOrigin + throwDirection * throwShown;
            float home = Mathf.Clamp01(throwShown / 1.4f);
            Vector3 crown = Vector3.Lerp(hand + throwDirection * 0.8f, tip, home);
            Vector3 ring = crown - throwDirection * 0.8f;
            Vector3 side = Quaternion.AngleAxis(throwClock * (shownReeling ? 60f : 380f), throwDirection) * Vector3.Cross(throwDirection, Vector3.up).normalized;
            anchor.SetPositionAndRotation(ring, Quaternion.LookRotation(side, -throwDirection));
            Vector3 line = ring - throwDirection * 0.2f - hand;
            float length = line.magnitude;
            float slack = shownReeling ? 0f : Mathf.Clamp01(1f - throwShown / Mathf.Max(1f, throwReach)) * 0.3f;
            int used = Mathf.Clamp(Mathf.CeilToInt(length / 0.37f), 0, links.Length);
            for (int i = 0; i < links.Length; i++)
            {
                bool shown = i < used && length > 0.3f;
                if (links[i].activeSelf != shown) links[i].SetActive(shown);
                if (!shown) continue;
                float share = i / (float)used;
                Vector3 sag = Vector3.down * (Mathf.Sin(share * Mathf.PI) * slack) + Vector3.up * (Mathf.Sin(share * 14f - throwClock * 30f) * slack * 0.25f);
                links[i].transform.SetPositionAndRotation(hand + line * share + sag, Quaternion.LookRotation(line));
            }
        }

        void Chain(bool shown)
        {
            if (shown) return;
            for (int i = 0; i < links.Length; i++) if (links[i].activeSelf) links[i].SetActive(false);
        }

        void Plant(ref UndeadPose pose, float bend)
        {
            pose.legL = new Vector3(-34f * bend - pose.hips.x, -4f, -8f);
            pose.shinL = new Vector3(40f * bend, 0f, 0f);
            pose.footL = new Vector3(-(pose.hips.x + pose.legL.x + pose.shinL.x), 0f, 0f);
            pose.legR = new Vector3(18f * bend - pose.hips.x, 8f, 8f);
            pose.shinR = new Vector3(22f * bend, 0f, 0f);
            pose.footR = new Vector3(-(pose.hips.x + pose.legR.x + pose.shinR.x) * 0.7f, 0f, 0f);
        }

        void Raise(ref UndeadPose pose, float t)
        {
            float w = 1f - (1f - t) * (1f - t);
            float tremble = Mathf.Sin(Time.time * 48f) * 1.4f * t;
            UndeadPose high = pose;
            high.hips = new Vector3(-6f, 10f, 0f);
            high.torso = new Vector3(-10f, 14f, 0f);
            high.chest = new Vector3(-14f + tremble, 18f, 0f);
            high.head = new Vector3(14f, -34f, 0f);
            high.armR = new Vector3(-168f + tremble, 0f, 16f);
            high.foreR = new Vector3(-30f, 0f, 0f);
            high.armL = new Vector3(-146f, 0f, -18f);
            high.foreL = new Vector3(-52f, 0f, 0f);
            Plant(ref high, 0.6f);
            pose = UndeadPose.Mix(pose, high, w);
        }

        void Crash(ref UndeadPose pose, float t)
        {
            float w = 1f - Mathf.Clamp01((t - 0.6f) / 0.4f);
            float tug = Mathf.Sin(Mathf.Clamp01((t - 0.2f) / 0.45f) * Mathf.PI * 3f) * 7f;
            UndeadPose low = pose;
            low.hips = new Vector3(26f, 0f, 0f);
            low.torso = new Vector3(22f - Mathf.Max(0f, tug), -6f, 0f);
            low.chest = new Vector3(18f - Mathf.Max(0f, tug), -8f, 0f);
            low.head = new Vector3(-40f, 6f, 0f);
            low.armR = new Vector3(-88f - tug, 0f, 4f);
            low.foreR = new Vector3(-8f, 0f, 0f);
            low.armL = new Vector3(-82f - tug, 20f, -6f);
            low.foreL = new Vector3(-20f, 0f, 0f);
            Plant(ref low, 1.25f);
            pose = UndeadPose.Mix(pose, low, w);
        }

        void Spin(ref UndeadPose pose, float t)
        {
            float load = Mathf.Clamp01(t / (sweepMoment - 0.1f));
            float turn = Mathf.Clamp01((t - sweepMoment + 0.1f) / (sweepEnd - sweepMoment + 0.1f));
            float rest = Mathf.Clamp01((t - sweepEnd) / (1f - sweepEnd));
            UndeadPose round = pose;
            round.hips = new Vector3(14f, 58f * load - 418f * turn, 0f);
            round.torso = new Vector3(12f, 16f * load - 28f * turn, 0f);
            round.chest = new Vector3(10f, 20f * load - 34f * turn, 0f);
            round.head = new Vector3(-30f, -40f * load + 50f * turn, 0f);
            round.armR = new Vector3(-30f, 0f, 40f);
            round.foreR = new Vector3(-6f, 0f, 0f);
            round.armL = new Vector3(-30f, 0f, -72f);
            round.foreL = new Vector3(-20f, 0f, 0f);
            Plant(ref round, 1.5f);
            pose = UndeadPose.Mix(round, pose, rest);
            pose.hips.y = round.hips.y;
        }

        void Whirl(ref UndeadPose pose, float t)
        {
            float w = Mathf.Clamp01(t * 3f);
            float roll = Mathf.Sin(phaseAge * 14f) * 6f;
            UndeadPose high = pose;
            high.hips = new Vector3(-2f, 12f, roll * 0.3f);
            high.torso = new Vector3(-6f, 12f, roll * 0.4f);
            high.chest = new Vector3(-8f, 16f, roll * 0.5f);
            high.head = new Vector3(6f, -36f, 0f);
            high.armR = new Vector3(-176f + roll, 0f, 8f + roll);
            high.foreR = new Vector3(-8f, 0f, 0f);
            high.armL = new Vector3(-74f, 10f, -20f);
            high.foreL = new Vector3(-24f, 0f, 0f);
            Plant(ref high, 0.7f);
            pose = UndeadPose.Mix(pose, high, w);
        }

        void Cast(ref UndeadPose pose, bool pulling)
        {
            float tug = pulling ? Mathf.Sin(Time.time * 17f) * 12f : 0f;
            pose.hips = new Vector3(pulling ? -8f : 14f, pulling ? 8f : -12f, 0f);
            pose.torso = new Vector3(pulling ? -10f : 16f, pulling ? 10f : -16f, 0f);
            pose.chest = new Vector3(pulling ? -12f : 16f, pulling ? 14f : -22f, 0f);
            pose.head = new Vector3(pulling ? 12f : -32f, pulling ? -22f : 38f, 0f);
            pose.armR = new Vector3(-84f + tug, -8f, 6f);
            pose.foreR = new Vector3(pulling ? -52f - tug : -4f, 0f, 0f);
            pose.armL = pulling ? new Vector3(-78f - tug, 24f, 0f) : new Vector3(24f, 0f, -34f);
            pose.foreL = new Vector3(pulling ? -48f + tug : -20f, 0f, 0f);
            Plant(ref pose, pulling ? 1f : 1.1f);
        }

        void Kneel(ref UndeadPose pose)
        {
            float w = Mathf.Clamp01(phaseAge / 0.35f) * Mathf.Clamp01((floodTime - phaseAge) / 0.45f);
            float heave = Mathf.Sin(phaseAge * 6.5f) * 9f;
            UndeadPose down = pose;
            down.hips = new Vector3(18f, 0f, 0f);
            down.torso = new Vector3(20f + heave * 0.5f, 0f, 0f);
            down.chest = new Vector3(22f + heave, 0f, heave * 0.3f);
            down.head = new Vector3(20f + heave, 0f, 8f);
            down.armL = new Vector3(-108f, 26f, 0f);
            down.foreL = new Vector3(-78f, 0f, 0f);
            down.armR = new Vector3(-46f, 0f, 18f);
            down.foreR = new Vector3(-18f, 0f, 0f);
            down.legL = new Vector3(-104f, 0f, -8f);
            down.shinL = new Vector3(88f, 0f, 0f);
            down.footL = new Vector3(-2f, 0f, 0f);
            down.legR = new Vector3(-24f, 0f, 10f);
            down.shinR = new Vector3(102f, 0f, 0f);
            down.footR = new Vector3(30f, 0f, 0f);
            pose = UndeadPose.Mix(pose, down, w);
        }

        void Lash(ref UndeadPose pose, float windup, float strike)
        {
            if (windup > 0f)
            {
                UndeadPose back = pose;
                back.torso = new Vector3(-4f, -18f, 0f);
                back.chest = new Vector3(-8f, -28f, 0f);
                back.head = new Vector3(0f, 40f, 0f);
                back.armL = new Vector3(-62f, -46f, -58f);
                back.foreL = new Vector3(-56f, 0f, 0f);
                pose = UndeadPose.Mix(pose, back, 1f - (1f - windup) * (1f - windup));
            }
            body.Blaze(Mathf.Max(windup, strike * 0.6f));
            if (strike <= 0f) return;
            UndeadPose blow = pose;
            blow.hips.x += 8f;
            blow.torso = new Vector3(12f, 18f, 0f);
            blow.chest = new Vector3(14f, 30f, 0f);
            blow.head = new Vector3(-22f, -40f, 0f);
            blow.armL = new Vector3(-86f, 34f, 4f);
            blow.foreL = new Vector3(-4f, 0f, 0f);
            pose = UndeadPose.Mix(pose, blow, Mathf.Sin(Mathf.Clamp01(strike) * Mathf.PI * 0.5f));
        }
    }
}
