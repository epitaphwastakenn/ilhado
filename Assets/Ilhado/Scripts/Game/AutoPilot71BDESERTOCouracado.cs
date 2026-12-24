using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71BDESERTO
    {
        static float Wound(Enemy enemy, Vector3 from, float amount)
        {
            float before = enemy.health.Value;
            Vector3 way = Flat(enemy.transform.position - from).normalized;
            enemy.ApplyDamage(new DamageInfo(amount, enemy.transform.position - way * 0.7f + Vector3.up * 0.8f, way, DamageSource.Bullet));
            return before - enemy.health.Value;
        }

        static IEnumerator Bulwark(PlayerAgent prey, string who)
        {
            Vector3 spot = Open();
            Clear();
            yield return Fresh(prey, spot);
            Enemy enemy = Bring("couracado", prey, spot, 12f, false);
            Check(enemy != null, "prefab couraçado");
            if (enemy == null) yield break;
            yield return null;
            Vector3 ahead = enemy.transform.forward;
            float front = Wound(enemy, enemy.transform.position + ahead * 6f, 50f);
            float back = Wound(enemy, enemy.transform.position - ahead * 6f, 50f);
            Check(front > 0f && front < 8f && back > 55f, $"50 de dano: {front:0.0} na couraça, {back:0.0} nas costas");
            enemy.ServerHunt(prey);
            float health = prey.vitals.health.Value;
            yield return Until(() => enemy.special.phase.Value == 3, 25f);
            Check(enemy.special.phase.Value == 3, $"{who}: couraçado investe");
            Vector3 start = prey.transform.position;
            float farthest = 0f;
            for (float end = Time.time + 3.5f; Time.time < end;)
            {
                farthest = Mathf.Max(farthest, Flat(prey.transform.position - start).magnitude);
                yield return null;
            }
            Check(farthest < 7f && health - prey.vitals.health.Value < 75f, $"{who}: investida tirou {health - prey.vitals.health.Value:0} de vida e jogou {farthest:0.0} m");
            yield return Fresh(prey, prey.transform.position);
            health = prey.vitals.health.Value;
            yield return Until(() => enemy.special.phase.Value == 1, 25f);
            Check(enemy.special.phase.Value == 1, $"{who}: de perto ergue as placas para bater");
            yield return new WaitForSeconds(1.5f);
            float slam = health - prey.vitals.health.Value;
            Check(slam > 10f && slam < 60f, $"{who}: pancada tirou {slam:0} de vida");
            prey.vitals.godMode = true;
            var bulwark = (EnemyBehaviourBulwark)enemy.special;
            int bursts = bulwark.burstCount;
            for (float end = Time.time + 14f; Time.time < end && enemy.isAlive;)
            {
                Wound(enemy, enemy.transform.position - enemy.transform.forward * 6f, 40f);
                bursts = Mathf.Max(bursts, bulwark.burstCount);
                yield return new WaitForSeconds(0.25f);
            }
            Check(bursts == 2 && !enemy.isAlive, $"duas bolsas estouram antes da morte: {bursts}, morto {!enemy.isAlive}");
            yield return new WaitForSeconds(0.5f);
            prey.vitals.godMode = false;
            Clear();
        }
    }
}
