using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourMimic : EnemyBehaviourThrower
    {
        const byte still = 0;
        const byte waking = 1;
        const byte awake = 2;
        const byte throwing = 3;

        public float wakeRange = 4.6f;
        public float creepSpeed = 3.4f;
        public float creepStop = 3.4f;
        public float seenAngle = 58f;
        public float seenRange = 75f;
        public float wakeTime = 0.75f;
        public float throwTime = 0.6f;
        public Vector2 throwRange = new Vector2(4.5f, 19f);
        public Vector2 throwPause = new Vector2(1.7f, 2.9f);
        public float restAfter = 9f;
        public GameObject wakeVfxPrefab;
        public Renderer[] wakeRenderers = new Renderer[0];

        float seenTimer;
        bool seen;
        float throwTimer = 0.9f;
        float idleTime;
        Transform leftArm;
        Transform rightArm;
        Transform head;
        Transform jaw;
        float scrape;

        public bool isStill => phase.Value == still;

        protected override void Awake()
        {
            base.Awake();
            leftArm = look.FindPart("bracoE");
            rightArm = look.FindPart("bracoD");
            head = look.FindPart("cabeca");
            jaw = look.FindPart("boca");
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (throwTimer > 0f) throwTimer -= dt;
            PlayerAgent target = enemy.target;
            switch (phase.Value)
            {
                case still:
                    Creep(dt, position, out desired);
                    return true;
                case waking:
                    if (target != null) enemy.Face(target.transform.position - position);
                    if (phaseClock >= wakeTime) Enter(awake);
                    return true;
                case throwing:
                    if (target == null || enemy.isStaggered)
                    {
                        Enter(awake);
                        return true;
                    }
                    enemy.Face(target.transform.position - position);
                    if (phaseClock < throwTime) return true;
                    Enter(awake);
                    throwTimer = Random.Range(throwPause.x, throwPause.y);
                    if (TryAim(target, out EnemyLobPath path)) ServerLob(path);
                    return true;
            }
            idleTime = target != null ? 0f : idleTime + dt;
            if (idleTime > restAfter && !enemy.isLeaving)
            {
                idleTime = 0f;
                Enter(still);
                return true;
            }
            if (target == null) return false;
            float distance = Planar(target.transform.position, position);
            if (throwTimer > 0f || distance < throwRange.x || distance > throwRange.y || enemy.isStaggered || !enemy.Reaches(target)) return false;
            Enter(throwing);
            return true;
        }

        void Creep(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            seenTimer -= dt;
            if (seenTimer <= 0f)
            {
                seenTimer = 0.1f;
                seen = Watched();
            }
            PlayerAgent near = NearestPlayer(position, wakeRange);
            if (near != null && !InSafeZone(near.transform.position) && enemy.Reaches(near))
            {
                Wake(near);
                return;
            }
            if (enemy.isDismissed)
            {
                Enter(awake);
                return;
            }
            if (seen)
            {
                enemy.Halt();
                return;
            }
            PlayerAgent quarry = enemy.quarry;
            if (quarry == null || !quarry.isAlive || InSafeZone(quarry.transform.position)) return;
            Vector3 offset = Flat(quarry.transform.position - position);
            float distance = offset.magnitude;
            enemy.Face(offset);
            if (distance < creepStop || distance > 90f) return;
            desired = offset / distance * creepSpeed;
        }

        bool Watched()
        {
            Vector3 body = enemy.center;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive) continue;
                Vector3 eye = player.eyePosition;
                Vector3 offset = body - eye;
                if (offset.sqrMagnitude > seenRange * seenRange) continue;
                if (Vector3.Angle(player.AimRay().direction, offset) > seenAngle) continue;
                if (!Physics.Linecast(eye, body + Vector3.up * 0.4f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) return true;
            }
            return false;
        }

        void Wake(PlayerAgent waker)
        {
            Enter(waking);
            idleTime = 0f;
            if (waker != null) enemy.Pursue(waker);
            WakeRpc();
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (phase.Value == still) Wake(info.fromPlayer ? Game.FindPlayer(info.attackerClientId) : null);
            return amount;
        }

        public override EnemyAnim ServerPose(EnemyAnim next)
        {
            if (phase.Value == still) return EnemyAnim.Idle;
            if (phase.Value == waking) return EnemyAnim.Windup;
            return phase.Value == throwing ? EnemyAnim.Windup : next;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void WakeRpc()
        {
            if (wakeVfxPrefab != null) Vfx.Spawn(wakeVfxPrefab, transform.position + Vector3.up * 0.4f, Quaternion.identity, 1f);
            Sfx.PlayAt(SfxId.EnemyGrowl, enemy.center, 1f, 0.75f);
            Sfx.PlayAt(SfxId.IceCrack, enemy.center, 0.8f, 0.8f);
        }

        protected override void ShowPhase(byte value)
        {
            bool alive = value != still;
            look.frozen = !alive;
            look.muted = !alive;
            for (int i = 0; i < wakeRenderers.Length; i++)
            {
                if (wakeRenderers[i] != null) wakeRenderers[i].enabled = alive;
            }
        }

        protected override void Animate(float dt)
        {
            float blend = 1f - Mathf.Exp(-13f * dt);
            Quaternion left = Quaternion.identity;
            Quaternion right = Quaternion.identity;
            Quaternion crown = Quaternion.identity;
            float open = 0f;
            Vector3 offset = Vector3.zero;
            float time = Time.time + enemy.lookSeed % 9;
            switch (phase.Value)
            {
                case still:
                    blend = 1f;
                    Scrape(dt);
                    break;
                case waking:
                    float t = Mathf.Clamp01(phaseAge / wakeTime);
                    float shake = Mathf.Sin(phaseAge * 52f) * (1f - t);
                    left = Quaternion.Euler(0f, 0f, -58f * t);
                    right = Quaternion.Euler(0f, 0f, 58f * t);
                    crown = Quaternion.Euler(-18f * t, shake * 9f, shake * 6f);
                    offset = new Vector3(shake * 0.05f, 0f, 0f);
                    open = 30f * t;
                    break;
                case throwing:
                    float throwT = Mathf.Clamp01(phaseAge / throwTime);
                    left = Quaternion.Euler(18f, 0f, -24f);
                    right = Quaternion.Euler(-135f * throwT, 0f, 26f);
                    crown = Quaternion.Euler(-8f, 0f, 0f);
                    open = 14f;
                    break;
                default:
                    float swing = Mathf.Sin(time * 6f) * Mathf.Clamp01(look.planarVelocity.magnitude * 0.6f);
                    bool strike = enemy.state == EnemyAnim.Windup || enemy.state == EnemyAnim.Attack;
                    left = Quaternion.Euler(strike ? -70f : swing * 24f, 0f, strike ? 12f : -20f);
                    right = Quaternion.Euler(phaseAge < 0.25f ? 40f : strike ? -70f : -swing * 24f, 0f, strike ? -12f : 20f);
                    crown = Quaternion.Euler(Mathf.Sin(time * 2.2f) * 4f, Mathf.Sin(time * 1.3f) * 9f, swing * 5f);
                    open = strike ? 26f : 8f + Mathf.Sin(time * 3f) * 4f;
                    break;
            }
            look.poseOffset = offset;
            if (leftArm != null) leftArm.localRotation = Quaternion.Slerp(leftArm.localRotation, left, blend);
            if (rightArm != null) rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation, right, blend);
            if (head != null) head.localRotation = Quaternion.Slerp(head.localRotation, crown, blend);
            if (jaw != null) jaw.localRotation = Quaternion.Slerp(jaw.localRotation, Quaternion.Euler(open, 0f, 0f), blend);
        }

        void Scrape(float dt)
        {
            if (look.planarVelocity.sqrMagnitude < 1f) return;
            scrape -= dt;
            if (scrape > 0f) return;
            scrape = 0.55f;
            Sfx.PlayAt(SfxId.StepGravel, transform.position, 0.5f, 0.6f);
        }
    }
}
