using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71FINAL
    {
        static IEnumerator Strips()
        {
            me.vitals.godMode = true;
            Fresh();
            MapDefinition map = Game.world.map;
            int own = Game.world.seed.Value;
            int without = 0;
            for (int i = 0; i < 9; i++)
            {
                int seed = i == 0 ? own : 1000 + i * 137;
                if (i > 0)
                {
                    Game.terrain.GenerateWorld(map, seed, 3);
                    yield return null;
                    yield return null;
                }
                Physics.SyncTransforms();
                if (AirStrip.all.Count == 0)
                {
                    without++;
                    Tell("semente " + seed + ": sem pista");
                    continue;
                }
                foreach (AirStrip.Line line in AirStrip.all) Survey(seed, line);
            }
            Tell("mundos sem pista: " + without + " de 9");
            End();
        }

        static string Seal()
        {
            TerrainGenerator terrain = Game.terrain;
            int nodes = 17;
            foreach (ResourceNode node in terrain.resourceNodes) if (node != null) nodes = WorldNoise.Combine(nodes, Mathf.RoundToInt(node.transform.position.x * 100f) * 31 + Mathf.RoundToInt(node.transform.position.z * 100f) + node.nodeId * 7);
            int decor = 17;
            terrain.EachDecor((mesh, place) => decor = WorldNoise.Combine(decor, Mathf.RoundToInt(place.m03 * 100f) * 31 + Mathf.RoundToInt(place.m23 * 100f)));
            int doors = 17;
            foreach (var door in Game.pois.doorways) doors = WorldNoise.Combine(doors, Mathf.RoundToInt(door.position.x * 20f) * 31 + Mathf.RoundToInt(door.position.z * 20f));
            return $"{terrain.obstacleCount} obstáculos, recursos {nodes:X8}, plantas {decor:X8}, portas {doors:X8}, cofres {Game.pois.crateSpots.Count}";
        }

        static IEnumerator Order()
        {
            me.vitals.godMode = true;
            var known = new Dictionary<string, string>();
            foreach ((int map, int seed, int generation) in new[] { (0, 42, 3), (1, 42, 3), (2, 42, 3), (0, 1337, SaveMigration.adaptedGeneration), (2, 42, 3), (0, 1337, SaveMigration.adaptedGeneration), (0, 42, 3), (1, 42, 3), (0, 42, 3) })
            {
                Game.terrain.GenerateWorld(Game.data.Map(map), seed, generation);
                yield return null;
                yield return null;
                string key = map + ":" + seed;
                string seal = Seal();
                if (known.TryGetValue(key, out string first)) Check(first == seal, $"mundo {key} de novo depois de outro: {first} e {seal}");
                else Tell($"mundo {key}: {seal}");
                known[key] = seal;
            }
            End();
        }

        static void Survey(int seed, AirStrip.Line line)
        {
            Vector3 way = (line.end - line.start).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, way);
            float rough = 0f;
            float step = 0f;
            float last = 0f;
            int holes = 0;
            string what = null;
            for (float across = -line.width * 0.4f; across <= line.width * 0.41f; across += line.width * 0.4f)
            {
                last = float.NaN;
                for (float along = 0f; along <= line.length; along += 2f)
                {
                    Vector3 point = line.start + way * along + side * across;
                    if (!Physics.Raycast(point + Vector3.up * 40f, Vector3.down, out RaycastHit hit, 80f, Layers.groundMask, QueryTriggerInteraction.Ignore))
                    {
                        holes++;
                        continue;
                    }
                    float off = Mathf.Abs(hit.point.y - point.y);
                    if (off > rough)
                    {
                        rough = off;
                        what = hit.collider.name + " a " + along.ToString("0") + " m";
                    }
                    if (!float.IsNaN(last)) step = Mathf.Max(step, Mathf.Abs(hit.point.y - last));
                    last = hit.point.y;
                }
            }
            float near = Glide(line.start, -way);
            float far = Glide(line.end, way);
            Check(rough < 1.2f && step < 0.35f && holes == 0, $"semente {seed}: pista de {line.length:0} x {line.width:0} m, maior desnível {rough:0.00} m ({what}), maior degrau {step:0.00} m, buracos {holes}");
            Check(Mathf.Min(near, far) < 14f, $"semente {seed}: morro na chegada {near:0} graus de um lado e {far:0} do outro");
        }

        static float Glide(Vector3 from, Vector3 way)
        {
            float worst = -90f;
            for (float at = 20f; at <= 380f; at += 10f)
            {
                Vector3 point = from + way * at;
                worst = Mathf.Max(worst, Mathf.Atan2(Game.terrain.GetHeight(point.x, point.z) - from.y, at) * Mathf.Rad2Deg);
            }
            return worst;
        }
    }
}
