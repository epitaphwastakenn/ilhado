using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(BeastBody))]
    public class EnemyBehaviourGlowElk : EnemyBehaviour
    {
        const byte scraping = 1;
        const byte charging = 2;
        const byte stunned = 3;
        const byte hooking = 4;
        const byte kicking = 5;
        const byte bellowing = 6;
        const byte braking = 7;
        const byte hurrying = 8;

        public Vector2 chargeRange = new Vector2(5.5f, 22f);
        public Vector2 chargePause = new Vector2(3f, 4.8f);
        public float scrapeTime = 1.25f;
        public float hurriedScrape = 0.8f;
        public float chargeSpeed = 13f;
        public float chargeTime = 1.9f;
        public float chargeSteer = 0.45f;
        public float chargeWidth = 1.05f;
        public float chargeDamage = 34f;
        public float stunTime = 2.8f;
        public float stunWeakness = 1.6f;
        public float brakeTime = 0.6f;
        public float hookRange = 2.9f;
        public float hookTime = 1.4f;
        public float hookMark = 0.68f;
        public float hookDamage = 24f;
        public float kickRange = 2.8f;
        public float kickTime = 1.15f;
        public float kickMark = 0.52f;
        public float kickDamage = 27f;
        public float bellowTime = 1.7f;
        public GameObject crashVfx;
        public GameObject scrapeVfx;
        public ParticleSystem sparks;
        public Light halo;

        readonly HashSet<ulong> struck = new HashSet<ulong>();

        BeastBody body;
        Vector3 way;
        float chargeWait = 1.4f;
        float strikeWait;
        float cry;
        float glow = 1f;
        float haloPower;
        bool announced;
        bool chained;
        bool landed;
        int scrapes;

        public override bool passesPlayers => phase.Value == charging;
        public override bool holdsCourse => phase.Value == charging || phase.Value == braking;

        bool wounded => enemy.health01 < 0.5f;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<BeastBody>();
            haloPower = halo != null ? halo.intensity : 0f;
            Slim(0.56f, 2f);
            BoxCollider[] boxes = body.Parts<BoxCollider>();
            if (boxes.Length > 2) body.Cling(boxes[2], "pescoco");
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            body.Dress(enemy.lookSeed);
        }

        public override void Enlarge(float scale)
        {
            chargeWidth *= scale * 0.8f;
            hookRange *= scale * 0.9f;
            kickRange *= scale * 0.9f;
            chargeRange.x *= 1.3f;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (chargeWait > 0f) chargeWait -= dt;
            if (strikeWait > 0f) strikeWait -= dt;
            if (cry > 0f) cry -= dt;
            PlayerAgent target = enemy.target;
            switch (phase.Value)
            {
                case scraping:
                case hurrying:
                    if (target == null)
                    {
                        Enter(0);
                        return true;
                    }
                    enemy.Face(target.transform.position - position);
                    if (phaseClock < (phase.Value == hurrying ? hurriedScrape : scrapeTime)) return true;
                    way = Flat(target.transform.position + Flat(PlayerVelocity(target)) * 0.2f - position).normalized;
                    struck.Clear();
                    Enter(charging);
                    CryRpc(SfxId.ElkBellow, 0.8f, 1.25f);
                    return true;
                case charging:
                    desired = Charge(dt, position);
                    return true;
                case stunned:
                    if (phaseClock >= stunTime) Enter(0);
                    return true;
                case braking:
                    desired = way * (chargeSpeed * 0.35f * (1f - Mathf.Clamp01(phaseClock / brakeTime)));
                    if (phaseClock < brakeTime) return true;
                    Enter(0);
                    if (wounded && !chained && target != null) BeginCharge(target, position, true);
                    return true;
                case hooking:
                    if (target != null && phaseClock < hookMark - 0.16f) enemy.Face(target.transform.position - position);
                    if (!landed && phaseClock >= hookMark) Sweep(position, enemy.facing, hookRange + 0.35f, 78f, hookDamage, 5f, 2.2f);
                    if (phaseClock >= hookTime) Enter(0);
                    return true;
                case kicking:
                    if (!landed && phaseClock >= kickMark) Sweep(position, -enemy.facing, kickRange + 0.3f, 48f, kickDamage, 7f, 2.4f);
                    if (phaseClock >= kickTime) Enter(0);
                    return true;
                case bellowing:
                    if (target != null) enemy.Face(target.transform.position - position);
                    if (phaseClock >= bellowTime) Enter(0);
                    return true;
            }
            if (target == null)
            {
                announced = false;
                return false;
            }
            enemy.HoldAttack(0.5f);
            Vector3 offset = target.transform.position - position;
            float distance = Flat(offset).magnitude;
            bool sees = Mathf.Abs(offset.y) < 2.6f && enemy.Reaches(target);
            if (!sees || enemy.isStaggered) return false;
            if (!announced)
            {
                announced = true;
                if (distance > 7f)
                {
                    Enter(bellowing);
                    CryRpc(SfxId.ElkBellow, 1f, Random.Range(0.95f, 1.03f));
                    return true;
                }
            }
            if (strikeWait <= 0f && Behind(position, out PlayerAgent sneak))
            {
                landed = false;
                strikeWait = kickTime + Random.Range(0.5f, 1.2f);
                Enter(kicking);
                CryRpc(SfxId.ElkSnort, 1f, 1.15f);
                return true;
            }
            if (strikeWait <= 0f && distance <= hookRange && Vector3.Angle(enemy.facing, Flat(offset)) < 60f)
            {
                landed = false;
                strikeWait = hookTime + Random.Range(0.4f, 1f);
                Enter(hooking);
                CryRpc(SfxId.ElkSnort, 1f, 0.9f);
                return true;
            }
            if (chargeWait > 0f || distance < chargeRange.x || distance > chargeRange.y || !Clear(position, target.transform.position)) return false;
            BeginCharge(target, position, false);
            return true;
        }

        void BeginCharge(PlayerAgent target, Vector3 position, bool again)
        {
            if (!enemy.Reaches(target) || Planar(target.transform.position, position) < 3f) return;
            chained = again;
            chargeWait = Random.Range(chargePause.x, chargePause.y);
            Enter(again ? hurrying : scraping);
            CryRpc(SfxId.ElkSnort, 1f, again ? 1.1f : 1f);
        }

        bool Behind(Vector3 position, out PlayerAgent sneak)
        {
            sneak = NearestPlayer(position, kickRange);
            return sneak != null && Vector3.Angle(-enemy.facing, Flat(sneak.transform.position - position)) < 42f && Mathf.Abs(sneak.transform.position.y - position.y) < 1.6f && enemy.Reaches(sneak);
        }

        static bool Clear(Vector3 from, Vector3 to)
        {
            Vector3 offset = Flat(to - from);
            return !Physics.SphereCast(from + Vector3.up * 1.2f, 0.55f, offset.normalized, out RaycastHit hit, Mathf.Max(0f, offset.magnitude - 1f), Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) || hit.normal.y > 0.6f;
        }

        Vector3 Charge(float dt, Vector3 position)
        {
            PlayerAgent target = enemy.target;
            if (target != null && struck.Count == 0)
            {
                Vector3 want = Flat(target.transform.position - position).normalized;
                if (Vector3.Dot(want, way) > 0.5f) way = Vector3.RotateTowards(way, want, chargeSteer * dt, 0f);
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
                if (Mathf.Abs(offset.y) > 2.2f || along < -0.3f || along > 2.1f * transform.localScale.x || (flat - way * along).magnitude > chargeWidth || !enemy.Reaches(player)) continue;
                struck.Add(player.OwnerClientId);
                if (enemy.Hurt(player, chargeDamage, way, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(way * 7.5f + Vector3.up * 2.6f);
                CryRpc(SfxId.MeleeHit, 1f, 0.7f);
            }
            float reach = enemy.radius + 1.35f * transform.localScale.x;
            bool blocked = Physics.SphereCast(position + Vector3.up * 1.25f, 0.4f, way, out RaycastHit hit, reach, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) && hit.normal.y < 0.5f;
            if (blocked && phaseClock > 0.2f)
            {
                enemy.Halt();
                Enter(stunned);
                CrashRpc(hit.point);
                return Vector3.zero;
            }
            if (phaseClock >= chargeTime)
            {
                Enter(braking);
                return Vector3.zero;
            }
            return way * chargeSpeed;
        }

        void Sweep(Vector3 position, Vector3 toward, float range, float angle, float amount, float knock, float lift)
        {
            landed = true;
            CryRpc(SfxId.Whoosh, 0.9f, 0.7f);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - position;
                if (Mathf.Abs(offset.y) > 2f || Flat(offset).magnitude > range || Vector3.Angle(toward, Flat(offset)) > angle || !enemy.Reaches(player)) continue;
                if (enemy.Hurt(player, amount, toward, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(toward * knock + Vector3.up * lift);
                CryRpc(SfxId.MeleeHit, 1f, 0.85f);
            }
        }

        [Unity.Netcode.Rpc(Unity.Netcode.SendTo.Everyone, InvokePermission = Unity.Netcode.RpcInvokePermission.Server)]
        void CrashRpc(Vector3 point)
        {
            BossFx.Spawn(crashVfx, point, Quaternion.LookRotation(-transform.forward), 1f);
            BossFx.Shake(point, 18f, 0.4f);
            Sfx.PlayAt(SfxId.RockBreak, point, 1f, 0.85f);
            Sfx.PlayAt(SfxId.ElkSnort, point, 1f, 0.7f);
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (phase.Value == stunned) amount *= stunWeakness;
            if (cry <= 0f && enemy.health.Value > amount)
            {
                cry = Random.Range(1.6f, 3f);
                CryRpc(SfxId.ElkSnort, 0.8f, Random.Range(0.9f, 1.05f));
            }
            return amount;
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == 0 ? next : EnemyAnim.Idle;

        protected override void ShowPhase(byte value)
        {
            scrapes = 0;
            switch (value)
            {
                case scraping:
                case hurrying:
                    body.PlayFor("raspar", value == hurrying ? hurriedScrape : scrapeTime, 0.18f);
                    break;
                case charging:
                    body.Play("investir", 0.12f);
                    break;
                case stunned:
                    body.Play("tonto", 0.12f);
                    break;
                case hooking:
                    body.PlayFor("chifrada", hookTime, 0.12f);
                    break;
                case kicking:
                    body.PlayFor("coice", kickTime, 0.1f);
                    break;
                case bellowing:
                    body.PlayFor("bramir", bellowTime, 0.2f);
                    break;
                default:
                    body.Stop(value == braking ? 0.35f : 0.25f);
                    break;
            }
            if (sparks == null) return;
            if (value == charging) sparks.Play();
            else sparks.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        protected override void Animate(float dt)
        {
            float goal = 1f;
            float rate = 4f;
            switch (phase.Value)
            {
                case scraping:
                case hurrying:
                    goal = 1f + 2.4f * Mathf.Clamp01(phaseAge / scrapeTime);
                    Scrape();
                    break;
                case charging:
                    goal = 3.4f + Mathf.Sin(Time.time * 47f) * 0.5f;
                    rate = 20f;
                    break;
                case stunned:
                    goal = Mathf.PerlinNoise(Time.time * 9f, body.seed) > 0.55f ? 0.9f : 0.12f;
                    rate = 14f;
                    break;
                case bellowing:
                    goal = 2.2f;
                    break;
                default:
                    goal = 0.85f + Mathf.Sin(Time.time * 1.7f + body.seed) * 0.2f;
                    break;
            }
            if (look.isDead) goal = 0f;
            glow = Mathf.MoveTowards(glow, goal, dt * rate);
            body.Glow(0, glow);
            if (halo != null)
            {
                halo.enabled = glow > 0.05f && LocalNear(45f);
                halo.intensity = haloPower * glow;
            }
            if (look.isDead)
            {
                if (sparks != null && sparks.isEmitting) sparks.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                body.Fall(dt);
                return;
            }
            if (phase.Value == 0 && look.windup01 > 0f && body.action != "chifrada") body.PlayFor("chifrada", enemy.attackWindup + 0.8f, 0.12f);
            else if (phase.Value == 0 && body.action == "chifrada" && body.actionAge01 >= 1f) body.Stop(0.2f);
            body.gazeWeight = phase.Value == 0 ? 0.9f : 0f;
            body.Tick(dt);
        }

        void Scrape()
        {
            float t = body.actionAge01;
            if (scrapes >= 2 || t < (scrapes == 0 ? 0.42f : 0.74f)) return;
            scrapes++;
            if (!LocalNear(30f)) return;
            Vector3 hoof = GroundBelow(transform.TransformPoint(new Vector3(0.2f, 0.2f, 0.45f)));
            BossFx.Spawn(scrapeVfx, hoof, Quaternion.LookRotation(-transform.forward), 1f);
            Sfx.PlayAt(SfxId.ImpactDirt, hoof, 0.9f, 0.7f);
        }
    }
}
