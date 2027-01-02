using System.Collections.Generic;
using System.Text;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class BuildTool : NetworkBehaviour
    {
        enum BuildMode
        {
            None,
            Pieces,
            Item
        }

        public Material ghostValidMaterial;
        public Material ghostInvalidMaterial;
        public float placeCooldown = 0.22f;
        public float fineRotationStep = 15f;
        public float demolishRange = 6f;
        public float serverActionInterval = 0.12f;

        readonly Dictionary<int, BuildGhost> ghosts = new Dictionary<int, BuildGhost>();
        readonly StringBuilder hintBuilder = new StringBuilder(256);
        readonly List<string> keyHints = new List<string>();

        PlayerAgent player;
        BuildMode mode;
        int selectedIndexValue = -1;
        int lastPieceIndex = -1;
        ushort itemType;
        int quarterTurns;
        float fineYaw;
        bool menuRequested;
        int menuRequestFrame;
        bool aimWasHeld;
        bool fireWasHeld;
        byte activationSlot;
        byte lastSlot;
        bool sawHolster;
        float nextPlaceTime;
        float serverNextAction;
        BuildGhost activeGhost;
        bool ghostShownValid;
        bool hasPose;
        Vector3 posePosition;
        Quaternion poseRotation = Quaternion.identity;
        Vector3 fittedPosition = new Vector3(float.MaxValue, 0f, 0f);
        Quaternion fittedRotation = Quaternion.identity;
        StructurePiece demolishTarget;
        string hintText = "";
        int hintPiece = -2;
        int hintVersion;
        bool hintValid;
        string hintReason;
        int hintHave = -1;
        BuildMode hintMode;
        StructurePiece hintDemolish;
        const float previewRest = 0.1f;
        BuildPiece previewPiece;
        float previewTime = -1000f;
        float previewYaw;
        int previewIndex;
        float poseSpan = FenceSection.fullLength;
        int previewChanges;
        int previewItems;
        Ray previewRay;
        Vector3 previewFeet;
        Vector3 previewEye;

        public bool isActive => mode != BuildMode.None;
        public bool isPlacingItem => mode == BuildMode.Item;
        public int selectedIndex => mode != BuildMode.None ? selectedIndexValue : -1;
        public BuildPiece selected => mode != BuildMode.None ? PieceAt(selectedIndexValue) : null;
        public string hint => hintText;
        public IReadOnlyList<string> hintKeys => keyHints;
        public bool lastValid { get; private set; }
        public string lastReason { get; private set; }
        public bool hasPreview => hasPose && mode != BuildMode.None;
        public Vector3 previewPosition => posePosition;
        public Quaternion previewRotation => poseRotation;

        void Awake()
        {
            player = GetComponent<PlayerAgent>();
        }

        public override void OnNetworkDespawn()
        {
            if (IsOwner) Cancel();
            DestroyGhosts();
        }

        public override void OnDestroy()
        {
            DestroyGhosts();
            base.OnDestroy();
        }

        void Update()
        {
            if (!IsSpawned || !IsOwner) return;
            if (player == null) player = GetComponent<PlayerAgent>();
            if (player == null) return;
            if (!player.isAlive || player.seat != null && player.seat.isBusy)
            {
                if (mode != BuildMode.None) Cancel();
                UpdateHammer(true);
                return;
            }
            bool blocked = UiFocus.gameplayBlocked;
            if (!blocked && GameInput.buildPressed)
            {
                if (mode == BuildMode.Pieces)
                {
                    Cancel();
                    AdoptHeldPlaceable();
                }
                else if (mode == BuildMode.Item)
                {
                    PlayerInventory inventory = player.inventory;
                    if (inventory != null && inventory.heldSlot.Value != 0) inventory.RequestSelectRpc(0);
                    Cancel();
                }
                else
                {
                    BeginPieces(true);
                }
            }
            UpdateHammer(blocked || mode != BuildMode.None);
            if (mode == BuildMode.None) return;
            if (!StillActive(blocked)) return;
            if (!blocked) HandleRotation();
            UpdatePreview(blocked);
        }

        public void Toggle()
        {
            if (mode == BuildMode.Pieces) Cancel();
            else BeginPieces(true);
        }

        public void Select(int pieceIndex)
        {
            BuildPiece piece = PieceAt(pieceIndex);
            if (piece == null) return;
            if (mode != BuildMode.Pieces) BeginPieces(false);
            selectedIndexValue = pieceIndex;
            lastPieceIndex = pieceIndex;
            quarterTurns = 0;
            fineYaw = 0f;
            fireWasHeld = true;
            ResetHint();
        }

        public void BeginItemPlacement(ItemLocation from)
        {
            if (!IsOwner || player == null || player.inventory == null || player.inventory.model == null) return;
            if (!player.inventory.model.TryGet(from, out ItemStack stack) || stack.isEmpty) return;
            BuildCatalog catalog = Catalog();
            if (catalog == null) return;
            int index = catalog.IndexOfItem(stack.definition);
            BuildPiece piece = catalog.Get(index);
            if (piece == null || (piece.kind != PieceKind.Placeable && piece.kind != PieceKind.Lock)) return;
            if (mode == BuildMode.Item && selectedIndexValue == index && itemType == stack.item) return;
            CloseMenu();
            mode = BuildMode.Item;
            selectedIndexValue = index;
            itemType = stack.item;
            quarterTurns = 0;
            fineYaw = 0f;
            menuRequested = false;
            fireWasHeld = true;
            ResetHint();
        }

        public void Cancel()
        {
            mode = BuildMode.None;
            menuRequested = false;
            hasPose = false;
            lastValid = false;
            lastReason = null;
            demolishTarget = null;
            hintText = "";
            ResetHint();
            HideGhost();
            CloseMenu();
        }

        public bool PlaceCurrent()
        {
            if (!IsOwner || mode == BuildMode.None || !hasPose || !lastValid) return false;
            Place();
            return true;
        }

        public void OpenMenu()
        {
            UiRoot ui = Game.ui;
            if (ui == null || ui.buildMenu == null) return;
            ui.OpenBuildMenu();
            menuRequested = true;
            menuRequestFrame = Time.frameCount;
        }

        void BeginPieces(bool openMenu)
        {
            mode = BuildMode.Pieces;
            selectedIndexValue = PieceAt(lastPieceIndex) != null ? lastPieceIndex : -1;
            quarterTurns = 0;
            fineYaw = 0f;
            aimWasHeld = true;
            fireWasHeld = true;
            menuRequested = false;
            ResetHint();
            PlayerInventory inventory = player != null ? player.inventory : null;
            activationSlot = inventory != null ? inventory.heldSlot.Value : (byte)0;
            lastSlot = activationSlot;
            sawHolster = activationSlot == 0;
            if (activationSlot != 0 && inventory != null) inventory.RequestSelectRpc(0);
            if (openMenu) OpenMenu();
            if (!menuRequested && selectedIndexValue < 0) selectedIndexValue = FirstPieceIndex();
        }

        bool AdoptHeldPlaceable()
        {
            PlayerInventory inventory = player != null ? player.inventory : null;
            if (inventory == null || inventory.heldSlot.Value == 0) return false;
            ItemStack held = inventory.heldStack;
            ItemDefinition definition = held.isEmpty ? null : held.definition;
            if (definition == null || definition.category != ItemCategory.Placeable) return false;
            BeginItemPlacement(inventory.heldLocation);
            return mode == BuildMode.Item;
        }

        bool StillActive(bool blocked)
        {
            if (mode == BuildMode.Item)
            {
                if (HoldingPlaceable()) return true;
                Cancel();
                AdoptHeldPlaceable();
                return false;
            }
            if (menuRequested && Time.frameCount > menuRequestFrame + 1 && !IsMenuOpen())
            {
                menuRequested = false;
                if (PieceAt(selectedIndexValue) == null)
                {
                    Cancel();
                    return false;
                }
            }
            if (WeaponSelected())
            {
                Cancel();
                AdoptHeldPlaceable();
                return false;
            }
            if (blocked)
            {
                aimWasHeld = true;
                fireWasHeld = true;
                return true;
            }
            bool aim = GameInput.aimHeld;
            if (aim && !aimWasHeld) OpenMenu();
            aimWasHeld = aim;
            return true;
        }

        bool WeaponSelected()
        {
            PlayerInventory inventory = player.inventory;
            if (inventory == null) return false;
            byte slot = inventory.heldSlot.Value;
            if (slot == lastSlot) return false;
            bool selectedSomething = slot != 0 && (slot != activationSlot || sawHolster);
            if (slot == 0) sawHolster = true;
            lastSlot = slot;
            return selectedSomething;
        }

        bool HoldingPlaceable()
        {
            PlayerInventory inventory = player.inventory;
            if (inventory == null || inventory.heldSlot.Value == 0) return false;
            ItemStack held = inventory.heldStack;
            return !held.isEmpty && held.item == itemType;
        }

        void HandleRotation()
        {
            if (GameInput.rotatePressed)
            {
                quarterTurns = (quarterTurns + 1) % 4;
                Sfx.Play(SfxId.UiMove, 0.6f, 1.2f);
            }
            BuildPiece piece = PieceAt(selectedIndexValue);
            if (piece == null || piece.mount == MountKind.Wall || (!BuildText.IsFoundation(piece.kind) && piece.kind != PieceKind.Placeable)) return;
            float scroll = GameInput.scroll;
            if (Mathf.Abs(scroll) > 0.01f) fineYaw = Mathf.Repeat(fineYaw + Mathf.Sign(scroll) * fineRotationStep, 360f);
        }

        void UpdatePreview(bool blocked)
        {
            BuildPiece piece = PieceAt(selectedIndexValue);
            BuildingSystem building = Game.building;
            if (piece == null || building == null)
            {
                HideGhost();
                hasPose = false;
                previewTime = -1000f;
                UpdateHint(null, false, piece == null ? "Escolha uma peça  ·  " + GameInput.AimLabel() + " abre o menu" : null);
                return;
            }
            if (blocked)
            {
                HideGhost();
                hasPose = false;
                fireWasHeld = true;
                previewTime = -1000f;
                return;
            }
            Ray ray = player.AimRay();
            if (piece.kind == PieceKind.Lock)
            {
                UpdateLockPreview(building, piece, ray);
                return;
            }
            bool freeRotation = BuildText.IsFoundation(piece.kind) || piece.kind == PieceKind.Placeable;
            float yaw = quarterTurns * 90f + (freeRotation ? fineYaw : 0f);
            if (PreviewHolds(building, ray, yaw))
            {
                AskDemolish();
                if (hasPose && activeGhost != null) activeGhost.Pulse(Time.time);
                UpdateHint(previewPiece, lastValid, lastReason);
                ConsumeClick(false);
                return;
            }
            NotePreview(building, ray, yaw);
            UpdateDemolishTarget(ray);
            if (!building.TrySnap(piece, ray, yaw, player.transform.position, out Vector3 position, out Quaternion rotation))
            {
                HideGhost();
                hasPose = false;
                lastValid = false;
                previewPiece = piece;
                lastReason = piece.mount != MountKind.Floor ? BuildText.MountHint(piece.mount) : NoTargetText(piece.kind);
                UpdateHint(piece, false, lastReason);
                ConsumeClick(false);
                return;
            }
            piece = building.Fitted(piece, position, rotation);
            bool valid = building.ValidatePlacement(piece, position, rotation, player, mode != BuildMode.Item, out string reason);
            if (valid && piece.id == Defenses.sentryId) reason = Defenses.PowerNote(position);
            hasPose = true;
            previewPiece = piece;
            posePosition = position;
            poseRotation = rotation;
            poseSpan = building.spanLength;
            lastValid = valid;
            lastReason = reason;
            ShowGhost(piece, position, rotation, valid);
            UpdateHint(piece, valid, reason);
            if (ConsumeClick(true))
            {
                if (valid) Place();
                else Sfx.Play(SfxId.UiError, 0.5f);
            }
        }

        bool PreviewHolds(BuildingSystem building, Ray ray, float yaw)
        {
            if (Time.time - previewTime >= previewRest || GameInput.fireHeld && !fireWasHeld) return false;
            if (previewIndex != selectedIndexValue || previewYaw != yaw || previewChanges != building.changes || previewItems != ItemsVersion()) return false;
            return previewRay.origin.Equals(ray.origin) && previewRay.direction.Equals(ray.direction) && previewFeet.Equals(player.transform.position) && previewEye.Equals(player.eyePosition);
        }

        void NotePreview(BuildingSystem building, Ray ray, float yaw)
        {
            previewTime = Time.time;
            previewIndex = selectedIndexValue;
            previewYaw = yaw;
            previewChanges = building.changes;
            previewItems = ItemsVersion();
            previewRay = ray;
            previewFeet = player.transform.position;
            previewEye = player.eyePosition;
        }

        int ItemsVersion() => player.inventory != null && player.inventory.model != null ? player.inventory.model.version : 0;

        void UpdateLockPreview(BuildingSystem building, BuildPiece piece, Ray ray)
        {
            Door door = StructurePiece.TryGetAimed(ray, building.snapRayLength, out StructurePiece target) ? target.door : null;
            if (door == null || door.lockAnchor == null)
            {
                HideGhost();
                hasPose = false;
                lastValid = false;
                lastReason = NoTargetText(piece.kind);
                UpdateHint(piece, false, lastReason);
                ConsumeClick(false);
                return;
            }
            bool valid = building.CanLock(door, player, out string reason);
            hasPose = true;
            posePosition = door.lockAnchor.position;
            poseRotation = door.lockAnchor.rotation;
            lastValid = valid;
            lastReason = reason;
            ShowGhost(piece, posePosition, poseRotation, valid);
            UpdateHint(piece, valid, reason);
            if (!ConsumeClick(true)) return;
            if (!valid)
            {
                Sfx.Play(SfxId.UiError, 0.5f);
                return;
            }
            if (Time.time < nextPlaceTime || player.inventory == null) return;
            nextPlaceTime = Time.time + placeCooldown;
            PlaceLockRpc(player.inventory.heldLocation, new NetworkObjectReference(door.NetworkObject));
        }

        bool ConsumeClick(bool allowed)
        {
            bool fire = GameInput.fireHeld;
            bool pressed = fire && !fireWasHeld;
            fireWasHeld = fire;
            return allowed && pressed;
        }

        void UpdateDemolishTarget(Ray ray)
        {
            demolishTarget = null;
            if (mode != BuildMode.Pieces) return;
            StructurePiece.TryGetAimed(ray, demolishRange + 3f, out StructurePiece target);
            TryGetSoft(ray, ref target);
            if (target != null && BuildingSystem.IsAlly(target, player)) demolishTarget = target;
            AskDemolish();
        }

        void AskDemolish()
        {
            if (demolishTarget != null && GameInput.dropPressed) DemolishRpc(new NetworkObjectReference(demolishTarget.NetworkObject));
        }

        void Place()
        {
            if (Time.time < nextPlaceTime) return;
            nextPlaceTime = Time.time + placeCooldown;
            if (mode == BuildMode.Item)
            {
                PlayerInventory inventory = player.inventory;
                if (inventory == null) return;
                PlaceItemRpc(inventory.heldLocation, posePosition, poseRotation);
            }
            else
            {
                PlaceRpc(selectedIndexValue, posePosition, poseRotation, poseSpan);
            }
            if (activeGhost != null) activeGhost.Flash();
        }

        [Rpc(SendTo.Server)]
        void PlaceRpc(int pieceIndex, Vector3 position, Quaternion rotation, float span, RpcParams rpcParams = default)
        {
            if (!ServerAccept(rpcParams)) return;
            BuildingSystem building = Game.building;
            BuildPiece piece = PieceAt(pieceIndex);
            if (building == null || piece == null) return;
            building.spanLength = float.IsNaN(span) ? FenceSection.fullLength : Mathf.Clamp(span, FenceSection.shortest, FenceSection.longest);
            if (!building.ServerBuild(piece, position, rotation, player, out string reason)) BuildFailedRpc(BuildingSystem.ToFixed128(reason));
        }

        [Rpc(SendTo.Server)]
        void PlaceItemRpc(ItemLocation from, Vector3 position, Quaternion rotation, RpcParams rpcParams = default)
        {
            if (!ServerAccept(rpcParams)) return;
            BuildingSystem building = Game.building;
            if (building == null) return;
            if (!building.ServerPlaceItem(player, from, position, rotation, out string reason)) BuildFailedRpc(BuildingSystem.ToFixed128(reason));
        }

        [Rpc(SendTo.Server)]
        void PlaceLockRpc(ItemLocation from, NetworkObjectReference target, RpcParams rpcParams = default)
        {
            if (!ServerAccept(rpcParams)) return;
            BuildingSystem building = Game.building;
            if (building == null || !target.TryGet(out NetworkObject networkObject)) return;
            if (!building.ServerPlaceLock(player, from, networkObject.GetComponent<Door>(), out string reason)) BuildFailedRpc(BuildingSystem.ToFixed128(reason));
        }

        [Rpc(SendTo.Server)]
        void DemolishRpc(NetworkObjectReference target, RpcParams rpcParams = default)
        {
            if (!ServerAccept(rpcParams)) return;
            BuildingSystem building = Game.building;
            if (building == null || !target.TryGet(out NetworkObject networkObject)) return;
            StructurePiece piece = networkObject.GetComponent<StructurePiece>();
            if (piece == null) return;
            if (!building.ServerDemolish(piece, player, out string reason)) BuildFailedRpc(BuildingSystem.ToFixed128(reason));
        }

        [Rpc(SendTo.Owner)]
        void BuildFailedRpc(FixedString128Bytes reason)
        {
            string text = reason.ToString();
            GameEvents.Notify(string.IsNullOrEmpty(text) ? "Não foi possível construir" : text, UiTheme.bad);
            Sfx.Play(SfxId.UiError, 0.7f);
        }

        bool ServerAccept(RpcParams rpcParams)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId) return false;
            if (player == null) player = GetComponent<PlayerAgent>();
            if (player == null || !player.isAlive) return false;
            if (Time.time < serverNextAction) return false;
            serverNextAction = Time.time + serverActionInterval;
            return true;
        }

        void ShowGhost(BuildPiece piece, Vector3 position, Quaternion rotation, bool valid)
        {
            BuildGhost ghost = GhostFor(piece, Catalog().IndexOf(piece.id));
            if (ghost == null) return;
            bool switched = activeGhost != ghost;
            if (switched)
            {
                HideGhost();
                activeGhost = ghost;
                ghost.gameObject.SetActive(true);
                fittedPosition = new Vector3(float.MaxValue, 0f, 0f);
            }
            ghost.transform.SetPositionAndRotation(position, rotation);
            if (piece.id == Defenses.wireId && ghost.TryGetComponent(out WireShape wire))
            {
                wire.Show(Game.building.WallTopAt(position));
                ghost.transform.localScale = Game.building.PlacementScale(piece, position, rotation);
            }
            else if (piece.group == BuildGroup.Farm && ghost.TryGetComponent(out FenceShape fence)) fence.Show(Game.building.spanLength);
            else if (piece.group == BuildGroup.Defense) GroundLean.Fit(ghost.transform, piece.id);
            if (piece.kind == PieceKind.Door && Game.building != null) ghost.transform.localScale = Game.building.PlacementScale(piece, position, rotation);
            if (ghost.lowParts.Length > 0 && Game.building != null) StructurePiece.ShowParts(ghost.lowParts, ghost.tallParts, Game.building.StandsLow(position, rotation, Game.building.TemplateOf(piece).slanted));
            if (ghost.stilts.Length > 0 && ((position - fittedPosition).sqrMagnitude > 0.0001f || Quaternion.Angle(rotation, fittedRotation) > 0.1f))
            {
                BuildingSystem.FitStilts(ghost.stilts);
                fittedPosition = position;
                fittedRotation = rotation;
            }
            if (switched || valid != ghostShownValid)
            {
                ghost.SetMaterial(valid ? ValidMaterial() : InvalidMaterial());
                ghostShownValid = valid;
            }
            ghost.Pulse(Time.time);
        }

        void HideGhost()
        {
            if (activeGhost != null) activeGhost.gameObject.SetActive(false);
            activeGhost = null;
        }

        BuildGhost GhostFor(BuildPiece piece, int index)
        {
            if (ghosts.TryGetValue(index, out BuildGhost ghost) && ghost != null) return ghost;
            if (piece.ghostPrefab == null) return null;
            GameObject instance = Instantiate(piece.ghostPrefab);
            instance.name = "Fantasma_" + piece.id;
            ghost = instance.GetComponent<BuildGhost>();
            if (ghost == null) ghost = instance.AddComponent<BuildGhost>();
            instance.SetActive(false);
            ghosts[index] = ghost;
            return ghost;
        }

        void DestroyGhosts()
        {
            foreach (BuildGhost ghost in ghosts.Values)
            {
                if (ghost != null) Destroy(ghost.gameObject);
            }
            ghosts.Clear();
            activeGhost = null;
        }

        Material ValidMaterial()
        {
            if (ghostValidMaterial != null) return ghostValidMaterial;
            BuildCatalog catalog = Catalog();
            return catalog != null ? catalog.ghostValidMaterial : null;
        }

        Material InvalidMaterial()
        {
            if (ghostInvalidMaterial != null) return ghostInvalidMaterial;
            BuildCatalog catalog = Catalog();
            return catalog != null ? catalog.ghostInvalidMaterial : null;
        }

        void UpdateHint(BuildPiece piece, bool valid, string reason)
        {
            int index = piece != null ? Catalog().IndexOf(piece.id) : -1;
            int have = HaveHash(piece);
            if (hintVersion == GameInput.bindingsVersion && index == hintPiece && valid == hintValid && string.Equals(reason, hintReason) && have == hintHave && mode == hintMode && demolishTarget == hintDemolish) return;
            hintVersion = GameInput.bindingsVersion;
            hintPiece = index;
            hintValid = valid;
            hintReason = reason;
            hintHave = have;
            hintMode = mode;
            hintDemolish = demolishTarget;
            hintText = BuildHint(piece, valid, reason);
        }

        void ResetHint()
        {
            previewTime = -1000f;
            hintPiece = -2;
            hintHave = -1;
            hintReason = null;
            hintDemolish = null;
        }

        string BuildHint(BuildPiece piece, bool valid, string reason)
        {
            const string separator = "   ·   ";
            StringBuilder text = hintBuilder;
            text.Length = 0;
            keyHints.Clear();
            if (piece == null)
            {
                text.Append(string.IsNullOrEmpty(reason) ? "Escolha uma peça" : reason);
                return text.ToString();
            }
            text.Append("<b>").Append(piece.displayName).Append("</b>");
            if (mode != BuildMode.Item) AppendCost(text, piece, separator);
            if (!string.IsNullOrEmpty(reason)) text.Append(separator).Append(Colored(reason, valid ? UiTheme.accent : UiTheme.bad));
            AddKeyHint(GameInput.FireLabel(), mode == BuildMode.Item ? "coloca" : "constrói");
            bool flips = BuildText.IsWallLike(piece.kind) || piece.kind == PieceKind.Door;
            if (piece.kind != PieceKind.Lock && piece.mount != MountKind.Wall) AddKeyHint(GameInput.KeyLabel(GameButton.Rotate), flips ? "inverte" : "gira");
            if (mode != BuildMode.Pieces) return text.ToString();
            AddKeyHint(GameInput.AimLabel(), "peças");
            if (demolishTarget != null) AddKeyHint(GameInput.KeyLabel(GameButton.Drop), demolishTarget.kind == PieceKind.Placeable ? "recolhe" : "demole");
            return text.ToString();
        }

        void AddKeyHint(string key, string action)
        {
            keyHints.Add(key);
            keyHints.Add(action);
        }

        void AppendCost(StringBuilder text, BuildPiece piece, string separator)
        {
            if (piece.cost == null || piece.cost.Length == 0) return;
            ItemDatabase items = Game.items;
            InventoryModel model = player != null && player.inventory != null ? player.inventory.model : null;
            bool first = true;
            for (int i = 0; i < piece.cost.Length; i++)
            {
                Ingredient ingredient = piece.cost[i];
                if (IsMissing(ingredient) || ingredient.item == null || ingredient.amount <= 0) continue;
                ushort item = items != null ? items.IndexOf(ingredient.item) : (ushort)0;
                int have = model != null && item != 0 ? model.Count(item) : 0;
                text.Append(first ? separator : ", ");
                first = false;
                string line = ingredient.amount + " " + ingredient.item.displayName + " (" + have + ")";
                text.Append(have >= ingredient.amount ? line : Colored(line, UiTheme.bad));
            }
        }

        int HaveHash(BuildPiece piece)
        {
            if (piece == null || piece.cost == null || mode == BuildMode.Item) return 0;
            ItemDatabase items = Game.items;
            InventoryModel model = player != null && player.inventory != null ? player.inventory.model : null;
            if (items == null || model == null) return 0;
            int hash = 17;
            for (int i = 0; i < piece.cost.Length; i++)
            {
                Ingredient ingredient = piece.cost[i];
                if (IsMissing(ingredient) || ingredient.item == null) continue;
                ushort item = items.IndexOf(ingredient.item);
                hash = hash * 31 + (item != 0 ? model.Count(item) : 0);
            }
            return hash;
        }

        static string Colored(string value, Color color) => UiKit.Colored(value, color);

        static bool IsMissing<T>(T value) => value == null;

        static string NoTargetText(PieceKind kind)
        {
            switch (kind)
            {
                case PieceKind.Foundation:
                case PieceKind.DiagonalFoundation: return "Mire no chão ou ao lado de outra fundação";
                case PieceKind.Ramp: return "Mire em um piso, ao lado dele ou em cima de uma parede";
                case PieceKind.DiagonalFloor: return "Mire no topo das paredes ou ao lado de outro piso";
                case PieceKind.HalfWall:
                case PieceKind.DiagonalWall:
                case PieceKind.Wall:
                case PieceKind.Doorway:
                case PieceKind.Window: return "Mire na borda de um piso ou em cima de uma parede";
                case PieceKind.Floor: return "Mire no topo das paredes";
                case PieceKind.Stairs: return "Mire em uma fundação ou piso livre";
                case PieceKind.Door: return "Mire em um batente sem porta";
                case PieceKind.Lock: return "Mire em uma porta sua";
                default: return "Mire em uma superfície plana";
            }
        }

        bool IsMenuOpen()
        {
            UiRoot ui = Game.ui;
            return ui != null && ui.buildMenu != null && ui.buildMenu.isOpen;
        }

        void CloseMenu()
        {
            if (IsMenuOpen()) Game.ui.buildMenu.Close();
        }

        int FirstPieceIndex()
        {
            BuildCatalog catalog = Catalog();
            if (catalog == null || catalog.pieces == null) return -1;
            for (int i = 0; i < catalog.pieces.Length; i++)
            {
                BuildPiece piece = catalog.pieces[i];
                if (piece != null && piece.kind == PieceKind.Foundation) return i;
            }
            return catalog.pieces.Length > 0 ? 0 : -1;
        }

        static BuildCatalog Catalog() => Game.building != null ? Game.building.catalog : Game.data != null ? Game.data.buildCatalog : null;

        static BuildPiece PieceAt(int index)
        {
            BuildCatalog catalog = Catalog();
            return catalog != null ? catalog.Get(index) : null;
        }
    }
}
