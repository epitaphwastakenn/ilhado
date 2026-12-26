using System.Collections;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(1000)]
    public class MagicNetClient : MonoBehaviour
    {
        void Start() => StartCoroutine(AutoPilot5W.MagicClientScript());

        void Update() => AutoPilot5W.TickClient();
    }

    public static partial class AutoPilot5W
    {
        static readonly string[] netGuns = { "cajado_lume", "grimorio_queda", "cetro_vazio", "besta_pesada", "arcabuz_cristal" };

        static void RegisterMagicNet()
        {
            AutoPilot.RegisterMode("magRede", (pilot, player, t) => Drive(pilot, player, t, MagicNetTest));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-magRede") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var holder = new GameObject("MagicNetClient");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<MagicNetClient>();
        }

        static IEnumerator MagicNetTest(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 200f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            Vector3 feet = BuildRange(null, 100f, netHeight);
            AimPlate plate = AimPlate.Create("Alvo", feet + new Vector3(0f, 1.6f, 11f), new Vector3(3f, 3.2f, 0.3f), new Color(0.7f, 0.66f, 0.6f, 1f));
            player.vitals.godMode = true;
            player.ServerTeleport(feet + new Vector3(3.4f, 0.1f, 3f), -120f);
            SetClock(true, 0.45f);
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
                Expect(false, "visitante nao chegou na pista");
                yield break;
            }
            guest.vitals.godMode = true;
            int casts = 0;
            guest.weapon.actionPlayed += action => casts += action == AvatarAction.Fire ? 1 : 0;
            foreach (string gun in netGuns)
            {
                yield return Hand(guest, gun);
                WeaponDefinition weapon = guest.weapon.heldWeapon;
                plate.Clear();
                casts = 0;
                float power = 0f;
                int orbs = 0;
                int photo = 0;
                int pits = 0;
                float nextPhoto = 0f;
                float until = Time.time + (weapon.isMagic ? 13f : 10f);
                while (Time.time < until)
                {
                    power = Mathf.Max(power, guest.weapon.magic01);
                    orbs = Mathf.Max(orbs, guest.weapon.magicOrbsShown);
                    pits = Mathf.Max(pits, Game.projectiles.activePits);
                    bool charging = weapon.isMagic && guest.weapon.magic01 > 0.9f && photo == 0;
                    bool fired = casts > 0 && guest.weapon.castAge < 0.4f && photo is 1 or 2;
                    if ((charging || fired || !weapon.isMagic && casts > photo) && photo < 3 && Time.time > nextPhoto)
                    {
                        nextPhoto = Time.time + 0.25f;
                        Portrait(guest, $"rede_{gun}_{photo++}", new Vector3(2.4f, 0.6f, 3f), 62f);
                    }
                    yield return null;
                }
                yield return new WaitForSeconds(1f);
                bool shown = !weapon.isMagic || power > 0.9f && (weapon.magic != MagicKind.Lume || orbs == 3) && (weapon.magic != MagicKind.Void || pits > 0);
                bool blind = !weapon.isMagic && !CombatLibrary.canRender;
                Expect((casts > 0 || blind) && plate.hits > 0 && shown, $"{gun} na mao do visitante: {casts} disparos vistos, {plate.hits} acertos no servidor ({plate.total:0} de dano), preparo visto {power:0.00}, lumes vistos {orbs}");
            }
            yield return Hand(player, "cajado_lume");
            player.ServerTeleport(feet + new Vector3(0f, 0.1f, 24f), 180f);
            yield return new WaitForSeconds(2f);
            guest.inventory.ServerClear();
            Listen(player);
            foreach (string gun in magics)
            {
                yield return Equip(player, gun);
                yield return Face(player, feet + new Vector3(2.6f, 0.4f, 15f), 0.7f);
                yield return HoldFor(player, 1f);
                yield return new WaitForSeconds(2.4f);
            }
        }

        public static IEnumerator MagicClientScript()
        {
            while (Game.session == null || Game.session.state != SessionState.InGame || Game.localPlayer == null || !Game.worldReady || !Game.localPlayer.IsSpawned || Game.localPlayer.transform.position.y < netHeight - 20f) yield return null;
            PlayerAgent player = Game.localPlayer;
            pilot = Object.FindAnyObjectByType<AutoPilot>();
            if (pilot != null) pilot.enabled = false;
            scripted = true;
            GameSettings.thirdPerson = false;
            player.cameraRig.SetThirdPerson(false);
            Vector3 feet = BuildRange(null, 100f, netHeight);
            AimPlate.Create("Alvo", feet + new Vector3(0f, 1.6f, 11f), new Vector3(3f, 3.2f, 0.3f), new Color(0.7f, 0.66f, 0.6f, 1f));
            Listen(player);
            int own = 0;
            int seen = 0;
            while (player != null && player.IsSpawned)
            {
                WeaponDefinition weapon = player.weapon.heldWeapon;
                if (weapon == null || weapon.magic == MagicKind.None)
                {
                    wantFire = false;
                    PlayerAgent host = Other(player);
                    if (host != null && pilot != null && host.weapon.isWeavingShown && seen < 9)
                    {
                        yield return Face(player, host.transform.position + Vector3.up * 1.3f, 0.35f);
                        Picture($"visitante_ve_{host.weapon.heldItem.id}_{seen++}");
                        yield return new WaitForSeconds(0.9f);
                        Picture($"visitante_ve_{host.weapon.heldItem.id}_{seen++}");
                        yield return new WaitForSeconds(0.45f);
                        Picture($"visitante_ve_{host.weapon.heldItem.id}_{seen++}");
                    }
                    yield return null;
                    continue;
                }
                Vector3 aim = feet + new Vector3(0f, weapon.magic == MagicKind.Fall ? 0.05f : 1.6f, weapon.magic == MagicKind.Fall ? 10.4f : 11f);
                yield return Face(player, aim, 0.3f);
                if (!weapon.isMagic)
                {
                    yield return Trigger(player, 1f);
                    yield return new WaitForSeconds(0.6f);
                    continue;
                }
                yield return Weave(player, 1.05f);
                if (pilot != null && own < 9) Picture($"visitante_{weapon.name}_{own++}");
                yield return Release(player);
                yield return new WaitForSeconds(0.12f);
                if (pilot != null && own < 9) Picture($"visitante_{weapon.name}_{own++}");
                yield return new WaitForSeconds(1.2f);
            }
        }
    }
}
