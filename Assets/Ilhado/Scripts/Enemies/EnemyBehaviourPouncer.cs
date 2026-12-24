using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(UndeadBody))]
    public class EnemyBehaviourPouncer : EnemyBehaviour
    {
        const byte crouching = 1;
        const byte flying = 2;
        const byte sprawled = 3;

        public Vector2 pounceRange = new Vector2(4f, 10.5f);
        public Vector2 pouncePause = new Vector2(2.6f, 4.6f);
        public float crouchTime = 0.42f;
        public float pounceSpeed = 14f;
        public float pounceArch = 1.15f;
        public float pounceDamage = 20f;
        public float sprawlTime = 0.75f;
        public float missTime = 1.35f;

        UndeadBody body;
        Vector3 from;
        Vector3 to;
        float seconds;
        float wait = 0.8f;
        float rest;
        float run;
        float hurtCry;

        public override bool passesPlayers => phase.Value == flying;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<UndeadBody>();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            body.Dress(enemy);
            body.Grow(0f);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (wait > 0f) wait -= dt;
            if (hurtCry > 0f) hurtCry -= dt;
            PlayerAgent target = enemy.target;
            switch (phase.Value)
            {
                case crouching:
                    if (target == null || enemy.isStaggered)
                    {
                        Enter(0);
                        wait = 1f;
                        return true;
                    }
                    enemy.Face(target.transform.position - position);
                    if (phaseClock >= crouchTime) Launch(target, position);
                    return true;
                case flying:
                    return true;
                case sprawled:
                    if (phaseClock >= rest) Enter(0);
                    return true;
            }
            if (target == null || wait > 0f || enemy.isStaggered || !enemy.isGrounded) return false;
            float distance = Planar(target.transform.position, position);
            if (distance < pounceRange.x || distance > pounceRange.y || Mathf.Abs(target.transform.position.y - position.y) > 2.6f || !enemy.Reaches(target)) return false;
            Enter(crouching);
            CryRpc(SfxId.RipperShriek, 1f, Random.Range(0.96f, 1.05f));
            return true;
        }

        void Launch(PlayerAgent target, Vector3 position)
        {
            from = position;
            Vector3 feet = target.transform.position;
            seconds = Mathf.Clamp(Vector3.Distance(feet, from) / pounceSpeed, 0.32f, 0.8f);
            Vector3 lead = Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * (seconds * 0.6f), 3f);
            Vector3 beyond = Flat(feet - from).normalized * 0.6f;
            to = GroundBelow(feet + lead + beyond) + Vector3.up * 0.08f;
            wait = Random.Range(pouncePause.x, pouncePause.y);
            Enter(flying);
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            if (phase.Value != flying) return false;
            float t = Mathf.Clamp01(phaseClock / seconds);
            Vector3 goal = Vector3.Lerp(from, to, t) + Vector3.up * (4f * pounceArch * t * (1f - t));
            enemy.Face(to - from);
            CollisionFlags touched = enemy.Glide((goal - position) / Mathf.Max(dt, 0.0001f), dt);
            PlayerAgent near = NearestPlayer(transform.position, 1.7f);
            if (near != null && !IsSheltered(near) && Mathf.Abs(near.transform.position.y - transform.position.y) < 1.7f && enemy.Reaches(near))
            {
                Vector3 push = Flat(to - from).normalized;
                if (enemy.Hurt(near, pounceDamage, push, DamageSource.Melee))
                {
                    if (near.motor != null) near.motor.ServerKnock(push * 6.5f + Vector3.up * 1.6f);
                    near.vitals.ApplySlow(30f, 1.1f);
                }
                CryRpc(SfxId.RipperAttack, 1f, 1f);
                Land(sprawlTime);
                return true;
            }
            if (t >= 1f || (touched & CollisionFlags.Sides) != 0 && phaseClock > 0.12f) Land(missTime);
            return true;
        }

        void Land(float recovery)
        {
            rest = recovery;
            Enter(sprawled);
            enemy.Shove(Flat(to - from).normalized * 4.5f);
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (enemy.health.Value > amount && hurtCry <= 0f)
            {
                hurtCry = Random.Range(0.9f, 1.8f);
                CryRpc(SfxId.RipperHurt, 0.9f, Random.Range(0.95f, 1.06f));
            }
            return amount;
        }

        public override EnemyAnim ServerPose(EnemyAnim next)
        {
            if (phase.Value == crouching) return EnemyAnim.Windup;
            if (phase.Value == flying) return EnemyAnim.Attack;
            return phase.Value == sprawled ? EnemyAnim.Idle : next;
        }

        protected override void Animate(float dt)
        {
            if (look.isDead)
            {
                body.Fall(dt);
                return;
            }
            float speed = look.planarVelocity.magnitude;
            float speed01 = Mathf.Clamp01(speed / Mathf.Max(0.1f, enemy.moveSpeed));
            run = Mathf.MoveTowards(run, speed01 > 0.55f ? 1f : 0f, dt * 4f);
            UndeadPose pose = body.Walk(speed01, 0.15f + run * 0.2f);
            Twitch(ref pose);
            if (run > 0f) pose = UndeadPose.Mix(pose, Gallop(speed01), run);
            body.Swipe(ref pose, phase.Value == 0 ? look.windup01 : 0f, phase.Value == 0 ? look.strike01 : 0f);
            body.Flinch(ref pose);
            float sharpness = look.strike01 > 0f ? 30f : 18f;
            switch (phase.Value)
            {
                case crouching:
                    Crouch(ref pose, Mathf.Clamp01(phaseAge / crouchTime));
                    body.Blaze(Mathf.Clamp01(phaseAge / crouchTime * 2f));
                    break;
                case flying:
                    Fly(ref pose);
                    body.Blaze(1f);
                    sharpness = 26f;
                    break;
                case sprawled:
                    float hold = Mathf.Clamp01(1f - (phaseAge - 0.3f) / 0.5f);
                    pose = UndeadPose.Mix(pose, UndeadPose.Crouch(body.side), hold);
                    pose.torso.x += 20f * hold;
                    break;
            }
            body.Show(pose, sharpness, dt);
        }

        void Twitch(ref UndeadPose pose)
        {
            float beat = Mathf.Floor(Time.time * 7f + body.seed);
            float jerk = Mathf.PerlinNoise(beat * 0.37f, body.seed);
            pose.head.y += jerk > 0.62f ? 34f * body.side : jerk < 0.36f ? -26f * body.side : 0f;
            pose.head.z += jerk > 0.7f ? 22f : 0f;
            pose.armL.x -= jerk > 0.66f ? 18f : 0f;
            pose.foreR.x -= 30f;
            pose.foreL.x -= 24f;
        }

        UndeadPose Gallop(float speed01)
        {
            float phaseAngle = look.gait * Mathf.PI;
            float front = Mathf.Sin(phaseAngle);
            float frontLate = Mathf.Sin(phaseAngle - 0.6f);
            float back = Mathf.Sin(phaseAngle + 2.2f);
            float backLate = Mathf.Sin(phaseAngle + 1.6f);
            var p = new UndeadPose { ground = 1f };
            p.offset = Vector3.up * (Mathf.Max(0f, Mathf.Sin(phaseAngle + 0.9f)) * 0.16f * speed01);
            p.hips = new Vector3(58f + back * 8f, 0f, front * 3f);
            p.torso = new Vector3(8f - back * 12f, 0f, 0f);
            p.chest = new Vector3(4f - front * 8f, front * 6f, 0f);
            p.head = new Vector3(-56f + front * 7f, 0f, body.side * 8f);
            p.jaw = new Vector3(26f + front * 8f, 0f, 0f);
            p.armL = new Vector3(-84f - front * 46f, 0f, -8f);
            p.foreL = new Vector3(-16f - Mathf.Max(0f, Mathf.Cos(phaseAngle)) * 44f, 0f, 0f);
            p.armR = new Vector3(-84f - frontLate * 46f, 0f, 8f);
            p.foreR = new Vector3(-16f - Mathf.Max(0f, Mathf.Cos(phaseAngle - 0.6f)) * 44f, 0f, 0f);
            p.handL = p.handR = new Vector3(36f, 0f, 0f);
            float kneeL = Mathf.Max(0f, Mathf.Cos(phaseAngle + 2.2f)) * 60f;
            float kneeR = Mathf.Max(0f, Mathf.Cos(phaseAngle + 1.6f)) * 60f;
            p.legL = new Vector3(-76f - back * 40f - kneeL * 0.4f, 0f, -5f);
            p.shinL = new Vector3(38f + kneeL, 0f, 0f);
            p.legR = new Vector3(-76f - backLate * 40f - kneeR * 0.4f, 0f, 5f);
            p.shinR = new Vector3(38f + kneeR, 0f, 0f);
            p.footL = new Vector3(-10f + back * 24f, 0f, 0f);
            p.footR = new Vector3(-10f + backLate * 24f, 0f, 0f);
            return p;
        }

        void Crouch(ref UndeadPose pose, float t)
        {
            UndeadPose low = UndeadPose.Crouch(body.side);
            low.hips.x = 44f;
            low.head = new Vector3(-66f, 0f, Mathf.Sin(Time.time * 50f) * 4f);
            low.jaw.x = 44f * t;
            low.armL = new Vector3(-20f, 0f, -26f);
            low.armR = new Vector3(-20f, 0f, 26f);
            low.gripL = low.gripR = 0.7f;
            pose = UndeadPose.Mix(pose, low, t * 1.6f);
        }

        void Fly(ref UndeadPose pose)
        {
            pose.ground = 0f;
            pose.offset = new Vector3(0f, 0.1f, 0f);
            pose.tilt = 0f;
            pose.hips = new Vector3(66f, 0f, 0f);
            pose.torso = new Vector3(-6f, 0f, 0f);
            pose.chest = new Vector3(-12f, 0f, 0f);
            pose.head = new Vector3(-48f, 0f, 0f);
            pose.jaw = new Vector3(52f, 0f, 0f);
            pose.armL = new Vector3(-152f, 0f, -20f);
            pose.armR = new Vector3(-152f, 0f, 20f);
            pose.foreL = pose.foreR = new Vector3(-14f, 0f, 0f);
            pose.handL = pose.handR = new Vector3(28f, 0f, 0f);
            pose.gripL = pose.gripR = -0.3f;
            pose.legL = new Vector3(6f, 0f, -8f);
            pose.legR = new Vector3(-24f, 0f, 8f);
            pose.shinL = new Vector3(36f, 0f, 0f);
            pose.shinR = new Vector3(70f, 0f, 0f);
            pose.footL = pose.footR = new Vector3(34f, 0f, 0f);
        }
    }
}
