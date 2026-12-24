using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [RequireComponent(typeof(AlienBody))]
    public abstract class EnemyBehaviourAlien : EnemyBehaviour
    {
        const float cryRest = 0.9f;
        const float levelGap = 1.2f;
        const float routeStep = 1.2f;

        static readonly Vector3[] corners = new Vector3[64];

        public string swipeClip = "garra";
        public float swipeContact = 0.6f;
        public string[] deathClips = { "morte" };
        public SfxId stepSound = SfxId.StepPaw;
        public float stepVolume = 0.32f;
        public float stepPitch = 1f;
        public SfxId hurtSound = SfxId.ZombieHurt;
        public float hurtPitch = 1f;
        public SfxId fallSound = SfxId.ImpactFlesh;
        public float fallPitch = 0.8f;

        protected AlienBody body;
        float hurtRest;
        bool swiping;
        bool dying;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<AlienBody>();
            body.marked = Marked;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            body.Dress(enemy.lookSeed);
            look.frozen = true;
            swiping = false;
            dying = false;
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (enemy.health.Value > amount && Time.time >= hurtRest)
            {
                hurtRest = Time.time + cryRest * Random.Range(0.8f, 1.6f);
                CryRpc(hurtSound, 0.75f, hurtPitch * Random.Range(0.94f, 1.08f));
            }
            return amount;
        }

        public static bool Sealed(Vector3 point)
        {
            if (!Deadzone.exists) return false;
            IReadOnlyList<Deadzone.Shelter> places = Deadzone.shelters;
            for (int i = 0; i < places.Count; i++)
            {
                DeadzoneSet set = places[i].set;
                if (set == null || set.cleans.Length + set.secrets.Length == 0) continue;
                Vector3 local = places[i].Local(point + Vector3.up * 0.5f);
                if (set.CleanAt(local) || set.SecretAt(local)) return true;
            }
            return false;
        }

        protected NavRoute Walks(Vector3 from, Vector3 to, float longest)
        {
            if (Mathf.Abs(to.y - from.y) > levelGap || Sealed(to)) return NavRoute.None;
            NavRoute route = Game.enemies.nav.FindRoute(from, to, enemy.bodySize, corners, out int count);
            if (route != NavRoute.Complete) return route;
            float length = 0f;
            for (int i = 1; i < count; i++)
            {
                Vector3 leg = corners[i] - corners[i - 1];
                float span = leg.magnitude;
                length += span;
                if (length > longest) return NavRoute.Partial;
                int steps = Mathf.CeilToInt(span / routeStep);
                for (int k = 1; k <= steps; k++) if (Sealed(corners[i - 1] + leg * (k / (float)steps))) return NavRoute.Partial;
            }
            return NavRoute.Complete;
        }

        protected virtual void Marked(string mark)
        {
            if (mark == "passo") Sfx.PlayAt(stepSound, transform.position, stepVolume, stepPitch * Random.Range(0.94f, 1.06f));
            else if (mark == "cai") Sfx.PlayAt(fallSound, transform.position, 0.7f, fallPitch * Random.Range(0.94f, 1.06f));
        }

        protected virtual void Behold(float dt)
        {
            PlayerAgent near = NearestPlayer(transform.position, 14f);
            body.gazeWeight = near != null && phase.Value == 0 ? 1f : 0f;
            if (near != null) body.gazePoint = near.eyePosition + Vector3.down * 0.2f;
        }

        protected virtual void Move(float dt) { }

        protected virtual string DeathClip() => deathClips[enemy.lookSeed % deathClips.Length];

        protected override void Animate(float dt)
        {
            if (look.isDead)
            {
                Perish(dt);
                return;
            }
            Swipe();
            Behold(dt);
            Move(dt);
            body.Tick(dt);
        }

        protected virtual void Perish(float dt)
        {
            if (!dying)
            {
                dying = true;
                body.gazeWeight = 0f;
                body.Play(DeathClip(), 0.08f);
                Collapse();
            }
            body.shine = DyingShine();
            look.poseTilt = Quaternion.Slerp(look.poseTilt, Quaternion.identity, 1f - Mathf.Exp(-10f * dt));
            look.poseOffset = Vector3.Lerp(look.poseOffset, Vector3.zero, 1f - Mathf.Exp(-10f * dt));
            look.poseScale = Vector3.one;
            body.Tick(dt);
        }

        protected virtual void Collapse() { }

        protected virtual float DyingShine() => Mathf.Lerp(1f, 0.12f, Mathf.Clamp01((look.deathSeconds - 0.5f) / 1.6f));

        protected void TrackHead(Transform bone, Vector3 offset)
        {
            Vector3 center = transform.InverseTransformPoint(bone.TransformPoint(offset));
            enemy.headCenter = center;
            if (enemy.headHit is SphereCollider ball) ball.center = center;
        }

        void Swipe()
        {
            bool winding = phase.Value == 0 && enemy.state == EnemyAnim.Windup;
            if (winding && !swiping) body.Play(swipeClip, 0.08f, body.Length(swipeClip) * swipeContact / Mathf.Max(0.1f, enemy.attackWindup));
            if (swiping && !winding && enemy.state != EnemyAnim.Attack && body.Plays(swipeClip) && body.actTime01 < swipeContact * 0.9f) body.Stop(0.12f);
            if (body.Plays(swipeClip) && body.actTime01 >= 1f) body.Stop(0.15f);
            swiping = winding;
        }
    }
}
