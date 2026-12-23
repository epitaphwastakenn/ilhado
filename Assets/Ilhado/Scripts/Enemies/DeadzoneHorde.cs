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

        const float denSpread = 5f;
        const float leash = 78f;
        const float furnitureHeight = 0.3f;

        static readonly string[] cast = { walkerId, walkerId, bloaterId, walkerId, runnerId, walkerId, walkerId, runnerId, walkerId, bloaterId, walkerId, runnerId, walkerId, walkerId, runnerId, walkerId, bloaterId, walkerId };

        readonly List<Vector3> dens = new List<Vector3>();
        readonly List<Vector3> lairs = new List<Vector3>();
        readonly Dictionary<int, Enemy> seats = new Dictionary<int, Enemy>();
        readonly Dictionary<int, float> vacant = new Dictionary<int, float>();
        public float bruteRespawn = 900f;

        public int seatCount => count;

        public static DeadzoneHorde CreateFor(PoiSite site)
        {
            if (Game.enemies == null || Game.enemies.PrefabFor(walkerId) == null) return null;
            DeadzoneHorde horde = Make<DeadzoneHorde>("Horda da Zona Morta", site.info.position, DeadzoneGround.radius, cast, cast.Length);
            horde.respawnMin = 40f;
            horde.respawnMax = 75f;
            horde.blockRadius = 0f;
            horde.alertRadius = 17f;
            DeadzoneSet set = Deadzone.set;
            if (set != null)
            {
                for (int i = 0; i < set.dens.Length; i++) horde.dens.Add(Deadzone.World(set.dens[i].position));
                for (int i = 0; i < set.lairs.Length; i++) horde.lairs.Add(Deadzone.World(set.lairs[i].position));
            }
            for (int i = 0; horde.dens.Count < 6; i++)
            {
                float angle = i * 1.05f;
                horde.dens.Add(site.info.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * DeadzoneGround.radius * 0.5f);
            }
            horde.count = cast.Length + Mathf.Max(1, horde.lairs.Count);
            horde.Fill();
            return horde;
        }

        string RoleOf(int seat) => seat < cast.Length ? cast[seat] : bruteId;

        protected override void SpawnOne(string enemyId)
        {
            int seat = NextSeat();
            if (seat < 0) return;
            string role = RoleOf(seat);
            bool brute = role == bruteId;
            Vector3 den = brute && lairs.Count > 0 ? lairs[(seat - cast.Length) % lairs.Count] : dens[seat % dens.Count];
            if (!brute && Watched(den)) den = QuietDen(den);
            if (Watched(den))
            {
                if (vacant.TryGetValue(seat, out float _)) vacant[seat] = Time.time + 12f;
                return;
            }
            Enemy enemy = Game.enemies.ServerSpawn(role, SpotNear(den, brute ? 1.5f : denSpread), HealthMultiplier(), true);
            if (enemy == null) return;
            enemy.ServerAssignCamp(this, den, brute ? 9f : 13f);
            enemy.leashRange = leash;
            seats[seat] = enemy;
            vacant.Remove(seat);
            Enlist(enemy);
        }

        int NextSeat()
        {
            for (int i = 0; i < count; i++)
            {
                bool taken = seats.TryGetValue(i, out Enemy enemy) && enemy != null && enemy.IsSpawned && enemy.isAlive;
                if (taken) continue;
                if (!seats.ContainsKey(i)) return i;
                if (!vacant.TryGetValue(i, out float free)) vacant[i] = free = Time.time + (RoleOf(i) == bruteId ? bruteRespawn : 0f);
                if (Time.time >= free) return i;
            }
            return -1;
        }

        static bool Watched(Vector3 den)
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player != null && player.isAlive && (player.transform.position - den).sqrMagnitude < 26f * 26f) return true;
            }
            return false;
        }

        Vector3 QuietDen(Vector3 fallback)
        {
            int start = Random.Range(0, dens.Count);
            for (int i = 0; i < dens.Count; i++)
            {
                Vector3 den = dens[(start + i) % dens.Count];
                if (!Watched(den)) return den;
            }
            return fallback;
        }

        public static Vector3 SpotNear(Vector3 den, float spread)
        {
            for (int attempt = 0; attempt < 14; attempt++)
            {
                Vector2 offset = Random.insideUnitCircle * spread;
                Vector3 point = den + new Vector3(offset.x, 0f, offset.y);
                if (!Physics.Raycast(point + Vector3.up * 1.6f, Vector3.down, out RaycastHit hit, 4.2f, Layers.groundMask, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.75f) continue;
                if (hit.point.y > Mathf.Max(den.y, Game.terrain.GetHeight(hit.point.x, hit.point.z)) + furnitureHeight) continue;
                Vector3 bottom = hit.point + Vector3.up * 0.75f;
                if (Physics.CheckCapsule(bottom, bottom + Vector3.up * 1f, 0.5f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                return hit.point;
            }
            return den;
        }
    }
}
