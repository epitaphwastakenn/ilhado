using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourSwarm : EnemyBehaviour
    {
        const byte weaving = 0;
        const byte lunging = 1;
        const byte scattering = 2;

        public float ring = 4.2f;
        public float weaveAngle = 42f;
        public float weaveSpeed = 5.5f;
        public float lungeRange = 4.6f;
        public float lungeTime = 0.42f;
        public float lungeSpeed = 11f;
        public float scatterTime = 0.9f;
        public Vector2 lungePause = new Vector2(0.7f, 2.1f);

        Vector3 lungeDirection;
        float lungeTimer;
        float side = 1f;
        bool bitten;
        Transform leftCase;
        Transform rightCase;

        protected override void Awake()
        {
            base.Awake();
            leftCase = look.FindPart("elitroE");
            rightCase = look.FindPart("elitroD");
        }

        public override void ServerBegin()
        {
            side = NetworkObjectId % 2 == 0 ? 1f : -1f;
            lungeTimer = Random.Range(0.3f, lungePause.y);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            PlayerAgent target = enemy.target;
            if (target == null)
            {
                if (phase.Value != weaving) Enter(weaving);
                return false;
            }
            Vector3 offset = Flat(target.transform.position - position);
            float distance = offset.magnitude;
            Vector3 toward = distance > 0.01f ? offset / distance : enemy.facing;
            switch (phase.Value)
            {
                case lunging:
                    enemy.Face(lungeDirection);
                    desired = lungeDirection * lungeSpeed;
                    if (!bitten && distance < enemy.attackRange && Mathf.Abs(target.transform.position.y - position.y) < 1.4f) Bite(target);
                    if (phaseClock >= lungeTime) Enter(scattering);
                    return true;
                case scattering:
                    Vector3 away = Quaternion.Euler(0f, side * 55f, 0f) * -toward;
                    enemy.Face(away);
                    desired = away * enemy.moveSpeed;
                    if (phaseClock >= scatterTime) Enter(weaving);
                    return true;
            }
            if (distance > 24f || !enemy.Reaches(target)) return false;
            lungeTimer -= dt;
            enemy.Face(toward);
            if (lungeTimer <= 0f && distance < lungeRange && !enemy.isStaggered)
            {
                lungeTimer = Random.Range(lungePause.x, lungePause.y);
                lungeDirection = toward;
                bitten = false;
                Enter(lunging);
                CryRpc(SfxId.BugChitter, 0.6f, Random.Range(1.5f, 1.8f));
                return true;
            }
            float turn = Mathf.Sin(Time.time * weaveSpeed + NetworkObjectId * 1.7f) * weaveAngle;
            Vector3 across = new Vector3(toward.z, 0f, -toward.x) * side;
            Vector3 course = distance > ring ? Quaternion.Euler(0f, turn, 0f) * toward : (across + toward * ((distance - ring * 0.7f) * 0.6f)).normalized;
            desired = course * enemy.moveSpeed;
            enemy.Face(distance > ring ? course : toward);
            return true;
        }

        void Bite(PlayerAgent target)
        {
            bitten = true;
            if (!enemy.Reaches(target)) return;
            enemy.Hurt(target, enemy.damage, lungeDirection, DamageSource.Melee);
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == lunging ? EnemyAnim.Attack : next;

        protected override void Animate(float dt)
        {
            float open = 0f;
            Vector3 lift = Vector3.zero;
            Quaternion tilt = Quaternion.identity;
            if (phase.Value == lunging)
            {
                float t = Mathf.Clamp01(phaseAge / lungeTime);
                open = 62f + Mathf.Sin(Time.time * 70f) * 8f;
                lift = Vector3.up * (4f * 0.55f * t * (1f - t));
                tilt = Quaternion.Euler(-16f, 0f, 0f);
            }
            float blend = 1f - Mathf.Exp(-26f * dt);
            if (leftCase != null) leftCase.localRotation = Quaternion.Slerp(leftCase.localRotation, Quaternion.Euler(open * 0.3f, -open, 0f), blend);
            if (rightCase != null) rightCase.localRotation = Quaternion.Slerp(rightCase.localRotation, Quaternion.Euler(open * 0.3f, open, 0f), blend);
            look.poseOffset = lift;
            look.poseTilt = Quaternion.Slerp(look.poseTilt, tilt, blend);
        }
    }
}
