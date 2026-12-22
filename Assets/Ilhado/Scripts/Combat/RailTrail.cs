using UnityEngine;

namespace Ilhado
{
    public class RailTrail : MonoBehaviour, IPoolable
    {
        static readonly int fromId = Shader.PropertyToID("_From");
        static readonly int toId = Shader.PropertyToID("_To");
        static readonly int strengthId = Shader.PropertyToID("_Strength");
        static readonly int swirlId = Shader.PropertyToID("_Swirl");
        static readonly int mouthId = Shader.PropertyToID("_Mouth");

        public Renderer core;
        public float coreLife = 0.5f;
        public Renderer[] spirals = new Renderer[0];
        public float spiralLife = 1.15f;
        public Vector2 spiralRadius = new Vector2(0.05f, 0.34f);
        public ParticleSystem rings;
        public float ringSpacing = 3.2f;
        public ParticleSystem vapor;
        public float vaporPerMeter = 1.4f;
        public float reach = 60f;

        MaterialPropertyBlock block;
        Vector3 from;
        Vector3 to;
        float age;
        float mouth;
        bool alive;

        public void OnSpawned()
        {
            if (block == null)
            {
                block = new MaterialPropertyBlock();
                var everywhere = new Bounds(Vector3.zero, Vector3.one * 6000f);
                core.localBounds = everywhere;
                for (int i = 0; i < spirals.Length; i++) spirals[i].localBounds = everywhere;
            }
            alive = false;
            Show(false);
        }

        public void OnDespawned() => Show(false);

        void Show(bool visible)
        {
            core.enabled = visible;
            for (int i = 0; i < spirals.Length; i++) spirals[i].enabled = visible;
        }

        public void Trace(Vector3 start, Vector3 end, bool view)
        {
            from = start;
            to = end;
            age = 0f;
            mouth = view ? 0.12f : 0.6f;
            alive = true;
            Show(true);
            Paint();
            Vector3 along = end - start;
            float length = along.magnitude;
            if (length < 0.5f) return;
            Vector3 heading = along / length;
            Quaternion facing = Quaternion.LookRotation(heading);
            float limit = Mathf.Min(length, reach);
            for (float d = view ? 2.4f : 1f; d < limit; d += ringSpacing * (1f + d * 0.04f))
            {
                var ring = new ParticleSystem.EmitParams { position = start + heading * d, rotation3D = facing.eulerAngles, startSize = Random.Range(0.5f, 0.8f), startLifetime = 0.3f + d * 0.004f };
                rings.Emit(ring, 1);
            }
            int puffs = Mathf.Min(70, Mathf.CeilToInt(limit * vaporPerMeter));
            for (int i = 0; i < puffs; i++)
            {
                var puff = new ParticleSystem.EmitParams { position = start + heading * Random.Range(view ? 1.8f : 0.5f, limit) + Random.insideUnitSphere * 0.06f, velocity = Random.insideUnitSphere * 0.45f };
                vapor.Emit(puff, 1);
            }
        }

        void LateUpdate()
        {
            if (!alive) return;
            age += Time.deltaTime;
            if (age >= Mathf.Max(coreLife, spiralLife))
            {
                alive = false;
                Show(false);
                Pools.DespawnAfter(gameObject, 1.6f);
                return;
            }
            Paint();
        }

        void Paint()
        {
            float hot = Mathf.Clamp01(1f - age / coreLife);
            Put(core, hot * hot, 0f);
            float calm = Mathf.Clamp01(1f - age / spiralLife);
            float open = 1f - (1f - age / spiralLife) * (1f - age / spiralLife);
            for (int i = 0; i < spirals.Length; i++) Put(spirals[i], calm * calm * 0.9f, Mathf.Lerp(spiralRadius.x, spiralRadius.y, open));
        }

        void Put(Renderer target, float strength, float swirl)
        {
            target.GetPropertyBlock(block);
            block.SetVector(fromId, from);
            block.SetVector(toId, to);
            block.SetFloat(strengthId, strength);
            block.SetFloat(mouthId, mouth);
            if (swirl > 0f) block.SetFloat(swirlId, swirl);
            target.SetPropertyBlock(block);
        }
    }
}
