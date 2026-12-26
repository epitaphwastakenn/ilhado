using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class FuelGauge : MonoBehaviour
    {
        const Swatch drained = Swatch.VisorGlass;

        static readonly Mesh[] windows = new Mesh[2];
        static readonly Mesh[] streams = new Mesh[2];

        MeshRenderer host;
        MeshFilter windowFilter;
        MeshRenderer window;
        MeshFilter streamFilter;
        MeshRenderer stream;
        ItemDefinition item;
        FuelCanShape shape;
        float shown = -1f;
        float flow;

        public static void Show(ref FuelGauge gauge, MeshRenderer host, ItemDefinition item, float left01)
        {
            bool can = host != null && FuelCan.Is(item);
            if (gauge == null)
            {
                if (!can) return;
                gauge = Make(host);
            }
            if (gauge.gameObject.activeSelf != can) gauge.gameObject.SetActive(can);
            if (!can)
            {
                gauge.item = null;
                return;
            }
            gauge.Bind(item);
            gauge.Level(left01);
            gauge.Mirror();
        }

        static FuelGauge Make(MeshRenderer host)
        {
            var holder = new GameObject("Nivel") { layer = host.gameObject.layer };
            holder.transform.SetParent(host.transform, false);
            var gauge = holder.AddComponent<FuelGauge>();
            gauge.host = host;
            gauge.window = Part(holder.transform, "Vazio", out gauge.windowFilter);
            gauge.stream = Part(holder.transform, "Fio", out gauge.streamFilter);
            gauge.stream.enabled = false;
            return gauge;
        }

        static MeshRenderer Part(Transform parent, string name, out MeshFilter filter)
        {
            var part = new GameObject(name) { layer = parent.gameObject.layer };
            part.transform.SetParent(parent, false);
            filter = part.AddComponent<MeshFilter>();
            var renderer = part.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return renderer;
        }

        void Bind(ItemDefinition next)
        {
            if (item == next) return;
            item = next;
            shape = FuelCan.ShapeOf(next);
            shown = -1f;
            int kind = shape.twoHands ? 1 : 0;
            if (windows[kind] == null) windows[kind] = WindowMesh(shape);
            if (streams[kind] == null) streams[kind] = StreamMesh(shape);
            windowFilter.sharedMesh = windows[kind];
            streamFilter.sharedMesh = streams[kind];
            window.sharedMaterial = next.material;
            stream.sharedMaterial = next.material;
            window.renderingLayerMask = host.renderingLayerMask;
            stream.renderingLayerMask = host.renderingLayerMask;
        }

        void Level(float left01)
        {
            if (Mathf.Abs(left01 - shown) < 0.0005f) return;
            shown = left01;
            window.transform.localPosition = new Vector3(0f, shape.windowTop.y, 0f);
            window.transform.localScale = new Vector3(1f, Mathf.Max(0.0001f, (1f - left01) * shape.windowSize.y), 1f);
        }

        void Mirror()
        {
            bool seen = host.enabled && host.shadowCastingMode != ShadowCastingMode.ShadowsOnly;
            bool partial = seen && shown < 0.999f;
            if (window.enabled != partial) window.enabled = partial;
            if (!seen && stream.enabled) stream.enabled = false;
        }

        public void Pour(bool pouring, float dt)
        {
            flow = Mathf.MoveTowards(flow, pouring && shown > 0.001f ? 1f : 0f, dt * 5f);
            bool seen = flow > 0.01f && host.enabled && host.shadowCastingMode != ShadowCastingMode.ShadowsOnly;
            if (stream.enabled != seen) stream.enabled = seen;
            if (!seen) return;
            Transform point = stream.transform;
            Vector3 spout = transform.TransformPoint(shape.spout);
            Vector3 way = transform.TransformDirection(new Vector3(shape.spout.x, 0f, 0f)).normalized;
            Vector3 fall = (Vector3.down + way * 0.28f).normalized;
            point.SetPositionAndRotation(spout, Quaternion.FromToRotation(Vector3.down, fall));
            float wobble = 1f + 0.16f * Mathf.Sin(Time.time * 31f) + 0.1f * Mathf.Sin(Time.time * 47f);
            point.localScale = new Vector3(flow * wobble, flow * 0.62f, flow * (2f - wobble));
        }

        static Mesh WindowMesh(FuelCanShape shape)
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(shape.facing ? shape.windowTop.x * side : shape.windowTop.x, -0.5f, shape.windowTop.z * side), new Vector3(shape.windowSize.x, 1f, shape.windowSize.z), drained);
            return kit.ToMesh("NivelVazio");
        }

        static Mesh StreamMesh(FuelCanShape shape)
        {
            var kit = new MeshKit();
            float wide = shape.twoHands ? 0.024f : 0.015f;
            const int rings = 5;
            const int sides = 7;
            Vector3 At(int ring, int side)
            {
                float t = ring / (float)rings;
                float angle = (side + t * 1.7f) / sides * Mathf.PI * 2f;
                float radius = wide * Mathf.Lerp(1f, 0.55f, t) * (1f + 0.18f * Mathf.Sin(t * 14f));
                return new Vector3(Mathf.Cos(angle) * radius, -t, Mathf.Sin(angle) * radius);
            }
            for (int ring = 0; ring < rings; ring++)
            {
                for (int side = 0; side < sides; side++) kit.QuadAround(At(ring, side), At(ring, side + 1), At(ring + 1, side + 1), At(ring + 1, side), new Vector3(0f, -(ring + 0.5f) / rings, 0f), shape.fluid);
            }
            return kit.ToMesh("FioDeGasolina");
        }
    }
}
