using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7AR
    {
        static readonly Collider[] parkHits = new Collider[48];

        static IEnumerator Park(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            yield return new WaitForSeconds(2f);
            if (System.Environment.GetCommandLineArgs().Contains("-parqueFim"))
            {
                yield return OverTown(pilot, player);
                Noon();
                yield return Soldiers(pilot, player, PoiKind.Town, "apc");
                yield return Soldiers(pilot, player, PoiKind.Airfield, "apc");
                End(pilot);
                yield break;
            }
            PoiKind[] wide = { PoiKind.Airfield, PoiKind.DeadZone, PoiKind.Farm };
            foreach (PoiInfo info in Game.pois.pois.Where(one => wide.Contains(one.kind)))
            {
                player.ServerTeleport(info.position + new Vector3(0f, 14f, 0f), 0f);
                yield return new WaitForSeconds(2f);
                pilot.DroneShot("lugar_" + info.kind + info.index, info.position + new Vector3(0f, info.radius * 1.3f, -info.radius * 1.2f), info.position, 60f, 900f);
                yield return new WaitForSeconds(0.3f);
            }
            RunwayClear(pilot);
            yield return Gunship(pilot, player);
            yield return Parked(pilot, player);
            yield return RoadTrip(pilot, player);
            player.vitals.godMode = true;
            yield return Soldiers(pilot, player, PoiKind.Military, "tanque");
            yield return Soldiers(pilot, player, PoiKind.Town, "apc");
            yield return OverTown(pilot, player);
            End(pilot);
        }

        static IEnumerator Gunship(AutoPilot pilot, PlayerAgent player)
        {
            if (!Strip(out Vector3 start, out float yaw)) yield break;
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            player.ServerTeleport(start + Vector3.up * 2f, yaw);
            yield return new WaitForSeconds(2f);
            var heli = Make("heli_militar", start + Vector3.up * 0.1f, yaw) as VehicleHeli;
            yield return new WaitForSeconds(1f);
            yield return Board(pilot, player, heli);
            foreach (float height in new[] { 0f, 14f })
            {
                foreach (string kind in new[] { "caminhao", "tanque" })
                {
                    foreach (float above in new[] { 0f, 2f })
                    {
                        Vehicle mark = Make(kind, start + way * 100f + Vector3.up * 0.1f, yaw + 90f);
                        if (heli.altitude < height - 2f) yield return Climb(player, heli, height, () => mark.center);
                        yield return Watch(player, () => mark.center + Vector3.up * above, 1.5f);
                        heli.armament.ServerFill();
                        float life = mark.health.Value;
                        GameInput.simulatedFireFrame = Time.frameCount;
                        yield return Watch(player, () => mark.center + Vector3.up * above, 3.5f);
                        Check(pilot, $"missil em {kind}, altura {height:0}, mira {above:0} m acima do meio", mark.health.Value < life, $"vida {life:0} para {mark.health.Value:0}, distancia {Vector3.Distance(mark.center, heli.center):0} m, cargas {heli.armament.RoundsLeft(1)}");
                        mark.NetworkObject.Despawn(true);
                        yield return new WaitForSeconds(0.3f);
                    }
                }
            }
            player.seat.ServerLeave(heli.CurrentPose());
            yield return new WaitForSeconds(0.5f);
            heli.NetworkObject.Despawn(true);
        }

        static string PartName(Collider part)
        {
            Transform top = part.transform.parent;
            return (top != null ? top.name + "/" : string.Empty) + part.name;
        }

        static bool IsGround(Collider part) => part is TerrainCollider || part.name.StartsWith("Terra");

        static void RunwayClear(AutoPilot pilot)
        {
            if (AirStrip.all.Count == 0)
            {
                Check(pilot, "pista livre", false, "sem pista");
                return;
            }
            AirStrip.Line line = AirStrip.all[0];
            var found = new HashSet<string>();
            for (float at = 0f; at <= line.length + 60f; at += 4f)
            {
                Vector3 middle = Vector3.LerpUnclamped(line.start, line.end, at / line.length) + Vector3.up * (4f + Mathf.Max(0f, at - line.length) * 0.25f);
                int count = Physics.OverlapBoxNonAlloc(middle, new Vector3(9f, 3f, 2f), parkHits, Quaternion.Euler(0f, line.yaw, 0f), Layers.groundMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < count; i++) found.Add(PartName(parkHits[i]) + " aos " + at.ToString("0") + " m");
            }
            Check(pilot, "pista livre", found.Count == 0, line.length.ToString("0") + " m, " + string.Join("; ", found.Take(8)));
        }

        static IEnumerator Parked(AutoPilot pilot, PlayerAgent player)
        {
            var spots = Vehicle.all.Where(one => one != null && one.IsSpawned).ToList();
            pilot.Note("veiculos no mundo: " + string.Join(" ", spots.GroupBy(one => one.kind).Select(one => one.Key + "=" + one.Count())));
            int bad = 0;
            foreach (Vehicle one in spots)
            {
                if (one == null) continue;
                player.ServerTeleport(one.transform.position + Vector3.up * 9f, 0f);
                yield return new WaitForSeconds(0.7f);
                Vector3 half = one.shape.extents - Vector3.one * 0.12f;
                int count = Physics.OverlapBoxNonAlloc(one.transform.TransformPoint(one.shape.center + Vector3.up * 0.2f), half, parkHits, one.transform.rotation, Layers.groundMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore);
                var inside = new HashSet<string>();
                for (int i = 0; i < count; i++)
                {
                    if (!parkHits[i].transform.IsChildOf(one.transform) && !IsGround(parkHits[i])) inside.Add(PartName(parkHits[i]));
                }
                float tilt = Vector3.Angle(one.transform.up, Vector3.up);
                if (inside.Count == 0 && tilt < 25f) continue;
                bad++;
                pilot.Note("vaga ruim: " + one.kind + " em " + one.transform.position.ToString("0") + " inclinado " + tilt.ToString("0") + " dentro de: " + string.Join(", ", inside.Take(5)));
                Drone(pilot, "vaga_" + one.kind + "_" + bad, one, new Vector3(7f, 5f, 9f), 60f);
            }
            Check(pilot, "veiculos bem estacionados", bad == 0, bad + " ruins de " + spots.Count);
        }

        static IEnumerator RoadTrip(AutoPilot pilot, PlayerAgent player)
        {
            var trips = new List<(PoiKind place, string kind)> { (PoiKind.Airfield, "carro"), (PoiKind.DeadZone, "tanque"), (PoiKind.Farm, "trator"), (PoiKind.Military, "caminhao_misseis"), (PoiKind.Farm, "colheitadeira") };
            foreach ((PoiKind place, string kind) in trips)
            {
                RoadLine road = null;
                IReadOnlyList<RoadLine> lines = Game.pois.roadNetwork.lines;
                foreach (PoiInfo info in Game.pois.pois.Where(one => one.kind == place))
                {
                    RoadLine own = lines.FirstOrDefault(one => one.startSite == info.index || one.endSite == info.index);
                    if (own != null && (road == null || own.length > road.length)) road = own;
                }
                if (road == null)
                {
                    pilot.Note("sem estrada para " + place);
                    continue;
                }
                Vector2 begin = road.PointAt(2f, out _);
                Vector2 after = road.PointAt(8f, out _);
                float yaw = Mathf.Atan2(after.x - begin.x, after.y - begin.y) * Mathf.Rad2Deg;
                var spot = new Vector3(begin.x, Game.terrain.GetHeight(begin.x, begin.y) + 0.6f, begin.y);
                player.ServerTeleport(spot + Vector3.up * 8f, yaw);
                yield return new WaitForSeconds(1.5f);
                var car = Make(kind, spot, yaw) as VehicleCar;
                yield return new WaitForSeconds(1f);
                yield return Board(pilot, player, car);
                float along = 2f;
                float still = 0f;
                float worst = 0f;
                float started = Time.time;
                string stop = string.Empty;
                while (Time.time - started < 34f && along < road.length - 6f && car != null && car.isRunnable)
                {
                    var here = new Vector2(car.transform.position.x, car.transform.position.z);
                    while (along < road.length - 1f && Vector2.Distance(road.PointAt(along, out _), here) < 9f) along += 1f;
                    Vector2 goal = road.PointAt(along, out _);
                    Vector3 way = Quaternion.Inverse(Quaternion.Euler(0f, car.transform.eulerAngles.y, 0f)) * new Vector3(goal.x - here.x, 0f, goal.y - here.y);
                    float angle = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
                    move = new Vector2(Mathf.Clamp(angle / 24f, -1f, 1f), car.speed > 13f || Mathf.Abs(angle) > 35f && car.speed > 6f ? 0f : 1f);
                    still = car.speed < 0.7f && Time.time - started > 2f ? still + Time.deltaTime : 0f;
                    if (still > worst)
                    {
                        worst = still;
                        if (worst > 1.5f && stop.Length == 0) stop = "parou em " + car.transform.position.ToString("0") + " junto de " + Beside(car);
                    }
                    yield return null;
                }
                move = Vector2.zero;
                bool good = worst < 2.5f && car != null && car.health01 > 0.7f;
                Check(pilot, kind + " pela estrada de " + place, good, $"{along:0} de {road.length:0} m em {Time.time - started:0} s, parado {worst:0.0} s, vida {(car != null ? car.health01 : 0f):0.00} {stop}");
                if (car == null) continue;
                Drone(pilot, "estrada_" + kind + "_" + place, car, new Vector3(6f, 6f, -14f), 60f);
                player.seat.ServerLeave(car.CurrentPose());
                yield return new WaitForSeconds(0.4f);
                car.NetworkObject.Despawn(true);
            }
        }

        static string Beside(Vehicle car)
        {
            int count = Physics.OverlapBoxNonAlloc(car.center, car.shape.extents + Vector3.one * 0.5f, parkHits, car.transform.rotation, Layers.groundMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore);
            var names = new HashSet<string>();
            for (int i = 0; i < count; i++)
            {
                if (!parkHits[i].transform.IsChildOf(car.transform) && !IsGround(parkHits[i])) names.Add(PartName(parkHits[i]));
            }
            return names.Count > 0 ? string.Join(", ", names.Take(5)) : "nada";
        }

        static IEnumerator Soldiers(AutoPilot pilot, PlayerAgent player, PoiKind place, string kind)
        {
            if (!Game.pois.TryFind(place, out PoiInfo info)) yield break;
            Vector3 spot = Vector3.zero;
            for (int k = 0; k < 24 && spot == Vector3.zero; k++)
            {
                Vector3 at = info.position + Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward * (info.radius + 10f);
                at.y = Game.terrain.GetHeight(at.x, at.z);
                if (at.y > Game.terrain.seaLevel + 1f && !Physics.CheckSphere(at + Vector3.up * 4.4f, 3.6f, Layers.groundMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore)) spot = at;
            }
            if (spot == Vector3.zero)
            {
                pilot.Note("sem lugar fora de " + place);
                yield break;
            }
            Vehicle parked = Vehicle.all.FirstOrDefault(one => place == PoiKind.Town && one != null && one.isPatrol);
            if (parked != null)
            {
                spot = parked.transform.position;
                parked.NetworkObject.Despawn(true);
            }
            Vector3 toward = info.position - spot;
            player.ServerTeleport(spot + Vector3.up * 8f, 0f);
            yield return new WaitForSeconds(3f);
            Vehicle car = Make(kind, spot + Vector3.up * 0.5f, Mathf.Atan2(toward.x, toward.z) * Mathf.Rad2Deg);
            yield return new WaitForSeconds(1f);
            yield return Board(pilot, player, car);
            player.vitals.godMode = false;
            float life = car.health.Value;
            float blood = player.vitals.health.Value;
            float until = Time.time + 22f;
            float nearest = 999f;
            int most = 0;
            while (Time.time < until && car.isRunnable && player.isAlive)
            {
                move = new Vector2(0f, car.speed < 5f && Time.time < until - 14f ? 0.7f : 0f);
                int close = 0;
                for (int i = 0; i < Game.enemies.active.Count; i++)
                {
                    Enemy enemy = Game.enemies.active[i];
                    if (enemy == null || !enemy.isAlive) continue;
                    float away = Vector3.Distance(enemy.transform.position, car.center);
                    nearest = Mathf.Min(nearest, away);
                    if (away < 45f) close++;
                }
                most = Mathf.Max(most, close);
                yield return null;
            }
            move = Vector2.zero;
            string near = string.Join(", ", Game.enemies.active.Where(one => one != null && one.isAlive && Vector3.Distance(one.transform.position, car.center) < 45f).GroupBy(one => one.displayName).Select(one => one.Count() + " " + one.Key));
            Check(pilot, kind + " em " + place, player.isAlive && car.isRunnable, $"casco {life:0} para {car.health.Value:0}, motorista {blood:0} para {player.vitals.health.Value:0}, inimigos ate 45 m {most}, mais perto {nearest:0.0} m, no fim: {near}");
            yield return Snap(pilot, "reacao_" + place);
            Drone(pilot, "reacao_de_cima_" + place, car, new Vector3(16f, 12f, -16f), 60f);
            player.vitals.godMode = true;
            player.seat.ServerLeave(car.CurrentPose());
            yield return new WaitForSeconds(0.4f);
            if (car != null && car.IsSpawned) car.NetworkObject.Despawn(true);
        }

        static IEnumerator OverTown(AutoPilot pilot, PlayerAgent player)
        {
            if (!Strip(out Vector3 start, out float yaw) || !Game.pois.TryFind(PoiKind.Town, out PoiInfo town)) yield break;
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            player.ServerTeleport(start + Vector3.up * 3f, yaw);
            yield return new WaitForSeconds(2f);
            var heli = Make("heli_carga", start + way * 20f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
            Vehicle load = Make("caminhao", start + way * 62f + Vector3.up * 0.1f, yaw + 40f);
            yield return new WaitForSeconds(1f);
            yield return Board(pilot, player, heli);
            yield return Until(() => heli.spool > 0.99f, 8f);
            yield return Hover(player, heli, load, 7.5f, 26f);
            yield return Until(() => heli.target == load, 4f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Until(() => heli.cargo == load, 3f);
            rise = true;
            yield return Until(() => heli.altitude > 42f, 20f);
            rise = false;
            float began = Time.time;
            while (heli.isRunnable && Time.time - began < 60f)
            {
                Vector3 gap = town.position - heli.transform.position;
                gap.y = 0f;
                if (gap.magnitude < 26f) break;
                Face(player, town.position + Vector3.up * 60f);
                boost = gap.magnitude > 120f;
                move = new Vector2(0f, gap.magnitude > 60f ? 1f : 0.4f);
                yield return null;
            }
            Still();
            yield return new WaitForSeconds(3f);
            float left = Vector3.Distance(new Vector3(heli.transform.position.x, 0f, heli.transform.position.z), new Vector3(town.position.x, 0f, town.position.z));
            Check(pilot, "caminhao levado ate a cidade", heli.isRunnable && heli.cargo == load && left < 80f, $"a {left:0} m do centro, helicoptero {heli.health01:0.00}, carga {(load != null ? load.health01 : 0f):0.00}, altura {heli.altitude:0}");
            Drone(pilot, "carga_na_cidade", heli, new Vector3(26f, 8f, 26f), 60f);
            yield return Snap(pilot, "carga_na_cidade_tela");
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return new WaitForSeconds(5f);
            pilot.Note($"solto do alto: carga {(load != null ? load.health01 : 0f):0.00}, helicoptero {heli.health01:0.00}, piloto vivo {player.isAlive}");
        }
    }
}
