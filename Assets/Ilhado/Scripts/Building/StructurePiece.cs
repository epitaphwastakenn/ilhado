using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class StructurePiece : NetworkBehaviour, IDamageable
    {
        const float popDuration = 0.3f;
        const float wobbleDuration = 0.24f;
        const float crumbleDuration = 0.34f;
        const float despawnDelay = 0.45f;

        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");

        public string pieceId;
        public PieceKind kind;
        public BuildTier tier;
        public float maxHealth = 400f;
        public Vector3 boundsCenter = new Vector3(0f, 1.5f, 0f);
        public Vector3 boundsSize = new Vector3(3f, 3f, 0.3f);
        public Transform visual;
        public Transform[] stilts = new Transform[0];
        public Renderer[] renderers = new Renderer[0];
        public Collider[] colliders = new Collider[0];
        public GameObject[] posts = new GameObject[0];
        public GameObject debrisPrefab;
        public GameObject placeFxPrefab;
        public GameObject repairFxPrefab;
        public float repairFraction = 0.15f;
        public int repairCost = 2;
        public float repairDelay = 8f;

        public NetworkVariable<float> health = new NetworkVariable<float>(400f);
        public NetworkVariable<FixedString32Bytes> ownerName = new NetworkVariable<FixedString32Bytes>();
        public NetworkVariable<int> groupId = new NetworkVariable<int>();

        MaterialPropertyBlock block;
        Color[] tints = new Color[0];
        BuildPiece cachedDefinition;
        bool definitionResolved;
        string ownerText = "";
        bool destroyed;
        bool registered;
        bool stiltsFitted;
        float despawnTime;
        float lastDamageTime = -1000f;
        float lastHitTime = -1000f;
        float lastNotifyTime = -1000f;
        float popStart = -1f;
        float wobbleStart = -1f;
        float wobbleAmount;
        float crumbleStart = -1f;
        Vector3 crumbleTilt;
        float shade = 1f;
        float highlight;
        Vector3 visualPosition;
        Quaternion visualRotation = Quaternion.identity;
        Vector3 visualScale = Vector3.one;
        Vector3 leftPost;
        Vector3 rightPost;

        public Vector3 place { get; private set; }
        public Quaternion facing { get; private set; } = Quaternion.identity;
        public float facingYaw { get; private set; }
        public bool isAlive => !destroyed && health.Value > 0f;
        public bool isDestroyed => destroyed;
        public bool slanted => kind == PieceKind.DiagonalWall || BuildText.IsWallLike(kind) && boundsSize.x > BuildingSystem.cellSize + 0.5f;
        public float health01 => maxHealth > 0f ? Mathf.Clamp01(health.Value / fullHealth) : 0f;
        public string ownerDisplayName => ownerText;
        public float secondsSinceDamage => Time.time - lastDamageTime;
        public float secondsSinceHit => Time.time - lastHitTime;
        public Vector3 center => transform.TransformPoint(boundsCenter);
        public Door door { get; private set; }
        public StorageBox storage { get; private set; }
        public Bed bed { get; private set; }
        public ClaimFlag flag { get; private set; }
        public BaseLight lamp { get; private set; }
        public Furniture furniture { get; private set; }
        public DefenseDevice device { get; private set; }
        public FarmPart farm { get; private set; }

        public BuildPiece definition
        {
            get
            {
                if (definitionResolved) return cachedDefinition;
                BuildCatalog catalog = Game.building != null ? Game.building.catalog : null;
                if (catalog == null) return null;
                cachedDefinition = catalog.Find(pieceId);
                definitionResolved = true;
                return cachedDefinition;
            }
        }

        public string displayName
        {
            get
            {
                BuildPiece piece = definition;
                if (piece != null && !string.IsNullOrEmpty(piece.displayName)) return piece.displayName;
                return BuildText.KindName(kind);
            }
        }

        public static bool TryGetAimed(Ray ray, out StructurePiece piece) => TryGetAimed(ray, 40f, out piece);

        public static bool TryGetAimed(Ray ray, float maxDistance, out StructurePiece piece)
        {
            piece = null;
            if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance, Layers.cameraBlockMask, QueryTriggerInteraction.Ignore)) return false;
            if (hit.collider == null || hit.collider.gameObject.layer != Layers.structure) return false;
            piece = hit.collider.GetComponentInParent<StructurePiece>();
            if (piece != null && piece.isAlive && piece.IsSpawned) return true;
            piece = null;
            return false;
        }

        void Awake()
        {
            door = GetComponent<Door>();
            storage = GetComponent<StorageBox>();
            bed = GetComponent<Bed>();
            flag = GetComponent<ClaimFlag>();
            lamp = GetComponent<BaseLight>();
            furniture = GetComponent<Furniture>();
            device = GetComponent<DefenseDevice>();
            farm = GetComponent<FarmPart>();
            if (renderers == null || renderers.Length == 0) renderers = GetComponentsInChildren<Renderer>(true);
            if (colliders == null || colliders.Length == 0) colliders = GetComponentsInChildren<Collider>(true);
            tints = new Color[renderers.Length];
            for (int i = 0; i < tints.Length; i++) tints[i] = Color.white;
            if (visual != null)
            {
                visualPosition = visual.localPosition;
                visualRotation = visual.localRotation;
                visualScale = visual.localScale;
            }
        }

        void NotePlace()
        {
            place = transform.position;
            facing = transform.rotation;
            facingYaw = facing.eulerAngles.y;
            Vector3 reach = facing * Vector3.right;
            leftPost = place + reach * -BuildingSystem.EndOf(this);
            rightPost = place + reach * BuildingSystem.EndOf(this);
        }

        public override void OnNetworkSpawn()
        {
            NotePlace();
            health.OnValueChanged += OnHealthChanged;
            ownerName.OnValueChanged += OnOwnerChanged;
            ownerText = ownerName.Value.ToString();
            definitionResolved = false;
            WatchLevel();
            if (Game.building != null)
            {
                Game.building.Register(this);
                registered = true;
            }
            TryFitStilts();
            UpdateShade(true);
        }

        public override void OnNetworkDespawn()
        {
            health.OnValueChanged -= OnHealthChanged;
            ownerName.OnValueChanged -= OnOwnerChanged;
            ForgetLevel();
            if (registered && Game.building != null) Game.building.Unregister(this);
            registered = false;
        }

        public override void OnDestroy()
        {
            if (registered && Game.building != null) Game.building.Unregister(this);
            registered = false;
            base.OnDestroy();
        }

        void Update()
        {
            if (!stiltsFitted) TryFitStilts();
            if (popStart >= 0f || wobbleStart >= 0f || crumbleStart >= 0f) AnimateVisual();
            if (destroyed && IsServer && IsSpawned && Time.time >= despawnTime) NetworkObject.Despawn(true);
            if (stiltsFitted && !destroyed && popStart < 0f && wobbleStart < 0f && crumbleStart < 0f) enabled = false;
        }

        void Stir()
        {
            if (!enabled) enabled = true;
        }

        public void ServerSetup(string owner, int group, float startHealth, int startLevel = 0)
        {
            ownerName.Value = BuildingSystem.ToFixed32(owner);
            ownerText = string.IsNullOrEmpty(owner) ? "" : owner;
            groupId.Value = group;
            level.Value = (byte)(hasLevels ? Mathf.Clamp(startLevel, 0, maxLevel) : 0);
            health.Value = Mathf.Clamp(startHealth, 1f, Mathf.Max(1f, fullHealth));
        }

        public void ApplyDamage(DamageInfo info)
        {
            if (!IsServer || !isAlive) return;
            float amount = device != null ? Defenses.StructureDamage(tier, info) : lamp != null && info.source == DamageSource.Bullet ? info.amount : BuildingSystem.DamageTo(tier, info);
            if (amount <= 0f) return;
            if (!info.fromPlayer || !BuildingSystem.SameName(ownerText, NameOf(info.attackerClientId))) lastDamageTime = Time.time;
            float next = health.Value - amount;
            if (next <= 0f)
            {
                ServerDestroy(false);
                return;
            }
            health.Value = next;
        }

        public void Lean(Quaternion tilt)
        {
            if (visual == null) return;
            visualRotation = tilt;
            visual.localRotation = tilt;
        }

        public void ServerWear(float amount)
        {
            if (!IsServer || !isAlive || amount <= 0f) return;
            if (health.Value <= amount) ServerDestroy(false);
            else health.Value -= amount;
        }

        static string NameOf(ulong clientId)
        {
            PlayerAgent player = Game.FindPlayer(clientId);
            return player != null ? player.displayName : null;
        }

        public Vector3 PostPosition(int end) => end == 0 ? leftPost : rightPost;

        public void SetPostSize(int end, float size)
        {
            if (posts == null || end >= posts.Length || posts[end] == null) return;
            bool visible = size > 0f;
            if (visible) posts[end].transform.localScale = new Vector3(size, 1f, size);
            if (posts[end].activeSelf != visible) posts[end].SetActive(visible);
        }

        public void ServerDestroy(bool collapse)
        {
            if (!IsServer || destroyed) return;
            destroyed = true;
            Stir();
            despawnTime = Time.time + despawnDelay;
            health.Value = 0f;
            SetCollidersEnabled(false);
            if (TryGetComponent(out CookSpot kitchen)) kitchen.ServerDrop();
            if (storage != null) storage.ServerDropContents(collapse);
            else if (collapse) ServerDropSelf();
            DestroyedFxRpc(collapse);
            if (Game.building != null) Game.building.ServerOnDestroyed(this);
        }

        public bool ServerRepair(PlayerAgent player)
        {
            if (!IsServer || !isAlive || player == null || !player.isAlive) return false;
            if (health.Value >= fullHealth - 0.5f) return false;
            if (!BuildingSystem.IsAlly(this, player))
            {
                NotifyPlayer(player, "Só o dono ou aliados podem reparar isto");
                return false;
            }
            if (Time.time - lastDamageTime < repairDelay)
            {
                NotifyPlayer(player, "Sob ataque! Espere alguns segundos para reparar");
                return false;
            }
            ItemDatabase items = Game.items;
            PlayerInventory inventory = player.inventory;
            if (items == null || inventory == null) return false;
            ushort material = items.IndexOf(BuildText.MaterialId(tier));
            if (material == 0) return false;
            if (inventory.ServerCount(material) < repairPrice)
            {
                ItemDefinition definitionOfMaterial = items.Get(material);
                string materialName = definitionOfMaterial != null ? definitionOfMaterial.displayName.ToLowerInvariant() : BuildText.MaterialId(tier);
                NotifyPlayer(player, "Precisa de " + repairPrice + " " + materialName + " para reparar");
                return false;
            }
            if (!inventory.ServerConsume(material, repairPrice)) return false;
            health.Value = Mathf.Min(fullHealth, health.Value + fullHealth * repairFraction);
            RepairedFxRpc();
            return true;
        }

        void ServerDropSelf()
        {
            BuildPiece piece = definition;
            ushort item = kind == PieceKind.Placeable && piece != null && Game.items != null ? Game.items.IndexOf(piece.item) : (ushort)0;
            if (item != 0) WorldItem.ServerSpawn(new ItemStack(item, 1), transform.position + Vector3.down * 0.4f);
        }

        public void ServerPlayPlaced() => PlacedFxRpc();

        public void SetRendererTint(Renderer target, Color tint)
        {
            if (target == null || renderers == null) return;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != target) continue;
                if (i < tints.Length) tints[i] = tint;
            }
            RefreshTints();
        }

        public void SetHighlight(float gain)
        {
            gain = gain > 0.001f ? gain : 0f;
            if (gain == highlight) return;
            highlight = gain;
            RefreshTints();
        }

        public bool Owns(Collider candidate)
        {
            if (candidate == null || colliders == null) return false;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i] == candidate) return true;
            }
            return false;
        }

        void NotifyPlayer(PlayerAgent player, string text)
        {
            if (Time.time - lastNotifyTime < 1.2f) return;
            lastNotifyTime = Time.time;
            if (Game.chat != null) Game.chat.ServerNotify(player.OwnerClientId, text, UiTheme.bad);
        }

        [Rpc(SendTo.ClientsAndHost)]
        void PlacedFxRpc()
        {
            if (destroyed) return;
            popStart = Time.time;
            popFrom = placePop;
            Stir();
            if (placeFxPrefab != null) Vfx.Spawn(placeFxPrefab, transform.position, transform.rotation);
            Sfx.PlayAt(SfxId.BuildPlace, center, 0.9f, TierPitch());
        }

        [Rpc(SendTo.ClientsAndHost)]
        void RepairedFxRpc()
        {
            if (destroyed) return;
            wobbleStart = Time.time;
            wobbleAmount = 0.35f;
            Stir();
            if (repairFxPrefab != null) Vfx.Spawn(repairFxPrefab, center, transform.rotation);
            Sfx.PlayAt(SfxId.HammerHit, center, 0.8f, 1.1f);
        }

        [Rpc(SendTo.ClientsAndHost)]
        void DestroyedFxRpc(bool collapse)
        {
            destroyed = true;
            Stir();
            SetCollidersEnabled(false);
            if (Game.building != null) Game.building.RefreshAround(this);
            popStart = -1f;
            wobbleStart = -1f;
            crumbleStart = Time.time;
            crumbleTilt = new Vector3(Random.Range(-14f, 14f), Random.Range(-6f, 6f), Random.Range(-14f, 14f));
            if (debris != null) Vfx.Spawn(debris, transform.position, transform.rotation);
            Vector3 middle = center;
            Sfx.PlayAt(BreakSound(), middle, collapse ? 0.75f : 1f, collapse ? 0.92f : 1f);
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.cameraRig == null) return;
            float distance = Vector3.Distance(local.transform.position, middle);
            if (distance < 16f) local.cameraRig.AddShake(Mathf.Lerp(0.45f, 0.05f, distance / 16f) * (kind == PieceKind.Placeable ? 0.5f : 1f));
        }

        SfxId BreakSound() => tier == BuildTier.Metal ? SfxId.BreakMetal : tier == BuildTier.Wood ? SfxId.BuildBreak : SfxId.BreakStone;

        void OnHealthChanged(float previous, float current)
        {
            if (current < previous - 0.01f && current > 0f && !destroyed)
            {
                lastHitTime = Time.time;
                if (Game.building != null) Game.building.NoteHit();
                wobbleStart = Time.time;
                wobbleAmount = Mathf.Clamp((previous - current) / Mathf.Max(1f, fullHealth) * 6f, 0.25f, 1f);
                Stir();
            }
            UpdateShade(false);
        }

        void OnOwnerChanged(FixedString32Bytes previous, FixedString32Bytes current)
        {
            ownerText = current.ToString();
        }

        void TryFitStilts()
        {
            if (stilts == null || stilts.Length == 0)
            {
                stiltsFitted = true;
                return;
            }
            if (!Game.worldReady) return;
            BuildingSystem.FitStilts(stilts);
            stiltsFitted = true;
            if (Game.building != null) Game.building.MarkPhysicsDirty();
        }

        void AnimateVisual()
        {
            float now = Time.time;
            if (visual == null)
            {
                popStart = -1f;
                wobbleStart = -1f;
                if (crumbleStart < 0f || now - crumbleStart < crumbleDuration) return;
                crumbleStart = -1f;
                HideRenderers();
                return;
            }
            Vector3 position = visualPosition;
            Quaternion rotation = visualRotation;
            Vector3 scale = visualScale;
            if (crumbleStart >= 0f)
            {
                float t = (now - crumbleStart) / crumbleDuration;
                if (t >= 1f)
                {
                    crumbleStart = -1f;
                    HideRenderers();
                }
                else
                {
                    float ease = t * t;
                    position += Vector3.down * (ease * Mathf.Max(0.4f, boundsSize.y * 0.35f));
                    rotation = Quaternion.Euler(crumbleTilt * ease) * rotation;
                    scale *= 1f - 0.22f * ease;
                }
            }
            else
            {
                if (popStart >= 0f)
                {
                    float t = (now - popStart) / popDuration;
                    if (t >= 1f) popStart = -1f;
                    else scale *= Mathf.LerpUnclamped(popFrom, 1f, EaseOutBack(t));
                }
                if (wobbleStart >= 0f)
                {
                    float t = (now - wobbleStart) / wobbleDuration;
                    if (t >= 1f)
                    {
                        wobbleStart = -1f;
                    }
                    else
                    {
                        float decay = (1f - t) * (1f - t) * wobbleAmount;
                        float wave = Mathf.Sin(t * 42f) * decay;
                        position += new Vector3(wave * 0.05f, 0f, wave * 0.035f);
                        rotation = Quaternion.Euler(wave * 1.3f, 0f, -wave * 1.6f) * rotation;
                    }
                }
            }
            visual.localPosition = position;
            visual.localRotation = rotation;
            visual.localScale = scale;
            if (Game.building != null) Game.building.MarkPhysicsDirty();
        }

        static float EaseOutBack(float t)
        {
            const float overshoot = 1.9f;
            float x = t - 1f;
            return 1f + (overshoot + 1f) * x * x * x + overshoot * x * x;
        }

        void HideRenderers()
        {
            if (renderers == null) return;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null) renderers[i].enabled = false;
            }
        }

        void SetCollidersEnabled(bool value)
        {
            if (colliders == null) return;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i] != null) colliders[i].enabled = value;
            }
            if (Game.building != null) Game.building.MarkPhysicsDirty();
        }

        void UpdateShade(bool force)
        {
            float target = Mathf.Lerp(0.5f, 1f, health01);
            if (health01 >= 0.999f) target = 1f;
            if (!force && Mathf.Abs(target - shade) < 0.015f) return;
            shade = target;
            RefreshTints();
        }

        void RefreshTints()
        {
            if (renderers == null) return;
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer target = renderers[i];
                if (target == null) continue;
                Color tint = i < tints.Length ? tints[i] : Color.white;
                tint.r *= shade * (1f + highlight);
                tint.g *= shade * (1f + highlight * 0.92f);
                tint.b *= shade * (1f + highlight * 0.7f);
                tint.a = 1f;
                if (highlight <= 0f && tint.r >= 0.999f && tint.g >= 0.999f && tint.b >= 0.999f)
                {
                    target.SetPropertyBlock(null);
                    continue;
                }
                if (block == null) block = new MaterialPropertyBlock();
                block.SetColor(baseColorId, tint);
                target.SetPropertyBlock(block);
            }
        }

        float TierPitch()
        {
            switch (tier)
            {
                case BuildTier.Stone: return 0.85f;
                case BuildTier.Metal: return 1.12f - level.Value * 0.13f;
                default: return 1f;
            }
        }
    }
}
