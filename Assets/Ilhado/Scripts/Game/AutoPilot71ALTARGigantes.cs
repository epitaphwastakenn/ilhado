using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71ALTAR
    {
        static IEnumerator Giants()
        {
            int limit = Mathf.Min(int.Parse(Option("altarLutas", "5")), ChallengeAltar.all.Count);
            float scale = float.Parse(Option("altarPressa", "2"), System.Globalization.CultureInfo.InvariantCulture);
            for (int index = 0; index < limit; index++)
            {
                yield return Visit(index);
                yield return Trial(index, scale);
            }
        }

        static float Gap()
        {
            float best = float.MaxValue;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = 0; i < all.Count; i++)
            {
                Enemy enemy = all[i];
                if (enemy != null && enemy.isAlive && enemy.isChampion) best = Mathf.Min(best, Planar(enemy.transform.position, player.transform.position) - enemy.attackRange - enemy.radius);
            }
            return best;
        }

        static IEnumerator Trial(int index, float scale)
        {
            string id = altar.guardianId;
            if (altar.phase != AltarState.Idle) altar.ServerEnter(AltarState.Idle);
            Vector3 crowded = altar.SpawnSpot(0);
            player.motor.Teleport(crowded + Vector3.up * 0.1f, Yaw(altar.transform.position - crowded));
            yield return new WaitForSeconds(0.3f);
            AltarSystem.instance.forcedRoll = 0.5f;
            AltarSystem.instance.ServerActivate(altar, player);
            yield return new WaitForSeconds(altar.summonTime + 0.4f);
            Check(altar.phase == AltarState.Active, $"altar {index} {id}: desafio ativo");
            Vector3 start = player.transform.position;
            float farthest = 0f;
            for (int i = 0; i < 6 && farthest < 3f; i++)
            {
                steer = Quaternion.Euler(0f, 0f, i * 60f) * Vector2.up;
                yield return new WaitForSeconds(0.9f);
                farthest = Mathf.Max(farthest, Planar(player.transform.position, start));
            }
            steer = Vector2.zero;
            Check(farthest >= 3f, $"altar {index} {id}: quem está onde o gigante nasce sai andando ({farthest:0.0} m)");
            var spots = new Dictionary<string, Vector3>
            {
                { "entre pilar e pedestal", Floor(Local(0f, 2.3f, 0f)) },
                { "atrás do pilar", Floor(Local(0f, 5.4f, 0f)) },
                { "ao lado do pilar", Floor(Local(30f, 3.9f, 0f)) },
                { "em cima do pedestal", altar.transform.position + Vector3.up * 2.4f }
            };
            Time.timeScale = scale;
            foreach (KeyValuePair<string, Vector3> spot in spots)
            {
                player.vitals.godMode = true;
                player.motor.Teleport(Floor(Local(60f, 15f, 0f)) + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(3f);
                player.vitals.godMode = false;
                player.vitals.ServerHeal(500f);
                player.motor.Teleport(spot.Value + Vector3.up * 0.1f, 0f);
                float health = player.vitals.health.Value;
                float began = Time.time;
                float first = -1f;
                float nearest = float.MaxValue;
                while (Time.time - began < 24f && first < 0f && player.isAlive)
                {
                    yield return null;
                    float now = player.vitals.health.Value;
                    float gap = Gap();
                    nearest = Mathf.Min(nearest, gap);
                    if (now < health - 5f && gap < 1.5f) first = Time.time - began;
                    if (now < 60f) player.vitals.ServerHeal(500f);
                    health = player.vitals.health.Value;
                    if (Planar(player.transform.position, spot.Value) > 1.2f) player.motor.Teleport(spot.Value + Vector3.up * 0.1f, 0f);
                }
                player.vitals.godMode = true;
                Check(first >= 0f, $"altar {index} {id}: gigante acerta o jogador {spot.Key} em {first:0.0} s (chegou a {Mathf.Max(0f, nearest):0.0} m do alcance)");
                if (!player.isAlive) break;
            }
            Time.timeScale = 1f;
            float worst = 0f;
            foreach (Enemy enemy in Game.enemies.active) if (enemy != null && enemy.isAlive) worst = Mathf.Max(worst, enemy.stuckSeconds);
            Tell($"altar {index} {id}: gigante mais parado {worst:0.0} s");
            KillAll();
            yield return new WaitForSeconds(1.5f);
        }
    }
}
