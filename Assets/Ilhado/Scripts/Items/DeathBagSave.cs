using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class BagSave
    {
        public Vector3 position;
        public string owner;
        public float left;
        public InventorySave items;
    }

    public partial class DeathBag
    {
        public static void CaptureAll(WorldSave save)
        {
            if (!Game.isServer) return;
            for (int i = 0; i < active.Count; i++)
            {
                DeathBag bag = active[i];
                if (bag == null || !bag.IsSpawned) continue;
                InventorySave items = bag.ServerCapture();
                if (items.isEmpty) continue;
                float left = bag.lifetimeMinutes * 60f - (float)(Time.timeAsDouble - bag.spawnTime);
                save.bags.Add(new BagSave { position = bag.transform.position, owner = bag.ownerName, left = Mathf.Max(1f, left), items = items });
            }
        }

        public static void RestoreAll(WorldSave save)
        {
            if (!Game.isServer || Game.items == null || save.bags == null) return;
            Physics.SyncTransforms();
            for (int i = 0; i < save.bags.Count; i++)
            {
                BagSave entry = save.bags[i];
                if (entry == null || entry.items == null || entry.items.isEmpty) continue;
                var stacks = new List<ItemStack>();
                for (int k = 0; k < entry.items.items.Count; k++)
                {
                    InventorySaveItem item = entry.items.items[k];
                    ItemStack stack = item != null ? Game.items.Create(item.id, item.amount, item.data, (uint)item.extra) : default;
                    if (!stack.isEmpty) stacks.Add(stack);
                }
                DeathBag bag = ServerSpawn((Game.terrain != null ? Game.terrain.OntoLiftedGround(entry.position, 0.4f) : entry.position) + Vector3.down * 0.4f, stacks, entry.owner);
                if (bag != null) bag.spawnTime = Time.timeAsDouble - (bag.lifetimeMinutes * 60f - entry.left);
            }
        }
    }
}
