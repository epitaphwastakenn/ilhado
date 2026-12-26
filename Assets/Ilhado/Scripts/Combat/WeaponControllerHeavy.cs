using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        const float railHoldLimit = 2.6f;
        const float channelRest = 0.24f;
        const float chargeRest = 0.35f;
        const float spinRest = 1.5f;
        const float noiseInterval = 0.5f;
        const float tubeStep = 0.041f;
        const float aimShareInterval = 0.07f;
        const float aimShareReach = 0.35f;

        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");

        readonly NetworkVariable<byte> shownHeavy = new NetworkVariable<byte>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        readonly NetworkVariable<byte> shownLoad = new NetworkVariable<byte>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        readonly NetworkVariable<Vector3> shownAim = new NetworkVariable<Vector3>(Vector3.zero, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        readonly RaycastHit[] heavyHits = new RaycastHit[32];
        readonly Vector3[] beamBodies = new Vector3[6];
        readonly Collider[] beamColliders = new Collider[6];

        float heavyPower;
        float heavyFullSince = -1f;
        float nextNoise;
        byte heavyState;
        byte heardState;
        float nextAimShare;
        float seenAimTime = -1f;
        Vector3 seenAim;
        WeaponDefinition gearWeapon;
        int gearVersion = -1;
        HeavyGear viewGear;
        HeavyGear worldGear;
        JudgementBeam beam;
        FlameStream stream;
        SoundLoop chargeVoice;
        SoundLoop holdVoice;
        MaterialPropertyBlock heavyBlock;
        Renderer paintedView;
        Renderer paintedWorld;

        public float heavy01 => heavyPower;
        public bool isHeavyFull => heavyPower >= 0.999f;
        byte shownState => IsOwner ? heavyState : shownHeavy.Value;
        bool standing => player != null && player.isAlive;
        internal bool isBeaming => standing && shownState == 2 && heldWeapon != null && heldWeapon.action == WeaponAction.Beam;
        internal bool isStreaming => standing && shownState == 2 && heldWeapon != null && heldWeapon.action == WeaponAction.Stream;
        internal bool beamInView => ownFirstPerson;
        internal byte heavyShown => shownState;

        internal int rocketsSeen
        {
            get
            {
                WeaponDefinition weapon = heldWeapon;
                if (weapon == null || weapon.action != WeaponAction.Rocket) return int.MaxValue;
                if (IsOwner) return ammoInMagazine;
                return shownLoad.Value > 0 ? shownLoad.Value - 1 : weapon.magazineSize;
            }
        }

        internal bool stoneSpent
        {
            get
            {
                WeaponDefinition weapon = heldWeapon;
                if (weapon == null || weapon.action != WeaponAction.Beam) return false;
                return IsOwner ? ammoInMagazine <= 0 : shownLoad.Value == 1;
            }
        }

        internal bool bowEmpty
        {
            get
            {
                WeaponDefinition weapon = heldWeapon;
                if (weapon == null || weapon.reloadStyle != ReloadStyle.Bow) return false;
                return IsOwner ? ammoInMagazine <= 0 : shownLoad.Value == 1;
            }
        }

        internal Vector3 BeamBody(int index) => beamBodies[index];

        internal Collider BeamCollider(int index) => beamColliders[index];

        PlayerStats StatsFor(WeaponDefinition weapon) => weapon != null && weapon.ignoresMods ? null : stats;

        void ShowHeavy(byte value)
        {
            heavyState = value;
            if (IsSpawned && IsOwner && shownHeavy.Value != value) shownHeavy.Value = value;
        }

        void ShowLoad(WeaponDefinition weapon)
        {
            int value = 0;
            if (weapon != null && weapon.action == WeaponAction.Rocket) value = Mathf.Clamp(ammoInMagazine, 0, 254) + 1;
            else if (weapon != null && (weapon.action == WeaponAction.Beam || weapon.reloadStyle == ReloadStyle.Bow) && ammoInMagazine <= 0) value = 1;
            if (IsSpawned && shownLoad.Value != value) shownLoad.Value = (byte)value;
        }

        void ShareAim(Vector3 point)
        {
            if (!IsSpawned || Time.time < nextAimShare) return;
            nextAimShare = Time.time + aimShareInterval;
            shownAim.Value = point;
        }

        Vector3 SeenAim(Ray ray)
        {
            Vector3 toward = shownAim.Value - ray.origin;
            Vector3 wanted = toward.sqrMagnitude > 1f && Vector3.Dot(toward.normalized, ray.direction) > 0.5f ? Vector3.RotateTowards(ray.direction, toward.normalized, aimShareReach, 0f) : ray.direction;
            bool fresh = Time.time - seenAimTime > 0.25f;
            seenAimTime = Time.time;
            seenAim = fresh ? wanted : Vector3.Slerp(seenAim, wanted, 1f - Mathf.Exp(-22f * Time.deltaTime));
            return seenAim;
        }

        void CancelHeavy()
        {
            heavyPower = 0f;
            heavyFullSince = -1f;
            ShowHeavy(0);
        }

        void CoolHeavy(float dt)
        {
            if (heavyPower <= 0f && heavyState == 0) return;
            float seconds = heldWeapon != null && heldWeapon.action == WeaponAction.Spin ? spinRest : chargeRest;
            heavyPower = Mathf.MoveTowards(heavyPower, 0f, dt / seconds);
            heavyFullSince = -1f;
            ShowHeavy(0);
        }

        bool HeavyTrigger(WeaponDefinition weapon, bool trigger, bool held, float dt, float time)
        {
            if (weapon.action == WeaponAction.Normal || weapon.action == WeaponAction.Rocket) return trigger;
            bool free = ammoInMagazine > 0 && !isReloading && time >= drawUntil && time >= lastSprintTime + sprintFireDelay && !WaterRules.BlocksShot(player);
            bool pull = held && !fireLocked && free;
            if (weapon.action == WeaponAction.Charge) return ChargeTrigger(weapon, trigger, pull, free, dt, time);
            bool spins = weapon.action == WeaponAction.Spin;
            bool warm = pull || spins && isAiming && free;
            heavyPower = Mathf.MoveTowards(heavyPower, warm ? 1f : 0f, dt / (warm ? Mathf.Max(0.05f, weapon.spinTime) : spins ? spinRest : channelRest));
            bool live = pull && heavyPower >= 1f;
            ShowHeavy((byte)(live ? 2 : warm ? 1 : 0));
            return trigger && (live || !free);
        }

        bool ChargeTrigger(WeaponDefinition weapon, bool trigger, bool pull, bool free, float dt, float time)
        {
            if (!free)
            {
                CoolHeavy(dt);
                return trigger;
            }
            if (pull && time >= nextFireTime)
            {
                heavyPower = Mathf.MoveTowards(heavyPower, 1f, dt / Mathf.Max(0.05f, weapon.spinTime));
                if (isHeavyFull && heavyFullSince < 0f)
                {
                    heavyFullSince = time;
                    Sfx.Play(SfxId.Zap, 0.35f, 1.7f);
                }
                ShowHeavy((byte)(isHeavyFull ? 2 : 1));
                if (heavyFullSince < 0f || time - heavyFullSince < railHoldLimit) return false;
                fireLocked = true;
                CancelHeavy();
                return true;
            }
            if (heavyFullSince >= 0f)
            {
                CancelHeavy();
                return true;
            }
            CoolHeavy(dt);
            return false;
        }

        bool ShootHeavy(WeaponDefinition weapon, float time, float scheduled)
        {
            if (!weapon.isChannelled) return false;
            bool beaming = weapon.action == WeaponAction.Beam;
            if (consecutiveShots++ == 0)
            {
                if (cameraRig != null) cameraRig.AddShake(beaming ? 0.42f : 0.2f);
                kicked?.Invoke(beaming ? 1.3f : 0.6f);
            }
            lastShotTime = time;
            DamageSystem.SyncPhysics();
            ComputeShotRay(weapon, out Vector3 origin, out Vector3 direction, out _);
            if ((ushort)(sequenceSent - sequenceAcked) == 0) lastAckTime = time;
            sequenceSent++;
            if (!AdminSystem.endlessAmmo) ammoInMagazine = Mathf.Max(0, ammoInMagazine - 1);
            double serverTime = NetworkManager != null ? NetworkManager.ServerTime.Time : 0.0;
            FireRpc(new FireData { origin = origin, direction = direction, seed = sequenceSent, pellets = 1, time = serverTime - Mathf.Max(0f, time - scheduled), spread = 0f, fan = pelletFan, sequence = sequenceSent });
            if (cameraRig != null) cameraRig.ShakeAtLeast(beaming ? 0.24f : 0.14f);
            fovKick = Mathf.Min(maxRecoilFov, fovKick + (beaming ? 0.024f : 0.01f));
            kicked?.Invoke(beaming ? 0.2f : 0.14f);
            if (beaming) TraceBeam();
            else ApplyRecoilRocket(weapon, direction);
            actionPlayed?.Invoke(AvatarAction.Fire);
            return true;
        }

        bool ServerHeavy(WeaponDefinition weapon, ProjectileSpec spec, double shotTime)
        {
            if (!weapon.isChannelled) return false;
            ProjectileSystem projectiles = Game.projectiles;
            if (projectiles == null) return true;
            if (Time.time >= nextNoise)
            {
                nextNoise = Time.time + noiseInterval;
                projectiles.ReportNoise(spec.origin, OwnerClientId);
            }
            bool rewound = OwnerClientId != NetworkManager.ServerClientId;
            if (rewound) projectiles.BeginRewind(shotTime, transform);
            if (weapon.action == WeaponAction.Beam)
            {
                spec.shot = projectiles.NextShot();
                projectiles.SpawnServer(spec);
            }
            else
            {
                projectiles.ServerStream(weapon, spec, transform);
            }
            if (rewound) projectiles.EndRewind();
            return true;
        }

        static ProjectileSpec ShapeHeavy(WeaponDefinition weapon, PlayerStats stats, ProjectileSpec spec)
        {
            switch (weapon.action)
            {
                case WeaponAction.Charge:
                case WeaponAction.Beam:
                    spec.pierce = 12;
                    break;
                case WeaponAction.Rocket:
                    spec.explosionRadius = Mathf.Max(weapon.explosionRadius, spec.explosionRadius);
                    spec.explosionDamage += weapon.explosionDamage * StatMultiplier(stats, StatId.DamagePercent) * MagnetShare(stats, spec.homingStrength);
                    spec.girth = 0.1f;
                    break;
            }
            spec.heavy = (byte)weapon.action;
            return spec;
        }

        bool PlayHeavyFire(WeaponDefinition weapon, Vector3 direction)
        {
            if (weapon.action != WeaponAction.Charge && weapon.action != WeaponAction.Rocket) return false;
            GunAudio.Owner(weapon, GunAudio.EmitterOfPlayer(OwnerClientId));
            bool rail = weapon.action == WeaponAction.Charge;
            if (cameraRig != null) cameraRig.AddShake(rail ? 0.5f : 0.34f);
            ArsenalLibrary fx = ArsenalLibrary.instance;
            if (fx == null || !CombatLibrary.canRender) return true;
            if (!ownFirstPerson)
            {
                FlashHeavy(weapon, direction);
                return true;
            }
            Vfx.Spawn(rail ? fx.railFlashView : fx.rocketFlashView, viewModel.muzzle.position, viewModel.muzzle.rotation, 1f, viewModel.muzzle);
            if (!rail) Backblast(direction);
            return true;
        }

        void FlashHeavy(WeaponDefinition weapon, Vector3 direction)
        {
            ArsenalLibrary fx = ArsenalLibrary.instance;
            if (fx == null || !CombatLibrary.canRender || !TryGetWorldMuzzle(out Vector3 muzzle)) return;
            bool rail = weapon.action == WeaponAction.Charge;
            Vfx.Spawn(rail ? fx.railFlashWorld : fx.rocketFlashWorld, muzzle, WorldMuzzleRotation(direction));
            if (!rail) Backblast(direction);
        }

        void Backblast(Vector3 direction)
        {
            ArsenalLibrary fx = ArsenalLibrary.instance;
            if (fx == null || fx.backblast == null) return;
            float side = player != null && player.isLeftHanded ? -0.22f : 0.22f;
            Vector3 breech = Eye() - direction * 0.95f + transform.right * side - Vector3.up * 0.08f;
            Vfx.Spawn(fx.backblast, breech, Quaternion.LookRotation(-direction));
        }

        bool PlayRemoteHeavy(WeaponDefinition weapon, Vector3 muzzle, Vector3 direction)
        {
            if (weapon == null || weapon.action != WeaponAction.Charge && weapon.action != WeaponAction.Rocket) return false;
            GunAudio.Remote(weapon, muzzle, GunAudio.EmitterOfPlayer(OwnerClientId));
            FlashHeavy(weapon, direction);
            actionPlayed?.Invoke(AvatarAction.Fire);
            return true;
        }

        internal BeamPath TraceBeam()
        {
            var path = new BeamPath();
            float range = heldWeapon.range;
            Vector3 origin;
            Vector3 direction;
            DamageSystem.SyncPhysics();
            if (IsOwner)
            {
                ComputeShotRay(heldWeapon, out origin, out direction, out path.from);
            }
            else
            {
                Ray ray = player.AimRay();
                origin = ray.origin;
                direction = SeenAim(ray);
                path.from = TryGetWorldMuzzle(out Vector3 muzzle) ? muzzle : origin + direction * 0.6f;
            }
            path.to = origin + direction * range;
            path.normal = -direction;
            int count = Physics.RaycastNonAlloc(origin, direction, heavyHits, range, Layers.shootMask, QueryTriggerInteraction.Ignore);
            SortHits(heavyHits, count);
            Component last = null;
            for (int i = 0; i < count; i++)
            {
                Collider collider = heavyHits[i].collider;
                if (collider == null || collider.transform.IsChildOf(transform) || Vehicle.Carries(collider, transform)) continue;
                IDamageable target = collider.GetComponentInParent<IDamageable>();
                var component = target as Component;
                if (component != null && IsBody(DamageSystem.Classify(component, out _)))
                {
                    if (!target.isAlive || component == last || path.bodies >= beamBodies.Length) continue;
                    last = component;
                    beamColliders[path.bodies] = collider;
                    beamBodies[path.bodies++] = heavyHits[i].distance > 0f ? heavyHits[i].point : origin + direction * 0.5f;
                    continue;
                }
                path.to = heavyHits[i].point;
                path.normal = heavyHits[i].normal;
                path.surface = collider;
                path.touched = true;
                break;
            }
            if (IsOwner) ShareAim(path.bodies > 0 ? beamBodies[0] : path.to);
            if (!ProjectileSystem.MeetsWater(origin, path.to, out Vector3 surface)) return path;
            path.to = surface;
            path.normal = Vector3.up;
            path.surface = null;
            path.touched = true;
            path.water = true;
            return path;
        }

        static bool IsBody(DamageTargetKind kind) => kind == DamageTargetKind.Player || kind == DamageTargetKind.Creature;

        internal void AimStream(Transform mouth)
        {
            WeaponDefinition weapon = heldWeapon;
            if (weapon == null) return;
            Vector3 from;
            Vector3 direction;
            if (IsOwner)
            {
                ComputeShotRay(weapon, out Vector3 origin, out direction, out from);
                if (ownFirstPerson) direction = (origin + direction * Mathf.Max(4f, weapon.range * 0.8f) - from).normalized;
            }
            else
            {
                direction = player.AimRay().direction;
                from = TryGetWorldMuzzle(out Vector3 muzzle) ? muzzle : Eye() + direction * 0.6f;
            }
            mouth.SetPositionAndRotation(from, Quaternion.LookRotation(direction));
        }

        static Vector3 TubeOffset(int index) => new Vector3((index & 1) == 0 ? tubeStep : -tubeStep, index < 2 ? tubeStep : -tubeStep, 0f);

        void SimulateHeavy(WeaponDefinition weapon, bool heavy)
        {
            if (!heavy)
            {
                heavyPower = 0f;
                return;
            }
            bool up = shownHeavy.Value > 0;
            float rest = weapon.action == WeaponAction.Spin ? spinRest : channelRest;
            heavyPower = shownHeavy.Value == 2 ? 1f : Mathf.MoveTowards(heavyPower, up ? 1f : 0f, Time.deltaTime / (up ? Mathf.Max(0.05f, weapon.spinTime) : rest));
        }

        void UpdateHeavyFx()
        {
            WeaponDefinition weapon = heldWeapon;
            bool heavy = weapon != null && weapon.isHeavy && standing;
            if (IsOwner) ShowLoad(standing ? weapon : null);
            else SimulateHeavy(weapon, heavy);
            HearHeavy(weapon, heavy);
            if (!CombatLibrary.canRender) return;
            if (gearWeapon != null && (!heavy || gearVersion != heldVersionValue)) DropGear();
            if (!heavy) return;
            FitGear(weapon);
            bool first = ownFirstPerson;
            bool live = shownState == 2 && weapon.action != WeaponAction.Charge;
            bool shownView = first && viewModel.weaponRenderer != null && viewModel.weaponRenderer.enabled;
            Renderer held = player.model != null ? player.model.heldRenderer : null;
            bool shownWorld = !first && held != null && held.enabled;
            Drive(viewGear, shownView, live);
            Drive(worldGear, shownWorld, live);
            if (viewModel != null && weapon.action == WeaponAction.Rocket && viewModel.muzzle != null) viewModel.muzzle.localPosition = weapon.muzzleLocal + TubeOffset(Mathf.Clamp(ammoInMagazine - 1, 0, 3));
            HeavyGear lit = shownView ? viewGear : worldGear;
            if (lit == null) return;
            if (heavyBlock == null) heavyBlock = new MaterialPropertyBlock();
            heavyBlock.SetColor(emissionId, Color.white * lit.glow);
            if (shownView) (paintedView = viewModel.weaponRenderer).SetPropertyBlock(heavyBlock);
            else if (held != null) (paintedWorld = held).SetPropertyBlock(heavyBlock);
        }

        void Drive(HeavyGear gear, bool visible, bool live)
        {
            if (gear == null) return;
            if (gear.gameObject.activeSelf != visible) gear.gameObject.SetActive(visible);
            if (!visible) return;
            gear.spent = stoneSpent;
            gear.Set(heavyPower, live, Time.deltaTime);
        }

        void FitGear(WeaponDefinition weapon)
        {
            Transform mount = player.model != null ? player.model.holdPoint : null;
            ArsenalLibrary fx = ArsenalLibrary.instance;
            if (fx == null) return;
            if (gearWeapon == null)
            {
                gearWeapon = weapon;
                gearVersion = heldVersionValue;
            }
            if (IsOwner && viewGear == null && viewModel != null && viewModel.weaponPivot != null) viewGear = Fit(fx.GearOf(weapon, true), viewModel.weaponPivot);
            if (worldGear == null && mount != null) worldGear = Fit(fx.GearOf(weapon, false), mount);
            if (weapon.action == WeaponAction.Beam && beam == null && fx.beam != null)
            {
                beam = Instantiate(fx.beam, transform, false);
                beam.Bind(this);
            }
            if (weapon.action == WeaponAction.Stream && stream == null && fx.stream != null)
            {
                stream = Instantiate(fx.stream, transform, false);
                stream.Bind(this);
            }
        }

        static HeavyGear Fit(HeavyGear prefab, Transform parent)
        {
            if (prefab == null) return null;
            HeavyGear gear = Instantiate(prefab, parent, false);
            if (parent != null && parent.gameObject.layer == Layers.player) Layers.Spread(gear.transform, Layers.player);
            gear.gameObject.SetActive(false);
            return gear;
        }

        void DropGear()
        {
            if (viewGear != null) Destroy(viewGear.gameObject);
            if (worldGear != null) Destroy(worldGear.gameObject);
            if (paintedView != null) paintedView.SetPropertyBlock(null);
            if (paintedWorld != null) paintedWorld.SetPropertyBlock(null);
            viewGear = null;
            worldGear = null;
            paintedView = null;
            paintedWorld = null;
            gearWeapon = null;
        }

        void HearHeavy(WeaponDefinition weapon, bool heavy)
        {
            byte state = heavy ? shownState : (byte)0;
            if (weapon == null) heardState = 0;
            byte before = heardState;
            heardState = state;
            bool charges = weapon != null && weapon.action == WeaponAction.Charge;
            HearCharge(charges ? state : (byte)0);
            if (weapon == null || !weapon.isHeavy || charges) return;
            if ((before > 0) == (state > 0) && (before == 2) == (state == 2)) return;
            switch (weapon.action)
            {
                case WeaponAction.Spin:
                    if (before == 0 && state > 0) Announce(SfxId.MinigunSpinUp);
                    else if (state == 0 && before > 0) Announce(SfxId.MinigunSpinDown);
                    break;
                case WeaponAction.Stream:
                    if (before == 0 && state > 0) Announce(SfxId.FlamerStart);
                    else if (before == 2 && state < 2) Announce(SfxId.FlamerStop);
                    break;
                case WeaponAction.Beam:
                    if (before == 0 && state > 0) Announce(SfxId.BeamStart);
                    else if (before == 2 && state < 2) Announce(SfxId.BeamStop);
                    break;
            }
        }

        void HearCharge(byte state)
        {
            if (!CombatLibrary.canRender) return;
            if (state > 0 && chargeVoice == null)
            {
                chargeVoice = ChargeLoop(SfxId.RailCharge, 0.02f);
                chargeVoice.randomStart = false;
                holdVoice = ChargeLoop(SfxId.PlasmaHum, 0.05f);
            }
            if (chargeVoice == null) return;
            chargeVoice.Set(state == 1, 1f, 1.05f);
            holdVoice.Set(state == 2, 0.85f, 1.7f + 0.04f * Mathf.Sin(Time.time * 37f));
        }

        float HeavyPace(WeaponDefinition weapon)
        {
            switch (weapon.action)
            {
                case WeaponAction.Spin: return Mathf.Lerp(0.82f, 0.56f, heavyPower);
                case WeaponAction.Beam: return Mathf.Lerp(1f, 0.6f, heavyPower);
                case WeaponAction.Stream: return Mathf.Lerp(0.96f, 0.84f, heavyPower);
                case WeaponAction.Charge: return Mathf.Lerp(1f, 0.62f, heavyPower);
                case WeaponAction.Rocket: return 0.88f;
                default: return 1f;
            }
        }

        SoundLoop ChargeLoop(SfxId sound, float rise)
        {
            SoundLoop loop = SoundLoop.Attach(transform, sound);
            loop.transform.localPosition = Vector3.up * 1.4f;
            loop.fadeIn = rise;
            loop.fadeOut = 0.1f;
            loop.flat = IsOwner;
            return loop;
        }

        void Announce(SfxId sound)
        {
            if (IsOwner) Sfx.Play(sound, 0.9f);
            else Sfx.PlayAt(sound, transform.position + Vector3.up * 1.3f, 1f);
        }
    }
}
