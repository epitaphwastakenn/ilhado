using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80PEDIDOS
    {
        public static void Register()
        {
            AutoPilot.RegisterMode("pd80Loja", (pilot, player, t) => { if (t > 2f && pilot.Once("pd80Loja")) pilot.StartCoroutine(Shop(pilot, player)); });
            AutoPilot.RegisterMode("pd80Chefe", (pilot, player, t) => { if (t > 2f && pilot.Once("pd80Chefe")) pilot.StartCoroutine(Boss(pilot, player)); });
            AutoPilot.RegisterMode("pd80Radiacao", (pilot, player, t) => { if (t > 2f && pilot.Once("pd80Radiacao")) pilot.StartCoroutine(Radiation(pilot, player)); });
            AutoPilot.RegisterMode("pd80Nick", (pilot, player, t) => { if (t > 2f && pilot.Once("pd80Nick")) pilot.StartCoroutine(Game.isHost ? NameHost(pilot, player) : NameGuest(pilot)); });
            AutoPilot.ShareMode("pd80Nick");
            AutoPilot.RegisterMode("pd80Lendarias", (pilot, player, t) => { if (t > 2f && pilot.Once("pd80Lendarias")) pilot.StartCoroutine(Legends(pilot, player)); });
        }

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static int CountLegends(LootTable table, int rounds, out int guns)
        {
            var rolled = new System.Collections.Generic.List<ItemStack>();
            int found = 0;
            guns = 0;
            for (int i = 0; i < rounds; i++)
            {
                rolled.Clear();
                table.Roll(rolled, 100f);
                foreach (ItemStack stack in rolled)
                {
                    ItemDefinition item = Game.items.Get(stack.item);
                    if (item == null || item.weapon == null) continue;
                    if (item.weapon.isGun) guns++;
                    if (item.rarity >= Rarity.Legendary) found++;
                }
            }
            return found;
        }

        static IEnumerator Legends(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            string map = Game.world.map.id;
            foreach (string kind in new[] { "military", "tag_military" })
            {
                int legends = CountLegends(Game.data.FindLoot(map + "_" + kind), 60000, out int guns);
                Check(pilot, legends == 0 && guns > 100, $"{map}_{kind}: {legends} lendárias em {guns} armas sorteadas");
            }
            foreach (string kind in new[] { "bossarena", "crate_deadzone", "crate_core", "tag_deadzone" })
            {
                int legends = CountLegends(Game.data.FindLoot(map + "_" + kind), 20000, out int guns);
                Check(pilot, legends > 0, $"{map}_{kind} continua com lendárias: {legends} em {guns} armas");
            }
            Vector3 far = Vector3.zero;
            Vector3 inside = Vector3.zero;
            foreach (PoiInfo poi in Game.pois.pois)
            {
                if (poi.kind == PoiKind.Military) inside = poi.position;
                if (poi.kind == PoiKind.Village || poi.kind == PoiKind.Farm) far = poi.position;
            }
            foreach (bool barracks in new[] { true, false })
            {
                Vector3 spot = barracks ? inside : far;
                player.ServerTeleport(EnemyManager.GroundAt(spot) + Vector3.up * 0.3f, 0f);
                yield return new WaitForSeconds(2f);
                int legends = 0;
                int weapons = 0;
                int killed = 0;
                foreach (WorldItem old in Object.FindObjectsByType<WorldItem>()) old.NetworkObject.Despawn();
                for (int wave = 0; wave < 50; wave++)
                {
                    for (int k = 0; k < 8; k++)
                    {
                        Enemy enemy = Game.enemies.ServerSpawnChampion("cacador", EnemyManager.GroundAt(spot + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 5f), player);
                        if (enemy == null) continue;
                        DamageSystem.Apply(enemy, new DamageInfo(1000000f, enemy.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                        if (!enemy.isAlive) killed++;
                    }
                    yield return null;
                    foreach (WorldItem dropped in Object.FindObjectsByType<WorldItem>())
                    {
                        ItemDefinition item = Game.items.Get(dropped.stack.Value.item);
                        if (item != null && item.weapon != null) weapons++;
                        if (item != null && item.weapon != null && item.rarity >= Rarity.Legendary) legends++;
                        dropped.NetworkObject.Despawn();
                    }
                    foreach (Enemy body in Object.FindObjectsByType<Enemy>()) if (body.IsSpawned) body.ServerVanish();
                }
                Check(pilot, killed > 200 && weapons > 0 && (barracks ? legends == 0 : legends > 0), $"{(barracks ? "base militar" : "fora da base")}: {killed} campeões mortos, {weapons} armas no chão, {legends} lendárias");
            }
            pilot.Leave();
        }

        static IEnumerator Shop(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            foreach (ShopCatalog shop in Game.data.shops)
            {
                int looked = 0;
                foreach (CraftingRecipe recipe in Game.data.crafting.recipes)
                {
                    float cost = 0f;
                    float powder = 0f;
                    bool bought = true;
                    foreach (var ingredient in recipe.ingredients)
                    {
                        ShopEntry entry = shop.Get(shop.IndexOf(ingredient.item));
                        bought &= entry != null;
                        if (entry == null) continue;
                        cost += entry.unitPrice * ingredient.amount;
                        if (ingredient.item.id == "polvora") powder += entry.unitPrice * ingredient.amount;
                    }
                    int sold = shop.SellValue(recipe.result, recipe.amount, 0.4f);
                    if (!bought || sold <= 0) continue;
                    looked++;
                    bool ok = sold <= cost && (powder <= 0f || sold <= powder);
                    if (!ok || recipe.id == "c4" || recipe.id == "granada" || recipe.id == "picareta") Check(pilot, ok, $"{shop.id} {recipe.id}: material {cost:0.#}, pólvora {powder:0.#}, venda {sold}");
                }
                Check(pilot, looked > 5, $"{shop.id}: {looked} receitas com material à venda conferidas");
            }
            player.ServerTeleport(player.transform.position + Vector3.up, 0f);
            yield return new WaitForSeconds(1f);
            Vehicle vehicle = Object.FindAnyObjectByType<Vehicle>();
            DamageNumbers numbers = Game.ui.hud.damageNumbers;
            Check(pilot, vehicle != null && numbers != null, "veículo e números de dano achados");
            if (vehicle != null)
            {
                float before = vehicle.health.Value;
                int most = 0;
                DamageSystem.Apply(vehicle, new DamageInfo(40f, vehicle.transform.position, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                for (float until = Time.time + 1f; Time.time < until;)
                {
                    most = Mathf.Max(most, numbers.aliveCount);
                    yield return null;
                }
                Check(pilot, vehicle.health.Value < before && most == 0, $"tiro no veículo: vida {before:0} para {vehicle.health.Value:0}, números na tela {most}");
            }
            GameEvents.RaiseHitConfirmed(new HitConfirm { amount = 12f, point = player.transform.position + player.transform.forward * 3f });
            Check(pilot, numbers.aliveCount == 1, "números continuam nos outros alvos: " + numbers.aliveCount);
            pilot.Leave();
        }

        static IEnumerator Boss(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            Vector3 home = Game.pois.bossArena;
            home = EnemyManager.GroundAt(home);
            player.ServerTeleport(home + Vector3.up * 0.3f, 0f);
            yield return new WaitForSeconds(2f);
            StructurePiece flag = Game.building.ServerSpawnFor(Game.building.catalog.Find("bandeira"), home + Vector3.right * 3f, Quaternion.identity, player);
            yield return new WaitForSeconds(1f);
            Check(pilot, flag != null && Game.building.IsHome(player), "jogador está na própria base");
            BossBase boss = Game.bosses.ServerSpawnDebug(Game.world.map.bosses[0], EnemyManager.GroundAt(home + Vector3.forward * 44f));
            yield return new WaitForSeconds(boss.introDuration + 1f);
            boss.ServerMarchNow();
            int hunted = 0;
            int marched = 0;
            for (float until = Time.time + 60f; Time.time < until;)
            {
                if (boss.hasTarget) hunted++;
                if (boss.currentErrand == BossErrand.Player || boss.currentErrand == BossErrand.Base) marched++;
                yield return new WaitForSeconds(0.25f);
            }
            Check(pilot, hunted == 0 && marched == 0, $"60 s em casa: atacou {hunted} vezes, farejou ou marchou para a base {marched} vezes");
            Vector3 away = boss.transform.position + (boss.transform.position - home).normalized * 24f;
            for (int i = 0; i < 40 && !boss.hasTarget; i++)
            {
                if (i % 8 == 0) player.ServerTeleport(EnemyManager.GroundAt(boss.transform.position + Quaternion.Euler(0f, i * 11f, 0f) * (away - boss.transform.position)) + Vector3.up * 0.3f, 0f);
                yield return new WaitForSeconds(0.25f);
            }
            Check(pilot, !Game.building.IsHome(player) && boss.hasTarget, "fora da base o chefe ataca de novo");
            boss.transform.position = EnemyManager.GroundAt(home + Vector3.forward * 40f);
            player.ServerTeleport(home + Vector3.up * 0.3f, 0f);
            yield return new WaitForSeconds(3f);
            Check(pilot, !boss.hasTarget && !boss.IsValidTarget(player), "voltou para casa sem ter ferido o chefe: ele larga");
            boss.transform.position = EnemyManager.GroundAt(home + Vector3.forward * 40f);
            yield return new WaitForSeconds(0.5f);
            Check(pilot, !boss.hasTarget, "chefe a 40 m, jogador quieto em casa: ele ignora");
            DamageSystem.Apply(boss, new DamageInfo(50f, boss.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
            yield return new WaitForSeconds(2f);
            Check(pilot, boss.target == player, $"atirou no chefe de dentro da base: ele revida, a {BossBase.PlanarDistance(boss.transform.position, home):0} m");
            yield return new WaitForSeconds(46f);
            Check(pilot, !boss.IsValidTarget(player), "46 s sem ferir o chefe: ele deixa a base em paz");
            pilot.Leave();
        }

        static IEnumerator Radiation(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            Vector3 deep = Deadzone.World(Deadzone.set.rooms[0].position) + Vector3.up * 0.2f;
            for (int round = 0; round < 2; round++)
            {
                player.vitals.godMode = true;
                foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) if (enemy.IsSpawned) enemy.ServerVanish();
                player.ServerTeleport(deep, 0f);
                yield return new WaitForSeconds(0.5f);
                player.vitals.health.Value = 100f;
                player.vitals.godMode = false;
                bool healing = round == 1;
                float began = Time.time;
                float full = -1f;
                float next = -1f;
                int used = 0;
                while (Time.time - began < 60f && player.vitals.isAlive)
                {
                    if (full < 0f && player.vitals.dose01 >= 0.999f)
                    {
                        full = Time.time - began;
                        next = Time.time + 2f;
                    }
                    if (healing && full > 0f && Time.time >= next)
                    {
                        next += 2f;
                        used++;
                        player.vitals.ServerHeal(50f);
                    }
                    yield return null;
                }
                float died = Time.time - began;
                Check(pilot, !player.vitals.isAlive && full > 9f && died < 45f, $"{(healing ? "usando bandagem sem parar" : "sem se curar")}: radiação cheia em {full:0.0} s, morte em {died:0.0} s, {died - full:0.0} s depois, bandagens {used}");
                for (float until = Time.time + 25f; Time.time < until && !player.vitals.isAlive;)
                {
                    player.RequestRespawnRpc(false);
                    yield return new WaitForSeconds(0.5f);
                }
                yield return new WaitForSeconds(1f);
            }
            pilot.Leave();
        }

        static IEnumerator NameHost(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            while (Game.players.Count < 2) yield return null;
            Game.groups.ServerSetCoop(true);
            yield return new WaitForSeconds(4f);
            PlayerAgent guest = Game.players[0] == player ? Game.players[1] : Game.players[0];
            Nameplates plates = Game.ui.hud.nameplates;
            bool shown = false;
            for (float until = Time.time + 15f; Time.time < until && !shown;)
            {
                guest.ServerTeleport(player.transform.position + Vector3.ProjectOnPlane(Camera.main != null ? Camera.main.transform.forward : player.transform.forward, Vector3.up).normalized * 6f + Vector3.up * 0.3f, 0f);
                yield return new WaitForSeconds(0.5f);
                shown = plates.Shows(guest) && !plates.isEmpty;
            }
            Check(pilot, shown, $"nick do aliado aparece (aliados {Game.groups.AreAllies(player, guest)}, vivo {guest.isAlive}, distância {Vector3.Distance(guest.transform.position, player.transform.position):0})");
            float waited = Time.time;
            while (Game.players.Count > 1 && Time.time - waited < 60f) yield return null;
            Check(pilot, Game.players.Count == 1, "aliado saiu do jogo");
            yield return new WaitForSeconds(1.5f);
            Check(pilot, plates.isEmpty, "nick some da tela quando o aliado sai");
            pilot.Leave();
        }

        static IEnumerator NameGuest(AutoPilot pilot)
        {
            pilot.Once("timeout");
            yield return new WaitForSeconds(26f);
            pilot.Leave();
        }
    }
}
