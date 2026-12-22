using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class StructureSave
    {
        public string pieceId;
        public Vector3 position;
        public Quaternion rotation = Quaternion.identity;
        public float health;
        public string ownerName;
        public int groupId;
        public bool doorOpen;
        public InventorySave storage;
        public string bedOwner;
        public Vector3 scale = Vector3.one;
        public int lockKind;
        public string lockOwner;
        public int lockGroup;
        public bool lockShared;
        public string lockCode;
        public List<string> lockUsers = new List<string>();
        public int level;
        public float healthMax;
        public List<int> trees = new List<int>();
        public bool lightOff;
    }

    [DefaultExecutionOrder(-50)]
    public partial class BuildingSystem : MonoBehaviour
    {
        public const float cellSize = 3f;
        public const float halfCell = 1.5f;
        public const float wallHeight = 3f;
        public const float wallThickness = 0.3f;
        public const float floorThickness = 0.2f;
        public const float storeyHeight = wallHeight + floorThickness;
        public const float foundationThickness = 0.6f;
        public const float wallHalfLength = halfCell + wallThickness * 0.5f - 0.002f;
        public const float doorWidth = 1.2f;
        public const float doorHeight = 2.2f;
        public const float windowWidth = 1f;
        public const float windowBottom = 1.2f;
        public const float windowTop = 2f;

        const float hashCell = 6f;
        const float positionTolerance = 0.15f;
        const float heightTolerance = 0.15f;
        const float foundationSnapRadius = 2.4f;
        const float terrainColliderSize = 40f;
        const float enemyWoodShare = 1f / 3f;
        const float axeWoodDamage = 2f;
        const float pickaxeStoneDamage = 1f;
        const float wallTopAimDepth = 1.6f;
        const float minimumOpening = 0.75f;
        const float maximumOpening = 1.6f;

        static readonly Vector3[] edgeDirections = { Vector3.forward, Vector3.right, Vector3.back, Vector3.left };

        struct CollapseCheck
        {
            public Vector3 position;
            public bool doorway;
            public float height;
            public float time;
        }

        struct SnapCandidate
        {
            public float score;
            public Vector3 position;
            public Quaternion rotation;
        }

        public BuildCatalog fallbackCatalog;
        public float buildRange = 7f;
        public float serverRangeTolerance = 1.5f;
        public float snapRayLength = 14f;
        public float maxStiltLength = 5f;
        public int maxFlagsPerPlayer = 2;
        public int maxStructures = 2500;
        public float collapseDelay = 0.16f;
        public float bossArenaMargin = 12f;
        public float refundFraction = 0.5f;
        public float demolishLockSeconds = 30f;
        public float groupSyncInterval = 2f;

        readonly List<StructurePiece> pieces = new List<StructurePiece>();
        readonly List<ClaimFlag> flags = new List<ClaimFlag>();
        readonly List<Bed> beds = new List<Bed>();
        readonly Dictionary<long, List<StructurePiece>> hash = new Dictionary<long, List<StructurePiece>>();
        readonly Dictionary<StructurePiece, long> hashKeys = new Dictionary<StructurePiece, long>();
        readonly Dictionary<BuildPiece, StructurePiece> templates = new Dictionary<BuildPiece, StructurePiece>();
        readonly Dictionary<ItemDefinition, string> missingTexts = new Dictionary<ItemDefinition, string>();
        readonly List<StructurePiece> nearby = new List<StructurePiece>();
        readonly List<StructurePiece> supportScratch = new List<StructurePiece>();
        readonly List<StructurePiece> adjacentScratch = new List<StructurePiece>();
        readonly List<StructurePiece> collapseScratch = new List<StructurePiece>();
        readonly List<StructurePiece> postScratch = new List<StructurePiece>();
        readonly List<CollapseCheck> collapseQueue = new List<CollapseCheck>();
        readonly List<CollapseCheck> dueChecks = new List<CollapseCheck>();
        readonly Collider[] overlapBuffer = new Collider[160];
        readonly RaycastHit[] rayBuffer = new RaycastHit[16];
        bool physicsDirty;
        float groupSyncTimer;
        GroupManager watchedGroups;
        string flagLimitText;
        int flagLimitValue;
        bool freePlacement;

        public BuildCatalog catalog => Game.data != null && Game.data.buildCatalog != null ? Game.data.buildCatalog : fallbackCatalog;
        public IReadOnlyList<StructurePiece> structures => pieces;
        public IReadOnlyList<ClaimFlag> claimFlags => flags;
        public IReadOnlyList<Bed> allBeds => beds;
        public int count => pieces.Count;

        void Awake()
        {
            Game.building = this;
        }

        void Start()
        {
            WatchSave(true);
            if (GetComponentInChildren<ClaimBorder>(true) == null) NewChild("Territorios").AddComponent<ClaimBorder>();
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null || GetComponentInChildren<StructureHealthBar>(true) != null) return;
            NewChild("BarraDeEstrutura").AddComponent<StructureHealthBar>();
        }

        GameObject NewChild(string childName)
        {
            var holder = new GameObject(childName);
            holder.transform.SetParent(transform, false);
            return holder;
        }

        void OnEnable()
        {
            GameEvents.sessionEnded += OnSessionEnded;
        }

        void OnDisable()
        {
            GameEvents.sessionEnded -= OnSessionEnded;
            WatchGroups(null);
        }

        void OnDestroy()
        {
            WatchSave(false);
            if (Game.building == this) Game.building = null;
        }

        void Update()
        {
            if (Game.terrain != null) Game.terrain.RefreshBuiltOver();
            if (!Game.isServer)
            {
                if (collapseQueue.Count > 0) collapseQueue.Clear();
                return;
            }
            ProcessCollapses();
            SyncOwnerGroups();
        }

        void OnSessionEnded()
        {
            pieces.Clear();
            flags.Clear();
            beds.Clear();
            hash.Clear();
            hashKeys.Clear();
            collapseQueue.Clear();
        }

        public void Register(StructurePiece piece)
        {
            if (piece == null || hashKeys.ContainsKey(piece)) return;
            pieces.Add(piece);
            Vector3 position = piece.transform.position;
            long key = HashKey(Mathf.FloorToInt(position.x / hashCell), Mathf.FloorToInt(position.z / hashCell));
            if (!hash.TryGetValue(key, out List<StructurePiece> bucket))
            {
                bucket = new List<StructurePiece>();
                hash[key] = bucket;
            }
            bucket.Add(piece);
            hashKeys[piece] = key;
            physicsDirty = true;
            RefreshPosts(piece);
            MarkGround(piece);
        }

        static void MarkGround(StructurePiece piece)
        {
            if (piece.kind == PieceKind.Foundation && Game.terrain != null) Game.terrain.MarkBuiltOver(piece.transform.position);
        }

        public void Unregister(StructurePiece piece)
        {
            if (piece == null || !hashKeys.TryGetValue(piece, out long key)) return;
            hashKeys.Remove(piece);
            pieces.Remove(piece);
            if (hash.TryGetValue(key, out List<StructurePiece> bucket)) bucket.Remove(piece);
            RefreshPosts(piece);
            MarkGround(piece);
        }

        public void RefreshPosts(StructurePiece piece)
        {
            if (piece == null || !BuildText.IsWallLike(piece.kind)) return;
            for (int end = 0; end < 2; end++) ElectPost(piece.PostPosition(end));
        }

        void ElectPost(Vector3 corner)
        {
            QueryNearby(corner, halfCell + positionTolerance, postScratch);
            StructurePiece owner = null;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < postScratch.Count; i++)
                {
                    StructurePiece wall = postScratch[i];
                    if (!BuildText.IsWallLike(wall.kind) || Mathf.Abs(wall.transform.position.y - corner.y) > heightTolerance) continue;
                    for (int end = 0; end < 2; end++)
                    {
                        if (HorizontalDistance(wall.PostPosition(end), corner) > positionTolerance) continue;
                        if (pass == 1) wall.SetPostVisible(end, wall == owner);
                        else if (owner == null || PostRank(wall) > PostRank(owner) || (PostRank(wall) == PostRank(owner) && wall.NetworkObjectId < owner.NetworkObjectId)) owner = wall;
                    }
                }
            }
        }

        static int PostRank(StructurePiece wall) => (int)wall.tier * 8 + wall.level.Value;

        public void RegisterFlag(ClaimFlag flag)
        {
            if (flag != null && !flags.Contains(flag)) flags.Add(flag);
        }

        public void UnregisterFlag(ClaimFlag flag) => flags.Remove(flag);

        public void RegisterBed(Bed bed)
        {
            if (bed != null && !beds.Contains(bed)) beds.Add(bed);
        }

        public void UnregisterBed(Bed bed) => beds.Remove(bed);

        public void MarkPhysicsDirty() => physicsDirty = true;

        public void QueryNearby(Vector3 position, float radius, List<StructurePiece> results)
        {
            results.Clear();
            int minX = Mathf.FloorToInt((position.x - radius) / hashCell);
            int maxX = Mathf.FloorToInt((position.x + radius) / hashCell);
            int minZ = Mathf.FloorToInt((position.z - radius) / hashCell);
            int maxZ = Mathf.FloorToInt((position.z + radius) / hashCell);
            float radiusSquared = radius * radius;
            for (int x = minX; x <= maxX; x++)
            {
                for (int z = minZ; z <= maxZ; z++)
                {
                    if (!hash.TryGetValue(HashKey(x, z), out List<StructurePiece> bucket)) continue;
                    for (int i = 0; i < bucket.Count; i++)
                    {
                        StructurePiece piece = bucket[i];
                        if (piece == null || !piece.isAlive) continue;
                        Vector3 delta = piece.transform.position - position;
                        if (delta.x * delta.x + delta.z * delta.z <= radiusSquared) results.Add(piece);
                    }
                }
            }
        }

        public StructurePiece TemplateOf(BuildPiece piece)
        {
            if (piece == null || piece.prefab == null) return null;
            if (templates.TryGetValue(piece, out StructurePiece template) && template != null) return template;
            template = piece.prefab.GetComponent<StructurePiece>();
            templates[piece] = template;
            return template;
        }

        public bool TrySnap(BuildPiece piece, Ray aimRay, float yaw, out Vector3 position, out Quaternion rotation)
        {
            return TrySnap(piece, aimRay, yaw, aimRay.origin, out position, out rotation);
        }

        public bool TrySnap(BuildPiece piece, Ray aimRay, float yaw, Vector3 keepAway, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            if (piece == null || !Game.worldReady) return false;
            SyncPhysics();
            aimRay.direction = aimRay.direction.sqrMagnitude > 0.0001f ? aimRay.direction.normalized : Vector3.forward;
            bool hasHit = Physics.Raycast(aimRay, out RaycastHit hit, snapRayLength, Layers.groundMask, QueryTriggerInteraction.Ignore);
            if (hasHit && piece.kind != PieceKind.Foundation && piece.kind != PieceKind.Placeable && IsNature(hit.collider)) hit.distance += natureReach;
            switch (piece.kind)
            {
                case PieceKind.Foundation:
                    if (!SnapFoundation(aimRay, yaw, hasHit, hit, out position, out rotation)) return false;
                    if (freePlacement) position = KeepAway(position, rotation, keepAway, aimRay.direction);
                    return true;
                case PieceKind.Wall:
                case PieceKind.Doorway:
                case PieceKind.Window: return SnapWall(aimRay, yaw, hasHit, hit, out position, out rotation);
                case PieceKind.Floor: return SnapFloor(aimRay, yaw, hasHit, hit, out position, out rotation);
                case PieceKind.Stairs: return SnapStairs(aimRay, yaw, hasHit, hit, out position, out rotation);
                case PieceKind.Door: return SnapDoor(aimRay, yaw, hasHit, hit, out position, out rotation);
                default: return piece.mount != MountKind.Floor ? SnapMounted(piece.mount, aimRay, yaw, hasHit, hit, out position, out rotation) : SnapFree(aimRay, yaw, hasHit, hit, out position, out rotation);
            }
        }

        public bool Validate(BuildPiece piece, Vector3 position, Quaternion rotation, PlayerAgent player, out string reason)
        {
            return ValidatePlacement(piece, position, rotation, player, true, out reason);
        }

        public bool ValidatePlacement(BuildPiece piece, Vector3 position, Quaternion rotation, PlayerAgent player, bool checkCost, out string reason)
        {
            reason = null;
            StructurePiece template = TemplateOf(piece);
            if (template == null)
            {
                reason = "Peça indisponível";
                return false;
            }
            if (player == null || !player.isAlive)
            {
                reason = "Você está morto";
                return false;
            }
            if (!Game.worldReady)
            {
                reason = "O mundo ainda está carregando";
                return false;
            }
            SyncPhysics();
            rotation = Upright(rotation);
            float range = buildRange + (Game.isServer ? serverRangeTolerance : 0f);
            if (DistanceToBox(player.eyePosition, position, rotation, template.boundsCenter, template.boundsSize) > range)
            {
                reason = "Muito longe";
                return false;
            }
            if (!InsideMap(position))
            {
                reason = "Fora dos limites do mapa";
                return false;
            }
            if (Game.pois != null && Game.pois.IsSafeZone(position))
            {
                reason = "Zona segura do comerciante: proibido construir";
                return false;
            }
            if (NearBossArena(position))
            {
                reason = "Perto demais da arena do chefe";
                return false;
            }
            if (ChallengeAltar.Near(position, ChallengeAltar.keepOut))
            {
                reason = "Perto demais de um altar de desafio";
                return false;
            }
            if (Deadzone.Contains(position, Deadzone.buildMargin))
            {
                reason = "Zona Morta: a radiação não deixa nada de pé aqui";
                return false;
            }
            if (!CanBuildAt(position, player) && !(piece.kind == PieceKind.Door && canGrief))
            {
                reason = "Território de outro jogador";
                return false;
            }
            if (!CheckStructure(piece, template, position, rotation, player, out reason)) return false;
            if (checkCost && !HasCost(piece, player, out reason)) return false;
            return true;
        }

        public bool CanBuildAt(Vector3 position, PlayerAgent player)
        {
            for (int i = 0; i < flags.Count; i++)
            {
                ClaimFlag flag = flags[i];
                if (flag == null || !flag.isActiveClaim || !flag.Covers(position)) continue;
                if (!IsAlly(flag.structure, player)) return false;
            }
            return true;
        }

        public ClaimFlag ClaimAt(Vector3 position)
        {
            for (int i = 0; i < flags.Count; i++)
            {
                ClaimFlag flag = flags[i];
                if (flag != null && flag.isActiveClaim && flag.Covers(position)) return flag;
            }
            return null;
        }

        public Vector3? FindBed(string playerName)
        {
            if (string.IsNullOrEmpty(playerName)) return null;
            for (int i = 0; i < beds.Count; i++)
            {
                Bed bed = beds[i];
                if (bed != null && bed.isUsable && SameName(bed.assignedName, playerName)) return bed.spawnPosition;
            }
            return null;
        }

        public List<StructureSave> CaptureStructures()
        {
            var saves = new List<StructureSave>(pieces.Count);
            for (int i = 0; i < pieces.Count; i++)
            {
                StructurePiece piece = pieces[i];
                if (piece == null || !piece.isAlive || !piece.IsSpawned || string.IsNullOrEmpty(piece.pieceId)) continue;
                var save = new StructureSave
                {
                    pieceId = piece.pieceId,
                    position = piece.transform.position,
                    rotation = piece.transform.rotation,
                    health = piece.health.Value,
                    ownerName = piece.ownerDisplayName,
                    groupId = piece.groupId.Value,
                    scale = piece.transform.localScale,
                    level = piece.level.Value,
                    healthMax = piece.fullHealth
                };
                if (piece.door != null) piece.door.ServerCapture(save);
                if (piece.bed != null) save.bedOwner = piece.bed.assignedName;
                if (piece.storage != null) piece.storage.ServerCapture(save);
                if (piece.lamp != null) save.lightOff = !piece.lamp.lit.Value;
                saves.Add(save);
            }
            CaptureTrees(saves);
            return saves;
        }

        public void RestoreStructures(List<StructureSave> saves)
        {
            if (!Game.isServer || saves == null) return;
            BuildCatalog source = catalog;
            if (source == null)
            {
                Debug.LogWarning("[Construção] Catálogo ausente: estruturas salvas não foram restauradas.");
                return;
            }
            int restored = 0;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < saves.Count; i++)
                {
                    StructureSave save = saves[i];
                    if (save == null) continue;
                    BuildPiece piece = source.Find(save.pieceId);
                    if (piece == null)
                    {
                        if (pass == 0) Debug.LogWarning("[Construção] Peça desconhecida no save: " + save.pieceId);
                        continue;
                    }
                    bool late = piece.kind == PieceKind.Door || piece.kind == PieceKind.Placeable;
                    if (late != (pass == 1)) continue;
                    if (ServerSpawn(piece, save, false) != null) restored++;
                }
            }
            Debug.Log("[Construção] " + restored + " estruturas restauradas");
            if (Game.resources != null) Game.resources.ServerClearUnderStructures(KeptTrees(saves));
        }

        public bool ServerBuild(BuildPiece piece, Vector3 position, Quaternion rotation, PlayerAgent player, out string reason)
        {
            reason = null;
            if (!Game.isServer || piece == null || player == null)
            {
                reason = "Construção indisponível";
                return false;
            }
            if (pieces.Count >= maxStructures)
            {
                reason = "Limite de construções do mundo atingido";
                return false;
            }
            rotation = Upright(rotation);
            if (!ValidatePlacement(piece, position, rotation, player, true, out reason)) return false;
            if (!ConsumeCost(piece, player))
            {
                reason = "Sem materiais suficientes";
                return false;
            }
            StructurePiece spawned = ServerSpawnFor(piece, position, rotation, player);
            if (spawned == null)
            {
                Refund(piece, player, 1f);
                reason = "Falha ao construir";
                return false;
            }
            AfterPlaced(spawned, player);
            return true;
        }

        public bool ServerPlaceItem(PlayerAgent player, ItemLocation from, Vector3 position, Quaternion rotation, out string reason)
        {
            reason = null;
            BuildCatalog source = catalog;
            if (!Game.isServer || player == null || player.inventory == null || player.inventory.model == null || source == null)
            {
                reason = "Construção indisponível";
                return false;
            }
            if (!player.inventory.model.TryGet(from, out ItemStack stack) || stack.isEmpty)
            {
                reason = "Item não encontrado";
                return false;
            }
            BuildPiece piece = source.Get(source.IndexOfItem(stack.definition));
            if (piece == null || piece.kind != PieceKind.Placeable)
            {
                reason = "Este item não pode ser colocado";
                return false;
            }
            if (pieces.Count >= maxStructures)
            {
                reason = "Limite de construções do mundo atingido";
                return false;
            }
            rotation = Upright(rotation);
            if (!ValidatePlacement(piece, position, rotation, player, false, out reason)) return false;
            if (!player.inventory.ServerConsume(stack.item, 1))
            {
                reason = "Item não encontrado";
                return false;
            }
            StructurePiece spawned = ServerSpawnFor(piece, position, rotation, player);
            if (spawned == null)
            {
                player.inventory.ServerAddOrDrop(new ItemStack(stack.item, 1, stack.data));
                reason = "Falha ao colocar";
                return false;
            }
            AfterPlaced(spawned, player);
            return true;
        }

        void AfterPlaced(StructurePiece spawned, PlayerAgent player)
        {
            spawned.ServerPlayPlaced();
            ChatSystem chat = Game.chat;
            if (chat == null || player == null) return;
            if (spawned.bed != null) chat.ServerNotify(player.OwnerClientId, "Cama colocada: você vai renascer aqui", UiTheme.good);
            else if (spawned.flag != null) chat.ServerNotify(player.OwnerClientId, "Território reivindicado: " + Mathf.RoundToInt(spawned.flag.radius) + " m ao redor da bandeira" + (GroupManager.isCoop ? ". No co-op todos continuam podendo construir" : ""), UiTheme.good);
        }

        public bool ServerDemolish(StructurePiece piece, PlayerAgent player, out string reason)
        {
            reason = null;
            if (!Game.isServer || piece == null || player == null || !player.isAlive || !piece.isAlive)
            {
                reason = "Nada para demolir";
                return false;
            }
            if (!IsAlly(piece, player))
            {
                reason = "Essa construção não é sua";
                return false;
            }
            if (DistanceToBox(player.eyePosition, piece.transform.position, piece.transform.rotation, piece.boundsCenter, piece.boundsSize) > buildRange + serverRangeTolerance)
            {
                reason = "Muito longe";
                return false;
            }
            if (piece.door != null && !piece.door.IsAllowed(player))
            {
                reason = "Porta trancada: só quem abre pode demolir";
                return false;
            }
            if (piece.secondsSinceDamage < demolishLockSeconds)
            {
                reason = "Estrutura sob ataque: não dá para demolir agora";
                return false;
            }
            if (piece.storage != null && !piece.storage.isEmpty)
            {
                reason = "Esvazie tudo antes de recolher";
                return false;
            }
            BuildPiece definition = piece.definition;
            if (definition != null) Refund(definition, player, definition.kind == PieceKind.Placeable ? 1f : refundFraction * piece.health01);
            RefundLevels(piece, player, refundFraction * piece.health01);
            if (piece.door != null) piece.door.ServerReturnLock(player);
            piece.ServerDestroy(false);
            return true;
        }

        public StructurePiece ServerSpawnFor(BuildPiece piece, Vector3 position, Quaternion rotation, PlayerAgent player)
        {
            if (piece == null || player == null) return null;
            var state = new StructureSave { pieceId = piece.id, position = position, rotation = rotation, health = piece.maxHealth, ownerName = player.displayName, groupId = player.groupId.Value, scale = PlacementScale(piece, position, rotation) };
            return ServerSpawn(piece, state, true);
        }

        public StructurePiece ServerSpawn(BuildPiece piece, StructureSave state, bool fresh)
        {
            if (!Game.isServer || piece == null || piece.prefab == null || state == null) return null;
            GameObject instance = Instantiate(piece.prefab, state.position, Upright(state.rotation));
            if (state.scale.x > 0.1f && state.scale.y > 0.1f && state.scale.z > 0.1f) instance.transform.localScale = state.scale;
            var structure = instance.GetComponent<StructurePiece>();
            var networkObject = instance.GetComponent<NetworkObject>();
            if (structure == null || networkObject == null)
            {
                Destroy(instance);
                Debug.LogError("[Construção] Prefab inválido: " + piece.id);
                return null;
            }
            structure.ServerSetup(state.ownerName, state.groupId, StartHealth(piece, state, fresh), LevelFor(piece, state.level));
            Door door = instance.GetComponent<Door>();
            if (door != null) door.open.Value = !fresh && state.doorOpen;
            Bed bed = instance.GetComponent<Bed>();
            if (bed != null)
            {
                string assigned = fresh ? state.ownerName : state.bedOwner;
                if (fresh) ClearBedAssignment(state.ownerName);
                if (!string.IsNullOrEmpty(assigned)) bed.ServerSetAssigned(assigned);
            }
            BaseLight lamp = instance.GetComponent<BaseLight>();
            if (lamp != null) lamp.lit.Value = fresh || !state.lightOff;
            networkObject.Spawn(true);
            if (door != null && !fresh) door.ServerRestoreLock(state);
            StorageBox box = instance.GetComponent<StorageBox>();
            if (box != null && !fresh) box.ServerRestore(state);
            physicsDirty = true;
            return structure;
        }

        public void ServerAssignBed(Bed bed, string playerName)
        {
            if (!Game.isServer || bed == null || string.IsNullOrEmpty(playerName)) return;
            ClearBedAssignment(playerName);
            bed.ServerSetAssigned(playerName);
        }

        public void ServerOnDestroyed(StructurePiece piece)
        {
            if (!Game.isServer || piece == null) return;
            float height = piece.boundsCenter.y + piece.boundsSize.y * 0.5f + 0.4f;
            collapseQueue.Add(new CollapseCheck { position = piece.transform.position, doorway = piece.kind == PieceKind.Doorway, height = height, time = Time.time + collapseDelay });
        }

        public bool HasSupport(StructurePiece piece)
        {
            if (piece == null) return false;
            Vector3 position = piece.transform.position;
            Quaternion rotation = piece.transform.rotation;
            switch (piece.kind)
            {
                case PieceKind.Door: return FindDoorwayAt(position, rotation) != null || TryFindOpening(position, rotation, out _);
                case PieceKind.Placeable: return MountOf(piece) != MountKind.Floor ? HasMount(piece) : HasGround(piece);
                default: return true;
            }
        }

        public bool ServerPlaceLock(PlayerAgent player, ItemLocation from, Door door, out string reason)
        {
            reason = null;
            BuildCatalog source = catalog;
            if (!Game.isServer || player == null || !player.isAlive || player.inventory == null || player.inventory.model == null || source == null)
            {
                reason = "Construção indisponível";
                return false;
            }
            if (!player.inventory.model.TryGet(from, out ItemStack stack) || stack.isEmpty)
            {
                reason = "Item não encontrado";
                return false;
            }
            BuildPiece piece = source.Get(source.IndexOfItem(stack.definition));
            if (piece == null || piece.kind != PieceKind.Lock)
            {
                reason = "Este item não é uma tranca";
                return false;
            }
            if (!CanLock(door, player, out reason)) return false;
            if (!player.inventory.ServerConsume(stack.item, 1))
            {
                reason = "Item não encontrado";
                return false;
            }
            door.ServerInstallLock(piece.id == Door.keypadId ? DoorLockKind.Keypad : DoorLockKind.Padlock, player);
            return true;
        }

        public bool CanLock(Door door, PlayerAgent player, out string reason)
        {
            reason = null;
            if (door == null || door.structure == null || !door.structure.isAlive) reason = "Mire em uma porta";
            else if (!IsAlly(door.structure, player)) reason = "Essa porta não é sua";
            else if (door.lockKind.Value != DoorLockKind.None) reason = "Esta porta já tem tranca";
            else if (Vector3.Distance(player.eyePosition, door.structure.center) > buildRange) reason = "Muito longe";
            return reason == null;
        }

        public int FlagsOwnedBy(string playerName)
        {
            int total = 0;
            for (int i = 0; i < flags.Count; i++)
            {
                ClaimFlag flag = flags[i];
                if (flag != null && flag.isActiveClaim && SameName(flag.ownerName, playerName)) total++;
            }
            return total;
        }

        public static bool IsAlly(StructurePiece piece, PlayerAgent player)
        {
            if (piece == null || player == null) return false;
            string owner = piece.ownerDisplayName;
            if (string.IsNullOrEmpty(owner)) return true;
            if (Game.groups != null) return Game.groups.IsAllyOf(owner, piece.groupId.Value, player);
            return SameName(owner, player.displayName) || (piece.groupId.Value != 0 && piece.groupId.Value == player.groupId.Value);
        }

        public static bool SameName(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
            return string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public static float DamageTo(BuildTier tier, DamageInfo info)
        {
            if (info.source == DamageSource.Boss || info.source == DamageSource.Debug) return info.amount;
            if (IsCommonEnemy(info)) return tier == BuildTier.Wood ? info.amount * enemyWoodShare : 0f;
            switch (info.source)
            {
                case DamageSource.Explosion: return info.amount;
                case DamageSource.Fire: return tier == BuildTier.Wood ? info.amount : 0f;
                case DamageSource.Bullet: return tier == BuildTier.Metal ? 0f : tier == BuildTier.Stone ? info.amount * 0.6f : info.amount;
                case DamageSource.Melee: return info.fromPlayer ? ToolDamage(tier, info.weaponItem) : 0f;
                default: return 0f;
            }
        }

        public static float ToolDamage(BuildTier tier, ushort weaponItem)
        {
            ItemDefinition item = weaponItem != 0 && Game.items != null ? Game.items.Get(weaponItem) : null;
            return ToolDamage(tier, item != null ? item.weapon : null);
        }

        public static float ToolDamage(BuildTier tier, WeaponDefinition tool)
        {
            if (tool == null || tool.weaponClass != WeaponClass.Tool) return 0f;
            if (tier == BuildTier.Wood) return tool.gatherWood >= 2f ? axeWoodDamage : 0f;
            return tier == BuildTier.Stone && tool.gatherMetal > 0f ? pickaxeStoneDamage : 0f;
        }

        public static string ToolHint(BuildTier tier)
        {
            switch (tier)
            {
                case BuildTier.Stone: return "Só a picareta quebra construções de pedra";
                case BuildTier.Metal: return "Construções de metal só cedem com explosivos";
                default: return "Só o machado quebra construções de madeira";
            }
        }

        public static bool CommonEnemyCanBreak(StructurePiece piece) => piece != null && piece.tier == BuildTier.Wood;

        static bool IsCommonEnemy(DamageInfo info)
        {
            if (info.attackerKind != AttackerKind.Enemy) return false;
            NetworkManager network = NetworkManager.Singleton;
            if (network == null || network.SpawnManager == null || !network.SpawnManager.SpawnedObjects.TryGetValue(info.attackerClientId, out NetworkObject source) || source == null) return true;
            return source.GetComponentInChildren<BossBase>() == null;
        }

        public static FixedString32Bytes ToFixed32(string text)
        {
            var value = new FixedString32Bytes();
            if (!string.IsNullOrEmpty(text)) value.CopyFromTruncated(text);
            return value;
        }

        public static FixedString128Bytes ToFixed128(string text)
        {
            var value = new FixedString128Bytes();
            if (!string.IsNullOrEmpty(text)) value.CopyFromTruncated(text);
            return value;
        }

        public static void FitStilts(Transform[] stilts)
        {
            TerrainGenerator terrain = Game.terrain;
            if (stilts == null || terrain == null || !terrain.isGenerated) return;
            for (int i = 0; i < stilts.Length; i++)
            {
                Transform stilt = stilts[i];
                if (stilt == null) continue;
                Vector3 top = stilt.position;
                float ground = terrain.GroundHeight(top.x, top.z, top.y);
                float length = Mathf.Clamp(top.y - ground + 0.4f, 0.05f, 14f);
                Transform parent = stilt.parent;
                float parentScale = parent != null ? Mathf.Max(0.01f, parent.lossyScale.y) : 1f;
                stilt.localScale = new Vector3(1f, length / parentScale, 1f);
                bool needed = length > 0.1f;
                if (stilt.gameObject.activeSelf != needed) stilt.gameObject.SetActive(needed);
            }
        }

        public static Quaternion Upright(Quaternion rotation)
        {
            Vector3 forward = rotation * Vector3.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f) forward = rotation * Vector3.up;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f) return Quaternion.identity;
            return Quaternion.LookRotation(forward.normalized, Vector3.up);
        }

        public static float YawOf(Vector3 direction) => Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        static long HashKey(int x, int z) => ((long)x << 32) ^ (uint)z;

        void SyncPhysics()
        {
            if (!physicsDirty) return;
            physicsDirty = false;
            Physics.SyncTransforms();
        }

        void ProcessCollapses()
        {
            if (collapseQueue.Count == 0) return;
            float now = Time.time;
            dueChecks.Clear();
            int write = 0;
            for (int read = 0; read < collapseQueue.Count; read++)
            {
                CollapseCheck entry = collapseQueue[read];
                if (entry.time <= now) dueChecks.Add(entry);
                else collapseQueue[write++] = entry;
            }
            collapseQueue.RemoveRange(write, collapseQueue.Count - write);
            if (dueChecks.Count == 0) return;
            SyncPhysics();
            for (int i = 0; i < dueChecks.Count; i++)
            {
                CollapseCheck check = dueChecks[i];
                QueryNearby(check.position, cellSize, collapseScratch);
                for (int j = 0; j < collapseScratch.Count; j++)
                {
                    StructurePiece piece = collapseScratch[j];
                    if (piece == null || !piece.isAlive) continue;
                    bool hung = check.doorway && piece.kind == PieceKind.Door && HorizontalDistance(piece.transform.position, check.position) < 0.4f;
                    if (!hung && piece.kind != PieceKind.Placeable) continue;
                    float above = piece.transform.position.y - check.position.y;
                    if (above < -0.4f || above > check.height) continue;
                    if (!HasSupport(piece)) piece.ServerDestroy(true);
                }
                DropLoose(check.position, check.height);
            }
        }

        void WatchGroups(GroupManager groups)
        {
            if (watchedGroups == groups) return;
            if (watchedGroups != null) watchedGroups.memberGroupChanged -= OnMemberGroupChanged;
            watchedGroups = groups;
            if (watchedGroups != null) watchedGroups.memberGroupChanged += OnMemberGroupChanged;
        }

        void OnMemberGroupChanged(string playerName, int group)
        {
            if (!Game.isServer || string.IsNullOrEmpty(playerName)) return;
            for (int i = 0; i < pieces.Count; i++)
            {
                StructurePiece piece = pieces[i];
                if (piece == null || !piece.isAlive || !piece.IsSpawned) continue;
                if (piece.door != null) piece.door.ServerSyncLockGroup(playerName, group);
                if (SameName(piece.ownerDisplayName, playerName) && piece.groupId.Value != group) piece.groupId.Value = group;
                if (piece.door != null) piece.door.ServerReclaimLock();
            }
        }

        void SyncOwnerGroups()
        {
            WatchGroups(Game.groups);
            groupSyncTimer -= Time.deltaTime;
            if (groupSyncTimer > 0f) return;
            groupSyncTimer = groupSyncInterval;
            for (int i = 0; i < pieces.Count; i++)
            {
                StructurePiece piece = pieces[i];
                if (piece == null || !piece.isAlive || !piece.IsSpawned) continue;
                if (piece.door != null) piece.door.ServerSyncLockGroup();
                string owner = piece.ownerDisplayName;
                if (string.IsNullOrEmpty(owner)) continue;
                PlayerAgent player = Game.FindPlayerByName(owner);
                if (player == null) continue;
                int group = player.groupId.Value;
                if (piece.groupId.Value != group) piece.groupId.Value = group;
            }
        }

        void ClearBedAssignment(string playerName)
        {
            if (string.IsNullOrEmpty(playerName)) return;
            for (int i = 0; i < beds.Count; i++)
            {
                Bed bed = beds[i];
                if (bed != null && bed.IsSpawned && SameName(bed.assignedName, playerName)) bed.ServerSetAssigned("");
            }
        }

        Vector3 KeepAway(Vector3 position, Quaternion rotation, Vector3 keepAway, Vector3 direction)
        {
            Vector3 forward = new Vector3(direction.x, 0f, direction.z);
            if (forward.sqrMagnitude < 0.0001f) return position;
            forward.Normalize();
            Vector3 local = Quaternion.Inverse(rotation) * (new Vector3(keepAway.x, position.y, keepAway.z) - position);
            float clearance = halfCell + 0.5f;
            if (Mathf.Abs(local.x) >= clearance || Mathf.Abs(local.z) >= clearance) return position;
            Vector3 pushed = new Vector3(keepAway.x, position.y, keepAway.z) + forward * (halfCell * 1.42f + 0.5f);
            pushed.y = FoundationHeight(pushed, rotation);
            return pushed;
        }

        bool SnapFoundation(Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            freePlacement = false;
            if (!hasHit) return false;
            Vector3 reference = hit.point;
            QueryNearby(reference, cellSize * 2.5f, nearby);
            float bestScore = float.MaxValue;
            Vector3 bestPosition = Vector3.zero;
            Quaternion bestRotation = Quaternion.identity;
            for (int i = 0; i < nearby.Count; i++)
            {
                StructurePiece piece = nearby[i];
                if (piece.kind != PieceKind.Foundation) continue;
                Vector3 origin = piece.transform.position;
                if (Mathf.Abs(origin.y - reference.y) > maxStiltLength + 1.5f) continue;
                Quaternion pieceRotation = piece.transform.rotation;
                for (int edge = 0; edge < 4; edge++)
                {
                    Vector3 slot = origin + pieceRotation * edgeDirections[edge] * cellSize;
                    float distance = HorizontalDistance(slot, reference);
                    if (distance > foundationSnapRadius || distance >= bestScore) continue;
                    if (FindKindAt(PieceKind.Foundation, slot, 0.6f, 1f, null) != null) continue;
                    bestScore = distance;
                    bestPosition = slot;
                    bestRotation = pieceRotation;
                }
            }
            for (int i = 0; i < nearby.Count; i++)
            {
                StructurePiece piece = nearby[i];
                bool wall = BuildText.IsWallLike(piece.kind);
                if (!wall && piece.kind != PieceKind.Stairs && piece.kind != PieceKind.Floor) continue;
                for (int storey = piece.kind == PieceKind.Floor ? 1 : 0; storey < 2; storey++)
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Vector3 slot = piece.transform.position + piece.transform.forward * (wall ? halfCell * side : 0f) + Vector3.down * (storeyHeight * storey);
                        float distance = HorizontalDistance(slot, reference);
                        if (Mathf.Abs(slot.y - reference.y) > maxStiltLength + 1.5f || distance > foundationSnapRadius) continue;
                        distance -= WallsAround(slot, piece.transform.rotation) * 0.3f;
                        if (distance >= bestScore - 0.01f) continue;
                        if (!FitsTerrain(slot, piece.transform.rotation) || FindKindAt(PieceKind.Foundation, slot, 0.6f, 1f, null) != null) continue;
                        if (FindKindAt(PieceKind.Floor, slot, 0.6f, 0.3f, null) != null) continue;
                        bestScore = distance;
                        bestPosition = slot;
                        bestRotation = piece.transform.rotation;
                    }
                }
            }
            if (bestScore < float.MaxValue)
            {
                position = bestPosition;
                rotation = bestRotation;
                return true;
            }
            if (hit.collider != null && hit.collider.gameObject.layer == Layers.structure) return false;
            rotation = Quaternion.Euler(0f, YawOf(ray.direction) + yaw, 0f);
            position = reference;
            position.y = FoundationHeight(position, rotation);
            freePlacement = true;
            return true;
        }

        bool SnapWall(Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            float limit = hasHit ? hit.distance + 0.35f : snapRayLength;
            QueryNearby(ray.origin, snapRayLength, nearby);
            float bestScore = float.MaxValue;
            Vector3 bestMiddle = Vector3.zero;
            Vector3 bestNormal = Vector3.forward;
            for (int i = 0; i < nearby.Count; i++)
            {
                StructurePiece support = nearby[i];
                if (BuildText.IsWallLike(support.kind))
                {
                    Vector3 top = support.transform.position + Vector3.up * storeyHeight;
                    float topScore = WallTopScore(ray, limit, top, support.transform.forward) + HorizontalDistance(ray.origin, top) * 0.002f;
                    if (topScore >= bestScore || topScore > 1.35f || FindWallAt(top, null) != null) continue;
                    bestScore = topScore;
                    bestMiddle = top;
                    bestNormal = support.transform.forward;
                    continue;
                }
                if (!BuildText.IsSurface(support.kind)) continue;
                Vector3 origin = support.transform.position;
                Quaternion supportRotation = support.transform.rotation;
                bool onPlane = RayPlaneY(ray, origin.y, out float planeDistance) && planeDistance <= limit + 0.2f;
                Vector3 local = onPlane ? Quaternion.Inverse(supportRotation) * (ray.GetPoint(planeDistance) - origin) : Vector3.zero;
                bool nearSurface = onPlane && Mathf.Abs(local.x) < halfCell + 1.1f && Mathf.Abs(local.z) < halfCell + 1.1f;
                for (int edge = 0; edge < 4; edge++)
                {
                    Vector3 normal = supportRotation * edgeDirections[edge];
                    Vector3 middle = origin + normal * halfCell;
                    float score = float.MaxValue;
                    if (nearSurface) score = EdgeDistance(local, edgeDirections[edge]);
                    if (RayPlane(ray, middle, normal, out float wallDistance) && wallDistance <= limit)
                    {
                        Vector3 point = ray.GetPoint(wallDistance);
                        Vector3 tangent = new Vector3(normal.z, 0f, -normal.x);
                        float along = Mathf.Abs(Vector3.Dot(point - middle, tangent));
                        float up = point.y - origin.y;
                        if (along <= halfCell && up >= 0f && up <= wallHeight) score = Mathf.Min(score, 0.05f);
                    }
                    if (score > 1.35f) continue;
                    score += HorizontalDistance(ray.origin, middle) * 0.002f;
                    if (score >= bestScore) continue;
                    if (FindWallAt(middle, null) != null) continue;
                    bestScore = score;
                    bestMiddle = middle;
                    bestNormal = normal;
                }
            }
            if (bestScore == float.MaxValue) return false;
            Vector3 forward = bestNormal;
            if (Vector3.Dot(forward, ray.origin - bestMiddle) < 0f) forward = -forward;
            if (QuarterOf(yaw) % 2 == 1) forward = -forward;
            position = bestMiddle;
            rotation = Quaternion.LookRotation(forward, Vector3.up);
            return true;
        }

        static float WallTopScore(Ray ray, float limit, Vector3 middle, Vector3 normal)
        {
            if (!RayPlane(ray, middle, normal, out float distance) || distance > limit) return float.MaxValue;
            Vector3 point = ray.GetPoint(distance);
            if (Mathf.Abs(Vector3.Dot(point - middle, new Vector3(normal.z, 0f, -normal.x))) > halfCell) return float.MaxValue;
            float up = point.y - middle.y;
            if (up > wallHeight || up < -wallTopAimDepth) return float.MaxValue;
            return up >= 0f ? 0.06f : 0.1f - up * 0.5f;
        }

        bool SnapFloor(Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            float limit = hasHit ? hit.distance + 0.6f : snapRayLength;
            QueryNearby(ray.origin, snapRayLength, nearby);
            var best = new SnapCandidate { score = float.MaxValue, rotation = Quaternion.identity };
            for (int i = 0; i < nearby.Count; i++)
            {
                StructurePiece piece = nearby[i];
                Vector3 origin = piece.transform.position;
                Quaternion pieceRotation = piece.transform.rotation;
                if (BuildText.IsWallLike(piece.kind))
                {
                    Vector3 forward = pieceRotation * Vector3.forward;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Vector3 cell = origin + forward * (halfCell * side) + Vector3.up * storeyHeight;
                        ScoreFloorCell(ray, limit, cell, pieceRotation, ref best);
                    }
                }
                else if (piece.kind == PieceKind.Floor)
                {
                    for (int edge = 0; edge < 4; edge++)
                    {
                        Vector3 cell = origin + pieceRotation * edgeDirections[edge] * cellSize;
                        ScoreFloorCell(ray, limit, cell, pieceRotation, ref best);
                    }
                }
            }
            if (best.score == float.MaxValue) return false;
            position = best.position;
            rotation = best.rotation * Quaternion.Euler(0f, QuarterOf(yaw) * 90f, 0f);
            return true;
        }

        void ScoreFloorCell(Ray ray, float limit, Vector3 cell, Quaternion cellRotation, ref SnapCandidate best)
        {
            if (!RayPlaneY(ray, cell.y - floorThickness * 0.5f, out float distance) || distance > limit) return;
            Vector3 local = Quaternion.Inverse(cellRotation) * (ray.GetPoint(distance) - cell);
            float outsideX = Mathf.Max(Mathf.Abs(local.x) - halfCell, 0f);
            float outsideZ = Mathf.Max(Mathf.Abs(local.z) - halfCell, 0f);
            float outside = Mathf.Sqrt(outsideX * outsideX + outsideZ * outsideZ);
            if (outside > 0.9f) return;
            float score = outside * 4f + Mathf.Sqrt(local.x * local.x + local.z * local.z) * 0.1f;
            if (score >= best.score) return;
            if (FindKindAt(PieceKind.Floor, cell, 0.5f, 0.3f, null) != null) return;
            if (FindKindAt(PieceKind.Stairs, cell - Vector3.up * storeyHeight, 0.5f, 0.3f, null) != null) return;
            best.score = score;
            best.position = cell;
            best.rotation = cellRotation;
        }

        bool SnapStairs(Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            float limit = hasHit ? hit.distance + 0.5f : snapRayLength;
            QueryNearby(ray.origin, snapRayLength, nearby);
            float bestScore = float.MaxValue;
            StructurePiece best = null;
            Vector3 bestOrigin = Vector3.zero;
            for (int i = 0; i < nearby.Count; i++)
            {
                StructurePiece support = nearby[i];
                bool stacked = support.kind == PieceKind.Stairs;
                if (!stacked && !BuildText.IsSurface(support.kind)) continue;
                Vector3 origin = support.transform.position + (stacked ? Vector3.up * storeyHeight : Vector3.zero);
                if (!RayPlaneY(ray, origin.y, out float distance) || distance > limit) continue;
                Vector3 local = Quaternion.Inverse(support.transform.rotation) * (ray.GetPoint(distance) - origin);
                if (Mathf.Abs(local.x) > halfCell + 0.2f || Mathf.Abs(local.z) > halfCell + 0.2f) continue;
                float score = Mathf.Sqrt(local.x * local.x + local.z * local.z);
                if (score >= bestScore) continue;
                if (FindKindAt(PieceKind.Stairs, origin, 0.5f, 0.3f, null) != null) continue;
                if (FindKindAt(PieceKind.Floor, origin + Vector3.up * storeyHeight, 0.5f, 0.3f, null) != null) continue;
                bestScore = score;
                best = support;
                bestOrigin = origin;
            }
            if (best == null) return false;
            float baseYaw = best.transform.eulerAngles.y;
            int quarter = best.kind == PieceKind.Stairs ? 0 : Mathf.RoundToInt(Mathf.DeltaAngle(baseYaw, YawOf(ray.direction)) / 90f) + QuarterOf(yaw);
            position = bestOrigin;
            rotation = Quaternion.Euler(0f, baseYaw + quarter * 90f, 0f);
            return true;
        }

        bool SnapDoor(Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            float limit = hasHit ? hit.distance + 0.8f : snapRayLength;
            QueryNearby(ray.origin, snapRayLength, nearby);
            float bestScore = float.MaxValue;
            Vector3 bestPosition = Vector3.zero;
            Vector3 forward = Vector3.zero;
            for (int i = 0; i < nearby.Count; i++)
            {
                StructurePiece doorway = nearby[i];
                if (doorway.kind != PieceKind.Doorway) continue;
                if (!ScoreDoorway(ray, limit, doorway.transform.position, ref bestScore)) continue;
                bestPosition = doorway.transform.position;
                forward = doorway.transform.forward;
            }
            IReadOnlyList<PoiDoorway> openings = Game.pois != null ? Game.pois.doorways : null;
            for (int i = 0; openings != null && i < openings.Count; i++)
            {
                PoiDoorway opening = openings[i];
                if (HorizontalDistance(opening.position, ray.origin) > snapRayLength || !IsFreeOpening(opening)) continue;
                if (!ScoreDoorway(ray, limit, opening.position, ref bestScore)) continue;
                bestPosition = opening.position;
                forward = opening.rotation * Vector3.forward;
            }
            if (bestScore == float.MaxValue) return false;
            if (Vector3.Dot(forward, ray.origin - bestPosition) < 0f) forward = -forward;
            if (QuarterOf(yaw) % 2 == 1) forward = -forward;
            position = bestPosition;
            rotation = Quaternion.LookRotation(forward, Vector3.up);
            return true;
        }

        bool ScoreDoorway(Ray ray, float limit, Vector3 foot, ref float bestScore)
        {
            Vector3 toTarget = foot + Vector3.up * (doorHeight * 0.5f) - ray.origin;
            float along = Vector3.Dot(toTarget, ray.direction);
            if (along < 0f || along > limit) return false;
            float distance = (toTarget - ray.direction * along).magnitude;
            if (distance > 1.35f || distance >= bestScore) return false;
            if (FindKindAt(PieceKind.Door, foot, 0.3f, 0.3f, null) != null) return false;
            bestScore = distance;
            return true;
        }

        static bool IsFreeOpening(PoiDoorway opening)
        {
            if (opening.military) return false;
            float width = opening.width / doorWidth;
            float height = opening.height / doorHeight;
            if (width < minimumOpening || width > maximumOpening || height < minimumOpening || height > maximumOpening) return false;
            return PoiDoorHook.isFree == null || PoiDoorHook.isFree(opening.id);
        }

        bool TryFindOpening(Vector3 position, Quaternion rotation, out PoiDoorway found)
        {
            found = default;
            IReadOnlyList<PoiDoorway> openings = Game.pois != null ? Game.pois.doorways : null;
            if (openings == null) return false;
            for (int i = 0; i < openings.Count; i++)
            {
                PoiDoorway opening = openings[i];
                if (Mathf.Abs(opening.position.y - position.y) > heightTolerance || HorizontalDistance(opening.position, position) > positionTolerance) continue;
                if (!SameYaw(rotation.eulerAngles.y, opening.rotation.eulerAngles.y, 180f, 3f) || !IsFreeOpening(opening)) continue;
                found = opening;
                return true;
            }
            return false;
        }

        public Vector3 PlacementScale(BuildPiece piece, Vector3 position, Quaternion rotation)
        {
            if (piece == null || piece.kind != PieceKind.Door || FindDoorwayAt(position, rotation) != null || !TryFindOpening(position, rotation, out PoiDoorway opening)) return Vector3.one;
            return new Vector3(opening.width / doorWidth, opening.height / doorHeight, 1f);
        }

        bool SnapFree(Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            if (!hasHit) return false;
            float facing = YawOf(ray.direction) + 180f;
            StructurePiece surface = hit.collider != null ? hit.collider.GetComponentInParent<StructurePiece>() : null;
            if (surface != null && surface.isAlive && surface.kind != PieceKind.Placeable)
            {
                float baseYaw = surface.transform.eulerAngles.y;
                facing = baseYaw + Mathf.Round(Mathf.DeltaAngle(baseYaw, facing) / 90f) * 90f;
            }
            position = hit.point;
            rotation = Quaternion.Euler(0f, facing + yaw, 0f);
            return true;
        }

        bool CheckStructure(BuildPiece piece, StructurePiece template, Vector3 position, Quaternion rotation, PlayerAgent player, out string reason)
        {
            reason = null;
            switch (piece.kind)
            {
                case PieceKind.Foundation: return CheckFoundation(position, rotation, out reason);
                case PieceKind.Wall:
                case PieceKind.Doorway:
                case PieceKind.Window:
                    if (FindSurfaceEdge(position, rotation, null) == null && FindWallBelow(position, rotation) == null)
                    {
                        reason = "Sem suporte: encaixe em uma fundação, piso ou em cima de outra parede";
                        return false;
                    }
                    if (player != null && !canGrief && FindSurfaceEdge(position, rotation, null, player) == null && FindWallBelow(position, rotation, player) == null)
                    {
                        reason = "Essa construção não é sua";
                        return false;
                    }
                    if (FindWallAt(position, null) != null)
                    {
                        reason = "Espaço ocupado";
                        return false;
                    }
                    return CheckBlockers(position + rotation * new Vector3(0f, wallHeight * 0.5f, 0f), new Vector3(halfCell - 0.06f, wallHeight * 0.5f - 0.06f, 0.1f), rotation, true, out reason);
                case PieceKind.Floor:
                    if (FindKindAt(PieceKind.Floor, position, 0.5f, 0.3f, null) != null || FindKindAt(PieceKind.Stairs, position - Vector3.up * storeyHeight, 0.5f, 0.3f, null) != null)
                    {
                        reason = "Espaço ocupado";
                        return false;
                    }
                    if (!HasFloorSupport(position, rotation, null, true))
                    {
                        reason = "Sem suporte: precisa de paredes embaixo";
                        return false;
                    }
                    if (player != null && !canGrief && !HasFloorSupport(position, rotation, null, true, player))
                    {
                        reason = "Essa construção não é sua";
                        return false;
                    }
                    return CheckBlockers(position + Vector3.down * (floorThickness * 0.5f), new Vector3(halfCell - 0.06f, floorThickness * 0.5f - 0.02f, halfCell - 0.06f), rotation, true, out reason);
                case PieceKind.Stairs:
                    if (FindSurfaceAt(position, rotation, null) == null && FindStairsBelow(position, rotation) == null)
                    {
                        reason = "Sem suporte: coloque sobre uma fundação ou piso";
                        return false;
                    }
                    if (player != null && !canGrief && FindSurfaceAt(position, rotation, null, player) == null && FindStairsBelow(position, rotation, player) == null)
                    {
                        reason = "Essa construção não é sua";
                        return false;
                    }
                    if (FindKindAt(PieceKind.Stairs, position, 0.5f, 0.3f, null) != null)
                    {
                        reason = "Espaço ocupado";
                        return false;
                    }
                    if (FindKindAt(PieceKind.Floor, position + Vector3.up * storeyHeight, 0.5f, 0.3f, null) != null)
                    {
                        reason = "A escada precisa de espaço livre acima";
                        return false;
                    }
                    return CheckBlockers(position + Vector3.up * (storeyHeight * 0.5f + 0.18f), new Vector3(halfCell - 0.25f, storeyHeight * 0.5f - 0.23f, halfCell - 0.25f), rotation, true, out reason);
                case PieceKind.Door:
                    bool opening = TryFindOpening(position, rotation, out _);
                    if (!opening && FindDoorwayAt(position, rotation) == null)
                    {
                        reason = "Sem suporte: encaixe em um batente";
                        return false;
                    }
                    if (!opening && player != null && !canGrief && FindDoorwayAt(position, rotation, player) == null)
                    {
                        reason = "Este batente não é seu";
                        return false;
                    }
                    if (FindKindAt(PieceKind.Door, position, 0.3f, 0.3f, null) != null)
                    {
                        reason = "Este batente já tem porta";
                        return false;
                    }
                    Vector3 fit = PlacementScale(piece, position, rotation);
                    return CheckBlockers(position + Vector3.up * (doorHeight * fit.y * 0.5f), new Vector3(doorWidth * fit.x * 0.5f - 0.08f, doorHeight * fit.y * 0.5f - 0.08f, 0.06f), rotation, true, out reason);
                default: return piece.mount != MountKind.Floor ? CheckMounted(piece.mount, template, position, rotation, out reason) : CheckPlaceable(template, position, rotation, player, out reason);
            }
        }

        bool FitsTerrain(Vector3 position, Quaternion rotation)
        {
            SampleTerrain(position, rotation, groundPoke, out float lowest, out float highest);
            return highest <= position.y + groundPoke && position.y - foundationThickness - lowest <= maxStiltLength;
        }

        bool CheckFoundation(Vector3 position, Quaternion rotation, out string reason)
        {
            reason = null;
            SampleTerrain(position, rotation, groundPoke, out float lowest, out float highest);
            if (highest > position.y + groundPoke)
            {
                reason = "Terreno no caminho";
                return false;
            }
            if (position.y - foundationThickness - lowest > maxStiltLength)
            {
                reason = "Sem suporte: alto demais do chão";
                return false;
            }
            if (FindKindAt(PieceKind.Foundation, position, 0.6f, 1f, null) != null)
            {
                reason = "Espaço ocupado";
                return false;
            }
            QueryNearby(position, cellSize * 1.6f, supportScratch);
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece other = supportScratch[i];
                if (other.kind != PieceKind.Foundation && other.kind != PieceKind.Floor) continue;
                float otherBottom = other.transform.position.y - (other.kind == PieceKind.Foundation ? foundationThickness : floorThickness);
                if (other.transform.position.y < position.y - foundationThickness + 0.05f || otherBottom > position.y - 0.05f) continue;
                if (SquaresOverlap(position, rotation, other.transform.position, other.transform.rotation, halfCell - 0.06f))
                {
                    reason = "Espaço ocupado";
                    return false;
                }
            }
            if (!CheckBlockers(position + Vector3.up * 1.15f, new Vector3(halfCell - 0.1f, 1f, halfCell - 0.1f), rotation, false, out reason)) return false;
            return CheckCreatures(position + Vector3.down * (foundationThickness * 0.5f), new Vector3(halfCell - 0.05f, foundationThickness * 0.5f, halfCell - 0.05f), rotation, out reason);
        }

        bool CheckPlaceable(StructurePiece template, Vector3 position, Quaternion rotation, PlayerAgent player, out string reason)
        {
            reason = null;
            int count = Physics.RaycastNonAlloc(new Ray(position + Vector3.up * 0.25f, Vector3.down), rayBuffer, 0.6f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            float closest = float.MaxValue;
            Vector3 normal = Vector3.up;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = rayBuffer[i];
                if (hit.collider == null || hit.distance >= closest) continue;
                StructurePiece owner = hit.collider.GetComponentInParent<StructurePiece>();
                if (owner != null && !owner.isAlive) continue;
                closest = hit.distance;
                normal = hit.normal;
            }
            if (closest == float.MaxValue)
            {
                reason = "Sem suporte: precisa de chão firme";
                return false;
            }
            if (normal.y < 0.72f)
            {
                reason = "Superfície inclinada demais";
                return false;
            }
            ClaimFlag claim = template.GetComponent<ClaimFlag>();
            if (claim != null && player != null)
            {
                if (FlagsOwnedBy(player.displayName) >= maxFlagsPerPlayer)
                {
                    if (flagLimitText == null || flagLimitValue != maxFlagsPerPlayer)
                    {
                        flagLimitValue = maxFlagsPerPlayer;
                        flagLimitText = "Limite de " + maxFlagsPerPlayer + " bandeiras por jogador";
                    }
                    reason = flagLimitText;
                    return false;
                }
                for (int i = 0; i < flags.Count; i++)
                {
                    ClaimFlag other = flags[i];
                    if (other == null || !other.isActiveClaim || IsAlly(other.structure, player)) continue;
                    if (HorizontalDistance(other.transform.position, position) >= other.radius + claim.radius) continue;
                    reason = "Muito perto do território de outro jogador";
                    return false;
                }
                if (IsMostlyForeign(position, claim.radius, player))
                {
                    reason = "A maior parte das construções daqui é de outro jogador";
                    return false;
                }
            }
            Vector3 half = template.boundsSize * 0.5f - new Vector3(0.05f, 0.05f, 0.05f);
            half = Vector3.Max(half, new Vector3(0.05f, 0.05f, 0.05f));
            Vector3 middle = position + rotation * template.boundsCenter + Vector3.up * 0.06f;
            int mask = Layers.structureMask | Layers.worldMask | Layers.defaultMask | bodyMask;
            int found = Physics.OverlapBoxNonAlloc(middle, half, overlapBuffer, rotation, mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < found; i++)
            {
                Collider collider = overlapBuffer[i];
                if (collider == null || IsTerrainCollider(collider)) continue;
                StructurePiece owner = collider.GetComponentInParent<StructurePiece>();
                if (owner != null && !owner.isAlive) continue;
                if (owner == null && IsNature(collider)) continue;
                reason = Obstacle(collider) ?? "Espaço ocupado";
                return false;
            }
            return true;
        }

        bool CheckBlockers(Vector3 middle, Vector3 half, Quaternion rotation, bool includePlaceables, out string reason)
        {
            reason = null;
            int mask = Layers.worldMask | Layers.defaultMask | bodyMask;
            if (includePlaceables) mask |= Layers.structureMask;
            int found = Physics.OverlapBoxNonAlloc(middle, half, overlapBuffer, rotation, mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < found; i++)
            {
                Collider collider = overlapBuffer[i];
                if (collider == null || IsTerrainCollider(collider)) continue;
                int layer = collider.gameObject.layer;
                if (layer == Layers.structure)
                {
                    StructurePiece owner = collider.GetComponentInParent<StructurePiece>();
                    if (owner == null || !owner.isAlive || owner.kind != PieceKind.Placeable) continue;
                    reason = "Espaço ocupado";
                    return false;
                }
                reason = Obstacle(collider);
                if (reason != null) return false;
            }
            return true;
        }

        bool CheckCreatures(Vector3 middle, Vector3 half, Quaternion rotation, out string reason)
        {
            reason = null;
            int found = Physics.OverlapBoxNonAlloc(middle, half, overlapBuffer, rotation, bodyMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < found; i++)
            {
                if (overlapBuffer[i] == null) continue;
                reason = Obstacle(overlapBuffer[i]) ?? "Tem alguém no caminho";
                return false;
            }
            return true;
        }

        bool HasCost(BuildPiece piece, PlayerAgent player, out string reason)
        {
            reason = null;
            if (piece.cost == null || piece.cost.Length == 0) return true;
            ItemDatabase items = Game.items;
            InventoryModel model = player.inventory != null ? player.inventory.model : null;
            for (int i = 0; i < piece.cost.Length; i++)
            {
                Ingredient ingredient = piece.cost[i];
                if (IsMissing(ingredient) || ingredient.item == null || ingredient.amount <= 0) continue;
                ushort index = items != null ? items.IndexOf(ingredient.item) : (ushort)0;
                int have = model != null && index != 0 ? model.Count(index) : 0;
                if (have >= ingredient.amount) continue;
                reason = MissingText(ingredient.item);
                return false;
            }
            return true;
        }

        bool ConsumeCost(BuildPiece piece, PlayerAgent player)
        {
            if (piece.cost == null || piece.cost.Length == 0) return true;
            ItemDatabase items = Game.items;
            PlayerInventory inventory = player.inventory;
            if (items == null || inventory == null) return false;
            for (int i = 0; i < piece.cost.Length; i++)
            {
                Ingredient ingredient = piece.cost[i];
                if (IsMissing(ingredient) || ingredient.item == null || ingredient.amount <= 0) continue;
                ushort index = items.IndexOf(ingredient.item);
                if (index == 0 || inventory.ServerCount(index) < ingredient.amount) return false;
            }
            for (int i = 0; i < piece.cost.Length; i++)
            {
                Ingredient ingredient = piece.cost[i];
                if (IsMissing(ingredient) || ingredient.item == null || ingredient.amount <= 0) continue;
                if (!inventory.ServerConsume(items.IndexOf(ingredient.item), ingredient.amount)) return false;
            }
            return true;
        }

        void Refund(BuildPiece piece, PlayerAgent player, float fraction)
        {
            if (piece.cost == null || player == null || player.inventory == null) return;
            ItemDatabase items = Game.items;
            if (items == null) return;
            for (int i = 0; i < piece.cost.Length; i++)
            {
                Ingredient ingredient = piece.cost[i];
                if (IsMissing(ingredient) || ingredient.item == null || ingredient.amount <= 0) continue;
                int amount = Mathf.FloorToInt(ingredient.amount * Mathf.Clamp01(fraction));
                ushort index = items.IndexOf(ingredient.item);
                if (amount > 0 && index != 0) player.inventory.ServerAddOrDrop(new ItemStack(index, amount));
            }
        }

        string MissingText(ItemDefinition item)
        {
            if (missingTexts.TryGetValue(item, out string text)) return text;
            string name = string.IsNullOrEmpty(item.displayName) ? item.id : item.displayName.ToLowerInvariant();
            text = item.category == ItemCategory.Placeable ? "Você não tem " + name : "Sem " + name + " suficiente";
            missingTexts[item] = text;
            return text;
        }

        static bool IsMissing<T>(T value) => value == null;

        StructurePiece FindKindAt(PieceKind kind, Vector3 position, float horizontal, float vertical, StructurePiece ignore)
        {
            QueryNearby(position, horizontal + 0.1f, supportScratch);
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece piece = supportScratch[i];
                if (piece == ignore || piece.kind != kind) continue;
                Vector3 delta = piece.transform.position - position;
                if (Mathf.Abs(delta.y) <= vertical && delta.x * delta.x + delta.z * delta.z <= horizontal * horizontal) return piece;
            }
            return null;
        }

        StructurePiece FindWallAt(Vector3 position, StructurePiece ignore)
        {
            QueryNearby(position, 0.4f, supportScratch);
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece piece = supportScratch[i];
                if (piece == ignore || !BuildText.IsWallLike(piece.kind)) continue;
                if (Mathf.Abs(piece.transform.position.y - position.y) <= 0.3f) return piece;
            }
            return null;
        }

        int WallsAround(Vector3 slot, Quaternion rotation)
        {
            int total = 0;
            for (int i = 0; i < edgeDirections.Length; i++)
            {
                if (FindWallAt(slot + rotation * edgeDirections[i] * halfCell, null) != null) total++;
            }
            return total;
        }

        StructurePiece FindWallBelow(Vector3 position, Quaternion rotation, PlayerAgent ally = null)
        {
            StructurePiece wall = FindWallAt(position + Vector3.down * storeyHeight, null);
            if (wall == null || (ally != null && !IsAlly(wall, ally))) return null;
            Vector3 delta = position - wall.transform.position;
            if (Mathf.Abs(delta.y - storeyHeight) > heightTolerance || delta.x * delta.x + delta.z * delta.z > positionTolerance * positionTolerance) return null;
            return SameYaw(rotation.eulerAngles.y, wall.transform.eulerAngles.y, 180f, 3f) ? wall : null;
        }

        StructurePiece FindStairsBelow(Vector3 position, Quaternion rotation, PlayerAgent ally = null)
        {
            StructurePiece stairs = FindKindAt(PieceKind.Stairs, position + Vector3.down * storeyHeight, positionTolerance, heightTolerance, null);
            if (stairs == null || (ally != null && !IsAlly(stairs, ally))) return null;
            return SameYaw(rotation.eulerAngles.y, stairs.transform.eulerAngles.y, 360f, 3f) ? stairs : null;
        }

        StructurePiece FindSurfaceEdge(Vector3 position, Quaternion rotation, StructurePiece ignore, PlayerAgent ally = null)
        {
            QueryNearby(position, halfCell + 0.4f, supportScratch);
            float wallYaw = rotation.eulerAngles.y;
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece surface = supportScratch[i];
                if (surface == ignore || !BuildText.IsSurface(surface.kind) || (ally != null && !IsAlly(surface, ally))) continue;
                Vector3 delta = position - surface.transform.position;
                if (Mathf.Abs(delta.y) > heightTolerance) continue;
                if (!SameYaw(wallYaw, surface.transform.eulerAngles.y, 90f, 3f)) continue;
                if (OnEdge(Quaternion.Inverse(surface.transform.rotation) * delta)) return surface;
            }
            return null;
        }

        StructurePiece FindSurfaceAt(Vector3 position, Quaternion rotation, StructurePiece ignore, PlayerAgent ally = null)
        {
            QueryNearby(position, 0.5f, supportScratch);
            float yaw = rotation.eulerAngles.y;
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece surface = supportScratch[i];
                if (surface == ignore || !BuildText.IsSurface(surface.kind) || (ally != null && !IsAlly(surface, ally))) continue;
                Vector3 delta = position - surface.transform.position;
                if (Mathf.Abs(delta.y) > heightTolerance || delta.x * delta.x + delta.z * delta.z > positionTolerance * positionTolerance) continue;
                if (SameYaw(yaw, surface.transform.eulerAngles.y, 90f, 3f)) return surface;
            }
            return null;
        }

        StructurePiece FindDoorwayAt(Vector3 position, Quaternion rotation, PlayerAgent ally = null)
        {
            QueryNearby(position, 0.5f, supportScratch);
            float yaw = rotation.eulerAngles.y;
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece doorway = supportScratch[i];
                if (doorway.kind != PieceKind.Doorway || (ally != null && !IsAlly(doorway, ally))) continue;
                Vector3 delta = position - doorway.transform.position;
                if (Mathf.Abs(delta.y) > heightTolerance || delta.x * delta.x + delta.z * delta.z > positionTolerance * positionTolerance) continue;
                if (SameYaw(yaw, doorway.transform.eulerAngles.y, 180f, 3f)) return doorway;
            }
            return null;
        }

        bool HasFloorSupport(Vector3 position, Quaternion rotation, StructurePiece ignore, bool allowAdjacent, PlayerAgent ally = null)
        {
            if (HasWallsBelow(position, rotation, ignore, ally)) return true;
            if (!allowAdjacent) return false;
            QueryNearby(position, cellSize + 0.4f, adjacentScratch);
            float yaw = rotation.eulerAngles.y;
            for (int i = 0; i < adjacentScratch.Count; i++)
            {
                StructurePiece floor = adjacentScratch[i];
                if (floor == ignore || floor.kind != PieceKind.Floor || (ally != null && !IsAlly(floor, ally))) continue;
                Vector3 delta = floor.transform.position - position;
                if (Mathf.Abs(delta.y) > heightTolerance) continue;
                float horizontal = Mathf.Sqrt(delta.x * delta.x + delta.z * delta.z);
                if (Mathf.Abs(horizontal - cellSize) > positionTolerance) continue;
                if (!SameYaw(yaw, floor.transform.eulerAngles.y, 90f, 3f)) continue;
                Vector3 local = Quaternion.Inverse(rotation) * delta;
                if (Mathf.Abs(local.x) > positionTolerance && Mathf.Abs(local.z) > positionTolerance) continue;
                if (HasWallsBelow(floor.transform.position, floor.transform.rotation, ignore, ally)) return true;
            }
            return false;
        }

        bool HasWallsBelow(Vector3 position, Quaternion rotation, StructurePiece ignore, PlayerAgent ally = null)
        {
            Vector3 wallBase = position - Vector3.up * storeyHeight;
            QueryNearby(wallBase, halfCell + 0.4f, supportScratch);
            Quaternion inverse = Quaternion.Inverse(rotation);
            float yaw = rotation.eulerAngles.y;
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece wall = supportScratch[i];
                if (wall == ignore || !BuildText.IsWallLike(wall.kind) || (ally != null && !IsAlly(wall, ally))) continue;
                Vector3 delta = wall.transform.position - wallBase;
                if (Mathf.Abs(delta.y) > heightTolerance) continue;
                if (!SameYaw(yaw, wall.transform.eulerAngles.y, 90f, 3f)) continue;
                if (OnEdge(inverse * delta)) return true;
            }
            return false;
        }

        bool HasGround(StructurePiece piece)
        {
            Vector3 origin = piece.transform.position + Vector3.up * 0.1f;
            int count = Physics.RaycastNonAlloc(new Ray(origin, Vector3.down), rayBuffer, 0.22f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider collider = rayBuffer[i].collider;
                if (collider == null || piece.Owns(collider)) continue;
                StructurePiece owner = collider.GetComponentInParent<StructurePiece>();
                if (owner != null && (owner == piece || !owner.isAlive)) continue;
                return true;
            }
            return false;
        }

        float FoundationHeight(Vector3 center, Quaternion rotation)
        {
            SampleTerrain(center, rotation, rockStep, out float lowest, out float highest);
            float top = highest + 0.12f;
            TerrainGenerator terrain = Game.terrain;
            if (terrain != null) top = Mathf.Max(top, terrain.seaLevel + 0.45f);
            return top;
        }

        bool InsideMap(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null) return true;
            Vector3 clamped = terrain.ClampToBounds(position);
            float dx = clamped.x - position.x;
            float dz = clamped.z - position.z;
            return dx * dx + dz * dz < 1f;
        }

        bool NearBossArena(Vector3 position)
        {
            PoiGenerator generator = Game.pois;
            if (generator == null || generator.pois == null) return false;
            IReadOnlyList<PoiInfo> list = generator.pois;
            for (int i = 0; i < list.Count; i++)
            {
                PoiInfo poi = list[i];
                if (poi.kind != PoiKind.BossArena) continue;
                float limit = poi.radius + bossArenaMargin;
                if (HorizontalDistance(poi.position, position) < limit) return true;
            }
            return false;
        }

        static bool OnEdge(Vector3 local)
        {
            float x = Mathf.Abs(local.x);
            float z = Mathf.Abs(local.z);
            if (Mathf.Abs(x - halfCell) <= positionTolerance && z <= positionTolerance) return true;
            return Mathf.Abs(z - halfCell) <= positionTolerance && x <= positionTolerance;
        }

        static float EdgeDistance(Vector3 local, Vector3 normal)
        {
            Vector3 tangent = new Vector3(normal.z, 0f, -normal.x);
            float along = Mathf.Max(Mathf.Abs(local.x * tangent.x + local.z * tangent.z) - halfCell, 0f);
            float across = local.x * normal.x + local.z * normal.z - halfCell;
            return Mathf.Sqrt(along * along + across * across);
        }

        static bool SameYaw(float a, float b, float modulo, float tolerance)
        {
            float delta = Mathf.Repeat(Mathf.DeltaAngle(a, b), modulo);
            return delta <= tolerance || delta >= modulo - tolerance;
        }

        static int QuarterOf(float yaw) => Mathf.RoundToInt(Mathf.Repeat(yaw, 360f) / 90f) % 4;

        static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        static bool RayPlaneY(Ray ray, float height, out float distance)
        {
            distance = 0f;
            if (Mathf.Abs(ray.direction.y) < 0.0001f) return false;
            distance = (height - ray.origin.y) / ray.direction.y;
            return distance > 0f;
        }

        static bool RayPlane(Ray ray, Vector3 point, Vector3 normal, out float distance)
        {
            distance = 0f;
            float facing = Vector3.Dot(ray.direction, normal);
            if (Mathf.Abs(facing) < 0.0001f) return false;
            distance = Vector3.Dot(point - ray.origin, normal) / facing;
            return distance > 0f;
        }

        static float DistanceToBox(Vector3 point, Vector3 position, Quaternion rotation, Vector3 boxCenter, Vector3 boxSize)
        {
            Vector3 local = Quaternion.Inverse(rotation) * (point - position) - boxCenter;
            Vector3 half = boxSize * 0.5f;
            Vector3 clamped = new Vector3(Mathf.Clamp(local.x, -half.x, half.x), Mathf.Clamp(local.y, -half.y, half.y), Mathf.Clamp(local.z, -half.z, half.z));
            return (local - clamped).magnitude;
        }

        static bool SquaresOverlap(Vector3 a, Quaternion rotationA, Vector3 b, Quaternion rotationB, float half)
        {
            Vector3 delta = b - a;
            Vector3 ax = rotationA * Vector3.right;
            Vector3 az = rotationA * Vector3.forward;
            Vector3 bx = rotationB * Vector3.right;
            Vector3 bz = rotationB * Vector3.forward;
            for (int i = 0; i < 4; i++)
            {
                Vector3 axis = i == 0 ? ax : i == 1 ? az : i == 2 ? bx : bz;
                float reach = half * (Mathf.Abs(Flat(ax, axis)) + Mathf.Abs(Flat(az, axis)) + Mathf.Abs(Flat(bx, axis)) + Mathf.Abs(Flat(bz, axis)));
                if (Mathf.Abs(Flat(delta, axis)) >= reach) return false;
            }
            return true;
        }

        static float Flat(Vector3 a, Vector3 b) => a.x * b.x + a.z * b.z;

        static bool IsTerrainCollider(Collider collider)
        {
            Bounds bounds = collider.bounds;
            return bounds.size.x > terrainColliderSize || bounds.size.z > terrainColliderSize;
        }
    }
}
