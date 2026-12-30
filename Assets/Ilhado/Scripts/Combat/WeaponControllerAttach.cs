using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        public const float launcherReload = 2.4f;
        public const float launcherSpeed = 46f;
        const float launcherZero = 120f;
        const float laserSight = 60f;
        const float braceReach = 0.95f;

        AttachmentGear viewSight;
        AttachmentGear viewUnder;
        AttachmentGear viewSide;
        AttachmentGear worldUnder;
        AttachmentGear worldSide;
        AttachmentGear viewMuzzle;
        AttachmentGear worldMuzzle;
        LaserDot laser;
        int attachVersion = -1;
        float brace;
        float nextBraceCheck;
        bool braceFound;
        float launchedAt = -100f;
        float nextLaunchNotice;
        double serverNextLaunch;
        bool launcherCued = true;

        public uint heldExtra => heldExtraValue;
        public float brace01 => brace;
        public bool isBraced => brace > 0.5f;
        public bool hasLauncher => isGunHeld && heldWeapon.hasLauncher;
        public float launcherReady01 => Mathf.Clamp01((Time.time - launchedAt) / launcherReload);
        public int grenadesLeft { get; private set; }
        public bool loadsGrenade => hasLauncher && grenadesLeft > 0 && launcherReady01 < 1f;

        uint CurrentHeldExtra()
        {
            if (inventory == null) return 0;
            if (IsOwner || IsServer) return inventory.heldStack.extra;
            return inventory.visuals.Value.heldExtra;
        }

        void UpdateAttachments(float dt)
        {
            WeaponDefinition weapon = heldWeapon;
            bool fitted = weapon != null && weapon.fitted != 0 && player != null && player.isAlive;
            if (attachVersion != heldVersionValue || !fitted && attachVersion >= 0)
            {
                DropAttachments();
                attachVersion = fitted ? heldVersionValue : -1;
                if (fitted && CombatLibrary.canRender) FitAttachments(weapon);
            }
            UpdateBrace(weapon, fitted, dt);
            if (IsOwner) UpdateLauncher(weapon, fitted);
            if (!CombatLibrary.canRender) return;
            if (!fitted)
            {
                if (laser != null) laser.Hide();
                return;
            }
            if (viewModel == null && IsOwner) attachVersion = -1;
            bool first = ownFirstPerson;
            bool shownView = first && viewModel.weaponRenderer != null && viewModel.weaponRenderer.enabled;
            Renderer held = player.model != null ? player.model.heldRenderer : null;
            bool shownWorld = !first && held != null && held.enabled;
            bool open = isBraced && !isReloading;
            Drive(viewSight, open, dt);
            Drive(viewUnder, open, dt);
            Drive(viewSide, open, dt);
            Drive(worldUnder, open, dt);
            Drive(worldSide, open, dt);
            Reveal(worldUnder, shownWorld);
            Reveal(worldSide, shownWorld);
            Reveal(worldMuzzle, shownWorld);
            UpdateCrystal();
            if (shownWorld && worldUnder != null) worldUnder.Plant(dt);
            UpdateLaser(weapon, first, shownView, shownWorld);
        }

        public void ShowViewGear(bool shown)
        {
            shown &= ownFirstPerson;
            Reveal(viewSight, shown);
            Reveal(viewUnder, shown);
            Reveal(viewSide, shown);
            Reveal(viewMuzzle, shown);
        }

        static void Reveal(AttachmentGear gear, bool shown)
        {
            if (gear != null) gear.Show(shown);
        }

        void Drive(AttachmentGear gear, bool open, float dt)
        {
            if (gear == null) return;
            gear.Unfold(open, dt);
            gear.Cycle(LauncherSlide());
        }

        float LauncherSlide()
        {
            float t = (Time.time - launchedAt) / launcherReload;
            if (t < 0.17f || t > 0.92f || IsOwner && grenadesLeft <= 0) return 0f;
            return Ease((t - 0.17f) / 0.11f) * (1f - Ease((t - 0.8f) / 0.12f));
        }

        void FitAttachments(WeaponDefinition weapon)
        {
            AttachmentLibrary library = AttachmentLibrary.instance;
            if (library == null || !WeaponMounts.TryGet(heldItem, out WeaponMount mount)) return;
            Transform world = player.model != null ? player.model.heldItemTransform : null;
            Transform view = IsOwner && viewModel != null ? viewModel.weaponPivot : null;
            for (int i = 0; i < Attachments.slotCount; i++)
            {
                var slot = (AttachSlot)i;
                AttachmentInfo info = Attachments.Find(slot, Attachments.Code(weapon.fitted, slot));
                if (info == null || !WeaponFit.TryModel(library, info, mount, out AttachmentModel model)) continue;
                Matrix4x4 place = WeaponFit.Place(mount, info, weapon);
                AttachmentGear near = Fit(model.view, view, place);
                AttachmentGear far = Fit(model.world, world, place);
                if (slot == AttachSlot.Sight) viewSight = near;
                else if (slot == AttachSlot.Under)
                {
                    viewUnder = near;
                    worldUnder = far;
                }
                else if (slot == AttachSlot.Side)
                {
                    viewSide = near;
                    worldSide = far;
                }
                else if (slot == AttachSlot.Muzzle)
                {
                    viewMuzzle = near;
                    worldMuzzle = far;
                }
            }
        }

        static AttachmentGear Fit(AttachmentGear prefab, Transform parent, Matrix4x4 place)
        {
            if (prefab == null || parent == null) return null;
            AttachmentGear gear = Instantiate(prefab, parent, false);
            gear.transform.SetLocalPositionAndRotation(place.GetColumn(3), place.rotation);
            gear.transform.localScale = place.lossyScale;
            if (parent.gameObject.layer == Layers.player) Layers.Spread(gear.transform, Layers.player);
            gear.Show(false);
            if (parent.TryGetComponent(out Renderer held)) gear.Shade(held.shadowCastingMode);
            return gear;
        }

        void DropAttachments()
        {
            Drop(ref viewSight);
            Drop(ref viewUnder);
            Drop(ref viewSide);
            Drop(ref worldUnder);
            Drop(ref worldSide);
            Drop(ref viewMuzzle);
            Drop(ref worldMuzzle);
            if (laser != null) laser.Hide();
        }

        void ClearAttachments()
        {
            DropAttachments();
            attachVersion = -1;
            brace = 0f;
            if (laser != null) Destroy(laser.gameObject);
            laser = null;
        }

        static void Drop(ref AttachmentGear gear)
        {
            if (gear != null) Destroy(gear.gameObject);
            gear = null;
        }

        bool restsProne => heldWeapon != null && heldWeapon.hasBipod && motor != null && motor.isProne && !motor.isSwimming && (player.seat == null || !player.seat.isSeated);

        void UpdateBrace(WeaponDefinition weapon, bool fitted, float dt)
        {
            bool wanted = false;
            bool lying = fitted && restsProne;
            if (!lying && fitted && weapon.hasBipod && motor != null)
            {
                if (Time.time >= nextBraceCheck)
                {
                    nextBraceCheck = Time.time + 0.12f;
                    braceFound = FindBrace();
                }
                wanted = braceFound && !isReloading;
            }
            float before = brace;
            brace = lying ? 1f : Mathf.MoveTowards(brace, wanted ? 1f : 0f, dt / 0.2f);
            if (!IsOwner || before > 0.5f == brace > 0.5f) return;
            Sfx.Play(brace > 0.5f ? SfxId.AttachOn : SfxId.AttachOff, 0.35f, 1.3f);
        }

        bool FindBrace()
        {
            Vector3 velocity = motor.velocity;
            if (!motor.isGrounded || motor.isSprinting || new Vector2(velocity.x, velocity.z).sqrMagnitude > 0.5f) return false;
            if (player.seat != null && player.seat.isSeated) return false;
            Vector3 eye = player.eyePosition;
            Vector3 forward = Quaternion.Euler(0f, transform.eulerAngles.y, 0f) * Vector3.forward;
            const int mask = Layers.worldMask | Layers.structureMask | Layers.defaultMask;
            if (Physics.Raycast(eye + Vector3.up * 0.05f, forward, braceReach, mask, QueryTriggerInteraction.Ignore)) return false;
            Vector3 above = eye + forward * (braceReach * 0.75f);
            return Physics.Raycast(above, Vector3.down, out RaycastHit ledge, 0.55f, mask, QueryTriggerInteraction.Ignore) && ledge.normal.y > 0.7f && ledge.distance > 0.04f;
        }

        void UpdateLaser(WeaponDefinition weapon, bool first, bool shownView, bool shownWorld)
        {
            bool on = weapon.hasLaser && (shownView || shownWorld) && !isScoped;
            Camera view = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : null;
            if (on && !IsOwner && view != null && (view.transform.position - transform.position).sqrMagnitude > laserSight * laserSight) on = false;
            if (!on || view == null)
            {
                if (laser != null) laser.Hide();
                return;
            }
            if (laser == null)
            {
                AttachmentLibrary library = AttachmentLibrary.instance;
                if (library == null || library.laserDot == null) return;
                laser = Instantiate(library.laserDot);
            }
            Vector3 eye = view.transform.position;
            if (first)
            {
                Transform source = viewSide != null && viewSide.emitter != null ? viewSide.emitter : viewModel.muzzle;
                laser.Aim(eye, viewModel.weaponPivot.forward, ProjectFromView(source.position, view), transform, view);
                return;
            }
            Vector3 emitter = worldSide != null && worldSide.emitter != null ? worldSide.emitter.position : player.eyePosition;
            Ray aim = player.AimRay();
            bool steady = isAiming || motor == null || !motor.isSprinting && !isReloading;
            Transform gun = player.model != null ? player.model.heldItemTransform : null;
            laser.Aim(steady || gun == null ? aim.origin : emitter, steady || gun == null ? aim.direction : gun.forward, emitter, transform, view);
        }

        Vector3 ProjectFromView(Vector3 position, Camera view)
        {
            Transform aim = view.transform;
            Vector3 local = aim.InverseTransformPoint(position);
            float modelFov = cameraRig != null && cameraRig.viewModelCamera != null ? cameraRig.viewModelCamera.fieldOfView : viewModelFov;
            float ratio = HalfTangent(view.fieldOfView) / HalfTangent(modelFov);
            return aim.TransformPoint(new Vector3(local.x * ratio, local.y * ratio, local.z));
        }

        void UpdateLauncher(WeaponDefinition weapon, bool fitted)
        {
            if (!fitted || !weapon.hasLauncher) return;
            if (!launcherCued && launcherReady01 > 0.3f)
            {
                launcherCued = true;
                if (grenadesLeft > 0) Sfx.Play(SfxId.LauncherLoad, 0.8f);
            }
            grenadesLeft = inventory != null && inventory.model != null ? CountGrenades(out _) : 0;
            if (UiFocus.gameplayBlocked || BuildToolActive() || SeatBlocks() || !GameInput.launcherPressed) return;
            TryLaunch(weapon, Time.time);
        }

        public void LaunchForTest() => TryLaunch(heldWeapon, Time.time);

        void TryLaunch(WeaponDefinition weapon, float time)
        {
            if (time < drawUntil || isReloading && !loadsSingly || motor != null && motor.isSprinting || launcherReady01 < 1f) return;
            if (WaterRules.BlocksShot(player))
            {
                WaterRules.NotifyBlocked();
                return;
            }
            if (grenadesLeft <= 0)
            {
                Sfx.Play(SfxId.DryFire, 0.8f, 0.8f);
                if (time < nextLaunchNotice) return;
                nextLaunchNotice = time + 2.5f;
                GameEvents.Notify("Sem granadas na mochila para o lançador", UiTheme.bad);
                return;
            }
            BreakReload(false);
            DamageSystem.SyncPhysics();
            ComputeShotRay(weapon, out Vector3 origin, out Vector3 direction, out _);
            Vector3 velocity = LobVelocity(origin, direction);
            launchedAt = time;
            launcherCued = false;
            LaunchRpc(origin, velocity);
            LaunchFx(velocity.normalized);
            Vector2 step = new Vector2(Random.Range(-0.8f, 0.8f), 5.2f) * StanceRecoil(motor);
            recoil.Kick(motor, step.y, step.x, 0.7f, 6f, time + 0.09f);
            if (cameraRig != null) cameraRig.AddShake(0.24f);
            kicked?.Invoke(1.9f);
            actionPlayed?.Invoke(AvatarAction.Fire);
        }

        Vector3 LobVelocity(Vector3 origin, Vector3 direction)
        {
            int count = Physics.RaycastNonAlloc(origin, direction, meleeHits, launcherZero, Layers.shootMask, QueryTriggerInteraction.Ignore);
            float best = launcherZero;
            for (int i = 0; i < count; i++)
            {
                Collider other = meleeHits[i].collider;
                if (other != null && meleeHits[i].distance < best && !other.transform.IsChildOf(transform) && !Vehicle.Carries(other, transform)) best = meleeHits[i].distance;
            }
            return ShotZero.Launch(direction * Mathf.Max(5f, best), launcherSpeed, Mathf.Abs(Physics.gravity.y));
        }

        int CountGrenades(out ushort first)
        {
            first = 0;
            int total = 0;
            ushort[] indexes = GrenadeAmmo.Indexes();
            for (int i = 0; i < indexes.Length; i++)
            {
                int amount = inventory.model.Count(indexes[i]);
                if (amount > 0 && first == 0) first = indexes[i];
                total += amount;
            }
            return total;
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void LaunchRpc(Vector3 origin, Vector3 velocity, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || player == null || !player.isAlive || inventory == null) return;
            WeaponDefinition weapon = WeaponFit.Of(inventory.heldStack);
            if (weapon == null || !weapon.hasLauncher || !IsFinite(origin) || !IsFinite(velocity) || velocity.sqrMagnitude < 1f) return;
            double now = NetworkManager.ServerTime.Time;
            if (now < serverNextLaunch || WaterRules.BlocksShot(player) || SeatBlocks()) return;
            if (CountGrenades(out ushort index) <= 0) return;
            ItemDefinition item = Game.items.Get(index);
            if (item == null || !inventory.ServerConsume(index, 1)) return;
            serverNextLaunch = now + launcherReload * rateTolerance;
            Vector3 direction = velocity.normalized;
            SpawnExplosive(item, item.weapon, index, ServerOrigin(origin), direction * launcherSpeed, true);
            if (Game.enemies != null) Game.enemies.ReportShot(player.eyePosition, AttackerKind.Player, OwnerClientId);
            LaunchFxRpc(direction);
        }

        [Rpc(SendTo.NotOwner, InvokePermission = RpcInvokePermission.Server)]
        void LaunchFxRpc(Vector3 direction)
        {
            launchedAt = Time.time;
            LaunchFx(direction);
            actionPlayed?.Invoke(AvatarAction.Fire);
        }

        void LaunchFx(Vector3 direction)
        {
            if (!CombatLibrary.canRender) return;
            bool first = ownFirstPerson;
            AttachmentGear gear = first ? viewUnder : worldUnder;
            if (IsOwner) Sfx.Play(SfxId.LauncherShot);
            else Sfx.PlayAt(SfxId.LauncherShot, transform.position + Vector3.up * 1.3f);
            ShotFxLibrary fx = ShotFxLibrary.instance;
            if (gear == null || gear.mouth == null || fx == null) return;
            GameObject flash = first ? fx.flashViewShotgun : fx.flashWorldShotgun;
            if (flash != null) Vfx.Spawn(flash, gear.mouth.position, first ? gear.mouth.rotation : Quaternion.LookRotation(direction), 0.8f, gear.mouth);
        }
    }
}
