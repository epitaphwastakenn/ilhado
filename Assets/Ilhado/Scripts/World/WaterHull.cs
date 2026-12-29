using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [DisallowMultipleComponent]
    public class WaterHull : MonoBehaviour
    {
        const int side = 2048;
        const float window = 144f;
        const float step = 12f;
        const float deepest = 8f;

        static readonly int maskId = Shader.PropertyToID("_SeaHull");
        static readonly int rectId = Shader.PropertyToID("_SeaHullRect");
        static readonly List<WaterHull> hulls = new List<WaterHull>();
        static RenderTexture mask;
        static CommandBuffer orders;
        static Vector4 rect;
        static bool stale;

        public Mesh shape;
        public Material lid;

        Matrix4x4 drawn;

        public static int count => hulls.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            hulls.Clear();
            mask = null;
            orders = null;
            rect = Vector4.zero;
            stale = false;
        }

        void OnEnable()
        {
            if (shape == null || lid == null || lid.passCount < 2) return;
            hulls.Add(this);
            drawn = transform.localToWorldMatrix;
            stale = true;
        }

        void OnDisable()
        {
            if (hulls.Remove(this)) stale = true;
        }

        public static void Drop()
        {
            if (mask != null) mask.Release();
            if (mask != null) Destroy(mask);
            mask = null;
            orders?.Release();
            orders = null;
            Shader.SetGlobalVector(rectId, Vector4.zero);
            rect = Vector4.zero;
        }

        public static void Draw(ScriptableRenderContext context, Camera view)
        {
            if (hulls.Count == 0 && mask == null || !WaterSurface.isReady) return;
            Vector3 eye = view.transform.position;
            float x = Mathf.Round(eye.x / step) * step - window * 0.5f;
            float z = Mathf.Round(eye.z / step) * step - window * 0.5f;
            for (int i = 0; i < hulls.Count; i++)
            {
                Matrix4x4 place = hulls[i].transform.localToWorldMatrix;
                if (place == hulls[i].drawn) continue;
                hulls[i].drawn = place;
                stale = true;
            }
            if (mask != null && !mask.IsCreated()) stale = true;
            if (!stale && x == rect.x && z == rect.y) return;
            if (mask == null) mask = new RenderTexture(side, side, 0, GraphicsFormat.R8G8_UNorm) { name = "Cascos", antiAliasing = 4, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            orders ??= new CommandBuffer { name = "Cascos na água" };
            stale = false;
            rect = new Vector4(x, z, 1f / window, deepest);
            orders.Clear();
            orders.SetGlobalVector(rectId, rect);
            orders.SetRenderTarget(mask);
            orders.ClearRenderTarget(false, true, Color.clear);
            for (int i = 0; i < hulls.Count; i++)
            {
                WaterHull hull = hulls[i];
                Vector3 center = hull.drawn.MultiplyPoint3x4(hull.shape.bounds.center);
                float reach = window * 0.5f + hull.shape.bounds.extents.magnitude;
                if (Mathf.Abs(center.x - x - window * 0.5f) < reach && Mathf.Abs(center.z - z - window * 0.5f) < reach) orders.DrawMesh(hull.shape, hull.drawn, hull.lid, 0, 1);
            }
            orders.SetGlobalTexture(maskId, mask);
            context.ExecuteCommandBuffer(orders);
        }
    }
}
