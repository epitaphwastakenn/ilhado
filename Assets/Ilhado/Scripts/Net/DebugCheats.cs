using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class DebugCheats : MonoBehaviour
    {
        public static Action<PlayerAgent> bossSpawnHandler;

        public int materialAmount = 200;
        public int coinAmount = 500;

        static readonly List<ItemDefinition> candidates = new List<ItemDefinition>();

        void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || UiFocus.typing || UiFocus.captive || !Game.isOnline || UiCoreStyle.IsEditingText()) return;
            PlayerAgent player = Game.localPlayer;
            if (player == null || !player.IsSpawned) return;
            if (keyboard.f1Key.wasPressedThisFrame && Game.ui != null) Game.ui.ToggleAdmin();
            if (!AdminSystem.localAdmin) return;
            ulong self = player.OwnerClientId;
            if (keyboard.f3Key.wasPressedThisFrame) AdminSystem.Ask(AdminAction.God, string.Empty, 1, self);
            if (keyboard.f4Key.wasPressedThisFrame) AskRandom(ItemCategory.Weapon, true, self);
            if (keyboard.f5Key.wasPressedThisFrame) AdminSystem.Ask(AdminAction.Item, AdminSystem.materialsId, materialAmount, self);
            if (keyboard.f6Key.wasPressedThisFrame) AdminSystem.Ask(Game.world != null && Game.world.isNight ? AdminAction.Day : AdminAction.Night);
            if (keyboard.f7Key.wasPressedThisFrame) AskBoss();
            if (keyboard.f8Key.wasPressedThisFrame) AdminSystem.Ask(AdminAction.Item, "coin", coinAmount, self);
            if (keyboard.f9Key.wasPressedThisFrame) AdminSystem.Ask(AdminAction.Heal, string.Empty, 1, self);
            if (keyboard.f10Key.wasPressedThisFrame) AdminSystem.Ask(AdminAction.ClearEnemies);
            if (keyboard.f11Key.wasPressedThisFrame) AskRandom(ItemCategory.Mod, false, self);
            if (keyboard.f12Key.wasPressedThisFrame) AdminSystem.Ask(AdminAction.Item, "c4", 3, self);
        }

        static void AskRandom(ItemCategory category, bool gunsOnly, ulong self)
        {
            ItemDefinition picked = Pick(category, gunsOnly);
            if (picked != null) AdminSystem.Ask(AdminAction.Item, picked.id, 1, self);
        }

        static void AskBoss()
        {
            GameObject[] prefabs = Game.data != null ? Game.data.bossPrefabs : null;
            if (prefabs == null || prefabs.Length == 0) return;
            GameObject prefab = prefabs[UnityEngine.Random.Range(0, prefabs.Length)];
            BossBase boss = prefab != null ? prefab.GetComponent<BossBase>() : null;
            if (boss != null) AdminSystem.Ask(AdminAction.Boss, boss.bossId);
        }

        public static void Give(PlayerAgent player, string itemId, int amount)
        {
            if (player == null || !player.IsSpawned || !Game.isServer || Game.items == null || player.inventory == null || amount <= 0) return;
            ItemDefinition definition = Game.items.Find(itemId);
            if (definition == null)
            {
                Debug.LogWarning("[Trapaça] Item não encontrado: " + itemId);
                return;
            }
            ushort index = Game.items.IndexOf(definition);
            int data = definition.weapon != null && definition.weapon.isGun ? Mathf.Max(0, definition.weapon.magazineSize) : 0;
            int stackSize = Mathf.Max(1, definition.maxStack);
            int remaining = Mathf.Min(amount, 100000);
            while (remaining > 0)
            {
                int chunk = Mathf.Min(remaining, stackSize);
                player.inventory.ServerAddOrDrop(new ItemStack(index, chunk, data));
                remaining -= chunk;
            }
        }

        static ItemDefinition Pick(ItemCategory category, bool gunsOnly)
        {
            candidates.Clear();
            ItemDatabase database = Game.items;
            if (database == null || database.items == null) return null;
            foreach (ItemDefinition definition in database.items)
            {
                if (definition == null || string.IsNullOrEmpty(definition.id)) continue;
                bool matches = gunsOnly ? definition.weapon != null && definition.weapon.isGun : definition.category == category;
                if (matches) candidates.Add(definition);
            }
            ItemDefinition picked = candidates.Count > 0 ? candidates[UnityEngine.Random.Range(0, candidates.Count)] : null;
            candidates.Clear();
            return picked;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            bossSpawnHandler = null;
            candidates.Clear();
        }
    }
}
