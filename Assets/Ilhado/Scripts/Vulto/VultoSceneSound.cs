using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    internal sealed class VultoSceneSound
    {
        const string folder = "Vulto/";
        const int voiceCount = 6;
        const int stepCount = 6;

        readonly GameObject holder;
        readonly AudioSource[] voices = new AudioSource[voiceCount];
        readonly AudioClip[] steps = new AudioClip[stepCount];
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        readonly Dictionary<string, AudioSource> loops = new Dictionary<string, AudioSource>();
        readonly bool mute;
        int nextVoice;
        int nextStep;

        static readonly string[] names = { "quebra", "sumiu", "porta_abre", "porta_fecha", "vazio", "chuva", "porta_luz", "queda", "pano" };

        public VultoSceneSound(GameObject holder)
        {
            this.holder = holder;
            mute = SaveFolders.isAutopilot && AutoPilotFilme.current == null && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-sound") < 0;
            for (int i = 0; i < voiceCount; i++) voices[i] = Voice(false);
            foreach (string name in names) clips[name] = Resources.Load<AudioClip>(folder + name);
            for (int i = 0; i < stepCount; i++) steps[i] = Resources.Load<AudioClip>(folder + "passo_" + (i + 1));
        }

        public static void Foresee()
        {
            foreach (string name in names) Resources.LoadAsync<AudioClip>(folder + name);
            for (int i = 0; i < stepCount; i++) Resources.LoadAsync<AudioClip>(folder + "passo_" + (i + 1));
        }

        AudioSource Voice(bool loop)
        {
            var source = holder.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.loop = loop;
            source.ignoreListenerVolume = true;
            source.bypassListenerEffects = true;
            source.bypassReverbZones = true;
            source.priority = 0;
            source.mute = mute;
            return source;
        }

        public void Play(string name, float volume = 1f, float pan = 0f, float pitch = 1f)
        {
            if (clips.TryGetValue(name, out AudioClip clip)) Start(clip, volume, pan, pitch);
        }

        public void Step(float volume, float pan)
        {
            AudioClip clip = steps[nextStep];
            nextStep = (nextStep + 1) % stepCount;
            Start(clip, volume, pan, Random.Range(0.985f, 1.015f));
        }

        void Start(AudioClip clip, float volume, float pan, float pitch)
        {
            if (clip == null) return;
            AudioSource voice = voices[nextVoice];
            nextVoice = (nextVoice + 1) % voiceCount;
            voice.Stop();
            voice.clip = clip;
            voice.volume = volume * GameSettings.masterVolume;
            voice.panStereo = pan;
            voice.pitch = pitch;
            voice.Play();
        }

        public void Loop(string name, float volume, float pan = 0f, float pitch = 1f)
        {
            if (!loops.TryGetValue(name, out AudioSource source))
            {
                if (volume <= 0f || !clips.TryGetValue(name, out AudioClip clip) || clip == null) return;
                source = Voice(true);
                source.clip = clip;
                loops[name] = source;
            }
            source.volume = volume * GameSettings.masterVolume;
            source.panStereo = pan;
            source.pitch = pitch;
            if (volume > 0f && !source.isPlaying) source.Play();
            else if (volume <= 0f && source.isPlaying) source.Stop();
        }

        public void Silence()
        {
            foreach (AudioSource voice in voices) if (voice != null) voice.Stop();
            foreach (AudioSource loop in loops.Values) if (loop != null) loop.Stop();
        }
    }
}
