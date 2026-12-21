using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourCaller : EnemyBehaviour
    {
        const byte blowing = 1;
        const byte winded = 2;

        public string[] packIds = new string[0];
        public int packMin = 2;
        public int packMax = 3;
        public int maxCalls = 2;
        public float callRange = 30f;
        public float blowTime = 2.1f;
        public float windedTime = 1.2f;
        public float interruptDamage = 7f;
        public float alertRadius = 40f;
        public Vector2 callPause = new Vector2(14f, 20f);
        public float keepRange = 14f;
        public float packDistance = 20f;
        public GameObject callVfxPrefab;
        public Vector3 hornTip = new Vector3(0f, 1.3f, 0.7f);

        Transform horn;
        Transform head;
        int calls;
        float callTimer = 1.2f;
        float side = 1f;
        float sideTimer;
        float ringTimer;

        public int callCount => calls;

        protected override void Awake()
        {
            base.Awake();
            horn = look.FindPart("trompa");
            head = look.FindPart("cabeca");
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            if (callTimer > 0f) callTimer -= dt;
            phaseClock += dt;
            PlayerAgent target = enemy.target;
            if (phase.Value == blowing)
            {
                if (target != null) enemy.Face(target.transform.position - position);
                if (phaseClock < blowTime) return true;
                Enter(0);
                callTimer = Random.Range(callPause.x, callPause.y);
                if (target != null) Summon(target, position);
                return true;
            }
            if (phase.Value == winded)
            {
                if (phaseClock >= windedTime) Enter(0);
                return true;
            }
            if (target == null) return false;
            Vector3 offset = Flat(target.transform.position - position);
            float distance = offset.magnitude;
            Vector3 toward = distance > 0.01f ? offset / distance : enemy.facing;
            bool sees = enemy.Reaches(target);
            if (sees && calls < maxCalls && callTimer <= 0f && distance < callRange && distance > 3.5f && !enemy.isStaggered)
            {
                Enter(blowing);
                CryRpc(SfxId.WarHorn, 1f, 1f);
                return true;
            }
            if (distance < 3.2f || (calls >= maxCalls && callTimer < callPause.x - 6f)) return false;
            sideTimer -= dt;
            if (sideTimer <= 0f)
            {
                sideTimer = Random.Range(1.4f, 3f);
                side = Random.value < 0.5f ? -1f : 1f;
            }
            enemy.Face(toward);
            if (!sees && distance > keepRange) return false;
            Vector3 keep = distance < keepRange ? -toward : distance > keepRange * 1.5f ? toward : Vector3.zero;
            Vector3 across = new Vector3(toward.z, 0f, -toward.x) * side;
            desired = (keep + across * 0.5f).normalized * enemy.moveSpeed * (distance < keepRange ? 1f : 0.55f);
            if (distance < keepRange * 0.8f) enemy.Face(desired);
            return true;
        }

        void Summon(PlayerAgent target, Vector3 position)
        {
            calls++;
            EnemyManager manager = Game.enemies;
            if (manager == null) return;
            var known = manager.active;
            for (int i = 0; i < known.Count; i++)
            {
                Enemy other = known[i];
                if (other == null || other == enemy || !other.isAlive || Planar(other.transform.position, position) > alertRadius) continue;
                if (enemy.isRoamer && other.isRoamer) other.ServerHunt(target);
                else other.ServerAlert(target);
            }
            if (packIds.Length == 0) return;
            string packId = packIds[Random.Range(0, packIds.Length)];
            manager.ServerSpawnPack(packId, target, position, packDistance, Random.Range(packMin, packMax + 1));
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (phase.Value != blowing || amount < interruptDamage) return amount;
            Enter(winded);
            callTimer = callPause.x * 0.6f;
            CryRpc(SfxId.DryFire, 1f, 0.6f);
            return amount;
        }

        public override EnemyAnim ServerPose(EnemyAnim next)
        {
            if (phase.Value == blowing) return EnemyAnim.Windup;
            return phase.Value == winded ? EnemyAnim.Idle : next;
        }

        protected override void ShowPhase(byte value)
        {
            ringTimer = 0.25f;
        }

        protected override void Animate(float dt)
        {
            float blend = 1f - Mathf.Exp(-11f * dt);
            Quaternion hornGoal = Quaternion.identity;
            Quaternion headGoal = Quaternion.Euler(Mathf.Sin(Time.time * 1.7f) * 4f, Mathf.Sin(Time.time * 0.9f + enemy.lookSeed % 6) * 16f, 0f);
            Quaternion tilt = Quaternion.identity;
            Vector3 swell = Vector3.one;
            if (phase.Value == blowing)
            {
                float beat = Mathf.Sin(phaseAge * 30f);
                hornGoal = Quaternion.Euler(-96f + beat * 1.5f, 0f, 0f);
                headGoal = Quaternion.Euler(-16f, 0f, 0f);
                tilt = Quaternion.Euler(-9f, 0f, 0f);
                swell = Vector3.one * (1f + 0.05f * Mathf.Sin(phaseAge * 9f));
                ringTimer -= dt;
                if (ringTimer <= 0f)
                {
                    ringTimer = 0.42f;
                    if (callVfxPrefab != null) Vfx.Spawn(callVfxPrefab, transform.TransformPoint(hornTip), transform.rotation * Quaternion.Euler(-28f, 0f, 0f), 1f);
                }
            }
            else if (phase.Value == winded)
            {
                headGoal = Quaternion.Euler(24f, Mathf.Sin(phaseAge * 13f) * 18f, 0f);
                tilt = Quaternion.Euler(10f, 0f, Mathf.Sin(phaseAge * 11f) * 6f);
            }
            if (horn != null) horn.localRotation = Quaternion.Slerp(horn.localRotation, hornGoal, blend);
            if (head != null) head.localRotation = Quaternion.Slerp(head.localRotation, headGoal, blend);
            look.poseTilt = Quaternion.Slerp(look.poseTilt, tilt, blend);
            look.poseScale = swell;
        }
    }
}
