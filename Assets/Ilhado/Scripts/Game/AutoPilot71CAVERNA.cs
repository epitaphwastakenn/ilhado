using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        static bool triggerHeld;

        static MoleSystem drill => MoleSystem.instance;

        static void RegisterMole()
        {
            Mode("cvMapa", MoleSurvey);
            Mode("cvFotos", MolePhotos);
            Mode("cvCerco", MoleSiege);
            Mode("cvItem", MoleItem);
            Shooting("cvParar", MoleStop);
            Shooting("cvSerie", MoleSeries);
            Mode("cvRede", MoleNet);
            AutoPilot.ShareMode("cvRede");
            RegisterMoleReview();
        }

        static void Shooting(string flag, System.Func<IEnumerator> script) => AutoPilot.RegisterMode(flag, (current, agent, t) =>
        {
            Drive(current, agent, t, script);
            if (triggerHeld) GameInput.simulatedFire = true;
        });

        static IEnumerator MoleSurvey()
        {
            TerrainGenerator terrain = Game.terrain;
            int spots = 0;
            int found = 0;
            int outside = 0;
            int sharp = 0;
            var runs = new List<float>();
            var scales = new List<float>();
            var solids = new List<float>();
            var turns = new List<float>();
            var fronts = new List<float>();
            var lines = new List<string>();
            double spent = 0;
            double worst = 0;
            for (int c = 0; c < terrain.caves.Count; c++)
            {
                CaveLayout cave = terrain.caves[c];
                int tried = 0;
                int good = 0;
                float narrow = float.MaxValue;
                Texture2D map = c < 4 ? MoleMap(cave) : null;
                for (float x = cave.minX; x <= cave.maxX; x += 2.7f)
                {
                    for (float z = cave.minZ; z <= cave.maxZ; z += 2.7f)
                    {
                        if (!terrain.IsCaveFootprint(x, z)) continue;
                        var spot = new Vector3(x, terrain.GetHeight(x, z) + 0.2f, z);
                        if (!terrain.IsInsideCave(spot + Vector3.up)) continue;
                        if (!MoleScout.Settle(spot, out Vector3 floor, out CaveLayout owner) || owner != cave || MoleScout.Blocked(floor, cave) != null) continue;
                        tried++;
                        var watch = System.Diagnostics.Stopwatch.StartNew();
                        bool ok = MoleScout.Find(cave, floor, cave.mouths[0].position, out MoleRoute route);
                        double took = watch.Elapsed.TotalMilliseconds;
                        spent += took;
                        worst = System.Math.Max(worst, took);
                        if (!ok)
                        {
                            if (map != null) MoleDot(map, cave, floor.x, floor.z, Color.red);
                            continue;
                        }
                        good++;
                        MoleData mole = MoleScout.Mark(0, cave, floor, route);
                        var path = new MolePath(mole);
                        runs.Add(path.run);
                        scales.Add(mole.scale);
                        solids.Add(route.solid);
                        turns.Add(route.turn);
                        fronts.Add(route.incidence);
                        narrow = Mathf.Min(narrow, route.room);
                        if (route.turn > 8f) sharp++;
                        for (float s = 1.4f; s <= path.run; s += 0.5f)
                        {
                            Vector3 at = path.At(s);
                            if (!terrain.IsInsideCave(at)) outside++;
                            if (map != null && tried % 7 == 0) MoleDot(map, cave, at.x, at.z, Color.Lerp(Color.yellow, new Color(1f, 0.4f, 0f), s / path.run));
                        }
                        if (map != null && tried % 7 == 0) MoleDot(map, cave, floor.x, floor.z, Color.green);
                    }
                    if (tried % 12 == 0) yield return null;
                }
                spots += tried;
                found += good;
                lines.Add($"{cave.name}: {good} de {tried} pontos, folga mínima {narrow:0.0} m");
                if (map == null) continue;
                map.Apply();
                File.WriteAllBytes(Path.Combine(pilot.shotFolder, "mapa_" + c + ".png"), map.EncodeToPNG());
            }
            foreach (string line in lines) pilot.Note(line);
            pilot.Note($"percurso {Spread(runs, "0.0")} m, tamanho {Spread(scales, "0.00")}, rocha atrás {Spread(solids, "0")} m, curva {Spread(turns, "0.0")} graus por metro, de frente para a parede {Spread(fronts, "0.00")}");
            pilot.Note($"busca {spent / Mathf.Max(1, spots):0.00} ms em média, pior {worst:0.0} ms");
            Check(found >= spots * 0.97f, $"acha caminho em {found} de {spots} pontos do chão das cavernas");
            Check(outside == 0, $"pontos do caminho fora da caverna: {outside}");
            Check(sharp == 0, $"caminhos com curva apertada demais: {sharp}");
        }

        static string Spread(List<float> values, string format)
        {
            if (values.Count == 0) return "vazio";
            values.Sort();
            return values[0].ToString(format) + " / " + values[values.Count / 2].ToString(format) + " / " + values[values.Count - 1].ToString(format);
        }

        const int mapScale = 8;

        static Texture2D MoleMap(CaveLayout cave)
        {
            int width = Mathf.CeilToInt((cave.maxX - cave.minX) * mapScale);
            int height = Mathf.CeilToInt((cave.maxZ - cave.minZ) * mapScale);
            var map = new Texture2D(width, height, TextureFormat.RGB24, false);
            MoleField field = MoleScout.FieldOf(cave);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float gap = field.Gap(cave.minX + x / (float)mapScale, cave.minZ + y / (float)mapScale);
                    float shade = gap < 0f ? 0.45f + Mathf.Clamp01(-gap / 12f) * 0.4f : 0.16f;
                    map.SetPixel(x, y, new Color(shade, shade, shade));
                }
            }
            return map;
        }

        static void MoleDot(Texture2D map, CaveLayout cave, float x, float z, Color color)
        {
            int px = Mathf.RoundToInt((x - cave.minX) * mapScale);
            int py = Mathf.RoundToInt((z - cave.minZ) * mapScale);
            for (int i = -1; i <= 1; i++)
            {
                for (int k = -1; k <= 1; k++) map.SetPixel(px + i, py + k, color);
            }
        }
    }
}
