using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class EnemyBehaviourLeaper : EnemyBehaviour
    {
        const byte crouching = 1;
        const byte jumping = 2;
        const byte clinging = 3;
        const byte dazed = 4;

        static readonly Dictionary<ulong, float> clingFree = new Dictionary<ulong, float>();

        public NetworkVariable<ulong> victimId = new NetworkVariable<ulong>(DamageInfo.noClient);
        public Vector2 leapRange = new Vector2(3.2f, 9.5f);
        public float crouchTime = 0.6f;
        public float leapSpeed = 11.5f;
        public float leapArch = 1.5f;
        public float grabRange = 1.15f;
        public float clingTime = 2.6f;
        public float biteInterval = 0.65f;
        public float biteDamage = 4f;
        public float clingSlow = 25f;
        public float shakeOffDamage = 14f;
        public float dazeTime = 1.3f;
        public float playerCooldown = 6f;
        public Vector2 leapPause = new Vector2(2.4f, 4f);

        Vector3 from;
        Vector3 to;
        float leapSeconds;
        float leapTimer = 0.25f;
        float biteTimer;
        float clingHurt;
        PlayerAgent victim;
        Collider body;
        Collider ignored;
        Transform fangs;

        public override void Enlarge(float scale)
        {
            grabRange *= scale * 0.8f;
            shakeOffDamage *= scale;
        }

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<Collider>();
            fangs = look.FindPart("presas");
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            phase.OnValueChanged += OnPhase;
        }

        public override void OnNetworkDespawn()
        {
            phase.OnValueChanged -= OnPhase;
            Ignore(null);
            base.OnNetworkDespawn();
        }

        void OnPhase(byte previous, byte current)
        {
            if (current == clinging)
            {
                PlayerAgent player = Game.FindPlayer(victimId.Value);
                Ignore(player != null ? player.GetComponent<CharacterController>() : null);
            }
            else if (previous == clinging)
            {
                Ignore(null);
            }
        }

        void Ignore(Collider other)
        {
            if (ignored == other) return;
            if (ignored != null && body != null) Physics.IgnoreCollision(body, ignored, false);
            ignored = other;
            if (ignored != null && body != null) Physics.IgnoreCollision(body, ignored, true);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (leapTimer > 0f) leapTimer -= dt;
            PlayerAgent target = enemy.target;
            switch (phase.Value)
            {
                case crouching:
                    if (target == null || enemy.isStaggered)
                    {
                        Enter(0);
                        leapTimer = 1f;
                        return true;
                    }
                    enemy.Face(target.transform.position - position);
                    if (phaseClock >= crouchTime) Launch(target, position);
                    return true;
                case jumping:
                case clinging:
                    return true;
                case dazed:
                    if (phaseClock >= dazeTime) Enter(0);
                    return true;
            }
            if (target == null || leapTimer > 0f || enemy.isStaggered) return false;
            float distance = Planar(target.transform.position, position);
            if (distance < leapRange.x || distance > leapRange.y || !enemy.isGrounded || !enemy.Reaches(target)) return false;
            Enter(crouching);
            CryRpc(SfxId.BugChitter, 1f, 1.15f);
            return true;
        }

        void Launch(PlayerAgent target, Vector3 position)
        {
            from = position;
            Vector3 feet = target.transform.position;
            leapSeconds = Mathf.Clamp(Vector3.Distance(feet, from) / leapSpeed, 0.35f, 0.95f);
            to = GroundBelow(feet + Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * (leapSeconds * 0.55f), 3f)) + Vector3.up * 0.1f;
            leapTimer = Random.Range(leapPause.x, leapPause.y);
            Enter(jumping);
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            if (phase.Value == jumping)
            {
                Jump(position, dt);
                return true;
            }
            if (phase.Value != clinging) return false;
            Cling(dt);
            return true;
        }

        void Jump(Vector3 position, float dt)
        {
            float t = Mathf.Clamp01(phaseClock / leapSeconds);
            Vector3 goal = Vector3.Lerp(from, to, t) + Vector3.up * (4f * leapArch * t * (1f - t));
            Vector3 travel = goal - position;
            enemy.Face(to - from);
            CollisionFlags touched = enemy.Glide(travel / Mathf.Max(dt, 0.0001f), dt);
            PlayerAgent near = NearestPlayer(transform.position, 3f);
            if (near != null && !IsSheltered(near))
            {
                Vector3 chest = near.transform.position + Vector3.up * 1.1f;
                Vector3 offset = chest - enemy.center;
                if (Flat(offset).magnitude < grabRange && Mathf.Abs(offset.y) < 1.4f)
                {
                    Grab(near);
                    return;
                }
            }
            if (t < 1f && ((touched & CollisionFlags.Sides) == 0 || phaseClock < 0.12f)) return;
            Enter(dazed);
            phaseClock = dazeTime * 0.5f;
        }

        void Grab(PlayerAgent player)
        {
            ulong id = player.OwnerClientId;
            Vector3 direction = Flat(to - from).normalized;
            if (clingFree.TryGetValue(id, out float free) && Time.time < free)
            {
                enemy.Hurt(player, enemy.damage, direction, DamageSource.Melee);
                Drop(direction, 5f);
                return;
            }
            clingFree[id] = Time.time + clingTime + playerCooldown;
            victim = player;
            victimId.Value = id;
            clingHurt = 0f;
            biteTimer = 0.25f;
            Enter(clinging);
            CryRpc(SfxId.EnemyAttack, 1f, 1.5f);
        }

        void Cling(float dt)
        {
            if (victim == null || !victim.IsSpawned || !victim.isAlive || IsSheltered(victim) || phaseClock >= clingTime)
            {
                Drop(victim != null ? victim.transform.forward : enemy.facing, 6.5f);
                return;
            }
            Vector3 eye = victim.eyePosition;
            Vector3 ahead = Flat(victim.transform.forward).normalized;
            transform.position = eye + ahead * 0.5f + Vector3.down * (enemy.height * 0.75f);
            enemy.FaceNow(-ahead);
            biteTimer -= dt;
            if (biteTimer > 0f) return;
            biteTimer = biteInterval;
            if (!enemy.Hurt(victim, biteDamage, -ahead, DamageSource.Melee)) return;
            victim.vitals.ApplySlow(clingSlow, biteInterval + 0.15f);
            CryRpc(SfxId.EnemyAttack, 0.6f, 1.8f);
        }

        void Drop(Vector3 direction, float speed)
        {
            victim = null;
            Vector3 feet = GroundBelow(transform.position + Flat(direction).normalized * 0.6f);
            enemy.Relocate(new Vector3(transform.position.x, Mathf.Max(feet.y + 0.05f, transform.position.y - 0.6f), transform.position.z));
            Enter(dazed);
            enemy.Shove(Flat(direction).normalized * speed);
            leapTimer = Random.Range(leapPause.x, leapPause.y) + 1f;
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (phase.Value != clinging) return amount;
            clingHurt += amount;
            if (clingHurt >= shakeOffDamage && victim != null) Drop(victim.transform.forward, 9f);
            return amount;
        }

        public override EnemyAnim ServerPose(EnemyAnim next)
        {
            if (phase.Value == crouching) return EnemyAnim.Windup;
            if (phase.Value == jumping || phase.Value == clinging) return EnemyAnim.Attack;
            return phase.Value == dazed ? EnemyAnim.Idle : next;
        }

        protected override void Animate(float dt)
        {
            float blend = 1f - Mathf.Exp(-16f * dt);
            Quaternion tilt = Quaternion.identity;
            Vector3 offset = Vector3.zero;
            Vector3 scale = Vector3.one;
            float bite = Mathf.Sin(Time.time * 4f) * 5f;
            bool pinned = false;
            switch (phase.Value)
            {
                case crouching:
                    float t = Mathf.Clamp01(phaseAge / crouchTime);
                    offset = new Vector3(Mathf.Sin(phaseAge * 60f) * 0.02f, -0.16f * t, -0.18f * t);
                    tilt = Quaternion.Euler(-20f * t, 0f, 0f);
                    bite = 26f;
                    break;
                case jumping:
                    tilt = Quaternion.Euler(-34f, 0f, 0f);
                    bite = 34f;
                    break;
                case clinging:
                    pinned = Pin();
                    bite = Mathf.Abs(Mathf.Sin(Time.time * 15f)) * 34f;
                    break;
                case dazed:
                    tilt = Quaternion.Euler(0f, 0f, 178f * Mathf.Clamp01(1f - (phaseAge - dazeTime * 0.45f) / 0.35f));
                    offset = Vector3.up * (0.75f * Mathf.Clamp01(1f - (phaseAge - dazeTime * 0.45f) / 0.35f));
                    break;
            }
            if (!pinned)
            {
                look.poseTilt = Quaternion.Slerp(look.poseTilt, tilt, blend);
                look.poseOffset = Vector3.Lerp(look.poseOffset, offset, blend);
                look.poseScale = scale;
            }
            if (fangs != null) fangs.localRotation = Quaternion.Euler(bite, 0f, 0f);
        }

        bool Pin()
        {
            PlayerAgent holder = Game.FindPlayer(victimId.Value);
            if (holder == null) return false;
            bool own = holder.isLocal && holder.cameraRig != null && holder.cameraRig.isActive && !holder.cameraRig.isThirdPerson;
            Vector3 at;
            Quaternion facing;
            float size = 1f;
            float shake = Mathf.Sin(Time.time * 31f) * 0.018f;
            if (own)
            {
                Transform view = holder.cameraRig.worldCamera.transform;
                at = view.position + view.forward * 0.62f - view.up * (0.3f + shake) + view.right * shake;
                facing = Quaternion.LookRotation(-view.forward, view.up) * Quaternion.Euler(-58f, 0f, 0f);
                size = 0.62f;
            }
            else
            {
                Vector3 ahead = Flat(holder.transform.forward).normalized;
                at = holder.eyePosition + ahead * 0.34f + Vector3.down * (0.32f + shake);
                facing = Quaternion.LookRotation(-ahead) * Quaternion.Euler(-72f, 0f, 0f);
                size = 0.8f;
            }
            Quaternion inverse = Quaternion.Inverse(transform.rotation);
            look.poseOffset = inverse * (at - transform.position);
            look.poseTilt = inverse * facing;
            look.poseScale = Vector3.one * size;
            return true;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            clingFree.Clear();
        }
    }
}
