using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class DeadzoneBuilder
    {
        const int cloudSide = 64;

        static double CloudHash(int x, int y, int z, int seed)
        {
            unchecked
            {
                uint h = (uint)x * 374761393u + (uint)y * 668265263u + (uint)z * 2147483647u + (uint)seed * 1274126177u;
                h = (h ^ (h >> 13)) * 1103515245u;
                h = (h ^ (h >> 16)) * 2654435761u;
                h ^= h >> 15;
                return h / 4294967296.0;
            }
        }

        static double CloudCells(double x, double y, double z, int cells, int seed)
        {
            x *= cells;
            y *= cells;
            z *= cells;
            int cx = (int)System.Math.Floor(x), cy = (int)System.Math.Floor(y), cz = (int)System.Math.Floor(z);
            double best = 9.0;
            for (int i = cx - 1; i <= cx + 1; i++)
            {
                for (int j = cy - 1; j <= cy + 1; j++)
                {
                    for (int k = cz - 1; k <= cz + 1; k++)
                    {
                        int a = (i + cells) % cells, b = (j + cells) % cells, c = (k + cells) % cells;
                        double dx = i + CloudHash(a, b, c, seed) - x;
                        double dy = j + CloudHash(a, b, c, seed + 1) - y;
                        double dz = k + CloudHash(a, b, c, seed + 2) - z;
                        best = System.Math.Min(best, dx * dx + dy * dy + dz * dz);
                    }
                }
            }
            return 1.0 - System.Math.Min(System.Math.Sqrt(best), 1.0);
        }

        static double CloudSlope(int x, int y, int z, int cells, int seed, double dx, double dy, double dz)
        {
            int a = x % cells, b = y % cells, c = z % cells;
            double up = CloudHash(a, b, c, seed) * 2.0 - 1.0;
            double turn = CloudHash(a, b, c, seed + 1) * 2.0 * System.Math.PI;
            double flat = System.Math.Sqrt(System.Math.Max(0.0, 1.0 - up * up));
            return flat * System.Math.Cos(turn) * dx + flat * System.Math.Sin(turn) * dy + up * dz;
        }

        static double CloudWaves(double x, double y, double z, int cells, int seed)
        {
            x *= cells;
            y *= cells;
            z *= cells;
            int cx = (int)System.Math.Floor(x), cy = (int)System.Math.Floor(y), cz = (int)System.Math.Floor(z);
            double fx = x - cx, fy = y - cy, fz = z - cz;
            double u = fx * fx * fx * (fx * (fx * 6.0 - 15.0) + 10.0);
            double v = fy * fy * fy * (fy * (fy * 6.0 - 15.0) + 10.0);
            double w = fz * fz * fz * (fz * (fz * 6.0 - 15.0) + 10.0);
            double sum = 0.0;
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    for (int k = 0; k < 2; k++) sum += (i == 0 ? 1.0 - u : u) * (j == 0 ? 1.0 - v : v) * (k == 0 ? 1.0 - w : w) * CloudSlope(cx + i, cy + j, cz + k, cells, seed, fx - i, fy - j, fz - k);
                }
            }
            return sum;
        }

        static Texture3D CloudVolume()
        {
            string path = AssetPaths.materials + "/CeuDoPocoNuvens.asset";
            var data = new byte[cloudSide * cloudSide * cloudSide * 2];
            Parallel.For(0, cloudSide, iz =>
            {
                double z = (iz + 0.5) / cloudSide;
                for (int iy = 0; iy < cloudSide; iy++)
                {
                    double y = (iy + 0.5) / cloudSide;
                    for (int ix = 0; ix < cloudSide; ix++)
                    {
                        double x = (ix + 0.5) / cloudSide;
                        double waves = 0.0;
                        for (int i = 0; i < 4; i++) waves += CloudWaves(x, y, z, 4 << i, 50 + 7 * i) / (1 << i);
                        waves = System.Math.Max(0.0, System.Math.Min(1.0, waves * 0.62 + 0.5));
                        double cells = CloudCells(x, y, z, 4, 100) * 0.625 + CloudCells(x, y, z, 8, 110) * 0.25 + CloudCells(x, y, z, 16, 120) * 0.125;
                        double mass = cells + waves * (1.0 - cells);
                        double fine = CloudCells(x, y, z, 6, 200) * 0.55 + CloudCells(x, y, z, 12, 210) * 0.3 + CloudCells(x, y, z, 24, 220) * 0.15;
                        int at = (iz * cloudSide * cloudSide + iy * cloudSide + ix) * 2;
                        data[at] = (byte)System.Math.Round(System.Math.Max(0.0, System.Math.Min(1.0, mass)) * 255.0);
                        data[at + 1] = (byte)System.Math.Round(System.Math.Max(0.0, System.Math.Min(1.0, fine)) * 255.0);
                    }
                }
            });
            var volume = new Texture3D(cloudSide, cloudSide, cloudSide, GraphicsFormat.R8G8_UNorm, TextureCreationFlags.MipChain) { name = "CeuDoPocoNuvens", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear };
            volume.SetPixelData(data, 0);
            volume.Apply(true, false);
            if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(volume, path);
            return volume;
        }

        static void RiseLight(Transform parent, DeadzoneSet.Spot spot, string theme, Dictionary<string, List<Renderer>> rooms)
        {
            const int sides = 24;
            float reach = spot.size.x / Mathf.Cos(Mathf.PI / sides);
            var points = new Vector3[sides * 2 + 2];
            var triangles = new List<int>();
            points[sides * 2 + 1] = Vector3.up * spot.size.y;
            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides;
                points[i] = new Vector3(Mathf.Sin(angle) * reach, 0f, Mathf.Cos(angle) * reach);
                points[i + sides] = points[i] + Vector3.up * spot.size.y;
                int next = (i + 1) % sides;
                triangles.AddRange(new[] { i, next, i + sides, next, next + sides, i + sides, sides * 2, next, i, sides * 2 + 1, i + sides, next + sides });
            }
            var mesh = new Mesh { name = "Raios_" + spot.kind };
            mesh.SetVertices(points);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            var material = new Material(Shader.Find("Ilhado/WellShafts")) { name = "Raios_" + spot.kind };
            material.SetFloat("_Radius", spot.size.x);
            material.SetFloat("_Height", spot.size.y);
            material.SetFloat("_Strength", spot.size.z);
            GameObject host = BuildKit.NewObject("Raios " + spot.kind, parent);
            host.transform.localPosition = spot.position;
            MeshRenderer renderer = BuildKit.AddMesh(host, BuildKit.SaveMesh(mesh, meshFolder + "/" + theme + "/raios_" + spot.kind + ".asset"), BuildKit.SaveAsset(material, AssetPaths.materials + "/Raios_" + spot.kind + ".mat"), false);
            renderer.receiveShadows = false;
            if (rooms.TryGetValue(spot.kind, out List<Renderer> inside)) inside.Add(renderer);
        }
    }
}
