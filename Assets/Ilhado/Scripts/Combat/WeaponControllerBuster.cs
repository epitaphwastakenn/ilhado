using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        const float chargeStartDelay = 0.16f;
        const float heatRest = 0.3f;

        static readonly float[] plasmaSpeed = { 1f, 0.86f, 0.78f };
        static readonly float[] plasmaGirth = { 0.06f, 0.15f, 0.28f };
        static readonly int[] plasmaPierce = { 0, 1, 4 };
        static readonly float[] plasmaKick = { 0.5f, 1.3f, 3.4f };
        static readonly Color[] plasmaColors = { new Color(1f, 0.85f, 0.35f, 1f), new Color(0.45f, 1f, 0.55f, 1f), new Color(0.5f, 0.92f, 1f, 1f) };

        readonly NetworkVariable<byte> shownCharge = new NetworkVariable<byte>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        float heat;
        float ventUntil = -1f;
        float chargeStart = -1f;
        float serverHeat;
        double serverHeatTime;
        ChargeGlow viewCharge;
        ChargeGlow worldCharge;

        public float heat01 => Mathf.Clamp01(heat);
        public bool isVenting => Time.time < ventUntil;
        public float vent01 => isVenting && heldWeapon != null ? Mathf.Clamp01((ventUntil - Time.time) / Mathf.Max(0.1f, heldWeapon.ventTime)) : 0f;
        public bool isCharging => chargeStart >= 0f;
        public bool showsCharge => shownCharge.Value > 0;
        public int chargeLevel => LevelOf(heldWeapon, chargeStart >= 0f ? Time.time - chargeStart : 0f);

        public float charge01
        {
            get
            {
                if (chargeStart < 0f || heldWeapon == null) return 0f;
                return Mathf.Clamp01((Time.time - chargeStart - chargeStartDelay) / Mathf.Max(0.05f, heldWeapon.chargeTimes.y - chargeStartDelay));
            }
        }

        static int LevelOf(WeaponDefinition weapon, float held)
        {
            if (weapon == null || !weapon.isEnergy || held < weapon.chargeTimes.x) return 0;
            return held < weapon.chargeTimes.y ? 1 : 2;
        }

        static float HeatOf(WeaponDefinition weapon, int level) => level == 0 ? weapon.heatPerShot.x : level == 1 ? weapon.heatPerShot.y : weapon.heatPerShot.z;

        void CancelCharge()
        {
            chargeStart = -1f;
            PublishCharge(0);
        }

        void PublishCharge(byte value)
        {
            if (IsSpawned && IsOwner && shownCharge.Value != value) shownCharge.Value = value;
        }

        void UpdateBuster(WeaponDefinition weapon, float time, bool blocked, bool drawn)
        {
            if (time - lastShotTime > heatRest) heat = Mathf.MoveTowards(heat, 0f, weapon.heatCooling * Time.deltaTime);
            if (!blocked && WaterRules.BlocksShot(player))
            {
                if (GameInput.firePressed)
                {
                    Sfx.Play(SfxId.DryFire, 0.8f, 0.8f);
                    kicked?.Invoke(0.12f);
                    WaterRules.NotifyBlocked();
                }
                blocked = true;
            }
            bool held = !blocked && GameInput.fireHeld;
            if (blocked || !drawn || isVenting)
            {
                if (blocked) fireLocked = true;
                CancelCharge();
                pressBufferUntil = -1f;
                if (!blocked && fireLocked && !held) fireLocked = false;
                return;
            }
            if (fireLocked)
            {
                if (!held) fireLocked = false;
                return;
            }
            if (GameInput.firePressed) pressBufferUntil = time + pressBufferTime;
            if (chargeStart < 0f && time <= pressBufferUntil && time >= nextFireTime)
            {
                pressBufferUntil = -1f;
                FirePlasma(weapon, 0, time);
                if (isVenting) return;
                chargeStart = time;
            }
            if (chargeStart < 0f) return;
            int level = LevelOf(weapon, time - chargeStart);
            if (held)
            {
                PublishCharge((byte)(time - chargeStart > chargeStartDelay ? level + 1 : 0));
                return;
            }
            CancelCharge();
            if (level > 0) FirePlasma(weapon, level, time);
        }

        void FirePlasma(WeaponDefinition weapon, int level, float time)
        {
            lastShotTime = time;
            nextFireTime = time + ShotInterval(weapon, stats);
            DamageSystem.SyncPhysics();
            ComputeShotRay(weapon, out Vector3 origin, out Vector3 direction, out Vector3 renderOrigin);
            float spread = level > 0 ? 0f : ComputeSpread(weapon);
            ShotPattern pattern = BuildPattern(weapon, stats, Random.Range(int.MinValue, int.MaxValue), spread, pelletFan, OwnerDouble());
            ProjectileSpec spec = PlasmaSpec(weapon, heldIndex, stats, origin, direction, OwnerClientId, level);
            if (Game.projectiles != null) Game.projectiles.SpawnVisualPattern(spec, pattern, renderOrigin);
            double serverTime = NetworkManager != null ? NetworkManager.ServerTime.Time : 0.0;
            PlasmaRpc(new FireData { origin = origin, direction = direction, seed = pattern.seed, pellets = pattern.pellets, time = serverTime, spread = spread, fan = pelletFan }, (byte)level);
            Vector2 kick = new Vector2(Random.Range(-0.25f, 0.25f), 1f) * plasmaKick[level];
            recoil.Kick(motor, kick.y, kick.x, weapon.recoilRecovery, weapon.recoilRecoverySpeed, time + recoilHold);
            if (cameraRig != null) cameraRig.AddShake(0.04f + 0.13f * level);
            fovKick = Mathf.Min(maxRecoilFov, fovKick + 0.012f + 0.024f * level);
            kicked?.Invoke(0.55f + 0.75f * level);
            PlasmaFx(level, renderOrigin, direction, true);
            ApplyRecoilRocket(weapon, direction);
            actionPlayed?.Invoke(AvatarAction.Fire);
            heat += HeatOf(weapon, level);
            if (heat < 1f) return;
            heat = 0f;
            chargeStart = -1f;
            ventUntil = time + weapon.ventTime;
            VentFx();
            VentRpc();
        }

        public static ProjectileSpec PlasmaSpec(
            WeaponDefinition weapon,
            ushort item,
            PlayerStats stats,
            Vector3 origin,
            Vector3 direction,
            ulong owner,
            int level
        )
        {
            ProjectileSpec spec = BuildSpec(weapon, item, stats, origin, direction, owner);
            float power = level == 0 ? 1f : level == 1 ? weapon.chargeDamage.x : weapon.chargeDamage.y;
            spec.damage *= power;
            spec.explosionDamage *= power;
            spec.velocity *= plasmaSpeed[level];
            spec.gravity = 0f;
            spec.girth = plasmaGirth[level];
            spec.pierce = (byte)Mathf.Min(12, spec.pierce + plasmaPierce[level]);
            spec.plasma = (byte)(level + 1);
            spec.tracerColor = plasmaColors[level];
            return spec;
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void PlasmaRpc(FireData data, byte level, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || player == null || !player.isAlive || inventory == null || level > 2 || WaterRules.BlocksShot(player)) return;
            ItemStack held = inventory.heldStack;
            ItemDefinition item = !held.isEmpty && Game.items != null ? Game.items.Get(held.item) : null;
            WeaponDefinition weapon = item != null ? item.weapon : null;
            if (weapon == null || !weapon.isEnergy || !IsFinite(data.origin) || !IsFinite(data.direction) || data.direction.sqrMagnitude < 0.0001f) return;
            double now = NetworkManager.ServerTime.Time;
            double shotTime = ShotTime(data.time, now);
            double since = shotTime - serverLastShot;
            float wait = level == 0 ? ShotInterval(weapon, stats) : level == 1 ? weapon.chargeTimes.x : weapon.chargeTimes.y;
            if (since < wait * rateTolerance) return;
            serverHeat = Mathf.Max(0f, serverHeat - (float)System.Math.Max(0.0, shotTime - serverHeatTime - heatRest) * weapon.heatCooling);
            serverHeatTime = shotTime;
            if (serverHeat >= 1f)
            {
                if (since < weapon.ventTime * rateTolerance) return;
                serverHeat = 0f;
            }
            serverHeat += HeatOf(weapon, level);
            serverLastShot = shotTime;
            float spread = Mathf.Clamp(float.IsNaN(data.spread) ? 0f : data.spread, 0f, MaxSpread(weapon));
            bool doubled = ServerDouble(data.pellets > SetSize(weapon, stats) * SplitCount(weapon, stats));
            ShotPattern pattern = BuildPattern(weapon, stats, data.seed, spread, pelletFan, doubled);
            ProjectileSpec spec = PlasmaSpec(weapon, held.item, stats, ServerOrigin(data.origin), data.direction.normalized, OwnerClientId, level);
            spec.jelly = ProjectileSystem.JellySpark(player, weapon.ignoresMods ? null : stats);
            ServerLaunch(spec, pattern, shotTime, now);
        }

        [Rpc(SendTo.NotMe, InvokePermission = RpcInvokePermission.Owner)]
        void VentRpc()
        {
            if (heldWeapon != null && heldWeapon.isEnergy) VentFx();
        }

        bool ownFirstPerson => IsOwner && viewModel != null && viewModel.muzzle != null && (cameraRig == null || !cameraRig.isThirdPerson);

        void VentFx()
        {
            Vector3 position = transform.position + Vector3.up * 1.3f;
            if (IsOwner) Sfx.Play(SfxId.PlasmaVent, 0.8f);
            else Sfx.PlayAt(SfxId.PlasmaVent, position, 0.8f);
            SpecialShotLibrary fx = SpecialShotLibrary.instance;
            if (fx == null || !CombatLibrary.canRender) return;
            bool first = ownFirstPerson;
            Transform parent = first ? viewModel.muzzle : BusterMount();
            GameObject vent = first ? fx.ventView : fx.ventWorld;
            if (parent != null && vent != null) Vfx.Spawn(vent, MuzzleOf(first), parent.rotation, 1f, parent);
        }

        void PlasmaFx(int level, Vector3 muzzle, Vector3 direction, bool own)
        {
            SfxId sound = level < 2 ? SfxId.PlasmaShot : SfxId.PlasmaBlast;
            float volume = level == 0 ? 0.75f : 1f;
            float pitch = level == 1 ? 0.72f : 1f;
            if (own) Sfx.Play(sound, volume, pitch);
            else Sfx.PlayAt(sound, muzzle, volume, pitch);
            if (level == 1 && own) Sfx.Play(SfxId.PlasmaBlast, 0.4f, 1.35f);
            SpecialShotLibrary fx = SpecialShotLibrary.instance;
            if (fx == null || !CombatLibrary.canRender) return;
            bool first = own && ownFirstPerson;
            GameObject[] flashes = first ? fx.plasmaFlashView : fx.plasmaFlashWorld;
            if (flashes == null || level >= flashes.Length) return;
            Transform parent = first ? viewModel.muzzle : BusterMount();
            Quaternion rotation = first ? parent.rotation : Quaternion.LookRotation(direction);
            Vfx.Spawn(flashes[level], MuzzleOf(first), rotation, 1f, parent);
        }

        Transform BusterMount() => player != null && player.model != null ? player.model.heldItemTransform : null;

        Vector3 MuzzleOf(bool first)
        {
            if (first) return viewModel.muzzle.position;
            return TryGetWorldMuzzle(out Vector3 position) ? position : transform.position + Vector3.up * 1.3f;
        }

        void UpdateBusterFx()
        {
            bool energy = heldWeapon != null && heldWeapon.isEnergy && CombatLibrary.canRender;
            if (!energy && viewCharge == null && worldCharge == null) return;
            bool first = ownFirstPerson;
            byte shown = IsOwner ? (byte)(isCharging && charge01 > 0f ? chargeLevel + 1 : 0) : shownCharge.Value;
            bool charging = energy && shown > 0 && player != null && player.isAlive;
            int level = Mathf.Max(0, shown - 1);
            float amount = IsOwner ? 0.15f + 0.85f * charge01 : shown * 0.34f;
            SpecialShotLibrary fx = SpecialShotLibrary.instance;
            if (fx == null) return;
            if (energy && IsOwner && viewCharge == null && viewModel != null && viewModel.muzzle != null && fx.chargeView != null)
            {
                viewCharge = Instantiate(fx.chargeView, viewModel.muzzle, false);
                viewCharge.transform.localPosition = Vector3.forward * 0.07f;
            }
            Transform mount = BusterMount();
            if (energy && worldCharge == null && mount != null && fx.chargeWorld != null) worldCharge = Instantiate(fx.chargeWorld, mount, false);
            if (viewCharge != null) viewCharge.Set(amount, level, charging && first);
            if (worldCharge == null) return;
            if (heldWeapon != null) worldCharge.transform.localPosition = heldWeapon.muzzleLocal + Vector3.forward * 0.05f;
            worldCharge.Set(amount, level, charging && !first);
        }
    }
}
