using System.Collections.Generic;
using System.IO;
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
            const string diary = "Logs/detalhe.txt";
            const string avoided = "Logs/detalhe_pula.txt";
            Directory.CreateDirectory("Logs");
            if (File.Exists(diary))
            {
                string[] before = File.ReadAllLines(diary);
                if (before.Length > 0 && before[before.Length - 1].StartsWith("vai ")) File.AppendAllText(avoided, before[before.Length - 1].Substring(4) + "\n");
            }
            File.WriteAllText(diary, string.Empty);
            var skip = new HashSet<string>(File.Exists(avoided) ? File.ReadAllLines(avoided) : new string[0]);
            foreach (string guid in AssetDatabase.FindAssets("t:Mesh", folders))
            {
                foreach (Object one in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(guid)))
                {
                    if (!(one is Mesh mesh) || mesh.lodCount > 1 || mesh.subMeshCount == 0 || mesh.GetTopology(0) != MeshTopology.Triangles) continue;
                    long triangles = 0;
                    for (int i = 0; i < mesh.subMeshCount; i++) triangles += (long)mesh.GetIndexCount(i) / 3;
                    if (triangles < smallest) continue;
                    string place = AssetDatabase.GUIDToAssetPath(guid) + "#" + mesh.name;
                    if (skip.Contains(place))
                    {
                        Debug.Log("[Detalhe] sem níveis: " + place);
                        continue;
                    }
                    MendNormals(mesh);
                    File.AppendAllText(diary, "vai " + place + "\n");
                    MeshLodUtility.GenerateMeshLods(mesh, MeshLodUtility.LodGenerationFlags.DiscardOddLevels, levels);
                    File.AppendAllText(diary, "ok\n");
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
            File.WriteAllText(diary, "ok\n");
            Debug.Log($"[Detalhe] {made} malhas com níveis, {stuck} sem ganho, de {full} para {far} triângulos ao longe\n" + string.Join("\n", lines));
        }

        static void MendNormals(Mesh mesh)
        {
            Vector3[] normals = mesh.normals;
            if (normals.Length == 0) return;
            bool mended = false;
            for (int i = 0; i < normals.Length; i++)
            {
                float size = normals[i].sqrMagnitude;
                if (size > 0.25f && size < 4f) continue;
                normals[i] = float.IsNaN(size) || size < 1e-12f ? Vector3.up : normals[i].normalized;
                mended = true;
            }
            if (!mended) return;
            mesh.normals = normals;
            Debug.Log("[Detalhe] normais consertadas: " + mesh.name);
        }
    }
}
