using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class BaseLight : NetworkBehaviour, IInteractable
    {
        public Light lamp;
        public GameObject litParts;
        public GameObject darkParts;
        public ParticleSystem flame;
        public SoundLoop voice;
        public Transform swing;
        public string noun = "a tocha";
        public SfxId lightSound = SfxId.TorchLight;
        public SfxId douseSound = SfxId.LampSwitch;
        public float dousePitch = 1f;
        public float intensity = 4f;
        public float range = 10f;
        public float flicker = 0.25f;
        public float flickerSpeed = 6f;
        public float sway = 0.02f;
        public float swingAngle;
        public float interactRange = 4f;

        public NetworkVariable<bool> lit = new NetworkVariable<bool>(true);

        const float supportInterval = 2.5f;
        const float smokeReach = 45f;
        const float switchReach = 16f;
        const float douseHaste = 3.5f;
        const float farReach = 110f;
        const int farPause = 4;

        StructurePiece piece;
        LampShade shade;
        ParticleSystem[] flames;
        Vector3 home;
        Quaternion rest = Quaternion.identity;
        float seed;
        float level;
        float nextRequestTime;
        float supportTime;
        int loose;
        string lightPrompt;
        string dousePrompt;
        bool headless;
        bool settled;

        public bool isUsable => IsSpawned && (piece == null || piece.isAlive);
        public bool isWarm => isUsable && lit.Value && flame != null;

        void Awake()
        {
            piece = GetComponent<StructurePiece>();
            headless = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;
            lightPrompt = "[E] Acender " + noun;
            dousePrompt = "[E] Apagar " + noun;
            if (swing != null) rest = swing.localRotation;
            if (lamp == null) return;
            home = lamp.transform.localPosition;
            if (headless) lamp.enabled = false;
            else shade = LampShade.Of(lamp, transform);
        }

        public override void OnNetworkSpawn()
        {
            Vector3 place = transform.position;
            seed = Mathf.Repeat(place.x * 3.71f + place.y * 5.13f + place.z * 7.37f, 97f);
            supportTime = Time.time + 8f + seed * 0.02f;
            lit.OnValueChanged += OnLitChanged;
            level = lit.Value ? 1f : 0f;
            Show(lit.Value, true);
        }

        public override void OnNetworkDespawn() => lit.OnValueChanged -= OnLitChanged;

        public string GetPrompt(PlayerAgent viewer) => viewer == null || !isUsable ? null : !BuildingSystem.IsAlly(piece, viewer) ? null : lit.Value ? dousePrompt : lightPrompt;

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && isUsable && BuildingSystem.IsAlly(piece, viewer);

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer)) SwitchRpc(!lit.Value);
        }

        [Rpc(SendTo.Server)]
        void SwitchRpc(bool on, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !CanInteract(player) || Time.time < nextRequestTime) return;
            if (Vector3.Distance(player.eyePosition, piece != null ? piece.center : transform.position) > interactRange + 1.5f || !InteractSight.ServerReaches(player, this)) return;
            nextRequestTime = Time.time + 0.2f;
            lit.Value = on;
        }

        void OnLitChanged(bool previous, bool on)
        {
            Show(on, false);
            Sfx.PlayAt(on ? lightSound : douseSound, lamp != null ? lamp.transform.position : transform.position, 0.8f, on ? 1f : dousePitch, switchReach);
        }

        void Show(bool on, bool instant)
        {
            if (litParts != null) litParts.SetActive(on);
            if (darkParts != null) darkParts.SetActive(!on);
            if (headless) return;
            if (flame != null)
            {
                HastenFlame(on ? 1f : douseHaste);
                if (on) flame.Play(true);
                else flame.Stop(true, instant ? ParticleSystemStopBehavior.StopEmittingAndClear : ParticleSystemStopBehavior.StopEmitting);
            }
            if (voice == null) return;
            if (voice.clip == null) voice.clip = FireAudio.Crackle();
            if (on) voice.Play();
            else voice.Stop();
        }

        void HastenFlame(float speed)
        {
            if (flames == null) flames = flame.GetComponentsInChildren<ParticleSystem>(true);
            for (int i = 0; i < flames.Length; i++)
            {
                ParticleSystem.MainModule main = flames[i].main;
                main.simulationSpeed = speed;
            }
        }

        void HoldOn()
        {
            if (Time.time < supportTime || piece == null || !piece.isAlive || !Game.worldReady || Game.building == null) return;
            supportTime = Time.time + supportInterval;
            loose = Game.building.HasSupport(piece) ? 0 : loose + 1;
            if (loose > 1) piece.ServerDestroy(true);
        }

        bool Dozes()
        {
            if (shade.distance <= smokeReach) return false;
            return !shade.seen && (shade.distance < farReach || (Time.frameCount + (int)seed) % farPause != 0);
        }

        void Update()
        {
            if (IsServer && IsSpawned) HoldOn();
            if (headless || lamp == null || !IsSpawned) return;
            bool alive = piece == null || piece.isAlive;
            bool steady = alive && level == (lit.Value ? 1f : 0f) && !MoleTremor.active;
            if (steady && settled) return;
            settled = steady && swingAngle <= 0f && (!lit.Value || flame == null && flicker <= 0f && sway <= 0f);
            level = Mathf.MoveTowards(level, lit.Value && alive ? 1f : 0f, Time.deltaTime * (lit.Value ? 4f : 7f));
            if (!alive && flame != null && flame.isEmitting) Show(false, false);
            bool on = level > 0.01f;
            if (lamp.enabled != on) lamp.enabled = on;
            float time = Time.time;
            float tremor = MoleTremor.active ? MoleTremor.At(transform.position) : 0f;
            if (tremor > 0.02f)
            {
                float throb = Mathf.PerlinNoise(time * 21f, seed);
                level = Mathf.Min(level, 1f - tremor * (throb > 0.62f ? 0.85f : 0.25f * throb));
            }
            float arc = swingAngle + tremor * 26f;
            if (swing != null && arc > 0f) swing.localRotation = rest * Quaternion.Euler(Mathf.Sin(time * 1.1f + seed) * arc, 0f, Mathf.Sin(time * 0.83f + seed * 1.7f) * arc * 0.7f);
            if (!on || steady && Dozes()) return;
            float slow = Mathf.PerlinNoise(time * flickerSpeed * 0.3f, seed);
            float fast = Mathf.PerlinNoise(time * flickerSpeed, seed + 17.3f);
            float glow = 1f + flicker * (slow * 0.65f + fast * 0.35f - 0.5f) * 2f;
            if (sway > 0f) lamp.transform.localPosition = home + new Vector3(Mathf.PerlinNoise(time * 2.3f, seed + 3f) - 0.5f, (fast - 0.5f) * 0.7f, Mathf.PerlinNoise(time * 2.1f, seed + 29f) - 0.5f) * (sway * 2f);
            shade.Shine(intensity * glow * level * level, range);
            if (flame != null && shade.distance < smokeReach) FxLights.Submit(lamp.transform.position, range * 0.6f, lamp.color, shade.strength * 0.6f);
        }
    }
}
