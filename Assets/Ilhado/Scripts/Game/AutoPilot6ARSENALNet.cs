using System.Collections;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(1000)]
    public class ArsenalNetClient : MonoBehaviour
    {
        void Start() => StartCoroutine(AutoPilot5W.ArsenalClientScript());

        void Update() => AutoPilot5W.TickClient();
    }

    public static partial class AutoPilot5W
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterArsenalNet()
        {
            AutoPilot.RegisterMode("a6Rede", (pilot, player, t) => Drive(pilot, player, t, ArsenalNetTest));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-a6Rede") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var holder = new GameObject("ArsenalNetClient");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<ArsenalNetClient>();
        }

        static IEnumerator ArsenalNetTest(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 200f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            Vector3 feet = BuildRange(null, 100f, netHeight);
            AimPlate plate = AimPlate.Create("Alvo", feet + new Vector3(0f, 1.6f, 9f), new Vector3(4f, 4f, 0.3f), new Color(0.7f, 0.66f, 0.6f, 1f));
            player.vitals.godMode = true;
            player.ServerTeleport(feet + new Vector3(3.4f, 0.1f, 3f), -120f);
            float settled = 0f;
            PlayerAgent guest = null;
            limit = Time.time + 200f;
            while (settled < 3f && Time.time < limit)
            {
                guest = Other(player);
                bool there = guest != null && Vector3.Distance(guest.transform.position, feet) < 3f;
                settled = there ? settled + 0.5f : 0f;
                if (!there && guest != null) guest.ServerTeleport(feet + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.5f);
            }
            if (settled < 3f || guest == null)
            {
                Expect(false, "cliente nao chegou na pista");
                yield break;
            }
            guest.vitals.godMode = true;
            foreach (string gun in arsenal)
            {
                yield return Hand(guest, gun);
                plate.Clear();
                byte strongest = 0;
                float power = 0f;
                int photo = 0;
                int loaded = guest.inventory.heldStack.data;
                float until = Time.time + (gun == "railgun" ? 9f : 7f);
                while (Time.time < until)
                {
                    byte state = guest.weapon.heavyShown;
                    if (state > strongest) strongest = state;
                    power = Mathf.Max(power, guest.weapon.heavy01);
                    bool busy = state == 2 || guest.weapon.heldWeapon != null && guest.weapon.heldWeapon.action == WeaponAction.Rocket && plate.hits > photo;
                    if (busy && photo < 3 && pilot.Once($"rede_{gun}_{photo}_{Mathf.FloorToInt((until - Time.time) * 2f)}"))
                    {
                        Portrait(guest, $"rede_{gun}_{photo}", new Vector3(2.6f, 0.7f, 3.4f), 60f);
                        photo++;
                        yield return new WaitForSeconds(0.35f);
                    }
                    yield return null;
                }
                int used = loaded - guest.inventory.heldStack.data;
                bool shown = guest.weapon.heldWeapon.action == WeaponAction.Rocket || strongest == 2 && power > 0.95f;
                Expect((used > 0 || guest.weapon.heldWeapon.action == WeaponAction.Rocket) && plate.hits > 0 && shown, $"{gun} na mao do visitante: gastou {used}, {plate.hits} acertos no servidor ({plate.total:0} de dano), estado visto {strongest}, giro/carga {power:0.00}");
            }
            yield return SeenFromOutside(guest, plate);
        }

        static IEnumerator SeenFromOutside(PlayerAgent guest, AimPlate plate)
        {
            yield return Hand(guest, "cajado_julgamento");
            guest.inventory.ServerSetHeldData(900);
            yield return new WaitForSeconds(2.5f);
            plate.Clear();
            float worst = 0f;
            float sum = 0f;
            int samples = 0;
            float until = Time.time + 4f;
            while (Time.time < until)
            {
                yield return null;
                if (!guest.weapon.isBeaming || plate.hits == 0 || Time.time - plate.time > 0.12f) continue;
                BeamPath path = guest.weapon.TraceBeam();
                if (path.bodies == 0) continue;
                float miss = Vector3.Distance(guest.weapon.BeamBody(0), plate.point);
                worst = Mathf.Max(worst, miss);
                sum += miss;
                samples++;
            }
            Portrait(guest, "rede_terceira_pessoa", new Vector3(2.6f, 0.7f, 3.4f), 60f);
            float mean = sum / Mathf.Max(1, samples);
            Expect(samples > 10 && mean < 0.12f, $"feixe em terceira pessoa visto de fora: {samples} quadros, erro medio {mean:0.000} m, pior {worst:0.000} m");
            guest.inventory.ServerSetHeldData(6);
            float limit = Time.time + 6f;
            while (!guest.weapon.stoneSpent && Time.time < limit) yield return null;
            yield return new WaitForSeconds(1.6f);
            Expect(guest.weapon.stoneSpent && guest.inventory.heldStack.data == 0, "pedra do visitante apagada para quem ve de fora");
            Portrait(guest, "rede_pedra_apagada", new Vector3(1.3f, 0.3f, 1.6f), 44f);
            guest.inventory.ServerClear();
            yield return null;
            DebugCheats.Give(guest, "bazuca_quadrupla", 1);
            yield return new WaitForSeconds(0.5f);
            guest.inventory.ServerSelect(1);
            yield return null;
            guest.inventory.ServerSetHeldData(3);
            limit = Time.time + 8f;
            int least = 9;
            while (least > 0 && Time.time < limit)
            {
                least = Mathf.Min(least, guest.weapon.rocketsSeen);
                yield return null;
            }
            yield return new WaitForSeconds(0.4f);
            Expect(guest.weapon.rocketsSeen == 0 && guest.inventory.heldStack.data == 0, $"foguetes do visitante vistos de fora: {guest.weapon.rocketsSeen}, no servidor {guest.inventory.heldStack.data}");
            Portrait(guest, "rede_bazuca_vazia", new Vector3(0.9f, 0.25f, 1.9f), 40f);
        }

        public static IEnumerator ArsenalClientScript()
        {
            while (Game.session == null || Game.session.state != SessionState.InGame || Game.localPlayer == null || !Game.worldReady || !Game.localPlayer.IsSpawned || Game.localPlayer.transform.position.y < netHeight - 20f) yield return null;
            PlayerAgent player = Game.localPlayer;
            var autopilot = Object.FindAnyObjectByType<AutoPilot>();
            if (autopilot != null) autopilot.enabled = false;
            scripted = true;
            Vector3 feet = BuildRange(null, 100f, netHeight);
            AimPlate.Create("Alvo", feet + new Vector3(0f, 1.6f, 9f), new Vector3(4f, 4f, 0.3f), new Color(0.7f, 0.66f, 0.6f, 1f));
            while (player != null && player.IsSpawned)
            {
                WeaponDefinition weapon = player.weapon.heldWeapon;
                if (weapon == null || !weapon.isHeavy)
                {
                    wantFire = false;
                    yield return null;
                    continue;
                }
                bool outside = weapon.action == WeaponAction.Beam && player.weapon.ammoInMagazine <= 900;
                if (player.cameraRig.isThirdPerson != outside) player.cameraRig.SetThirdPerson(outside);
                yield return Face(player, feet + new Vector3(0f, 1.6f, 9f), 0.3f);
                if (weapon.action == WeaponAction.Rocket)
                {
                    yield return Trigger(player, 1f);
                    yield return new WaitForSeconds(0.6f);
                    continue;
                }
                wantFire = true;
                if (weapon.action == WeaponAction.Charge)
                {
                    float limit = Time.time + 4f;
                    while (!player.weapon.isHeavyFull && Time.time < limit) yield return null;
                    yield return new WaitForSeconds(0.4f);
                }
                else yield return new WaitForSeconds(2.2f);
                wantFire = false;
                yield return new WaitForSeconds(0.5f);
            }
        }
    }
}
