using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum LocationKind : byte
    {
        Page,
        Equipment,
        Container
    }

    public struct ItemLocation : INetworkSerializable, IEquatable<ItemLocation>
    {
        public const byte autoCell = 255;
        public const byte noSlot = 255;

        public LocationKind kind;
        public byte page;
        public byte x;
        public byte y;
        public byte index;
        public bool rotated;
        public NetworkObjectReference container;

        public static ItemLocation none => new ItemLocation { kind = LocationKind.Equipment, index = noSlot };

        public static ItemLocation AtPage(InventoryPage page, int x, int y) => AtPage(page, x, y, false);

        public static ItemLocation AtPage(InventoryPage page, int x, int y, bool rotated)
        {
            return new ItemLocation { kind = LocationKind.Page, page = (byte)page, x = Cell(x), y = Cell(y), rotated = rotated };
        }

        public static ItemLocation AtEquip(EquipSlot slot) => new ItemLocation { kind = LocationKind.Equipment, index = (byte)slot };

        public static ItemLocation AtContainer(ContainerBase container, int x, int y) => AtContainer(container, x, y, false);

        public static ItemLocation AtContainer(ContainerBase container, int x, int y, bool rotated)
        {
            return new ItemLocation { kind = LocationKind.Container, x = Cell(x), y = Cell(y), rotated = rotated, container = Reference(container) };
        }

        public static ItemLocation AnyInInventory() => new ItemLocation { kind = LocationKind.Page, page = autoCell, x = autoCell, y = autoCell };

        public static ItemLocation AnyInContainer(ContainerBase container)
        {
            return new ItemLocation { kind = LocationKind.Container, x = autoCell, y = autoCell, container = Reference(container) };
        }

        public bool isAuto => kind == LocationKind.Page ? page == autoCell : kind == LocationKind.Container && x == autoCell;
        public bool isNone => kind == LocationKind.Equipment && index >= InventoryModel.equipmentCount;
        public bool isRotated => rotated || (kind != LocationKind.Equipment && index != 0);
        public InventoryPage pageId => (InventoryPage)page;
        public EquipSlot slot => (EquipSlot)index;

        public ContainerBase ResolveContainer()
        {
            if (kind != LocationKind.Container || NetworkManager.Singleton == null) return null;
            if (!container.TryGet(out NetworkObject networkObject, NetworkManager.Singleton)) return null;
            return networkObject.GetComponent<ContainerBase>();
        }

        public ItemLocation WithRotation(bool value)
        {
            ItemLocation copy = this;
            copy.rotated = value;
            if (copy.kind != LocationKind.Equipment) copy.index = 0;
            return copy;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref kind);
            serializer.SerializeValue(ref page);
            serializer.SerializeValue(ref x);
            serializer.SerializeValue(ref y);
            serializer.SerializeValue(ref index);
            serializer.SerializeValue(ref rotated);
            if (kind == LocationKind.Container) serializer.SerializeValue(ref container);
        }

        public bool Equals(ItemLocation other)
        {
            if (kind != other.kind || index != other.index || rotated != other.rotated) return false;
            if (kind == LocationKind.Equipment) return true;
            if (x != other.x || y != other.y) return false;
            return kind == LocationKind.Page ? page == other.page : container.NetworkObjectId == other.container.NetworkObjectId;
        }

        public override bool Equals(object obj) => obj is ItemLocation other && Equals(other);

        public override int GetHashCode() => (int)kind | page << 3 | x << 11 | y << 19 | index << 27;

        public override string ToString()
        {
            switch (kind)
            {
                case LocationKind.Equipment: return "Equip(" + (EquipSlot)index + ")";
                case LocationKind.Container: return "Container(" + x + "," + y + (isRotated ? ",r" : "") + ")";
                default: return "Page(" + (InventoryPage)page + "," + x + "," + y + (isRotated ? ",r" : "") + ")";
            }
        }

        static byte Cell(int value) => (byte)Mathf.Clamp(value, 0, autoCell);

        static NetworkObjectReference Reference(ContainerBase container)
        {
            if (container == null || !container.IsSpawned) return default;
            return new NetworkObjectReference(container.NetworkObject);
        }
    }
}
