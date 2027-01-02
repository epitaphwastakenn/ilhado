using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class CastleGarrison : EnemyCamp
    {
        const float returnNear = 46f;
        const float tickSeconds = 0.35f;
        const float storeyWeight = 1.4f;
        const int crowd = 24;
        const int callsPerTick = 2;
        const float swapGap = 26f;
        const float plainSight = 22f;
        const float farSight = 80f;
        const float shySeconds = 4f;
        const float denWake = 46f;
        const float denSleep = 70f;
        const float denStorey = 3f;

        public sealed class Post
        {
            public AbismoPost plan;
            public Enemy enemy;
            public bool placed;
            public float empty;
            public float watched;
        }

        readonly List<Post> posts = new List<Post>();
        float tickTimer;
        float wakeRange = 92f;
        float sleepRange = 128f;
        float den;

        public IReadOnlyList<Post> places => posts;
        public int awakeCount { get; private set; }

        public static CastleGarrison CreateFor(PoiSite site, IReadOnlyList<AbismoPost> plan)
        {
            CastleGarrison garrison = null;
            for (int i = 0; i < plan.Count; i++)
            {
                if (plan[i].poi != site.info.index || plan[i].enemyId == SeaSystem.guardPost) continue;
                if (Game.enemies == null || Game.enemies.PrefabFor(plan[i].enemyId) == null)
                {
                    Debug.LogWarning("[Abismo] Posto com inimigo desconhecido: " + plan[i].enemyId);
                    continue;
                }
                if (garrison == null)
                {
                    garrison = Make<CastleGarrison>("Guarnição de " + site.info.name, site.info.position, site.info.radius, new[] { plan[i].enemyId }, 0);
                    garrison.alertRadius = 26f;
                    garrison.Nest(site.rule != null ? site.rule.wish.den : 0f);
                }
                garrison.posts.Add(new Post { plan = plan[i] });
            }
            return garrison;
        }

        void Nest(float hearing)
        {
            if (hearing <= 0f) return;
            den = hearing;
            wakeRange = denWake;
            sleepRange = denSleep;
        }

        protected override bool Reaches(Enemy member, Vector3 origin)
        {
            if (den <= 0f) return base.Reaches(member, origin);
            Vector3 offset = member.transform.position - origin;
            return Mathf.Abs(offset.y) < denStorey && offset.x * offset.x + offset.z * offset.z < den * den;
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
            for (int call = 0; call < callsPerTick; call++)
            {
                Post next = Waiting(out float near);
                if (next == null) break;
                if (awakeCount >= crowd)
                {
                    Post spare = Spare(near);
                    if (spare == null) break;
                    Dismiss(spare);
                    awakeCount--;
                }
                Stand(next);
                awakeCount++;
            }
        }

        Post Waiting(out float near)
        {
            Post found = null;
            near = wakeRange;
            for (int i = 0; i < posts.Count; i++)
            {
                Post post = posts[i];
                if (post.placed || post.empty > 0f) continue;
                float away = Nearest(post.plan.position);
                if (away >= near) continue;
                if (away < plainSight && post.watched < shySeconds && Seen(post.plan.position))
                {
                    post.watched += tickSeconds;
                    continue;
                }
                near = away;
                found = post;
            }
            return found;
        }

        Post Spare(float near)
        {
            Post found = null;
            float best = near + swapGap;
            for (int i = 0; i < posts.Count; i++)
            {
                Post post = posts[i];
                if (!post.placed || post.enemy == null || post.enemy.target != null) continue;
                float away = Nearest(post.enemy.transform.position);
                if (away <= best || away < farSight && Seen(post.enemy.transform.position)) continue;
                best = away;
                found = post;
            }
            return found;
        }

        static bool Seen(Vector3 point)
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player != null && player.isAlive && !Physics.Linecast(player.eyePosition, point + Vector3.up * 1.2f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return true;
            }
            return false;
        }

        void Dismiss(Post post)
        {
            Forget(post.enemy);
            post.enemy.NetworkObject.Despawn(true);
            post.enemy = null;
            post.placed = false;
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
            Dismiss(post);
            return false;
        }

        void Stand(Post post)
        {
            Vector3 point = post.plan.position;
            if (Physics.Raycast(point + Vector3.up * 1.2f, Vector3.down, out RaycastHit hit, 3f, Layers.groundMask, QueryTriggerInteraction.Ignore)) point = hit.point;
            Enemy enemy = Game.enemies.ServerSpawn(post.plan.enemyId, point + Vector3.up * 0.05f, HealthMultiplier() * (post.plan.sturdy > 0.5f ? post.plan.sturdy : 1f), true);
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
            post.watched = 0f;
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
