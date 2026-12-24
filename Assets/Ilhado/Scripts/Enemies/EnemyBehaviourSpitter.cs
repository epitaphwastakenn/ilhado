using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourSpitter : EnemyBehaviourThrower
    {
        const byte puffing = 1;
        const byte leaping = 2;

        public float nearRange = 5.5f;
        public float farRange = 17f;
        public float puffTime = 0.85f;
        public float leapTime = 0.6f;
        public float leapSpeed = 9.5f;
        public Vector2 spitPause = new Vector2(2.2f, 3.6f);
        public float leapPause = 2.4f;

        Transform sac;
        Transform jaw;
        float spitTimer;
        float leapTimer;
        float sideTimer;
        float side = 1f;
        Vector3 leapDirection;
        float gape;

        protected override void Awake()
        {
            base.Awake();
            sac = look.FindPart("papo");
            jaw = look.FindPart("boca");
        }

        public override void ServerBegin()
        {
            spitTimer = Random.Range(0.4f, 1.4f);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            if (spitTimer > 0f) spitTimer -= dt;
            if (leapTimer > 0f) leapTimer -= dt;
            phaseClock += dt;
            PlayerAgent target = enemy.target;
            if (phase.Value == leaping)
            {
                desired = leapDirection * leapSpeed;
                if (phaseClock >= leapTime) Enter(0);
                return true;
            }
            if (target == null)
            {
                if (phase.Value != 0) Enter(0);
                return false;
            }
            Vector3 offset = Flat(target.transform.position - position);
            float distance = offset.magnitude;
            Vector3 toward = distance > 0.01f ? offset / distance : enemy.facing;
            enemy.Face(toward);
            if (phase.Value == puffing)
            {
                if (enemy.isStaggered)
                {
                    Enter(0);
                    spitTimer = 1.2f;
                    return true;
                }
                if (phaseClock < puffTime) return true;
                Enter(0);
                spitTimer = enemy.TrialRest(Random.Range(spitPause.x, spitPause.y), puffTime);
                if (TryAim(target, out EnemyLobPath path)) ServerLob(path);
                else spitTimer = 0.8f;
                return true;
            }
            if (distance < nearRange && leapTimer <= 0f && !enemy.isStaggered)
            {
                leapTimer = leapPause;
                leapDirection = Quaternion.Euler(0f, Random.Range(-40f, 40f), 0f) * -toward;
                Enter(leaping);
                CryRpc(SfxId.FrogCroak, 0.8f, 1.35f);
                return true;
            }
            bool sees = distance <= farRange && enemy.Reaches(target);
            if (!sees) return false;
            if (spitTimer <= 0f && !enemy.isStaggered)
            {
                Enter(puffing);
                CryRpc(SfxId.FrogCroak, 1f, 0.95f);
                return true;
            }
            sideTimer -= dt;
            if (sideTimer <= 0f)
            {
                sideTimer = Random.Range(1f, 2.4f);
                side = Random.value < 0.5f ? -1f : 1f;
            }
            Vector3 across = new Vector3(toward.z, 0f, -toward.x) * side;
            Vector3 keep = distance < nearRange * 1.5f ? -toward : distance > farRange * 0.75f ? toward : Vector3.zero;
            desired = (across * 0.6f + keep).normalized * (enemy.moveSpeed * 0.6f);
            return true;
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == puffing ? EnemyAnim.Windup : next;

        protected override void Animate(float dt)
        {
            float breath = 0.5f + 0.5f * Mathf.Sin(Time.time * 3.4f + enemy.lookSeed % 9);
            float size = 0.72f + breath * 0.18f;
            float open = 0f;
            Vector3 lift = Vector3.zero;
            Quaternion tilt = Quaternion.identity;
            if (phase.Value == puffing)
            {
                float t = Mathf.Clamp01(phaseAge / puffTime);
                size = Mathf.Lerp(0.8f, 1.75f, Mathf.SmoothStep(0f, 1f, t)) + Mathf.Sin(phaseAge * 40f) * 0.04f * t;
                open = t > 0.8f ? 24f : 0f;
            }
            else if (phase.Value == leaping)
            {
                float t = Mathf.Clamp01(phaseAge / leapTime);
                lift = Vector3.up * (4f * 1.5f * t * (1f - t));
                tilt = Quaternion.Euler(Mathf.Lerp(24f, -26f, t), 0f, 0f);
            }
            if (phase.Value == 0 && phaseAge < 0.3f) open = 34f;
            gape = Mathf.Lerp(gape, open, 1f - Mathf.Exp(-22f * dt));
            look.poseOffset = lift;
            look.poseTilt = Quaternion.Slerp(look.poseTilt, tilt, 1f - Mathf.Exp(-16f * dt));
            if (sac != null) sac.localScale = Vector3.Lerp(sac.localScale, new Vector3(size, size, size), 1f - Mathf.Exp(-16f * dt));
            if (jaw != null) jaw.localRotation = Quaternion.Euler(gape, 0f, 0f);
        }
    }
}
