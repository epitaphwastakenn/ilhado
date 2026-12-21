using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilotC
    {
        static readonly float[] punchOffsets = { 0.03f, 0.07f, 0.1f, 0.13f, 0.16f, 0.2f, 0.26f, 0.34f };
        static readonly float[] droneOffsets = { 0.06f, 0.13f, 0.2f };
        static readonly List<Enemy> spawned = new List<Enemy>();
        static string punchLabel;
        static int punchExpected = -1;
        static float punchStart = -1f;
        static float punchRequested = -1f;
        static bool punchDrone;
        static int punchShots;
        static float alternateStart = -1f;
        static int alternateShots;
        static int lastSide = -1;
        static int alternateSwitches;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            spawned.Clear();
            target = null;
            targetHealth = 0f;
            perfTotals[0] = perfTotals[1] = 0f;
            perfFrames[0] = perfFrames[1] = 0;
            perfWindowStart = -1f;
            perfWindow = -1;
            punchLabel = null;
            punchExpected = -1;
            punchStart = -1f;
            punchRequested = -1f;
            punchDrone = false;
            punchShots = 0;
            alternateStart = -1f;
            alternateShots = 0;
            lastSide = -1;
            alternateSwitches = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("charShots", RunShots);
            AutoPilot.RegisterMode("charSync", RunSync);
            AutoPilot.RegisterMode("charPerf", RunPerf);
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-charSync") < 0) return;
            var watcher = new GameObject("[PunchWatcher]");
            Object.DontDestroyOnLoad(watcher);
            watcher.AddComponent<PunchWatcher>();
        }

        static void RunShots(AutoPilot pilot, PlayerAgent player, float t)
        {
            WeaponController weapon = player.weapon;
            if (weapon == null || player.cameraRig == null) return;
            TrackPunch(pilot, player);
            if (t > 1f && pilot.Once("firstPerson") && player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            if (t > 1.5f && pilot.Once("items")) Items(player);
            if (t > 3f && pilot.Once("empty")) player.inventory.RequestSelectRpc(0);
            if (t > 4f && pilot.Once("idleShot")) pilot.Shot("c00_fp_maos_vazias");
            if (t > 5f && pilot.Once("punchLeft")) RequestPunch("c01_m1", 0, t, false);
            if (punchExpected == 0 && punchStart < 0f && t - punchRequested < 0.12f) GameInput.simulatedFire = true;
            if (t > 7f && pilot.Once("punchRight")) RequestPunch("c02_m2", 1, t, false);
            GameInput.simulatedAim = punchExpected == 1 && punchStart < 0f && t - punchRequested < 0.15f || t > 9f && t < 10.6f;
            if (t > 9f && t < 10.6f)
            {
                GameInput.simulatedFire = true;
                Alternate(pilot, weapon, t);
            }
            if (t > 10.8f && pilot.Once("alternateNote")) pilot.Note($"alternancia: trocas de mao={alternateSwitches}");
            if (t > 11.2f && pilot.Once("jacket"))
            {
                DebugCheats.Give(player, "jaqueta", 1);
                pilot.EquipAll(player);
            }
            if (t > 12.8f && pilot.Once("sleeveLeft")) RequestPunch("c04_manga_m1", 0, t, false);
            if (punchExpected == 0 && punchStart < 0f && t - punchRequested < 0.12f && t > 12.8f) GameInput.simulatedFire = true;
            if (t > 14.2f && pilot.Once("thirdPerson")) GameInput.SimulatePress(GameButton.Perspective);
            if (t > 15.5f && pilot.Once("drone3p")) Drone(pilot, player, "c10_3p_frente", 0f, 2.4f);
            if (t > 16f && pilot.Once("punchLeft3p")) RequestPunch("c11_3p_m1", 0, t, true);
            if (punchExpected == 0 && punchStart < 0f && t - punchRequested < 0.12f && t > 16f) GameInput.simulatedFire = true;
            if (t > 17.5f && pilot.Once("punchRight3p")) RequestPunch("c12_3p_m2", 1, t, true);
            if (t > 17.5f && t < 17.65f) GameInput.simulatedAim = true;
            if (t > 19f && pilot.Once("kit"))
            {
                pilot.GiveKit(player);
                DebugCheats.Give(player, "bermuda", 1);
            }
            if (t > 20f && pilot.Once("equip")) pilot.EquipAll(player);
            if (t > 22f && pilot.Once("kitShots"))
            {
                Drone(pilot, player, "c13_3p_kit_frente", 0f, 2.3f);
                Drone(pilot, player, "c13_3p_kit_lado", 90f, 2.3f);
                Drone(pilot, player, "c13_3p_kit_costas", 180f, 2.3f);
                Drone(pilot, player, "c13_3p_kit_tres_quartos", -35f, 2.1f);
            }
            if (t > 22.5f && pilot.Once("gun")) GameInput.SimulatePress(GameButton.Hotbar1);
            if (t > 24f && pilot.Once("gunDrone")) Drone(pilot, player, "c14_3p_fuzil", -30f, 2.3f);
            if (t > 24.5f && pilot.Once("firstPersonAgain")) GameInput.SimulatePress(GameButton.Perspective);
            if (t > 26f && pilot.Once("gunShot")) pilot.Shot("c20_fp_fuzil");
            if (t > 26.5f && t < 28f) GameInput.simulatedAim = true;
            if (t > 27.6f && pilot.Once("adsShot")) pilot.Shot("c21_fp_fuzil_mira");
            if (t > 28.2f && pilot.Once("pistol")) GameInput.SimulatePress(GameButton.Hotbar2);
            if (t > 29.5f && pilot.Once("pistolShot")) pilot.Shot("c22_fp_pistola");
            if (t > 30f && pilot.Once("bindItems")) BindItems(player);
            if (t > 35f && pilot.Once("selectAxe")) player.inventory.RequestSelectRpc(8);
            if (t > 36.4f && pilot.Once("axeShot")) pilot.Shot("c26_fp_machado");
            if (t > 36.6f && pilot.Once("hitHands")) player.inventory.RequestSelectRpc(0);
            if (t > 36.7f && pilot.Once("hitLevel")) player.motor.AddRecoil(player.motor.pitch, 0f);
            if (t > 36.8f && pilot.Once("hitTarget")) SpawnTarget(pilot, player);
            if (t > 37.6f && pilot.Once("hitPunch")) RequestPunch("c27_acerto_m1", 0, t, false);
            if (punchExpected == 0 && punchStart < 0f && t - punchRequested < 0.12f && t > 37.6f) GameInput.simulatedFire = true;
            if (t > 38.6f && pilot.Once("hitNote")) TargetNote(pilot);
            if (t > 39f && pilot.Once("enemies")) SpawnEnemies(pilot, player);
            if (t > 41.5f && pilot.Once("enemyShots")) EnemyShots(pilot, player);
            if (t > 43f && pilot.Once("trader")) pilot.TeleportNear(player, PoiKind.Trader, 3f);
            if (t > 45.5f && pilot.Once("traderShot")) TraderShots(pilot);
            if (t > 46.5f && pilot.Once("inventory")) Game.ui.OpenInventory();
            if (t > 48f && pilot.Once("inventoryShot")) pilot.Shot("c32_inventario");
            if (t > 48.5f && pilot.Once("closeInventory")) Game.ui.CloseAll();
            if (t > 49.5f && pilot.Once("thirdPersonEnd")) GameInput.SimulatePress(GameButton.Perspective);
            if (t > 50.5f && t < 52.1f) GameInput.simulatedMove = Vector2.up;
            if (t > 51.6f && pilot.Once("walkShot")) Drone(pilot, player, "c40_andando", 80f, 2.6f);
            GameInput.simulatedCrouch = t > 52.5f && t < 54.5f;
            if (t > 53.9f && pilot.Once("crouchShot")) Drone(pilot, player, "c41_agachado", -40f, 2.5f);
            if (t > 55f && pilot.Once("lookDown")) player.motor.AddRecoil(-60f, 0f);
            if (t > 56.1f && pilot.Once("lookDownShot")) Drone(pilot, player, "c42_olhando_baixo", 60f, 2.2f);
            if (t > 56.5f && pilot.Once("lookUp")) player.motor.AddRecoil(60f, 0f);
            if (t > 57f && pilot.Once("die")) Kill(player);
            if (t > 59.1f && pilot.Once("deathShot")) DeathShot(pilot, player);
            if (t > 60f) pilot.Leave();
        }

        static Enemy target;
        static float targetHealth;

        static void SpawnTarget(AutoPilot pilot, PlayerAgent player)
        {
            if (Game.enemies == null) return;
            Transform body = player.transform;
            Vector3 position = body.position + body.forward * 1.35f;
            position.y = Game.terrain != null ? Game.terrain.GetHeight(position.x, position.z) : position.y;
            target = Game.enemies.ServerSpawn("pirata", position, 5f);
            if (target == null) return;
            target.moveSpeed = target.lungeSpeed = target.aggroRange = 0f;
            target.patrolRadius = target.attackRange = target.knockbackScale = 0f;
            targetHealth = target.health.Value;
        }

        static void TargetNote(AutoPilot pilot)
        {
            if (target == null)
            {
                pilot.Note("alvo do soco nao surgiu");
                return;
            }
            pilot.Note($"soco no alvo: vida {targetHealth:F0} -> {target.health.Value:F0}");
        }

        static void Kill(PlayerAgent player)
        {
            if (player.vitals == null) return;
            player.vitals.godMode = false;
            player.vitals.ApplyDamage(new DamageInfo(99999f, player.transform.position, Vector3.down, DamageSource.Debug));
        }

        static void DeathShot(AutoPilot pilot, PlayerAgent player)
        {
            Transform body = player.transform;
            Vector3 position = body.position + body.right * 2.2f + body.forward * 0.6f + Vector3.up * 1.6f;
            pilot.DroneShot("c43_morte", position, body.position + Vector3.up * 0.25f, 50f, 200f);
        }

        static void Items(PlayerAgent player)
        {
            if (player.vitals != null) player.vitals.godMode = true;
            DebugCheats.Give(player, "machado", 1);
        }

        static void BindItems(PlayerAgent player)
        {
            if (Game.items == null || player.inventory == null) return;
            player.inventory.RequestBindHotbarRpc(8, Game.items.IndexOf(Game.items.Find("machado")));
        }

        static void RequestPunch(string label, int side, float t, bool drone)
        {
            punchLabel = label;
            punchExpected = side;
            punchStart = -1f;
            punchRequested = t;
            punchDrone = drone;
            punchShots = 0;
        }

        static void TrackPunch(AutoPilot pilot, PlayerAgent player)
        {
            if (punchLabel == null) return;
            WeaponController weapon = player.weapon;
            float now = Time.time;
            if (punchStart < 0f)
            {
                if (weapon.punchSide == punchExpected && weapon.swingProgress01 > 0f)
                {
                    punchStart = now - weapon.swingProgress01 * weapon.swingDuration * 0.9f;
                    pilot.Note($"{punchLabel}: lado={weapon.punchSide} inicio");
                }
                else if (now - punchRequested > 1.5f)
                {
                    pilot.Note($"{punchLabel}: soco nao comecou");
                    punchLabel = null;
                }
                return;
            }
            float[] offsets = punchDrone ? droneOffsets : punchOffsets;
            if (punchShots >= offsets.Length)
            {
                punchLabel = null;
                return;
            }
            if (now - punchStart < offsets[punchShots]) return;
            string name = $"{punchLabel}_{punchShots}";
            if (punchDrone) Drone(pilot, player, name, punchExpected == 0 ? -70f : 70f, 2.6f);
            else pilot.Shot(name);
            punchShots++;
        }

        static void Alternate(AutoPilot pilot, WeaponController weapon, float t)
        {
            if (alternateStart < 0f) alternateStart = t;
            int side = weapon.swingProgress01 > 0f ? weapon.punchSide : -1;
            if (side >= 0 && side != lastSide)
            {
                if (lastSide >= 0) alternateSwitches++;
                lastSide = side;
            }
            if (t - alternateStart < alternateShots * 0.2f + 0.12f || alternateShots >= 7) return;
            pilot.Shot($"c03_alterna_{alternateShots}");
            alternateShots++;
        }

        static void Drone(AutoPilot pilot, PlayerAgent player, string name, float angle, float distance)
        {
            Transform body = player.transform;
            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * body.forward;
            Vector3 position = body.position + direction * distance + Vector3.up * 1.22f;
            pilot.DroneShot(name, position, body.position + Vector3.up * 0.98f, 46f, 200f);
        }

        static void SpawnEnemies(AutoPilot pilot, PlayerAgent player)
        {
            if (Game.enemies == null) return;
            string[] ids = { "pirata", "cacador", "bandido" };
            Transform body = player.transform;
            for (int i = 0; i < ids.Length; i++)
            {
                Vector3 position = body.position + body.forward * 4.2f + body.right * ((i - 1) * 1.5f);
                position.y = Game.terrain != null ? Game.terrain.GetHeight(position.x, position.z) : position.y;
                Enemy enemy = Game.enemies.ServerSpawn(ids[i], position, 5f);
                if (enemy == null)
                {
                    pilot.Note("inimigo nao surgiu: " + ids[i]);
                    continue;
                }
                enemy.moveSpeed = enemy.lungeSpeed = enemy.aggroRange = 0f;
                enemy.patrolRadius = enemy.attackRange = enemy.knockbackScale = 0f;
                spawned.Add(enemy);
            }
            pilot.Note("humanoides: " + spawned.Count);
        }

        static void EnemyShots(AutoPilot pilot, PlayerAgent player)
        {
            for (int i = 0; i < spawned.Count; i++)
            {
                Enemy enemy = spawned[i];
                if (enemy == null) continue;
                Transform body = enemy.transform;
                Vector3 position = body.position + body.forward * 2.3f + Vector3.up * 1.35f + body.right * 0.6f;
                pilot.DroneShot("c30_inimigo_" + i, position, body.position + Vector3.up * 1f, 42f, 200f);
            }
            Transform view = player.transform;
            pilot.DroneShot("c30_inimigos_grupo", view.position + Vector3.up * 1.7f - view.forward * 0.5f, view.position + view.forward * 4.2f + Vector3.up * 0.95f, 55f, 200f);
        }

        static void TraderShots(AutoPilot pilot)
        {
            Trader trader = Object.FindAnyObjectByType<Trader>();
            if (trader == null)
            {
                pilot.Note("comerciante nao encontrado");
                return;
            }
            Transform body = trader.visual != null ? trader.visual : trader.transform;
            Vector3 position = body.position + body.forward * 2.4f + Vector3.up * 1.45f + body.right * 0.7f;
            pilot.DroneShot("c31_comerciante", position, body.position + Vector3.up * 1.1f, 45f, 200f);
        }

        static readonly float[] perfTotals = new float[2];
        static readonly int[] perfFrames = new int[2];
        static float perfWindowStart = -1f;
        static int perfWindow = -1;

        static void RunPerf(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t > 1f && pilot.Once("perfGod") && player.vitals != null) player.vitals.godMode = true;
            if (t > 1.5f && pilot.Once("perfEmpty")) player.inventory.RequestSelectRpc(0);
            if (t > 2f && pilot.Once("perfSpawn")) SpawnCrowd(pilot, player);
            if (t < 6f || t > 30f)
            {
                if (t > 30f && pilot.Once("perfReport")) PerfReport(pilot);
                if (t > 31f) pilot.Leave();
                return;
            }
            int window = Mathf.FloorToInt((t - 6f) / 2f);
            bool visible = window % 2 == 0;
            if (window != perfWindow)
            {
                perfWindow = window;
                perfWindowStart = t;
                SetCrowdVisible(visible);
            }
            if (t - perfWindowStart < 0.4f) return;
            int index = visible ? 0 : 1;
            perfTotals[index] += Time.unscaledDeltaTime;
            perfFrames[index]++;
        }

        static void SpawnCrowd(AutoPilot pilot, PlayerAgent player)
        {
            if (Game.enemies == null) return;
            string[] ids = { "pirata", "cacador", "bandido" };
            Transform body = player.transform;
            for (int row = 0; row < 4; row++)
            {
                for (int column = 0; column < 6; column++)
                {
                    Vector3 position = body.position + body.forward * (5f + row * 2.2f) + body.right * ((column - 2.5f) * 1.6f);
                    position.y = Game.terrain != null ? Game.terrain.GetHeight(position.x, position.z) : position.y;
                    Enemy enemy = Game.enemies.ServerSpawn(ids[(row * 6 + column) % 3], position, 5f);
                    if (enemy == null) continue;
                    enemy.moveSpeed = enemy.lungeSpeed = enemy.aggroRange = 0f;
                    enemy.patrolRadius = enemy.attackRange = enemy.knockbackScale = 0f;
                    spawned.Add(enemy);
                }
            }
            int renderers = 0;
            int triangles = 0;
            foreach (Enemy enemy in spawned)
            {
                foreach (SkinnedMeshRenderer skin in enemy.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    if (!skin.enabled || skin.sharedMesh == null) continue;
                    renderers++;
                    triangles += skin.sharedMesh.triangles.Length / 3;
                }
            }
            pilot.Note($"multidao: {spawned.Count} humanoides, {renderers} renderers ativos, {triangles} triangulos");
        }

        static void SetCrowdVisible(bool visible)
        {
            foreach (Enemy enemy in spawned)
            {
                if (enemy == null) continue;
                EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
                if (animator != null && animator.visual != null) animator.visual.gameObject.SetActive(visible);
            }
        }

        static void PerfReport(AutoPilot pilot)
        {
            float shown = perfFrames[0] > 0 ? perfTotals[0] / perfFrames[0] * 1000f : 0f;
            float hidden = perfFrames[1] > 0 ? perfTotals[1] / perfFrames[1] * 1000f : 0f;
            pilot.Note($"desempenho: visiveis={shown:F2}ms ({perfFrames[0]} quadros) escondidos={hidden:F2}ms ({perfFrames[1]} quadros) custo={shown - hidden:F2}ms");
        }

        static void RunSync(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t > 1f && pilot.Once("syncKit") && player.vitals != null) player.vitals.godMode = true;
            if (t > 2f && pilot.Once("syncEmpty")) player.inventory.RequestSelectRpc(0);
            bool punching = t > 20f && t < 60f;
            GameInput.simulatedFire = punching && Mathf.Repeat(t, 1.2f) < 0.6f;
            GameInput.simulatedAim = punching && Mathf.Repeat(t, 1.2f) >= 0.6f;
            if (t > 61f && pilot.Once("syncNote")) pilot.Note("socos enviados");
            if (t > 100f) pilot.Leave();
        }

        sealed class PunchWatcher : MonoBehaviour
        {
            readonly List<WeaponController> watched = new List<WeaponController>();
            readonly int[] counts = new int[3];
            float nextScan;
            float nextReport = 10f;

            void Update()
            {
                if (Time.time >= nextScan)
                {
                    nextScan = Time.time + 1f;
                    Scan();
                }
                if (Time.time < nextReport) return;
                nextReport = Time.time + 10f;
                Debug.Log($"[PunchSync] remotos: esquerda={counts[0]} direita={counts[1]} outros={counts[2]} jogadores={watched.Count}");
            }

            void Scan()
            {
                List<PlayerAgent> players = Game.players;
                for (int i = 0; i < players.Count; i++)
                {
                    PlayerAgent player = players[i];
                    if (player == null || player.IsOwner || player.weapon == null || watched.Contains(player.weapon)) continue;
                    watched.Add(player.weapon);
                    player.weapon.actionPlayed += OnAction;
                }
            }

            void OnAction(AvatarAction action)
            {
                if (action == AvatarAction.PunchLeft) counts[0]++;
                else if (action == AvatarAction.PunchRight) counts[1]++;
                else if (action != AvatarAction.Fire) counts[2]++;
            }

            void OnDestroy()
            {
                foreach (WeaponController weapon in watched)
                {
                    if (weapon != null) weapon.actionPlayed -= OnAction;
                }
            }
        }
    }
}
