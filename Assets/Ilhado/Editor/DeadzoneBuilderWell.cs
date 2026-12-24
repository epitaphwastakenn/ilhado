using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class DeadzoneBuilder
    {
        static bool IsWellSkin(string kind) => kind == "ceu" || kind == "agua";

        static Material WellSkin(string kind)
        {
            if (!IsWellSkin(kind)) return null;
            bool sky = kind == "ceu";
            string path = AssetPaths.materials + (sky ? "/CeuDoPoco.mat" : "/AguaNegra.mat");
            var material = new Material(Shader.Find(sky ? "Ilhado/WellSky" : "Ilhado/BlackWater")) { name = sky ? "CeuDoPoco" : "AguaNegra" };
            if (sky) material.SetTexture("_Clouds", CloudVolume());
            return BuildKit.SaveAsset(material, path);
        }

        static void RiseDrops(Transform parent, DeadzoneSet.Spot spot, string theme, Dictionary<string, List<Renderer>> rooms)
        {
            string[] names = spot.kind.Split('.');
            bool dome = names.Length > 1 && names[1] == "cupula";
            int count = Mathf.Max(1, Mathf.RoundToInt(spot.size.z));
            var random = new System.Random(4127 + count);
            var points = new Vector3[count * 4];
            var corners = new Vector2[count * 4];
            var seeds = new Vector4[count * 4];
            var triangles = new int[count * 6];
            for (int i = 0; i < count; i++)
            {
                var seed = new Vector4((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble());
                for (int k = 0; k < 4; k++)
                {
                    int at = i * 4 + k;
                    corners[at] = new Vector2(k == 0 || k == 3 ? -1f : 1f, k < 2 ? -1f : 1f);
                    seeds[at] = seed;
                }
                int from = i * 4;
                int[] quad = { from, from + 2, from + 1, from, from + 3, from + 2 };
                quad.CopyTo(triangles, i * 6);
            }
            var mesh = new Mesh { name = "Gotas_" + names[0] };
            mesh.SetVertices(points);
            mesh.SetUVs(0, corners);
            mesh.SetUVs(1, seeds);
            mesh.SetTriangles(triangles, 0);
            mesh.bounds = new Bounds(new Vector3(0f, spot.size.y * 0.5f, 0f), new Vector3(spot.size.x * 2f, spot.size.y, spot.size.x * 2f));
            var material = new Material(Shader.Find("Ilhado/WellDrops")) { name = "Gotas_" + names[0] };
            material.SetFloat("_Radius", spot.size.x);
            material.SetFloat("_Height", spot.size.y);
            material.SetFloat("_Dome", dome ? 1f : 0f);
            GameObject host = BuildKit.NewObject("Gotas " + names[0], parent);
            host.transform.localPosition = spot.position;
            MeshRenderer renderer = BuildKit.AddMesh(host, BuildKit.SaveMesh(mesh, meshFolder + "/" + theme + "/gotas_" + names[0] + ".asset"), BuildKit.SaveAsset(material, AssetPaths.materials + "/Gotas_" + names[0] + ".mat"), false);
            renderer.receiveShadows = false;
            if (rooms.TryGetValue(names[0], out List<Renderer> inside)) inside.Add(renderer);
        }
    }
}
