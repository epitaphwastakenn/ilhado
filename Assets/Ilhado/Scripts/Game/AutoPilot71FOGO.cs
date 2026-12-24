using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot71FOGO
    {
        const int framesPerScene = 12;
        const float frameGap = 0.17f;

        static AutoPilot pilot;
        static PlayerAgent player;
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            pilot = null;
            player = null;
            walker = null;
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            Mode("fogoFotos", Photos);
            Mode("fogoProva", Proof);
            Mode("fogoRede", Shared);
            AutoPilot.ShareMode("fogoRede");
        }

        static void Mode(string flag, System.Func<IEnumerator> run)
        {
            AutoPilot.RegisterMode(flag, (owner, local, t) =>
            {
                if (t <= 2f || !owner.Once(flag)) return;
                pilot = owner;
                player = local;
                owner.StartCoroutine(run());
            });
        }

        static string Option(string name, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, name);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        static void Check(string name, bool ok, string detail)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK " : "FALHA ") + name + ": " + detail);
        }

        static void End()
        {
            pilot.Note("FOGO total OK=" + passed + " FALHA=" + failed);
            pilot.Leave();
        }

        static void Clock(bool night, float phase)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = Unity.Netcode.NetworkManager.Singleton.ServerTime.Time - time;
        }

        static void Calm()
        {
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) if (enemy.IsSpawned) enemy.ServerVanish();
        }

        static IEnumerator Third(bool third)
        {
            if (player.cameraRig.isThirdPerson != third) GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(0.6f);
        }

        internal static void Adopt(AutoPilot owner, PlayerAgent local)
        {
            pilot = owner;
            player = local;
        }

        internal static IEnumerator Hold(string item)
        {
            player.inventory.ServerClear();
            yield return null;
            ItemDefinition definition = Game.items.Find(item);
            player.inventory.ServerAdd(Game.items.Create(item, 1, definition != null && definition.weapon != null ? definition.weapon.magazineSize : 0, 0));
            yield return new WaitForSeconds(0.2f);
            player.inventory.ServerSelect(1);
            yield return new WaitForSeconds(0.4f);
            if (player.weapon.heldItem == null) player.inventory.ServerSelect(0);
            yield return new WaitForSeconds(1f);
        }

        static void Light(float seconds) => Fire.ServerIgniteTarget(player.vitals, 5f, seconds, DamageInfo.noClient);

        static IEnumerator Out()
        {
            FireSystem.instance.ServerExtinguishAll();
            yield return new WaitForSeconds(1.6f);
        }

        static IEnumerator Film(string name)
        {
            float begin = Time.time;
            for (int i = 0; i < framesPerScene; i++)
            {
                while (Time.time - begin < 0.12f + i * frameGap) yield return null;
                pilot.Shot($"{name}_{i:00}");
                yield return null;
            }
            pilot.Note($"{name}: {framesPerScene} quadros em {Time.time - begin:0.0} s");
        }

        internal static bool Room(out Vector3 position, out float yaw)
        {
            position = Vector3.zero;
            yaw = 0f;
            float best = 0f;
            foreach (PoiLootRoom room in Game.pois.lootRooms)
            {
                if (room.outdoor || room.half.x < 1.8f || room.half.y < 1.8f || !WeatherSystem.Covered(room.center + Vector3.up * 1.6f)) continue;
                float score = Mathf.Min(room.half.x, 4f) * Mathf.Min(room.half.y, 4f);
                if (score <= best) continue;
                best = score;
                position = room.center + Vector3.up * 0.1f;
                yaw = room.half.x > room.half.y ? 90f : 0f;
            }
            return best > 0f;
        }

        internal static Vector3 Field(out float yaw)
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 best = player.transform.position;
            yaw = 0f;
            float bestScore = float.MaxValue;
            for (int i = 0; i < 260; i++)
            {
                float angle = i * 2.399963f;
                float distance = terrain.islandRadius * (0.2f + 0.5f * (i / 260f));
                var spot = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                spot.y = terrain.SurfaceHeight(spot.x, spot.z);
                if (spot.y < terrain.WaterLevelAt(spot.x, spot.z) + 2f || Game.pois.IsInsidePoi(spot, 12f)) continue;
                for (int k = 0; k < 8; k++)
                {
                    Vector3 way = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward;
                    float score = 0f;
                    for (int s = 1; s <= 8; s++)
                    {
                        Vector3 next = spot + way * s * 4f;
                        score += Mathf.Abs(terrain.SurfaceHeight(next.x, next.z) - spot.y);
                    }
                    if (Physics.SphereCast(spot + Vector3.up * 1.4f, 0.5f, way, out RaycastHit hit, 26f, Layers.groundMask, QueryTriggerInteraction.Ignore)) score += 26f - hit.distance;
                    if (score >= bestScore) continue;
                    bestScore = score;
                    best = spot;
                    yaw = k * 45f;
                }
            }
            return best;
        }

        [DefaultExecutionOrder(-60)]
        sealed class Walker : MonoBehaviour
        {
            public Vector2 move;

            void Update() => GameInput.simulatedMove = move;
        }

        static Walker walker;

        internal static void Walk(bool on, bool sprint = true)
        {
            if (walker == null) walker = new GameObject("[FogoAnda]").AddComponent<Walker>();
            walker.move = on ? Vector2.up : Vector2.zero;
            GameInput.simulatedSprint = on && sprint;
        }

        internal static void Aim(float yaw, float pitch = 3f) => player.motor.Face(yaw, pitch);

        static void Around(string name, float turn, float height, float distance)
        {
            Vector3 middle = player.transform.position + Vector3.up * height;
            Vector3 eye = middle + Quaternion.Euler(0f, player.transform.eulerAngles.y + turn, 0f) * Vector3.forward * distance + Vector3.up * 0.5f;
            pilot.DroneShot(name, eye, middle, 50f, 500f);
        }

        static HudBurn screen => Game.ui.hud.burn;

        static FireView view => FireView.current;

        static IEnumerator Proof()
        {
            while (GroundLoot.instance == null || !GroundLoot.instance.isPopulated) yield return null;
            Calm();
            player.vitals.godMode = true;
            Clock(false, 0.4f);
            Vector3 field = Field(out float yaw);
            player.motor.Teleport(field, yaw);
            yield return Third(false);
            yield return Hold("fuzil_m4");
            yield return new WaitForSeconds(1f);
            Check("parado nao custa nada", !screen.isLayerShown && !screen.isPanelShown && view.selfPower <= 0f && view.handFlames == 0, $"camada {screen.isLayerShown}, painel {screen.isPanelShown}, forca {view.selfPower:0.00}");
            Light(8f);
            yield return new WaitForSeconds(0.7f);
            Check("acende na hora", screen.isLayerShown && screen.isPanelShown && view.selfPower > 0.9f && view.selfEyes01 > 0.9f, $"forca {view.selfPower:0.00}, labaredas nas maos {view.handFlames}");
            Check("diz como apagar", screen.adviceText.Contains(GameInput.KeyLabel(GameButton.Prone)), screen.titleText + " | " + screen.adviceText);
            yield return Third(true);
            yield return new WaitForSeconds(0.4f);
            Check("terceira pessoa sem labaredas na tela", view.selfEyes01 <= 0f && screen.isLayerShown, $"olhos {view.selfEyes01:0.00}");
            yield return Third(false);
            float before = view.selfRemaining;
            float since = Time.time;
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.6f);
            Walk(true, false);
            yield return new WaitForSeconds(0.5f);
            string rolling = screen.titleText;
            float burned = 0f;
            while (view.isSelfBurning && burned < 9f)
            {
                burned += Time.deltaTime;
                yield return null;
            }
            float took = Time.time - since;
            Walk(false);
            Check("rolar apaga antes", took < before - 1.5f && rolling.StartsWith("APAGANDO"), $"faltavam {before:0.0} s, apagou em {took:0.0} s, titulo '{rolling}'");
            yield return new WaitForSeconds(1.4f);
            Check("some por completo", !screen.isLayerShown && !screen.isPanelShown && view.selfPower <= 0f && view.handFlames == 0, $"camada {screen.isLayerShown}, painel {screen.isPanelShown}, maos {view.handFlames}");
            GameInput.SimulatePress(GameButton.Prone);
            player.vitals.godMode = false;
            yield return new WaitForSeconds(1f);
            End();
        }

        static IEnumerator Shared()
        {
            if (Game.isServer)
            {
                PlayerAgent guest = null;
                for (float left = 150f; left > 0f && guest == null; left -= 0.5f)
                {
                    foreach (PlayerAgent agent in Game.players) if (agent != player && agent.isIdentified) guest = agent;
                    yield return new WaitForSeconds(0.5f);
                }
                Check("convidado entrou", guest != null, guest != null ? "sim" : "nao");
                if (guest != null)
                {
                    Calm();
                    player.vitals.godMode = true;
                    guest.vitals.godMode = true;
                    Clock(false, 0.4f);
                    Vector3 field = Field(out float yaw);
                    guest.ServerTeleport(field, yaw);
                    player.motor.Teleport(field + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 5f, yaw + 180f);
                    yield return new WaitForSeconds(5f);
                    Fire.ServerIgniteTarget(guest.vitals, 5f, 8f, DamageInfo.noClient);
                    yield return new WaitForSeconds(2f);
                    yield return new WaitForEndOfFrame();
                    pilot.DroneShot("amigo_queimando", player.eyePosition, guest.transform.position + Vector3.up * 0.9f, 60f, 500f);
                    yield return new WaitForSeconds(8f);
                }
                End();
                yield break;
            }
            for (float until = Time.time + 80f; Time.time < until && (view == null || view.selfPower < 0.9f);) yield return null;
            yield return new WaitForSeconds(0.5f);
            Check("convidado ve o proprio fogo", view != null && view.selfPower > 0.9f && screen.isLayerShown && screen.isPanelShown, $"forca {(view != null ? view.selfPower : -1f):0.00}, falta {(view != null ? view.selfRemaining : -1f):0.0} s, {screen.adviceText}");
            pilot.Shot("fogo");
            for (float until = Time.time + 14f; Time.time < until && view != null && (view.isSelfBurning || screen.isLayerShown);) yield return null;
            Check("apaga no convidado", view != null && !view.isSelfBurning && !screen.isLayerShown, "forca " + (view != null ? view.selfPower : -1f).ToString("0.00"));
            pilot.Note("FOGO total OK=" + passed + " FALHA=" + failed);
        }

        static IEnumerator Photos()
        {
            while (GroundLoot.instance == null || !GroundLoot.instance.isPopulated) yield return null;
            Calm();
            player.vitals.godMode = true;
            var scenes = new HashSet<string>(Option("-fogoCenas", "dia,noite,dentro,mira,correndo,carro,terceira,rolando").Split(','));
            Vector3 field = Field(out float yaw);
            yield return Third(false);
            if (scenes.Contains("dia"))
            {
                Clock(false, 0.4f);
                player.motor.Teleport(field, yaw);
                yield return Hold("fuzil_m4");
                yield return new WaitForSeconds(2f);
                Aim(yaw);
                pilot.Shot("a_dia_antes");
                yield return null;
                Light(8f);
                yield return Film("a_dia");
                yield return new WaitForSeconds(1.5f);
                pilot.Shot("a_dia_auge");
                yield return Out();
            }
            if (scenes.Contains("correndo"))
            {
                Clock(false, 0.4f);
                player.motor.Teleport(field, yaw);
                yield return Hold("fuzil_m4");
                Aim(yaw);
                Light(8f);
                yield return new WaitForSeconds(1f);
                Walk(true);
                yield return Film("e_correndo");
                Walk(false);
                yield return Out();
            }
            if (scenes.Contains("mira"))
            {
                Clock(false, 0.4f);
                player.motor.Teleport(field, yaw);
                yield return Hold("rifle_caca");
                Aim(yaw, 0f);
                GameInput.simulatedAim = true;
                yield return new WaitForSeconds(1.2f);
                Light(8f);
                yield return Film("d_mira");
                GameInput.simulatedAim = false;
                yield return Out();
            }
            if (scenes.Contains("carro"))
            {
                Clock(false, 0.4f);
                player.motor.Teleport(field, yaw);
                yield return new WaitForSeconds(0.5f);
                Vehicle car = Object.FindAnyObjectByType<VehicleSystem>().ServerSpawnAdmin("carro", player.transform);
                yield return new WaitForSeconds(1.5f);
                if (car != null) player.seat.ServerEnter(car, 0);
                yield return new WaitForSeconds(1.5f);
                Light(8f);
                yield return new WaitForSeconds(1f);
                pilot.Shot("f_carro_fora");
                yield return Third(false);
                Aim(car != null ? car.transform.eulerAngles.y : yaw);
                yield return Film("f_carro");
                yield return Out();
                if (car != null) car.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(1f);
                yield return Third(false);
            }
            if (scenes.Contains("dentro") && Room(out Vector3 inside, out float turn))
            {
                Clock(false, 0.4f);
                player.motor.Teleport(inside, turn);
                yield return Hold("fuzil_m4");
                yield return new WaitForSeconds(3f);
                Aim(turn);
                Light(8f);
                yield return Film("c_dentro");
                yield return Out();
            }
            if (scenes.Contains("noite"))
            {
                Clock(true, 0.45f);
                player.motor.Teleport(field, yaw);
                yield return Hold("pistola_9mm");
                yield return new WaitForSeconds(4f);
                Aim(yaw);
                pilot.Shot("b_noite_antes");
                yield return null;
                Light(8f);
                yield return Film("b_noite");
                yield return Out();
            }
            if (scenes.Contains("terceira"))
            {
                Clock(false, 0.4f);
                player.motor.Teleport(field, yaw);
                yield return Hold("fuzil_m4");
                yield return Third(true);
                yield return new WaitForSeconds(1.5f);
                Aim(yaw, 8f);
                Light(14f);
                yield return new WaitForSeconds(1.6f);
                yield return new WaitForEndOfFrame();
                pilot.Shot("g_terceira_0");
                Around("g_corpo_frente", 25f, 0.9f, 3.2f);
                Around("g_corpo_lado", 95f, 0.9f, 3.2f);
                Walk(true);
                yield return new WaitForSeconds(1.2f);
                yield return new WaitForEndOfFrame();
                pilot.Shot("g_terceira_1_correndo");
                Around("g_corpo_correndo", 90f, 0.9f, 4.2f);
                Walk(false);
                yield return new WaitForSeconds(0.8f);
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(1.2f);
                Light(8f);
                yield return new WaitForSeconds(0.8f);
                pilot.Shot("g_terceira_2_deitado");
                Around("g_corpo_deitado", 70f, 0.4f, 3f);
                yield return Out();
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(1f);
                yield return Third(false);
            }
            if (scenes.Contains("rolando"))
            {
                Clock(false, 0.4f);
                player.motor.Teleport(field, yaw);
                yield return Hold("fuzil_m4");
                Aim(yaw);
                Light(10f);
                yield return new WaitForSeconds(1.2f);
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(0.9f);
                pilot.Shot("h_deitado_parado");
                Walk(true, false);
                float begin = Time.time;
                for (int i = 0; i < 6 && Time.time - begin < 5f; i++)
                {
                    yield return new WaitForSeconds(0.3f);
                    pilot.Shot($"h_rolando_{i}");
                    yield return null;
                }
                Walk(false);
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(1f);
            }
            player.vitals.godMode = false;
            End();
        }
    }
}
