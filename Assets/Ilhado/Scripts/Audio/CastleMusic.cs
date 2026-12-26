using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public class CastleMusic : MonoBehaviour
    {
        const string folder = "Ambience/Castle/";
        const float loudest = 0.42f;
        const float settle = 14f;
        const float fadeIn = 7f;
        const float fadeOut = 5f;
        const float calmAfterHurt = 25f;

        static readonly string[] pieces = { "SalaoOco", "PedraEArco" };

        public float restMin = 150f;
        public float restMax = 300f;

        AudioSource source;
        ResourceRequest request;
        float level;
        float wait;
        bool here;
        int piece = -1;
        float hurtAt = -100f;

        public static CastleMusic instance { get; private set; }

        public float volume => source != null && source.isPlaying ? source.volume : 0f;
        public bool isPlaying => source != null && source.isPlaying;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        void Awake()
        {
            instance = this;
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                enabled = false;
                return;
            }
            var holder = new GameObject("MusicaDoCastelo");
            holder.transform.SetParent(transform, false);
            source = holder.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.volume = 0f;
            source.spatialBlend = 0f;
            source.bypassReverbZones = true;
            source.priority = 12;
            GameEvents.localDamaged += Hurt;
        }

        void OnDestroy()
        {
            GameEvents.localDamaged -= Hurt;
            if (instance == this) instance = null;
        }

        public void Hurry() => wait = 0f;

        void Hurt(DamageInfo info) => hurtAt = Time.time;

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (Time.timeScale <= 0f) return;
            bool wanted = Within();
            if (wanted && !here) wait = Mathf.Max(wait, settle);
            here = wanted;
            if (source.isPlaying)
            {
                level = Mathf.MoveTowards(level, wanted ? 1f : 0f, dt / (wanted ? fadeIn : fadeOut));
                if (level <= 0f)
                {
                    source.Stop();
                    wait = settle;
                }
            }
            else
            {
                level = 0f;
                wait = Mathf.Max(0f, wait - dt);
                if (wanted && wait <= 0f) Begin();
            }
            source.volume = level * level * (3f - 2f * level) * loudest * GameSettings.musicVolume * SoundSpace.lull * EarVeil.ambience;
        }

        bool Within()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || !player.isAlive || !CavernSound.here || CavernSound.castle < 0.95f) return false;
            if (Time.time - hurtAt < calmAfterHurt || BossBase.all.Count > 0) return false;
            return Game.dayNight != null && Game.dayNight.indoor > 0.4f || CavernSound.throne > 0.95f;
        }

        void Begin()
        {
            int next = CavernSound.throne > 0.5f ? 0 : 1;
            if (next != piece)
            {
                piece = next;
                source.clip = null;
                request = Resources.LoadAsync<AudioClip>(folder + pieces[piece]);
            }
            if (source.clip == null)
            {
                if (!request.isDone) return;
                source.clip = request.asset as AudioClip;
            }
            wait = Random.Range(restMin, restMax);
            if (source.clip == null) return;
            source.time = 0f;
            source.Play();
        }
    }
}
