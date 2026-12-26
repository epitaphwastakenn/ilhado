using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(BeastBody))]
    public class EnemyBehaviourGeodeSpider : EnemyBehaviour
    {
        const byte crouching = 1;
        const byte leaping = 2;
        const byte landing = 3;
        const byte clinging = 4;
        const byte aiming = 5;
        const byte spitting = 6;
        const byte fallen = 7;
        const byte rising = 8;
        const byte biting = 9;
        const int holdMask = Layers.worldMask | Layers.structureMask;
        const int blockMask = Layers.worldMask | Layers.structureMask | Layers.defaultMask;
        const int arcSteps = 7;

        public float crouchTime = 0.42f;
        public float leapSpeed = 13.5f;
        public float landTime = 0.46f;
        public float standOff = 0.62f;
        public Vector2 perchHeight = new Vector2(2.2f, 9.5f);
        public Vector2 perchRange = new Vector2(3.5f, 13f);
        public float perchReach = 17f;
        public Vector2 perchPause = new Vector2(3.5f, 6f);
        public float aimTime = 0.85f;
        public float spitTime = 0.62f;
        public Vector2 spitPause = new Vector2(1.5f, 2.7f);
        public Vector2 spitRange = new Vector2(3f, 19f);
        public int spitsPerPerch = 3;
        public float globSpeed = 15f;
        public float globArch = 0.7f;
        public float globRadius = 1.3f;
        public float globDamage = 7f;
        public float webRadius = 2.3f;
        public float webSeconds = 7f;
        public float webSlow = 50f;
        public float wrapSlow = 60f;
        public float wrapSeconds = 2.4f;
        public float pounceRange = 11f;
        public float pounceRadius = 1.55f;
        public float pounceDamage = 17f;
        public float biteRange = 2.2f;
        public float biteTime = 0.95f;
        public float biteMark = 0.56f;
        public float biteDamage = 14f;
        public float gripShare = 0.24f;
        public float fallTime = 2.5f;
        public float riseTime = 0.6f;
        public float bellyWeakness = 1.6f;
        public Color dangerColor = new Color(0.78f, 0.42f, 1f, 1f);
        public Transform spinneret;
        public Transform globSwell;
        public GameObject globPrefab;
        public EnemyWeb webPrefab;
        public GameObject splatVfx;
        public GameObject landVfx;

        readonly NetworkVariable<Vector3> surface = new NetworkVariable<Vector3>(Vector3.up);

        BeastBody body;
        Transform shell;
        Vector3 restHead;
        Vector3 from;
        Vector3 to;
        float arch;
        float leapSeconds;
        float spitWait = 1f;
        float perchWait = 0.4f;
        float biteWait;
        float pounceWait = 2f;
        float creepWait;
        Vector3 creep;
        float gripLost;
        float lonely;
        int spits;
        bool pounce;
        bool landed;
        bool homed;
        float glow = 1f;
        float swell;
        float hold;
        Vector3 shownNormal = Vector3.up;
        Vector3 surfaceGoal = Vector3.up;
        float holdTimer;
        float slopeFollow;

        bool onWall => surface.Value.y < 0.75f;
        public override bool isBusy => phase.Value != 0 && phase.Value != clinging;
        public override bool passesPlayers => phase.Value == leaping;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<BeastBody>();
            slopeFollow = body.slopeFollow;
            shell = transform.Find("Hitbox");
            restHead = enemy.headCenter;
            Slim(0.45f, 1.1f);
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            body.Dress(enemy.lookSeed);
            shownNormal = surface.Value;
            hold = onWall ? 1f : 0f;
        }

        public override void Enlarge(float scale)
        {
            standOff *= scale;
            globRadius *= 1.3f;
            webRadius *= 1.3f;
            pounceRadius *= 1.45f;
            biteRange *= scale * 0.9f;
            gripShare = 0.09f;
            perchHeight.x *= 1.4f;
        }

        public override void ServerBegin()
        {
            surface.Value = Vector3.up;
            spitWait = Random.Range(0.8f, 2f);
            homed = enemy.isChampion;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (spitWait > 0f) spitWait -= dt;
            if (perchWait > 0f) perchWait -= dt;
            if (biteWait > 0f) biteWait -= dt;
            if (pounceWait > 0f) pounceWait -= dt;
            PlayerAgent target = enemy.target;
            if (!homed) Settle(position);
            switch (phase.Value)
            {
                case crouching:
                    if (target != null) enemy.Face(target.transform.position - position);
                    if (phaseClock >= crouchTime) Launch(position);
                    return true;
                case leaping:
                    return true;
                case landing:
                    if (phaseClock >= landTime) Enter(onWall ? clinging : (byte)0);
                    return true;
                case clinging:
                    Cling(target, position, dt);
                    return true;
                case aiming:
                    Aim(target, position);
                    return true;
                case spitting:
                    if (phaseClock >= spitTime) Enter(onWall ? clinging : (byte)0);
                    return true;
                case fallen:
                    if (phaseClock >= fallTime) Enter(rising);
                    return true;
                case rising:
                    if (phaseClock < riseTime) return true;
                    perchWait = 0.3f;
                    Enter(0);
                    return true;
                case biting:
                    if (target != null && phaseClock < biteMark - 0.2f) enemy.Face(target.transform.position - position);
                    if (phaseClock > biteMark - 0.12f && phaseClock < biteMark + 0.05f) desired = enemy.facing * 4f;
                    if (!landed && phaseClock >= biteMark) Bite(position, enemy.facing, biteRange + 0.3f, 62f, biteDamage);
                    if (phaseClock >= biteTime) Enter(0);
                    return true;
            }
            if (target == null) return false;
            enemy.HoldAttack(0.5f);
            Vector3 offset = target.transform.position - position;
            float distance = Flat(offset).magnitude;
            if (enemy.isStaggered) return false;
            bool sees = enemy.Reaches(target);
            if (sees && biteWait <= 0f && distance < biteRange && Mathf.Abs(offset.y) < 1.6f && Vector3.Angle(enemy.facing, Flat(offset)) < 60f)
            {
                biteWait = enemy.TrialRest(biteTime + Random.Range(0.3f, 0.7f), biteMark);
                landed = false;
                Enter(biting);
                CryRpc(SfxId.SpiderHiss, 1f, 1.15f);
                return true;
            }
            if (sees && TryPounce(target, position, distance)) return true;
            if (perchWait <= 0f && enemy.isGrounded)
            {
                perchWait = Random.Range(perchPause.x, perchPause.y);
                if (FindPerch(target.transform.position, position, out Vector3 spot, out Vector3 normal))
                {
                    BeginLeap(spot, normal, false);
                    return true;
                }
            }
            if (!sees || spitWait > 0f || distance < spitRange.x || distance > spitRange.y) return false;
            Enter(aiming);
            CryRpc(SfxId.SpiderHiss, 1f, Random.Range(0.92f, 1.04f));
            return true;
        }

        void Settle(Vector3 position)
        {
            homed = true;
            if (enemy.isRoamer || enemy.target != null) return;
            for (int attempt = 0; attempt < 3; attempt++)
            {
                if (!FindPerch(position, position, out Vector3 spot, out Vector3 normal)) continue;
                surface.Value = normal;
                enemy.SetSolid(false);
                transform.position = Seat(spot, normal);
                Enter(clinging);
                return;
            }
        }

        Vector3 Seat(Vector3 spot, Vector3 normal) => spot + normal * standOff - Vector3.up * (enemy.height * 0.5f);

        bool FindPerch(Vector3 around, Vector3 position, out Vector3 spot, out Vector3 normal)
        {
            spot = position;
            normal = Vector3.up;
            Vector3 eye = around + Vector3.up * 1.5f;
            Vector3 chest = enemy.center;
            float best = float.MaxValue;
            float start = Random.Range(0f, 360f);
            for (int i = 0; i < 14; i++)
            {
                float pitch = i % 3 == 0 ? Random.Range(48f, 88f) : Random.Range(14f, 48f);
                Vector3 ray = Quaternion.Euler(-pitch, start + i * 137f, 0f) * Vector3.forward;
                if (!Physics.Raycast(eye, ray, out RaycastHit hit, perchReach, holdMask, QueryTriggerInteraction.Ignore) || hit.normal.y > 0.35f) continue;
                float high = hit.point.y - around.y;
                float flat = Planar(hit.point, around);
                if (high < perchHeight.x || high > perchHeight.y || flat > perchRange.y || flat < perchRange.x && hit.normal.y > -0.5f) continue;
                Vector3 room = hit.point + hit.normal * (standOff + 0.1f);
                if ((room - chest).magnitude > perchReach || Physics.CheckSphere(room, standOff * 0.7f, holdMask, QueryTriggerInteraction.Ignore) || Physics.Linecast(chest, room, holdMask, QueryTriggerInteraction.Ignore)) continue;
                if (InSafeZone(hit.point) || Deadzone.Contains(hit.point, 4f)) continue;
                float score = Mathf.Abs(flat - 6.5f) + Mathf.Abs(high - 4.5f) * 0.6f + (room - chest).magnitude * 0.25f + Random.Range(0f, 2.5f);
                if (score >= best) continue;
                best = score;
                spot = hit.point;
                normal = hit.normal;
            }
            return best < float.MaxValue;
        }

        bool TryPounce(PlayerAgent target, Vector3 position, float distance)
        {
            if (pounceWait > 0f || distance > pounceRange || distance < 1.6f && !onWall || IsSheltered(target)) return false;
            bool caught = EnemyLob.IsSnared(target);
            if (!caught && Random.value > 0.012f) return false;
            pounceWait = enemy.TrialRest(Random.Range(4.5f, 7.5f), crouchTime);
            Vector3 lead = Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * 0.5f, 3f);
            BeginLeap(GroundBelow(target.transform.position + lead), Vector3.up, true);
            return true;
        }

        void BeginLeap(Vector3 spot, Vector3 normal, bool attack)
        {
            pounce = attack;
            to = attack || normal.y > 0.75f ? spot + Vector3.up * 0.05f : Seat(spot, normal);
            surfaceGoal = normal;
            enemy.Halt();
            Enter(crouching);
            Vector3 way = to - transform.position;
            leapSeconds = Mathf.Clamp(way.magnitude / leapSpeed, 0.32f, 0.95f);
            arch = attack ? 0.9f + way.magnitude * 0.06f : 0.35f + way.magnitude * 0.03f;
            if (attack) WarnRpc(spot + Vector3.up * 0.05f, pounceRadius, crouchTime + leapSeconds, dangerColor);
            CryRpc(SfxId.SpiderHiss, attack ? 1f : 0.55f, attack ? 0.85f : 1.35f);
        }

        void Launch(Vector3 position)
        {
            from = position;
            enemy.SetSolid(false);
            enemy.Halt();
            gripLost = 0f;
            surface.Value = surfaceGoal;
            enemy.Face(to - from);
            Enter(leaping);
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            switch (phase.Value)
            {
                case leaping:
                    Fly();
                    return true;
                case crouching:
                case landing:
                case clinging:
                case aiming:
                case spitting:
                    return onWall;
            }
            return false;
        }

        void Fly()
        {
            float t = Mathf.Clamp01(phaseClock / leapSeconds);
            transform.position = Vector3.LerpUnclamped(from, to, t) + Vector3.up * (4f * arch * t * (1f - t));
            if (t < 1f) return;
            spits = 0;
            if (onWall)
            {
                spitWait = Mathf.Max(spitWait, 0.55f);
                creepWait = Random.Range(1.4f, 3f);
                Enter(landing);
                return;
            }
            enemy.Relocate(to);
            enemy.SetSolid(true);
            enemy.Halt();
            Enter(landing);
            LandRpc(to, pounce);
            if (pounce) Pounced();
            pounce = false;
        }

        void Pounced()
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - transform.position;
                if (Mathf.Abs(offset.y) > 1.9f || Flat(offset).magnitude > pounceRadius || !enemy.Reaches(player)) continue;
                Vector3 push = Flat(offset).sqrMagnitude > 0.01f ? Flat(offset).normalized : enemy.facing;
                Poison(player, push, pounceDamage);
                if (player.motor != null) player.motor.ServerKnock(push * 4f + Vector3.up * 1.6f);
            }
        }

        void Poison(PlayerAgent player, Vector3 push, float amount)
        {
            if (!enemy.Hurt(player, amount, push, DamageSource.Melee)) return;
            if (player.isAlive) player.vitals.ApplyPoison(3f, 4f);
            CryRpc(SfxId.MeleeHit, 0.9f, 1.3f);
        }

        void Bite(Vector3 position, Vector3 toward, float range, float angle, float amount)
        {
            landed = true;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - position;
                if (Mathf.Abs(offset.y) > 1.8f || Flat(offset).magnitude > range || Vector3.Angle(toward, Flat(offset)) > angle || !enemy.Reaches(player)) continue;
                Poison(player, toward, amount);
            }
        }

        void Cling(PlayerAgent target, Vector3 position, float dt)
        {
            if (!StillHolds(position))
            {
                Drop();
                return;
            }
            if (target == null)
            {
                lonely += dt;
                if (enemy.isLeaving || lonely > 45f && Planar(position, enemy.home) > enemy.patrolRadius + 12f) HopDown(position);
                return;
            }
            lonely = 0f;
            enemy.Face(target.transform.position - position);
            Creep(position, dt);
            float distance = Planar(target.transform.position, position);
            bool sees = enemy.Reaches(target);
            if (sees && TryPounce(target, position, distance)) return;
            if (sees && spitWait <= 0f && spits < spitsPerPerch && distance < spitRange.y)
            {
                Enter(aiming);
                CryRpc(SfxId.SpiderHiss, 1f, Random.Range(0.92f, 1.04f));
                return;
            }
            if (perchWait > 0f || spits < spitsPerPerch && sees && distance < spitRange.y) return;
            perchWait = Random.Range(perchPause.x, perchPause.y);
            if (FindPerch(target.transform.position, position, out Vector3 spot, out Vector3 normal)) BeginLeap(spot, normal, false);
            else if (distance > spitRange.y || !sees) HopDown(position);
            else spits = 0;
        }

        void HopDown(Vector3 position)
        {
            Vector3 away = position + Flat(surface.Value) * 1.6f;
            Vector3 spot = Physics.Raycast(away + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 24f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.point : EnemyManager.GroundAt(away);
            BeginLeap(spot, Vector3.up, false);
        }

        bool StillHolds(Vector3 position)
        {
            holdTimer -= Time.deltaTime;
            if (holdTimer > 0f) return true;
            holdTimer = 0.4f;
            Vector3 middle = position + Vector3.up * (enemy.height * 0.5f);
            return Physics.Raycast(middle, -surface.Value, standOff + 0.6f, holdMask, QueryTriggerInteraction.Ignore);
        }

        void Creep(Vector3 position, float dt)
        {
            creepWait -= dt;
            if (creepWait <= 0f)
            {
                bool still = creep.sqrMagnitude > 0.01f;
                creepWait = still ? Random.Range(1.2f, 2.6f) : Random.Range(0.5f, 1.1f);
                creep = still ? Vector3.zero : Vector3.ProjectOnPlane(Random.onUnitSphere, surface.Value).normalized;
            }
            if (creep.sqrMagnitude < 0.01f) return;
            Vector3 middle = position + Vector3.up * (enemy.height * 0.5f);
            Vector3 next = middle + creep * (1.9f * dt);
            if (Physics.CheckSphere(next + creep * 0.35f, standOff * 0.55f, holdMask, QueryTriggerInteraction.Ignore) || !Physics.Raycast(next, -surface.Value, out RaycastHit hit, standOff + 0.45f, holdMask, QueryTriggerInteraction.Ignore) || Vector3.Angle(hit.normal, surface.Value) > 32f || hit.normal.y > 0.5f)
            {
                creep = Vector3.zero;
                return;
            }
            if (Vector3.Angle(hit.normal, surface.Value) > 3f) surface.Value = hit.normal;
            transform.position = Seat(hit.point, hit.normal);
        }

        void Aim(PlayerAgent target, Vector3 position)
        {
            if (target == null)
            {
                Enter(onWall ? clinging : (byte)0);
                spitWait = 0.8f;
                return;
            }
            enemy.Face(target.transform.position - position);
            if (phaseClock < aimTime) return;
            spits++;
            spitWait = enemy.TrialRest(Random.Range(spitPause.x, spitPause.y), aimTime);
            if (!TryGlob(target, out EnemyLobPath path))
            {
                Enter(onWall ? clinging : (byte)0);
                return;
            }
            Enter(spitting);
            var impact = new EnemyLobImpact { radius = globRadius, damage = globDamage, slowPercent = wrapSlow, slowSeconds = wrapSeconds, poolSeconds = webSeconds, poolRadius = webRadius, poolSlow = webSlow, source = DamageSource.Melee, attackerId = enemy.attackerId };
            EnemyLob.ServerQueue(path.to, path.seconds, impact);
            GlobRpc(path);
        }

        bool TryGlob(PlayerAgent target, out EnemyLobPath path)
        {
            Vector3 start = enemy.center + Vector3.up * 0.4f + surface.Value * 0.35f + enemy.facing * 0.3f;
            Vector3 feet = target.transform.position;
            float seconds = Mathf.Clamp(Vector3.Distance(feet, start) / globSpeed, 0.42f, 1.25f);
            Vector3 lead = Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * (seconds * 0.75f), 5f);
            path = new EnemyLobPath { from = start, to = GroundBelow(feet + lead), arch = globArch, seconds = seconds };
            if (Clear(path)) return true;
            path.to = GroundBelow(feet);
            if (Clear(path)) return true;
            path.arch = 0.15f;
            return Clear(path);
        }

        static bool Clear(EnemyLobPath path)
        {
            Vector3 last = path.from;
            for (int i = 1; i <= arcSteps; i++)
            {
                Vector3 next = path.At(i / (float)arcSteps);
                if (i == arcSteps) next += Vector3.up * 0.4f;
                if (Physics.Linecast(last, next, blockMask, QueryTriggerInteraction.Ignore)) return false;
                last = next;
            }
            return true;
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (phase.Value == fallen) return amount * bellyWeakness;
            if (phase.Value == 0 || phase.Value == rising || phase.Value == biting || !onWall) return amount;
            gripLost += amount * (info.source == DamageSource.Explosion ? 3f : info.critical ? 1.6f : 1f);
            if (gripLost >= enemy.healthMax.Value * gripShare && enemy.health.Value > amount) Drop();
            return amount;
        }

        void Drop()
        {
            Vector3 away = surface.Value;
            gripLost = 0f;
            surface.Value = Vector3.up;
            Vector3 middle = transform.position + Vector3.up * (enemy.height * 0.5f);
            enemy.Relocate(middle + away * 0.25f - Vector3.up * (enemy.height * 0.5f));
            enemy.SetSolid(true);
            enemy.Halt();
            enemy.Shove(Flat(away).normalized * 4f);
            Enter(fallen);
            CryRpc(SfxId.SpiderHiss, 1f, 1.5f);
        }

        public override void ServerDied(DamageInfo info)
        {
            surface.Value = Vector3.up;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void GlobRpc(EnemyLobPath path)
        {
            Vector3 start = spinneret != null && (spinneret.position - path.from).sqrMagnitude < 9f * transform.localScale.x ? spinneret.position : path.from;
            Telegraph(BossTelegraphShape.Circle, path.to, globRadius, path.seconds, dangerColor);
            Sfx.PlayAt(SfxId.SpiderWeb, start, 1f, Random.Range(0.94f, 1.06f));
            path.from = start;
            StartCoroutine(Spread(path));
            if (!BossFx.canRender || globPrefab == null) return;
            GameObject glob = Pools.Spawn(globPrefab, start, Quaternion.identity);
            EnemyLobVisual visual = glob != null ? glob.GetComponent<EnemyLobVisual>() : null;
            if (visual != null) visual.Launch(path);
        }

        System.Collections.IEnumerator Spread(EnemyLobPath path)
        {
            yield return new WaitForSeconds(path.seconds);
            if (!BossFx.canRender || webPrefab == null) yield break;
            Vector3 normal = Physics.Raycast(path.to + Vector3.up * 0.8f, Vector3.down, out RaycastHit hit, 2f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.normal : Vector3.up;
            Vector3 at = hit.collider != null ? hit.point : path.to;
            EnemyWeb web = Pools.Spawn(webPrefab, at + normal * 0.06f, Quaternion.FromToRotation(Vector3.up, normal) * Quaternion.Euler(0f, path.to.x * 97f % 360f, 0f));
            if (web != null) web.Show(webRadius, webSeconds);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void LandRpc(Vector3 at, bool hard)
        {
            BossFx.Spawn(landVfx, at, Quaternion.identity, (hard ? 1.2f : 0.7f) * transform.localScale.x);
            Sfx.PlayAt(SfxId.CrystalCrawl, at, 1f, 0.75f);
            if (hard) BossFx.Shake(at, 9f, 0.2f);
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == 0 ? next : EnemyAnim.Idle;

        protected override void ShowPhase(byte value)
        {
            switch (value)
            {
                case crouching:
                    body.PlayFor("agachar", crouchTime, 0.08f);
                    break;
                case leaping:
                    body.Play("voo", 0.08f);
                    break;
                case landing:
                    body.PlayFor("pouso", landTime, 0.05f);
                    break;
                case aiming:
                    body.PlayFor("mirar", aimTime, 0.12f);
                    break;
                case spitting:
                    body.PlayFor("cuspir", spitTime, 0.03f);
                    break;
                case fallen:
                    body.Play("caida", 0.18f);
                    break;
                case rising:
                    body.PlayFor("levantar", riseTime, 0.05f);
                    break;
                case biting:
                    body.PlayFor("morder", biteTime, 0.08f);
                    break;
                default:
                    body.Stop(0.2f);
                    break;
            }
        }

        protected override void Animate(float dt)
        {
            Shine(dt);
            if (look.isDead)
            {
                hold = Mathf.MoveTowards(hold, 0f, dt * 6f);
                body.slopeFollow = hold > 0f ? 0f : slopeFollow;
                body.Fall(dt);
                if (hold > 0f) Hang(dt);
                else look.poseOffset = Vector3.zero;
                return;
            }
            bool walled = onWall;
            hold = Mathf.MoveTowards(hold, walled ? 1f : 0f, dt * 3.2f);
            bool bare = hold <= 0f && !walled;
            body.slopeFollow = bare ? slopeFollow : 0f;
            body.Tick(dt);
            if (!bare) Hang(dt);
            else
            {
                shownNormal = Vector3.up;
                look.poseOffset = Vector3.zero;
                if (shell != null && shell.localRotation != Quaternion.identity) shell.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                enemy.headCenter = restHead;
            }
        }

        void Hang(float dt)
        {
            shownNormal = Vector3.Slerp(shownNormal, surface.Value, 1f - Mathf.Exp(-9f * dt)).normalized;
            Vector3 lean = Vector3.ProjectOnPlane(transform.forward * (0.3f + Mathf.Abs(shownNormal.y)) + Vector3.down * (1f - Mathf.Abs(shownNormal.y)), shownNormal);
            if (lean.sqrMagnitude < 0.001f) lean = Vector3.ProjectOnPlane(transform.forward, shownNormal);
            Quaternion inverse = Quaternion.Inverse(transform.rotation);
            Quaternion facing = Quaternion.LookRotation(lean.sqrMagnitude > 0.0001f ? lean : transform.forward, shownNormal);
            Quaternion tilt = Quaternion.Slerp(look.poseTilt, inverse * facing, 1f - Mathf.Exp(-14f * dt));
            Vector3 offset = inverse * (Vector3.up * (enemy.height * 0.5f) - shownNormal * standOff) / transform.localScale.x * hold;
            look.poseTilt = tilt;
            look.poseOffset = offset;
            if (shell != null) shell.SetLocalPositionAndRotation(offset, tilt);
            enemy.headCenter = offset + tilt * restHead;
        }

        void Shine(float dt)
        {
            float goal = 0.7f + Mathf.Sin(Time.time * 1.9f + body.seed) * 0.22f;
            float bulb = 0f;
            if (phase.Value == aiming)
            {
                float t = Mathf.Clamp01(phaseAge / aimTime);
                goal = 0.9f + 1.9f * t;
                bulb = t;
            }
            else if (phase.Value == fallen) goal = 2.4f + Mathf.Sin(Time.time * 10f) * 0.6f;
            if (look.isDead) goal = 0f;
            glow = Mathf.MoveTowards(glow, goal, dt * 6f);
            swell = Mathf.MoveTowards(swell, bulb, dt * (bulb > swell ? 4f : 20f));
            body.Glow(0, look.isDead ? glow : 1.1f);
            body.Glow(1, glow);
            if (globSwell != null) globSwell.localScale = Vector3.one * (0.0001f + swell * (1.1f + Mathf.Sin(Time.time * 38f) * 0.07f));
        }
    }
}
