using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class CavernUpdraft : MonoBehaviour
    {
        public const float speed = 10f;
        public const float softSeconds = 4f;
        const float crown = 7f;

        public static readonly List<CavernUpdraft> all = new List<CavernUpdraft>();

        public float radius = 4f;
        public float height = 30f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => all.Clear();

        void OnEnable() => all.Add(this);

        void OnDisable() => all.Remove(this);

        public static CavernUpdraft Raise(Transform parent, Vector3 foot, float radius, float height)
        {
            GameObject prefab = AbismoLibrary.instance != null ? AbismoLibrary.instance.draft : null;
            GameObject host = prefab != null ? Instantiate(prefab, parent) : new GameObject("Corrente de lume");
            if (prefab == null) host.transform.SetParent(parent, false);
            host.name = "Corrente de lume";
            host.transform.SetPositionAndRotation(foot, Quaternion.identity);
            if (!host.TryGetComponent(out CavernUpdraft draft)) draft = host.AddComponent<CavernUpdraft>();
            draft.radius = radius;
            draft.height = height;
            draft.Show();
            host.AddComponent<AbismoHum>().Setup(SfxId.LumeDraft, 26f, 0.6f);
            return draft;
        }

        void Show()
        {
            bool render = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            foreach (ParticleSystem motes in GetComponentsInChildren<ParticleSystem>(true))
            {
                if (!render)
                {
                    motes.gameObject.SetActive(false);
                    continue;
                }
                ParticleSystem.MainModule main = motes.main;
                main.startLifetime = height / speed * 1.1f;
                ParticleSystem.ShapeModule shape = motes.shape;
                shape.radius = radius * 0.85f;
                motes.Play(true);
            }
        }

        public float LiftAt(Vector3 point)
        {
            float dx = point.x - transform.position.x;
            float dz = point.z - transform.position.z;
            float flat = dx * dx + dz * dz;
            if (flat > radius * radius) return 0f;
            float rise = point.y - transform.position.y;
            if (rise < -1.5f || rise > height) return 0f;
            float edge = 1f - Mathf.SmoothStep(0f, 1f, (Mathf.Sqrt(flat) / radius - 0.72f) / 0.28f);
            float top = Mathf.Clamp01((height - rise) / crown);
            return speed * Mathf.Lerp(0.35f, 1f, edge) * Mathf.Lerp(0.12f, 1f, top);
        }

        public static float Lift(Vector3 point)
        {
            float best = 0f;
            for (int i = 0; i < all.Count; i++) best = Mathf.Max(best, all[i].LiftAt(point));
            return best;
        }
    }
}
