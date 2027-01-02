using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(60)]
    [DisallowMultipleComponent]
    public class UnderwaterView : MonoBehaviour
    {
        const float openCutoff = 22000f;
        const float showerCutoff = 0.075f;
        const float loopSeconds = 9f;
        const float surfReach = 60f;

        public AudioLowPassFilter filter;
        public GameObject template;
        public float shallowCutoff = 950f;
        public float deepCutoff = 420f;
        public float loopVolume = 0.5f;

        Volume volume;
        AudioSource loop;
        AudioSource abyss;
        float evenness = 1f;
        AudioClip hum;
        Task<float[]> brewing;
        ParticleSystem motes;
        float muffle;
        float lastSurf = 1f;
        float surfCheck;
        Vector3 surfSpot;
        float surfPower;

        public bool isUnder { get; private set; }
        public float depth { get; private set; }
        public float muffled => muffle;
        public int surfCount { get; private set; }

        void OnDisable()
        {
            isUnder = false;
            muffle = 0f;
            Apply(0f);
            if (filter != null) filter.enabled = false;
        }

        void OnDestroy()
        {
            if (volume != null) Destroy(volume.gameObject);
            if (motes != null) Destroy(motes.gameObject);
            if (hum != null) Destroy(hum);
        }

        void LateUpdate()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            if (!WaterSurface.isReady)
            {
                Strain(0f);
                return;
            }
            float dt = Time.deltaTime;
            if (brewing == null) brewing = Task.Run(() => SfxWater.DeepLoop(SfxSynth.sampleRate, loopSeconds));
            Vector3 eye = transform.position;
            depth = WaterSurface.HeightAt(eye) - eye.y;
            isUnder = depth > 0f && WaterRules.Deep(eye, 0f);
            if (AirPockets.count > 0 && WaterSystem.instance != null) WaterSystem.instance.ClearMurk(AirPockets.IsDry(eye));
            muffle = Mathf.MoveTowards(muffle, isUnder ? 1f : 0f, dt * 5f);
            Apply(dt);
            Surf(eye, dt);
        }

        void Apply(float dt)
        {
            float deep = Mathf.Clamp01(depth / 9f);
            Strain(deep);
            if (volume == null && muffle > 0f && template != null && brewing != null && brewing.IsCompleted) CreateView();
            if (volume != null) volume.weight = muffle;
            if (loop != null)
            {
                loop.volume = muffle * loopVolume * Mathf.Lerp(0.55f, 1f, deep) * Mathf.Max(0.15f, GameSettings.ambienceVolume);
                loop.pitch = Mathf.Lerp(1f, 0.82f, deep);
                if (muffle > 0f && !loop.isPlaying) loop.Play();
                else if (muffle <= 0f && loop.isPlaying) loop.Stop();
                if (abyss != null)
                {
                    float whole = loop.volume * evenness;
                    loop.volume = whole * Mathf.Sqrt(1f - deep);
                    abyss.volume = whole * Mathf.Sqrt(deep);
                    if (muffle > 0f && !abyss.isPlaying) abyss.Play();
                    else if (muffle <= 0f && abyss.isPlaying) abyss.Stop();
                }
            }
            Drift();
        }

        void Strain(float deep)
        {
            if (filter == null) return;
            bool wanted = muffle > 0.001f || WaterTouch.shower > 0.001f || EarVeil.isActive;
            if (filter.enabled != wanted) filter.enabled = wanted;
            if (wanted) filter.cutoffFrequency = Mathf.Min(EarVeil.cutoff, openCutoff * Mathf.Pow(Mathf.Lerp(shallowCutoff, deepCutoff, deep) / openCutoff, muffle)) * Mathf.Pow(showerCutoff, WaterTouch.shower);
        }

        void Drift()
        {
            if (motes == null)
            {
                if (muffle <= 0f || WaterFx.instance == null || WaterFx.instance.motes == null) return;
                motes = Instantiate(WaterFx.instance.motes).GetComponent<ParticleSystem>();
            }
            motes.transform.position = transform.position + transform.forward * 4f;
            if (isUnder && !motes.isEmitting) motes.Play();
            else if (!isUnder && motes.isPlaying) motes.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        void CreateView()
        {
            GameObject clone = Instantiate(template);
            clone.name = template.name;
            volume = clone.GetComponent<Volume>();
            loop = clone.GetComponent<AudioSource>();
            float[] samples = brewing.Result;
            hum = AudioClip.Create("FundoDoMar", samples.Length, 1, SfxSynth.sampleRate, false);
            hum.SetData(samples, 0);
            loop.clip = hum;
            if (Game.terrain == null || Game.terrain.biome != Biome.Cavern) Record(clone, samples);
        }

        void Record(GameObject clone, float[] samples)
        {
            const float recordedLevel = 0.13f;
            AudioClip[] near = SfxPlayer.instance != null ? SfxPlayer.instance.ClipsOf(SfxId.UnderwaterNear) : null;
            AudioClip[] deep = SfxPlayer.instance != null ? SfxPlayer.instance.ClipsOf(SfxId.UnderwaterDeep) : null;
            if (near == null || deep == null || near[0].length < 5f || deep[0].length < 5f) return;
            double sum = 0.0;
            for (int i = 0; i < samples.Length; i += 7) sum += samples[i] * samples[i];
            evenness = Mathf.Sqrt((float)(sum * 7.0 / samples.Length)) / recordedLevel;
            loop.clip = near[0];
            abyss = clone.AddComponent<AudioSource>();
            abyss.clip = deep[0];
            abyss.loop = true;
            abyss.playOnAwake = false;
            abyss.spatialBlend = 0f;
            abyss.priority = loop.priority;
            abyss.bypassListenerEffects = loop.bypassListenerEffects;
            abyss.outputAudioMixerGroup = loop.outputAudioMixerGroup;
            abyss.reverbZoneMix = loop.reverbZoneMix;
        }

        void Surf(Vector3 eye, float dt)
        {
            surfCheck -= dt;
            if (surfCheck <= 0f)
            {
                surfCheck = 0.4f;
                FindSurf(eye);
            }
            if (surfPower <= 0.05f) return;
            float phase = WaterSurface.BreakerPhase(surfSpot.x, surfSpot.z);
            bool arrives = lastSurf < 0.82f && phase >= 0.82f && phase - lastSurf < 0.5f;
            lastSurf = phase;
            if (!arrives) return;
            surfCount++;
            Sfx.PlayAt(SfxId.WaveBreak, surfSpot, surfPower * GameSettings.ambienceVolume, Random.Range(0.94f, 1.06f));
        }

        void FindSurf(Vector3 eye)
        {
            WaterMap map = WaterSurface.map;
            WaterPoint here = map.Sample(eye.x, eye.z);
            surfPower = 0f;
            if (Mathf.Abs(here.shore) > surfReach) return;
            const float probe = 3f;
            var slope = new Vector3(map.Sample(eye.x + probe, eye.z).shore - map.Sample(eye.x - probe, eye.z).shore, 0f, map.Sample(eye.x, eye.z + probe).shore - map.Sample(eye.x, eye.z - probe).shore);
            if (slope.sqrMagnitude < 0.01f) return;
            Vector3 spot = eye - slope.normalized * here.shore;
            WaterPoint edge = map.Sample(spot.x, spot.z);
            surfSpot = new Vector3(spot.x, WaterSurface.level, spot.z);
            surfPower = edge.open * Mathf.Lerp(0.45f, 1f, edge.beach) * (1f - Mathf.Clamp01(Mathf.Abs(here.shore) / surfReach) * 0.5f);
        }
    }
}
