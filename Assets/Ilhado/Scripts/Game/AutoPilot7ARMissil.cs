using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7AR
    {
        static void Sight(PlayerAgent player, Vector3 target)
        {
            Vector3 way = (target - player.cameraRig.transform.position).normalized;
            player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Asin(Mathf.Clamp(way.y, -1f, 1f)) * Mathf.Rad2Deg);
        }

        static IEnumerator Watch(PlayerAgent player, System.Func<Vector3> target, float seconds)
        {
            float until = Time.time + seconds;
            while (Time.time < until)
            {
                Sight(player, target());
                yield return null;
            }
        }

        static IEnumerator Climb(PlayerAgent player, VehicleHeli heli, float height, System.Func<Vector3> target)
        {
            yield return Until(() => heli.spool > 0.99f, 9f);
            rise = true;
            float until = Time.time + 12f;
            while (heli.altitude < height && Time.time < until)
            {
                Sight(player, target());
                yield return null;
            }
            rise = false;
            yield return Watch(player, target, 2f);
        }

        static IEnumerator Missiles(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            player.vitals.godMode = true;
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

            Vehicle jet = Make("f16", start + Vector3.up * 0.1f, yaw);
            Vehicle mark = Make("caminhao", start + way * 90f + Vector3.up * 0.1f, yaw + 90f);
            yield return new WaitForSeconds(1f);
            yield return Board(pilot, player, jet);
            Vector3 plate = mark.transform.TransformPoint(new Vector3(0f, 1.24f, -1.1f));
            yield return Watch(player, () => plate, 2f);
            float life = mark.health.Value;
            firing = true;
            yield return Watch(player, () => plate, 1.5f);
            yield return Snap(pilot, "canhao_f16");
            firing = false;
            yield return new WaitForSeconds(1f);
            Check(pilot, "canhao do F-16", mark.health.Value < life, $"alvo a {Vector3.Distance(jet.center, mark.center):0} m, vida {life:0} para {mark.health.Value:0}");
            mark.NetworkObject.Despawn(true);
            for (int k = 0; k < 6 && jet.armament.current.kind != VehicleWeaponKind.GuidedMissile; k++)
            {
                jet.armament.Cycle();
                yield return null;
            }
            yield return Watch(player, () => jet.center + way * 200f + Vector3.up * 90f, 1f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return new WaitForSeconds(0.5f);
            VehicleMissile shot = Object.FindAnyObjectByType<VehicleMissile>();
            float far = 0f;
            float back = 0f;
            while (shot != null)
            {
                float away = Vector3.Distance(shot.transform.position, jet.center);
                far = Mathf.Max(far, away);
                back = Mathf.Max(back, far - away);
                yield return null;
            }
            Check(pilot, "missil sem alvo segue reto", far > 100f && back < 5f, $"foi a {far:0} m, voltou {back:0} m");
            player.seat.ServerLeave(jet.CurrentPose());
            yield return new WaitForSeconds(0.5f);
            jet.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.5f);

            var heli = Make("heli_militar", start + Vector3.up * 0.1f, yaw) as VehicleHeli;
            mark = Make("caminhao", start + way * 100f + Vector3.up * 0.1f, yaw + 90f);
            yield return new WaitForSeconds(1f);
            yield return Board(pilot, player, heli);
            foreach (float height in new[] { 12f, 34f })
            {
                yield return Climb(player, heli, height, () => mark.center);
                life = mark.health.Value;
                yield return Snap(pilot, "mira_missil_" + height);
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return Watch(player, () => mark.center, 1f);
                Drone(pilot, "missil_voo_" + height, heli, new Vector3(-14f, 6f, -16f), 65f);
                yield return Watch(player, () => mark.center, 3.5f);
                Check(pilot, "missil do helicoptero a " + height + " m", mark.health.Value < life, $"altura {heli.altitude:0}, distancia {Vector3.Distance(heli.center, mark.center):0}, vida {life:0} para {mark.health.Value:0}, travado {heli.armament.lockedTarget != 0}");
            }
            yield return Watch(player, () => heli.center + way * 300f + Vector3.up * 90f, 1.5f);
            Vector3 left = heli.center;
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return new WaitForSeconds(0.5f);
            shot = Object.FindAnyObjectByType<VehicleMissile>();
            far = 0f;
            back = 0f;
            while (shot != null)
            {
                Sight(player, heli.center + way * 300f + Vector3.up * 90f);
                float away = Vector3.Distance(shot.transform.position, left);
                far = Mathf.Max(far, away);
                back = Mathf.Max(back, far - away);
                yield return null;
            }
            Check(pilot, "missil para o ceu nao volta", far > 600f && back < 5f, $"foi a {far:0} m, voltou {back:0} m");
            mark.NetworkObject.Despawn(true);
            BossBase boss = Game.bosses != null ? Game.bosses.ServerSpawnAdmin(BossName(), start + way * 95f, player) : null;
            if (boss != null)
            {
                yield return Watch(player, () => boss.center, 3f);
                yield return Snap(pilot, "trava_chefe");
                float blood = boss.health.Value;
                bool locked = heli.armament.lockedTarget == boss.NetworkObjectId;
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return Watch(player, () => boss.center + Vector3.up * 8f, 4.5f);
                Check(pilot, "missil travado no chefe", locked && boss.health.Value < blood, $"travou {locked}, vida {blood:0} para {boss.health.Value:0}");
            }
            else pilot.Note("chefe nao nasceu");
            End(pilot);
        }

        static IEnumerator Stored(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            player.vitals.godMode = true;
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            var heli = Make("heli_carga", start + way * 20f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
            Vehicle car = Make("caminhao", start + way * 62f + Vector3.up * 0.1f, yaw + 40f);
            car.locked.Value = true;
            yield return new WaitForSeconds(1f);
            yield return Board(pilot, player, heli);
            yield return Until(() => heli.spool > 0.99f, 8f);
            yield return Hover(player, heli, car, 7.5f, 26f);
            yield return Until(() => heli.target == car, 4f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Until(() => heli.cargo == car, 3f);
            Check(pilot, "fisga veiculo trancado", heli.cargo == car && car.isLocked, $"carga {heli.cargo == car}, trancado {car.isLocked}");
            rise = true;
            yield return Until(() => heli.altitude > 34f, 16f);
            rise = false;
            yield return new WaitForSeconds(2f);
            Vector3 craneAt = heli.SavePosition();
            Vector3 carAt = car.SavePosition();
            float apart = Vector2.Distance(new Vector2(craneAt.x, craneAt.z), new Vector2(carAt.x, carAt.z));
            Check(pilot, "guardados separados", heli.cargo == car && apart > heli.roomNeeded + car.roomNeeded, $"altura {heli.altitude:0}, helicoptero {craneAt:0.0}, carga {carAt:0.0}, distancia {apart:0.0}");
            float shore = 0f;
            for (float d = 100f; d < 900f && shore == 0f; d += 10f) shore = Game.terrain.GetHeight(way.x * d, way.z * d) < Game.terrain.seaLevel - 1f ? d + 12f : 0f;
            Vector3 sea = new Vector3(way.x * shore, heli.transform.position.y, way.z * shore);
            Vector3 shift = sea - heli.transform.position;
            heli.body.position += shift;
            car.body.position += shift;
            yield return new WaitForSeconds(1.5f);
            carAt = car.SavePosition();
            Check(pilot, "carga sobre o mar guardada em terra", Game.terrain.GetHeight(car.transform.position.x, car.transform.position.z) < Game.terrain.seaLevel && carAt.y > Game.terrain.seaLevel, $"carga em {car.transform.position:0}, guardada {carAt:0.0}, mar {Game.terrain.seaLevel:0.0}");
            End(pilot);
        }

        static IEnumerator Roads(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            MapDefinition map = Game.world.map;
            string[] line = System.Environment.GetCommandLineArgs();
            int asked = System.Array.IndexOf(line, "-sementes");
            if (map.biome == Biome.Island && asked < 0) yield return Gunship(pilot, player);
            int[] seeds = asked >= 0 ? line[asked + 1].Split(',').Select(int.Parse).ToArray() : new[] { 7, 42, 1337, 74, 111, 148 };
            int cut = 0;
            for (int n = 0; n < seeds.Length; n++)
            {
                Game.terrain.GenerateWorld(map, seeds[n], 3);
                yield return null;
                var missing = new List<string>();
                for (int i = 0; i < Game.pois.pois.Count; i++)
                {
                    PoiInfo info = Game.pois.pois[i];
                    if (PoiPlanner.Spec(info.kind, map.biome).road > 0 && !Joined(info.index)) missing.Add(info.kind + " " + info.position.ToString("0"));
                }
                bool field = Game.pois.TryFind(PoiKind.Airfield, out PoiInfo strip) && Joined(strip.index);
                bool zone = Game.pois.TryFind(PoiKind.DeadZone, out PoiInfo dead) && Joined(dead.index);
                if (!field || !zone) cut++;
                Check(pilot, "estradas do mapa " + map.id + " semente " + seeds[n], field && zone, $"pista {field}, zona morta {zone}, sem estrada: {string.Join("; ", missing)}");
                Vector3 facing = Quaternion.Euler(0f, Deadzone.yaw, 0f) * Vector3.forward;
                Vector3 mouth = dead.position + facing * (dead.radius + 4f);
                Vector3 away = dead.position + facing * (dead.radius + 49f);
                mouth.y = Game.terrain.GetHeight(mouth.x, mouth.z);
                away.y = Game.terrain.GetHeight(away.x, away.z) + 20f;
                Debug.Log($"[AR] entrada da zona {seeds[n]}: desnivel {mouth.y - dead.position.y:0.0} m");
                pilot.DroneShot("entrada_" + map.id + "_" + seeds[n], away, mouth, 65f, 900f);
                yield return new WaitForSeconds(0.3f);
            }
            pilot.Note("mundos com pista ou zona sem estrada: " + cut + " de " + seeds.Length);
            End(pilot);
        }

        static bool Joined(int site)
        {
            IReadOnlyList<RoadLine> lines = Game.pois.roadNetwork.lines;
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].startSite == site || lines[i].endSite == site) return true;
            }
            return false;
        }

        static string BossName() => Game.world.map != null && Game.world.map.bosses.Length > 0 ? Game.world.map.bosses[0] : string.Empty;

        static IEnumerator MissileHost(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            Game.world.pvp.Value = true;
            PlayerAgent guest = null;
            yield return Until(() => (guest = Other(player)) != null && guest.isIdentified, 100f);
            yield return new WaitForSeconds(25f);
            if (guest == null)
            {
                Check(pilot, "convidado", false, "nao entrou");
                End(pilot);
                yield break;
            }
            guest.vitals.godMode = true;
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            var heli = Make("heli_militar", start + Vector3.up * 0.1f, yaw) as VehicleHeli;
            Vehicle mark = Make("tanque", start + way * 100f + Vector3.up * 0.1f, yaw + 90f);
            player.ServerTeleport(start + way * 60f + Quaternion.Euler(0f, yaw, 0f) * Vector3.right * -30f, yaw);
            guest.ServerTeleport(heli.transform.position + heli.transform.right * -4f, yaw);
            yield return new WaitForSeconds(2f);
            guest.seat.ServerEnter(heli, 0);
            float life = mark.health.Value;
            yield return Until(() => mark.health.Value < life, 45f);
            Check(pilot, "missil do convidado pelo olhar", mark.health.Value < life, $"vida {life:0} para {mark.health.Value:0}, altura {heli.altitude:0}");
            yield return new WaitForSeconds(2f);
            life = mark.health.Value;
            yield return Board(pilot, player, mark);
            yield return Until(() => mark.health.Value < life || !player.isAlive, 30f);
            Check(pilot, "missil travado em veiculo com gente", mark.health.Value < life, $"vida {life:0} para {mark.health.Value:0}, aliados {!DamageSystem.PlayersHostile(guest, player)}");
            yield return Snap(pilot, "aviso_missil");
            yield return new WaitForSeconds(3f);
            End(pilot);
        }

        static IEnumerator MissileGuest(AutoPilot pilot, PlayerAgent player)
        {
            yield return Until(() => player.seat.isSeated && player.seat.vehicle is VehicleHeli, 140f);
            var heli = player.seat.vehicle as VehicleHeli;
            Vehicle mark = Known("tanque");
            Check(pilot, "convidado no helicoptero militar", heli != null && mark != null, "piloto");
            if (heli == null || mark == null) yield break;
            yield return Climb(player, heli, 25f, () => mark.center);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Watch(player, () => mark.center, 5f);
            yield return Until(() => heli.armament.lockedTarget != 0 || !mark.isRunnable, 1f);
            float until = Time.time + 25f;
            while (heli.armament.lockedTarget != mark.NetworkObjectId && Time.time < until)
            {
                Sight(player, mark.center);
                yield return null;
            }
            Check(pilot, "convidado trava no tanque ocupado", heli.armament.lockedTarget == mark.NetworkObjectId, $"travado em {heli.armament.lockedTarget}");
            yield return new WaitForSeconds(0.5f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Watch(player, () => mark.center + Vector3.up * 7f, 6f);
        }
    }
}
