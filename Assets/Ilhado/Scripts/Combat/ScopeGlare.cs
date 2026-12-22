using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(70)]
    public class ScopeGlare : MonoBehaviour
    {
        public MeshRenderer flare;
        public float warmup = 0.2f;
        public float fullAngle = 2.5f;
        public float zeroAngle = 7f;
        public Vector2 fadeDistance = new Vector2(12f, 20f);
        public float angularSize = 0.34f;
        public float minimumSize = 3f;
        public float zoomShrink = 0.6f;
        public float riseSpeed = 9f;
        public float fallSpeed = 7f;
        public float brightness = 1f;

        static readonly int strengthId = Shader.PropertyToID("_Strength");

        PlayerAgent agent;
        MaterialPropertyBlock block;
        float aimedFor;
        float strength;
        float nextSight;
        bool sighted;

        public float strength01 => strength;

        void Awake()
        {
            agent = GetComponentInParent<PlayerAgent>();
            if (flare != null) flare.enabled = false;
        }

        void OnDisable() => Hide();

        void LateUpdate()
        {
            if (agent == null || flare == null || !agent.IsSpawned || agent.IsOwner) return;
            PlayerAgent local = Game.localPlayer;
            Camera view = local != null && local.cameraRig != null && local.cameraRig.isActive ? local.cameraRig.worldCamera : null;
            float target = 0f;
            Vector3 lens = Vector3.zero;
            if (view != null && Aiming(Time.deltaTime) && Lens(out lens)) target = Exposure(local, view.transform.position, lens);
            if (target <= 0f && strength <= 0.005f)
            {
                Hide();
                return;
            }
            strength = Mathf.Lerp(strength, target, 1f - Mathf.Exp(-(target > strength ? riseSpeed : fallSpeed) * Time.deltaTime));
            if (lens != Vector3.zero || Lens(out lens)) Show(view, lens);
        }

        bool Aiming(float dt)
        {
            WeaponController weapon = agent.weapon;
            bool aiming = agent.isAlive && weapon != null && weapon.holdsScope && agent.motor != null && agent.motor.isAiming;
            aimedFor = aiming ? aimedFor + dt : 0f;
            return aimedFor >= warmup;
        }

        public bool Lens(out Vector3 position)
        {
            position = Vector3.zero;
            CharacterModel model = agent.model;
            WeaponController weapon = agent.weapon;
            if (model == null || model.holdPoint == null || weapon == null || weapon.heldItem == null || weapon.heldWeapon == null) return false;
            WeaponDefinition held = weapon.heldWeapon;
            Vector3 glass = held.scopeLens.sqrMagnitude > 0.0001f ? held.scopeLens : new Vector3(0f, held.muzzleLocal.y + 0.07f, held.muzzleLocal.z * 0.35f);
            position = model.holdPoint.TransformPoint(weapon.heldItem.holdOffset + Quaternion.Euler(weapon.heldItem.holdEuler) * glass);
            return true;
        }

        float Exposure(PlayerAgent local, Vector3 eye, Vector3 lens)
        {
            float distance = Vector3.Distance(eye, lens);
            float near = Mathf.InverseLerp(fadeDistance.x, fadeDistance.y, distance);
            if (near <= 0f || !local.isAlive) return 0f;
            float angle = AimAngle(local, agent.AimRay());
            float focus = 1f - Mathf.InverseLerp(fullAngle, zeroAngle, angle);
            if (focus <= 0f) return 0f;
            if (Time.time >= nextSight)
            {
                nextSight = Time.time + 0.06f;
                sighted = !Physics.Linecast(eye, Vector3.MoveTowards(lens, eye, 0.35f), DamageSystem.coverMask, QueryTriggerInteraction.Ignore);
            }
            return sighted ? near * focus * focus * (3f - 2f * focus) : 0f;
        }

        static float AimAngle(PlayerAgent local, Ray aim)
        {
            Vector3 feet = local.transform.position;
            Vector3 head = local.eyePosition;
            float best = 180f;
            for (int i = 0; i <= 2; i++) best = Mathf.Min(best, Vector3.Angle(aim.direction, Vector3.Lerp(head, feet, i * 0.45f) - aim.origin));
            return best;
        }

        void Show(Camera view, Vector3 lens)
        {
            if (view == null) return;
            Transform eye = view.transform;
            Vector3 toEye = eye.position - lens;
            float distance = toEye.magnitude;
            if (distance < 1f) return;
            float zoom = Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Tan(GameSettings.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float pulse = 1f + 0.09f * Mathf.Sin(Time.time * 7.3f) + 0.05f * Mathf.Sin(Time.time * 17.9f);
            float size = Mathf.Max(minimumSize, distance * angularSize * Mathf.Pow(Mathf.Clamp(zoom, 0.05f, 1f), zoomShrink)) * Mathf.Lerp(0.45f, 1f, strength) * pulse;
            Transform body = flare.transform;
            body.SetPositionAndRotation(lens, eye.rotation);
            body.localScale = new Vector3(size, size, 1f);
            block ??= new MaterialPropertyBlock();
            block.SetFloat(strengthId, strength * brightness * pulse);
            flare.SetPropertyBlock(block);
            if (!flare.enabled) flare.enabled = true;
        }

        void Hide()
        {
            strength = 0f;
            if (flare != null && flare.enabled) flare.enabled = false;
        }
    }
}
