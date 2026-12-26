using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourEcho : EnemyBehaviour
    {
        const byte dormant = 0;
        const byte latching = 1;
        const byte imitating = 2;
        const byte tearing = 3;
        const byte lunging = 4;
        const byte spent = 5;
        const byte fading = 6;
        const byte stalking = 7;
        const ulong nobody = ulong.MaxValue;
        const int wallMask = Layers.worldMask | Layers.structureMask;
        const float headLift = 0.13f;
        const int ghostCount = 6;
        const float ghostLife = 0.85f;

        sealed class Ghost
        {
            public Mesh mesh;
            public Matrix4x4 place;
            public float age = ghostLife;
        }

        static readonly int baseMapId = Shader.PropertyToID("_BaseMap");
        static readonly int tearId = Shader.PropertyToID("_Tear");
        static readonly int glitchId = Shader.PropertyToID("_Glitch");
        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int flashId = Shader.PropertyToID("_Flash");
        static readonly int smearId = Shader.PropertyToID("_Smear");
        static readonly int seedId = Shader.PropertyToID("_Seed");

        public CharacterModel model;
        public Material bodyMaterial;
        public Transform[] claws = new Transform[0];
        public Transform core;
        public Transform[] shards = new Transform[0];
        public Light halo;
        public CapsuleCollider trunk;
        public float wakeRange = 13f;
        public float copyRange = 42f;
        public float firstLag = 3f;
        public float longestLag = 5.4f;
        public float shortestLag = 1.15f;
        public float catchUp = 0.1f;
        public float hurtCatchUp = 0.4f;
        public float arriveGap = 3.6f;
        public float latchTime = 1f;
        public float patience = 7f;
        public float pounceRange = 2.7f;
        public float lungeReach = 7.2f;
        public float lungeWidth = 0.85f;
        public float tearTime = 0.8f;
        public float lungeSpeed = 18f;
        public float lungeTime = 0.42f;
        public float lungeDamage = 25f;
        public float spentTime = 1.9f;
        public float fadeTime = 0.75f;
        public float touchDamage = 9f;
        public float touchPause = 0.85f;
        public float touchRadius = 0.85f;
        public float shotShare = 0.35f;
        public float shotCap = 11f;
        public float range = 44f;
        public float guard = 0.7f;
        public float weakness = 1.7f;
        public GameObject appearVfx;
        public GameObject tearVfx;
        public GameObject touchVfx;
        public GameObject deathVfx;
        public Color dangerColor = new Color(1f, 0.2f, 0.26f, 1f);

        readonly NetworkVariable<ulong> mirrored = new NetworkVariable<ulong>(nobody);
        readonly NetworkVariable<float> lag = new NetworkVariable<float>(3f);
        readonly HashSet<ulong> struck = new HashSet<ulong>();
        readonly List<Renderer> shells = new List<Renderer>();
        readonly Ghost[] ghosts = new Ghost[ghostCount];

        NetworkTransform mover;
        MaterialPropertyBlock ghostBlock;
        int nextGhost;
        float ghostTimer;
        Material skinMaterial;
        Material pieceMaterial;
        PlayerAgent worn;
        CharacterProfile wornProfile;
        EquipmentVisuals wornVisuals;
        bool dressed;
        bool textured;
        ItemDefinition shownHeld;
        uint shownExtra;
        EchoTrail.Frame still;
        bool frozen;
        float poseClock;
        float poseDebt;
        float playedUntil;
        float delay = 3f;
        float lagTimer;
        float imitated;
        float closeFor;
        float touchWait;
        float lookTimer;
        float restless;
        float replayed;
        float stalkClock;
        float voiceTimer;
        float stepDistance;
        float hurtDebt;
        bool arrived;
        bool canCopy;
        bool settled;
        Vector3 way;
        Vector3 lastStep;
        float tear;
        float power = 1f;
        float clawSize;
        float coreSize;
        float spread;
        float haloPower;
        float seed;

        public ulong copied => mirrored.Value;
        public float currentLag => lag.Value;
        public override bool isBusy => phase.Value != dormant && phase.Value != stalking;
        public override bool passesPlayers => phase.Value != dormant;
        public override bool holdsCourse => phase.Value == lunging;

        protected override void Awake()
        {
            base.Awake();
            mover = GetComponent<NetworkTransform>();
            if (halo != null) haloPower = halo.intensity;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            look.frozen = true;
            look.hidden = false;
            seed = enemy.lookSeed % 91 * 0.73f;
            dressed = false;
            textured = false;
            worn = null;
            frozen = false;
            tear = 1f;
            EchoTrail.Listen();
        }

        public override void OnNetworkDespawn()
        {
            EchoTrail.Release();
            base.OnNetworkDespawn();
        }

        public override void OnDestroy()
        {
            for (int i = 0; i < ghosts.Length; i++) if (ghosts[i] != null && ghosts[i].mesh != null) Destroy(ghosts[i].mesh);
            if (skinMaterial != null) Destroy(skinMaterial);
            if (pieceMaterial != null) Destroy(pieceMaterial);
            base.OnDestroy();
        }

        public override void ServerBegin()
        {
            mirrored.Value = nobody;
            restless = 1f;
            settled = false;
        }

        public override void Enlarge(float scale)
        {
            touchRadius *= scale * 0.8f;
            lungeWidth *= scale * 0.8f;
            lungeReach *= 1.3f;
            lungeTime *= 1.3f;
            pounceRange *= 1.5f;
        }

        void Update()
        {
            if (IsSpawned) EchoTrail.TickAll();
        }

        PlayerAgent Copied() => mirrored.Value == nobody ? null : Game.FindPlayer(mirrored.Value);

        bool Barred(Vector3 point)
        {
            if (InSafeZone(point) || EnemyBehaviourAlien.Sealed(point)) return true;
            if (enemy.isZoneNative && !Deadzone.Contains(point, 3f)) return true;
            return enemy.leashRange > 0f && Planar(point, enemy.home) > Mathf.Max(enemy.leashRange, range);
        }

        bool Gone(PlayerAgent prey) => prey == null || !prey.IsSpawned || !prey.isAlive || IsSheltered(prey) || prey.seat != null && prey.seat.isSeated || Barred(prey.transform.position);

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (touchWait > 0f) touchWait -= dt;
            if (restless > 0f) restless -= dt;
            PlayerAgent prey = Copied();
            if (phase.Value != dormant && phase.Value != fading && phase.Value != lunging && phase.Value != spent && Gone(prey))
            {
                Enter(fading);
                return true;
            }
            switch (phase.Value)
            {
                case dormant:
                    Slumber(dt, position);
                    return true;
                case latching:
                    enemy.Halt();
                    if (!arrived && phaseClock >= latchTime * 0.5f) Arrive(prey);
                    if (phaseClock < latchTime) return true;
                    imitated = 0f;
                    closeFor = 0f;
                    replayed = Time.time - delay;
                    stalkClock = 0f;
                    Enter(canCopy ? imitating : stalking);
                    return true;
                case imitating:
                    Imitate(dt, prey);
                    return true;
                case stalking:
                    return Stalk(dt, prey, position);
                case tearing:
                    if (phaseClock < tearTime * 0.62f)
                    {
                        way = Flat(prey.transform.position - position);
                        way = way.sqrMagnitude > 0.01f ? way.normalized : enemy.facing;
                        enemy.FaceNow(way);
                    }
                    if (phaseClock < tearTime) return true;
                    struck.Clear();
                    Enter(lunging);
                    return true;
                case lunging:
                    enemy.FaceNow(way);
                    Rake(position);
                    if (phaseClock < lungeTime && !Physics.SphereCast(position + Vector3.up * 0.9f, 0.25f, way, out _, 0.75f, wallMask, QueryTriggerInteraction.Ignore)) return true;
                    enemy.Halt();
                    Enter(spent);
                    return true;
                case spent:
                    if (phaseClock < spentTime) return true;
                    if (Gone(prey)) Enter(fading);
                    else Latch(prey);
                    return true;
                case fading:
                    enemy.Halt();
                    if (phaseClock < fadeTime) return true;
                    enemy.SetSolid(true);
                    Jump(enemy.home, enemy.facing);
                    mirrored.Value = nobody;
                    enemy.health.Value = enemy.healthMax.Value;
                    restless = 2.5f;
                    Enter(dormant);
                    return true;
            }
            return true;
        }

        void Slumber(float dt, Vector3 position)
        {
            if (!settled)
            {
                settled = true;
                enemy.Relocate(GroundBelow(position));
            }
            lookTimer -= dt;
            if (lookTimer > 0f || restless > 0f) return;
            lookTimer = 0.35f;
            PlayerAgent near = NearestPlayer(position, copyRange);
            if (near == null || IsSheltered(near)) return;
            if (mirrored.Value != near.OwnerClientId && mirrored.Value == nobody) mirrored.Value = near.OwnerClientId;
            PlayerAgent seen = NearestSeen(position, wakeRange, 3.5f);
            if (seen == null && enemy.target != null && Planar(enemy.target.transform.position, position) < copyRange * 0.6f) seen = enemy.target;
            if (seen == null || Gone(seen)) return;
            Latch(seen);
        }

        void Latch(PlayerAgent prey)
        {
            mirrored.Value = prey.OwnerClientId;
            arrived = false;
            canCopy = false;
            enemy.Pursue(prey);
            Enter(latching);
            LatchRpc(transform.position);
        }

        bool Choose(PlayerAgent prey, out EchoTrail.Frame frame)
        {
            EchoTrail trail = EchoTrail.Of(prey);
            frame = default;
            if (trail == null) return false;
            for (float ago = firstLag; ago <= longestLag; ago += 0.3f)
            {
                if (!trail.Sample(ago, out frame) || Barred(frame.position) || (frame.position - prey.transform.position).sqrMagnitude < arriveGap * arriveGap) continue;
                delay = ago;
                return true;
            }
            return false;
        }

        void Arrive(PlayerAgent prey)
        {
            arrived = true;
            canCopy = Choose(prey, out EchoTrail.Frame frame);
            lag.Value = delay;
            if (!canCopy)
            {
                enemy.SetSolid(true);
                return;
            }
            enemy.SetSolid(false);
            Jump(frame.position, Quaternion.Euler(0f, frame.yaw, 0f) * Vector3.forward);
            ArriveRpc(frame.position);
        }

        void Jump(Vector3 point, Vector3 toward)
        {
            enemy.Halt();
            enemy.Relocate(point);
            enemy.FaceNow(toward);
            if (mover != null) mover.Teleport(transform.position, transform.rotation, transform.localScale);
        }

        void Imitate(float dt, PlayerAgent prey)
        {
            delay = Mathf.Max(shortestLag, delay - dt * catchUp - hurtDebt * Mathf.Min(1f, dt * 4f));
            hurtDebt *= Mathf.Max(0f, 1f - dt * 4f);
            lagTimer -= dt;
            if (lagTimer <= 0f)
            {
                lagTimer = 0.12f;
                lag.Value = delay;
            }
            EchoTrail trail = EchoTrail.Of(prey);
            if (trail == null || !trail.Sample(delay, out EchoTrail.Frame frame) || Barred(frame.position))
            {
                Enter(fading);
                return;
            }
            enemy.Relocate(frame.position);
            enemy.FaceNow(Quaternion.Euler(0f, frame.yaw, 0f) * Vector3.forward);
            Touch(frame.position);
            Repeat(trail);
            imitated += dt;
            Vector3 gap = prey.transform.position - frame.position;
            float distance = Flat(gap).magnitude;
            bool clear = Mathf.Abs(gap.y) < 1.8f && enemy.Reaches(prey);
            closeFor = clear && distance < pounceRange ? closeFor + dt : 0f;
            bool grounded = frame.Has(PlayerMotor.flagGrounded) && !frame.Has(PlayerMotor.flagSwimming);
            if (grounded && !frame.prone && !frame.sliding && Headroom(frame.position) && (closeFor > 0.18f || clear && imitated > patience && distance < lungeReach)) Tear(prey, frame.position);
        }

        static bool Headroom(Vector3 position) => !Physics.CheckCapsule(position + Vector3.up * 0.5f, position + Vector3.up * 1.45f, 0.28f, wallMask, QueryTriggerInteraction.Ignore);

        void Repeat(EchoTrail trail)
        {
            float to = Time.time - delay;
            if (trail.ActionBetween(replayed, to, out EchoTrail.Frame frame) && frame.action == (byte)AvatarAction.Fire) Shoot(frame);
            replayed = to;
        }

        void Shoot(in EchoTrail.Frame frame)
        {
            ProjectileSystem projectiles = Game.projectiles;
            WeaponDefinition weapon = frame.held != null ? frame.held.weapon : null;
            if (projectiles == null || weapon == null || !weapon.isGun || weapon.magazineSize <= 0) return;
            Vector3 aim = Quaternion.Euler(frame.pitch, frame.yaw, 0f) * Vector3.forward;
            Vector3 eye = frame.position + Vector3.up * (frame.prone ? 0.35f : frame.Has(PlayerMotor.flagCrouching) ? 1.05f : 1.5f);
            if (Physics.Raycast(eye, aim, 0.7f, wallMask, QueryTriggerInteraction.Ignore)) return;
            var spec = new ProjectileSpec
            {
                origin = eye + aim * 0.6f,
                velocity = aim * 90f,
                gravity = 0.2f,
                range = 60f,
                damage = Mathf.Clamp(weapon.damage * shotShare, 3f, shotCap),
                headshotMultiplier = 1.25f,
                structureMultiplier = 0f,
                ownerClientId = enemy.NetworkObjectId,
                attackerKind = AttackerKind.Enemy,
                weaponItem = Game.items.IndexOf(frame.held),
                tracerColor = dangerColor
            };
            projectiles.SpawnServer(spec);
            projectiles.BroadcastShot(spec, DamageInfo.noClient);
        }

        void Touch(Vector3 position)
        {
            if (touchWait > 0f) return;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - position;
                if (Mathf.Abs(offset.y) > 1.6f || Flat(offset).sqrMagnitude > touchRadius * touchRadius) continue;
                if (!enemy.Hurt(player, touchDamage, Flat(offset).normalized, DamageSource.Melee)) continue;
                player.vitals.ApplySlow(30f, 0.9f);
                touchWait = touchPause;
                TouchRpc(player.transform.position + Vector3.up * 1.1f);
            }
        }

        bool Stalk(float dt, PlayerAgent prey, Vector3 position)
        {
            stalkClock += dt;
            enemy.HoldAttack(1f);
            enemy.Pursue(prey);
            Touch(position);
            Vector3 gap = prey.transform.position - position;
            if (stalkClock > 0.5f && Mathf.Abs(gap.y) < 1.8f && Flat(gap).magnitude < lungeReach * 0.85f && enemy.Reaches(prey))
            {
                Tear(prey, position);
                return true;
            }
            if (stalkClock < 2.2f || !Choose(prey, out _)) return false;
            Latch(prey);
            return true;
        }

        void Tear(PlayerAgent prey, Vector3 position)
        {
            way = Flat(prey.transform.position - position);
            way = way.sqrMagnitude > 0.01f ? way.normalized : enemy.facing;
            enemy.SetSolid(true);
            enemy.Halt();
            enemy.FaceNow(way);
            Enter(tearing);
        }

        void Rake(Vector3 position)
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player) || struck.Contains(player.OwnerClientId)) continue;
                Vector3 offset = player.transform.position - position;
                Vector3 flat = Flat(offset);
                float along = Vector3.Dot(flat, way);
                if (Mathf.Abs(offset.y) > 1.7f || along < -0.5f || along > 1.5f || (flat - way * along).magnitude > lungeWidth || !enemy.Reaches(player)) continue;
                struck.Add(player.OwnerClientId);
                if (!enemy.Hurt(player, lungeDamage, way, DamageSource.Melee)) continue;
                if (player.motor != null) player.motor.ServerKnock(way * 6f + Vector3.up * 2f);
                TouchRpc(player.transform.position + Vector3.up * 1.1f);
            }
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            switch (phase.Value)
            {
                case dormant:
                case latching:
                case imitating:
                case fading:
                    return true;
                case lunging:
                    enemy.Glide(way * lungeSpeed + Vector3.down * 4f, dt);
                    return true;
                default:
                    return false;
            }
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == stalking ? next == EnemyAnim.Move ? next : EnemyAnim.Idle : phase.Value == imitating ? EnemyAnim.Move : EnemyAnim.Idle;

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            switch (phase.Value)
            {
                case dormant:
                    restless = 0f;
                    lookTimer = 0f;
                    PlayerAgent shooter = info.fromPlayer ? Game.FindPlayer(info.attackerClientId) : null;
                    if (!Gone(shooter)) Latch(shooter);
                    return amount * guard;
                case latching:
                case fading:
                    return amount * 0.2f;
                case spent:
                    return amount * weakness;
                case imitating:
                    hurtDebt += hurtCatchUp * amount / Mathf.Max(1f, enemy.healthMax.Value * 0.12f);
                    return amount * guard;
                default:
                    return amount;
            }
        }

        public override void ServerDied(DamageInfo info) => enemy.SetSolid(false);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void LatchRpc(Vector3 from)
        {
            if (LocalNear(60f)) Vfx.Spawn(appearVfx, from + Vector3.up, Quaternion.identity);
            Sfx.PlayAt(SfxId.NadirEcho, from + Vector3.up, 1f, Random.Range(0.92f, 1f));
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ArriveRpc(Vector3 at)
        {
            Vfx.Spawn(appearVfx, at + Vector3.up, Quaternion.identity);
            Sfx.PlayAt(SfxId.NadirEcho, at + Vector3.up, 1f, Random.Range(1.12f, 1.2f));
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void TouchRpc(Vector3 point)
        {
            Vfx.Spawn(touchVfx, point, Quaternion.identity);
            Sfx.PlayAt(SfxId.NadirPulse, point, 0.9f, Random.Range(1.1f, 1.25f));
        }

        protected override void ShowPhase(byte value)
        {
            look.muted = value != imitating && value != stalking;
            switch (value)
            {
                case dormant:
                    frozen = false;
                    break;
                case imitating:
                    playedUntil = Time.time - lag.Value;
                    lastStep = transform.position;
                    break;
                case tearing:
                    Vector3 feet = GroundBelow(transform.position) + Vector3.up * 0.04f;
                    BossFx.ShowTelegraph(new BossTelegraphData { shape = BossTelegraphShape.Line, origin = feet + transform.forward * 0.4f, target = feet + transform.forward * lungeReach, size = lungeWidth * 1.7f, seconds = tearTime, color = dangerColor });
                    if (LocalNear(60f)) Vfx.Spawn(tearVfx, transform.position + Vector3.up * 1.1f, transform.rotation, 1f, transform);
                    Sfx.PlayAt(SfxId.NadirPulse, enemy.center, 1f, 0.8f);
                    break;
                case lunging:
                    Sfx.PlayAt(SfxId.NadirEcho, enemy.center, 1f, 1.45f);
                    Sfx.PlayAt(SfxId.Whoosh, enemy.center, 0.9f, 0.7f);
                    break;
                case fading:
                    Sfx.PlayAt(SfxId.NadirEcho, enemy.center, 0.6f, 0.75f);
                    break;
            }
        }

        void Dress()
        {
            PlayerAgent wanted = Copied();
            if (model == null || !BossFx.canRender) return;
            if (skinMaterial == null)
            {
                skinMaterial = new Material(bodyMaterial);
                pieceMaterial = new Material(bodyMaterial);
                skinMaterial.SetFloat(seedId, seed);
                pieceMaterial.SetFloat(seedId, seed);
                if (model.heldMaterial != null) pieceMaterial.SetTexture(baseMapId, model.heldMaterial.mainTexture);
            }
            if (wanted == null) return;
            CharacterProfile profile = wanted.profile.Value;
            EquipmentVisuals visuals = wanted.inventory != null ? wanted.inventory.visuals.Value : default;
            bool changed = !dressed || worn != wanted || !profile.Equals(wornProfile) || visuals.shirt != wornVisuals.shirt || visuals.pants != wornVisuals.pants || visuals.vest != wornVisuals.vest || visuals.hat != wornVisuals.hat || visuals.mask != wornVisuals.mask || visuals.backpack != wornVisuals.backpack || visuals.glasses != wornVisuals.glasses;
            if (changed)
            {
                dressed = true;
                worn = wanted;
                wornProfile = profile;
                wornVisuals = visuals;
                model.ApplyProfile(profile);
                model.SetClothing(EquipSlot.Hat, Item(visuals.hat));
                model.SetClothing(EquipSlot.Glasses, Item(visuals.glasses));
                model.SetClothing(EquipSlot.Mask, Item(visuals.mask));
                model.SetClothing(EquipSlot.Shirt, Item(visuals.shirt));
                model.SetClothing(EquipSlot.Vest, Item(visuals.vest));
                model.SetClothing(EquipSlot.Backpack, Item(visuals.backpack));
                model.SetClothing(EquipSlot.Pants, Item(visuals.pants));
                model.SetFlashlight(false);
                textured = false;
            }
            if (textured || !model.lookReady || model.lookBusy) return;
            textured = true;
            skinMaterial.SetTexture(baseMapId, model.lookMaterial.mainTexture);
            Repaint();
        }

        void Repaint()
        {
            shells.Clear();
            model.GetComponentsInChildren(true, shells);
            for (int i = 0; i < shells.Count; i++)
            {
                Renderer shell = shells[i];
                if (shell is ParticleSystemRenderer || shell is TrailRenderer || shell is LineRenderer)
                {
                    shell.enabled = false;
                    continue;
                }
                Material wanted = shell == model.skin ? skinMaterial : pieceMaterial;
                int count = shell.sharedMaterials.Length;
                if (count <= 1) shell.sharedMaterial = wanted;
                else
                {
                    var set = new Material[count];
                    for (int k = 0; k < count; k++) set[k] = wanted;
                    shell.sharedMaterials = set;
                }
                shell.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            foreach (Light lamp in model.GetComponentsInChildren<Light>(true)) lamp.enabled = false;
        }

        static ItemDefinition Item(ushort index) => index != 0 && Game.items != null ? Game.items.Get(index) : null;

        void Hold(ItemDefinition held, uint extra)
        {
            if (held == shownHeld && extra == shownExtra) return;
            shownHeld = held;
            shownExtra = extra;
            model.SetHeldItem(held, extra);
            if (textured) Repaint();
        }

        void Play(in EchoTrail.Frame frame, float dt)
        {
            model.prone = frame.prone;
            model.sliding = frame.sliding;
            model.swimming = frame.Has(PlayerMotor.flagSwimming);
            model.Animate(frame.velocity, frame.Has(PlayerMotor.flagGrounded), frame.Has(PlayerMotor.flagCrouching), frame.Has(PlayerMotor.flagSprinting), frame.Has(PlayerMotor.flagAiming), frame.pitch, dt);
        }

        void Stand(Vector3 velocity, bool crouched, float dt)
        {
            model.prone = false;
            model.sliding = false;
            model.swimming = false;
            model.Animate(velocity, true, crouched, Flat(velocity).magnitude > 4f, false, 0f, dt);
        }

        protected override void Animate(float dt)
        {
            byte now = phase.Value;
            Dress();
            poseClock += dt;
            float tearGoal = 0f;
            float powerGoal = 1f;
            float clawGoal = 0f;
            float coreGoal = 0.35f;
            float spreadGoal = 0.35f;
            float glitch = 0.12f;
            Vector3 smear = Vector3.zero;
            if (look.isDead) Die(dt, ref tearGoal, ref powerGoal, ref spreadGoal, ref glitch);
            else
            {
                switch (now)
                {
                    case dormant:
                        Freeze(dt);
                        tearGoal = Copied() == null ? 1f : 0.06f + 0.05f * Mathf.Sin(Time.time * 0.9f + seed);
                        powerGoal = 0.35f + 0.15f * Mathf.Sin(Time.time * 1.3f + seed);
                        coreGoal = 0f;
                        spreadGoal = 0.1f;
                        glitch = 0.02f;
                        break;
                    case latching:
                        float share = Mathf.Clamp01(phaseAge / latchTime);
                        Stand(Vector3.zero, false, dt);
                        tearGoal = 1f - Mathf.Abs(share * 2f - 1f) * 1.15f;
                        tear = Mathf.Clamp01(tearGoal);
                        powerGoal = 1.8f;
                        glitch = 0.8f;
                        spreadGoal = 1f;
                        break;
                    case imitating:
                        Mimic(dt, ref smear);
                        glitch = 0.1f + 0.25f * Mathf.InverseLerp(firstLag, shortestLag, lag.Value);
                        powerGoal = 0.8f + 0.7f * Mathf.InverseLerp(firstLag, shortestLag, lag.Value);
                        break;
                    case stalking:
                        Stand(look.worldVelocity, false, dt);
                        smear = -look.planarVelocity * 0.07f;
                        glitch = 0.3f;
                        powerGoal = 1.1f;
                        break;
                    case tearing:
                        float load = Mathf.Clamp01(phaseAge / tearTime);
                        Stand(Vector3.zero, load > 0.75f, dt);
                        PoseTear(load);
                        tearGoal = 0.1f + 0.1f * load;
                        powerGoal = 1f + 1.8f * load;
                        clawGoal = Mathf.Clamp01(load * 1.8f);
                        coreGoal = 0.7f;
                        spreadGoal = 0.4f + load;
                        glitch = 0.5f + load * 0.5f;
                        break;
                    case lunging:
                        Stand(transform.forward * 9f, true, dt);
                        PoseLunge();
                        smear = -transform.forward * 1.5f;
                        powerGoal = 2.6f;
                        clawGoal = 1.25f;
                        spreadGoal = 1.5f;
                        glitch = 0.7f;
                        break;
                    case spent:
                        float weary = Mathf.Clamp01(phaseAge / 0.25f) * Mathf.Clamp01((spentTime - phaseAge) / 0.35f);
                        Stand(Vector3.zero, true, dt);
                        PoseSpent(weary);
                        powerGoal = 0.35f + 0.5f * Mathf.PerlinNoise(Time.time * 11f, seed);
                        coreGoal = 1.35f + 0.25f * Mathf.Sin(Time.time * 17f);
                        clawGoal = 0.35f * (1f - weary);
                        glitch = 0.35f;
                        spreadGoal = 1.1f;
                        break;
                    case fading:
                        Stand(Vector3.zero, false, dt);
                        tearGoal = Mathf.Clamp01(phaseAge / fadeTime) * 1.1f;
                        tear = Mathf.Max(tear, tearGoal);
                        glitch = 0.9f;
                        break;
                }
            }
            tear = Mathf.MoveTowards(tear, Mathf.Clamp01(tearGoal), dt * 3f);
            power = Mathf.MoveTowards(power, powerGoal, dt * 7f);
            clawSize = Mathf.MoveTowards(clawSize, clawGoal, dt * 6f);
            coreSize = Mathf.MoveTowards(coreSize, coreGoal, dt * 6f);
            spread = Mathf.MoveTowards(spread, spreadGoal, dt * 4f);
            Paint(smear, glitch);
            Haunt(dt, now);
            Attach();
            Follow();
            Speak(dt, now);
        }

        void Freeze(float dt)
        {
            if (!frozen && worn != null)
            {
                EchoTrail trail = EchoTrail.Of(worn);
                if (trail == null || !trail.Sample(0.2f, out EchoTrail.Frame frame) || frame.velocity.sqrMagnitude < 1f && phaseAge < 6f) return;
                frozen = true;
                still = frame;
                still.position = Vector3.zero;
                Hold(frame.held, frame.extra);
                Play(still, 0.1f);
                Play(still, 0.1f);
                Play(still, 0.1f);
                return;
            }
            if (!frozen) Stand(Vector3.zero, false, dt);
        }

        void Mimic(float dt, ref Vector3 smear)
        {
            EchoTrail trail = EchoTrail.Of(worn);
            if (trail == null || !trail.Sample(lag.Value, out EchoTrail.Frame frame)) return;
            float until = Time.time - lag.Value;
            if (trail.ActionBetween(playedUntil, until, out EchoTrail.Frame played)) model.PlayAction((AvatarAction)played.action);
            playedUntil = until;
            Hold(frame.held, frame.extra);
            poseDebt += dt;
            float beat = 1f / 13f;
            if (poseDebt >= beat)
            {
                Play(frame, poseDebt);
                poseDebt = 0f;
            }
            smear = Vector3.ClampMagnitude(-frame.velocity * 0.06f, 0.42f);
            if (!frame.Has(PlayerMotor.flagGrounded) || frame.prone || frame.sliding || frame.Has(PlayerMotor.flagSwimming))
            {
                lastStep = transform.position;
                return;
            }
            stepDistance += Planar(transform.position, lastStep);
            lastStep = transform.position;
            float stride = frame.Has(PlayerMotor.flagSprinting) ? 2.8f : frame.Has(PlayerMotor.flagCrouching) ? 1.4f : 2.1f;
            if (stepDistance < stride) return;
            stepDistance = 0f;
            Sfx.PlayAt(Sfx.Footing(transform.position), transform.position, 0.85f, 0.62f, 24f);
        }

        void Turn(Transform bone, float x, float y, float z, float weight)
        {
            if (bone != null) bone.rotation = Quaternion.Slerp(bone.rotation, transform.rotation * Quaternion.Euler(x, y, z), weight);
        }

        static void Bend(Transform bone, float x, float y, float z, float weight)
        {
            if (bone != null) bone.localRotation = Quaternion.Slerp(bone.localRotation, Quaternion.Euler(x, y, z), weight);
        }

        void PoseTear(float load)
        {
            float w = 1f - (1f - load) * (1f - load);
            float shake = Mathf.Sin(Time.time * 61f) * 5f * load;
            float crouch = Mathf.Clamp01((load - 0.72f) / 0.28f);
            Turn(model.torso, Mathf.Lerp(-26f, 34f, crouch) + shake * 0.4f, 0f, shake * 0.5f, w);
            Turn(model.head, Mathf.Lerp(-42f, -10f, crouch), shake, 38f + shake * 1.5f, w);
            Turn(model.armRight, Mathf.Lerp(-40f, 48f, crouch), 0f, 82f + shake, w);
            Turn(model.armLeft, Mathf.Lerp(-40f, 48f, crouch), 0f, -82f + shake, w);
            Bend(model.forearmRight, -34f, 0f, 0f, w);
            Bend(model.forearmLeft, -34f, 0f, 0f, w);
        }

        void PoseLunge()
        {
            Turn(model.torso, 62f, 0f, 0f, 1f);
            Turn(model.head, 12f, 0f, 24f, 1f);
            Turn(model.armRight, -98f, -8f, 12f, 1f);
            Turn(model.armLeft, -112f, 8f, -12f, 1f);
            Bend(model.forearmRight, -6f, 0f, 0f, 1f);
            Bend(model.forearmLeft, -6f, 0f, 0f, 1f);
        }

        void PoseSpent(float w)
        {
            float sob = Mathf.Sin(Time.time * 9f) * 4f;
            Turn(model.torso, 44f + sob, 0f, 0f, w);
            Turn(model.head, 58f + sob, 0f, -18f, w);
            Turn(model.armRight, -12f, 0f, 14f, w);
            Turn(model.armLeft, -18f, 0f, -14f, w);
            Bend(model.forearmRight, -10f, 0f, 0f, w);
            Bend(model.forearmLeft, -10f, 0f, 0f, w);
        }

        void Die(float dt, ref float tearGoal, ref float powerGoal, ref float spreadGoal, ref float glitch)
        {
            float t = look.deathSeconds;
            float w = Mathf.Clamp01(t / 0.18f);
            Stand(Vector3.zero, false, dt);
            Turn(model.torso, -34f, 0f, 10f * Mathf.Sin(t * 50f), w);
            Turn(model.head, -58f, 0f, 30f, w);
            Turn(model.armRight, -20f, 0f, 118f, w);
            Turn(model.armLeft, -20f, 0f, -118f, w);
            tearGoal = Mathf.Clamp01((t - 0.25f) / 0.8f) * 1.1f;
            tear = Mathf.Max(tear, tearGoal);
            powerGoal = 3f;
            spreadGoal = 0.6f + t * 3f;
            glitch = 1f;
            if (t > 1.1f) look.hidden = true;
        }

        void Paint(Vector3 smear, float glitch)
        {
            if (skinMaterial == null) return;
            float flash = look.hurt01 * 0.8f;
            for (int i = 0; i < 2; i++)
            {
                Material target = i == 0 ? skinMaterial : pieceMaterial;
                target.SetFloat(tearId, tear);
                target.SetFloat(powerId, power);
                target.SetFloat(glitchId, glitch);
                target.SetFloat(flashId, flash);
                target.SetVector(smearId, smear);
            }
            if (model.skin != null)
            {
                bool shown = textured && tear < 0.995f;
                if (model.lookReady && model.skin.enabled != shown) model.skin.enabled = shown;
            }
        }

        void Haunt(float dt, byte now)
        {
            if (!textured || !BossFx.canRender || model.skin == null) return;
            ghostTimer -= dt;
            bool leaves = !look.isDead && (now == lunging || (now == imitating || now == stalking) && look.planarVelocity.sqrMagnitude > 5f);
            if (leaves && ghostTimer <= 0f && LocalNear(40f))
            {
                ghostTimer = now == lunging ? 0.075f : 0.3f;
                Ghost next = ghosts[nextGhost] ?? (ghosts[nextGhost] = new Ghost { mesh = new Mesh { name = "Eco" } });
                nextGhost = (nextGhost + 1) % ghosts.Length;
                model.skin.BakeMesh(next.mesh, true);
                next.place = model.skin.transform.localToWorldMatrix;
                next.age = 0f;
            }
            for (int i = 0; i < ghosts.Length; i++)
            {
                Ghost ghost = ghosts[i];
                if (ghost == null || ghost.age >= ghostLife) continue;
                ghost.age += dt;
                float t = Mathf.Clamp01(ghost.age / ghostLife);
                if (ghostBlock == null) ghostBlock = new MaterialPropertyBlock();
                ghostBlock.SetFloat(tearId, Mathf.Lerp(0.42f, 1f, t));
                ghostBlock.SetFloat(powerId, Mathf.Lerp(1.3f, 0.4f, t));
                ghostBlock.SetFloat(glitchId, 0.25f);
                ghostBlock.SetFloat(flashId, 0f);
                ghostBlock.SetVector(smearId, Vector4.zero);
                var style = new RenderParams(skinMaterial) { matProps = ghostBlock, layer = gameObject.layer, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, worldBounds = new Bounds(ghost.place.GetColumn(3), Vector3.one * 5f) };
                Graphics.RenderMesh(style, ghost.mesh, 0, ghost.place);
            }
        }

        void Attach()
        {
            if (model == null) return;
            float size = tear > 0.9f ? 0f : 1f;
            for (int i = 0; i < claws.Length; i++)
            {
                Transform hand = i == 0 ? model.handRight : model.handLeft;
                Transform fore = i == 0 ? model.forearmRight : model.forearmLeft;
                if (hand == null || fore == null) continue;
                Vector3 along = hand.position - fore.position;
                if (along.sqrMagnitude < 0.0001f) along = Vector3.down;
                claws[i].SetPositionAndRotation(hand.position + along.normalized * 0.05f, Quaternion.LookRotation(along, transform.forward));
                claws[i].localScale = new Vector3(i == 0 ? 1f : -1f, 1f, 1f) * (clawSize * size);
            }
            Transform chest = model.torso;
            if (core != null && chest != null)
            {
                core.SetPositionAndRotation(chest.position + chest.rotation * new Vector3(0f, 0.24f, 0.13f), chest.rotation * Quaternion.Euler(0f, Time.time * 70f, 0f));
                core.localScale = Vector3.one * (coreSize * size);
            }
            for (int i = 0; i < shards.Length; i++)
            {
                float turn = i * 2.399f + Time.time * (0.35f + 0.05f * i);
                float high = 0.25f + 0.17f * (i % 5) + 0.05f * Mathf.Sin(Time.time * 1.7f + i * 2f);
                float reach = 0.42f + 0.05f * (i % 3) + spread * (0.24f + 0.07f * (i % 4));
                Vector3 place = chest.position + new Vector3(Mathf.Sin(turn) * reach, high - 0.35f, Mathf.Cos(turn) * reach);
                shards[i].SetPositionAndRotation(place, Quaternion.Euler(Time.time * 37f + i * 60f, Time.time * 51f + i * 40f, i * 70f));
                shards[i].localScale = Vector3.one * (size * Mathf.Clamp01(0.45f + spread * 0.6f) * (look.isDead ? Mathf.Clamp01(1.4f - look.deathSeconds) : 1f));
            }
            if (halo == null) return;
            halo.enabled = LocalNear(38f) && tear < 0.9f;
            halo.intensity = haloPower * power * (1f - tear);
        }

        void Follow()
        {
            Transform head = model != null ? model.head : null;
            if (head == null || phase.Value == fading) return;
            Vector3 crown = transform.InverseTransformPoint(head.position + head.up * headLift);
            enemy.headCenter = crown;
            if (enemy.headHit is SphereCollider ball) ball.center = crown;
            if (trunk == null) return;
            Vector3 hips = transform.InverseTransformPoint(model.hips.position);
            bool flat = crown.y < 0.7f;
            trunk.direction = flat ? 2 : 1;
            trunk.height = flat ? 1.5f : Mathf.Max(0.7f, crown.y - 0.12f);
            trunk.center = flat ? new Vector3(0f, 0.28f, (crown.z + hips.z) * 0.5f - 0.2f) : new Vector3(Mathf.Lerp(0f, crown.x, 0.4f), trunk.height * 0.5f, Mathf.Lerp(0f, crown.z, 0.4f));
        }

        void Speak(float dt, byte now)
        {
            if (look.isDead || now != imitating) return;
            voiceTimer -= dt;
            if (voiceTimer > 0f) return;
            voiceTimer = Random.Range(3.4f, 5.6f);
            Sfx.PlayAt(SfxId.NadirEcho, enemy.center, 0.55f, Random.Range(0.7f, 0.85f), 30f);
        }
    }
}
