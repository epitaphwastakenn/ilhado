using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6VEIC
    {
        static IEnumerator Snap(AutoPilot pilot, string name)
        {
            yield return new WaitForEndOfFrame();
            pilot.Shot(name);
            yield return null;
        }

        static Vector3 Meadow()
        {
            Vector3 best = Vector3.zero;
            float score = float.MaxValue;
            for (int i = 0; i < 400; i++)
            {
                if (!Game.terrain.TrySpawnPoint(Vector3.zero, 130f, 420f, out Vector3 point)) continue;
                float rough = 0f;
                for (int k = 0; k < 8; k++)
                {
                    Vector3 around = point + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 9f;
                    rough += Mathf.Abs(Game.terrain.GetHeight(around.x, around.z) - point.y);
                }
                if (Physics.CheckSphere(point + Vector3.up * 7.5f, 7f, Layers.worldMask, QueryTriggerInteraction.Ignore)) rough += 8f;
                if (rough >= score) continue;
                score = rough;
                best = point;
            }
            return best;
        }

        static IEnumerator Riders(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Noon();
            Vector3 spot = Meadow();
            player.motor.Teleport(spot + Vector3.up * 0.3f + Vector3.left * 6f, 0f);
            yield return new WaitForSeconds(1.5f);
            player.inventory.ServerClear();
            DebugCheats.Give(player, "fuzil_ak", 1);
            DebugCheats.Give(player, "municao_762", 90);
            yield return new WaitForSeconds(1f);
            string[] kinds = { "carro", "picape", "jipe", "caminhao" };
            foreach (string kind in kinds)
            {
                Vehicle vehicle = VehicleSystem.instance.Spawn(kind, spot + Vector3.up * 0.4f, Quaternion.Euler(0f, 30f, 0f), kind == "caminhao" || kind == "jipe" ? Swatch.ClothOlive : Swatch.ClothBlue);
                if (vehicle == null) continue;
                vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
                yield return new WaitForSeconds(1.5f);
                Transform body = vehicle.transform;
                float size = vehicle.shape.size.z;
                for (int seat = 0; seat < vehicle.seats.Length; seat++)
                {
                    if (seat == 5 || seat == 3 && kind != "picape") continue;
                    player.seat.ServerEnter(vehicle, seat);
                    yield return new WaitForSeconds(0.4f);
                    player.inventory.ServerSelect(1);
                    if (!player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
                    yield return new WaitForSeconds(0.9f);
                    Vector3 hips = vehicle.seats[seat].anchor.position;
                    Vector3 outward = Vector3.ProjectOnPlane(hips - vehicle.center, Vector3.up).normalized;
                    if (outward.sqrMagnitude < 0.1f) outward = -body.right;
                    Vector3 aside = seat == 0 ? -body.right : outward;
                    float reach = kind == "caminhao" && seat > 1 ? 4.6f : 2.9f;
                    Vector3 from = hips + (aside * 0.85f + body.forward * (seat > 1 && kind != "carro" ? -0.7f : 0.45f)).normalized * reach + Vector3.up * 0.85f;
                    yield return Photograph(pilot, player, kind + "_banco" + seat, from, hips + Vector3.up * 0.45f, 48f);
                    if (seat > 0)
                    {
                        GameInput.SimulatePress(GameButton.Perspective);
                        yield return new WaitForSeconds(0.6f);
                        yield return Snap(pilot, kind + "_banco" + seat + "_olho");
                        int before = player.weapon.ammoInMagazine;
                        firing = true;
                        yield return new WaitForSeconds(0.5f);
                        firing = false;
                        yield return new WaitForSeconds(0.6f);
                        float hull = vehicle.health.Value;
                        if (seat == 1) Check(pilot, kind + " carona atira", player.weapon.ammoInMagazine < before && hull > vehicle.maxHealth - 1f, "municao " + before + " -> " + player.weapon.ammoInMagazine + ", lataria " + hull.ToString("F0"));
                        GameInput.SimulatePress(GameButton.Perspective);
                        yield return new WaitForSeconds(0.3f);
                    }
                    player.seat.ServerLeave(vehicle.CurrentPose());
                    yield return new WaitForSeconds(0.5f);
                }
                yield return Photograph(pilot, player, kind + "_campo", body.TransformPoint(new Vector3(-size * 0.62f, 1.5f, size * 0.85f)), body.TransformPoint(new Vector3(0f, 0.9f, 0f)));
                vehicle.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
            End(pilot);
        }

        static IEnumerator Drama(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            if (Game.world != null)
            {
                Game.world.SkipToNight();
                Game.world.cycleAnchor.Value -= Game.world.nightLength.Value * 0.35f;
            }
            Vector3 spot = Meadow();
            player.motor.Teleport(spot + Vector3.up * 0.3f + Vector3.left * 6f, 0f);
            yield return new WaitForSeconds(2f);
            Vehicle car = VehicleSystem.instance.Spawn("carro", spot + Vector3.up * 0.4f, Quaternion.Euler(0f, 30f, 0f), Swatch.ClothRed);
            car.ServerSetup(car.maxHealth, car.tankLiters);
            yield return new WaitForSeconds(1.2f);
            yield return Board(pilot, player, car);
            car.ToggleLights();
            yield return new WaitForSeconds(1.5f);
            yield return Snap(pilot, "noite_perseguicao");
            Transform body = car.transform;
            yield return Photograph(pilot, player, "noite_frente", body.TransformPoint(new Vector3(-3.4f, 1.6f, 6.4f)), body.TransformPoint(new Vector3(0f, 0.8f, 1f)));
            yield return Photograph(pilot, player, "noite_tras", body.TransformPoint(new Vector3(3f, 1.7f, -5.4f)), body.TransformPoint(new Vector3(0f, 0.8f, 0f)));
            GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(0.6f);
            yield return Snap(pilot, "noite_cabine");
            GameInput.SimulatePress(GameButton.Perspective);
            Noon();
            yield return new WaitForSeconds(1f);
            car.ServerSetup(car.maxHealth * 0.25f, car.tankLiters);
            yield return new WaitForSeconds(3f);
            yield return Photograph(pilot, player, "fumaca", body.TransformPoint(new Vector3(-4f, 1.8f, 5f)), body.TransformPoint(new Vector3(0f, 1.2f, 0.6f)));
            car.ServerSetup(car.maxHealth * 0.12f, car.tankLiters);
            yield return new WaitForSeconds(3f);
            yield return Photograph(pilot, player, "fogo", body.TransformPoint(new Vector3(-4f, 1.8f, 5f)), body.TransformPoint(new Vector3(0f, 1.2f, 0.6f)));
            GameInput.SimulatePress(GameButton.Interact);
            float limit = Time.time + 20f;
            yield return new WaitForSeconds(1f);
            player.motor.Teleport(car.transform.TransformPoint(new Vector3(-9f, 0.5f, 6f)), 120f);
            while (car.isRunnable && Time.time < limit) yield return null;
            yield return new WaitForSeconds(0.25f);
            yield return Photograph(pilot, player, "explosao", body.TransformPoint(new Vector3(-9f, 3f, 9f)), body.position + Vector3.up * 1.5f);
            yield return new WaitForSeconds(4f);
            yield return Photograph(pilot, player, "destroco", body.position + new Vector3(-4.6f, 2f, 4.6f), body.position + Vector3.up * 0.7f);
            List<Vector3> path = RoadPath(500f);
            Vector3 from = path.Count > 8 ? path[3] : spot;
            Vector3 course = path.Count > 8 ? path[7] - path[3] : Vector3.forward;
            from.y = Game.terrain.GetHeight(from.x, from.z);
            course.y = 0f;
            player.motor.Teleport(from + Vector3.up * 1.2f - course.normalized * 6f, 0f);
            yield return new WaitForSeconds(2.5f);
            Vehicle drift = VehicleSystem.instance.Spawn("picape", from + Vector3.up * 0.5f, Quaternion.LookRotation(course, Vector3.up), Swatch.ClothYellow);
            drift.ServerSetup(drift.maxHealth, drift.tankLiters);
            yield return new WaitForSeconds(1.2f);
            yield return Board(pilot, player, drift);
            move = Vector2.up;
            yield return new WaitForSeconds(2.2f);
            move = new Vector2(1f, 1f);
            brake = true;
            yield return new WaitForSeconds(0.7f);
            yield return Snap(pilot, "derrapagem");
            yield return new WaitForSeconds(0.4f);
            yield return Photograph(pilot, player, "derrapagem_fora", drift.transform.position + drift.transform.TransformDirection(new Vector3(-6f, 0f, 3f)) + Vector3.up * 2f, drift.transform.position + Vector3.up * 0.8f, 55f);
            brake = false;
            move = Vector2.zero;
            yield return new WaitForSeconds(1.5f);
            End(pilot);
        }
    }
}
