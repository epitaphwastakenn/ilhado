using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class AuroraNet : NetworkBehaviour
    {
        public const string centralHook = "aurora_central";
        public const string relayHook = "aurora_rele";
        public const string lampHook = "aurora_luz";
        public const int relaysNeeded = 3;
        public const float listenSeconds = 1200f;
        public const float restSeconds = 480f;
        public const float reach = 4.6f;
        const float newsSeconds = 5f;

        public static readonly Color tint = new Color(0.4f, 0.95f, 0.78f, 1f);
        public static readonly Color patrolColor = new Color(0.42f, 0.64f, 1f, 1f);

        [NonSerialized] public NetworkVariable<AuroraState> state = new NetworkVariable<AuroraState>();
        [NonSerialized] public NetworkVariable<AuroraIntel> intel = new NetworkVariable<AuroraIntel>();
        [NonSerialized] public NetworkVariable<AuroraCatch> caught = new NetworkVariable<AuroraCatch>();
        [NonSerialized] public NetworkList<AuroraPatrol> patrols = new NetworkList<AuroraPatrol>();

        readonly List<PieceHooks.Hook> relays = new List<PieceHooks.Hook>();
        readonly List<PieceHooks.Hook> found = new List<PieceHooks.Hook>();
        readonly List<GameObject> props = new List<GameObject>();
        PieceHooks.Hook central;
        AuroraState shown;
        int surveyed = -1;

        public static AuroraNet instance { get; private set; }

        public bool exists { get; private set; }
        public AuroraPoint centralPoint { get; private set; }
        public readonly List<AuroraPoint> relayPoints = new List<AuroraPoint>();

        public double clock => IsSpawned && NetworkManager != null ? NetworkManager.ServerTime.Time : 0d;
        public int relayCount => relays.Count;
        public int alignedCount => Bits(state.Value.aligned);
        public bool isReady => exists && alignedCount >= relays.Count;
        public bool isOn => IsSpawned && state.Value.until > clock;
        public bool isResting => IsSpawned && !isOn && state.Value.rest > clock;
        public float listenLeft => Mathf.Max(0f, (float)(state.Value.until - clock));
        public float restLeft => Mathf.Max(0f, (float)(state.Value.rest - clock));

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public override void OnNetworkSpawn()
        {
            instance = this;
            surveyed = -1;
            shown = state.Value;
            state.OnValueChanged += OnState;
            if (IsServer && Game.save != null) Game.save.capturing += OnCapturing;
        }

        public override void OnNetworkDespawn()
        {
            state.OnValueChanged -= OnState;
            if (Game.save != null) Game.save.capturing -= OnCapturing;
            Clear();
            restored = false;
            exists = false;
            if (instance == this) instance = null;
        }

        void Update()
        {
            if (!IsSpawned || !Game.worldReady) return;
            if (surveyed != PieceHooks.version) Survey();
            if (IsServer && exists && Game.world != null && Game.world.contentReady) ServerTick();
        }

        static int Bits(int mask)
        {
            int count = 0;
            for (; mask != 0; mask &= mask - 1) count++;
            return count;
        }

        public bool IsPowered(int relay) => (state.Value.powered & 1 << relay) != 0;

        public bool IsAligned(int relay) => (state.Value.aligned & 1 << relay) != 0;

        void Survey()
        {
            surveyed = PieceHooks.version;
            Clear();
            relays.Clear();
            found.Clear();
            PieceHooks.Collect(relayHook, found);
            found.Sort((a, b) => a.position.x != b.position.x ? a.position.x.CompareTo(b.position.x) : a.position.z.CompareTo(b.position.z));
            for (int i = 0; i < found.Count && relays.Count < relaysNeeded; i++) if (!Doubled(found[i])) relays.Add(found[i]);
            exists = PieceHooks.TryFind(centralHook, out central) && relays.Count == relaysNeeded;
            if (!exists) return;
            centralPoint = Raise(central, -1);
            for (int i = 0; i < relays.Count; i++) relayPoints.Add(Raise(relays[i], i));
            found.Clear();
            PieceHooks.Collect(lampHook, found);
            for (int i = 0; i < found.Count; i++) Keep(AuroraLamp.Raise(found[i], RelayAt(found[i].site)));
        }

        bool Doubled(PieceHooks.Hook hook)
        {
            for (int i = 0; i < relays.Count; i++) if (relays[i].site == hook.site && (relays[i].position - hook.position).sqrMagnitude < 900f) return true;
            return false;
        }

        int RelayAt(int site)
        {
            for (int i = 0; i < relays.Count; i++) if (relays[i].site == site) return i;
            return -1;
        }

        AuroraPoint Raise(PieceHooks.Hook hook, int relay)
        {
            var point = AuroraPoint.Raise(hook, relay);
            props.Add(point.gameObject);
            Keep(AuroraLamp.Raise(new PieceHooks.Hook { tag = lampHook, position = hook.position + Vector3.up * 1.1f, yaw = hook.yaw, size = new Vector3(3f, 0f, 0f), site = hook.site }, relay));
            return point;
        }

        void Keep(AuroraLamp lamp)
        {
            if (lamp != null) props.Add(lamp.gameObject);
        }

        void Clear()
        {
            for (int i = 0; i < props.Count; i++) if (props[i] != null) Destroy(props[i]);
            props.Clear();
            relayPoints.Clear();
            centralPoint = null;
        }

        public string RelayName(int relay)
        {
            PoiGenerator pois = Game.pois;
            int site = relay >= 0 && relay < relays.Count ? relays[relay].site : -1;
            string name = pois != null && pois.pois != null && site >= 0 && site < pois.pois.Count ? pois.pois[site].name : null;
            return string.IsNullOrEmpty(name) ? "Retransmissor " + (relay + 1) : name;
        }

        static string Short(string name)
        {
            const string head = "Retransmissor ";
            string rest = name.StartsWith(head) ? name.Substring(head.Length) : name;
            return rest.StartsWith("do ") || rest.StartsWith("da ") ? rest.Substring(3) : rest;
        }

        public string Missing()
        {
            string text = string.Empty;
            for (int i = 0; i < relays.Count; i++) if (!IsAligned(i)) text += (text.Length > 0 ? ", " : string.Empty) + Short(RelayName(i));
            return text;
        }

        public static int Minutes(float seconds) => Mathf.Max(1, Mathf.CeilToInt(seconds / 60f));

        public static string Soon(float seconds) => seconds < 45f ? "a qualquer momento" : "em " + Minutes(seconds) + " min";

        void OnState(AuroraState before, AuroraState after)
        {
            before = shown;
            shown = after;
            if (!exists || Game.localPlayer == null) return;
            for (int i = 0; i < relays.Count; i++)
            {
                Vector3 spot = relays[i].position + Vector3.up;
                int bit = 1 << i;
                if ((after.powered & bit) != 0 && (before.powered & bit) == 0 && after.until <= clock)
                {
                    Sfx.PlayAt(SfxId.LampSwitch, spot, 1f, 0.7f, 30f);
                    Sfx.PlayAt(SfxId.GeneratorStart, spot, 0.8f, 1.05f, 60f);
                }
                if ((after.aligned & bit) == 0 || (before.aligned & bit) != 0) continue;
                Sfx.PlayAt(SfxId.WrenchFix, spot, 0.7f, 1.2f, 30f);
                Sfx.Play(SfxId.Notify, 0.7f, 1.15f);
                int ready = Bits(after.aligned);
                GameEvents.Notify(RelayName(i) + " no ar. " + (ready < relays.Count ? "Sinal em " + ready + " de " + relays.Count + "." : "Os " + relays.Count + " respondem: falta a alavanca da central."), tint);
            }
            bool was = before.until > clock;
            bool now = after.until > clock;
            if (now && !was && clock - after.since < newsSeconds)
            {
                Vector3 spot = central.position + Vector3.up;
                Sfx.PlayAt(SfxId.VaultClose, spot, 1f, 0.9f, 60f);
                Sfx.PlayAt(SfxId.GeneratorStart, spot, 1f, 0.75f, 120f);
                Sfx.PlayAt(SfxId.ElectricArc, spot, 0.7f, 0.8f, 50f);
                Sfx.Play(SfxId.Notify, 0.8f, 0.85f);
                if (Game.ui != null && Game.ui.hud != null && Game.ui.hud.banner != null && !Game.ui.hud.headless) Game.ui.hud.banner.Show("REDE AURORA NO AR", "Carga, polícia e clima no seu mapa por " + Minutes((float)(after.until - clock)) + " minutos.", tint, 5f);
            }
            if (before.until <= 0d || after.until > 0d) return;
            Sfx.PlayAt(SfxId.GeneratorStop, central.position, 1f, 0.85f, 120f);
            GameEvents.Notify("A Rede Aurora caiu. As válvulas esfriam em " + Minutes(restSeconds) + " min.", UiTheme.accent);
        }
    }
}
