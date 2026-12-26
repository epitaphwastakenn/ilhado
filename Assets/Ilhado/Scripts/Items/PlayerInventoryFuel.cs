using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum FuelJob : byte
    {
        None,
        Vehicle,
        Generator,
        Pump
    }

    public partial class PlayerInventory
    {
        const float fuelTap = 0.3f;
        const float fuelStep = 0.1f;
        const float fuelGrace = 0.35f;
        const float fuelVoiceRange = 14f;

        [System.NonSerialized] readonly NetworkVariable<byte> fuelJobValue = new NetworkVariable<byte>();

        ItemLocation fuelDirtyAt = ItemLocation.none;
        Vehicle fuelVehicle;
        Generator fuelGenerator;
        Vector3 fuelPump;
        SoundLoop pourVoice;
        SoundLoop fillVoice;
        float fuelDebt;
        float fuelClock;
        float fuelMoved;
        float fuelAway;
        float fuelHeld;
        bool fuelHolding;
        bool fuelFromEmpty;
        bool fuelByHand;

        public FuelJob fuelJob => (FuelJob)fuelJobValue.Value;
        public bool isFueling => fuelJobValue.Value != 0;
        public bool isPouring => fuelJob == FuelJob.Vehicle || fuelJob == FuelJob.Generator;
        public bool isFillingCan => fuelJob == FuelJob.Pump;

        public void AskFuel(FuelJob job, NetworkBehaviour target, Vector3 pump)
        {
            if (!IsOwner || !IsSpawned) return;
            if (isFueling)
            {
                StopFuelRpc();
                return;
            }
            fuelHeld = 0f;
            fuelHolding = true;
            StartFuelRpc((byte)job, target != null ? target.NetworkObjectId : 0, pump);
        }

        public bool TryFuelCan(bool forPouring, out ItemLocation location, out ItemStack stack)
        {
            location = heldLocation;
            stack = heldStack;
            ItemDefinition held = stack.isEmpty ? null : stack.definition;
            if (!location.isNone && FuelCan.Is(held) && (forPouring ? FuelCan.Left(held, stack) : FuelCan.Room(held, stack)) > 0f) return true;
            return FuelCan.TryBest(model, forPouring, out location, out stack);
        }

        public void ServerSetFuel(ItemLocation location, ItemDefinition item, float left)
        {
            if (!IsServer || !model.TrySetData(location, FuelCan.Used(item, left))) return;
            visualsDirty = true;
            if (left < 0.05f || !fuelDirtyAt.isNone && !fuelDirtyAt.Equals(location)) structureDirty = true;
            fuelDirtyAt = location;
        }

        [Rpc(SendTo.Server)]
        void StartFuelRpc(byte job, ulong target, Vector3 pump, RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams) || isFueling || job == 0 || job > (byte)FuelJob.Pump) return;
            fuelVehicle = null;
            fuelGenerator = null;
            fuelPump = pump;
            NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(target, out NetworkObject found);
            if (job == (byte)FuelJob.Vehicle && (found == null || !found.TryGetComponent(out fuelVehicle) || !fuelVehicle.ServerInReach(player))) return;
            if (job == (byte)FuelJob.Generator && (found == null || !found.TryGetComponent(out fuelGenerator) || !fuelGenerator.ServerWelcomes(player))) return;
            if (job == (byte)FuelJob.Pump && !VehicleSystem.ServerPumpAt(player, pump)) return;
            if (!FuelReaches((FuelJob)job) || FuelRoom((FuelJob)job) < 0.1f || !TryFuelCan(job != (byte)FuelJob.Pump, out _, out _)) return;
            fuelDebt = 0f;
            fuelClock = 0f;
            fuelMoved = 0f;
            fuelAway = 0f;
            fuelByHand = FuelCan.Is(heldStack);
            fuelFromEmpty = fuelGenerator != null && fuelGenerator.fuel.Value <= 0f;
            fuelJobValue.Value = job;
        }

        [Rpc(SendTo.Server)]
        void StopFuelRpc(RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId == OwnerClientId) ServerEndFuel();
        }

        bool FuelReaches(FuelJob job)
        {
            if (player == null || !player.isAlive || player.seat != null && player.seat.isLinked) return false;
            switch (job)
            {
                case FuelJob.Vehicle: return fuelVehicle != null && fuelVehicle.isRunnable && fuelVehicle.speed < Vehicle.boardSpeed && fuelVehicle.InReach(player, Vehicle.boardRange + 0.6f);
                case FuelJob.Generator: return fuelGenerator != null && fuelGenerator.isUsable && (player.eyePosition - fuelGenerator.piece.center).sqrMagnitude < 36f;
                default: return (player.eyePosition - fuelPump).sqrMagnitude < 30f;
            }
        }

        bool FuelTarget(FuelJob job) => player != null && player.isAlive && (job != FuelJob.Vehicle || fuelVehicle != null) && (job != FuelJob.Generator || fuelGenerator != null);

        float FuelRoom(FuelJob job)
        {
            if (job == FuelJob.Vehicle) return fuelVehicle.tankLiters - fuelVehicle.fuel.Value;
            return job == FuelJob.Generator ? fuelGenerator.room : float.MaxValue;
        }

        void ServerFuel(float dt)
        {
            FuelJob job = fuelJob;
            if (job == FuelJob.None) return;
            bool reaches = FuelReaches(job);
            fuelAway = reaches ? 0f : fuelAway + dt;
            if (!reaches && fuelAway < fuelGrace && FuelTarget(job)) return;
            if (!reaches || fuelByHand && !FuelCan.Is(heldStack) || !TryFuelCan(job != FuelJob.Pump, out ItemLocation location, out ItemStack stack))
            {
                ServerEndFuel();
                return;
            }
            ItemDefinition can = stack.definition;
            fuelDebt += dt * (job == FuelJob.Pump ? FuelCan.FillRate(can) : FuelCan.PourRate(can));
            fuelClock += dt;
            if (fuelClock < fuelStep) return;
            fuelClock = 0f;
            float left = FuelCan.Left(can, stack);
            float limit = job == FuelJob.Pump ? FuelCan.Room(can, stack) : Mathf.Min(left, FuelRoom(job));
            float liters = Mathf.Floor(Mathf.Min(fuelDebt, limit) * 10f + 0.01f) * 0.1f;
            fuelDebt = Mathf.Max(0f, fuelDebt - liters);
            if (job == FuelJob.Vehicle) fuelVehicle.ServerFill(liters);
            else if (job == FuelJob.Generator) fuelGenerator.ServerPour(liters);
            ServerSetFuel(location, can, job == FuelJob.Pump ? left + liters : left - liters);
            fuelMoved += liters;
            if (job != FuelJob.Pump && FuelRoom(job) < 0.1f || !TryFuelCan(job != FuelJob.Pump, out _, out _)) ServerEndFuel();
        }

        void ServerEndFuel()
        {
            FuelJob job = fuelJob;
            if (job == FuelJob.None) return;
            fuelJobValue.Value = 0;
            if (fuelMoved > 0f)
            {
                if (job == FuelJob.Vehicle && fuelVehicle != null) ServerFeedback("Tanque: " + FuelCan.Whole(fuelVehicle.fuel.Value) + " de " + Mathf.RoundToInt(fuelVehicle.tankLiters) + " L." + CanNote(), 1, noSound);
                else if (job == FuelJob.Generator && fuelGenerator != null)
                {
                    if (fuelFromEmpty) fuelGenerator.ServerSwitch(true);
                    ServerFeedback("Gerador: " + FuelCan.Whole(fuelGenerator.fuel.Value) + " de " + Mathf.RoundToInt(fuelGenerator.tankLiters) + " L." + CanNote(), 1, noSound);
                }
                else if (job == FuelJob.Pump) ServerFeedback("Encheu " + FuelCan.Whole(fuelMoved) + " L no galão." + CanNote(), 1, noSound);
            }
            fuelVehicle = null;
            fuelGenerator = null;
        }

        string CanNote()
        {
            ItemStack stack = heldStack;
            ItemDefinition item = stack.isEmpty ? null : stack.definition;
            if (!FuelCan.Is(item)) return string.Empty;
            return FuelCan.Left(item, stack) <= 0f ? " O galão ficou vazio." : " No galão: " + FuelCan.Amount(item, stack) + ".";
        }

        void UpdateFuel()
        {
            if (IsServer) ServerFuel(Time.deltaTime);
            if (IsOwner && fuelHolding)
            {
                fuelHolding = GameInput.RawHeld(GameButton.Interact);
                if (fuelHolding) fuelHeld += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                else if (fuelHeld > fuelTap) StopFuelRpc();
            }
            Voice(ref pourVoice, SfxId.FuelPour, isPouring);
            Voice(ref fillVoice, SfxId.FuelFill, isFillingCan);
        }

        void Voice(ref SoundLoop voice, SfxId sound, bool wanted)
        {
            if (voice == null)
            {
                if (!wanted) return;
                voice = SoundLoop.Attach(transform, sound, fuelVoiceRange);
                voice.transform.localPosition = new Vector3(0.1f, 1f, 0.6f);
                voice.fadeIn = 0.15f;
                voice.fadeOut = 0.3f;
            }
            if (voice.isPlaying == wanted) return;
            if (wanted) voice.Play();
            else voice.Stop();
        }
    }
}
