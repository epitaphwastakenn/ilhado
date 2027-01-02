using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [DefaultExecutionOrder(-150)]
    public partial class DayNightCycle : MonoBehaviour
    {
        static readonly int skyTintId = Shader.PropertyToID("_SkyTint");
        static readonly int exposureId = Shader.PropertyToID("_Exposure");
        static readonly int atmosphereId = Shader.PropertyToID("_AtmosphereThickness");
        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int groundColorId = Shader.PropertyToID("_GroundColor");

        public Light sun;
        public Material skyboxMaterial;
        public Material eyeMaterial;
        public Material[] hazeMaterials = new Material[0];
        public float transitionDuration = 56f;
        public float sunArc = 160f;
        public float sunriseElevation = 8f;
        public float noonElevation = 62f;
        public float moonElevation = 52f;
        public float moonAzimuthOffset = 180f;
        public float backdropPhase = 0.84f;
        public float menuFogScale = 0.4f;
        public float caveAmbientFloor = 0.42f;
        public float caveAdaptation = 1.1f;
        public float setElevation = -7f;
        public float duskSkyExposure = 0.02f;
        public float moonCycleDays = 8f;
        public float newMoonShare = 0.4f;
        public float indoorDayAmbient = 0.62f;
        public float indoorNightAmbient = 0.5f;
        public float nightEyeGlow = 0.55f;
        public float nightHaze = 0.1f;

        const float smallest = 0.00005f;

        readonly DayNightColors fallbackColors = new DayNightColors();
        Material skyInstance;
        Material originalSkybox;
        Volume caveVolume;
        VolumeProfile caveProfile;
        readonly EnclosureProbe enclosure = new EnclosureProbe();
        Color[] hazeColors = new Color[0];
        float appliedTint = -1f;

        public float indoor => enclosure.indoor;
        public EnclosureProbe shelter => enclosure;
        public float moonlight { get; private set; } = 1f;
        static bool staged => Game.localPlayer == null && MenuStage.current != null && MenuStage.current.isReady;
        public float nightBlend { get; private set; }
        public float dayProgress { get; private set; }
        public bool isNight { get; private set; }
        public float caveDarkness { get; private set; }
        public Color caveAmbient { get; private set; } = new Color(0.5f, 0.5f, 0.5f, 1f);

        void Awake()
        {
            Game.dayNight = this;
        }

        void Start()
        {
            originalSkybox = RenderSettings.skybox;
            Material source = skyboxMaterial != null ? skyboxMaterial : originalSkybox;
            if (source != null)
            {
                skyInstance = new Material(source);
                skyInstance.name = source.name + " (Ciclo)";
                RenderSettings.skybox = skyInstance;
            }
            if (sun != null)
            {
                RenderSettings.sun = sun;
                sun.useColorTemperature = false;
            }
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            CreateCaveVolume();
            hazeColors = new Color[hazeMaterials.Length];
            for (int i = 0; i < hazeMaterials.Length; i++) hazeColors[i] = hazeMaterials[i] != null ? hazeMaterials[i].GetColor(baseColorId) : Color.white;
            ReadCycle(out bool night, out float phase, out float dayLength, out float nightLength);
            nightBlend = TargetBlend(night, phase, dayLength, nightLength);
            Apply(night, phase);
        }

        void OnDestroy()
        {
            if (Game.dayNight == this) Game.dayNight = null;
            if (caveProfile != null) Destroy(caveProfile);
            TintNight(0f);
            if (skyInstance == null) return;
            if (RenderSettings.skybox == skyInstance) RenderSettings.skybox = originalSkybox;
            Destroy(skyInstance);
        }

        public void Refresh()
        {
            ReadCycle(out bool night, out float phase, out float dayLength, out float nightLength);
            nightBlend = TargetBlend(night, phase, dayLength, nightLength);
            Apply(night, phase);
        }

        void Update()
        {
            ReadCycle(out bool night, out float phase, out float dayLength, out float nightLength);
            float target = TargetBlend(night, phase, dayLength, nightLength);
            float rate = Mathf.Abs(target - nightBlend) > 0.2f ? 0.4f : 2.2f / Mathf.Max(0.5f, transitionDuration);
            if (Game.localPlayer == null) nightBlend = target;
            nightBlend = Mathf.MoveTowards(nightBlend, target, Time.deltaTime * rate);
            caveDarkness = Mathf.MoveTowards(caveDarkness, CaveTarget(), Time.deltaTime * caveAdaptation);
            TickEnclosure();
            isNight = night;
            dayProgress = night ? 1f : phase;
            Apply(night, phase);
        }

        void TickEnclosure()
        {
            PlayerAgent player = Game.localPlayer;
            PlayerCameraRig rig = player != null ? player.cameraRig : null;
            bool active = rig != null && rig.isActive && Game.worldReady && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            enclosure.Tick(active ? rig.eyePosition : Vector3.zero, active, Time.deltaTime);
        }

        static bool roofed => Game.terrain != null && Game.terrain.hasCeiling;

        static float CaveTarget()
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || terrain.caves.Count == 0) return 0f;
            PlayerAgent player = Game.localPlayer;
            Camera view = player != null && player.cameraRig != null ? player.cameraRig.worldCamera : null;
            return view != null ? terrain.CaveDarknessAt(view.transform.position) : 0f;
        }

        void CreateCaveVolume()
        {
            caveProfile = ScriptableObject.CreateInstance<VolumeProfile>();
            caveProfile.name = "Caverna";
            var adjustments = caveProfile.Add<ColorAdjustments>(true);
            adjustments.postExposure.Override(-0.22f);
            adjustments.saturation.Override(-8f);
            var vignette = caveProfile.Add<Vignette>(true);
            vignette.intensity.Override(0.34f);
            vignette.smoothness.Override(0.45f);
            var holder = new GameObject("VolumeCaverna");
            holder.transform.SetParent(transform, false);
            caveVolume = holder.AddComponent<Volume>();
            caveVolume.isGlobal = true;
            caveVolume.priority = 5f;
            caveVolume.weight = 0f;
            caveVolume.sharedProfile = caveProfile;
        }

        void ReadCycle(out bool night, out float phase, out float dayLength, out float nightLength)
        {
            WorldState world = Game.world;
            if (world != null && world.IsSpawned)
            {
                night = world.isNight;
                phase = Mathf.Clamp01(world.phase01);
                dayLength = Mathf.Max(1f, world.dayLength.Value);
                nightLength = Mathf.Max(1f, world.nightLength.Value);
                return;
            }
            night = false;
            phase = staged ? MenuStage.phase : backdropPhase;
            dayLength = WorldConfig.defaultDayLength;
            nightLength = WorldConfig.defaultNightLength;
        }

        DayNightColors ActiveColors()
        {
            WorldState world = Game.world;
            if (world != null && world.IsSpawned)
            {
                MapDefinition worldMap = world.map;
                if (worldMap != null && worldMap.colors != null) return worldMap.colors;
            }
            TerrainGenerator terrain = Game.terrain;
            if (terrain != null)
            {
                MapDefinition terrainMap = terrain.map;
                if (terrainMap != null && terrainMap.colors != null) return terrainMap.colors;
            }
            return fallbackColors;
        }

        float TargetBlend(bool night, float phase, float dayLength, float nightLength)
        {
            float half = Mathf.Min(transitionDuration * 0.5f, Mathf.Min(dayLength, nightLength) * 0.5f);
            if (half <= 0.01f) return night ? 1f : 0f;
            if (night)
            {
                float time = phase * nightLength;
                float rise = SmoothStep01(time / half);
                float fall = SmoothStep01((nightLength - time) / half);
                return 0.5f + 0.5f * Mathf.Min(rise, fall);
            }
            float dayTime = phase * dayLength;
            float dusk = SmoothStep01((dayTime - (dayLength - half)) / half);
            float dawn = 1f - SmoothStep01(dayTime / half);
            return 0.5f * Mathf.Max(dusk, dawn);
        }

        void Apply(bool night, float phase)
        {
            DayNightColors colors = ActiveColors();
            if (roofed)
            {
                ApplyCavern(colors);
                return;
            }
            CavernSky.Leave();
            bool firstHalf = phase < 0.5f;
            float dayT = night ? (firstHalf ? 1f : 0f) : phase;
            float nightT = night ? phase : (firstHalf ? 1f : 0f);
            float arc = Mathf.Sin(dayT * Mathf.PI);
            float warmth = 1f - SmoothStep01(arc / 0.4f);
            if (staged) warmth = Mathf.Max(warmth, MenuStage.warmth);
            float blend = nightBlend;
            float setting = Mathf.Clamp01(blend * 2f);
            float rising = SmoothStep01(blend * 2f - 1f);
            float dark = 1f - Mathf.Pow(1f - blend, 1.8f);
            moonlight = MoonlightOf(Game.world != null && Game.world.IsSpawned ? Game.world.day.Value : 1);
            float moonTint = Mathf.Pow(moonlight, 0.35f);
            if (sun != null)
            {
                if (blend < 0.5f)
                {
                    float elevation = Mathf.Lerp(Mathf.Lerp(sunriseElevation, noonElevation, arc), setElevation, setting);
                    if (staged) elevation = MenuStage.current.now.elevation;
                    float glow = 1f - SmoothStep01(setting / 0.62f);
                    sun.transform.rotation = Quaternion.Euler(elevation, (staged ? MenuStage.current.SunAzimuth(dayT, sunArc) : colors.sunAzimuth) + (dayT - 0.5f) * sunArc, 0f);
                    float power = Mathf.Max(0.0005f, colors.daySunIntensity * Mathf.Lerp(1f, 0.75f, warmth) * glow);
                    if (staged) power *= MenuStage.current.now.gain;
                    Shine(Color.Lerp(colors.daySun, colors.horizonSun, warmth), power, colors.dayShadowStrength * glow);
                }
                else
                {
                    sun.transform.rotation = Quaternion.Euler(moonElevation, colors.sunAzimuth + moonAzimuthOffset + (nightT - 0.5f) * 30f, 0f);
                    Shine(colors.nightSun, Mathf.Max(0.0005f, colors.nightSunIntensity * moonlight * rising), colors.nightShadowStrength);
                }
            }
            Color sky = Color.Lerp(colors.dayAmbientSky, colors.nightAmbientSky * moonTint, dark);
            Color equator = Color.Lerp(colors.dayAmbientEquator, colors.nightAmbientEquator * moonTint, dark);
            Color ground = Color.Lerp(colors.dayAmbientGround, colors.nightAmbientGround * moonTint, dark);
            caveAmbient = sky * 0.25f + equator * 0.5f + ground * 0.25f;
            float room = Mathf.Lerp(1f, Mathf.Lerp(indoorDayAmbient, indoorNightAmbient, blend), indoor * (1f - caveDarkness));
            if (roofed) caveAmbient *= 1.7f;
            float dim = Mathf.Lerp(1f, roofed ? 0.85f : caveAmbientFloor, caveDarkness) * room;
            if (staged)
            {
                dim *= MenuStage.current.now.ambient;
                sky *= MenuStage.shade;
                equator *= MenuStage.shade;
                ground *= MenuStage.shade;
            }
            sky *= dim;
            equator *= dim;
            ground *= dim;
            if (Differs(RenderSettings.ambientSkyColor, sky)) RenderSettings.ambientSkyColor = sky;
            if (Differs(RenderSettings.ambientEquatorColor, equator)) RenderSettings.ambientEquatorColor = equator;
            if (Differs(RenderSettings.ambientGroundColor, ground)) RenderSettings.ambientGroundColor = ground;
            if (caveVolume != null) caveVolume.weight = caveDarkness;
            float glimmer = blend < 0.5f ? Mathf.Pow(duskSkyExposure, Mathf.Pow(setting, 1.6f)) : duskSkyExposure * (1f - rising);
            Color fog = Color.Lerp((colors.nightFog * moonTint).linear, Color.Lerp(colors.dayFog, colors.duskFog, warmth * 0.65f).linear, glimmer).gamma;
            if (Differs(RenderSettings.fogColor, fog)) RenderSettings.fogColor = fog;
            RenderSettings.fogDensity = Mathf.Lerp(colors.dayFogDensity, colors.nightFogDensity, blend) * (staged ? MenuStage.current.now.air : Game.localPlayer == null ? menuFogScale : 1f);
            TintNight(dark);
            if (skyInstance == null)
            {
                WeatherLook.Apply(this, colors);
                SeaMap.Haze();
                return;
            }
            float exposure = blend < 0.5f ? colors.daySkyExposure * glimmer : colors.nightSkyExposure * moonTint * Mathf.Lerp(0.35f, 1f, rising);
            exposure *= SmoothStep01(Mathf.Abs(blend - 0.5f) / 0.05f);
            Dye(skyTintId, Color.Lerp(colors.daySkyTint, colors.nightSkyTint, blend));
            Dye(groundColorId, (fog.linear * (colors.daySkyExposure / Mathf.Max(0.001f, exposure))).gamma);
            float air = Mathf.Lerp(colors.dayAtmosphere, colors.nightAtmosphere, blend);
            if (skyInstance.GetFloat(exposureId) != exposure) skyInstance.SetFloat(exposureId, exposure);
            if (skyInstance.GetFloat(atmosphereId) != air) skyInstance.SetFloat(atmosphereId, air);
            WeatherLook.Apply(this, colors);
            SeaMap.Haze();
        }

        void Shine(Color color, float power, float shadow)
        {
            if (Differs(sun.color, color)) sun.color = color;
            if (sun.intensity != power) sun.intensity = power;
            if (sun.shadowStrength != shadow) sun.shadowStrength = shadow;
        }

        void Dye(int id, Color color)
        {
            if (Differs(skyInstance.GetColor(id), color)) skyInstance.SetColor(id, color);
        }

        static bool Differs(Color now, Color wanted) => Mathf.Abs(now.r - wanted.r) > smallest || Mathf.Abs(now.g - wanted.g) > smallest || Mathf.Abs(now.b - wanted.b) > smallest || Mathf.Abs(now.a - wanted.a) > smallest;

        float MoonlightOf(int day)
        {
            float phase = 0.5f + 0.5f * Mathf.Cos((Mathf.Max(1, day) - 1) * Mathf.PI * 2f / Mathf.Max(1f, moonCycleDays));
            return Mathf.Lerp(newMoonShare, 1f, phase);
        }

        void TintNight(float dark)
        {
            if (Mathf.Abs(dark - appliedTint) < 0.004f) return;
            appliedTint = dark;
            if (eyeMaterial != null) eyeMaterial.SetColor(emissionId, Color.white * (nightEyeGlow * dark));
            float shade = Mathf.Lerp(1f, nightHaze, dark);
            for (int i = 0; i < hazeColors.Length; i++)
            {
                Color color = hazeColors[i];
                if (hazeMaterials[i] != null) hazeMaterials[i].SetColor(baseColorId, new Color(color.r * shade, color.g * shade, color.b * shade, color.a));
            }
        }

        static float SmoothStep01(float value)
        {
            float t = Mathf.Clamp01(value);
            return t * t * (3f - 2f * t);
        }
    }
}
