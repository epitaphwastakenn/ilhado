using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [DefaultExecutionOrder(-140)]
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public class GraphicsApplier : MonoBehaviour
    {
        struct SunShadow
        {
            public float distance;
            public int size;
            public int cascades;
            public float border;
            public SoftShadowQuality softness;
        }

        const int lampAtlas = 2048;
        const int lampAtlasUltra = 4096;
        const int restingRate = 45;
        const float smoothPixels = 5200000f;
        const float treeShade = 47f;

        static readonly SunShadow[] sunShadows =
        {
            new SunShadow { distance = 35f, size = 1024, cascades = 1, border = 0.3f },
            new SunShadow { distance = 50f, size = 1024, cascades = 2, border = 0.3f },
            new SunShadow { distance = 80f, size = 2048, cascades = 2, border = 0.3f },
            new SunShadow { distance = 110f, size = 2048, cascades = 3, border = 0.3f, softness = SoftShadowQuality.Medium },
            new SunShadow { distance = 165f, size = 4096, cascades = 4, border = 0.35f, softness = SoftShadowQuality.High }
        };

        static readonly float[] shapeThresholds = { 4f, 2.5f, 1.5f, 1f, 0.7f };
        static readonly int seaQualityId = Shader.PropertyToID("_SeaQuality");
        static readonly int wellStepsId = Shader.PropertyToID("_WellSteps");
        static readonly float[] wellSteps = { 16f, 24f, 38f, 38f };

        UniversalRenderPipelineAsset source;
        UniversalRenderPipelineAsset pipeline;
        Light sun;
        Volume volume;
        VolumeProfile profile;
        Bloom bloom;
        SplitToning toning;
        ShadowsMidtonesHighlights light;
        PixelRenderer watchedPixels;
        Camera smoothedCamera;
        bool resting;
        bool loading;

        public static GraphicsApplier current { get; private set; }
        public SightReach sight { get; } = new SightReach();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => current = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (current != null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            var holder = new GameObject("Graficos");
            DontDestroyOnLoad(holder);
            holder.AddComponent<GraphicsApplier>();
            holder.AddComponent<SkyDirector>();
            holder.AddComponent<GrassField>();
        }

        void Awake()
        {
            current = this;
            source = UniversalRenderPipeline.asset;
            pipeline = source;
            if (Application.isEditor && source != null)
            {
                pipeline = Instantiate(source);
                pipeline.name = source.name;
                QualitySettings.renderPipeline = pipeline;
            }
            if (pipeline != null)
            {
                string[] asked = System.Environment.GetCommandLineArgs();
                pipeline.gpuResidentDrawerMode = System.Array.IndexOf(asked, "-semPlaca") >= 0 ? GPUResidentDrawerMode.Disabled : GPUResidentDrawerMode.InstancedDrawing;
                pipeline.gpuResidentDrawerEnableOcclusionCullingInCameras = System.Array.IndexOf(asked, "-placaOculta") >= 0;
            }
            CreateVolume();
        }

        void OnEnable()
        {
            GraphicsOptions.changed += Apply;
            RenderPipelineManager.beginCameraRendering += OnBeginCamera;
        }

        void Start() => Apply();

        void OnDisable()
        {
            GraphicsOptions.changed -= Apply;
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
            if (pipeline != null) pipeline.renderScale = 1f;
        }

        void OnDestroy()
        {
            if (current == this) current = null;
            if (profile != null) Destroy(profile);
            if (pipeline == source || pipeline == null) return;
            QualitySettings.renderPipeline = source;
            Destroy(pipeline);
        }

        void CreateVolume()
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "Graficos";
            bloom = profile.Add<Bloom>(false);
            toning = profile.Add<SplitToning>(true);
            toning.shadows.Override(new Color(0.475f, 0.5f, 0.545f));
            toning.highlights.Override(new Color(0.525f, 0.5f, 0.472f));
            toning.balance.Override(8f);
            light = profile.Add<ShadowsMidtonesHighlights>(true);
            light.shadows.Override(new Vector4(0.985f, 1f, 1.03f, 0f));
            light.highlights.Override(new Vector4(1.015f, 1f, 0.975f, 0f));
            volume = gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 2f;
            volume.sharedProfile = profile;
        }

        void Update()
        {
            if (resting == Application.isFocused || loading != isLoading) Pace();
            Light wanted = Game.dayNight != null ? Game.dayNight.sun : null;
            if (wanted != sun)
            {
                sun = wanted;
                ApplySun();
            }
            if (Game.pixels == watchedPixels) return;
            if (watchedPixels != null) watchedPixels.changed -= ApplySmoothing;
            watchedPixels = Game.pixels;
            if (watchedPixels != null) watchedPixels.changed += ApplySmoothing;
            ApplySmoothing();
        }

        void Apply()
        {
            QualitySettings.lodBias = GraphicsOptions.viewBias;
            QualitySettings.meshLodThreshold = shapeThresholds[GraphicsOptions.view.value];
            Pace();
            Shader.SetGlobalFloat(seaQualityId, GraphicsOptions.water.value);
            Shader.SetGlobalFloat(wellStepsId, wellSteps[Mathf.Clamp(GraphicsOptions.Look(GraphicsOptions.sky), 0, wellSteps.Length - 1)]);
            ApplySun();
            ApplySmoothing();
            if (pipeline != null) pipeline.upscalingFilter = GraphicsOptions.imageScale < 1f ? UpscalingFilterSelection.FSR : UpscalingFilterSelection.Auto;
            bool shine = GraphicsOptions.glow.value > 0;
            bloom.intensity.overrideState = !shine;
            bloom.intensity.value = 0f;
            bool rich = GraphicsOptions.Look(GraphicsOptions.sky) >= 2;
            toning.active = rich;
            light.active = rich;
            if (pipeline != null) pipeline.additionalLightsShadowmapResolution = GraphicsOptions.lampBudget > 6 ? lampAtlasUltra : lampAtlas;
            if (Game.terrain != null && Game.terrain.isGenerated) Game.terrain.RefreshDetail();
        }

        static bool isLoading => WorldLoader.instance != null && WorldLoader.instance.isOpening;

        void Pace()
        {
            loading = isLoading;
            resting = !Application.isFocused && !Prefs.inSession;
            if (loading)
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
                return;
            }
            QualitySettings.vSyncCount = resting ? 0 : GraphicsOptions.syncCount;
            Application.targetFrameRate = resting ? restingRate : GraphicsOptions.frameTarget;
        }

        void ApplySun()
        {
            SunShadow setup = sunShadows[GraphicsOptions.shadows.value];
            if (pipeline != null)
            {
                pipeline.shadowDistance = Mathf.Min(setup.distance, treeShade * GraphicsOptions.viewBias);
                pipeline.cascadeBorder = setup.border;
                pipeline.mainLightShadowmapResolution = setup.size;
                pipeline.shadowCascadeCount = setup.cascades;
            }
            if (sun == null) return;
            sight.Shade(sun);
            bool soft = GraphicsOptions.fresh && setup.softness != SoftShadowQuality.UsePipelineSettings && pipeline != null && pipeline.supportsSoftShadows;
            sun.shadows = soft ? LightShadows.Soft : LightShadows.Hard;
            if (soft) sun.GetUniversalAdditionalLightData().softShadowQuality = setup.softness;
        }

        void ApplySmoothing()
        {
            Camera view = watchedPixels != null ? watchedPixels.sourceCamera : null;
            smoothedCamera = view;
            if (view == null) return;
            bool filter = GraphicsOptions.smoothing.value > 0 && Oversampling() < 2f;
            UniversalAdditionalCameraData data = view.GetUniversalAdditionalCameraData();
            data.antialiasing = filter ? AntialiasingMode.SubpixelMorphologicalAntiAliasing : AntialiasingMode.None;
            data.antialiasingQuality = AntialiasingQuality.High;
        }

        float Oversampling()
        {
            if (GraphicsOptions.smoothing.value < 2 || watchedPixels == null) return 1f;
            float room = Mathf.Sqrt(smoothPixels / Mathf.Max(1f, (float)watchedPixels.renderWidth * watchedPixels.renderHeight));
            return room >= 2f ? 2f : room >= 1.5f ? 1.5f : 1f;
        }

        void OnBeginCamera(ScriptableRenderContext context, Camera view)
        {
            if (pipeline == null || watchedPixels == null) return;
            if (view.GetUniversalAdditionalCameraData().renderType == CameraRenderType.Overlay) return;
            bool world = view == watchedPixels.sourceCamera;
            if (world && view != smoothedCamera) ApplySmoothing();
            if (world)
            {
                sight.Adapt(view);
                VistaFade.Tick(view);
                FarShapes.Tick(view, sight.detail);
                AbismoReach.Tick(view, sight.detail);
                FlameReach.Tick(view, sight.detail);
                ShadeReach.Tick(view, sight.detail);
                FarShade.Tick(sun);
                if (FarForest.current != null) FarForest.current.Look(view);
                CharacterShapes.Tick(view);
            }
            float scale = world ? GraphicsOptions.imageScale < 1f ? GraphicsOptions.imageScale : Oversampling() : 1f;
            if (!Mathf.Approximately(pipeline.renderScale, scale)) pipeline.renderScale = scale;
        }
    }
}
