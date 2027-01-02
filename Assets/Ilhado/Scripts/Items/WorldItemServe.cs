using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class ServedSave
    {
        public string id;
        public int eaten;
        public Vector3 position;
        public float yaw;
    }

    public partial class WorldItem
    {
        const float keepTime = 0.45f;

        public NetworkVariable<bool> served = new NetworkVariable<bool>();

        float pressed = -1f;
        float nextBite;

        public static WorldItem ServerServe(ItemStack value, Vector3 point, float yaw)
        {
            GameObject prefab = ItemPrefabs.worldItem;
            if (value.isEmpty || !Game.isServer || prefab == null) return null;
            GameObject instance = Instantiate(prefab, point, Quaternion.Euler(0f, yaw, 0f));
            var item = instance.GetComponent<WorldItem>();
            item.stack.Value = value;
            item.served.Value = true;
            item.NetworkObject.Spawn(true);
            return item;
        }

        string ServedPrompt()
        {
            ItemDefinition item = definition;
            int left = Meals.Left(item, stack.Value);
            return "[E] Comer " + ItemText.NameOf(item) + " (" + (left == 1 ? "última porção" : left + " porções") + ")  ·  segure para guardar";
        }

        void TickServed()
        {
            if (pressed < 0f) return;
            PlayerAgent viewer = Game.localPlayer;
            if (viewer == null || !viewer.isAlive || UiFocus.gameplayBlocked) pressed = -1f;
            else if (!GameInput.RawHeld(GameButton.Interact))
            {
                pressed = -1f;
                BiteRpc();
            }
            else if (Time.time - pressed >= keepTime)
            {
                pressed = -1f;
                RequestPickupRpc();
            }
        }

        public void AskBite() => BiteRpc();

        [Rpc(SendTo.Server)]
        void BiteRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            ItemDefinition item = definition;
            if (!served.Value || Time.time < nextBite || item == null || !ServerReach(player, stack.Value.item)) return;
            nextBite = Time.time + 0.5f;
            player.inventory.ServerTaste(item);
            ItemStack value = stack.Value;
            if (Meals.Left(item, value) <= 1)
            {
                ServerDespawn();
                return;
            }
            value.data++;
            stack.Value = value;
        }

        public static void CaptureServed(WorldSave save)
        {
            if (!Game.isServer) return;
            for (int i = 0; i < active.Count; i++)
            {
                WorldItem item = active[i];
                if (item == null || !item.IsSpawned || !item.served.Value || item.definition == null) continue;
                save.served.Add(new ServedSave { id = item.definition.id, eaten = item.stack.Value.data, position = item.transform.position, yaw = item.transform.eulerAngles.y });
            }
        }

        public static void RestoreServed(WorldSave save)
        {
            if (!Game.isServer || Game.items == null || save.served == null) return;
            foreach (ServedSave entry in save.served)
            {
                ItemStack stack = entry != null && Game.items.Find(entry.id) != null ? Game.items.Create(entry.id, 1) : ItemStack.empty;
                if (stack.isEmpty) continue;
                stack.data = (ushort)Mathf.Max(0, entry.eaten);
                ServerServe(stack, entry.position, entry.yaw);
            }
        }
    }
}
