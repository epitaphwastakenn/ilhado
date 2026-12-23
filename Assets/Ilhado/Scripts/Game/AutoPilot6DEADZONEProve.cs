using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6DEADZONE
    {
        static readonly string[] forbidden = { "railgun", "minigun", "lanca_chamas", "bazuca_quadrupla" };

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player)
        {
            if (!Deadzone.exists)
            {
                Check(pilot, false, "mundo sem Zona Morta");
                pilot.Leave();
                yield break;
            }
            Check(pilot, Deadzone.set != null, "cenário da zona colocado: " + (Deadzone.set != null ? Deadzone.set.name : "nenhum"));
            yield return Placement(pilot, player);
            Tables(pilot);
            yield return Wait(4f);
            Horde(pilot);
            yield return Reach(pilot, player);
            yield return Altitude(pilot, player);
            yield return Exposure(pilot, player);
            Summary(pilot, "dzProve");
            pilot.Leave();
        }

        static IEnumerator Placement(AutoPilot pilot, PlayerAgent player)
        {
            BuildPiece piece = Game.data.buildCatalog.Find("fundacao_madeira");
            int allowed = 0;
            int refused = 0;
            string other = string.Empty;
            for (int i = 0; i < 8; i++)
            {
                Vector3 point = Deadzone.center + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * (Deadzone.radius + Deadzone.buildMargin - 1f);
                point.y = Game.terrain.GetHeight(point.x, point.z);
                player.ServerTeleport(point + Vector3.back * 3f + Vector3.up, 0f);
                yield return Wait(0.35f);
                if (Game.building.ValidatePlacement(piece, point, Quaternion.identity, player, false, out string reason)) allowed++;
                else if (reason.Contains("Zona Morta")) refused++;
                else other = reason;
            }
            Check(pilot, allowed == 0 && refused > 0, $"construção na beira da zona: {refused} recusas pela zona, {allowed} permitidas, outro motivo: {other}");
        }

        static void Tables(AutoPilot pilot)
        {
            string map = Game.world.map.id + "_";
            var results = new List<ItemStack>();
            foreach (string id in new[] { PoiDeadZone.coreTable, PoiDeadZone.caseTable, PoiDeadZone.districtTable })
            {
                LootTable table = Game.data.FindLoot(map + id);
                Check(pilot, table != null, "tabela " + map + id);
                if (table == null) continue;
                const int trials = 600;
                int special = 0;
                int empty = 0;
                var seen = new Dictionary<string, int>();
                for (int i = 0; i < trials; i++)
                {
                    results.Clear();
                    table.Roll(results, 0f);
                    if (results.Count == 0) empty++;
                    bool gun = false;
                    foreach (ItemStack stack in results)
                    {
                        ItemDefinition item = Game.items.Get(stack.item);
                        if (item == null) continue;
                        seen.TryGetValue(item.id, out int count);
                        seen[item.id] = count + 1;
                        if (System.Array.IndexOf(forbidden, item.id) >= 0) gun = true;
                    }
                    if (gun) special++;
                }
                var text = new System.Text.StringBuilder();
                foreach (KeyValuePair<string, int> pair in seen) text.Append(pair.Key).Append(' ').Append((pair.Value * 100f / trials).ToString("0.#")).Append("%  ");
                Check(pilot, empty == 0, $"{id}: arma proibida em {special * 100f / trials:0.0}% das aberturas; {text}");
            }
            int missing = 0;
            foreach (string id in forbidden) if (Game.items.Find(id) == null) missing++;
            pilot.Note($"armas especiais ainda sem item: {missing} de {forbidden.Length}");
        }

        static void Horde(AutoPilot pilot)
        {
            var cast = new Dictionary<string, int>();
            int outside = 0;
            int buried = 0;
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>())
            {
                if (!enemy.enemyId.StartsWith("zumbi") && enemy.enemyId != DeadzoneHorde.bruteId) continue;
                cast.TryGetValue(enemy.enemyId, out int count);
                cast[enemy.enemyId] = count + 1;
                if (!Deadzone.Contains(enemy.transform.position, 0f)) outside++;
                if (!Physics.Raycast(enemy.transform.position + Vector3.up * 0.6f, Vector3.down, 1.6f, Layers.groundMask, QueryTriggerInteraction.Ignore)) buried++;
            }
            var text = new System.Text.StringBuilder();
            int total = 0;
            foreach (KeyValuePair<string, int> pair in cast)
            {
                total += pair.Value;
                text.Append(pair.Key).Append(' ').Append(pair.Value).Append("  ");
            }
            Check(pilot, total >= 15 && outside == 0 && buried == 0, $"horda: {text} fora da zona {outside}, sem chão {buried}");
        }

        static IEnumerator Reach(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Vector3 gate = Feet(new Vector3(0f, 0f, 54f));
            player.ServerTeleport(gate, Deadzone.yaw + 180f);
            EnemyNav nav = Game.enemies.nav;
            float limit = Time.time + 25f;
            while (Time.time < limit && !nav.idle) yield return null;
            yield return Wait(2f);
            var corners = new Vector3[128];
            var goals = new List<(string name, Vector3 point)>();
            foreach (LootCrate crate in Object.FindObjectsByType<LootCrate>()) if (Deadzone.Contains(crate.transform.position, 0f)) goals.Add((crate.name.Replace("(Clone)", string.Empty), crate.transform.position - crate.transform.forward * 1.1f));
            foreach (DeadzoneSet.Spot room in Deadzone.set.rooms) goals.Add(("sala", Deadzone.World(room.position)));
            foreach (DeadzoneSet.Spot lair in Deadzone.set.lairs) goals.Add(("covil", Deadzone.World(lair.position)));
            Check(pilot, goals.Exists(goal => goal.name.Contains("Containment")), $"destinos na zona: {goals.Count}");
            foreach ((string name, Vector3 point) in goals)
            {
                player.ServerTeleport(point + Vector3.up * 0.2f, 0f);
                float until = Time.time + 6f;
                yield return Wait(0.5f);
                while (Time.time < until && (!nav.idle || !nav.Ready(point, 0))) yield return null;
                NavRoute route = NavRoute.Busy;
                int count = 0;
                for (int attempt = 0; attempt < 12 && route == NavRoute.Busy; attempt++)
                {
                    route = nav.FindRoute(gate, point, 0, corners, out count);
                    yield return null;
                }
                float length = 0f;
                for (int i = 1; i < count; i++) length += Vector3.Distance(corners[i - 1], corners[i]);
                float end = count > 0 ? Vector3.Distance(corners[count - 1], point) : -1f;
                Vector3 stood = player.transform.position;
                Check(pilot, route == NavRoute.Complete, $"caminho do portão até {name} em {Deadzone.Local(point)}: {route}, {length:0} m, falta {end:0.0} m; jogador parou a {Vector3.Distance(stood, point):0.0} m");
            }
        }

        static IEnumerator Altitude(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = false;
            player.ServerTeleport(Feet(new Vector3(0f, 0f, Deadzone.radius + 28f)), 0f);
            float limit = Time.time + 16f;
            while (Time.time < limit && player.vitals.dose01 > 0f) yield return null;
            float highest = 0f;
            for (float until = Time.time + 1.6f; Time.time < until;)
            {
                player.motor.Teleport(Deadzone.center + Vector3.up * (Deadzone.ceiling + 12f), 0f);
                highest = Mathf.Max(highest, player.vitals.dose01);
                yield return null;
            }
            float high = highest;
            for (float until = Time.time + 1.6f; Time.time < until;)
            {
                player.motor.Teleport(Deadzone.center + Vector3.up * 20f, 0f);
                highest = Mathf.Max(highest, player.vitals.dose01);
                yield return null;
            }
            Check(pilot, high <= 0f && highest > 0.05f, $"sem máscara, dose voando a {Deadzone.ceiling + 12f:0} m: {high:0.00}; a 20 m: {highest:0.00}");
        }

        static IEnumerator Exposure(AutoPilot pilot, PlayerAgent player)
        {
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) if (enemy.IsSpawned) enemy.ServerVanish();
            Vector3 middle = Feet(new Vector3(0f, 0f, 20f));
            player.ServerTeleport(Feet(new Vector3(0f, 0f, Deadzone.radius + 22f)), 0f);
            yield return Wait(1f);
            Check(pilot, player.vitals.dose01 <= 0f || !Deadzone.Contains(player.transform.position, 0f), "fora da zona a dose não sobe");
            player.vitals.godMode = false;
            player.vitals.health.Value = 100f;
            yield return Mask(pilot, player);
            player.ServerTeleport(middle, 0f);
            float masked = 0f;
            for (float until = Time.time + 9f; Time.time < until;)
            {
                masked = Mathf.Max(masked, player.vitals.dose01);
                yield return null;
            }
            Check(pilot, Deadzone.Wearing(player) && masked <= 0.01f && player.vitals.health.Value > 99f, $"com máscara, 9 s lá dentro: dose máxima {masked:0.00}, vida {player.vitals.health.Value:0}");
            player.inventory.RequestDropRpc(ItemLocation.AtEquip(EquipSlot.Mask), 1);
            yield return Wait(0.5f);
            float began = Time.time;
            float full = -1f;
            float first = -1f;
            float start = player.vitals.health.Value;
            while (Time.time - began < 60f && player.vitals.isAlive)
            {
                if (full < 0f && player.vitals.dose01 >= 0.999f) full = Time.time - began;
                if (first < 0f && player.vitals.health.Value < start - 1f) first = Time.time - began;
                yield return null;
            }
            float died = Time.time - began;
            Check(pilot, !player.vitals.isAlive && died > 14f && died < 40f, $"sem máscara: dose cheia em {full:0.0} s, primeiro dano em {first:0.0} s, morte em {died:0.0} s");
        }
    }
}
