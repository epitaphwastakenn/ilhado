using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static IEnumerator AbismoRules(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 60f);
            var group = new List<Enemy>();
            yield return new WaitForSeconds(0.8f);
            string wanted = BladeFlag("-armas", string.Join(",", abismoBlades));
            if (wanted.Contains("montante_geodo")) yield return GeodeRules(player, feet, group);
            if (wanted.Contains("sabre_sineiro")) yield return BellRules(player, feet, group);
            if (wanted.Contains("lamina_juramento")) yield return OathRules(player, feet, group);
            if (wanted.Contains("foice_lume")) yield return ScytheRules(player, feet, group);
        }

        static IEnumerator Blow(PlayerAgent player, int index, List<Enemy> group)
        {
            MeleeAct act = player.weapon.act;
            act.Stop();
            Freeze(group);
            yield return new WaitForSeconds(0.45f);
            Freeze(group);
            act.charge = act.art.chargeTime;
            beginMove.Invoke(player.weapon, new object[] { index, Time.time, 0f });
            float limit = Time.time + 2.5f;
            while (act.move != null && Time.time < limit)
            {
                Freeze(group);
                yield return null;
            }
        }

        static IEnumerator GeodeRules(PlayerAgent player, Vector3 feet, List<Enemy> group)
        {
            yield return Equip(player, "montante_geodo");
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            group.Add(Dummy("mumia", feet + new Vector3(0f, 0.1f, 1.9f), 60f));
            yield return new WaitForSeconds(0.3f);
            yield return Blow(player, 0, group);
            yield return Blow(player, 1, group);
            int warm = player.weapon.bladeEmbers;
            Sweep(group);
            yield return Blow(player, 0, group);
            int kept = player.weapon.bladeEmbers;
            Expect(warm == 2 && kept == 2, $"geodo: {warm} brasas depois de 2 acertos, {kept} depois de um golpe no ar");
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            FillEmbers(player, 0);
            Enemy far = Dummy("mumia", feet + new Vector3(0f, 0.1f, 9.2f), 60f);
            Enemy mid = Dummy("mumia", feet + new Vector3(0f, 0.1f, 4.6f), 60f);
            group.Add(far);
            group.Add(mid);
            yield return new WaitForSeconds(0.3f);
            float farBefore = far.health.Value;
            float midBefore = mid.health.Value;
            yield return Blow(player, MeleeArt.heavyIndex, group);
            yield return new WaitForSeconds(0.7f);
            float cold = farBefore - far.health.Value;
            float close = midBefore - mid.health.Value;
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            far.Relocate(feet + new Vector3(0f, 0.1f, 9.2f));
            FillEmbers(player, 5);
            farBefore = far.health.Value;
            yield return Blow(player, MeleeArt.heavyIndex, group);
            yield return new WaitForSeconds(0.9f);
            float hot = farBefore - far.health.Value;
            float expected = player.weapon.heldWeapon.meleeDamage * player.weapon.act.art.heavy.spireDamage;
            Expect(cold < 0.5f && close > expected * 0.7f && hot > expected * 1.1f && player.weapon.bladeEmbers == 0, $"fenda: apagada fere {close:0} a 4,6 m e {cold:0} a 9,2 m; acesa fere {hot:0} a 9,2 m e gasta tudo ({player.weapon.bladeEmbers})");
            Sweep(group);
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.layer = Layers.structure;
            wall.transform.position = feet + new Vector3(0f, 1.5f, 4f);
            wall.transform.localScale = new Vector3(8f, 3f, 0.4f);
            Physics.SyncTransforms();
            Enemy hiddenFoe = Dummy("mumia", feet + new Vector3(0f, 0.1f, 5.4f), 60f);
            group.Add(hiddenFoe);
            yield return new WaitForSeconds(0.3f);
            FillEmbers(player, 5);
            float before = hiddenFoe.health.Value;
            yield return Blow(player, MeleeArt.heavyIndex, group);
            yield return new WaitForSeconds(0.9f);
            Expect(before - hiddenFoe.health.Value < 0.5f, $"parede segura a fenda: {before - hiddenFoe.health.Value:0} de dano do outro lado");
            Object.Destroy(wall);
            Sweep(group);
            yield return new WaitForSeconds(0.2f);
        }

        static IEnumerator BellRules(PlayerAgent player, Vector3 feet, List<Enemy> group)
        {
            yield return Equip(player, "sabre_sineiro");
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            Enemy side = Dummy("mumia", feet + new Vector3(0f, 0.1f, -4.4f), 60f);
            Enemy far = Dummy("mumia", feet + new Vector3(0f, 0.1f, 6.6f), 60f);
            group.Add(side);
            group.Add(far);
            yield return new WaitForSeconds(0.3f);
            float before = side.health.Value;
            float beyond = far.health.Value;
            MeleeAct act = player.weapon.act;
            act.Stop();
            yield return new WaitForSeconds(1.6f);
            bool calm = !side.isStaggered;
            beginMove.Invoke(player.weapon, new object[] { 2, Time.time, 0f });
            yield return new WaitForSeconds(act.move.contact * act.length + 0.12f);
            bool dizzy = side.isStaggered;
            float hurt = before - side.health.Value;
            float expected = player.weapon.heldWeapon.meleeDamage * act.art.combo[2].tollDamage;
            Expect(calm && dizzy && Mathf.Abs(hurt - expected) < expected * 0.25f && beyond - far.health.Value < 0.5f, $"badalada: atrás do jogador a 4,4 m (braços a 3,6 m) tonto={dizzy} e {hurt:0} de dano (esperado {expected:0}); a 6,6 m {beyond - far.health.Value:0}");
            yield return new WaitForSeconds(0.8f);
            Sweep(group);
        }

        static IEnumerator OathRules(PlayerAgent player, Vector3 feet, List<Enemy> group)
        {
            yield return Equip(player, "lamina_juramento");
            MeleeAct act = player.weapon.act;
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            Enemy foe = Dummy("mumia", feet + new Vector3(0f, 0.1f, 2f), 60f);
            Enemy ahead = Dummy("mumia", feet + new Vector3(2f, 0.1f, 4.4f), 60f);
            Enemy behind = Dummy("mumia", feet + new Vector3(0f, 0.1f, -3f), 60f);
            group.Add(foe);
            group.Add(ahead);
            group.Add(behind);
            player.vitals.godMode = false;
            player.vitals.ServerReviveFull();
            yield return new WaitForSeconds(5.3f);
            foreach (Enemy one in group) one.HoldAttack(9f);
            float aheadBefore = ahead.health.Value;
            float behindBefore = behind.health.Value;
            float full = player.vitals.health.Value;
            wantAim = true;
            float limit = Time.time + 2f;
            while (Time.time < limit && !act.guarding) yield return null;
            yield return null;
            foe.Hurt(player, 20f, Vector3.back, DamageSource.Melee);
            yield return null;
            yield return null;
            bool safe = Mathf.Approximately(full, player.vitals.health.Value);
            Expect(safe && ahead.isStaggered && !behind.isStaggered && aheadBefore - ahead.health.Value > 15f && behindBefore - behind.health.Value < 0.5f, $"clarão: aparou={safe}, quem estava à frente tonto={ahead.isStaggered} com {aheadBefore - ahead.health.Value:0} de dano, atrás tonto={behind.isStaggered}");
            yield return new WaitForSeconds(0.9f);
            float before = player.vitals.health.Value;
            float breath = player.vitals.currentStamina;
            foe.Hurt(player, 20f, Vector3.back, DamageSource.Bullet);
            yield return new WaitForSeconds(0.1f);
            float shot = before - player.vitals.health.Value;
            float spent = breath - player.vitals.currentStamina;
            before = player.vitals.health.Value;
            behind.Hurt(player, 20f, Vector3.forward, DamageSource.Bullet);
            yield return new WaitForSeconds(0.1f);
            float back = before - player.vitals.health.Value;
            Expect(Mathf.Abs(shot - 20f * (1f - act.art.shotBlock)) < 0.6f && Mathf.Abs(back - 20f) < 0.6f && spent > 1f, $"escudo contra bala: passou {shot:0.0} de 20 pela frente (gastou {spent:0} de fôlego) e {back:0.0} pelas costas");
            wantAim = false;
            player.vitals.godMode = true;
            player.vitals.ServerReviveFull();
            yield return new WaitForSeconds(2.4f);
            Sweep(group);
            foe = Dummy("mumia", feet + new Vector3(0f, 0.1f, 1.9f), 60f);
            group.Add(foe);
            yield return new WaitForSeconds(0.3f);
            before = foe.health.Value;
            yield return Blow(player, 2, group);
            Expect(before - foe.health.Value > player.weapon.heldWeapon.meleeDamage * 0.7f, $"escudada: {before - foe.health.Value:0} de dano");
            Sweep(group);
        }

        static IEnumerator ScytheRules(PlayerAgent player, Vector3 feet, List<Enemy> group)
        {
            yield return Equip(player, "foice_lume");
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            Enemy far = Dummy("mumia", feet + new Vector3(0.6f, 0.1f, 3.7f), 60f);
            Enemy close = Dummy("mumia", feet + new Vector3(-0.5f, 0.1f, 1.5f), 60f);
            group.Add(far);
            group.Add(close);
            yield return new WaitForSeconds(0.4f);
            float farStart = Flat(far.transform.position - player.transform.position);
            float closeStart = Flat(close.transform.position - player.transform.position);
            yield return Blow(player, 0, group);
            yield return new WaitForSeconds(0.3f);
            float farEnd = Flat(far.transform.position - player.transform.position);
            float closeEnd = Flat(close.transform.position - player.transform.position);
            Expect(farEnd < farStart - 0.55f && farEnd > 1.2f && Mathf.Abs(closeEnd - closeStart) < 1.2f, $"ceifa puxa: de {farStart:0.0} m para {farEnd:0.0} m; quem estava perto foi de {closeStart:0.0} para {closeEnd:0.0}");
            Sweep(group);
            player.vitals.godMode = false;
            player.vitals.ApplyDamage(new DamageInfo(40f, feet, Vector3.zero, DamageSource.Debug));
            player.vitals.godMode = true;
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            for (int i = -1; i <= 1; i++) group.Add(Dummy("mumia", feet + new Vector3(i * 1.2f, 0.1f, 2f), 0.4f));
            yield return new WaitForSeconds(0.2f);
            float life = player.vitals.health.Value;
            yield return Blow(player, 0, group);
            float gained = player.vitals.health.Value - life;
            Expect(gained >= 17f && gained < 24f, $"colheita: 3 inimigos ceifados devolveram {gained:0.0} de vida");
            Sweep(group);
        }

        static float Flat(Vector3 offset)
        {
            offset.y = 0f;
            return offset.magnitude;
        }
    }
}
