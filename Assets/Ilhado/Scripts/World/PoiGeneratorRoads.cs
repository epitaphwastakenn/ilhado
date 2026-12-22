using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class PoiGenerator
    {
        const float roadPiece = 96f;

        void BuildRoads()
        {
            RoadNetwork network = terrain.roadMap;
            if (network == null || network.lines.Count == 0)
            {
                BuildOldEnds();
                return;
            }
            var roads = new GameObject("Estradas");
            roads.layer = Layers.world;
            roads.transform.SetParent(transform, false);
            staticObjects.Add(roads);
            var ribbon = new RoadRibbon(network, terrain.RoadHeight, terrain.seed);
            ribbon.Build();
            var surface = new MeshKit();
            surface.Weave(ribbon.vertices.ToArray(), ribbon.normals.ToArray(), ribbon.uvs.ToArray(), ribbon.indices.ToArray(), Vector3.zero);
            ShowPieces(roads.transform, surface, material != null ? material : terrain.terrainMaterial, "Pista", false);
            terrain.AddRoadColliders(roads.transform, ribbon.solidVertices, ribbon.solidIndices);
            build.Begin(this, terrain, -1, map.biome, WorldNoise.Combine(terrain.seed, 60607), roads.transform);
            build.Frame(Vector3.zero, 0f);
            RoadDressing.Build(build, network, sites);
            ShowPieces(roads.transform, build.kit, material != null ? material : terrain.terrainMaterial, "Beira", true);
            ShowPieces(roads.transform, build.glow, glowMaterial != null ? glowMaterial : material, "Brilho", false);
            build.FinishFine();
            for (int d = 0; d < build.details.Count; d++) FinishDetail(roads.transform, build.details[d], material != null ? material : terrain.terrainMaterial);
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
            ShowPieces(ends.transform, build.kit, material != null ? material : terrain.terrainMaterial, "Ponta", false);
        }

        void ShowPieces(Transform parent, MeshKit kit, Material pieceMaterial, string pieceName, bool shadows)
        {
            if (kit.vertexCount == 0) return;
            pieces.Clear();
            kit.Pack(pieceName, roadPiece, pieces);
            for (int i = 0; i < pieces.Count; i++) Show(parent, pieces[i], pieceMaterial, pieceName, shadows);
        }
    }
}
