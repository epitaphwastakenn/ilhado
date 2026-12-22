using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static void RegisterArsenalLook()
        {
            AutoPilot.RegisterMode("a6Posturas", (pilot, player, t) => Drive(pilot, player, t, ArsenalStances));
            AutoPilot.RegisterMode("a6Detalhes", (pilot, player, t) => Drive(pilot, player, t, ArsenalDetails));
            AutoPilot.RegisterMode("a6Fila", (pilot, player, t) => Drive(pilot, player, t, ArsenalCrowd));
        }

        static readonly Vector3 fromFront = new Vector3(1.7f, 0.2f, 2.1f);
        static readonly Vector3 fromSide = new Vector3(2.7f, 0.1f, 0.2f);

        static IEnumerator ArsenalStances(AutoPilot pilot, PlayerAgent player)
        {
            yield return Stage(player);
            SetClock(false, 0.55f);
            string only = Option("-so", "");
            player.cameraRig.SetThirdPerson(true);
            foreach (string gun in arsenal)
            {
                if (only.Length > 0 && !gun.StartsWith(only)) continue;
                yield return Equip(player, gun);
                player.motor.Teleport(stagePosition + Vector3.up * 0.2f, stageYaw);
                yield return new WaitForSeconds(0.6f);
                wantAim = true;
                yield return new WaitForSeconds(0.7f);
                Portrait(player, $"p_{gun}_1mira", fromSide, 46f);
                wantAim = false;
                wantCrouch = true;
                yield return new WaitForSeconds(0.8f);
                Portrait(player, $"p_{gun}_2agachado", new Vector3(1.7f, -0.3f, 2.1f), 46f);
                wantCrouch = false;
                yield return new WaitForSeconds(0.4f);
                wantMove = new Vector2(0f, 1f);
                GameInput.simulatedSprint = true;
                yield return new WaitForSeconds(0.9f);
                Portrait(player, $"p_{gun}_3correndo", fromFront, 46f);
                GameInput.simulatedSprint = false;
                yield return new WaitForSeconds(0.5f);
                Portrait(player, $"p_{gun}_4andando", fromSide, 46f);
                wantMove = Vector2.zero;
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(1.3f);
                Portrait(player, $"p_{gun}_5deitado", new Vector3(1.8f, -0.4f, 2f), 50f);
                player.cameraRig.SetThirdPerson(false);
                yield return new WaitForSeconds(0.4f);
                Picture($"p_{gun}_6deitado_vista");
                player.cameraRig.SetThirdPerson(true);
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(1f);
            }
        }

        static IEnumerator ArsenalDetails(AutoPilot pilot, PlayerAgent player)
        {
            yield return Stage(player);
            SetClock(false, 0.55f);
            Listen(player);
            var cast = new List<Enemy>();
            yield return Cast("mumia", cast);
            foreach (Enemy enemy in cast) enemy.ApplySlow(100f, 60f);
            yield return Equip(player, "cajado_julgamento");
            if (cast.Count > 0)
            {
                Enemy victim = cast[0];
                yield return Face(player, victim.center, 0.7f);
                wantFire = true;
                float limit = Time.time + 6f;
                while (victim != null && victim.IsSpawned && victim.isAlive && Time.time < limit) yield return null;
                Time.timeScale = 0.2f;
                for (int i = 0; i < 4; i++)
                {
                    Picture($"x_morte_{i}");
                    pilot.DroneShot($"x_morte_{i}_perto", OnStage(3.2f, 1.7f, 10f), OnStage(0f, 1.1f, 13f), 50f, 400f);
                    yield return new WaitForSeconds(0.09f);
                }
                Time.timeScale = 1f;
                wantFire = false;
                yield return new WaitForSeconds(0.5f);
            }
            Game.enemies.ServerKillAll(stagePosition, 90f);
            player.inventory.ServerSetHeldData(12);
            yield return new WaitForSeconds(0.4f);
            yield return Hold(2.2f);
            yield return new WaitForSeconds(1.8f);
            Expect(player.inventory.heldStack.data == 0 && player.weapon.stoneSpent, $"cajado zerou com {player.inventory.heldStack.data} cargas e a pedra apagou");
            Picture("x_pedra_apagada");
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.6f);
            Portrait(player, "x_pedra_apagada_corpo", new Vector3(1.3f, 0.3f, 1.6f), 44f);
            yield return Equip(player, "bazuca_quadrupla");
            player.inventory.ServerSetHeldData(2);
            yield return new WaitForSeconds(0.6f);
            Portrait(player, "x_dois_foguetes_corpo", new Vector3(0.9f, 0.25f, 1.9f), 40f);
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.5f);
            Picture("x_dois_foguetes");
            yield return Equip(player, "minigun");
            yield return Face(player, OnStage(0f, 1.2f, 20f), 0.5f);
            wantFire = true;
            yield return new WaitForSeconds(1.5f);
            for (int i = 0; i < 4; i++)
            {
                Picture($"x_minigun_vista_{i}");
                yield return null;
                yield return null;
            }
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.7f);
            for (int i = 0; i < 4; i++)
            {
                Portrait(player, $"x_minigun_corpo_{i}", new Vector3(2f, 0.2f, 1.7f), 52f);
                yield return null;
                yield return null;
            }
            wantFire = false;
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator ArsenalCrowd(AutoPilot pilot, PlayerAgent player)
        {
            yield return Stage(player);
            Listen(player);
            var cast = new List<Enemy>();
            foreach (string kind in new[] { "lobo", "zumbi" })
            {
                foreach (string gun in new[] { "railgun", "cajado_julgamento" })
                {
                    Game.enemies.ServerKillAll(stagePosition, 90f);
                    cast.Clear();
                    yield return new WaitForSeconds(0.5f);
                    for (int i = 0; i < 3; i++)
                    {
                        Enemy enemy = Game.enemies.ServerSpawn(kind, OnStage(0f, 0f, 8f + i * 3f), 60f);
                        if (enemy != null) cast.Add(enemy);
                    }
                    yield return Equip(player, gun);
                    yield return Face(player, OnStage(0f, 0.8f, 9f), 0.5f);
                    foreach (Enemy enemy in cast) enemy.enabled = false;
                    for (int i = 0; i < cast.Count; i++)
                    {
                        Vector3 spot = OnStage(0f, 0f, 9f + i * 0.3f);
                        spot.y = Game.terrain.GetHeight(spot.x, spot.z);
                        cast[i].transform.SetPositionAndRotation(spot, Quaternion.Euler(0f, stageYaw + 90f, 0f));
                        cast[i].healthMax.Value = 50000f;
                        cast[i].health.Value = 50000f;
                    }
                    Physics.SyncTransforms();
                    wantAim = gun == "railgun";
                    yield return Face(player, cast[0].center, 1f);
                    int loaded = player.inventory.heldStack.data;
                    yield return Hold(1.2f);
                    yield return new WaitForSeconds(0.5f);
                    wantAim = false;
                    int pulses = Mathf.Max(1, loaded - player.inventory.heldStack.data);
                    float damage = player.weapon.heldWeapon.damage * pulses;
                    float ceiling = damage * player.weapon.heldWeapon.headshotMultiplier + 1f;
                    string text = "";
                    bool fair = cast.Count == 3;
                    foreach (Enemy enemy in cast)
                    {
                        float lost = 50000f - enemy.health.Value;
                        fair &= lost > 0f && lost <= ceiling;
                        text += $" {lost / damage:0.00}x";
                    }
                    Expect(fair, $"{gun} em tres {kind} encostados, {pulses} disparos: cada um levou{text} do dano");
                    Picture($"fila_{kind}_{gun}");
                }
            }
        }
    }
}
