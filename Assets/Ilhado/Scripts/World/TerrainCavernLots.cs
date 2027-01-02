using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class CavernLots
    {
        public struct Pillar
        {
            public Vector2 center;
            public float radius;
            public int seed;
            public float[] draws;
            public int[] tags;
        }

        public struct Arch
        {
            public Vector2 left;
            public Vector2 right;
            public Vector2 center;
            public float rise;
            public float thick;
            public float half;
            public int seed;
            public bool span;
        }

        public readonly List<Pillar> pillars = new List<Pillar>();
        public readonly List<Arch> arches = new List<Arch>();
        public readonly List<Vector2> clearings = new List<Vector2>();
        public readonly List<CaveLayout> caves = new List<CaveLayout>();
        public bool ready;

        public void Clear()
        {
            pillars.Clear();
            arches.Clear();
            clearings.Clear();
            caves.Clear();
            ready = false;
        }

        public bool Meets(Vector2 point, float margin)
        {
            for (int i = 0; i < pillars.Count; i++) if ((pillars[i].center - point).sqrMagnitude < Square(pillars[i].radius * 1.75f + margin)) return true;
            for (int i = 0; i < arches.Count; i++)
            {
                if (arches[i].span) continue;
                if ((arches[i].left - point).sqrMagnitude < Square(6f + margin) || (arches[i].right - point).sqrMagnitude < Square(6f + margin)) return true;
            }
            return false;
        }

        public bool Undermined(Vector2 point, float margin)
        {
            for (int c = 0; c < caves.Count; c++)
            {
                CaveLayout cave = caves[c];
                if (point.x < cave.minX - margin || point.x > cave.maxX + margin || point.y < cave.minZ - margin || point.y > cave.maxZ + margin) continue;
                for (int i = 0; i < cave.chambers.Count; i++) if (Flat(cave.chambers[i].center, point) < Square(cave.chambers[i].reach + margin)) return true;
                for (int t = 0; t < cave.tunnels.Count; t++)
                {
                    CaveTunnel tunnel = cave.tunnels[t];
                    for (int i = 0; i < tunnel.points.Length; i++) if (Flat(tunnel.points[i], point) < Square(tunnel.halfWidths[i] + margin)) return true;
                }
            }
            return false;
        }

        static float Flat(Vector3 place, Vector2 point) => (new Vector2(place.x, place.z) - point).sqrMagnitude;

        static float Square(float value) => value * value;
    }

    public partial class TerrainGenerator
    {
        readonly CavernLots lots = new CavernLots();
        bool sounding;

        public CavernLots cavernLots => lots;

        IEnumerator<LoadPause> SoundSteps(MapDefinition map, int seed, int requestedGeneration, PoiGenerator pois)
        {
            sounding = true;
            try
            {
                ClearGenerated();
                this.map = map;
                this.seed = seed;
                worldGeneration = requestedGeneration > 0 ? requestedGeneration : SaveMigration.currentGeneration;
                askedGeneration = worldGeneration;
                biome = map.biome;
                seaLevel = map.seaLevel;
                islandRadius = Mathf.Max(20f, map.islandRadius);
                boundaryRadius = Mathf.Max(islandRadius + 4f, map.boundaryRadius);
                maxHeight = Mathf.Max(4f, map.maxHeight);
                int worldSeed = WorldNoise.Combine(seed, WorldNoise.StableHash(map.id));
                var shapeSettings = new TerrainShapeSettings { biome = map.biome, islandRadius = islandRadius, boundaryRadius = boundaryRadius, maxHeight = maxHeight, seaLevel = seaLevel };
                yield return LoadPause.Work(() => terrainShape = new TerrainShape(shapeSettings, worldSeed));
                beachHeight = terrainShape.beachHeight;
                paintNoise = new WorldNoise(WorldNoise.Combine(worldSeed, 303));
                ConfigureGrid(map.size);
                yield return LoadPause.Run(AbismoLibrary.Prepare(biome, worldGeneration));
                yield return LoadPause.Work(() => BuildHeights(worldSeed));
                yield return LoadPause.Try(pois.PlanSteps(map, seed, this));
                yield return LoadPause.Work(() =>
                {
                    PlanClearings(worldSeed, pois);
                    ApplyPatches();
                    SettleCavern();
                });
                PlanDeadzone(pois);
                yield return LoadPause.slice;
                yield return LoadPause.Work(() => GradeRoads(pois));
                yield return LoadPause.Work(ShapeCeiling);
                yield return LoadPause.Work(() => PlanCaves(worldSeed, pois));
                yield return LoadPause.Work(() =>
                {
                    CavernGround ground = OpenGround(worldSeed);
                    cascades.Clear();
                    CavernWaters.Plan(ground, CeilingAt, cascades);
                    CavernArches.Pick(ground, worldSeed, lots.arches);
                    CavernVault.Pick(ground, worldSeed, lots);
                });
                lots.clearings.AddRange(clearings);
                lots.caves.AddRange(caveLayouts);
                lots.ready = true;
            }
            finally
            {
                sounding = false;
            }
        }

        public bool isSounding => sounding;

        bool KeepClearings(PoiGenerator pois)
        {
            if (sounding || !lots.ready) return false;
            for (int i = 0; i < lots.clearings.Count; i++)
            {
                Vector2 center = lots.clearings[i];
                float y = GetHeight(center.x, center.y);
                if (RoadWithin(center, 24f) || pois != null && pois.IsInsidePoi(new Vector3(center.x, y, center.y), 24f)) continue;
                clearings.Add(center);
                AddPatch(new TerrainPatch { center = center, height = y, flatRadius = 15, blend = 16, flatten = true });
            }
            return true;
        }
    }
}
