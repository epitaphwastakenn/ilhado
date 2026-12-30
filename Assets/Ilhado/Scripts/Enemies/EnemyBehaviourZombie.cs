using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(UndeadBody))]
    public class EnemyBehaviourZombie : EnemyBehaviour
    {
        const byte lying = 1;
        const byte rising = 2;
        const byte mutating = 3;
        const byte mutated = 4;

        public float lieChance = 0.42f;
        public float wakeRange = 7f;
        public float riseTime = 1.7f;
        public float mutateChance = 0.36f;
        public float mutateBelow = 0.5f;
        public float mutateTime = 1.25f;
        public float mutantSpeed = 1.75f;
        public float mutantDamage = 1.6f;
        public string mutantName = "Zumbi Mutante";
        public GameObject mutateVfx;
        public Collider lieBox;

        UndeadBody body;
        CharacterController controller;
        float baseSpeed;
        float baseDamage;
        float baseHeight;
        string baseName;
        float anger;
        float hurtCry;
        bool woken;
        bool fated;
        float growth;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<UndeadBody>();
            controller = GetComponent<CharacterController>();
            baseSpeed = enemy.moveSpeed;
            baseDamage = enemy.damage;
            baseHeight = controller.height;
            baseName = enemy.displayName;
        }

        public override bool isBusy => phase.Value != 0 && phase.Value != mutated;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            phase.OnValueChanged += OnPhase;
            body.Dress(enemy);
            growth = phase.Value == mutated ? 1f : 0f;
            Adapt(phase.Value);
        }

        public override void OnNetworkDespawn()
        {
            phase.OnValueChanged -= OnPhase;
            base.OnNetworkDespawn();
        }

        public override void ServerBegin()
        {
            fated = Random.value < mutateChance;
            woken = false;
            if (Random.value < lieChance && NearestPlayer(transform.position, 16f) == null) Enter(lying);
        }

        public void ServerUnearth()
        {
            if (!enemy.IsServer || !enemy.isAlive) return;
            woken = false;
            Enter(lying);
        }

        void OnPhase(byte previous, byte current)
        {
            Adapt(current);
            if (current != mutating || !LocalNear(70f)) return;
            BossFx.Spawn(mutateVfx, enemy.center + Vector3.up * 0.35f, Quaternion.identity, 1f);
            BossFx.Shake(transform.position, 12f, 0.18f);
        }

        void Adapt(byte value)
        {
            bool mutant = value == mutated || value == mutating;
            enemy.moveSpeed = mutant ? baseSpeed * mutantSpeed : baseSpeed;
            enemy.damage = mutant ? baseDamage * mutantDamage : baseDamage;
            enemy.displayName = mutant ? mutantName : baseName;
            bool flat = value == lying;
            if (lieBox != null) lieBox.enabled = flat;
            if (enemy.headHit != null) enemy.headHit.enabled = !flat;
            controller.height = flat ? controller.radius * 2f + 0.02f : baseHeight;
            controller.center = Vector3.up * (controller.height * 0.5f);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (hurtCry > 0f) hurtCry -= dt;
            switch (phase.Value)
            {
                case lying:
                    if (!Disturbed(position)) return true;
                    Enter(rising);
                    CryRpc(SfxId.ZombieRise, 0.9f, Random.Range(0.95f, 1.05f));
                    return true;
                case rising:
                    if (phaseClock >= riseTime) Enter(0);
                    return true;
                case mutating:
                    if (enemy.target != null) enemy.Face(enemy.target.transform.position - position);
                    if (phaseClock >= mutateTime) Enter(mutated);
                    return true;
            }
            return false;
        }

        bool Disturbed(Vector3 position)
        {
            if (woken) return true;
            PlayerAgent near = NearestSeen(position, enemy.target != null ? wakeRange * 2.4f : wakeRange, 2.6f);
            if (near == null) return false;
            enemy.ServerAlert(near);
            return true;
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            woken = true;
            if (phase.Value == mutating) return amount * 0.25f;
            float left = enemy.health.Value - amount;
            if (left <= 0f) return amount;
            if (hurtCry <= 0f)
            {
                hurtCry = Random.Range(1.1f, 2.2f);
                CryRpc(SfxId.ZombieHurt, 0.75f, Random.Range(0.9f, 1.08f));
            }
            if (!fated || phase.Value != 0 || left > enemy.healthMax.Value * mutateBelow) return amount;
            fated = false;
            Enter(mutating);
            CryRpc(SfxId.ZombieMutate, 1f, Random.Range(0.96f, 1.04f));
            enemy.health.Value = Mathf.Min(enemy.healthMax.Value, enemy.healthMax.Value * 0.95f + amount);
            return amount;
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == lying || phase.Value == rising || phase.Value == mutating ? EnemyAnim.Idle : next;

        protected override void Animate(float dt)
        {
            byte now = phase.Value;
            growth = Mathf.MoveTowards(growth, now == mutated || now == mutating ? 1f : 0f, dt / mutateTime);
            body.Grow(growth);
            if (look.isDead)
            {
                body.Fall(dt);
                return;
            }
            bool faceUp = (enemy.lookSeed / 3 & 1) == 0;
            float speed = look.planarVelocity.magnitude;
            float speed01 = Mathf.Clamp01(speed / Mathf.Max(0.1f, enemy.moveSpeed));
            anger = Mathf.MoveTowards(anger, speed01 > 0.62f || look.windup01 > 0f || look.strike01 > 0.2f ? 1f : 0f, dt * (speed01 > 0.62f ? 3f : 0.5f));
            UndeadPose pose = body.Walk(speed01, now == mutated ? Mathf.Max(0.6f, anger) : anger);
            if (now == lying)
            {
                pose = UndeadPose.Lying(faceUp, body.side, body.hipHeight);
                pose.chest.x += Mathf.Max(0f, Mathf.Sin(Time.time * 0.7f + body.seed) - 0.92f) * 60f;
                pose.gripR = 0.35f + Mathf.Max(0f, Mathf.Sin(Time.time * 0.9f + body.seed * 3f) - 0.9f) * 5f;
                body.Doze();
                if (phaseAge < 0.1f) body.Snap(pose);
                else body.Show(pose, 10f, dt);
                return;
            }
            if (now == rising)
            {
                body.Blaze(Mathf.Clamp01(1.2f - phaseAge / riseTime));
                body.Snap(body.Rise(pose, faceUp, phaseAge / riseTime));
                return;
            }
            if (now == mutating)
            {
                Convulse(ref pose);
                body.Blaze(1f);
                body.Show(pose, 16f, dt);
                return;
            }
            if (now == mutated) Hunch(ref pose);
            body.Swipe(ref pose, look.windup01, look.strike01);
            body.Flinch(ref pose);
            body.Show(pose, look.strike01 > 0f ? 30f : 13f, dt);
        }

        void Convulse(ref UndeadPose pose)
        {
            float t = Mathf.Clamp01(phaseAge / mutateTime);
            float curl = Mathf.Clamp01(t / 0.4f);
            float burst = Mathf.Clamp01((t - 0.42f) / 0.2f);
            float shake = Mathf.Sin(Time.time * 47f) * 5f * (1f - Mathf.Clamp01((t - 0.8f) / 0.2f));
            pose.hips.x = Mathf.Lerp(24f * curl, -8f, burst);
            pose.torso = new Vector3(Mathf.Lerp(34f * curl, -20f, burst), shake, shake);
            pose.chest = new Vector3(Mathf.Lerp(38f * curl, -30f, burst), -shake, shake);
            pose.head = new Vector3(Mathf.Lerp(30f * curl, -46f, burst), shake * 2f, -shake * 2f);
            pose.jaw = new Vector3(Mathf.Lerp(6f, 46f, burst), 0f, 0f);
            pose.armL = Vector3.Lerp(new Vector3(-70f * curl, 40f * curl, 10f), new Vector3(16f, 0f, -72f), burst);
            pose.armR = Vector3.Lerp(new Vector3(-70f * curl, -40f * curl, -10f), new Vector3(16f, 0f, 72f), burst);
            pose.foreL = pose.foreR = new Vector3(Mathf.Lerp(-110f * curl, -36f, burst), 0f, 0f);
            pose.gripL = pose.gripR = Mathf.Lerp(1f, -0.4f, burst);
            pose.legL = new Vector3(-34f - pose.hips.x, 0f, -9f);
            pose.legR = new Vector3(-34f - pose.hips.x, 0f, 9f);
            pose.shinL = pose.shinR = new Vector3(56f, 0f, 0f);
            pose.footL = pose.footR = new Vector3(-22f, 0f, 0f);
        }

        void Hunch(ref UndeadPose pose)
        {
            pose.hips.x += 10f;
            pose.torso.x += 12f;
            pose.chest.x += 10f;
            pose.head.x -= 30f;
            pose.legL.x -= 10f;
            pose.legR.x -= 10f;
            pose.armL.z -= 16f;
            pose.armR.z += 16f;
            pose.jaw.x += 12f;
        }
    }
}
