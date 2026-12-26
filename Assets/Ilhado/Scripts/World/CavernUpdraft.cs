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
            Material glow = CavernLibrary.instance != null ? CavernLibrary.instance.draft : null;
            GameObject prefab = glow == null && AbismoLibrary.instance != null ? AbismoLibrary.instance.draft : null;
            GameObject host = prefab != null ? Instantiate(prefab, parent) : new GameObject("Corrente de lume");
            if (prefab == null) host.transform.SetParent(parent, false);
            host.name = "Corrente de lume";
            host.transform.SetPositionAndRotation(foot, Quaternion.identity);
            if (!host.TryGetComponent(out CavernUpdraft draft)) draft = host.AddComponent<CavernUpdraft>();
            draft.radius = radius;
            draft.height = height;
            if (glow != null) draft.Weave(glow);
            else draft.Show();
            host.AddComponent<AbismoHum>().Setup(SfxId.LumeDraft, 26f, 0.6f);
            return draft;
        }

        Mesh woven;

        void OnDestroy()
        {
            if (woven != null) Destroy(woven);
        }

        void Weave(Material glow)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            var kit = new SheetKit();
            CavernWaters.Draft(kit, height, radius, Mathf.RoundToInt(transform.position.x * 7f + transform.position.z * 13f));
            woven = new Mesh { name = "Corrente" };
            woven.SetVertices(kit.points);
            woven.SetColors(kit.colors);
            woven.SetUVs(0, kit.first);
            woven.SetUVs(1, kit.second);
            woven.SetTriangles(kit.indices, 0);
            woven.bounds = new Bounds(new Vector3(0f, height * 0.55f, 0f), new Vector3(radius * 4f, height * 1.3f, radius * 4f));
            woven.UploadMeshData(true);
            gameObject.AddComponent<MeshFilter>().sharedMesh = woven;
            var shown = gameObject.AddComponent<MeshRenderer>();
            shown.sharedMaterial = glow;
            shown.shadowCastingMode = ShadowCastingMode.Off;
            shown.receiveShadows = false;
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

        public bool LiftAt(Vector3 point, out float lift)
        {
            lift = 0f;
            float dx = point.x - transform.position.x;
            float dz = point.z - transform.position.z;
            float flat = dx * dx + dz * dz;
            if (flat > radius * radius) return false;
            float rise = point.y - transform.position.y;
            if (rise < -1.5f || rise > height + crown) return false;
            float edge = 1f - Mathf.SmoothStep(0f, 1f, (Mathf.Sqrt(flat) / radius - 0.72f) / 0.28f);
            float breath = Mathf.Sin(Time.time * 1.5f + transform.position.x) * 0.7f;
            lift = Mathf.Clamp((height - rise) * 1.5f + breath, -3f, speed) * Mathf.Lerp(0.4f, 1f, edge);
            return true;
        }

        public static bool Feel(Vector3 point, out float lift, out Vector3 center)
        {
            lift = float.MinValue;
            center = Vector3.zero;
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].LiftAt(point, out float now) || now <= lift) continue;
                lift = now;
                center = all[i].transform.position;
            }
            return lift > float.MinValue;
        }

        public static float Lift(Vector3 point) => Feel(point, out float lift, out _) ? lift : 0f;
    }
}
