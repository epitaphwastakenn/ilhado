using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(60)]
    [DisallowMultipleComponent]
    public class UnderwaterView : MonoBehaviour
    {
        const float openCutoff = 22000f;
        const float loopSeconds = 9f;
        const float surfReach = 60f;

        public AudioLowPassFilter filter;
        public VolumeProfile profile;
        public float shallowCutoff = 950f;
        public float deepCutoff = 420f;
        public float loopVolume = 0.5f;

        Volume volume;
        AudioSource loop;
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
        }

        void OnDestroy()
        {
            if (volume != null) Destroy(volume.gameObject);
            if (motes != null) Destroy(motes.gameObject);
        }

        void LateUpdate()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || !WaterSurface.isReady) return;
            float dt = Time.deltaTime;
            Vector3 eye = transform.position;
            depth = WaterSurface.HeightAt(eye) - eye.y;
            isUnder = depth > 0f && WaterRules.Deep(eye, 0f);
            muffle = Mathf.MoveTowards(muffle, isUnder ? 1f : 0f, dt * 5f);
            Apply(dt);
            Surf(eye, dt);
        }

        void Apply(float dt)
        {
            float deep = Mathf.Clamp01(depth / 9f);
            if (filter != null)
            {
                bool wanted = muffle > 0.001f;
                if (filter.enabled != wanted) filter.enabled = wanted;
                if (wanted) filter.cutoffFrequency = openCutoff * Mathf.Pow(Mathf.Lerp(shallowCutoff, deepCutoff, deep) / openCutoff, muffle);
            }
            if (volume == null && muffle > 0f) CreateVolume();
            if (volume != null) volume.weight = muffle;
            if (loop == null && muffle > 0f) CreateLoop();
            if (loop != null)
            {
                loop.volume = muffle * loopVolume * Mathf.Lerp(0.55f, 1f, deep) * Mathf.Max(0.15f, GameSettings.ambienceVolume);
                loop.pitch = Mathf.Lerp(1f, 0.82f, deep);
                if (muffle > 0f && !loop.isPlaying) loop.Play();
                else if (muffle <= 0f && loop.isPlaying) loop.Stop();
            }
            Drift();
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

        void CreateVolume()
        {
            if (profile == null) return;
            var holder = new GameObject("VolumeSubmerso");
            volume = holder.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 8f;
            volume.weight = 0f;
            volume.sharedProfile = profile;
        }

        void CreateLoop()
        {
            float[] samples = SfxWater.DeepLoop(SfxSynth.sampleRate, loopSeconds);
            AudioClip clip = AudioClip.Create("FundoDoMar", samples.Length, 1, SfxSynth.sampleRate, false);
            clip.SetData(samples, 0);
            loop = gameObject.AddComponent<AudioSource>();
            loop.clip = clip;
            loop.loop = true;
            loop.playOnAwake = false;
            loop.spatialBlend = 0f;
            loop.bypassListenerEffects = true;
            loop.priority = 24;
            loop.volume = 0f;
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
