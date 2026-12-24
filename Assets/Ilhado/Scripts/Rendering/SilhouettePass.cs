using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RendererUtils;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    public sealed class SilhouettePass : ScriptableRenderPass
    {
        sealed class PassData
        {
            public RendererListHandle movers;
        }

        const int movers = Layers.playerMask | Layers.enemyMask | Layers.bossMask | Layers.vehicleMask | Layers.vehicleHullMask | Layers.itemMask | Layers.viewModelMask;

        static readonly int maskId = Shader.PropertyToID("_WxSilhouette");
        static readonly ShaderTagId[] tags = { new ShaderTagId("UniversalForward"), new ShaderTagId("UniversalForwardOnly"), new ShaderTagId("SRPDefaultUnlit") };

        public Shader shader;

        public SilhouettePass() => renderPassEvent = RenderPassEvent.AfterRenderingSkybox;

        public static void Clear() => Shader.SetGlobalTexture(maskId, Texture2D.blackTexture);

        public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
        {
            var resources = frame.Get<UniversalResourceData>();
            if (resources.isActiveTargetBackBuffer || !resources.activeDepthTexture.IsValid()) return;
            var camera = frame.Get<UniversalCameraData>();
            var rendering = frame.Get<UniversalRenderingData>();
            TextureDesc sheet = graph.GetTextureDesc(resources.activeColorTexture);
            sheet.name = "Silhuetas";
            sheet.format = GraphicsFormat.R8_UNorm;
            sheet.filterMode = FilterMode.Point;
            sheet.wrapMode = TextureWrapMode.Clamp;
            sheet.clearBuffer = true;
            sheet.clearColor = Color.clear;
            sheet.bindTextureMS = false;
            sheet.enableRandomWrite = false;
            TextureHandle mask = graph.CreateTexture(sheet);
            var list = new RendererListDesc(tags, rendering.cullResults, camera.camera) { layerMask = movers, renderQueueRange = RenderQueueRange.opaque, sortingCriteria = SortingCriteria.None, overrideShader = shader, overrideShaderPassIndex = 0 };
            using (IRasterRenderGraphBuilder builder = graph.AddRasterRenderPass<PassData>("Silhuetas", out PassData data))
            {
                data.movers = graph.CreateRendererList(list);
                builder.UseRendererList(data.movers);
                builder.SetRenderAttachment(mask, 0);
                builder.SetRenderAttachmentDepth(resources.activeDepthTexture, AccessFlags.Read);
                builder.SetGlobalTextureAfterPass(mask, maskId);
                builder.AllowPassCulling(false);
                builder.SetRenderFunc(static (PassData data, RasterGraphContext context) => context.cmd.DrawRendererList(data.movers));
            }
        }
    }
}
