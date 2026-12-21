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
        public float killRadius = 60f;
        public int ammoMagazines = 3;

        static readonly List<ItemDefinition> candidates = new List<ItemDefinition>();

        void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || UiFocus.typing || !Game.isOnline) return;
            if (keyboard.f1Key.wasPressedThisFrame) ShowHelp();
            if (!Game.isHost) return;
            PlayerAgent player = Game.localPlayer;
            if (player == null || !player.IsSpawned) return;
            if (keyboard.f3Key.wasPressedThisFrame) ToggleGodMode(player);
            if (keyboard.f4Key.wasPressedThisFrame) GiveRandomGun(player);
            if (keyboard.f5Key.wasPressedThisFrame) GiveMaterials(player);
            if (keyboard.f6Key.wasPressedThisFrame) ToggleDayNight();
            if (keyboard.f7Key.wasPressedThisFrame) SpawnBoss(player);
            if (keyboard.f8Key.wasPressedThisFrame) GiveCoins(player);
            if (keyboard.f9Key.wasPressedThisFrame) Restore(player);
            if (keyboard.f10Key.wasPressedThisFrame) KillEnemies(player);
            if (keyboard.f11Key.wasPressedThisFrame) GiveRandomMod(player);
            if (keyboard.f12Key.wasPressedThisFrame) GiveC4(player);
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

        void ShowHelp()
        {
            if (!Game.isHost)
            {
                Toast("Trapaças só funcionam para quem hospeda o mundo.", UiTheme.textDim);
                return;
            }
            Toast("TRAPAÇAS (host)\nF2 Pixels · F3 Modo deus · F4 Arma aleatória\nF5 Materiais · F6 Dia/noite · F7 Chefe\nF8 +" + coinAmount + " moedas · F9 Curar e alimentar\nF10 Matar inimigos (" + Mathf.RoundToInt(killRadius) + " m) · F11 Mod aleatório · F12 C4 x3", UiTheme.text);
        }

        void ToggleGodMode(PlayerAgent player)
        {
            PlayerVitals vitals = player.vitals;
            if (vitals == null)
            {
                Toast("Jogador sem vitais.", UiTheme.bad);
                return;
            }
            vitals.godMode = !vitals.godMode;
            Toast(vitals.godMode ? "Modo deus LIGADO" : "Modo deus DESLIGADO", vitals.godMode ? UiTheme.accent : UiTheme.textDim);
        }

        void GiveRandomGun(PlayerAgent player)
        {
            ItemDefinition gun = Pick(ItemCategory.Weapon, true);
            if (gun == null)
            {
                Toast("Nenhuma arma de fogo no banco de itens.", UiTheme.bad);
                return;
            }
            Give(player, gun.id, 1);
            ItemDefinition ammo = gun.weapon.ammoItem;
            if (ammo != null) Give(player, ammo.id, Mathf.Max(gun.weapon.magazineSize * Mathf.Max(1, ammoMagazines), ammo.maxStack));
            Toast("+ " + gun.displayName + (ammo != null ? " e " + ammo.displayName : string.Empty), UiTheme.good);
        }

        void GiveMaterials(PlayerAgent player)
        {
            Give(player, "madeira", materialAmount);
            Give(player, "pedra", materialAmount);
            Give(player, "metal", materialAmount);
            Toast("+" + materialAmount + " madeira, pedra e sucata de metal", UiTheme.good);
        }

        void ToggleDayNight()
        {
            WorldState world = Game.world;
            if (world == null || !world.IsSpawned)
            {
                Toast("Sem mundo carregado.", UiTheme.bad);
                return;
            }
            if (world.isNight) world.SkipToDay();
            else world.SkipToNight();
        }

        void SpawnBoss(PlayerAgent player)
        {
            if (Game.bosses == null || bossSpawnHandler == null)
            {
                Toast("Chefes ainda não estão disponíveis neste mundo.", UiTheme.textDim);
                return;
            }
            try
            {
                bossSpawnHandler(player);
                Toast("Chefe invocado!", UiTheme.bad);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Toast("Não deu para invocar o chefe.", UiTheme.bad);
            }
        }

        void GiveCoins(PlayerAgent player)
        {
            Give(player, "coin", coinAmount);
            Toast("+" + coinAmount + " moedas", UiTheme.accent);
        }

        void Restore(PlayerAgent player)
        {
            PlayerVitals vitals = player.vitals;
            if (vitals == null)
            {
                Toast("Jogador sem vitais.", UiTheme.bad);
                return;
            }
            if (!vitals.isAlive) vitals.ServerReviveFull();
            else vitals.ServerEat(100f, 100f, Mathf.Max(100f, vitals.maxHealth), 100f);
            Toast("Vida, comida e água cheias", UiTheme.good);
        }

        void KillEnemies(PlayerAgent player)
        {
            if (Game.enemies == null)
            {
                Toast("Sem gerenciador de inimigos.", UiTheme.bad);
                return;
            }
            int before = Game.enemies.aliveCount;
            Game.enemies.ServerKillAll(player.transform.position, killRadius);
            int killed = Mathf.Max(0, before - Game.enemies.aliveCount);
            Toast(killed > 0 ? killed + " inimigos eliminados" : "Inimigos num raio de " + Mathf.RoundToInt(killRadius) + " m eliminados", UiTheme.bad);
        }

        void GiveRandomMod(PlayerAgent player)
        {
            ItemDefinition mod = Pick(ItemCategory.Mod, false);
            if (mod == null)
            {
                Toast("Nenhum mod no banco de itens.", UiTheme.bad);
                return;
            }
            Give(player, mod.id, 1);
            Toast("+ Mod: " + mod.displayName, ItemRules.RarityColor(mod.rarity));
        }

        void GiveC4(PlayerAgent player)
        {
            Give(player, "c4", 3);
            Toast("+3 C4", UiTheme.accent);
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

        static void Toast(string text, Color color)
        {
            GameEvents.Notify(text, color);
            Debug.Log("[Trapaça] " + text.Replace('\n', ' '));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            bossSpawnHandler = null;
            candidates.Clear();
        }
    }
}
