using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static Vector3 stagePosition;
        static float stageYaw;

        static void SetClock(bool night, float phase)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + world.nightLength.Value * phase : world.dayLength.Value * phase;
            world.cycleAnchor.Value = world.NetworkManager.ServerTime.Time - time;
        }

        static bool OpenGround(Vector3 position, float yaw)
        {
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            for (int z = 0; z <= 30; z += 5)
            {
                for (int x = -8; x <= 8; x += 4)
                {
                    Vector3 point = position + turn * new Vector3(x, 0f, z);
                    if (Mathf.Abs(Game.terrain.GetHeight(point.x, point.z) - position.y) > 0.9f) return false;
                }
            }
            return !Physics.CheckBox(position + turn * new Vector3(0f, 2.6f, 14f), new Vector3(8f, 1.2f, 15f), turn, Layers.groundMask, QueryTriggerInteraction.Ignore);
        }

        static IEnumerator Stage(PlayerAgent player)
        {
            stagePosition = player.transform.position;
            for (int i = 0; i < 9000; i++)
            {
                float distance = 60f + i * 0.06f;
                var position = new Vector3(Mathf.Cos(i * 2.39996f) * distance, 0f, Mathf.Sin(i * 2.39996f) * distance);
                position.y = Game.terrain.GetHeight(position.x, position.z);
                if (position.y < 4f || NearHaven(position) || !OpenGround(position, i * 47f % 360f)) continue;
                stagePosition = position;
                stageYaw = i * 47f % 360f;
                break;
            }
            player.vitals.godMode = true;
            player.motor.Teleport(stagePosition + Vector3.up * 0.2f, stageYaw);
            yield return new WaitForSeconds(2f);
        }

        static bool NearHaven(Vector3 position)
        {
            if (Game.pois == null) return false;
            for (int x = -1; x <= 1; x++)
            {
                for (int z = -1; z <= 1; z++) if (Game.pois.IsSafeZone(position + new Vector3(x * 26f, 0f, z * 26f))) return true;
            }
            return false;
        }

        static Vector3 OnStage(float x, float y, float z)
        {
            Vector3 point = stagePosition + Quaternion.Euler(0f, stageYaw, 0f) * new Vector3(x, 0f, z);
            point.y = Game.terrain.GetHeight(point.x, point.z) + y;
            return point;
        }

        static IEnumerator Cast(string id, List<Enemy> cast)
        {
            Game.enemies.ServerKillAll(stagePosition, 90f);
            cast.Clear();
            yield return new WaitForSeconds(0.3f);
            var spots = new[] { new Vector2(0f, 13f), new Vector2(3.6f, 14.5f), new Vector2(-3.8f, 15.5f), new Vector2(7f, 16f) };
            foreach (Vector2 spot in spots)
            {
                Enemy enemy = Game.enemies.ServerSpawn(id, OnStage(spot.x, 0f, spot.y), 60f);
                if (enemy != null) cast.Add(enemy);
            }
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Strip(string name, int count, float first, float step, Vector3 from, Vector3 to)
        {
            float fired = Time.time;
            Time.timeScale = 0.1f;
            for (int i = 0; i < count; i++)
            {
                while (Time.time - fired < first + i * step) yield return null;
                Picture($"{name}_{i}");
                if (i == 1 || i == count - 1) pilot.DroneShot($"{name}_{i}_lado", from, to, 55f, 500f);
                yield return null;
            }
            Time.timeScale = 1f;
        }

        static IEnumerator ShowTest(AutoPilot pilot, PlayerAgent player)
        {
            yield return Stage(player);
            Listen(player);
            var cast = new List<Enemy>();
            foreach (bool night in new[] { false, true })
            {
                SetClock(night, night ? 0.4f : 0.62f);
                string prefix = night ? "n" : "d";
                yield return new WaitForSeconds(1.2f);
                foreach (string mod in new[] { "mod_bala_eletrica", "mod_bala_fogo" })
                {
                    foreach (string gun in new[] { "fuzil_ak", "awp" })
                    {
                        yield return Cast("mumia", cast);
                        if (cast.Count == 0) yield break;
                        yield return Equip(player, gun, mod);
                        Handling saved = Steady(player.weapon.heldWeapon);
                        yield return Face(player, cast[0].transform.position + Vector3.up * 1.1f, 0.7f);
                        yield return Trigger(player);
                        yield return Strip($"{prefix}_{(mod == "mod_bala_fogo" ? "fogo" : "choque")}_{gun}", 6, 0.012f, 0.05f, OnStage(7.5f, 2.6f, 5f), OnStage(1f, 1f, 13f));
                        Restore(player.weapon.heldWeapon, saved);
                    }
                }
                Game.enemies.ServerKillAll(stagePosition, 90f);
                AimPlate dummy = AimPlate.Create("Alvo", OnStage(0f, 1f, 16f), new Vector3(0.8f, 2f, 0.6f), new Color(0.6f, 0.3f, 0.2f, 1f));
                yield return Equip(player, "megabuster");
                yield return Face(player, dummy.transform.position, 0.7f);
                Picture($"{prefix}_canhao_parado");
                yield return Trigger(player);
                yield return Strip($"{prefix}_canhao_toque", 3, 0.012f, 0.045f, OnStage(5f, 2f, 3f), OnStage(0f, 1.3f, 7f));
                for (int level = 1; level <= 2; level++)
                {
                    yield return new WaitForSeconds(1f);
                    yield return Face(player, dummy.transform.position, 0.3f);
                    GameInput.simulatedFireFrame = Time.frameCount;
                    wantFire = true;
                    yield return new WaitForSeconds(level == 1 ? 0.85f : 1.7f);
                    Picture($"{prefix}_canhao_carga{level}");
                    int before = shots;
                    Time.timeScale = 0.1f;
                    wantFire = false;
                    float limit = Time.time + 0.6f;
                    while (shots == before && Time.time < limit) yield return null;
                    yield return Strip($"{prefix}_canhao_nivel{level}", 4, 0.012f, 0.05f, OnStage(5f, 2f, 3f), OnStage(0f, 1.3f, 7f));
                }
                player.cameraRig.SetThirdPerson(true);
                yield return new WaitForSeconds(1.2f);
                GameInput.simulatedFireFrame = Time.frameCount;
                wantFire = true;
                yield return new WaitForSeconds(1.7f);
                Portrait(player, $"{prefix}_canhao_terceira", new Vector3(1.5f, 0.3f, 1.9f), 46f);
                Picture($"{prefix}_canhao_terceira_camera");
                wantFire = false;
                yield return new WaitForSeconds(0.3f);
                player.cameraRig.SetThirdPerson(false);
                Object.Destroy(dummy.gameObject);
            }
        }
    }
}
