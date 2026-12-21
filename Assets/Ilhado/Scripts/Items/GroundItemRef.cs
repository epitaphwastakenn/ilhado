using Unity.Netcode;

namespace Ilhado
{
    public struct GroundItemRef : INetworkSerializable
    {
        public bool isLoot;
        public ushort index;
        public ushort item;
        public NetworkObjectReference world;

        public static GroundItemRef Loot(int index, ushort item) => new GroundItemRef { isLoot = true, index = (ushort)index, item = item };

        public static GroundItemRef Dropped(WorldItem target) => new GroundItemRef { item = target.stack.Value.item, world = new NetworkObjectReference(target.NetworkObject) };

        public WorldItem ResolveItem()
        {
            if (isLoot || NetworkManager.Singleton == null) return null;
            return world.TryGet(out NetworkObject networkObject, NetworkManager.Singleton) ? networkObject.GetComponent<WorldItem>() : null;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref isLoot);
            serializer.SerializeValue(ref item);
            if (isLoot) serializer.SerializeValue(ref index);
            else serializer.SerializeValue(ref world);
        }
    }
}
