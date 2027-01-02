using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Profiling;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot90GRAMA
    {
        const float routeLength = 110f;
        const float pace = 5f;

        static AutoPilot pilot;
        static PlayerAgent player;

        internal static void Register()
        {
            AutoPilot.RegisterMode("grama90", (current, agent, t) =>
            {
                if (t < 3f || !current.Once("grama90")) return;
                pilot = current;
                player = agent;
                pilot.Once("timeout");
                current.StartCoroutine(Run());
            });
        }

        [DefaultExecutionOrder(3000)]
        sealed class Taker : MonoBehaviour
        {
            public string wanted;

            void LateUpdate()
            {
                if (wanted == null) return;
                pilot.Shot(wanted);
                wanted = null;
            }
        }

        static Taker taker;

        [DefaultExecutionOrder(92)]
        sealed class Scope : MonoBehaviour
        {
            public float angle;

            void LateUpdate()
            {
                if (angle > 0f) Game.pixels.sourceCamera.fieldOfView = angle;
            }
        }

        static IEnumerator Proofs(Vector3 start, float yaw)
        {
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Vector3 Ahead(float s)
            {
                Vector3 spot = start + turn * Vector3.forward * s;
                spot.y = Game.terrain.SurfaceHeight(spot.x, spot.z);
                return spot;
            }
            Step(start, yaw, 20f, 0f, 3f);
            yield return Wait(3f);
            yield return Take("corte_0");
            GrassField.Mow(Ahead(34f), turn, new Vector2(5f, 4f));
            GrassField.Mow(Ahead(80f), turn, new Vector2(12f, 8f));
            yield return Wait(4f);
            yield return Take("corte_1");
            GrassField field = Object.FindAnyObjectByType<GrassField>();
            Vector3 place = Ahead(62f);
            int open = field.FarAt(place);
            var wall = new GameObject("Laje") { layer = Layers.structure };
            wall.transform.SetPositionAndRotation(Ahead(62f) + Vector3.up * 1f, turn);
            wall.AddComponent<BoxCollider>().size = new Vector3(24f, 0.3f, 8f);
            field.Replant();
            yield return Wait(4f);
            yield return Take("corte_2_laje");
            int covered = field.FarAt(place);
            Object.Destroy(wall);
            field.Replant();
            yield return Wait(4f);
            yield return Take("corte_3_sem_laje");
            Tell($"laje: pedaço com {open} tufos, {covered} com a laje, {field.FarAt(place)} sem ela");
            var scope = new GameObject("Mira").AddComponent<Scope>();
            foreach (float angle in new[] { 30f, 12f })
            {
                scope.angle = angle;
                yield return Wait(0.15f);
                yield return Take($"mira_{angle:0}_ja");
                yield return Wait(3f);
                yield return Take($"mira_{angle:0}");
            }
            scope.angle = 0f;
            Tell($"provas: longe {field.drawnFar} pedaços {field.plantedFar} alcance {field.farSpanNow:0}");
        }

        static IEnumerator Take(string name)
        {
            if (taker == null) taker = new GameObject("Fotografo").AddComponent<Taker>();
            taker.wanted = name;
            while (taker.wanted != null) yield return null;
        }

        static bool Has(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        static void Tell(string text)
        {
            pilot.Note(text);
            File.AppendAllText(Path.Combine(pilot.shotFolder, "grama.txt"), System.DateTime.Now.ToString("HH:mm:ss") + " " + text + "\n");
        }

        static float Green(float x, float z)
        {
            TerrainGenerator terrain = Game.terrain;
            if (!terrain.TryGroundColorAt(x, z, out Color color) || terrain.Bare(x, z)) return 0f;
            GroundStyle style = terrain.PaintAt(x, z);
            if (style != GroundStyle.None && style != GroundStyle.Yard) return 0f;
            if (terrain.biome == Biome.Desert) return 0.5f + Mathf.InverseLerp(0.01f, 0.1f, color.g - color.r);
            if (terrain.biome == Biome.Tundra) return Mathf.InverseLerp(0.13f, 0.05f, color.b - color.r);
            return Mathf.InverseLerp(0.01f, 0.1f, terrain.biome == Biome.Cavern ? color.g - color.r : color.g - Mathf.Max(color.r, color.b));
        }

        static float Open(Vector3 spot, float yaw)
        {
            TerrainGenerator terrain = Game.terrain;
            float eye = spot.y + 1.65f;
            float score = 0f;
            for (int fan = -3; fan <= 3; fan++)
            {
                Vector3 way = Quaternion.Euler(0f, yaw + fan * 11f, 0f) * Vector3.forward;
                float highest = -9f;
                for (float s = 8f; s <= 210f; s += 7f)
                {
                    float x = spot.x + way.x * s;
                    float z = spot.z + way.z * s;
                    float tilt = (terrain.GetHeight(x, z) - eye) / s;
                    if (s > 55f && tilt > highest) score += Green(x, z);
                    highest = Mathf.Max(highest, tilt);
                }
            }
            return score;
        }

        static bool Overlook(out Vector3 start, out float yaw)
        {
            TerrainGenerator terrain = Game.terrain;
            start = player.transform.position;
            yaw = 0f;
            float best = 0f;
            for (int i = 0; i < 900; i++)
            {
                float angle = i * 2.399963f;
                float distance = terrain.islandRadius * (0.1f + 0.75f * (i / 900f));
                var spot = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                spot.y = terrain.SurfaceHeight(spot.x, spot.z);
                if (spot.y < terrain.WaterLevelAt(spot.x, spot.z) + 1f || Game.pois.IsInsidePoi(spot, 6f) || terrain.PaintAt(spot.x, spot.z) != GroundStyle.None || terrain.GetNormal(spot.x, spot.z).y < 0.85f) continue;
                for (int k = 0; k < 8; k++)
                {
                    float score = Open(spot, k * 45f);
                    if (score <= best) continue;
                    Vector3 way = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward;
                    bool closed = false;
                    for (int ray = -2; ray <= 2 && !closed; ray++) closed = Physics.SphereCast(spot + Vector3.up * 1.9f, 0.5f, Quaternion.Euler(0f, ray * 12f, 0f) * way, out RaycastHit hit, 60f, Layers.groundMask, QueryTriggerInteraction.Ignore) && (hit.normal.y < 0.8f || hit.distance < 25f);
                    if (closed) continue;
                    best = score;
                    start = spot;
                    yaw = k * 45f;
                }
            }
            Tell($"mirante {start.x:0.0},{start.z:0.0},{yaw:0} nota {best:0.0}");
            return best > 0f;
        }

        static IEnumerator Views(Vector3 start, float yaw)
        {
            GrassField field = Object.FindAnyObjectByType<GrassField>();
            for (int k = 0; k < 2; k++)
            {
                field.nearOnly = k == 0;
                for (int i = 0; i < 4; i++)
                {
                    Step(start, yaw, i * 6f, 0f, 2f);
                    yield return Wait(1f);
                    yield return Take($"vista_{(k == 0 ? "antes" : "depois")}_{i}");
                }
                Tell($"vista {(k == 0 ? "antes" : "depois")}: perto {field.drawnTufts} longe {field.drawnFar}");
            }
            for (int k = 0; k < 2; k++)
            {
                field.nearOnly = k == 0;
                yield return Wait(0.5f);
                float next = 0f;
                int index = 0;
                for (float done = 0f; done < 50f;)
                {
                    Step(start, yaw, done, 0f, 3f);
                    if (done >= next)
                    {
                        yield return Take($"passo_{(k == 0 ? "antes" : "depois")}_{index++:00}");
                        next += 2.5f;
                    }
                    else yield return null;
                    done += pace * Mathf.Min(Time.unscaledDeltaTime, 0.1f);
                }
            }
            yield return Duel(field, "mirante", 14f, _ => Step(start, yaw, 0f, 0f, 2f));
            yield return Duel(field, "mirante andando", 14f, t => Step(start, yaw, t * pace, 0f, 3f));
        }

        static bool Route(out Vector3 start, out float yaw)
        {
            TerrainGenerator terrain = Game.terrain;
            start = player.transform.position;
            yaw = 0f;
            string[] args = System.Environment.GetCommandLineArgs();
            int given = System.Array.IndexOf(args, "-rota");
            if (given >= 0)
            {
                float[] asked = args[given + 1].Split(',').Select(one => float.Parse(one, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                start = new Vector3(asked[0], 0f, asked[1]);
                yaw = asked[2];
                return true;
            }
            float best = float.MinValue;
            for (int i = 0; i < 420; i++)
            {
                float angle = i * 2.399963f;
                float distance = terrain.islandRadius * (0.12f + 0.7f * (i / 420f));
                var spot = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                spot.y = terrain.SurfaceHeight(spot.x, spot.z);
                if (spot.y < terrain.WaterLevelAt(spot.x, spot.z) + 1.5f || Game.pois.IsInsidePoi(spot, 8f)) continue;
                for (int k = 0; k < 8; k++)
                {
                    Vector3 way = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward;
                    float score = 0f;
                    float last = spot.y;
                    for (float s = 0f; s < routeLength + 120f; s += 5f)
                    {
                        Vector3 next = spot + way * s;
                        next.y = terrain.SurfaceHeight(next.x, next.z);
                        bool walked = s < routeLength;
                        score += Green(next.x, next.z) * (walked ? 1f : 0.7f);
                        if (next.y < terrain.WaterLevelAt(next.x, next.z) + 0.5f) score -= walked ? 20f : 0.5f;
                        score -= Mathf.Abs(next.y - spot.y) * 0.03f;
                        if (!walked) continue;
                        if (Mathf.Abs(next.y - last) > 2.2f) score -= 3f;
                        last = next.y;
                        if (Physics.CheckSphere(next + Vector3.up * 5f, 4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) score -= 2.5f;
                        if (s < 30f && Physics.Raycast(next + Vector3.up * 1.6f, way, 24f, Layers.groundMask, QueryTriggerInteraction.Ignore)) score -= 1f;
                    }
                    if (score <= best) continue;
                    best = score;
                    start = spot;
                    yaw = k * 45f;
                }
            }
            Tell($"rota {start.x:0.0},{start.z:0.0},{yaw:0} nota {best:0.0}");
            return best > float.MinValue;
        }

        static void Step(Vector3 start, float yaw, float s, float turn, float pitch)
        {
            Vector3 spot = start + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * s;
            spot.y = Game.terrain.SurfaceHeight(spot.x, spot.z) + 0.05f;
            player.motor.Teleport(spot, yaw + turn);
            player.motor.Face(yaw + turn, pitch);
        }

        static IEnumerator Run()
        {
            player.vitals.godMode = true;
            AutoPilot71FOGO.Adopt(pilot, player);
            AutoPilot71MASCARA.Clock(Has("-noite"), 0.4f);
            GraphicsOptions.sync.Set(0);
            Game.pixels.SetPreset(Game.pixels.presetLabels.Length - 1);
            yield return Wait(1f);
if (Has("-filme") || Has("-provas") || Has("-mirante")) Game.ui.hud.gameObject.SetActive(false);
            Vector3 start;
            float yaw;
            if (Has("-mirante") && !Has("-rota")) Overlook(out start, out yaw);
            else Route(out start, out yaw);
            Tell($"tela {Screen.width}x{Screen.height} imagem {Game.pixels.presetName} qualidade {GraphicsOptions.current} distancia {GraphicsOptions.view.value} grama {GraphicsOptions.grass.value}");
            Step(start, yaw, 0f, 0f, 2f);
            if (Has("-semAnel")) Object.FindAnyObjectByType<GrassField>().nearOnly = true;
            yield return Wait(8f);
            if (Has("-filme")) yield return Film(start, yaw);
            if (Has("-mirante")) yield return Views(start, yaw);
            if (Has("-provas")) yield return Proofs(start, yaw);
            if (Has("-custo")) yield return Cost(start, yaw);
            Tell("FIM");
            pilot.Leave();
        }

        static IEnumerator Film(Vector3 start, float yaw)
        {
            int index = 0;
            foreach (GrassField one in Object.FindObjectsByType<GrassField>()) Tell($"campo de grama: ligado {one.isActiveAndEnabled} sÃ³ perto {one.nearOnly} perto {one.drawnTufts} longe {one.drawnFar} pedaÃ§os {one.plantedFar}");
            float done = 0f;
            float next = 0f;
            float stepSize = Has("-fino") ? 1f : 2.5f;
            while (done < routeLength)
            {
                Step(start, yaw, done, 0f, 4f);
                yield return null;
                if (done >= next)
                {
                    yield return Take($"filme_{index++:000}");
                    next += stepSize;
                }
                done += pace * Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            }
            for (int k = 0; k < 8; k++)
            {
                Step(start, yaw, routeLength, k * 45f, 4f);
                yield return Wait(0.3f);
                yield return Take($"volta_{k}");
            }
        }

        static IEnumerator Cost(Vector3 start, float yaw)
        {
            GrassField field = Object.FindAnyObjectByType<GrassField>();
            for (int preset = 0; preset < (Has("-niveis") ? 3 : 1); preset++)
            {
                if (Has("-niveis"))
                {
                    GraphicsOptions.Select(preset == 0 ? GraphicsPreset.High : preset == 1 ? GraphicsPreset.Medium : GraphicsPreset.Low);
                    GraphicsOptions.sync.Set(0);
                    yield return Wait(6f);
                }
                string tag = GraphicsOptions.current.ToString();
                for (int k = 0; k < 4; k++)
                {
                    float turn = k * 90f;
                    yield return Duel(field, tag + " parado" + k, 9f, _ => Step(start, yaw, 40f, turn, 2f));
                }
                yield return Duel(field, tag + " andando", 22f, t => Step(start, yaw, t * pace, 0f, 4f));
                yield return Duel(field, tag + " carro", 9f, t => Step(start, yaw, t * 22f, 0f, 4f));
                Tell($"{tag}: perto {field.drawnTufts} tufos, longe {field.drawnFar}, {field.plantedFar} pedaços, alcance {field.farSpanNow:0}, {field.filledChunks} plantios de perto em {field.fillMilliseconds:0} ms");
            }
            field.nearOnly = false;
        }

        static IEnumerator Duel(GrassField field, string label, float seconds, System.Action<float> move)
        {
            const int turnFrames = 30;
            const int skipped = 10;
            field.nearOnly = false;
            for (float from = Time.realtimeSinceStartup; Time.realtimeSinceStartup < from + 2f;)
            {
                move(0f);
                yield return null;
            }
            string[] names = { "Draw Calls Count", "Triangles Count", "CPU Main Thread Frame Time", "GPU Frame Time" };
            var recorders = names.Select(name => ProfilerRecorder.StartNew(ProfilerCategory.Render, name)).ToArray();
            var values = new List<double>[2, 4];
            for (int i = 0; i < 8; i++) values[i / 4, i % 4] = new List<double>();
            int frame = 0;
            for (float from = Time.realtimeSinceStartup; Time.realtimeSinceStartup < from + seconds; frame++)
            {
                int side = frame / turnFrames % 2;
                field.nearOnly = side == 0;
                move(Time.realtimeSinceStartup - from);
                yield return null;
                if (frame % turnFrames < skipped) continue;
                for (int i = 0; i < 4; i++) if (recorders[i].Valid) values[side, i].Add(recorders[i].LastValue / (i < 2 ? 1e3 : 1e6));
            }
            string line = $"DUELO {label}";
            for (int i = 0; i < 4; i++)
            {
                recorders[i].Dispose();
                double[] found = new double[6];
                for (int side = 0; side < 2; side++)
                {
                    List<double> list = values[side, i];
                    list.Sort();
                    found[side] = list[list.Count / 4];
                    found[2 + side] = list[list.Count / 2];
                    found[4 + side] = list[list.Count * 99 / 100];
                }
                line += i < 2 ? $" | {(i == 0 ? "desenhos" : "tri")} {found[2]:0.0}k>{found[3]:0.0}k" : $" | {(i == 2 ? "cpu" : "placa")} q1 {found[0]:0.00}>{found[1]:0.00} ({(found[1] / found[0] - 1) * 100:+0.0;-0.0}%) med {found[2]:0.00}>{found[3]:0.00} ({(found[3] / found[2] - 1) * 100:+0.0;-0.0}%) p99 {found[4]:0.0}>{found[5]:0.0}";
            }
            Tell(line);
        }
    }
}
