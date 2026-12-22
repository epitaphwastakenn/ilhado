using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot6JOGADORItems
    {
        static readonly string[] foods = { "maca", "banana", "coco", "cenoura", "milho", "milho_assado", "peixe_assado", "cogumelo", "cogumelo_assado", "pao", "chocolate", "ensopado", "suco" };

        static readonly List<WorldItem> shown = new List<WorldItem>();
        static readonly List<string> hands = new List<string>();
        static int heldIndex;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            shown.Clear();
            heldIndex = 0;
            AutoPilot.RegisterMode("jogNiveis", Levels);
            AutoPilot.RegisterMode("jogComidas", Foods);
            AutoPilot.RegisterMode("jogMaos", (pilot, player, t) => Hands(pilot, player, t));
            AutoPilot.RegisterMode("jogMaosFora", (pilot, player, t) => Hands(pilot, player, t, true));
        }

        static void Expect(AutoPilot pilot, bool right, string what) => AutoPilot6JOGADOR.Expect(pilot, right, what);

        static ushort Id(string id) => Game.items.IndexOf(id);

        static void Levels(AutoPilot pilot, PlayerAgent player, float t)
        {
            player.vitals.godMode = true;
            InventoryModel model = player.inventory.model;
            if (t > 1f && pilot.Once("kit"))
            {
                DebugCheats.Give(player, "mochila_viagem", 1);
                DebugCheats.Give(player, "caixa_madeira", 1);
            }
            if (t > 2f && pilot.Once("mods"))
            {
                model.Page(InventoryPage.Hands).items.Clear();
                model.equipment[(int)EquipSlot.Mod1] = new ItemStack(Id("mod_calibre"), 1);
                model.Page(InventoryPage.Hands).Place(0, 0, false, new ItemStack(Id("mod_calibre"), 1));
                model.Page(InventoryPage.Hands).Place(1, 0, false, new ItemStack(Id("mod_calibre"), 1, 1));
                model.Page(InventoryPage.Hands).Place(2, 0, false, new ItemStack(Id("mod_tiro_duplo"), 1));
                model.Page(InventoryPage.Hands).Place(3, 0, false, new ItemStack(Id("mod_tiro_duplo"), 1));
                model.Page(InventoryPage.Hands).Place(0, 1, false, new ItemStack(Id("mod_estomago"), 1, 3));
                model.Page(InventoryPage.Hands).Place(1, 1, false, new ItemStack(Id("mod_estomago"), 1, 3));
                model.Page(InventoryPage.Hands).Place(2, 1, false, new ItemStack(Id("mod_bumerangue"), 1));
                model.Page(InventoryPage.Hands).Place(3, 1, false, new ItemStack(Id("mod_coracao"), 1));
                player.inventory.ServerSelect(0);
                player.stats.Recalculate(model);
                Expect(pilot, player.stats.Get(StatId.DamagePercent) == 15f, "nível 1: +" + player.stats.Get(StatId.DamagePercent) + "% de dano");
            }
            if (t > 3f && pilot.Once("abre")) Game.ui.OpenInventory();
            if (t > 4f && pilot.Once("foto1")) pilot.Shot("niveis_01");
            if (t > 4.5f && pilot.Once("junta")) player.inventory.RequestMoveRpc(ItemLocation.AtPage(InventoryPage.Hands, 0, 0), ItemLocation.AtEquip(EquipSlot.Mod1), 1);
            if (t > 4.75f && pilot.Once("foto2")) pilot.Shot("niveis_02");
            if (t > 5.5f && pilot.Once("confere"))
            {
                Expect(pilot, ItemLevels.Level(model.equipment[(int)EquipSlot.Mod1]) == 2 && player.stats.Get(StatId.DamagePercent) == 20f, "dois de nível 1 viram um de +" + player.stats.Get(StatId.DamagePercent) + "%");
                Expect(pilot, model.Page(InventoryPage.Hands).IndexAt(0, 0) < 0, "a cópia foi gasta");
                player.inventory.RequestMoveRpc(ItemLocation.AtPage(InventoryPage.Hands, 1, 0), ItemLocation.AtEquip(EquipSlot.Mod1), 1);
                player.inventory.RequestMoveRpc(ItemLocation.AtPage(InventoryPage.Hands, 2, 0), ItemLocation.AtPage(InventoryPage.Hands, 3, 0), 1);
                player.inventory.RequestMoveRpc(ItemLocation.AtPage(InventoryPage.Hands, 0, 1), ItemLocation.AtPage(InventoryPage.Hands, 1, 1), 1);
            }
            if (t > 6.2f && pilot.Once("confere2"))
            {
                Expect(pilot, player.stats.Get(StatId.DamagePercent) == 25f, "nível 3: +" + player.stats.Get(StatId.DamagePercent) + "%");
                model.Page(InventoryPage.Hands).TryGetAt(3, 0, out GridItem pair);
                Expect(pilot, ItemLevels.Level(pair.stack) == 2, "tiro duplo nível " + ItemLevels.Level(pair.stack) + " na mochila");
                Expect(pilot, model.Page(InventoryPage.Hands).IndexAt(0, 1) >= 0 && model.Page(InventoryPage.Hands).IndexAt(1, 1) >= 0, "nível máximo não junta: " + model.lastError);
                var values = new List<ModEffect>();
                foreach (ItemDefinition item in Game.items.items)
                {
                    if (!ItemLevels.HasLevels(item)) continue;
                    var line = new System.Text.StringBuilder(item.displayName);
                    for (int level = 1; level <= ItemLevels.MaxLevel(item); level++)
                    {
                        ItemLevels.Collect(item, level, values);
                        line.Append(" | ").Append(level).Append(":");
                        foreach (ModEffect effect in values) line.Append(' ').Append(InventoryText.Effect(effect)).Append(';');
                    }
                    pilot.Note(line.ToString());
                }
                ItemStack shot = model.equipment[(int)EquipSlot.Mod1];
                Game.ui.inventory.ShowTooltip(pilot, shot.definition, shot, TooltipContext.Equipped, new Vector2(Screen.width * 0.35f, Screen.height * 0.8f));
            }
            if (t > 6.8f && pilot.Once("foto3")) pilot.Shot("niveis_03");
            if (t > 7.2f && pilot.Once("dica2"))
            {
                var stack = new ItemStack(Id("mod_bumerangue"), 1);
                Game.ui.inventory.ShowTooltip(pilot, stack.definition, stack, TooltipContext.Inventory, new Vector2(Screen.width * 0.35f, Screen.height * 0.8f));
            }
            if (t > 7.6f && pilot.Once("foto4")) pilot.Shot("niveis_04");
            if (t > 8f && pilot.Once("salva"))
            {
                InventorySave save = player.inventory.ServerCapture();
                player.inventory.ServerRestore(save);
                Expect(pilot, ItemLevels.Level(player.inventory.model.equipment[(int)EquipSlot.Mod1]) == 3, "nível sobrevive ao save");
            }
            if (t > AutoPilot6JOGADOR.AutoPilotDuration() && pilot.Once("fim")) Game.session.Leave();
        }

        static void Foods(AutoPilot pilot, PlayerAgent player, float t)
        {
            player.vitals.godMode = true;
            if (t > 1f && pilot.Once("mesa"))
            {
                Vector3 center = player.transform.position;
                for (int i = 0; i < foods.Length; i++)
                {
                    Vector3 point = center + new Vector3((i % 5 - 2) * 0.42f, 0f, 1.5f + i / 5 * 0.45f);
                    point.y = Game.terrain.GetHeight(point.x, point.z) + 0.02f;
                    shown.Add(WorldItem.ServerSpawn(Game.items.Create(foods[i], 1), point));
                    Expect(pilot, Game.items.Find(foods[i]) != null && Game.items.Find(foods[i]).icon != null, foods[i] + " existe e tem ícone");
                }
                player.ServerTeleport(center, 0f);
            }
            if (t > 2f && pilot.Once("mesaFoto")) pilot.DroneShot("comidas_chao", player.transform.position + new Vector3(0f, 1.5f, 0.6f), player.transform.position + new Vector3(0f, 0f, 1.95f), 48f, 40f);
            if (t > 3f && pilot.Once("limpa"))
            {
                foreach (WorldItem item in shown)
                {
                    if (item != null && item.IsSpawned) item.NetworkObject.Despawn(true);
                }
                player.vitals.food.Value = 20f;
                player.vitals.water.Value = 20f;
                foreach (string id in foods) DebugCheats.Give(player, id, 1);
            }
            if (t > 4f && pilot.Once("inventario")) Game.ui.OpenInventory();
            if (t > 5f && pilot.Once("inventarioFoto")) pilot.Shot("comidas_inventario");
            if (t > 5.5f && pilot.Once("fecha")) Game.ui.CloseAll();
            if (t > 6f && pilot.Once("come"))
            {
                float food = player.vitals.food.Value;
                float water = player.vitals.water.Value;
                player.vitals.ServerConsume(Game.items.Find("ensopado"));
                Expect(pilot, player.vitals.food.Value - food > 60f && player.vitals.water.Value - water > 20f, "ensopado: comida " + food + " > " + player.vitals.food.Value + ", água " + water + " > " + player.vitals.water.Value);
                player.inventory.ServerClear();
            }
            if (t > AutoPilot6JOGADOR.AutoPilotDuration() && pilot.Once("fim")) Game.session.Leave();
        }

        static void Hands(AutoPilot pilot, PlayerAgent player, float t, bool third = false)
        {
            player.vitals.godMode = true;
            if (t > 1f && pilot.Once("ajustes"))
            {
                if (player.cameraRig != null) player.cameraRig.SetThirdPerson(third);
                player.inventory.ServerClear();
                hands.Clear();
                string path = SaveFolders.Argument("-ajustes");
                foreach (string line in path != null ? System.IO.File.ReadAllLines(path) : new string[0])
                {
                    string[] parts = line.Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries);
                    ItemDefinition item = parts.Length > 0 ? Game.items.Find(parts[0]) : null;
                    if (item == null) continue;
                    hands.Add(item.id);
                    if (parts.Length < 8) continue;
                    var values = new float[7];
                    for (int i = 0; i < 7; i++) values[i] = float.Parse(parts[i + 1], System.Globalization.CultureInfo.InvariantCulture);
                    item.gripSize = values[0];
                    item.gripOffset = new Vector3(values[1], values[2], values[3]);
                    item.gripEuler = new Vector3(values[4], values[5], values[6]);
                }
                if (hands.Count == 0) hands.AddRange(foods);
            }
            if (t < 2f || heldIndex >= hands.Count)
            {
                if (heldIndex >= hands.Count && t > 2f && pilot.Once("fim")) pilot.Note("mãos fotografadas: " + heldIndex);
                if (t > AutoPilot6JOGADOR.AutoPilotDuration() && pilot.Once("sai")) Game.session.Leave();
                return;
            }
            string id = hands[heldIndex];
            float start = 2f + heldIndex * 1.3f;
            if (t > start && pilot.Once("da" + heldIndex))
            {
                player.inventory.ServerSelect(0);
                player.inventory.ServerClear();
                DebugCheats.Give(player, id, 1);
                player.inventory.RequestBindHotbarRpc(3, Id(id));
            }
            if (t > start + 0.2f && pilot.Once("pega" + heldIndex)) player.inventory.ServerSelect(3);
            if (t > start + 0.85f && pilot.Once("primeira" + heldIndex))
            {
                if (!third) pilot.Shot("mao_" + heldIndex.ToString("00") + "_" + id);
                else
                {
                    Vector3 look = player.transform.forward;
                    Vector3 hand = player.model.heldItemTransform.parent.position;
                    pilot.DroneShot("corpo_" + heldIndex.ToString("00") + "_" + id, hand + look * 0.5f + player.transform.right * 0.45f + Vector3.up * 0.22f, hand + Vector3.up * 0.03f, 40f, 60f);
                }
                heldIndex++;
            }
        }
    }
}
