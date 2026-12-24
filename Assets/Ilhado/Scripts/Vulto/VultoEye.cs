using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class VultoEye
    {
        public const int poseLimit = 40;
        const int shapeSlot = poseLimit;
        const int slotCount = poseLimit + 1;
        const int batchCount = 4;
        const int tallest = 540;
        const int widest = 960;
        const int grain = 32;
        const int waitFrames = 4;
        const float edge = 0.97f;

        static readonly int seenId = Shader.PropertyToID("_VultoSeen");
        static readonly int posesId = Shader.PropertyToID("_VultoPoses");
        static readonly int leansId = Shader.PropertyToID("_VultoLeans");
        static readonly int marginId = Shader.PropertyToID("_VultoMargin");
        static readonly int slotId = Shader.PropertyToID("_VultoSlot");
        static readonly int eyeId = Shader.PropertyToID("_WorldSpaceCameraPos");

        sealed class Batch
        {
            public readonly Vector4[] poses = new Vector4[poseLimit];
            public readonly Vector4[] leans = new Vector4[poseLimit];
            public readonly bool[] framed = new bool[poseLimit];
            public readonly uint[] counts = new uint[slotCount * 2];
            public readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
            public System.Action<AsyncGPUReadbackRequest> landed;
            public GraphicsBuffer buffer;
            public int poseCount;
            public float margin;
            public VultoActor shape;
            public int ticket;
            public bool busy;
            public bool ready;
            public bool failed;
            public bool queued;
            public bool drawn;
            public bool shaped;
            public int asked;
            public Vector3 eye;
            public Quaternion look;
            public Camera view;
            public float fov;
            public float aspect;
            public float far;
            public int width;
            public int height;
        }

        readonly Batch[] batches = new Batch[batchCount];
        readonly uint[] zeros = new uint[slotCount * 2];
        readonly CountPass pass = new CountPass();
        Material material;
        Mesh hull;
        Camera side;
        RTHandle sheet;
        RTHandle depths;
        ShaderTagId depthTag;
        int lastTicket;

        public float recline;

        public bool isAlive => material != null;
        internal static bool kept;
        internal RTHandle inner => depths;
        internal int crowded;
        internal int blank;
        internal int broken;
        public int askCount { get; private set; }
        internal int drawCount { get; private set; }

        public bool Open()
        {
            if (material != null) return true;
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || !SystemInfo.supportsComputeShaders || !SystemInfo.supportsAsyncGPUReadback) return false;
            var shader = Resources.Load<Shader>("VultoEye");
            if (shader == null || !shader.isSupported) return false;
            material = CoreUtils.CreateEngineMaterial(shader);
            hull = BuildHull();
            depthTag = new ShaderTagId("DepthOnly");
            for (int i = 0; i < batchCount; i++)
            {
                var batch = new Batch { buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, slotCount * 2, 4) };
                batch.landed = request => Land(batch, request);
                batches[i] = batch;
            }
            var holder = new GameObject("Lente") { hideFlags = HideFlags.HideInHierarchy };
            Object.DontDestroyOnLoad(holder);
            side = holder.AddComponent<Camera>();
            side.enabled = false;
            sheet = RTHandles.Alloc(widest, tallest, GraphicsFormat.R8_UNorm, name: "Lente");
            depths = RTHandles.Alloc(widest, tallest, GraphicsFormat.D32_SFloat, name: "LenteFundo");
            RenderPipelineManager.beginCameraRendering += OnBegin;
            RenderPipelineManager.endCameraRendering += OnEnd;
            return true;
        }

        public void Close()
        {
            RenderPipelineManager.beginCameraRendering -= OnBegin;
            RenderPipelineManager.endCameraRendering -= OnEnd;
            pass.batch = null;
            AsyncGPUReadback.WaitAllRequests();
            for (int i = 0; i < batchCount; i++)
            {
                if (batches[i] == null) continue;
                batches[i].buffer.Dispose();
                batches[i] = null;
            }
            if (side != null) Object.Destroy(side.gameObject);
            sheet?.Release();
            depths?.Release();
            if (hull != null) Object.Destroy(hull);
            CoreUtils.Destroy(material);
            material = null;
            sheet = null;
            depths = null;
            side = null;
        }

        public int Ask(
            Camera view,
            Vector3 aim,
            List<Vector3> feet,
            int first,
            int count,
            float margin,
            VultoActor shape,
            float reach,
            float size = 1f,
            Vector3 shift = default,
            float sharp = 1f)
        {
            if (material == null || view == null) return 0;
            Batch batch = null;
            for (int i = 0; i < batchCount && batch == null; i++)
            {
                if (!batches[i].busy) batch = batches[i];
            }
            if (batch == null)
            {
                crowded++;
                return 0;
            }
            count = Mathf.Min(count, poseLimit);
            Frame(batch, view, aim, reach, shift, feet, first, count, margin, shape != null, size, sharp);
            for (int i = 0; i < count; i++)
            {
                Vector3 spot = feet[first + i];
                batch.poses[i] = new Vector4(spot.x, spot.y, spot.z, size);
                batch.leans[i] = Lean(batch.eye, spot, recline);
            }
            batch.poseCount = count;
            batch.margin = margin;
            batch.shape = shape;
            batch.shaped = shape != null;
            batch.ticket = ++lastTicket;
            batch.asked = Time.frameCount;
            batch.busy = true;
            batch.queued = true;
            batch.ready = false;
            batch.failed = false;
            batch.drawn = false;
            batch.buffer.SetData(zeros);
            batch.block.SetVectorArray(posesId, batch.poses);
            batch.block.SetVectorArray(leansId, batch.leans);
            batch.block.SetFloat(marginId, margin);
            askCount++;
            return batch.ticket;
        }

        public bool Ready(int ticket)
        {
            Batch batch = Find(ticket);
            if (batch != null && batch.queued && Time.frameCount > batch.asked + waitFrames) Skip(batch);
            return batch == null || batch.ready;
        }

        public float shapeShare { get; private set; }

        public bool Take(int ticket, float[] shares, int[] pixels, out int shapePixels, out Vector3 eye)
        {
            shapePixels = -1;
            shapeShare = 0f;
            eye = Vector3.zero;
            Batch batch = Find(ticket);
            if (batch == null || !batch.ready) return false;
            eye = batch.eye;
            bool good = !batch.failed;
            if (!good) broken++;
            if (good)
            {
                for (int i = 0; i < batch.poseCount; i++)
                {
                    uint whole = batch.counts[i * 2 + 1];
                    bool known = batch.framed[i] && whole > 0;
                    pixels[i] = known ? (int)batch.counts[i * 2] : -1;
                    shares[i] = known ? batch.counts[i * 2] / (float)whole : -1f;
                }
                uint outline = batch.counts[shapeSlot * 2 + 1];
                if (outline > 0)
                {
                    shapePixels = (int)batch.counts[shapeSlot * 2];
                    shapeShare = shapePixels / (float)outline;
                }
            }
            batch.busy = false;
            batch.ready = false;
            return good;
        }

        public void Drop(int ticket)
        {
            Batch batch = Find(ticket);
            if (batch == null) return;
            batch.ticket = -1;
            batch.shape = null;
            if (!batch.ready && !(batch.queued && batch.shaped)) return;
            batch.busy = false;
            batch.queued = false;
        }

        Batch Find(int ticket)
        {
            if (ticket <= 0) return null;
            for (int i = 0; i < batchCount; i++)
            {
                if (batches[i] != null && batches[i].busy && batches[i].ticket == ticket) return batches[i];
            }
            return null;
        }

        static void Land(Batch batch, AsyncGPUReadbackRequest request)
        {
            batch.failed = request.hasError;
            if (!request.hasError) request.GetData<uint>().CopyTo(batch.counts);
            batch.ready = true;
            if (batch.ticket < 0) batch.busy = false;
        }

        void Skip(Batch batch)
        {
            blank++;
            batch.queued = false;
            batch.failed = true;
            batch.ready = true;
            batch.shape = null;
            if (batch.ticket < 0) batch.busy = false;
        }

        static void Frame(
            Batch batch,
            Camera view,
            Vector3 aim,
            float reach,
            Vector3 shift,
            List<Vector3> feet,
            int first,
            int count,
            float margin,
            bool shaped,
            float size,
            float sharp)
        {
            Vector3 eye = view.transform.position + shift;
            Vector3 way = aim - eye;
            Quaternion look = way.sqrMagnitude > 0.01f ? Quaternion.LookRotation(way) : view.transform.rotation;
            Quaternion back = Quaternion.Inverse(look);
            float tall = Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float wide = tall * view.aspect;
            float dense = Mathf.Min(tallest, view.pixelHeight) * 0.5f / tall * sharp;
            float near = view.nearClipPlane;
            float far = Mathf.Min(view.farClipPlane, reach);
            float across = 0f;
            float upward = 0f;
            for (int i = 0; i < count; i++)
            {
                Vector3 low = back * (feet[first + i] - eye);
                Vector3 high = back * (feet[first + i] + Vector3.up * (2.15f * size) - eye);
                batch.framed[i] = Inside(low, wide, tall, near, far) && Inside(high, wide, tall, near, far);
                if (!batch.framed[i]) continue;
                Spread(low, 0.85f * size + margin, ref across, ref upward);
                Spread(high, 0.85f * size + margin, ref across, ref upward);
            }
            for (int i = 0; shaped && i < feet.Count; i++) Spread(back * (feet[i] - eye), 0.3f + margin, ref across, ref upward);
            batch.width = Sized(across, wide, dense, widest);
            batch.height = Sized(upward, tall, dense, tallest);
            batch.fov = Mathf.Atan(batch.height * 0.5f / dense) * 2f * Mathf.Rad2Deg;
            batch.aspect = batch.width / (float)batch.height;
            batch.far = far;
            batch.eye = eye;
            batch.look = look;
            batch.view = view;
        }

        static int Sized(float half, float limit, float dense, int most) => Mathf.Clamp(Mathf.CeilToInt(Mathf.Min(half, limit) * 2f * dense / grain) * grain, grain, most / grain * grain);

        static void Spread(Vector3 local, float radius, ref float across, ref float upward)
        {
            float depth = Mathf.Max(0.3f, local.z - radius);
            across = Mathf.Max(across, (Mathf.Abs(local.x) + radius) / depth);
            upward = Mathf.Max(upward, (Mathf.Abs(local.y) + radius) / depth);
        }

        static bool Inside(Vector3 local, float wide, float tall, float near, float far)
        {
            const float share = edge * 2f - 1f;
            return local.z > near && local.z < far && Mathf.Abs(local.x) < local.z * wide * share && Mathf.Abs(local.y) < local.z * tall * share;
        }

        static Vector4 Lean(Vector3 eye, Vector3 spot, float least)
        {
            Vector3 way = eye - spot - Vector3.up * 1.78f;
            float flat = new Vector2(way.x, way.z).magnitude;
            if (flat < 0.01f) return new Vector4(0f, 1f, 0f, 0f);
            float pitch = Mathf.Atan2(way.y, flat) * Mathf.Rad2Deg;
            float tilt = Mathf.Max(Mathf.Clamp((pitch - 1f) * 0.93f, 0f, 48f), Mathf.Clamp((-pitch - 6f) * 0.5f, 0f, 9f));
            return new Vector4(way.x / flat, way.z / flat, Mathf.Max(tilt, least) * Mathf.Deg2Rad, 0f);
        }

        void OnBegin(ScriptableRenderContext context, Camera view)
        {
            if (pass.batch != null) return;
            Batch next = null;
            for (int i = 0; i < batchCount; i++)
            {
                Batch batch = batches[i];
                if (batch == null || !batch.queued || batch.view != view) continue;
                if (batch.shaped && batch.shape == null)
                {
                    Skip(batch);
                    continue;
                }
                if (next == null || batch.asked < next.asked) next = batch;
            }
            if (next == null) return;
            side.transform.SetPositionAndRotation(next.eye, next.look);
            side.fieldOfView = next.fov;
            side.aspect = next.aspect;
            side.nearClipPlane = view.nearClipPlane;
            side.farClipPlane = next.far;
            side.cullingMask = view.cullingMask;
            if (!side.TryGetCullingParameters(out ScriptableCullingParameters cull)) return;
            LODParameters detail = cull.lodParameters;
            detail.fieldOfView = view.fieldOfView;
            detail.cameraPixelHeight = view.pixelHeight;
            cull.lodParameters = detail;
            cull.cullingOptions = CullingOptions.None;
            pass.culled = context.Cull(ref cull);
            pass.batch = next;
            pass.material = material;
            pass.hull = hull;
            pass.tag = depthTag;
            pass.sheet = sheet;
            pass.depths = depths;
            pass.look = side.worldToCameraMatrix;
            pass.lens = GL.GetGPUProjectionMatrix(side.projectionMatrix, true);
            pass.order = new SortingSettings(side) { criteria = SortingCriteria.CommonOpaque };
            pass.mask = view.cullingMask;
            view.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(pass);
        }

        void OnEnd(ScriptableRenderContext context, Camera view)
        {
            Batch batch = pass.batch;
            if (batch == null || batch.view != view) return;
            pass.batch = null;
            if (!batch.drawn) return;
            batch.queued = false;
            batch.shape = null;
            drawCount++;
            AsyncGPUReadback.Request(batch.buffer, batch.landed);
        }

        static Mesh BuildHull()
        {
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var parts = new List<Vector2>();
            var triangles = new List<int>();
            Lathe(new[] { new Vector2(0f, 0f), new Vector2(0.3f, 0f), new Vector2(0.36f, 0.9f), new Vector2(0.34f, 1.55f), new Vector2(0.2f, 1.9f), new Vector2(0f, 1.92f) }, 0f, points, normals, parts, triangles);
            Lathe(new[] { new Vector2(0f, 1.8f), new Vector2(0.72f, 1.8f), new Vector2(0.74f, 1.92f), new Vector2(0.45f, 2.08f), new Vector2(0f, 2.16f) }, 1f, points, normals, parts, triangles);
            var mesh = new Mesh { name = "Lente" };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, parts);
            mesh.SetTriangles(triangles, 0);
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 4000f);
            mesh.UploadMeshData(true);
            return mesh;
        }

        static void Lathe(Vector2[] profile, float part, List<Vector3> points, List<Vector3> normals, List<Vector2> parts, List<int> triangles)
        {
            const int sides = 14;
            int first = points.Count;
            float low = profile[0].y;
            float high = profile[profile.Length - 1].y;
            var middle = new Vector3(0f, (low + high) * 0.5f, 0f);
            for (int i = 0; i < profile.Length; i++)
            {
                for (int k = 0; k < sides; k++)
                {
                    float angle = k * Mathf.PI * 2f / sides;
                    var point = new Vector3(Mathf.Sin(angle) * profile[i].x, profile[i].y, Mathf.Cos(angle) * profile[i].x);
                    points.Add(point);
                    Vector3 away = point - middle;
                    away.y *= part > 0.5f ? 3f : 0.3f;
                    normals.Add(away.sqrMagnitude > 0.0001f ? away.normalized : Vector3.up);
                    parts.Add(new Vector2(part, 0f));
                }
            }
            for (int i = 0; i < profile.Length - 1; i++)
            {
                for (int k = 0; k < sides; k++)
                {
                    int a = first + i * sides + k;
                    int b = first + i * sides + (k + 1) % sides;
                    int c = a + sides;
                    int d = b + sides;
                    triangles.Add(a);
                    triangles.Add(b);
                    triangles.Add(d);
                    triangles.Add(a);
                    triangles.Add(d);
                    triangles.Add(c);
                }
            }
        }

        sealed class PassData
        {
            public Batch batch;
            public Material material;
            public Mesh hull;
            public BufferHandle seen;
            public RendererListHandle scene;
            public Matrix4x4 look;
            public Matrix4x4 lens;
            public Matrix4x4 mainLook;
            public Matrix4x4 mainLens;
            public Vector4 mainEye;
        }

        sealed class CountPass : ScriptableRenderPass
        {
            public Batch batch;
            public Material material;
            public Mesh hull;
            public RTHandle sheet;
            public RTHandle depths;
            public CullingResults culled;
            public SortingSettings order;
            public Matrix4x4 look;
            public Matrix4x4 lens;
            public int mask;
            public ShaderTagId tag;

            public CountPass() => renderPassEvent = RenderPassEvent.AfterRendering;

            public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
            {
                if (batch == null) return;
                var camera = frame.Get<UniversalCameraData>();
                var fresh = new ImportResourceParams { clearOnFirstUse = true, clearColor = Color.clear, discardOnLastUse = !kept };
                var drawing = new DrawingSettings(tag, order) { perObjectData = PerObjectData.None, enableInstancing = true };
                var filter = new FilteringSettings(RenderQueueRange.opaque, mask);
                using (IRasterRenderGraphBuilder builder = graph.AddRasterRenderPass<PassData>("Lente", out PassData data))
                {
                    data.batch = batch;
                    data.material = material;
                    data.hull = hull;
                    data.look = look;
                    data.lens = lens;
                    data.mainLook = camera.GetViewMatrix();
                    data.mainLens = GL.GetGPUProjectionMatrix(camera.GetProjectionMatrix(), true);
                    data.mainEye = camera.worldSpaceCameraPos;
                    data.seen = graph.ImportBuffer(batch.buffer);
                    data.scene = graph.CreateRendererList(new RendererListParams(culled, drawing, filter));
                    builder.UseRendererList(data.scene);
                    builder.SetRenderAttachment(graph.ImportTexture(sheet, fresh), 0);
                    builder.SetRenderAttachmentDepth(graph.ImportTexture(depths, fresh), AccessFlags.Write);
                    builder.UseBufferRandomAccess(data.seen, 1, AccessFlags.ReadWrite);
                    builder.AllowGlobalStateModification(true);
                    builder.AllowPassCulling(false);
                    builder.SetRenderFunc(static (PassData data, RasterGraphContext context) => Draw(data, context.cmd));
                }
                batch.drawn = true;
            }

            static void Draw(PassData data, RasterCommandBuffer commands)
            {
                Batch batch = data.batch;
                commands.SetViewport(new Rect(0f, 0f, batch.width, batch.height));
                RenderingUtils.SetViewAndProjectionMatrices(commands, data.look, data.lens, false);
                commands.SetGlobalVector(eyeId, batch.eye);
                commands.DrawRendererList(data.scene);
                if (batch.poseCount > 0)
                {
                    commands.DrawMeshInstancedProcedural(data.hull, 0, data.material, 0, batch.poseCount, batch.block);
                    commands.DrawMeshInstancedProcedural(data.hull, 0, data.material, 1, batch.poseCount, batch.block);
                }
                if (batch.shape != null && batch.shape.skins != null)
                {
                    commands.SetGlobalInt(slotId, shapeSlot);
                    commands.SetGlobalFloat(marginId, batch.margin);
                    Renderer[] skins = batch.shape.skins;
                    for (int i = 0; i < skins.Length; i++)
                    {
                        commands.DrawRenderer(skins[i], data.material, 0, 2);
                        commands.DrawRenderer(skins[i], data.material, 0, 3);
                    }
                }
                RenderingUtils.SetViewAndProjectionMatrices(commands, data.mainLook, data.mainLens, false);
                commands.SetGlobalVector(eyeId, data.mainEye);
            }
        }
    }
}
