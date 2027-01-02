using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(60)]
    public class PlayerAvatar : MonoBehaviour
    {
        public Transform nameAnchor;

        public float nameHeight = 2.2f;
        public float crouchNameHeight = 1.7f;
        public float deadNameHeight = 0.9f;
        public float proneNameHeight = 1.05f;
        public float footstepRange = 45f;
        public GameObject slideDust;
        public GameObject slideWind;
        public GameObject parachute;
        public float dustInterval = 0.07f;
        public float walkStride = 2.1f;
        public float sprintStride = 2.8f;
        public float crouchStride = 1.4f;

        public CharacterModel model { get; private set; }

        PlayerAgent agent;
        WeaponController subscribedWeapon;
        CharacterProfile appliedProfile;
        EquipmentVisuals appliedVisuals;
        ItemDefinition appliedHeld;
        uint appliedExtra;
        bool profileApplied;
        bool visualsApplied;
        bool deadApplied;
        bool flashlightApplied;
        bool flashlightKnown;
        float lastHealth = -1f;
        float stepDistance;
        bool wasGrounded = true;
        float airTime;
        Vector3 lastPosition;
        bool positionKnown;
        bool wasSliding;
        float dustTimer;
        ParticleSystem wind;
        ParachuteCanopy canopy;

        void Awake()
        {
            agent = GetComponent<PlayerAgent>();
            model = GetComponentInChildren<CharacterModel>(true);
            if (nameAnchor == null)
            {
                var anchor = new GameObject("NameAnchor");
                anchor.layer = gameObject.layer;
                anchor.transform.SetParent(transform, false);
                anchor.transform.localPosition = Vector3.up * nameHeight;
                nameAnchor = anchor.transform;
            }
        }

        void OnEnable()
        {
            Subscribe();
        }

        void Start()
        {
            Subscribe();
        }

        void OnDisable()
        {
            Unsubscribe();
        }

        void LateUpdate()
        {
            if (agent == null || !agent.IsSpawned) return;
            Subscribe();
            float dt = Time.deltaTime;
            bool alive = agent.isAlive;
            ApplyAppearance();
            FlyCanopy(dt, alive);
            if (model != null)
            {
                if (deadApplied != !alive)
                {
                    deadApplied = !alive;
                    model.SetDead(!alive);
                }
                AnimateModel(dt, alive);
            }
            DetectHurt(alive);
            UpdateFlashlight(alive);
            UpdateNameAnchor(alive, dt);
            UpdateSlide(dt, alive);
            if (agent.weapon != null) agent.weapon.LateArts();
            if (agent.weapon != null) agent.weapon.LateMagic();
            if (agent.IsOwner) return;
            RemoteSounds(dt, alive);
            AnchorToDeck(dt);
        }

        void AnchorToDeck(float dt)
        {
            if (model == null) return;
            Vector3 shift = DeckRiders.Shift(agent, dt);
            bool moved = shift.sqrMagnitude > 0.0001f;
            if (!moved && !anchored) return;
            anchored = moved;
            model.transform.position = transform.position + shift;
        }

        bool anchored;

        void Subscribe()
        {
            if (agent == null || agent.weapon == null || subscribedWeapon == agent.weapon) return;
            Unsubscribe();
            subscribedWeapon = agent.weapon;
            subscribedWeapon.actionPlayed += OnActionPlayed;
            subscribedWeapon.reloadShown += OnReloadShown;
            subscribedWeapon.reloadStopped += OnReloadStopped;
        }

        void Unsubscribe()
        {
            if (subscribedWeapon == null) return;
            subscribedWeapon.actionPlayed -= OnActionPlayed;
            subscribedWeapon.reloadShown -= OnReloadShown;
            subscribedWeapon.reloadStopped -= OnReloadStopped;
            subscribedWeapon = null;
        }

        void OnActionPlayed(AvatarAction action)
        {
            if (model == null) return;
            model.PlayAction(action);
        }

        void OnReloadShown(ReloadOrder order)
        {
            if (model != null) model.PlayReload(Item(order.item), order);
        }

        void OnReloadStopped()
        {
            if (model != null) model.StopReload();
        }

        void ApplyAppearance()
        {
            if (model == null) return;
            CharacterProfile profile = agent.profile.Value;
            if (!profileApplied || !profile.Equals(appliedProfile))
            {
                profileApplied = true;
                appliedProfile = profile;
                model.ApplyProfile(profile);
            }
            PlayerInventory inventory = agent.inventory;
            if (inventory != null)
            {
                EquipmentVisuals visuals = inventory.visuals.Value;
                if (!visualsApplied || !visuals.Equals(appliedVisuals))
                {
                    visualsApplied = true;
                    appliedVisuals = visuals;
                    model.SetClothing(EquipSlot.Hat, Item(visuals.hat));
                    model.SetClothing(EquipSlot.Glasses, Item(visuals.glasses));
                    model.SetClothing(EquipSlot.Mask, Item(visuals.mask));
                    if (visuals.mask != 0) model.SetMaskWear(visuals.maskWear);
                    model.SetClothing(EquipSlot.Shirt, Item(visuals.shirt));
                    model.SetClothing(EquipSlot.Vest, Item(visuals.vest));
                    model.SetClothing(EquipSlot.Backpack, Item(visuals.backpack));
                    model.SetClothing(EquipSlot.Pants, Item(visuals.pants));
                }
            }
            ItemDefinition held = HeldItem(inventory);
            uint extra = held == null ? 0 : agent.IsOwner && agent.weapon != null ? agent.weapon.heldExtra : inventory != null ? inventory.visuals.Value.heldExtra : 0;
            if (held != appliedHeld || extra != appliedExtra)
            {
                appliedHeld = held;
                appliedExtra = extra;
                model.SetHeldItem(held, extra);
            }
            if (Meals.Shares(held) && inventory != null) model.ShowPortion(held, agent.IsOwner ? inventory.heldStack.data : inventory.visuals.Value.heldLevel);
            model.ShowFuel(held, inventory == null || held == null ? 0 : agent.IsOwner ? FuelCan.Level(inventory.heldStack) : inventory.visuals.Value.heldLevel, inventory != null && inventory.isPouring);
        }

        ItemDefinition HeldItem(PlayerInventory inventory)
        {
            if (!agent.isAlive || agent.seat != null && agent.seat.isDriver) return null;
            if (agent.IsOwner && agent.weapon != null) return agent.weapon.heldItem;
            return inventory != null ? Item(inventory.visuals.Value.held) : null;
        }

        static ItemDefinition Item(ushort index) => index != 0 && Game.items != null ? Game.items.Get(index) : null;

        void AnimateModel(float dt, bool alive)
        {
            PlayerMotor motor = agent.motor;
            if (motor == null) return;
            bool owner = agent.IsOwner;
            bool aiming = owner ? agent.weapon != null && agent.weapon.isAiming : motor.isAiming;
            model.SetMirrored(agent.isLeftHanded);
            model.swimming = alive && motor.isSwimming;
            model.diving = alive && motor.isDiving;
            model.strokePhase = motor.strokePhase;
            model.swimEffort = motor.swimEffort;
            model.prone = alive && motor.isProne;
            model.sliding = alive && motor.isSliding;
            model.limping = alive && motor.isLimping;
            model.lean = alive ? motor.lean : 0f;
            model.boltProgress = alive && agent.weapon != null ? agent.weapon.boltProgress01 : 0f;
            model.cannonCharging = alive && agent.weapon != null && agent.weapon.showsCharge;
            model.heavyPower = alive && agent.weapon != null ? agent.weapon.heavy01 : 0f;
            model.magicPower = alive && agent.weapon != null ? agent.weapon.magic01 : 0f;
            model.bowEmpty = agent.weapon != null && agent.weapon.bowEmpty;
            model.rocketsLeft = agent.weapon != null ? agent.weapon.rocketsSeen : int.MaxValue;
            model.meleeAct = alive && agent.weapon != null ? agent.weapon.act : null;
            model.meleeSwing = alive && agent.weapon != null ? agent.weapon.swing : null;
            model.seat = alive ? agent.seat : null;
            model.groundNormal = motor.groundNormal;
            model.groundGap = motor.groundGap;
            model.toss = motor.toss;
            model.canopy = canopy;
            model.Animate(motor.velocity, motor.isGrounded, motor.isCrouching, motor.isSprinting, aiming, motor.pitch, dt);
        }

        void FlyCanopy(float dt, bool alive)
        {
            PlayerMotor motor = agent.motor;
            if (motor == null || parachute == null) return;
            if (alive && motor.isGliding && (canopy == null || !canopy.isAlive))
            {
                if (canopy == null) canopy = Instantiate(parachute, transform).GetComponent<ParachuteCanopy>();
                canopy.Begin(motor);
                motor.canopy = canopy;
            }
            if (canopy != null && canopy.isShown) canopy.Follow(dt);
        }

        void DetectHurt(bool alive)
        {
            float health = agent.vitals != null ? agent.vitals.effectiveHealth : 0f;
            if (lastHealth >= 0f && alive && health < lastHealth - 1.5f)
            {
                if (model != null) model.PlayAction(AvatarAction.Hurt);
                if (!agent.IsOwner && Audible()) Sfx.PlayAt(SfxId.PlayerHurt, transform.position + Vector3.up * 1.2f, 0.7f, Random.Range(0.94f, 1.08f) * agent.profile.Value.voicePitch);
            }
            if (lastHealth > 0f && !alive && !agent.IsOwner && Audible()) Sfx.PlayAt(SfxId.PlayerDeath, transform.position + Vector3.up, 0.9f, Random.Range(0.95f, 1.05f) * agent.profile.Value.voicePitch);
            lastHealth = alive ? health : 0f;
        }

        void UpdateFlashlight(bool alive)
        {
            bool on = alive && agent.flashlight.Value;
            PlayerCameraRig rig = agent.cameraRig;
            bool localView = agent.IsOwner && rig != null && rig.isActive && !rig.isThirdPerson;
            if (flashlightKnown && flashlightApplied == on && !agent.IsOwner) return;
            flashlightKnown = true;
            flashlightApplied = on;
            if (model != null) model.SetFlashlight(on && !localView);
            if (agent.IsOwner && rig != null) rig.SetFlashlight(on && localView);
        }

        void UpdateNameAnchor(bool alive, float dt)
        {
            if (nameAnchor == null) return;
            float target = !alive ? deadNameHeight : agent.motor == null ? nameHeight : agent.motor.isProne ? proneNameHeight : agent.motor.isCrouching || agent.motor.isSliding ? crouchNameHeight : nameHeight;
            Vector3 local = nameAnchor.localPosition;
            local.y = Mathf.Lerp(local.y, target, 1f - Mathf.Exp(-10f * dt));
            nameAnchor.localPosition = local;
        }

        void UpdateSlide(float dt, bool alive)
        {
            PlayerMotor motor = agent.motor;
            bool sliding = alive && motor != null && motor.isSliding && motor.isGrounded;
            if (sliding && !wasSliding && !agent.IsOwner && Audible()) Sfx.PlayAt(SfxId.Slide, transform.position, 0.7f, Random.Range(0.95f, 1.05f));
            wasSliding = sliding;
            if (agent.IsOwner) BlowWind(sliding && motor.slideRush > 0.35f);
            dustTimer -= dt;
            if (!sliding || dustTimer > 0f || slideDust == null || !CombatLibrary.canRender || motor.isInWater) return;
            dustTimer = dustInterval;
            Vector3 velocity = motor.velocity;
            velocity.y = 0f;
            if (velocity.sqrMagnitude < 4f) return;
            GameObject dust = Vfx.Spawn(slideDust, transform.position + velocity.normalized * 0.95f + Vector3.up * 0.05f, Quaternion.LookRotation(-velocity), Mathf.Clamp(velocity.magnitude / 9f, 0.6f, 1.4f));
            TintDust(dust);
        }

        void TintDust(GameObject dust)
        {
            if (dust == null || !GroundColor(out Color ground)) return;
            for (int i = -1; i < dust.transform.childCount; i++)
            {
                Transform part = i < 0 ? dust.transform : dust.transform.GetChild(i);
                if (!part.TryGetComponent(out ParticleSystem system)) continue;
                Tint(system, ground, i < 0 ? 0.55f : 0.2f, i < 0 ? 0.16f : 0.42f);
                system.Clear(false);
                system.Play(false);
            }
        }

        bool GroundColor(out Color ground)
        {
            ground = Color.white;
            TerrainGenerator terrain = Game.terrain;
            Vector3 position = transform.position;
            return terrain != null && Mathf.Abs(terrain.GetHeight(position.x, position.z) - position.y) <= 0.6f && terrain.TryGroundColorAt(position.x, position.z, out ground);
        }

        static void Tint(ParticleSystem system, Color ground, float light, float dark)
        {
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient(Color.Lerp(ground, Color.white, light), Color.Lerp(ground, Color.black, dark));
        }

        void BlowWind(bool blowing)
        {
            if (wind == null)
            {
                PlayerCameraRig rig = agent.cameraRig;
                if (!blowing || slideWind == null || rig == null || rig.worldCamera == null || !CombatLibrary.canRender) return;
                wind = Instantiate(slideWind, rig.worldCamera.transform).GetComponent<ParticleSystem>();
            }
            if (blowing && !wind.isEmitting)
            {
                if (wind.transform.childCount > 0 && wind.transform.GetChild(0).TryGetComponent(out ParticleSystem grains))
                {
                    grains.gameObject.SetActive(!agent.cameraRig.isThirdPerson);
                    if (GroundColor(out Color ground)) Tint(grains, ground, 0.35f, 0.4f);
                }
                wind.Play();
            }
            else if (!blowing && wind.isEmitting) wind.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        void RemoteSounds(float dt, bool alive)
        {
            Vector3 position = transform.position;
            if (!positionKnown)
            {
                positionKnown = true;
                lastPosition = position;
            }
            Vector3 delta = position - lastPosition;
            lastPosition = position;
            PlayerMotor motor = agent.motor;
            if (!alive || motor == null || delta.sqrMagnitude > 25f || motor.isSeated)
            {
                stepDistance = 0f;
                return;
            }
            bool grounded = motor.isGrounded;
            bool swimming = motor.isSwimming;
            if (!grounded && !swimming) airTime += dt;
            if (grounded && !wasGrounded && airTime > 0.35f && Audible()) Sfx.PlayAt(SfxId.Land, position, Mathf.Clamp(airTime * 0.8f, 0.25f, 0.8f), Random.Range(0.92f, 1.06f));
            if (!grounded && wasGrounded && motor.velocity.y > 2f && Audible()) Sfx.PlayAt(SfxId.Jump, position + Vector3.up, 0.35f, Random.Range(0.95f, 1.05f));
            if (grounded || swimming) airTime = 0f;
            wasGrounded = grounded;
            if (!grounded || swimming || motor.isSliding || motor.isProne) return;
            stepDistance += new Vector2(delta.x, delta.z).magnitude;
            bool crouching = motor.isCrouching;
            bool sprinting = motor.isSprinting;
            float stride = crouching ? crouchStride : sprinting ? sprintStride : walkStride;
            if (stepDistance < stride) return;
            stepDistance -= stride;
            if (!Audible()) return;
            float volume = crouching ? .4f : sprinting ? .8f : .62f;
            Sfx.PlayAt(Sfx.Footing(position), position, volume, sprinting ? 1.04f : 1f, crouching ? 6f : sprinting ? 24f : 16f);
        }

        bool Audible()
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null) return true;
            return (local.transform.position - transform.position).sqrMagnitude < footstepRange * footstepRange;
        }
    }
}
