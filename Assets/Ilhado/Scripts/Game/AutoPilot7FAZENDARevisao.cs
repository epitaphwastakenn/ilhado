using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6VEIC
    {
        const BindingFlags inner = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic;

        struct FencePanel
        {
            public int id;
            public PoiPatchPart part;
        }

        static void RegisterFarmReview()
        {
            FarmMode("fazendaRevisao", FarmReview);
            FarmMode("fazendaMureta", FarmLow);
            FarmMode("fazendaTarde", FarmLate);
            AutoPilot.ShareMode("fazendaTarde");
        }

        static IEnumerator FarmReview(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            yield return new WaitForSeconds(2f);
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            yield return ReviewWall(pilot, player);
            yield return ReviewLeap(pilot, player);
            yield return ReviewBelly(pilot, player, "colheitadeira", 1.25f);
            yield return ReviewBelly(pilot, player, "trator", 0.8f);
            yield return ReviewRam(pilot, player, "trator", "carro");
            yield return ReviewRam(pilot, player, "colheitadeira", "caminhao");
            yield return ReviewFence(pilot, player, "carro", false);
            yield return ReviewFence(pilot, player, "trator", true);
            if (Game.terrain.biome == Biome.Desert) yield return ReviewCactus(pilot, player);
            yield return ReviewRegrow(pilot, player);
            yield return ReviewRaid(pilot, player);
            End(pilot);
        }

        static IEnumerator FarmLow(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            yield return new WaitForSeconds(2f);
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            yield return ReviewWall(pilot, player);
            yield return ReviewBelly(pilot, player, "colheitadeira", 1.25f);
            yield return ReviewBelly(pilot, player, "trator", 0.8f);
            yield return ReviewFence(pilot, player, "carro", false);
            End(pilot);
        }

        static IEnumerator Mount(PlayerAgent player, Vehicle vehicle)
        {
            vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
            player.motor.Teleport(vehicle.transform.TransformPoint(new Vector3(-vehicle.shape.extents.x - 0.9f, 0.4f, 0.6f)), 0f);
            yield return new WaitForSeconds(1f);
            player.seat.ServerEnter(vehicle, 0);
            yield return new WaitForSeconds(2.2f);
        }

        static IEnumerator Unmount(PlayerAgent player, Vehicle vehicle)
        {
            move = Vector2.zero;
            if (player.seat.isLinked) player.seat.ServerLeave(vehicle.CurrentPose());
            yield return new WaitForSeconds(0.4f);
            if (vehicle != null && vehicle.IsSpawned) vehicle.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator ReviewWall(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 open = Meadow();
            player.motor.Teleport(open + Vector3.up * 0.5f + Vector3.left * 6f, 0f);
            yield return new WaitForSeconds(2f);
            Quaternion turn = Quaternion.Euler(0f, ClearWay(open), 0f);
            var combine = (VehicleHarvester)VehicleSystem.instance.Spawn("colheitadeira", open + Vector3.up * 0.4f, turn, Swatch.ClothRed);
            float nose = combine.headShape.max.z;
            Vector3 ahead = turn * Vector3.forward;
            GameObject wall = Slab("Parede", open + ahead * (nose + 0.5f) + Vector3.up * 1.2f, new Vector3(9f, 5f, 0.12f), turn);
            yield return Mount(player, combine);
            move = Vector2.up;
            yield return new WaitForSeconds(1.2f);
            var hidden = new List<Enemy>();
            for (int i = -1; i <= 1; i++)
            {
                Vector3 spot = wall.transform.position + turn * new Vector3(i * 1.3f, 0f, 0.6f);
                spot.y = Game.terrain.GetHeight(spot.x, spot.z) + 0.1f;
                Enemy made = Game.enemies.ServerSpawn("gosma", spot, 1f);
                if (made != null) hidden.Add(made);
            }
            float until = Time.time + 2f;
            float close = 99f;
            while (Time.time < until)
            {
                foreach (Enemy one in hidden) if (one != null && one.isAlive) close = Mathf.Min(close, combine.head.InverseTransformPoint(one.GetComponentInChildren<Collider>().ClosestPoint(combine.bladeMiddle)).z - combine.bladeCenter.z - combine.bladeHalf.z);
                yield return null;
            }
            Check(pilot, "laminas nao matam atras da parede", hidden.Count > 0 && hidden.All(one => one != null && one.isAlive), hidden.Count(one => one != null && one.isAlive) + " de " + hidden.Count + " vivos, corpo mais perto a " + close.ToString("F2") + " m da caixa das laminas, vida da maquina " + combine.health.Value.ToString("F0"));
            yield return Photograph(pilot, player, "parede", combine.transform.TransformPoint(new Vector3(-9f, 5f, nose + 5f)), combine.transform.TransformPoint(new Vector3(0f, 1f, nose)));
            wall.SetActive(false);
            Physics.SyncTransforms();
            until = Time.time + 4f;
            while (Time.time < until && hidden.Any(one => one != null && one.isAlive)) yield return null;
            move = Vector2.zero;
            Check(pilot, "sem a parede morrem", hidden.Count > 0 && hidden.All(one => one == null || !one.isAlive), hidden.Count(one => one != null && one.isAlive) + " vivos");
            yield return Unmount(player, combine);
        }

        static IEnumerator ReviewRam(AutoPilot pilot, PlayerAgent player, string kind, string victim)
        {
            Vehicle ram = VehicleSystem.instance.Spawn(kind, new Vector3(40f, labHeight + 0.05f, -20f), Quaternion.identity, Swatch.ClothRed);
            Vehicle parked = VehicleSystem.instance.Spawn(victim, new Vector3(40f, labHeight + 0.05f, 2f), Quaternion.Euler(0f, 90f, 0f), Swatch.ClothBlue);
            if (ram == null || parked == null)
            {
                Check(pilot, kind + " contra " + victim, false, "sem prefab");
                yield break;
            }
            yield return Mount(player, ram);
            parked.ServerSetup(parked.maxHealth, parked.tankLiters);
            Vector3 from = parked.transform.position;
            float hull = ram.health.Value;
            float other = parked.health.Value;
            float top = 0f;
            move = Vector2.up;
            float until = Time.time + 9f;
            while (Time.time < until && ram.isRunnable)
            {
                if (hull - ram.health.Value > 1f || other - parked.health.Value > 1f) pilot.Note("  " + kind + " -" + (hull - ram.health.Value).ToString("F0") + ", " + victim + " -" + (other - parked.health.Value).ToString("F0") + " a " + ram.speed.ToString("F1") + " m/s");
                hull = ram.health.Value;
                other = parked.health.Value;
                top = Mathf.Max(top, parked.speed);
                yield return null;
            }
            float pushed = Vector3.Distance(from, parked.transform.position);
            yield return Photograph(pilot, player, "empurra_" + kind, ram.transform.TransformPoint(new Vector3(-8f, 4f, 9f)), ram.transform.TransformPoint(new Vector3(0f, 1f, 3f)));
            Check(pilot, kind + " empurra " + victim, pushed > 4f && hull > ram.maxHealth * 0.6f, "levou " + pushed.ToString("F0") + " m, ate " + top.ToString("F1") + " m/s, " + kind + " com " + hull.ToString("F0") + " de " + ram.maxHealth + ", " + victim + " com " + other.ToString("F0") + " de " + parked.maxHealth);
            yield return Unmount(player, ram);
            if (parked != null && parked.IsSpawned) parked.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator ReviewLeap(AutoPilot pilot, PlayerAgent player)
        {
            bool pvp = Game.world.pvp.Value;
            Game.world.pvp.Value = true;
            var combine = (VehicleHarvester)VehicleSystem.instance.Spawn("colheitadeira", new Vector3(-90f, labHeight + 0.05f, -40f), Quaternion.identity, Swatch.ClothRed);
            yield return Mount(player, combine);
            move = Vector2.up;
            yield return new WaitForSeconds(4.5f);
            float fast = combine.speed;
            player.vitals.godMode = false;
            player.vitals.ServerReviveFull();
            player.seat.ServerLeave(combine.CurrentPose());
            move = Vector2.zero;
            float closest = 99f;
            float until = Time.time + 3f;
            while (Time.time < until && player.isAlive)
            {
                Vector3 local = combine.head.InverseTransformPoint(player.transform.position + Vector3.up * 0.9f) - combine.bladeCenter;
                closest = Mathf.Min(closest, Mathf.Max(Mathf.Abs(local.x) - combine.bladeHalf.x, Mathf.Abs(local.z) - combine.bladeHalf.z));
                yield return null;
            }
            Check(pilot, "pular da colheitadeira andando nao mata", player.isAlive, "a " + fast.ToString("F1") + " m/s, vida " + player.vitals.health.Value.ToString("F0") + ", mais perto das laminas " + closest.ToString("F2") + " m, giro no fim " + combine.whirl.ToString("F2"));
            if (!player.isAlive) player.vitals.ServerReviveFull();
            player.vitals.godMode = true;
            Game.world.pvp.Value = pvp;
            yield return Unmount(player, combine);
        }

        static IEnumerator ReviewBelly(AutoPilot pilot, PlayerAgent player, string kind, float tall)
        {
            var home = new Vector3(-40f, labHeight, 0f);
            GameObject low = Slab("Mureta", home + Vector3.up * tall * 0.5f, new Vector3(1.5f, tall, 1.2f), Quaternion.identity);
            Vehicle car = VehicleSystem.instance.Spawn(kind, home + Vector3.up * (tall + 0.1f), Quaternion.identity, Swatch.ClothRed);
            yield return Mount(player, car);
            var wheeled = (VehicleCar)car;
            int down = wheeled.groundedWheels;
            Vector3 from = car.transform.position;
            yield return Photograph(pilot, player, "encalhada_" + kind, from + new Vector3(-9f, 2.6f, 5f), from + Vector3.up * 0.8f);
            move = Vector2.up;
            float start = Time.time;
            while (Time.time - start < 14f && Vector3.Distance(from, car.transform.position) < 8f) yield return null;
            move = Vector2.zero;
            Check(pilot, kind + " encalhada numa mureta se solta", Vector3.Distance(from, car.transform.position) >= 8f, "rodas no chao no comeco " + down + ", andou " + Vector3.Distance(from, car.transform.position).ToString("F1") + " m em " + (Time.time - start).ToString("F1") + " s, vida " + car.health.Value.ToString("F0") + " de " + car.maxHealth);
            low.SetActive(false);
            yield return Unmount(player, car);
        }

        static IEnumerator ReviewRaid(AutoPilot pilot, PlayerAgent player)
        {
            PoiInfo post = Game.pois.pois.Where(one => one.kind == PoiKind.Military).OrderBy(one => one.position.sqrMagnitude).FirstOrDefault();
            if (post.radius <= 0f)
            {
                pilot.Note("sem base militar");
                yield break;
            }
            Vector3 from = Vector3.zero;
            for (int i = 0; i < 24 && from == Vector3.zero; i++)
            {
                Vector3 spot = post.position + Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward * (post.radius + 6f);
                spot.y = Game.terrain.GetHeight(spot.x, spot.z);
                if (Game.terrain.IsLand(spot.x, spot.z) && !Physics.CheckBox(spot + Vector3.up * 2.6f, new Vector3(3f, 1.8f, 5f), Quaternion.identity, Layers.worldMask | Layers.structureMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore)) from = spot;
            }
            player.motor.Teleport(from + Vector3.up * 0.5f, 0f);
            yield return new WaitForSeconds(3f);
            Vector3 inward = Vector3.ProjectOnPlane(post.position - from, Vector3.up).normalized;
            Vehicle combine = VehicleSystem.instance.Spawn("colheitadeira", from + Vector3.up * 0.5f, Quaternion.LookRotation(inward), Swatch.ClothRed);
            yield return Mount(player, combine);
            FieldInfo blow = typeof(Vehicle).GetField("lastBlow", inner);
            var losses = new Dictionary<string, float>();
            float hull = combine.health.Value;
            float start = Time.time;
            float back = 0f;
            float still = 0f;
            while (Time.time - start < 45f && combine.isRunnable)
            {
                float lost = hull - combine.health.Value;
                hull = combine.health.Value;
                if (lost > 0.01f)
                {
                    string cause = lost > 40f ? "mais de 40 de uma vez" : combine.isBurning ? "fogo" : lost > 12f ? "12 a 40" : "ate 12";
                    losses[cause] = losses.TryGetValue(cause, out float sum) ? sum + lost : lost;
                }
                still = combine.speed < 0.5f ? still + Time.deltaTime : 0f;
                if (still > 1.8f) back = 2f;
                back -= Time.deltaTime;
                Vector3 local = combine.transform.InverseTransformPoint(post.position);
                move = back > 0f ? new Vector2(0.8f, -1f) : new Vector2(Mathf.Clamp(local.x * 0.2f, -1f, 1f), 1f);
                yield return null;
            }
            move = Vector2.zero;
            var last = (DamageInfo)blow.GetValue(combine);
            pilot.Note("base militar: vida " + combine.health.Value.ToString("F0") + " de " + combine.maxHealth + " em " + (Time.time - start).ToString("F0") + " s; perdas: " + string.Join(", ", losses.Select(pair => pair.Key + " = " + pair.Value.ToString("F0"))) + "; ultimo golpe de jogador " + last.source + "; perto: " + string.Join(", ", Game.enemies.active.Where(one => one != null && one.isAlive && (one.transform.position - combine.transform.position).sqrMagnitude < 60f * 60f).GroupBy(one => one.displayName).Select(group => group.Count() + " " + group.Key)));
            yield return Unmount(player, combine);
        }

        static List<FencePanel> Panels()
        {
            var known = (Dictionary<int, FarmFence>)typeof(FarmFence).GetField("fences", inner).GetValue(null);
            var list = new List<FencePanel>();
            foreach (KeyValuePair<int, FarmFence> pair in known)
            {
                if (pair.Value.heavy) continue;
                var parts = (PoiPatchPart[])typeof(FarmFence).GetField("parts", inner).GetValue(pair.Value);
                for (int i = 0; i < parts.Length; i++) if (parts[i].solid != null) list.Add(new FencePanel { id = pair.Key << 7 | i, part = parts[i] });
            }
            return list.OrderBy(one => one.id).ToList();
        }

        static bool Runway(FencePanel panel, out Vector3 from, out Vector3 way)
        {
            from = way = Vector3.zero;
            for (int side = -1; side <= 1; side += 2)
            {
                way = panel.part.facing * Vector3.right * side;
                way.y = 0f;
                way.Normalize();
                from = panel.part.foot - way * 17f;
                from.y = Game.terrain.GetHeight(from.x, from.z);
                if (Mathf.Abs(from.y - panel.part.foot.y) > 1.6f || !Game.terrain.IsLand(from.x, from.z)) continue;
                Vector3 beyond = panel.part.foot + way * 8f;
                if (Mathf.Abs(Game.terrain.GetHeight(beyond.x, beyond.z) - panel.part.foot.y) > 1.5f) continue;
                Vector3 heart = (from + panel.part.foot) * 0.5f + Vector3.up * 1.9f;
                if (!Physics.CheckBox(heart, new Vector3(1.6f, 1.1f, 10f), Quaternion.LookRotation(way), Layers.worldMask | Layers.structureMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore)) return true;
            }
            return false;
        }

        static IEnumerator ReviewFence(AutoPilot pilot, PlayerAgent player, string kind, bool falls)
        {
            FencePanel target = default;
            Vector3 from = default;
            Vector3 way = default;
            bool found = false;
            foreach (FencePanel panel in Panels())
            {
                if (!panel.part.solid.enabled || !Runway(panel, out from, out way)) continue;
                target = panel;
                found = true;
                break;
            }
            if (!found)
            {
                pilot.Note("sem cerca com pista livre para " + kind);
                yield break;
            }
            player.motor.Teleport(from + Vector3.up + Vector3.Cross(way, Vector3.up) * 4f, 0f);
            yield return new WaitForSeconds(2f);
            Vehicle car = VehicleSystem.instance.Spawn(kind, from + Vector3.up * 0.4f, Quaternion.LookRotation(way), Swatch.ClothBlue);
            yield return Mount(player, car);
            int before = VehicleSystem.instance.smashed.Count;
            float fast = 0f;
            move = Vector2.up;
            float until = Time.time + 5f;
            while (Time.time < until && Vector3.Dot(car.transform.position - target.part.foot, way) < 5f)
            {
                fast = Mathf.Max(fast, car.speed);
                yield return null;
            }
            move = Vector2.zero;
            bool passed = Vector3.Dot(car.transform.position - target.part.foot, way) > 1f;
            Check(pilot, kind + (falls ? " derruba a cerca" : " para na cerca"), passed == falls && VehicleSystem.instance.smashed.Count > before == falls, "a " + fast.ToString("F1") + " m/s, passou " + passed + ", cercas " + (VehicleSystem.instance.smashed.Count - before) + ", vida " + car.health.Value.ToString("F0") + " de " + car.maxHealth);
            Vector3 side = Vector3.Cross(way, Vector3.up);
            yield return Photograph(pilot, player, "cerca_" + kind, target.part.foot + side * 7f - way * 3f + Vector3.up * 3f, target.part.foot + Vector3.up * 0.5f);
            yield return Unmount(player, car);
            yield return Photograph(pilot, player, "cerca_" + kind + "_depois", target.part.foot + side * 4f - way * 4f + Vector3.up * 2.4f, target.part.foot + Vector3.up * 0.3f);
        }

        static IEnumerator ReviewCactus(AutoPilot pilot, PlayerAgent player)
        {
            string[] names = { "Palma", "Cacto Barril", "Cacto Jovem" };
            foreach (string name in names)
            {
                Collider plant = null;
                Vector3 from = Vector3.zero;
                Vector3 way = Vector3.zero;
                foreach (CapsuleCollider one in Object.FindObjectsByType<CapsuleCollider>(FindObjectsInactive.Exclude))
                {
                    if (one.name != name) continue;
                    Vector3 foot = one.transform.position;
                    if (Game.terrain.GetNormal(foot.x, foot.z).y < 0.985f) continue;
                    for (int i = 0; i < 8 && plant == null; i++)
                    {
                        way = Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward;
                        from = foot - way * 14f;
                        from.y = Game.terrain.GetHeight(from.x, from.z);
                        if (Mathf.Abs(from.y - foot.y) > 1f || Physics.CheckBox((foot + from) * 0.5f + Vector3.up * 2.2f - way * 3f, new Vector3(2.6f, 1.7f, 9f), Quaternion.LookRotation(way), Layers.worldMask | Layers.structureMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore)) continue;
                        plant = one;
                    }
                    if (plant != null) break;
                }
                if (plant == null)
                {
                    pilot.Note("sem " + name + " em lugar aberto");
                    continue;
                }
                Vector3 spot = plant.transform.position;
                player.motor.Teleport(from + Vector3.up + Vector3.Cross(way, Vector3.up) * 4f, 0f);
                yield return new WaitForSeconds(1.5f);
                Vehicle combine = VehicleSystem.instance.Spawn("colheitadeira", from + Vector3.up * 0.4f, Quaternion.LookRotation(way), Swatch.ClothYellow);
                yield return Mount(player, combine);
                Vector3 view = spot + Vector3.Cross(way, Vector3.up) * 5f + way * 5f + Vector3.up * 2.4f;
                yield return Photograph(pilot, player, "cacto_" + name.Replace(' ', '_') + "_antes", view, spot + Vector3.up * 0.6f);
                move = Vector2.up;
                float until = Time.time + 6f;
                bool shot = false;
                while (Time.time < until && Vector3.Dot(combine.transform.position - spot, way) < 6f)
                {
                    if (!shot && !plant.gameObject.activeInHierarchy)
                    {
                        shot = true;
                        yield return Photograph(pilot, player, "cacto_" + name.Replace(' ', '_') + "_corta", view, spot + Vector3.up * 0.6f);
                    }
                    yield return null;
                }
                move = Vector2.zero;
                float past = Vector3.Dot(combine.transform.position - spot, way);
                Check(pilot, name + " triturado", !plant.gameObject.activeInHierarchy, "passou " + past.ToString("F1") + " m, vida " + combine.health.Value.ToString("F0") + ", encosta em: " + Touching(combine));
                yield return Unmount(player, combine);
                yield return Photograph(pilot, player, "cacto_" + name.Replace(' ', '_') + "_depois", view, spot + Vector3.up * 0.6f);
            }
        }

        static IEnumerator ReviewRegrow(AutoPilot pilot, PlayerAgent player)
        {
            CropField field = CropField.all.OrderByDescending(one => one.plantCount).First();
            Bounds area = field.GetComponent<MeshRenderer>().bounds;
            var heart = new Vector3(area.center.x, Game.terrain.GetHeight(area.center.x, area.center.z), area.center.z);
            player.motor.Teleport(heart + Vector3.up * 2f, 0f);
            yield return new WaitForSeconds(2f);
            Vector3 view = heart + new Vector3(7f, 5f, -7f);
            yield return Photograph(pilot, player, "cresce_antes", view, heart);
            CropField.Reap(heart, Quaternion.identity, new Vector3(3f, 2f, 3f));
            int cut = field.cutPlants;
            yield return Photograph(pilot, player, "cresce_cortado", view, heart);
            typeof(CropField).GetField("regrowAt", inner).SetValue(field, 0f);
            yield return new WaitForSeconds(6f);
            int near = field.cutPlants;
            Vector3 away = Meadow();
            if ((away - heart).sqrMagnitude < 60f * 60f) away = heart + new Vector3(70f, 60f, 0f);
            player.motor.Teleport(away + Vector3.up, 0f);
            yield return new WaitForSeconds(6f);
            Check(pilot, "lavoura cresce longe do jogador", cut > 0 && near == cut && field.cutPlants == 0, "cortados " + cut + ", com o jogador perto " + near + ", longe " + field.cutPlants);
            player.motor.Teleport(heart + Vector3.up * 2f, 0f);
            yield return new WaitForSeconds(1.5f);
            yield return Photograph(pilot, player, "cresce_depois", view, heart);
        }

        static IEnumerator FarmLate(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f), Quaternion.identity);
            if (!Game.isHost)
            {
                yield return FarmLateGuest(pilot, player);
                yield break;
            }
            Noon();
            List<FencePanel> panels = Panels();
            foreach (FencePanel panel in panels.Take(4)) VehicleSystem.instance.ServerSmash(FarmFence.Pack(panel.id, panel.part.facing * Vector3.right));
            Vector3 foot = panels[1].part.foot;
            pilot.Note("cercas no chao antes do convidado: " + VehicleSystem.instance.smashed.Count);
            PlayerAgent guest = null;
            float limit = Time.time + 100f;
            float steady = 0f;
            while (steady < 6f && Time.time < limit)
            {
                PlayerAgent newest = Newest(player);
                steady = newest != null && newest == guest && newest.isIdentified ? steady + Time.deltaTime : 0f;
                guest = newest;
                yield return null;
            }
            if (guest == null)
            {
                Check(pilot, "convidado entrou", false, "ninguem chegou");
                End(pilot);
                yield break;
            }
            guest.vitals.godMode = true;
            guest.ServerTeleport(foot + panels[1].part.facing * Vector3.right * 5f + Vector3.up * 0.6f, 0f);
            yield return new WaitForSeconds(9f);
            guest.vitals.godMode = false;
            guest.vitals.ServerReviveFull();
            bool pvp = Game.world.pvp.Value;
            Game.world.pvp.Value = false;
            var combine = (VehicleHarvester)VehicleSystem.instance.Spawn("colheitadeira", new Vector3(0f, labHeight + 0.05f, -60f), Quaternion.identity, Swatch.ClothRed);
            yield return Mount(player, combine);
            var stand = new Vector3(0.6f, labHeight + 0.2f, -40f);
            guest.ServerTeleport(stand, 180f);
            yield return new WaitForSeconds(4f);
            float health = guest.vitals.health.Value;
            move = Vector2.up;
            limit = Time.time + 4.5f;
            float most = 0f;
            while (Time.time < limit)
            {
                most = Mathf.Max(most, Vector3.Distance(guest.transform.position, stand));
                yield return null;
            }
            move = Vector2.zero;
            Check(pilot, "sem PvP o convidado so e empurrado", guest.isAlive && most > 2f, "vida " + health.ToString("F0") + " para " + guest.vitals.health.Value.ToString("F0") + ", levado " + most.ToString("F1") + " m");
            Game.world.pvp.Value = pvp;
            yield return new WaitForSeconds(2f);
            yield return Unmount(player, combine);
            limit = Time.time + 6f;
            yield return new WaitForSeconds(4f);
            End(pilot);
        }

        static IEnumerator FarmLateGuest(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 60f;
            List<FencePanel> panels = Panels();
            while (Time.time < limit && (panels.Count == 0 || (player.transform.position - panels[1].part.foot).sqrMagnitude > 14f * 14f))
            {
                yield return new WaitForSeconds(0.5f);
                panels = Panels();
            }
            yield return new WaitForSeconds(2f);
            int down = panels.Take(4).Count(one => !one.part.solid.enabled);
            Check(pilot, "quem entra depois ve a cerca caida", VehicleSystem.instance.smashed.Count == 4 && down == 4, "na lista " + VehicleSystem.instance.smashed.Count + ", no chao " + down + " de " + panels.Count);
            Vector3 foot = panels[1].part.foot;
            yield return Photograph(pilot, player, "tarde_cerca", foot + panels[1].part.facing * new Vector3(5f, 0f, -4f) + Vector3.up * 2.6f, foot);
        }
    }
}
