using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class Obsidian
    {
        public const string daggerId = "adaga_obsidiana";
        public const string boltId = "virote_obsidiana";
        public const string bowId = "besta";
        public const int life = 60;
        public const int perShard = 30;
        public const float bluntShare = 0.45f;
        public const float bleedDps = 9f;
        public const float bleedDpsPlayer = 2.6f;
        public const float bleedSeconds = 5f;
        public const float boltGain = 1.7f;

        static readonly Dictionary<ulong, ItemLocation> loaded = new Dictionary<ulong, ItemLocation>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => loaded.Clear();

        public static bool IsDagger(ItemDefinition item) => item != null && item.id == daggerId;

        public static bool TakesBolt(ItemDefinition item) => item != null && item.id == bowId;

        public static ushort bolt => Game.items != null ? Game.items.IndexOf(boltId) : (ushort)0;

        public static float Left01(ItemStack stack) => Mathf.Clamp01(1f - stack.data / (float)life);

        public static float Worth(ItemDefinition item, ItemStack stack) => IsDagger(item) && !stack.isEmpty ? Mathf.Lerp(0.3f, 1f, Left01(stack)) : 1f;

        public static bool IsBlunt(ItemStack stack) => stack.data >= life;

        public static float Edge(ItemDefinition item, ItemStack stack) => !IsDagger(item) ? 1f : IsBlunt(stack) ? bluntShare : 1f;

        public static int Bolts(InventoryModel model) => model != null && bolt != 0 ? model.Count(bolt) : 0;

        public static void ServerCut(PlayerInventory inventory, ulong owner, Component target)
        {
            ItemStack held = inventory.heldStack;
            if (IsBlunt(held)) return;
            inventory.ServerSetHeldData((ushort)(held.data + 1));
            if (held.data + 1 >= life) inventory.ServerNotify("A adaga lascou. Aperte R com obsidiana na mochila para afiar.", true);
            Bleed(target, owner);
        }

        static void Bleed(Component target, ulong owner)
        {
            if (target == null || target is Vehicle || target is StructurePiece) return;
            var vitals = target.GetComponentInParent<PlayerVitals>();
            if (vitals != null) vitals.ApplyPoison(bleedDpsPlayer, bleedSeconds);
            else if (Game.projectiles != null) Game.projectiles.ServerPoison(target, bleedDps, bleedSeconds, owner);
        }

        public static void ServerLoaded(ulong owner, ItemLocation place, bool sharp)
        {
            if (sharp) loaded[owner] = place;
            else loaded.Remove(owner);
        }

        public static bool ServerSpend(ulong owner, ItemLocation place)
        {
            if (!loaded.TryGetValue(owner, out ItemLocation known)) return false;
            loaded.Remove(owner);
            return known.Equals(place);
        }
    }
}
