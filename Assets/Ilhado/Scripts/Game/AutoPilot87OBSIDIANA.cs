using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterObsidian() => AutoPilot.RegisterMode("obsidianaProva", (pilot, player, t) => Drive(pilot, player, t, ObsidianProof));

        static IEnumerator ObsidianProof(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 60f);
            Listen(player);
            var group = new List<Enemy>();
            yield return new WaitForSeconds(0.8f);
            yield return DaggerProof(player, feet, group);
            yield return QuarrelProof(player, feet, group);
            yield return PierceProof(pilot, player);
        }

        static IEnumerator DaggerProof(PlayerAgent player, Vector3 feet, List<Enemy> group)
        {
            yield return Equip(player, Obsidian.daggerId);
            Expect(player.weapon.heldItem != null && player.weapon.heldItem.id == Obsidian.daggerId, "adaga na mão");
            yield return new WaitForSeconds(0.9f);
            Picture("adaga_mao");
            Enemy foe = Dummy("mumia", feet + new Vector3(0f, 0.1f, 1.7f), 60f);
            group.Add(foe);
            yield return new WaitForSeconds(0.3f);
            foe.health.Value = foe.maxHealth;
            float full = foe.health.Value;
            yield return Stab(player, group);
            float cut = full - foe.health.Value;
            int wear = player.inventory.heldStack.data;
            Picture("adaga_golpe");
            float after = foe.health.Value;
            float limit = Time.time + 6f;
            while (Time.time < limit)
            {
                Freeze(group);
                yield return null;
            }
            float bled = after - foe.health.Value;
            Expect(cut >= 50f && wear == 1, $"corte: {cut:0} de dano, desgaste {wear}");
            Expect(bled > Obsidian.bleedDps * 2f, $"sangramento: mais {bled:0} de dano em 6 s");
            player.inventory.ServerSetHeldData(Obsidian.life);
            yield return new WaitForSeconds(0.4f);
            foe.health.Value = foe.maxHealth;
            full = foe.health.Value;
            yield return Stab(player, group);
            float blunt = full - foe.health.Value;
            Expect(blunt > 5f && blunt < cut * 0.6f, $"lascada: {blunt:0} de dano");
            GameInput.SimulatePress(GameButton.Reload);
            yield return new WaitForSeconds(0.6f);
            Expect(player.inventory.heldStack.data == Obsidian.life, "sem obsidiana não afia");
            DebugCheats.Give(player, VolcanoDeposit.itemId, 5);
            yield return new WaitForSeconds(0.4f);
            GameInput.SimulatePress(GameButton.Reload);
            yield return new WaitForSeconds(0.6f);
            int left = player.inventory.ServerCount(Game.items.IndexOf(VolcanoDeposit.itemId));
            Expect(player.inventory.heldStack.data == 0 && left == 3, $"R afia: desgaste {player.inventory.heldStack.data}, sobraram {left} de 5 obsidianas");
            Sweep(group);
        }

        static IEnumerator Stab(PlayerAgent player, List<Enemy> group)
        {
            Enemy foe = group[0];
            foe.Relocate(player.transform.position + new Vector3(0f, 0f, 1.5f));
            yield return Face(player, foe.transform.position + Vector3.up * foe.height * 0.55f, 0.5f);
            GameInput.simulatedFireFrame = Time.frameCount;
            float end = Time.time + 0.9f;
            while (Time.time < end)
            {
                Freeze(group);
                yield return null;
            }
        }

        static IEnumerator QuarrelProof(PlayerAgent player, Vector3 feet, List<Enemy> group)
        {
            yield return Equip(player, Obsidian.bowId);
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            Enemy foe = Dummy("mumia", feet + new Vector3(0f, 0.1f, 9f), 60f);
            group.Add(foe);
            player.inventory.ServerSetHeldData(0);
            DebugCheats.Give(player, "virote", 5);
            DebugCheats.Give(player, Obsidian.boltId, 1);
            yield return new WaitForSeconds(4f);
            int common = player.inventory.ServerCount(Game.items.IndexOf("virote"));
            Expect(player.inventory.heldStack.data == 1 && Obsidian.Bolts(player.inventory.model) == 0 && common == 5, $"besta carregou o de obsidiana primeiro (comuns {common})");
            wantAim = true;
            float strong = 0f;
            float weak = 0f;
            for (int i = 0; i < 2; i++)
            {
                Freeze(group);
                foe.health.Value = foe.maxHealth;
                Vector3 point = foe.transform.position + Vector3.up * foe.height * 0.45f;
                yield return Face(player, point, 0.9f);
                float full = foe.health.Value;
                yield return Trigger(player);
                yield return null;
                yield return null;
                if (i == 0) strong = full - foe.health.Value;
                else weak = full - foe.health.Value;
                yield return new WaitForSeconds(3f);
            }
            wantAim = false;
            Expect(weak > 5f && Mathf.Abs(strong / Mathf.Max(1f, weak) - Obsidian.boltGain) < 0.1f, $"virote de obsidiana {strong:0}, comum {weak:0}");
            Sweep(group);
        }

        static IEnumerator PierceProof(AutoPilot pilot, PlayerAgent player)
        {
            player.inventory.ServerClear();
            yield return null;
            DebugCheats.Give(player, "colete_pesado", 1);
            yield return null;
            pilot.EquipAll(player);
            yield return new WaitForSeconds(0.5f);
            player.vitals.godMode = false;
            var hurt = new float[2];
            for (int i = 0; i < 2; i++)
            {
                player.vitals.ServerReviveFull();
                float limit = Time.time + 25f;
                yield return null;
                while (player.vitals.isProtected && Time.time < limit) yield return null;
                float full = player.vitals.health.Value;
                player.vitals.ApplyDamage(new DamageInfo(40f, player.eyePosition, Vector3.forward, DamageSource.Bullet) { piercing = i == 1 });
                hurt[i] = full - player.vitals.health.Value;
            }
            player.vitals.godMode = true;
            Expect(hurt[1] > 39f && hurt[0] > 1f && hurt[0] < 38f, $"com colete: bala tira {hurt[0]:0}, virote de obsidiana tira {hurt[1]:0} de 40");
        }
    }
}
