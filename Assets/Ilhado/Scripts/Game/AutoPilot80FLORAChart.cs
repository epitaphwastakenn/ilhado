using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80FLORAChart
    {
        const int size = 1100;

        static readonly (string title, Color32 color, int radius)[] marks =
        {
            ("Cogumelo Escada", new Color32(255, 240, 90, 255), 5),
            ("Cogumelo Mesa", new Color32(255, 240, 90, 255), 4),
            ("Cogumelo Tombado", new Color32(255, 240, 90, 255), 3),
            ("Cogumelo Guarda", new Color32(255, 92, 132, 255), 2),
            ("Cogumelo Pagode", new Color32(255, 92, 132, 255), 2),
            ("Cogumelo Sino", new Color32(70, 236, 205, 255), 2),
            ("Cogumelo", new Color32(70, 236, 205, 255), 1),
            ("Salgueiro", new Color32(110, 190, 255, 255), 2),
            ("Arvore Candeia", new Color32(255, 170, 60, 255), 2),
            ("Arvore Seca", new Color32(160, 140, 120, 255), 1),
            ("Geodo", new Color32(255, 120, 235, 255), 4),
            ("Arco de Cristal", new Color32(255, 255, 255, 255), 5),
            ("Cristais", new Color32(190, 120, 255, 255), 2),
            ("Cranio", new Color32(255, 255, 220, 255), 6),
            ("Costelas", new Color32(255, 255, 220, 255), 3),
            ("Trilho", new Color32(200, 90, 40, 255), 2),
            ("Marco de Vela", new Color32(255, 200, 40, 255), 3),
            ("Vitoria", new Color32(120, 255, 160, 255), 1),
            ("Cortina", new Color32(40, 160, 90, 255), 1),
            ("Orelhas", new Color32(150, 220, 120, 255), 1),
            ("Veio", new Color32(170, 170, 255, 255), 1),
            ("Arbusto", new Color32(220, 30, 70, 255), 1),
            ("Rocha", new Color32(250, 210, 40, 255), 1),
            ("Pedra", new Color32(40, 44, 60, 255), 1),
            ("Rochedo", new Color32(20, 24, 40, 255), 2),
            ("Agulha", new Color32(20, 24, 40, 255), 2),
            ("Laje", new Color32(20, 24, 40, 255), 2),
            ("Estalagmite", new Color32(90, 110, 170, 255), 1),
            ("Coluna", new Color32(230, 230, 230, 255), 2),
            ("Arco", new Color32(230, 230, 230, 255), 3),
            ("Elmo", new Color32(230, 230, 230, 255), 3)
        };

        public static void Draw(AutoPilot pilot, TerrainGenerator terrain)
        {
            float extent = terrain.mapWorldSize * 0.9f;
            var pixels = new Color32[size * size];
            for (int j = 0; j < size; j++)
            {
                float z = ((j + 0.5f) / size - 0.5f) * extent;
                for (int i = 0; i < size; i++)
                {
                    float x = ((i + 0.5f) / size - 0.5f) * extent;
                    float height = terrain.GetHeight(x, z) - terrain.seaLevel;
                    Vector3 normal = terrain.GetNormal(x, z);
                    Color color = height < 0f ? Color.Lerp(new Color(0.1f, 0.3f, 0.5f), new Color(0.04f, 0.1f, 0.25f), -height / 8f) : Color.Lerp(new Color(0.16f, 0.3f, 0.28f), new Color(0.42f, 0.5f, 0.52f), height / 95f);
                    color *= Mathf.Clamp(0.35f + 0.75f * normal.y + 0.25f * normal.x, 0.2f, 1.2f);
                    if (terrain.PaintAt(x, z) != GroundStyle.None) color = Color.Lerp(color, new Color(0.62f, 0.54f, 0.42f), 0.7f);
                    color.a = 1f;
                    pixels[j * size + i] = color;
                }
            }
            IReadOnlyList<CavernSite> sites = terrain.shape.cavernSites;
            for (int i = 0; i < sites.Count; i++)
            {
                for (int k = 0; k < 360; k++) Plot(pixels, extent, sites[i].center.x + Mathf.Cos(k * Mathf.Deg2Rad) * sites[i].radius, sites[i].center.y + Mathf.Sin(k * Mathf.Deg2Rad) * sites[i].radius, new Color32(230, 40, 40, 255), 0);
            }
            Transform root = terrain.propsRoot;
            for (int pass = 1; pass >= 0; pass--)
            {
                for (int i = 0; i < root.childCount; i++)
                {
                    Transform child = root.GetChild(i);
                    for (int m = 0; m < marks.Length; m++)
                    {
                        if (!child.name.StartsWith(marks[m].title)) continue;
                        if (marks[m].radius > 2 == (pass == 0)) Plot(pixels, extent, child.position.x, child.position.z, marks[m].color, marks[m].radius);
                        break;
                    }
                }
            }
            var texture = new Texture2D(size, size, TextureFormat.RGB24, false);
            texture.SetPixels32(pixels);
            texture.Apply(false);
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, "a_mapa.png"), texture.EncodeToPNG());
            Object.Destroy(texture);
        }

        static void Plot(Color32[] pixels, float extent, float x, float z, Color32 color, int radius)
        {
            int cx = Mathf.FloorToInt((x / extent + 0.5f) * size);
            int cz = Mathf.FloorToInt((z / extent + 0.5f) * size);
            for (int dz = -radius; dz <= radius; dz++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    if (dx * dx + dz * dz > radius * radius + 1) continue;
                    int px = cx + dx;
                    int pz = cz + dz;
                    if (px >= 0 && pz >= 0 && px < size && pz < size) pixels[pz * size + px] = color;
                }
            }
        }
    }
}
