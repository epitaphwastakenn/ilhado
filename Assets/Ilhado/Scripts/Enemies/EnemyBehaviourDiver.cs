using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourDiver : EnemyBehaviour
    {
        const byte circling = 0;
        const byte screeching = 1;
        const byte diving = 2;
        const byte climbing = 3;
        const byte dazed = 4;

        public float altitude = 6.2f;
        public float orbit = 7.5f;
        public float diveSpeed = 15.5f;
        public float climbSpeed = 7f;
        public float screechTime = 0.75f;
        public float dazeTime = 1.6f;
        public float hitRange = 1.6f;
        public Vector2 divePause = new Vector2(2.6f, 5f);

        Vector3 velocity;
        Vector3 diveDirection;
        float diveTimer;
        float divedAt;
        float orbitSign = 1f;
        float roofTimer;
        float roof;
        bool struck;
        Vector3 blockedNormal;
        float blockedTimer;
        Transform leftWing;
        Transform rightWing;
        Transform leftTip;
        Transform rightTip;
        float flap;
        float spread;

        public override bool isBusy => true;

        public override void Enlarge(float scale)
        {
            altitude += 1.5f;
            hitRange *= scale * 0.8f;
        }

        protected override void Awake()
        {
            base.Awake();
            leftWing = look.FindPart("asaE");
            rightWing = look.FindPart("asaD");
            leftTip = look.FindPart("pontaE");
            rightTip = look.FindPart("pontaD");
        }

        public override void ServerBegin()
        {
            orbitSign = Random.value < 0.5f ? -1f : 1f;
            diveTimer = Random.Range(1.2f, 3f);
            Vector3 spot = transform.position;
            enemy.Relocate(new Vector3(spot.x, SurfaceAt(spot) + altitude, spot.z));
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            return true;
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            PlayerAgent target = enemy.target;
            Vector3 wanted;
            float agility = 5f;
            switch (phase.Value)
            {
                case screeching:
                    wanted = Vector3.up * 0.6f;
                    if (target == null)
                    {
                        Enter(circling);
                        break;
                    }
                    enemy.Face(target.transform.position - position);
                    if (phaseClock >= screechTime) BeginDive(target, position);
                    break;
                case diving:
                    wanted = diveDirection * diveSpeed;
                    agility = 24f;
                    enemy.Face(diveDirection);
                    TryStrike(position);
                    if (phaseClock > 1.6f || position.y < SurfaceAt(position) + 0.45f) Enter(climbing);
                    break;
                case climbing:
                    wanted = Flat(diveDirection) * (climbSpeed * 0.9f) + Vector3.up * climbSpeed;
                    if (position.y > SurfaceAt(position) + altitude * 0.85f || phaseClock > 2.2f)
                    {
                        diveTimer += enemy.TrialRest(0f, Time.time - divedAt);
                        Enter(circling);
                    }
                    break;
                case dazed:
                    wanted = Vector3.down * 6f;
                    if (phaseClock >= dazeTime) Enter(climbing);
                    break;
                default:
                    wanted = target != null ? Circle(enemy.believedPosition, position, dt) : Roam(position);
                    if (target != null) TryScreech(target, position, dt);
                    break;
            }
            velocity = Vector3.Lerp(velocity, wanted * enemy.speedScale, 1f - Mathf.Exp(-agility * dt));
            if (blockedTimer > 0f)
            {
                blockedTimer -= dt;
                velocity += blockedNormal * (12f * dt);
            }
            if (phase.Value != screeching && phase.Value != diving && Flat(velocity).sqrMagnitude > 0.4f) enemy.Face(velocity);
            CollisionFlags touched = enemy.Glide(velocity, dt);
            if (touched == CollisionFlags.None) return true;
            if (phase.Value == diving) CrashOrClimb(touched);
            else if ((touched & CollisionFlags.Sides) != 0) orbitSign = -orbitSign;
            return true;
        }

        public override bool passesPlayers => phase.Value == diving;

        void CrashOrClimb(CollisionFlags touched)
        {
            bool wall = (touched & CollisionFlags.Sides) != 0 && !struck;
            velocity = wall ? -Flat(diveDirection) * 3f : velocity * 0.3f;
            Enter(wall ? dazed : climbing);
            if (wall) CryRpc(SfxId.MeleeHit, 0.6f, 1.2f);
        }

        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (!IsServer || hit.normal.y > 0.7f) return;
            blockedNormal = hit.normal;
            blockedTimer = 0.4f;
        }

        Vector3 Circle(Vector3 center, Vector3 position, float dt)
        {
            Vector3 offset = Flat(position - center);
            float distance = offset.magnitude;
            Vector3 outward = distance > 0.1f ? offset / distance : enemy.facing;
            Vector3 around = new Vector3(-outward.z, 0f, outward.x) * orbitSign;
            float pull = Mathf.Clamp((distance - orbit) * 0.35f, -1f, 1f);
            Vector3 flat = distance > orbit * 2.2f ? -outward : (around - outward * pull).normalized;
            return flat * enemy.moveSpeed + Vector3.up * Lift(position, Mathf.Max(SurfaceAt(position), center.y), dt);
        }

        Vector3 Roam(Vector3 position)
        {
            if (enemy.isLeaving)
            {
                PlayerAgent near = NearestPlayer(position, 80f);
                Vector3 away = near != null && enemy.isDismissed ? Flat(position - near.transform.position) : Flat(enemy.home - position);
                return away.normalized * enemy.moveSpeed + Vector3.up * (enemy.isDismissed ? 2f : Lift(position, SurfaceAt(position), 0f));
            }
            if (enemy.Trail(position, out Vector3 goal)) return Flat(goal - position).normalized * (enemy.moveSpeed * 0.9f) + Vector3.up * Lift(position, SurfaceAt(position), 0f);
            Vector3 offset = Flat(position - enemy.home);
            Vector3 outward = offset.magnitude > 0.1f ? offset.normalized : enemy.facing;
            Vector3 around = new Vector3(-outward.z, 0f, outward.x) * orbitSign;
            float pull = Mathf.Clamp((offset.magnitude - enemy.patrolRadius) * 0.3f, -1f, 1f);
            return (around - outward * pull).normalized * (enemy.moveSpeed * 0.55f) + Vector3.up * Lift(position, SurfaceAt(position), 0f);
        }

        float Lift(Vector3 position, float floor, float dt)
        {
            roofTimer -= dt > 0f ? dt : Time.deltaTime;
            if (roofTimer <= 0f)
            {
                roofTimer = 0.2f;
                roof = 0f;
                Vector3 ahead = position + velocity * 0.5f + Vector3.up * 6f;
                if (Physics.Raycast(ahead, Vector3.down, out RaycastHit hit, 12f, Layers.groundMask, QueryTriggerInteraction.Ignore)) roof = Mathf.Max(0f, hit.point.y - floor);
            }
            float goal = floor + Mathf.Max(altitude, Mathf.Min(roof, 9f) + 1.8f) + Mathf.Sin(Time.time * 1.7f + NetworkObjectId) * 0.6f;
            return Mathf.Clamp((goal - position.y) * 2f, -climbSpeed, climbSpeed);
        }

        void TryScreech(PlayerAgent target, Vector3 position, float dt)
        {
            float distance = Planar(target.transform.position, position);
            if (distance > orbit * 1.8f) return;
            diveTimer -= dt;
            if (diveTimer > 0f || enemy.isStaggered || IsSheltered(target) || !enemy.Reaches(target)) return;
            Enter(screeching);
            CryRpc(SfxId.BatScreech, 1f, Random.Range(0.95f, 1.08f));
        }

        void BeginDive(PlayerAgent target, Vector3 position)
        {
            diveTimer = enemy.TrialRest(Random.Range(divePause.x, divePause.y), screechTime);
            divedAt = Time.time;
            if (!enemy.Reaches(target))
            {
                Enter(circling);
                return;
            }
            Vector3 aim = target.transform.position + Vector3.up * 0.6f + Vector3.ClampMagnitude(PlayerVelocity(target) * 0.3f, 2.2f);
            diveDirection = (aim - position).normalized;
            struck = false;
            Enter(diving);
        }

        void TryStrike(Vector3 position)
        {
            if (struck) return;
            PlayerAgent victim = NearestPlayer(position, 4f);
            if (victim == null || IsSheltered(victim)) return;
            Vector3 chest = victim.transform.position + Vector3.up * 1f;
            if ((chest - enemy.center).sqrMagnitude > hitRange * hitRange || !enemy.Reaches(victim)) return;
            struck = true;
            Vector3 push = Flat(diveDirection).normalized;
            if (!enemy.Hurt(victim, enemy.damage, push, DamageSource.Melee)) return;
            if (victim.motor != null) victim.motor.ServerKnock(push * enemy.hitKnockback + Vector3.up * 1.2f);
            CryRpc(SfxId.EnemyAttack, 0.9f, 1.5f);
            Enter(climbing);
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (phase.Value == screeching && amount >= 6f) Enter(dazed);
            return amount;
        }

        public override EnemyAnim ServerPose(EnemyAnim next)
        {
            if (phase.Value == screeching) return EnemyAnim.Windup;
            return phase.Value == diving ? EnemyAnim.Attack : EnemyAnim.Move;
        }

        protected override void Animate(float dt)
        {
            float rate = 13f;
            float swing = 46f;
            float goal = 0f;
            Vector3 tilt = Vector3.zero;
            switch (phase.Value)
            {
                case screeching:
                    rate = 24f;
                    swing = 26f;
                    goal = -18f;
                    tilt = new Vector3(-32f, 0f, 0f);
                    break;
                case diving:
                    rate = 4f;
                    swing = 4f;
                    goal = 52f;
                    tilt = new Vector3(38f, 0f, 0f);
                    break;
                case climbing:
                    rate = 19f;
                    swing = 58f;
                    tilt = new Vector3(-20f, 0f, 0f);
                    break;
                case dazed:
                    rate = 30f;
                    swing = 14f;
                    goal = 30f;
                    tilt = new Vector3(0f, 0f, Mathf.Sin(phaseAge * 18f) * 26f);
                    break;
            }
            flap += rate * dt;
            spread = Mathf.Lerp(spread, goal, 1f - Mathf.Exp(-12f * dt));
            look.poseTilt = Quaternion.Slerp(look.poseTilt, Quaternion.Euler(tilt), 1f - Mathf.Exp(-9f * dt));
            float beat = Mathf.Sin(flap) * swing;
            float follow = Mathf.Sin(flap - 0.9f) * swing * 0.75f;
            Turn(leftWing, -beat, spread);
            Turn(rightWing, beat, -spread);
            Turn(leftTip, -follow, spread * 0.8f);
            Turn(rightTip, follow, -spread * 0.8f);
            look.poseOffset = Vector3.up * (-Mathf.Sin(flap - 0.5f) * 0.05f);
        }

        static void Turn(Transform bone, float roll, float sweep)
        {
            if (bone != null) bone.localRotation = Quaternion.Euler(0f, sweep, roll);
        }
    }
}
