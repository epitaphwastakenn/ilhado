using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const int fillRounds = 14;
        const int plugRounds = 10;
        const float fillSlope = 0.72f;

        StoneKit[] earlyCrags;
        byte[] fillLocks;
        float[] plainHeights;

        public int filledVertices { get; private set; }
        public int plugStones => plugSpots.Count;
        public readonly List<Vector3> plugSpots = new List<Vector3>();
        public int pocketsLeft => pocketSpots.Count;
        public readonly List<Vector4> pocketSpots = new List<Vector4>();

        void SettleWilds(int worldSeed)
        {
            filledVertices = 0;
            plugSpots.Clear();
            pocketSpots.Clear();
            CavernGround ground = OpenGround(worldSeed);
            cascades.Clear();
            worldPillars.Clear();
            worldArches.Clear();
            CavernWaters.Plan(ground, CeilingAt, cascades);
            var crags = new StoneKit[cragSide * cragSide];
            Parallel.For(0, crags.Length, k =>
            {
                crags[k] = new StoneKit();
                CavernCrags.Fill(crags[k], ground, -cragSide * cragTile * 0.5f + k % cragSide * cragTile, -cragSide * cragTile * 0.5f + k / cragSide * cragTile, cragTile);
            });
            earlyCrags = crags;
            if (!TryGate(out int gate)) return;
            fillLocks = new byte[verts * verts];
            plainHeights = (float[])heights.Clone();
            var pockets = new CavernPockets(SurfaceHeight, InSite, seaLevel);
            pockets.Cover(crags, null, null);
            for (int round = 0; round < fillRounds; round++)
            {
                pockets.Settle();
                pockets.Find(gate);
                if (Fill(pockets) == 0) break;
            }
            fillLocks = null;
        }

        float PlainHeight(float x, float z) => plainHeights == null ? SurfaceHeight(x, z) : SurfaceHeight(x, z) - Interpolate(heights, x, z) + Interpolate(plainHeights, x, z);

        bool TryGate(out int gate)
        {
            gate = 0;
            if (!terrainShape.TryCavernSite("vila", out CavernSite town)) return false;
            float turn = town.yaw * Mathf.Deg2Rad;
            gate = CavernPockets.CellAt(town.center.x + Mathf.Sin(turn) * (town.radius + 6f), town.center.y + Mathf.Cos(turn) * (town.radius + 6f));
            return true;
        }

        bool InSite(float x, float z)
        {
            PoiGenerator pois = ResolvePois();
            if (pois == null) return false;
            IReadOnlyList<PoiSite> places = pois.siteList;
            for (int i = 0; i < places.Count; i++)
            {
                PoiInfo place = places[i].info;
                float dx = x - place.position.x;
                float dz = z - place.position.z;
                float limit = Mathf.Min(place.radius, 100f);
                if (dx * dx + dz * dz > limit * limit) continue;
                if (places[i].cavern != "ponte") return true;
                float turn = places[i].yaw * Mathf.Deg2Rad;
                if (Mathf.Abs(dx * Mathf.Cos(turn) - dz * Mathf.Sin(turn)) < 24f || Mathf.Abs(dx * Mathf.Sin(turn) + dz * Mathf.Cos(turn)) > 24f) return true;
            }
            return false;
        }

        bool Locked(int i, int j)
        {
            int index = j * verts + i;
            if (fillLocks[index] == 0)
            {
                float x = origin + i * step;
                float z = origin + j * step;
                bool held = InSite(x, z) || Crowded(x, z, 2.5f) || Occupied(x, z, -0.5f) || NearRoad(x, z, 2.6f) || terrainShape.NearStream(x, z, 3.4f) || terrainShape.InPond(x, z, 2f) || InClearing(new Vector2(x, z), 16f) || IsCaveFootprint(x, z) || IsCaveFootprint(x + step, z) || IsCaveFootprint(x - step, z) || IsCaveFootprint(x, z + step) || IsCaveFootprint(x, z - step);
                fillLocks[index] = held ? (byte)2 : (byte)1;
            }
            return fillLocks[index] == 2;
        }

        int Fill(CavernPockets pockets)
        {
            int raised = 0;
            for (int s = 0; s < pockets.sinks.Count; s++)
            {
                CavernPockets.Sink sink = pockets.sinks[s];
                Vector2 exit = CavernPockets.Spot(sink.exit);
                float lip = pockets.top[sink.exit] - 0.25f;
                for (int n = 0; n < sink.count; n++)
                {
                    Vector2 spot = CavernPockets.Spot(pockets.members[sink.first + n]);
                    if (lip - Mathf.Max(0f, Vector2.Distance(spot, exit) - step) * fillSlope < pockets.top[pockets.members[sink.first + n]]) continue;
                    int i = Mathf.FloorToInt((spot.x - origin) / step);
                    int j = Mathf.FloorToInt((spot.y - origin) / step);
                    for (int c = 0; c < 4; c++)
                    {
                        int vi = i + (c & 1);
                        int vj = j + (c >> 1);
                        if (vi < 0 || vj < 0 || vi >= verts || vj >= verts || Locked(vi, vj)) continue;
                        var place = new Vector2(origin + vi * step, origin + vj * step);
                        float wanted = lip - Mathf.Max(0f, Vector2.Distance(place, exit) - 0.8f) * fillSlope;
                        int index = vj * verts + vi;
                        if (heights[index] >= wanted - 0.02f) continue;
                        heights[index] = wanted;
                        if (surfaceHeights != null) surfaceHeights[index] = Mathf.Max(surfaceHeights[index], wanted);
                        raised++;
                    }
                }
            }
            filledVertices += raised;
            return raised;
        }

        void PlugPockets(CavernGround ground, StoneKit[] crags, int[] before, int[] after, int worldSeed)
        {
            if (!TryGate(out int gate)) return;
            var pockets = new CavernPockets(SurfaceHeight, InSite, seaLevel);
            pockets.Cover(crags, null, before);
            pockets.Cover(crags, after, null);
            for (int round = 0; round < plugRounds; round++)
            {
                pockets.Settle();
                pockets.Find(gate);
                Remember(pockets);
                if (pocketsLeft == 0) return;
                var fresh = new StoneKit[crags.Length];
                int placed = 0;
                for (int s = 0; s < pockets.sinks.Count; s++) placed += Plug(ground, pockets, pockets.sinks[s], crags, fresh, WorldNoise.Combine(worldSeed, 9100 + round * 977 + s));
                if (placed == 0) return;
                pockets.Cover(fresh, null, null);
            }
            pockets.Settle();
            pockets.Find(gate);
            Remember(pockets);
        }

        void Remember(CavernPockets pockets)
        {
            pocketSpots.Clear();
            for (int s = 0; s < pockets.sinks.Count; s++)
            {
                Vector2 spot = CavernPockets.Spot(pockets.sinks[s].foot);
                pocketSpots.Add(new Vector4(spot.x, pockets.top[pockets.sinks[s].foot], spot.y, pockets.sinks[s].rise));
            }
        }

        int Plug(CavernGround ground, CavernPockets pockets, CavernPockets.Sink sink, StoneKit[] crags, StoneKit[] fresh, int seed)
        {
            Vector2 exit = CavernPockets.Spot(sink.exit);
            Vector2 foot = CavernPockets.Spot(sink.foot);
            float lip = pockets.top[sink.exit];
            Vector2 way = foot - exit;
            Vector2 middle = Vector2.zero;
            for (int n = 0; n < sink.count; n++) middle += CavernPockets.Spot(pockets.members[sink.first + n]) / sink.count;
            if ((middle - exit).sqrMagnitude > 1f) way = middle - exit;
            way = way.normalized;
            int placed = 0;
            for (int k = 0; k < 12; k++)
            {
                Vector2 spot = k == 0 ? foot : foot + way * (k * 1.25f);
                float level = lip - (sink.rise < 0.95f ? 0.06f : 0.55f) - k * 0.95f;
                int cell = CavernPockets.CellAt(spot.x, spot.y);
                if (pockets.top[cell] == float.MaxValue || pockets.top[cell] >= level - 0.12f) break;
                if (Occupied(spot.x, spot.y, 0.9f) || Crowded(spot.x, spot.y, 0.9f)) break;
                float under = Mathf.Min(pockets.top[cell], Mathf.Min(SurfaceHeight(spot.x + 1f, spot.y), Mathf.Min(SurfaceHeight(spot.x - 1f, spot.y), Mathf.Min(SurfaceHeight(spot.x, spot.y + 1f), SurfaceHeight(spot.x, spot.y - 1f)))));
                float roll = WorldNoise.Hash01(seed, k, 31);
                int tile = Mathf.Clamp(Mathf.FloorToInt(spot.y / cragTile) + cragSide / 2, 0, cragSide - 1) * cragSide + Mathf.Clamp(Mathf.FloorToInt(spot.x / cragTile) + cragSide / 2, 0, cragSide - 1);
                var prism = new StoneKit.Prism { foot = new Vector3(spot.x, under - 1.2f, spot.y), height = level - under + 1.2f, radius = 1.25f + roll * 0.35f, yaw = roll * 6.28f, taper = 1.12f, bevel = 0.18f, tilt = new Vector2(roll - 0.5f, 0.5f - roll) * 0.08f, sides = 6, seed = seed + k, dark = 0.62f, solid = true };
                StoneTone tone = ground.Tone(spot.x, level, spot.y, seed + k);
                crags[tile].Column(prism, tone);
                if (fresh[tile] == null) fresh[tile] = new StoneKit();
                fresh[tile].Column(prism, tone);
                plugSpots.Add(new Vector3(spot.x, level, spot.y));
                placed++;
            }
            return placed;
        }
    }
}
