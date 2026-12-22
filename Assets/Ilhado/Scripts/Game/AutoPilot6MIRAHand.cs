using System.Collections;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(1000)]
    public class MiraNetClient : MonoBehaviour
    {
        void Start() => StartCoroutine(AutoPilot5W.MiraClientScript());

        void Update() => AutoPilot5W.TickClient();
    }

    public static partial class AutoPilot5W
    {
        static readonly string[] handItems = { "", "pistola", "revolver", "fuzil_m4", "escopeta_pump", "awp", "besta", "megabuster", "faca", "machado", "taco", "martelo", "agua", "bandagem", "granada", "radio_aereo" };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterMiraHand()
        {
            AutoPilot.RegisterMode("miraHand", (pilot, player, t) => Drive(pilot, player, t, HandTest));
            AutoPilot.RegisterMode("miraNet", (pilot, player, t) => Drive(pilot, player, t, GlareTest));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-miraNet") < 0 && System.Array.IndexOf(args, "-miraBrilho") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var holder = new GameObject("MiraNetClient");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<MiraNetClient>();
        }

        static IEnumerator Hold(PlayerAgent player, string item)
        {
            if (item.Length > 0)
            {
                yield return Equip(player, item);
                yield return new WaitForSeconds(0.35f);
                yield break;
            }
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.9f);
        }

        static float GripSide(PlayerAgent player) => player.transform.InverseTransformPoint(player.model.holdPoint.position).x;

        static IEnumerator HandTest(AutoPilot pilot, PlayerAgent player)
        {
            bool before = GameSettings.thirdPerson;
            Vector3 feet = BuildRange(player, 60f);
            Listen(player);
            Target(feet, 0f, 30f);
            yield return new WaitForSeconds(0.6f);
            foreach (bool left in new[] { true, false })
            {
                GameSettings.sessionLeftHanded = left;
                string hand = left ? "esq" : "dir";
                yield return new WaitForSeconds(1.2f);
                for (int i = 0; i < handItems.Length; i++)
                {
                    string item = handItems[i];
                    string label = $"{hand}_{i:00}_{(item.Length > 0 ? item : "punhos")}";
                    if (!left && i % 3 != 0 && item != "awp") continue;
                    player.cameraRig.SetThirdPerson(false);
                    yield return Hold(player, item);
                    WeaponDefinition weapon = player.weapon.heldWeapon;
                    if (item.Length == 0)
                    {
                        foreach (bool rightClick in new[] { false, true })
                        {
                            if (rightClick) wantAim = true;
                            else wantFire = true;
                            float limit = Time.time + 1.5f;
                            while (player.weapon.swingProgress01 < 0.3f && Time.time < limit) yield return null;
                            wantAim = false;
                            wantFire = false;
                            Picture($"fp_{label}_{(rightClick ? "clique_direito" : "clique_esquerdo")}");
                            player.model.SetFirstPersonMode(false);
                            Portrait(player, $"tp_{label}_{(rightClick ? "clique_direito" : "clique_esquerdo")}", new Vector3(0f, 0.2f, 2.6f));
                            player.model.SetFirstPersonMode(true);
                            yield return new WaitForSeconds(0.7f);
                        }
                        continue;
                    }
                    float muzzle = player.cameraRig.worldCamera.transform.InverseTransformPoint((viewModelField.GetValue(player.weapon) as ViewModel).weaponRenderer.bounds.center).x;
                    float grip = GripSide(player);
                    Expect(Mathf.Sign(muzzle) == (left ? -1f : 1f) && Mathf.Sign(grip) == (left ? -1f : 1f), $"{label}: arma na mao certa em 1a ({muzzle:0.000}) e 3a pessoa ({grip:0.000})");
                    Picture("fp_" + label);
                    player.model.SetFirstPersonMode(false);
                    Portrait(player, "tp_" + label, new Vector3(0.7f, 0.25f, 2.2f));
                    if (weapon != null && weapon.isGun)
                    {
                        wantAim = true;
                        yield return new WaitForSeconds(0.55f);
                        if (!weapon.scoped) Picture("fpmira_" + label);
                        Portrait(player, "tpmira_" + label, new Vector3(left ? -1.7f : 1.7f, 0.3f, 1.3f));
                        wantAim = false;
                        yield return new WaitForSeconds(0.35f);
                    }
                    else if (weapon != null && item != "granada")
                    {
                        wantFire = true;
                        float limit = Time.time + 1.5f;
                        while (player.weapon.swingProgress01 < 0.4f && Time.time < limit) yield return null;
                        wantFire = false;
                        Picture("fpgolpe_" + label);
                        Portrait(player, "tpgolpe_" + label, new Vector3(0.7f, 0.25f, 2.2f));
                        yield return new WaitForSeconds(0.6f);
                    }
                    player.model.SetFirstPersonMode(true);
                    if (item == "awp" || item == "pistola")
                    {
                        player.cameraRig.SetThirdPerson(true);
                        yield return new WaitForSeconds(0.5f);
                        Picture("camera_" + label);
                        player.cameraRig.SetThirdPerson(false);
                        yield return null;
                    }
                }
            }
            GameSettings.sessionLeftHanded = true;
            yield return Equip(player, "fuzil_m4");
            player.cameraRig.SetThirdPerson(true);
            string[] moves = { "andar", "agachar", "deitar", "atirar" };
            foreach (string move in moves)
            {
                if (move == "andar") wantMove = new Vector2(0.4f, 1f);
                if (move == "agachar") wantCrouch = true;
                if (move == "deitar") GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(0.9f);
                if (move == "atirar")
                {
                    wantAim = true;
                    yield return new WaitForSeconds(0.4f);
                    wantFire = true;
                    yield return new WaitForSeconds(0.25f);
                }
                Portrait(player, "corpo_" + move, new Vector3(1.4f, 0.5f, 2.4f), 44f);
                Picture("costas_" + move);
                wantMove = Vector2.zero;
                wantCrouch = false;
                wantFire = false;
                wantAim = false;
                if (move == "deitar") GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(0.7f);
            }
            GameSettings.sessionLeftHanded = null;
            GameSettings.thirdPerson = before;
        }

        static IEnumerator GlareTest(AutoPilot pilot, PlayerAgent player)
        {
            bool before = GameSettings.thirdPerson;
            GameSettings.sessionLeftHanded = false;
            float limit = Time.time + 200f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            yield return new WaitForSeconds(4f);
            Vector3 feet = BuildRange(null, 330f, netHeight);
            player.vitals.godMode = true;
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
            var glare = guest.GetComponentInChildren<ScopeGlare>(true);
            Expect(glare != null, "jogador tem o reflexo da luneta");
            yield return Hand(guest, "awp");
            foreach (float distance in new[] { 8f, 25f, 60f, 150f, 300f })
            {
                player.ServerTeleport(feet + new Vector3(0f, 0.1f, distance), 180f);
                yield return new WaitForSeconds(1.6f);
                yield return Face(player, guest.transform.position + Vector3.up * 1.5f, 0.6f);
                yield return new WaitForSeconds(0.4f);
                float shown = glare.strength01;
                Expect(distance < 12f ? shown < 0.05f : shown > 0.7f, $"visitante mira no anfitriao a {distance:0} m: reflexo {shown:0.00}, mirando={guest.motor.isAiming}");
                Picture($"reflexo_{distance:0}m");
            }
            yield return Equip(player, "sniper_50");
            yield return Face(player, guest.transform.position + Vector3.up * 1.5f, 0.6f);
            wantAim = true;
            yield return new WaitForSeconds(1f);
            yield return Zoom(player, 8f);
            yield return Face(player, guest.transform.position + Vector3.up * 1.3f, 0.6f);
            Picture("reflexo_na_luneta_300m");
            wantAim = false;
            player.ServerTeleport(feet + new Vector3(0f, 0.1f, 60f), 180f);
            Game.world.SkipToNight();
            yield return new WaitForSeconds(2.5f);
            yield return Face(player, guest.transform.position + Vector3.up * 1.5f, 0.6f);
            Picture("reflexo_noite_60m");
            Game.world.SkipToDay();
            player.flashlight.Value = true;
            yield return new WaitForSeconds(2.5f);
            Expect(glare.strength01 < 0.05f, $"visitante mira 10 graus para o lado: reflexo {glare.strength01:0.00}");
            player.flashlight.Value = false;
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.layer = Layers.structure;
            wall.transform.position = feet + new Vector3(0f, 2f, 40f);
            wall.transform.localScale = new Vector3(6f, 6f, 0.4f);
            Physics.SyncTransforms();
            yield return new WaitForSeconds(1.8f);
            Expect(glare.strength01 < 0.05f, $"parede entre os dois: reflexo {glare.strength01:0.00}");
            Object.Destroy(wall);
            yield return new WaitForSeconds(1.8f);
            Expect(glare.strength01 > 0.7f, $"sem a parede o reflexo volta: {glare.strength01:0.00}");
            GameSettings.sessionLeftHanded = true;
            player.ServerTeleport(feet + new Vector3(3f, 0.1f, 6f), 180f);
            foreach (string item in new[] { "awp", "fuzil_m4", "escopeta_pump" })
            {
                yield return Hand(guest, item);
                yield return new WaitForSeconds(0.8f);
                float grip = GripSide(guest);
                Expect(guest.isLeftHanded && grip < 0f, $"anfitriao ve o visitante canhoto com {item}: canhoto={guest.isLeftHanded}, mao em {grip:0.000}");
                Portrait(guest, "rede_canhoto_" + item, new Vector3(-1.5f, 0.35f, 1.6f), 38f);
            }
            GameSettings.sessionLeftHanded = false;
            yield return new WaitForSeconds(1.5f);
            Expect(!guest.isLeftHanded && GripSide(guest) > 0f, $"visitante voltou a ser destro: mao em {GripSide(guest):0.000}");
            GameSettings.sessionLeftHanded = null;
            GameSettings.thirdPerson = before;
        }

        public static IEnumerator MiraClientScript()
        {
            while (Game.session == null || Game.session.state != SessionState.InGame || Game.localPlayer == null || !Game.worldReady || !Game.localPlayer.IsSpawned || Game.localPlayer.transform.position.y < netHeight - 20f) yield return null;
            PlayerAgent player = Game.localPlayer;
            var autopilot = Object.FindAnyObjectByType<AutoPilot>();
            if (autopilot != null) autopilot.enabled = false;
            scripted = true;
            BuildRange(null, 330f, netHeight);
            while (player != null && player.IsSpawned)
            {
                yield return null;
                PlayerAgent host = Other(player);
                if (host == null) continue;
                GameSettings.sessionLeftHanded = host.leftHanded.Value;
                wantAim = player.weapon.heldItem != null && player.weapon.isGunHeld;
                Vector3 direction = (host.transform.position + Vector3.up * 1.2f - player.eyePosition).normalized;
                float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + (host.flashlight.Value ? 10f : 0f);
                float pitch = -Mathf.Asin(direction.y) * Mathf.Rad2Deg;
                player.motor.AddRecoil(Mathf.DeltaAngle(pitch, player.motor.pitch), Mathf.DeltaAngle(player.motor.yaw, yaw));
            }
        }
    }
}
