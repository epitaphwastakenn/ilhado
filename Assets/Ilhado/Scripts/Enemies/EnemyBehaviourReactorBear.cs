using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(BeastBody))]
    public class EnemyBehaviourReactorBear : EnemyBehaviour
    {
        const byte roaring = 1;
        const byte swiping = 2;
        const byte slamming = 3;
        const byte bracing = 4;
        const byte charging = 5;
        const byte venting = 6;
        const byte stunned = 7;
        const byte raging = 16;
        const byte actMask = 15;

        public float swipeRange = 3.3f;
        public float swipeTime = 1.7f;
        public float swipeMark = 0.84f;
        public float swipeDamage = 34f;
        public float swipeAngle = 70f;
        public Vector2 slamRange = new Vector2(2f, 6f);
        public float slamTime = 2.9f;
        public float slamMark = 1.5f;
        public float slamAhead = 1.7f;
        public float slamRadius = 3.4f;
        public float waveRadius = 5.6f;
        public float slamDamage = 44f;
        public Vector2 chargeRange = new Vector2(7f, 20f);
        public float braceTime = 1.1f;
        public float chargeSpeed = 8.6f;
        public float chargeTime = 2f;
        public float chargeDamage = 32f;
        public float stunTime = 2.4f;
        public float ventTime = 3.6f;
        public int ventAfter = 3;
        public float ventWeakness = 2f;
        public float toughness = 0.72f;
        public Vector2 pause = new Vector2(0.9f, 1.7f);
        public float roarTime = 2.2f;
        public Vector3 furnaceCenter = new Vector3(0f, 1.95f, 0.26f);
        public float furnaceRadius = 0.62f;
        public GameObject slamVfx;
        public GameObject dustVfx;
        public GameObject ventVfx;
        public ParticleSystem smoke;
        public Light halo;
        public Color dangerColor = new Color(0.43f, 0.86f, 1f, 1f);

        readonly HashSet<ulong> struck = new HashSet<ulong>();

        BeastBody body;
        Transform chest;
        Vector3 furnaceOffset;
        float headRadius;
        float baseSpeed;
        float haloPower;
        float wait = 1f;
        float chargeWait = 3f;
        float cry;
        float glow = 1f;
        int heat;
        bool announced;
        bool landed;
        Vector3 way;

        byte act => (byte)(phase.Value & actMask);
        bool enraged => (phase.Value & raging) != 0;
        public override bool isBusy => act != 0;
        public override bool passesPlayers => act == charging;
        public override bool holdsCourse => act == charging;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<BeastBody>();
            chest = body.Bone("peito");
            furnaceOffset = body.OffsetOf(chest, furnaceCenter);
            Slim(0.54f, 2f);
            foreach (CapsuleCollider part in body.Parts<CapsuleCollider>()) body.Cling(part, "peito");
            headRadius = enemy.headRadius;
            baseSpeed = enemy.moveSpeed;
            haloPower = halo != null ? halo.intensity : 0f;
        }

        public override void Enlarge(float scale)
        {
            baseSpeed = enemy.moveSpeed;
            swipeRange *= scale * 0.9f;
            slamRange *= scale * 0.85f;
            slamAhead *= scale;
            slamRadius *= scale * 0.8f;
            waveRadius *= scale * 0.75f;
            chargeRange.x *= 1.4f;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            phase.OnValueChanged += OnPhase;
            body.Dress(enemy.lookSeed);
            Adapt(phase.Value);
            if (IsServer && Game.world != null && Game.world.map != null) enemy.lootTableId = Game.world.map.id + "_" + PoiDeadZone.caseTable;
        }

        public override void OnNetworkDespawn()
        {
            phase.OnValueChanged -= OnPhase;
            base.OnNetworkDespawn();
        }

        void OnPhase(byte previous, byte current) => Adapt(current);

        void Adapt(byte value)
        {
            enemy.moveSpeed = (value & raging) != 0 ? baseSpeed * 1.25f : baseSpeed;
            bool open = (value & actMask) == venting;
            if (open) body.FocusOffset(chest, furnaceOffset);
            else body.FocusHead();
            enemy.headRadius = open ? furnaceRadius : headRadius;
        }

        void Step(byte value) => Enter((byte)(value | phase.Value & ~actMask));

        void Rest()
        {
            wait = Random.Range(pause.x, pause.y) * (enraged ? 0.6f : 1f);
            if (heat < (enraged ? ventAfter + 1 : ventAfter))
            {
                Step(0);
                return;
            }
            heat = 0;
            Step(venting);
            VentRpc();
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (wait > 0f) wait -= dt;
            if (chargeWait > 0f) chargeWait -= dt;
            if (cry > 0f) cry -= dt;
            PlayerAgent target = enemy.target;
            Vector3 offset = target != null ? target.transform.position - position : enemy.facing;
            switch (act)
            {
                case roaring:
                    enemy.Face(offset);
                    if (phaseClock >= roarTime) Step(0);
                    return true;
                case swiping:
                    if (phaseClock < swipeMark - 0.22f) enemy.Face(offset);
                    if (!landed && phaseClock >= swipeMark) Swipe(position);
                    if (phaseClock >= swipeTime) Rest();
                    return true;
                case slamming:
                    if (phaseClock < 0.7f) enemy.Face(offset);
                    if (!landed && phaseClock >= slamMark) Slam(position);
                    if (phaseClock >= slamTime) Rest();
                    return true;
                case bracing:
                    enemy.Face(offset);
                    if (phaseClock < braceTime) return true;
                    way = Flat(offset).normalized;
                    struck.Clear();
                    Step(charging);
                    return true;
                case charging:
                    desired = Charge(dt, position);
                    return true;
                case venting:
                    if (phaseClock >= ventTime) Step(0);
                    return true;
                case stunned:
                    if (phaseClock >= stunTime) Step(0);
                    return true;
            }
            if (target == null)
            {
                announced = false;
                return false;
            }
            enemy.HoldAttack(0.5f);
            float distance = Flat(offset).magnitude;
            bool sees = Mathf.Abs(offset.y) < 3f && enemy.Reaches(target);
            if (!sees) return false;
            if (!announced)
            {
                announced = true;
                Step(roaring);
                CryRpc(SfxId.BearRoar, 1f, 1f);
                return true;
            }
            if (wait > 0f) return false;
            float side = Vector3.Angle(enemy.facing, Flat(offset));
            bool slam = distance >= slamRange.x && distance <= slamRange.y && Random.value < (enraged ? 0.6f : 0.45f) || distance < swipeRange && side > 80f;
            slam = slam && HasHeadroom(position);
            landed = false;
            if (distance <= slamRange.y && slam)
            {
                heat++;
                enemy.FaceNow(offset);
                Step(slamming);
                CryRpc(SfxId.BearRoar, 0.8f, 1.18f);
                WarnRpc(GroundBelow(position + Flat(offset).normalized * slamAhead) + Vector3.up * 0.05f, slamRadius, slamMark, dangerColor);
                return true;
            }
            if (distance <= swipeRange)
            {
                heat++;
                Step(swiping);
                CryRpc(SfxId.BearHuff, 1f, 1.1f);
                return true;
            }
            if (chargeWait > 0f || distance < chargeRange.x || distance > chargeRange.y || !Clear(position, target.transform.position)) return false;
            heat++;
            chargeWait = Random.Range(6f, 9f) * (enraged ? 0.7f : 1f);
            Step(bracing);
            CryRpc(SfxId.BearRoar, 0.9f, 1.1f);
            return true;
        }

        bool HasHeadroom(Vector3 position) => !Physics.Raycast(position + Vector3.up * 1.5f, Vector3.up, 2f * transform.localScale.y, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore);

        static bool Clear(Vector3 from, Vector3 to)
        {
            Vector3 offset = Flat(to - from);
            return !Physics.SphereCast(from + Vector3.up * 1.3f, 0.75f, offset.normalized, out RaycastHit hit, Mathf.Max(0f, offset.magnitude - 1.2f), Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) || hit.normal.y > 0.6f;
        }

        void Swipe(Vector3 position)
        {
            landed = true;
            CryRpc(SfxId.Whoosh, 1f, 0.55f);
            Vector3 aside = -Vector3.Cross(Vector3.up, enemy.facing);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - position;
                if (Mathf.Abs(offset.y) > 2.4f || Flat(offset).magnitude > swipeRange + 0.5f || Vector3.Angle(enemy.facing, Flat(offset)) > swipeAngle || !enemy.Reaches(player)) continue;
                if (enemy.Hurt(player, swipeDamage, aside, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock((aside + enemy.facing * 0.5f).normalized * 7f + Vector3.up * 2f);
                CryRpc(SfxId.MeleeHit, 1f, 0.6f);
            }
        }

        void Slam(Vector3 position)
        {
            landed = true;
            Vector3 point = GroundBelow(position + enemy.facing * slamAhead);
            SlamRpc(point);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - point;
                float distance = Flat(offset).magnitude;
                if (distance > waveRadius || Mathf.Abs(offset.y) > 2.2f || !enemy.Reaches(player)) continue;
                bool inside = distance <= slamRadius;
                if (!inside && offset.y > 0.45f) continue;
                Vector3 push = distance > 0.1f ? Flat(offset) / distance : enemy.facing;
                if (enemy.Hurt(player, inside ? slamDamage : slamDamage * 0.4f, push, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(push * (inside ? 7f : 4f) + Vector3.up * (inside ? 3f : 1.5f));
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SlamRpc(Vector3 point)
        {
            BossFx.Spawn(slamVfx, point + Vector3.up * 0.12f, Quaternion.identity, transform.localScale.x);
            BossFx.Shake(point, 30f, 0.75f);
            Sfx.PlayAt(SfxId.SlamGround, point, 1f, 0.7f);
            Sfx.PlayAt(SfxId.BearStep, point, 1f, 0.7f);
            if (!LocalNear(40f)) return;
            for (int i = 0; i < 4; i++)
            {
                Vector3 spot = point + Quaternion.Euler(0f, i * 90f + body.seed, 0f) * Vector3.forward * (1.6f + i * 0.6f) + Vector3.up;
                if (Physics.Raycast(spot, Vector3.up, out RaycastHit roof, 14f, Layers.worldMask, QueryTriggerInteraction.Ignore)) BossFx.Spawn(dustVfx, roof.point + Vector3.down * 0.15f, Quaternion.identity, 1f);
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void VentRpc()
        {
            BossFx.Spawn(ventVfx, transform.TransformPoint(furnaceCenter), Quaternion.identity, 1.2f);
            Sfx.PlayAt(SfxId.BearHuff, enemy.center, 1f, 0.75f);
            Sfx.PlayAt(SfxId.TankHiss, enemy.center, 1f, 0.7f);
        }

        Vector3 Charge(float dt, Vector3 position)
        {
            PlayerAgent target = enemy.target;
            if (target != null && struck.Count == 0)
            {
                Vector3 want = Flat(target.transform.position - position).normalized;
                if (Vector3.Dot(want, way) > 0.4f) way = Vector3.RotateTowards(way, want, 0.6f * dt, 0f);
            }
            enemy.Face(way);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player) || struck.Contains(player.OwnerClientId)) continue;
                Vector3 offset = player.transform.position - position;
                Vector3 flat = Flat(offset);
                float along = Vector3.Dot(flat, way);
                if (Mathf.Abs(offset.y) > 2.4f || along < -0.3f || along > 2.4f * transform.localScale.x || (flat - way * along).magnitude > 1.3f * transform.localScale.x || !enemy.Reaches(player)) continue;
                struck.Add(player.OwnerClientId);
                if (enemy.Hurt(player, chargeDamage, way, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(way * 8f + Vector3.up * 2.6f);
                CryRpc(SfxId.MeleeHit, 1f, 0.55f);
            }
            bool blocked = Physics.SphereCast(position + Vector3.up * 1.3f, 0.5f, way, out RaycastHit hit, enemy.radius + 1.35f * transform.localScale.x, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) && hit.normal.y < 0.5f;
            if (blocked && phaseClock > 0.25f)
            {
                enemy.Halt();
                Step(stunned);
                CrashRpc(hit.point);
                return Vector3.zero;
            }
            if (phaseClock < chargeTime) return way * chargeSpeed;
            Rest();
            return Vector3.zero;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void CrashRpc(Vector3 point)
        {
            BossFx.Spawn(slamVfx, point, Quaternion.identity, 0.9f);
            BossFx.Shake(point, 26f, 0.6f);
            Sfx.PlayAt(SfxId.RockBreak, point, 1f, 0.6f);
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (act == venting) amount *= info.critical ? ventWeakness : 1.15f;
            else if (act != stunned) amount *= toughness;
            float left = enemy.health.Value - amount;
            if (cry <= 0f && left > 0f)
            {
                cry = Random.Range(2.6f, 4.6f);
                CryRpc(SfxId.BearHuff, 0.9f, Random.Range(0.92f, 1.04f));
            }
            if (enraged || left > enemy.healthMax.Value * 0.5f || act == charging || act == slamming) return amount;
            Enter(roaring | raging);
            heat = 0;
            CryRpc(SfxId.BearRoar, 1f, 0.85f);
            return Mathf.Min(amount, enemy.health.Value - enemy.healthMax.Value * 0.35f);
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => act == 0 ? next : EnemyAnim.Idle;

        protected override void ShowPhase(byte value)
        {
            switch (value & actMask)
            {
                case roaring:
                    body.PlayFor("rugir", roarTime, 0.2f);
                    break;
                case bracing:
                    body.PlayFor("rugir", braceTime * 1.25f, 0.15f);
                    break;
                case swiping:
                    body.PlayFor("patada", swipeTime, 0.14f);
                    break;
                case slamming:
                    body.PlayFor("esmagar", slamTime, 0.18f);
                    break;
                case venting:
                    body.Play("arfar", 0.45f);
                    break;
                case stunned:
                    body.Play("tonto", 0.12f);
                    break;
                default:
                    body.Stop(0.3f);
                    break;
            }
            if (smoke == null) return;
            if ((value & actMask) == venting) smoke.Play();
            else smoke.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        protected override void Animate(float dt)
        {
            int now = phase.Value & actMask;
            float goal = (enraged ? 1.7f : 0.9f) + Mathf.Sin(Time.time * (enraged ? 5f : 2f) + body.seed) * 0.2f;
            if (now == venting) goal = 3.6f + Mathf.Sin(Time.time * 11f) * 0.5f;
            else if (now == slamming || now == bracing) goal = 2.4f;
            else if (now == stunned) goal = 0.35f;
            if (look.isDead) goal = 0f;
            glow = Mathf.MoveTowards(glow, goal, dt * (look.isDead ? 0.8f : 6f));
            body.Glow(0, glow);
            body.Glow(1, look.isDead ? 1.4f : Mathf.Repeat(Time.time + body.seed, 1.6f) < 0.14f ? 3f : 0.25f);
            if (halo != null)
            {
                halo.enabled = glow > 0.05f && LocalNear(50f);
                halo.intensity = haloPower * glow;
            }
            if (look.isDead)
            {
                if (smoke != null && smoke.isEmitting) smoke.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                body.Fall(dt);
                return;
            }
            if (now == 0 && look.windup01 > 0f && body.action != "patada") body.PlayFor("patada", enemy.attackWindup + 0.9f, 0.14f);
            else if (now == 0 && body.action == "patada" && body.actionAge01 >= 1f) body.Stop(0.25f);
            body.gazeWeight = now == 0 ? 0.8f : 0f;
            body.Tick(dt);
        }
    }
}
