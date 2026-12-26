using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Ilhado
{
    internal sealed class VultoStage
    {
        public struct Doorway
        {
            public Vector3 corner;
            public Vector3 along;
            public Vector3 normal;
            public float width;
            public float height;
            public float open;
            public float power;
        }

        const int depthWidth = 480;
        const int depthHeight = 270;
        const float farthest = 180f;

        static readonly int imageId = Shader.PropertyToID("_BreakImage");
        static readonly int depthId = Shader.PropertyToID("_BreakDepth");
        static readonly int eyeId = Shader.PropertyToID("_BreakEye");
        static readonly int lowId = Shader.PropertyToID("_BreakLow");
        static readonly int rightId = Shader.PropertyToID("_BreakRight");
        static readonly int upId = Shader.PropertyToID("_BreakUp");
        static readonly int heartId = Shader.PropertyToID("_BreakHeart");
        static readonly int axisId = Shader.PropertyToID("_BreakAxis");
        static readonly int timeId = Shader.PropertyToID("_BreakTime");
        static readonly int plateId = Shader.PropertyToID("_BreakPlate");
        static readonly int shardId = Shader.PropertyToID("_BreakShard");
        static readonly int bodyId = Shader.PropertyToID("_BreakBody");
        static readonly int reachId = Shader.PropertyToID("_BreakReach");
        static readonly int lightId = Shader.PropertyToID("_BreakLight");

        static readonly int floorId = Shader.PropertyToID("_VoidFloor");
        static readonly int beamId = Shader.PropertyToID("_VoidBeam");
        static readonly int sourceId = Shader.PropertyToID("_VoidSource");
        static readonly int haloId = Shader.PropertyToID("_VoidHalo");
        static readonly int glowId = Shader.PropertyToID("_VultoGlow");
        static readonly int spanId = Shader.PropertyToID("_VultoSpan");
        static readonly int gateId = Shader.PropertyToID("_VultoGate");
        static readonly int gateFromId = Shader.PropertyToID("_VultoGateFrom");
        static readonly int gateAlongId = Shader.PropertyToID("_VultoGateAlong");
        static readonly int lampId = Shader.PropertyToID("_VultoLamp");
        static readonly int lampTintId = Shader.PropertyToID("_VultoLampTint");
        static readonly int rimId = Shader.PropertyToID("_VultoRim");
        static readonly int coverId = Shader.PropertyToID("_VultoAxis");
        static readonly int fromId = Shader.PropertyToID("_VultoFrom");
        static readonly int toId = Shader.PropertyToID("_VultoTo");

        readonly GameObject holder;
        readonly VultoSceneTune tune;
        readonly DepthPass pass;
        Material breaking;
        Material handling;
        Material empty;
        Material halo;
        Camera eye;
        Camera world;
        Camera arms;
        Canvas canvas;
        RawImage view;
        RawImage held;
        RectTransform frame;
        RenderTexture picture;
        RenderTexture heldImage;
        RenderTexture cleanImage;
        RenderTexture handImage;
        RTHandle depthImage;
        Mesh sheet;
        MeshRenderer shardSkin;
        MeshRenderer handSkin;
        MeshRenderer haloSkin;
        VultoShards shards;
        VultoActor actor;
        bool listening;
        bool wantsDepth;
        bool hasDepth;
        bool blind;
        bool hudOff;
        bool handsTaken;
        int worldMask;
        CameraClearFlags worldClear;
        Color worldColor;

        public Transform lens => eye.transform;
        internal RenderTexture hands => handImage;
        internal RenderTexture depths => depthImage;
        internal RenderTexture clean => cleanImage;
        public Vector3 captureEye { get; private set; }
        public Quaternion captureLook { get; private set; }
        public float captureFov { get; private set; }
        public float floor { get; set; }
        public Doorway door;
        public Vector4 beam;
        public Vector4 mirror;
        public Vector4 glare;
        public Vector4 source;
        public float pool;
        public float breakAge = -1f;
        public bool isShattering => shardSkin != null && shardSkin.enabled;

        public VultoStage(GameObject holder, VultoSceneTune tune)
        {
            this.holder = holder;
            this.tune = tune;
            pass = new DepthPass(this);
        }

        public static bool Supported() => SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null && Resources.Load<Shader>("VultoVoid") != null && Resources.Load<Shader>("VultoBreak") != null && Resources.Load<Shader>("VultoHalo") != null;

        public bool Build(Camera worldCamera, Camera armsCamera, VultoActor figure, VultoShards pieces)
        {
            world = worldCamera;
            arms = armsCamera;
            actor = figure;
            shards = pieces;
            PixelRenderer pixels = Game.pixels;
            if (pixels == null || pixels.target == null) return false;
            breaking = Paint("VultoBreak");
            handling = Paint("VultoBreak");
            empty = Paint("VultoVoid");
            halo = Paint("VultoHalo");
            if (breaking == null || empty == null || halo == null) return false;
            heldImage = Copy(pixels.target, "Parado");
            cleanImage = Copy(pixels.target, "Limpo");
            handImage = new RenderTexture(pixels.target.width, pixels.target.height, 24, RenderTextureFormat.RFloat) { name = "Maos", filterMode = FilterMode.Point };
            depthImage = RTHandles.Alloc(depthWidth, depthHeight, GraphicsFormat.R32_SFloat, name: "Fundo", filterMode: FilterMode.Point);
            Reframe();
            BuildEye();
            BuildCanvas();
            BuildSheets();
            RenderPipelineManager.beginCameraRendering += OnBegin;
            listening = true;
            return true;
        }

        static Material Paint(string name)
        {
            var shader = Resources.Load<Shader>(name);
            return shader == null || !shader.isSupported ? null : CoreUtils.CreateEngineMaterial(shader);
        }

        static RenderTexture Copy(RenderTexture like, string name)
        {
            var copy = new RenderTexture(like.width, like.height, 0, RenderTextureFormat.ARGB32) { name = name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            copy.Create();
            return copy;
        }

        void Reframe()
        {
            int wide = Game.pixels.renderWidth;
            int tall = Game.pixels.renderHeight;
            if (picture != null && picture.width == wide && picture.height == tall) return;
            if (picture != null)
            {
                picture.Release();
                Object.Destroy(picture);
            }
            picture = new RenderTexture(wide, tall, 24, RenderTextureFormat.ARGB32) { name = "Palco", filterMode = FilterMode.Point, antiAliasing = 4 };
            picture.Create();
            if (eye != null) eye.targetTexture = picture;
            if (view != null) view.texture = picture;
        }

        void BuildEye()
        {
            var body = new GameObject("Olho") { hideFlags = HideFlags.HideInHierarchy };
            body.transform.SetParent(holder.transform, false);
            eye = body.AddComponent<Camera>();
            eye.enabled = false;
            eye.depth = world.depth - 1f;
            eye.clearFlags = CameraClearFlags.SolidColor;
            eye.backgroundColor = Color.black;
            eye.cullingMask = 1 << Layers.stage;
            eye.nearClipPlane = 0.05f;
            eye.farClipPlane = 420f;
            eye.allowHDR = false;
            eye.allowMSAA = true;
            eye.useOcclusionCulling = false;
            eye.targetTexture = picture;
            var data = body.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = false;
            data.renderShadows = false;
            data.requiresColorOption = CameraOverrideOption.Off;
            data.requiresDepthOption = CameraOverrideOption.Off;
            data.antialiasing = AntialiasingMode.None;
        }

        void BuildCanvas()
        {
            canvas = UiKit.CreateCanvas("Cenario", 35, holder.transform);
            if (canvas.TryGetComponent(out GraphicRaycaster caster)) caster.enabled = false;
            Canvas like = Game.ui != null ? Game.ui.hudCanvas : null;
            if (like != null)
            {
                canvas.renderMode = like.renderMode;
                canvas.worldCamera = like.worldCamera;
                canvas.planeDistance = like.planeDistance;
            }
            view = Image("Palco");
            view.texture = picture;
            view.enabled = false;
            held = Image("Parado");
            held.texture = heldImage;
            held.enabled = false;
        }

        RawImage Image(string name)
        {
            RectTransform rect = UiKit.CreateRect(name, canvas.transform);
            UiKit.Stretch(rect);
            var image = rect.gameObject.AddComponent<RawImage>();
            image.raycastTarget = false;
            return image;
        }

        void BuildSheets()
        {
            sheet = new Mesh { name = "Tela", hideFlags = HideFlags.DontSave };
            sheet.vertices = new[] { new Vector3(-1f, -1f, 0f), new Vector3(3f, -1f, 0f), new Vector3(-1f, 3f, 0f) };
            sheet.triangles = new[] { 0, 1, 2 };
            sheet.bounds = new Bounds(Vector3.zero, Vector3.one * 8000f);
            Skin("Vazio", sheet, empty).enabled = true;
            haloSkin = Skin("Halo", sheet, halo);
            shardSkin = Skin("Cacos", null, breaking);
            handSkin = Skin("CacosMaos", null, handling);
        }

        MeshRenderer Skin(string name, Mesh mesh, Material material)
        {
            var body = new GameObject(name) { hideFlags = HideFlags.HideInHierarchy, layer = Layers.stage };
            body.transform.SetParent(holder.transform, false);
            body.AddComponent<MeshFilter>().sharedMesh = mesh;
            var skin = body.AddComponent<MeshRenderer>();
            skin.sharedMaterial = material;
            skin.shadowCastingMode = ShadowCastingMode.Off;
            skin.receiveShadows = false;
            skin.lightProbeUsage = LightProbeUsage.Off;
            skin.reflectionProbeUsage = ReflectionProbeUsage.Off;
            skin.enabled = false;
            return skin;
        }

        public void HideHud()
        {
            hudOff = true;
            UiRoot root = Game.ui;
            if (root == null) return;
            if (root.hudCanvas != null) root.hudCanvas.enabled = false;
            if (root.noticesCanvas != null) root.noticesCanvas.enabled = false;
        }

        public void ShowHud()
        {
            if (!hudOff) return;
            hudOff = false;
            UiRoot root = Game.ui;
            if (root == null || root.headless) return;
            if (root.hudCanvas != null) root.hudCanvas.enabled = true;
            if (root.noticesCanvas != null) root.noticesCanvas.enabled = true;
        }

        public void TakeHeld()
        {
            Graphics.CopyTexture(Game.pixels.target, heldImage);
            captureEye = world.transform.position;
            captureLook = world.transform.rotation;
            captureFov = world.fieldOfView;
            held.enabled = true;
            held.color = Color.white;
            TakeHands();
            wantsDepth = true;
            hasDepth = false;
        }

        void TakeHands()
        {
            handsTaken = false;
            if (arms == null || !arms.enabled || arms.cullingMask == 0) return;
            var commands = new CommandBuffer { name = "Maos" };
            commands.SetRenderTarget(handImage);
            commands.ClearRenderTarget(true, true, Color.clear);
            commands.SetViewProjectionMatrices(arms.worldToCameraMatrix, arms.projectionMatrix);
            Transform root = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.transform : arms.transform;
            foreach (Renderer part in root.GetComponentsInChildren<Renderer>(false))
            {
                if (!part.enabled || part.gameObject.layer != Layers.viewModel || part is ParticleSystemRenderer || part is TrailRenderer || part is LineRenderer) continue;
                int count = part.sharedMaterials.Length;
                for (int i = 0; i < count; i++)
                {
                    Material skin = part.sharedMaterials[i];
                    if (skin == null || skin.renderQueue > 2500) continue;
                    commands.DrawRenderer(part, handling, i, 2);
                }
                handsTaken = true;
            }
            Graphics.ExecuteCommandBuffer(commands);
            commands.Release();
        }

        public bool Clean()
        {
            Graphics.CopyTexture(Game.pixels.target, cleanImage);
            wantsDepth = false;
            return hasDepth;
        }

        public void Raise(Vector3 heart)
        {
            worldMask = world.cullingMask;
            worldClear = world.clearFlags;
            worldColor = world.backgroundColor;
            world.cullingMask = 0;
            world.clearFlags = CameraClearFlags.SolidColor;
            world.backgroundColor = Color.black;
            blind = true;
            eye.transform.SetPositionAndRotation(captureEye, captureLook);
            eye.fieldOfView = captureFov;
            shards.Finish();
            if (shards.mesh != null)
            {
                Dress(breaking, cleanImage, hasDepth ? depthImage : null, false, heart);
                shardSkin.GetComponent<MeshFilter>().sharedMesh = shards.mesh;
                shardSkin.enabled = true;
                if (handsTaken)
                {
                    Dress(handling, heldImage, handImage, true, heart);
                    handSkin.GetComponent<MeshFilter>().sharedMesh = shards.mesh;
                    handSkin.enabled = true;
                }
            }
            breakAge = -1f;
            Age();
            view.enabled = true;
            eye.enabled = true;
        }

        void Dress(Material material, Texture image, Texture depth, bool hands, Vector3 heart)
        {
            Quaternion turn = captureLook;
            float tall = Mathf.Tan(captureFov * 0.5f * Mathf.Deg2Rad);
            float aspect = world.aspect;
            Vector3 right = turn * Vector3.right * (tall * aspect * 2f);
            Vector3 up = turn * Vector3.up * (tall * 2f);
            Vector3 low = turn * Vector3.forward - right * 0.5f - up * 0.5f;
            Vector3 local = Quaternion.Inverse(turn) * (heart - captureEye);
            float ahead = Mathf.Max(0.2f, local.z);
            var middle = new Vector2(Mathf.Clamp(local.x / (ahead * tall * aspect) * 0.5f + 0.5f, -0.3f, 1.3f), Mathf.Clamp(local.y / (ahead * tall) * 0.5f + 0.5f, -0.3f, 1.3f));
            material.SetTexture(imageId, image);
            material.SetTexture(depthId, depth != null ? depth : Texture2D.blackTexture);
            material.SetVector(eyeId, captureEye);
            material.SetVector(lowId, low);
            material.SetVector(rightId, right);
            material.SetVector(upId, up);
            material.SetVector(heartId, new Vector4(middle.x, middle.y, aspect, 0f));
            Vector3 axis = (heart - captureEye).normalized;
            material.SetVector(axisId, new Vector4(axis.x, axis.y, axis.z, Mathf.Lerp(1f, tune.breakNight, Gloom())));
            material.SetVector(bodyId, new Vector4(shards.cell.x, shards.cell.y, tune.breakThick * shards.cell.y * tall * 2f, hands ? 1f : 0f));
            material.SetVector(plateId, hands ? new Vector4(tune.breakPlate.x * 5f, tune.breakPlate.y * 0.6f, tune.breakPlate.z * 2f, tune.breakPlate.w * 0.4f) : tune.breakPlate);
            material.SetVector(shardId, hands ? new Vector4(0f, tune.breakShard.y * 0.5f, tune.breakShard.z, tune.breakShard.w * 1.5f) : tune.breakShard);
            material.SetVector(reachId, new Vector4(farthest, tune.breakGap, tune.breakEnd, hands ? 0.35f : tune.breakDim));
            Vector3 lit = (turn * new Vector3(-0.35f, 0.75f, -0.55f)).normalized;
            material.SetVector(lightId, new Vector4(lit.x, lit.y, lit.z, tune.breakGlint));
        }

        static float Gloom()
        {
            DayNightCycle cycle = Game.dayNight;
            return cycle != null ? Mathf.Clamp01(Mathf.Max(cycle.nightBlend, cycle.caveDarkness)) : 0f;
        }

        void Age()
        {
            Vector4 time = tune.breakTime;
            time.x = breakAge;
            breaking.SetVector(timeId, time);
            time.w *= 0.4f;
            handling.SetVector(timeId, time);
        }

        public void Fade(float share)
        {
            held.color = new Color(1f, 1f, 1f, Mathf.Clamp01(share));
            held.enabled = share > 0.001f;
        }

        public void Curtain(float share)
        {
            held.texture = null;
            held.color = new Color(0f, 0f, 0f, Mathf.Clamp01(share));
            held.enabled = share > 0.001f;
        }

        public void Show()
        {
            Reframe();
            if (hudOff) HideHud();
            PixelRenderer pixels = Game.pixels;
            float wide = Mathf.Max(1, Screen.width) / (float)(pixels.renderWidth * pixels.pixelScale);
            float tall = Mathf.Max(1, Screen.height) / (float)(pixels.renderHeight * pixels.pixelScale);
            view.uvRect = held.uvRect = new Rect(0f, 0f, wide, tall);
            if (shardSkin.enabled)
            {
                Age();
                if (breakAge > tune.breakEnd + 2.2f) shardSkin.enabled = false;
            }
            if (handSkin.enabled)
            {
                if (breakAge > 3f) handSkin.enabled = false;
            }
            haloSkin.enabled = door.open > 0f && door.power > 0f;
        }

        public void Light(ref VultoActor.Lighting lighting)
        {
            float width = door.width * door.open;
            Vector3 middle = door.corner + door.along * (width * 0.5f) + Vector3.up * (door.height * 0.5f);
            bool lit = door.open > 0f;
            lighting.glow = new Vector4(middle.x, middle.y, middle.z, lit ? door.power : 0f);
            lighting.span = new Vector4(door.along.x, door.along.y, door.along.z, door.height * 0.5f);
            lighting.gate = new Vector4(door.normal.x, door.normal.y, door.normal.z, -Vector3.Dot(door.normal, door.corner));
            lighting.gateFrom = new Vector4(door.corner.x, door.corner.y, door.corner.z, width);
            lighting.gateAlong = new Vector4(door.along.x, door.along.y, door.along.z, lit || gated ? door.height : 0f);
        }

        public bool gated;

        void OnBegin(ScriptableRenderContext context, Camera camera)
        {
            if (camera == world && wantsDepth && !hasDepth)
            {
                pass.material = breaking;
                camera.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(pass);
                return;
            }
            if (camera != eye || actor == null) return;
            Feed(empty);
            Feed(halo);
        }

        void Feed(Material material)
        {
            VultoActor.Lighting lighting = actor.lighting;
            Vector3 rim = actor.canopyPoint;
            material.SetVector(glowId, lighting.glow);
            material.SetVector(spanId, lighting.span);
            material.SetVector(gateId, lighting.gate);
            material.SetVector(gateFromId, lighting.gateFrom);
            material.SetVector(gateAlongId, lighting.gateAlong);
            material.SetVector(lampId, lighting.lamp);
            material.SetVector(lampTintId, lighting.lampTint);
            material.SetVector(rimId, new Vector4(rim.x, rim.y, rim.z, actor.canopyRadius));
            material.SetVector(coverId, actor.canopyAxis);
            material.SetVectorArray(fromId, actor.limbStarts);
            material.SetVectorArray(toId, actor.limbEnds);
            material.SetVector(floorId, new Vector4(floor, mirror.x, mirror.y, mirror.z));
            material.SetVector(beamId, beam);
            material.SetVector(sourceId, source);
            material.SetVector(haloId, new Vector4(glare.x, glare.y, glare.z, pool));
        }

        public void Open()
        {
            if (!blind) return;
            blind = false;
            if (world == null) return;
            world.cullingMask = worldMask;
            world.clearFlags = worldClear;
            world.backgroundColor = worldColor;
        }

        public void DropEye()
        {
            if (eye != null) eye.enabled = false;
            if (view != null) view.enabled = false;
        }

        public void Dispose()
        {
            if (listening) RenderPipelineManager.beginCameraRendering -= OnBegin;
            listening = false;
            Open();
            ShowHud();
            foreach (RenderTexture image in new[] { picture, heldImage, cleanImage, handImage })
            {
                if (image == null) continue;
                image.Release();
                Object.Destroy(image);
            }
            picture = heldImage = cleanImage = handImage = null;
            depthImage?.Release();
            depthImage = null;
            CoreUtils.Destroy(breaking);
            CoreUtils.Destroy(handling);
            CoreUtils.Destroy(empty);
            CoreUtils.Destroy(halo);
            if (sheet != null) Object.Destroy(sheet);
            for (int i = holder.transform.childCount - 1; i >= 0; i--) Object.Destroy(holder.transform.GetChild(i).gameObject);
            shards?.Release();
        }

        sealed class PassData
        {
            public Material material;
            public TextureHandle source;
        }

        sealed class DepthPass : ScriptableRenderPass
        {
            readonly VultoStage stage;
            public Material material;

            public DepthPass(VultoStage stage)
            {
                this.stage = stage;
                renderPassEvent = RenderPassEvent.AfterRenderingTransparents;
                ConfigureInput(ScriptableRenderPassInput.Depth);
            }

            public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
            {
                TextureHandle depth = frame.Get<UniversalResourceData>().cameraDepthTexture;
                if (!depth.IsValid() || stage.depthImage == null) return;
                using (IRasterRenderGraphBuilder builder = graph.AddRasterRenderPass<PassData>("Fundo", out PassData data))
                {
                    data.material = material;
                    data.source = depth;
                    builder.UseTexture(depth);
                    builder.SetRenderAttachment(graph.ImportTexture(stage.depthImage), 0);
                    builder.AllowPassCulling(false);
                    builder.SetRenderFunc(static (PassData data, RasterGraphContext context) => Blitter.BlitTexture(context.cmd, data.source, new Vector4(1f, 1f, 0f, 0f), data.material, 1));
                }
                stage.hasDepth = true;
            }
        }
    }
}
