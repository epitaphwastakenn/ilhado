using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7AR
    {
        static readonly List<Obstacle> slopeObstacles = new List<Obstacle>();

        static bool Slope71(Vector3 around, float least, float most, int skip, out Vector3 spot)
        {
            spot = around;
            TerrainGenerator terrain = Game.terrain;
            for (int i = 0; i < 6000; i++)
            {
                float angle = i * 2.39996f;
                float distance = 30f + 8f * Mathf.Sqrt(i);
                float x = around.x + Mathf.Cos(angle) * distance;
                float z = around.z + Mathf.Sin(angle) * distance;
                if (!terrain.IsLand(x, z) || terrain.IsCaveFootprint(x, z) || Game.pois.IsInsidePoi(new Vector3(x, 0f, z), 10f)) continue;
                bool even = true;
                for (int k = 0; k < 9 && even; k++)
                {
                    float tilt = Vector3.Angle(Vector3.up, terrain.GetNormal(x + (k % 3 - 1) * 4f, z + (k / 3 - 1) * 4f));
                    even = tilt >= least && tilt <= most;
                }
                if (!even) continue;
                terrain.QueryObstacles(new Vector3(x, 0f, z), 7f, slopeObstacles);
                bool blocked = slopeObstacles.Count > 0;
                slopeObstacles.Clear();
                if (blocked || skip-- > 0) continue;
                spot = new Vector3(x, terrain.GetHeight(x, z), z);
                return true;
            }
            return false;
        }

        static IEnumerator Leave71(PlayerAgent player)
        {
            Still();
            if (player.seat.isSeated) player.seat.ServerLeave(player.seat.vehicle.CurrentPose());
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator Lift71(AutoPilot pilot, PlayerAgent player, VehicleHeli heli, float height)
        {
            yield return Board(pilot, player, heli);
            yield return Until(() => heli.spool > 0.99f, 8f);
            rise = true;
            yield return Until(() => heli.altitude > height, 14f);
            rise = false;
        }

        static IEnumerator Review71(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            player.vitals.godMode = true;
            GameSettings.sessionSafeFlight = true;
            Strip(out Vector3 start, out float yaw);
            Quaternion along = Quaternion.Euler(0f, yaw, 0f);
            Vector3 way = along * Vector3.forward;
            yield return Gentle71(pilot, player, start, yaw);
            yield return Seats71(pilot, player, start, yaw);
            yield return Hooks71(pilot, player, start, yaw);
            yield return Eject71(pilot, player, start, yaw);
            yield return Rough71(pilot, player, false);
            End(pilot);
        }

        static IEnumerator Gentle71(AutoPilot pilot, PlayerAgent player, Vector3 start, float yaw)
        {
            string[] kinds = { "helicoptero", "heli_militar", "heli_carga" };
            var falling = new List<(Vehicle heli, string name)>();
            for (int i = 0; i < kinds.Length; i++)
            {
                if (!Slope71(start, 11f, 29f, i, out Vector3 spot)) continue;
                var heli = Make(kinds[i], spot + Vector3.up * 1.2f, yaw + i * 90f);
                heli.Wake();
                falling.Add((heli, kinds[i] + $" solto a 1,2 m em ladeira de {Vector3.Angle(Vector3.up, Game.terrain.GetNormal(spot.x, spot.z)):0} graus"));
            }
            Check(pilot, "ladeiras achadas", falling.Count == kinds.Length, falling.Count.ToString());
            yield return new WaitForSeconds(9f);
            foreach ((Vehicle heli, string name) in falling)
            {
                Check(pilot, name, heli.isRunnable && heli.health01 > 0.75f && !heli.engineOn && heli.speed < 0.6f && heli.transform.up.y > 0.7f, $"vida {heli.health01:0.00}, {heli.speed:0.0} m/s, tombo {Vector3.Angle(Vector3.up, heli.transform.up):0}, rotor inteiro {!((VehicleHeli)heli).isRotorGone}, no chão {((VehicleHeli)heli).isLanded}");
                Remove71(heli);
            }
            for (int i = 0; i < 2; i++)
            {
                Vector3 spot = start + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 40f;
                if (i == 1 && !Slope71(start, 11f, 29f, 3, out spot)) continue;
                string kind = i == 0 ? "heli_carga" : "helicoptero";
                var heli = Make(kind, spot + Vector3.up * 0.2f, yaw) as VehicleHeli;
                yield return new WaitForSeconds(1.5f);
                yield return Lift71(pilot, player, heli, 1f);
                float height = heli.altitude;
                yield return Leave71(player);
                yield return new WaitForSeconds(7f);
                Check(pilot, kind + (i == 0 ? " deixado pairando baixo no plano" : " deixado pairando baixo na ladeira"), heli.isRunnable && heli.health01 > 0.75f && !heli.engineOn && heli.speed < 0.6f, $"saiu a {height:0.0} m, vida {heli.health01:0.00}, {heli.speed:0.0} m/s, tombo {Vector3.Angle(Vector3.up, heli.transform.up):0}, rotor inteiro {!heli.isRotorGone}");
                Remove71(heli);
            }
        }

        static IEnumerator Press71(GameButton button, float wait)
        {
            GameInput.SimulatePress(button);
            yield return new WaitForSeconds(wait);
        }

        static IEnumerator Seats71(AutoPilot pilot, PlayerAgent player, Vector3 start, float yaw)
        {
            Vector3 spot = start + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 40f + Vector3.up * 0.1f;
            var heli = Make("heli_militar", spot, yaw) as VehicleHeli;
            yield return new WaitForSeconds(1f);
            yield return Lift71(pilot, player, heli, 45f);
            yield return new WaitForSeconds(1f);
            yield return Press71(GameButton.Rotate, 0.5f);
            bool kept = player.seat.isDriver;
            yield return Press71(GameButton.Rotate, 0.6f);
            bool moved = player.seat.isSeated && !player.seat.isDriver;
            float from = heli.altitude;
            yield return Press71(GameButton.Rotate, 0.6f);
            bool back = player.seat.isDriver;
            yield return new WaitForSeconds(5f);
            Check(pilot, "trocar de lugar no ar pede confirmação e dá para voltar", kept && moved && back && heli.isRunnable && heli.altitude > 8f && heli.engineOn, $"segurou {kept}, trocou {moved}, voltou {back}, de {from:0} para {heli.altitude:0} m, vida {heli.health01:0.00}");
            yield return Leave71(player);
            Remove71(heli);
            heli = Make("helicoptero", spot, yaw) as VehicleHeli;
            yield return new WaitForSeconds(1f);
            yield return Lift71(pilot, player, heli, 45f);
            yield return Leave71(player);
            player.seat.ServerEnter(heli, 1);
            yield return new WaitForSeconds(0.9f);
            yield return Press71(GameButton.Rotate, 0.5f);
            bool took = player.seat.isDriver;
            yield return new WaitForSeconds(6f);
            Check(pilot, "passageiro assume o helicóptero civil sem piloto", took && heli.isRunnable && heli.engineOn && heli.altitude > 5f, $"assumiu {took}, altura {heli.altitude:0}, vida {heli.health01:0.00}");
            yield return Leave71(player);
            Remove71(heli);
        }

        static IEnumerator Hooks71(AutoPilot pilot, PlayerAgent player, Vector3 start, float yaw)
        {
            Quaternion along = Quaternion.Euler(0f, yaw, 0f);
            Vector3 way = along * Vector3.forward;
            foreach (string kind in new[] { "tanque", "f16", "carro" })
            {
                var crane = Make("heli_carga", start + way * 16f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
                Vehicle prey = Make(kind, start + way * 46f + Vector3.up * 0.1f, yaw + 30f);
                yield return new WaitForSeconds(1f);
                yield return Board(pilot, player, crane);
                yield return Until(() => crane.spool > 0.99f, 8f);
                yield return Hover(player, crane, prey, prey.roofPoint.y - prey.transform.position.y + 3f, 22f);
                yield return Until(() => crane.target == prey, 4f);
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return Until(() => crane.cargo == prey, 3f);
                bool caught = crane.cargo == prey;
                rise = true;
                yield return Until(() => Above(prey) > 9f, 12f);
                rise = false;
                yield return new WaitForSeconds(2f);
                float carried = prey.health01;
                Vector3 mine = crane.SavePosition();
                Vector3 its = prey.SavePosition();
                float apart = new Vector2(mine.x - its.x, mine.z - its.z).magnitude;
                Check(pilot, kind + " no gancho guarda os dois no chão e separados", caught && apart > crane.roomNeeded + prey.roomNeeded && mine.y - Game.terrain.GetHeight(mine.x, mine.z) < 1f && its.y - Game.terrain.GetHeight(its.x, its.z) < 1f, $"fisgado {caught}, distância {apart:0.0} m, folga pedida {crane.roomNeeded + prey.roomNeeded:0.0}");
                var other = Make("heli_carga", start + way * 78f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
                Check(pilot, "outro guindaste não rouba a carga nem fisga o guindaste ocupado", !other.ServerCatch(prey) && !other.ServerCatch(crane) && crane.cargo == prey, kind);
                Remove71(other);
                sink = true;
                yield return Until(() => Above(prey) < 2.3f, 20f);
                sink = false;
                float height = Above(prey);
                GameInput.simulatedFireFrame = Time.frameCount;
                yield return Until(() => crane.cargo == null, 3f);
                yield return new WaitForSeconds(7f);
                bool board = prey.isRunnable && prey.canBoard;
                Check(pilot, kind + " solto baixo assenta e aceita gente", carried > 0.97f && prey.isRunnable && prey.health01 > 0.6f && board && !prey.engineOn && crane.health01 > 0.97f, $"solto a {height:0.0} m, vida {carried:0.00} para {prey.health01:0.00}, entra {board}, {prey.speed:0.0} m/s, guindaste {crane.health01:0.00}");
                yield return Leave71(player);
                Remove71(crane);
                Remove71(prey);
                yield return new WaitForSeconds(0.5f);
            }
            yield return Stack71(pilot, player, start, yaw);
        }

        static IEnumerator Stack71(AutoPilot pilot, PlayerAgent player, Vector3 start, float yaw)
        {
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            var jet = Make("f16", start + way * 40f + Vector3.up * 0.1f, yaw) as VehicleJet;
            yield return new WaitForSeconds(1f);
            yield return Board(pilot, player, jet);
            yield return Until(() => jet.engineOn, 3f);
            bool ran = jet.engineOn;
            var above = Make("heli_carga", start + way * 40f + Vector3.up * 7f, yaw) as VehicleHeliCarga;
            above.ServerCatch(jet);
            var second = Make("heli_carga", start + way * 75f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
            yield return new WaitForSeconds(0.4f);
            Check(pilot, "jato com piloto desliga no gancho", ran && jet.isTowed && !jet.engineOn, $"antes {ran}, fisgado {jet.isTowed}, motor {jet.engineOn}");
            float hull = above.health01;
            yield return new WaitForSeconds(4f);
            above.ServerRelease(false);
            yield return new WaitForSeconds(11f);
            Check(pilot, "guindaste vazio caído em cima da carga não explode ao soltar", jet.isRunnable && above.isRunnable, $"jato {jet.health01:0.00}, guindaste {hull:0.00} para {above.health01:0.00}, distância {Vector3.Distance(jet.transform.position, above.transform.position):0.0} m");
            yield return Leave71(player);
            Remove71(jet);
            var small = Make("carro", start + way * 20f + Vector3.up * 0.1f, yaw);
            second.ServerCatch(above);
            Check(pilot, "guindaste pendurado não fisga outro", above.isTowed && !above.ServerCatch(small), $"pendurado {above.isTowed}");
            Remove71(small);
            Remove71(second);
            Remove71(above);
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Eject71(AutoPilot pilot, PlayerAgent player, Vector3 start, float yaw)
        {
            GameSettings.sessionSafeFlight = false;
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            BossBase boss = Game.bosses.ServerSpawnAdmin(BossName(), start + way * 95f, player);
            yield return new WaitForSeconds(9f);
            if (boss == null)
            {
                Check(pilot, "ejetar antes do chefe", false, "sem chefe");
                yield break;
            }
            float before = boss.health.Value;
            VehicleJet jet = null;
            Vector3 far = boss.center - way * 150f + Vector3.up * 45f;
            yield return Fly71(pilot, player, "f16", far, Quaternion.LookRotation(boss.center - far), 60f, made => jet = made);
            move = new Vector2(0f, 1f);
            float began = Time.time;
            while (jet.isRunnable && (boss.center - jet.transform.position).magnitude > 75f && Time.time - began < 5f)
            {
                Face(player, boss.center);
                yield return null;
            }
            float left = (boss.center - jet.transform.position).magnitude;
            yield return Leave71(player);
            yield return Until(() => jet == null || !jet.isRunnable, 6f);
            float taken = boss != null ? before - boss.health.Value : before;
            Check(pilot, "ejetar antes de bater no chefe conta", taken > 1000f && player.isAlive, $"pulou a {left:0} m, tirou {taken:0} de {before:0}, vivo {player.isAlive}");
            if (boss != null && boss.IsSpawned) boss.ServerVanish();
            Remove71(jet);
            GameSettings.sessionSafeFlight = true;
            yield return new WaitForSeconds(1f);
        }

        static bool Field71(out Vector3 start, out float yaw)
        {
            start = Vector3.zero;
            yaw = 0f;
            TerrainGenerator terrain = Game.terrain;
            float best = float.MaxValue;
            for (int i = 0; i < 12000; i++)
            {
                float angle = i * 2.39996f;
                float distance = terrain.boundaryRadius * 0.85f * Mathf.Sqrt(i / 12000f);
                float turned = i % 12 * 30f;
                Vector3 way = Quaternion.Euler(0f, turned, 0f) * Vector3.forward;
                var from = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                float rough = 0f;
                float last = 0f;
                for (int k = 0; k <= 14 && rough < best; k++)
                {
                    Vector3 spot = from + way * (k * 5f);
                    float height = terrain.GetHeight(spot.x, spot.z);
                    float step = k > 0 ? Mathf.Abs(height - last) : 0f;
                    last = height;
                    bool blocked = height < terrain.seaLevel + 0.7f || step > 1f || terrain.IsCaveFootprint(spot.x, spot.z) || Game.pois.IsInsidePoi(spot, 6f);
                    if (!blocked && k % 2 == 0)
                    {
                        terrain.QueryObstacles(spot, 3.8f, slopeObstacles);
                        blocked = slopeObstacles.Count > 0;
                        slopeObstacles.Clear();
                    }
                    rough = blocked ? float.MaxValue : rough + step;
                }
                if (rough >= best || Peak71(from + Vector3.up * terrain.GetHeight(from.x, from.z), turned) > terrain.GetHeight(from.x, from.z) + 14f) continue;
                best = rough;
                yaw = turned;
                start = new Vector3(from.x, terrain.GetHeight(from.x, from.z) + 0.05f, from.z);
            }
            return best < float.MaxValue;
        }

        static IEnumerator Rough71(AutoPilot pilot, PlayerAgent player, bool photos)
        {
            if (!Field71(out Vector3 start, out float yaw))
            {
                Check(pilot, "chão sem pista", false, "nenhum trecho");
                yield break;
            }
            Quaternion along = Quaternion.Euler(0f, yaw, 0f);
            Vector3 way = along * Vector3.forward;
            GameSettings.sessionSafeFlight = true;
            foreach (string kind in new[] { "f16", "f18", "b2" })
            {
                VehicleJet jet = null;
                float ground = Mathf.Max(Game.terrain.GetHeight(start.x - way.x * 150f, start.z - way.z * 150f), start.y);
                yield return Fly71(pilot, player, kind, new Vector3(start.x - way.x * 150f, ground + 34f, start.z - way.z * 150f), along, 34f, made => jet = made);
                Vector3 touch = start + way * 18f + Vector3.up;
                float began = Time.time;
                while (jet.isRunnable && !jet.isLanded && Time.time - began < 25f)
                {
                    if (Vector3.Dot(touch - jet.transform.position, way) > 25f) Face(player, touch);
                    else player.motor.Face(yaw, 2f);
                    move = new Vector2(0f, -1f);
                    yield return null;
                }
                float touched = Vector3.Dot(jet.transform.position - start, way);
                bool down = jet.isRunnable && jet.isLanded && touched > -90f;
                float fresh = jet.health01;
                yield return Until(() => jet.speed < 1f, 10f);
                if (photos) Drone(pilot, kind + "_fora_da_pista", jet, new Vector3(9f, 3.5f, 11f));
                Check(pilot, kind + " pousa fora da pista", down && jet.isRunnable && jet.health01 > 0.6f, $"tocou a {touched:0} m com vida {fresh:0.00}, parou com {jet.health01:0.00}, tombo {Vector3.Angle(Vector3.up, jet.transform.up):0}");
                if (jet.isRunnable && jet.isLanded)
                {
                    float hull = jet.health01;
                    began = Time.time;
                    float far = 0f;
                    Vector3 last = jet.transform.position;
                    while (jet.isRunnable && Time.time - began < 7f)
                    {
                        move = new Vector2(Time.time - began < 4f ? 1f : -0.4f, jet.speed < 11f ? 1f : 0f);
                        far += Vector3.Distance(last, jet.transform.position);
                        last = jet.transform.position;
                        yield return null;
                    }
                    Check(pilot, kind + " anda no mato e nas ondulações", jet.isRunnable && jet.health01 > hull - 0.2f && far > 20f, $"andou {far:0} m, vida {hull:0.00} para {jet.health01:0.00}");
                }
                yield return Drop71(player, jet);
            }
        }

        static IEnumerator Album71(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            player.vitals.godMode = true;
            GameSettings.sessionSafeFlight = true;
            Strip(out Vector3 start, out float yaw);
            yield return Gentle71(pilot, player, start, yaw);
            yield return Seats71(pilot, player, start, yaw);
            yield return Stack71(pilot, player, start, yaw);
            yield return Runway71(pilot, player);
            yield return Rough71(pilot, player, true);
            End(pilot);
        }

        static float Peak71(Vector3 start, float yaw)
        {
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            float peak = start.y;
            for (int i = 10; i <= 400; i += 10) peak = Mathf.Max(peak, Game.terrain.GetHeight(start.x - way.x * i, start.z - way.z * i));
            return peak;
        }

        static IEnumerator Runway71(AutoPilot pilot, PlayerAgent player)
        {
            GameSettings.sessionSafeFlight = true;
            if (AirStrip.all.Count == 0)
            {
                Check(pilot, "pista", false, "nenhuma");
                yield break;
            }
            AirStrip.Line line = AirStrip.all[0];
            Vector3 start = line.start;
            float yaw = line.yaw;
            float near = Peak71(line.start, line.yaw);
            float far = Peak71(line.end, line.yaw + 180f);
            if (far < near)
            {
                start = line.end;
                yaw = line.yaw + 180f;
            }
            float high = Mathf.Max(start.y + 55f, Mathf.Min(near, far) + 25f);
            pilot.Note($"pista de {line.length:0} m, relevo na chegada {Mathf.Min(near, far) - start.y:0} m, entra a {high - start.y:0} m");
            Quaternion along = Quaternion.Euler(0f, yaw, 0f);
            Vector3 way = along * Vector3.forward;
            GameInput.SimulatePress(GameButton.Perspective);
            foreach (string kind in new[] { "f16", "f18", "b2" })
            {
                var jet = Make(kind, start + way * 30f + Vector3.up * 0.1f, yaw) as VehicleJet;
                yield return new WaitForSeconds(Application.isBatchMode ? 0f : 1.4f);
                player.ServerTeleport(jet.transform.TransformPoint(new Vector3(jet.shape.extents.x + 1.6f, 0.2f, 2.4f)), yaw + 90f);
                yield return new WaitForSeconds(Application.isBatchMode ? 0f : 1f);
                Drone(pilot, kind + "_pessoa", jet, new Vector3(9f, 2.2f, 9f), 46f);
                Drone(pilot, kind + "_pessoa_lado", jet, new Vector3(14f, 1.2f, 1f), 46f);
                yield return Drop71(player, jet);
                Vector3 gate = start - way * 380f;
                yield return Fly71(pilot, player, kind, new Vector3(gate.x, high, gate.z), along, 48f, made => jet = made);
                bool flew = !jet.isLanded && jet.altitude > 15f;
                yield return new WaitForSeconds(0.8f);
                yield return Snap(pilot, kind + "_terceira");
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.7f);
                yield return Snap(pilot, kind + "_primeira");
                GameInput.SimulatePress(GameButton.Perspective);
                Vector3 touch = start + way * 14f + Vector3.up;
                float began = Time.time;
                while (jet.isRunnable && !jet.isLanded && Time.time - began < 35f)
                {
                    if (Vector3.Dot(touch - jet.transform.position, way) > 30f) Face(player, touch);
                    else player.motor.Face(yaw, 2f);
                    yield return null;
                }
                float touched = Vector3.Dot(jet.transform.position - start, way);
                bool down = flew && jet.isRunnable && jet.isLanded && touched > -25f;
                yield return Until(() => jet.speed < 1f, 14f);
                Drone(pilot, kind + "_na_pista", jet, new Vector3(9f, 3.5f, 11f));
                Check(pilot, kind + " pousa na pista", down && jet.isRunnable && jet.health01 > 0.9f, $"voou {flew}, tocou a {touched:0} m, vida {jet.health01:0.00}, parou a {Vector3.Dot(jet.transform.position - start, way):0} m, {Vector3.Dot(jet.transform.position - start, along * Vector3.right):0.0} m do meio");
                yield return Drop71(player, jet);
            }
        }

        static IEnumerator ReviewHost71(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            PlayerAgent guest = null;
            yield return Until(() => (guest = Other(player)) != null && guest.isIdentified, 90f);
            yield return new WaitForSeconds(9f);
            Check(pilot, "convidado", guest != null, "entrou");
            if (guest == null)
            {
                End(pilot);
                yield break;
            }
            player.vitals.godMode = true;
            guest.vitals.godMode = true;
            Strip(out Vector3 start, out float yaw);
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            var crane = Make("heli_carga", start + way * 16f + Vector3.up * 0.1f, yaw) as VehicleHeliCarga;
            Vehicle car = Make("carro", start + way * 46f + Vector3.up * 0.1f, yaw + 30f);
            yield return new WaitForSeconds(1f);
            guest.ServerTeleport(car.transform.position + car.transform.right * -2.6f, 0f);
            yield return new WaitForSeconds(1.5f);
            guest.seat.ServerEnter(car, 0);
            yield return Board(pilot, player, crane);
            yield return Until(() => crane.spool > 0.99f, 8f);
            yield return Hover(player, crane, car, car.roofPoint.y - car.transform.position.y + 3f, 22f);
            yield return Until(() => crane.target == car, 4f);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Until(() => crane.cargo == car, 3f);
            rise = true;
            yield return Until(() => Above(car) > 14f, 12f);
            rise = false;
            float gap = Vector3.Distance(guest.transform.position, car.transform.position);
            float high = Above(car);
            sink = true;
            yield return Until(() => Above(car) < 2.2f, 20f);
            sink = false;
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return Until(() => crane.cargo == null, 3f);
            yield return new WaitForSeconds(4f);
            Check(pilot, "convidado viaja dentro da carga e recebe o volante", high > 12f && gap < 4f && car.driver == guest && car.OwnerClientId == guest.OwnerClientId && car.health01 > 0.6f && guest.isAlive, $"subiu a {high:0} m, convidado a {gap:0.0} m do carro, dono {car.OwnerClientId}, vida {car.health01:0.00}, guindaste {crane.health01:0.00}");
            guest.seat.ServerLeave(car.CurrentPose());
            yield return new WaitForSeconds(0.6f);
            guest.seat.ServerEnter(crane, 2);
            rise = true;
            yield return Until(() => crane.altitude > 60f, 16f);
            rise = false;
            yield return new WaitForSeconds(0.5f);
            bool rode = guest.seat.vehicle == crane && !guest.seat.isDriver;
            player.vitals.godMode = false;
            player.vitals.ServerKill(new DamageInfo(9999f, player.transform.position, Vector3.down, DamageSource.Bullet));
            yield return Until(() => crane.driver == guest, 5f);
            bool took = crane.driver == guest;
            float low = 999f;
            float began = Time.time;
            while (Time.time - began < 7f)
            {
                low = Mathf.Min(low, Above(crane));
                yield return null;
            }
            Check(pilot, "piloto morre, convidado passageiro assume", rode && took && crane.isRunnable && crane.engineOn && low > 3f, $"ia junto {rode}, assumiu {took}, altura mínima {low:0}, vida {crane.health01:0.00}, dono {crane.OwnerClientId}");
            yield return Until(() => Other(player) == null || !crane.isDriven, 40f);
            Vector3 from = crane.transform.position;
            Watch71 seen = default;
            yield return new WaitForSeconds(0.4f);
            yield return Observe71(crane, 9f, value => seen = value);
            Check(pilot, "convidado que cai da rede no ar: helicóptero cai sem motor", crane != null && !crane.isDriven && crane.IsOwnedByServer && !seen.engine && seen.highest < 3f && Above(crane) < 4f, Say71(seen, crane) + $", dono {crane.OwnerClientId}, estava a {from.y - Game.terrain.GetHeight(from.x, from.z):0} m");
            if (!player.isAlive) Game.session.RespawnPlayer(player, false);
            yield return Until(() => player.isAlive, 4f);
            player.vitals.godMode = true;
            yield return AutoPilot71GARAGEM.Fallen(pilot, player);
            yield return Rough71(pilot, player, false);
            yield return Runway71(pilot, player);
            End(pilot);
        }

        static IEnumerator ReviewGuest71(AutoPilot pilot, PlayerAgent player)
        {
            yield return Until(() => player.seat.isSeated && player.seat.vehicle is VehicleHeliCarga, 200f);
            var crane = player.seat.vehicle as VehicleHeliCarga;
            if (crane == null) yield break;
            yield return Until(() => !crane.isDriven, 60f);
            yield return new WaitForSeconds(0.5f);
            yield return Press71(GameButton.Rotate, 0.7f);
            if (!player.seat.isDriver) yield return Press71(GameButton.Rotate, 0.7f);
            pilot.Note("assumiu " + player.seat.isDriver + ", simula " + crane.simulates);
            yield return new WaitForSeconds(9f);
            rise = true;
            yield return Until(() => crane.altitude > 40f, 10f);
            Still();
            pilot.Leave();
        }
    }
}
