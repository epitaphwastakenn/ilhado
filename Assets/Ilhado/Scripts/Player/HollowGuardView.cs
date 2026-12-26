using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum HollowGuardEvent : byte
    {
        Held,
        Broken,
        Ready
    }

    [NoAutoStaticsCleanup]
    public class HollowGuardView : MonoBehaviour, IPoolable
    {
        public const string resourcePath = "GuardaOca";

        static readonly int showId = Shader.PropertyToID("_Show");
        static readonly int breakId = Shader.PropertyToID("_Break");
        static readonly int hitPointId = Shader.PropertyToID("_HitPoint");
        static readonly int hitAgeId = Shader.PropertyToID("_HitAge");
        static GameObject prefab;
        static bool searched;

        public Renderer shell;
        public GameObject shatter;
        public GameObject spark;

        MaterialPropertyBlock paint;
        PlayerAgent wearer;
        HollowGuardEvent happening;
        Vector3 hitLocal;
        float age;
        float life;
        bool active;

        public static void Show(PlayerAgent player, Vector3 point, HollowGuardEvent what)
        {
            if (player == null) return;
            Vector3 chest = player.transform.position + Vector3.up * 1.2f;
            bool own = player == Game.localPlayer;
            float pitch = what == HollowGuardEvent.Broken ? 0.72f : what == HollowGuardEvent.Ready ? 1.3f : Random.Range(0.95f, 1.08f);
            if (own) Sfx.Play(SfxId.RelicGuard, what == HollowGuardEvent.Held ? 0.75f : 1f, pitch);
            else BossFx.Sound(SfxId.RelicGuard, chest, 0.85f, pitch, 45f);
            if (!BossFx.canRender) return;
            if (prefab == null && !searched)
            {
                searched = true;
                prefab = Resources.Load<GameObject>(resourcePath);
            }
            if (prefab == null) return;
            GameObject made = Pools.Spawn(prefab, player.transform.position, Quaternion.identity);
            HollowGuardView view = made != null ? made.GetComponent<HollowGuardView>() : null;
            if (view != null) view.Begin(player, point, what);
        }

        void Begin(PlayerAgent player, Vector3 point, HollowGuardEvent what)
        {
            wearer = player;
            happening = what;
            age = 0f;
            life = what == HollowGuardEvent.Broken ? 0.75f : what == HollowGuardEvent.Ready ? 1.1f : 0.55f;
            active = true;
            Follow();
            hitLocal = transform.InverseTransformPoint(point);
            if (what == HollowGuardEvent.Broken) BossFx.Spawn(shatter, transform.position + Vector3.up * 1.2f, Quaternion.identity, 0.45f);
            else if (what == HollowGuardEvent.Held) BossFx.Spawn(spark, point, Quaternion.identity, 0.35f);
            Apply();
        }

        public void OnSpawned() => active = false;

        public void OnDespawned()
        {
            active = false;
            wearer = null;
        }

        void LateUpdate()
        {
            if (!active) return;
            age += Time.deltaTime;
            if (age >= life || wearer == null)
            {
                active = false;
                Pools.Despawn(gameObject);
                return;
            }
            Follow();
            Apply();
        }

        void Follow()
        {
            if (wearer == null) return;
            float yaw = wearer.motor != null ? wearer.motor.yaw : wearer.transform.eulerAngles.y;
            bool low = wearer.motor != null && (wearer.motor.isCrouching || wearer.motor.isSliding);
            transform.SetPositionAndRotation(wearer.transform.position + Vector3.down * (low ? 0.4f : 0f), Quaternion.Euler(0f, yaw, 0f));
        }

        void Apply()
        {
            if (paint == null) paint = new MaterialPropertyBlock();
            float t = Mathf.Clamp01(age / life);
            float show = happening == HollowGuardEvent.Ready ? Mathf.Clamp01(t * 3f) * Mathf.Clamp01((1f - t) * 2.2f) : happening == HollowGuardEvent.Broken ? 1f : 1f - t * t;
            paint.SetFloat(showId, show);
            paint.SetFloat(breakId, happening == HollowGuardEvent.Broken ? 1f - (1f - t) * (1f - t) : 0f);
            paint.SetVector(hitPointId, transform.TransformPoint(hitLocal));
            paint.SetFloat(hitAgeId, happening == HollowGuardEvent.Ready ? 9f : age);
            shell.SetPropertyBlock(paint);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            prefab = null;
            searched = false;
        }
    }
}
