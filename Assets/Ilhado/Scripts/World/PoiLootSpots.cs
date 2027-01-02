using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct LootSpot
    {
        public Vector3 position;
        public float yaw;
        public float space;
        public LootTag tag;
        public int poiIndex;
        public bool raised;
        public bool outdoor;
    }

    public sealed class PoiLootSpots
    {
        const int solidMask = Layers.worldMask | Layers.defaultMask;
        const float doorClearance = 1.2f;
        const float standRadius = 0.3f;
        const float bodyRadius = 0.35f;
        const float walkStep = 0.22f;

        struct Slot
        {
            public Vector3 position;
            public float yaw;
            public float space;
            public bool embedded;
        }

        readonly PoiGenerator pois;
        readonly TerrainGenerator terrain;
        readonly int seed;
        readonly List<LootSpot> spots;
        readonly Dictionary<int, List<PoiLootTop>> topsByPoi = new Dictionary<int, List<PoiLootTop>>();
        readonly Dictionary<int, List<int>> roomsByPoi = new Dictionary<int, List<int>>();
        readonly List<Slot> slots = new List<Slot>();
        readonly List<Vector3> doors = new List<Vector3>();
        readonly List<PoiLootTop> rugs = new List<PoiLootTop>();
        readonly List<Obstacle> obstacles = new List<Obstacle>();
        readonly Queue<Vector2Int> frontier = new Queue<Vector2Int>();
        bool[,] walked = new bool[0, 0];
        bool walkKnown;
        int poiStart;

        PoiLootSpots(PoiGenerator pois, TerrainGenerator terrain, int seed, List<LootSpot> spots)
        {
            this.pois = pois;
            this.terrain = terrain;
            this.seed = seed;
            this.spots = spots;
        }

        public static void Collect(PoiGenerator pois, TerrainGenerator terrain, int seed, List<LootSpot> results)
        {
            results.Clear();
            if (pois == null || terrain == null) return;
            Physics.SyncTransforms();
            new PoiLootSpots(pois, terrain, seed, results).Run();
            if (PieceCatalog.Themed(terrain.biome, terrain.worldGeneration)) PieceLoot.Trim(results, pois.siteList, seed, terrain.biome == Biome.Tundra);
        }

        void Run()
        {
            for (int i = 0; i < pois.lootTops.Count; i++)
            {
                PoiLootTop top = pois.lootTops[i];
                if (!topsByPoi.TryGetValue(top.poiIndex, out List<PoiLootTop> list)) topsByPoi.Add(top.poiIndex, list = new List<PoiLootTop>());
                list.Add(top);
            }
            for (int i = 0; i < pois.lootRooms.Count; i++)
            {
                int poi = pois.lootRooms[i].poiIndex;
                if (!roomsByPoi.TryGetValue(poi, out List<int> list)) roomsByPoi.Add(poi, list = new List<int>());
                list.Add(i);
            }
            for (int poi = 0; poi < pois.siteList.Count; poi++)
            {
                poiStart = spots.Count;
                if (roomsByPoi.TryGetValue(poi, out List<int> rooms))
                {
                    AddRemovedCrates(poi);
                    for (int i = 0; i < rooms.Count; i++)
                    {
                        PoiLootRoom room = pois.lootRooms[rooms[i]];
                        var random = new System.Random(WorldNoise.Combine(seed, 7919 + rooms[i] * 31));
                        if (room.outdoor) Outdoor(room, rooms, random);
                        else Indoor(room, random);
                    }
                }
            }
            for (int i = 0; i < AbismoPlaces.loots.Count; i++) spots.Add(AbismoPlaces.loots[i]);
            poiStart = spots.Count;
            for (int i = 0; i < pois.removedCrates.Count; i++)
            {
                PoiCrateSpot crate = pois.removedCrates[i];
                if (PoiLoot.IsCave(crate, pois.siteList)) AddFloor(crate.position, crate.yaw, LootTag.Camp, crate.poiIndex, true);
            }
        }

        public static LootTag CrateTag(PoiGenerator pois, PoiCrateSpot crate, out bool outside)
        {
            LootTag tag = LootTag.Outdoor;
            outside = true;
            for (int i = 0; i < pois.lootRooms.Count; i++)
            {
                PoiLootRoom room = pois.lootRooms[i];
                if (room.poiIndex != crate.poiIndex) continue;
                if (room.outdoor)
                {
                    tag = room.tag;
                    continue;
                }
                if (!Inside(room, crate.position, 0.1f)) continue;
                outside = false;
                return room.tag;
            }
            return tag;
        }

        void AddRemovedCrates(int poi)
        {
            for (int i = 0; i < pois.removedCrates.Count; i++)
            {
                PoiCrateSpot crate = pois.removedCrates[i];
                if (crate.poiIndex != poi || PoiLoot.IsCave(crate, pois.siteList)) continue;
                LootTag tag = CrateTag(pois, crate, out bool outside);
                AddFloor(crate.position, crate.yaw, tag, poi, outside);
            }
        }

        void AddFloor(Vector3 position, float yaw, LootTag tag, int poi, bool outside)
        {
            if (!Physics.Raycast(position + Vector3.up * 0.6f, Vector3.down, out RaycastHit hit, 1.6f, solidMask, QueryTriggerInteraction.Ignore)) return;
            if (!Standable(hit.point) || !Apart(hit.point, 0.7f)) return;
            spots.Add(new LootSpot { position = hit.point, yaw = yaw, space = 2f, tag = tag, poiIndex = poi, outdoor = outside });
        }

        void Indoor(PoiLootRoom room, System.Random random)
        {
            doors.Clear();
            float reach = room.half.magnitude + doorClearance;
            for (int i = 0; i < pois.lootDoors.Count; i++)
            {
                if (Flat(pois.lootDoors[i], room.center) < reach * reach) doors.Add(pois.lootDoors[i]);
            }
            for (int i = 0; i < pois.doorways.Count; i++)
            {
                if (Flat(pois.doorways[i].position, room.center) < reach * reach) doors.Add(pois.doorways[i].position);
            }
            Flood(room);
            for (int i = spots.Count - 1; i >= poiStart; i--)
            {
                if (!spots[i].outdoor && !spots[i].raised && Inside(room, spots[i].position, 0f) && !Walked(room, spots[i].position)) spots.RemoveAt(i);
            }
            Slots(room);
            Shuffle(random);
            int raised = 0;
            int wanted = Mathf.Min(room.spots, Mathf.CeilToInt(room.spots * 0.6f));
            int next = 0;
            for (; next < slots.Count && raised < wanted; next++)
            {
                if (TryRaised(room, slots[next], random)) raised++;
            }
            int left = room.spots - raised;
            for (int attempt = 0; attempt < left * 24 + 24 && left > 0; attempt++)
            {
                var local = new Vector3(Mathf.Lerp(-room.half.x + 0.34f, room.half.x - 0.34f, (float)random.NextDouble()), 0f, Mathf.Lerp(-room.half.y + 0.34f, room.half.y - 0.34f, (float)random.NextDouble()));
                Vector3 point = room.center + Quaternion.Euler(0f, room.yaw, 0f) * local;
                float yaw = (float)random.NextDouble() * 360f;
                if (!Physics.Raycast(point + Vector3.up * 1.1f, Vector3.down, out RaycastHit hit, 1.5f, solidMask, QueryTriggerInteraction.Ignore)) continue;
                if (Mathf.Abs(hit.point.y - room.center.y) > 0.07f || NearDoor(hit.point) || !Apart(hit.point, 0.75f) || !Standable(hit.point) || !Walked(room, hit.point)) continue;
                spots.Add(new LootSpot { position = hit.point + Vector3.up * RugHeight(hit.point), yaw = yaw, space = 1.2f, tag = room.tag, poiIndex = room.poiIndex });
                left--;
            }
            for (; next < slots.Count && left > 0; next++)
            {
                if (TryRaised(room, slots[next], random)) left--;
            }
        }

        void Outdoor(PoiLootRoom room, List<int> rooms, System.Random random)
        {
            doors.Clear();
            Slots(room);
            for (int i = slots.Count - 1; i >= 0; i--)
            {
                for (int k = 0; k < rooms.Count; k++)
                {
                    PoiLootRoom other = pois.lootRooms[rooms[k]];
                    if (other.outdoor || !Inside(other, slots[i].position, 0.3f)) continue;
                    slots.RemoveAt(i);
                    break;
                }
            }
            Shuffle(random);
            int left = room.spots;
            int wanted = Mathf.CeilToInt(room.spots * 0.4f);
            for (int i = 0; i < slots.Count && wanted > 0; i++)
            {
                if (!TryRaised(room, slots[i], random)) continue;
                wanted--;
                left--;
            }
            int indoor = 0;
            for (int k = 0; k < rooms.Count; k++)
            {
                if (!pois.lootRooms[rooms[k]].outdoor) indoor++;
            }
            for (int attempt = 0; attempt < room.spots * 30 && left > 0; attempt++)
            {
                double angle = random.NextDouble() * Mathf.PI * 2f;
                double pick = random.NextDouble();
                float yaw = (float)random.NextDouble() * 360f;
                int near = random.Next(Mathf.Max(1, rooms.Count));
                Vector3 origin = room.center;
                float distance = Mathf.Sqrt((float)pick) * room.half.x;
                if (indoor > 0 && attempt % 5 < 3)
                {
                    PoiLootRoom other = pois.lootRooms[rooms[near]];
                    if (other.outdoor) continue;
                    origin = other.center;
                    distance = other.half.magnitude + 0.6f + (float)pick * 5f;
                }
                float x = origin.x + Mathf.Cos((float)angle) * distance;
                float z = origin.z + Mathf.Sin((float)angle) * distance;
                if (!terrain.IsLand(x, z) || Flat(new Vector3(x, 0f, z), room.center) > room.half.x * room.half.x) continue;
                float ground = terrain.GetHeight(x, z);
                if (!Physics.Raycast(new Vector3(x, ground + 2f, z), Vector3.down, out RaycastHit hit, 2.6f, solidMask, QueryTriggerInteraction.Ignore)) continue;
                if (Mathf.Abs(hit.point.y - ground) > 0.7f || hit.normal.y < 0.9f || !Apart(hit.point, 1.6f) || !Standable(hit.point)) continue;
                terrain.QueryObstacles(hit.point, 0.35f, obstacles);
                bool blocked = obstacles.Count > 0;
                obstacles.Clear();
                for (int k = 0; k < rooms.Count && !blocked; k++) blocked = !pois.lootRooms[rooms[k]].outdoor && Inside(pois.lootRooms[rooms[k]], hit.point, 0.5f);
                if (blocked) continue;
                spots.Add(new LootSpot { position = hit.point, yaw = yaw, space = 2f, tag = room.tag, poiIndex = room.poiIndex, outdoor = true });
                left--;
            }
        }

        void Slots(PoiLootRoom room)
        {
            slots.Clear();
            rugs.Clear();
            if (!topsByPoi.TryGetValue(room.poiIndex, out List<PoiLootTop> tops)) return;
            for (int i = 0; i < tops.Count; i++)
            {
                PoiLootTop top = tops[i];
                if (!room.outdoor && !Inside(room, top.center, 0f)) continue;
                if (top.rug)
                {
                    rugs.Add(top);
                    continue;
                }
                int count = Mathf.Max(1, Mathf.FloorToInt(top.half.x * 2f / 0.85f));
                float width = top.half.x * 2f / count;
                float depth = top.half.y * 2f;
                Quaternion rotation = Quaternion.Euler(0f, top.yaw, 0f);
                for (int k = 0; k < count; k++)
                {
                    float x = -top.half.x + (k + 0.5f) * width;
                    slots.Add(new Slot { position = top.center + rotation * new Vector3(x, 0f, 0f), yaw = width > depth ? top.yaw + 90f : top.yaw, space = Mathf.Max(width, depth), embedded = top.embedded });
                }
            }
        }

        void Shuffle(System.Random random)
        {
            for (int i = slots.Count - 1; i > 0; i--)
            {
                int k = random.Next(i + 1);
                (slots[i], slots[k]) = (slots[k], slots[i]);
            }
        }

        bool TryRaised(PoiLootRoom room, Slot slot, System.Random random)
        {
            float turn = ((float)random.NextDouble() - 0.5f) * 24f + (random.Next(2) == 0 ? 0f : 180f);
            if (!Apart(slot.position, 0.4f)) return false;
            Vector3 position = slot.position;
            if (!slot.embedded)
            {
                if (!Physics.Raycast(position + Vector3.up * 0.7f, Vector3.down, out RaycastHit hit, 0.9f, solidMask, QueryTriggerInteraction.Ignore) || Mathf.Abs(hit.point.y - position.y) > 0.1f) return false;
                position.y = Mathf.Max(position.y, hit.point.y);
            }
            if (!Reachable(room, position)) return false;
            spots.Add(new LootSpot { position = position, yaw = slot.yaw + turn, space = slot.space, tag = room.tag, poiIndex = room.poiIndex, raised = true, outdoor = room.outdoor });
            return true;
        }

        bool Reachable(PoiLootRoom room, Vector3 item)
        {
            for (int ring = 0; ring < 3; ring++)
            {
                float distance = 0.6f + ring * 0.25f;
                for (int k = 0; k < 12; k++)
                {
                    float angle = k * Mathf.PI / 6f;
                    Vector3 point = item + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * distance;
                    if (!room.outdoor && !Inside(room, new Vector3(point.x, room.center.y, point.z), -0.25f)) continue;
                    if (!Physics.Raycast(point + Vector3.up * 0.3f, Vector3.down, out RaycastHit hit, 2.4f, solidMask, QueryTriggerInteraction.Ignore)) continue;
                    if (item.y - hit.point.y < 0.2f || !Standable(hit.point)) continue;
                    if (!room.outdoor && (Mathf.Abs(hit.point.y - room.center.y) > 0.1f || !Walked(room, hit.point))) continue;
                    if (!GroundLoot.Blocked(hit.point + Vector3.up * 1.6f, item)) return true;
                }
            }
            return false;
        }

        void Flood(PoiLootRoom room)
        {
            int columns = Mathf.CeilToInt(room.half.x * 2f / walkStep) + 1;
            int rows = Mathf.CeilToInt(room.half.y * 2f / walkStep) + 1;
            walked = new bool[columns, rows];
            frontier.Clear();
            for (int d = 0; d < doors.Count; d++)
            {
                if (!Inside(room, doors[d], 0.45f)) continue;
                for (int x = 0; x < columns; x++)
                {
                    for (int z = 0; z < rows; z++)
                    {
                        if (Flat(CellPoint(room, x, z), doors[d]) < 0.7f * 0.7f) Visit(room, x, z);
                    }
                }
            }
            walkKnown = frontier.Count > 0;
            while (frontier.Count > 0)
            {
                Vector2Int cell = frontier.Dequeue();
                Visit(room, cell.x + 1, cell.y);
                Visit(room, cell.x - 1, cell.y);
                Visit(room, cell.x, cell.y + 1);
                Visit(room, cell.x, cell.y - 1);
            }
        }

        void Visit(PoiLootRoom room, int x, int z)
        {
            if (x < 0 || z < 0 || x >= walked.GetLength(0) || z >= walked.GetLength(1) || walked[x, z] || !Standable(CellPoint(room, x, z), bodyRadius)) return;
            walked[x, z] = true;
            frontier.Enqueue(new Vector2Int(x, z));
        }

        static Vector3 CellPoint(PoiLootRoom room, int x, int z) => room.center + Quaternion.Euler(0f, room.yaw, 0f) * new Vector3(x * walkStep - room.half.x, 0f, z * walkStep - room.half.y);

        bool Walked(PoiLootRoom room, Vector3 point)
        {
            if (!walkKnown) return true;
            Vector3 local = Quaternion.Euler(0f, -room.yaw, 0f) * (point - room.center);
            int column = Mathf.RoundToInt((local.x + room.half.x) / walkStep);
            int row = Mathf.RoundToInt((local.z + room.half.y) / walkStep);
            for (int x = column - 1; x <= column + 1; x++)
            {
                for (int z = row - 1; z <= row + 1; z++)
                {
                    if (x >= 0 && z >= 0 && x < walked.GetLength(0) && z < walked.GetLength(1) && walked[x, z]) return true;
                }
            }
            return false;
        }

        static bool Standable(Vector3 point) => Standable(point, standRadius);

        static bool Standable(Vector3 point, float radius) => !Physics.CheckCapsule(point + Vector3.up * (radius + 0.06f), point + Vector3.up * 1.5f, radius, solidMask, QueryTriggerInteraction.Ignore);

        bool NearDoor(Vector3 point)
        {
            for (int i = 0; i < doors.Count; i++)
            {
                if (Mathf.Abs(doors[i].y - point.y) < 1.5f && Flat(doors[i], point) < doorClearance * doorClearance) return true;
            }
            return false;
        }

        bool Apart(Vector3 point, float distance)
        {
            for (int i = poiStart; i < spots.Count; i++)
            {
                if ((spots[i].position - point).sqrMagnitude < distance * distance) return false;
            }
            return true;
        }

        float RugHeight(Vector3 point)
        {
            for (int i = 0; i < rugs.Count; i++)
            {
                Vector3 local = Quaternion.Euler(0f, -rugs[i].yaw, 0f) * (point - rugs[i].center);
                if (Mathf.Abs(local.x) < rugs[i].half.x + 0.15f && Mathf.Abs(local.z) < rugs[i].half.y + 0.15f && Mathf.Abs(local.y) < 0.2f) return 0.032f;
            }
            return 0f;
        }

        static bool Inside(PoiLootRoom room, Vector3 point, float margin)
        {
            Vector3 local = Quaternion.Euler(0f, -room.yaw, 0f) * (point - room.center);
            return Mathf.Abs(local.x) < room.half.x + margin && Mathf.Abs(local.z) < room.half.y + margin && local.y > -0.4f && local.y < 2.6f;
        }

        static float Flat(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return dx * dx + dz * dz;
        }
    }
}
