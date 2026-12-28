using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80SAQUE
    {
        const int opensPerKind = 600;
        const int killsPerEnemy = 160;

        static readonly HashSet<string> bossPrizes = new HashSet<string> { "sabre_sineiro", "lamina_juramento", "foice_lume", "montante_geodo", "cajado_lume", "grimorio_queda", "cetro_vazio", "cajado_julgamento" };
        static readonly HashSet<string> raidTools = new HashSet<string> { "c4", "radio_aereo", "toupeira", "canhao_orbital" };

        class Tally
        {
            public int opens;
            public int rare;
            public int epic;
            public int legendary;
            public int prize;
            public int raid;
            public int epicThing;
            public long coins;
            public int mostCoins;
        }

        public static void Register()
        {
            AutoPilot.RegisterMode("sq81Caixas", (pilot, player, t) => { if (t > 2f && pilot.Once("sq81Caixas")) pilot.StartCoroutine(Crates(pilot, player)); });
            AutoPilot.RegisterMode("sq81Moedas", (pilot, player, t) => { if (t > 2f && pilot.Once("sq81Moedas")) pilot.StartCoroutine(Coins(pilot, player)); });
        }

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static bool IsWeapon(ItemDefinition item) => item.weapon != null;

        static void Count(Tally tally, List<ItemDefinition> items, int coins)
        {
            tally.opens++;
            tally.coins += coins;
            tally.mostCoins = Mathf.Max(tally.mostCoins, coins);
            if (items.Exists(item => IsWeapon(item) && item.rarity == Rarity.Rare)) tally.rare++;
            if (items.Exists(item => IsWeapon(item) && item.rarity == Rarity.Epic)) tally.epic++;
            if (items.Exists(item => IsWeapon(item) && item.rarity >= Rarity.Legendary)) tally.legendary++;
            if (items.Exists(item => item.rarity >= Rarity.Epic)) tally.epicThing++;
            if (items.Exists(item => bossPrizes.Contains(item.id))) tally.prize++;
            if (items.Exists(item => raidTools.Contains(item.id))) tally.raid++;
        }

        static string Share(int part, int whole) => (100f * part / Mathf.Max(1, whole)).ToString("0.0") + "%";

        static IEnumerator Crates(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            bool cavern = Game.world.map.id == CavernMap.id;
            LootCrate[] all = UnityEngine.Object.FindObjectsByType<LootCrate>().Where(crate => crate.IsSpawned).ToArray();
            Check(pilot, all.Length > 20, $"{all.Length} caixas no mapa {Game.world.map.id}");
            var found = new List<ItemDefinition>();
            float mapCoins = 0f;
            float mapLegends = 0f;
            foreach (IGrouping<string, LootCrate> kind in all.GroupBy(crate => crate.style + " \"" + crate.title + "\" " + crate.tableId).OrderBy(group => group.Key, StringComparer.Ordinal))
            {
                LootCrate[] crates = kind.ToArray();
                var tally = new Tally();
                for (int i = 0; i < opensPerKind; i++)
                {
                    LootCrate crate = crates[i % crates.Length];
                    crate.ServerRefill();
                    crate.ServerOpen(player);
                    found.Clear();
                    int coins = 0;
                    foreach (GridItem content in crate.EnsureGrid().items)
                    {
                        ItemDefinition item = Game.items.Get(content.stack.item);
                        if (item == null) continue;
                        found.Add(item);
                        if (item.id == Trader.coinId) coins += content.stack.amount;
                    }
                    Count(tally, found, coins);
                }
                foreach (LootCrate crate in crates) crate.ServerRefill();
                mapCoins += tally.coins / (float)tally.opens * crates.Length;
                mapLegends += tally.legendary / (float)tally.opens * crates.Length;
                CrateStyle style = crates[0].style;
                bool plain = style != CrateStyle.Military && style != CrateStyle.Police && style != CrateStyle.Old && style != CrateStyle.Altar && style != CrateStyle.Hazmat && style != CrateStyle.Containment && style != CrateStyle.Sealed;
                bool zone = style == CrateStyle.Hazmat || style == CrateStyle.Containment || style == CrateStyle.Sealed;
                bool ok = !cavern || tally.prize == 0 && (!plain || tally.epicThing == 0 && tally.raid == 0 && tally.mostCoins < 100) && (zone || style == CrateStyle.Military || tally.raid == 0) && (zone || style == CrateStyle.Altar || style == CrateStyle.Police || tally.legendary == 0);
                Check(pilot, ok, $"{crates.Length}x {kind.Key}: rara {Share(tally.rare, tally.opens)}, épica {Share(tally.epic, tally.opens)}, lendária {Share(tally.legendary, tally.opens)}, prêmio de chefe {Share(tally.prize, tally.opens)}, invasão {Share(tally.raid, tally.opens)}, moedas {tally.coins / (float)tally.opens:0.0} de média e {tally.mostCoins} no máximo");
                yield return null;
            }
            pilot.Note($"TOTAL caixas do mapa abertas uma vez: {mapCoins:0} moedas, {mapLegends:0.00} armas lendárias");
            GroundLoot ground = GroundLoot.instance;
            float floorCoins = 0f;
            float floorLegends = 0f;
            foreach (IGrouping<LootTag, LootSpot> tag in ground.serverSpots.GroupBy(spot => spot.tag).OrderBy(group => group.Key))
            {
                LootTable table = ground.TableFor(tag.Key);
                if (table == null) continue;
                float total = table.entries.Sum(entry => entry.weight);
                float Part(Func<LootEntry, bool> wanted) => table.entries.Where(entry => entry.item != null && wanted(entry)).Sum(entry => entry.weight) / total;
                float legends = Part(entry => IsWeapon(entry.item) && entry.item.rarity >= Rarity.Legendary);
                float prizes = Part(entry => bossPrizes.Contains(entry.item.id));
                float raid = Part(entry => raidTools.Contains(entry.item.id));
                float coins = table.entries.Where(entry => entry.item != null && entry.item.id == Trader.coinId).Sum(entry => entry.weight / total * (entry.min + entry.max) * 0.5f);
                int spots = tag.Count();
                floorCoins += coins * spots * ground.fillChance;
                floorLegends += legends * spots * ground.fillChance;
                Check(pilot, !cavern || prizes == 0f && (raid == 0f || tag.Key == LootTag.Military || tag.Key == LootTag.Deadzone), $"chão {tag.Key}: {spots} pontos, lendárias esperadas {legends * spots * ground.fillChance:0.00}, prêmio de chefe {prizes:P2}, invasão {raid:P2}, moedas {coins * spots * ground.fillChance:0}");
            }
            pilot.Note($"TOTAL chão: {floorCoins:0} moedas, {floorLegends:0.00} armas lendárias");
            pilot.Leave();
        }

        static IEnumerator Coins(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            MapDefinition map = Game.world.map;
            var ids = new HashSet<string>(map.campEnemies.Concat(map.militaryEnemies).Concat(map.roamerEnemies).Concat(map.campGuests).Concat(map.nightEnemies.Select(night => night.enemyId)));
            if (map.id == CavernMap.id) ids.UnionWith(new[] { "arqueiro_oco", "capitao_oco", "mineiro_cristal", "eco_nadir", "capataz", "zumbi" });
            Vector3 home = player.transform.position;
            foreach (WorldItem old in UnityEngine.Object.FindObjectsByType<WorldItem>()) old.NetworkObject.Despawn();
            long gotAll = 0;
            double fullAll = 0;
            foreach (string id in ids.OrderBy(name => name, StringComparer.Ordinal))
            {
                int killed = 0;
                int least = int.MaxValue;
                long coins = 0;
                int prizes = 0;
                double full = 0;
                double expected = 0;
                for (int k = 0; k < killsPerEnemy; k++)
                {
                    Enemy enemy = Game.enemies.ServerSpawn(id, home + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 5f, 1f);
                    if (enemy == null) continue;
                    if (k == 0)
                    {
                        for (int value = enemy.coinMin; value <= enemy.coinMax; value++)
                        {
                            full += value / (double)(enemy.coinMax - enemy.coinMin + 1);
                            expected += Enemy.CoinsFor(value, map) / (double)(enemy.coinMax - enemy.coinMin + 1);
                        }
                    }
                    for (int blow = 0; blow < 20 && enemy.isAlive; blow++) DamageSystem.Apply(enemy, new DamageInfo(1000000f, enemy.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                    if (enemy.isAlive) continue;
                    killed++;
                    int purse = 0;
                    foreach (WorldItem dropped in UnityEngine.Object.FindObjectsByType<WorldItem>())
                    {
                        if (!dropped.IsSpawned) continue;
                        ItemDefinition item = Game.items.Get(dropped.stack.Value.item);
                        if (item != null && item.id == Trader.coinId) purse += dropped.stack.Value.amount;
                        if (item != null && bossPrizes.Contains(item.id)) prizes++;
                        dropped.NetworkObject.Despawn();
                    }
                    coins += purse;
                    least = Mathf.Min(least, purse);
                    if (k % 8 != 7) continue;
                    yield return null;
                    foreach (Enemy body in UnityEngine.Object.FindObjectsByType<Enemy>()) if (body.IsSpawned) body.ServerVanish();
                }
                foreach (Enemy body in UnityEngine.Object.FindObjectsByType<Enemy>()) if (body.IsSpawned) body.ServerVanish();
                double mean = coins / (double)Mathf.Max(1, killed);
                gotAll += coins;
                fullAll += full * killed;
                Check(pilot, killed > killsPerEnemy / 2 && least >= 1 && prizes == 0 && Math.Abs(mean - expected) <= Math.Max(0.3, expected * 0.12), $"{id}: {killed} mortos, {mean:0.00} moedas por morte (esperado {expected:0.00}, cheio {full:0.00}), mínimo {least}, armas de chefe {prizes}");
            }
            double ratio = gotAll / Math.Max(1.0, fullAll);
            Check(pilot, Math.Abs(ratio - map.enemyCoins) < 0.04, $"{map.id}: {ratio:P1} das moedas cheias (alvo {map.enemyCoins:P0})");
            pilot.Leave();
        }
    }
}
