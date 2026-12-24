using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public class MenuMusic : MonoBehaviour
    {
        const string clipPath = "Ambience/Menu/DoisVioloes";
        const float loudest = 0.7f;
        const float firstWait = 3f;
        const float fadeIn = 6f;
        const float fadeOut = 2.5f;

        public float restMin = 35f;
        public float restMax = 60f;

        AudioSource source;
        float level;
        float wait;
        bool here;

        public static MenuMusic instance { get; private set; }

        public float volume => source != null && source.isPlaying ? source.volume : 0f;
        public bool isPlaying => source != null && source.isPlaying;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public static bool InMenu() => Game.localPlayer == null && Game.session != null && Game.session.state == SessionState.Menu;

        void Awake()
        {
            instance = this;
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                enabled = false;
                return;
            }
            var holder = new GameObject("MusicaDoMenu");
            holder.transform.SetParent(transform, false);
            source = holder.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.volume = 0f;
            source.spatialBlend = 0f;
            source.bypassReverbZones = true;
            source.priority = 10;
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            bool menu = InMenu();
            if (menu && !here) wait = firstWait;
            here = menu;
            if (!menu)
            {
                if (!source.isPlaying) return;
                level = Mathf.MoveTowards(level, 0f, dt / fadeOut);
                if (level <= 0f) source.Stop();
            }
            else if (source.isPlaying) level = Mathf.MoveTowards(level, 1f, dt / fadeIn);
            else if (Application.isFocused || Application.runInBackground)
            {
                wait -= dt;
                if (wait <= 0f) Begin();
            }
            source.volume = level * level * (3f - 2f * level) * loudest * GameSettings.musicVolume;
        }

        void Begin()
        {
            if (source.clip == null) source.clip = Resources.Load<AudioClip>(clipPath);
            wait = Random.Range(restMin, restMax);
            if (source.clip == null) return;
            source.time = 0f;
            source.Play();
        }
    }
}
