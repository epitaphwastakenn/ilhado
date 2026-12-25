using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourSplitter : EnemyBehaviour
    {
        const byte gathering = 1;
        const byte airborne = 2;
        const byte settled = 3;
        const byte broken = 4;

        public string childId = "escaravelho";
        public int childMin = 3;
        public int childMax = 4;
        public float gatherTime = 0.55f;
        public float airTime = 0.7f;
        public float settleTime = 0.9f;
        public float slamRadius = 2.2f;
        public Vector2 slamRange = new Vector2(1.5f, 7.5f);
        public float slamHeight = 2.4f;
        public Vector2 slamPause = new Vector2(2.2f, 3.6f);
        public GameObject slamVfxPrefab;
        public Color dangerColor = new Color(0.72f, 0.42f, 1f, 1f);

        Vector3 from;
        Vector3 to;
        float slamTimer = 1f;
        Transform lid;
        Transform glow;

        public override void Enlarge(float scale)
        {
            slamRadius *= scale * 0.85f;
            slamRange.y *= 1.4f;
            slamHeight *= 1.5f;
        }

        protected override void Awake()
        {
            base.Awake();
            lid = look.FindPart("tampa");
            glow = look.FindPart("olhos");
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (slamTimer > 0f) slamTimer -= dt;
            PlayerAgent target = enemy.target;
            switch (phase.Value)
            {
                case gathering:
                    if (target != null) enemy.Face(to - position);
                    if (phaseClock < gatherTime) return true;
                    from = position;
                    Enter(airborne);
                    return true;
                case airborne:
                    return true;
                case settled:
                    if (phaseClock >= enemy.TrialRest(settleTime, gatherTime + airTime)) Enter(0);
                    return true;
            }
            if (target == null || slamTimer > 0f || enemy.isStaggered || !enemy.isGrounded) return false;
            float distance = Planar(target.transform.position, position);
            if (distance < slamRange.x * 0.2f || distance > slamRange.y || !enemy.Reaches(target)) return false;
            Vector3 aim = target.transform.position + Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * 0.35f, 2f);
            Vector3 approach = Flat(aim - position);
            float stop = Mathf.Min(1.05f, approach.magnitude);
            to = GroundBelow(aim - approach.normalized * stop);
            Enter(gathering);
            WarnRpc(to, slamRadius, gatherTime + airTime, dangerColor);
            CryRpc(SfxId.BugChitter, 0.9f, 0.7f);
            return true;
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            if (phase.Value != airborne) return false;
            float t = Mathf.Clamp01(phaseClock / airTime);
            Vector3 goal = Vector3.Lerp(from, to, t) + Vector3.up * (4f * slamHeight * t * (1f - t));
            enemy.Glide((goal - position) / Mathf.Max(dt, 0.0001f), dt);
            if (t < 1f) return true;
            slamTimer = enemy.TrialRest(Random.Range(slamPause.x, slamPause.y), gatherTime + airTime);
            Enter(settled);
            Land(Planar(transform.position, to) < 1.6f ? to : transform.position);
            return true;
        }

        void Land(Vector3 point)
        {
            var players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent victim = players[i];
                if (victim == null || !victim.isAlive || IsSheltered(victim) || Planar(victim.transform.position, point) > slamRadius || Mathf.Abs(victim.transform.position.y - point.y) > 1.6f || Blocked(point, victim)) continue;
                Vector3 push = Flat(victim.transform.position - point);
                push = push.sqrMagnitude > 0.01f ? push.normalized : enemy.facing;
                if (enemy.Hurt(victim, enemy.damage, push, DamageSource.Melee) && victim.motor != null) victim.motor.ServerKnock(push * enemy.hitKnockback + Vector3.up * 2f);
            }
        }

        static bool Blocked(Vector3 point, PlayerAgent victim) => Physics.Linecast(point + Vector3.up * 0.6f, victim.transform.position + Vector3.up * 1f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore);

        public override void ServerDied(DamageInfo info)
        {
            Enter(broken);
            EnemyManager manager = Game.enemies;
            if (manager == null || string.IsNullOrEmpty(childId) || !enemy.isZoneNative && Deadzone.Contains(transform.position, EnemyManager.zoneClearance)) return;
            PlayerAgent prey = info.fromPlayer ? Game.FindPlayer(info.attackerClientId) : NearestPlayer(transform.position, 40f);
            int count = Random.Range(childMin, childMax + 1);
            for (int i = 0; i < count; i++)
            {
                Vector3 offset = Quaternion.Euler(0f, 360f * i / count + Random.Range(-20f, 20f), 0f) * Vector3.forward;
                Enemy child = manager.ServerSpawnGuest(childId, transform.position + offset * 0.55f, prey, 45f);
                if (child == null) continue;
                if (enemy.isTrial) child.ServerJoinTrial();
                child.FaceNow(offset);
                child.Shove(offset * 7f);
            }
        }

        public override EnemyAnim ServerPose(EnemyAnim next)
        {
            if (phase.Value == gathering) return EnemyAnim.Windup;
            if (phase.Value == airborne) return EnemyAnim.Attack;
            return phase.Value == settled ? EnemyAnim.Idle : next;
        }

        protected override void ShowPhase(byte value)
        {
            look.hidden = value == broken;
            if (value != settled) return;
            if (slamVfxPrefab != null) Vfx.Spawn(slamVfxPrefab, transform.position, Quaternion.identity, enemy.bodyScale);
            Sfx.PlayAt(SfxId.Land, transform.position, 1f, 0.6f);
            Sfx.PlayAt(SfxId.ImpactStone, transform.position, 0.9f, 0.7f);
            BossFx.Shake(transform.position, 8f, 0.22f);
        }

        protected override void Animate(float dt)
        {
            float time = Time.time + enemy.lookSeed % 7;
            float blend = 1f - Mathf.Exp(-14f * dt);
            Quaternion tilt = Quaternion.Euler(0f, 0f, Mathf.Sin(time * 2.6f) * 4f);
            Vector3 scale = Vector3.one;
            float rattle = Mathf.Repeat(time * 0.35f, 1f) < 0.22f ? 1f : 0.15f;
            switch (phase.Value)
            {
                case gathering:
                    float t = Mathf.Clamp01(phaseAge / gatherTime);
                    scale = new Vector3(1f + 0.12f * t, 1f - 0.16f * t, 1f + 0.12f * t);
                    tilt = Quaternion.Euler(-12f * t, 0f, Mathf.Sin(phaseAge * 48f) * 3f * t);
                    rattle = 2f;
                    break;
                case airborne:
                    tilt = Quaternion.Euler(Mathf.Lerp(-22f, 24f, Mathf.Clamp01(phaseAge / airTime)), 0f, 0f);
                    rattle = 3f;
                    break;
                case settled:
                    tilt = Quaternion.Euler(0f, 0f, Mathf.Sin(phaseAge * 14f) * 11f * Mathf.Clamp01(1f - phaseAge / settleTime));
                    rattle = 1f;
                    break;
            }
            look.poseTilt = Quaternion.Slerp(look.poseTilt, tilt, blend);
            look.poseScale = Vector3.Lerp(look.poseScale, scale, blend);
            if (lid != null)
            {
                lid.localRotation = Quaternion.Euler(Mathf.Sin(time * 27f) * 5f * rattle - 6f, 0f, Mathf.Sin(time * 31f) * 4f * rattle);
                lid.localPosition = look.PivotOf("tampa") + Vector3.up * (0.03f * rattle * Mathf.Abs(Mathf.Sin(time * 23f)));
            }
            if (glow != null) glow.localPosition = look.PivotOf("olhos") + new Vector3(Mathf.Sin(time * 1.4f) * 0.05f, Mathf.Sin(time * 2.1f) * 0.02f, 0f);
        }
    }
}
