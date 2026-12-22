using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public class CorpoGuest : MonoBehaviour
    {
        IEnumerator Start()
        {
            while (Game.session == null || Game.session.state != SessionState.InGame || Game.localPlayer == null || !Game.worldReady || !Game.localPlayer.IsSpawned) yield return null;
            var pilot = FindAnyObjectByType<AutoPilot>();
            pilot.enabled = false;
            yield return new WaitForSeconds(3f);
            Game.localPlayer.flashlight.Value = true;
            for (int i = 0; i < 40 && Game.localPlayer != null; i++)
            {
                yield return new WaitForSeconds(1.1f);
                PlayerAgent host = AutoPilot6CORPOWorld.Host();
                if (host == null) continue;
                string held = host.model.heldItem != null ? host.model.heldItem.id : "vazio";
                string stance = host.model.prone ? "_deitado" : host.model.reloadShowing ? "_recarga" : host.seat != null && host.seat.isSeated ? "_banco" : "";
                AutoPilot6CORPOWorld.Frame(pilot, host, $"visto_{i:00}_{held}{stance}", host.model.prone ? new Vector3(1.3f, 0.9f, 2f) : new Vector3(1f, 1.4f, 2f), host.model.prone ? 0.25f : 1.05f, 44f);
            }
            pilot.enabled = true;
        }
    }

    [NoAutoStaticsCleanup]
    public static class AutoPilot6CORPOWorld
    {
        static bool started;
        static Vector2 walk;
        static bool run;
        static bool aim;
        static bool crouch;

        public static void ResetStatics()
        {
            started = false;
            walk = Vector2.zero;
            run = false;
            aim = false;
            crouch = false;
        }

        public static void Register()
        {
            AutoPilot.RegisterMode("corpomundo", (pilot, player, t) => Drive(pilot, player, t, World(pilot, player)));
            AutoPilot.RegisterMode("corporede", (pilot, player, t) => Drive(pilot, player, t, Together(pilot, player)));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-corporede") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var holder = new GameObject("CorpoGuest");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<CorpoGuest>();
        }

        static void Drive(AutoPilot pilot, PlayerAgent player, float t, IEnumerator script)
        {
            if (t > 1f && !started)
            {
                started = true;
                pilot.StartCoroutine(Whole(pilot, script));
            }
            GameInput.simulatedMove = walk;
            GameInput.simulatedSprint = run;
            GameInput.simulatedAim = aim;
            GameInput.simulatedCrouch = crouch;
        }

        static IEnumerator Whole(AutoPilot pilot, IEnumerator script)
        {
            yield return script;
            pilot.Note("corpo no mundo: fim");
            pilot.Leave();
        }

        public static PlayerAgent Host()
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                if (Game.players[i] != null && Game.players[i].OwnerClientId == 0) return Game.players[i];
            }
            return null;
        }

        static PlayerAgent Ready(PlayerAgent mine)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                if (Game.players[i] != null && Game.players[i] != mine && Game.players[i].flashlight.Value) return Game.players[i];
            }
            return null;
        }

        public static void Frame(AutoPilot pilot, PlayerAgent player, string name, Vector3 from, float height, float view = 38f)
        {
            Transform body = player.transform;
            pilot.DroneShot(name, body.TransformPoint(from), body.position + Vector3.up * height, view, 600f);
        }

        static void Close(AutoPilot pilot, Transform part, Transform body, string name, Vector3 away, float view)
        {
            pilot.DroneShot(name, part.position + body.TransformDirection(away), part.position + Vector3.down * 0.05f, view, 400f);
        }

        static void Noon()
        {
            Game.world.SkipToDay();
            Game.world.cycleAnchor.Value -= Game.world.dayLength.Value * 0.42f;
        }

        static Vector3 Meadow()
        {
            Vector3 best = Vector3.zero;
            float score = float.MaxValue;
            for (int i = 0; i < 300; i++)
            {
                if (!Game.terrain.TrySpawnPoint(Vector3.zero, 40f, 420f, out Vector3 point)) continue;
                float rough = Physics.CheckSphere(point + Vector3.up * 5.5f, 5f, Layers.worldMask, QueryTriggerInteraction.Ignore) ? 8f : 0f;
                for (int k = 0; k < 8; k++)
                {
                    Vector3 around = point + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 6f;
                    rough += Mathf.Abs(Game.terrain.GetHeight(around.x, around.z) - point.y);
                }
                if (rough >= score) continue;
                score = rough;
                best = point;
            }
            return best;
        }

        static bool FindWater(out Vector3 spot)
        {
            spot = Vector3.zero;
            for (float radius = 200f; radius < Game.terrain.islandRadius + 160f; radius += 6f)
            {
                spot = new Vector3(radius, Game.terrain.seaLevel, 0f);
                if (Game.terrain.GetHeight(radius, 0f) < Game.terrain.seaLevel - 6f) return true;
            }
            return false;
        }

        static IEnumerator Hold(PlayerAgent player, string id)
        {
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.25f);
            if (id.Length == 0) yield break;
            DebugCheats.Give(player, id, 1);
            yield return null;
            ushort index = Game.items.IndexOf(id);
            int slot = player.inventory.model.Equipped(EquipSlot.Primary).item == index ? 1 : player.inventory.model.Equipped(EquipSlot.Secondary).item == index ? 2 : 3;
            if (slot == 3) player.inventory.RequestBindHotbarRpc(3, index);
            player.inventory.RequestSelectRpc((byte)slot);
            yield return new WaitForSeconds(1f);
        }

        static IEnumerator World(AutoPilot pilot, PlayerAgent player)
        {
            bool before = GameSettings.thirdPerson;
            player.vitals.godMode = true;
            Noon();
            Vector3 spot = Meadow();
            player.ServerTeleport(spot + Vector3.up * 0.2f, 0f);
            player.cameraRig.SetThirdPerson(true);
            yield return Hold(player, "");
            yield return new WaitForSeconds(2f);
            CharacterModel model = player.model;
            Transform body = player.transform;
            pilot.Shot("a_camera_parado");
            Frame(pilot, player, "a_parado_frente", new Vector3(1f, 1.4f, 2.4f), 0.95f);
            Frame(pilot, player, "a_parado_costas", new Vector3(-1.1f, 1.6f, -2.4f), 0.95f);
            Close(pilot, model.handRight, body, "a_mao", new Vector3(0.55f, 0.1f, 0.55f), 24f);
            Close(pilot, model.footRight, body, "a_pes", new Vector3(0.6f, 0.65f, 0.9f), 34f);
            walk = new Vector2(0f, 1f);
            yield return new WaitForSeconds(1.1f);
            Frame(pilot, player, "b_andando", new Vector3(2.3f, 1.1f, 1.1f), 0.85f);
            run = true;
            yield return new WaitForSeconds(0.9f);
            Frame(pilot, player, "b_correndo", new Vector3(2.4f, 1.1f, 1.2f), 0.85f);
            walk = Vector2.zero;
            run = false;
            yield return new WaitForSeconds(0.8f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1.5f);
            pilot.Shot("c_camera_deitado");
            Frame(pilot, player, "c_deitado_costas", new Vector3(0.2f, 1f, -2.7f), 0.15f, 34f);
            Frame(pilot, player, "c_deitado_lado", new Vector3(2.3f, 0.7f, -1f), 0.15f, 40f);
            Frame(pilot, player, "c_deitado_frente", new Vector3(0.9f, 0.6f, 2.1f), 0.25f, 36f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.9f);
            foreach (string id in new[] { "fuzil_ak", "escopeta_pump", "pistola", "minigun", "bazuca_quadrupla", "lanca_chamas", "railgun", "cajado_julgamento", "machado", "agua" })
            {
                if (Game.items.Find(id) == null) continue;
                yield return Hold(player, id);
                Frame(pilot, player, "d_" + id, new Vector3(0.9f, 1.4f, 1.9f), 1.12f, 36f);
                Frame(pilot, player, "d_" + id + "_esq", new Vector3(-1.5f, 1.35f, 1.5f), 1.12f, 36f);
                if (id != "fuzil_ak") continue;
                aim = true;
                yield return new WaitForSeconds(0.7f);
                Frame(pilot, player, "d_mirando", new Vector3(-1.3f, 1.5f, 1.6f), 1.2f, 36f);
                aim = false;
                DebugCheats.Give(player, "municao_762", 60);
                GameInput.SimulatePress(GameButton.Reload);
                for (int step = 0; step < 4; step++)
                {
                    yield return new WaitForSeconds(0.45f);
                    Frame(pilot, player, "d_recarga" + step, new Vector3(-0.9f, 1.4f, 1.7f), 1.12f, 32f);
                }
            }
            if (FindWater(out Vector3 water))
            {
                yield return Hold(player, "");
                player.ServerTeleport(water, 90f);
                yield return new WaitForSeconds(1.6f);
                Frame(pilot, player, "e_boiando", new Vector3(1.6f, 1.7f, 2.2f), 1.1f, 40f);
                walk = new Vector2(0f, 1f);
                yield return new WaitForSeconds(1.6f);
                Frame(pilot, player, "e_nadando", new Vector3(2.1f, 2.4f, -0.6f), 1.1f, 44f);
                yield return new WaitForSeconds(0.55f);
                pilot.Shot("e_camera_nadando");
                walk = Vector2.zero;
            }
            player.ServerTeleport(spot + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(1.2f);
            Vehicle car = VehicleSystem.instance != null ? VehicleSystem.instance.Spawn("jipe", spot + new Vector3(4f, 0.6f, 0f), Quaternion.identity, Swatch.ClothOlive) : null;
            if (car != null)
            {
                car.ServerSetup(car.maxHealth, car.tankLiters);
                yield return new WaitForSeconds(1.4f);
                player.seat.ServerEnter(car, 0);
                yield return new WaitForSeconds(1.6f);
                Transform seat = car.seats[0].anchor;
                pilot.DroneShot("f_volante", seat.TransformPoint(new Vector3(-1.2f, 0.95f, 1.5f)), seat.TransformPoint(new Vector3(0f, 0.35f, 0.15f)), 40f, 500f);
                pilot.DroneShot("f_volante_cima", seat.TransformPoint(new Vector3(-0.5f, 1.4f, -0.5f)), seat.TransformPoint(new Vector3(0f, 0.3f, 0.45f)), 46f, 500f);
                player.seat.ServerLeave(car.CurrentPose());
                yield return new WaitForSeconds(0.8f);
                car.NetworkObject.Despawn(true);
            }
            player.ServerTeleport(spot + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(0.8f);
            foreach (string id in new[] { "bandido", "policial", "cacador", "pirata" })
            {
                Enemy enemy = Game.enemies.ServerSpawn(id, spot + new Vector3(0f, 0.2f, 7f), 1f);
                if (enemy == null) continue;
                yield return new WaitForSeconds(1.5f);
                Transform foe = enemy.transform;
                pilot.DroneShot("g_" + id, foe.TransformPoint(new Vector3(0.9f, 1.4f, 2.2f)), foe.position + Vector3.up * 1f, 40f, 500f);
                pilot.DroneShot("g_" + id + "_costas", foe.TransformPoint(new Vector3(-1.2f, 1.5f, -2.1f)), foe.position + Vector3.up * 1f, 40f, 500f);
                enemy.NetworkObject.Despawn(true);
                yield return null;
            }
            Game.world.SkipToNight();
            yield return Hold(player, "pistola");
            player.flashlight.Value = true;
            yield return new WaitForSeconds(1.5f);
            pilot.Shot("h_camera_noite");
            Frame(pilot, player, "h_noite", new Vector3(1f, 1.4f, 2.3f), 1f);
            player.flashlight.Value = false;
            GameSettings.thirdPerson = before;
        }

        static IEnumerator Together(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 220f;
            PlayerAgent guest = Ready(player);
            while (guest == null && Time.time < limit)
            {
                yield return null;
                guest = Ready(player);
            }
            if (guest == null) yield break;
            player.vitals.godMode = true;
            guest.vitals.godMode = true;
            Noon();
            Vector3 spot = Meadow();
            player.ServerTeleport(spot + Vector3.up * 0.2f, 0f);
            guest.ServerTeleport(spot + new Vector3(-6f, 0.3f, 3f), 90f);
            yield return new WaitForSeconds(5f);
            foreach (string id in new[] { "", "fuzil_ak", "pistola", "escopeta_pump", "machado", "agua" })
            {
                yield return Hold(player, id);
                yield return new WaitForSeconds(1.4f);
                if (id != "fuzil_ak") continue;
                DebugCheats.Give(player, "municao_762", 90);
                GameInput.SimulatePress(GameButton.Reload);
                yield return new WaitForSeconds(3.2f);
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(2.6f);
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(0.8f);
            }
            yield return Hold(player, "");
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(3.4f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1f);
            foreach (string id in new[] { "camiseta", "calca_cargo", "colete_tatico", "mochila_militar", "capacete", "mascara_gas", "fuzil_ak" }) DebugCheats.Give(player, id, 1);
            yield return null;
            for (int i = 0; i < 3; i++)
            {
                pilot.EquipAll(player);
                yield return new WaitForSeconds(0.8f);
            }
            yield return new WaitForSeconds(1.5f);
            player.inventory.RequestSelectRpc(1);
            yield return new WaitForSeconds(2.5f);
            player.inventory.ServerSetHeldData(0);
            DebugCheats.Give(player, "municao_762", 60);
            GameInput.SimulatePress(GameButton.Reload);
            yield return new WaitForSeconds(3f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(3.4f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1f);
        }
    }
}
