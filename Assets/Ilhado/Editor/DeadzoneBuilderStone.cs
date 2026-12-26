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

        sealed class StoneWeb
        {
            public BlenderModel model;
            public readonly Dictionary<Vector3Int, int> spots = new Dictionary<Vector3Int, int>();
            public readonly List<Vector4> paints = new List<Vector4>();
            public readonly List<float> sick = new List<float>();
            public readonly List<float> shades = new List<float>();
        }

        const int stoneBlends = 5;
        static StoneWeb stoneWeb;

        static Vector3Int StoneKey(BlenderPart part, int point) => Vector3Int.RoundToInt((part.points[point] + part.pivot) * stoneWeld);

        static StoneWeb WebOf(BlenderModel model)
        {
            if (stoneWeb != null && stoneWeb.model == model) return stoneWeb;
            var web = new StoneWeb { model = model };
            var corners = new List<Vector3>();
            var sums = new List<Vector3>();
            var weights = new List<float>();
            var near = new List<HashSet<int>>();
            var faces = new List<int>();
            Color32 crust = Palette.ColorOf(Swatch.NadirCrust);
            Color32 ember = Palette.ColorOf(Swatch.NadirRedDark);
            foreach (BlenderPart part in model.parts)
            {
                if (part.triangles.Length == 0 || !IsRockSkin(part.name.Split(';')[0])) continue;
                for (int t = 0; t < part.triangles.Length; t += 3)
                {
                    Vector3 side = SideOf(part, t);
                    float area = Mathf.Max(1e-6f, side.magnitude);
                    Color32 tint = Palette.At(part.uvs[part.triangles[t]]);
                    float ill = Near(tint, crust) || Near(tint, ember) ? 1f : 0f;
                    Color tone = tint;
                    int first = faces.Count;
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3Int key = StoneKey(part, part.triangles[t + k]);
                        if (!web.spots.TryGetValue(key, out int spot))
                        {
                            web.spots[key] = spot = corners.Count;
                            corners.Add(part.points[part.triangles[t + k]] + part.pivot);
                            sums.Add(Vector3.zero);
                            web.paints.Add(Vector4.zero);
                            web.sick.Add(0f);
                            weights.Add(0f);
                            near.Add(new HashSet<int>());
                        }
                        sums[spot] += side;
                        web.paints[spot] += new Vector4(tone.r, tone.g, tone.b, 1f) * area;
                        web.sick[spot] += ill * area;
                        weights[spot] += area;
                        faces.Add(spot);
                    }
                    for (int k = 0; k < 3; k++)
                    {
                        near[faces[first + k]].Add(faces[first + (k + 1) % 3]);
                        near[faces[first + (k + 1) % 3]].Add(faces[first + k]);
                    }
                }
            }
            int count = corners.Count;
            for (int i = 0; i < count; i++)
            {
                web.paints[i] /= weights[i];
                web.sick[i] /= weights[i];
                float bend = 0f;
                foreach (int other in near[i]) bend += Vector3.Dot((corners[other] - corners[i]).normalized, sums[i].normalized);
                web.shades.Add(Mathf.Clamp(1.02f - bend / Mathf.Max(1, near[i].Count) * 0.75f, 0.5f, 1f));
            }
            for (int pass = 0; pass < stoneBlends; pass++)
            {
                var paints = new Vector4[count];
                var sick = new float[count];
                var shades = new float[count];
                for (int i = 0; i < count; i++)
                {
                    Vector4 paint = Vector4.zero;
                    float ill = 0f;
                    float shade = 0f;
                    foreach (int other in near[i])
                    {
                        paint += web.paints[other];
                        ill += web.sick[other];
                        shade += web.shades[other];
                    }
                    float share = 1f / Mathf.Max(1, near[i].Count);
                    paints[i] = Vector4.Lerp(web.paints[i], paint * share, 0.6f);
                    sick[i] = Mathf.Lerp(web.sick[i], ill * share, 0.6f);
                    shades[i] = pass < 2 ? Mathf.Lerp(web.shades[i], shade * share, 0.5f) : web.shades[i];
                }
                for (int i = 0; i < count; i++)
                {
                    web.paints[i] = paints[i];
                    web.sick[i] = sick[i];
                    web.shades[i] = shades[i];
                }
            }
            return stoneWeb = web;
        }

        static Mesh StoneMesh(BlenderModel model, BlenderPart part, string name)
        {
            StoneWeb web = WebOf(model);
            var kept = new Dictionary<int, int>();
            var points = new List<Vector3>();
            var paints = new List<Color>();
            var looks = new List<Vector4>();
            var triangles = new List<int>(part.triangles.Length);
            for (int t = 0; t < part.triangles.Length; t++)
            {
                int spot = web.spots[StoneKey(part, part.triangles[t])];
                if (!kept.TryGetValue(spot, out int index))
                {
                    kept[spot] = index = points.Count;
                    points.Add(part.points[part.triangles[t]]);
                    Vector4 paint = web.paints[spot];
                    paints.Add(new Color(paint.x, paint.y, paint.z, web.shades[spot]));
                    looks.Add(new Vector4(0f, web.sick[spot], Mathf.Lerp(1f, 0.3f, web.sick[spot]), 0f));
                }
                triangles.Add(index);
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
