using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class CavernWilds
    {
        enum Region
        {
            Anywhere,
            Geodes,
            Fungus,
            Roofs
        }

        readonly struct Pack
        {
            public readonly string enemyId;
            public readonly string partnerId;
            public readonly Region region;
            public readonly int groups;
            public readonly int least;
            public readonly int most;
            public readonly float spread;
            public readonly float leash;
            public readonly float shy;

            public Pack(string enemyId, string partnerId, Region region, int groups, int least, int most, float spread, float leash, float shy)
            {
                this.enemyId = enemyId;
                this.partnerId = partnerId;
                this.region = region;
                this.groups = groups;
                this.least = least;
                this.most = most;
                this.spread = spread;
                this.leash = leash;
                this.shy = shy;
            }
        }

        const int tries = 260;
        const float apart = 62f;
        const float roofReach = 30f;
        const int colonyLeast = 3;
        const int colonyMost = 5;
        const int solidMask = Layers.worldMask;

        static readonly Pack[] packs =
        {
            new Pack("morcego_lume", null, Region.Roofs, 6, 3, 5, 5f, 46f, 40f),
            new Pack("cristalino", null, Region.Geodes, 5, 1, 2, 7f, 44f, 46f),
            new Pack("cogumelao", "fungo_curandeiro", Region.Fungus, 5, 1, 1, 5f, 40f, 26f),
            new Pack("aranha_geodo", null, Region.Anywhere, 5, 1, 2, 6f, 48f, 48f),
            new Pack("cristalino", "fungo_curandeiro", Region.Anywhere, 3, 1, 1, 6f, 44f, 48f),
            new Pack("escavador", null, Region.Anywhere, 3, 2, 3, 5f, 42f, 74f)
        };

        public static readonly string[] nests = { "ninho_morcego", "ninho_cristal", "ninho_cogumelo", "ninho_teia", "ninho_lume" };

        static readonly string[][] broods =
        {
            new[] { "morcego_lume", "morcego_lume", "morcego_lume", "morcego_lume", "morcego_lume", "aranha_geodo" },
            new[] { "cristalino", "cristalino", "cristalino", "morcego_lume" },
            new[] { "cogumelao", "fungo_curandeiro", "cogumelao", "fungo_curandeiro" },
            new[] { "aranha_geodo", "aranha_geodo", "aranha_geodo", "morcego_lume" },
            new[] { "morcego_lume", "fungo_curandeiro", "cristalino", "morcego_lume", "cogumelao" }
        };

        public static bool TryNest(string layout, out string[] brood)
        {
            int index = System.Array.IndexOf(nests, layout);
            brood = index >= 0 ? broods[index] : null;
            return index >= 0;
        }

        public static CastleGarrison Create(PoiGenerator owner, TerrainGenerator terrain)
        {
            var planned = new List<AbismoPost>();
            if (terrain == null || terrain.shape == null || terrain.biome != Biome.Cavern) return null;
            var random = new System.Random(WorldNoise.Combine(terrain.seed, 8023));
            var hearts = new List<Vector3>();
            Colonies(terrain, random, hearts, planned);
            for (int i = 0; i < packs.Length; i++)
            {
                for (int group = 0; group < packs[i].groups; group++) Settle(packs[i], owner, terrain, random, hearts, planned);
            }
            return CastleGarrison.CreateWild(planned);
        }

        static void Colonies(TerrainGenerator terrain, System.Random random, List<Vector3> hearts, List<AbismoPost> planned)
        {
            IReadOnlyList<CaveLayout> caves = terrain.caves;
            int wanted = (caves.Count + 1) / 2;
            int first = caves.Count > 0 ? random.Next(caves.Count) : 0;
            for (int i = 0; i < caves.Count && wanted > 0; i++)
            {
                CaveChamber hall = Hall(caves[(first + i * 2 + i * 2 / Mathf.Max(1, caves.Count)) % caves.Count]);
                if (hall == null) continue;
                int count = random.Next(colonyLeast, colonyMost + 1);
                int placed = 0;
                for (int k = 0; k < count * 8 && placed < count; k++)
                {
                    float angle = Next(random, 0f, Mathf.PI * 2f);
                    float reach = Mathf.Sqrt((float)random.NextDouble()) * 0.62f;
                    Vector3 point = hall.center + new Vector3(Mathf.Cos(angle) * hall.radiusX * reach, 1.6f, Mathf.Sin(angle) * hall.radiusZ * reach);
                    if (!Physics.Raycast(point, Vector3.down, out RaycastHit floor, 4.5f, solidMask, QueryTriggerInteraction.Ignore) || !Roofed(floor.point)) continue;
                    planned.Add(new AbismoPost { enemyId = "morcego_lume", position = floor.point, yaw = Next(random, 0f, 360f), leash = 38f, poi = -1 });
                    placed++;
                }
                if (placed == 0) continue;
                hearts.Add(hall.center);
                wanted--;
            }
        }

        static CaveChamber Hall(CaveLayout cave)
        {
            CaveChamber best = null;
            for (int i = 0; i < cave.chambers.Count; i++)
            {
                CaveChamber chamber = cave.chambers[i];
                if (chamber.pocket || chamber.height < 3.6f || best != null && chamber.radiusX * chamber.radiusZ <= best.radiusX * best.radiusZ) continue;
                best = chamber;
            }
            return best;
        }

        static void Settle(Pack pack, PoiGenerator owner, TerrainGenerator terrain, System.Random random, List<Vector3> hearts, List<AbismoPost> planned)
        {
            for (int attempt = 0; attempt < tries; attempt++)
            {
                float angle = Next(random, 0f, Mathf.PI * 2f);
                float reach = Mathf.Sqrt((float)random.NextDouble()) * 545f;
                var spot = new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach);
                if (!Fits(pack, spot, owner, terrain, hearts, out Vector3 heart)) continue;
                hearts.Add(heart);
                int count = random.Next(pack.least, pack.most + 1);
                int placed = 0;
                for (int i = 0; i < count * 5 && placed < count; i++)
                {
                    Vector3 point = heart + (placed == 0 ? Vector3.zero : new Vector3(Next(random, -1f, 1f), 0f, Next(random, -1f, 1f)) * pack.spread);
                    if (!Stand(ref point, terrain) || pack.region == Region.Roofs && !Roofed(point)) continue;
                    planned.Add(new AbismoPost { enemyId = pack.enemyId, position = point, yaw = Next(random, 0f, 360f), leash = pack.leash, poi = -1 });
                    placed++;
                }
                if (pack.partnerId == null) return;
                for (int i = 0; i < 6; i++)
                {
                    Vector3 point = heart + Quaternion.Euler(0f, Next(random, 0f, 360f), 0f) * Vector3.forward * Next(random, 5f, 9f);
                    if (!Stand(ref point, terrain)) continue;
                    planned.Add(new AbismoPost { enemyId = pack.partnerId, position = point, yaw = Next(random, 0f, 360f), leash = pack.leash, poi = -1 });
                    return;
                }
                return;
            }
        }

        static float Next(System.Random random, float from, float to) => from + (float)random.NextDouble() * (to - from);

        static bool Fits(Pack pack, Vector3 spot, PoiGenerator owner, TerrainGenerator terrain, List<Vector3> hearts, out Vector3 heart)
        {
            heart = spot;
            TerrainShape shape = terrain.shape;
            if (pack.region == Region.Geodes && shape.GeodeAt(spot.x, spot.z) < 0.55f || pack.region == Region.Fungus && shape.FungusAt(spot.x, spot.z) < 0.55f) return false;
            if (pack.region == Region.Anywhere && (shape.GeodeAt(spot.x, spot.z) > 0.5f || shape.FungusAt(spot.x, spot.z) > 0.5f)) return false;
            if (shape.NadirAt(spot.x, spot.z) > 0.05f || shape.InChasm(spot.x, spot.z, 10f) || !Stand(ref heart, terrain)) return false;
            for (int i = 0; i < hearts.Count; i++) if (Flat(hearts[i] - heart) < apart * apart) return false;
            if (Game.pois != null && Game.pois.IsSafeZone(heart) || Deadzone.Contains(heart, 30f)) return false;
            IReadOnlyList<PoiInfo> places = owner.pois;
            for (int i = 0; i < places.Count; i++)
            {
                bool calm = places[i].kind == PoiKind.Town || places[i].kind == PoiKind.Trader || places[i].kind == PoiKind.Castle || places[i].kind == PoiKind.BossArena;
                float limit = places[i].radius + (calm ? 34f : 8f);
                if (Flat(places[i].position - heart) < limit * limit) return false;
            }
            IReadOnlyList<Vector3> starts = owner.spawnPoints;
            for (int i = 0; i < starts.Count; i++) if (Flat(starts[i] - heart) < pack.shy * pack.shy) return false;
            return pack.region != Region.Roofs || Roofed(heart);
        }

        static float Flat(Vector3 value) => value.x * value.x + value.z * value.z;

        static bool Stand(ref Vector3 point, TerrainGenerator terrain)
        {
            if (!terrain.IsLand(point.x, point.z) || terrain.GetNormal(point.x, point.z).y < 0.84f) return false;
            point.y = terrain.GetHeight(point.x, point.z);
            if (point.y < terrain.WaterLevelAt(point.x, point.z) + 0.3f) return false;
            Vector3 bottom = point + Vector3.up * 0.95f;
            return !Physics.CheckCapsule(bottom, bottom + Vector3.up * 0.9f, 0.6f, solidMask, QueryTriggerInteraction.Ignore);
        }

        static bool Roofed(Vector3 point) => Physics.Raycast(point + Vector3.up * 1.4f, Vector3.up, out RaycastHit hit, roofReach, solidMask, QueryTriggerInteraction.Ignore) && hit.normal.y < -0.4f && hit.distance > 2f;
    }
}
