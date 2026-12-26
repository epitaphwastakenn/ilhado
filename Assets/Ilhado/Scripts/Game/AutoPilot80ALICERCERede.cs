using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80ALICERCERede
    {
        const float meeting = 26f;

        public static void Register()
        {
            AutoPilot.RegisterMode("abismoRede", (pilot, player, t) =>
            {
                if (t < 3f || !pilot.Once("abismoRede")) return;
                pilot.StartCoroutine(Run(pilot, player));
            });
            AutoPilot.ShareMode("abismoRede");
        }

        internal static string World()
        public static string World()
        {
            TerrainGenerator terrain = Game.terrain;
            double roof = 0d;
            for (float z = -600f; z <= 600f; z += 25f) for (float x = -600f; x <= 600f; x += 25f) roof += terrain.CeilingAt(x, z) * (1f + (x * 3f + z) * 0.0001f);
            double sites = 0d;
            foreach (CavernSite site in terrain.shape.cavernSites) sites += site.center.x * 3f + site.center.y * 7f + site.level + site.yaw;
            double posts = 0d;
            foreach (AbismoPost post in AbismoPlaces.posts) posts += post.position.x + post.position.y * 5f + post.position.z * 3f + post.yaw;
            return $"{AutoPilot5Gold.Describe()} teto={roof:0.00} lugares={sites:0.00} pecas={AbismoPlaces.stands.Count} postos={AbismoPlaces.posts.Count}/{posts:0.00} correntes={CavernUpdraft.all.Count} grutas={terrain.caves.Count}";
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            bool host = player.IsServer;
            if (host) player.vitals.godMode = true;
            pilot.Note("MUNDO " + World());
            yield return new WaitForSeconds(host ? 16f : 4f);
            if (AbismoPlaces.posts.Count > 0) yield return Guards(pilot, player, host);
            else pilot.Note("AVISO nenhuma peça com postos nesta montagem");
            if (!host) yield return Rise(pilot, player);
            yield return new WaitForSeconds(host ? 34f : 2f);
            pilot.Leave();
        }

        static IEnumerator Guards(AutoPilot pilot, PlayerAgent player, bool host)
        {
            AbismoPost first = AbismoPlaces.posts[0];
            Vector3 near = first.position + Quaternion.Euler(0f, first.yaw, 0f) * Vector3.forward * meeting;
            near.y = Game.terrain.GetHeight(near.x, near.z) + 0.4f;
            if (host) player.ServerTeleport(near, first.yaw + 180f);
            else player.motor.Teleport(near + Vector3.right * 2f, first.yaw + 180f);
            yield return new WaitForSeconds(host ? 7f : 12f);
            int seen = 0;
            int placed = 0;
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsInactive.Exclude))
            {
                if (!enemy.isAlive || (enemy.transform.position - near).sqrMagnitude > 90f * 90f) continue;
                seen++;
                foreach (AbismoPost post in AbismoPlaces.posts)
                {
                    Vector3 gap = enemy.transform.position - post.position;
                    if (Mathf.Abs(gap.y) > 0.8f || new Vector2(gap.x, gap.z).magnitude > 8f) continue;
                    placed++;
                    break;
                }
            }
            pilot.Note($"{(placed > 0 ? "OK" : "FALHA")} guarda vista por {(host ? "quem hospeda" : "quem entrou")}: {seen} inimigos por perto, {placed} na altura de um posto");
        }

        static IEnumerator Rise(AutoPilot pilot, PlayerAgent player)
        {
            if (CavernUpdraft.all.Count == 0)
            {
                pilot.Note("FALHA nenhuma corrente de lume no mundo");
                yield break;
            }
            CavernUpdraft draft = CavernUpdraft.all[0];
            Vector3 foot = draft.transform.position + Vector3.up * 0.6f;
            player.motor.Teleport(foot, 0f);
            float top = foot.y;
            for (float clock = 0f; clock < 7f; clock += Time.deltaTime)
            {
                top = Mathf.Max(top, player.transform.position.y);
                yield return null;
            }
            float before = player.vitals.health.Value;
            for (float clock = 0f; clock < 6f; clock += Time.deltaTime) yield return null;
            pilot.Note($"{(top - foot.y > 10f ? "OK" : "FALHA")} corrente de lume ergueu {top - foot.y:0.0} m quem entrou, vida {before:0} e depois {player.vitals.health.Value:0}");
        }
    }
}
