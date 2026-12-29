using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class PolicePatrol : EnemyCamp
    {
        public const string officerId = "policial";
        const int guards = 2;
        const float nodeSpacing = 8f;

        readonly List<Vector3> nodes = new List<Vector3>();
        readonly List<Vector3> posts = new List<Vector3>();
        readonly Dictionary<int, Enemy> crew = new Dictionary<int, Enemy>();

        readonly List<PoiLootRoom> rooms = new List<PoiLootRoom>();
        static readonly List<PolicePatrol> stations = new List<PolicePatrol>();

        public float guardRadius => radius + 12f;
        public int nodeCount => nodes.Count;
        public int postCount => posts.Count;

        public static PolicePatrol CreateFor(PoiSite site, int poiIndex, IReadOnlyList<PoiLootRoom> rooms, int officers)
        {
            bool built = site.piece.Length > 0 && site.set.beats.Length > 1;
            if (site.streets == null && !built || Game.enemies == null || Game.enemies.PrefabFor(officerId) == null) return null;
            PolicePatrol patrol = Make<PolicePatrol>("Patrulha Policial", site.info.position, site.info.radius, new[] { officerId }, officers);
            patrol.respawnMin = 240f;
            patrol.respawnMax = 420f;
            patrol.alertRadius = 45f;
            patrol.PlanBeat(site);
            for (int i = 0; i < rooms.Count; i++)
            {
                if (rooms[i].poiIndex == poiIndex && (rooms[i].tag == LootTag.Police || rooms[i].tag == LootTag.Armory) && !rooms[i].outdoor) patrol.posts.Add(Post(rooms[i]));
            }
            patrol.PlanStation(rooms, poiIndex);
            patrol.Fill();
            return patrol;
        }

        void PlanStation(IReadOnlyList<PoiLootRoom> all, int poiIndex)
        {
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].poiIndex == poiIndex && !all[i].outdoor && (all[i].tag == LootTag.Police || all[i].tag == LootTag.Armory)) rooms.Add(all[i]);
            }
            int known = rooms.Count;
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].poiIndex != poiIndex || all[i].outdoor || all[i].tag != LootTag.Garage) continue;
                for (int k = 0; k < known; k++)
                {
                    if (rooms[k].tag != LootTag.Armory || Mathf.Abs(Mathf.DeltaAngle(rooms[k].yaw, all[i].yaw)) > 1f || (rooms[k].center - all[i].center).sqrMagnitude > 100f) continue;
                    rooms.Add(all[i]);
                    break;
                }
            }
            if (rooms.Count > 0) stations.Add(this);
        }

        public Vector3 OpenSpot(PoiLootRoom room) => Post(room);

        public bool Covers(Vector3 point, float margin)
        {
            for (int i = 0; i < rooms.Count; i++)
            {
                Vector3 local = Quaternion.Euler(0f, -rooms[i].yaw, 0f) * (point - rooms[i].center);
                if (Mathf.Abs(local.x) <= rooms[i].half.x + margin && Mathf.Abs(local.z) <= rooms[i].half.y + margin && local.y > -1f && local.y < 3.4f) return true;
            }
            return false;
        }

        public static PolicePatrol StationAt(Vector3 point)
        {
            for (int i = stations.Count - 1; i >= 0; i--)
            {
                if (stations[i] == null) stations.RemoveAt(i);
                else if (stations[i].Covers(point, 0.3f)) return stations[i];
            }
            return null;
        }

        public static void Forget() => stations.Clear();

        static Vector3 Post(PoiLootRoom room)
        {
            Quaternion turn = Quaternion.Euler(0f, room.yaw, 0f);
            for (int ring = 0; ring < 6; ring++)
            {
                int steps = ring == 0 ? 1 : 8;
                for (int k = 0; k < steps; k++)
                {
                    float angle = k * Mathf.PI * 2f / steps;
                    var offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (ring * 0.5f);
                    if (Mathf.Abs(offset.x) > room.half.x - 0.6f || Mathf.Abs(offset.z) > room.half.y - 0.6f) continue;
                    Vector3 spot = room.center + turn * offset;
                    if (Clear(spot)) return spot;
                }
            }
            return room.center;
        }

        static bool Clear(Vector3 spot) => !Physics.CheckCapsule(spot + Vector3.up * 0.5f, spot + Vector3.up * 1.5f, 0.4f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);

        static Vector3 Beside(Vector3 post, int seat)
        {
            for (int k = 0; k < 4; k++)
            {
                Vector3 aside = post + new Vector3((seat + k) % 2 == 0 ? 0.6f : -0.6f, 0f, k < 2 ? 0.4f : -0.4f);
                if (Clear(aside)) return aside;
            }
            return post;
        }

        void PlanBeat(PoiSite site)
        {
            Quaternion turn = Quaternion.Euler(0f, site.yaw, 0f);
            if (site.streets == null)
            {
                for (int i = 0; i < site.set.beats.Length; i++) nodes.Add(site.info.position + turn * site.set.beats[i].position + Vector3.up * 0.2f);
                return;
            }
            for (int i = 0; i < site.streets.lines.Count; i++)
            {
                StreetLine line = site.streets.lines[i];
                if (!line.paved) continue;
                float length = line.length;
                int steps = Mathf.Max(1, Mathf.RoundToInt((length - 5f) / nodeSpacing));
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int k = 0; k <= steps; k++)
                    {
                        Vector3 local = line.Point(Mathf.Lerp(2.5f, length - 2.5f, k / (float)steps), line.half + line.walk * 0.55f, side);
                        if (OnAsphalt(site.streets, i, new Vector2(local.x, local.z))) continue;
                        Vector3 world = site.info.position + turn * local;
                        if (Game.terrain != null) world.y = Game.terrain.GetHeight(world.x, world.z) + 0.2f;
                        nodes.Add(world);
                    }
                }
            }
        }

        static bool OnAsphalt(StreetPlan plan, int own, Vector2 point)
        {
            for (int i = 0; i < plan.lines.Count; i++)
            {
                if (i != own && plan.lines[i].Distance(point) < plan.lines[i].half + 0.3f) return true;
            }
            return false;
        }

        public Vector3 Node(int index) => index >= 0 && index < nodes.Count ? nodes[index] : center;

        public int NextNode(int from, int previous, Vector3 heading)
        {
            if (nodes.Count == 0) return -1;
            Vector3 origin = Node(from);
            float best = float.MaxValue;
            int choice = Random.Range(0, nodes.Count);
            for (int i = 0; i < nodes.Count; i++)
            {
                if (i == from || i == previous) continue;
                Vector3 offset = nodes[i] - origin;
                offset.y = 0f;
                float distance = offset.magnitude;
                if (distance < 4f || distance > 19f) continue;
                float ahead = Vector3.Dot(offset / distance, heading);
                float cost = distance * (1.6f - ahead) + Random.Range(0f, 9f);
                if (cost >= best) continue;
                best = cost;
                choice = i;
            }
            return choice;
        }

        protected override void SpawnOne(string enemyId)
        {
            int seat = FreeSeat();
            bool guard = seat < (posts.Count > 4 ? guards + 1 : guards) && posts.Count > 0;
            int node = -1;
            Enemy partner = null;
            Vector3 place;
            if (guard)
            {
                place = Beside(posts[seat % posts.Count], seat);
            }
            else
            {
                if (seat % 2 == 1) crew.TryGetValue(seat - 1, out partner);
                if (partner != null && !partner.isAlive) partner = null;
                node = partner != null ? partner.patrolNode : FarNode();
                place = partner != null ? partner.transform.position + partner.transform.right : Node(node);
            }
            if (Deadzone.Contains(place, EnemyManager.zoneClearance)) return;
            Enemy officer = Game.enemies.ServerSpawn(enemyId, place, HealthMultiplier());
            if (officer == null) return;
            officer.ServerAssignCamp(this, center, radius);
            if (guard) officer.ServerGuard(this, officer.transform.position);
            else officer.ServerJoinPatrol(this, partner, node);
            crew[seat] = officer;
            Enlist(officer);
        }

        int FreeSeat()
        {
            for (int i = 0; i < count; i++)
            {
                if (!crew.TryGetValue(i, out Enemy officer) || officer == null || !officer.IsSpawned || !officer.isAlive) return i;
            }
            return count - 1;
        }

        int FarNode()
        {
            if (nodes.Count == 0) return -1;
            int best = Random.Range(0, nodes.Count);
            float bestScore = float.MinValue;
            for (int k = 0; k < 8; k++)
            {
                int candidate = Random.Range(0, nodes.Count);
                float nearest = 80f;
                for (int i = 0; i < alive.Count; i++)
                {
                    if (alive[i] != null) nearest = Mathf.Min(nearest, Vector3.Distance(alive[i].transform.position, nodes[candidate]));
                }
                if (nearest <= bestScore) continue;
                bestScore = nearest;
                best = candidate;
            }
            return best;
        }
    }
}
