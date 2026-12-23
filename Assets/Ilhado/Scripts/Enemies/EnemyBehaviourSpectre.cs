using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class EnemyBehaviourSpectre : EnemyBehaviour
    {
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static MaterialPropertyBlock block;

        public float solidRange = 6f;
        public float fadeRange = 11f;
        public float eyeRange = 19f;
        public float beamRange = 26f;
        public float beamAngle = 21f;
        public float beamSlow = 45f;
        public float beamDamageScale = 1.35f;
        public float moanInterval = 7f;
        public Renderer[] veil = new Renderer[0];
        public Renderer[] eyes = new Renderer[0];
        public float veilAlpha = 0.86f;

        float beamTimer;
        bool lit;
        bool wasLit;
        float veilFloor;
        float shownVeil = -1f;
        float shownEyes = -1f;
        float litTimer;
        float moanTimer;
        float hurtTimer;
        float lastHealth;
        Transform leftArm;
        Transform rightArm;
        Transform tail;
        Transform jaw;

        public override bool isBusy => false;
        public bool isLit => lit;
        public float veilVisible => shownVeil;

        public override void Enlarge(float scale)
        {
            solidRange *= 1.3f;
            fadeRange *= 1.3f;
            veilFloor = 0.6f;
        }

        protected override void Awake()
        {
            base.Awake();
            leftArm = look.FindPart("bracoE");
            rightArm = look.FindPart("bracoD");
            tail = look.FindPart("cauda");
            jaw = look.FindPart("boca");
            moanTimer = Random.Range(1f, moanInterval);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            byte hunting = enemy.target != null ? (byte)1 : (byte)0;
            if (phase.Value != hunting) Enter(hunting);
            beamTimer -= dt;
            if (beamTimer > 0f) return false;
            beamTimer = 0.15f;
            lit = Illuminated();
            if (lit)
            {
                enemy.ApplyFrost(beamSlow, 0.35f);
                if (!wasLit) CryRpc(SfxId.GhostWail, 0.8f, 1.45f);
            }
            wasLit = lit;
            return false;
        }

        public override float ServerFilterDamage(DamageInfo info, float amount) => lit ? amount * beamDamageScale : amount;

        bool Illuminated()
        {
            Vector3 body = enemy.center;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || !player.flashlight.Value) continue;
                Ray ray = player.AimRay();
                Vector3 offset = body - ray.origin;
                if (offset.sqrMagnitude > beamRange * beamRange || Vector3.Angle(ray.direction, offset) > beamAngle) continue;
                if (!Physics.Linecast(ray.origin, body, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) return true;
            }
            return false;
        }

        protected override void Animate(float dt)
        {
            litTimer -= dt;
            if (litTimer <= 0f && !IsServer)
            {
                litTimer = 0.15f;
                lit = Illuminated();
            }
            PlayerAgent local = Game.localPlayer;
            float distance = local != null ? Vector3.Distance(local.transform.position, transform.position) : 100f;
            float seen = 1f - Mathf.InverseLerp(solidRange, fadeRange, distance);
            seen = lit ? 1f : Mathf.Max(seen, veilFloor);
            float stare = Mathf.Max(seen, 1f - Mathf.InverseLerp(fadeRange, eyeRange, distance));
            if (enemy.state == EnemyAnim.Windup) seen = Mathf.Max(seen, 0.8f);
            float health = enemy.health.Value;
            if (health < lastHealth) hurtTimer = 0.45f;
            lastHealth = health;
            if (hurtTimer > 0f)
            {
                hurtTimer -= dt;
                seen = 1f;
            }
            float blend = 1f - Mathf.Exp(-(lit ? 14f : 5f) * dt);
            float blink = Mathf.Repeat(Time.time * 0.31f + enemy.lookSeed % 17 * 0.13f, 1f) < 0.04f ? 0f : 1f;
            Paint(veil, ref shownVeil, seen * veilAlpha, blend);
            Paint(eyes, ref shownEyes, stare * blink, blend);
            look.muted = true;
            Drift(dt);
            moanTimer -= dt;
            if (moanTimer > 0f) return;
            moanTimer = moanInterval * Random.Range(0.7f, 1.4f);
            if (phase.Value == 1 || distance < 24f) Sfx.PlayAt(SfxId.GhostWail, enemy.center, 0.6f, Random.Range(0.85f, 1.05f));
        }

        void Drift(float dt)
        {
            float time = Time.time + enemy.lookSeed % 11;
            Vector3 wind = transform.InverseTransformDirection(look.planarVelocity);
            float pull = Mathf.Clamp(wind.z * 9f, -10f, 40f);
            bool reaching = enemy.state == EnemyAnim.Windup || enemy.state == EnemyAnim.Attack || phase.Value == 1;
            float blend = 1f - Mathf.Exp(-7f * dt);
            float shake = lit ? Mathf.Sin(time * 46f) * 3f : 0f;
            if (tail != null) tail.localRotation = Quaternion.Slerp(tail.localRotation, Quaternion.Euler(pull + Mathf.Sin(time * 2.3f) * 5f, 0f, Mathf.Sin(time * 1.7f) * 7f), blend);
            float reach = reaching ? -62f : -8f;
            if (enemy.state == EnemyAnim.Windup) reach = -128f;
            if (leftArm != null) leftArm.localRotation = Quaternion.Slerp(leftArm.localRotation, Quaternion.Euler(reach + Mathf.Sin(time * 2.1f) * 8f, 6f, -8f + shake), blend);
            if (rightArm != null) rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation, Quaternion.Euler(reach + Mathf.Sin(time * 1.9f + 1f) * 8f, -6f, 8f + shake), blend);
            if (jaw != null) jaw.localScale = Vector3.Lerp(jaw.localScale, new Vector3(1f, lit || enemy.state == EnemyAnim.Windup ? 1.9f : 1f, 1f), blend);
        }

        static void Paint(Renderer[] targets, ref float shown, float goal, float blend)
        {
            float next = shown < 0f ? goal : Mathf.Lerp(shown, goal, blend);
            if (Mathf.Abs(next - shown) < 0.002f && shown >= 0f) return;
            shown = next;
            if (block == null) block = new MaterialPropertyBlock();
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] == null) continue;
                bool visible = next > 0.01f;
                if (targets[i].enabled != visible) targets[i].enabled = visible;
                block.Clear();
                block.SetColor(baseColorId, new Color(1f, 1f, 1f, next));
                targets[i].SetPropertyBlock(block);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            block = null;
        }
    }
}
