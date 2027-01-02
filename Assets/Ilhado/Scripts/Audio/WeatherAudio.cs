using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class WeatherAudio : MonoBehaviour
    {
        static readonly SfxId[] beds = { SfxId.RainLoop, SfxId.StormWind, SfxId.BlizzardLoop, SfxId.SandstormLoop, SfxId.RainRoof };
        const int rain = 0;
        const int gale = 1;
        const int blizzard = 2;
        const int sand = 3;
        const int roof = 4;
        const float indoorShare = 0.5f;

        readonly AudioSource[] loops = new AudioSource[5];
        readonly AudioLowPassFilter[] filters = new AudioLowPassFilter[5];
        readonly float[] goals = new float[5];
        bool built;
        float shownMuffle = -1f;
        float shownCeiling = -1f;
        float shownBeds = 1f;
        float shownRoof = 1f;

        public float VolumeOf(int bed) => loops[bed] != null ? loops[bed].volume : 0f;

        void Update()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            if (!built && !Build()) return;
            bool playing = Game.localPlayer != null && Game.worldReady && Game.session != null && Game.session.state == SessionState.InGame && Time.timeScale > 0f;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            for (int i = 0; i < goals.Length; i++) goals[i] = 0f;
            DayNightCycle cycle = Game.dayNight;
            float cave = cycle != null ? cycle.caveDarkness : 0f;
            float indoor = cycle != null ? cycle.indoor * (1f - cave) : 0f;
            if (playing) Mix(Mathf.Clamp01(Weather.intensity01), indoor, cave);
            float muffle = AmbiencePlayer.instance != null ? AmbiencePlayer.instance.cutoff : 22000f;
            if (indoor > 0.01f && cave < 0.5f) muffle = Mathf.Max(muffle, 900f);
            float ceiling = SoundSpace.shelterCeiling;
            muffle = Mathf.Min(muffle, ceiling);
            if (ceiling != shownCeiling)
            {
                shownCeiling = ceiling;
                filters[roof].cutoffFrequency = ceiling;
                filters[roof].enabled = ceiling < 20000f;
            }
            float quietBeds = SoundSpace.Hush(Mathf.Lerp(1f, indoorShare, indoor));
            float quietRoof = SoundSpace.Hush(1f);
            if (muffle != shownMuffle)
            {
                shownMuffle = muffle;
                for (int i = 0; i < filters.Length; i++)
                {
                    if (i == roof) continue;
                    filters[i].cutoffFrequency = muffle;
                    filters[i].enabled = muffle < 20000f;
                }
            }
            for (int i = 0; i < loops.Length; i++)
            {
                float goal = goals[i] * GameSettings.ambienceVolume;
                AudioSource loop = loops[i];
                float level = loop.volume / (i == roof ? shownRoof : shownBeds);
                float volume = Mathf.MoveTowards(level, goal, dt * Mathf.Max(0.03f, Mathf.Abs(goal - level) * 1.4f)) * (i == roof ? quietRoof : quietBeds);
                if (volume != loop.volume) loop.volume = volume;
                if (volume > 0.0005f && !loop.isPlaying)
                {
                    loop.time = Random.Range(0f, loop.clip.length * 0.9f);
                    loop.Play();
                }
                else if (volume <= 0.0005f && goal <= 0f && loop.isPlaying) loop.Stop();
            }
            shownBeds = quietBeds;
            shownRoof = quietRoof;
        }

        void Mix(float power, float indoor, float cave)
        {
            float outside = Mathf.Lerp(1f, indoorShare, indoor) * Mathf.Lerp(1f, 0.05f, cave);
            switch (Weather.kind)
            {
                case WeatherKind.Rain:
                    goals[rain] = Mathf.Lerp(0.1f, 0.34f, power) * outside * Mathf.Clamp01(power * 6f);
                    goals[gale] = 0.1f * power * outside;
                    goals[roof] = 0.34f * power * indoor;
                    break;
                case WeatherKind.Storm:
                    goals[rain] = Mathf.Lerp(0.12f, 0.48f, power) * outside * Mathf.Clamp01(power * 6f);
                    goals[gale] = 0.36f * power * outside;
                    goals[roof] = 0.48f * power * indoor;
                    break;
                case WeatherKind.Snow:
                    goals[blizzard] = 0.14f * power * outside;
                    break;
                case WeatherKind.Blizzard:
                    goals[blizzard] = 0.5f * power * outside;
                    goals[gale] = 0.14f * power * outside;
                    break;
                case WeatherKind.Tornado:
                    goals[gale] = Mathf.Lerp(0.2f, 0.42f, Tornado.Grip(SoundSpace.ear)) * power * outside;
                    if (Game.terrain != null && Game.terrain.biome == Biome.Island) goals[rain] = 0.1f * power * outside;
                    break;
                case WeatherKind.Eruption:
                    goals[gale] = Mathf.Lerp(0.05f, 0.26f, Volcano.Ash(SoundSpace.ear)) * power * outside;
                    break;
                case WeatherKind.Sandstorm:
                    goals[sand] = 0.5f * power * outside;
                    goals[gale] = 0.13f * power * outside;
                    break;
            }
        }

        bool Build()
        {
            SfxPlayer player = SfxPlayer.instance;
            if (player == null || !player.isReady) return false;
            for (int i = 0; i < beds.Length; i++)
            {
                var holder = new GameObject("Clima " + beds[i]);
                holder.transform.SetParent(transform, false);
                AudioSource loop = holder.AddComponent<AudioSource>();
                loop.playOnAwake = false;
                loop.loop = true;
                loop.clip = player.ClipsOf(beds[i])[0];
                loop.volume = 0f;
                loop.spatialBlend = 0f;
                loop.priority = 16;
                loop.bypassReverbZones = true;
                loops[i] = loop;
                filters[i] = holder.AddComponent<AudioLowPassFilter>();
                filters[i].enabled = false;
            }
            built = true;
            return true;
        }
    }
}
