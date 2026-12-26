using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [RequireComponent(typeof(BeastBody))]
    public class EnemyBehaviourLumeBat : EnemyBehaviour
    {
        const byte flying = 0;
        const byte hanging = 1;
        const byte waking = 2;
        const byte dropping = 3;
        const byte opening = 4;
        const byte lunging = 5;
        const byte climbing = 6;
        const byte dazed = 7;
        const int holdMask = Layers.worldMask | Layers.structureMask;
        const float probeInterval = 0.16f;
        const float vaultReach = 260f;
        const float noiseReach = 15f;

        static readonly Dictionary<ulong, float> turns = new Dictionary<ulong, float>();
        static readonly List<Enemy> flock = new List<Enemy>(16);

        public float hangLength = 0.98f;
        public Vector2 vaultStart = new Vector2(22f, 34f);
        public Vector2 roostHeight = new Vector2(2.7f, 32f);
        public float roostSearch = 7f;
        public float senseRadius = 6.5f;
        public float senseDepth = 30f;
        public float wakeTime = 0.8f;
        public float dropSpeed = 17f;
        public float dropReach = 8.5f;
        public float dropRadius = 1.75f;
        public float dropDamage = 13f;
        public float openHeight = 1.35f;
        public float openTime = 0.5f;
        public float orbit = 4.6f;
        public float altitude = 2.7f;
        public float openAltitude = 8.5f;
        public float climbSpeed = 8f;
        public float lungeTime = 1.05f;
        public float lungeMark = 0.42f;
        public float lungeSpeed = 13f;
        public float lungeRange = 1.2f;
        public float biteDamage = 8f;
        public Vector2 lungePause = new Vector2(1.1f, 2.4f);
        public float turnGap = 0.75f;
        public float dazeTime = 1.6f;
        public float dazeShare = 0.34f;
        public float dazedWeakness = 1.5f;
        public Color dangerColor = new Color(0.3f, 0.86f, 1f, 1f);
        public GameObject openVfx;
        public GameObject dripVfx;

        BeastBody body;
        Vector3 velocity;
        Vector3 roost;
        Vector3 aim;
        bool hasRoost;
        bool vaulted;
        bool struck;
        float lungeWait;
        int lunges;
        float side = 1f;
        float floor;
        float roof;
        float probeTimer;
        float stir = -1f;
        float calm;
        float glow = 1f;
        float bank;
        float lastYaw;
        float dripTimer;
        Vector3 lungeWay;

        public override bool isBusy => phase.Value != flying;
        public override bool passesPlayers => phase.Value != hanging && phase.Value != dazed;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<BeastBody>();
            body.slopeFollow = 0f;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            body.Dress(enemy.lookSeed);
            lastYaw = transform.eulerAngles.y;
        }

        public override void Enlarge(float scale)
        {
            hangLength *= scale;
            dropRadius *= 1.6f;
            lungeRange *= scale * 0.85f;
            altitude += 1.1f;
            orbit *= 1.35f;
            openHeight *= 1.3f;
        }

        public override void ServerBegin()
        {
            side = Random.value < 0.5f ? -1f : 1f;
            lungeWait = Random.Range(0.8f, 2f);
            Vector3 spot = transform.position;
            Feel(spot, 1f);
            if (!enemy.isChampion && FindRoost(spot, roostSearch, roostHeight.y, out roost))
            {
                Perch();
                return;
            }
            enemy.Relocate(spot + Vector3.up * Mathf.Min(altitude + Random.Range(0f, 1.5f), Mathf.Max(0.6f, roof - spot.y - 1.2f)));
        }

        void Perch()
        {
            hasRoost = true;
            velocity = Vector3.zero;
            enemy.SetSolid(false);
            transform.position = roost - Vector3.up * hangLength;
            stir = -1f;
            Enter(hanging);
        }

        static bool FindRoost(Vector3 around, float spread, float tallest, out Vector3 point)
        {
            point = around;
            float best = float.MaxValue;
            for (int i = 0; i < 9; i++)
            {
                Vector2 offset = i == 0 ? Vector2.zero : Random.insideUnitCircle * spread;
                Vector3 start = around + new Vector3(offset.x, 1.3f, offset.y);
                if (i > 0 && Physics.Linecast(around + Vector3.up * 1.3f, start, holdMask, QueryTriggerInteraction.Ignore)) continue;
                if (!Physics.Raycast(start, Vector3.up, out RaycastHit hit, tallest, holdMask, QueryTriggerInteraction.Ignore) || hit.normal.y > -0.3f || hit.distance < 1.6f) continue;
                if (Physics.CheckSphere(hit.point - Vector3.up * 0.75f, 0.36f, holdMask, QueryTriggerInteraction.Ignore)) continue;
                float score = Mathf.Abs(hit.distance - 5.5f) + Random.Range(0f, 1.5f);
                if (score >= best) continue;
                best = score;
                point = hit.point;
            }
            return best < float.MaxValue;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (enemy.isRoamer && !vaulted) FromVault(position);
            return true;
        }

        void FromVault(Vector3 position)
        {
            vaulted = true;
            if (phase.Value == hanging || !Physics.Raycast(position + Vector3.up * 2f, Vector3.up, out RaycastHit hit, vaultReach, holdMask, QueryTriggerInteraction.Ignore) || hit.distance < 12f) return;
            float high = Mathf.Min(hit.distance - Random.Range(1f, 6f), Random.Range(vaultStart.x, vaultStart.y));
            enemy.Relocate(position + new Vector3(Random.Range(-2f, 2f), 2f + high, Random.Range(-2f, 2f)));
            velocity = Vector3.down * 6f;
        }

        void Feel(Vector3 position, float dt)
        {
            probeTimer -= dt;
            if (probeTimer > 0f) return;
            probeTimer = probeInterval;
            floor = Physics.Raycast(position + Vector3.up * 0.3f, Vector3.down, out RaycastHit ground, 60f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? ground.point.y : SurfaceAt(position);
            TerrainGenerator terrain = Game.terrain;
            if (terrain != null && terrain.isGenerated) floor = Mathf.Max(floor, terrain.WaterLevelAt(position.x, position.z));
            roof = Physics.Raycast(position + Vector3.up * 0.2f, Vector3.up, out RaycastHit top, 12f, holdMask, QueryTriggerInteraction.Ignore) ? top.point.y : position.y + 12f;
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            PlayerAgent target = enemy.target;
            if (lungeWait > 0f) lungeWait -= dt;
            switch (phase.Value)
            {
                case hanging:
                    Hang(target, position, dt);
                    return true;
                case waking:
                    if (target != null) enemy.Face(target.transform.position - position);
                    if (phaseClock >= wakeTime) LetGo(target, position);
                    return true;
            }
            Feel(position, dt);
            Vector3 wanted;
            float agility = 5f;
            switch (phase.Value)
            {
                case dropping:
                    wanted = Flat(aim - position).normalized * Mathf.Min(7f, Planar(aim, position) * 5f) + Vector3.down * dropSpeed;
                    agility = 9f;
                    if (position.y - floor <= openHeight || phaseClock > 5f) Open(position);
                    break;
                case opening:
                    wanted = Vector3.up * 2.6f;
                    agility = 14f;
                    if (phaseClock >= openTime) Enter(flying);
                    break;
                case lunging:
                    wanted = Lunge(target, position);
                    agility = phaseClock < lungeMark ? 6f : 26f;
                    break;
                case climbing:
                    wanted = Climb(target, position);
                    agility = 6f;
                    break;
                case dazed:
                    wanted = Vector3.down * (position.y - floor > 0.35f ? 8f : 0f);
                    agility = 7f;
                    if (phaseClock >= dazeTime)
                    {
                        lunges = 0;
                        Enter(flying);
                    }
                    break;
                default:
                    wanted = target != null ? Hunt(target, position, dt) : Roam(position, dt);
                    break;
            }
            byte now = phase.Value;
            if (now == hanging) return true;
            velocity = Vector3.Lerp(velocity, wanted * (now == dropping ? 1f : enemy.speedScale), 1f - Mathf.Exp(-agility * dt));
            CollisionFlags touched = enemy.Glide(velocity, dt);
            if (touched == CollisionFlags.None) return true;
            if (now == dropping && phaseClock > 0.12f) Open(transform.position);
            else if ((touched & CollisionFlags.Sides) != 0) side = -side;
            return true;
        }

        void Hang(PlayerAgent target, Vector3 position, float dt)
        {
            if (!Physics.Raycast(position + Vector3.up * (hangLength * 0.4f), Vector3.up, hangLength, holdMask, QueryTriggerInteraction.Ignore) && phaseClock > 0.5f)
            {
                hasRoost = false;
                Wake();
                return;
            }
            if (enemy.isLeaving)
            {
                Wake();
                return;
            }
            if (stir > 0f)
            {
                stir -= dt;
                if (stir <= 0f) Wake();
                return;
            }
            if (Bothered(target, position) || Beneath(position))
            {
                Wake();
                Rouse(position);
            }
        }

        bool Bothered(PlayerAgent target, Vector3 position)
        {
            if (target == null || phaseClock < 0.6f) return false;
            float distance = Planar(target.transform.position, position);
            return distance < senseRadius + 2f || enemy.isAlerted && distance < noiseReach;
        }

        bool Beneath(Vector3 position)
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = position - player.transform.position;
                if (offset.y < 0f || offset.y > senseDepth || Flat(offset).sqrMagnitude > senseRadius * senseRadius) continue;
                PlayerTrace trace = Game.enemies.TraceOf(player);
                if (trace != null && trace.crouched && trace.speed < 2.2f && Flat(offset).sqrMagnitude > 4f || !enemy.Reaches(player)) continue;
                enemy.ServerAlert(player);
                enemy.Pursue(player);
                return true;
            }
            return false;
        }

        void Wake()
        {
            stir = -1f;
            Enter(waking);
        }

        void Rouse(Vector3 position)
        {
            CryRpc(SfxId.BatSwarm, 1f, Random.Range(0.95f, 1.05f));
            Game.enemies.QueryRadius(position, 11f, flock);
            float delay = 0.18f;
            for (int i = 0; i < flock.Count; i++)
            {
                if (flock[i] == enemy || !(flock[i].special is EnemyBehaviourLumeBat mate) || mate.phase.Value != hanging || mate.stir > 0f) continue;
                mate.stir = delay + Random.Range(0f, 0.2f);
                delay += 0.32f;
                if (enemy.target != null) flock[i].ServerAlert(enemy.target);
            }
            flock.Clear();
        }

        void LetGo(PlayerAgent target, Vector3 position)
        {
            enemy.SetSolid(true);
            velocity = Vector3.down * 2f;
            if (target != null && Planar(target.transform.position, position) < dropReach && target.transform.position.y < position.y - 1.6f && enemy.Reaches(target))
            {
                BeginDrop(target, position);
                return;
            }
            Enter(flying);
        }

        void BeginDrop(PlayerAgent target, Vector3 position)
        {
            float fall = Mathf.Max(0.35f, (position.y - target.transform.position.y - openHeight) / (dropSpeed * 0.86f));
            aim = target.transform.position + Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * Mathf.Min(fall, 0.9f), 4f);
            aim = position + Vector3.ClampMagnitude(Flat(aim - position), dropReach);
            Vector3 ground = Physics.Raycast(new Vector3(aim.x, target.transform.position.y + 2f, aim.z), Vector3.down, out RaycastHit hit, 9f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.point : new Vector3(aim.x, target.transform.position.y, aim.z);
            Enter(dropping);
            WarnRpc(ground + Vector3.up * 0.05f, dropRadius, fall + 0.08f, dangerColor);
            CryRpc(SfxId.BatDrop, 1f, Random.Range(0.94f, 1.08f));
        }

        void Open(Vector3 position)
        {
            Enter(opening);
            velocity = Vector3.up * 3.2f;
            lunges = 0;
            lungeWait = enemy.TrialRest(Random.Range(lungePause.x, lungePause.y), wakeTime);
            Vector3 ground = new Vector3(position.x, Mathf.Max(floor, position.y - openHeight - 0.4f), position.z);
            OpenRpc(ground);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - ground;
                if (Mathf.Abs(offset.y) > 1.9f || Flat(offset).magnitude > dropRadius || !enemy.Reaches(player)) continue;
                Vector3 push = Flat(offset).sqrMagnitude > 0.01f ? Flat(offset).normalized : enemy.facing;
                if (enemy.Hurt(player, dropDamage, push, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(push * 4.2f + Vector3.up * 1.4f);
            }
        }

        Vector3 Hunt(PlayerAgent target, Vector3 position, float dt)
        {
            calm = 0f;
            Vector3 prey = target.transform.position;
            Vector3 offset = Flat(position - prey);
            float distance = offset.magnitude;
            Vector3 outward = distance > 0.1f ? offset / distance : enemy.facing;
            enemy.Face(prey - position);
            bool sees = enemy.Reaches(target);
            if (sees && lungeWait <= 0f && distance < orbit * 1.9f && Mathf.Abs(position.y - prey.y) < altitude + 2.5f && !enemy.isStaggered && !IsSheltered(target) && TakeTurn(target))
            {
                if (lunges >= 2 && StartClimb(prey, position)) return Vector3.up * climbSpeed;
                lunges++;
                struck = false;
                lungeWait = enemy.TrialRest(Random.Range(lungePause.x, lungePause.y) + lungeTime, lungeMark);
                Enter(lunging);
                CryRpc(SfxId.BatScreech, 0.9f, Random.Range(1.05f, 1.2f));
                return Vector3.zero;
            }
            Vector3 way;
            if (sees && distance < orbit * 2.4f)
            {
                Vector3 around = new Vector3(-outward.z, 0f, outward.x) * side;
                way = (around - outward * Mathf.Clamp((distance - orbit) * 0.4f, -1f, 1f)).normalized;
            }
            else way = position.y - floor > 14f || sees ? -outward : enemy.Guide(new Vector3(position.x, floor, position.z), prey, dt);
            float level = Mathf.Max(floor, Mathf.Min(prey.y, floor + 6f));
            return way * enemy.moveSpeed + Vector3.up * Lift(position, level + altitude);
        }

        bool TakeTurn(PlayerAgent target)
        {
            ulong id = target.OwnerClientId;
            if (turns.TryGetValue(id, out float free) && Time.time < free) return false;
            turns[id] = Time.time + turnGap;
            return true;
        }

        bool StartClimb(Vector3 prey, Vector3 position)
        {
            lunges = 0;
            hasRoost = FindRoost(new Vector3(prey.x, Mathf.Max(prey.y, position.y - 2f), prey.z), 4.5f, 16f, out roost);
            if (hasRoost && (roost.y - prey.y < 3.4f || Physics.Linecast(position + Vector3.up * 0.4f, roost - Vector3.up * hangLength, holdMask, QueryTriggerInteraction.Ignore))) hasRoost = false;
            if (!hasRoost && roof - floor < altitude + 2.5f) return false;
            Enter(climbing);
            return true;
        }

        Vector3 Climb(PlayerAgent target, Vector3 position)
        {
            if (hasRoost)
            {
                Vector3 goal = roost - Vector3.up * hangLength;
                Vector3 offset = goal - position;
                if (offset.magnitude < 0.35f)
                {
                    Perch();
                    if (target != null) stir = Random.Range(0.35f, 1.1f);
                    return Vector3.zero;
                }
                if (phaseClock > 5f)
                {
                    hasRoost = false;
                    Enter(flying);
                }
                return offset.normalized * Mathf.Min(climbSpeed, offset.magnitude * 5f + 0.8f);
            }
            if (target == null || phaseClock > 3f)
            {
                Enter(flying);
                return Vector3.zero;
            }
            Vector3 prey = target.transform.position;
            float height = Mathf.Min(floor + openAltitude, roof - 1.1f);
            if (position.y > height - 0.6f && Planar(prey, position) < 5f && enemy.Reaches(target))
            {
                BeginDrop(target, position);
                return Vector3.zero;
            }
            enemy.Face(prey - position);
            return Flat(prey - position).normalized * Mathf.Min(enemy.moveSpeed, Planar(prey, position) * 2f) + Vector3.up * Mathf.Clamp((height - position.y) * 3f, -4f, climbSpeed);
        }

        Vector3 Lunge(PlayerAgent target, Vector3 position)
        {
            if (phaseClock < lungeMark)
            {
                if (target == null)
                {
                    Enter(flying);
                    return Vector3.zero;
                }
                Vector3 aimed = target.transform.position + Vector3.up * 1.15f + Vector3.ClampMagnitude(PlayerVelocity(target) * 0.2f, 1.6f) - position;
                enemy.Face(aimed);
                lungeWay = aimed.normalized;
                return -Flat(lungeWay).normalized * 2f + Vector3.up * 0.8f;
            }
            if (phaseClock >= lungeTime)
            {
                Enter(flying);
                return Vector3.zero;
            }
            float t = (phaseClock - lungeMark) / Mathf.Max(0.05f, lungeTime - lungeMark);
            if (t > 0.72f) return Flat(lungeWay) * 5f + Vector3.up * 5f;
            enemy.Face(lungeWay);
            if (!struck) Nip(position);
            return lungeWay * lungeSpeed;
        }

        void Nip(Vector3 position)
        {
            PlayerAgent victim = NearestPlayer(position, 4f);
            if (victim == null || IsSheltered(victim)) return;
            Vector3 chest = victim.transform.position + Vector3.up;
            Vector3 offset = chest - enemy.center;
            if (Flat(offset).magnitude > lungeRange || Mathf.Abs(offset.y) > lungeRange + 0.4f || !enemy.Reaches(victim)) return;
            struck = true;
            Vector3 push = Flat(lungeWay).normalized;
            if (enemy.Hurt(victim, biteDamage, push, DamageSource.Melee) && victim.motor != null) victim.motor.ServerKnock(push * 2f);
            CryRpc(SfxId.MeleeHit, 0.7f, 1.5f);
        }

        Vector3 Roam(Vector3 position, float dt)
        {
            if (enemy.isDismissed)
            {
                PlayerAgent near = NearestPlayer(position, 90f);
                Vector3 away = near != null ? Flat(position - near.transform.position).normalized : enemy.facing;
                enemy.Face(away);
                return away * enemy.moveSpeed + Vector3.up * 7f;
            }
            calm += dt;
            if (enemy.Trail(position, out Vector3 goal))
            {
                Vector3 toward = Flat(goal - position);
                enemy.Face(toward);
                return Vector3.ClampMagnitude(toward, 1f) * (enemy.moveSpeed * 0.9f) + Vector3.up * Lift(position, floor + altitude + 0.8f);
            }
            if (calm > 5f)
            {
                calm = 0f;
                if (FindRoost(new Vector3(enemy.home.x, Mathf.Min(position.y, enemy.home.y + 2f), enemy.home.z), roostSearch, roostHeight.y, out roost) && !Physics.Linecast(position + Vector3.up * 0.4f, roost - Vector3.up * hangLength, holdMask, QueryTriggerInteraction.Ignore))
                {
                    hasRoost = true;
                    Enter(climbing);
                    return Vector3.up;
                }
            }
            Vector3 offset = Flat(position - enemy.home);
            Vector3 outward = offset.magnitude > 0.1f ? offset.normalized : enemy.facing;
            Vector3 around = new Vector3(-outward.z, 0f, outward.x) * side;
            Vector3 way = (around - outward * Mathf.Clamp((offset.magnitude - Mathf.Max(3f, enemy.patrolRadius * 0.7f)) * 0.3f, -1f, 1f)).normalized;
            enemy.Face(way);
            return way * (enemy.moveSpeed * 0.5f) + Vector3.up * Lift(position, floor + altitude + 1.2f);
        }

        float Lift(Vector3 position, float goal)
        {
            float level = Mathf.Min(goal + Mathf.Sin(Time.time * 1.9f + NetworkObjectId) * 0.45f, roof - 0.95f);
            return Mathf.Clamp((level - position.y) * 2.4f, -climbSpeed * 1.6f, climbSpeed);
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            byte now = phase.Value;
            if (now == dazed) return amount * dazedWeakness;
            if (now == hanging)
            {
                Wake();
                Rouse(transform.position);
                return amount;
            }
            bool hard = amount >= enemy.healthMax.Value * dazeShare && info.source != DamageSource.Poison;
            if (hard && enemy.health.Value > amount && (now == dropping || now == lunging || now == climbing))
            {
                enemy.SetSolid(true);
                velocity = Vector3.down * 3f;
                Enter(dazed);
            }
            return amount;
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => EnemyAnim.Idle;

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void OpenRpc(Vector3 ground)
        {
            BossFx.Spawn(openVfx, ground + Vector3.up * 0.15f, Quaternion.identity, transform.localScale.x);
            Sfx.PlayAt(SfxId.BatDrop, ground, 1f, 0.72f);
            Sfx.PlayAt(SfxId.BatScreech, enemy.center, 0.8f, Random.Range(1.1f, 1.25f));
            if (LocalNear(9f)) BossFx.Shake(ground, 9f, 0.22f);
        }

        protected override void ShowPhase(byte value)
        {
            switch (value)
            {
                case hanging:
                    body.Play("pendurado", 0.25f);
                    break;
                case waking:
                    body.PlayFor("acordar", wakeTime, 0.1f);
                    break;
                case dropping:
                    body.Play("queda", 0.1f);
                    break;
                case opening:
                    body.PlayFor("abrir", openTime, 0.03f);
                    break;
                case lunging:
                    body.PlayFor("morder", lungeTime, 0.1f);
                    break;
                case dazed:
                    body.Play("tonto", 0.12f);
                    break;
                default:
                    body.Play("pairar", 0.18f);
                    break;
            }
        }

        protected override void Animate(float dt)
        {
            byte now = phase.Value;
            Shine(now, dt);
            if (look.isDead)
            {
                look.poseTilt = Quaternion.Slerp(look.poseTilt, Quaternion.identity, 1f - Mathf.Exp(-6f * dt));
                body.Fall(dt);
                return;
            }
            float pace = look.planarVelocity.magnitude;
            if (now == flying || now == climbing)
            {
                string clip = pace > (body.action == "voar" ? 1.8f : 2.6f) ? "voar" : "pairar";
                if (body.action != clip) body.Play(clip, 0.22f);
                body.Hurry(1f + Mathf.Clamp(look.worldVelocity.y * 0.09f, -0.45f, 0.6f));
            }
            float yaw = transform.eulerAngles.y;
            float turning = Mathf.DeltaAngle(lastYaw, yaw) / Mathf.Max(dt, 0.001f);
            lastYaw = yaw;
            bool free = now == flying || now == climbing || now == lunging;
            bank = Mathf.Lerp(bank, free ? Mathf.Clamp(-turning * 0.16f, -34f, 34f) : 0f, 1f - Mathf.Exp(-5f * dt));
            float along = Vector3.Dot(look.planarVelocity, transform.forward);
            float pitch = free ? Mathf.Clamp(along * 1.5f - look.worldVelocity.y * 3.2f, -26f, 32f) : 0f;
            Vector3 aside = transform.InverseTransformDirection(look.planarVelocity);
            float slip = free ? Mathf.Clamp(-aside.x * 3.4f, -26f, 26f) : 0f;
            look.poseTilt = Quaternion.Slerp(look.poseTilt, Quaternion.Euler(pitch, 0f, bank + slip), 1f - Mathf.Exp(-8f * dt));
            body.Tick(dt);
            Drip(now, dt);
        }

        void Drip(byte now, float dt)
        {
            if (now != hanging && now != waking || dripVfx == null) return;
            dripTimer -= dt;
            if (dripTimer > 0f) return;
            dripTimer = now == waking ? 0.12f : Random.Range(1.6f, 4.5f);
            if (LocalNear(40f)) BossFx.Spawn(dripVfx, transform.position + Vector3.up * (0.52f * transform.localScale.x), Quaternion.identity, 1f);
        }

        void Shine(byte now, float dt)
        {
            float goal = 1.1f;
            float rate = 5f;
            switch (now)
            {
                case hanging:
                    goal = 0.85f + Mathf.Sin(Time.time * 1.3f + body.seed) * 0.3f;
                    break;
                case waking:
                    goal = 1.4f + 2f * Mathf.Clamp01(phaseAge / wakeTime) + Mathf.Sin(Time.time * 52f) * 0.35f;
                    rate = 14f;
                    break;
                case dropping:
                    goal = 3.4f;
                    rate = 16f;
                    break;
                case opening:
                    goal = 4f;
                    rate = 30f;
                    break;
                case lunging:
                    goal = phaseAge < lungeMark ? 3f : 1.4f;
                    rate = 12f;
                    break;
                case dazed:
                    goal = Mathf.PerlinNoise(Time.time * 8f, body.seed) > 0.5f ? 1.2f : 0.15f;
                    rate = 16f;
                    break;
            }
            if (look.isDead) goal = 0f;
            glow = Mathf.MoveTowards(glow, goal, dt * (look.isDead ? 1.6f : rate));
            body.Glow(0, glow);
            body.Glow(1, look.isDead ? glow : Mathf.Lerp(0.8f, glow, 0.5f));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            turns.Clear();
            flock.Clear();
        }
    }
}
