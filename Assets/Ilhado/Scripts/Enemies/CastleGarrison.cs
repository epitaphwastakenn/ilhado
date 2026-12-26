using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class CastleGarrison : EnemyCamp
    {
        const float wakeRange = 92f;
        const float sleepRange = 128f;
        const float returnNear = 46f;
        const float tickSeconds = 0.35f;
        const float storeyWeight = 1.4f;
        const int crowd = 24;
        const int callsPerTick = 2;

        public sealed class Post
        {
            public AbismoPost plan;
            public Enemy enemy;
            public bool placed;
            public float empty;
        }

        readonly List<Post> posts = new List<Post>();
        float tickTimer;
        int turn;

        public IReadOnlyList<Post> places => posts;
        public int awakeCount { get; private set; }

        public static CastleGarrison CreateFor(PoiSite site, IReadOnlyList<AbismoPost> plan)
        {
            CastleGarrison garrison = null;
            for (int i = 0; i < plan.Count; i++)
            {
                if (plan[i].poi != site.info.index) continue;
                if (Game.enemies == null || Game.enemies.PrefabFor(plan[i].enemyId) == null)
                {
                    Debug.LogWarning("[Abismo] Posto com inimigo desconhecido: " + plan[i].enemyId);
                    continue;
                }
                if (garrison == null)
                {
                    garrison = Make<CastleGarrison>("Guarnição de " + site.info.name, site.info.position, site.info.radius, new[] { plan[i].enemyId }, 0);
                    garrison.alertRadius = 26f;
                }
                garrison.posts.Add(new Post { plan = plan[i] });
            }
            return garrison;
        }

        public static CastleGarrison CreateWild(List<AbismoPost> plan) => CreateLoose("Bichos soltos", plan);

        public static CastleGarrison CreateTest(List<AbismoPost> plan) => CreateLoose("Guarnição de prova", plan);

        static CastleGarrison CreateLoose(string label, List<AbismoPost> plan)
        {
            if (plan.Count == 0) return null;
            CastleGarrison garrison = Make<CastleGarrison>(label, plan[0].position, 40f, new[] { plan[0].enemyId }, 0);
            garrison.alertRadius = 26f;
            for (int i = 0; i < plan.Count; i++) garrison.posts.Add(new Post { plan = plan[i] });
            return garrison;
        }

        void LateUpdate()
        {
            if (!Game.isServer || Game.world == null || posts.Count == 0) return;
            tickTimer -= Time.deltaTime;
            if (tickTimer > 0f) return;
            tickTimer = tickSeconds;
            awakeCount = 0;
            for (int i = 0; i < posts.Count; i++) if (Review(posts[i])) awakeCount++;
            int calls = 0;
            for (int i = 0; i < posts.Count && calls < callsPerTick && awakeCount < crowd; i++)
            {
                turn = (turn + 1) % posts.Count;
                Post post = posts[turn];
                if (post.placed || post.empty > 0f) continue;
                float nearest = Nearest(post.plan.position);
                if (nearest > wakeRange) continue;
                Stand(post);
                calls++;
            }
        }

        bool Review(Post post)
        {
            if (!post.placed)
            {
                if (post.empty <= 0f) return false;
                if (Nearest(post.plan.position) > returnNear) post.empty -= tickSeconds;
                return false;
            }
            bool there = post.enemy != null && post.enemy.IsSpawned;
            if (!there || !post.enemy.isAlive)
            {
                post.placed = false;
                post.enemy = null;
                post.empty = Random.Range(respawnMin, respawnMax) * 1.3f;
                return false;
            }
            if (post.enemy.target != null || Nearest(post.enemy.transform.position) < sleepRange || Nearest(post.plan.position) < sleepRange) return true;
            Forget(post.enemy);
            post.enemy.NetworkObject.Despawn(true);
            post.enemy = null;
            post.placed = false;
            return false;
        }

        void Stand(Post post)
        {
            Vector3 point = post.plan.position;
            if (Physics.Raycast(point + Vector3.up * 1.2f, Vector3.down, out RaycastHit hit, 3f, Layers.groundMask, QueryTriggerInteraction.Ignore)) point = hit.point;
            Enemy enemy = Game.enemies.ServerSpawn(post.plan.enemyId, point + Vector3.up * 0.05f, HealthMultiplier(), true);
            if (enemy == null)
            {
                post.empty = respawnMax;
                return;
            }
            enemy.ServerAssignCamp(this, point, 3f);
            enemy.ServerFace(post.plan.yaw);
            enemy.patrolRadius = Mathf.Clamp(post.plan.leash * 0.12f, 0f, 5f);
            enemy.leashRange = Mathf.Max(8f, post.plan.leash);
            post.enemy = enemy;
            post.placed = true;
            Enlist(enemy);
        }

        static float Nearest(Vector3 point)
        {
            float best = float.MaxValue;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive) continue;
                Vector3 offset = player.transform.position - point;
                offset.y *= storeyWeight;
                best = Mathf.Min(best, offset.magnitude);
            }
            return best;
        }
    }
}
