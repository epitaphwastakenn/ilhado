using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public enum SentryState : byte
    {
        Off,
        NoPower,
        NoGun,
        NoAmmo,
        Watching,
        Alert,
        Firing
    }

    public partial class Sentry : DefenseDevice
    {
        const float stockInterval = 0.25f;
        const float powerInterval = 0.4f;

        public Transform yawPart;
        public Transform pitchPart;
        public Transform gunHolder;
        public MeshFilter gunFilter;
        public MeshRenderer gunRenderer;
        public Transform leftPad;
        public Transform rightPad;
        public Transform socket;
        public FurnitureSkin[] lamps = new FurnitureSkin[0];
        public SoundLoop servo;

        [NonSerialized] public NetworkVariable<bool> enabledByOwner = new NetworkVariable<bool>(true);
        [NonSerialized] public NetworkVariable<byte> stateValue = new NetworkVariable<byte>();
        [NonSerialized] public NetworkVariable<ItemStack> shownGun = new NetworkVariable<ItemStack>();
        [NonSerialized] public NetworkVariable<uint> aim = new NetworkVariable<uint>();
        [NonSerialized] public NetworkVariable<ushort> shownRounds = new NetworkVariable<ushort>();

        DefenseBox box;
        Generator generator;
        ItemDefinition gunItem;
        WeaponDefinition gun;
        GridItem gunSlot;
        ItemStack gunStack;
        int seenVersion = -1;
        int reserve;
        float nextStock;
        float nextPower;
        float nextRounds;
        float nextRequest;
        bool headless;

        public SentryState state => (SentryState)stateValue.Value;
        public Generator source => generator;
        public Vector3 plug => socket != null ? socket.position : transform.position + Vector3.up * 0.4f;
        public Vector3 pivot => pitchPart != null ? pitchPart.position : transform.position + Vector3.up;
        public WeaponDefinition weapon => IsServer ? gun : shownWeapon;
        public override string killerName => gunItem != null ? "uma sentinela com " + gunItem.displayName : "uma sentinela";
        public override bool switches => true;
        public override string refusal => "Na sentinela só cabem armas de fogo e munição. Arma mágica só obedece a uma mão viva.";
        public override float playerDamage => PvpDamage.multiplier * (gun != null ? gun.pvpScale : 1f);

        void Awake()
        {
            box = GetComponent<DefenseBox>();
            headless = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;
            AwakeLook();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            if (!Defenses.sentries.Contains(this)) Defenses.sentries.Add(this);
            shownGun.OnValueChanged += OnGunShown;
            stateValue.OnValueChanged += OnState;
            seed = Mathf.Repeat(transform.position.x * 3.7f + transform.position.z * 5.3f, 40f);
            generator = Defenses.PowerFor(plug);
            ShowGun(shownGun.Value);
            SnapPose();
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();
            Defenses.sentries.Remove(this);
            shownGun.OnValueChanged -= OnGunShown;
            stateValue.OnValueChanged -= OnState;
            DropLook();
        }

        public override void ServerPrepare(StructureSave save, bool fresh) => enabledByOwner.Value = fresh || !save.switchedOff;

        public override void ServerCapture(StructureSave save) => save.switchedOff = !enabledByOwner.Value;

        public override bool Takes(ItemDefinition item) => item != null && (item.category == ItemCategory.Ammo || IsGun(item));

        static bool IsGun(ItemDefinition item) => item != null && item.weapon != null && item.weapon.isGun && !item.weapon.isMagic;

        public override string Prompt(PlayerAgent viewer)
        {
            string hint = enabledByOwner.Value ? "   (segure para desligar)" : "   (segure para ligar)";
            switch (state)
            {
                case SentryState.Off: return "[E] Abrir a sentinela, desligada" + hint;
                case SentryState.NoPower:
                    Generator near = Defenses.NearestGenerator(plug);
                    if (near == null) return "[E] Abrir a sentinela, sem energia: ponha um gerador por perto (alcança 20 m, o industrial 40 m)";
                    return "[E] Abrir a sentinela, sem energia: " + (near.fuel.Value > 0f ? "ligue o gerador" : "gerador sem gasolina");
                case SentryState.NoGun: return "[E] Abrir a sentinela, sem arma" + hint;
                case SentryState.NoAmmo: return "[E] Abrir a sentinela, sem " + AmmoName() + hint;
                default: return "[E] Abrir a sentinela, " + (usesRounds ? shownRounds.Value + " tiros" : "pronta") + hint;
            }
        }

        bool usesRounds => weapon != null && weapon.usesAmmo;

        string AmmoName()
        {
            WeaponDefinition held = weapon;
            return held != null && held.ammoItem != null ? held.ammoItem.displayName.ToLowerInvariant() : "carga";
        }

        public override void AskSwitch()
        {
            if (isUsable) SwitchRpc(!enabledByOwner.Value);
        }

        [Rpc(SendTo.Server)]
        void SwitchRpc(bool wanted, RpcParams rpcParams = default)
        {
            if (Time.time < nextRequest || !Accepts(rpcParams, out PlayerAgent player) || enabledByOwner.Value == wanted) return;
            nextRequest = Time.time + 0.25f;
            enabledByOwner.Value = wanted;
            Tell(player, wanted ? "Sentinela ligada" : "Sentinela desligada", wanted ? UiTheme.good : UiTheme.textDim);
        }

        void Update()
        {
            if (!IsSpawned) return;
            Settle();
            if (Time.time >= nextPower)
            {
                nextPower = Time.time + powerInterval;
                generator = Defenses.PowerFor(plug);
            }
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            if (IsServer) ServerTick(dt);
            else Pose(dt);
            if (!headless) Look(dt);
        }

        void ServerTick(float dt)
        {
            if (!isUsable)
            {
                SetState(SentryState.Off);
                return;
            }
            Stock();
            SentryState next = Condition();
            if (next != SentryState.Watching)
            {
                Forget();
                SetState(next);
                Pose(dt);
                return;
            }
            Seek();
            Pose(dt);
            Fight(dt);
        }

        SentryState Condition()
        {
            if (!enabledByOwner.Value) return SentryState.Off;
            if (generator == null || !generator.isRunning) return SentryState.NoPower;
            if (gun == null) return SentryState.NoGun;
            return HasRounds() ? SentryState.Watching : SentryState.NoAmmo;
        }

        void SetState(SentryState next)
        {
            if (stateValue.Value != (byte)next) stateValue.Value = (byte)next;
        }

        void Stock()
        {
            if (Time.time < nextStock && box.grid != null && box.grid.version == seenVersion) return;
            nextStock = Time.time + stockInterval;
            InventoryModel.Grid grid = box.grid ?? box.EnsureGrid();
            if (grid.version != seenVersion)
            {
                seenVersion = grid.version;
                Rearm(grid);
            }
            if (Time.time < nextRounds) return;
            nextRounds = Time.time + 0.5f;
            ushort total = (ushort)Mathf.Min(ushort.MaxValue, gunStack.data + reserve);
            if (shownRounds.Value != total) shownRounds.Value = total;
        }

        void Rearm(InventoryModel.Grid grid)
        {
            int best = -1;
            for (int i = 0; i < grid.items.Count; i++)
            {
                GridItem entry = grid.items[i];
                if (!IsGun(entry.stack.definition)) continue;
                if (best < 0 || entry.y < grid.items[best].y || entry.y == grid.items[best].y && entry.x < grid.items[best].x) best = i;
            }
            ItemStack before = gunStack;
            gunStack = best < 0 ? ItemStack.empty : grid.items[best].stack;
            gunSlot = best < 0 ? default : grid.items[best];
            gunItem = gunStack.definition;
            gun = best < 0 ? null : WeaponFit.Of(gunStack);
            reserve = gun != null && gun.ammoItem != null ? grid.Count(Game.items.IndexOf(gun.ammoItem)) : 0;
            if (before.item == gunStack.item && OverCrystal.Canonical(before.extra) == OverCrystal.Canonical(gunStack.extra)) return;
            ResetTrigger();
            shownGun.Value = best < 0 ? ItemStack.empty : new ItemStack(gunStack.item, 1, 0, gunStack.extra);
        }

        bool HasRounds() => gun != null && (!gun.usesAmmo || AdminSystem.endlessAmmo || gunStack.data > 0 || reserve > 0);

        void Spend()
        {
            if (!gun.usesAmmo || AdminSystem.endlessAmmo) return;
            gunStack.data = (ushort)Mathf.Max(0, gunStack.data - 1);
            box.EnsureGrid().SetData(gunSlot.x, gunSlot.y, gunStack.data);
            WearCrystal();
        }

        float crystalWear;

        void WearCrystal()
        {
            uint worn = OverCrystal.Spend(gunStack.extra, gun, ref crystalWear);
            if (worn != gunStack.extra) box.EnsureGrid().SetExtra(gunSlot.x, gunSlot.y, worn);
        }

        void Refill()
        {
            InventoryModel.Grid grid = box.EnsureGrid();
            int moved = grid.Remove(Game.items.IndexOf(gun.ammoItem), Mathf.Min(gun.magazineSize, reserve));
            if (moved > 0) grid.SetData(gunSlot.x, gunSlot.y, (ushort)moved);
        }
    }
}
