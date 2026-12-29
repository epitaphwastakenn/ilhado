using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class PoiGenerator
    {
        const float roadPiece = 96f;
        const float cavernRoadPiece = 192f;

        IEnumerator<LoadPause> BuildRoads(LoadPlan plan)
        {
            RoadNetwork network = terrain.roadMap;
            if (network == null || network.lines.Count == 0)
            {
                BuildOldEnds();
                yield break;
            }
            var roads = new GameObject("Estradas");
            roads.layer = Layers.world;
            roads.transform.SetParent(transform, false);
            staticObjects.Add(roads);
            var ribbon = new RoadRibbon(network, terrain.RoadHeight, terrain.seed);
            var surface = new MeshKit();
            yield return LoadPause.Work(() =>
            {
                ribbon.Build();
                surface.Weave(ribbon.vertices.ToArray(), ribbon.normals.ToArray(), ribbon.uvs.ToArray(), ribbon.indices.ToArray(), Vector3.zero);
            });
            plan.Advance();
            Material skin = Skin();
            skinFloor = 0f;
            Dress(surface, skin, MatterSkin.Road);
            yield return LoadPause.Run(ShowPieces(roads.transform, surface, skin, "Pista", false));
            plan.Advance();
            yield return LoadPause.Run(terrain.AddRoadColliders(roads.transform, ribbon.solidVertices, ribbon.solidIndices));
            plan.Advance();
            build.Begin(this, terrain, -1, map.biome, WorldNoise.Combine(terrain.seed, 60607), roads.transform);
            build.Frame(Vector3.zero, 0f);
            yield return LoadPause.Run(RoadDressing.Build(build, network, sites));
            yield return LoadPause.slice;
            Dress(build.kit, skin, MatterSkin.Soft);
            yield return LoadPause.Run(ShowPieces(roads.transform, build.kit, skin, "Beira", true));
            plan.Advance();
            yield return LoadPause.Run(ShowPieces(roads.transform, build.glow, glowMaterial != null ? glowMaterial : material, "Brilho", false));
            build.FinishFine();
            for (int d = 0; d < build.details.Count; d++)
            {
                FinishDetail(roads.transform, build.details[d], skin);
                yield return LoadPause.slice;
            }
            terrain.ForgetRoadHeights();
        }

        void BuildOldEnds()
        {
            var ends = new GameObject("Pontas de rua");
            ends.layer = Layers.world;
            ends.transform.SetParent(transform, false);
            staticObjects.Add(ends);
            build.Begin(this, terrain, -1, map.biome, WorldNoise.Combine(terrain.seed, 60611), ends.transform);
            build.Frame(Vector3.zero, 0f);
            if (RoadOldEnds.Build(build, terrain, sites) == 0) return;
            LoadRun.Finish(ShowPieces(ends.transform, build.kit, Dressed(build.kit, MatterSkin.Road), "Ponta", false));
        }

        Material Dressed(MeshKit kit, MatterSkin worn)
        {
            Material skin = Skin();
            skinFloor = 0f;
            Dress(kit, skin, worn);
            return skin;
        }

        IEnumerator<LoadPause> ShowPieces(Transform parent, MeshKit kit, Material pieceMaterial, string pieceName, bool shadows)
        {
            if (kit.triangleCount == 0) yield break;
            var packing = new MeshKit.Packing(kit, pieceName, terrain.biome == Biome.Cavern ? cavernRoadPiece : roadPiece, null);
            yield return LoadPause.Wait(packing.task);
            for (int i = 0; i < packing.count; i++)
            {
                Show(parent, packing.Take(i), pieceMaterial, pieceName, shadows);
                yield return LoadPause.slice;
            }
        }
    }
}
