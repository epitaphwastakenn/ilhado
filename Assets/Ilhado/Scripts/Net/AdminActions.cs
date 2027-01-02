using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class AdminSystem
    {
        string Perform(PlayerAgent actor, AdminAction action, string id, int amount, ulong target, out string problem)
        {
            problem = null;
            switch (action)
            {
                case AdminAction.Item: return GiveItem(actor, id, amount, target, out problem);
                case AdminAction.Enemy: return SpawnCreatures(actor, id, amount, false, out problem);
                case AdminAction.Giant: return SpawnCreatures(actor, id, amount, true, out problem);
                case AdminAction.Boss: return SpawnBoss(actor, id, out problem);
                case AdminAction.Vehicle: return SpawnVehicle(actor, id, out problem);
                case AdminAction.Repair: return RepairVehicle(actor, out problem);
                case AdminAction.Unlock: return UnlockVehicle(actor, out problem);
                case AdminAction.Place: return GoToPlace(actor, amount, out problem);
                case AdminAction.InfiniteAmmo:
                    infiniteAmmo.Value = !infiniteAmmo.Value;
                    return (infiniteAmmo.Value ? "ligou" : "desligou") + " a munição infinita para todos.";
                case AdminAction.Pvp:
                    if (Game.world == null) return null;
                    Game.world.SetPvp(!Game.world.pvp.Value);
                    return (Game.world.pvp.Value ? "ligou" : "desligou") + " o PvP.";
                case AdminAction.Coop:
                    if (Game.world == null || Game.groups == null) return null;
                    Game.groups.ServerSetCoop(!Game.world.coop.Value);
                    return (Game.world.coop.Value ? "juntou todos no mesmo grupo." : "desligou o grupo único.");
                case AdminAction.Day:
                    if (Game.world == null) return null;
                    Game.world.SkipToDay();
                    return "pulou para o próximo dia.";
                case AdminAction.Night:
                    if (Game.world == null) return null;
                    Game.world.SkipToNight();
                    return "pulou para a noite.";
                case AdminAction.Weather: return ChangeWeather(id, out problem);
                case AdminAction.Supply:
                    problem = "O mundo ainda não carregou.";
                    return SupplyDropSystem.instance != null ? SupplyDropSystem.instance.ServerSummon(actor, id, out problem) : null;
                case AdminAction.ClearEnemies: return ClearEnemies(actor, out problem);
                case AdminAction.ClearBosses: return ClearBosses(out problem);
                case AdminAction.Save:
                    if (Game.save == null) return null;
                    if (Game.save.SaveSilently()) return "salvou o mundo.";
                    problem = "Falha ao salvar: " + Game.save.lastError;
                    return null;
                default: return OnPlayers(actor, action, amount, target, out problem);
            }
        }

        bool Collect(ulong target)
        {
            targets.Clear();
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.IsSpawned || string.IsNullOrEmpty(player.displayName)) continue;
                if (target == everyone || player.OwnerClientId == target) targets.Add(player);
            }
            return targets.Count > 0;
        }

        string NameTargets(PlayerAgent actor, ulong target) => target == everyone ? "todos" : targets[0] == actor ? "si mesmo" : targets[0].displayName;

        string OnPlayers(PlayerAgent actor, AdminAction action, int amount, ulong target, out string problem)
        {
            problem = "Esse jogador não está mais no servidor.";
            if (!Collect(target)) return null;
            PlayerAgent only = targets[0];
            string who = NameTargets(actor, target);
            problem = null;
            switch (action)
            {
                case AdminAction.Heal:
                    foreach (PlayerAgent player in targets)
                    {
                        if (player.vitals == null) continue;
                        if (player.isAlive) player.vitals.ServerReviveFull();
                        else if (Game.session != null) Game.session.RespawnPlayer(player, false);
                        if (!player.isAlive) player.vitals.ServerReviveFull();
                    }
                    return "curou " + who + ".";
                case AdminAction.Kill:
                    foreach (PlayerAgent player in targets)
                    {
                        if (player.vitals != null && player.isAlive) player.vitals.ServerKill(new DamageInfo(9999f, player.transform.position, Vector3.down, DamageSource.Debug));
                    }
                    return "matou " + who + ".";
                case AdminAction.God:
                {
                    bool on = target == everyone ? !targets.TrueForAll(player => Has(player, AdminMark.God)) : !Has(only, AdminMark.God);
                    foreach (PlayerAgent player in targets)
                    {
                        if (player.vitals != null) player.vitals.godMode = on;
                        Mark(player, AdminMark.God, on);
                    }
                    return (on ? "ligou" : "desligou") + " o modo deus de " + who + ".";
                }
                case AdminAction.Fly:
                {
                    bool on = target == everyone ? !targets.TrueForAll(player => Has(player, AdminMark.Fly)) : !Has(only, AdminMark.Fly);
                    foreach (PlayerAgent player in targets) Mark(player, AdminMark.Fly, on);
                    return (on ? "ligou" : "desligou") + " o voo de " + who + ".";
                }
                case AdminAction.GoTo:
                    if (target == everyone || only == actor)
                    {
                        problem = "Escolha outro jogador.";
                        return null;
                    }
                    actor.ServerTeleport(Beside(only), actor.transform.eulerAngles.y);
                    return "foi até " + who + ".";
                case AdminAction.Bring:
                {
                    int moved = 0;
                    foreach (PlayerAgent player in targets)
                    {
                        if (player == actor || !player.isAlive) continue;
                        player.ServerTeleport(Beside(actor, moved++), player.transform.eulerAngles.y);
                    }
                    if (moved == 0)
                    {
                        problem = "Ninguém vivo para trazer.";
                        return null;
                    }
                    return "trouxe " + who + " para perto.";
                }
                case AdminAction.Reputation:
                    amount = Mathf.Clamp(amount, -Reputation.limit * 2, Reputation.limit * 2);
                    foreach (PlayerAgent player in targets) player.ServerSetReputation(player.reputation.Value + amount);
                    return target == everyone ? "mudou a reputação de todos em " + Reputation.Signed(amount) + "." : "mudou a reputação de " + who + " para " + Reputation.Signed(only.reputation.Value) + ".";
                case AdminAction.ClearReputation:
                    foreach (PlayerAgent player in targets) player.ServerSetReputation(0);
                    return "zerou a reputação de " + who + ".";
                case AdminAction.ClearBounty:
                {
                    int cleared = 0;
                    foreach (PlayerAgent player in targets)
                    {
                        if (player.bounty.Value <= 0) continue;
                        player.ServerSetBounty(0, 0f);
                        cleared++;
                    }
                    if (cleared == 0)
                    {
                        problem = "Ninguém aí tem recompensa pela cabeça.";
                        return null;
                    }
                    return "tirou a recompensa pela cabeça de " + who + ".";
                }
                case AdminAction.Grant:
                    if (actor.OwnerClientId != NetworkManager.ServerClientId)
                    {
                        problem = "Só quem hospeda pode dar ou tirar o painel.";
                        return null;
                    }
                    if (target == everyone || only == actor)
                    {
                        problem = "Escolha outro jogador.";
                        return null;
                    }
                    bool grant = !Has(only, AdminMark.Admin);
                    Mark(only, AdminMark.Admin, grant);
                    if (Game.chat != null) Game.chat.ServerNotify(only.OwnerClientId, grant ? "Você agora é admin. F1 abre o painel." : "Você não é mais admin.", grant ? UiTheme.accent : UiTheme.textDim);
                    return grant ? "deu o painel de admin para " + who + "." : "tirou o painel de admin de " + who + ".";
                default: return null;
            }
        }

        static Vector3 Beside(PlayerAgent player, int order = 0)
        {
            Vector3 origin = player.transform.position + Vector3.up * 0.9f;
            for (int i = 0; i < 8; i++)
            {
                Vector3 way = Quaternion.Euler(0f, player.transform.eulerAngles.y + (order + i) * 45f, 0f) * Vector3.forward;
                if (Physics.SphereCast(origin, 0.35f, way, out _, 1.8f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                Vector3 spot = origin + way * 1.6f;
                if (Physics.Raycast(spot, Vector3.down, out RaycastHit hit, 3f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return hit.point + Vector3.up * 0.05f;
            }
            return player.transform.position + Vector3.up * 0.1f;
        }

        string GiveItem(PlayerAgent actor, string id, int amount, ulong target, out string problem)
        {
            problem = "Esse jogador não está mais no servidor.";
            if (!Collect(target)) return null;
            string who = targets.Count == 1 && targets[0] == actor ? null : NameTargets(actor, target);
            string verb = who == null ? "pegou " : "deu ";
            string end = who == null ? "." : " para " + who + ".";
            amount = Mathf.Clamp(amount, 1, maxItems);
            if (id == materialsId)
            {
                foreach (PlayerAgent player in targets)
                {
                    foreach (string material in new[] { "madeira", "pedra", "metal" }) DebugCheats.Give(player, material, amount);
                }
                return verb + amount + " de madeira, pedra e metal" + end;
            }
            ItemDefinition definition = Game.items != null ? Game.items.Find(id) : null;
            if (definition == null)
            {
                problem = "Item não encontrado.";
                return null;
            }
            WeaponDefinition gun = definition.weapon != null && definition.weapon.isGun ? definition.weapon : null;
            if (definition.maxStack <= 1) amount = Mathf.Min(amount, 10);
            foreach (PlayerAgent player in targets)
            {
                DebugCheats.Give(player, id, amount);
                if (gun != null && gun.ammoItem != null) DebugCheats.Give(player, gun.ammoItem.id, Mathf.Max(gun.magazineSize * 3, gun.ammoItem.maxStack));
            }
            return verb + amount + "x " + definition.displayName + (gun != null && gun.ammoItem != null ? " com munição" : string.Empty) + end;
        }

        string SpawnCreatures(PlayerAgent actor, string id, int amount, bool giant, out string problem)
        {
            problem = "Criatura não encontrada.";
            EnemyManager enemies = Game.enemies;
            GameObject prefab = enemies != null ? enemies.PrefabFor(id) : null;
            Enemy kind = prefab != null ? prefab.GetComponent<Enemy>() : null;
            if (kind == null) return null;
            if (enemies.aliveCount > 220)
            {
                problem = "Já tem criatura demais no mundo. Elimine algumas antes.";
                return null;
            }
            giant &= !kind.isAnimal;
            amount = Mathf.Clamp(amount, 1, giant ? 5 : maxCreatures);
            Vector3 center = Ahead(actor, giant ? 16f : 9f + amount * 0.25f);
            int made = 0;
            for (int i = 0; i < amount; i++)
            {
                Vector2 offset = i == 0 ? Vector2.zero : Random.insideUnitCircle * (giant ? 7f : 1.5f + amount * 0.3f);
                Vector3 spot = center + new Vector3(offset.x, 0f, offset.y);
                Enemy enemy = giant ? enemies.ServerSpawnChampion(id, spot, actor) : enemies.ServerSpawn(id, spot, 1f);
                if (enemy != null) made++;
            }
            if (made == 0) return null;
            return "criou " + made + "x " + kind.displayName + (giant ? " gigante." : ".");
        }

        static Vector3 Ahead(PlayerAgent actor, float distance, bool indoors = true)
        {
            Vector3 way = Quaternion.Euler(0f, actor.transform.eulerAngles.y, 0f) * Vector3.forward;
            Vector3 eye = actor.transform.position + Vector3.up * 1.4f;
            if (indoors && Physics.Raycast(eye, way, out RaycastHit hit, distance, Layers.groundMask, QueryTriggerInteraction.Ignore)) distance = Mathf.Max(1.5f, hit.distance - 1f);
            Vector3 spot = actor.transform.position + way * distance;
            return Game.terrain != null && Game.terrain.isGenerated ? Game.terrain.ClampToBounds(spot) : spot;
        }

        string SpawnBoss(PlayerAgent actor, string id, out string problem)
        {
            problem = "Chefes ainda não estão disponíveis neste mundo.";
            if (Game.bosses == null) return null;
            int alive = 0;
            foreach (BossBase other in BossBase.all) if (other != null && other.IsSpawned && other.isAlive) alive++;
            if (alive >= maxBosses)
            {
                problem = "Já tem " + maxBosses + " chefes vivos. Remova alguns antes.";
                return null;
            }
            BossBase boss = Game.bosses.ServerSpawnAdmin(id, Ahead(actor, 36f, false), actor);
            if (boss == null)
            {
                problem = "Chefe não encontrado.";
                return null;
            }
            return "invocou o chefe " + boss.displayName + ".";
        }

        static string SpawnVehicle(PlayerAgent actor, string id, out string problem)
        {
            problem = "Sem espaço livre aqui perto. Vá para um lugar aberto e plano.";
            VehicleSystem vehicles = VehicleSystem.instance;
            Vehicle prefab = vehicles != null ? vehicles.PrefabOf(id) : null;
            if (prefab == null)
            {
                problem = "Veículo não encontrado.";
                return null;
            }
            Vehicle made = vehicles.ServerSpawnAdmin(id, actor.transform);
            if (made == null) return null;
            float distance = Vector3.Distance(made.transform.position, actor.transform.position);
            return "criou um veículo: " + prefab.displayName + (distance > 25f ? " (a " + Mathf.RoundToInt(distance) + " m)." : ".");
        }

        static string UnlockVehicle(PlayerAgent actor, out string problem)
        {
            Vehicle best = NearestVehicle(actor);
            problem = best == null ? "Nenhum veículo por perto." : best.displayName + " não está trancado.";
            if (best == null || !best.isLocked) return null;
            best.ServerUnlock();
            return "destrancou: " + best.displayName + ".";
        }

        static Vehicle NearestVehicle(PlayerAgent actor)
        {
            Vehicle best = actor.seat != null && actor.seat.isSeated ? actor.seat.vehicle : null;
            float nearest = 15f;
            if (best == null)
            {
                foreach (Vehicle vehicle in Vehicle.all)
                {
                    float distance = Vector3.Distance(vehicle.transform.position, actor.transform.position);
                    if (!vehicle.IsSpawned || !vehicle.isRunnable || distance >= nearest) continue;
                    nearest = distance;
                    best = vehicle;
                }
            }
            return best;
        }

        static string RepairVehicle(PlayerAgent actor, out string problem)
        {
            problem = "Nenhum veículo por perto.";
            Vehicle best = NearestVehicle(actor);
            if (best == null || !best.isRunnable) return null;
            best.ServerMend();
            best.health.Value = best.maxHealth;
            best.fuel.Value = best.tankLiters;
            if (best.armament != null) best.armament.ServerFill();
            return "consertou e abasteceu: " + best.displayName + ".";
        }

        static string GoToPlace(PlayerAgent actor, int index, out string problem)
        {
            problem = "Lugar não encontrado.";
            IReadOnlyList<PoiInfo> places = Game.pois != null ? Game.pois.pois : null;
            if (places == null || index < 0 || index >= places.Count) return null;
            PoiInfo place = places[index];
            Vector3 spot = place.position;
            for (int i = 0; i < 24; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward;
                Vector3 candidate = place.position + way * (place.radius * (i < 8 ? 0.95f : i < 16 ? 1.1f : 0.6f));
                if (Game.terrain == null || !Game.terrain.IsLand(candidate.x, candidate.z)) continue;
                candidate.y = Game.terrain.SurfaceHeight(candidate.x, candidate.z) + 0.1f;
                spot = candidate;
                if (!Physics.CheckCapsule(candidate + Vector3.up * 0.5f, candidate + Vector3.up * 1.7f, 0.4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) break;
            }
            Vector3 look = place.position - spot;
            actor.ServerTeleport(spot, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
            return "foi para " + place.name + ".";
        }

        static string ChangeWeather(string id, out string problem)
        {
            problem = "Clima não encontrado.";
            WeatherSystem weather = WeatherSystem.instance;
            if (weather == null || !WeatherPlan.TryParse(id, out WeatherKind kind)) return null;
            weather.ServerBegin(kind, 1f, 180f, Random.Range(0f, 360f));
            return "mudou o clima para " + WeatherPlan.Of(kind).title.ToLowerInvariant() + ".";
        }

        static string ClearEnemies(PlayerAgent actor, out string problem)
        {
            problem = "Nenhuma criatura por perto.";
            if (Game.enemies == null) return null;
            int before = Game.enemies.aliveCount;
            Game.enemies.ServerKillAll(actor.transform.position, 100f);
            int killed = Mathf.Max(0, before - Game.enemies.aliveCount);
            return killed > 0 ? "eliminou " + killed + " criaturas num raio de 100 m." : null;
        }

        static string ClearBosses(out string problem)
        {
            problem = "Nenhum chefe vivo.";
            int removed = 0;
            for (int i = BossBase.all.Count - 1; i >= 0; i--)
            {
                if (i >= BossBase.all.Count) continue;
                BossBase boss = BossBase.all[i];
                if (boss == null || !boss.IsSpawned || !boss.isAlive) continue;
                boss.ServerVanish();
                removed++;
            }
            return removed > 0 ? "removeu " + removed + (removed == 1 ? " chefe." : " chefes.") : null;
        }
    }
}
