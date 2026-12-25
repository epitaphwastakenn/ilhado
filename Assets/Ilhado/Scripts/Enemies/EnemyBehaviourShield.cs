using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourShield : EnemyBehaviour
    {
        const byte guarding = 0;
        const byte raising = 1;
        const byte stuck = 2;

        public float guardAngle = 64f;
        public float leakShare = 0.08f;
        public float strikeRange = 2.9f;
        public float strikeReach = 1.9f;
        public float strikeRadius = 1.75f;
        public float raiseTime = 0.8f;
        public float stuckTime = 1.5f;
        public float strikePause = 1.1f;
        public GameObject blockVfxPrefab;
        public GameObject slamVfxPrefab;
        public Color dangerColor = new Color(1f, 0.38f, 0.26f, 1f);

        Vector3 strikePoint;
        float pause;
        Transform claw;
        Transform pincer;
        Transform small;
        Transform eyes;
        float recoil;

        public override void Enlarge(float scale)
        {
            strikeRange *= scale;
            strikeReach *= scale;
            strikeRadius *= scale * 0.85f;
        }

        protected override void Awake()
        {
            base.Awake();
            claw = look.FindPart("escudo");
            pincer = look.FindPart("dedo");
            small = look.FindPart("garra");
            eyes = look.FindPart("olhos");
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            if (pause > 0f) pause -= dt;
            phaseClock += dt;
            switch (phase.Value)
            {
                case raising:
                    enemy.Face(strikePoint - position);
                    if (phaseClock >= raiseTime) Slam();
                    return true;
                case stuck:
                    enemy.Face(strikePoint - position);
                    if (phaseClock >= stuckTime) Enter(guarding);
                    return true;
            }
            PlayerAgent target = enemy.target;
            if (target == null) return false;
            Vector3 offset = Flat(target.transform.position - position);
            float distance = offset.magnitude;
            if (distance > strikeRange || !enemy.Reaches(target)) return false;
            enemy.Face(offset);
            if (distance < strikeRange * 0.45f) desired = -offset.normalized * (enemy.moveSpeed * 0.5f);
            bool facingTarget = Vector3.Angle(enemy.facing, offset) < 35f;
            if (pause > 0f || enemy.isStaggered || !facingTarget) return true;
            strikePoint = GroundBelow(position + enemy.facing * Mathf.Min(strikeReach, distance));
            Enter(raising);
            WarnRpc(strikePoint, strikeRadius, raiseTime, dangerColor);
            return true;
        }

        void Slam()
        {
            Enter(stuck);
            pause = enemy.isTrial ? enemy.TrialRest(Mathf.Max(strikePause, stuckTime), raiseTime) : strikePause;
            SlamRpc(strikePoint);
            var players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent victim = players[i];
                if (victim == null || !victim.isAlive || Planar(victim.transform.position, strikePoint) > strikeRadius || Mathf.Abs(victim.transform.position.y - strikePoint.y) > 1.6f || !enemy.Reaches(victim)) continue;
                Vector3 push = Flat(victim.transform.position - transform.position).normalized;
                if (!enemy.Hurt(victim, enemy.damage, push, DamageSource.Melee)) continue;
                if (victim.motor != null) victim.motor.ServerKnock(push * enemy.hitKnockback + Vector3.up * 2f);
            }
            if (Game.building == null || !Physics.Raycast(enemy.center, enemy.facing, out RaycastHit hit, strikeReach + 0.6f, Layers.structureMask, QueryTriggerInteraction.Ignore)) return;
            StructurePiece piece = hit.collider.GetComponentInParent<StructurePiece>();
            if (piece == null || !piece.isAlive || !BuildingSystem.CommonEnemyCanBreak(piece) || !enemy.TargetOwns(piece)) return;
            piece.ApplyDamage(new DamageInfo(enemy.damage * enemy.structureDamageMultiplier, hit.point, enemy.facing, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, enemy.attackerId, 0));
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (phase.Value != guarding || info.critical || (info.source != DamageSource.Bullet && info.source != DamageSource.Melee)) return amount;
            Vector3 incoming = Flat(info.direction);
            if (incoming.sqrMagnitude < 0.0001f || Vector3.Angle(-incoming, enemy.facing) > guardAngle) return amount;
            quietHit = true;
            BlockRpc(info.point, -incoming.normalized);
            return amount * leakShare;
        }

        public override EnemyAnim ServerPose(EnemyAnim next)
        {
            if (phase.Value == raising) return EnemyAnim.Windup;
            return phase.Value == stuck ? EnemyAnim.Attack : next;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void BlockRpc(Vector3 point, Vector3 normal)
        {
            recoil = 1f;
            Vector3 at = enemy != null && (point - enemy.center).sqrMagnitude < 9f ? point : enemy.center + normal * 0.8f;
            if (blockVfxPrefab != null) Vfx.Spawn(blockVfxPrefab, at, Quaternion.LookRotation(normal), 1f);
            Sfx.PlayAt(SfxId.Ricochet, at, 1f, 0.9f);
            Sfx.PlayAt(SfxId.ImpactStone, at, 0.7f, 1.2f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SlamRpc(Vector3 point)
        {
            if (slamVfxPrefab != null) Vfx.Spawn(slamVfxPrefab, point, Quaternion.identity, 1f);
            Sfx.PlayAt(SfxId.BossSlam, point, 0.5f, 1.5f);
            BossFx.Shake(point, 9f, 0.28f);
        }

        protected override void Animate(float dt)
        {
            recoil = Mathf.MoveTowards(recoil, 0f, dt * 6f);
            Quaternion clawGoal = Quaternion.Euler(-recoil * 14f, 0f, 0f);
            Vector3 offset = Vector3.back * (recoil * 0.12f);
            float open = 4f + Mathf.Sin(Time.time * 2.1f + enemy.lookSeed % 7) * 4f;
            float speed = 12f;
            if (phase.Value == raising)
            {
                float t = Mathf.Clamp01(phaseAge / raiseTime);
                clawGoal = Quaternion.Euler(-88f * Mathf.SmoothStep(0f, 1f, t), 0f, Mathf.Sin(phaseAge * 42f) * 2.5f * t);
                offset = new Vector3(0f, 0.35f, -0.1f) * t;
                open = 34f * t;
            }
            else if (phase.Value == stuck)
            {
                float lift = Mathf.Clamp01((phaseAge - stuckTime + 0.35f) / 0.35f);
                clawGoal = Quaternion.Euler(Mathf.Lerp(38f, 0f, lift), 0f, Mathf.Sin(phaseAge * 30f) * 3f * (1f - lift));
                offset = new Vector3(0f, -0.12f, 0.35f) * (1f - lift);
                open = 0f;
                speed = 34f;
            }
            float blend = 1f - Mathf.Exp(-speed * dt);
            if (claw != null)
            {
                claw.localRotation = Quaternion.Slerp(claw.localRotation, clawGoal, blend);
                claw.localPosition = Vector3.Lerp(claw.localPosition, look.PivotOf("escudo") + offset, blend);
            }
            if (pincer != null) pincer.localRotation = Quaternion.Slerp(pincer.localRotation, Quaternion.Euler(-open, 0f, 0f), blend);
            if (small != null) small.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 3.2f) * 9f, Mathf.Sin(Time.time * 1.9f) * 7f, 0f);
            if (eyes != null) eyes.localRotation = Quaternion.Euler(0f, Mathf.Sin(Time.time * 1.1f + enemy.lookSeed % 5) * 12f, Mathf.Sin(Time.time * 1.6f) * 4f);
        }
    }
}
