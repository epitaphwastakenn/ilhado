using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class GhostCannon : MonoBehaviour, IPoolable
    {
        public const string resourcePath = "CanhaoFantasma";
        public const float aimSeconds = 0.42f;
        public const float ballSpeed = 62f;

        const float stay = 1.15f;

        static GameObject prefab;
        static bool searched;

        public Transform body;
        public Transform barrel;
        public Transform muzzle;
        public Transform ball;
        public ParticleSystem mist;
        public ParticleSystem trail;
        public GameObject muzzleFx;
        public GameObject burstFx;
        public Vector3 viewOffset = new Vector3(0.92f, -0.3f, 0.35f);
        public Vector3 shoulderOffset = new Vector3(0.95f, 1.85f, -0.75f);
        public float viewScale = 0.62f;
        public float worldScale = 1f;

        PlayerAgent owner;
        Transform prey;
        Vector3 mark;
        Vector3 aim;
        Vector3 ballSpot;
        float age;
        float recoil;
        bool fired;
        bool landed;
        bool active;

        public static void Fire(PlayerAgent owner, Transform prey, Vector3 mark, Vector3 point)
        {
            if (prefab == null && !searched)
            {
                searched = true;
                prefab = Resources.Load<GameObject>(resourcePath);
            }
            if (prefab == null) return;
            GameObject shown = Pools.Spawn(prefab, owner.transform.position + Vector3.up * 1.6f, owner.transform.rotation);
            GhostCannon cannon = shown != null ? shown.GetComponent<GhostCannon>() : null;
            if (cannon != null) cannon.Begin(owner, prey, mark, point);
        }

        public void OnSpawned()
        {
            active = false;
            if (body != null) body.localScale = Vector3.one * 0.01f;
            if (ball != null) ball.gameObject.SetActive(false);
        }

        public void OnDespawned()
        {
            active = false;
            owner = null;
            prey = null;
        }

        void Begin(PlayerAgent agent, Transform target, Vector3 spot, Vector3 point)
        {
            owner = agent;
            prey = target;
            mark = spot;
            aim = point;
            age = 0f;
            recoil = 0f;
            fired = false;
            landed = false;
            active = true;
            if (mist != null) mist.Play(true);
            Sfx.PlayAt(SfxId.GhostWail, transform.position, 0.35f, 1.7f);
            Follow();
        }

        void LateUpdate()
        {
            if (!active) return;
            float dt = Time.deltaTime;
            age += dt;
            if (prey != null) aim = prey.TransformPoint(mark);
            Follow();
            if (!fired && age >= aimSeconds) Shoot();
            recoil = Mathf.MoveTowards(recoil, 0f, dt * 2.6f);
            if (barrel != null) barrel.localPosition = Vector3.back * (0.42f * recoil * recoil);
            float grow = Mathf.Clamp01(age / 0.24f);
            float overshoot = 1f + 0.22f * Mathf.Sin(grow * Mathf.PI);
            float leave = Mathf.Clamp01((age - 0.82f) / (stay - 0.82f));
            if (body != null) body.localScale = Vector3.one * Mathf.Max(0.01f, grow * overshoot * (1f - leave * leave));
            FlyBall(dt);
            if (age < stay || !landed) return;
            active = false;
            Pools.Despawn(gameObject);
        }

        void Follow()
        {
            if (owner == null) return;
            PlayerCameraRig rig = owner.cameraRig;
            bool first = owner.IsOwner && rig != null && rig.isActive && !rig.isThirdPerson;
            Vector3 spot;
            if (first) spot = rig.eyePosition + Quaternion.LookRotation(rig.worldCamera.transform.forward) * viewOffset;
            else spot = owner.transform.position + owner.transform.rotation * shoulderOffset;
            spot += Vector3.up * (0.04f * Mathf.Sin(age * 7f));
            transform.position = spot;
            transform.localScale = Vector3.one * (first ? viewScale : worldScale);
            Vector3 way = aim - spot;
            if (way.sqrMagnitude > 0.04f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(way), age < 0.05f ? 1f : 1f - Mathf.Exp(-18f * Time.deltaTime));
        }

        void Shoot()
        {
            fired = true;
            recoil = 1f;
            ballSpot = muzzle != null ? muzzle.position : transform.position;
            BossFx.Spawn(muzzleFx, ballSpot, transform.rotation, transform.localScale.x);
            Sfx.PlayAt(SfxId.GalleonCannon, ballSpot, 0.55f, 1.45f);
            if (ball != null) ball.gameObject.SetActive(true);
            if (trail != null) trail.Play(true);
            if (owner != null && owner.IsOwner && owner.cameraRig != null) owner.cameraRig.AddShake(0.16f);
        }

        void FlyBall(float dt)
        {
            if (!fired || landed || ball == null) return;
            Vector3 way = aim - ballSpot;
            float step = ballSpeed * dt;
            if (way.magnitude <= step || age > 6f)
            {
                landed = true;
                ball.gameObject.SetActive(false);
                BossFx.Spawn(burstFx, aim, Quaternion.identity, 1f);
                Sfx.PlayAt(SfxId.SeerBurst, aim, 0.7f, 0.8f);
                return;
            }
            ballSpot += way.normalized * step;
            ball.SetPositionAndRotation(ballSpot, Quaternion.LookRotation(way));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            prefab = null;
            searched = false;
        }
    }
}
