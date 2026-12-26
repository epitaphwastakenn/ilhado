using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    public sealed class CavernAirPass : ScriptableRenderPass
    {
        const int breath = 0;
        const int gap = 1;
        const int streak = 2;
        const int sum = 3;
        const int share = 4;

        static readonly int viewId = Shader.PropertyToID("_CavernView");
        static readonly int rayId = Shader.PropertyToID("_CavernRay");
        static readonly int rayShapeId = Shader.PropertyToID("_CavernRayShape");
        static readonly int rayStepId = Shader.PropertyToID("_CavernRayStep");
        static readonly int rayTintId = Shader.PropertyToID("_CavernRayTint");
        static readonly int rayMapId = Shader.PropertyToID("_CavernRayMap");

        sealed class PassData
        {
            public Material material;
            public TextureHandle map;
            public Vector4 view;
            public Vector4 ray;
            public Vector4 shape;
            public Vector4 step;
            public Vector4 tint;
            public int pass;
        }

        readonly PassData setup = new PassData();
        bool streaming;

        public CavernAirPass() => renderPassEvent = RenderPassEvent.AfterRenderingSkybox;

        public void Prepare(Material material, Camera view)
        {
            setup.material = material;
            ConfigureInput(ScriptableRenderPassInput.Depth);
            streaming = false;
            float power = GraphicsOptions.Look(GraphicsOptions.sky) >= 2 ? CavernSky.mood.rays : 0f;
            if (power <= 0.01f || Game.terrain == null) return;
            var body = new Vector3(0f, Game.terrain.seaLevel + CavernMood.veilHeight - 2f, 0f);
            Vector3 spot = view.WorldToViewportPoint(body);
            power *= Mathf.Clamp01(spot.z / 60f - 0.3f);
            float edge = Mathf.Clamp01(2f - 1.8f * Mathf.Max(Mathf.Abs(spot.x - 0.5f), Mathf.Abs(spot.y - 0.5f)));
            power *= edge;
            if (spot.z < 1f || power <= 0.004f) return;
            streaming = true;
            float tall = 62f / spot.z * view.projectionMatrix.m11 * 0.5f;
            setup.ray = new Vector4(0f, 0f, power, view.aspect);
            setup.shape = new Vector4(spot.z, tall * 0.62f, tall, 0f);
            setup.tint = CavernSky.GlowOf(Game.dayNight != null ? Game.dayNight.nightBlend : 0f);
        }

        public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
        {
            var resources = frame.Get<UniversalResourceData>();
            var camera = frame.Get<UniversalCameraData>();
            if (setup.material == null || resources.isActiveTargetBackBuffer || !resources.cameraDepthTexture.IsValid()) return;
            int width = Mathf.Max(1, camera.scaledWidth);
            int height = Mathf.Max(1, camera.scaledHeight);
            var full = new Vector4(1f / width, 1f / height, width, height);
            Draw(graph, "Ar da caverna", breath, full, resources.activeColorTexture, TextureHandle.nullHandle, resources.cameraDepthTexture, Vector4.zero);
            if (!streaming) return;
            int narrow = Mathf.Max(1, width / share);
            int low = Mathf.Max(1, height / share);
            var small = new Vector4(1f / narrow, 1f / low, narrow, low);
            TextureHandle first = Sheet(graph, "FeixesA", narrow, low);
            TextureHandle second = Sheet(graph, "FeixesB", narrow, low);
            Draw(graph, "Feixes fresta", gap, small, first, TextureHandle.nullHandle, resources.cameraDepthTexture, Vector4.zero);
            Draw(graph, "Feixes longos", streak, small, second, first, TextureHandle.nullHandle, new Vector4(0.62f, 0.95f, 0f, 0f));
            Draw(graph, "Feixes finos", streak, small, first, second, TextureHandle.nullHandle, new Vector4(0.11f, 0.98f, 0f, 0f));
            Draw(graph, "Feixes somados", sum, full, resources.activeColorTexture, first, TextureHandle.nullHandle, Vector4.zero);
        }

        static TextureHandle Sheet(RenderGraph graph, string name, int width, int height)
        {
            var descriptor = new TextureDesc(width, height) { name = name, format = GraphicsFormat.R16_SFloat, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, clearBuffer = false, msaaSamples = MSAASamples.None };
            return graph.CreateTexture(descriptor);
        }

        void Draw(RenderGraph graph, string name, int pass, Vector4 view, TextureHandle target, TextureHandle map, TextureHandle depth, Vector4 step)
        {
            using (IRasterRenderGraphBuilder builder = graph.AddRasterRenderPass<PassData>(name, out PassData data))
            {
                data.material = setup.material;
                data.map = map;
                data.view = view;
                data.ray = setup.ray;
                data.shape = setup.shape;
                data.tint = setup.tint;
                data.step = step;
                data.pass = pass;
                if (map.IsValid()) builder.UseTexture(map);
                if (depth.IsValid()) builder.UseTexture(depth);
                builder.SetRenderAttachment(target, 0);
                builder.AllowGlobalStateModification(true);
                builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
                {
                    RasterCommandBuffer commands = context.cmd;
                    commands.SetGlobalVector(viewId, data.view);
                    commands.SetGlobalVector(rayId, data.ray);
                    commands.SetGlobalVector(rayShapeId, data.shape);
                    commands.SetGlobalVector(rayStepId, data.step);
                    commands.SetGlobalVector(rayTintId, data.tint);
                    if (data.map.IsValid()) commands.SetGlobalTexture(rayMapId, data.map);
                    commands.DrawProcedural(Matrix4x4.identity, data.material, data.pass, MeshTopology.Triangles, 3);
                });
            }
        }
    }
}
