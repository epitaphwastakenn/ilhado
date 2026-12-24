using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum BossTelegraphShape : byte
    {
        Circle,
        Line,
        Cone,
        Hazard,
        Shadow
    }

    public struct BossTelegraphData : INetworkSerializable
    {
        public BossTelegraphShape shape;
        public Vector3 origin;
        public Vector3 target;
        public float size;
        public float angle;
        public float seconds;
        public Color color;
        public float linger;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref shape);
            serializer.SerializeValue(ref origin);
            serializer.SerializeValue(ref target);
            serializer.SerializeValue(ref size);
            serializer.SerializeValue(ref angle);
            serializer.SerializeValue(ref seconds);
            serializer.SerializeValue(ref color);
            serializer.SerializeValue(ref linger);
        }
    }

    [NoAutoStaticsCleanup]
    public class BossTelegraph : MonoBehaviour, IPoolable
    {
        static readonly Dictionary<int, Mesh> coneFills = new Dictionary<int, Mesh>();
        static readonly Dictionary<int, Mesh> coneEdges = new Dictionary<int, Mesh>();
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static MaterialPropertyBlock block;

        public BossTelegraphShape shape;
        public Transform fill;
        public Transform edge;
        public Transform[] bars = new Transform[0];
        public MeshFilter fillFilter;
        public MeshFilter edgeFilter;
        public ParticleSystem particles;
        public float lift = 0.14f;
        public float fillAlpha = 0.3f;
        public float edgeAlpha = 0.9f;
        public float hazardAlpha = 0.42f;
        public float pulseSpeed = 11f;
        public float barThickness = 0.3f;
        public float flashTime = 0.14f;
        public float fadeTime = 0.6f;

        Renderer[] fillRenderers = new Renderer[0];
        Renderer[] edgeRenderers = new Renderer[0];
        Color color = Color.red;
        float duration = 1f;
        float linger;
        float age;
        float length = 1f;
        float particleRate;
        float shownFill = float.NaN;
        float shownEdge = float.NaN;
        float shownRate = float.NaN;
        bool active;

        void Awake()
        {
            CacheRenderers();
        }

        public void OnSpawned()
        {
            age = 0f;
            active = false;
            CacheRenderers();
        }

        public void OnDespawned()
        {
            active = false;
            if (particles != null) particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Show(BossTelegraphData data)
        {
            CacheRenderers();
            color = data.color;
            duration = Mathf.Max(0.05f, data.seconds);
            linger = Mathf.Max(0f, data.linger);
            age = 0f;
            active = true;
            shownFill = float.NaN;
            shownEdge = float.NaN;
            shownRate = float.NaN;
            shape = data.shape;
            switch (data.shape)
            {
                case BossTelegraphShape.Line:
                    SetupLine(data);
                    break;
                case BossTelegraphShape.Cone:
                    SetupCone(data);
                    break;
                default:
                    SetupCircle(data);
                    break;
            }
            Apply();
        }

        void SetupCircle(BossTelegraphData data)
        {
            float radius = Mathf.Max(0.2f, data.size);
            Vector3 normal = Vector3.up;
            TerrainGenerator terrain = Game.terrain;
            if (terrain != null && terrain.isGenerated && radius < 18f && data.origin.y <= terrain.GetHeight(data.origin.x, data.origin.z) + 0.3f) normal = terrain.GetNormal(data.origin.x, data.origin.z);
            float raise = data.shape == BossTelegraphShape.Shadow ? lift + 0.05f : lift;
            transform.SetPositionAndRotation(data.origin + Vector3.up * raise, Quaternion.FromToRotation(Vector3.up, normal));
            transform.localScale = new Vector3(radius, 1f, radius);
            if (particles == null) return;
            particleRate = Mathf.Min(70f, 3f + radius * radius * 1.2f);
            ParticleSystem.MainModule main = particles.main;
            main.startColor = new ParticleSystem.MinMaxGradient(Color.Lerp(color, Color.white, 0.35f), color);
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = particleRate;
            particles.Clear(true);
            particles.Play(true);
        }

        void SetupLine(BossTelegraphData data)
        {
            Vector3 delta = data.target - data.origin;
            length = Mathf.Max(0.5f, delta.magnitude);
            Vector3 direction = delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector3.forward;
            transform.SetPositionAndRotation(data.origin + Vector3.up * lift, Quaternion.LookRotation(direction, Vector3.up));
            transform.localScale = Vector3.one;
            float width = Mathf.Max(0.3f, data.size);
            float half = width * 0.5f;
            if (bars.Length >= 4)
            {
                Place(bars[0], new Vector3(-half, 0.01f, length * 0.5f), new Vector3(barThickness, 1f, length));
                Place(bars[1], new Vector3(half, 0.01f, length * 0.5f), new Vector3(barThickness, 1f, length));
                Place(bars[2], new Vector3(0f, 0.01f, 0f), new Vector3(width + barThickness, 1f, barThickness));
                Place(bars[3], new Vector3(0f, 0.01f, length), new Vector3(width + barThickness, 1f, barThickness));
            }
            if (fill != null) fill.localScale = new Vector3(width, 1f, 0.01f);
        }

        void SetupCone(BossTelegraphData data)
        {
            Vector3 direction = data.target;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) direction = Vector3.forward;
            float range = Mathf.Max(0.5f, data.size);
            transform.SetPositionAndRotation(data.origin + Vector3.up * lift, Quaternion.LookRotation(direction.normalized, Vector3.up));
            transform.localScale = new Vector3(range, 1f, range);
            int degrees = Mathf.Clamp(Mathf.RoundToInt(data.angle / 2f) * 2, 4, 358);
            if (fillFilter != null) fillFilter.sharedMesh = ConeFill(degrees);
            if (edgeFilter != null) edgeFilter.sharedMesh = ConeEdge(degrees);
        }

        static void Place(Transform part, Vector3 position, Vector3 scale)
        {
            if (part == null) return;
            part.localPosition = position;
            part.localScale = scale;
        }

        void Update()
        {
            if (!active) return;
            age += Time.deltaTime;
            Apply();
            float end = shape == BossTelegraphShape.Hazard ? duration : duration + linger + flashTime + fadeTime * 0.5f;
            if (age < end) return;
            active = false;
            Pools.Despawn(gameObject);
        }

        void Apply()
        {
            if (shape == BossTelegraphShape.Hazard)
            {
                ApplyHazard();
                return;
            }
            if (shape == BossTelegraphShape.Shadow)
            {
                ApplyShadow();
                return;
            }
            float t = Mathf.Clamp01(age / duration);
            float grow = Mathf.Max(0.02f, t * t * (3f - 2f * t));
            float fillValue;
            float edgeValue;
            if (age < duration)
            {
                float pulse = Mathf.Sin(age * pulseSpeed * (1f + t)) * 0.5f + 0.5f;
                fillValue = fillAlpha * (0.55f + 0.45f * t) + pulse * 0.06f;
                edgeValue = edgeAlpha * (0.7f + 0.3f * pulse);
            }
            else if (age < duration + linger)
            {
                float pulse = Mathf.Sin(age * pulseSpeed * 2f) * 0.5f + 0.5f;
                fillValue = 0.45f + pulse * 0.15f;
                edgeValue = 1f;
                grow = 1f;
            }
            else
            {
                float after = age - duration - linger;
                float fade = after < flashTime ? 1f : Mathf.Clamp01(1f - (after - flashTime) / Mathf.Max(0.01f, fadeTime * 0.5f));
                fillValue = 0.75f * fade;
                edgeValue = fade;
                grow = 1f;
            }
            switch (shape)
            {
                case BossTelegraphShape.Line:
                    if (fill != null) fill.localScale = new Vector3(fill.localScale.x, 1f, length * grow);
                    break;
                default:
                    if (fill != null) fill.localScale = new Vector3(grow, 1f, grow);
                    break;
            }
            Paint(fillRenderers, fillValue, ref shownFill);
            Paint(edgeRenderers, edgeValue, ref shownEdge);
        }

        void ApplyShadow()
        {
            float t = Mathf.Clamp01(age / duration);
            float size = Mathf.Lerp(0.3f, 1f, t * t);
            float gone = age > duration ? 1f - Mathf.Clamp01((age - duration) / flashTime) : 1f;
            if (fill != null) fill.localScale = new Vector3(size, 1f, size);
            Paint(fillRenderers, Mathf.Lerp(0.25f, 0.72f, t) * gone, ref shownFill);
            Paint(edgeRenderers, 0f, ref shownEdge);
        }

        void ApplyHazard()
        {
            float fadeIn = Mathf.Clamp01(age / 0.25f);
            float fadeOut = Mathf.Clamp01((duration - age) / Mathf.Max(0.05f, fadeTime));
            float visible = Mathf.Min(fadeIn, fadeOut);
            float pulse = Mathf.Sin(age * 3.2f) * 0.5f + 0.5f;
            if (fill != null) fill.localScale = new Vector3(1f + pulse * 0.02f, 1f, 1f + pulse * 0.02f);
            Paint(fillRenderers, (hazardAlpha + pulse * 0.08f) * visible, ref shownFill);
            Paint(edgeRenderers, edgeAlpha * 0.8f * visible, ref shownEdge);
            if (particles == null) return;
            float rate = fadeOut < 1f ? particleRate * fadeOut : particleRate;
            if (rate == shownRate) return;
            shownRate = rate;
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = rate;
        }

        void Paint(Renderer[] renderers, float alpha, ref float shown)
        {
            if (renderers == null || renderers.Length == 0) return;
            alpha = Mathf.Clamp01(alpha);
            if (alpha == shown) return;
            shown = alpha;
            if (block == null) block = new MaterialPropertyBlock();
            block.SetColor(baseColorId, new Color(color.r, color.g, color.b, alpha));
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer target = renderers[i];
                if (target == null) continue;
                target.SetPropertyBlock(block);
            }
        }

        void CacheRenderers()
        {
            if (fillRenderers.Length > 0 || edgeRenderers.Length > 0) return;
            var fills = new List<Renderer>();
            var edges = new List<Renderer>();
            if (fill != null) fills.AddRange(fill.GetComponentsInChildren<Renderer>(true));
            if (edge != null) edges.AddRange(edge.GetComponentsInChildren<Renderer>(true));
            for (int i = 0; i < bars.Length; i++)
            {
                if (bars[i] != null) edges.AddRange(bars[i].GetComponentsInChildren<Renderer>(true));
            }
            fills.RemoveAll(item => item is ParticleSystemRenderer);
            edges.RemoveAll(item => item is ParticleSystemRenderer);
            fillRenderers = fills.ToArray();
            edgeRenderers = edges.ToArray();
        }

        static Mesh ConeFill(int degrees)
        {
            if (coneFills.TryGetValue(degrees, out Mesh cached) && cached != null) return cached;
            var kit = new MeshKit();
            int segments = Mathf.Clamp(degrees / 6, 4, 48);
            float half = degrees * 0.5f * Mathf.Deg2Rad;
            for (int i = 0; i < segments; i++)
            {
                Vector3 a = Arc(-half + 2f * half * i / segments, 1f);
                Vector3 b = Arc(-half + 2f * half * (i + 1) / segments, 1f);
                kit.TriangleFacing(Vector3.zero, a, b, Vector3.up, Swatch.White);
            }
            Mesh mesh = kit.ToMesh("ConeFill" + degrees);
            coneFills[degrees] = mesh;
            return mesh;
        }

        static Mesh ConeEdge(int degrees)
        {
            if (coneEdges.TryGetValue(degrees, out Mesh cached) && cached != null) return cached;
            var kit = new MeshKit();
            int segments = Mathf.Clamp(degrees / 4, 6, 72);
            float half = degrees * 0.5f * Mathf.Deg2Rad;
            const float inner = 0.965f;
            for (int i = 0; i < segments; i++)
            {
                float a0 = -half + 2f * half * i / segments;
                float a1 = -half + 2f * half * (i + 1) / segments;
                kit.QuadFacing(Arc(a0, inner), Arc(a1, inner), Arc(a1, 1f), Arc(a0, 1f), Vector3.up, Swatch.White);
            }
            Side(kit, -half);
            Side(kit, half);
            Mesh mesh = kit.ToMesh("ConeEdge" + degrees);
            coneEdges[degrees] = mesh;
            return mesh;
        }

        static void Side(MeshKit kit, float angle)
        {
            Vector3 tip = Arc(angle, 1f);
            Vector3 across = Vector3.Cross(Vector3.up, tip).normalized * 0.0175f;
            kit.QuadFacing(-across, across, tip + across, tip - across, Vector3.up, Swatch.White);
        }

        static Vector3 Arc(float angle, float radius) => new Vector3(Mathf.Sin(angle) * radius, 0f, Mathf.Cos(angle) * radius);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            coneFills.Clear();
            coneEdges.Clear();
            block = null;
        }
    }
}
