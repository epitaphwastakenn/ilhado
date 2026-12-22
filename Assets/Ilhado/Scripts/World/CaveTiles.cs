using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        sealed class CaveTiles
        {
            readonly CaveSurface surface;
            readonly CavePaint paint;
            readonly int[] remap;
            readonly int[] stamp;
            readonly List<int> used = new List<int>();
            int pass;

            public CaveTiles(CaveSurface surface, CavePaint paint)
            {
                this.surface = surface;
                this.paint = paint;
                remap = new int[surface.vertices.Count];
                stamp = new int[surface.vertices.Count];
            }

            int[] Collect(List<int> list)
            {
                pass++;
                used.Clear();
                var indices = new int[list.Count * 3];
                for (int k = 0; k < list.Count; k++)
                {
                    for (int corner = 0; corner < 3; corner++)
                    {
                        int vertex = surface.triangles[list[k] + corner];
                        if (stamp[vertex] != pass)
                        {
                            stamp[vertex] = pass;
                            remap[vertex] = used.Count;
                            used.Add(vertex);
                        }
                        indices[k * 3 + corner] = remap[vertex];
                    }
                }
                return indices;
            }

            Mesh Begin(string name, out Vector3[] points)
            {
                points = new Vector3[used.Count];
                for (int i = 0; i < points.Length; i++) points[i] = surface.vertices[used[i]];
                var mesh = new Mesh { name = name };
                if (points.Length > 65000) mesh.indexFormat = IndexFormat.UInt32;
                mesh.SetVertices(points);
                return mesh;
            }

            void SetNormals(Mesh mesh)
            {
                var normals = new Vector3[used.Count];
                for (int i = 0; i < normals.Length; i++) normals[i] = surface.normals[used[i]];
                mesh.SetNormals(normals);
            }

            public Mesh Rock(List<int> list)
            {
                int[] indices = Collect(list);
                Mesh mesh = Begin("Caverna", out Vector3[] _);
                SetNormals(mesh);
                var colors = new Color32[used.Count];
                var lights = new Vector4[used.Count];
                var earths = new Vector4[used.Count];
                var dusts = new Vector2[used.Count];
                for (int i = 0; i < colors.Length; i++)
                {
                    colors[i] = paint.colors[used[i]];
                    lights[i] = paint.lights[used[i]];
                    earths[i] = paint.earths[used[i]];
                    dusts[i] = paint.dusts[used[i]];
                }
                mesh.SetColors(colors);
                mesh.SetUVs(0, lights);
                mesh.SetUVs(1, earths);
                mesh.SetUVs(2, dusts);
                mesh.SetIndices(indices, MeshTopology.Triangles, 0, true);
                return mesh;
            }

            public Mesh Earth(List<int> list, TerrainGenerator terrain)
            {
                int[] indices = Collect(list);
                Mesh mesh = Begin("Entrada", out Vector3[] points);
                SetNormals(mesh);
                var uvs = new Vector2[points.Length];
                for (int i = 0; i < uvs.Length; i++) uvs[i] = terrain.GroundUv(points[i]);
                mesh.SetUVs(0, uvs);
                mesh.SetIndices(indices, MeshTopology.Triangles, 0, true);
                return mesh;
            }

            public Mesh Solid(List<int> list)
            {
                int[] indices = Collect(list);
                Mesh mesh = Begin("CavernaColisao", out Vector3[] _);
                mesh.SetIndices(indices, MeshTopology.Triangles, 0, true);
                return mesh;
            }
        }
    }
}
