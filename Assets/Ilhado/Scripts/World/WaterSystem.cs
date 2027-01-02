using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(-140)]
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public class WaterSystem : MonoBehaviour
    {
        static readonly int mapId = Shader.PropertyToID("_SeaMap");
        static readonly int mapRectId = Shader.PropertyToID("_SeaMapRect");
        static readonly int foamId = Shader.PropertyToID("_SeaFoam");
        static readonly int rippleId = Shader.PropertyToID("_SeaRipple");
        static readonly int swellId = Shader.PropertyToID("_SeaSwell");
        static readonly int surfId = Shader.PropertyToID("_SeaSurf");
        static readonly int surfShapeId = Shader.PropertyToID("_SeaSurfShape");
        static readonly int clockId = Shader.PropertyToID("_SeaClock");
        static readonly int windId = Shader.PropertyToID("_SeaWind");
        static readonly int shallowId = Shader.PropertyToID("_SeaShallow");
        static readonly int deepId = Shader.PropertyToID("_SeaDeep");
        static readonly int freshShallowId = Shader.PropertyToID("_SeaFreshShallow");
        static readonly int freshDeepId = Shader.PropertyToID("_SeaFreshDeep");
        static readonly int absorbId = Shader.PropertyToID("_SeaAbsorb");
        static readonly int foamTintId = Shader.PropertyToID("_SeaFoamTint");
        static readonly int lookId = Shader.PropertyToID("_SeaLook");
        static readonly int iceId = Shader.PropertyToID("_SeaIce");
        static readonly int sunId = Shader.PropertyToID("_SeaSun");
        static readonly int sunDirectionId = Shader.PropertyToID("_SeaSunDirection");
        static readonly int ambientId = Shader.PropertyToID("_SeaAmbient");
        static readonly int murkId = Shader.PropertyToID("_SeaMurk");
        const float colorReach = 0.3f;
        const float sunReach = 0.55f;
        static readonly int murkShapeId = Shader.PropertyToID("_SeaMurkShape");
        static readonly int skyTintId = Shader.PropertyToID("_SeaSkyTint");
        static readonly int diverId = Shader.PropertyToID("_SeaDiver");
        static readonly int skyShapeId = Shader.PropertyToID("_SeaSkyShape");
        static readonly int sourceTintId = Shader.PropertyToID("_SkyTint");
        static readonly int sourceExposureId = Shader.PropertyToID("_Exposure");
        static readonly int sourceAtmosphereId = Shader.PropertyToID("_AtmosphereThickness");

        static readonly int roomsId = Shader.PropertyToID("_SeaRooms");
        static readonly int turnsId = Shader.PropertyToID("_SeaRoomTurns");
        static readonly int roomCountId = Shader.PropertyToID("_SeaRoomCount");
        static readonly Vector4[] rooms = new Vector4[12];
        static readonly Vector4[] turns = new Vector4[12];
        int roomCheck;
        static readonly int dryId = Shader.PropertyToID("_SeaDry");

        static readonly Vector4[] shown = new Vector4[10];
        static readonly bool[] sent = new bool[10];

        const float clockWrap = 9000f;
        const float clockSnap = 0.75f;

        public WaterLook[] looks = new WaterLook[0];
        public Texture2D foamTexture;
        public Texture2D rippleTexture;
        public Material sandMaterial;
        public MeshRenderer surface;
        public MeshRenderer murk;

        Texture2D mapTexture;
        double clock;
        bool canRender;
        Shader lidShader;

        public static WaterSystem instance { get; private set; }
        public WaterLook look { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            instance = null;
            System.Array.Clear(sent, 0, sent.Length);
        }

        void Awake()
        {
            instance = this;
            canRender = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            transform.localScale = Vector3.one;
            var everywhere = new Bounds(Vector3.zero, new Vector3(20000f, 400f, 20000f));
            if (surface != null) surface.localBounds = everywhere;
            if (murk != null) murk.localBounds = everywhere;
            look = LookFor(Biome.Island);
            Show(false);
            Retouch();
        }

        void Retouch()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, "-aguaPacote");
            if (at < 0 || at + 1 >= args.Length || !canRender) return;
            AssetBundle pack = AssetBundle.LoadFromFile(args[at + 1]);
            if (pack == null) return;
            if (surface != null) surface.sharedMaterial.shader = pack.LoadAsset<Material>("Mar").shader;
            if (murk != null) murk.sharedMaterial.shader = pack.LoadAsset<Material>("Turvo").shader;
            lidShader = pack.LoadAsset<Material>("Tampa").shader;
        }

        void Start()
        {
            MeshRenderer lid = lidShader != null && WaterFx.instance != null && WaterFx.instance.boatLid != null ? WaterFx.instance.boatLid.GetComponentInChildren<MeshRenderer>(true) : null;
            if (lid != null) lid.sharedMaterial.shader = lidShader;
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
            if (mapTexture != null) Destroy(mapTexture);
            WaterHull.Drop();
        }

        void OnEnable()
        {
            if (canRender) RenderPipelineManager.beginCameraRendering += WaterHull.Draw;
        }

        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= WaterHull.Draw;
        }

        public void Rebuild(WaterMap map, float seaLevel, Biome biome)
        {
            look = LookFor(biome);
            WaterSurface.Assign(map, seaLevel);
            Tick(0f);
            if (!canRender) return;
            if (mapTexture != null) Destroy(mapTexture);
            mapTexture = map.ToTexture();
            Shader.SetGlobalTexture(mapId, mapTexture);
            Shader.SetGlobalVector(mapRectId, map.rect);
            Shader.SetGlobalTexture(foamId, foamTexture);
            Shader.SetGlobalTexture(rippleId, rippleTexture);
            Push();
            Show(true);
        }

        void Show(bool visible)
        {
            if (surface != null) surface.enabled = visible;
            if (murk != null) murk.enabled = visible;
        }

        public void ClearMurk(bool clear)
        {
            if (murk != null && canRender && WaterSurface.isReady && murk.enabled == clear) murk.enabled = !clear;
        }

        WaterLook LookFor(Biome biome)
        {
            for (int i = 0; i < looks.Length; i++)
            {
                if (looks[i] != null && looks[i].biome == biome) return looks[i];
            }
            return looks.Length > 0 ? looks[0] : new WaterLook();
        }

        void Update()
        {
            if (!WaterSurface.isReady) return;
            Tick(Time.deltaTime);
            if (!canRender) return;
            WaterRings.Tick(Time.deltaTime);
            Push();
        }

        void Tick(float dt)
        {
            double target = SharedTime();
            clock += dt;
            double gap = target - clock;
            if (System.Math.Abs(gap) > clockSnap) clock = target;
            else clock += gap * Mathf.Clamp01(dt);
            WaterSurface.Advance(clock, look);
        }

        static double SharedTime()
        {
            NetworkManager network = Game.world != null && Game.world.IsSpawned ? Game.network : null;
            return network != null ? network.ServerTime.Time : Time.timeAsDouble;
        }

        void Push()
        {
            float time = (float)(clock % clockWrap);
            DayNightCycle cycle = Game.dayNight;
            float night = cycle != null ? cycle.nightBlend : 0f;
            Shader.SetGlobalVectorArray(swellId, WaterSurface.swellVectors);
            if (roomCheck++ % 90 == 0)
            {
                Shader.SetGlobalFloat(roomCountId, Game.terrain != null && Game.terrain.biome != Biome.Cavern ? AirPockets.Rooms(Game.terrain.seaLevel, rooms, turns) : 0);
                Shader.SetGlobalVectorArray(roomsId, rooms);
                Shader.SetGlobalVectorArray(turnsId, turns);
            }
            Send(0, dryId, new Vector4(Deadzone.center.x, Deadzone.center.z, Deadzone.exists ? DeadzoneGround.dryReach : -1f, 0f));
            Shader.SetGlobalVector(surfId, WaterSurface.surfVector);
            Send(1, surfShapeId, new Vector4(WaterSurface.travelPerPeriod, Game.terrain != null ? Game.terrain.reachRadius + (Game.terrain.hasOcean ? 100f : 60f) : 5000f, WaterSurface.growth.x, WaterSurface.growth.y));
            Shader.SetGlobalVector(clockId, new Vector4(time, time, night, 0f));
            Shader.SetGlobalVector(windId, new Vector4(time * 0.9f, time * 0.4f, time * -0.5f, time * 0.85f));
            Send(2, shallowId, look.shallow);
            Send(3, deepId, look.deep);
            Send(4, freshShallowId, look.freshShallow);
            Send(5, freshDeepId, look.freshDeep);
            Send(6, absorbId, look.absorb);
            Send(7, foamTintId, look.foam);
            Shader.SetGlobalVector(lookId, new Vector4(look.shine.x, look.shine.y, look.shine.z, look.shine.w * Mathf.Lerp(1f, look.moonShine, night)));
            Send(8, iceId, new Vector4(look.ice, 0f, 0f, 0f));
            Shader.SetGlobalVector(murkId, Vector4.Lerp(look.murk, look.freshMurk, FreshShare()));
            Send(9, murkShapeId, new Vector4(look.murkShape.x, look.murkShape.y * sunReach, look.murkShape.z * colorReach, look.murkShape.w));
            PlayerAgent player = Game.localPlayer;
            Vector3 diver = player != null ? player.transform.position + Vector3.up * 0.5f : Vector3.zero;
            Shader.SetGlobalVector(diverId, new Vector4(diver.x, diver.y, diver.z, player != null && player.motor != null && player.motor.isInWater ? 1f : 0f));
            PushLight(cycle != null ? cycle.sun : RenderSettings.sun);
        }

        static void Send(int slot, int id, Vector4 wanted)
        {
            if (sent[slot] && shown[slot] == wanted) return;
            sent[slot] = true;
            shown[slot] = wanted;
            Shader.SetGlobalVector(id, wanted);
        }

        static void PushLight(Light sun)
        {
            Vector4 color = Vector4.zero;
            Vector4 direction = Vector3.up;
            if (sun != null && sun.isActiveAndEnabled)
            {
                color = (Vector4)(sun.color.linear * sun.intensity);
                direction = -sun.transform.forward;
            }
            Shader.SetGlobalVector(sunId, color);
            Shader.SetGlobalVector(sunDirectionId, direction);
            Shader.SetGlobalVector(ambientId, (Vector4)(RenderSettings.ambientSkyColor.linear * 0.75f + RenderSettings.ambientEquatorColor.linear * 0.25f));
            Material sky = RenderSettings.skybox;
            if (sky == null || !sky.HasProperty(sourceTintId)) return;
            Shader.SetGlobalVector(skyTintId, (Vector4)sky.GetColor(sourceTintId));
            Shader.SetGlobalVector(skyShapeId, new Vector4(sky.GetFloat(sourceExposureId), sky.GetFloat(sourceAtmosphereId), 0f, 0f));
        }

        static float FreshShare()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || WaterSurface.map == null) return 0f;
            Vector3 position = player.transform.position;
            return FreshAt(WaterSurface.map.Sample(position.x, position.z).open);
        }

        public static float FreshAt(float open) => 1f - Mathf.Clamp01(open * 3f);
    }
}
