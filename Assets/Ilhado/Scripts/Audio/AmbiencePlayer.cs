using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public class AmbiencePlayer : MonoBehaviour
    {
        public enum Layer
        {
            SoftWind,
            NightAir,
            IceWind,
            DryWind,
            Sea,
            Leaves,
            Room,
            Cave
        }

        class Call
        {
            public string name;
            public AudioClip[] clips;
            public float volume;
            public float minGap;
            public float maxGap;
            public float minDistance = 12f;
            public float maxDistance = 34f;
            public float minHeight = 2f;
            public float maxHeight = 7f;
            public float pitchVariance = 0.06f;
            public bool sheltered;
            public float timer;
            public bool ready;
            public int last = -1;
        }

        static readonly string[] loopNames = { "VentoLeve", "ArDaNoite", "VentoGelado", "VentoSeco", "Mar", "Folhas", "Interior", "Caverna" };
        const int layerCount = 8;
        const int voiceCount = 4;
        const int seaDirections = 12;
        const float openCutoff = 22000f;
        const float indoorCutoff = 620f;
        const float caveCutoff = 340f;
        const float senseInterval = 0.5f;
        const float indoorShare = 0.42f;

        public static AmbiencePlayer instance { get; private set; }

        readonly AudioSource[] loops = new AudioSource[layerCount];
        readonly float[] goals = new float[layerCount];
        readonly AudioSource[] voices = new AudioSource[voiceCount];
        readonly AudioLowPassFilter[] voiceFilters = new AudioLowPassFilter[voiceCount];
        static readonly float[] seaSteps = { 6f, 16f, 30f, 48f, 70f, 98f, 132f };
        AudioLowPassFilter outdoorFilter;
        Call birds, doves, gulls, owls, crickets, frogs, gusts, ice, sand, creaks, knocks, drips, breaths;
        float senseTimer;
        float seaGoal;
        float seaPan;
        float seaPanGoal;
        float forestGoal;
        bool pondNear;
        int voiceCursor;
        float shownCutoff = openCutoff;
        float shownPan;
        float shownHush = 1f;
        float shownVeil = 1f;
        float shownLull = 1f;

        public float sea { get; private set; }
        public float forest { get; private set; }
        public float cutoff { get; private set; } = openCutoff;
        public int callCount { get; private set; }
        public string lastCall { get; private set; } = string.Empty;
        public float VolumeOf(Layer layer) => loops[(int)layer] != null ? loops[(int)layer].volume : 0f;
        public bool HasClip(Layer layer) => loops[(int)layer] != null && loops[(int)layer].clip != null;
        public float LengthOf(Layer layer) => HasClip(layer) ? loops[(int)layer].clip.length : 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            instance = null;
        }

        void Awake()
        {
            instance = this;
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                enabled = false;
                return;
            }
            GameObject outdoor = Holder("AmbienteFora");
            GameObject inside = Holder("AmbienteDentro");
            for (int i = 0; i < layerCount; i++) loops[i] = CreateLoop(i < (int)Layer.Room ? outdoor : inside, loopNames[i]);
            outdoorFilter = Filter(outdoor);
            for (int i = 0; i < voiceCount; i++)
            {
                GameObject holder = Holder("AmbienteAvulso_" + i);
                voices[i] = CreateVoice(holder);
                voiceFilters[i] = Filter(holder);
            }
            BuildCalls();
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            bool playing = Game.localPlayer != null && Game.world != null && Game.worldReady && Game.session != null && Game.session.state == SessionState.InGame && Time.timeScale > 0f;
            DayNightCycle cycle = Game.dayNight;
            float night = cycle != null ? cycle.nightBlend : 0f;
            float cave = playing && cycle != null ? cycle.caveDarkness : 0f;
            float indoor = playing && cycle != null ? cycle.indoor * (1f - cave) : 0f;
            for (int i = 0; i < layerCount; i++) goals[i] = 0f;
            if (playing)
            {
                senseTimer -= dt;
                if (senseTimer <= 0f)
                {
                    senseTimer = senseInterval;
                    Sense(Ear());
                }
                Mix(Game.terrain.biome, night, indoor, cave);
            }
            bool menu = !playing && MenuMusic.InMenu();
            if (menu) Shore();
            sea = Mathf.MoveTowards(sea, seaGoal, dt * 0.4f);
            forest = Mathf.MoveTowards(forest, forestGoal, dt * 0.4f);
            seaPan = Mathf.MoveTowards(seaPan, seaPanGoal, dt * 0.8f);
            float gain = GameSettings.ambienceVolume;
            float veil = EarVeil.ambience;
            float quiet = SoundSpace.Hush(Mathf.Lerp(1f, indoorShare, indoor));
            float lull = SoundSpace.lull * veil;
            for (int i = 0; i < layerCount; i++) Fade(loops[i], goals[i] * gain, dt, i < (int)Layer.Room ? quiet : i == (int)Layer.Room ? lull : veil, i < (int)Layer.Room ? shownHush : i == (int)Layer.Room ? shownLull : shownVeil);
            shownLull = lull;
            shownVeil = veil;
            float pan = seaPan * (1f - indoor);
            if (pan != shownPan && loops[(int)Layer.Sea] != null)
            {
                shownPan = pan;
                loops[(int)Layer.Sea].panStereo = pan;
            }
            float open = 1f - Mathf.Max(indoor, cave);
            float closed = Mathf.Lerp(indoorCutoff, caveCutoff, cave);
            cutoff = Mathf.Min(closed * Mathf.Pow(openCutoff / closed, open * open), SoundSpace.shelterCeiling);
            if (cutoff != shownCutoff)
            {
                shownCutoff = cutoff;
                outdoorFilter.cutoffFrequency = cutoff;
                for (int i = 0; i < voiceCount; i++)
                {
                    if (voices[i].isPlaying && voiceFilters[i].enabled) voiceFilters[i].cutoffFrequency = cutoff;
                }
            }
            if (quiet != shownHush)
            {
                for (int i = 0; i < voiceCount; i++) if (voices[i].isPlaying && voiceFilters[i].enabled) voices[i].volume *= quiet / shownHush;
                shownHush = quiet;
            }
            if (playing) RunCalls(Game.terrain.biome, night, indoor, cave, gain, dt);
            else if (menu)
            {
                Run(birds, true, 0f, 0f, gain, dt);
                Run(doves, true, 0f, 0f, gain, dt);
                Run(gulls, true, 0f, 0f, gain, dt);
            }
        }

        void Shore()
        {
            seaGoal = 0.85f;
            seaPanGoal = 0f;
            forestGoal = 0.6f;
            goals[(int)Layer.SoftWind] = 0.16f;
            goals[(int)Layer.Leaves] = 0.06f;
            goals[(int)Layer.Sea] = 0.23f * sea;
        }

        void Mix(Biome biome, float night, float indoor, float cave)
        {
            float day = 1f - night;
            float outside = Mathf.Lerp(1f, indoorShare, indoor) * Mathf.Lerp(1f, 0.07f, cave);
            float leaves = 0.1f;
            switch (biome)
            {
                case Biome.Tundra:
                    goals[(int)Layer.IceWind] = Mathf.Lerp(0.2f, 0.15f, night) * outside;
                    goals[(int)Layer.NightAir] = 0.24f * night * outside;
                    leaves = 0.045f;
                    break;
                case Biome.Desert:
                    goals[(int)Layer.DryWind] = Mathf.Lerp(0.19f, 0.06f, night) * outside;
                    goals[(int)Layer.NightAir] = 0.32f * night * outside;
                    leaves = 0.03f;
                    break;
                case Biome.Cavern:
                    goals[(int)Layer.NightAir] = 0.1f * outside;
                    leaves = 0f;
                    break;
                default:
                    goals[(int)Layer.SoftWind] = 0.25f * day * outside;
                    goals[(int)Layer.NightAir] = 0.34f * night * outside;
                    break;
            }
            goals[(int)Layer.Leaves] = leaves * (0.12f + 0.88f * forest) * Mathf.Lerp(1f, 0.55f, night) * outside;
            goals[(int)Layer.Sea] = 0.23f * sea * outside;
            goals[(int)Layer.Room] = 0.44f * indoor;
            goals[(int)Layer.Cave] = Mathf.Max(0.5f * cave, biome == Biome.Cavern ? 0.2f * outside : 0f);
        }

        void Sense(Vector3 ear)
        {
            TerrainGenerator terrain = Game.terrain;
            forestGoal = terrain.ForestAt(ear.x, ear.z);
            float level = terrain.seaLevel;
            float nearest = float.MaxValue;
            Vector3 pull = Vector3.zero;
            float total = 0f;
            for (int d = 0; d < seaDirections; d++)
            {
                float angle = d * (Mathf.PI * 2f / seaDirections);
                float x = Mathf.Sin(angle);
                float z = Mathf.Cos(angle);
                for (int s = 0; s < seaSteps.Length; s++)
                {
                    float reach = seaSteps[s];
                    float px = ear.x + x * reach;
                    float pz = ear.z + z * reach;
                    if (terrain.GetHeight(px, pz) > level || terrain.DryAt(px, pz) || terrain.shape.InPond(px, pz, 6f)) continue;
                    nearest = Mathf.Min(nearest, reach);
                    float weight = 1f / reach;
                    pull += new Vector3(x, 0f, z) * weight;
                    total += weight;
                    break;
                }
            }
            float height = Mathf.Max(0f, ear.y - level);
            float distance = nearest < float.MaxValue ? Mathf.Sqrt(nearest * nearest + height * height) : 400f;
            float closeness = 1f - Mathf.Clamp01((distance - 8f) / 130f);
            seaGoal = closeness * closeness;
            Transform view = View();
            seaPanGoal = total > 0f && view != null ? Mathf.Clamp(Vector3.Dot(pull / total, view.right), -1f, 1f) * 0.55f : 0f;
            pondNear = terrain.shape.InPond(ear.x, ear.z, 30f);
        }

        void RunCalls(Biome biome, float night, float indoor, float cave, float gain, float dt)
        {
            bool dark = night > 0.6f;
            bool bright = night < 0.35f;
            bool open = cave < 0.4f;
            bool island = biome == Biome.Island;
            bool woods = forest > 0.2f;
            if (Weather.intensity01 > 0.35f && Weather.kind != WeatherKind.Clear && Weather.kind != WeatherKind.Heat && Weather.kind != WeatherKind.Fog) bright = dark = false;
            Run(birds, island && bright && open, indoor, cave, gain, dt);
            Run(doves, island && bright && open && woods, indoor, cave, gain, dt);
            Run(gulls, island && bright && open && sea > 0.3f, indoor, cave, gain, dt);
            Run(owls, dark && open && woods && biome != Biome.Desert && biome != Biome.Cavern, indoor, cave, gain, dt);
            Run(crickets, dark && open && biome != Biome.Tundra && biome != Biome.Cavern, indoor, cave, gain, dt);
            Run(frogs, dark && open && pondNear && biome != Biome.Tundra && biome != Biome.Cavern, indoor, cave, gain, dt);
            Run(gusts, open && biome == Biome.Tundra, indoor, cave, gain, dt);
            Run(ice, open && biome == Biome.Tundra, indoor, cave, gain, dt);
            Run(sand, open && biome == Biome.Desert, indoor, cave, gain, dt);
            Run(creaks, indoor > 0.7f, indoor, cave, gain, dt);
            Run(knocks, indoor > 0.7f, indoor, cave, gain, dt);
            Run(drips, cave > 0.35f || biome == Biome.Cavern && indoor < 0.5f, indoor, cave, gain, dt);
            Run(breaths, cave > 0.6f, indoor, cave, gain, dt);
        }

        void Run(Call call, bool allowed, float indoor, float cave, float gain, float dt)
        {
            if (!allowed)
            {
                call.ready = false;
                return;
            }
            if (!call.ready)
            {
                call.ready = true;
                call.timer = Random.Range(call.minGap * 0.3f, call.maxGap);
            }
            call.timer -= dt;
            if (call.timer > 0f) return;
            call.timer = Random.Range(call.minGap, call.maxGap);
            float volume = call.volume * gain * (call.sheltered ? 1f : shownHush * Mathf.Lerp(1f, 0.45f, indoor) * Mathf.Lerp(1f, 0.1f, cave));
            Emit(call, volume);
        }

        void Emit(Call call, float volume)
        {
            if (call.clips == null || call.clips.Length == 0 || volume <= 0.0005f) return;
            int index = Random.Range(0, call.clips.Length);
            if (index == call.last) index = (index + 1) % call.clips.Length;
            call.last = index;
            int slot = -1;
            for (int i = 0; i < voiceCount; i++)
            {
                int candidate = (voiceCursor + i) % voiceCount;
                if (voices[candidate].isPlaying) continue;
                slot = candidate;
                break;
            }
            if (slot < 0) return;
            voiceCursor = (slot + 1) % voiceCount;
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float distance = Random.Range(call.minDistance, call.maxDistance);
            Vector3 offset = new Vector3(Mathf.Sin(angle) * distance, Random.Range(call.minHeight, call.maxHeight), Mathf.Cos(angle) * distance);
            AudioSource voice = voices[slot];
            voice.transform.position = Ear() + offset;
            voice.clip = call.clips[index];
            voice.volume = Mathf.Clamp01(volume * Random.Range(0.75f, 1f));
            voice.pitch = 1f + Random.Range(-call.pitchVariance, call.pitchVariance);
            voiceFilters[slot].enabled = !call.sheltered;
            voice.bypassReverbZones = !call.sheltered;
            voice.reverbZoneMix = SoundSpace.earWet;
            voiceFilters[slot].cutoffFrequency = cutoff;
            voice.Play();
            callCount++;
            lastCall = call.name;
        }

        static void Fade(AudioSource loop, float goal, float dt, float quiet, float before)
        {
            if (loop == null || loop.clip == null) return;
            float level = loop.volume / before;
            float volume = Mathf.MoveTowards(level, goal, dt * Mathf.Max(0.02f, Mathf.Abs(goal - level) * 0.9f)) * quiet;
            if (volume != loop.volume) loop.volume = volume;
            if (volume > 0.0005f)
            {
                if (loop.isPlaying) return;
                loop.time = Random.Range(0f, loop.clip.length * 0.95f);
                loop.Play();
            }
            else if (goal <= 0f && loop.isPlaying) loop.Stop();
        }

        static Vector3 Ear()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null) return Game.session != null && Game.session.menuCamera != null ? Game.session.menuCamera.transform.position : Vector3.zero;
            return player.cameraRig != null ? player.cameraRig.eyePosition : player.transform.position + Vector3.up * 1.6f;
        }

        static Transform View()
        {
            PlayerAgent player = Game.localPlayer;
            return player != null && player.cameraRig != null && player.cameraRig.worldCamera != null ? player.cameraRig.worldCamera.transform : null;
        }

        GameObject Holder(string label)
        {
            var holder = new GameObject(label);
            holder.transform.SetParent(transform, false);
            return holder;
        }

        static AudioLowPassFilter Filter(GameObject holder)
        {
            var filter = holder.AddComponent<AudioLowPassFilter>();
            filter.cutoffFrequency = openCutoff;
            filter.lowpassResonanceQ = 0.8f;
            return filter;
        }

        static AudioSource CreateLoop(GameObject holder, string clipName)
        {
            var loop = holder.AddComponent<AudioSource>();
            loop.playOnAwake = false;
            loop.loop = true;
            loop.clip = Resources.Load<AudioClip>("Ambience/Loops/" + clipName);
            loop.volume = 0f;
            loop.spatialBlend = 0f;
            loop.bypassReverbZones = true;
            loop.priority = 20;
            return loop;
        }

        static AudioSource CreateVoice(GameObject holder)
        {
            var voice = holder.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.loop = false;
            voice.spatialBlend = 0.9f;
            voice.bypassReverbZones = true;
            voice.rolloffMode = AudioRolloffMode.Linear;
            voice.minDistance = 5f;
            voice.maxDistance = 80f;
            voice.dopplerLevel = 0f;
            voice.priority = 180;
            return voice;
        }

        void BuildCalls()
        {
            birds = new Call { name = "Passaro", volume = 0.075f, minGap = 18f, maxGap = 60f };
            doves = new Call { name = "Rola", volume = 0.09f, minGap = 50f, maxGap = 140f, minDistance = 20f, maxDistance = 45f };
            gulls = new Call { name = "Gaivota", volume = 0.07f, minGap = 45f, maxGap = 130f, minDistance = 25f, maxDistance = 55f, minHeight = 8f, maxHeight = 20f };
            owls = new Call { name = "Coruja", volume = 0.11f, minGap = 55f, maxGap = 150f, minDistance = 22f, maxDistance = 50f };
            crickets = new Call { name = "Grilo", volume = 0.032f, minGap = 24f, maxGap = 75f, minDistance = 8f, maxDistance = 22f, minHeight = -1.4f, maxHeight = -1f };
            frogs = new Call { name = "Sapo", volume = 0.07f, minGap = 25f, maxGap = 80f, minDistance = 10f, maxDistance = 26f, minHeight = -1.4f, maxHeight = -1f };
            gusts = new Call { name = "Rajada", volume = 0.13f, minGap = 28f, maxGap = 80f, minDistance = 10f, maxDistance = 25f };
            ice = new Call { name = "Gelo", volume = 0.16f, minGap = 70f, maxGap = 190f, minDistance = 25f, maxDistance = 60f, minHeight = -2f, maxHeight = 0f };
            sand = new Call { name = "Areia", volume = 0.085f, minGap = 32f, maxGap = 90f, minDistance = 8f, maxDistance = 20f, minHeight = -1f, maxHeight = 1f };
            creaks = new Call { name = "Rangido", volume = 0.11f, minGap = 40f, maxGap = 120f, minDistance = 3f, maxDistance = 8f, minHeight = -1f, maxHeight = 2.5f, sheltered = true };
            knocks = new Call { name = "Estalo", volume = 0.3f, minGap = 35f, maxGap = 110f, minDistance = 3f, maxDistance = 9f, minHeight = -1f, maxHeight = 2.5f, sheltered = true };
            drips = new Call { name = "Gota", volume = 0.13f, minGap = 6f, maxGap = 24f, minDistance = 4f, maxDistance = 20f, minHeight = -1f, maxHeight = 2f, pitchVariance = 0.12f, sheltered = true };
            breaths = new Call { name = "Sopro", volume = 0.24f, minGap = 45f, maxGap = 130f, minDistance = 8f, maxDistance = 24f, sheltered = true };
            var calls = new[] { birds, doves, gulls, owls, crickets, frogs, gusts, ice, sand, creaks, knocks, drips, breaths };
            AudioClip[] all = Resources.LoadAll<AudioClip>("Ambience/OneShots");
            var found = new System.Collections.Generic.List<AudioClip>();
            foreach (Call call in calls)
            {
                found.Clear();
                foreach (AudioClip clip in all)
                {
                    if (clip != null && clip.name.StartsWith(call.name + "_", System.StringComparison.Ordinal)) found.Add(clip);
                }
                call.clips = found.ToArray();
                if (call.clips.Length == 0) Debug.LogWarning("[Ambiente] Sem sons para " + call.name);
            }
        }
    }
}
