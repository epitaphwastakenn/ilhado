using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerInventory
    {
        [Rpc(SendTo.Server)]
        public void RequestAttachRpc(ItemLocation gunAt, ushort gunItem, ushort part, RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams) || !ServerBench(gunAt, gunItem, out ItemStack gun, out ItemDefinition definition)) return;
            AttachmentInfo info = Attachments.Find(model.Definition(part));
            if (info == null || model.Count(part) <= 0) return;
            if (!Attachments.Fits(definition, info))
            {
                ServerFeedback(ItemText.NameOf(part) + " não encaixa em " + ItemText.NameOf(definition) + ".", 2, (byte)SfxId.UiError);
                return;
            }
            AttachmentInfo previous = Attachments.Installed(definition, gun.extra, info.slot);
            if (previous == info) return;
            if (!model.Remove(part, 1)) return;
            model.TrySetExtra(gunAt, Attachments.Install(definition, gun.extra, info));
            structureDirty = true;
            if (previous != null) ServerAddOrDrop(Game.items.Create(previous.id));
            ServerFeedback(null, 0, (byte)SfxId.AttachOn);
        }

        [Rpc(SendTo.Server)]
        public void RequestDetachRpc(ItemLocation gunAt, ushort gunItem, byte slot, RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams) || slot >= Attachments.slotCount || !ServerBench(gunAt, gunItem, out ItemStack gun, out ItemDefinition definition)) return;
            AttachmentInfo info = Attachments.Installed(definition, gun.extra, (AttachSlot)slot);
            if (info == null) return;
            model.TrySetExtra(gunAt, Attachments.Remove(definition, gun.extra, (AttachSlot)slot));
            structureDirty = true;
            ServerAddOrDrop(Game.items.Create(info.id));
            ServerFeedback(null, 0, (byte)SfxId.AttachOff);
        }

        bool ServerBench(ItemLocation at, ushort item, out ItemStack gun, out ItemDefinition definition)
        {
            definition = null;
            gun = ItemStack.empty;
            if (at.kind != LocationKind.Equipment && at.kind != LocationKind.Page || !model.TryGet(at, out gun) || gun.item != item) return false;
            definition = model.Definition(gun.item);
            if (definition == null || !WeaponMounts.TryGet(definition, out _)) return false;
            if (CraftingStation.IsReachable(CraftingStationKind.WeaponBench, player, CraftingStation.serverTolerance)) return true;
            ServerFeedback("Os acessórios só podem ser trocados na bancada de armas.", 2, (byte)SfxId.UiError);
            return false;
        }
    }
}
