using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class SupplyCrate : ContainerBase
    {
        public static readonly List<SupplyCrate> all = new List<SupplyCrate>();

        const float emptySeconds = 14f;
        const float beepRange = 70f;

        public GameObject[] sides = new GameObject[0];
        public GameObject[] tops = new GameObject[0];
        public GameObject[] redLamps = new GameObject[0];
        public GameObject[] greenLamps = new GameObject[0];
        public GameObject redBeacon;
        public GameObject greenBeacon;
        public ParticleSystem redBlink;
        public ParticleSystem greenBlink;
        public ParticleSystem smoke;
        public Light glow;
        public float glowIntensity = 3.2f;

        public NetworkVariable<byte> origin = new NetworkVariable<byte>();
        public NetworkVariable<float> unlockAt = new NetworkVariable<float>();
        public NetworkVariable<bool> opened = new NetworkVariable<bool>();
        public NetworkVariable<bool> emptied = new NetworkVariable<bool>();

        static readonly Color redLight = new Color(1f, 0.16f, 0.1f, 1f);
        static readonly Color greenLight = new Color(0.25f, 1f, 0.4f, 1f);

        LampShade shade;
        bool dressed;
        bool wasLocked = true;
        bool shownLocked;
        int shownLamps = -1;
        int promptSecond = -1;
        string promptText;
        float emptyFor;
        float nextBeep;

        [System.NonSerialized] public float leaveDay = float.MaxValue;

        public float lockLeft => NetworkManager != null ? Mathf.Max(0f, unlockAt.Value - (float)NetworkManager.ServerTime.Time) : 0f;
        public bool isLocked => lockLeft > 0f;
        public bool isAvailable => IsSpawned && !emptied.Value;

        protected override SfxId openSound => SfxId.ChestOpen;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => all.Clear();

        public static SupplyCrate ServerSpawn(Vector3 position, Quaternion rotation, int from, float lockSeconds, float untilDay, InventorySave saved, bool wasOpen)
        {
            SupplyLibrary library = SupplyLibrary.instance;
            if (!Game.isServer || library == null || library.crate == null) return null;
            GameObject instance = Instantiate(library.crate, position, rotation);
            var crate = instance.GetComponent<SupplyCrate>();
            crate.origin.Value = (byte)from;
            crate.unlockAt.Value = lockSeconds > 0f ? (float)Game.network.ServerTime.Time + lockSeconds : 0f;
            crate.opened.Value = wasOpen;
            crate.leaveDay = untilDay;
            crate.NetworkObject.Spawn(true);
            if (saved != null) crate.ServerRestore(saved);
            else crate.Fill(from);
            return crate;
        }

        void Fill(int from)
        {
            var rolled = new List<ItemStack>();
            SupplyLoot.Roll(from, rolled);
            InventoryModel.Grid target = EnsureGrid();
            for (int i = 0; i < rolled.Count; i++)
            {
                int rest = target.Insert(rolled[i]);
                if (rest > 0) WorldItem.ServerSpawn(rolled[i].WithAmount(rest), transform.position + Vector3.up * 1.6f);
            }
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            all.Add(this);
            wasLocked = isLocked;
            shownLocked = !wasLocked;
            Dress();
            if (visual != null) visual.Show(opened.Value, !emptied.Value, true);
            if (visual != null) ShadeReach.AddAll(visual.gameObject);
        }

        public override void OnNetworkDespawn()
        {
            all.Remove(this);
            base.OnNetworkDespawn();
        }

        void Dress()
        {
            if (dressed) return;
            dressed = true;
            for (int i = 0; i < sides.Length; i++) sides[i].SetActive(i == origin.Value);
            for (int i = 0; i < tops.Length; i++) tops[i].SetActive(i == origin.Value);
            if (smoke == null) return;
            ParticleSystem.MainModule main = smoke.main;
            main.startColor = SupplyDropSystem.SmokeOf(origin.Value);
            if (BossFx.canRender) smoke.Play(true);
        }

        public override bool CanAccess(PlayerAgent player) => base.CanAccess(player) && !isLocked;

        public override string GetPrompt(PlayerAgent viewer) => isLocked ? LockText() : base.GetPrompt(viewer);

        public string LockText()
        {
            int second = Mathf.CeilToInt(lockLeft);
            if (second == promptSecond && promptText != null) return promptText;
            promptSecond = second;
            promptText = "Carga " + SupplyLoot.OriginOf(origin.Value) + "  ·  a tranca abre em " + second + " s";
            return promptText;
        }

        public override void Interact(PlayerAgent viewer)
        {
            if (IsSpawned && isLocked)
            {
                Sfx.Play(SfxId.DoorLocked, 0.8f);
                GameEvents.Notify("Trancada por mais " + Mathf.CeilToInt(lockLeft) + " s. Fique vivo até lá.", UiTheme.bad);
                return;
            }
            base.Interact(viewer);
        }

        protected override void OnServerOpening(PlayerAgent player) => opened.Value = true;

        public void ServerRemove()
        {
            ServerCloseAll();
            NetworkObject.Despawn(true);
        }

        protected override void Update()
        {
            base.Update();
            if (!IsSpawned) return;
            if (IsServer && !ServerTick()) return;
            Announce();
            if (visual != null) visual.Show(opened.Value, !emptied.Value, false);
            if (BossFx.canRender) Glow();
        }

        bool ServerTick()
        {
            bool empty = EnsureGrid().isEmpty;
            if (emptied.Value != empty) emptied.Value = empty;
            emptyFor = empty ? emptyFor + Time.deltaTime : 0f;
            bool late = SupplyDropSystem.worldDays >= leaveDay && !isLocked;
            if (viewerCount > 0 || !late && emptyFor < emptySeconds) return true;
            ServerRemove();
            return false;
        }

        void Announce()
        {
            bool locked = isLocked;
            PlayerAgent local = Game.localPlayer;
            if (locked && local != null && Time.time >= nextBeep)
            {
                float left = lockLeft;
                nextBeep = Time.time + (left < 5f ? 0.25f : left < 15f ? 0.5f : 1f);
                Sfx.PlayAt(SfxId.C4Beep, transform.position + Vector3.up, 0.45f, left < 15f ? 1.15f : 0.85f, beepRange);
            }
            if (wasLocked && !locked)
            {
                Sfx.PlayAt(SfxId.VaultOpen, transform.position + Vector3.up, 0.9f, 1.15f, 130f);
                if (local != null) GameEvents.Notify("A carga " + SupplyLoot.OriginOf(origin.Value) + " destrancou. Quem chegar primeiro, leva.", UiTheme.good);
            }
            wasLocked = locked;
        }

        void Glow()
        {
            bool locked = isLocked;
            if (locked != shownLocked)
            {
                shownLocked = locked;
                redBeacon.SetActive(locked);
                greenBeacon.SetActive(!locked);
                redBlink.gameObject.SetActive(locked);
                greenBlink.gameObject.SetActive(!locked);
            }
            int lamps = locked ? Mathf.Clamp(Mathf.FloorToInt((1f - lockLeft / SupplyPlan.lockSeconds) * redLamps.Length), 0, redLamps.Length - 1) : redLamps.Length;
            if (lamps != shownLamps)
            {
                shownLamps = lamps;
                for (int i = 0; i < redLamps.Length; i++)
                {
                    redLamps[i].SetActive(i >= lamps);
                    greenLamps[i].SetActive(i < lamps);
                }
            }
            if (emptied.Value)
            {
                if (smoke != null && smoke.isEmitting) smoke.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                if (greenBlink.gameObject.activeSelf) greenBlink.gameObject.SetActive(false);
            }
            if (glow == null) return;
            if (shade == null) shade = LampShade.Of(glow, transform);
            glow.color = locked ? redLight : greenLight;
            float beat = locked ? Mathf.Pow(Mathf.Max(0f, Mathf.Cos(Time.time * Mathf.PI * 2f)), 3f) : 0.7f + 0.15f * Mathf.Sin(Time.time * 2f);
            shade.Shine(emptied.Value ? 0f : glowIntensity * beat * (locked ? 2.2f : 0.7f), 9f);
        }
    }
}
