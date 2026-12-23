using System.Collections;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static IEnumerator FitReview(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 80f);
            Listen(player);
            Target(feet, 0f, 14f);
            yield return new WaitForSeconds(0.6f);
            yield return DropReview(player);
            yield return FullBagReview(player);
            yield return LobReview(player, feet);
            yield return EarReview(player, feet);
            if (Asked("-soProva")) yield break;
            yield return DragReview(player);
            yield return FeetReview(pilot, player);
            yield return NightReview(player, feet);
        }

        static uint HostLook() => Parts("awp", "mira_2x", "bipe", "supressor");

        static IEnumerator FitOptics(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 80f);
            Listen(player);
            Target(feet, 0f, 14f);
            yield return new WaitForSeconds(0.6f);
            foreach (string gun in new[] { "sniper_50", "fuzil_dmr", "awp", "rifle_caca", "railgun" })
            {
                yield return EquipFitted(player, gun, Bared(gun, 0));
                wantAim = true;
                yield return Face(player, feet + new Vector3(0f, 1.4f, 14f), 1f);
                Picture("ferro_" + gun);
                wantAim = false;
                yield return new WaitForSeconds(0.3f);
            }
            foreach (string gun in new[] { "rifle_alavanca", "pistola_22" })
            {
                yield return EquipFitted(player, gun, Parts(gun, "luneta", "supressor", "lanca_granadas", "mira_laser"));
                yield return Face(player, feet + new Vector3(0f, 1.4f, 14f), 0.4f);
                Picture("dentro_" + gun);
                yield return new WaitForSeconds(0.2f);
            }
            yield return EarReview(player, feet);
            yield return NightReview(player, feet);
        }

        static IEnumerator LeftoverReview(PlayerAgent player, PlayerAgent guest)
        {
            guest.ServerTeleport(player.transform.position + new Vector3(1.5f, 0.1f, 5f), 200f);
            yield return new WaitForSeconds(2f);
            Picture("rede_laser");
            int lit = Object.FindObjectsByType<LaserDot>().Length;
            float limit = Time.time + 60f;
            while (Other(player) != null && Time.time < limit) yield return null;
            yield return new WaitForSeconds(1.5f);
            int left = Object.FindObjectsByType<LaserDot>(FindObjectsInactive.Include).Length;
            Expect(Other(player) == null && left == 0 && (lit == 1 || !CombatLibrary.canRender), $"laser do visitante: {lit} com ele, {left} depois que saiu");
        }

        static IEnumerator FitReturn(AutoPilot pilot, PlayerAgent player)
        {
            uint extra = Parts("fuzil_m4", "luneta", "supressor", "lanca_granadas", "mira_laser");
            ushort gun = Game.items.IndexOf("fuzil_m4");
            for (int visit = 0; visit < 2; visit++)
            {
                float limit = Time.time + 70f;
                while (Other(player) == null && Time.time < limit) yield return null;
                PlayerAgent guest = Other(player);
                if (guest == null)
                {
                    Expect(false, "visitante não entrou");
                    yield break;
                }
                guest.vitals.godMode = true;
                yield return new WaitForSeconds(8f);
                if (visit == 0)
                {
                    guest.inventory.ServerClear();
                    guest.inventory.ServerAdd(Game.items.Create("fuzil_m4", 1, 21, extra));
                }
                else
                {
                    ItemStack kept = guest.inventory.model.Equipped(EquipSlot.Primary);
                    Expect(kept.item == gun && kept.extra == extra, $"visitante sai e volta com a arma montada: {kept.extra:X} (esperado {extra:X})");
                }
                while (Other(player) != null) yield return null;
                yield return new WaitForSeconds(1f);
            }
        }

        static WorldItem Dropped(string id) => Object.FindObjectsByType<WorldItem>().FirstOrDefault(item => item.IsSpawned && item.stack.Value.item == Game.items.IndexOf(id));

        static IEnumerator DropReview(PlayerAgent player)
        {
            uint extra = Parts("fuzil_m4", "mira_holografica", "supressor", "lanca_granadas", "mira_laser");
            yield return EquipFitted(player, "fuzil_m4", extra);
            player.inventory.ServerSetHeldData(17);
            yield return null;
            player.inventory.RequestDropRpc(player.inventory.heldLocation, 1);
            yield return new WaitForSeconds(0.8f);
            WorldItem fallen = Dropped("fuzil_m4");
            Expect(fallen != null && fallen.stack.Value.extra == extra && fallen.stack.Value.data == 17, "arma largada no chão guarda as peças e as balas");
            if (fallen == null) yield break;
            fallen.Interact(player);
            yield return new WaitForSeconds(0.5f);
            ItemStack back = player.inventory.model.Equipped(EquipSlot.Primary);
            Expect(back.extra == extra && back.data == 17 && Dropped("fuzil_m4") == null, "e volta para a mão igual, sem sobrar outra");
        }

        static IEnumerator FullBagReview(PlayerAgent player)
        {
            yield return EquipFitted(player, "awp", 0);
            ushort scope = Game.items.IndexOf("luneta");
            for (int i = 0; i < 200 && player.inventory.ServerAdd(Game.items.Create("luneta")) == 0; i++) { }
            int before = player.inventory.ServerCount(scope);
            CraftingStation bench = TestBench(player);
            yield return new WaitForSeconds(0.3f);
            player.inventory.RequestDetachRpc(player.inventory.heldLocation, Game.items.IndexOf("awp"), (byte)AttachSlot.Sight);
            yield return new WaitForSeconds(0.6f);
            WorldItem fallen = Dropped("luneta");
            Expect(before > 0 && player.inventory.ServerCount(scope) == before && fallen != null && fallen.stack.Value.amount == 1, $"mochila cheia ({before} lunetas): a peça tirada cai no chão, não some");
            player.inventory.RequestAttachRpc(player.inventory.heldLocation, Game.items.IndexOf("awp"), Game.items.IndexOf("mira_holografica"));
            yield return new WaitForSeconds(0.3f);
            Expect(player.inventory.heldStack.extra == Bared("awp", 0), "peça que não está na mochila é recusada");
            if (fallen != null) fallen.ServerLeave(0);
            Object.Destroy(bench.gameObject);
        }

        static IEnumerator LobReview(PlayerAgent player, Vector3 feet)
        {
            yield return EquipFitted(player, "revolver", Parts("revolver", "lanca_granadas"));
            DebugCheats.Give(player, "granada", 1);
            yield return new WaitForSeconds(0.4f);
            yield return Face(player, player.eyePosition + Quaternion.Euler(-80f, 0f, 0f) * Vector3.forward * 50f, 0.8f);
            player.weapon.LaunchForTest();
            Vector3 last = Vector3.zero;
            float begun = Time.time;
            bool seen = false;
            while (Time.time - begun < 14f)
            {
                Explosive flying = Object.FindAnyObjectByType<Explosive>();
                if (flying != null)
                {
                    seen = true;
                    last = flying.transform.position;
                }
                else if (seen) break;
                yield return null;
            }
            Expect(seen && Time.time - begun > 5f && Mathf.Abs(last.y - feet.y) < 2.5f, $"granada para o alto só explode no chão: {Time.time - begun:0.0} s, {last.y - feet.y:0.0} m do piso");
        }

        static IEnumerator EarReview(PlayerAgent player, Vector3 feet)
        {
            foreach (string look in new[] { "supressor", "quebra_chamas" })
            {
                yield return EquipFitted(player, "fuzil_m4", Parts("fuzil_m4", look));
                yield return Face(player, feet + new Vector3(30f, 3f, 0f), 0.5f);
                int calm = 0;
                int heard = 0;
                for (int attempt = 0; attempt < 8 && calm < 3; attempt++)
                {
                    Enemy enemy = Game.enemies.ServerSpawn("mumia", feet + new Vector3(0f, 0.1f, 27f), 1f);
                    enemy.transform.SetPositionAndRotation(feet + new Vector3(0f, 0.1f, 27f), Quaternion.identity);
                    Physics.SyncTransforms();
                    yield return new WaitForSeconds(0.3f);
                    bool quiet = enemy.mood == EnemyMood.Patrol && enemy.isAwake;
                    yield return Trigger(player);
                    yield return null;
                    yield return null;
                    if (quiet)
                    {
                        calm++;
                        if (enemy.mood != EnemyMood.Patrol) heard++;
                    }
                    enemy.NetworkObject.Despawn();
                    yield return new WaitForSeconds(0.2f);
                }
                Expect(calm > 0 && heard == (look == "supressor" ? 0 : calm), $"criatura a 27 m, tiro com {look}: ouviu {heard} de {calm}");
            }
        }

        static IEnumerator DragReview(PlayerAgent player)
        {
            yield return EquipFitted(player, "fuzil_m4", 0);
            foreach (string id in new[] { "supressor", "bipe", "compensador" }) DebugCheats.Give(player, id, 1);
            yield return new WaitForSeconds(0.3f);
            CraftingStation bench = TestBench(player);
            bench.Interact(player);
            yield return new WaitForSeconds(0.8f);
            AttachmentScreen screen = Game.ui.attachments;
            Picture("arrasta_0");
            yield return new WaitForSeconds(0.3f);
            screen.PickSlot(AttachSlot.Muzzle);
            yield return new WaitForSeconds(0.3f);
            AttachmentDrag row = screen.GetComponentsInChildren<AttachmentDrag>().FirstOrDefault(drag => drag.scroll != null && drag.isActiveAndEnabled);
            var stage = (RectTransform)screen.GetComponentsInChildren<AttachmentDrag>().First(drag => drag.scroll == null).transform;
            Vector2 start = AutoPilot6JOGADORDrag.Point((RectTransform)row.transform);
            Vector2 target = AutoPilot6JOGADORDrag.Point(stage);
            GameObject hit = AutoPilot6JOGADORDrag.Hit(start, out PointerEventData pointer);
            GameObject handler = hit != null ? ExecuteEvents.GetEventHandler<IBeginDragHandler>(hit) : null;
            Expect(handler == row.gameObject, "o mouse pega a peça da lista: " + (handler != null ? handler.name : "nada"));
            ExecuteEvents.Execute(row.gameObject, pointer, ExecuteEvents.pointerEnterHandler);
            ExecuteEvents.Execute(row.gameObject, pointer, ExecuteEvents.beginDragHandler);
            for (int i = 1; i <= 5; i++)
            {
                AutoPilot6JOGADORDrag.Hit(Vector2.Lerp(start, target, i / 5f), out PointerEventData move);
                ExecuteEvents.Execute(row.gameObject, move, ExecuteEvents.dragHandler);
                yield return null;
                if (i == 3) Picture("arrasta_1_no_caminho");
            }
            yield return null;
            AutoPilot6JOGADORDrag.Hit(target, out PointerEventData end);
            ExecuteEvents.Execute(row.gameObject, end, ExecuteEvents.endDragHandler);
            yield return new WaitForSeconds(0.5f);
            Expect(Attachments.Has(player.inventory.heldStack.extra, AttachSlot.Muzzle, Attachments.suppressor), "arrastar com o mouse até a arma põe o supressor");
            Button remove = screen.GetComponentsInChildren<Button>().FirstOrDefault(button => button.name == "Tirar" && button.isActiveAndEnabled);
            bool clicked = remove != null && AutoPilot6JOGADORDrag.Click((RectTransform)remove.transform, PointerEventData.InputButton.Left);
            yield return new WaitForSeconds(0.5f);
            Expect(clicked && player.inventory.heldStack.extra == 0 && player.inventory.ServerCount(Game.items.IndexOf("supressor")) == 1, "o X do encaixe devolve a peça");
            screen.PickSlot(AttachSlot.Under);
            yield return new WaitForSeconds(0.3f);
            row = screen.GetComponentsInChildren<AttachmentDrag>().FirstOrDefault(drag => drag.scroll != null && drag.isActiveAndEnabled);
            AutoPilot6JOGADORDrag.Hit(AutoPilot6JOGADORDrag.Point((RectTransform)row.transform), out PointerEventData over);
            ExecuteEvents.Execute(row.gameObject, over, ExecuteEvents.pointerEnterHandler);
            yield return new WaitForSeconds(0.3f);
            Picture("arrasta_2_bipe");
            bool pressed = AutoPilot6JOGADORDrag.Click((RectTransform)row.transform, PointerEventData.InputButton.Left);
            yield return new WaitForSeconds(0.6f);
            Expect(pressed && player.weapon.heldWeapon.hasBipod, "clicar na peça também põe");
            Picture("arrasta_3_bipe_posto");
            yield return new WaitForSeconds(0.3f);
            Game.ui.CloseAll();
            Object.Destroy(bench.gameObject);
        }

        static IEnumerator FeetReview(AutoPilot pilot, PlayerAgent player)
        {
            foreach (string gun in new[] { "fuzil_m4", "awp" })
            {
                yield return EquipFitted(player, gun, Parts(gun, "mira_2x", "bipe"));
                player.cameraRig.SetThirdPerson(true);
                yield return Face(player, player.eyePosition + Vector3.forward * 30f + Vector3.down * 0.2f, 0.4f);
                GameInput.SimulatePress(GameButton.Prone);
                wantAim = true;
                yield return new WaitForSeconds(2f);
                Vector3 spot = player.transform.position + Vector3.forward * 0.75f;
                pilot.DroneShot(gun + "_pes_lado", spot + new Vector3(-1.5f, 0.28f, 0f), spot + Vector3.up * 0.2f, 40f, 200f);
                pilot.DroneShot(gun + "_pes_frente", spot + new Vector3(-0.6f, 0.3f, 1.4f), spot + Vector3.up * 0.2f, 40f, 200f);
                wantAim = false;
                GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(1.4f);
            }
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.layer = Layers.structure;
            wall.transform.position = player.transform.position + new Vector3(0f, 0.62f, 0.8f);
            wall.transform.localScale = new Vector3(2.4f, 1.24f, 0.3f);
            WeaponDummy.Paint(wall, new Color(0.5f, 0.5f, 0.5f, 1f));
            Physics.SyncTransforms();
            wantAim = true;
            yield return new WaitForSeconds(1.4f);
            Vector3 top = wall.transform.position + Vector3.up * 0.62f;
            pilot.DroneShot("muro_pes_lado", top + new Vector3(-1.5f, 0.3f, 0.1f), top, 40f, 200f);
            pilot.DroneShot("muro_pes_frente", top + new Vector3(-0.7f, 0.35f, 1.4f), top, 40f, 200f);
            wantAim = false;
            Object.Destroy(wall);
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator NightReview(PlayerAgent player, Vector3 feet)
        {
            WorldState world = Game.world;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - (world.dayLength.Value + 0.5f * world.nightLength.Value);
            yield return new WaitForSeconds(2.5f);
            string[] tips = { "freio_de_boca", "quebra_chamas", "supressor" };
            foreach (string tip in tips)
            {
                yield return EquipFitted(player, "fuzil_ak", Parts("fuzil_ak", "mira_holografica", tip, "lanca_granadas", "mira_laser"));
                yield return Face(player, feet + new Vector3(0f, 1.4f, 14f), 0.6f);
                if (tip == tips[0]) Picture("noite_laser");
                yield return Trigger(player);
                yield return null;
                Picture("noite_tiro_" + tip);
                yield return new WaitForSeconds(0.4f);
            }
            wantAim = true;
            yield return new WaitForSeconds(0.8f);
            Picture("noite_mira");
            wantAim = false;
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.8f);
            Picture("noite_terceira");
            Portrait(player, "noite_corpo", new Vector3(-1.6f, 0.3f, 2.4f), 50f);
            player.cameraRig.SetThirdPerson(false);
        }
    }
}
