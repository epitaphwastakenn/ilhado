using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class DeadzoneBuilder
    {
        const int rockBlends = 3;
        static readonly float[] rockLayers = { 0.18f, 0.3f, 1f, 0.22f };

        static bool IsRockSkin(string kind) => kind == "rocha";

        static Material RockSkin(string kind)
        {
            if (!IsRockSkin(kind)) return null;
            return BuildKit.SaveAsset(new Material(Shader.Find("Ilhado/Cave")) { name = "RochaDaZona" }, AssetPaths.materials + "/RochaDaZona.mat");
        }

        static Mesh RockMesh(BlenderPart part, string name, string theme)
        {
            var places = new Dictionary<Vector3Int, int>();
            var weld = new int[part.points.Length];
            var points = new List<Vector3>();
            for (int i = 0; i < part.points.Length; i++)
            {
                Vector3Int key = Vector3Int.RoundToInt(part.points[i] * 500f);
                if (!places.TryGetValue(key, out weld[i]))
                {
                    places[key] = weld[i] = points.Count;
                    points.Add(part.points[i]);
                }
            }
            int count = points.Count;
            var colors = new Vector4[count];
            var normals = new Vector3[count];
            var near = new HashSet<int>[count];
            for (int i = 0; i < count; i++) near[i] = new HashSet<int>();
            var triangles = new List<int>(part.triangles.Length);
            for (int t = 0; t < part.triangles.Length; t += 3)
            {
                int a = weld[part.triangles[t]], b = weld[part.triangles[t + 1]], c = weld[part.triangles[t + 2]];
                if (a == b || b == c || a == c) continue;
                Vector3 side = Vector3.Cross(points[b] - points[a], points[c] - points[a]);
                Color tint = Palette.At(part.uvs[part.triangles[t]]);
                Vector4 paint = new Vector4(tint.r, tint.g, tint.b, 1f) * side.magnitude;
                foreach (int corner in new[] { a, b, c })
                {
                    colors[corner] += paint;
                    normals[corner] += side;
                    triangles.Add(corner);
                }
                near[a].UnionWith(new[] { b, c });
                near[b].UnionWith(new[] { a, c });
                near[c].UnionWith(new[] { a, b });
            }
            for (int i = 0; i < count; i++)
            {
                colors[i] /= Mathf.Max(0.00001f, colors[i].w);
                normals[i] = normals[i].normalized;
            }
            for (int pass = 0; pass < rockBlends; pass++)
            {
                var next = new Vector4[count];
                for (int i = 0; i < count; i++)
                {
                    Vector4 sum = Vector4.zero;
                    foreach (int other in near[i]) sum += colors[other];
                    next[i] = near[i].Count > 0 ? Vector4.Lerp(colors[i], sum / near[i].Count, 0.55f) : colors[i];
                }
                colors = next;
            }
            float layers = rockLayers[Mathf.Max(0, System.Array.FindIndex(themes, theme.StartsWith))];
            var paints = new Color[count];
            var lights = new Vector4[count];
            var earths = new Vector4[count];
            var dusts = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                Vector3 world = points[i] + part.pivot;
                float bend = 0f;
                foreach (int other in near[i]) bend += Vector3.Dot((points[other] - points[i]).normalized, normals[i]);
                float shade = Mathf.Clamp(1f - bend / Mathf.Max(1, near[i].Count) * 0.75f, 0.5f, 1f);
                float tone = Mathf.PerlinNoise(world.x * 0.31f + world.y * 0.23f + 40f, world.z * 0.31f - world.y * 0.19f + 40f) * 0.7f + Mathf.PerlinNoise(world.x * 0.97f + 70f, world.z * 0.97f + world.y * 0.6f + 70f) * 0.3f;
                float dim = Mathf.Lerp(0.84f, 1.14f, tone) * Mathf.Lerp(0.8f, 1f, shade);
                float wall = Mathf.InverseLerp(0.9f, 0.6f, normals[i].y);
                paints[i] = new Color(Mathf.Clamp01(colors[i].x * dim), Mathf.Clamp01(colors[i].y * dim), Mathf.Clamp01(colors[i].z * dim), shade);
                lights[i] = new Vector4(1f, 0f, wall, wall * layers);
                earths[i] = new Vector4(0f, 0f, 0f, 1f);
            }
            var mesh = new Mesh { name = name, indexFormat = count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetColors(paints);
            mesh.SetUVs(0, lights);
            mesh.SetUVs(1, earths);
            mesh.SetUVs(2, dusts);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static void AddShell(GameObject host, BlenderModel model, string folder, string shell)
        {
            foreach (string kind in new[] { "terra", "malha", "rocha" })
            {
                if (model.Has(kind + ";" + shell)) host.AddComponent<MeshCollider>().sharedMesh = BuildKit.Load<Mesh>(folder + "/" + kind + "_" + shell + ".asset");
            }
        }
    }
}
