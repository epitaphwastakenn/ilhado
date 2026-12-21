using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5UI
    {
        const int swapGoal = 2000;

        static bool Valid(InventoryModel.Grid grid)
        {
            var used = new bool[Mathf.Max(1, grid.width * grid.height)];
            foreach (GridItem item in grid.items)
            {
                Vector2Int size = grid.SizeOf(item);
                if (item.stack.isEmpty || item.stack.amount > grid.MaxStack(item.stack.item)) return false;
                if (item.x + size.x > grid.width || item.y + size.y > grid.height) return false;
                for (int y = item.y; y < item.y + size.y; y++)
                {
                    for (int x = item.x; x < item.x + size.x; x++)
                    {
                        if (used[y * grid.width + x]) return false;
                        used[y * grid.width + x] = true;
                    }
                }
            }
            return true;
        }

        static bool Valid(InventoryModel model)
        {
            foreach (InventoryModel.Grid page in model.pages)
            {
                if (!Valid(page)) return false;
            }
            for (int slot = 0; slot < InventoryModel.equipmentCount; slot++)
            {
                if (!model.equipment[slot].isEmpty && !InventoryModel.CanEquip(model.Definition(model.equipment[slot].item), (EquipSlot)slot)) return false;
            }
            return true;
        }

        static bool Filled(InventoryModel model, EquipSlot slot)
        {
            return !model.Equipped(slot).isEmpty && ItemRules.PageFromSlot(slot, out InventoryPage page) && !model.Page(page).isEmpty;
        }

        class Fuzz
        {
            public readonly System.Random random = new System.Random(20250);
            public readonly InventoryModel model = new InventoryModel(Game.items);
            public readonly InventoryModel.Grid chest = new InventoryModel.Grid(10, 9, Game.items);
            public readonly InventoryModel.Grid hand = new InventoryModel.Grid(32, 32, Game.items);
            public readonly List<ItemStack> ground = new List<ItemStack>();
            public bool swap;
            public bool filled;
            public string what;

            bool Aim(ItemDefinition definition, out ItemLocation target)
            {
                target = ItemLocation.AnyInInventory();
                if (!model.TryChooseSlot(definition, out EquipSlot slot)) return false;
                target = ItemLocation.AtEquip(slot);
                filled = Filled(model, slot);
                swap = definition.isClothing && !model.Equipped(slot).isEmpty;
                return true;
            }

            public bool Step()
            {
                swap = false;
                filled = false;
                what = "";
                int action = random.Next(10);
                if (action <= 2) return FromGround();
                if (action <= 4) return FromChest();
                return action <= 6 ? FromPocket() : Undress();
            }

            bool FromGround()
            {
                if (ground.Count == 0) return false;
                int index = random.Next(ground.Count);
                ItemStack stack = ground[index];
                what = "chão " + stack.definition.id;
                ItemLocation target = ItemLocation.AnyInInventory();
                if (random.Next(3) > 0) Aim(stack.definition, out target);
                hand.items.Clear();
                hand.items.Add(new GridItem(0, 0, false, stack));
                bool ok = model.Move(ItemLocation.AtContainer(null, 0, 0), target, 0, hand, null, true);
                ground.RemoveAt(index);
                foreach (GridItem rest in hand.items) ground.Add(rest.stack);
                return ok;
            }

            bool FromChest()
            {
                if (chest.isEmpty) return false;
                GridItem item = chest.items[random.Next(chest.count)];
                what = "caixa " + item.stack.definition.id;
                Aim(item.stack.definition, out ItemLocation target);
                return model.Move(ItemLocation.AtContainer(null, item.x, item.y), target, 0, chest, null);
            }

            bool FromPocket()
            {
                int page = random.Next(InventoryModel.pageCount);
                InventoryModel.Grid from = model.pages[page];
                if (from.isEmpty) return false;
                GridItem item = from.items[random.Next(from.count)];
                what = "bolso " + item.stack.definition.id;
                ItemLocation at = ItemLocation.AtPage((InventoryPage)page, item.x, item.y);
                if (Aim(item.stack.definition, out ItemLocation target)) return model.ToggleEquip(at);
                return model.Move(at, ItemLocation.AnyInContainer(null), random.Next(1, item.stack.amount + 1), null, chest);
            }

            bool Undress()
            {
                var slot = (EquipSlot)random.Next((int)EquipSlot.Pants + 1);
                if (model.Equipped(slot).isEmpty) return false;
                swap = true;
                filled = Filled(model, slot);
                ItemLocation at = ItemLocation.AtEquip(slot);
                int way = random.Next(4);
                what = "tirar " + slot + " modo " + way;
                if (way == 0) return model.ToggleEquip(at);
                if (way == 1) return model.Move(at, ItemLocation.AnyInContainer(null), 0, null, chest);
                if (way == 2) return model.Move(at, ItemLocation.AtPage((InventoryPage)random.Next(InventoryModel.pageCount), random.Next(8), random.Next(6), random.Next(2) == 0), 0);
                bool ok = model.TakeOff(slot, out ItemStack taken);
                ground.Add(taken);
                return ok;
            }
        }

        static void RunFuzz(AutoPilot pilot)
        {
            var fuzz = new Fuzz();
            int data = 1;
            foreach (string id in clothes)
            {
                for (int i = 0; i < 2; i++) fuzz.ground.Add(Stack(id, 1, data++));
            }
            foreach (string id in goods)
            {
                int max = Game.items.Find(id).maxStack;
                for (int i = 0; i < 5; i++) fuzz.ground.Add(Stack(id, fuzz.random.Next(1, max + 1), max == 1 ? data++ : 0));
            }
            tally.Clear();
            foreach (ItemStack stack in fuzz.ground) Count(stack, 1);
            var expected = new Dictionary<int, int>(tally);
            int swaps = 0;
            int filled = 0;
            int spilled = 0;
            int refused = 0;
            int steps = 0;
            int broken = 0;
            string first = "";
            double worst = 0;
            double sum = 0;
            var watch = new System.Diagnostics.Stopwatch();
            while (swaps < swapGoal && steps < 60000)
            {
                steps++;
                fuzz.model.spilled.Clear();
                watch.Restart();
                bool ok = fuzz.Step();
                watch.Stop();
                fuzz.ground.AddRange(fuzz.model.spilled);
                if (fuzz.swap && ok)
                {
                    swaps++;
                    if (fuzz.filled) filled++;
                    spilled += fuzz.model.spilled.Count;
                    worst = System.Math.Max(worst, watch.Elapsed.TotalMilliseconds);
                    sum += watch.Elapsed.TotalMilliseconds;
                }
                else if (fuzz.swap)
                {
                    refused++;
                }
                tally.Clear();
                foreach (KeyValuePair<int, int> pair in expected) tally[pair.Key] = pair.Value;
                CountModel(fuzz.model, -1);
                CountGrid(fuzz.chest, -1);
                foreach (ItemStack stack in fuzz.ground) Count(stack, -1);
                bool valid = Valid(fuzz.model) && Valid(fuzz.chest);
                if (valid && Balanced()) continue;
                broken++;
                if (first.Length == 0) first = $"; primeira no passo {steps} ({fuzz.what}) itens={Balanced()} casas={valid}";
            }
            Check(pilot, swaps >= swapGoal && broken == 0, $"{swaps} trocas aleatórias em {steps} passos ({filled} com itens dentro): {broken} passos com item perdido, repetido ou sobreposto{first}");
            pilot.Note($"recusadas sem mudar nada: {refused} | pilhas largadas: {spilled} | tempo médio {sum / System.Math.Max(1, swaps):0.000} ms, pior {worst:0.00} ms");
        }

        static void FillWorn(InventoryModel model, string worn, params string[] inside)
        {
            model.Clear();
            model.Add(Stack(worn, 1), true);
            ItemRules.PageFromSlot(ItemRules.SlotFor(Game.items.Find(worn).clothingSlot), out InventoryPage page);
            foreach (string id in inside) model.Page(page).PlaceAnywhere(Stack(id, 1));
        }

        static ItemLocation InHands(InventoryModel model, string item)
        {
            model.Page(InventoryPage.Hands).PlaceAnywhere(Stack(item, 1));
            model.TryFind(Id(item), out ItemLocation at, out ItemStack stack);
            return at;
        }

        static void RunCases(AutoPilot pilot)
        {
            var model = new InventoryModel(Game.items);
            InventoryModel.Grid bag = model.Page(InventoryPage.Backpack);
            InventoryModel.Grid hands = model.Page(InventoryPage.Hands);
            FillWorn(model, "mochila_pequena", "fuzil_ak", "bandagem", "agua", "machado");
            var layout = new List<GridItem>(bag.items);
            bool ok = model.ToggleEquip(InHands(model, "mochila_viagem"));
            bool same = true;
            foreach (GridItem item in layout) same &= bag.items.Contains(item);
            Check(pilot, ok && same && bag.width == 8 && bag.Count(Id("mochila_pequena")) == 1 && model.spilled.Count == 0, $"mochila maior: itens no mesmo lugar, a velha dentro da nova, {model.spilled.Count} no chão");
            FillWorn(model, "mochila_viagem", "fuzil_ak", "fuzil_ak", "fuzil_ak", "machado", "bandagem", "agua", "agua", "granada");
            for (int i = 0; i < 15; i++) hands.Place(i % 5, i / 5, false, Stack("bone", 1, i));
            int before = bag.count;
            tally.Clear();
            CountModel(model, 1);
            Count(Stack("mochila_pequena", 1), 1);
            var box = new InventoryModel.Grid(6, 4, Game.items);
            box.PlaceAnywhere(Stack("mochila_pequena", 1));
            ok = model.Move(ItemLocation.AtContainer(null, 0, 0), ItemLocation.AtEquip(EquipSlot.Backpack), 0, box, null);
            int used = 0;
            foreach (GridItem item in bag.items) used += bag.SizeOf(item).x * bag.SizeOf(item).y;
            int inside = bag.count;
            CountModel(model, -1);
            foreach (ItemStack stack in model.spilled) Count(stack, -1);
            Check(pilot, ok && bag.width == 5 && Valid(model) && box.isEmpty && Balanced() && model.spilled.Count > 0, $"mochila menor com as mãos cheias: {before} pilhas viraram {inside} dentro ({used}/20 casas) e {model.spilled.Count} no chão contando a velha");
            FillWorn(model, "mochila_militar", "fuzil_ak", "bandagem");
            ok = model.Move(ItemLocation.AtEquip(EquipSlot.Backpack), ItemLocation.AnyInInventory(), 0);
            Check(pilot, ok && bag.width == 0 && hands.Count(Id("bandagem")) == 1 && Valid(model), $"tirar sem trocar: {hands.count} pilhas foram para as mãos, {model.spilled.Count} no chão");
            FillWorn(model, "mochila_militar", "fuzil_ak", "bandagem");
            var full = new InventoryModel.Grid(1, 1, Game.items);
            ok = model.Move(ItemLocation.AtEquip(EquipSlot.Backpack), ItemLocation.AnyInContainer(null), 0, null, full);
            Check(pilot, !ok && bag.width == 6 && bag.count == 2 && model.spilled.Count == 0, "guardar em caixa sem espaço: recusa e nada muda");
            model.Clear();
            model.Add(Stack("capacete", 1, 77), true);
            for (int i = 0; i < 15; i++) hands.Place(i % 5, i / 5, false, Stack("bone", 1, i));
            var ground = new InventoryModel.Grid(32, 32, Game.items);
            ground.items.Add(new GridItem(0, 0, false, Stack("bone", 1, 500)));
            ok = model.Move(ItemLocation.AtContainer(null, 0, 0), ItemLocation.AtEquip(EquipSlot.Hat), 0, ground, null, true);
            Check(pilot, ok && ground.isEmpty && model.Equipped(EquipSlot.Hat).data == 500 && model.spilled.Count == 1 && model.spilled[0].data == 77, "inventário lotado: veste o boné do chão e larga o capacete com os dados dele");
        }

        static IEnumerator RunSwap(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            RunFuzz(pilot);
            RunCases(pilot);
            yield return LiveSwaps(pilot, player);
            yield return Walls(pilot, player);
            Summary(pilot, "uiSwap");
            pilot.Leave();
        }

        static IEnumerator LiveSwaps(AutoPilot pilot, PlayerAgent player)
        {
            PlayerInventory inventory = player.inventory;
            inventory.ServerClear();
            var random = new System.Random(77);
            foreach (string id in clothes) WorldItem.ServerSpawn(Stack(id, 1), player.transform.position + player.transform.forward * 1.2f + Vector3.up);
            foreach (string id in goods) inventory.ServerAdd(Stack(id, 1));
            yield return new WaitForSeconds(0.4f);
            tally.Clear();
            CountWorld(1);
            int done = 0;
            var near = new List<WorldItem>();
            for (int i = 0; i < 80; i++)
            {
                near.Clear();
                foreach (WorldItem item in WorldItem.all)
                {
                    if (item.ServerReach(player, item.stack.Value.item)) near.Add(item);
                }
                if (random.Next(3) == 0 || near.Count == 0)
                {
                    inventory.RequestDropRpc(ItemLocation.AtEquip((EquipSlot)random.Next((int)EquipSlot.Pants + 1)), 1);
                    yield return null;
                    continue;
                }
                WorldItem pick = near[random.Next(near.Count)];
                ItemStack stack = pick.stack.Value;
                bool dress = inventory.model.TryChooseSlot(stack.definition, out EquipSlot target);
                inventory.RequestTakeGroundRpc(GroundItemRef.Dropped(pick), dress ? ItemLocation.AtEquip(target) : ItemLocation.AnyInInventory(), stack.amount);
                done++;
                yield return null;
            }
            yield return new WaitForSeconds(0.3f);
            CountWorld(-1);
            Check(pilot, Balanced() && done > 30, $"no jogo: 80 passos, {done} pegando do chão e vestindo; contagem fechou com {WorldItem.all.Count} pilhas no chão");
            for (int i = WorldItem.all.Count - 1; i >= 0; i--) WorldItem.all[i].ServerDespawn();
            inventory.ServerClear();
            yield return null;
        }

        static IEnumerator Walls(AutoPilot pilot, PlayerAgent player)
        {
            GroundLoot loot = GroundLoot.instance;
            var nearby = new NearbyItems();
            var data = new InventoryGridData();
            int blocked = 0;
            int leaked = 0;
            int accepted = 0;
            int open = 0;
            int taken = 0;
            for (int i = 0; i < loot.entries.Count && (blocked < 25 || open < 25); i++)
            {
                GroundLootEntry entry = loot.entries[i];
                if (entry.isEmpty) continue;
                for (int step = 0; step < 8; step++)
                {
                    Vector3 stand = entry.position + Quaternion.Euler(0f, step * 45f, 0f) * Vector3.forward * 2.4f;
                    if (!Physics.Raycast(stand + Vector3.up * 0.8f, Vector3.down, out RaycastHit floor, 2f, Layers.groundMask)) continue;
                    if (Mathf.Abs(floor.point.y - entry.position.y) > 1f || Physics.CheckCapsule(floor.point + Vector3.up * 0.45f, floor.point + Vector3.up * 1.6f, 0.35f, Layers.groundMask)) continue;
                    bool wall = GroundLoot.Blocked(floor.point + Vector3.up * 1.6f, entry.position);
                    if (wall ? blocked >= 25 : open >= 25) continue;
                    player.motor.Teleport(floor.point + Vector3.up * 0.05f, 0f);
                    Physics.SyncTransforms();
                    yield return null;
                    if (GroundLoot.Blocked(player, entry.position) != wall) continue;
                    nearby.Clear();
                    nearby.Scan(player);
                    nearby.Fill(data, 4);
                    bool listed = false;
                    foreach (InventoryEntry shown in data.entries) listed |= nearby.TryGet(shown.x, shown.y, out GroundItemRef source, out ulong key) && source.isLoot && source.index == i;
                    player.inventory.ServerClear();
                    player.inventory.RequestTakeGroundRpc(GroundItemRef.Loot(i, entry.item), ItemLocation.AnyInInventory(), entry.amount);
                    bool gone = loot.entries[i].isEmpty;
                    if (wall)
                    {
                        blocked++;
                        if (listed) leaked++;
                        if (gone) accepted++;
                    }
                    else
                    {
                        open++;
                        if (listed && gone) taken++;
                    }
                    break;
                }
            }
            Check(pilot, blocked > 0 && leaked == 0 && accepted == 0, $"atrás de parede: {blocked} itens testados, {leaked} apareceram na lista, {accepted} aceitos pelo servidor");
            Check(pilot, open > 0 && taken == open, $"com visão: {taken} de {open} itens listados e pegos");
        }
    }
}
