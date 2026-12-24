using UnityEngine;

namespace Ilhado
{
    public class MoleSound : MonoBehaviour
    {
        enum Track
        {
            Rumble,
            Bore,
            Engine,
            Crush,
            Alarm,
            Breach,
            Overload,
            Blast,
            BlastFar,
            Stop
        }

        const int trackCount = 10;
        const float senseInterval = 0.12f;

        AudioSource[] sources;
        AudioLowPassFilter[] filters;
        float[] levels;
        MoleLibrary library;
        float nextSense;
        float rock;
        float gain = 1f;
        float veil = 1f;
        float cutoff = 22000f;
        float distance;
        Vector3 place;
        float crushing;
        bool breached;
        bool overloaded;
        bool blasted;
        bool stopped;

        public static MoleSound Create(MoleLibrary library)
        {
            var holder = new GameObject("VozDaToupeira");
            var voice = holder.AddComponent<MoleSound>();
            voice.Build(library);
            return voice;
        }

        void Build(MoleLibrary from)
        {
            library = from;
            sources = new AudioSource[trackCount];
            filters = new AudioLowPassFilter[trackCount];
            levels = new float[trackCount];
            for (int i = 0; i < trackCount; i++)
            {
                var holder = new GameObject(((Track)i).ToString());
                holder.transform.SetParent(transform, false);
                AudioSource source = holder.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 1f;
                source.dopplerLevel = 0f;
                source.priority = 4;
                source.minDistance = 1f;
                source.maxDistance = 4000f;
                source.rolloffMode = AudioRolloffMode.Custom;
                source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, AnimationCurve.Constant(0f, 1f, 1f));
                source.volume = 0f;
                sources[i] = source;
                filters[i] = holder.AddComponent<AudioLowPassFilter>();
                filters[i].cutoffFrequency = 22000f;
            }
        }

        public void Crushed() => crushing = Time.time + 0.7f;

        public static float Rock(Vector3 from, Vector3 to)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return 0f;
            const float spacing = 0.7f;
            float length = Vector3.Distance(from, to);
            int steps = Mathf.Max(1, Mathf.CeilToInt(length / spacing));
            float thick = 0f;
            for (int i = 1; i < steps; i++)
            {
                Vector3 spot = Vector3.Lerp(from, to, i / (float)steps);
                if (!terrain.IsInsideCave(spot) && spot.y < terrain.SurfaceHeight(spot.x, spot.z) - 0.3f) thick += length / steps;
            }
            return thick;
        }

        static float Carry(float distance, float reach, float power) => 1f / (1f + Mathf.Pow(distance / reach, power));

        public void Pose(MolePhase phase, Vector3 head, float age, float run, MoleData mole)
        {
            GunAudio ears = GunAudio.instance;
            if (ears == null || !ears.TryListener(out Vector3 ear))
            {
                Hush();
                return;
            }
            Sense(ear, head, phase.state);
            transform.position = place;
            float open = Mathf.Clamp01(1f - rock / 24f);
            float muffled = Mathf.Lerp(260f, 5200f, open * open);
            float ceiling = veil < 1f ? SoundSpace.shelterCeiling : 22000f;
            float tone = phase.state == MoleState.Bore ? Mathf.Min(muffled, ceiling) : cutoff;
            float coming = Mathf.Clamp01(age / MolePlan.warning);
            bool alive = phase.state < MoleState.Dead;
            bool outside = phase.state > MoleState.Bore && alive;
            Loop(Track.Rumble, library.rumble, alive ? Mathf.Lerp(0.55f, 1f, coming) * Carry(distance, 42f, 1.7f) * (outside ? 0.75f : 1f) * veil : 0f, 1f + 0.06f * coming, Mathf.Min(ceiling, Mathf.Min(1800f, tone + 500f)));
            Loop(Track.Bore, library.bore, alive ? Carry(distance, phase.state == MoleState.Bore ? 17f : 20f, 1.9f) * (phase.state == MoleState.Grind ? 0.45f : phase.state == MoleState.Overload ? 0.3f : 1f) * gain : 0f, 0.92f + 0.12f * coming, tone);
            Loop(Track.Engine, library.engine, outside ? 0.9f * Carry(distance, 24f, 1.7f) * gain : 0f, phase.state == MoleState.Overload ? 1f + 0.45f * phase.age / MolePlan.overload : 1f, tone);
            Loop(Track.Crush, library.crushLoop, outside && Time.time < crushing ? 0.95f * Carry(distance, 22f, 1.7f) * gain : 0f, 1f, tone);
            Loop(Track.Alarm, library.alarm, phase.state == MoleState.Overload ? 0.75f * Carry(distance, 32f, 1.7f) * gain : 0f, 1f + 0.12f * phase.age / MolePlan.overload, tone);
            Once(ref breached, Track.Breach, library.breachBoom, age - MolePlan.warning, Carry(distance, 60f, 1.5f) * Mathf.Sqrt(gain), Mathf.Max(700f, cutoff), mole.stopped <= 0f || mole.stopped > MolePlan.warning);
            Once(ref overloaded, Track.Overload, library.overload, age - MolePlan.OverloadAt(run), Carry(distance, 36f, 1.6f) * gain, cutoff, mole.stopped <= 0f);
            float after = age - MolePlan.EndOf(mole, run);
            float power = mole.stopped > 0f ? 0.5f : 1f;
            float near = Carry(distance, 70f, 1.6f) * gain;
            bool first = !blasted;
            Once(ref blasted, Track.Blast, library.detonate, after, near * power, Mathf.Max(500f, cutoff), true);
            if (first && blasted) Shot(Track.BlastFar, library.detonateFar, after, Mathf.Clamp01(Carry(distance, 260f, 1.6f) * (1.1f - near)) * power * veil, Mathf.Min(1800f, ceiling));
            Once(ref stopped, Track.Stop, library.shutdown, mole.stopped > 0f ? age - mole.stopped : -1f, Carry(distance, 34f, 1.7f) * gain, cutoff, true);
            if (phase.state >= MoleState.Dead) sources[(int)Track.Overload].Stop();
        }

        void Sense(Vector3 ear, Vector3 head, MoleState state)
        {
            if (Time.time < nextSense) return;
            nextSense = Time.time + senseInterval;
            distance = Vector3.Distance(ear, head);
            place = head;
            gain = 1f;
            cutoff = 22000f;
            rock = distance < 90f ? Rock(head, ear) : distance;
            veil = SoundSpace.Veil(head);
            if (state == MoleState.Bore)
            {
                gain = veil;
                return;
            }
            bool audible = SoundSpace.Resolve(head, 420f, true, out SoundSpace.Heard heard);
            if (audible)
            {
                gain = Mathf.Max(0.25f, heard.gain);
                cutoff = Mathf.Max(420f, heard.cutoff);
                distance = Mathf.Min(heard.distance, distance * 2f);
                if (!heard.direct) place = heard.position;
            }
            else
            {
                gain = 0.25f;
                cutoff = 420f;
            }
        }

        void Loop(Track track, AudioClip clip, float volume, float pitch, float tone)
        {
            int index = (int)track;
            AudioSource source = sources[index];
            levels[index] = Mathf.MoveTowards(levels[index], Mathf.Clamp01(volume), Time.deltaTime * 2.4f);
            if (clip == null || levels[index] <= 0.002f)
            {
                if (source.isPlaying) source.Stop();
                return;
            }
            source.volume = levels[index];
            source.pitch = pitch;
            filters[index].cutoffFrequency = Mathf.Clamp(tone, 120f, 22000f);
            if (source.isPlaying) return;
            source.clip = clip;
            source.loop = true;
            source.time = Random.Range(0f, clip.length * 0.8f);
            source.Play();
        }

        void Once(
            ref bool done,
            Track track,
            AudioClip clip,
            float late,
            float volume,
            float tone,
            bool allowed
        )
        {
            if (done || late < 0f) return;
            done = true;
            if (allowed) Shot(track, clip, late, volume, tone);
        }

        void Shot(Track track, AudioClip clip, float late, float volume, float tone)
        {
            if (clip == null || late > clip.length - 0.1f || late > 1.2f) return;
            int index = (int)track;
            AudioSource source = sources[index];
            source.clip = clip;
            source.loop = false;
            source.volume = Mathf.Clamp01(volume);
            source.pitch = 1f;
            source.time = Mathf.Max(0f, late);
            filters[index].cutoffFrequency = Mathf.Clamp(tone, 120f, 22000f);
            source.Play();
        }

        void Hush()
        {
            for (int i = 0; i < trackCount; i++)
            {
                if (sources[i].loop && sources[i].isPlaying) sources[i].Stop();
                levels[i] = 0f;
            }
        }

        public bool isSilent
        {
            get
            {
                for (int i = 0; i < trackCount; i++)
                {
                    if (sources[i].isPlaying) return false;
                }
                return true;
            }
        }
    }
}
