using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourBurrower : EnemyBehaviour
    {
        const byte surfaced = 0;
        const byte sinking = 1;
        const byte tunnelling = 2;
        const byte warning = 3;
        const byte erupting = 4;
        const float backOffSpeed = 3f;
        const float backOffRange = 1.5f;
        const float backOffTime = 1.6f;
        const float prowlRange = 8f;

        public float sinkTime = 0.7f;
        public float tunnelSpeed = 6.2f;
        public float warnTime = 0.95f;
        public float eruptTime = 0.45f;
        public float eruptRadius = 1.9f;
        public float eruptDamage = 22f;
        public float eruptLift = 7f;
        public float depth = 1.5f;
        public float triggerRange = 1.3f;
        public Vector2 surfaceTime = new Vector2(4.5f, 7f);
        public float maxTunnel = 9f;
        public GameObject burstVfxPrefab;
        public Color dangerColor = new Color(1f, 0.62f, 0.2f, 1f);
        public ParticleSystem trail;
        public Transform mound;

        float surfaceTimer = 1.4f;
        float sankAt;
        bool erupted;
        Transform leftJaw;
        Transform rightJaw;
        Collider[] shells;
        float rumbleTimer;

        public bool isBuried => phase.Value == tunnelling || phase.Value == warning;
        public override bool passesPlayers => isBuried;

        public override void Enlarge(float scale)
        {
            eruptRadius *= scale * 0.9f;
            depth *= scale;
            triggerRange *= scale;
        }

        protected override void Awake()
        {
            base.Awake();
            leftJaw = look.FindPart("mandibulaE");
            rightJaw = look.FindPart("mandibulaD");
            shells = GetComponentsInChildren<Collider>(true);
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            phase.OnValueChanged += OnPhase;
            OnPhase(0, phase.Value);
        }

        public override void OnNetworkDespawn()
        {
            phase.OnValueChanged -= OnPhase;
            base.OnNetworkDespawn();
        }

        void OnPhase(byte previous, byte current)
        {
            bool solid = current == surfaced || current == sinking || current == erupting;
            for (int i = 0; i < shells.Length; i++)
            {
                if (shells[i] != null && shells[i].enabled != solid && enemy.isAlive) shells[i].enabled = solid;
            }
        }

        static bool SoftGround(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            float ground = terrain.GetHeight(position.x, position.z);
            if (ground < terrain.WaterLevelAt(position.x, position.z) - 0.1f || Mathf.Abs(position.y - ground) > 0.6f || terrain.IsCaveFootprint(position.x, position.z)) return false;
            Vector3 top = new Vector3(position.x, ground + 1.1f, position.z);
            return !Physics.CheckSphere(top, 0.35f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            PlayerAgent target = enemy.target;
            switch (phase.Value)
            {
                case sinking:
                    if (phaseClock >= sinkTime) Enter(tunnelling);
                    return true;
                case tunnelling:
                    Tunnel(target, position, dt);
                    return true;
                case warning:
                    if (phaseClock >= warnTime) Erupt(position);
                    return true;
                case erupting:
                    if (!erupted) Bite(position);
                    if (phaseClock < eruptTime) return true;
                    Enter(surfaced);
                    surfaceTimer = enemy.TrialRest(Random.Range(surfaceTime.x, surfaceTime.y), Time.time - sankAt);
                    enemy.HoldAttack(0.5f);
                    return true;
            }
            if (surfaceTimer > 0f) surfaceTimer -= dt;
            Vector3 aim = target != null ? target.transform.position : position;
            if (target != null && phaseClock < backOffTime && !enemy.isStaggered && Planar(aim, position) < backOffRange)
            {
                Vector3 away = Flat(position - aim);
                away = away.sqrMagnitude > 0.01f ? away.normalized : -enemy.facing;
                enemy.Face(-away);
                desired = away * backOffSpeed;
                return true;
            }
            if (surfaceTimer > 0f || enemy.isStaggered) return false;
            bool wants = target != null ? Planar(aim, position) > 2.2f && SoftGround(aim) : enemy.isRoamer && !enemy.isAlerted && enemy.Trail(position, out Vector3 goal) && Planar(goal, position) > prowlRange;
            if (!wants || !SoftGround(position)) return false;
            sankAt = Time.time;
            Enter(sinking);
            CryRpc(SfxId.Burrow, 0.8f, 1.35f);
            BurstRpc(position, 0.7f);
            return true;
        }

        void Tunnel(PlayerAgent target, Vector3 position, float dt)
        {
            bool lost = !enemy.Trail(position, out Vector3 goal) || phaseClock > maxTunnel && Planar(goal, position) < 30f || phaseClock > 40f;
            if (lost)
            {
                Rise(position);
                return;
            }
            Vector3 offset = Flat(goal + (target != null && enemy.knowsPrey ? PlayerVelocity(target) * 0.25f : Vector3.zero) - position);
            float distance = offset.magnitude;
            enemy.Face(offset);
            if (distance <= triggerRange && SoftGround(position))
            {
                Rise(position);
                return;
            }
            Vector3 step = offset.normalized * Mathf.Min(distance, tunnelSpeed * enemy.speedScale * dt);
            if (enemy.IsShutOut(position, step))
            {
                Rise(position);
                return;
            }
            Vector3 next = position + step;
            next.y = SurfaceAt(next);
            if (!SoftGround(next))
            {
                Vector3 around = Quaternion.Euler(0f, NetworkObjectId % 2 == 0 ? 70f : -70f, 0f) * step;
                next = position + around;
                next.y = SurfaceAt(next);
                if (!SoftGround(next))
                {
                    if (SoftGround(position)) Rise(position);
                    else transform.position = position + step * 0.5f;
                    return;
                }
            }
            transform.position = next;
        }

        void Rise(Vector3 position)
        {
            Enter(warning);
            Vector3 ground = new Vector3(position.x, SurfaceAt(position), position.z);
            WarnRpc(ground, eruptRadius, warnTime, dangerColor);
            CryRpc(SfxId.Burrow, 1f, 1.1f);
        }

        void Erupt(Vector3 position)
        {
            erupted = false;
            enemy.Relocate(new Vector3(position.x, SurfaceAt(position) + 0.05f, position.z));
            Enter(erupting);
            enemy.SetSolid(true);
            BurstRpc(position, 1f);
        }

        void Bite(Vector3 position)
        {
            erupted = true;
            var players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent victim = players[i];
                if (victim == null || !victim.isAlive || IsSheltered(victim) || Planar(victim.transform.position, position) > eruptRadius || Mathf.Abs(victim.transform.position.y - position.y) > 1.7f || !enemy.Reaches(victim)) continue;
                Vector3 push = Flat(victim.transform.position - position);
                push = push.sqrMagnitude > 0.01f ? push.normalized : enemy.facing;
                if (!enemy.Hurt(victim, eruptDamage, push, DamageSource.Melee)) continue;
                if (victim.motor != null) victim.motor.ServerKnock(push * 2.5f + Vector3.up * eruptLift);
            }
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired) => isBuried;

        public override float ServerFilterDamage(DamageInfo info, float amount) => isBuried ? 0f : amount;

        public override EnemyAnim ServerPose(EnemyAnim next)
        {
            if (isBuried) return EnemyAnim.Idle;
            if (phase.Value == sinking) return EnemyAnim.Windup;
            return phase.Value == erupting ? EnemyAnim.Attack : next;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BurstRpc(Vector3 point, float scale)
        {
            if (burstVfxPrefab != null) Vfx.Spawn(burstVfxPrefab, point, Quaternion.identity, scale);
            if (scale < 0.9f) return;
            Sfx.PlayAt(SfxId.EnemyAttack, point, 1f, 0.8f);
            Sfx.PlayAt(SfxId.ImpactDirt, point, 1f, 0.6f);
            BossFx.Shake(point, 9f, 0.3f);
        }

        protected override void ShowPhase(byte value)
        {
            bool buried = value == tunnelling || value == warning;
            look.muted = buried;
            if (mound != null && mound.gameObject.activeSelf != buried) mound.gameObject.SetActive(buried);
            if (trail == null) return;
            if (buried && !trail.isPlaying) trail.Play();
            else if (!buried && trail.isPlaying) trail.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }

        protected override void Animate(float dt)
        {
            Vector3 offset = Vector3.zero;
            Quaternion tilt = Quaternion.identity;
            float snap = 12f + Mathf.Sin(Time.time * 3f) * 8f;
            look.hidden = false;
            switch (phase.Value)
            {
                case sinking:
                    float down = Mathf.Clamp01(phaseAge / sinkTime);
                    offset = Vector3.down * (depth * down * down);
                    tilt = Quaternion.Euler(28f * Mathf.Sin(down * Mathf.PI), 0f, Mathf.Sin(phaseAge * 40f) * 4f);
                    break;
                case tunnelling:
                case warning:
                    look.hidden = true;
                    Rumble(dt);
                    break;
                case erupting:
                    float up = Mathf.Clamp01(phaseAge / eruptTime);
                    float rise = 1f - (1f - up) * (1f - up);
                    offset = Vector3.up * (Mathf.Lerp(-depth, 0f, rise) + Mathf.Sin(up * Mathf.PI) * 0.8f);
                    tilt = Quaternion.Euler(Mathf.Lerp(-72f, 0f, up * up), 0f, 0f);
                    snap = up < 0.6f ? 46f : 0f;
                    break;
                default:
                    if (enemy.state == EnemyAnim.Windup) snap = 44f;
                    else if (enemy.state == EnemyAnim.Attack) snap = -4f;
                    break;
            }
            look.poseOffset = offset;
            look.poseTilt = tilt;
            float blend = 1f - Mathf.Exp(-24f * dt);
            if (leftJaw != null) leftJaw.localRotation = Quaternion.Slerp(leftJaw.localRotation, Quaternion.Euler(0f, -snap, 0f), blend);
            if (rightJaw != null) rightJaw.localRotation = Quaternion.Slerp(rightJaw.localRotation, Quaternion.Euler(0f, snap, 0f), blend);
        }

        void Rumble(float dt)
        {
            if (mound != null)
            {
                float shake = phase.Value == warning ? 0.09f : 0.03f;
                float size = phase.Value == warning ? 1.15f + 0.35f * Mathf.Clamp01(phaseAge / warnTime) : 1f;
                mound.localScale = new Vector3(size, size * (1f + Mathf.Sin(Time.time * 37f) * shake * 2f), size);
            }
            rumbleTimer -= dt;
            if (rumbleTimer > 0f) return;
            rumbleTimer = 0.42f;
            if (LocalNear(22f)) Sfx.PlayAt(SfxId.Burrow, transform.position, 0.45f, 1.7f);
        }
    }
}
