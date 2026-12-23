using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class DeadzoneOutpost : EnemyCamp
    {
        const float wakeRange = 92f;
        const float sleepRange = 128f;
        const float denSpread = 3.5f;
        const float regrowSeconds = 75f;
        const float leash = 46f;
        const float guardianRest = 900f;

        static readonly string[][] casts =
        {
            new[] { DeadzoneHorde.walkerId, DeadzoneHorde.walkerId, DeadzoneHorde.walkerId, DeadzoneHorde.runnerId },
            new[] { DeadzoneHorde.walkerId, DeadzoneHorde.runnerId, DeadzoneHorde.walkerId, DeadzoneHorde.walkerId, DeadzoneHorde.bloaterId },
            new[] { DeadzoneHorde.walkerId, DeadzoneHorde.runnerId, DeadzoneHorde.bloaterId, DeadzoneHorde.walkerId, DeadzoneHorde.runnerId },
            new[] { DeadzoneHorde.runnerId, DeadzoneHorde.bloaterId, DeadzoneHorde.walkerId, DeadzoneHorde.runnerId, DeadzoneHorde.walkerId, DeadzoneHorde.bloaterId }
        };

        readonly List<Vector3> dens = new List<Vector3>();
        int wanted;
        int spared;
        int turn;
        float sleptAt;
        float lookTimer;
        bool awake;
        Vector3 lair;
        bool guarded;
        Enemy guardian;
        bool guardianOut;
        float guardianAt;

        public int wantedCount => wanted;
        public bool isAwake => awake;

        public static DeadzoneOutpost CreateFor(DeadzoneDistrict place)
        {
            if (place.set == null || place.set.dens.Length == 0 || Game.enemies == null || Game.enemies.PrefabFor(DeadzoneHorde.walkerId) == null) return null;
            DeadzoneOutpost post = Make<DeadzoneOutpost>("Mortos: " + place.set.title, place.position, place.flat, casts[Mathf.Clamp(place.danger, 0, casts.Length - 1)], 0);
            post.respawnMin = 80f;
            post.respawnMax = 140f;
            post.blockRadius = place.flat + 22f;
            post.alertRadius = 16f;
            Quaternion facing = Quaternion.Euler(0f, place.yaw, 0f);
            for (int i = 0; i < place.set.dens.Length; i++) post.dens.Add(place.position + facing * place.set.dens[i].position);
            post.guarded = place.set.lairs.Length > 0 && Game.enemies.PrefabFor(DeadzoneHorde.bruteId) != null;
            if (post.guarded) post.lair = place.position + facing * place.set.lairs[0].position;
            post.wanted = Mathf.Min(post.dens.Count + 2 + place.danger, 9);
            post.spared = post.wanted;
            post.lookTimer = Random.value;
            return post;
        }

        void LateUpdate()
        {
            if (!Game.isServer || Game.world == null) return;
            lookTimer -= Time.deltaTime;
            if (lookTimer > 0f) return;
            lookTimer = 0.7f;
            float nearest = Nearest();
            if (!awake && nearest < wakeRange) Rouse();
            else if (awake && nearest > sleepRange) Rest();
            Guard(nearest);
        }

        void Guard(float nearest)
        {
            if (!guarded) return;
            if (guardianOut && (guardian == null || !guardian.IsSpawned || !guardian.isAlive))
            {
                guardianOut = false;
                guardian = null;
                guardianAt = Time.time + guardianRest;
            }
            if (!awake || guardianOut || Time.time < guardianAt || nearest < 24f) return;
            guardian = Game.enemies.ServerSpawn(DeadzoneHorde.bruteId, DeadzoneHorde.SpotNear(lair, 1.5f), HealthMultiplier(), true);
            if (guardian == null) return;
            guardianOut = true;
            guardian.ServerAssignCamp(this, lair, 6f);
            guardian.leashRange = leash;
        }

        float Nearest()
        {
            float best = float.MaxValue;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive) continue;
                Vector3 offset = player.transform.position - center;
                best = Mathf.Min(best, Mathf.Sqrt(offset.x * offset.x + offset.z * offset.z));
            }
            return best;
        }

        void Rouse()
        {
            awake = true;
            int grown = Mathf.FloorToInt((Time.time - sleptAt) / regrowSeconds);
            count = Mathf.Min(wanted, spared + grown);
            Fill();
            count = wanted;
        }

        void Rest()
        {
            awake = false;
            count = 0;
            sleptAt = Time.time;
            if (guardianOut && guardian != null && guardian.IsSpawned && guardian.isAlive)
            {
                guardian.NetworkObject.Despawn(true);
                guardianOut = false;
                guardian = null;
                guardianAt = 0f;
            }
            spared = 0;
            for (int i = alive.Count - 1; i >= 0; i--)
            {
                Enemy member = alive[i];
                if (member == null || !member.IsSpawned) continue;
                if (member.isAlive) spared++;
                member.NetworkObject.Despawn(true);
            }
            Empty();
        }

        protected override void SpawnOne(string enemyId)
        {
            Vector3 den = dens[turn++ % dens.Count];
            Enemy enemy = Game.enemies.ServerSpawn(enemyId, DeadzoneHorde.SpotNear(den, denSpread), HealthMultiplier(), true);
            if (enemy == null) return;
            enemy.ServerAssignCamp(this, den, 8f);
            enemy.leashRange = leash;
            Enlist(enemy);
        }
    }
}
