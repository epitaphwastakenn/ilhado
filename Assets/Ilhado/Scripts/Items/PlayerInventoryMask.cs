using Unity.Netcode;

namespace Ilhado
{
    public partial class PlayerInventory
    {
        const float maskStep = 1f;

        float maskDebt;
        bool maskDataDirty;

        static ItemLocation maskLocation => ItemLocation.AtEquip(EquipSlot.Mask);

        public void ServerWearMask(float seconds)
        {
            if (!IsServer || !GasMask.TryWorn(player, out ItemStack mask)) return;
            maskDebt += seconds;
            if (maskDebt < maskStep && GasMask.Seconds(GasMask.full - mask.data) > maskDebt) return;
            int steps = GasMask.Steps(maskDebt);
            maskDebt -= GasMask.Seconds(steps);
            int spent = mask.data + steps;
            if (spent >= GasMask.full)
            {
                ServerBreakMask();
                return;
            }
            int before = GasMask.Stage(GasMask.Left(mask));
            if (!model.TrySetData(maskLocation, (ushort)spent)) return;
            maskDataDirty = true;
            if (GasMask.Stage(GasMask.Seconds(GasMask.full - spent)) != before) visualsDirty = true;
        }

        public void ServerBreakMask()
        {
            if (!IsServer || !GasMask.TryWorn(player, out _) || !model.Take(maskLocation, 1, out _)) return;
            maskDebt = 0f;
            structureDirty = true;
            MaskBrokeRpc();
            ServerFeedback(GasMask.TrySpare(player, out _) ? "Sua máscara quebrou! Vista outra pelo inventário." : "Sua máscara quebrou! Saia da Zona Morta.", 2, noSound);
        }

        [Rpc(SendTo.Owner)]
        void MaskDataRpc(ushort data)
        {
            if (IsServer) return;
            model.TrySetData(maskLocation, data);
            if (Game.ui == null || Game.ui.inventory == null || !Game.ui.inventory.awaitsServer) RaiseOwnerChanged();
        }

        [Rpc(SendTo.Everyone)]
        void MaskBrokeRpc() => GasMaskLibrary.Shatter(player);
    }
}
