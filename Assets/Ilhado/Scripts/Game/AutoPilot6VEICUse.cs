using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6VEIC
    {
        static IEnumerator Damage(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            var car = (VehicleCar)VehicleSystem.instance.Spawn("carro", new Vector3(0f, labHeight + 0.05f, -100f), Quaternion.identity, Swatch.ClothRed);
            car.ServerSetup(car.maxHealth, car.tankLiters);
            yield return new WaitForSeconds(1f);
            yield return Board(pilot, player, car);
            Enemy weak = Game.enemies.ServerSpawn("goblin", new Vector3(0f, labHeight + 0.1f, -40f), 1f);
            if (weak == null) weak = Game.enemies.ServerSpawn(FirstEnemy(), new Vector3(0f, labHeight + 0.1f, -40f), 1f);
            float before = weak != null ? weak.health.Value : 0f;
            string name = weak != null ? weak.displayName : "nenhum";
            float fullHealth = car.health.Value;
            move = Vector2.up;
            float limit = Time.time + 9f;
            bool thrown = false;
            float closest = 99f;
            while (car.transform.position.z < 10f && Time.time < limit)
            {
                if (weak != null && !thrown && car.speed > 13f)
                {
                    thrown = true;
                    weak.Relocate(car.transform.position + car.transform.forward * 11f);
                    before = weak.health.Value;
                }
                if (weak != null) closest = Mathf.Min(closest, Vector3.Distance(weak.transform.position, car.transform.position));
                yield return null;
            }
            float after = weak != null && weak.isAlive ? weak.health.Value : 0f;
            Check(pilot, "atropela inimigo", before > 0f && after < before - 30f, name + " " + before.ToString("F0") + " -> " + after.ToString("F0") + ", carro " + fullHealth.ToString("F0") + " -> " + car.health.Value.ToString("F0") + ", a " + car.speed.ToString("F1") + " m/s, passou a " + closest.ToString("F1") + " m");
            Slab("Muro", new Vector3(0f, labHeight + 2f, car.transform.position.z + 45f), new Vector3(20f, 4f, 1f), Quaternion.identity);
            fullHealth = car.health.Value;
            float top = 0f;
            limit = Time.time + 6f;
            while (Time.time < limit && (top < 5f || car.speed > 4f))
            {
                top = Mathf.Max(top, car.speed);
                yield return null;
            }
            yield return new WaitForSeconds(0.6f);
            move = Vector2.zero;
            Check(pilot, "batida estraga o carro", car.health.Value < fullHealth - 40f && car.isRunnable, "bateu a " + top.ToString("F1") + " m/s, lataria " + fullHealth.ToString("F0") + " -> " + car.health.Value.ToString("F0"));
            float hull = car.health.Value;
            bool landed = DamageSystem.Apply(car, new DamageInfo(40f, car.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
            Check(pilot, "tiro fere o carro", landed && car.health.Value < hull, hull.ToString("F0") + " -> " + car.health.Value.ToString("F0"));
            car.ServerSetup(car.maxHealth * 0.13f, car.fuel.Value);
            yield return new WaitForSeconds(0.5f);
            bool burning = car.isBurning;
            limit = Time.time + 18f;
            while (car.isRunnable && Time.time < limit) yield return null;
            yield return new WaitForSeconds(1.2f);
            Check(pilot, "pega fogo e explode", burning && car.isWreck && !player.seat.isLinked, "queimou=" + burning + ", destroco=" + car.isWreck + ", motorista fora=" + !player.seat.isLinked + ", altura " + (player.transform.position.y - labHeight).ToString("F1"));
            car.NetworkObject.Despawn(true);
            yield return Fell(pilot, player);
            End(pilot);
        }

        static string FirstEnemy()
        {
            MapDefinition map = Game.world.map;
            return map != null && map.militaryEnemies != null && map.militaryEnemies.Length > 0 ? map.militaryEnemies[0] : "bandido";
        }

        static IEnumerator Fell(AutoPilot pilot, PlayerAgent player)
        {
            ResourceNode best = null;
            Vector3 from = Vector3.zero;
            float score = float.MaxValue;
            IReadOnlyList<ResourceNode> nodes = Game.terrain.resourceNodes;
            for (int i = 0; i < nodes.Count; i += 3)
            {
                ResourceNode node = nodes[i];
                if (node == null || node.kind != ResourceKind.Wood || node.isDepleted) continue;
                Vector3 root = node.transform.position;
                for (int k = 0; k < 8; k++)
                {
                    Vector3 away = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward;
                    Vector3 start = root - away * 32f;
                    if (!Game.terrain.IsLand(start.x, start.z)) continue;
                    start.y = Game.terrain.GetHeight(start.x, start.z);
                    float slope = Mathf.Abs(start.y - root.y);
                    if (slope > 2f || slope >= score) continue;
                    if (Physics.BoxCast(start + Vector3.up * 1.6f, new Vector3(1.2f, 0.6f, 1f), away, out RaycastHit hit, Quaternion.LookRotation(away), 36f, Layers.groundMask, QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<ResourceNode>() != node) continue;
                    score = slope;
                    best = node;
                    from = start;
                }
                if (score < 0.4f) break;
            }
            if (best == null)
            {
                Check(pilot, "derruba arvore", false, "nenhuma arvore com pista livre");
                yield break;
            }
            Vector3 course = best.transform.position - from;
            course.y = 0f;
            Vehicle car = VehicleSystem.instance.Spawn("picape", from + Vector3.up * 0.4f, Quaternion.LookRotation(course), Swatch.ClothRed);
            car.ServerSetup(car.maxHealth, car.tankLiters);
            yield return new WaitForSeconds(1.5f);
            yield return Board(pilot, player, car);
            move = Vector2.up;
            float top = 0f;
            float limit = Time.time + 8f;
            while (!best.isDepleted && Time.time < limit)
            {
                top = Mathf.Max(top, car.speed);
                yield return null;
            }
            float left = car.speed;
            yield return new WaitForSeconds(0.5f);
            move = Vector2.zero;
            Check(pilot, "derruba arvore", best.isDepleted && left > 3f, "arvore caiu=" + best.isDepleted + ", chegou a " + top.ToString("F1") + " m/s e seguiu a " + left.ToString("F1"));
            yield return new WaitForSeconds(2f);
            yield return Leave(pilot, player, car);
        }

        static IEnumerator Service(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            IReadOnlyList<Vector3> pumps = Game.pois.fuelPumps;
            pilot.Note("bombas no mapa: " + pumps.Count);
            Slab("Patio", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(120f, 1f, 120f), Quaternion.identity);
            Vehicle car = VehicleSystem.instance.Spawn("jipe", new Vector3(0f, labHeight + 0.05f, 0f), Quaternion.identity, Swatch.ClothRed);
            car.ServerSetup(car.maxHealth * 0.4f, 5f);
            yield return new WaitForSeconds(1.2f);
            player.motor.Teleport(car.transform.TransformPoint(new Vector3(-1.9f, 0.1f, 0f)), 90f);
            player.inventory.ServerClear();
            DebugCheats.Give(player, Vehicle.canItem, 1);
            DebugCheats.Give(player, Vehicle.kitItem, 1);
            yield return new WaitForSeconds(1f);
            yield return Hold(player, Vehicle.canItem);
            string prompt = car.GetPrompt(player);
            car.Interact(player);
            yield return new WaitForSeconds(4.5f);
            Check(pilot, "galao abastece", car.fuel.Value > 34f && player.inventory.ServerCount(Game.items.IndexOf(Vehicle.canItem)) == 1 && FuelCan.Left(player.inventory.heldStack) < 0.1f && !player.seat.isLinked, "aviso \"" + prompt + "\", tanque 5 -> " + car.fuel.Value.ToString("F1"));
            yield return Hold(player, Vehicle.kitItem);
            float hull = car.health.Value;
            prompt = car.GetPrompt(player);
            car.Interact(player);
            yield return new WaitForSeconds(0.5f);
            Check(pilot, "kit conserta", car.health.Value > hull + car.maxHealth * 0.25f, "aviso \"" + prompt + "\", lataria " + hull.ToString("F0") + " -> " + car.health.Value.ToString("F0"));
            player.motor.Teleport(car.transform.TransformPoint(new Vector3(0f, 0.1f, -3.2f)), 0f);
            yield return new WaitForSeconds(0.4f);
            car.trunk.ServerAdd(Game.items.Create("madeira", 40));
            prompt = car.trunk.GetPrompt(player);
            car.trunk.Interact(player);
            yield return new WaitForSeconds(0.6f);
            Check(pilot, "porta-malas abre", ContainerBase.current == car.trunk, "aviso \"" + prompt + "\", " + car.trunk.width + "x" + car.trunk.height);
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
            if (pumps.Count > 0)
            {
                Vector3 pump = pumps[0];
                Vector3 beside = pump + Vector3.right * 2.6f;
                beside.y = Game.terrain.GetHeight(beside.x, beside.z) + 0.4f;
                car.ServerPlace(beside, Quaternion.identity, Vector3.zero);
                yield return new WaitForSeconds(1.5f);
                player.ServerTeleport(pump + Vector3.left * 1.2f, 90f);
                yield return new WaitForSeconds(0.8f);
                car.ServerSetup(car.health.Value, 4f);
                FuelPump found = null;
                foreach (FuelPump candidate in Object.FindObjectsByType<FuelPump>())
                {
                    if (Vector3.Distance(candidate.transform.position, pump) < 0.5f) found = candidate;
                }
                if (found != null)
                {
                    prompt = found.GetPrompt(player);
                    found.Interact(player);
                }
                yield return new WaitForSeconds(3f);
                Check(pilot, "bomba do posto enche", found != null && car.fuel.Value > 15f, "aviso \"" + prompt + "\", tanque 4 -> " + car.fuel.Value.ToString("F1") + ", a " + Vector3.Distance(car.NearestPoint(pump), pump).ToString("F1") + " m");
            }
            yield return Persist(pilot, player);
            End(pilot);
        }

        static IEnumerator Hold(PlayerAgent player, string id)
        {
            for (int slot = 0; slot <= 9; slot++)
            {
                player.inventory.ServerSelect(slot);
                yield return new WaitForSeconds(0.15f);
                ItemStack held = player.inventory.heldStack;
                if (!held.isEmpty && Game.items.Get(held.item).id == id) yield break;
            }
        }

        static IEnumerator Persist(AutoPilot pilot, PlayerAgent player)
        {
            Vehicle moved = null;
            foreach (Vehicle vehicle in Vehicle.all)
            {
                if (vehicle.kind == "carro" && vehicle.spotKey.Length > 0) moved = vehicle;
            }
            if (moved == null)
            {
                Check(pilot, "save dos veiculos", false, "nenhum carro com vaga");
                yield break;
            }
            string key = moved.spotKey;
            Vector3 place = moved.transform.position + Vector3.up * 0.3f + moved.transform.forward * 3.5f;
            moved.ServerPlace(place, moved.transform.rotation, Vector3.zero);
            yield return new WaitForSeconds(2f);
            place = moved.transform.position;
            moved.ServerSetup(222f, 11f);
            moved.trunk.ServerAdd(Game.items.Create("pedra", 33));
            int before = Vehicle.all.Count;
            bool wrote = Game.save.SaveSilently();
            string newest = null;
            foreach (string file in Directory.GetFiles(Game.save.savesFolder, "*.json"))
            {
                if (newest == null || File.GetLastWriteTimeUtc(file) > File.GetLastWriteTimeUtc(newest)) newest = file;
            }
            WorldSave save = newest != null ? JsonUtility.FromJson<WorldSave>(File.ReadAllText(newest)) : null;
            if (save == null)
            {
                Check(pilot, "save dos veiculos", false, "arquivo nao encontrado, gravou=" + wrote);
                yield break;
            }
            save.Normalize();
            VehicleSystem.instance.ServerPopulate(save);
            yield return new WaitForSeconds(1.5f);
            Vehicle back = null;
            foreach (Vehicle vehicle in Vehicle.all)
            {
                if (vehicle.spotKey == key) back = vehicle;
            }
            int stones = 0;
            if (back != null) back.trunk.ServerCapture().items.ForEach(item => stones += item.id == "pedra" ? item.amount : 0);
            bool same = back != null && Vector3.Distance(back.transform.position, place) < 0.6f && Mathf.Abs(back.health.Value - 222f) < 1f && Mathf.Abs(back.fuel.Value - 11f) < 0.5f;
            Check(pilot, "save dos veiculos", save.vehiclesKnown && same && stones == 33, save.vehicles.Count + " no arquivo, " + before + " antes, " + Vehicle.all.Count + " depois; carro movido a " + (back != null ? Vector3.Distance(back.transform.position, place).ToString("F2") : "?") + " m, lataria " + (back != null ? back.health.Value.ToString("F0") : "?") + ", tanque " + (back != null ? back.fuel.Value.ToString("F1") : "?") + ", pedras " + stones);
            save.vehiclesKnown = false;
            save.vehicles.Clear();
            VehicleSystem.instance.ServerPopulate(save);
            yield return new WaitForSeconds(1f);
            Check(pilot, "save antigo ganha veiculos", Vehicle.all.Count > 3, Vehicle.all.Count + " veiculos em mundo sem lista");
        }
    }
}
