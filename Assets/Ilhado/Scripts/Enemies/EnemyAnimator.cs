using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [DisallowMultipleComponent]
    public partial class EnemyAnimator : MonoBehaviour
    {
        const float flashDuration = 0.07f;
        const float hitSoundInterval = 0.04f;
        const float spawnPopDuration = 0.3f;
        const float groundFraction = 0.3f;
        const float farDistance = 140f;
        const float paceDistance = 50f;
        const float slowDistance = 90f;
        const float paceInterval = 1f / 30f;
        const float slowInterval = 1f / 20f;
        const float calmDelay = 1f;
        const float zoomedView = 45f;
        const float statusNotifyInterval = 3f;

        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static float lastHitSoundTime = -1f;
        static float lastHeadshotSoundTime = -1f;
        static float lastStatusNotify = -10f;
        static MaterialPropertyBlock impactBlock;
        static int zoomFrame = -1;
        static bool zoomed;

        [System.Serializable]
        public struct Joint
        {
            public Transform bone;
            public Vector3 pivot;
            public int phase;
            public bool arm;
            public float sweep;
        }

        [System.Serializable]
        public struct Part
        {
            public string name;
            public Transform bone;
            public Vector3 pivot;
        }

        [System.Serializable]
        public struct Costume
        {
            public Mesh[] gear;
            public ItemDefinition[] clothes;
            public bool coversHair;
            public byte faceGear;
        }

        public Costume[] costumes = new Costume[0];
        public Joint[] joints = new Joint[0];
        public Part[] parts = new Part[0];
        public float windupLean = -14f;
        public float strikeLean = 24f;
        float gaitWeight;
        public Transform visual;
        public Renderer[] renderers = new Renderer[0];
        public Material flashMaterial;
        public CharacterModel model;
        public ItemDefinition[] outfit = new ItemDefinition[0];
        public ItemDefinition[] optionalOutfit = new ItemDefinition[0];
        public float optionalChance = 0.5f;
        public ItemDefinition heldItem;
        public ItemDefinition[] heldChoices = new ItemDefinition[0];
        public GameObject hitVfxPrefab;
        public GameObject deathVfxPrefab;
        public GameObject aimVfxPrefab;
        public GameObject poisonVfxPrefab;
        public GameObject frostVfxPrefab;
        public GameObject vanishVfxPrefab;
        public GameObject stepVfxPrefab;
        public float hopHeight = 0.3f;
        public float strideLength = 1.2f;
        public float squash = 0.15f;
        public float stepShake;
        public float deathShake;
        public float vfxScale = 1f;
        public float voicePitch = 1f;
        public float voiceInterval = 9f;
        public bool idleVoice = true;
        public bool windupGrowl;
        public SfxId stepSound = SfxId.StepHeavy;
        public SfxId attackSound = SfxId.EnemyAttack;
        public SfxId voiceSound = SfxId.EnemyGrowl;
        public SfxId aggroSound = SfxId.EnemyGrowl;
        public SfxId deathSound = SfxId.Kill;
        public bool ownDeath;

        public ItemDefinition swap { get; set; }
        public Vector3 poseOffset { get; set; }
        public Quaternion poseTilt { get; set; } = Quaternion.identity;
        public Vector3 poseScale { get; set; } = Vector3.one;
        public bool frozen { get; set; }
        public bool hidden { get; set; }
        public bool muted { get; set; }
        public Vector3 planarVelocity => Flat(velocity);
        public Vector3 worldVelocity => velocity;
        public float gait => gaitPhase;
        public float gaitBlend => gaitWeight;
        public float strike => strikePulse;
        public float speed01 => Mathf.Clamp01(Flat(velocity).magnitude / Mathf.Max(0.1f, enemy.moveSpeed));
        public float windup01 => windingUp ? Mathf.Clamp01((animTime - windupStart) / Mathf.Max(0.05f, enemy.attackWindup)) : 0f;
        public float strike01 => strikePulse;
        public float hurt01 => hitPunch;
        public bool isDead => dead;
        public float deathSeconds => deathAge;
        public Vector3 deathDirection { get; private set; }
        public Vector3 hitDirection { get; private set; }

        Enemy enemy;
        EnemyBehaviour behaviour;
        EnemyRig rig;
        Vector3 basePosition;
        Quaternion baseRotation = Quaternion.identity;
        Vector3 baseScale = Vector3.one;
        Vector3 lastPosition;
        Vector3 velocity;
        bool hasLastPosition;
        float animTime;
        float noiseSeed;
        float gaitPhase;
        int gaitStep;
        float lift;
        float hitPunch;
        float strikePulse;
        float landPulse;
        float windupStart;
        bool windingUp;
        float spawnAge = 10f;
        bool dead;
        float deathAge;
        float deathSide = 1f;
        float fallSpeed;
        float fallen;
        byte lastState;
        float flashTimer;
        bool flashing;
        Material[] savedMaterials = new Material[0];
        MaterialPropertyBlock[] savedBlocks = new MaterialPropertyBlock[0];
        float voiceTimer;
        float statusTimer;
        float hurtTimer;
        float farTimer;
        bool far;
        float pace;
        float waited;
        float calmTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            lastHitSoundTime = -1f;
            lastHeadshotSoundTime = -1f;
            lastStatusNotify = -10f;
            impactBlock = null;
            zoomFrame = -1;
        }

        void Awake()
        {
            enemy = GetComponent<Enemy>();
            behaviour = GetComponent<EnemyBehaviour>();
            rig = GetComponent<EnemyRig>();
            if (visual == null) visual = transform.Find("Visual");
            if (visual != null)
            {
                basePosition = visual.localPosition;
                baseRotation = visual.localRotation;
                baseScale = visual.localScale;
            }
            if (renderers == null || renderers.Length == 0) renderers = visual != null ? visual.GetComponentsInChildren<Renderer>(true) : GetComponentsInChildren<Renderer>(true);
            noiseSeed = Random.Range(0f, 100f);
            voiceTimer = Random.Range(2f, Mathf.Max(2.5f, voiceInterval));
            PrepareBuffers();
        }

        public void OnSpawned()
        {
            if (enemy == null) enemy = GetComponent<Enemy>();
            EndFlash();
            dead = false;
            deathAge = 0f;
            spawnAge = 0f;
            windingUp = false;
            hitPunch = 0f;
            strikePulse = 0f;
            landPulse = 0f;
            lift = 0f;
            hasLastPosition = false;
            velocity = Vector3.zero;
            gaitPhase = Random.value;
            gaitStep = Mathf.FloorToInt(gaitPhase);
            farTimer = 0f;
            calmTime = 0f;
            waited = 0f;
            fallSpeed = 0f;
            fallen = 0f;
            if (rig != null) rig.Restart();
            if (rig != null && enemy != null) rig.Dress(enemy.lookSeed);
            DressUp();
            lastState = enemy != null ? enemy.animState.Value : (byte)0;
            if (lastState == (byte)EnemyAnim.Dead) BeginDeath();
        }

        void DressUp()
        {
            if (model == null || enemy == null) return;
            var random = new System.Random(enemy.lookSeed);
            CharacterProfile look = CharacterSilhouette.Varied(CharacterProfile.Random(random), enemy.lookSeed);
            if (behaviour != null && behaviour.plainBody) look = CharacterProfile.Default();
            if (enemy.isPolice) look.hairColor = (byte)(look.hairColor % 6);
            if (enemy.special is EnemyBehaviourHenchman henchman) henchman.Face(ref look, random);
            if (costumes.Length > 0) PutOn(costumes[random.Next(costumes.Length)], ref look);
            model.ApplyProfile(look);
            if (outfit != null)
            {
                for (int i = 0; i < outfit.Length; i++) Wear(outfit[i]);
            }
            if (optionalOutfit != null)
            {
                for (int i = 0; i < optionalOutfit.Length; i++)
                {
                    if (random.NextDouble() < optionalChance) Wear(optionalOutfit[i]);
                }
            }
            EnemyGun gun = enemy.gun;
            if (gun != null) model.SetHeldItem(Holstered(gun) ? null : gun.item);
            else model.SetHeldItem(heldChoices != null && heldChoices.Length > 0 ? heldChoices[random.Next(heldChoices.Length)] : heldItem);
            model.SetDead(false);
            if (visual != null) renderers = visual.GetComponentsInChildren<Renderer>(true);
            PrepareBuffers();
        }

        void PutOn(Costume costume, ref CharacterProfile look) => DressCopy(model, costume, ref look);

        public void DressCopy(CharacterModel target, Costume costume, ref CharacterProfile look)
        {
            look[Trait.FaceGear] = costume.faceGear;
            look[Trait.Necklace] = 0;
            look[Trait.WristLeft] = 0;
            look[Trait.WristRight] = 0;
            target.WearGear(costume.gear, costume.coversHair);
            for (int i = 0; i < costume.clothes.Length; i++) Wear(target, costume.clothes[i]);
        }

        void Wear(ItemDefinition item) => Wear(model, item);

        static void Wear(CharacterModel target, ItemDefinition item)
        {
            if (item == null || !item.isClothing) return;
            target.SetClothing(ItemRules.SlotFor(item.clothingSlot), item);
        }

        void PrepareBuffers()
        {
            int count = renderers != null ? renderers.Length : 0;
            if (savedMaterials.Length == count) return;
            savedMaterials = new Material[count];
            savedBlocks = new MaterialPropertyBlock[count];
            for (int i = 0; i < count; i++) savedBlocks[i] = new MaterialPropertyBlock();
        }

        void LateUpdate()
        {
            if (enemy == null || visual == null || !enemy.IsSpawned) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            animTime += dt;
            spawnAge += dt;
            TrackVelocity(dt);
            ReadState();
            if (flashTimer > 0f)
            {
                flashTimer -= dt;
                if (flashTimer <= 0f) EndFlash();
            }
            if (dead)
            {
                AnimateDeath(dt);
                if (rig != null) rig.TickDead(dt);
                if (behaviour != null) behaviour.TickLook(dt);
                if (hidden) visual.localScale = Vector3.zero;
                return;
            }
            if (hurtTimer > 0f) hurtTimer -= dt;
            hitPunch = Mathf.MoveTowards(hitPunch, 0f, dt * 7f);
            strikePulse = Mathf.MoveTowards(strikePulse, 0f, dt * 4f);
            landPulse = Mathf.MoveTowards(landPulse, 0f, dt * 3f);
            TickToss(dt);
            if (IsFar(dt)) return;
            waited += dt;
            if (IsLively(dt) || waited >= pace)
            {
                float step = waited;
                waited = 0f;
                if (behaviour != null) behaviour.TickLook(step);
                if (model != null) AnimateHumanoid(step);
                else AnimateCreature(step);
                if (rig != null) rig.Tick(step);
                PoseToss();
            }
            ShowStatuses(dt);
            Voice(dt);
        }

        void TrackVelocity(float dt)
        {
            Vector3 position = transform.position;
            if (!hasLastPosition)
            {
                lastPosition = position;
                hasLastPosition = true;
            }
            Vector3 raw = (position - lastPosition) / dt;
            lastPosition = position;
            if (raw.sqrMagnitude > 900f) raw = Vector3.zero;
            velocity = Vector3.Lerp(velocity, raw, 1f - Mathf.Exp(-10f * dt));
        }

        void ReadState()
        {
            byte state = enemy.animState.Value;
            if (state == lastState) return;
            lastState = state;
            switch ((EnemyAnim)state)
            {
                case EnemyAnim.Windup:
                    windingUp = true;
                    windupStart = animTime;
                    if (enemy.isRanged) AimTelegraph();
                    else if (windupGrowl) Sfx.PlayAt(aggroSound, enemy.center, 0.6f, voicePitch * Random.Range(1.05f, 1.15f), 34f);
                    break;
                case EnemyAnim.Attack:
                    if (windingUp && !enemy.isRanged) Strike();
                    windingUp = false;
                    break;
                case EnemyAnim.Dead:
                    if (!dead) BeginDeath();
                    break;
                default:
                    windingUp = false;
                    break;
            }
        }

        void Strike()
        {
            strikePulse = 1f;
            Sfx.PlayAt(attackSound, enemy.center, 0.8f, voicePitch * Random.Range(0.92f, 1.08f));
            if (model != null) model.PlayAction(AvatarAction.Swing);
        }

        public void Lunge()
        {
            strikePulse = 1.6f;
            if (model != null) model.PlayAction(AvatarAction.Swing);
        }

        void AimTelegraph()
        {
            Vector3 muzzle = transform.TransformPoint(enemy.muzzleOffset);
            if (aimVfxPrefab != null) Vfx.Spawn(aimVfxPrefab, muzzle, transform.rotation, 1f, transform);
            EnemyGun gun = enemy.gun;
            Sfx.PlayAt(gun != null ? gun.aimSound : SfxId.ReloadEnd, muzzle, 0.9f, Random.Range(0.95f, 1.05f));
        }

        void AnimateHumanoid(float dt)
        {
            float speed = Flat(velocity).magnitude;
            if (speed > .3f && !windingUp)
            {
                gaitPhase += speed * dt / Mathf.Max(.8f, strideLength);
                int planted = Mathf.FloorToInt(gaitPhase);
                if (planted != gaitStep && LocalWithin(22f))
                    Sfx.PlayAt(Sfx.Footing(transform.position), transform.position, .42f, .94f);
                gaitStep = planted;
            }
            bool aiming = enemy.isRanged && (windingUp || lastState == (byte)EnemyAnim.Attack);
            if (enemy.carriesCalm) CarryGun(aiming);
            if (behaviour == null || !behaviour.DriveModel(dt)) model.Follow(velocity, speed > enemy.moveSpeed * 0.8f, aiming);
            float turn = Mathf.Sin(animTime * 1.7f + noiseSeed);
            visual.localRotation = baseRotation * Quaternion.Euler(strikePulse * 9, aiming ? 0 : turn * 4, windingUp ? -5 : turn * 1.5f);
            visual.localScale = baseScale * SpawnPop();
        }

        bool Holstered(EnemyGun gun) => enemy.carriesCalm && !enemy.hasDrawn && gun.item != null && gun.item.weapon != null && gun.item.weapon.weaponClass == WeaponClass.Pistol;

        void CarryGun(bool aiming)
        {
            if (swap != null)
            {
                model.SetHeldItem(swap);
                model.handOnHolster = model.gunAtRest = false;
                return;
            }
            EnemyGun gun = enemy.gun;
            if (gun == null) return;
            bool holstered = !aiming && Holstered(gun);
            model.SetHeldItem(holstered ? null : gun.item);
            model.handOnHolster = holstered && enemy.isWatching;
            model.gunAtRest = !aiming && !enemy.hasDrawn && !enemy.isWatching;
        }

        public void Enlarge(float scale)
        {
            strideLength *= scale;
            vfxScale *= scale;
            voicePitch *= 0.72f;
            stepShake = Mathf.Max(stepShake, 0.1f);
        }

        public Transform FindPart(string partName)
        {
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].name == partName) return parts[i].bone;
            }
            return null;
        }

        public Vector3 PivotOf(string partName)
        {
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].name == partName) return parts[i].pivot;
            }
            return Vector3.zero;
        }

        public void Pulse(float amount) => strikePulse = Mathf.Max(strikePulse, amount);

        void AnimateCreature(float dt)
        {
            if (frozen)
            {
                lift = 0f;
                gaitWeight = 0f;
                Pose(0f, 0f, 0f, 0f, 0f);
                return;
            }
            float speed = Flat(velocity).magnitude;
            float speed01 = Mathf.Clamp01(speed / Mathf.Max(0.1f, enemy.moveSpeed));
            bool moving = speed > 0.3f && !windingUp;
            if (moving) gaitPhase += speed * dt / Mathf.Max(0.1f, strideLength);
            float targetLift = 0f;
            float stretch = 0f;
            float lean = 0f;
            float roll = 0f;
            float twist = 0f;
            if (moving && (enemy.moveStyle == MoveStyle.Walk || enemy.moveStyle == MoveStyle.Hop || enemy.moveStyle == MoveStyle.Skitter))
            {
                int planted = Mathf.FloorToInt(gaitPhase);
                if (planted != gaitStep && LocalWithin(22f))
                {
                    bool hopping = enemy.moveStyle == MoveStyle.Hop;
                    SfxId stepSound = hopping ? SfxId.StepHop : enemy.moveStyle == MoveStyle.Skitter ? SfxId.StepPaw : Sfx.Footing(transform.position);
                    Sfx.PlayAt(stepSound, transform.position, hopping ? .44f : .34f, Mathf.Clamp(voicePitch, .73f, 1.27f));
                }
                gaitStep = planted;
            }
            float cycle = gaitPhase - Mathf.Floor(gaitPhase);
            float wave = Mathf.Sin(gaitPhase * Mathf.PI);
            float stride = Mathf.Sin(gaitPhase * Mathf.PI * 2f);
            MoveStyle style = enemy.moveStyle;
            switch (style)
            {
                case MoveStyle.Hop:
                    if (moving)
                    {
                        if (cycle < groundFraction)
                        {
                            stretch = -Mathf.Sin(cycle / groundFraction * Mathf.PI) * squash;
                        }
                        else
                        {
                            float air = (cycle - groundFraction) / (1f - groundFraction);
                            targetLift = Mathf.Sin(air * Mathf.PI) * hopHeight;
                            stretch = Mathf.Sin(air * Mathf.PI) * (1f - air) * 1.6f * squash;
                        }
                    }
                    else
                    {
                        stretch = Mathf.Sin(animTime * 3f + noiseSeed) * squash * 0.35f;
                    }
                    break;
                case MoveStyle.Skitter:
                    if (moving)
                    {
                        float bump = Mathf.Abs(wave);
                        targetLift = bump * hopHeight;
                        stretch = (bump - 0.5f) * squash * 0.4f;
                        roll = wave * 7f;
                        twist = (Mathf.PerlinNoise(noiseSeed, animTime * 3f) - 0.5f) * 14f;
                    }
                    else
                    {
                        stretch = Mathf.Sin(animTime * 5f + noiseSeed) * squash * 0.2f;
                    }
                    break;
                case MoveStyle.Stomp:
                    if (moving)
                    {
                        float swing = Mathf.Abs(wave);
                        targetLift = swing * hopHeight;
                        stretch = -(1f - swing) * squash * 0.6f;
                        roll = wave * 5f;
                        Footfall();
                    }
                    else
                    {
                        stretch = Mathf.Sin(animTime * 1.6f + noiseSeed) * squash * 0.25f;
                    }
                    break;
                case MoveStyle.Walk:
                    if (moving)
                    {
                        targetLift = Mathf.Abs(wave) * hopHeight;
                        lean = stride * 5f * speed01;
                        roll = wave * 2.5f;
                    }
                    else
                    {
                        stretch = Mathf.Sin(animTime * 2.4f + noiseSeed) * squash * 0.3f;
                    }
                    break;
                case MoveStyle.Slither:
                    twist = stride * (moving ? 16f : 3f);
                    roll = Mathf.Sin(gaitPhase * Mathf.PI * 2f + 1f) * 4f;
                    if (moving) targetLift = Mathf.Abs(wave) * hopHeight;
                    else stretch = Mathf.Sin(animTime * 2f + noiseSeed) * squash * 0.3f;
                    break;
                default:
                    targetLift = hopHeight + Mathf.Sin(animTime * 2.2f + noiseSeed) * 0.15f;
                    roll = Mathf.Sin(animTime * 1.3f + noiseSeed) * 6f;
                    break;
            }
            lift = moving || style == MoveStyle.Fly ? targetLift : Mathf.MoveTowards(lift, targetLift, dt * 2.5f);
            if (style != MoveStyle.Stomp && style != MoveStyle.Slither) lean += speed01 * 6f;
            if (windingUp)
            {
                float charge = Mathf.Clamp01((animTime - windupStart) / Mathf.Max(0.05f, enemy.attackWindup));
                stretch = -squash * 1.6f * charge;
                lean = windupLean * charge;
                twist += Mathf.Sin(animTime * 40f) * 2f * charge;
            }
            stretch += strikePulse * squash * 1.2f - landPulse * squash;
            lean += strikePulse * strikeLean;
            gaitWeight = Mathf.MoveTowards(gaitWeight, moving ? Mathf.Sqrt(speed01) : 0, dt * 6);
            if (joints.Length > 0)
            {
                // Alternate diagonal pairs. Only the recovering foot lifts, the planted foot counters body bob.
                if (style != MoveStyle.Hop) lift *= .35f;
                float swing = Mathf.Cos(gaitPhase * Mathf.PI) * gaitWeight;
                twist += swing * 4;
                foreach (var joint in joints)
                {
                    if (joint.sweep > 0f)
                    {
                        float side = Mathf.Sign(joint.pivot.x);
                        float raise = Mathf.Max(0f, wave * joint.phase) * gaitWeight;
                        joint.bone.localRotation = Quaternion.Euler(0f, -side * swing * joint.phase * joint.sweep, side * raise * 24f);
                        joint.bone.localPosition = joint.pivot + Vector3.down * lift;
                        continue;
                    }
                    float length = joint.pivot.y;
                    float reach = joint.arm ? 21 : style == MoveStyle.Skitter ? 19 : 30;
                    float angle = swing * joint.phase * reach;
                    if (joint.arm) angle += 42 * strikePulse - (windingUp ? 18 : 0);
                    float step = Mathf.Max(0, wave * joint.phase) * length * .22f * gaitWeight;
                    joint.bone.localRotation = Quaternion.Euler(angle, 0, 0);
                    joint.bone.localPosition = joint.pivot + Vector3.up * (joint.arm ? 0 : step - lift - length * (1 - Mathf.Cos(angle * Mathf.Deg2Rad)));
                }
            }
            Pose(lift, stretch, lean, roll, twist);
        }

        void Pose(float offset, float stretch, float lean, float roll, float twist)
        {
            float pop = hidden ? 0f : SpawnPop();
            float scaleY = (1f + stretch) * (1f - hitPunch * 0.14f);
            float scaleXZ = (1f - stretch * 0.5f) * (1f + hitPunch * 0.18f);
            visual.localPosition = basePosition + poseOffset + Vector3.up * offset;
            visual.localRotation = baseRotation * poseTilt * Quaternion.Euler(lean, twist, roll);
            visual.localScale = Vector3.Scale(new Vector3(baseScale.x * scaleXZ, baseScale.y * scaleY, baseScale.z * scaleXZ), poseScale) * pop;
        }

        void Footfall()
        {
            int step = Mathf.FloorToInt(gaitPhase);
            if (step == gaitStep) return;
            gaitStep = step;
            landPulse = 1f;
            float reach = 8f + enemy.radius * 4f;
            if (stepShake > 0f) ShakeNear(stepShake, reach);
            Sfx.PlayAt(stepSound, transform.position, Mathf.Clamp01(0.45f + stepShake * 2f), Mathf.Clamp(0.75f + voicePitch * 0.25f, 0.8f, 1.15f), Mathf.Clamp(18f + enemy.radius * 8f, 22f, 40f));
            if (!LocalWithin(reach * 1.8f)) return;
            if (stepVfxPrefab != null) Vfx.Spawn(stepVfxPrefab, transform.position, Quaternion.identity, vfxScale);
        }

        void BeginDeath()
        {
            dead = true;
            toss.End();
            deathAge = 0f;
            windingUp = false;
            if (model != null) model.SetDead(true);
        }

        void AnimateDeath(float dt)
        {
            deathAge += dt;
            float fall = Mathf.Clamp01(deathAge / 0.35f);
            float eased = 1f - (1f - fall) * (1f - fall);
            float sink = Mathf.Clamp01((deathAge - 0.75f - enemy.corpseTime) / 0.65f);
            float drop = sink * sink * Mathf.Max(0.5f, enemy.height) * 0.9f;
            if (ownDeath)
            {
                visual.localPosition = basePosition + poseOffset + Vector3.down * drop;
                visual.localRotation = baseRotation * poseTilt;
                visual.localScale = Vector3.Scale(baseScale, poseScale);
                return;
            }
            Vector3 restScale = rig != null ? baseScale * rig.size : baseScale;
            if (model != null)
            {
                model.Animate(Vector3.zero, true, false, false, false, 0f, dt);
                visual.localPosition = basePosition + Vector3.down * drop;
                return;
            }
            if (enemy.moveStyle == MoveStyle.Fly)
            {
                if (fallen <= 0f) fallen = 0.001f;
                float gap = Mathf.Max(0f, transform.position.y + poseOffset.y - Floor(transform.position));
                fallSpeed += 22f * dt;
                fallen = Mathf.Min(gap + 0.001f, fallen + fallSpeed * dt);
                bool down = fallen >= gap;
                visual.localPosition = basePosition + poseOffset + Vector3.down * (fallen + drop);
                if (!down) visual.localRotation = baseRotation * Quaternion.Euler(deathAge * 420f, 0f, 160f * deathSide * eased);
                visual.localScale = Vector3.Scale(baseScale, poseScale);
                return;
            }
            if (enemy.moveStyle == MoveStyle.Hop && (rig == null || !rig.topples))
            {
                visual.localPosition = basePosition + Vector3.down * drop;
                visual.localRotation = baseRotation;
                visual.localScale = new Vector3(restScale.x * (1f + 0.4f * eased), restScale.y * (1f - 0.75f * eased), restScale.z * (1f + 0.4f * eased));
                return;
            }
            float rest = rig != null && rig.fallLift != 0f ? rig.fallLift * rig.size : enemy.radius * 0.25f;
            visual.localPosition = basePosition + Vector3.up * (rest * eased) + Vector3.down * drop;
            visual.localRotation = baseRotation * (rig != null ? rig.Fallen(eased, deathSide) : Quaternion.Euler(0f, 0f, 90f * deathSide * eased));
            visual.localScale = restScale;
        }

        static float Floor(Vector3 position)
        {
            if (Physics.Raycast(position + Vector3.up * 0.3f, Vector3.down, out RaycastHit hit, 30f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return hit.point.y;
            return position.y;
        }

        public void PlayHit(Vector3 point, Vector3 direction, bool critical, bool melee)
        {
            if (dead || enemy == null) return;
            Flash();
            hitPunch = Mathf.Clamp01(0.9f / Mathf.Max(0.1f, enemy.radius));
            hitDirection = direction;
            if (rig != null) rig.Kick(direction, 5f);
            if (!melee)
            {
                Vector3 at = HitPoint(point);
                Quaternion facing = direction.sqrMagnitude > .001f ? Quaternion.LookRotation(-direction) : Quaternion.identity;
                if (hitVfxPrefab != null) Vfx.Spawn(hitVfxPrefab, at, facing, vfxScale);
                HitSound(at, critical);
            }
            if (model == null || hurtTimer > 0f) return;
            hurtTimer = 0.35f;
            model.PlayAction(AvatarAction.Hurt);
        }

        public void PlayDeath(Vector3 point, Vector3 direction)
        {
            if (enemy == null) return;
            Flash();
            if (deathVfxPrefab != null) Vfx.Spawn(deathVfxPrefab, point, Quaternion.identity, vfxScale);
            Sfx.PlayAt(DeathSound(), point, 1f, voicePitch * Random.Range(0.9f, 1.1f));
            if (deathShake > 0f) ShakeNear(deathShake, 12f + enemy.radius * 6f);
            deathSide = Vector3.Dot(direction, transform.right) >= 0f ? -1f : 1f;
            deathDirection = direction;
            if (!dead) BeginDeath();
        }

        SfxId DeathSound()
        {
            if (deathSound != SfxId.Kill) return deathSound;
            if (enemy.moveStyle == MoveStyle.Hop) return SfxId.KillGoo;
            return voiceSound == SfxId.BugChitter || attackSound == SfxId.Sting ? SfxId.KillBug : SfxId.KillFlesh;
        }

        public void PlayMuzzle()
        {
            if (dead || enemy == null) return;
            if (model != null) model.PlayAction(AvatarAction.Fire);
            else strikePulse = Mathf.Max(strikePulse, 0.5f);
        }

        public void PlayAggro()
        {
            if (dead || muted || enemy == null) return;
            voiceTimer = Mathf.Max(voiceTimer, voiceInterval);
            Sfx.PlayAt(aggroSound, enemy.center, 0.9f, voicePitch * Random.Range(0.95f, 1.08f));
            if (rig != null) rig.Call(0.9f);
            strikePulse = Mathf.Max(strikePulse, 0.35f);
        }

        public void PlayVanish()
        {
            if (enemy == null) return;
            if (vanishVfxPrefab != null) Vfx.Spawn(vanishVfxPrefab, enemy.center, Quaternion.identity, vfxScale);
            Sfx.PlayAt(SfxId.Whoosh, enemy.center, 0.6f, 0.8f);
            if (!dead) BeginDeath();
        }

        public void PlayStatusHit(byte effect)
        {
            if (effect == 0 || Time.time - lastStatusNotify < statusNotifyInterval) return;
            lastStatusNotify = Time.time;
            if (effect == 1) GameEvents.Notify("Você foi envenenado!", Palette.ColorOf(Swatch.Poison));
            else GameEvents.Notify("Você está congelando!", Palette.ColorOf(Swatch.Frost));
        }

        void ShowStatuses(float dt)
        {
            byte flags = enemy.statusFlags.Value;
            if (flags == 0) return;
            statusTimer -= dt;
            if (statusTimer > 0f) return;
            statusTimer = 0.35f;
            Vector3 point = enemy.center + Random.insideUnitSphere * (enemy.radius * 0.7f);
            if ((flags & 2) != 0 && poisonVfxPrefab != null) Vfx.Spawn(poisonVfxPrefab, point, Quaternion.identity, vfxScale);
            if ((flags & 5) != 0 && frostVfxPrefab != null) Vfx.Spawn(frostVfxPrefab, point, Quaternion.identity, vfxScale);
        }

        void Voice(float dt)
        {
            if (!idleVoice || muted) return;
            voiceTimer -= dt;
            if (voiceTimer > 0f) return;
            voiceTimer = voiceInterval * Random.Range(0.7f, 1.6f);
            Sfx.PlayAt(voiceSound, enemy.center, 0.6f, voicePitch * Random.Range(0.9f, 1.1f), 28f);
            if (rig != null) rig.Call(rig.callSeconds);
        }

        void Flash()
        {
            if (flashMaterial == null || renderers == null || renderers.Length == 0) return;
            if (!flashing) BeginFlash();
            flashTimer = flashDuration;
        }

        void BeginFlash()
        {
            if (impactBlock == null)
            {
                impactBlock = new MaterialPropertyBlock();
                impactBlock.SetColor(baseColorId, new Color(1.22f, .86f, .78f));
            }
            PrepareBuffers();
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer target = renderers[i];
                if (target == null) continue;
                savedMaterials[i] = target.sharedMaterial;
                target.GetPropertyBlock(savedBlocks[i]);
                // The flash keeps the creature's palette so its face remains readable.
                Texture palette = savedMaterials[i] != null ? savedMaterials[i].mainTexture : null;
                impactBlock.SetTexture("_BaseMap", palette != null ? palette : Texture2D.whiteTexture);
                target.sharedMaterial = flashMaterial;
                target.SetPropertyBlock(impactBlock);
            }
            flashing = true;
        }

        void EndFlash()
        {
            flashTimer = 0f;
            if (!flashing) return;
            flashing = false;
            int count = Mathf.Min(renderers.Length, savedMaterials.Length);
            for (int i = 0; i < count; i++)
            {
                Renderer target = renderers[i];
                if (target == null) continue;
                target.sharedMaterial = savedMaterials[i];
                target.SetPropertyBlock(savedBlocks[i]);
                savedMaterials[i] = null;
            }
        }

        void HitSound(Vector3 point, bool critical)
        {
            float now = Time.time;
            if (critical)
            {
                if (now < lastHeadshotSoundTime) lastHeadshotSoundTime = -1f;
                if (now - lastHeadshotSoundTime < hitSoundInterval) return;
                lastHeadshotSoundTime = now;
                Sfx.PlayAt(SfxId.Headshot, point, 0.9f, Random.Range(0.95f, 1.05f));
                return;
            }
            if (now < lastHitSoundTime) lastHitSoundTime = -1f;
            if (now - lastHitSoundTime < hitSoundInterval) return;
            lastHitSoundTime = now;
            Sfx.PlayAt(SfxId.Hit, point, 0.6f, Random.Range(0.92f, 1.08f));
        }

        Vector3 HitPoint(Vector3 point)
        {
            Vector3 body = enemy.center;
            float reach = enemy.radius + enemy.height;
            return (point - body).sqrMagnitude <= reach * reach ? point : body;
        }

        float SpawnPop()
        {
            if (spawnAge >= spawnPopDuration) return 1f;
            float t = Mathf.Clamp01(spawnAge / spawnPopDuration) - 1f;
            return Mathf.Max(0.05f, 1f + 2.70158f * t * t * t + 1.70158f * t * t);
        }

        bool IsFar(float dt)
        {
            farTimer -= dt;
            if (farTimer > 0f) return far;
            farTimer = 0.5f;
            far = !Watched(farDistance, false);
            pace = far || Watched(paceDistance, false) ? 0f : Watched(slowDistance, false) ? paceInterval : slowInterval;
            return far;
        }

        bool IsLively(float dt)
        {
            bool busy = model != null || windingUp || lastState == (byte)EnemyAnim.Attack || strikePulse > 0f || hitPunch > 0f || toss.active || spawnAge < spawnPopDuration || behaviour != null && !behaviour.isSettled || Zoomed();
            calmTime = busy ? 0f : calmTime + dt;
            return calmTime < calmDelay + noiseSeed * 0.001f;
        }

        static bool Zoomed()
        {
            if (zoomFrame == Time.frameCount) return zoomed;
            zoomFrame = Time.frameCount;
            Camera view = HudProjection.LocalCamera();
            zoomed = view != null && view.fieldOfView < zoomedView;
            return zoomed;
        }

        public bool Watched(float range, bool guestsOnly)
        {
            if (enemy == null || !enemy.IsServer) return !guestsOnly && LocalWithin(range);
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || guestsOnly && player.isLocal) continue;
                if ((player.transform.position - transform.position).sqrMagnitude <= range * range) return true;
            }
            return false;
        }

        bool LocalWithin(float range)
        {
            PlayerAgent local = Game.localPlayer;
            return local != null && (local.transform.position - transform.position).sqrMagnitude <= range * range;
        }

        void ShakeNear(float amount, float range)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.cameraRig == null || range <= 0f) return;
            float distance = Vector3.Distance(local.transform.position, transform.position);
            if (distance >= range) return;
            local.cameraRig.AddShake(amount * (1f - distance / range));
        }

        static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);
    }
}
