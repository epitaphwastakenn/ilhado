using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71MASCARA
    {
        static readonly float[] ages = { 1f, 0.5f, 0.28f, 0.1f };

        internal static void Portrait(AutoPilot pilot, PlayerAgent player, string name, float turn, float height, float distance, float field)
        {
            Transform head = player.avatar.model.head;
            Vector3 middle = head.position + Vector3.up * 0.16f;
            Vector3 eye = middle + Quaternion.Euler(0f, player.transform.eulerAngles.y + turn, 0f) * Vector3.forward * distance + Vector3.up * height;
            pilot.DroneShot(name, eye, middle, field, 400f);
        }

        internal static IEnumerator Third(PlayerAgent player, bool third)
        {
            if (player.cameraRig.isThirdPerson != third) GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(1.2f);
        }

        internal static void Clock(bool night, float phase)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = Unity.Netcode.NetworkManager.Singleton.ServerTime.Time - time;
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            yield return Scenes(pilot, player);
            Close(pilot);
        }

        internal static IEnumerator Scenes(AutoPilot pilot, PlayerAgent player)
        {
            while (GroundLoot.instance == null || !GroundLoot.instance.isPopulated) yield return null;
            Calm();
            DeadzoneHorde horde = Object.FindAnyObjectByType<DeadzoneHorde>();
            if (horde != null) horde.enabled = false;
            player.vitals.godMode = true;
            Clock(false, 0.35f);
            FreeStand(24f, 88f, out Vector3 inside);
            player.motor.Teleport(inside, 0f);
            DebugCheats.Give(player, "jaqueta", 1);
            DebugCheats.Give(player, "calca_cargo", 1);
            yield return new WaitForSeconds(0.6f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(2f);
            for (int i = 0; i < ages.Length; i++)
            {
                player.inventory.ServerConsume(maskItem, 9);
                if (TryMask(player, out _)) player.inventory.ServerTake(ItemLocation.AtEquip(EquipSlot.Mask), 1, out _);
                yield return Wear(player, ages[i]);
                yield return Third(player, true);
                yield return new WaitForSeconds(0.8f);
                Portrait(pilot, player, $"a{i}_frente", 18f, 0.04f, 1.05f, 40f);
                if (i == 0)
                {
                    Portrait(pilot, player, "a0_lado", 80f, 0.04f, 1.05f, 40f);
                    Portrait(pilot, player, "a0_costas", 195f, 0.1f, 1.05f, 40f);
                    Portrait(pilot, player, "a0_corpo", 25f, -0.1f, 3.4f, 40f);
                    Portrait(pilot, player, "a0_longe", 25f, 0.4f, 12f, 30f);
                }
                yield return Third(player, false);
                yield return new WaitForSeconds(1.8f);
                pilot.Shot($"b{i}_primeira_pessoa");
                yield return new WaitForSeconds(0.3f);
                pilot.Note($"idade {ages[i]:0.00}: painel '{Game.ui.hud.hazard.maskTitle}' {Game.ui.hud.hazard.maskText}, barra {Game.ui.hud.hazard.maskFill01:0.00}, visor {Game.ui.hud.hazard.visor01:0.00}, desgaste {Game.ui.hud.hazard.wear01:0.00}, conselho '{Game.ui.hud.hazard.adviceText}'");
            }
            player.inventory.ServerAdd(GasMask.Used(maskItem, 0.42f));
            player.inventory.ServerAdd(GasMask.Used(maskItem, 1f));
            yield return new WaitForSeconds(0.3f);
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(1f);
            if (GasMask.TrySpare(player, out ItemLocation at) && player.inventory.model.TryGet(at, out ItemStack spare)) Game.ui.inventory.ShowTooltip(pilot, spare.definition, spare, TooltipContext.Plain, new Vector2(Screen.width * 0.62f, Screen.height * 0.7f));
            yield return new WaitForSeconds(0.5f);
            pilot.Shot("c0_inventario");
            yield return new WaitForSeconds(0.3f);
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.6f);
            player.inventory.ServerBreakMask();
            foreach (float moment in new[] { 0.08f, 0.2f, 0.25f, 0.3f })
            {
                yield return new WaitForSeconds(moment);
                pilot.Shot($"d_quebra_{Time.time % 100f:00.00}");
            }
            player.vitals.godMode = false;
            yield return new WaitForSeconds(2.6f);
            pilot.Shot("d9_sem_mascara");
            player.vitals.godMode = true;
            yield return Third(player, true);
            yield return Wear(player, 0.1f);
            yield return new WaitForSeconds(1.5f);
            player.inventory.ServerBreakMask();
            foreach (float moment in new[] { 0.06f, 0.16f, 0.4f, 1.6f })
            {
                yield return new WaitForSeconds(moment);
                Portrait(pilot, player, $"e_quebra_{Time.time % 100f:00.00}", 25f, 0.1f, 2.4f, 46f);
            }
            BrokenMask husk = Object.FindAnyObjectByType<BrokenMask>();
            float rest = husk != null ? husk.transform.position.y - player.transform.position.y : -99f;
            Check(pilot, husk != null && rest > 0f && rest < 0.45f && husk.body.linearVelocity.magnitude < 0.1f, $"máscara quebrada parada no chão, centro a {rest:0.00} m");
            if (husk != null) pilot.DroneShot("e9_no_chao", husk.transform.position + player.transform.rotation * new Vector3(0.7f, 0.9f, 1.3f), husk.transform.position, 42f, 300f);
            yield return null;
            Vector3 floor = player.transform.position + player.transform.forward * 1.6f;
            WorldItem.ServerSpawn(GasMask.Used(maskItem, 0.6f), floor + Vector3.up * 0.3f);
            yield return new WaitForSeconds(2f);
            pilot.DroneShot("f0_no_chao", floor + new Vector3(0.75f, 0.7f, 0.75f), floor + Vector3.up * 0.1f, 40f, 300f);
            pilot.DroneShot("f1_no_chao", floor + new Vector3(-0.8f, 0.6f, -0.7f), floor + Vector3.up * 0.1f, 40f, 300f);
            Clock(true, 0.5f);
            yield return Wear(player, 0.28f);
            yield return Third(player, false);
            yield return new WaitForSeconds(4f);
            pilot.Shot("g0_noite");
            yield return new WaitForSeconds(0.4f);
        }
    }
}
