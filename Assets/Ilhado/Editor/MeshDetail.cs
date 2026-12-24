using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class MeshDetail
    {
        const int smallest = 900;
        const int levels = 4;

        static readonly string[] folders = { "Assets/Ilhado/Meshes/Enemies", "Assets/Ilhado/Meshes/Bosses", "Assets/Ilhado/Meshes/Npc", "Assets/Ilhado/Meshes/Player", "Assets/Ilhado/Meshes/Vehicles", "Assets/Ilhado/Meshes/Toupeira" };

        [MenuItem("Ilhado/Níveis de detalhe das malhas")]
        public static void Run()
        {
            int made = 0;
            int stuck = 0;
            long full = 0;
            long far = 0;
            var lines = new List<string>();
            foreach (string guid in AssetDatabase.FindAssets("t:Mesh", folders))
            {
                foreach (Object one in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(guid)))
                {
                    if (!(one is Mesh mesh) || mesh.lodCount > 1 || mesh.subMeshCount == 0 || mesh.GetTopology(0) != MeshTopology.Triangles) continue;
                    long triangles = 0;
                    for (int i = 0; i < mesh.subMeshCount; i++) triangles += (long)mesh.GetIndexCount(i) / 3;
                    if (triangles < smallest) continue;
                    MeshLodUtility.GenerateMeshLods(mesh, MeshLodUtility.LodGenerationFlags.DiscardOddLevels, levels);
                    if (mesh.lodCount < 2)
                    {
                        stuck++;
                        continue;
                    }
                    long last = 0;
                    string steps = string.Empty;
                    for (int level = 0; level < mesh.lodCount; level++)
                    {
                        last = 0;
                        for (int i = 0; i < mesh.subMeshCount; i++) last += mesh.GetLod(i, level).indexCount / 3;
                        steps += " " + last;
                    }
                    made++;
                    full += triangles;
                    far += last;
                    EditorUtility.SetDirty(mesh);
                    if (lines.Count < 60) lines.Add(mesh.name + steps);
                }
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[Detalhe] {made} malhas com níveis, {stuck} sem ganho, de {full} para {far} triângulos ao longe\n" + string.Join("\n", lines));
        }
    }
}
