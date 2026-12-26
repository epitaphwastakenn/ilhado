using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class SceneryFeature : ScriptableRendererFeature
    {
        const int contactPass = 0;
        const int contactBlurPass = 1;
        const int contactApplyPass = 2;
        const int rayPass = 3;
        const int rayBlurPass = 4;
        const int rayApplyPass = 5;
        const int depthPass = 6;

        static readonly int contactShapeId = Shader.PropertyToID("_ContactShape");
        static readonly int contactTintId = Shader.PropertyToID("_ContactTint");
        static readonly int contactReachId = Shader.PropertyToID("_ContactReach");
        static readonly int rayShapeId = Shader.PropertyToID("_RayShape");
        static readonly int rayAirId = Shader.PropertyToID("_RayAir");
        static readonly int stepId = Shader.PropertyToID("_SceneryStep");
        static readonly int fineId = Shader.PropertyToID("_SceneryFine");
        static readonly int depthId = Shader.PropertyToID("_SceneryDepth");

        public Shader shader;
        public Shader silhouette;
        public Color contactTint = new Color(0.2f, 0.22f, 0.34f, 1f);
        public Vector2 contactReach = new Vector2(70f, 130f);
        public Vector4 contactMild = new Vector4(0.8f, 0f, 2.2f, 8f);
        public Vector4 contactHigh = new Vector4(1f, 0f, 2.9f, 12f);
        public Vector4 contactUltra = new Vector4(0.7f, 2.8f, 3f, 16f);
        public float rayReach = 150f;
        public int raySteps = 28;
        public float rayThickness = 0.011f;
        public float rayStrength = 0.7f;
        public Vector3 rayAir = new Vector3(0.55f, 0.9f, 0.06f);

        Material material;
        ContactPass contact;
        RayPass rays;
        SilhouettePass silhouettes;
        CavernAirPass cavern;

        public static SceneryFeature current { get; private set; }

        public override void Create()
        {
            current = this;
            contact = new ContactPass { renderPassEvent = RenderPassEvent.AfterRenderingOpaques };
            rays = new RayPass { renderPassEvent = RenderPassEvent.AfterRenderingTransparents };
            silhouettes = new SilhouettePass();
            cavern = new CavernAirPass();
        }

        protected override void Dispose(bool disposing)
        {
            CoreUtils.Destroy(material);
            material = null;
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (shader == null || !Application.isPlaying) return;
            Camera view = renderingData.cameraData.camera;
            if (renderingData.cameraData.cameraType != CameraType.Game || renderingData.cameraData.renderType != CameraRenderType.Base) return;
            if (view.clearFlags != CameraClearFlags.Skybox || view.orthographic) return;
            if (WeatherLook.dusting && silhouette != null)
            {
                silhouettes.shader = silhouette;
                renderer.EnqueuePass(silhouettes);
            }
            else SilhouettePass.Clear();
            if (CavernSky.active && CavernLibrary.instance != null && CavernLibrary.instance.air != null)
            {
                cavern.Prepare(CavernLibrary.instance.air, view);
                renderer.EnqueuePass(cavern);
            }
            if (material == null) material = CoreUtils.CreateEngineMaterial(shader);
            int level = GraphicsOptions.Look(GraphicsOptions.occlusion);
            if (level > 0)
            {
                material.SetVector(contactShapeId, level == 1 ? contactMild : level == 2 ? contactHigh : contactUltra);
                material.SetVector(contactTintId, contactTint);
                material.SetVector(contactReachId, contactReach);
                contact.Prepare(material, level == 3 ? 1 : 2);
                renderer.EnqueuePass(contact);
            }
            float strength = GraphicsOptions.Look(GraphicsOptions.sky) >= 2 ? SunShare(view) : 0f;
            if (strength <= 0.001f) return;
            bool longest = GraphicsOptions.sky.value == 3;
            material.SetVector(rayShapeId, new Vector4(Mathf.Min(longest ? rayReach : rayReach * 0.6f, UniversalRenderPipeline.asset.shadowDistance * 0.95f), longest ? raySteps : raySteps / 2, rayThickness, rayStrength * strength));
            material.SetVector(rayAirId, new Vector4(WaterSurface.isReady ? WaterSurface.level : 0f, rayAir.x, rayAir.y, rayAir.z));
            rays.Prepare(material);
            renderer.EnqueuePass(rays);
        }

        static float SunShare(Camera view)
        {
            Light sun = RenderSettings.sun;
            if (sun == null || !sun.isActiveAndEnabled || sun.intensity < 0.05f || Game.terrain != null && Game.terrain.hasCeiling) return 0f;
            Vector3 eye = view.transform.position;
            if (WaterSurface.isReady && WaterSurface.HeightAt(eye) > eye.y) return 0f;
            float height = -sun.transform.forward.y;
            return Mathf.Lerp(1f, 0.55f, Mathf.Clamp01((height - 0.25f) / 0.55f));
        }

        sealed class SharedDepth : ContextItem
        {
            public TextureHandle half;

            public override void Reset() => half = TextureHandle.nullHandle;
        }

        static TextureHandle Eyes(RenderGraph graph, ContextContainer frame, Material material, int divide)
        {
            SharedDepth shared = frame.GetOrCreate<SharedDepth>();
            if (divide == 2 && shared.half.IsValid()) return shared.half;
            var resources = frame.Get<UniversalResourceData>();
            TextureHandle eyes = Sheet(graph, frame.Get<UniversalCameraData>(), "Profundidade", divide, GraphicsFormat.R32_SFloat);
            Draw(graph, "Profundidade", new PassData { material = material, pass = depthPass, step = new Vector4(divide, 0f, 0f, 0f) }, eyes, resources.cameraDepthTexture, TextureHandle.nullHandle, false);
            if (divide == 2) shared.half = eyes;
            return eyes;
        }

        sealed class PassData
        {
            public Material material;
            public TextureHandle source;
            public TextureHandle eyes;
            public Vector4 step;
            public int pass;
        }

        static TextureHandle Sheet(RenderGraph graph, UniversalCameraData camera, string name, int divide, GraphicsFormat format)
        {
            var descriptor = new TextureDesc(Mathf.Max(1, camera.scaledWidth / divide), Mathf.Max(1, camera.scaledHeight / divide)) { name = name, format = format, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, clearBuffer = false, msaaSamples = MSAASamples.None };
            return graph.CreateTexture(descriptor);
        }

        static void Draw(RenderGraph graph, string name, PassData setup, TextureHandle target, TextureHandle depth, TextureHandle eyes, bool globals)
        {
            using (IRasterRenderGraphBuilder builder = graph.AddRasterRenderPass<PassData>(name, out PassData data))
            {
                data.material = setup.material;
                data.source = setup.source;
                data.step = setup.step;
                data.pass = setup.pass;
                data.eyes = eyes;
                if (setup.source.IsValid()) builder.UseTexture(setup.source);
                if (depth.IsValid()) builder.UseTexture(depth);
                if (eyes.IsValid()) builder.UseTexture(eyes);
                if (globals) builder.UseAllGlobalTextures(true);
                builder.SetRenderAttachment(target, 0);
                builder.AllowGlobalStateModification(true);
                builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
                {
                    context.cmd.SetGlobalVector(stepId, data.step);
                    if (data.eyes.IsValid()) context.cmd.SetGlobalTexture(depthId, data.eyes);
                    if (data.source.IsValid()) Blitter.BlitTexture(context.cmd, data.source, new Vector4(1f, 1f, 0f, 0f), data.material, data.pass);
                    else Blitter.BlitTexture(context.cmd, new Vector4(1f, 1f, 0f, 0f), data.material, data.pass);
                });
            }
        }

        sealed class ContactPass : ScriptableRenderPass
        {
            readonly PassData setup = new PassData();
            int share = 2;

            public void Prepare(Material source, int divide)
            {
                setup.material = source;
                share = divide;
                source.SetVector(fineId, new Vector4(divide == 1 ? 1f : 0f, 0f, 0f, 0f));
                ConfigureInput(ScriptableRenderPassInput.Depth);
            }

            public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
            {
                var resources = frame.Get<UniversalResourceData>();
                var camera = frame.Get<UniversalCameraData>();
                if (resources.isActiveTargetBackBuffer || !resources.cameraDepthTexture.IsValid()) return;
                float x = 1f / Mathf.Max(1, camera.scaledWidth / share);
                float y = 1f / Mathf.Max(1, camera.scaledHeight / share);
                TextureHandle eyes = Eyes(graph, frame, setup.material, share);
                TextureHandle first = Sheet(graph, camera, "ContatoA", share, GraphicsFormat.R8_UNorm);
                TextureHandle second = Sheet(graph, camera, "ContatoB", share, GraphicsFormat.R8_UNorm);
                Step(graph, "Contato", contactPass, TextureHandle.nullHandle, first, TextureHandle.nullHandle, eyes, new Vector4(x, y, 0f, 0f));
                Step(graph, "Contato borrado X", contactBlurPass, first, second, TextureHandle.nullHandle, eyes, new Vector4(x, y, x, 0f));
                Step(graph, "Contato borrado Y", contactBlurPass, second, first, TextureHandle.nullHandle, eyes, new Vector4(x, y, 0f, y));
                Step(graph, "Contato aplicado", contactApplyPass, first, resources.activeColorTexture, resources.cameraDepthTexture, eyes, new Vector4(x, y, 0f, 0f));
            }

            void Step(RenderGraph graph, string name, int pass, TextureHandle source, TextureHandle target, TextureHandle depth, TextureHandle eyes, Vector4 step)
            {
                setup.pass = pass;
                setup.source = source;
                setup.step = step;
                Draw(graph, name, setup, target, depth, eyes, false);
            }
        }

        sealed class RayPass : ScriptableRenderPass
        {
            const int share = 2;

            readonly PassData setup = new PassData();

            public void Prepare(Material source)
            {
                setup.material = source;
                ConfigureInput(ScriptableRenderPassInput.Depth);
            }

            public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
            {
                var resources = frame.Get<UniversalResourceData>();
                var camera = frame.Get<UniversalCameraData>();
                if (resources.isActiveTargetBackBuffer || !resources.cameraDepthTexture.IsValid()) return;
                float x = 1f / Mathf.Max(1, camera.scaledWidth);
                float y = 1f / Mathf.Max(1, camera.scaledHeight);
                float wide = 1f / Mathf.Max(1, camera.scaledWidth / share);
                float tall = 1f / Mathf.Max(1, camera.scaledHeight / share);
                TextureHandle eyes = Eyes(graph, frame, setup.material, share);
                TextureHandle first = Sheet(graph, camera, "RaiosA", share, GraphicsFormat.B10G11R11_UFloatPack32);
                TextureHandle second = Sheet(graph, camera, "RaiosB", share, GraphicsFormat.B10G11R11_UFloatPack32);
                Step(graph, "Raios", rayPass, TextureHandle.nullHandle, first, resources.cameraDepthTexture, TextureHandle.nullHandle, new Vector4(x, y, wide, tall), true);
                Step(graph, "Raios borrados X", rayBlurPass, first, second, TextureHandle.nullHandle, eyes, new Vector4(x, y, wide, 0f), false);
                Step(graph, "Raios borrados Y", rayBlurPass, second, first, TextureHandle.nullHandle, eyes, new Vector4(x, y, 0f, tall), false);
                Step(graph, "Raios aplicados", rayApplyPass, first, resources.activeColorTexture, resources.cameraDepthTexture, eyes, new Vector4(x, y, wide, tall), false);
            }

            void Step(RenderGraph graph, string name, int pass, TextureHandle source, TextureHandle target, TextureHandle depth, TextureHandle eyes, Vector4 step, bool globals)
            {
                setup.pass = pass;
                setup.source = source;
                setup.step = step;
                Draw(graph, name, setup, target, depth, eyes, globals);
            }
        }
    }
}
