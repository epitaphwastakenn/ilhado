using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        const float lockHold = 0.45f;
        const float lockRefresh = 0.4f;

        public NetworkVariable<bool> locked = new NetworkVariable<bool>(false);
        public NetworkVariable<FixedString32Bytes> lockOwner = new NetworkVariable<FixedString32Bytes>();
        public NetworkVariable<int> lockGroup = new NetworkVariable<int>();

        float lockPressed = -1f;
        float nextLock;
        float lockCheck;

        public bool isLocked => IsSpawned && locked.Value;
        public virtual bool pilotLocksWithReload => armament == null || !armament.Mans(0);

        string lockedWord => feminine ? "Trancada" : "Trancado";

        public bool IsAllowed(PlayerAgent player)
        {
            if (player == null) return false;
            if (!isLocked) return true;
            string owner = lockOwner.Value.ToString();
            if (Game.groups != null) return Game.groups.IsAllyOf(owner, lockGroup.Value, player);
            return BuildingSystem.SameName(owner, player.displayName) || lockGroup.Value != 0 && lockGroup.Value == player.groupId.Value;
        }

        string LockHint() => isLocked ? "   (segure para destrancar)" : "   (segure para trancar)";

        protected string LockKeyHint() => pilotLocksWithReload ? "   " + Key(GameButton.Reload) + (isLocked ? " destrancar" : " trancar") : string.Empty;

        void BeginInteract()
        {
            PlayerAgent viewer = Game.localPlayer;
            if (viewer == null || viewer.seat == null || !viewer.seat.justLeft) lockPressed = Time.time;
        }

        void TickLockHold()
        {
            if (lockPressed < 0f) return;
            PlayerAgent viewer = Game.localPlayer;
            if (viewer == null || !CanInteract(viewer) || UiFocus.gameplayBlocked || !InReach(viewer, boardRange))
            {
                lockPressed = -1f;
                return;
            }
            if (!GameInput.RawHeld(GameButton.Interact))
            {
                lockPressed = -1f;
                viewer.seat.RequestEnterRpc(NetworkObjectId);
                return;
            }
            if (Time.time - lockPressed < lockHold) return;
            lockPressed = -1f;
            AskLock();
        }

        public void AskLock()
        {
            if (IsSpawned) RequestLockRpc(!locked.Value);
        }

        [Rpc(SendTo.Server)]
        void RequestLockRpc(bool wanted, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || player.seat == null || !isRunnable || locked.Value == wanted || Time.time < nextLock) return;
            bool aboard = player.seat.isSeated && player.seat.vehicle == this;
            if (!aboard && (player.seat.isLinked || !InReach(player, boardRange))) return;
            nextLock = Time.time + 0.3f;
            if (!IsAllowed(player))
            {
                TellLocked(player);
                return;
            }
            if (wanted && StrangerAboard(player))
            {
                Tell(player, "Tem gente de fora do seu grupo aí dentro.", UiTheme.bad);
                return;
            }
            if (wanted)
            {
                lockOwner.Value = BuildingSystem.ToFixed32(player.displayName);
                lockGroup.Value = player.groupId.Value;
            }
            locked.Value = wanted;
            LockFxRpc(wanted);
            string state = feminine ? wanted ? "trancada" : "destrancada" : wanted ? "trancado" : "destrancado";
            Tell(player, displayName + " " + state + (wanted ? ": só você e seu grupo entram." : "."), UiTheme.good);
        }

        bool StrangerAboard(PlayerAgent owner)
        {
            for (int i = 0; i < seats.Length; i++)
            {
                PlayerAgent occupant = seats[i].occupant;
                if (occupant == null || occupant == owner) continue;
                bool friend = Game.groups != null ? Game.groups.AreAllies(owner, occupant) : owner.groupId.Value != 0 && owner.groupId.Value == occupant.groupId.Value;
                if (!friend) return true;
            }
            return false;
        }

        public void TellLocked(PlayerAgent player) => Tell(player, lockedWord + ": só o dono e o grupo dele entram.", UiTheme.bad);

        public void ServerUnlock()
        {
            if (!IsServer || !IsSpawned || !locked.Value) return;
            locked.Value = false;
            lockOwner.Value = default;
            lockGroup.Value = 0;
            LockFxRpc(false);
        }

        void TickLockGroup(float step)
        {
            if (!locked.Value) return;
            lockCheck -= step;
            if (lockCheck > 0f) return;
            lockCheck = lockRefresh;
            PlayerAgent owner = Game.FindPlayerByName(lockOwner.Value.ToString());
            if (owner != null && lockGroup.Value != owner.groupId.Value) lockGroup.Value = owner.groupId.Value;
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void LockFxRpc(bool closing)
        {
            Vector3 point = center;
            Sfx.PlayAt(SfxId.ReloadEnd, point, 0.9f, closing ? 0.8f : 1.05f);
            Sfx.PlayAt(SfxId.CarDoor, point, 0.35f, closing ? 1.25f : 1.45f);
        }

        internal virtual void ServerCapture(VehicleSave save)
        {
            save.locked = locked.Value;
            save.lockOwner = locked.Value ? lockOwner.Value.ToString() : string.Empty;
            save.lockGroup = locked.Value ? lockGroup.Value : 0;
        }

        internal virtual void ServerRestore(VehicleSave save)
        {
            if (!IsServer || !save.locked || string.IsNullOrEmpty(save.lockOwner)) return;
            lockOwner.Value = BuildingSystem.ToFixed32(save.lockOwner);
            lockGroup.Value = save.lockGroup;
            locked.Value = true;
        }
    }
}
