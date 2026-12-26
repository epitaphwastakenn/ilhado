using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum DoorLockKind : byte
    {
        None,
        Padlock,
        Keypad
    }

    public partial class Door
    {
        public const string padlockId = "cadeado";
        public const string keypadId = "teclado";
        public const int codeLength = 4;
        const int maxLockUsers = 32;
        const float codeInterval = 0.7f;
        const float holdSeconds = 0.4f;

        public Transform lockAnchor;
        public GameObject[] padlockModels = new GameObject[0];
        public GameObject[] keypadModels = new GameObject[0];
        public GameObject shockFxPrefab;
        public float shockDamage = 6f;

        public NetworkVariable<DoorLockKind> lockKind = new NetworkVariable<DoorLockKind>();
        public NetworkVariable<FixedString32Bytes> lockOwner = new NetworkVariable<FixedString32Bytes>();
        public NetworkVariable<int> lockGroup = new NetworkVariable<int>();
        public NetworkVariable<bool> lockShared = new NetworkVariable<bool>();
        public NetworkVariable<bool> lockHasCode = new NetworkVariable<bool>();
        public NetworkList<FixedString32Bytes> lockUsers = new NetworkList<FixedString32Bytes>();

        string lockCode = "";
        string lockOwnerText = "";
        float nextCodeTime;
        float nextManageTime;
        float holdStart;
        bool holding;

        public StructurePiece structure => piece;
        public string lockOwnerName => lockOwnerText;
        public bool isLocked => lockKind.Value != DoorLockKind.None;

        void SpawnLock()
        {
            lockKind.OnValueChanged += OnLockKindChanged;
            lockOwner.OnValueChanged += OnLockOwnerChanged;
            lockOwnerText = lockOwner.Value.ToString();
            ShowLock();
        }

        void DespawnLock()
        {
            lockKind.OnValueChanged -= OnLockKindChanged;
            lockOwner.OnValueChanged -= OnLockOwnerChanged;
            holding = false;
        }

        public bool IsLockOwner(PlayerAgent viewer) => viewer != null && isLocked && BuildingSystem.SameName(lockOwnerText, viewer.displayName);

        bool IsLockAlly(PlayerAgent viewer)
        {
            if (Game.groups != null) return Game.groups.IsAllyOf(lockOwnerText, lockGroup.Value, viewer);
            return lockGroup.Value != 0 && lockGroup.Value == viewer.groupId.Value;
        }

        bool KnowsCode(PlayerAgent viewer)
        {
            for (int i = 0; i < lockUsers.Count; i++)
            {
                if (BuildingSystem.SameName(lockUsers[i].ToString(), viewer.displayName)) return true;
            }
            return false;
        }

        public bool IsAllowed(PlayerAgent viewer)
        {
            if (viewer == null) return false;
            switch (lockKind.Value)
            {
                case DoorLockKind.Padlock: return IsLockOwner(viewer) || (lockShared.Value && IsLockAlly(viewer));
                case DoorLockKind.Keypad: return IsLockOwner(viewer) || IsLockAlly(viewer) || KnowsCode(viewer);
                default: return piece == null || piece.tier == BuildTier.Wood || BuildingSystem.IsAlly(piece, viewer);
            }
        }

        string LockedPrompt()
        {
            switch (lockKind.Value)
            {
                case DoorLockKind.Padlock: return "Trancada com cadeado";
                case DoorLockKind.Keypad: return lockHasCode.Value ? "[E] Digitar o código" : "Trancada com teclado";
                default: return "Trancada: só o dono ou o grupo dele abre";
            }
        }

        void TickHold()
        {
            if (!holding) return;
            PlayerAgent viewer = Game.localPlayer;
            if (viewer == null || !viewer.isAlive || UiFocus.gameplayBlocked || !IsLockOwner(viewer))
            {
                holding = false;
                return;
            }
            if (!GameInput.RawHeld(GameButton.Interact))
            {
                holding = false;
                AskToggle();
                return;
            }
            if (Time.time - holdStart < holdSeconds) return;
            holding = false;
            OpenLockScreen();
        }

        void OpenLockScreen()
        {
            if (Game.ui != null) Game.ui.OpenDoorLock(this);
        }

        public void ServerInstallLock(DoorLockKind kind, PlayerAgent player)
        {
            if (!IsServer || player == null || kind == DoorLockKind.None) return;
            lockOwner.Value = BuildingSystem.ToFixed32(player.displayName);
            lockOwnerText = player.displayName;
            lockGroup.Value = player.groupId.Value;
            lockShared.Value = false;
            lockHasCode.Value = false;
            lockCode = "";
            lockUsers.Clear();
            lockKind.Value = kind;
            open.Value = false;
            LockInstalledRpc(kind, RpcTarget.Single(player.OwnerClientId, RpcTargetUse.Temp));
        }

        public void ServerReturnLock(PlayerAgent player)
        {
            if (!IsServer || !isLocked) return;
            string itemId = lockKind.Value == DoorLockKind.Keypad ? keypadId : padlockId;
            lockKind.Value = DoorLockKind.None;
            lockHasCode.Value = false;
            lockShared.Value = false;
            lockCode = "";
            lockUsers.Clear();
            ResourceSystem.Give(player, itemId, 1);
        }

        public void ServerSyncLockGroup()
        {
            if (!IsServer || !isLocked) return;
            PlayerAgent player = Game.FindPlayerByName(lockOwnerText);
            if (player != null && lockGroup.Value != player.groupId.Value) lockGroup.Value = player.groupId.Value;
        }

        public void ServerSyncLockGroup(string playerName, int group)
        {
            if (IsServer && isLocked && BuildingSystem.SameName(lockOwnerText, playerName) && lockGroup.Value != group) lockGroup.Value = group;
        }

        public void ServerReclaimLock()
        {
            if (!IsServer || !isLocked || piece == null || GroupManager.isCoop) return;
            string owner = piece.ownerDisplayName;
            int group = piece.groupId.Value;
            if (string.IsNullOrEmpty(owner) || BuildingSystem.SameName(lockOwnerText, owner) || (lockGroup.Value != 0 && lockGroup.Value == group)) return;
            lockOwner.Value = BuildingSystem.ToFixed32(owner);
            lockOwnerText = owner;
            lockGroup.Value = group;
            lockCode = "";
            lockHasCode.Value = false;
            lockUsers.Clear();
        }

        public void ServerCapture(StructureSave save)
        {
            save.doorOpen = open.Value;
            save.lockKind = (int)lockKind.Value;
            if (!isLocked) return;
            save.lockOwner = lockOwnerText;
            save.lockGroup = lockGroup.Value;
            save.lockShared = lockShared.Value;
            save.lockCode = lockCode;
            for (int i = 0; i < lockUsers.Count; i++) save.lockUsers.Add(lockUsers[i].ToString());
        }

        public void ServerRestoreLock(StructureSave save)
        {
            if (!IsServer || save.lockKind <= 0 || save.lockKind > (int)DoorLockKind.Keypad) return;
            lockOwner.Value = BuildingSystem.ToFixed32(save.lockOwner);
            lockOwnerText = save.lockOwner ?? "";
            lockGroup.Value = save.lockGroup;
            lockShared.Value = save.lockShared;
            lockCode = IsCode(save.lockCode) ? save.lockCode : "";
            lockHasCode.Value = lockCode.Length > 0;
            if (save.lockUsers != null)
            {
                for (int i = 0; i < save.lockUsers.Count && i < maxLockUsers; i++) lockUsers.Add(BuildingSystem.ToFixed32(save.lockUsers[i]));
            }
            lockKind.Value = (DoorLockKind)save.lockKind;
        }

        public static bool IsCode(string text)
        {
            if (text == null || text.Length != codeLength) return false;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] < '0' || text[i] > '9') return false;
            }
            return true;
        }

        PlayerAgent ServerUser(RpcParams rpcParams, bool ownerOnly)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || piece == null || !piece.isAlive || !isLocked) return null;
            if (Vector3.Distance(player.eyePosition, piece.center) > interactRange + 1.5f || !InteractSight.ServerReaches(player, this)) return null;
            return ownerOnly && !IsLockOwner(player) ? null : player;
        }

        bool ManageReady()
        {
            if (Time.time < nextManageTime) return false;
            nextManageTime = Time.time + 0.2f;
            return true;
        }

        [Rpc(SendTo.Server)]
        public void RequestShareRpc(bool shared, RpcParams rpcParams = default)
        {
            if (ServerUser(rpcParams, true) == null || !ManageReady()) return;
            lockShared.Value = shared;
        }

        [Rpc(SendTo.Server)]
        public void RequestCodeRpc(FixedString32Bytes code, RpcParams rpcParams = default)
        {
            string text = code.ToString();
            if (!IsCode(text) || ServerUser(rpcParams, true) == null || lockKind.Value != DoorLockKind.Keypad || !ManageReady()) return;
            lockCode = text;
            lockHasCode.Value = true;
            lockUsers.Clear();
            CodeResultRpc(true, true, RpcTarget.Single(rpcParams.Receive.SenderClientId, RpcTargetUse.Temp));
        }

        [Rpc(SendTo.Server)]
        public void RequestRemoveRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = ServerUser(rpcParams, true);
            if (player == null || !ManageReady()) return;
            ServerReturnLock(player);
        }

        [Rpc(SendTo.Server)]
        public void RequestEnterRpc(FixedString32Bytes code, RpcParams rpcParams = default)
        {
            PlayerAgent player = ServerUser(rpcParams, false);
            if (player == null || lockKind.Value != DoorLockKind.Keypad || !lockHasCode.Value || Time.time < nextCodeTime) return;
            nextCodeTime = Time.time + codeInterval;
            string text = code.ToString();
            if (!IsCode(text)) return;
            bool right = text == lockCode;
            CodeResultRpc(right, false, RpcTarget.Single(rpcParams.Receive.SenderClientId, RpcTargetUse.Temp));
            if (!right)
            {
                Vector3 point = LockPoint();
                Vector3 push = player.transform.position - transform.position;
                push.y = 0f;
                if (player.vitals != null) player.vitals.ApplyDamage(new DamageInfo(shockDamage, point, push.normalized, DamageSource.Melee));
                ShockFxRpc(point);
                return;
            }
            if (!IsAllowed(player))
            {
                while (lockUsers.Count >= maxLockUsers) lockUsers.RemoveAt(0);
                lockUsers.Add(BuildingSystem.ToFixed32(player.displayName));
            }
            open.Value = true;
        }

        [Rpc(SendTo.SpecifiedInParams)]
        void LockInstalledRpc(DoorLockKind kind, RpcParams rpcParams)
        {
            Sfx.Play(SfxId.HammerHit, 0.7f, 1.25f);
            if (kind == DoorLockKind.Keypad)
            {
                GameEvents.Notify("Teclado instalado: escolha um código de 4 números", UiTheme.good);
                OpenLockScreen();
                return;
            }
            GameEvents.Notify("Cadeado instalado. Segure " + GameInput.KeyLabel(GameButton.Interact) + " na porta para liberar o grupo", UiTheme.good);
        }

        [Rpc(SendTo.SpecifiedInParams)]
        void CodeResultRpc(bool right, bool changed, RpcParams rpcParams)
        {
            if (Game.ui != null && Game.ui.doorLock != null) Game.ui.doorLock.ShowResult(this, right);
            Sfx.Play(right ? SfxId.UiConfirm : SfxId.UiError, 0.8f);
            if (right && !changed) PassCode();
            if (!right) GameEvents.Notify("Código errado", UiTheme.bad);
            else GameEvents.Notify(changed ? "Código salvo" : "Código certo: esta porta vai lembrar de você", UiTheme.good);
        }

        void PassCode()
        {
            askedAt = Time.time;
            if (!open.Value || Time.time - openedAt > DoorPass.askWindow) return;
            pass.Begin(leaves, DoorPass.openerSeconds);
            Stir();
        }

        [Rpc(SendTo.ClientsAndHost)]
        void ShockFxRpc(Vector3 point)
        {
            Sfx.PlayAt(SfxId.Zap, point, 0.9f, 1.1f);
            if (shockFxPrefab != null) Vfx.Spawn(shockFxPrefab, point, transform.rotation);
        }

        Vector3 LockPoint() => lockAnchor != null ? lockAnchor.position : transform.position + Vector3.up * 1.2f;

        void OnLockKindChanged(DoorLockKind previous, DoorLockKind current)
        {
            ShowLock();
            if (previous != DoorLockKind.None && current == DoorLockKind.None) Sfx.PlayAt(SfxId.ReloadEnd, LockPoint(), 0.8f, 0.9f);
        }

        void OnLockOwnerChanged(FixedString32Bytes previous, FixedString32Bytes current) => lockOwnerText = current.ToString();

        void ShowLock()
        {
            for (int i = 0; i < padlockModels.Length; i++) padlockModels[i].SetActive(lockKind.Value == DoorLockKind.Padlock);
            for (int i = 0; i < keypadModels.Length; i++) keypadModels[i].SetActive(lockKind.Value == DoorLockKind.Keypad);
        }
    }
}
