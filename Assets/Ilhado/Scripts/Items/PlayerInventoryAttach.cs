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
            int wear = 0;
            if (info.id == OverCrystal.itemId)
            {
                if (!OverCrystal.TryBest(model, part, out ItemLocation crystalAt, out ItemStack crystal)) return;
                wear = OverCrystal.WearOf(crystal);
                if (previous == info && wear >= OverCrystal.WearOf(gun.extra)) return;
                if (!model.Take(crystalAt, 1, out _)) return;
            }
            else if (previous == info || !model.Remove(part, 1)) return;
            model.TrySetExtra(gunAt, Attachments.Install(definition, gun.extra, info, wear));
            structureDirty = true;
            if (previous != null) ServerAddOrDrop(Detached(previous, gun.extra));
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
            ServerAddOrDrop(Detached(info, gun.extra));
            ServerFeedback(null, 0, (byte)SfxId.AttachOff);
        }

        static ItemStack Detached(AttachmentInfo info, uint extra) => Game.items.Create(info.id, 1, info.id == OverCrystal.itemId ? OverCrystal.WearOf(extra) : 0);

        [Rpc(SendTo.Server)]
        public void RequestMendCrystalRpc(ItemLocation gunAt, ushort gunItem, RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams) || !ServerBench(gunAt, gunItem, out ItemStack gun, out _)) return;
            int wear = OverCrystal.WearOf(gun.extra);
            if (!OverCrystal.IsMounted(gun.extra) || wear <= 0) return;
            ushort shard = Game.items.IndexOf(OverCrystal.shardId);
            int used = Mathf.Min(OverCrystal.ShardsFor(wear), model.Count(shard));
            if (used <= 0 || !model.Remove(shard, used))
            {
                ServerFeedback("Precisa de Estilhaço de Geodo para reparar o cristal.", 2, (byte)SfxId.UiError);
                return;
            }
            int left = OverCrystal.Mended(wear, used);
            model.TrySetExtra(gunAt, OverCrystal.WithWear(gun.extra, left));
            structureDirty = true;
            ServerFeedback("Cristal reparado: " + OverCrystal.Percent(left) + "% de carga.", 1, noSound);
            MendedRpc(left <= 0);
        }

        [Rpc(SendTo.Owner)]
        void MendedRpc(bool full)
        {
            Sfx.Play(SfxId.GeodeHit, 0.6f, 1.25f);
            Sfx.Play(SfxId.CrystalCharge, 0.55f, full ? 1.3f : 1.05f);
        }

        public bool ServerSetHeldExtra(uint extra)
        {
            ItemLocation location = heldLocation;
            if (location.isNone || heldStack.isEmpty || !model.TrySetExtra(location, extra)) return false;
            structureDirty = true;
            return true;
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
