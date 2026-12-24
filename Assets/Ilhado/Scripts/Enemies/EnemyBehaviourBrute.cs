using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(UndeadBody))]
    public class EnemyBehaviourBrute : EnemyBehaviour
    {
        const byte slamming = 1;
        const byte recovering = 2;
        const byte bracing = 3;
        const byte charging = 4;
        const byte stunned = 5;
        const byte changing = 6;
        const byte lashing = 7;
        const byte raging = 16;

        public float slamRange = 4.1f;
        public float slamAhead = 2.35f;
        public float slamRadius = 3.2f;
        public float slamDamage = 44f;
        public float slamWindup = 0.95f;
        public float slamRest = 0.85f;
        public Vector2 slamPause = new Vector2(1.1f, 2.1f);
        public Vector2 chargeRange = new Vector2(7.5f, 24f);
        public Vector2 chargePause = new Vector2(8f, 12f);
        public float braceTime = 0.95f;
        public float chargeSpeed = 11.5f;
        public float chargeTime = 1.7f;
        public float chargeDamage = 34f;
        public float stunTime = 2.4f;
        public float changeTime = 2.2f;
        public float lashRange = 5.6f;
        public float lashDamage = 24f;
        public float lashTime = 0.62f;
        public float toughness = 0.8f;
        public float weakSpot = 1.9f;
        public Vector3 heartCenter = new Vector3(0f, 1.82f, 0.42f);
        public float heartRadius = 0.36f;
        public GameObject slamVfx;
        public GameObject changeVfx;
        public Transform heart;
        public Transform plateL;
        public Transform plateR;

        readonly HashSet<ulong> struck = new HashSet<ulong>();

        const float headAhead = 0.4f;
        const float heartAhead = 0.47f;
        const float trunkSlide = 0.6f;

        static readonly Vector3 humpOffset = new Vector3(0f, 0.08f, -0.475f);

        UndeadBody body;
        BoxCollider hump;
        CapsuleCollider trunk;
        Vector3 trunkRest;
        Vector3 headCenter;
        float headRadius;
        float baseSpeed;
        float slamWait = 1f;
        float chargeWait = 4f;
        Vector3 slamPoint;
        Vector3 chargeDirection;
        float hurtCry;
        float open;
        float anger;
        int stride;

        byte act => (byte)(phase.Value & 15);
        bool enraged => phase.Value >= raging;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<UndeadBody>();
            headCenter = enemy.headCenter;
            headRadius = enemy.headRadius;
            baseSpeed = enemy.moveSpeed;
            Slim(0.54f, 2f);
            hump = GetComponentInChildren<BoxCollider>(true);
            trunk = GetComponentInChildren<CapsuleCollider>(true);
            if (trunk != null) trunkRest = trunk.center;
        }

        public override bool isBusy => phase.Value != 0 && phase.Value != raging;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            phase.OnValueChanged += OnPhase;
            body.Dress(enemy);
            open = enraged ? 1f : 0f;
            Adapt(phase.Value);
            if (IsServer && Game.world != null && Game.world.map != null) enemy.lootTableId = Game.world.map.id + "_" + PoiDeadZone.caseTable;
        }

        public override void OnNetworkDespawn()
        {
            phase.OnValueChanged -= OnPhase;
            base.OnNetworkDespawn();
        }

        void OnPhase(byte previous, byte current)
        {
            Adapt(current);
            byte now = (byte)(current & 15);
            if (now == recovering && (previous & 15) == slamming) ShowSlam();
            if (now == stunned) BossFx.Shake(transform.position, 22f, 0.35f);
            if (now != changing || !LocalNear(90f)) return;
            BossFx.Spawn(changeVfx, transform.TransformPoint(heartCenter), transform.rotation, 1.4f);
            BossFx.Shake(transform.position, 34f, 0.5f);
        }

        void Adapt(byte value)
        {
            bool wild = value >= raging;
            enemy.moveSpeed = wild ? baseSpeed * 1.3f : baseSpeed;
            bool bare = wild || (value & 15) == stunned;
            body.weakSpot = bare ? heart : null;
            enemy.headCenter = bare ? heartCenter : headCenter;
            enemy.headRadius = bare ? heartRadius : headRadius;
        }

        public override bool passesPlayers => act == charging;
        public override bool holdsCourse => act == charging;

        void Step(byte value) => Enter((byte)(value | (enraged ? raging : 0)));

        void ShowSlam()
        {
            Vector3 point = GroundBelow(transform.TransformPoint(new Vector3(0f, 0.4f, slamAhead)));
            BossFx.Spawn(slamVfx, point + Vector3.up * 0.1f, Quaternion.identity, 1.5f);
            BossFx.LaunchShockwave(point + Vector3.up * 0.08f, slamRadius * 1.15f, 11f, new Color(0.62f, 0.95f, 0.28f, 1f));
            BossFx.Shake(point, 26f, 0.62f);
            Sfx.PlayAt(SfxId.BruteSlam, point);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (slamWait > 0f) slamWait -= dt;
            if (chargeWait > 0f) chargeWait -= dt;
            if (hurtCry > 0f) hurtCry -= dt;
            PlayerAgent target = enemy.target;
            switch (act)
            {
                case slamming:
                    if (phaseClock < slamWindup * (enraged ? 0.8f : 1f)) return true;
                    Slam();
                    Step(recovering);
                    return true;
                case recovering:
                    if (phaseClock >= slamRest * (enraged ? 0.7f : 1f)) Step(0);
                    return true;
                case bracing:
                    if (target != null) enemy.Face(target.transform.position - position);
                    if (phaseClock < braceTime) return true;
                    chargeDirection = target != null ? Flat(target.transform.position + Flat(PlayerVelocity(target)) * 0.25f - position).normalized : enemy.facing;
                    struck.Clear();
                    Step(charging);
                    return true;
                case charging:
                    desired = Charge(dt, position);
                    return true;
                case stunned:
                    if (phaseClock >= stunTime) Step(0);
                    return true;
                case changing:
                    if (target != null) enemy.Face(target.transform.position - position);
                    if (phaseClock >= changeTime) Step(0);
                    return true;
                case lashing:
                    if (target != null && phaseClock < lashTime * 0.5f) enemy.Face(target.transform.position - position);
                    if (phaseClock >= lashTime * 0.55f && struck.Count == 0) Lash(position);
                    if (phaseClock >= lashTime) Step(0);
                    return true;
            }
            if (target == null) return false;
            float distance = Planar(target.transform.position, position);
            float rise = Mathf.Abs(target.transform.position.y - position.y);
            bool sees = rise < 3f && enemy.Reaches(target);
            if (sees && slamWait <= 0f && distance <= slamRange)
            {
                enemy.FaceNow(target.transform.position - position);
                slamPoint = GroundBelow(position + enemy.facing * slamAhead);
                Step(slamming);
                slamWait = Random.Range(slamPause.x, slamPause.y) + slamWindup;
                WarnRpc(slamPoint + Vector3.up * 0.05f, slamRadius, slamWindup * (enraged ? 0.8f : 1f), new Color(0.75f, 1f, 0.25f, 1f));
                CryRpc(SfxId.BruteWindup, 1f, 1f);
                return true;
            }
            if (sees && enraged && distance > slamRange * 0.7f && distance <= lashRange && slamWait <= 0.6f)
            {
                struck.Clear();
                Step(lashing);
                slamWait = Mathf.Max(slamWait, 0.9f);
                CryRpc(SfxId.BruteLash, 1f, 1f);
                return true;
            }
            if (!sees || chargeWait > 0f || distance < chargeRange.x || distance > chargeRange.y || !Clear(position, target.transform.position)) return false;
            chargeWait = Random.Range(chargePause.x, chargePause.y) * (enraged ? 0.7f : 1f);
            Step(bracing);
            CryRpc(SfxId.MutantRoar, 1f, 0.96f);
            return true;
        }

        bool Clear(Vector3 from, Vector3 to)
        {
            Vector3 offset = Flat(to - from);
            Vector3 low = from + Vector3.up * 1.3f;
            return !Physics.SphereCast(low, 0.7f, offset.normalized, out RaycastHit hit, Mathf.Max(0f, offset.magnitude - 1f), Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) || hit.normal.y > 0.6f;
        }

        Vector3 Charge(float dt, Vector3 position)
        {
            PlayerAgent target = enemy.target;
            if (target != null)
            {
                Vector3 want = Flat(target.transform.position - position).normalized;
                if (Vector3.Dot(want, chargeDirection) > 0.2f) chargeDirection = Vector3.RotateTowards(chargeDirection, want, 0.55f * dt, 0f);
            }
            enemy.Face(chargeDirection);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player) || struck.Contains(player.OwnerClientId)) continue;
                Vector3 offset = player.transform.position - position;
                if (Mathf.Abs(offset.y) > 2.4f || Flat(offset).magnitude > enemy.radius + 1f || Vector3.Dot(Flat(offset), chargeDirection) < -0.2f || !enemy.Reaches(player)) continue;
                struck.Add(player.OwnerClientId);
                if (enemy.Hurt(player, chargeDamage, chargeDirection, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(chargeDirection * 12f + Vector3.up * 5f);
                CryRpc(SfxId.BruteAttack, 1f, 1f);
            }
            bool blocked = Physics.SphereCast(position + Vector3.up * 1.4f, 0.6f, chargeDirection, out RaycastHit hit, enemy.radius + 0.7f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) && hit.normal.y < 0.55f;
            if (blocked && phaseClock > 0.25f)
            {
                Step(stunned);
                CryRpc(SfxId.BruteCrash, 1f, 1f);
                return Vector3.zero;
            }
            if (phaseClock >= chargeTime)
            {
                Step(recovering);
                return Vector3.zero;
            }
            return chargeDirection * chargeSpeed;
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
                if (distance > slamRadius || Mathf.Abs(offset.y) > 2f || !enemy.Reaches(player)) continue;
                Vector3 push = distance > 0.1f ? Flat(offset) / distance : enemy.facing;
                float weight = Mathf.Lerp(1f, 0.6f, distance / slamRadius);
                if (enemy.Hurt(player, slamDamage * weight, push, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(push * 7.5f + Vector3.up * 4.5f);
            }
        }

        void Lash(Vector3 position)
        {
            struck.Add(DamageInfo.noClient);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive) continue;
                Vector3 offset = player.transform.position - position;
                if (Mathf.Abs(offset.y) > 2.6f || Flat(offset).magnitude > lashRange + 0.5f || Vector3.Angle(Flat(offset), enemy.facing) > 65f || !enemy.Reaches(player)) continue;
                Vector3 push = Vector3.Cross(Vector3.up, enemy.facing);
                if (enemy.Hurt(player, lashDamage, push, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(push * 6f + Vector3.up * 2.5f);
            }
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (act == changing) return amount * 0.15f;
            bool bare = enraged || act == stunned;
            amount *= info.critical && bare ? weakSpot : bare ? 1f : toughness;
            float left = enemy.health.Value - amount;
            if (hurtCry <= 0f && left > 0f)
            {
                hurtCry = Random.Range(2.4f, 4.5f);
                CryRpc(SfxId.BruteHurt, 0.9f, Random.Range(0.95f, 1.05f));
            }
            if (enraged || left > enemy.healthMax.Value * 0.5f) return amount;
            Enter(changing | raging);
            chargeWait = 3f;
            slamWait = changeTime + 0.4f;
            CryRpc(SfxId.BruteChange, 1f, 1f);
            return Mathf.Min(amount, enemy.health.Value - enemy.healthMax.Value * 0.35f);
        }

        public override EnemyAnim ServerPose(EnemyAnim next)
        {
            byte now = act;
            if (now == charging) return EnemyAnim.Move;
            return now == 0 ? next : EnemyAnim.Idle;
        }

        protected override void Animate(float dt)
        {
            bool wild = enraged;
            open = Mathf.MoveTowards(open, wild && (act != changing || phaseAge > changeTime * 0.45f) ? 1f : 0f, dt * 2.6f);
            float gape = open + (act == stunned ? 0.55f * (1f - open) : 0f);
            Quaternion swing = Quaternion.Euler(-10f * gape, 74f * gape, 8f * gape);
            plateL.localRotation = Quaternion.Slerp(plateL.localRotation, swing, 1f - Mathf.Exp(-14f * dt));
            plateR.localRotation = Quaternion.Slerp(plateR.localRotation, Quaternion.Euler(-10f * gape, -74f * gape, -8f * gape), 1f - Mathf.Exp(-14f * dt));
            float rate = wild ? 2.1f : 1.2f;
            float beat = Mathf.Repeat(Time.time * rate + body.seed, 1f);
            float thump = Mathf.Exp(-beat * 7f) + 0.6f * Mathf.Exp(-Mathf.Abs(beat - 0.24f) * 14f);
            heart.localScale = look.isDead ? Vector3.one * 0.7f : Vector3.one * (0.92f + gape * 0.22f + thump * (0.1f + gape * 0.08f));
            body.Grow(look.isDead ? Mathf.Max(0f, open - look.deathSeconds * 0.4f) : open);
            if (look.isDead)
            {
                body.Fall(dt);
                return;
            }
            float speed01 = Mathf.Clamp01(look.planarVelocity.magnitude / Mathf.Max(0.1f, enemy.moveSpeed));
            anger = Mathf.MoveTowards(anger, speed01 > 0.6f ? 1f : 0f, dt * 1.5f);
            Stomp(speed01);
            UndeadPose pose = body.Walk(speed01, anger * 0.5f);
            pose.armR = Vector3.Lerp(new Vector3(-pose.hips.x - pose.torso.x - pose.chest.x + 4f, 0f, 10f), pose.armR, 0.25f);
            pose.foreR = new Vector3(-8f, 0f, 0f);
            float sharpness = 9f;
            switch (act)
            {
                case slamming:
                    Raise(ref pose, Mathf.Clamp01(phaseAge / (slamWindup * (wild ? 0.8f : 1f))));
                    sharpness = 14f;
                    break;
                case recovering:
                    Crash(ref pose, Mathf.Clamp01(phaseAge / slamRest));
                    sharpness = phaseAge < 0.15f ? 45f : 9f;
                    break;
                case bracing:
                    Roar(ref pose, Mathf.Clamp01(phaseAge / braceTime));
                    sharpness = 12f;
                    break;
                case charging:
                    Ram(ref pose);
                    sharpness = 16f;
                    break;
                case stunned:
                    Kneel(ref pose, phaseAge);
                    sharpness = 10f;
                    break;
                case changing:
                    Burst(ref pose, Mathf.Clamp01(phaseAge / changeTime));
                    sharpness = 18f;
                    break;
                case lashing:
                    Whip(ref pose, Mathf.Clamp01(phaseAge / lashTime));
                    sharpness = 24f;
                    break;
                default:
                    body.Swipe(ref pose, look.windup01, look.strike01);
                    break;
            }
            if (act != 0) body.Blaze(act == slamming || act == bracing || act == charging || act == changing || act == lashing ? 1f : 0f);
            body.Show(pose, sharpness, dt);
            CarryShells();
        }

        void CarryShells()
        {
            if (hump == null || trunk == null) return;
            float lean = Mathf.Clamp(enemy.headCenter.z - (body.weakSpot != null ? heartAhead : headAhead), -trunkSlide, 0f);
            if (Mathf.Abs(trunk.center.z - trunkRest.z - lean) > 0.01f) trunk.center = trunkRest + Vector3.forward * lean;
            Vector3 center = hump.transform.InverseTransformPoint(body.head.position + body.chest.rotation * humpOffset);
            if ((hump.center - center).sqrMagnitude > 0.0001f) hump.center = center;
        }

        void Stomp(float speed01)
        {
            int planted = Mathf.FloorToInt(look.gait);
            if (planted == stride) return;
            stride = planted;
            if (speed01 < 0.15f || !LocalNear(42f)) return;
            Sfx.PlayAt(SfxId.MutantStep, transform.position, act == charging ? 1f : 0.7f, Random.Range(0.96f, 1.04f));
            BossFx.Shake(transform.position, 15f, act == charging ? 0.2f : 0.1f);
        }

        void Raise(ref UndeadPose pose, float t)
        {
            float w = 1f - (1f - t) * (1f - t);
            float tremble = Mathf.Sin(Time.time * 50f) * 1.6f * t;
            pose.hips.x = Mathf.Lerp(pose.hips.x, -6f, w);
            pose.torso = Vector3.Lerp(pose.torso, new Vector3(-12f, 16f, 0f), w);
            pose.chest = Vector3.Lerp(pose.chest, new Vector3(-16f + tremble, 22f, -8f), w);
            pose.armR = Vector3.Lerp(pose.armR, new Vector3(-172f + tremble, 0f, 14f), w);
            pose.foreR = Vector3.Lerp(pose.foreR, new Vector3(-46f, 0f, 0f), w);
            pose.armL = Vector3.Lerp(pose.armL, new Vector3(-150f, 0f, -8f), w);
            pose.foreL = Vector3.Lerp(pose.foreL, new Vector3(-54f, 0f, 0f), w);
            pose.head = Vector3.Lerp(pose.head, new Vector3(10f, -20f, 0f), w);
            pose.jaw.x = 30f * w;
        }

        void Crash(ref UndeadPose pose, float t)
        {
            float w = 1f - Mathf.Clamp01((t - 0.45f) / 0.55f);
            pose.hips = Vector3.Lerp(pose.hips, new Vector3(34f, 0f, 0f), w);
            pose.torso = Vector3.Lerp(pose.torso, new Vector3(26f, -12f, 0f), w);
            pose.chest = Vector3.Lerp(pose.chest, new Vector3(12f, -18f, 0f), w);
            pose.head = Vector3.Lerp(pose.head, new Vector3(-46f, 14f, 0f), w);
            pose.armR = Vector3.Lerp(pose.armR, new Vector3(-88f, 0f, 4f), w);
            pose.foreR = Vector3.Lerp(pose.foreR, new Vector3(-6f, 0f, 0f), w);
            pose.armL = Vector3.Lerp(pose.armL, new Vector3(-84f, 0f, -14f), w);
            pose.foreL = Vector3.Lerp(pose.foreL, new Vector3(-12f, 0f, 0f), w);
            pose.legL = Vector3.Lerp(pose.legL, new Vector3(-96f, 0f, -8f), w);
            pose.shinL = Vector3.Lerp(pose.shinL, new Vector3(78f, 0f, 0f), w);
            pose.footL = Vector3.Lerp(pose.footL, new Vector3(-14f, 0f, 0f), w);
            pose.legR = Vector3.Lerp(pose.legR, new Vector3(-52f, 0f, 10f), w);
            pose.shinR = Vector3.Lerp(pose.shinR, new Vector3(74f, 0f, 0f), w);
            pose.footR = Vector3.Lerp(pose.footR, new Vector3(-26f, 0f, 0f), w);
            pose.jaw.x = 34f * w;
        }

        void Roar(ref UndeadPose pose, float t)
        {
            float w = Mathf.Sin(Mathf.Clamp01(t * 1.3f) * Mathf.PI * 0.5f);
            float shake = Mathf.Sin(Time.time * 42f) * 2.4f * w;
            pose.hips.x = Mathf.Lerp(pose.hips.x, -4f, w);
            pose.torso.x = Mathf.Lerp(pose.torso.x, -16f, w);
            pose.chest = Vector3.Lerp(pose.chest, new Vector3(-22f + shake, 0f, shake), w);
            pose.head = Vector3.Lerp(pose.head, new Vector3(-30f, shake * 2f, 0f), w);
            pose.jaw.x = 44f * w;
            pose.armL = Vector3.Lerp(pose.armL, new Vector3(20f, 0f, -66f), w);
            pose.armR = Vector3.Lerp(pose.armR, new Vector3(20f, 0f, 48f), w);
            pose.foreL = Vector3.Lerp(pose.foreL, new Vector3(-52f, 0f, 0f), w);
            pose.foreR = Vector3.Lerp(pose.foreR, new Vector3(-30f, 0f, 0f), w);
        }

        void Ram(ref UndeadPose pose)
        {
            pose.hips.x = 26f;
            pose.torso.x = 18f;
            pose.chest = new Vector3(12f, -26f, 0f);
            pose.head = new Vector3(-40f, 22f, 0f);
            pose.jaw.x = 30f;
            pose.armL = new Vector3(-104f, 34f, 0f);
            pose.foreL = new Vector3(-74f, 0f, 0f);
            pose.armR = new Vector3(6f, 0f, 24f);
            pose.foreR = new Vector3(-14f, 0f, 0f);
            pose.legL.x -= 16f;
            pose.legR.x -= 16f;
        }

        void Kneel(ref UndeadPose pose, float age)
        {
            float w = Mathf.Clamp01(age / 0.25f) * (1f - Mathf.Clamp01((age - stunTime + 0.5f) / 0.5f));
            float sway = Mathf.Sin(Time.time * 3.2f) * 7f;
            pose.hips = Vector3.Lerp(pose.hips, new Vector3(12f, 0f, sway * 0.5f), w);
            pose.torso = Vector3.Lerp(pose.torso, new Vector3(10f, sway, sway), w);
            pose.chest = Vector3.Lerp(pose.chest, new Vector3(-14f, sway, sway), w);
            pose.head = Vector3.Lerp(pose.head, new Vector3(26f, sway * 2f, 14f), w);
            pose.jaw.x = 22f;
            pose.armL = Vector3.Lerp(pose.armL, new Vector3(-10f, 0f, -22f), w);
            pose.armR = Vector3.Lerp(pose.armR, new Vector3(-6f, 0f, 26f), w);
            pose.legL = Vector3.Lerp(pose.legL, new Vector3(-94f, 0f, -8f), w);
            pose.shinL = Vector3.Lerp(pose.shinL, new Vector3(88f, 0f, 0f), w);
            pose.legR = Vector3.Lerp(pose.legR, new Vector3(-16f, 0f, 10f), w);
            pose.shinR = Vector3.Lerp(pose.shinR, new Vector3(100f, 0f, 0f), w);
            pose.footR = Vector3.Lerp(pose.footR, new Vector3(30f, 0f, 0f), w);
        }

        void Burst(ref UndeadPose pose, float t)
        {
            float curl = Mathf.Clamp01(t / 0.35f);
            float burst = Mathf.Clamp01((t - 0.42f) / 0.12f);
            float shake = Mathf.Sin(Time.time * 46f) * 4f * (1f - Mathf.Clamp01((t - 0.85f) / 0.15f));
            pose.hips.x = Mathf.Lerp(22f * curl, -8f, burst);
            pose.torso = new Vector3(Mathf.Lerp(26f * curl, -18f, burst), shake, 0f);
            pose.chest = new Vector3(Mathf.Lerp(26f * curl, -28f, burst), -shake, shake);
            pose.head = new Vector3(Mathf.Lerp(22f * curl, -38f, burst), shake * 2f, 0f);
            pose.jaw.x = Mathf.Lerp(10f, 46f, burst);
            pose.armL = Vector3.Lerp(new Vector3(-78f * curl, 44f * curl, 0f), new Vector3(24f, 0f, -78f), burst);
            pose.armR = Vector3.Lerp(new Vector3(-58f * curl, -30f * curl, 0f), new Vector3(24f, 0f, 56f), burst);
            pose.foreL = Vector3.Lerp(new Vector3(-96f * curl, 0f, 0f), new Vector3(-44f, 0f, 0f), burst);
            pose.foreR = Vector3.Lerp(new Vector3(-50f * curl, 0f, 0f), new Vector3(-22f, 0f, 0f), burst);
            pose.legL = new Vector3(-30f - pose.hips.x, 0f, -10f);
            pose.legR = new Vector3(-30f - pose.hips.x, 0f, 10f);
            pose.shinL = pose.shinR = new Vector3(50f, 0f, 0f);
            pose.footL = pose.footR = new Vector3(-20f, 0f, 0f);
        }

        void Whip(ref UndeadPose pose, float t)
        {
            float turn = t < 0.4f ? Mathf.Lerp(0f, 46f, t / 0.4f) : Mathf.Lerp(46f, -52f, Mathf.Clamp01((t - 0.4f) / 0.25f));
            pose.torso.y = turn * 0.7f;
            pose.chest.y = turn;
            pose.chest.x += 8f;
            pose.head.y = -turn;
            pose.armL = Vector3.Lerp(new Vector3(-86f, -40f, -30f), new Vector3(-86f, 50f, 0f), Mathf.Clamp01((t - 0.4f) / 0.25f));
            pose.foreL = new Vector3(-10f, 0f, 0f);
            pose.jaw.x = 34f;
        }
    }
}
