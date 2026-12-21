using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(1000)]
    public class WeaponNetClient : MonoBehaviour
    {
        void Start() => StartCoroutine(AutoPilot5W.ClientScript());

        void Update() => AutoPilot5W.TickClient();
    }

    public static partial class AutoPilot5W
    {
        const float netHeight = 260f;
        const float strafeWidth = 7f;

        static bool scripted;
        static Vector3 trackedLast;
        static Vector3 trackedVelocity;

        static void RegisterClient()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-w5Net") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var holder = new GameObject("WeaponNetClient");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<WeaponNetClient>();
        }

        static AimPlate NetPlate(Vector3 feet) => AimPlate.Create("Alvo", feet + new Vector3(0f, 0f, 60.1f), new Vector3(30f, 30f, 0.2f), new Color(0.85f, 0.82f, 0.74f, 1f));

        static IEnumerator Hand(PlayerAgent guest, string gun, params string[] mods)
        {
            guest.inventory.ServerClear();
            yield return null;
            foreach (string mod in mods) DebugCheats.Give(guest, mod, 1);
            DebugCheats.Give(guest, gun, 1);
            WeaponDefinition weapon = Game.items.Find(gun).weapon;
            if (weapon.ammoItem != null) DebugCheats.Give(guest, weapon.ammoItem.id, 180);
            yield return new WaitForSeconds(2f);
            guest.inventory.ServerSelect(0);
            guest.inventory.ServerSelect(1);
            yield return new WaitForSeconds(1f);
        }

        static IEnumerator NetTest(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 70f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            if (Game.players.Count < 2)
            {
                Expect(false, "cliente nunca entrou");
                yield break;
            }
            PlayerAgent guest = null;
            Listen(player);
            yield return new WaitForSeconds(4f);
            Vector3 feet = BuildRange(null, 100f, netHeight);
            AimPlate plate = NetPlate(feet);
            player.vitals.baseMaxHealth = 2000f;
            player.vitals.spawnProtection = 0f;
            player.vitals.ServerHeal(5000f);
            Game.world.SetPvp(true);
            player.ServerTeleport(feet + new Vector3(12f, 0.1f, 0f), 0f);
            float settled = 0f;
            limit = Time.time + 80f;
            while (settled < 4f && Time.time < limit)
            {
                guest = Other(player);
                bool there = guest != null && Vector3.Distance(guest.transform.position, feet) < 3f;
                settled = there ? settled + 0.5f : 0f;
                if (!there && guest != null) guest.ServerTeleport(feet + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.5f);
            }
            if (guest == null)
            {
                Expect(false, "visitante saiu antes do teste");
                yield break;
            }
            guest.vitals.baseMaxHealth = 2000f;
            guest.vitals.spawnProtection = 0f;
            guest.vitals.ServerHeal(5000f);
            pilot.Note($"visitante na pista: {Vector3.Distance(guest.transform.position, feet):0.0} m do ponto, latencia {player.NetworkManager.NetworkConfig.NetworkTransport.GetCurrentRtt(guest.OwnerClientId)} ms");
            Steady(Game.items.Find("fuzil_m4").weapon);
            yield return Hand(guest, "fuzil_m4");
            plate.Clear();
            int seen = 0;
            float until = Time.time + 14f;
            while (Time.time < until && seen < 10)
            {
                if (plate.hits > seen)
                {
                    seen = plate.hits;
                    Debug.Log($"[W5] impacto {seen} {plate.point.x:0.0000} {plate.point.y:0.0000} {plate.point.z:0.0000}");
                }
                yield return null;
            }
            Expect(seen >= 8, $"tiros do cliente resolvidos no servidor contra a placa: {seen}");
            Object.Destroy(plate.gameObject);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 200; i++)
            {
                Game.projectiles.BeginRewind(player.NetworkManager.ServerTime.Time - 0.12, guest.transform);
                Game.projectiles.EndRewind();
            }
            pilot.Note($"custo de voltar o mundo no tempo: {watch.Elapsed.TotalMilliseconds / 200.0:0.000} ms com {Game.enemies.aliveCount} inimigos");
            foreach (bool compensated in new[] { true, false, true })
            {
                Game.projectiles.rewindEnabled = compensated;
                yield return Weave(player, guest, feet, 16f, compensated ? "com compensacao" : "sem compensacao");
            }
            Game.projectiles.rewindEnabled = true;
            wantMove = Vector2.zero;
            yield return Hand(guest, "awp");
            int cycles = 0;
            bool cycling = false;
            until = Time.time + 8f;
            player.ServerTeleport(feet + new Vector3(0f, 0.1f, 40f), 180f);
            while (Time.time < until)
            {
                if (guest.weapon.isCyclingBolt && !cycling) cycles++;
                cycling = guest.weapon.isCyclingBolt;
                if (guest.weapon.boltProgress01 > 0.4f && pilot.Once("w5GuestBolt")) Portrait(guest, "rede_ferrolho", new Vector3(1.55f, 0.35f, 0.9f), 40f);
                yield return null;
            }
            Expect(!CombatLibrary.canRender || cycles >= 3, $"anfitriao ve o visitante puxar o ferrolho da AWP: {cycles} ciclos em 8 s");
            player.vitals.ServerHeal(5000f);
            yield return Hand(guest, "megabuster");
            float before = player.vitals.health.Value;
            float biggest = 0f;
            bool charging = false;
            until = Time.time + 9f;
            while (Time.time < until)
            {
                float now = player.vitals.health.Value;
                biggest = Mathf.Max(biggest, before - now);
                before = now;
                charging |= guest.weapon.showsCharge;
                if (guest.weapon.showsCharge && until - Time.time < 5f && pilot.Once("w5GuestCharge" + Mathf.FloorToInt((until - Time.time) * 2f))) Portrait(guest, "rede_carga_" + Mathf.FloorToInt((until - Time.time) * 2f), new Vector3(1.55f, 0.35f, 1.6f), 44f);
                yield return null;
            }
            Expect(charging && biggest > 30f && biggest < 42f, $"Megabuster do visitante: carga visivel para o anfitriao={charging}, maior golpe em PvP {biggest:0.0}");
            yield return ChainOnGuest(player, guest, feet);
        }

        static IEnumerator Weave(PlayerAgent player, PlayerAgent guest, Vector3 feet, float seconds, string label)
        {
            Vector3 middle = feet + new Vector3(0f, 0.1f, 42f);
            player.ServerTeleport(middle, 0f);
            yield return new WaitForSeconds(1.2f);
            float until = Time.time + seconds;
            float side = 1f;
            float last = player.vitals.health.Value;
            int hits = 0;
            int fired = 0;
            int magazine = guest.inventory.heldStack.data;
            float travelled = 0f;
            Vector3 before = player.transform.position;
            while (Time.time < until)
            {
                float offset = player.transform.position.x - middle.x;
                if (offset > strafeWidth) side = -1f;
                if (offset < -strafeWidth) side = 1f;
                wantMove = new Vector2(side, 0f);
                float now = player.vitals.health.Value;
                if (now < last - 2f) hits += Mathf.Max(1, Mathf.RoundToInt((last - now) / 14.5f));
                last = now;
                if (now < 900f)
                {
                    player.vitals.ServerHeal(5000f);
                    last = player.vitals.health.Value;
                }
                int left = guest.inventory.heldStack.data;
                if (left < magazine) fired += magazine - left;
                magazine = left;
                travelled += Vector3.Distance(before, player.transform.position);
                before = player.transform.position;
                yield return null;
            }
            wantMove = Vector2.zero;
            pilot.Note($"M4 do visitante a 42 m contra o anfitriao correndo de lado a {travelled / seconds:0.0} m/s, {label}: {hits}/{fired} acertos");
        }

        static IEnumerator ChainOnGuest(PlayerAgent player, PlayerAgent guest, Vector3 feet)
        {
            guest.inventory.ServerClear();
            guest.ServerTeleport(feet + new Vector3(3f, 0.1f, 20f), 180f);
            player.ServerTeleport(feet + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(2f);
            AimPlate bait = Target(feet, 0f, 18f);
            Restore(Game.items.Find("fuzil_m4").weapon, new Handling { hip = 0f, ads = 0f, rate = 5f, reload = 1f, magazine = 30, pattern = new[] { Vector2.zero } });
            yield return Equip(player, "fuzil_m4", "mod_bala_eletrica");
            foreach (bool hostile in new[] { true, false })
            {
                Game.world.SetPvp(hostile);
                guest.vitals.ServerHeal(5000f);
                wantAim = true;
                yield return Face(player, bait.transform.position, 1f);
                bait.Clear();
                float before = guest.vitals.health.Value;
                for (int i = 0; i < 4; i++)
                {
                    yield return Trigger(player);
                    yield return new WaitForSeconds(0.25f);
                }
                yield return new WaitForSeconds(0.3f);
                float lost = before - guest.vitals.health.Value;
                Expect(bait.hits >= 4 && (hostile ? lost > 10f : lost < 0.5f), $"choque salta para o outro jogador com PvP {(hostile ? "ligado" : "desligado")}: isca {bait.hits} impactos, visitante perdeu {lost:0.0}");
            }
            yield return new WaitForSeconds(1f);
        }

        public static void TickClient()
        {
            if (scripted && Game.session != null && Game.session.state != SessionState.InGame)
            {
                Application.Quit();
                return;
            }
            GameInput.simulatedAim = wantAim;
            GameInput.simulatedFire = wantFire;
            GameInput.simulatedMove = Vector2.zero;
            if (UiFocus.gameplayBlocked && Game.ui != null && Game.worldReady) Game.ui.CloseAll();
        }

        static PlayerAgent Other(PlayerAgent player)
        {
            if (!player.IsServer) return Game.FindPlayer(Unity.Netcode.NetworkManager.ServerClientId);
            for (int i = Game.players.Count - 1; i >= 0; i--) if (Game.players[i] != null && Game.players[i] != player && Game.players[i].IsSpawned) return Game.players[i];
            return null;
        }

        public static IEnumerator ClientScript()
        {
            while (Game.localPlayer == null || !Game.worldReady || !Game.localPlayer.IsSpawned || Game.localPlayer.transform.position.y < netHeight - 20f) yield return null;
            PlayerAgent player = Game.localPlayer;
            var autopilot = Object.FindAnyObjectByType<AutoPilot>();
            if (autopilot != null) autopilot.enabled = false;
            scripted = true;
            GameSettings.thirdPerson = false;
            player.cameraRig.SetThirdPerson(false);
            Vector3 feet = BuildRange(null, 100f, netHeight);
            AimPlate plate = NetPlate(feet);
            Listen(player);
            Steady(Game.items.Find("fuzil_m4").weapon);
            float slowest = 1f;
            int count = 0;
            onShot = () =>
            {
                if (plate == null || player.weapon.heldItem == null || player.weapon.heldItem.id != "fuzil_m4") return;
                Aim aim = VisibleAim(player);
                count++;
                Debug.Log($"[W5] tiro {count} {aim.eye.x:0.0000} {aim.eye.y:0.0000} {aim.eye.z:0.0000} {aim.sight.x:0.000000} {aim.sight.y:0.000000} {aim.sight.z:0.000000}");
            };
            float nextShot = 0f;
            while (player != null && player.IsSpawned)
            {
                PlayerAgent host = Other(player);
                string held = player.weapon.heldItem != null ? player.weapon.heldItem.id : string.Empty;
                slowest = Mathf.Min(slowest, player.motor.slowMultiplier);
                if (player.motor.slowMultiplier < 1f && Time.time > nextShot)
                {
                    nextShot = Time.time + 0.4f;
                    Debug.Log($"[W5] lento {player.motor.slowMultiplier:0.00}");
                }
                bool still = host == null || host.transform.position.z < feet.z + 20f;
                if (held.Length == 0 || host == null)
                {
                    wantAim = false;
                    wantFire = false;
                    yield return null;
                    continue;
                }
                wantAim = true;
                if (still && held == "fuzil_m4")
                {
                    yield return Face(player, feet + new Vector3(0f, 1.9f, 60f), 0.9f);
                    if (count < 10) yield return Trigger(player, 0.6f);
                    continue;
                }
                if (plate != null)
                {
                    Destroy(plate.gameObject);
                    plate = null;
                }
                Vector3 chest = host.transform.position + Vector3.up * 0.95f;
                Vector3 velocity = (chest - trackedLast) / Mathf.Max(0.001f, Time.deltaTime);
                trackedLast = chest;
                trackedVelocity = Vector3.Lerp(trackedVelocity, Vector3.ClampMagnitude(velocity, 12f), 1f - Mathf.Exp(-16f * Time.deltaTime));
                float speed = Mathf.Max(20f, player.weapon.heldWeapon.projectileSpeed);
                float flight = player.weapon.heldWeapon.hitscan ? 0f : Vector3.Distance(player.eyePosition, chest) / speed;
                Vector3 direction = (chest + trackedVelocity * flight - player.eyePosition).normalized;
                float yaw = Mathf.DeltaAngle(player.motor.yaw, Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg);
                float pitch = Mathf.DeltaAngle(-Mathf.Asin(direction.y) * Mathf.Rad2Deg, player.motor.pitch);
                player.motor.AddRecoil(pitch, yaw);
                bool ready = Mathf.Abs(yaw) < 0.6f && Mathf.Abs(pitch) < 0.6f && player.weapon.aimBlend >= 1f;
                if (held == "megabuster")
                {
                    float beat = Mathf.Repeat(Time.time, 2.6f);
                    wantFire = beat < 1.7f;
                    if (beat > 0.1f && beat < 0.2f) GameInput.simulatedFireFrame = Time.frameCount;
                }
                else
                {
                    wantFire = false;
                    if (ready && Time.time > nextShot)
                    {
                        nextShot = Time.time + (held == "awp" ? 0.4f : 0.3f);
                        Press(player);
                    }
                }
                yield return null;
            }
        }

        static void Destroy(GameObject target) => Object.Destroy(target);
    }
}
