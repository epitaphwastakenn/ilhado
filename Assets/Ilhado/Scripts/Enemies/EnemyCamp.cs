using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class EnemyCamp : MonoBehaviour
    {
        public Vector3 center;
        public float radius = 10f;
        public string[] enemyIds = new string[0];
        public int count = 4;
        public float respawnMin = 120f;
        public float respawnMax = 200f;
        public float blockRadius = 50f;
        public float alertRadius = 22f;

        readonly List<Enemy> members = new List<Enemy>();
        float respawnTimer;
        float checkTimer;
        bool sawWorld;

        public IReadOnlyList<Enemy> alive => members;

        public static EnemyCamp Create(Vector3 center, float radius, string[] enemyIds, int count)
        {
            EnemyCamp camp = Make<EnemyCamp>("Acampamento Inimigo", center, radius, enemyIds, count);
            camp.Fill();
            return camp;
        }

        protected static T Make<T>(string label, Vector3 center, float radius, string[] enemyIds, int count) where T : EnemyCamp
        {
            var go = new GameObject(label);
            if (Game.enemies != null) go.transform.SetParent(Game.enemies.transform, false);
            go.transform.position = center;
            T camp = go.AddComponent<T>();
            camp.center = center;
            camp.radius = Mathf.Max(3f, radius);
            camp.enemyIds = enemyIds ?? new string[0];
            camp.count = Mathf.Max(0, count);
            camp.respawnTimer = Random.Range(camp.respawnMin, camp.respawnMax);
            return camp;
        }

        void OnEnable()
        {
            GameEvents.sessionEnded += OnSessionEnded;
        }

        void OnDisable()
        {
            GameEvents.sessionEnded -= OnSessionEnded;
        }

        void OnDestroy()
        {
            NetworkManager network = NetworkManager.Singleton;
            if (network == null || !network.IsListening || !network.IsServer || network.ShutdownInProgress) return;
            for (int i = members.Count - 1; i >= 0; i--)
            {
                if (i >= members.Count) continue;
                Enemy member = members[i];
                if (member != null && member.IsSpawned && member.NetworkObject != null) member.NetworkObject.Despawn(true);
            }
            members.Clear();
        }

        void OnSessionEnded()
        {
            Destroy(gameObject);
        }

        void Update()
        {
            if (!Game.isServer)
            {
                Destroy(gameObject);
                return;
            }
            if (Game.world != null) sawWorld = true;
            else if (sawWorld)
            {
                Destroy(gameObject);
                return;
            }
            checkTimer -= Time.deltaTime;
            if (checkTimer > 0f) return;
            checkTimer = 1f;
            Prune();
            if (members.Count >= count) return;
            respawnTimer -= 1f;
            if (respawnTimer > 0f || PlayerNear() || enemyIds.Length == 0) return;
            SpawnOne(enemyIds[Random.Range(0, enemyIds.Length)]);
            respawnTimer = Random.Range(respawnMin, respawnMax);
        }

        public void Alert(PlayerAgent target, Vector3 origin)
        {
            if (target == null) return;
            float sqr = alertRadius * alertRadius;
            for (int i = 0; i < members.Count; i++)
            {
                Enemy member = members[i];
                if (member == null || !member.isAlive || member.target != null) continue;
                if ((member.transform.position - origin).sqrMagnitude > sqr) continue;
                member.ServerAlert(target);
            }
        }

        public void Alarm(Enemy source, Vector3 point)
        {
            float sqr = alertRadius * alertRadius;
            for (int i = 0; i < members.Count; i++)
            {
                Enemy member = members[i];
                if (member == null || member == source || !member.isAlive || member.mood != EnemyMood.Patrol) continue;
                if ((member.transform.position - source.transform.position).sqrMagnitude > sqr) continue;
                Vector2 blur = Random.insideUnitCircle * 5f;
                member.Investigate(point + new Vector3(blur.x, 0f, blur.y), true);
            }
        }

        protected void Enlist(Enemy enemy) => members.Add(enemy);

        protected void Empty() => members.Clear();

        public void Forget(Enemy enemy)
        {
            members.Remove(enemy);
        }

        protected void Fill()
        {
            if (enemyIds.Length == 0) return;
            Physics.SyncTransforms();
            int offset = Random.Range(0, enemyIds.Length);
            for (int i = members.Count; i < count; i++) SpawnOne(enemyIds[(i + offset) % enemyIds.Length]);
        }

        protected virtual void SpawnOne(string enemyId)
        {
            EnemyManager manager = Game.enemies;
            if (manager == null || string.IsNullOrEmpty(enemyId)) return;
            Vector3 spot = FindSpot();
            if (Deadzone.Contains(spot, EnemyManager.zoneClearance)) return;
            Enemy enemy = manager.ServerSpawn(enemyId, spot, HealthMultiplier());
            if (enemy == null) return;
            enemy.ServerAssignCamp(this, center, radius);
            members.Add(enemy);
        }

        Vector3 FindSpot()
        {
            TerrainGenerator terrain = Game.terrain;
            for (int attempt = 0; attempt < 10; attempt++)
            {
                Vector2 offset = Random.insideUnitCircle * (radius * 0.8f);
                var point = new Vector3(center.x + offset.x, center.y, center.z + offset.y);
                if (terrain != null && terrain.isGenerated)
                {
                    if (!terrain.IsLand(point.x, point.z) || Deadzone.Contains(point, EnemyManager.zoneClearance)) continue;
                    point.y = terrain.GetHeight(point.x, point.z);
                    if (terrain.hasCeiling && attempt < 9 && Mathf.Abs(point.y - center.y) > 4f) continue;
                }
                Vector3 bottom = point + Vector3.up * 0.9f;
                if (Physics.CheckCapsule(bottom, bottom + Vector3.up * 1f, 0.5f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                return point;
            }
            return center;
        }

        bool PlayerNear()
        {
            float sqr = blockRadius * blockRadius;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player != null && player.isAlive && (player.transform.position - center).sqrMagnitude < sqr) return true;
            }
            return false;
        }

        protected static float HealthMultiplier()
        {
            WorldState world = Game.world;
            int day = world != null && world.IsSpawned ? world.day.Value : 1;
            return 1f + Mathf.Min(0.6f, 0.04f * Mathf.Max(0, day - 1));
        }

        void Prune()
        {
            for (int i = members.Count - 1; i >= 0; i--)
            {
                Enemy member = members[i];
                if (member == null || !member.IsSpawned || !member.isAlive) members.RemoveAt(i);
            }
        }
    }
}
