using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class SupplySpots
    {
        public const float baseDistance = 60f;
        const float flat = 0.94f;
        const float ring = 2.3f;
        const float bump = 0.7f;
        const float floorGap = 0.4f;
        const float cell = 4f;
        const int openCells = 260;
        const int tries = 900;
        const int wanted = 22;

        struct Candidate
        {
            public Vector3 point;
            public float cost;
        }

        static readonly Collider[] touching = new Collider[24];
        static readonly HashSet<long> walked = new HashSet<long>();
        static readonly Queue<Vector2Int> frontier = new Queue<Vector2Int>();
        static readonly List<Candidate> candidates = new List<Candidate>();
        static readonly List<Vector3> people = new List<Vector3>();

        public static bool Floor(float x, float z, out RaycastHit hit)
        {
            TerrainGenerator terrain = Game.terrain;
            float ground = terrain.GetHeight(x, z);
            float top = terrain.hasCeiling ? Mathf.Min(ground + 160f, terrain.CeilingAt(x, z) - 1.5f) : ground + 160f;
            hit = default;
            return top > ground + 5f && Physics.Raycast(new Vector3(x, top, z), Vector3.down, out hit, top - ground + 3f, Layers.groundMask, QueryTriggerInteraction.Ignore);
        }

        public static string Refuse(Vector3 spot, out Vector3 floor) => Refuse(spot, false, out floor);

        public static string Refuse(Vector3 spot, bool wild, out Vector3 floor)
        {
            floor = spot;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return "Aguarde o mapa carregar";
            float half = terrain.mapWorldSize * 0.5f - 30f;
            if (Mathf.Abs(spot.x) > half || Mathf.Abs(spot.z) > half) return "Fora do mapa";
            float ground = terrain.GetHeight(spot.x, spot.z);
            floor.y = ground;
            if (ground < terrain.WaterLevelAt(spot.x, spot.z) + 0.6f || WaterSpots.Wets(floor)) return "A carga não pode cair na água";
            if (Deadzone.Contains(floor, 25f)) return "O piloto não chega perto da Zona Morta";
            PoiGenerator pois = Game.pois;
            if (pois != null && pois.TryFind(PoiKind.Trader, out PoiInfo trader) && Flat(trader.position, spot) < pois.safeZoneRadius + 20f) return "Perto demais do comerciante";
            if (terrain.GetNormal(spot.x, spot.z).y < flat) return "O chão aqui é inclinado demais";
            if (Mathf.Abs(terrain.SurfaceHeight(spot.x, spot.z) - ground) > 0.2f || terrain.IsCaveFootprint(spot.x, spot.z)) return "Só funciona a céu aberto";
            if (terrain.hasCeiling && terrain.CeilingAt(spot.x, spot.z) - ground < 34f) return "O teto é baixo demais aqui";
            if (NearBase(spot)) return "Perto demais de uma base";
            if (wild && terrain.PaintAt(spot.x, spot.z) != GroundStyle.None) return "No meio da estrada";
            if (wild && pois != null && pois.IsInsidePoi(spot, 4f)) return "Dentro de um lugar";
            if (!Level(spot.x, spot.z, ground, out RaycastHit middle)) return "Precisa de céu aberto e chão livre";
            floor.y = middle.point.y;
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * 0.25f;
                float x = spot.x + Mathf.Cos(angle) * ring;
                float z = spot.z + Mathf.Sin(angle) * ring;
                if (!Level(x, z, terrain.GetHeight(x, z), out RaycastHit side) || Mathf.Abs(side.point.y - floor.y) > bump) return "Precisa de céu aberto e chão livre";
                if (terrain.GetHeight(x, z) < terrain.WaterLevelAt(x, z) + 0.3f) return "A carga não pode cair na água";
            }
            if (Physics.CheckBox(floor + Vector3.up * 1.35f, new Vector3(1.6f, 0.7f, 1.6f), Quaternion.identity, Layers.groundMask, QueryTriggerInteraction.Ignore)) return "Precisa de céu aberto e chão livre";
            if (Blocked(floor + Vector3.up * 3.4f, 2.2f) || Blocked(floor + Vector3.up * 9f, 4.2f)) return "Tem coisa demais em cima daqui";
            float open = Mathf.Min(70f, terrain.hasCeiling ? terrain.CeilingAt(spot.x, spot.z) - floor.y - 9f : 70f);
            if (open > 16f && Physics.SphereCast(floor + Vector3.up * open, 3.6f, Vector3.down, out _, open - 12f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return "Tem coisa demais em cima daqui";
            if (NearNode(floor, wild ? 7.5f : 4.5f)) return "Árvore ou pedra no caminho. Procure um lugar mais limpo";
            return null;
        }

        static bool Level(float x, float z, float ground, out RaycastHit hit) => Floor(x, z, out hit) && Mathf.Abs(hit.point.y - ground) < floorGap && hit.normal.y > 0.86f;

        static bool Blocked(Vector3 center, float radius) => Physics.OverlapSphereNonAlloc(center, radius, touching, Layers.groundMask, QueryTriggerInteraction.Ignore) > 0;

        static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        static bool NearBase(Vector3 spot)
        {
            if (Game.building == null) return false;
            IReadOnlyList<StructurePiece> pieces = Game.building.structures;
            for (int i = 0; i < pieces.Count; i++)
            {
                if (pieces[i] != null && Flat(pieces[i].transform.position, spot) < baseDistance) return true;
            }
            return false;
        }

        static bool NearNode(Vector3 spot, float reach)
        {
            IReadOnlyList<ResourceNode> nodes = Game.terrain.resourceNodes;
            for (int i = 0; i < nodes.Count; i++)
            {
                if (nodes[i] != null && (nodes[i].transform.position - spot).sqrMagnitude < reach * reach) return true;
            }
            return false;
        }

        public static bool Reachable(Vector3 from)
        {
            TerrainGenerator terrain = Game.terrain;
            walked.Clear();
            frontier.Clear();
            frontier.Enqueue(Vector2Int.zero);
            walked.Add(0);
            while (frontier.Count > 0 && walked.Count < openCells)
            {
                Vector2Int here = frontier.Dequeue();
                float height = terrain.GetHeight(from.x + here.x * cell, from.z + here.y * cell);
                for (int i = 0; i < 4; i++)
                {
                    var next = new Vector2Int(here.x + (i == 0 ? 1 : i == 1 ? -1 : 0), here.y + (i == 2 ? 1 : i == 3 ? -1 : 0));
                    long key = ((long)next.x << 32) ^ (uint)next.y;
                    if (walked.Contains(key)) continue;
                    float x = from.x + next.x * cell;
                    float z = from.z + next.y * cell;
                    float level = terrain.GetHeight(x, z);
                    if (Mathf.Abs(level - height) > 3.2f || level < terrain.WaterLevelAt(x, z) - 0.6f) continue;
                    walked.Add(key);
                    frontier.Enqueue(next);
                }
            }
            return walked.Count >= openCells;
        }

        public static bool Choose(out Vector3 spot)
        {
            people.Clear();
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.isAlive) people.Add(player.transform.position);
            }
            return Choose(people, 140f, 420f, out spot);
        }

        public static bool Choose(List<Vector3> around, float near, float far, out Vector3 spot)
        {
            candidates.Clear();
            spot = Vector3.zero;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            float half = terrain.mapWorldSize * 0.5f - 34f;
            for (int i = 0; i < tries && candidates.Count < wanted; i++)
            {
                var point = new Vector3(Random.Range(-half, half), 0f, Random.Range(-half, half));
                if (around.Count == 1 && i < tries / 2)
                {
                    float angle = Random.Range(0f, Mathf.PI * 2f);
                    float reach = Random.Range(near, far);
                    point = around[0] + new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach);
                }
                if (Refuse(point, true, out Vector3 floor) != null) continue;
                candidates.Add(new Candidate { point = floor, cost = Cost(floor, around, near, far) });
            }
            candidates.Sort((a, b) => a.cost.CompareTo(b.cost));
            for (int i = 0; i < candidates.Count; i++)
            {
                if (!Reachable(candidates[i].point)) continue;
                spot = candidates[i].point;
                return true;
            }
            return false;
        }

        static float Cost(Vector3 point, List<Vector3> around, float near, float far)
        {
            if (around.Count == 0) return Random.value;
            float closest = float.MaxValue;
            float farthest = 0f;
            for (int i = 0; i < around.Count; i++)
            {
                float away = Flat(around[i], point);
                closest = Mathf.Min(closest, away);
                farthest = Mathf.Max(farthest, away);
            }
            return farthest - closest + Mathf.Max(0f, near - closest) * 3f + Mathf.Max(0f, farthest - far) * 0.6f + Random.value * 45f;
        }

        public static string Region(Vector3 spot)
        {
            if (Game.pois == null) return "longe de tudo";
            PoiInfo place = Game.pois.Nearest(spot);
            if (place.index < 0 || string.IsNullOrEmpty(place.name)) return "longe de tudo";
            float dx = spot.x - place.position.x;
            float dz = spot.z - place.position.z;
            if (dx * dx + dz * dz < Mathf.Pow(place.radius + 45f, 2f)) return "perto de " + place.name;
            string way = Mathf.Abs(dx) > Mathf.Abs(dz) * 2.2f ? dx > 0f ? "leste" : "oeste" : Mathf.Abs(dz) > Mathf.Abs(dx) * 2.2f ? dz > 0f ? "norte" : "sul" : (dz > 0f ? "nor" : "su") + (dx > 0f ? dz > 0f ? "deste" : "deste" : dz > 0f ? "oeste" : "doeste");
            return "a " + way + " de " + place.name;
        }
    }
}
