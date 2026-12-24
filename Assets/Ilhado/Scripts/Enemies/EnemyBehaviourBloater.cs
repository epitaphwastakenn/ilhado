using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(UndeadBody))]
    public class EnemyBehaviourBloater : EnemyBehaviourThrower
    {
        const byte puffing = 1;
        const byte swelling = 2;

        public float farRange = 19f;
        public float nearRange = 4.5f;
        public float puffTime = 1.05f;
        public Vector2 spitPause = new Vector2(3f, 4.8f);
        public float swellRange = 2.7f;
        public float swellTime = 1.35f;
        public float burstRadius = 3.8f;
        public float burstDamage = 42f;
        public float burstPool = 7f;
        public Transform belly;
        public GameObject burstVfx;

        UndeadBody body;
        float spitTimer;
        float gurgle;
        float size = 1f;
        bool blown;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<UndeadBody>();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            body.Dress(enemy);
            belly.gameObject.SetActive(true);
            blown = false;
            size = 1f;
        }

        public override void ServerBegin()
        {
            spitTimer = Random.Range(0.6f, 2f);
            blown = false;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (spitTimer > 0f) spitTimer -= dt;
            if (gurgle > 0f) gurgle -= dt;
            PlayerAgent target = enemy.target;
            if (phase.Value == swelling)
            {
                if (target != null) enemy.Face(target.transform.position - position);
                if (phaseClock >= swellTime) enemy.ServerKill();
                return true;
            }
            if (phase.Value == puffing)
            {
                if (target == null || enemy.isStaggered)
                {
                    Enter(0);
                    spitTimer = 1.6f;
                    return true;
                }
                enemy.Face(target.transform.position - position);
                if (phaseClock < puffTime) return true;
                Enter(0);
                spitTimer = Random.Range(spitPause.x, spitPause.y);
                if (TryAim(target, out EnemyLobPath path)) ServerLob(path);
                else spitTimer = 1f;
                return true;
            }
            if (target == null || enemy.isStaggered) return false;
            float distance = Planar(target.transform.position, position);
            if (distance > farRange || !enemy.Reaches(target)) return false;
            if (distance < swellRange && enemy.health01 < 0.55f)
            {
                Enter(swelling);
                CryRpc(SfxId.BloaterSwell, 1f, 1f);
                WarnRpc(GroundBelow(position) + Vector3.up * 0.05f, burstRadius, swellTime, lobColor);
                return true;
            }
            if (spitTimer > 0f || distance < nearRange) return false;
            enemy.Face(target.transform.position - position);
            Enter(puffing);
            CryRpc(SfxId.BloaterPuff, 1f, 1f);
            return true;
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (gurgle <= 0f && enemy.health.Value > amount)
            {
                gurgle = Random.Range(1.2f, 2.4f);
                CryRpc(SfxId.BloaterHurt, 0.9f, Random.Range(0.95f, 1.05f));
            }
            return amount;
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == puffing || phase.Value == swelling ? EnemyAnim.Idle : next;

        public override void ServerDied(DamageInfo info)
        {
            Vector3 point = GroundBelow(transform.position) + Vector3.up * 0.05f;
            bool primed = phase.Value == swelling && phaseClock >= swellTime;
            float reach = primed ? burstRadius : burstRadius * 0.75f;
            var impact = new EnemyLobImpact { radius = reach, damage = primed ? burstDamage : burstDamage * 0.45f, knockback = 7f, poolSeconds = burstPool, poolRadius = reach * 0.72f, poolDps = poolDps, source = lobSource, attackerId = enemy.attackerId };
            EnemyLob.ServerQueue(point, 0.05f, impact);
            BurstRpc(point, impact.poolRadius);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BurstRpc(Vector3 point, float pool)
        {
            blown = true;
            belly.gameObject.SetActive(false);
            belly.localScale = Vector3.zero;
            Telegraph(BossTelegraphShape.Hazard, point, pool, burstPool, lobColor);
            BossFx.Spawn(burstVfx, point + Vector3.up * 1.05f, Quaternion.identity, 1f);
            BossFx.Shake(point, 16f, 0.4f);
            Sfx.PlayAt(SfxId.BloaterBurst, point);
        }

        protected override void Animate(float dt)
        {
            if (look.isDead)
            {
                body.Fall(dt);
                if (blown) belly.localScale = Vector3.zero;
                return;
            }
            float speed01 = Mathf.Clamp01(look.planarVelocity.magnitude / Mathf.Max(0.1f, enemy.moveSpeed));
            UndeadPose pose = body.Walk(speed01, 0f);
            float goal = 1f + Mathf.Sin(Time.time * 2.2f + body.seed) * 0.025f;
            float sharpness = 11f;
            if (phase.Value == puffing)
            {
                float t = Mathf.Clamp01(phaseAge / puffTime);
                float fill = Mathf.Clamp01(t / 0.8f);
                body.Blaze(0.45f + fill);
                goal = 1f + 0.24f * fill * fill + Mathf.Sin(Time.time * 34f) * 0.012f * fill;
                pose.hips.x -= 6f * fill;
                pose.torso.x -= 12f * fill;
                pose.chest.x -= 16f * fill;
                pose.head = new Vector3(-26f * fill, 0f, body.side * 6f);
                pose.jaw.x = 12f + 30f * fill;
                pose.armL.z -= 34f * fill;
                pose.armR.z += 34f * fill;
            }
            else if (phase.Value == swelling)
            {
                float t = Mathf.Clamp01(phaseAge / swellTime);
                goal = 1f + 0.42f * t + Mathf.Sin(Time.time * 44f) * 0.03f * t;
                body.Blaze(1f);
                pose.gripL = pose.gripR = -0.4f * t;
                pose.torso.x -= 16f * t;
                pose.chest.x -= 20f * t;
                pose.head = new Vector3(-40f * t, Mathf.Sin(Time.time * 38f) * 8f * t, 0f);
                pose.jaw.x = 48f * t;
                pose.armL = new Vector3(-20f, 0f, -30f - 50f * t);
                pose.armR = new Vector3(-20f, 0f, 30f + 50f * t);
            }
            else if (phaseAge < 0.35f && look.strike01 > 0f)
            {
                pose.hips.x += 10f;
                pose.torso.x += 20f;
                pose.chest.x += 18f;
                pose.head.x = -34f;
                pose.jaw.x = 52f;
                goal = 0.88f;
                sharpness = 28f;
            }
            else
            {
                body.Swipe(ref pose, look.windup01, look.strike01);
            }
            body.Flinch(ref pose);
            body.Show(pose, sharpness, dt);
            size = Mathf.Lerp(size, goal, 1f - Mathf.Exp(-18f * dt));
            belly.localScale = new Vector3(size, 1f + (size - 1f) * 0.6f, size);
        }
    }
}
