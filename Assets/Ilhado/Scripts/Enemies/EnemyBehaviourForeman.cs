using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class EnemyBehaviourForeman : EnemyBehaviourNadir
    {
        const byte whipping = 1;
        const byte hauling = 2;
        const byte lifting = 3;
        const byte swinging = 4;
        const byte hurling = 5;
        const byte quaking = 6;
        const byte inspecting = 7;
        const byte slapping = 8;
        const byte whistling = 9;
        const byte blackout = 10;

        static readonly List<Enemy> nearby = new List<Enemy>(24);

        public float whipTime = 1.5f;
        public float whipContact = 0.8f;
        public float whipLock = 0.36f;
        public Vector2 whipRange = new Vector2(2.3f, 7f);
        public float whipRadius = 1.75f;
        public float whipDamage = 42f;
        public float cableDamage = 20f;
        public float haulTime = 1.7f;
        public float liftTime = 1.35f;
        public float swingTime = 1.9f;
        public int swingLaps = 2;
        public float swingAngle = 74f;
        public Vector2 swingReach = new Vector2(3f, 4.9f);
        public float swingWalk = 0.95f;
        public float swingTurn = 0.75f;
        public float ballRadius = 0.6f;
        public float ballDamage = 34f;
        public float hurlTime = 1.25f;
        public float hurlRelease = 0.575f;
        public float hurlSpeed = 15f;
        public float hurlRadius = 2.5f;
        public float hurlDamage = 36f;
        public float quakeTime = 2.7f;
        public int rocksPerPull = 3;
        public float rockWarn = 1.15f;
        public float rockFall = 0.45f;
        public float rockRadius = 1.4f;
        public float rockDamage = 27f;
        public float roofReach = 8.5f;
        public float inspectTime = 3.4f;
        public float beamRange = 11f;
        public float beamAngle = 11f;
        public float beamTurn = 0.62f;
        public float beamDamage = 7f;
        public float beamTick = 0.3f;
        public float slapRange = 2.7f;
        public float slapTime = 1.15f;
        public float slapContact = 0.53f;
        public float slapReach = 3.35f;
        public float slapDamage = 30f;
        public float whistleTime = 2.6f;
        public float whistleRange = 28f;
        public float blackoutTime = 3.6f;
        public float blackoutWeakness = 1.5f;
        public float shell = 0.68f;
        public float bareLamp = 1.25f;
        public float lampHealth = 330f;
        public float rushPace = 0.86f;
        public float rushSpeed = 1.3f;
        public Vector2 pause = new Vector2(0.9f, 1.6f);
        public Vector3 beamOrigin = new Vector3(0f, 2.34f, 1f);
        public Vector3 hurlPoint = new Vector3(0.2f, 2.25f, 3.3f);
        public Vector3 liftPoint = new Vector3(0.2f, 0f, 2.3f);

        readonly NetworkVariable<byte> glass = new NetworkVariable<byte>(0);
        readonly NetworkVariable<bool> overtime = new NetworkVariable<bool>(false);
        readonly NetworkVariable<Vector3> mark = new NetworkVariable<Vector3>(Vector3.zero);
        readonly HashSet<ulong> struck = new HashSet<ulong>();

        float wait = 0.5f;
        float ballWait = 2f;
        float quakeWait = 4f;
        float inspectWait = 6f;
        float slapWait;
        float lampHurt;
        float roarRest;
        float beamClock;
        float beamSync;
        float baseSpeed;
        Vector3 beamAim;
        byte lastDeed;
        int pass;
        int pulled;
        bool locked;
        bool landed;
        bool noticed;
        bool blacked;

        public byte glassStage => glass.Value;
        public bool isOvertime => overtime.Value;
        public override bool passesPlayers => phase.Value == swinging;
        float pace => overtime.Value ? rushPace : 1f;

        protected override void Awake()
        {
            base.Awake();
            Slim(0.62f, 2.6f);
            baseSpeed = enemy.moveSpeed;
            PrepareCrane();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            UseCaseLoot();
            ResetCrane();
            enemy.moveSpeed = overtime.Value ? baseSpeed * rushSpeed : baseSpeed;
            overtime.OnValueChanged += OnOvertime;
        }

        public override void OnNetworkDespawn()
        {
            overtime.OnValueChanged -= OnOvertime;
            base.OnNetworkDespawn();
        }

        void OnOvertime(bool before, bool now) => enemy.moveSpeed = now ? baseSpeed * rushSpeed : baseSpeed;

        public override void ServerBegin()
        {
            noticed = false;
            blacked = false;
            lampHurt = 0f;
            glass.Value = 0;
            overtime.Value = false;
        }

        public override void Enlarge(float scale)
        {
            whipRadius *= scale * 0.9f;
            whipRange *= scale;
            swingReach *= scale;
            slapRange *= scale;
            slapReach *= scale;
            hurlRadius *= 1.25f;
            rockRadius *= 1.2f;
            lampHealth *= 2.5f;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (wait > 0f) wait -= dt;
            if (ballWait > 0f) ballWait -= dt;
            if (quakeWait > 0f) quakeWait -= dt;
            if (inspectWait > 0f) inspectWait -= dt;
            if (slapWait > 0f) slapWait -= dt;
            PlayerAgent target = enemy.target;
            Vector3 offset = target != null ? target.transform.position - position : enemy.facing;
            float f = phaseClock / Mathf.Max(0.05f, Span(phase.Value));
            switch (phase.Value)
            {
                case whipping:
                    Whip(f, target, position, offset);
                    return true;
                case hauling:
                    if (f >= 1f) Rest(0.5f);
                    return true;
                case lifting:
                    if (f > 0.5f && target != null) enemy.Face(offset);
                    if (f < 1f) return true;
                    if (target != null && Flat(offset).magnitude < swingReach.y + 2.2f && SwingRoom(position)) StartSwing();
                    else StartHurl();
                    return true;
                case swinging:
                    desired = Swing(dt, target, position, offset);
                    return true;
                case hurling:
                    Hurl(f, target, position, offset);
                    return true;
                case quaking:
                    if (f < 0.3f) enemy.Face(offset);
                    if (pulled < 1 && f >= 0.55f || pulled < 2 && f >= 0.67f) Quake(target, position);
                    if (f >= 1f) Rest(0.8f);
                    return true;
                case inspecting:
                    Inspect(dt, f, target, position);
                    return true;
                case slapping:
                    if (f < slapContact * 0.75f) enemy.Face(offset);
                    if (!landed && f >= slapContact) Slap(position);
                    if (f >= 1f) Rest(0.6f);
                    return true;
                case whistling:
                    enemy.Face(offset);
                    if (!landed && f >= 0.36f)
                    {
                        landed = true;
                        Summon(target, position);
                    }
                    if (f >= 1f) Rest(0.3f);
                    return true;
                case blackout:
                    if (f >= 1f) Rest(0.4f);
                    return true;
            }
            if (target == null || enemy.isStaggered) return false;
            enemy.HoldAttack(1f);
            if (!noticed || !overtime.Value && enemy.health01 <= 0.5f)
            {
                if (noticed) overtime.Value = true;
                noticed = true;
                landed = false;
                enemy.FaceNow(offset);
                Enter(whistling);
                return true;
            }
            return Decide(target, position, offset);
        }

        float Span(byte value)
        {
            switch (value)
            {
                case whipping: return whipTime * pace;
                case hauling: return haulTime * pace;
                case lifting: return liftTime * pace;
                case swinging: return swingTime * pace;
                case hurling: return hurlTime * pace;
                case quaking: return quakeTime * pace;
                case inspecting: return inspectTime;
                case slapping: return slapTime * pace;
                case whistling: return whistleTime;
                case blackout: return blackoutTime;
                default: return 1f;
            }
        }

        void Rest(float share)
        {
            wait = Random.Range(pause.x, pause.y) * share * pace;
            Enter(0);
        }

        bool Decide(PlayerAgent target, Vector3 position, Vector3 offset)
        {
            Vector3 chest = target.transform.position + Vector3.up;
            float distance = Flat(offset).magnitude;
            bool level = Mathf.Abs(offset.y) < 2f && enemy.Reaches(target);
            bool sees = level || !Physics.Linecast(position + Vector3.up * 2.5f, chest, solidMask, QueryTriggerInteraction.Ignore);
            if (!sees || IsSheltered(target)) return false;
            float angle = Vector3.Angle(enemy.facing, Flat(offset));
            if (level && slapWait <= 0f && distance < slapRange && angle < 110f)
            {
                slapWait = slapTime + Random.Range(1f, 2f);
                Begin(slapping);
                return true;
            }
            if (wait > 0f) return false;
            float whip = level && distance > whipRange.x && distance < whipRange.y ? lastDeed == whipping ? 1f : 3f : 0f;
            float ball = ballWait <= 0f && distance > 2.4f && distance < 17f && LiftSpot(position, out _) ? 2.4f : 0f;
            float quake = quakeWait <= 0f && distance < 15f && Roof(transform.TransformPoint(new Vector3(0.5f, 2.4f, 0.55f)), roofReach, out _) ? 2f : 0f;
            float inspect = inspectWait <= 0f && distance > 3.2f && distance < beamRange - 1f ? 1.7f : 0f;
            float roll = Random.value * (whip + ball + quake + inspect);
            if (whip + ball + quake + inspect <= 0f) return false;
            if ((roll -= whip) < 0f) Begin(whipping);
            else if ((roll -= ball) < 0f)
            {
                LiftSpot(position, out Vector3 spot);
                mark.Value = spot;
                ballWait = Random.Range(9f, 13f);
                Begin(lifting);
            }
            else if ((roll -= quake) < 0f)
            {
                Roof(transform.TransformPoint(new Vector3(0.5f, 2.4f, 0.55f)), roofReach, out Vector3 roof);
                mark.Value = roof;
                quakeWait = Random.Range(10f, 14f);
                Begin(quaking);
            }
            else
            {
                inspectWait = Random.Range(13f, 18f);
                beamAim = position + enemy.facing * 6f + Vector3.up * 0.4f;
                mark.Value = beamAim;
                beamClock = 0f;
                Begin(inspecting);
            }
            return true;
        }

        void Begin(byte deed)
        {
            lastDeed = deed;
            landed = false;
            locked = false;
            pulled = 0;
            pass = 0;
            struck.Clear();
            Enter(deed);
        }

        void Whip(float f, PlayerAgent target, Vector3 position, Vector3 offset)
        {
            float seconds = whipTime * pace;
            if (!locked)
            {
                enemy.Face(offset);
                if (f < whipLock) return;
                locked = true;
                Vector3 lead = target != null ? Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * 0.32f, 1.8f) : Vector3.zero;
                Vector3 aim = Flat(offset) + lead;
                float reach = Mathf.Clamp(aim.magnitude, whipRange.x + 0.3f, whipRange.y);
                Vector3 way = aim.sqrMagnitude > 0.01f ? aim.normalized : enemy.facing;
                if (Physics.SphereCast(position + Vector3.up * 1.3f, 0.3f, way, out RaycastHit wall, reach, solidMask, QueryTriggerInteraction.Ignore)) reach = Mathf.Max(1.6f, wall.distance);
                mark.Value = GroundBelow(position + way * reach);
                enemy.FaceNow(way);
                WarnWhipRpc(position + way * 1.1f, mark.Value, seconds * (whipContact - whipLock));
                return;
            }
            if (!landed && f >= whipContact)
            {
                landed = true;
                Crack(position);
            }
            if (f >= 1f) Enter(hauling);
        }

        void Crack(Vector3 position)
        {
            Vector3 point = mark.Value;
            Vector3 way = Flat(point - position);
            float length = way.magnitude;
            way = length > 0.1f ? way / length : enemy.facing;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (!Fair(player)) continue;
                Vector3 feet = player.transform.position;
                float gap = Planar(feet, point);
                if (gap <= whipRadius && Mathf.Abs(feet.y - point.y) < 1.8f && !Physics.Linecast(point + Vector3.up * 0.7f, feet + Vector3.up, solidMask, QueryTriggerInteraction.Ignore))
                {
                    Slap(player, whipDamage * Mathf.Lerp(1f, 0.6f, gap / whipRadius), Away(point, player, way), 6f, 3.4f);
                    continue;
                }
                Vector3 flat = Flat(feet - position);
                float along = Vector3.Dot(flat, way);
                if (along < 0.8f || along > length || (flat - way * along).magnitude > 0.55f || Mathf.Abs(feet.y - position.y) > 1.8f || !enemy.Reaches(player)) continue;
                Vector3 side = Vector3.Cross(Vector3.up, way);
                Slap(player, cableDamage, side * (Vector3.Dot(flat, side) >= 0f ? 1f : -1f), 4.5f, 1.6f);
            }
        }

        bool LiftSpot(Vector3 position, out Vector3 spot)
        {
            spot = transform.TransformPoint(liftPoint);
            if (!Physics.Raycast(spot + Vector3.up * 1.6f, Vector3.down, out RaycastHit hit, 2.6f, solidMask, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.85f || Mathf.Abs(hit.point.y - position.y) > 0.6f) return false;
            spot = hit.point;
            return !Physics.CheckSphere(spot + Vector3.up * 1.2f, 0.5f, solidMask, QueryTriggerInteraction.Ignore);
        }

        static bool Roof(Vector3 from, float reach, out Vector3 point)
        {
            point = from;
            if (!Physics.Raycast(from, Vector3.up, out RaycastHit hit, reach, wallMask, QueryTriggerInteraction.Ignore) || hit.normal.y > -0.5f || hit.distance < 1f) return false;
            point = hit.point;
            return true;
        }

        bool SwingRoom(Vector3 position)
        {
            int blocked = 0;
            for (int i = -2; i <= 2; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * swingAngle * 0.5f, 0f) * enemy.facing;
                if (Physics.SphereCast(position + Vector3.up * 1.3f, 0.4f, way, out _, swingReach.x + 0.4f, solidMask, QueryTriggerInteraction.Ignore)) blocked++;
            }
            return blocked <= 1;
        }

        void StartSwing()
        {
            pass = -1;
            struck.Clear();
            Enter(swinging);
            SwingRpc(GroundBelow(transform.position) + Vector3.up * 0.05f, enemy.facing);
        }

        void StartHurl()
        {
            locked = false;
            landed = false;
            Enter(hurling);
        }

        Vector3 Swing(float dt, PlayerAgent target, Vector3 position, Vector3 offset)
        {
            float age = phaseClock / (swingTime * pace);
            Vector3 way = Flat(offset);
            if (target != null && way.sqrMagnitude > 0.04f) enemy.FaceNow(Vector3.RotateTowards(enemy.facing, way.normalized, swingTurn * dt, 0f));
            Vector3 ball = BallAt(age);
            int now = Mathf.FloorToInt(age * 2f + 0.5f);
            if (now != pass)
            {
                pass = now;
                struck.Clear();
            }
            if (age > 0.2f && Physics.CheckSphere(ball, ballRadius * 0.55f, solidMask, QueryTriggerInteraction.Ignore))
            {
                mark.Value = ball;
                Enter(hauling);
                BreakRpc(ball);
                ballWait = Mathf.Max(ballWait, 8f);
                return Vector3.zero;
            }
            Vector3 speed = (BallAt(age + 0.02f) - ball).normalized;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (!Fair(player) || struck.Contains(player.OwnerClientId)) continue;
                Vector3 feet = player.transform.position;
                bool low = player.motor != null && (player.motor.isProne || player.motor.isCrouching || player.motor.isSliding);
                float nearest = Mathf.Clamp(ball.y, feet.y + 0.3f, feet.y + (low ? 0.9f : 1.6f));
                if ((new Vector3(feet.x, nearest, feet.z) - ball).magnitude > ballRadius + 0.38f) continue;
                struck.Add(player.OwnerClientId);
                if (Slap(player, ballDamage, (Flat(speed) + enemy.facing * 0.35f).normalized, 9f, 3.4f)) CryRpc(SfxId.ForemanSlam, 0.8f, 1.25f);
            }
            if (age >= swingLaps)
            {
                if (target != null) StartHurl();
                else
                {
                    DropRpc(ball);
                    Rest(0.6f);
                }
                return Vector3.zero;
            }
            return way.magnitude > swingReach.x * 0.8f ? way.normalized * swingWalk : Vector3.zero;
        }

        public Vector3 BallAt(float age)
        {
            float turn = age * Mathf.PI * 2f;
            float angle = swingAngle * Mathf.Sin(turn) * Mathf.Clamp01(age * 5f);
            float reach = Mathf.Lerp(swingReach.x, swingReach.y, age / Mathf.Max(0.5f, swingLaps - 0.25f)) / Mathf.Max(0.1f, transform.localScale.x);
            float share = angle / Mathf.Max(1f, swingAngle);
            float high = 0.86f + 0.95f * share * share;
            Vector3 way = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            return transform.TransformPoint(way * reach + Vector3.up * high);
        }

        void Hurl(float f, PlayerAgent target, Vector3 position, Vector3 offset)
        {
            float seconds = hurlTime * pace;
            if (!locked)
            {
                enemy.Face(offset);
                if (f < 0.2f) return;
                locked = true;
                Vector3 from = transform.TransformPoint(hurlPoint);
                Vector3 feet = target != null ? target.transform.position : position + enemy.facing * 6f;
                float flight = Mathf.Clamp(Vector3.Distance(from, feet) / hurlSpeed, 0.4f, 1f);
                float before = (hurlRelease - 0.2f) * seconds;
                Vector3 lead = target != null ? Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * ((before + flight) * 0.55f), 3.5f) : Vector3.zero;
                Vector3 goal = GroundBelow(feet + lead);
                if (Physics.Linecast(position + Vector3.up * 2.2f, goal + Vector3.up * 0.8f, out RaycastHit wall, solidMask, QueryTriggerInteraction.Ignore)) goal = GroundBelow(wall.point + wall.normal * 0.5f);
                mark.Value = goal;
                enemy.FaceNow(goal - position);
                WarnRpc(goal + Vector3.up * 0.05f, hurlRadius, before + flight, dangerColor);
                return;
            }
            if (!landed && f >= hurlRelease)
            {
                landed = true;
                Vector3 from = transform.TransformPoint(hurlPoint);
                float gap = Vector3.Distance(from, mark.Value);
                float flight = Mathf.Clamp(gap / hurlSpeed, 0.4f, 1f);
                var path = new EnemyLobPath { from = from, to = mark.Value + Vector3.up * 0.3f, arch = Mathf.Lerp(0.2f, 1.1f, Mathf.InverseLerp(4f, 16f, gap)), seconds = flight };
                EnemyLob.ServerQueue(mark.Value, flight, new EnemyLobImpact { radius = hurlRadius, damage = hurlDamage, knockback = 7f, source = DamageSource.Melee, attackerId = enemy.attackerId });
                HurlRpc(path);
            }
            if (f >= 1f) Rest(1f);
        }

        void Quake(PlayerAgent target, Vector3 position)
        {
            pulled++;
            Vector3 around = target != null ? target.transform.position : position + enemy.facing * 5f;
            Vector3 lead = target != null ? Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * rockWarn * 0.5f, 3.5f) : Vector3.zero;
            int count = rocksPerPull + (overtime.Value ? 1 : 0);
            for (int i = 0; i < count; i++)
            {
                Vector3 spot = around + (i == 0 ? pulled == 1 ? Vector3.zero : lead : Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(1.8f, 4.4f));
                if (Physics.Linecast(around + Vector3.up * 1.2f, spot + Vector3.up * 1.2f, solidMask, QueryTriggerInteraction.Ignore)) continue;
                Vector3 floor = GroundBelow(spot);
                if (Mathf.Abs(floor.y - around.y) > 1.6f || InSafeZone(floor) || !Roof(floor + Vector3.up * 1.6f, 12f, out Vector3 roof)) continue;
                float warn = rockWarn + i * 0.09f;
                EnemyLob.ServerQueue(floor, warn, new EnemyLobImpact { radius = rockRadius, damage = rockDamage, knockback = 2.5f, source = DamageSource.Melee, attackerId = enemy.attackerId });
                RockRpc(roof, floor, warn);
            }
        }

        void Inspect(float dt, float f, PlayerAgent target, Vector3 position)
        {
            Vector3 lamp = transform.TransformPoint(beamOrigin);
            if (f > 0.12f && f < 0.86f && target != null)
            {
                Vector3 want = target.transform.position + Vector3.up * 0.9f - lamp;
                Vector3 now = beamAim - lamp;
                now = Vector3.RotateTowards(now.normalized, want.normalized, beamTurn * (overtime.Value ? 1.25f : 1f) * dt, 0f) * Mathf.Clamp(want.magnitude, 3f, beamRange);
                beamAim = lamp + now;
                enemy.Face(now);
                beamSync -= dt;
                if (beamSync <= 0f && (beamAim - mark.Value).sqrMagnitude > 0.01f)
                {
                    beamSync = 0.1f;
                    mark.Value = beamAim;
                }
            }
            if (f > 0.22f && f < 0.84f)
            {
                beamClock += dt;
                if (beamClock >= beamTick)
                {
                    beamClock -= beamTick;
                    Burn(lamp);
                }
            }
            if (f >= 1f) Rest(0.7f);
        }

        void Burn(Vector3 lamp)
        {
            Vector3 way = (beamAim - lamp).normalized;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (!Fair(player)) continue;
                Vector3 chest = player.transform.position + Vector3.up * (player.motor != null && (player.motor.isCrouching || player.motor.isProne) ? 0.5f : 1.05f);
                Vector3 offset = chest - lamp;
                float slack = Mathf.Atan2(0.35f, offset.magnitude) * Mathf.Rad2Deg;
                if (offset.magnitude > beamRange || Vector3.Angle(way, offset) > beamAngle + slack || Physics.Linecast(lamp + way * 0.4f, chest, wallMask, QueryTriggerInteraction.Ignore)) continue;
                if (enemy.Hurt(player, beamDamage, way, DamageSource.Fire)) player.vitals.ApplySlow(22f, beamTick + 0.25f);
            }
        }

        void Slap(Vector3 position)
        {
            landed = true;
            int count = StrikeArc(position, enemy.facing, slapReach, 82f, 2f, slapDamage, Vector3.Cross(Vector3.up, enemy.facing) * 0.55f, 10f, 2.6f);
            if (count > 0) CryRpc(SfxId.MeleeHit, 1f, 0.62f);
        }

        void Summon(PlayerAgent target, Vector3 position)
        {
            if (target == null) return;
            Game.enemies.QueryRadius(position, whistleRange, nearby);
            for (int i = 0; i < nearby.Count; i++)
            {
                Enemy other = nearby[i];
                if (other == enemy || !other.isAlive || !other.isZoneNative || Mathf.Abs(other.transform.position.y - position.y) > 5f) continue;
                other.Pursue(target);
            }
            nearby.Clear();
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value != 0 ? EnemyAnim.Idle : next;

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (Time.time >= roarRest && enemy.health.Value > amount)
            {
                roarRest = Time.time + Random.Range(3.2f, 5.5f);
                CryRpc(hurtSound, 0.8f, hurtPitch * Random.Range(0.95f, 1.05f));
            }
            bool dark = phase.Value == blackout;
            if (dark) amount *= blackoutWeakness;
            if (!info.critical) return amount * (dark ? 0.85f : shell);
            if (dark) return amount;
            lampHurt += amount;
            bool bare = glass.Value >= 3;
            if (!bare)
            {
                byte stage = (byte)Mathf.Min(3, Mathf.FloorToInt(lampHurt / lampHealth * 3f));
                if (stage > glass.Value) glass.Value = stage;
                if (stage >= 3) Darken();
            }
            else
            {
                amount *= bareLamp;
                if (!blacked && lampHurt > lampHealth * 1.25f)
                {
                    blacked = true;
                    Darken();
                }
            }
            return phase.Value == blackout ? Mathf.Min(amount, enemy.health.Value - 1f) : amount;
        }

        void Darken()
        {
            lampHurt = 0f;
            enemy.Halt();
            Enter(blackout);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void WarnWhipRpc(Vector3 from, Vector3 to, float seconds)
        {
            Telegraph(BossTelegraphShape.Circle, to + Vector3.up * 0.05f, whipRadius, seconds, dangerColor);
            Vector3 way = Flat(to - from);
            if (way.magnitude > whipRadius + 0.6f) WarnLine(from + Vector3.up * 0.05f, to - way.normalized * whipRadius + Vector3.up * 0.05f, 0.7f, seconds, dangerColor);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SwingRpc(Vector3 origin, Vector3 way)
        {
            WarnCone(origin, way, swingReach.x + ballRadius + 0.2f, swingAngle * 2f, swingTime * 0.22f, dangerColor);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void HurlRpc(EnemyLobPath path)
        {
            Sfx.PlayAt(SfxId.AnchorSwing, path.from, 1f, 0.8f);
            released = true;
            if (!BossFx.canRender || ballPrefab == null) return;
            GameObject spawned = Pools.Spawn(ballPrefab, path.from, Quaternion.identity);
            if (spawned != null && spawned.TryGetComponent(out EnemyLobVisual visual)) visual.Launch(path);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BreakRpc(Vector3 at)
        {
            released = true;
            BossFx.Spawn(ballVfx, at, Quaternion.identity, 1f);
            BossFx.Shake(at, 20f, 0.45f);
            Sfx.PlayAt(SfxId.ForemanSlam, at, 1f, 1.1f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void DropRpc(Vector3 at)
        {
            released = true;
            BossFx.Spawn(ballVfx, GroundBelow(at) + Vector3.up * 0.3f, Quaternion.identity, 1f);
            Sfx.PlayAt(SfxId.ForemanSlam, at, 0.8f, 1.2f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void RockRpc(Vector3 roof, Vector3 floor, float seconds)
        {
            Telegraph(BossTelegraphShape.Circle, floor + Vector3.up * 0.05f, rockRadius, seconds, dangerColor);
            Vfx.Spawn(roofVfx, roof + Vector3.down * 0.05f, Quaternion.LookRotation(Vector3.down));
            if (BossFx.canRender && isActiveAndEnabled) StartCoroutine(Fall(roof, floor, seconds));
        }

        IEnumerator Fall(Vector3 roof, Vector3 floor, float seconds)
        {
            yield return new WaitForSeconds(Mathf.Max(0f, seconds - rockFall));
            GameObject spawned = Pools.Spawn(rockPrefab, roof, Quaternion.identity);
            if (spawned == null || !spawned.TryGetComponent(out EnemyLobVisual visual)) yield break;
            visual.Launch(new EnemyLobPath { from = roof + Vector3.down * 0.3f, to = floor + Vector3.up * 0.25f, arch = Vector3.Distance(roof, floor) * 0.12f, seconds = rockFall });
            Sfx.PlayAt(SfxId.StalactiteFall, roof, 0.7f, Random.Range(0.9f, 1.05f));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => nearby.Clear();
    }
}
