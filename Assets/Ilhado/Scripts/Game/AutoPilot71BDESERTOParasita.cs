using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71BDESERTO
    {
        static IEnumerator Latched(PlayerAgent prey, Vector3 spot, System.Action<EnemyBehaviourParasite> done)
        {
            Clear();
            yield return Fresh(prey, spot);
            Vector3 den = spot + Vector3.forward * 5.5f;
            den.y = Game.terrain.GetHeight(den.x, den.z);
            Enemy enemy = Game.enemies.ServerSpawn("parasita", den, 1f);
            var parasite = enemy != null ? enemy.GetComponent<EnemyBehaviourParasite>() : null;
            if (parasite == null) yield break;
            enemy.ServerHunt(prey);
            yield return Until(() => parasite == null || parasite.phase.Value == 3, 25f);
            bool stuck = parasite != null && parasite.phase.Value == 3;
            Check(stuck, "parasita salta e gruda" + (stuck || parasite == null ? string.Empty : $": fase {parasite.phase.Value}, a {Flat(parasite.transform.position - prey.transform.position).magnitude:0.0} m, alvo {enemy.target != null}, vida do jogador {prey.vitals.health.Value:0}"));
            done(stuck ? parasite : null);
        }

        static IEnumerator Parasite(PlayerAgent prey, string who)
        {
            Vector3 spot = Open();
            EnemyBehaviourParasite parasite = null;
            yield return Latched(prey, spot, found => parasite = found);
            if (parasite == null) yield break;
            float health = prey.vitals.health.Value;
            float began = Time.time;
            if (prey.isLocal)
            {
                prey.cameraRig.SetThirdPerson(false);
                yield return new WaitForSeconds(0.5f);
                pilot.Shot("parasita_c_primeira_pessoa");
                Vector3 side = prey.transform.position + Vector3.up * 1.15f;
                pilot.DroneShot("parasita_c_no_jogador", side + prey.transform.right * 1.9f + prey.transform.forward * 0.9f, side, 50f, 300f);
                yield return new WaitForSeconds(0.25f);
                pilot.Shot("parasita_c_primeira_pessoa_2");
            }
            Vector3 start = prey.transform.position;
            float farthest = 0f;
            bool mashes = !prey.isLocal;
            while (parasite != null && parasite.phase.Value == 3 && Time.time - began < 9f)
            {
                farthest = Mathf.Max(farthest, Flat(prey.transform.position - start).magnitude);
                yield return null;
            }
            float held = Time.time - began;
            float lost = health - prey.vitals.health.Value;
            Check(lost > 2f && lost < 45f && held < 6f && farthest < 1.2f, $"{who}: grudado {held:0.0} s ({(mashes ? "apertando E" : "sem reagir")}), tirou {lost:0} de vida, empurrou {farthest:0.00} m");
            yield return new WaitForSeconds(0.4f);
            Check(parasite != null && Flat(parasite.transform.position - prey.transform.position).magnitude > 0.35f, $"{who}: caiu fora do corpo");
            if (mashes) yield break;
            yield return new WaitForSeconds(6f);
            yield return Latched(prey, spot, found => parasite = found);
            if (parasite == null) yield break;
            began = Time.time;
            int presses = 0;
            while (parasite.phase.Value == 3 && Time.time - began < 5f)
            {
                GameInput.SimulatePress(GameButton.Interact);
                presses++;
                yield return new WaitForSeconds(0.16f);
            }
            Check(presses > 3 && presses < 14 && parasite.phase.Value != 3, $"{who}: E arranca com {presses} toques em {Time.time - began:0.0} s");
            yield return new WaitForSeconds(6f);
            yield return Latched(prey, spot, found => parasite = found);
            if (parasite == null) yield break;
            EnemyBehaviourParasite.ServerSwing(prey);
            bool stayed = parasite.phase.Value == 3;
            EnemyBehaviourParasite.ServerSwing(prey);
            Check(stayed && parasite.phase.Value == 4, $"{who}: dois golpes corpo a corpo arrancam");
            yield return new WaitForSeconds(6f);
            yield return Latched(prey, spot, found => parasite = found);
            if (parasite == null) yield break;
            Enemy enemy = parasite.GetComponent<Enemy>();
            enemy.ApplyDamage(new DamageInfo(12f, enemy.center, Vector3.forward, DamageSource.Bullet));
            Check(parasite.phase.Value == 4, $"{who}: tiro de amigo arranca");
            enemy.ServerKill();
            yield return new WaitForSeconds(0.5f);
            Check(!enemy.isAlive, "parasita morre");
        }
    }
}
