using UnityEngine;

namespace Ilhado
{
    public struct BeamPath
    {
        public Vector3 from;
        public Vector3 to;
        public Vector3 normal;
        public Collider surface;
        public bool touched;
        public bool water;
        public int bodies;
    }

    [DefaultExecutionOrder(120)]
    public class JudgementBeam : MonoBehaviour
    {
        static readonly int fromId = Shader.PropertyToID("_From");
        static readonly int toId = Shader.PropertyToID("_To");
        static readonly int strengthId = Shader.PropertyToID("_Strength");
        static readonly int tailId = Shader.PropertyToID("_Tail");
        static readonly int mouthId = Shader.PropertyToID("_Mouth");
        static readonly int curlId = Shader.PropertyToID("_Curl");

        struct Victim
        {
            public IDamageable target;
            public Component body;
            public Vector3 center;
            public float until;
        }

        const int brandCapacity = 56;
        const float mourning = 0.45f;
        const float viewCurl = 0.2f;
        const float shoulderCurl = 0.3f;

        public Renderer[] ribbons = new Renderer[0];
        public float viewMouth = 0.24f;
        public float worldMouth = 0.34f;
        public float openTime = 0.06f;
        public float closeTime = 0.2f;
        public Transform impact;
        public ParticleSystem[] impactFlow = new ParticleSystem[0];
        public ParticleSystem motes;
        public float motesPerMeter = 1.6f;
        public Light impactLamp;
        public float impactLight = 7f;
        public Light pathLamp;
        public float pathLight = 2.6f;
        public SoundLoop hitVoice;
        public float brandSpacing = 0.24f;
        public float brandInterval = 0.32f;
        public float bodyInterval = 0.09f;

        readonly GameObject[] brands = new GameObject[brandCapacity];
        readonly Victim[] victims = new Victim[6];
        MaterialPropertyBlock block;
        WeaponController owner;
        BeamPath path;
        Vector3 lastBrand;
        float nextBrand;
        float nextBody;
        float strength;
        float tail;
        float moteDebt;
        int brandCursor;
        bool shown;
        bool flowing;

        public void Bind(WeaponController controller)
        {
            owner = controller;
            block = new MaterialPropertyBlock();
            for (int i = 0; i < ribbons.Length; i++) ribbons[i].localBounds = new Bounds(Vector3.zero, Vector3.one * 6000f);
            Show(false);
            Flow(false);
        }

        void OnDisable()
        {
            strength = 0f;
            shown = false;
            flowing = false;
        }

        void LateUpdate()
        {
            if (owner == null) return;
            Reap();
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            bool live = owner.isBeaming;
            if (live)
            {
                if (tail > 0f) strength = 0f;
                tail = 0f;
                strength = Mathf.MoveTowards(strength, 1f, dt / openTime);
            }
            else if (strength > 0f)
            {
                strength = Mathf.MoveTowards(strength, 0f, dt / closeTime);
                tail = 1f - strength;
            }
            bool visible = strength > 0f;
            if (visible != shown) Show(visible);
            if (!visible)
            {
                if (flowing) Flow(false);
                return;
            }
            if (live)
            {
                path = owner.TraceBeam();
                for (int i = 0; i < path.bodies; i++) Mark(owner.BeamCollider(i));
            }
            Draw(live);
            bool touching = live && path.touched;
            if (touching != flowing) Flow(touching);
            if (touching) Burn();
            if (live) Scatter(dt);
        }

        void Draw(bool live)
        {
            bool view = owner.beamInView;
            float flare = live ? 1f : strength * strength;
            for (int i = 0; i < ribbons.Length; i++)
            {
                ribbons[i].GetPropertyBlock(block);
                block.SetVector(fromId, path.from);
                block.SetVector(toId, path.to);
                block.SetFloat(strengthId, flare);
                block.SetFloat(tailId, live ? 0f : 0.92f * tail * tail);
                block.SetFloat(mouthId, view ? viewMouth : worldMouth);
                block.SetFloat(curlId, view ? viewCurl : owner.IsOwner ? shoulderCurl : 1f);
                ribbons[i].SetPropertyBlock(block);
            }
            Vector3 along = path.to - path.from;
            float length = along.magnitude;
            Vector3 heading = length > 0.01f ? along / length : transform.forward;
            float flicker = Random.Range(0.82f, 1.12f) * flare;
            pathLamp.transform.position = path.from + heading * Mathf.Min(3.5f, length * 0.5f);
            pathLamp.intensity = pathLight * flicker;
            impactLamp.enabled = path.touched;
            impactLamp.intensity = impactLight * flicker;
            impactLamp.transform.position = path.to + path.normal * 0.45f - heading * 0.2f;
            if (!path.touched) return;
            Vector3 hint = Mathf.Abs(path.normal.y) > 0.95f ? Vector3.forward : Vector3.up;
            impact.SetPositionAndRotation(path.to + path.normal * 0.03f, Quaternion.LookRotation(path.normal, hint));
        }

        void Burn()
        {
            float now = Time.time;
            if (path.water)
            {
                if (now < nextBrand) return;
                nextBrand = now + 0.12f;
                ArsenalLibrary fx = ArsenalLibrary.instance;
                if (fx != null) ProjectileSystem.SpawnEffect(fx.beamSteam, path.to, Vector3.up, 1f);
                return;
            }
            float moved = (path.to - lastBrand).sqrMagnitude;
            if (now < nextBrand && moved < brandSpacing * brandSpacing) return;
            int steps = moved < 9f ? Mathf.Clamp(Mathf.FloorToInt(Mathf.Sqrt(moved) / brandSpacing), 1, 4) : 1;
            Vector3 previous = lastBrand;
            for (int i = 1; i <= steps; i++) Brand(steps == 1 ? path.to : Vector3.Lerp(previous, path.to, i / (float)steps), steps > 1);
            lastBrand = path.to;
            nextBrand = now + brandInterval;
        }

        void Brand(Vector3 point, bool check)
        {
            ArsenalLibrary fx = ArsenalLibrary.instance;
            if (fx == null || fx.beamBrand == null || path.surface == null) return;
            Vector3 normal = path.normal;
            if (check)
            {
                var ray = new Ray(point + normal * 0.4f, -normal);
                if (!path.surface.Raycast(ray, out RaycastHit hit, 0.9f)) return;
                point = hit.point;
                normal = hit.normal;
            }
            GameObject old = brands[brandCursor];
            if (old != null && old.activeInHierarchy) Pools.Despawn(old);
            Transform parent = path.surface.GetComponentInParent<StructurePiece>() != null || path.surface.attachedRigidbody != null ? path.surface.transform : null;
            Vector3 hint = Mathf.Abs(normal.y) > 0.95f ? Vector3.forward : Vector3.up;
            GameObject brand = Pools.Spawn(fx.beamBrand, point + normal * 0.014f, Quaternion.LookRotation(normal, hint) * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)), parent);
            if (brand == null) return;
            Vector3 lossy = parent != null ? parent.lossyScale : Vector3.one;
            float uniform = Mathf.Max(0.001f, (Mathf.Abs(lossy.x) + Mathf.Abs(lossy.y) + Mathf.Abs(lossy.z)) / 3f);
            brand.transform.localScale = fx.beamBrand.transform.localScale * (Random.Range(0.85f, 1.2f) / uniform);
            brands[brandCursor] = brand;
            brandCursor = (brandCursor + 1) % brandCapacity;
        }

        void Scatter(float dt)
        {
            if (path.bodies > 0 && Time.time >= nextBody)
            {
                nextBody = Time.time + bodyInterval;
                ArsenalLibrary fx = ArsenalLibrary.instance;
                Vector3 back = (path.from - path.to).normalized;
                for (int i = 0; i < path.bodies && fx != null; i++) ProjectileSystem.SpawnEffect(fx.beamBody, owner.BeamBody(i), back, 1f);
            }
            Vector3 along = path.to - path.from;
            float length = Mathf.Min(along.magnitude, 45f);
            if (length < 0.5f) return;
            Vector3 heading = along.normalized;
            moteDebt += length * motesPerMeter * 8f * dt * GraphicsOptions.effectScale;
            int count = Mathf.Min(24, Mathf.FloorToInt(moteDebt));
            moteDebt -= Mathf.Floor(moteDebt);
            for (int i = 0; i < count; i++)
            {
                Vector3 swirl = Vector3.ProjectOnPlane(Random.onUnitSphere, heading).normalized;
                var emit = new ParticleSystem.EmitParams { position = path.from + heading * Random.Range(owner.beamInView ? 1.6f : 0.4f, length) + swirl * Random.Range(0.05f, 0.24f) };
                emit.velocity = swirl * Random.Range(0.3f, 1.5f) + heading * Random.Range(1f, 7f);
                motes.Emit(emit, 1);
            }
        }

        void Mark(Collider collider)
        {
            IDamageable target = collider.GetComponentInParent<IDamageable>();
            int free = -1;
            for (int i = 0; i < victims.Length; i++)
            {
                if (victims[i].target == target) free = i;
                else if (free < 0 && victims[i].target == null) free = i;
            }
            if (free >= 0) victims[free] = new Victim { target = target, body = target as Component, center = collider.bounds.center, until = Time.time + mourning };
        }

        void Reap()
        {
            for (int i = 0; i < victims.Length; i++)
            {
                Victim victim = victims[i];
                if (victim.target == null) continue;
                bool gone = victim.body == null || !victim.target.isAlive;
                if (!gone && Time.time < victim.until) continue;
                victims[i] = default;
                ArsenalLibrary fx = ArsenalLibrary.instance;
                if (gone && fx != null) ProjectileSystem.SpawnEffect(fx.beamDeath, victim.center, Vector3.up, 1f);
            }
        }

        void Show(bool visible)
        {
            shown = visible;
            for (int i = 0; i < ribbons.Length; i++) ribbons[i].enabled = visible;
            pathLamp.enabled = visible;
            if (!visible) impactLamp.enabled = false;
        }

        void Flow(bool on)
        {
            flowing = on;
            for (int i = 0; i < impactFlow.Length; i++)
            {
                if (on) impactFlow[i].Play(false);
                else impactFlow[i].Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
            if (hitVoice != null) hitVoice.Set(on, 1f, 1f);
        }
    }
}
