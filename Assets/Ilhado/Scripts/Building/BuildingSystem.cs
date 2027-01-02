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
        public int variant;
        public bool gathered;
        public float fuel;
        public bool switchedOff;
        public List<CookSave> cooking = new List<CookSave>();
        public float farmAmount;
        public string farmText;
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
        const float slimPost = 0.965f;
        const float aimedEdge = 0.45f;
        const float aimedTop = 0.9f;

        static readonly Vector3[] edgeDirections = { Vector3.forward, Vector3.right, Vector3.back, Vector3.left };

        struct CollapseCheck
        {
            public Vector3 position;
            public bool doorway;
            public float height;
            public float time;
        }

        struct Placed
        {
            public StructurePiece piece;
            public float x;
            public float z;
        }

        struct SnapCandidate
        {
            public float score;
            public Vector3 position;
            public Quaternion rotation;
            public bool under;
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
        readonly Dictionary<long, List<Placed>> hash = new Dictionary<long, List<Placed>>();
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
        readonly HashSet<StructurePiece> heldPieces = new HashSet<StructurePiece>();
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
        public int changes { get; private set; }
        public float lastHitTime { get; private set; } = -1000f;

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
            NewChild("Energia").AddComponent<PowerRings>();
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
            Vector3 position = piece.place;
            long key = HashKey(Mathf.FloorToInt(position.x / hashCell), Mathf.FloorToInt(position.z / hashCell));
            if (!hash.TryGetValue(key, out List<Placed> bucket))
            {
                bucket = new List<Placed>();
                hash[key] = bucket;
            }
            bucket.Add(new Placed { piece = piece, x = position.x, z = position.z });
            hashKeys[piece] = key;
            MarkPhysicsDirty();
            RefreshAround(piece);
            MarkGround(piece);
        }

        static void MarkGround(StructurePiece piece)
        {
            if ((BuildText.IsFoundation(piece.kind) || piece.kind == PieceKind.Ramp) && Game.terrain != null) Game.terrain.MarkBuiltOver(piece.place);
        }

        public void Unregister(StructurePiece piece)
        {
            if (piece == null || !hashKeys.TryGetValue(piece, out long key)) return;
            hashKeys.Remove(piece);
            for (int i = pieces.Count - 1; i >= 0; i--)
            {
                if (!ReferenceEquals(pieces[i], piece)) continue;
                pieces.RemoveAt(i);
                break;
            }
            Forget(key, piece);
            MarkPhysicsDirty();
            RefreshAround(piece);
            MarkGround(piece);
        }

        void Forget(long key, StructurePiece piece)
        {
            if (!hash.TryGetValue(key, out List<Placed> bucket)) return;
            for (int i = 0; i < bucket.Count; i++)
            {
                if (!ReferenceEquals(bucket[i].piece, piece)) continue;
                bucket.RemoveAt(i);
                break;
            }
            if (bucket.Count == 0) hash.Remove(key);
        }

        public void RefreshPosts(StructurePiece piece)
        {
            if (piece == null || !BuildText.IsWallLike(piece.kind)) return;
            for (int end = 0; end < 2; end++) ElectPost(piece.PostPosition(end));
        }

        void ElectPost(Vector3 corner)
        {
            QueryNearby(corner, diagonalHalf + positionTolerance, postScratch);
            for (int i = 0; i < postScratch.Count; i++)
            {
                StructurePiece wall = postScratch[i];
                if (!BuildText.IsWallLike(wall.kind) || Mathf.Abs(wall.place.y - corner.y) > storeyHeight - heightTolerance) continue;
                for (int end = 0; end < 2; end++)
                {
                    if (HorizontalDistance(wall.PostPosition(end), corner) <= positionTolerance) wall.SetPostSize(end, PostSize(wall, corner));
                }
            }
        }

        float PostSize(StructurePiece wall, Vector3 corner)
        {
            float size = 1f;
            float bottom = wall.place.y;
            float rise = RiseOf(wall.kind);
            for (int i = 0; i < postScratch.Count; i++)
            {
                StructurePiece other = postScratch[i];
                if (other == wall || !BuildText.IsWallLike(other.kind) || HorizontalDistance(other.PostPosition(0), corner) > positionTolerance && HorizontalDistance(other.PostPosition(1), corner) > positionTolerance) continue;
                float otherBottom = other.place.y;
                float otherRise = RiseOf(other.kind);
                if (otherBottom > bottom + rise - heightTolerance || otherBottom + otherRise < bottom + heightTolerance) continue;
                bool stronger = otherRise > rise + heightTolerance || PostRank(other) > PostRank(wall) || (PostRank(other) == PostRank(wall) && other.NetworkObjectId < wall.NetworkObjectId);
                bool covers = otherBottom <= bottom + heightTolerance && otherBottom + otherRise >= bottom + rise - heightTolerance;
                if (stronger && covers) return 0f;
                if (stronger) size = slimPost;
            }
            return size;
        }

        static int PostRank(StructurePiece wall) => ((int)wall.tier * 8 + wall.level.Value) * 4 + (wall.slanted ? 0 : 2) + (wall.standsLow ? 0 : 1);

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

        public void MarkPhysicsDirty()
        {
            physicsDirty = true;
            changes++;
        }

        public void NoteHit() => lastHitTime = Time.time;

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
                    if (!hash.TryGetValue(HashKey(x, z), out List<Placed> bucket)) continue;
                    for (int i = 0; i < bucket.Count; i++)
                    {
                        Placed entry = bucket[i];
                        float dx = entry.x - position.x;
                        float dz = entry.z - position.z;
                        if (dx * dx + dz * dz > radiusSquared) continue;
                        StructurePiece piece = entry.piece;
                        if (piece != null && piece.isAlive) results.Add(piece);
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
            if (hasHit && !BuildText.IsFoundation(piece.kind) && piece.kind != PieceKind.Placeable && IsNature(hit.collider)) hit.distance += natureReach;
            switch (piece.kind)
            {
                case PieceKind.Foundation:
                case PieceKind.DiagonalFoundation:
                    if (!SnapFoundation(piece.kind, aimRay, yaw, hasHit, hit, out position, out rotation)) return false;
                    if (freePlacement) position = KeepAway(piece.kind, position, rotation, keepAway, aimRay.direction);
                    return true;
                case PieceKind.Wall:
                case PieceKind.Doorway:
                case PieceKind.Window:
                case PieceKind.HalfWall:
                case PieceKind.DiagonalWall: return SnapWall(piece.kind, aimRay, yaw, hasHit, hit, out position, out rotation) && MatchFarm(piece, yaw, position, ref rotation);
                case PieceKind.Floor:
                case PieceKind.DiagonalFloor: return SnapFloor(piece.kind, aimRay, yaw, hasHit, hit, out position, out rotation) && MatchFarm(piece, yaw, position, ref rotation);
                case PieceKind.Ramp: return SnapRamp(aimRay, yaw, hasHit, hit, out position, out rotation);
                case PieceKind.Stairs: return SnapStairs(aimRay, yaw, hasHit, hit, out position, out rotation);
                case PieceKind.Door: return SnapDoor(aimRay, yaw, hasHit, hit, out position, out rotation);
                default: return piece.group == BuildGroup.Farm ? SnapFarm(piece, aimRay, yaw, hasHit, hit, out position, out rotation) : piece.group == BuildGroup.Defense && piece.mount == MountKind.Floor ? SnapDefense(piece, aimRay, yaw, hasHit, hit, out position, out rotation) : piece.group == BuildGroup.Decoration ? SnapDecor(piece, aimRay, yaw, hasHit, hit, out position, out rotation) : piece.mount != MountKind.Floor ? SnapMounted(piece.mount, aimRay, yaw, hasHit, hit, out position, out rotation) : SnapFree(aimRay, yaw, hasHit, hit, out position, out rotation);
            }
        }

        public bool Validate(BuildPiece piece, Vector3 position, Quaternion rotation, PlayerAgent player, out string reason)
        {
            return ValidatePlacement(piece, position, rotation, player, true, out reason);
        }

        public bool ValidatePlacement(BuildPiece piece, Vector3 position, Quaternion rotation, PlayerAgent player, bool checkCost, out string reason)
        {
            reason = null;
            rotation = Upright(rotation);
            piece = Fitted(piece, position, rotation);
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

        const float homeReach = 20f;

        public ClaimFlag ClaimAt(Vector3 position)
        {
            for (int i = 0; i < flags.Count; i++)
            {
                ClaimFlag flag = flags[i];
                if (flag != null && flag.isActiveClaim && flag.Covers(position)) return flag;
            }
            return null;
        }

        public bool IsHome(PlayerAgent player)
        {
            if (player == null) return false;
            Vector3 position = player.transform.position;
            for (int i = 0; i < flags.Count; i++)
            {
                ClaimFlag flag = flags[i];
                if (flag != null && flag.isActiveClaim && flag.Covers(position) && Owns(flag.structure, player)) return true;
            }
            for (int i = 0; i < beds.Count; i++)
            {
                Bed bed = beds[i];
                if (bed == null || !bed.isUsable) continue;
                Vector3 gap = bed.transform.position - position;
                gap.y = 0f;
                if (gap.sqrMagnitude <= homeReach * homeReach && Owns(bed.GetComponent<StructurePiece>(), player)) return true;
            }
            return false;
        }

        static bool Owns(StructurePiece piece, PlayerAgent player) => piece != null && !string.IsNullOrEmpty(piece.ownerDisplayName) && IsAlly(piece, player);

        public Vector3? FindBed(string playerName)
        {
            if (string.IsNullOrEmpty(playerName)) return null;
            for (int i = 0; i < beds.Count; i++)
            {
                Bed bed = beds[i];
                if (bed != null && bed.isUsable && SameName(bed.assignedName, playerName)) return bed.spawnPosition;
            }
            return VehicleBoat.BunkOf(playerName);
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
                if (piece.furniture != null) piece.furniture.ServerCapture(save);
                if (piece.device != null) piece.device.ServerCapture(save);
                if (piece.TryGetComponent(out CookSpot kitchen)) kitchen.ServerCapture(save);
                if (piece.farm != null) piece.farm.ServerCapture(save);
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
            piece = Fitted(piece, position, rotation);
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
                player.inventory.ServerAddOrDrop(new ItemStack(stack.item, 1, stack.data, stack.extra));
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
            if (DistanceToBox(player.eyePosition, piece.place, piece.facing, piece.boundsCenter, piece.boundsSize) > buildRange + serverRangeTolerance)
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
            if (piece.device != null) piece.device.ServerReturn(player);
            if (piece.farm != null) piece.farm.ServerReturn(player);
            if (piece.TryGetComponent(out CookSpot kitchen)) kitchen.ServerDrop();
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
            Furniture decor = instance.GetComponent<Furniture>();
            if (decor != null) decor.ServerPrepare(state, fresh);
            DefenseDevice device = instance.GetComponent<DefenseDevice>();
            if (device != null) device.ServerPrepare(state, fresh);
            FarmPart farm = instance.GetComponent<FarmPart>();
            if (farm != null) farm.ServerPrepare(state, fresh);
            networkObject.Spawn(true);
            if (!fresh && instance.TryGetComponent(out CookSpot kitchen)) kitchen.ServerRestore(state);
            if (door != null && !fresh) door.ServerRestoreLock(state);
            StorageBox box = instance.GetComponent<StorageBox>();
            if (box != null && !fresh) box.ServerRestore(state);
            MarkPhysicsDirty();
            return structure;
        }

        public void ServerForgetBed(string playerName) => ClearBedAssignment(playerName);

        public void ServerAssignBed(Bed bed, string playerName)
        {
            if (!Game.isServer || bed == null || string.IsNullOrEmpty(playerName)) return;
            ClearBedAssignment(playerName);
            VehicleBoat.ServerForgetBunk(playerName);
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
            Vector3 position = piece.place;
            Quaternion rotation = piece.facing;
            switch (piece.kind)
            {
                case PieceKind.Door: return FindDoorwayAt(position, rotation) != null || TryFindOpening(position, rotation, out _);
                case PieceKind.Placeable: return piece.farm is FenceSection || piece.farm is FarmPier || (MountOf(piece) != MountKind.Floor ? HasMount(piece) : HasGround(piece));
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

        public static bool CommonEnemyCanBreak(StructurePiece piece) => piece != null && (piece.tier == BuildTier.Wood || piece.device != null);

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
            heldPieces.Clear();
            for (int i = 0; i < dueChecks.Count; i++)
            {
                CollapseCheck check = dueChecks[i];
                QueryNearby(check.position, cellSize, collapseScratch);
                for (int j = 0; j < collapseScratch.Count; j++)
                {
                    StructurePiece piece = collapseScratch[j];
                    if (piece == null || !piece.isAlive) continue;
                    bool hung = check.doorway && piece.kind == PieceKind.Door && HorizontalDistance(piece.place, check.position) < 0.4f;
                    if (!hung && piece.kind != PieceKind.Placeable) continue;
                    float above = piece.place.y - check.position.y;
                    if (above < -0.4f || above > check.height || heldPieces.Contains(piece)) continue;
                    if (HasSupport(piece))
                    {
                        heldPieces.Add(piece);
                        continue;
                    }
                    piece.ServerDestroy(true);
                    heldPieces.Clear();
                }
                DropLoose(check.position, check.height);
            }
            heldPieces.Clear();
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
            string knownOwner = null;
            PlayerAgent player = null;
            for (int i = 0; i < pieces.Count; i++)
            {
                StructurePiece piece = pieces[i];
                if (piece == null || !piece.isAlive || !piece.IsSpawned) continue;
                if (piece.door != null) piece.door.ServerSyncLockGroup();
                string owner = piece.ownerDisplayName;
                if (string.IsNullOrEmpty(owner)) continue;
                if (owner != knownOwner)
                {
                    knownOwner = owner;
                    player = Game.FindPlayerByName(owner);
                }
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

        Vector3 KeepAway(PieceKind kind, Vector3 position, Quaternion rotation, Vector3 keepAway, Vector3 direction)
        {
            Vector3 forward = new Vector3(direction.x, 0f, direction.z);
            if (forward.sqrMagnitude < 0.0001f) return position;
            forward.Normalize();
            Vector3 local = Quaternion.Inverse(rotation) * (new Vector3(keepAway.x, position.y, keepAway.z) - position);
            float clearance = halfCell + 0.5f;
            if (Mathf.Abs(local.x) >= clearance || Mathf.Abs(local.z) >= clearance) return position;
            Vector3 pushed = new Vector3(keepAway.x, position.y, keepAway.z) + forward * (halfCell * 1.42f + 0.5f);
            pushed.y = FoundationHeight(kind, pushed, rotation);
            return pushed;
        }

        bool SnapWall(PieceKind kind, Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            float limit = hasHit ? hit.distance + 0.35f : snapRayLength;
            QueryNearby(ray.origin, snapRayLength, nearby);
            float bestScore = float.MaxValue;
            Vector3 bestMiddle = Vector3.zero;
            Vector3 bestNormal = Vector3.forward;
            float rise = RiseOf(kind);
            bool crossed = false;
            StructurePiece aimed = hasHit && hit.collider != null ? hit.collider.GetComponentInParent<StructurePiece>() : null;
            for (int i = 0; i < nearby.Count; i++)
            {
                StructurePiece support = nearby[i];
                if (BuildText.IsWallLike(support.kind))
                {
                    Vector3 top = support.place + Vector3.up * RiseOf(support.kind);
                    float topScore = support == aimed && hit.point.y >= top.y - aimedTop ? 0.03f : WallTopScore(ray, limit, top, support.facing * Vector3.forward, EndOf(support));
                    if (topScore < float.MaxValue) topScore += HorizontalDistance(ray.origin, top) * 0.002f;
                    if (topScore >= bestScore || topScore > 1.35f || WallOver(top, rise) != null || support.slanted && CellTaken(kind, top, true) != null) continue;
                    crossed = false;
                    bestScore = topScore;
                    bestMiddle = top;
                    bestNormal = support.facing * Vector3.forward;
                    continue;
                }
                if (!BuildText.IsSurface(support.kind)) continue;
                Vector3 origin = support.place;
                Quaternion supportRotation = support.facing;
                bool onPlane = RayPlaneY(ray, origin.y, out float planeDistance) && planeDistance <= limit + 0.2f;
                Vector3 local = onPlane ? Quaternion.Inverse(supportRotation) * (ray.GetPoint(planeDistance) - origin) : Vector3.zero;
                var across = new SnapCandidate { score = bestScore };
                ScoreDiagonals(kind, support, ray, limit, onPlane, local, ref across);
                if (across.score < bestScore)
                {
                    crossed = across.under;
                    bestScore = across.score;
                    bestMiddle = across.position;
                    bestNormal = across.rotation * Vector3.forward;
                }
                bool nearSurface = onPlane && Mathf.Abs(local.x) < halfCell + 1.1f && Mathf.Abs(local.z) < halfCell + 1.1f;
                for (int edge = 0; edge < 4; edge++)
                {
                    if (!HasEdge(support.kind, edge)) continue;
                    Vector3 normal = supportRotation * edgeDirections[edge];
                    Vector3 middle = origin + normal * halfCell;
                    float score = float.MaxValue;
                    if (nearSurface) score = Focused(EdgeDistance(local, edgeDirections[edge]));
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
                    if (WallOver(middle, rise) != null) continue;
                    crossed = false;
                    bestScore = score;
                    bestMiddle = middle;
                    bestNormal = normal;
                }
            }
            if (bestScore == float.MaxValue) return false;
            Vector3 forward = bestNormal;
            if (crossed && QuarterOf(yaw) % 2 == 1) forward = Turn(1) * forward;
            if (Vector3.Dot(forward, ray.origin - bestMiddle) < 0f) forward = -forward;
            if ((crossed ? QuarterOf(yaw) / 2 : QuarterOf(yaw) % 2) == 1) forward = -forward;
            position = bestMiddle;
            rotation = Quaternion.LookRotation(forward, Vector3.up);
            return true;
        }

        static float Focused(float distance) => distance < aimedEdge ? distance * 0.1f : distance;

        static float WallTopScore(Ray ray, float limit, Vector3 middle, Vector3 normal, float reach)
        {
            if (!RayPlane(ray, middle, normal, out float distance) || distance > limit) return float.MaxValue;
            Vector3 point = ray.GetPoint(distance);
            if (Mathf.Abs(Vector3.Dot(point - middle, new Vector3(normal.z, 0f, -normal.x))) > reach) return float.MaxValue;
            float up = point.y - middle.y;
            if (up > wallHeight || up < -wallTopAimDepth) return float.MaxValue;
            return up >= 0f ? 0.06f : 0.1f - up * 0.5f;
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
                if (!stacked && (!BuildText.IsSurface(support.kind) || !IsWhole(support))) continue;
                Vector3 origin = support.place + (stacked ? Vector3.up * storeyHeight : Vector3.zero);
                if (!RayPlaneY(ray, origin.y, out float distance) || distance > limit) continue;
                Vector3 local = Quaternion.Inverse(support.facing) * (ray.GetPoint(distance) - origin);
                if (Mathf.Abs(local.x) > halfCell + 0.2f || Mathf.Abs(local.z) > halfCell + 0.2f) continue;
                float score = Mathf.Sqrt(local.x * local.x + local.z * local.z);
                if (score >= bestScore) continue;
                if (CellTaken(PieceKind.Stairs, origin) != null || SlantClash(PieceKind.Stairs, origin, support.facing) != null) continue;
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
                if (!ScoreDoorway(ray, limit, doorway.place, ref bestScore)) continue;
                bestPosition = doorway.place;
                forward = doorway.facing * Vector3.forward;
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
            if (piece != null && piece.group == BuildGroup.Farm && piece.kind == PieceKind.Placeable) return TemplateOf(piece).GetComponent<FenceSection>() != null ? new Vector3(Mathf.Clamp(spanLength, FenceSection.shortest, FenceSection.longest), 1f, 1f) : Vector3.one;
            if (piece != null && piece.id == Defenses.wireId) return new Vector3(WireStretch(position), 1f, 1f);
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
                float baseYaw = surface.facingYaw;
                float step = BuildText.IsTriangle(surface.kind) || surface.slanted ? 45f : 90f;
                facing = baseYaw + Mathf.Round(Mathf.DeltaAngle(baseYaw, facing) / step) * step;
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
                case PieceKind.Foundation:
                case PieceKind.DiagonalFoundation: return CheckFoundation(piece.kind, position, rotation, out reason);
                case PieceKind.Ramp: return CheckRamp(position, rotation, player, out reason);
                case PieceKind.Wall:
                case PieceKind.Doorway:
                case PieceKind.Window:
                case PieceKind.HalfWall:
                case PieceKind.DiagonalWall:
                    if (FindWallBase(template.slanted, position, rotation) == null)
                    {
                        reason = "Sem suporte: encaixe em uma fundação, piso ou em cima de outra parede";
                        return false;
                    }
                    if (player != null && !canGrief && FindWallBase(template.slanted, position, rotation, player) == null)
                    {
                        reason = "Essa construção não é sua";
                        return false;
                    }
                    float rise = RiseOf(piece.kind);
                    StructurePiece filled = template.slanted ? CellTaken(piece.kind, position, true) : null;
                    if (filled != null || WallOver(position, rise) != null)
                    {
                        reason = filled != null ? ClashText(filled.kind) : "Espaço ocupado";
                        return false;
                    }
                    float tall = Mathf.Min(rise, wallHeight);
                    return CheckBlockers(position + rotation * new Vector3(0f, tall * 0.5f, 0f), new Vector3(EndOf(template) - 0.06f, tall * 0.5f - 0.06f, 0.1f), rotation, true, out reason);
                case PieceKind.Floor:
                case PieceKind.DiagonalFloor:
                    StructurePiece below = CellTaken(piece.kind, position) ?? SlantClash(piece.kind, position, rotation);
                    if (below != null || SurfaceTaking(piece.kind, position, rotation) != null)
                    {
                        reason = below != null ? ClashText(below.kind) : "Espaço ocupado";
                        return false;
                    }
                    if (!HasFloorSupport(piece.kind, position, rotation, null, true))
                    {
                        reason = "Sem suporte: precisa de paredes embaixo";
                        return false;
                    }
                    if (player != null && !canGrief && !HasFloorSupport(piece.kind, position, rotation, null, true, player))
                    {
                        reason = "Essa construção não é sua";
                        return false;
                    }
                    return CheckFoot(piece.kind, position, rotation, 0.02f - floorThickness, -0.02f, 0.06f, false, true, out reason);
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
                    StructurePiece inside = CellTaken(piece.kind, position) ?? SlantClash(piece.kind, position, rotation);
                    if (inside != null)
                    {
                        reason = BuildText.IsSurface(inside.kind) ? "A escada precisa de espaço livre acima" : inside.kind == PieceKind.Stairs ? "Espaço ocupado" : ClashText(inside.kind);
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
                default: return piece.group == BuildGroup.Farm ? CheckFarm(piece, template, position, rotation, player, out reason) : piece.mount != MountKind.Floor ? CheckMounted(piece.mount, template, position, rotation, out reason) : CheckPlaceable(template, position, rotation, player, out reason);
            }
        }

        bool FitsTerrain(PieceKind kind, Vector3 position, Quaternion rotation)
        {
            SampleTerrain(kind, position, rotation, groundPoke, out float lowest, out float highest);
            return highest <= position.y + groundPoke && position.y - foundationThickness - lowest <= maxStiltLength;
        }

        bool CheckFoundation(PieceKind kind, Vector3 position, Quaternion rotation, out string reason)
        {
            reason = null;
            SampleTerrain(kind, position, rotation, groundPoke, out float lowest, out float highest);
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
            StructurePiece inside = CellTaken(kind, position) ?? SlantClash(kind, position, rotation);
            if (inside != null || SurfaceTaking(kind, position, rotation) != null)
            {
                reason = inside != null ? ClashText(inside.kind) : "Espaço ocupado";
                return false;
            }
            QueryNearby(position, cellSize * 1.6f, supportScratch);
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece other = supportScratch[i];
                if (!BuildText.IsSurface(other.kind)) continue;
                float otherBottom = other.place.y - ThicknessOf(other.kind);
                if (other.place.y < position.y - foundationThickness + 0.05f || otherBottom > position.y - 0.05f) continue;
                if (FootprintsOverlap(kind, position, rotation, other, 0.06f))
                {
                    reason = "Espaço ocupado";
                    return false;
                }
            }
            if (!CheckFoot(kind, position, rotation, 0.15f, 2.15f, 0.1f, false, false, out reason)) return false;
            return CheckFoot(kind, position, rotation, -foundationThickness, 0f, 0.05f, true, false, out reason);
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
            if (template.GetComponent<BarbedWire>() != null) return CheckWire(position, rotation, out reason);
            if (template.GetComponent<DefenseDevice>() != null && normal.y < GroundLean.steepest)
            {
                reason = "Precisa de um chão mais plano";
                return false;
            }
            Furniture decor = template.GetComponent<Furniture>();
            if (decor != null && (decor.flat || decor.compound)) return CheckDecor(template, decor, position, rotation, normal, out reason);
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

        bool CheckBlockers(Vector3 middle, Vector3 half, Quaternion rotation, bool includePlaceables, out string reason, bool bodies = true)
        {
            reason = includePlaceables && WireInside(middle, half, rotation) ? "Tem arame farpado no caminho" : null;
            if (reason != null) return false;
            int mask = Layers.worldMask | Layers.defaultMask | (bodies ? bodyMask : 0);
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
                Vector3 delta = piece.place - position;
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
                if (Mathf.Abs(piece.place.y - position.y) <= 0.3f) return piece;
            }
            return null;
        }

        StructurePiece FindWallBelow(Vector3 position, Quaternion rotation, PlayerAgent ally = null)
        {
            QueryNearby(position, 0.4f, supportScratch);
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece wall = supportScratch[i];
                if (!BuildText.IsWallLike(wall.kind) || (ally != null && !IsAlly(wall, ally))) continue;
                Vector3 delta = position - wall.place;
                if (Mathf.Abs(delta.y - RiseOf(wall.kind)) > heightTolerance || delta.x * delta.x + delta.z * delta.z > positionTolerance * positionTolerance) continue;
                if (SameYaw(rotation.eulerAngles.y, wall.facingYaw, 180f, 3f)) return wall;
            }
            return null;
        }

        StructurePiece FindStairsBelow(Vector3 position, Quaternion rotation, PlayerAgent ally = null)
        {
            StructurePiece stairs = FindKindAt(PieceKind.Stairs, position + Vector3.down * storeyHeight, positionTolerance, heightTolerance, null);
            if (stairs == null || (ally != null && !IsAlly(stairs, ally))) return null;
            return SameYaw(rotation.eulerAngles.y, stairs.facingYaw, 360f, 3f) ? stairs : null;
        }

        StructurePiece FindSurfaceEdge(Vector3 position, Quaternion rotation, StructurePiece ignore, PlayerAgent ally = null)
        {
            QueryNearby(position, halfCell + 0.4f, supportScratch);
            float wallYaw = rotation.eulerAngles.y;
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece surface = supportScratch[i];
                if (surface == ignore || !BuildText.IsSurface(surface.kind) || (ally != null && !IsAlly(surface, ally))) continue;
                Vector3 delta = position - surface.place;
                if (Mathf.Abs(delta.y) > heightTolerance) continue;
                if (!SameYaw(wallYaw, surface.facingYaw, 90f, 3f)) continue;
                if (OnEdge(surface.kind, Quaternion.Inverse(surface.facing) * delta)) return surface;
            }
            return null;
        }

        StructurePiece FindSurfaceAt(Vector3 position, Quaternion rotation, StructurePiece ignore, PlayerAgent ally = null, bool partial = false)
        {
            QueryNearby(position, 0.5f, supportScratch);
            float yaw = rotation.eulerAngles.y;
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece surface = supportScratch[i];
                if (surface == ignore || !BuildText.IsSurface(surface.kind) || (ally != null && !IsAlly(surface, ally))) continue;
                Vector3 delta = position - surface.place;
                if (Mathf.Abs(delta.y) > heightTolerance || delta.x * delta.x + delta.z * delta.z > positionTolerance * positionTolerance) continue;
                if (SameYaw(yaw, surface.facingYaw, 90f, 3f) && (partial || IsWhole(surface))) return surface;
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
                Vector3 delta = position - doorway.place;
                if (Mathf.Abs(delta.y) > heightTolerance || delta.x * delta.x + delta.z * delta.z > positionTolerance * positionTolerance) continue;
                if (SameYaw(yaw, doorway.facingYaw, 180f, 3f)) return doorway;
            }
            return null;
        }

        bool HasFloorSupport(PieceKind kind, Vector3 position, Quaternion rotation, StructurePiece ignore, bool allowAdjacent, PlayerAgent ally = null)
        {
            if (HasWallsBelow(kind, position, rotation, ignore, ally)) return true;
            if (!allowAdjacent) return false;
            QueryNearby(position, cellSize + 0.4f, adjacentScratch);
            for (int i = 0; i < adjacentScratch.Count; i++)
            {
                StructurePiece floor = adjacentScratch[i];
                if (floor == ignore || !BuildText.IsFloor(floor.kind) || (ally != null && !IsAlly(floor, ally))) continue;
                if (Mathf.Abs(floor.place.y - position.y) > heightTolerance || !SharesEdge(kind, position, rotation, floor)) continue;
                if (HasWallsBelow(floor.kind, floor.place, floor.facing, ignore, ally)) return true;
            }
            return false;
        }

        bool HasWallsBelow(PieceKind kind, Vector3 position, Quaternion rotation, StructurePiece ignore, PlayerAgent ally = null)
        {
            QueryNearby(position, halfCell + 0.4f, supportScratch);
            Quaternion inverse = Quaternion.Inverse(rotation);
            float yaw = rotation.eulerAngles.y;
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece wall = supportScratch[i];
                if (wall == ignore || !BuildText.IsWallLike(wall.kind) || (ally != null && !IsAlly(wall, ally))) continue;
                Vector3 delta = wall.place - position;
                if (Mathf.Abs(delta.y + RiseOf(wall.kind)) > heightTolerance) continue;
                delta.y = 0f;
                float wallYaw = wall.facingYaw;
                if (wall.slanted ? delta.magnitude <= positionTolerance && CrossesSurface(kind, yaw, wallYaw) : SameYaw(yaw, wallYaw, 90f, 3f) && OnEdge(kind, inverse * delta)) return true;
            }
            return false;
        }

        bool HasGround(StructurePiece piece)
        {
            Vector3 origin = piece.place + Vector3.up * 0.1f;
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

        float FoundationHeight(PieceKind kind, Vector3 center, Quaternion rotation)
        {
            SampleTerrain(kind, center, rotation, rockStep, out float lowest, out float highest);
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

        static bool IsTerrainCollider(Collider collider)
        {
            Bounds bounds = collider.bounds;
            return bounds.size.x > terrainColliderSize || bounds.size.z > terrainColliderSize;
        }
    }
}
