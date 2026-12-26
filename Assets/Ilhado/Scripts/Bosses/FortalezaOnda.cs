using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class FortalezaOnda : MonoBehaviour, IPoolable
    {
        const float fadeSeconds = 0.45f;

        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static MaterialPropertyBlock block;

        public Transform ringSingle;
        public Transform ringTriple;
        public Transform pathSingle;
        public Transform pathTriple;
        public Transform[] postsSingle = new Transform[0];
        public Transform[] postsTriple = new Transform[0];
        public Renderer[] bands = new Renderer[0];
        public float[] bandAlpha = new float[0];
        public Renderer[] paths = new Renderer[0];
        public Renderer[] pathEdges = new Renderer[0];
        public ParticleSystem motes;
        public ParticleSystem sparks;
        public float gapHalf = 25f;
        public Color ringColor = new Color(1f, 0.72f, 0.24f, 1f);
        public Color pathColor = new Color(0.42f, 1f, 0.58f, 1f);

        float age;
        float delay;
        float lead;
        float radius;
        float first;
        float speed;
        float reach;
        bool triple;
        bool active;
        bool launched;

        public void OnSpawned()
        {
            active = false;
            launched = false;
        }

        public void OnDespawned()
        {
            active = false;
            if (motes != null) motes.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (sparks != null) sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Begin(Vector3 center, float yaw, int gaps, float wait, float from, float pace, float far)
        {
            transform.SetPositionAndRotation(center + Vector3.up * 0.12f, Quaternion.Euler(0f, yaw, 0f));
            transform.localScale = Vector3.one;
            triple = gaps > 1;
            delay = Mathf.Max(0.05f, wait);
            lead = delay;
            age = -delay;
            first = from;
            radius = from;
            speed = Mathf.Max(1f, pace);
            reach = far;
            launched = false;
            active = true;
            ringSingle.gameObject.SetActive(false);
            ringTriple.gameObject.SetActive(false);
            pathSingle.gameObject.SetActive(!triple);
            pathTriple.gameObject.SetActive(triple);
            Transform path = triple ? pathTriple : pathSingle;
            path.localScale = new Vector3(far, 1f, far);
            if (motes != null)
            {
                ParticleSystem.ShapeModule shape = motes.shape;
                shape.arc = gapHalf * 1.7f;
                shape.rotation = new Vector3(90f, -90f + gapHalf * 0.85f, 0f);
                motes.Play(true);
            }
            Apply();
        }

        void Update()
        {
            if (!active) return;
            age += Time.deltaTime;
            if (age >= 0f && !launched)
            {
                launched = true;
                (triple ? ringTriple : ringSingle).gameObject.SetActive(true);
                if (sparks != null) sparks.Play(true);
                if (motes != null) motes.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            if (launched) radius = Mathf.Min(reach, first + speed * age);
            if (age > (reach - first) / speed + fadeSeconds)
            {
                active = false;
                Pools.Despawn(gameObject);
                return;
            }
            Apply();
        }

        void Apply()
        {
            float traveled = launched ? Mathf.InverseLerp(first, reach, radius) : 0f;
            float over = launched ? Mathf.Clamp01((age - (reach - first) / speed) / fadeSeconds) : 0f;
            float strength = (1f - 0.35f * traveled) * (1f - over);
            if (launched)
            {
                Transform ring = triple ? ringTriple : ringSingle;
                ring.localScale = new Vector3(radius, 1f - 0.18f * traveled, radius);
                Transform[] posts = triple ? postsTriple : postsSingle;
                for (int i = 0; i < posts.Length; i++)
                {
                    Vector3 way = posts[i].localRotation * Vector3.forward;
                    posts[i].localPosition = way * radius;
                    if (posts[i].gameObject.activeSelf != over < 0.5f) posts[i].gameObject.SetActive(over < 0.5f);
                }
                if (sparks != null)
                {
                    ParticleSystem.ShapeModule shape = sparks.shape;
                    shape.radius = radius;
                }
                float shimmer = 0.9f + 0.1f * Mathf.Sin(age * 31f);
                for (int i = 0; i < bands.Length; i++) Paint(bands[i], ringColor, bandAlpha[i] * strength * shimmer);
            }
            else
            {
                for (int k = 0; k < 2; k++)
                {
                    Transform[] posts = k == 0 ? postsSingle : postsTriple;
                    for (int i = 0; i < posts.Length; i++) if (posts[i].gameObject.activeSelf) posts[i].gameObject.SetActive(false);
                }
            }
            float shown = launched ? 1f - Mathf.Clamp01(traveled * 1.25f) : Mathf.Clamp01((age + lead) / 0.35f);
            float beat = 0.75f + 0.25f * Mathf.Sin(Time.time * 9f);
            for (int i = 0; i < paths.Length; i++) Paint(paths[i], pathColor, 0.2f * shown * beat);
            for (int i = 0; i < pathEdges.Length; i++) Paint(pathEdges[i], pathColor, 0.85f * shown);
        }

        static void Paint(Renderer target, Color color, float alpha)
        {
            if (target == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            color.a = Mathf.Clamp01(alpha);
            block.SetColor(baseColorId, color);
            target.SetPropertyBlock(block);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            block = null;
        }
    }
}
