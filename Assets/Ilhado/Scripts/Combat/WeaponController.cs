using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct FireData : INetworkSerializable
    {
        public Vector3 origin;
        public Vector3 direction;
        public int seed;
        public byte pellets;
        public double time;
        public float spread;
        public float fan;
        public ushort sequence;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref origin);
            serializer.SerializeValue(ref direction);
            serializer.SerializeValue(ref seed);
            serializer.SerializeValue(ref pellets);
            serializer.SerializeValue(ref time);
            serializer.SerializeValue(ref spread);
            serializer.SerializeValue(ref fan);
            serializer.SerializeValue(ref sequence);
        }
    }

    public enum MeleeSurface : byte
    {
        None,
        Flesh,
        Wood,
        Rock,
        Metal,
        Leaves,
        Repair,
        Blocked
    }

    public partial class WeaponController : NetworkBehaviour
    {
        const byte fireAccepted = 0;
        const byte fireFree = 1;
        const byte fireRejected = 2;
        const float defaultMagneticRange = 6f;
        const float magneticFirst = 6f;
        const float magneticLast = 14f;
        const float magneticLeastDamage = 0.67f;
        const float magneticMostDamage = 0.85f;

        public CombatLibrary library;
        public float pressBufferTime = 0.14f;
        public float sprayResetTime = 0.32f;
        public float sprintFireDelay = 0.12f;
        public int patternLoopStart = 6;
        public float pelletFan = 2.4f;
        public float adsFanMultiplier = 0.5f;
        public float extraPelletDamage = 0.6f;
        public float moveSpreadSpeed = 6f;
        public float adsMovePenalty = 0.5f;
        public float adsBloomFactor = 0.8f;
        public float bloomRecoveryDelay = 0.13f;
        public float spreadSmoothing = 25f;
        public float viewModelFov = 52f;
        public float tracerStartDistance = 0.6f;
        public float adsShakeMultiplier = 0.6f;
        public float rateTolerance = 0.85f;
        public float serverReloadShare = 0.75f;
        public float maxOriginDistance = 6f;
        public float closestConverge = 0.6f;
        public const float punchContact = .32f;
        bool blade => heldItem != null && (heldItem.id == "faca" || heldItem.id == "facao" || heldItem.id == Obsidian.daggerId);
        public float meleeRadius = 0.35f;
        public float throwWindup = 0.16f;
        public float throwCooldown = 0.9f;
        public float useCooldown = 0.25f;
        public float drawTime = 0.4f;
        public float heavyDrawTime = 0.65f;
        public float scopeThreshold = 0.85f;
        public float recoilRocketScale = 1f;
        public float recoilHold = 0.07f;
        public float moveRecoil = 1.35f;
        public float airRecoil = 1.7f;
        public float proneRecoil = 0.45f;
        public float proneEyeHeight = 0.7f;
        public float recoilShake = 0.045f;
        public float maxRecoilShake = 0.45f;
        public float recoilFov = 0.011f;
        public float maxRecoilFov = 0.09f;
        public float recoilFovDecay = 9f;
        public float ackTimeout = 1.5f;
        public float hitMergeDistance = 2f;
        public int maxShotsPerFrame = 3;
        public float leftShellTurn = 110f;

        PlayerAgent player;
        PlayerInventory inventory;
        PlayerMotor motor;
        PlayerStats stats;
        PlayerCameraRig cameraRig;
        ViewModel viewModel;
        CombatScope scope;
        readonly GunRecoil recoil = new GunRecoil();
        float fovKick;
        WeaponDefinition runtimeFists;

        ushort heldIndex;
        uint heldExtraValue;
        int heldVersionValue;
        float nextFireTime;
        float pressBufferUntil = -1f;
        float lastShotTime = -10f;
        float lastSprintTime = -10f;
        float bloom;
        float sprintWeight;
        float airWeight;
        float reloadElapsed;
        float reloadDuration = 1f;
        float reloadResumeUntil;
        ushort reloadItem;
        ItemLocation reloadLocation;
        float drawUntil;
        float drawLength = 0.4f;
        float useElapsed;
        float useDuration = 1f;
        float nextUseTime;
        internal byte meleeStep { get; private set; }
        float swingStart = -10f;
        internal readonly MeleeSwing swing = new MeleeSwing();
        MeleeTool heldTool;
        bool whooshed;
        double swingServerTime;
        float nextMeleeTime;
        float aimBufferUntil = -1f;
        int lastPunchHand = 1;
        bool aimLocked = true;
        bool aimWasHeld;
        float throwTimer;
        float nextThrowTime;
        float nextCycleSound = -1f;
        float nextEmptyNotice;
        float cachedFov = 80f;
        float nextFovCheck;
        float lastAckTime;
        int consecutiveShots;
        int burstLeft;
        int doubleCounter;
        bool dryFired;
        bool fireLocked = true;
        bool swingPending;
        bool throwPending;
        bool usingItem;
        bool subscribed;
        ushort sequenceSent;
        ushort sequenceAcked;
        ushort reloadSequence;

        double serverLastShot = -10.0;
        float serverReloadUntil;
        ItemLocation serverReloadLocation;
        ushort serverReloadItem;
        ushort serverHeldItem;
        ushort serverHeldData;
        ItemLocation serverHeldLocation;
        float nextToolHint;
        double serverLastMelee = -10.0;
        float serverNextThrow;
        float serverNextAction;
        int serverDoubleCounter;
        const float confirmReach = 45f;

        readonly List<HitConfirm> pendingHits = new List<HitConfirm>(8);
        readonly RaycastHit[] meleeHits = new RaycastHit[32];

        public ItemDefinition heldItem { get; private set; }
        public WeaponDefinition heldWeapon { get; private set; }
        public int ammoInMagazine { get; private set; }
        public int ammoInReserve { get; private set; }
        public bool isReloading { get; private set; }
        public float reloadProgress01 { get; private set; }
        public bool isAiming { get; private set; }
        public float aimBlend { get; private set; }
        public float currentSpread { get; private set; }
        public float useProgress01 { get; private set; }

        public event System.Action<AvatarAction> actionPlayed;
        public event System.Action<float> kicked;
        public event System.Action<float> impacted;

        public int heldVersion => heldVersionValue;
        public bool isGunHeld => heldItem != null && heldWeapon != null && heldWeapon.isGun;
        public bool isScoped => isGunHeld && heldWeapon.scoped && aimBlend >= scopeThreshold;
        public bool isUsing => usingItem;
        public int magazineSize => isGunHeld ? MagazineCapacity(heldWeapon, stats) : 0;
        public float drawProgress01 => Mathf.Clamp01(1f - (drawUntil - Time.time) / Mathf.Max(0.01f, drawLength));
        public float swingProgress01 => SwingProgress();
        public int punchSide { get; private set; } = -1;
        public float swingDuration => SwingDuration(activeMelee);
        public float throwWindupTime => throwWindup;
        public bool throwArmed => throwPending;
        public float sprintBlend => sprintWeight;
        public PlayerAgent owner => player;
        float handSide => player != null && player.isLeftHanded ? -1f : 1f;

        public WeaponDefinition activeMelee
        {
            get
            {
                if (heldWeapon != null) return heldWeapon.weaponClass == WeaponClass.Melee || heldWeapon.weaponClass == WeaponClass.Tool ? heldWeapon : null;
                if (heldItem != null && (heldItem.isConsumable || heldItem.category == ItemCategory.Placeable || AirstrikeRadio.Holds(heldItem) || FishingRod.Holds(heldItem) || FarmRules.Holds(heldItem))) return null;
                return Fists();
            }
        }

        CombatLibrary Library() => CombatLibrary.Resolve(library);

        void Awake()
        {
            Resolve();
        }

        void Resolve()
        {
            if (player == null) player = GetComponent<PlayerAgent>();
            if (inventory == null) inventory = GetComponent<PlayerInventory>();
            if (motor == null) motor = GetComponent<PlayerMotor>();
            if (stats == null) stats = GetComponent<PlayerStats>();
            if (cameraRig == null) cameraRig = GetComponentInChildren<PlayerCameraRig>(true);
            if (player == null) return;
            if (inventory == null) inventory = player.inventory;
            if (motor == null) motor = player.motor;
            if (stats == null) stats = player.stats;
            if (cameraRig == null) cameraRig = player.cameraRig;
        }

        public override void OnNetworkSpawn()
        {
            Resolve();
            Subscribe();
            fireLocked = true;
            if (IsOwner && cameraRig != null) viewModel = cameraRig.GetComponentInChildren<ViewModel>(true);
            RefreshHeld(true);
        }

        public override void OnNetworkDespawn()
        {
            Unsubscribe();
            if (IsOwner) ResetMotorModifiers();
            DestroyScope();
            ClearAttachments();
            pendingHits.Clear();
            crescents.Clear();
            shotEchoes.Clear();
            blowEchoes.Clear();
            ClearArtFx();
            ClearMagic();
        }

        public override void OnDestroy()
        {
            Unsubscribe();
            DestroyScope();
            ClearAttachments();
            ClearArtFx();
            ClearMagic();
            if (runtimeFists != null) Destroy(runtimeFists);
            base.OnDestroy();
        }

        void Subscribe()
        {
            if (subscribed || inventory == null) return;
            inventory.changed += OnInventoryChanged;
            subscribed = true;
        }

        void Unsubscribe()
        {
            if (!subscribed) return;
            if (inventory != null) inventory.changed -= OnInventoryChanged;
            subscribed = false;
        }

        public void RegisterViewModel(ViewModel model)
        {
            if (model != null) viewModel = model;
        }

        void Update()
        {
            if (!IsSpawned) return;
            RefreshHeld(false);
            PaceMagic();
            UpdateBolt(Time.time);
            UpdateCase();
            if (IsOwner) OwnerUpdate(Time.deltaTime);
            else
            {
                WatchReload(Time.deltaTime);
                WatchArts(Time.deltaTime);
                WatchSwing(Time.deltaTime);
            }
            if (crescents.Count > 0) ServerWaves(Time.deltaTime);
            if (shotEchoes.Count > 0 || blowEchoes.Count > 0) ServerEchoes();
            if (IsServer) MeleeVenom.ServerTick();
            TickAbismo();
            UpdateBusterFx();
            UpdateHeavyFx();
            UpdateMagicFx();
            UpdateAttachments(Time.deltaTime);
        }

        void LateUpdate()
        {
            if (IsServer && pendingHits.Count > 0) FlushHits();
        }

        ushort CurrentHeldIndex()
        {
            if (inventory == null) return 0;
            if (IsOwner || IsServer)
            {
                ItemStack stack = inventory.heldStack;
                return stack.isEmpty ? (ushort)0 : stack.item;
            }
            return inventory.visuals.Value.held;
        }

        void RefreshHeld(bool force)
        {
            ushort index = CurrentHeldIndex();
            uint extra = CurrentHeldExtra();
            if (!force && index == heldIndex && extra == heldExtraValue && (index == 0 || heldItem != null)) return;
            if (!force && index == heldIndex && heldItem != null && OverCrystal.SameShape(extra, heldExtraValue))
            {
                RefreshCrystal(extra);
                return;
            }
            ItemDefinition item = Game.items != null ? Game.items.Get(index) : null;
            bool changed = force || index != heldIndex || item != heldItem || extra != heldExtraValue;
            heldIndex = index;
            heldExtraValue = extra;
            heldItem = item;
            heldWeapon = WeaponFit.Of(item, extra);
            if (!changed) return;
            heldVersionValue++;
            CancelBolt();
            TakeUpArt();
            TakeUpTool();
            if (IsOwner) OnOwnerHeldChanged();
        }

        void OnOwnerHeldChanged()
        {
            CancelOwnerActions();
            consecutiveShots = 0;
            bloom = 0f;
            float now = Time.time;
            drawLength = DrawDuration();
            drawUntil = now + drawLength;
            nextFireTime = now;
            ResumeBolt(now);
            sequenceAcked = sequenceSent;
            reloadSequence = sequenceSent;
            loadAcked = loadSent;
            loadBase = loadSent;
            ammoInMagazine = isGunHeld && inventory != null ? Mathf.Min(inventory.heldStack.data, magazineSize) : 0;
            RefreshReserve();
            if (isGunHeld && heldIndex == reloadItem && now < reloadResumeUntil && inventory != null && SameLocation(inventory.heldLocation, reloadLocation))
            {
                isReloading = true;
                reloadElapsed = Mathf.Max(0f, reloadDuration - (reloadResumeUntil - now));
                reloadProgress01 = Mathf.Clamp01(reloadElapsed / reloadDuration);
                ShowReload(reloadElapsed);
            }
            if (heldItem != null)
            {
                Sfx.Play(SfxId.InventoryMove, 0.45f, isGunHeld ? 0.85f : 1.1f);
                if (heldItem.category == ItemCategory.Placeable) BeginPlacement();
            }
        }

        void CancelOwnerActions()
        {
            if (isLoadingRounds) StopRounds(false);
            isReloading = false;
            reloadProgress01 = 0f;
            usingItem = false;
            useProgress01 = 0f;
            swingPending = false;
            pressBufferUntil = -1f;
            aimBufferUntil = -1f;
            aimLocked = true;
            swingStart = -10f;
            swing.Stop();
            punchSide = -1;
            throwPending = false;
            burstLeft = 0;
            dryFired = false;
            isAiming = false;
            scopeView = false;
            StopArt();
            recoil.Reset();
            CancelBolt();
            CancelCharge();
            CancelHeavy();
            CancelMagic();
        }

        float DrawDuration()
        {
            if (!isGunHeld) return drawTime * 0.75f;
            WeaponClass weaponClass = heldWeapon.weaponClass;
            return weaponClass == WeaponClass.Lmg || weaponClass == WeaponClass.Sniper || weaponClass == WeaponClass.Cannon ? heavyDrawTime : drawTime;
        }

        void OnInventoryChanged()
        {
            if (IsServer) TrackServerReload();
            if (!IsOwner) return;
            RefreshHeld(false);
            RefreshReserve();
            SyncAmmoFromInventory();
        }

        void TrackServerReload()
        {
            if (inventory == null) return;
            ItemStack stack = inventory.heldStack;
            ItemLocation location = inventory.heldLocation;
            bool sameSlot = !stack.isEmpty && stack.item == serverHeldItem && SameLocation(location, serverHeldLocation);
            if (sameSlot && stack.data > serverHeldData)
            {
                ItemDefinition item = Game.items != null ? Game.items.Get(stack.item) : null;
                WeaponDefinition weapon = item != null ? item.weapon : null;
                if (weapon != null && weapon.isGun && !ReloadPace.Singles(weapon))
                {
                    serverReloadUntil = Time.time + weapon.reloadTime / Mathf.Max(0.1f, StatMultiplier(stats, StatId.ReloadSpeedPercent)) * serverReloadShare;
                    serverReloadLocation = location;
                    serverReloadItem = inventory.heldStack.item;
                }
            }
            serverHeldItem = stack.isEmpty ? (ushort)0 : stack.item;
            serverHeldData = stack.data;
            serverHeldLocation = location;
        }

        static bool SameLocation(ItemLocation a, ItemLocation b) => a.kind == b.kind && a.page == b.page && a.x == b.x && a.y == b.y && a.index == b.index;

        void SyncAmmoFromInventory()
        {
            if (!isGunHeld || inventory == null || isReloading && !loadsSingly) return;
            if ((ushort)(sequenceSent - sequenceAcked) != 0 || loadsPending != 0) return;
            ItemStack stack = inventory.heldStack;
            if (stack.item != heldIndex) return;
            ammoInMagazine = Mathf.Min(stack.data, magazineSize);
        }

        void RefreshReserve()
        {
            ammoInReserve = 0;
            if (inventory == null || inventory.model == null || Game.items == null || heldItem == null) return;
            if (isGunHeld)
            {
                if (heldWeapon.ammoItem != null) ammoInReserve = inventory.model.Count(Game.items.IndexOf(heldWeapon.ammoItem)) + (Obsidian.TakesBolt(heldItem) ? Obsidian.Bolts(inventory.model) : 0);
                if (heldWeapon.ammoItem != null && AdminSystem.endlessAmmo) ammoInReserve = Mathf.Max(ammoInReserve, magazineSize);
                else ammoInReserve = Mathf.Max(0, ammoInReserve - loadsPending);
                return;
            }
            if (heldItem.isStackable) ammoInReserve = inventory.model.Count(heldIndex);
        }

        bool endlessSeen;

        void OwnerUpdate(float dt)
        {
            if (endlessSeen != AdminSystem.endlessAmmo)
            {
                endlessSeen = !endlessSeen;
                RefreshReserve();
            }
            float time = Time.time;
            RefreshFov(time);
            recoil.Update(motor, time, dt);
            fovKick *= Mathf.Exp(-recoilFovDecay * dt);
            if (player != null && !player.isAlive)
            {
                CancelOwnerActions();
                aimBlend = 0f;
                currentSpread = 0f;
                ApplyMotorModifiers();
                UpdateScope();
                return;
            }
            bool blocked = UiFocus.gameplayBlocked || BuildToolActive() || SeatBlocks();
            bool sprinting = motor != null && motor.isSprinting;
            bool grounded = motor == null || motor.isGrounded;
            if (sprinting) lastSprintTime = time;
            sprintWeight = Mathf.MoveTowards(sprintWeight, sprinting ? 1f : 0f, dt * 8f);
            airWeight = Mathf.MoveTowards(airWeight, grounded ? 0f : 1f, dt * 7f);
            UpdateCycleSound(time);
            if (isGunHeld)
            {
                UpdateGun(dt, time, blocked, sprinting);
            }
            else
            {
                isReloading = false;
                reloadProgress01 = 0f;
                isAiming = false;
                aimBlend = Mathf.MoveTowards(aimBlend, 0f, dt * 8f);
                currentSpread = Mathf.Lerp(currentSpread, 0f, 1f - Mathf.Exp(-spreadSmoothing * dt));
                if (heldItem != null && heldItem.category == ItemCategory.Explosive && heldWeapon != null) UpdateThrow(dt, time, blocked);
                else if (heldItem != null && heldItem.isConsumable) UpdateUse(dt, time, blocked);
                else if (heldItem != null && heldItem.category == ItemCategory.Placeable) UpdatePlacement(blocked);
                else if (AirstrikeRadio.Holds(heldItem)) UpdateRadio(dt, time, blocked);
                else if (TreasureSystem.IsMap(heldItem)) UpdateTreasureMap(time, blocked);
                else if (FishingRod.Holds(heldItem)) UpdateRod(dt, time, blocked);
                else
                {
                    if (!blocked && GameInput.reloadPressed && Obsidian.IsDagger(heldItem) && inventory != null && inventory.heldStack.data > 0) inventory.RequestSharpenRpc();
                    UpdateMelee(time, blocked);
                }
            }
            ApplyMotorModifiers();
            UpdateScope();
            CheckAckTimeout(time);
            CheckLoadTimeout(time);
        }

        void UpdateGun(float dt, float time, bool blocked, bool sprinting)
        {
            WeaponDefinition weapon = heldWeapon;
            bool drawn = time >= drawUntil;
            if (isLoadingRounds) UpdateRounds(dt, time, blocked);
            else if (isReloading) UpdateReload(dt, time);
            isAiming = !blocked && GameInput.aimHeld && !isReloading && !sprinting && drawn && !boltHoldsAim;
            aimBlend = Mathf.MoveTowards(aimBlend, isAiming ? 1f : 0f, dt / Mathf.Max(0.01f, weapon.adsTime));
            LatchScope(blocked, sprinting, drawn, time);
            if (weapon.isEnergy)
            {
                UpdateBuster(weapon, time, blocked, drawn);
                currentSpread = Mathf.Lerp(currentSpread, ComputeSpread(weapon), 1f - Mathf.Exp(-spreadSmoothing * dt));
                return;
            }
            if (weapon.isMagic)
            {
                UpdateMagic(weapon, dt, time, blocked, drawn);
                currentSpread = Mathf.Lerp(currentSpread, ComputeSpread(weapon), 1f - Mathf.Exp(-spreadSmoothing * dt));
                return;
            }
            bool triggerHeld = !blocked && GameInput.fireHeld;
            if (!triggerHeld) dryFired = false;
            if (blocked)
            {
                fireLocked = true;
                pressBufferUntil = -1f;
                burstLeft = 0;
                nextFireTime = Mathf.Max(nextFireTime, time);
                CoolHeavy(dt);
            }
            else
            {
                if (fireLocked && !triggerHeld) fireLocked = false;
                if (!fireLocked && GameInput.firePressed)
                {
                    pressBufferUntil = Mathf.Max(pressBufferUntil, time + pressBufferTime);
                    if (weapon.fireMode == FireMode.Burst && burstLeft <= 0) burstLeft = Mathf.Max(1, weapon.burstCount);
                }
                if (GameInput.reloadPressed) StartReload(time);
                HandleTrigger(time, HeavyTrigger(weapon, !fireLocked && drawn && TriggerActive(weapon, triggerHeld, time), triggerHeld && drawn, dt, time));
            }
            if (!isReloading && ammoInMagazine <= 0 && ammoInReserve > 0 && time - lastShotTime > 0.3f && drawn && !isCyclingBolt && (ushort)(sequenceSent - sequenceAcked) == 0) StartReload(time);
            float interval = ShotInterval(weapon, stats);
            if (consecutiveShots > 0 && time - lastShotTime > Mathf.Max(sprayResetTime, interval * 1.5f)) consecutiveShots = 0;
            if (time - lastShotTime > Mathf.Max(bloomRecoveryDelay, interval * 1.2f)) bloom = Mathf.MoveTowards(bloom, 0f, weapon.bloomRecovery * dt);
            currentSpread = Mathf.Lerp(currentSpread, ComputeSpread(weapon), 1f - Mathf.Exp(-spreadSmoothing * dt));
        }

        bool TriggerActive(WeaponDefinition weapon, bool held, float time)
        {
            bool buffered = time <= pressBufferUntil;
            switch (weapon.fireMode)
            {
                case FireMode.Auto: return held || buffered;
                case FireMode.Burst: return burstLeft > 0;
                case FireMode.Semi: return buffered || held && stats != null && stats.Has(StatId.AutoFire);
                default: return buffered;
            }
        }

        void HandleTrigger(float time, bool trigger)
        {
            WeaponDefinition weapon = heldWeapon;
            bool sprintBlocked = time < lastSprintTime + sprintFireDelay;
            if (!trigger || isReloading || sprintBlocked)
            {
                nextFireTime = Mathf.Max(nextFireTime, time);
                return;
            }
            if (WaterRules.BlocksShot(player))
            {
                nextFireTime = Mathf.Max(nextFireTime, time);
                pressBufferUntil = -1f;
                burstLeft = 0;
                if (dryFired) return;
                dryFired = true;
                Sfx.Play(SfxId.DryFire, 0.8f, 0.8f);
                kicked?.Invoke(0.12f);
                WaterRules.NotifyBlocked();
                return;
            }
            if (ammoInMagazine <= 0)
            {
                if (!dryFired && time >= nextFireTime)
                {
                    dryFired = true;
                    pressBufferUntil = -1f;
                    burstLeft = 0;
                    nextFireTime = time + Mathf.Max(0.25f, ShotInterval(weapon, stats));
                    Sfx.Play(SfxId.DryFire);
                    kicked?.Invoke(0.12f);
                    StartReload(time);
                }
                return;
            }
            float interval = ShotInterval(weapon, stats);
            int shots = 0;
            while (time >= nextFireTime && ammoInMagazine > 0 && shots < maxShotsPerFrame)
            {
                float scheduled = nextFireTime;
                Shoot(time, scheduled);
                pressBufferUntil = -1f;
                nextFireTime += interval;
                shots++;
                if (weapon.fireMode == FireMode.Burst)
                {
                    burstLeft--;
                    if (burstLeft <= 0)
                    {
                        nextFireTime += interval * 2f;
                        break;
                    }
                    continue;
                }
                if (weapon.fireMode != FireMode.Auto) break;
            }
            if (nextFireTime < time) nextFireTime = time;
        }

        void Shoot(float time, float scheduled)
        {
            WeaponDefinition weapon = heldWeapon;
            if (ShootHeavy(weapon, time, scheduled)) return;
            int sprayIndex = consecutiveShots++;
            lastShotTime = time;
            shotWeapon = heldWeapon;
            crystalShotAt = time;
            DamageSystem.SyncPhysics();
            ComputeShotRay(weapon, out Vector3 origin, out Vector3 direction, out Vector3 renderOrigin);
            float spread = ComputeSpread(weapon);
            float fan = pelletFan * Mathf.Lerp(1f, adsFanMultiplier, Ease(aimBlend));
            bool doubled = OwnerDouble();
            int seed = Random.Range(int.MinValue, int.MaxValue);
            ShotPattern pattern = BuildPattern(weapon, stats, seed, spread, fan, doubled);
            ProjectileSpec spec = BuildSpec(weapon, heldIndex, stats, origin, direction, OwnerClientId);
            spec.velocity = ShotZero.Correct(weapon, spec, transform);
            direction = spec.velocity.normalized;
            if (Game.projectiles != null) Game.projectiles.SpawnVisualPattern(spec, pattern, renderOrigin);
            if ((ushort)(sequenceSent - sequenceAcked) == 0) lastAckTime = time;
            sequenceSent++;
            if (!AdminSystem.endlessAmmo) ammoInMagazine = Mathf.Max(0, ammoInMagazine - 1);
            double serverTime = NetworkManager != null ? NetworkManager.ServerTime.Time : 0.0;
            var data = new FireData { origin = origin, direction = direction, seed = seed, pellets = pattern.pellets, time = serverTime - Mathf.Max(0f, time - scheduled), spread = spread, fan = fan, sequence = sequenceSent };
            FireRpc(data);
            bloom = Mathf.Min(weapon.maxBloom, bloom + weapon.bloomPerShot);
            ApplyRecoil(weapon, sprayIndex, time);
            PlayOwnerFireFx(weapon, direction);
            ApplyRecoilRocket(weapon, direction);
            StartBolt(weapon, Mathf.Min(boltDelay, ShotInterval(weapon, stats) * 0.15f));
            RememberShot(scheduled + ShotInterval(weapon, stats));
            if (weapon.fireMode == FireMode.Pump) nextCycleSound = time + Mathf.Min(0.3f, ShotInterval(weapon, stats) * 0.4f);
            actionPlayed?.Invoke(AvatarAction.Fire);
        }

        void ComputeShotRay(WeaponDefinition weapon, out Vector3 origin, out Vector3 direction, out Vector3 renderOrigin)
        {
            Camera view = cameraRig != null ? cameraRig.worldCamera : null;
            Vector3 eye = player != null ? player.eyePosition : transform.position + Vector3.up * 1.6f;
            if (cameraRig != null && cameraRig.isThirdPerson)
            {
                Vector3 forward = view != null ? view.transform.forward : transform.forward;
                Vector3 aimPoint = CrosshairPoint(view, eye, Mathf.Max(10f, weapon.range));
                Vector3 muzzle = TryGetWorldMuzzle(out Vector3 found) ? found : eye + forward * 0.6f;
                origin = SafeOrigin(eye, muzzle);
                Vector3 to = aimPoint - origin;
                if (Vector3.Dot(to, forward) < closestConverge)
                {
                    origin = eye;
                    to = aimPoint - eye;
                }
                direction = Vector3.Dot(to, forward) > 0.05f ? to.normalized : forward;
                renderOrigin = origin;
                return;
            }
            Transform aim = view != null ? view.transform : transform;
            origin = view != null ? aim.position : eye;
            direction = view != null ? aim.forward : player != null ? player.AimRay().direction : transform.forward;
            renderOrigin = ViewMuzzle(aim, view);
        }

        Vector3 CrosshairPoint(Camera view, Vector3 eye, float range)
        {
            if (view == null) return cameraRig.AimPoint(range);
            Vector3 forward = view.transform.forward;
            Vector3 start = view.transform.position + forward * Mathf.Max(0f, Vector3.Dot(eye - view.transform.position, forward));
            int count = Physics.RaycastNonAlloc(start, forward, meleeHits, range, Layers.shootMask, QueryTriggerInteraction.Ignore);
            float best = range;
            for (int i = 0; i < count; i++)
            {
                Collider collider = meleeHits[i].collider;
                if (collider != null && meleeHits[i].distance < best && !collider.transform.IsChildOf(transform) && !Vehicle.Carries(collider, transform)) best = meleeHits[i].distance;
            }
            return start + forward * best;
        }

        Vector3 ViewMuzzle(Transform aim, Camera view)
        {
            Transform muzzle = viewModel != null ? viewModel.muzzle : null;
            if (muzzle != null && view != null)
            {
                Vector3 local = aim.InverseTransformPoint(muzzle.position);
                if (local.z > 0.05f)
                {
                    float modelFov = cameraRig != null && cameraRig.viewModelCamera != null ? cameraRig.viewModelCamera.fieldOfView : viewModelFov;
                    float ratio = Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Tan(Mathf.Max(1f, modelFov) * 0.5f * Mathf.Deg2Rad);
                    float scale = tracerStartDistance * ratio / local.z;
                    return aim.position + aim.right * (local.x * scale) + aim.up * (local.y * scale) + aim.forward * tracerStartDistance;
                }
            }
            float ads = Ease(aimBlend);
            return aim.position + aim.right * (Mathf.Lerp(0.18f, 0f, ads) * handSide) + aim.up * Mathf.Lerp(-0.15f, -0.05f, ads) + aim.forward * tracerStartDistance;
        }

        public bool TryGetWorldMuzzle(out Vector3 position)
        {
            position = transform.position + Vector3.up * 1.4f;
            CharacterModel model = player != null ? player.model : null;
            Transform hold = model != null ? model.holdPoint : null;
            if (hold == null || heldItem == null) return false;
            Vector3 local = heldItem.holdOffset;
            if (heldWeapon != null) local += Quaternion.Euler(heldItem.holdEuler) * heldWeapon.muzzleTip;
            position = hold.TransformPoint(local);
            return true;
        }

        Quaternion WorldMuzzleRotation(Vector3 fallbackDirection)
        {
            CharacterModel model = player != null ? player.model : null;
            Transform hold = model != null ? model.holdPoint : null;
            if (hold != null && heldItem != null) return hold.rotation * Quaternion.Euler(heldItem.holdEuler);
            return Quaternion.LookRotation(fallbackDirection.sqrMagnitude > 0.0001f ? fallbackDirection : transform.forward);
        }

        Vector3 SafeOrigin(Vector3 eye, Vector3 origin)
        {
            Vector3 offset = origin - eye;
            float distance = offset.magnitude;
            if (distance < 0.05f) return origin;
            return Physics.Raycast(eye, offset / distance, distance, DamageSystem.coverMask, QueryTriggerInteraction.Ignore) ? eye : origin;
        }

        float ComputeSpread(WeaponDefinition weapon)
        {
            float ads = Ease(aimBlend);
            float spread = Mathf.Lerp(weapon.hipSpread, weapon.adsSpread, ads);
            if (motor != null)
            {
                Vector3 velocity = motor.velocity;
                float speed = new Vector2(velocity.x, velocity.z).magnitude;
                spread += weapon.moveSpread * Mathf.Clamp01(speed / Mathf.Max(0.1f, moveSpreadSpeed)) * Mathf.Lerp(1f, adsMovePenalty, ads);
                spread *= motor.stanceSpread;
            }
            if (!restsProne) spread += weapon.airSpread * airWeight;
            spread += bloom * Mathf.Lerp(1f, adsBloomFactor, ads);
            if (weapon.hasBipod) spread *= Mathf.Lerp(1f, WeaponFit.bracedSpread, brace01);
            PlayerStats bonus = StatsFor(weapon);
            return spread * (bonus != null ? bonus.Reduction(StatId.SpreadReductionPercent, 0.25f) : 1f);
        }

        protected virtual float StanceRecoil(PlayerMotor motor)
        {
            if (motor == null) return 1f;
            if (!motor.isGrounded && !motor.isSwimming && !restsProne) return airRecoil;
            Vector3 velocity = motor.velocity;
            float moving = Mathf.Clamp01(new Vector2(velocity.x, velocity.z).magnitude / Mathf.Max(0.1f, moveSpreadSpeed));
            float stance = 1f;
            if (motor.currentEyeHeight < proneEyeHeight) stance = proneRecoil;
            else if (motor.isCrouching) stance = heldWeapon != null ? heldWeapon.crouchRecoilMultiplier : 0.8f;
            return stance * Mathf.Lerp(1f, moveRecoil, moving);
        }

        void ApplyRecoil(WeaponDefinition weapon, int sprayIndex, float time)
        {
            Vector2[] pattern = weapon.recoilPattern;
            Vector2 step = pattern != null && pattern.Length > 0 ? pattern[PatternIndex(sprayIndex, pattern.Length)] : new Vector2(0f, 1f);
            float first = pattern != null && pattern.Length > 0 ? pattern[0].y : 1f;
            float multiplier = Mathf.Lerp(1f, weapon.adsRecoilMultiplier, aimBlend) * (stats != null ? stats.Reduction(StatId.RecoilReductionPercent, 0.25f) : 1f);
            multiplier *= StanceRecoil(motor);
            if (weapon.hasBipod) multiplier *= Mathf.Lerp(1f, WeaponFit.bracedRecoil, brace01);
            float jitter = weapon.recoilJitter;
            float pitchUp = (step.y + Random.Range(-jitter, jitter) * 0.5f) * multiplier;
            float yawRight = (step.x + Random.Range(-jitter, jitter)) * multiplier;
            float hold = weapon.fireMode == FireMode.Auto ? Mathf.Max(recoilHold, ShotInterval(weapon, stats) * 1.4f) : recoilHold;
            recoil.Kick(motor, pitchUp, yawRight, weapon.recoilRecovery, weapon.recoilRecoverySpeed, time + hold);
            if (cameraRig != null) cameraRig.AddShake(Mathf.Clamp(first * recoilShake, 0.03f, maxRecoilShake) * Mathf.Lerp(1f, adsShakeMultiplier, aimBlend));
            fovKick = Mathf.Min(maxRecoilFov, fovKick + first * recoilFov);
            if (scope != null) scope.Punch(first);
            kicked?.Invoke(Mathf.Clamp(0.35f + 0.62f * Mathf.Sqrt(Mathf.Max(0f, first)), 0.6f, 2.6f));
        }

        int PatternIndex(int sprayIndex, int length)
        {
            if (sprayIndex < length) return sprayIndex;
            int loopStart = Mathf.Clamp(patternLoopStart, 0, length - 1);
            return loopStart + (sprayIndex - loopStart) % (length - loopStart);
        }

        void PlayOwnerFireFx(WeaponDefinition weapon, Vector3 direction)
        {
            if (PlayHeavyFire(weapon, direction)) return;
            if (!weapon.isEnergy) GunAudio.Owner(weapon, GunAudio.EmitterOfPlayer(OwnerClientId));
            CombatLibrary lib = Library();
            if (lib == null || !CombatLibrary.canRender) return;
            bool third = cameraRig != null && cameraRig.isThirdPerson;
            if (third || viewModel == null || viewModel.muzzle == null)
            {
                if (TryGetWorldMuzzle(out Vector3 muzzle))
                {
                    SpawnWorldMuzzleFlash(weapon, muzzle, direction);
                    if (weapon.fireMode == FireMode.Pump) HoldCase(weapon);
                    else if (EjectsShell(weapon)) EjectWorldShell(weapon, direction);
                }
                return;
            }
            float scale = FlashScale(weapon);
            Transform tip = viewModel.muzzle;
            GameObject flash = ShotFx.FlashPrefab(weapon, true);
            if (scale > 0f && flash != null) Vfx.Spawn(flash, tip.position, tip.rotation * Quaternion.Euler(0f, 0f, ShotFx.FlashRoll(weapon)), scale, tip);
            if (weapon.fireMode == FireMode.Pump) HoldCase(weapon);
            else if (EjectsShell(weapon) && viewModel.ejector != null) EjectViewShell(weapon);
        }

        void EjectViewShell(WeaponDefinition weapon)
        {
            CombatLibrary lib = Library();
            if (lib == null || !CombatLibrary.canRender) return;
            bool hull = weapon.weaponClass == WeaponClass.Shotgun;
            ShotFxLibrary fx = ShotFxLibrary.instance;
            GameObject shell = hull && fx != null && fx.shellViewHull != null ? fx.shellViewHull : lib.shellEject;
            if (shell != null && !isScoped) Vfx.Spawn(shell, viewModel.ejector.position, viewModel.ejector.rotation, hull ? 1f : Mathf.Min(1.2f, ShotFx.ShellScale(weapon)), viewModel.ejector.parent);
            ShellSound(hull, player != null ? player.transform.position + transform.right * (0.45f * handSide) : transform.position);
        }

        void SpawnWorldMuzzleFlash(WeaponDefinition weapon, Vector3 position, Vector3 direction)
        {
            float scale = weapon != null ? FlashScale(weapon) : 1f;
            GameObject flash = ShotFx.FlashPrefab(weapon, false);
            if (flash == null || scale <= 0f || !CombatLibrary.canRender) return;
            CharacterModel model = player != null ? player.model : null;
            Transform parent = model != null ? model.holdPoint : null;
            Quaternion rotation = WorldMuzzleRotation(direction) * Quaternion.Euler(0f, 0f, ShotFx.FlashRoll(weapon));
            float inherited = parent != null ? Mathf.Max(0.05f, Mathf.Abs(parent.lossyScale.x)) : 1f;
            Vfx.Spawn(flash, position, rotation, scale / inherited, parent);
        }

        void EjectWorldShell(WeaponDefinition weapon, Vector3 direction)
        {
            if (weapon == null || !CombatLibrary.canRender) return;
            ShotFxLibrary fx = ShotFxLibrary.instance;
            if (fx == null) return;
            bool hull = weapon.weaponClass == WeaponClass.Shotgun;
            GameObject shell = hull ? fx.shellWorldHull : fx.shellWorld;
            CharacterModel model = player != null ? player.model : null;
            Transform hold = model != null ? model.holdPoint : null;
            if (shell == null || hold == null || heldItem == null) return;
            Quaternion gun = WorldMuzzleRotation(direction);
            Vector3 breech = weapon.fireMode == FireMode.Bolt ? new Vector3(0.03f, weapon.muzzleLocal.y + 0.01f, 0.04f) : weapon.muzzleLocal * 0.42f;
            Vector3 port = hold.TransformPoint(heldItem.holdOffset + Quaternion.Euler(heldItem.holdEuler) * breech);
            Vfx.Spawn(shell, port, handSide > 0f ? gun : gun * Quaternion.Euler(0f, 0f, leftShellTurn), hull ? 1f : ShotFx.ShellScale(weapon));
            ShellSound(hull, transform.position + gun * Vector3.right * (0.7f * handSide));
        }

        void ShellSound(bool hull, Vector3 position)
        {
            SfxId ground = Sfx.Footing(transform.position);
            bool hard = ground == SfxId.StepHard || ground == SfxId.StepMetal || ground == SfxId.StepWood || ground == SfxId.StepGravel;
            GunAudio.Shell(position, hull, Random.Range(0.42f, 0.58f), hard ? 0.9f : 0.35f);
        }

        public void PlayRemoteFire(ProjectileSpec spec, Vector3 muzzle)
        {
            ItemDefinition item = Game.items != null ? Game.items.Get(spec.weaponItem) : null;
            WeaponDefinition weapon = item != null && item.weapon != null ? WeaponFit.Of(item, spec.extra) : heldWeapon;
            Vector3 direction = spec.velocity.sqrMagnitude > 0.0001f ? spec.velocity.normalized : transform.forward;
            if (spec.plasma > 0)
            {
                PlasmaFx(spec.plasma - 1, muzzle, direction, false);
                actionPlayed?.Invoke(AvatarAction.Fire);
                return;
            }
            if (PlayRemoteHeavy(weapon, muzzle, direction)) return;
            crystalShotAt = Time.time;
            GunAudio.Remote(weapon, muzzle, GunAudio.EmitterOfPlayer(OwnerClientId));
            SpawnWorldMuzzleFlash(weapon, muzzle, direction);
            if (weapon.fireMode == FireMode.Pump) HoldCase(weapon);
            else if (EjectsShell(weapon)) EjectWorldShell(weapon, direction);
            StartBolt(weapon, Mathf.Min(boltDelay, ShotInterval(weapon, stats) * 0.15f));
            actionPlayed?.Invoke(AvatarAction.Fire);
        }

        void ApplyRecoilRocket(WeaponDefinition weapon, Vector3 direction)
        {
            float rocket = stats != null ? stats.Get(StatId.RecoilRocket) : 0f;
            if (rocket <= 0f || motor == null || motor.isGrounded) return;
            float factor = Mathf.Clamp(weapon.damage * Mathf.Max(1, weapon.pellets) / 60f, 0.2f, 2.2f);
            motor.AddImpulse(-direction * (rocket * factor * recoilRocketScale));
            CombatLibrary lib = Library();
            if (lib == null) return;
            Vector3 at = player != null ? player.eyePosition + direction * 0.8f - Vector3.up * 0.45f : transform.position;
            if (cameraRig != null && cameraRig.isThirdPerson && TryGetWorldMuzzle(out Vector3 muzzle)) at = muzzle;
            ProjectileSystem.SpawnEffect(lib.rocketPuff, at, direction, Mathf.Clamp(factor, 0.6f, 1.6f));
            Sfx.Play(SfxId.Whoosh, 0.45f, Random.Range(0.75f, 0.95f));
        }

        void UpdateCycleSound(float time)
        {
            if (nextCycleSound < 0f || time < nextCycleSound) return;
            nextCycleSound = -1f;
            if (!isGunHeld) return;
            Sfx.Play(SfxId.BoltCycle, 0.8f, Random.Range(0.95f, 1.05f));
            kicked?.Invoke(-0.6f);
        }

        void StartReload(float time)
        {
            if (isReloading || !isGunHeld || isCyclingBolt) return;
            if (ammoInMagazine >= magazineSize) return;
            if (ammoInReserve <= 0)
            {
                if (time >= nextEmptyNotice)
                {
                    nextEmptyNotice = time + 2.5f;
                    if (heldWeapon.ammoItem == null)
                    {
                        GameEvents.Notify(ammoInMagazine > 0 ? "O cajado nunca recarrega: use com sabedoria." : "A pedra do cajado se apagou para sempre.", UiTheme.bad);
                        return;
                    }
                    string ammoName = heldWeapon.ammoItem != null ? heldWeapon.ammoItem.displayName : "munição";
                    GameEvents.Notify("Sem " + ammoName, UiTheme.bad);
                }
                return;
            }
            PlanReload();
            isReloading = true;
            reloadElapsed = 0f;
            reloadProgress01 = 0f;
            float speed = stats != null ? stats.Multiplier(StatId.ReloadSpeedPercent) : 1f;
            loadsSingly = ReloadPace.Singles(heldWeapon);
            reloadDuration = loadsSingly ? PlanRounds(Mathf.Max(0.1f, speed)) : Mathf.Max(0.25f, heldWeapon.reloadTime / Mathf.Max(0.1f, speed));
            reloadItem = heldIndex;
            reloadLocation = inventory != null ? inventory.heldLocation : ItemLocation.none;
            reloadResumeUntil = loadsSingly ? 0f : time + reloadDuration;
            isAiming = false;
            burstLeft = 0;
            if (inventory != null && IsSpawned && !loadsSingly) inventory.RequestReloadRpc();
            ShowReload(0f);
        }

        void UpdateReload(float dt, float time)
        {
            float before = reloadStage;
            reloadElapsed += dt;
            reloadProgress01 = Mathf.Clamp01(reloadElapsed / reloadDuration);
            PlayReloadCues(heldWeapon, reloadOrder, before, reloadStage, null);
            if (reloadElapsed < reloadDuration) return;
            isReloading = false;
            reloadResumeUntil = 0f;
            reloadProgress01 = 0f;
            sequenceAcked = sequenceSent;
            reloadSequence = sequenceSent;
            if (inventory != null && inventory.heldStack.item == heldIndex) ammoInMagazine = Mathf.Min(inventory.heldStack.data, magazineSize);
            RefreshReserve();
            nextFireTime = Mathf.Max(nextFireTime, time + 0.05f);
        }

        void UpdateMelee(float time, bool blocked)
        {
            if (act.art != null)
            {
                UpdateArts(time, blocked);
                return;
            }
            WeaponDefinition melee = activeMelee;
            bool fists = melee != null && (heldWeapon == null || knuckled);
            RunSwing(melee);
            if (blocked)
            {
                fireLocked = true;
                aimLocked = true;
                pressBufferUntil = -1f;
                aimBufferUntil = -1f;
                return;
            }
            bool held = GameInput.fireHeld;
            bool aim = fists && GameInput.aimHeld;
            bool aimPressed = aim && !aimWasHeld;
            aimWasHeld = aim;
            if (fireLocked)
            {
                if (!held) fireLocked = false;
                held = false;
            }
            else if (GameInput.firePressed)
            {
                pressBufferUntil = time + pressBufferTime;
            }
            if (aimLocked)
            {
                if (!aim) aimLocked = false;
                aim = false;
            }
            else if (aimPressed)
            {
                aimBufferUntil = time + pressBufferTime;
            }
            bool wantLeft = held || time <= pressBufferUntil;
            bool wantRight = aim || time <= aimBufferUntil;
            if (melee == null || (!wantLeft && !wantRight) || swingPending || time < drawUntil || time < nextMeleeTime) return;
            if (!fists && !wantLeft) return;
            int hand = -1;
            if (fists)
            {
                hand = wantLeft && wantRight ? 1 - lastPunchHand : wantLeft ? 0 : 1;
                lastPunchHand = hand;
                if (hand == 0) pressBufferUntil = -1f;
                else aimBufferUntil = -1f;
            }
            else
            {
                pressBufferUntil = -1f;
            }
            punchSide = hand;
            nextMeleeTime = time + SwingDuration(melee);
            swingPending = true;
            if (!fists) meleeStep = (byte)(time - swingStart > SwingDuration(melee) + .45f ? 0 : (meleeStep + 1) % heldTool.blows.Length);
            swingStart = time;
            swingServerTime = NetworkManager != null ? NetworkManager.ServerTime.Time : 0.0;
            BeginSwing(SwingDuration(melee), held);
            PlayAction(fists ? (hand == 0 ? AvatarAction.PunchLeft : AvatarAction.PunchRight) : AvatarAction.Swing);
        }

        float SwingDuration(WeaponDefinition melee) => melee != null ? 1f / Mathf.Max(0.2f, melee.meleeRate) : 0.5f;

        float SwingProgress() => swing.progress;

        Vector3 AimDirection(float reach)
        {
            Vector3 forward = player != null ? player.AimRay().direction : transform.forward;
            if (cameraRig == null || !cameraRig.isThirdPerson) return forward;
            Vector3 to = cameraRig.AimPoint(Mathf.Max(reach, 2f) + 6f) - Eye();
            return to.sqrMagnitude > 0.25f && Vector3.Dot(to, forward) > 0f ? to.normalized : forward;
        }

        Vector3 Eye() => player != null ? player.eyePosition : transform.position + Vector3.up * 1.6f;

        bool TraceMelee(Vector3 origin, Vector3 direction, float range, out RaycastHit result, out MeleeSurface surface, out Component target)
        {
            // Resolve the centre line first. A prop beside the hand must not steal an aimed strike.
            int count = Physics.RaycastNonAlloc(origin, direction, meleeHits, range + meleeRadius, Layers.shootMask, QueryTriggerInteraction.Ignore);
            SortHits(meleeHits, count);
            if (FirstContact(origin, direction, count, false, out result, out surface, out target)) return true;

            // Start behind the eye so that a target already touching the sweep is still detected.
            float inset = meleeRadius + .04f;
            count = Physics.SphereCastNonAlloc(origin - direction * inset, meleeRadius, direction, meleeHits,
                range + inset, Layers.shootMask, QueryTriggerInteraction.Ignore);
            SortHits(meleeHits, count);
            return FirstContact(origin, direction, count, true, out result, out surface, out target);
        }

        bool FirstContact(Vector3 origin, Vector3 direction, int count, bool sweep, out RaycastHit result,
            out MeleeSurface surface, out Component target)
        {
            result = default;
            surface = MeleeSurface.None;
            target = null;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = meleeHits[i];
                Collider collider = hit.collider;
                if (collider == null || collider.transform.IsChildOf(transform)) continue;
                if (sweep)
                {
                    Vector3 delta = hit.point - origin;
                    if (hit.distance <= 0 || Vector3.Dot(delta, direction) <= .01f) continue;
                    if (Physics.Linecast(origin, hit.point, out RaycastHit block, Layers.groundMask, QueryTriggerInteraction.Ignore)
                        && block.collider != collider) continue;
                }
                IDamageable damageable = collider.GetComponentInParent<IDamageable>();
                Component component = damageable as Component;
                if (component != null)
                {
                    StructurePiece piece = component as StructurePiece;
                    if (piece == null) piece = component.GetComponentInParent<StructurePiece>();
                    if (piece != null)
                    {
                        result = hit;
                        target = piece;
                        surface = piece.tier == BuildTier.Wood ? MeleeSurface.Wood : piece.tier == BuildTier.Metal ? MeleeSurface.Metal : MeleeSurface.Rock;
                        return true;
                    }
                    if (!damageable.isAlive) continue;
                    result = hit;
                    target = component;
                    surface = component is Vehicle ? MeleeSurface.Metal : component is WorldDoor door ? door.doorway.military ? MeleeSurface.Metal : MeleeSurface.Wood : MeleeSurface.Flesh;
                    return true;
                }
                result = hit;
                ResourceNode node = collider.GetComponentInParent<ResourceNode>();
                if (node != null)
                {
                    target = node;
                    surface = node.kind == ResourceKind.Wood ? MeleeSurface.Wood : node.kind == ResourceKind.Berry ? MeleeSurface.Leaves : node.kind == ResourceKind.Metal ? MeleeSurface.Metal : MeleeSurface.Rock;
                    return true;
                }
                surface = MeleeSurface.Rock;
                return true;
            }
            return false;
        }

        void PlayMeleeImpact(Vector3 point, Vector3 normal, MeleeSurface surface, bool local, SfxId fleshSound)
        {
            CombatLibrary lib = Library();
            SfxId sound = SfxId.MineRock;
            GameObject prefab = lib != null ? lib.impactDirt : null;
            switch (surface)
            {
                case MeleeSurface.Flesh:
                    sound = fleshSound;
                    prefab = lib != null ? lib.impactFlesh : null;
                    break;
                case MeleeSurface.Wood:
                case MeleeSurface.Leaves:
                    sound = SfxId.ChopWood;
                    prefab = lib != null ? lib.impactWood : null;
                    break;
                case MeleeSurface.Metal:
                    sound = SfxId.HammerHit;
                    prefab = lib != null ? lib.impactMetal : null;
                    break;
                case MeleeSurface.Blocked:
                    sound = SfxId.HammerHit;
                    prefab = lib != null ? lib.impactMetal : null;
                    break;
            }
            float pitch = Random.Range(0.92f, 1.08f) * (surface == MeleeSurface.Blocked ? 1.75f : 1f);
            if (local) Sfx.Play(sound, 0.9f, pitch);
            else Sfx.PlayAt(sound, point, 0.9f, pitch);
            ProjectileSystem.SpawnEffect(prefab, point, normal, 1f);
        }

        void UpdateThrow(float dt, float time, bool blocked)
        {
            if (throwPending)
            {
                throwTimer -= dt;
                if (throwTimer > 0f) return;
                throwPending = false;
                ReleaseThrow();
                return;
            }
            if (blocked || time < drawUntil || time < nextThrowTime || !GameInput.firePressed) return;
            nextThrowTime = time + throwCooldown;
            throwPending = true;
            throwTimer = throwWindup;
            actionPlayed?.Invoke(AvatarAction.Throw);
        }

        void ReleaseThrow()
        {
            WeaponDefinition weapon = heldWeapon;
            if (weapon == null || heldItem == null || player == null || !player.isAlive || !IsSpawned) return;
            Vector3 direction = AimDirection(40f);
            Vector3 eye = player.eyePosition;
            ShotPattern.Basis(direction, out Vector3 right, out Vector3 up);
            Vector3 origin = SafeOrigin(eye, eye + direction * 0.45f + right * 0.15f - up * 0.05f);
            Vector3 velocity = (direction + Vector3.up * 0.1f).normalized * weapon.throwForce;
            if (motor != null) velocity += motor.velocity * 0.5f;
            ThrowRpc(origin, velocity);
            Sfx.Play(SfxId.Throw, 0.8f, Random.Range(0.95f, 1.05f));
        }

        bool offered;

        void UpdateUse(float dt, float time, bool blocked)
        {
            if (usingItem)
            {
                useElapsed += dt;
                useProgress01 = Mathf.Clamp01(useElapsed / useDuration);
                if (useElapsed < useDuration) return;
                usingItem = false;
                useProgress01 = 0f;
                nextUseTime = time + useCooldown;
                return;
            }
            bool offer = GameInput.aimHeld && Meals.Shares(heldItem);
            if (offer && !offered && !blocked && time >= drawUntil && inventory != null) inventory.AskServe();
            offered = offer;
            if (blocked || time < drawUntil || time < nextUseTime || heldItem == null || inventory == null || !GameInput.firePressed) return;
            usingItem = true;
            useElapsed = 0f;
            useDuration = Mathf.Max(0.2f, heldItem.useTime);
            useProgress01 = 0f;
            inventory.RequestUseRpc(inventory.heldLocation);
            PlayAction(AvatarAction.Use);
        }

        void UpdateRadio(float dt, float time, bool blocked)
        {
            if (usingItem)
            {
                UpdateUse(dt, time, blocked);
                AirstrikeRadio.Calling();
                return;
            }
            if (!AirstrikeRadio.Aim(player, blocked || time < drawUntil || time < nextUseTime)) return;
            usingItem = true;
            useElapsed = 0f;
            useDuration = AirstrikeSystem.callSeconds;
            useProgress01 = 0f;
            PlayAction(AvatarAction.Use);
        }

        void UpdatePlacement(bool blocked)
        {
            if (blocked || !GameInput.firePressed) return;
            BeginPlacement();
        }

        void BeginPlacement()
        {
            if (player == null || player.buildTool == null || inventory == null || player.buildTool.isActive) return;
            player.buildTool.BeginItemPlacement(inventory.heldLocation);
        }

        bool BuildToolActive() => player != null && player.buildTool != null && player.buildTool.isActive;

        public void DigStroke()
        {
            if (!isGunHeld) PlayAction(heldWeapon != null && !knuckled ? AvatarAction.Swing : AvatarAction.PunchRight);
        }

        void UpdateTreasureMap(float time, bool blocked)
        {
            if (blocked || time < drawUntil || inventory == null || !GameInput.firePressed || Game.ui == null) return;
            Game.ui.OpenTreasure(inventory.heldStack.data);
        }

        void PlayAction(AvatarAction action)
        {
            actionPlayed?.Invoke(action);
            if (IsSpawned) ActionRpc(action, meleeStep);
        }

        void ApplyMotorModifiers()
        {
            if (motor == null) return;
            if (!isGunHeld)
            {
                motor.fovMultiplier = 1f;
                motor.lookScale = 1f;
                motor.moveMultiplier = ArtPace();
                return;
            }
            float ads = Ease(aimBlend);
            float fov = AimFieldOfView(ads);
            ZoomLook(fov);
            motor.fovMultiplier = fov / Mathf.Max(1f, cachedFov) * (1f + fovKick * Mathf.Lerp(1f, 0.6f, ads));
            motor.moveMultiplier = Mathf.Lerp(CarryMultiplier(heldWeapon), heldWeapon.adsMoveMultiplier, ads) * HeavyPace(heldWeapon) * MagicPace(heldWeapon);
        }

        void ResetMotorModifiers()
        {
            if (motor == null) return;
            motor.fovMultiplier = 1f;
            motor.lookScale = 1f;
            motor.moveMultiplier = 1f;
        }

        void RefreshFov(float time)
        {
            if (time < nextFovCheck) return;
            nextFovCheck = time + 1f;
            cachedFov = GameSettings.fieldOfView;
        }

        void UpdateScope()
        {
            bool show = isScoped && player != null && player.isAlive;
            if (show && scope == null && CombatLibrary.canRender)
            {
                CombatLibrary lib = Library();
                if (lib != null && lib.scopeSprite != null) scope = CombatScope.Create(lib.scopeSprite, this);
            }
            if (scope != null) scope.SetBlend(show ? Mathf.InverseLerp(scopeThreshold, 1f, aimBlend) : 0f);
        }

        void DestroyScope()
        {
            if (scope != null) Destroy(scope.gameObject);
            scope = null;
        }

        bool OwnerDouble()
        {
            int every = StatsFor(heldWeapon) != null ? stats.GetInt(StatId.DoubleShotEvery) : 0;
            if (every <= 0)
            {
                doubleCounter = 0;
                return false;
            }
            doubleCounter++;
            if (doubleCounter < every) return false;
            doubleCounter = 0;
            return true;
        }

        void CheckAckTimeout(float time)
        {
            if ((ushort)(sequenceSent - sequenceAcked) == 0 || time - lastAckTime < ackTimeout) return;
            sequenceAcked = sequenceSent;
            SyncAmmoFromInventory();
        }

        void LuckyShotFx()
        {
            Sfx.Play(SfxId.Coin, 0.35f, Random.Range(1.6f, 1.8f));
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void FireRpc(FireData data, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId) return;
            ItemStack held = inventory != null ? inventory.heldStack : ItemStack.empty;
            byte result = ServerFire(data, held, out ushort remaining);
            FireAckRpc(data.sequence, remaining, held.item, result);
        }

        byte ServerFire(FireData data, ItemStack held, out ushort remaining)
        {
            remaining = held.data;
            if (player == null || !player.isAlive || held.isEmpty || held.data == 0) return fireRejected;
            ItemDefinition item = Game.items != null ? Game.items.Get(held.item) : null;
            WeaponDefinition weapon = WeaponFit.Of(item, held.extra);
            if (weapon == null || !weapon.usesAmmo) return fireRejected;
            if (Time.time < serverReloadUntil && held.item == serverReloadItem && SameLocation(inventory.heldLocation, serverReloadLocation)) return fireRejected;
            if (WaterRules.BlocksShot(player)) return fireRejected;
            if (!IsFinite(data.origin) || !IsFinite(data.direction) || data.direction.sqrMagnitude < 0.0001f) return fireRejected;
            double now = NetworkManager.ServerTime.Time;
            double shotTime = ShotTime(data.time, now);
            if (shotTime - serverLastShot < ShotInterval(weapon, stats) * rateTolerance) return fireRejected;
            serverLastShot = shotTime;
            session.open = false;
            Vector3 origin = ServerOrigin(data.origin);
            Vector3 direction = data.direction.normalized;
            float spread = Mathf.Clamp(float.IsNaN(data.spread) ? 0f : data.spread, MinSpread(weapon, stats), MaxSpread(weapon));
            float fan = Mathf.Clamp(float.IsNaN(data.fan) ? pelletFan : data.fan, pelletFan * adsFanMultiplier, pelletFan);
            bool doubled = ServerDouble(data.pellets > SetSize(weapon, stats) * SplitCount(weapon, stats));
            ShotPattern pattern = BuildPattern(weapon, stats, data.seed, spread, fan, doubled);
            ProjectileSpec spec = BuildSpec(weapon, held.item, stats, origin, direction, OwnerClientId);
            spec.jelly = ProjectileSystem.JellySpark(player, weapon.ignoresMods ? null : stats);
            if (Obsidian.TakesBolt(item) && Obsidian.ServerSpend(OwnerClientId, inventory.heldLocation))
            {
                spec.damage *= Obsidian.boltGain;
                spec.piercesArmor = true;
            }
            bool free = StatsFor(weapon) != null && Random.value * 100f < stats.Get(StatId.FreeAmmoChance);
            if (!free && !AdminSystem.endlessAmmo)
            {
                remaining = (ushort)(held.data - 1);
                inventory.ServerSetHeldData(remaining);
            }
            if (!AdminSystem.endlessAmmo) ServerWearCrystal(weapon);
            if (!ServerHeavy(weapon, spec, shotTime)) ServerLaunch(spec, pattern, shotTime, now);
            ServerEchoShot(weapon, spec, pattern);
            return free ? fireFree : fireAccepted;
        }

        static double ShotTime(double claimed, double now)
        {
            if (double.IsNaN(claimed) || claimed < now - 2.0) return now - 2.0;
            return System.Math.Min(claimed, now + 1.0);
        }

        Vector3 ServerOrigin(Vector3 claimed)
        {
            DamageSystem.SyncPhysics();
            Vector3 eye = player.eyePosition;
            return SafeOrigin(eye, (claimed - eye).sqrMagnitude > maxOriginDistance * maxOriginDistance ? eye : claimed);
        }

        void ServerLaunch(ProjectileSpec spec, ShotPattern pattern, double shotTime, double now)
        {
            ProjectileSystem projectiles = Game.projectiles;
            if (projectiles == null) return;
            bool remote = OwnerClientId != NetworkManager.ServerClientId;
            bool rewound = spec.hitscan && remote;
            if (rewound) projectiles.BeginRewind(shotTime, transform);
            float lag = remote && !rewound && projectiles.rewindEnabled ? Mathf.Clamp((float)(now - shotTime), 0f, projectiles.maxRewind) : 0f;
            SpawnServerPattern(spec, pattern, lag);
            if (rewound) projectiles.EndRewind();
            projectiles.BroadcastPattern(spec, pattern, OwnerClientId);
        }

        void SpawnServerPattern(ProjectileSpec spec, ShotPattern pattern, float lag)
        {
            ProjectileSystem projectiles = Game.projectiles;
            float speed = spec.velocity.magnitude;
            if (projectiles == null || speed < 0.01f) return;
            Vector3 forward = spec.velocity / speed;
            int count = pattern.count;
            spec.shot = projectiles.NextShot();
            for (int i = 0; i < count; i++)
            {
                ProjectileSpec pellet = Pellet(spec, pattern, i, extraPelletDamage);
                pellet.velocity = pattern.Direction(forward, i) * speed;
                projectiles.SpawnServer(pellet, lag);
            }
        }

        public static ProjectileSpec Pellet(ProjectileSpec spec, ShotPattern pattern, int index, float extraDamage)
        {
            ProjectileSpec pellet = spec;
            float split = pattern.splitDamage;
            float life = 1f / (pattern.splitCount * Mathf.Max(1, (int)pattern.basePellets));
            float extra = pattern.IsExtra(index) ? extraDamage : 1f;
            float blast = split * (pellet.heavy > 0 ? extra : 1f);
            float share = Mathf.Max(1, (int)pattern.basePellets) / (float)pattern.count;
            pellet.seed = pattern.IsSeed(index);
            pellet.damage *= extra * split;
            pellet.explosionDamage *= blast;
            pellet.lifeOnHit *= life * extra;
            pellet.isSurplus = index >= Mathf.Max(1, (int)pattern.basePellets);
            pellet.structureShare = share / Mathf.Max(0.01f, extra * split);
            pellet.blastShare = share / Mathf.Max(0.01f, blast);
            return pellet;
        }

        bool ServerDouble(bool claimed)
        {
            int every = StatsFor(heldWeapon) != null ? stats.GetInt(StatId.DoubleShotEvery) : 0;
            if (every <= 0)
            {
                serverDoubleCounter = 0;
                return false;
            }
            serverDoubleCounter++;
            if (!claimed || serverDoubleCounter < every - 1)
            {
                if (serverDoubleCounter > every) serverDoubleCounter = every;
                return false;
            }
            serverDoubleCounter = 0;
            return true;
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        void FireAckRpc(ushort sequence, ushort ammo, ushort item, byte result)
        {
            if ((short)(sequence - sequenceAcked) > 0) sequenceAcked = sequence;
            lastAckTime = Time.time;
            if (item != heldIndex || !isGunHeld || isReloading && !loadsSingly || (short)(sequence - reloadSequence) <= 0) return;
            ammoInMagazine = PredictedAmmo(ammo);
            if (result == fireFree && !heldWeapon.isChannelled) LuckyShotFx();
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void MeleeRpc(Vector3 direction, double time, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || player == null || !player.isAlive) return;
            WeaponDefinition melee = activeMelee;
            if (melee == null || !IsFinite(direction) || direction.sqrMagnitude < 0.0001f) return;
            double now = NetworkManager.ServerTime.Time;
            double swingTime = double.IsNaN(time) || time < now - 2.0 ? now - 2.0 : time;
            if (swingTime > now + 1.0) swingTime = now + 1.0;
            if (swingTime - serverLastMelee < SwingDuration(melee) * rateTolerance) return;
            serverLastMelee = swingTime;
            if (EnemyBehaviourParasite.ServerSwing(player)) return;
            direction.Normalize();
            DamageSystem.SyncPhysics();
            if (!TraceMelee(player.eyePosition, direction, melee.meleeRange, out RaycastHit hit, out MeleeSurface surface, out Component target)) return;
            bool ownEffect = target is ResourceNode;
            surface = ServerMeleeHit(melee, hit, surface, target, direction);
            if (surface == MeleeSurface.None) return;
            SfxId hitSound = blade ? SfxId.BladeHit : melee != heldWeapon || knuckled ? SfxId.PunchHit : SfxId.MeleeHit;
            MeleeFxRpc(hit.point, hit.normal, surface, hitSound, (ownEffect && surface != MeleeSurface.Blocked) || surface == MeleeSurface.Repair);
        }

        MeleeSurface ServerMeleeHit(WeaponDefinition melee, RaycastHit hit, MeleeSurface surface, Component target, Vector3 direction)
        {
            bool fists = melee != heldWeapon;
            ushort weaponItem = fists ? (ushort)0 : heldIndex;
            float damage = melee.meleeDamage * (stats != null ? stats.Multiplier(StatId.DamagePercent) : 1f);
            if (!fists && inventory != null) damage *= Obsidian.Edge(heldItem, inventory.heldStack);
            StructurePiece piece = target as StructurePiece;
            if (piece != null)
            {
                if (melee.repairsStructures && DamageSystem.IsAlliedStructure(piece, player))
                {
                    return piece.ServerRepair(player) ? MeleeSurface.Repair : MeleeSurface.None;
                }
                bool device = piece.device != null;
                float toolDamage = device ? fists ? 0f : damage : BuildingSystem.ToolDamage(piece.tier, weaponItem);
                if (toolDamage <= 0f)
                {
                    ToolHint(device ? "Com a mão não quebra: use arma, ferramenta ou explosivo" : BuildingSystem.ToolHint(piece.tier));
                    return MeleeSurface.Blocked;
                }
                var structureHit = new DamageInfo(toolDamage, hit.point, direction, DamageSource.Melee).WithAttacker(AttackerKind.Player, OwnerClientId, weaponItem);
                return DamageSystem.Apply(piece, structureHit) ? surface : MeleeSurface.Blocked;
            }
            ResourceNode node = target as ResourceNode;
            if (node != null)
            {
                if (!ResourceSystem.CanGather(fists ? null : melee, node.kind))
                {
                    ToolHint("Precisa de uma picareta para tirar metal");
                    return MeleeSurface.Blocked;
                }
                return Game.resources != null && Game.resources.ServerHit(node.nodeId, fists ? null : melee, player)
                    ? surface : MeleeSurface.None;
            }
            IDamageable damageable = target as IDamageable;
            if (damageable == null) return surface;
            bool headshot = DamageSystem.IsHeadshot(target, hit.point);
            var info = new DamageInfo(damage * (headshot ? 1.5f : 1f), hit.point, direction, DamageSource.Melee, headshot).WithAttacker(AttackerKind.Player, OwnerClientId, weaponItem);
            if (!DamageSystem.Apply(damageable, info)) return MeleeSurface.None;
            if (!fists && inventory != null && Obsidian.IsDagger(heldItem)) Obsidian.ServerCut(inventory, OwnerClientId, target);
            ServerOnHit(target, hit.point, info.amount, Game.projectiles != null ? Game.projectiles.NextShot() : 0, false);
            return surface;
        }

        void ToolHint(string text)
        {
            if (Time.time < nextToolHint || Game.chat == null) return;
            nextToolHint = Time.time + 4f;
            Game.chat.ServerNotify(OwnerClientId, text, UiTheme.bad);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void MeleeFxRpc(Vector3 point, Vector3 normal, MeleeSurface surface, SfxId sound, bool ownEffect)
        {
            if (!ownEffect) PlayMeleeImpact(point, normal, surface, IsOwner, sound);
            LandSwing(surface, IsOwner);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void ThrowRpc(Vector3 origin, Vector3 velocity, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || player == null || !player.isAlive || inventory == null) return;
            ItemStack held = inventory.heldStack;
            ItemDefinition item = Game.items != null ? Game.items.Get(held.item) : null;
            if (held.isEmpty || item == null || item.category != ItemCategory.Explosive || item.spawnPrefab == null) return;
            if (!IsFinite(origin) || !IsFinite(velocity)) return;
            float now = Time.time;
            if (now < serverNextThrow) return;
            serverNextThrow = now + throwCooldown * rateTolerance;
            DamageSystem.SyncPhysics();
            Vector3 eye = player.eyePosition;
            if ((origin - eye).sqrMagnitude > 4f) origin = eye + (velocity.sqrMagnitude > 0.01f ? velocity.normalized : transform.forward) * 0.4f;
            origin = SafeOrigin(eye, origin);
            WeaponDefinition weapon = item.weapon;
            float maxSpeed = (weapon != null ? weapon.throwForce : 18f) * 1.35f + 14f;
            if (velocity.magnitude > maxSpeed) velocity = velocity.normalized * maxSpeed;
            if (!inventory.ServerConsume(held.item, 1)) return;
            SpawnExplosive(item, weapon, held.item, origin, velocity);
            ActionFxRpc(AvatarAction.Throw, 0);
        }

        void SpawnExplosive(ItemDefinition item, WeaponDefinition weapon, ushort itemIndex, Vector3 origin, Vector3 velocity, bool impact = false)
        {
            Quaternion rotation = velocity.sqrMagnitude > 0.01f ? Quaternion.LookRotation(velocity) : Quaternion.identity;
            GameObject instance = Instantiate(item.spawnPrefab, origin, rotation);
            NetworkObject networkObject = instance.GetComponent<NetworkObject>();
            if (networkObject == null)
            {
                Destroy(instance);
                return;
            }
            Explosive explosive = instance.GetComponent<Explosive>();
            if (explosive != null) explosive.Arm(weapon, itemIndex, OwnerClientId, velocity);
            if (explosive != null && impact) explosive.ArmImpact(transform);
            networkObject.Spawn(true);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void ActionRpc(AvatarAction action, byte step, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || action == AvatarAction.Fire) return;
            float now = Time.time;
            if (now < serverNextAction) return;
            serverNextAction = now + 0.08f;
            ActionFxRpc(action, step);
        }

        [Rpc(SendTo.NotOwner, InvokePermission = RpcInvokePermission.Server)]
        void ActionFxRpc(AvatarAction action, byte step)
        {
            if (action == AvatarAction.Swing) meleeStep = (byte)(step % 3);
            ShowSwing(action);
            actionPlayed?.Invoke(action);
            if (action == AvatarAction.Throw) Sfx.PlayAt(SfxId.Throw, transform.position + Vector3.up * 1.3f, 0.8f, 1f);
        }

        public void ServerSendHitConfirm(HitConfirm hit)
        {
            if (!IsServer) return;
            float merge = hitMergeDistance * hitMergeDistance;
            for (int i = 0; i < pendingHits.Count; i++)
            {
                HitConfirm existing = pendingHits[i];
                if (existing.melee != hit.melee || existing.structure != hit.structure || existing.player != hit.player || existing.periodic != hit.periodic || existing.vehicle != hit.vehicle || (existing.amount <= 0f) != (hit.amount <= 0f) || (existing.point - hit.point).sqrMagnitude > merge) continue;
                existing.amount += hit.amount;
                existing.critical |= hit.critical;
                existing.killed |= hit.killed;
                pendingHits[i] = existing;
                return;
            }
            if (pendingHits.Count < 16) pendingHits.Add(hit);
        }

        void FlushHits()
        {
            if (IsSpawned)
            {
                for (int i = 0; i < pendingHits.Count; i++) HitConfirmRpc(pendingHits[i]);
            }
            pendingHits.Clear();
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        void HitConfirmRpc(HitConfirm hit)
        {
            GameEvents.RaiseHitConfirmed(hit);
            if (hit.amount <= 0f && !hit.killed)
            {
                Sfx.Play(SfxId.Ricochet, 0.35f, Random.Range(0.5f, 0.6f));
                return;
            }
            bool remote = (hit.point - transform.position).sqrMagnitude > confirmReach * confirmReach;
            if (hit.killed && (hit.periodic || remote))
            {
                if (!hit.structure) Sfx.Play(SfxId.KillTick, 0.6f, Random.Range(0.97f, 1.03f));
            }
            else if (hit.killed)
            {
                if (!hit.structure) Sfx.Play(SfxId.KillTick, 0.9f, Random.Range(0.97f, 1.03f));
            }
            else if (!hit.melee && !hit.periodic)
            {
                if (hit.critical) Sfx.Play(SfxId.Headshot, .9f, Random.Range(.97f, 1.03f));
                else if (hit.structure) Sfx.Play(SfxId.Hit, .3f, Random.Range(.55f, .65f));
                else Sfx.Play(SfxId.Hit, .8f, Random.Range(.95f, 1.1f));
            }
            PlayerStats bonus = StatsFor(heldWeapon);
            if (hit.structure || bonus == null || bonus.Get(StatId.LifeOnHit) <= 0f) return;
            CombatLibrary lib = Library();
            if (lib != null) ProjectileSystem.SpawnEffect(lib.lifeSteal, hit.point, Vector3.up, 1f);
        }

        WeaponDefinition Fists()
        {
            CombatLibrary lib = Library();
            if (lib != null && lib.fists != null) return lib.fists;
            if (runtimeFists != null) return runtimeFists;
            runtimeFists = ScriptableObject.CreateInstance<WeaponDefinition>();
            runtimeFists.name = "Punhos";
            runtimeFists.weaponClass = WeaponClass.Melee;
            runtimeFists.meleeDamage = 12f;
            runtimeFists.meleeRange = 1.9f;
            runtimeFists.meleeRate = 2.2f;
            runtimeFists.structureDamage = 0.02f;
            return runtimeFists;
        }

        public static ProjectileSpec BuildSpec(WeaponDefinition weapon, ushort weaponItem, PlayerStats stats, Vector3 origin, Vector3 direction, ulong owner)
        {
            if (weapon.ignoresMods) stats = null;
            bool straight = weapon.hitscan;
            float magnetic = straight || weapon.weaponClass == WeaponClass.Melee || weapon.action == WeaponAction.Stream ? 0f : StatValue(stats, StatId.MagneticStrength);
            float magneticRange = StatValue(stats, StatId.MagneticRange);
            int boomerang = straight ? 0 : Mathf.Clamp(StatInt(stats, StatId.Boomerang), 0, 1);
            float speedMultiplier = StatMultiplier(stats, StatId.ProjectileSpeedPercent);
            if (magnetic > 0f) speedMultiplier *= 0.72f;
            if (boomerang > 0) speedMultiplier *= 0.62f;
            float damage = weapon.damage * StatMultiplier(stats, StatId.DamagePercent) * MagnetShare(stats, magnetic);
            float speed = Mathf.Max(5f, weapon.projectileSpeed * speedMultiplier);
            Vector3 forward = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward;
            var spec = new ProjectileSpec
            {
                origin = origin,
                velocity = forward * speed,
                gravity = straight ? 0f : weapon.projectileGravity,
                range = Mathf.Max(1f, weapon.range),
                damage = damage,
                headshotMultiplier = weapon.headshotMultiplier + StatValue(stats, StatId.HeadshotDamagePercent) / 100f,
                structureMultiplier = weapon.structureDamage * StatMultiplier(stats, StatId.StructureDamagePercent),
                ownerClientId = owner,
                attackerKind = AttackerKind.Player,
                weaponItem = weaponItem,
                tracerColor = TracerColor(weapon, stats),
                pierce = (byte)Mathf.Clamp(StatInt(stats, StatId.Pierce), 0, 12),
                ricochet = (byte)(straight ? 0 : Mathf.Clamp(StatInt(stats, StatId.Ricochet), 0, 12)),
                bounces = (byte)(straight ? 0 : Mathf.Clamp(StatInt(stats, StatId.BouncyBullets), 0, 12)),
                boomerang = (byte)boomerang,
                homingStrength = magnetic,
                homingRange = magnetic > 0f ? Mathf.Max(4f, magneticRange > 0f ? magneticRange : defaultMagneticRange) : 0f,
                explosionRadius = Mathf.Max(0f, StatValue(stats, StatId.ExplosionRadius)),
                explosionDamage = damage * Mathf.Max(0f, StatValue(stats, StatId.ExplosionDamagePercent)) / 100f,
                slowPercent = Mathf.Clamp(StatValue(stats, StatId.GooSlowPercent), 0f, 90f),
                poisonDps = Mathf.Max(0f, StatValue(stats, StatId.PoisonDps)),
                frostPercent = Mathf.Clamp(StatValue(stats, StatId.FrostSlowPercent), 0f, 90f),
                chain = (byte)Mathf.Clamp(StatInt(stats, StatId.ChainLightning), 0, 6),
                seed = false,
                lifeOnHit = Mathf.Max(0f, StatValue(stats, StatId.LifeOnHit)),
                hitscan = straight,
                electric = (byte)Mathf.Clamp(StatInt(stats, StatId.ElectricBullets), 0, 3),
                burnDps = Mathf.Clamp(StatValue(stats, StatId.FireBullets), 0f, 50f),
                extra = weapon.fitted,
                magic = weapon.magic == MagicKind.Quarrel || weapon.magic == MagicKind.Shard ? (byte)weapon.magic : (byte)0
            };
            if (!straight) spec.bounces = (byte)Mathf.Clamp(spec.bounces + weapon.rebounds, 0, 12);
            return weapon.isHeavy ? ShapeHeavy(weapon, stats, spec) : spec;
        }

        static float MagnetShare(PlayerStats stats, float strength) => stats != null && stats.steadyMagnet ? 1f : MagneticDamage(strength);

        public static float MagneticDamage(float strength) => strength <= 0f ? 1f : Mathf.Lerp(magneticLeastDamage, magneticMostDamage, Mathf.InverseLerp(magneticFirst, magneticLast, strength));

        public static ShotPattern BuildPattern(WeaponDefinition weapon, PlayerStats stats, int seed, float spread, float fan, bool doubled)
        {
            if (weapon.ignoresMods) stats = null;
            int basePellets = Mathf.Clamp(weapon.pellets, 1, 24);
            int perSet = SetSize(weapon, stats);
            int split = SplitCount(weapon, stats);
            int total = Mathf.Min(perSet * (doubled ? 2 : 1) * split, 64);
            int seedChance = Mathf.Clamp(Mathf.RoundToInt(StatValue(stats, StatId.SeedBulletChance)), 0, 100);
            return new ShotPattern { seed = seed, pellets = (byte)total, perSet = (byte)perSet, basePellets = (byte)basePellets, seedChance = (byte)seedChance, spread = spread, fan = fan, split = (byte)split };
        }

        public static int MagazineCapacity(WeaponDefinition weapon, PlayerStats stats) => Mathf.Clamp(Mathf.RoundToInt(weapon.magazineSize * Mathf.Max(0.1f, StatMultiplier(weapon.ignoresMods ? null : stats, StatId.MagazinePercent))), 1, ushort.MaxValue);

        public static int SplitCount(WeaponDefinition weapon, PlayerStats stats) => weapon.hitscan ? 1 : Mathf.Clamp(StatInt(stats, StatId.SplitShot), 1, ShotPattern.maxSplit);

        static int SetSize(WeaponDefinition weapon, PlayerStats stats) => Mathf.Clamp(weapon.pellets, 1, 24) + Mathf.Clamp(StatInt(stats, StatId.ExtraPellets), 0, 8);

        public static Color TracerColor(WeaponDefinition weapon, PlayerStats stats)
        {
            Color baseColor = weapon.tracerColor;
            if (stats == null) return baseColor;
            if (stats.Has(StatId.ElectricBullets)) return Color.Lerp(baseColor, new Color(0.3f, 0.78f, 1f, 1f), 0.9f);
            if (stats.Has(StatId.FireBullets)) return Color.Lerp(baseColor, new Color(1f, 0.36f, 0.08f, 1f), 0.9f);
            if (!weapon.hitscan && stats.Has(StatId.MagneticStrength)) return Color.Lerp(baseColor, new Color(0.78f, 0.42f, 1f, 1f), 0.8f);
            if (!weapon.hitscan && stats.Has(StatId.Boomerang)) return Color.Lerp(baseColor, new Color(0.5f, 1f, 0.4f, 1f), 0.8f);
            if (stats.Has(StatId.GooSlowPercent)) return Color.Lerp(baseColor, new Color(0.3f, 0.6f, 1f, 1f), 0.8f);
            if (stats.Has(StatId.ExplosionRadius)) return Color.Lerp(baseColor, new Color(1f, 0.42f, 0.18f, 1f), 0.75f);
            if (!weapon.hitscan && stats.Has(StatId.BouncyBullets)) return Color.Lerp(baseColor, new Color(1f, 0.5f, 0.85f, 1f), 0.75f);
            if (stats.Has(StatId.SeedBulletChance)) return Color.Lerp(baseColor, new Color(0.45f, 0.95f, 0.3f, 1f), 0.6f);
            if (stats.Has(StatId.Pierce)) return Color.Lerp(baseColor, new Color(0.55f, 0.95f, 1f, 1f), 0.6f);
            return baseColor;
        }

        public static float ShotInterval(WeaponDefinition weapon, PlayerStats stats)
        {
            float rate = Mathf.Max(0.1f, weapon.fireRate * StatMultiplier(weapon.ignoresMods ? null : stats, StatId.FireRatePercent));
            return 1f / rate;
        }

        static float MinSpread(WeaponDefinition weapon, PlayerStats stats)
        {
            float reduction = stats != null ? stats.Reduction(StatId.SpreadReductionPercent, 0.25f) : 1f;
            return Mathf.Min(weapon.adsSpread, weapon.hipSpread) * reduction * 0.8f * (weapon.hasBipod ? WeaponFit.bracedSpread : 1f);
        }

        static float MaxSpread(WeaponDefinition weapon) => Mathf.Max(weapon.hipSpread, weapon.adsSpread) + weapon.moveSpread + weapon.airSpread + weapon.maxBloom + 1f;

        static float CarryMultiplier(WeaponDefinition weapon)
        {
            switch (weapon.weaponClass)
            {
                case WeaponClass.Lmg: return 0.88f;
                case WeaponClass.Sniper: return 0.94f;
                case WeaponClass.Shotgun: return 0.97f;
                default: return 1f;
            }
        }

        public static float FlashScale(WeaponDefinition weapon) => (weapon.magic == MagicKind.Quarrel ? 1f : ClassFlash(weapon.weaponClass)) * weapon.flashScale;

        static float ClassFlash(WeaponClass weaponClass)
        {
            switch (weaponClass)
            {
                case WeaponClass.Pistol: return 0.75f;
                case WeaponClass.Smg: return 0.85f;
                case WeaponClass.Shotgun: return 1.35f;
                case WeaponClass.Sniper: return 1.5f;
                case WeaponClass.Lmg: return 1.1f;
                case WeaponClass.Bow:
                case WeaponClass.Magic:
                case WeaponClass.Cannon: return 0f;
                default: return 1f;
            }
        }

        internal static bool EjectsShell(WeaponDefinition weapon)
        {
            if (weapon.fireMode == FireMode.Bolt || weapon.isHeavy && weapon.action != WeaponAction.Spin) return false;
            switch (weapon.weaponClass)
            {
                case WeaponClass.Bow:
                case WeaponClass.Magic:
                case WeaponClass.Cannon: return false;
                case WeaponClass.Pistol: return weapon.magazineSize > 6;
                case WeaponClass.Shotgun: return weapon.fireMode == FireMode.Pump;
                default: return true;
            }
        }

        static float StatValue(PlayerStats stats, StatId stat) => stats != null ? stats.Get(stat) : 0f;

        static int StatInt(PlayerStats stats, StatId stat) => stats != null ? stats.GetInt(stat) : 0;

        static float StatMultiplier(PlayerStats stats, StatId stat) => stats != null ? stats.Multiplier(stat) : 1f;

        static bool IsFinite(Vector3 value) => !float.IsNaN(value.x) && !float.IsNaN(value.y) && !float.IsNaN(value.z) && !float.IsInfinity(value.x) && !float.IsInfinity(value.y) && !float.IsInfinity(value.z);

        static float Ease(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        static void SortHits(RaycastHit[] buffer, int count)
        {
            for (int i = 1; i < count; i++)
            {
                RaycastHit key = buffer[i];
                float distance = key.distance;
                int j = i - 1;
                while (j >= 0 && buffer[j].distance > distance)
                {
                    buffer[j + 1] = buffer[j];
                    j--;
                }
                buffer[j + 1] = key;
            }
        }
    }
}
