using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71BDESERTO
    {
        static Enemy Bring(string id, PlayerAgent prey, Vector3 spot, float distance, bool hunts = true)
        {
            Vector3 den = spot + Vector3.forward * distance;
            den.y = Game.terrain.GetHeight(den.x, den.z);
            Enemy enemy = Game.enemies.ServerSpawn(id, den, 1f);
            if (enemy == null) return null;
            enemy.ServerFace(spot - den);
            if (hunts) enemy.ServerHunt(prey);
            return enemy;
        }

        static int Living(string id)
        {
            int count = 0;
            foreach (Enemy enemy in Game.enemies.active) if (enemy != null && enemy.isAlive && enemy.enemyId == id) count++;
            return count;
        }

        static IEnumerator Host(PlayerAgent prey, string who)
        {
            Vector3 spot = Open();
            Clear();
            yield return Fresh(prey, spot);
            Enemy enemy = Bring("cientista", prey, spot, 6f);
            Check(enemy != null, "prefab cientista");
            if (enemy == null) yield break;
            float health = prey.vitals.health.Value;
            yield return Until(() => enemy.special.phase.Value == 1, 20f);
            Check(enemy.special.phase.Value == 1, $"{who}: cientista arma o chicote a {Flat(enemy.transform.position - prey.transform.position).magnitude:0.0} m");
            yield return Until(() => enemy.special.phase.Value != 1, 4f);
            float lost = health - prey.vitals.health.Value;
            Check(lost > 5f && lost < 40f, $"{who}: chicote tirou {lost:0} de vida, puxou {Flat(prey.transform.position - spot).magnitude:0.0} m");
            Clear();
            yield return Fresh(prey, spot);
            enemy = Bring("cientista", prey, spot, 7f, false);
            enemy.ApplyDamage(new DamageInfo(enemy.health.Value + 5f, enemy.transform.position + Vector3.up * 0.9f, Vector3.forward, DamageSource.Bullet));
            yield return new WaitForSeconds(2f);
            Check(Living("parasita") == 1, $"morto pelo corpo: nasce {Living("parasita")} parasita");
            Clear();
            yield return new WaitForSeconds(0.5f);
            enemy = Bring("cientista", prey, spot, 7f, false);
            yield return new WaitForSeconds(0.5f);
            Vector3 bloom = enemy.transform.TransformPoint(enemy.headCenter);
            Check(enemy.IsHeadshot(bloom), $"flor é o ponto fraco, a {bloom.y - enemy.transform.position.y:0.00} m do chão");
            enemy.ApplyDamage(new DamageInfo(enemy.health.Value + 5f, bloom, Vector3.forward, DamageSource.Bullet, true));
            yield return new WaitForSeconds(2f);
            Check(Living("parasita") == 0, $"morto pela flor: nascem {Living("parasita")} parasitas");
            Clear();
        }
    }
}
