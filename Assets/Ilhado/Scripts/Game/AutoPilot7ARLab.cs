using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7AR
    {
        static float Number(string[] words, int index, float fallback = 0f) => index < words.Length && float.TryParse(words[index], NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ? value : fallback;

        static Vector3 Point(string[] words, int index) => new Vector3(Number(words, index), Number(words, index + 1), Number(words, index + 2));

        static Vehicle Known(string kind)
        {
            Vehicle best = null;
            for (int i = 0; i < Vehicle.all.Count; i++)
            {
                if (Vehicle.all[i].kind == kind && (best == null || Vehicle.all[i].NetworkObjectId > best.NetworkObjectId)) best = Vehicle.all[i];
            }
            return best;
        }

        static IEnumerator Lab(AutoPilot pilot, PlayerAgent player)
        {
            Noon();
            AutoPilot5ST.FreezeEnemies();
            player.vitals.godMode = true;
            string path = Path.Combine(pilot.shotFolder, "roteiro.txt");
            float yaw = AirStrip.all.Count > 0 ? AirStrip.all[0].yaw - 90f : 0f;
            Vector3 origin = Game.pois.TryFind(PoiKind.Airfield, out PoiInfo field) ? field.position : player.transform.position;
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            player.ServerTeleport(origin + turn * new Vector3(0f, 0.4f, 10f), yaw + 180f);
            pilot.Note($"lab pronto: campo {origin:0} giro {yaw:0}");
            float idle = Time.time;
            while (Time.time - idle < 420f)
            {
                if (!File.Exists(path))
                {
                    yield return new WaitForSeconds(0.3f);
                    continue;
                }
                string[] lines = File.ReadAllLines(path);
                File.Delete(path);
                idle = Time.time;
                foreach (string line in lines)
                {
                    string[] w = line.Trim().Split(' ');
                    if (w[0].Length == 0) continue;
                    Vehicle ride = player.seat.isSeated ? player.seat.vehicle : null;
                    switch (w[0])
                    {
                        case "campo":
                            pilot.DroneShot(w[1], origin + turn * Point(w, 2), origin + turn * Point(w, 5), Number(w, 8, 55f), 900f);
                            break;
                        case "cria":
                            Vector3 spot = origin + turn * new Vector3(Number(w, 2), 0f, Number(w, 3));
                            spot.y = Game.terrain.GetHeight(spot.x, spot.z) + Number(w, 5, 0.1f);
                            Vehicle made = Make(w[1], spot, yaw + Number(w, 4));
                            pilot.Note("cria " + w[1] + " " + (made != null));
                            break;
                        case "some":
                            Vehicle gone = Known(w[1]);
                            if (gone != null) gone.NetworkObject.Despawn(true);
                            break;
                        case "veic":
                            Vehicle seen = Known(w[2]);
                            yield return new WaitForEndOfFrame();
                            if (seen != null) Drone(pilot, w[1], seen, Point(w, 3), Number(w, 6, 50f));
                            break;
                        case "senta":
                            Vehicle target = Known(w[1]);
                            if (target != null) yield return Board(pilot, player, target, (int)Number(w, 2));
                            break;
                        case "sai":
                            if (ride != null) player.seat.ServerLeave(ride.CurrentPose());
                            break;
                        case "vai":
                            player.ServerTeleport(origin + turn * Point(w, 1), yaw + Number(w, 4));
                            break;
                        case "olha":
                            player.motor.Face((ride != null ? ride.transform.eulerAngles.y : yaw) + Number(w, 1), Number(w, 2));
                            break;
                        case "tela":
                            yield return Snap(pilot, w[1]);
                            break;
                        case "visao":
                            GameInput.SimulatePress(GameButton.Perspective);
                            break;
                        case "troca":
                            GameInput.SimulatePress(GameButton.Reload);
                            break;
                        case "clica":
                            GameInput.simulatedFireFrame = Time.frameCount;
                            break;
                        case "anda":
                            move = new Vector2(Number(w, 1), Number(w, 2));
                            break;
                        case "sobe":
                            rise = Number(w, 1) > 0f;
                            break;
                        case "desce":
                            sink = Number(w, 1) > 0f;
                            break;
                        case "turbo":
                            boost = Number(w, 1) > 0f;
                            break;
                        case "fogo":
                            firing = Number(w, 1) > 0f;
                            break;
                        case "mira":
                            aiming = Number(w, 1) > 0f;
                            break;
                        case "farol":
                            if (ride != null) ride.ToggleLights();
                            break;
                        case "espera":
                            yield return new WaitForSeconds(Number(w, 1, 1f));
                            break;
                        case "noite":
                            Game.world.cycleAnchor.Value -= Game.world.dayLength.Value * 0.62f;
                            break;
                        case "dia":
                            Noon();
                            break;
                        case "nota":
                            if (ride != null) pilot.Note($"{ride.kind} pos {ride.transform.position:0.0} vel {ride.speed:0.0} vida {ride.health01:0.00} giro {ride.transform.eulerAngles:0}");
                            break;
                        case "mapa":
                            GameInput.SimulatePress(GameButton.Map);
                            break;
                        case "gente":
                            yield return new WaitForEndOfFrame();
                            Quaternion facing = Quaternion.Euler(0f, player.transform.eulerAngles.y, 0f);
                            Vector3 chest = player.transform.position + Vector3.up * 1.6f;
                            pilot.DroneShot(w[1], chest + facing * Point(w, 2), chest, Number(w, 5, 50f), 900f);
                            break;
                        case "pula":
                            GameInput.SimulatePress(GameButton.Jump);
                            break;
                        case "aperta":
                            GameInput.SimulatePress(GameButton.Interact);
                            break;
                        case "onde":
                            Vector3 here = Quaternion.Inverse(turn) * (player.transform.position - origin);
                            pilot.Note($"jogador em {here:0.00}, aviso {(player.interactor != null ? player.interactor.currentPrompt : null) ?? "nenhum"}");
                            Debug.Log($"[AR] jogador em {here:0.00}, aviso {(player.interactor != null ? player.interactor.currentPrompt : null) ?? "nenhum"}");
                            break;
                        case "da":
                            DebugCheats.Give(player, w[1], (int)Number(w, 2, 1f));
                            break;
                        case "fim":
                            End(pilot);
                            yield break;
                    }
                    yield return null;
                }
                pilot.Note("feito " + lines.Length);
            }
            End(pilot);
        }
    }
}
