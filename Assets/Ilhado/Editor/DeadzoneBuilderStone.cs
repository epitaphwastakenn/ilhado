using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class DeadzoneBuilder
    {
        const float stoneWeld = 500f;

        static bool IsDeep(string theme) => theme.StartsWith("abismo");

        static Material StoneSkin(string kind)
        {
            if (!IsRockSkin(kind)) return null;
            Shader stone = Shader.Find("Ilhado/CavernStone");
            if (stone == null) return RockSkin(kind);
            var skin = new Material(stone) { name = "RochaDoNadir" };
            skin.SetColor("_Moss", new Color(0.2f, 0.07f, 0.1f));
            skin.SetColor("_Vein", new Color(15f, 1.5f, 2.6f));
            skin.SetFloat("_Layer", 0.55f);
            skin.SetFloat("_Grain", 1f);
            return BuildKit.SaveAsset(skin, AssetPaths.materials + "/RochaDoNadir.mat");
        }

        static Mesh StoneMesh(BlenderPart part, string name)
        {
            var spots = new Dictionary<Vector3Int, int>();
            var place = new int[part.points.Length];
            var sums = new List<Vector3>();
            var corners = new List<Vector3>();
            for (int i = 0; i < part.points.Length; i++)
            {
                Vector3Int key = Vector3Int.RoundToInt(part.points[i] * stoneWeld);
                if (!spots.TryGetValue(key, out place[i]))
                {
                    spots[key] = place[i] = corners.Count;
                    corners.Add(part.points[i]);
                    sums.Add(Vector3.zero);
                }
            }
            for (int t = 0; t < part.triangles.Length; t += 3)
            {
                Vector3 side = SideOf(part, t);
                for (int k = 0; k < 3; k++) sums[place[part.triangles[t + k]]] += side;
            }
            var bends = new float[corners.Count];
            var shares = new int[corners.Count];
            for (int t = 0; t < part.triangles.Length; t += 3)
            {
                for (int k = 0; k < 3; k++)
                {
                    int here = place[part.triangles[t + k]];
                    int next = place[part.triangles[t + (k + 1) % 3]];
                    Vector3 along = (corners[next] - corners[here]).normalized;
                    bends[here] += Vector3.Dot(along, sums[here].normalized);
                    bends[next] -= Vector3.Dot(along, sums[next].normalized);
                    shares[here]++;
                    shares[next]++;
                }
            }
            var welded = new Dictionary<(int spot, Color32 tint), int>();
            var points = new List<Vector3>();
            var paints = new List<Color>();
            var looks = new List<Vector4>();
            var triangles = new List<int>(part.triangles.Length);
            Color32 crust = Palette.ColorOf(Swatch.NadirCrust);
            Color32 ember = Palette.ColorOf(Swatch.NadirRedDark);
            for (int t = 0; t < part.triangles.Length; t += 3)
            {
                Color32 tint = Palette.At(part.uvs[part.triangles[t]]);
                bool sick = Near(tint, crust) || Near(tint, ember);
                for (int k = 0; k < 3; k++)
                {
                    int spot = place[part.triangles[t + k]];
                    if (!welded.TryGetValue((spot, tint), out int index))
                    {
                        welded[(spot, tint)] = index = points.Count;
                        points.Add(corners[spot]);
                        float shade = Mathf.Clamp(1.02f - bends[spot] / Mathf.Max(1, shares[spot]) * 0.75f, 0.5f, 1f);
                        Color tone = tint;
                        paints.Add(new Color(tone.r, tone.g, tone.b, shade));
                        looks.Add(new Vector4(0f, sick ? 1f : 0f, sick ? 0.3f : 1f, 0f));
                    }
                    triangles.Add(index);
                }
            }
            var mesh = new Mesh { name = name, indexFormat = points.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(points);
            mesh.SetColors(paints);
            mesh.SetUVs(0, looks);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        static Vector3 SideOf(BlenderPart part, int t) => Vector3.Cross(part.points[part.triangles[t + 1]] - part.points[part.triangles[t]], part.points[part.triangles[t + 2]] - part.points[part.triangles[t]]);

        static bool Near(Color32 a, Color32 b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < 12;
    }
}
