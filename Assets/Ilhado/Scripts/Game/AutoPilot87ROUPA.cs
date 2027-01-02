using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public class SuitNetClient : MonoBehaviour
    {
        void Start() => StartCoroutine(AutoPilot5W.SuitClientScript());

        void Update() => AutoPilot5W.TickClient();
    }

    public static class AutoPilot87ROUPA
    {
        public static void Register() => AutoPilot5W.RegisterSuit();
    }

    public static partial class AutoPilot5W
    {
        static readonly string[] suit = { MafiaRules.hatId, MafiaRules.shirtId, MafiaRules.coatId, MafiaRules.pantsId };

        internal static void RegisterSuit()
        {
            AutoPilot.RegisterMode("roupa87", (pilot, player, t) => Drive(pilot, player, t, SuitTour));
            AutoPilot.RegisterMode("roupa87rede", (pilot, player, t) => Drive(pilot, player, t, SuitNet));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-roupa87rede") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var holder = new GameObject("SuitNetClient");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<SuitNetClient>();
        }

        static IEnumerator SuitTour(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            CharacterLibrary.Load(player.model.library);
            int[] cells = { 0, 8, 15, 8 };
            float[] armor = { 6f, 6f, 22f, 5f };
            for (int i = 0; i < suit.Length; i++)
            {
                ItemDefinition item = Game.items.Find(suit[i]);
                Expect(item != null && item.icon != null && item.mesh != null && Mathf.Approximately(item.armor, armor[i]) && item.storageWidth * item.storageHeight == cells[i], suit[i] + " existe com ícone, modelo, proteção e bolsos");
                if (item != null) CastLoot(item);
            }
            yield return SuitPortraits();
            yield return Hall(player);
            Listen(player);
            SetClock(false, 0.5f);
            Game.enemies.ServerKillAll(hall, 200f);
            for (int i = 0; i < suit.Length; i++) WorldItem.ServerSpawn(Game.items.Create(suit[i], 1), hall + new Vector3(-1.2f + i * 0.8f, 0.3f, 9f));
            yield return Clothe(player, "fuzil_ak", suit);
            player.ServerTeleport(hall + new Vector3(0f, 0.1f, 6.6f), 0f);
            yield return Face(player, hall + new Vector3(0f, 0.1f, 9f), 0.8f);
            pilot.DroneShot("chao", hall + new Vector3(0f, 1.7f, 7.4f), hall + new Vector3(0f, 0.1f, 9f), 50f, 600f);
            yield return new WaitForSeconds(0.4f);
            yield return SuitPoses(player, "sobretudo", suit);
            yield return SuitPoses(player, "colete", suit.Where(id => id != MafiaRules.coatId).ToArray());
            yield return SuitDrive(player);
            yield return Clothe(player, "fuzil_ak", suit);
            Game.ui.ShowTab(ScreenTab.Inventory);
            yield return new WaitForSeconds(1.2f);
            ItemDefinition coat = Game.items.Find(MafiaRules.coatId);
            InventorySlot slot = Object.FindAnyObjectByType<EquipmentView>().SlotFor(ItemRules.SlotFor(coat.clothingSlot));
            Object.FindAnyObjectByType<InventoryScreen>().ShowTooltip(slot, coat, slot.stack, TooltipContext.Equipped, RectTransformUtility.WorldToScreenPoint(InventoryUi.EventCamera((RectTransform)slot.transform), slot.transform.position));
            yield return new WaitForSeconds(0.4f);
            pilot.Shot("dica");
            yield return new WaitForSeconds(0.4f);
            Game.ui.CloseAll();
        }

        static IEnumerator SuitPortraits()
        {
            var cells = new List<CharacterPortraits.Request>();
            string[] bare = suit.Where(id => id != MafiaRules.coatId).ToArray();
            for (int side = 0; side < 2; side++)
            {
                foreach (string[] look in new[] { suit, bare })
                {
                    foreach (float yaw in new[] { 0f, 40f, 180f }) cells.Add(SuitCell(look, yaw, side == 1));
                }
            }
            yield return Contact("retratos", 420, 560, 6, cells);
            string coat = MafiaRules.coatId, shirt = MafiaRules.shirtId, pants = MafiaRules.pantsId;
            string[][] mixes = { new[] { coat }, new[] { coat, "casaco_inverno", "calca_jeans" }, new[] { coat, "moletom", "kilt" }, new[] { coat, "poncho", "calca_larga" }, new[] { coat, "manto_arcanista", "calca_arcanista" }, new[] { coat, "manto_nadir", "grevas_nadir" }, new[] { coat, "camiseta", "bermuda" }, new[] { coat, "terno", pants, "mochila_viagem" }, new[] { shirt, "colete_pesado", "calca_cargo" }, new[] { shirt, "colete_tatico", "calca_combate" }, new[] { shirt, "calca_jeans", "mochila_militar" }, new[] { pants, "camisa_florida" }, new[] { pants, "casaco_inverno" }, new[] { pants, "macacao", "cartucheira_artilheiro" }, new[] { coat, "cota_cavaleiro", "grevas_cavaleiro" }, new[] { coat, "casaco_ladrao", "calca_macacao" } };
            var mixed = new List<CharacterPortraits.Request>();
            for (int i = 0; i < mixes.Length; i++)
            {
                foreach (float yaw in new[] { 25f, 205f }) mixed.Add(SuitCell(mixes[i], yaw, i % 2 == 1));
            }
            yield return Contact("misturas", 320, 430, 8, mixed);
        }

        static CharacterPortraits.Request SuitCell(string[] look, float yaw, bool feminine)
        {
            CharacterProfile profile = CharacterProfile.Default();
            if (feminine) profile[Trait.Silhouette] = CharacterSilhouette.feminine;
            if (feminine) profile[Trait.Hair] = 8;
            return new CharacterPortraits.Request { profile = profile, frame = new PortraitFrame(yaw, 5f, 0f, 1f, 2.15f), dress = model => Put(model, look) };
        }

        static IEnumerator SuitPoses(PlayerAgent player, string tag, string[] look)
        {
            player.ServerTeleport(hall + new Vector3(0f, 0.1f, 6f), 0f);
            yield return Clothe(player, "fuzil_ak", look);
            yield return Face(player, hall + new Vector3(0f, 1.6f, 30f), 0.6f);
            while (!player.model.lookReady || player.model.lookBusy) yield return null;
            yield return new WaitForSeconds(1f);
            pilot.Shot(tag + "_primeira");
            yield return new WaitForSeconds(0.4f);
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.8f);
            Shoot(player, tag + "_frente", new Vector3(0.7f, 1.3f, 2.5f), 0.98f);
            yield return new WaitForSeconds(0.3f);
            Shoot(player, tag + "_costas", new Vector3(-1.1f, 1.5f, -2.3f), 0.98f);
            yield return new WaitForSeconds(0.3f);
            wantAim = true;
            yield return new WaitForSeconds(0.8f);
            Shoot(player, tag + "_mirando", new Vector3(1.9f, 1.3f, 1.4f), 1f);
            yield return new WaitForSeconds(0.3f);
            wantAim = false;
            wantCrouch = true;
            yield return new WaitForSeconds(0.9f);
            Shoot(player, tag + "_agachado", new Vector3(-1.6f, 1.1f, 2f), 0.65f);
            yield return new WaitForSeconds(0.3f);
            wantCrouch = false;
            yield return new WaitForSeconds(0.6f);
            wantMove = Vector2.up;
            yield return new WaitForSeconds(0.7f);
            Shoot(player, tag + "_correndo", new Vector3(2.4f, 1.2f, 1.2f), 0.9f);
            yield return new WaitForSeconds(0.3f);
            Shoot(player, tag + "_correndo2", new Vector3(-2f, 1.2f, -1.7f), 0.9f);
            wantMove = Vector2.zero;
            yield return new WaitForSeconds(0.4f);
            player.cameraRig.SetThirdPerson(false);
        }

        static IEnumerator SuitDrive(PlayerAgent player)
        {
            Vehicle car = VehicleSystem.instance.Spawn("carro", hall + new Vector3(3.5f, 0.1f, 16f), Quaternion.identity, Swatch.ClothRed);
            yield return new WaitForSeconds(1f);
            yield return Clothe(player, null, suit);
            Expect(car != null && player.seat.ServerEnter(car, 0), "sentado no carro com o conjunto");
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(1.5f);
            Vector3 head = player.model.transform.position + Vector3.up * 1f;
            Transform body = player.model.transform;
            pilot.DroneShot("carro_frente", head + body.forward * 1.5f + body.right * -0.5f + Vector3.up * 0.7f, head - Vector3.up * 0.25f, 55f, 600f);
            yield return new WaitForSeconds(0.3f);
            pilot.DroneShot("carro_lado", head + body.right * -1.5f + Vector3.up * 0.5f + body.forward * 0.4f, head - Vector3.up * 0.3f, 50f, 600f);
            yield return new WaitForSeconds(0.3f);
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("carro_primeira");
            yield return new WaitForSeconds(0.4f);
            player.seat.ServerLeave(car.CurrentPose());
            yield return new WaitForSeconds(0.8f);
            player.ServerTeleport(hall + new Vector3(0f, 0.1f, 6f), 0f);
        }

        static bool Suited(CharacterWear wear) => wear.shirt == CharacterGarments.familyShirt && wear.vest == CharacterGarments.familyCoat && wear.pants == CharacterGarments.familyPants && wear.hat == CharacterHeadgear.familyHat;

        static IEnumerator SuitNet(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 200f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            Vector3 feet = BuildRange(null, 100f, netHeight);
            player.vitals.godMode = true;
            PlayerAgent guest = null;
            for (float settled = 0f; settled < 3f && Time.time < limit;)
            {
                guest = Other(player);
                bool there = guest != null && Vector3.Distance(guest.transform.position, feet) < 3f;
                settled = there ? settled + 0.5f : 0f;
                if (!there && guest != null) guest.ServerTeleport(feet + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.5f);
            }
            if (guest == null)
            {
                Expect(false, "convidado não chegou");
                yield break;
            }
            guest.vitals.godMode = true;
            player.ServerTeleport(feet + new Vector3(1.2f, 0.1f, 0f), 0f);
            yield return Clothe(player, null, suit);
            yield return Clothe(guest, null, suit);
            yield return new WaitForSeconds(4f);
            Expect(Suited(guest.model.CurrentWear()), "dono vê o convidado com as 4 peças");
            Expect(MafiaRules.Pieces(guest) == 4 && MafiaRules.Pieces(player) == 4, "servidor conta 4 peças nos dois");
            Shoot(guest, "dono_ve", new Vector3(0.6f, 1.3f, 3f), 0.95f);
            yield return new WaitForSeconds(6f);
        }

        public static IEnumerator SuitClientScript()
        {
            while (Game.session == null || Game.session.state != SessionState.InGame || Game.localPlayer == null || !Game.worldReady || !Game.localPlayer.IsSpawned || Game.localPlayer.transform.position.y < netHeight - 20f) yield return null;
            PlayerAgent player = Game.localPlayer;
            pilot = Object.FindAnyObjectByType<AutoPilot>();
            pilot.enabled = false;
            scripted = true;
            BuildRange(null, 100f, netHeight);
            PlayerAgent host = Other(player);
            float limit = Time.time + 60f;
            while (Time.time < limit && (host == null || !Suited(host.model.CurrentWear())))
            {
                host = Other(player);
                yield return new WaitForSeconds(0.3f);
            }
            Debug.Log("[FAMILIA] convidado vê o dono com as 4 peças: " + (host != null && Suited(host.model.CurrentWear())));
            yield return new WaitForSeconds(2f);
            if (host != null && CombatLibrary.canRender) Shoot(host, "convidado_ve", new Vector3(-0.6f, 1.3f, 3f), 0.95f);
        }
    }
}
