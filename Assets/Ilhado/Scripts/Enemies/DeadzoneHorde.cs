using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class DeadzoneHorde : EnemyCamp
    {
        public const string walkerId = "zumbi";
        public const string runnerId = "zumbi_corredor";
        public const string bloaterId = "zumbi_inchado";
        public const string bruteId = "mutante_brutal";

        const float furnitureHeight = 0.3f;
        const float wakeRange = 34f;
        const float outpostWakeRange = 64f;
        const float sleepRange = 74f;
        const float crowdRange = 24f;
        const float openViewRange = 46f;
        const float viewRange = 90f;
        const float outpostDistance = 40f;
        const float coverSpread = 5f;
        const float closeRange = 8f;
        const float storeyWeight = 2.2f;
        const float leash = 46f;
        const float lairLeash = 40f;
        const float surroundings = 46f;
        const float regrowSeconds = 240f;
        const float tickSeconds = 0.3f;
        const int crowd = 26;
        const int coverTries = 4;
        const int callsPerTick = 3;

        public sealed class Seat
        {
            public string enemyId;
            public Vector3 den;
            public float spread;
            public bool lair;
            public bool outpost;
            public Enemy enemy;
            public bool placed;
            public bool cleared;
        }

        readonly List<Seat> seats = new List<Seat>();
        float tickTimer;
        float quietSeconds;
        int turn;

        public int seatCount => seats.Count;
        public IReadOnlyList<Seat> places => seats;
        public int awakeCount { get; private set; }

        public static DeadzoneHorde CreateFor(PoiSite site)
        {
            if (Game.enemies == null || Game.enemies.PrefabFor(walkerId) == null) return null;
            DeadzoneHorde horde = Make<DeadzoneHorde>("Criaturas da Zona Morta", site.info.position, Deadzone.radius, new[] { walkerId }, 0);
            horde.alertRadius = 14f;
            IReadOnlyList<Deadzone.Shelter> shelters = Deadzone.shelters;
            for (int i = 0; i < shelters.Count; i++)
            {
                DeadzoneSet set = shelters[i].set;
                if (set == null) continue;
                for (int k = 0; k < set.dens.Length; k++) horde.Settle(shelters[i], set.dens[k], false);
                for (int k = 0; k < set.lairs.Length; k++) horde.Settle(shelters[i], set.lairs[k], true);
            }
            return horde;
        }

        public static string Resolve(string kind, bool lair)
        {
            string id = kind;
            if (kind == "corredor") id = runnerId;
            else if (kind == "inchado") id = bloaterId;
            else if (kind == "brutal") id = bruteId;
            if (!string.IsNullOrEmpty(id) && Game.enemies.PrefabFor(id) != null) return id;
            return lair && Game.enemies.PrefabFor(bruteId) != null ? bruteId : walkerId;
        }

        void Settle(Deadzone.Shelter shelter, DeadzoneSet.Spot spot, bool lair)
        {
            int amount = lair ? 1 : Mathf.Clamp(Mathf.RoundToInt(spot.size.y), 1, 6);
            string id = Resolve(spot.kind, lair);
            for (int i = 0; i < amount; i++) seats.Add(new Seat { enemyId = id, den = shelter.World(spot.position), spread = Mathf.Clamp(spot.size.x, 0.6f, 8f), lair = lair, outpost = Deadzone.Distance(shelter.position) > outpostDistance });
        }

        void LateUpdate()
        {
            if (!Game.isServer || Game.world == null || seats.Count == 0) return;
            tickTimer -= Time.deltaTime;
            if (tickTimer > 0f) return;
            tickTimer = tickSeconds;
            quietSeconds = Visited() ? 0f : quietSeconds + tickSeconds;
            bool regrown = quietSeconds >= regrowSeconds;
            awakeCount = 0;
            for (int i = 0; i < seats.Count; i++) if (Review(seats[i], regrown)) awakeCount++;
            if (quietSeconds > 0f) return;
            int calls = 0;
            for (int i = 0; i < seats.Count && calls < callsPerTick; i++)
            {
                turn = (turn + 1) % seats.Count;
                if (!Ready(seats[turn])) continue;
                if (Rouse(seats[turn])) return;
                calls++;
            }
        }

        bool Visited()
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i] != null && players[i].isAlive && Deadzone.Distance(players[i].transform.position) < Deadzone.radius + surroundings) return true;
            }
            return false;
        }

        bool Review(Seat seat, bool regrown)
        {
            if (seat.placed)
            {
                bool there = seat.enemy != null && seat.enemy.IsSpawned;
                if (!there || !seat.enemy.isAlive)
                {
                    seat.placed = false;
                    seat.cleared = true;
                    seat.enemy = null;
                }
                else if (seat.enemy.target == null && Nearest(seat.enemy.transform.position, seat.outpost) > sleepRange && Nearest(seat.den, seat.outpost) > sleepRange)
                {
                    Forget(seat.enemy);
                    seat.enemy.NetworkObject.Despawn(true);
                    seat.enemy = null;
                    seat.placed = false;
                }
            }
            if (regrown) seat.cleared = false;
            return seat.placed;
        }

        bool Ready(Seat seat)
        {
            if (seat.placed || seat.cleared) return false;
            float nearest = Nearest(seat.den, seat.outpost);
            return nearest <= (seat.outpost ? outpostWakeRange : wakeRange) && nearest >= closeRange && (awakeCount < crowd || nearest <= crowdRange);
        }

        static bool Cover(Seat seat, out Vector3 point)
        {
            point = SpotNear(seat.den, seat.spread);
            if (seat.outpost && Nearest(seat.den, true) > openViewRange || !Seen(point)) return true;
            for (int attempt = 0; attempt < coverTries && !seat.lair; attempt++)
            {
                point = SpotNear(seat.den, Mathf.Max(seat.spread, coverSpread));
                if (Nearest(point, seat.outpost) >= closeRange && !Seen(point)) return true;
            }
            return false;
        }

        bool Rouse(Seat seat)
        {
            if (!Cover(seat, out Vector3 point)) return false;
            Enemy enemy = Game.enemies.ServerSpawn(seat.enemyId, point, HealthMultiplier(), true);
            if (enemy == null)
            {
                seat.cleared = true;
                return true;
            }
            enemy.ServerJoinZone();
            enemy.ServerAssignCamp(this, seat.den, seat.lair ? 6f : Mathf.Max(3f, seat.spread * 1.5f));
            enemy.leashRange = seat.lair ? lairLeash : leash;
            seat.enemy = enemy;
            seat.placed = true;
            Enlist(enemy);
            return true;
        }

        static float Nearest(Vector3 point, bool outpost)
        {
            float best = float.MaxValue;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive) continue;
                Vector3 offset = player.transform.position - point;
                if (!outpost) offset.y *= storeyWeight;
                best = Mathf.Min(best, offset.magnitude);
            }
            return best;
        }

        static bool Seen(Vector3 feet)
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || (player.transform.position - feet).sqrMagnitude > viewRange * viewRange) continue;
                if (Clear(player.eyePosition, feet + Vector3.up * 1.7f) || Clear(player.eyePosition, feet + Vector3.up * 0.6f)) return true;
            }
            return false;
        }

        static bool Clear(Vector3 eye, Vector3 point) => !Physics.Linecast(eye, point, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore);

        public static Vector3 SpotNear(Vector3 den, float spread)
        {
            for (int attempt = 0; attempt < 14; attempt++)
            {
                Vector2 offset = Random.insideUnitCircle * spread;
                Vector3 point = den + new Vector3(offset.x, 0f, offset.y);
                if (!Physics.Raycast(point + Vector3.up * 1.6f, Vector3.down, out RaycastHit hit, 4.2f, Layers.groundMask, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.75f) continue;
                if (Mathf.Abs(hit.point.y - den.y) > furnitureHeight + 0.5f || hit.point.y > den.y + furnitureHeight) continue;
                if (Physics.Linecast(den + Vector3.up * 1.2f, hit.point + Vector3.up * 1.2f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                Vector3 bottom = hit.point + Vector3.up * 0.75f;
                if (Physics.CheckCapsule(bottom, bottom + Vector3.up * 1f, 0.5f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                return hit.point;
            }
            return den;
        }
    }
}
