using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Unity.Profiling;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot90LUZ
    {
        struct Route
        {
            public string name;
            public bool night;
            public float hour;
            public Vector3 from;
            public Vector3 to;
            public Vector3 look;
        }

        static readonly string[] counterNames = { "Draw Calls Count", "SetPass Calls Count", "Triangles Count", "Shadow Casters Count" };

        internal static void Register()
        {
            Mode("luz90Filme", Film);
            Mode("luz90Peso", Weigh);
        }

        static void Mode(string name, System.Func<AutoPilot, PlayerAgent, IEnumerator> body) => AutoPilot.RegisterMode(name, (pilot, player, t) => { if (t > 2.5f && pilot.Once(name)) pilot.StartCoroutine(Begin(pilot, player, body)); });

        static IEnumerator Begin(AutoPilot pilot, PlayerAgent player, System.Func<AutoPilot, PlayerAgent, IEnumerator> body)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            pilot.Note("pecas " + string.Join(" ", AbismoPlaces.stands.Select(one => one.id + one.position.ToString("0"))));
            pilot.Note("lugares " + string.Join(" ", Game.pois.pois.Select(one => one.kind + one.position.ToString("0"))));
            yield return body(pilot, player);
            pilot.Leave();
        }

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static void Hour(float share)
        {
            float wanted = share < 1f ? Game.world.dayLength.Value * share : Game.world.dayLength.Value + Game.world.nightLength.Value * (share - 1f);
            Game.world.cycleAnchor.Value += Game.world.cycleTime - wanted;
        }

        static Vector3 Ground(Vector3 at) => new Vector3(at.x, Game.terrain.SurfaceHeight(at.x, at.z), at.z);

        static Vector3 Center(string name)
        {
            if (AbismoPlaces.TryStand(name, out AbismoStand stand)) return stand.position;
            foreach (PoiInfo poi in Game.pois.pois) if (poi.kind.ToString() == name) return poi.position;
            return Vector3.zero;
        }

        static IEnumerable<Route> Routes()
        {
            foreach (string entry in Option("-luz90Rotas", "mata:dia:0:100").Split(','))
            {
                string[] words = entry.Split(':');
                float begin = Number(words[2]);
                float end = Number(words[3]);
                bool woods = words[0].StartsWith("mata");
                if (words[0] == "carro")
                {
                    Vehicle car = Vehicle.all.Where(one => one.headlights.Any(lamp => lamp != null && lamp.type == LightType.Spot) && one.transform.position.y > Game.terrain.seaLevel + 1f).OrderByDescending(one => Enumerable.Range(1, 8).Count(i => !Physics.Linecast(one.transform.position + Vector3.up * 1.2f + one.transform.forward * 4f, Ground(one.transform.position + one.transform.forward * (begin * i / 8f)) + Vector3.up * 3f, Layers.groundMask, QueryTriggerInteraction.Ignore))).First();
                    foreach (Light lamp in car.headlights) if (lamp != null) lamp.enabled = true;
                    Vector3 ahead = Vector3.ProjectOnPlane(car.transform.forward, Vector3.up).normalized;
                    yield return new Route { name = "carro", night = true, hour = 1.35f, from = car.transform.position + ahead * begin, to = car.transform.position + ahead * end, look = car.transform.position };
                    continue;
                }
                Vector3 center = woods ? Woods(Mathf.Abs(end - begin)) : Center(words[0]);
                Vector3 course = woods ? woodsCourse : Approach(center, begin, end);
                Vector3 from = woods ? center : center + course * begin;
                Vector3 to = woods ? center + course * (end - begin) : center + course * end;
                yield return new Route { name = words[0], night = words[1] == "noite", hour = words[1] == "noite" ? 1.35f : words[1] == "tarde" ? 0.86f : 0.3f, from = from, to = to, look = woods ? to + course * 60f : center };
            }
        }

        static Vector3 woodsCourse = Vector3.forward;
        static readonly float lift = Number(Option("-luz90Alto", "0"));

        static Vector3 Woods(float length)
        {
            float best = float.MinValue;
            Vector3 chosen = Vector3.zero;
            for (float x = -440f; x <= 440f; x += 40f)
            {
                for (float z = -440f; z <= 440f; z += 40f)
                {
                    for (int k = 0; k < 8; k++)
                    {
                        Vector3 course = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward;
                        float score = 0f;
                        for (int i = 0; i <= 10; i++)
                        {
                            Vector3 at = Ground(new Vector3(x, 0f, z) + course * (length * i / 10f));
                            float forest = Game.terrain.ForestAt(at.x, at.z);
                            score += 1f - Mathf.Abs(forest - 0.5f) * 2f - (at.y < Game.terrain.seaLevel + 1f ? 5f : 0f);
                            Vector3 ahead = Ground(at + course * 120f);
                            score -= Mathf.Max(0f, Mathf.Abs(ahead.y - at.y) - 8f) * 0.1f;
                        }
                        if (score <= best) continue;
                        best = score;
                        chosen = Ground(new Vector3(x, 0f, z));
                        woodsCourse = course;
                    }
                }
            }
            return chosen;
        }

        static Vector3 Approach(Vector3 center, float begin, float end)
        {
            float best = float.MinValue;
            Vector3 chosen = Vector3.forward;
            for (int k = 0; k < 24; k++)
            {
                Vector3 course = Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward;
                float score = 0f;
                for (int i = 0; i <= 12; i++)
                {
                    Vector3 at = Ground(center + course * Mathf.Lerp(begin, end, i / 12f));
                    if (new Vector2(at.x, at.z).magnitude > 600f || at.y < Game.terrain.seaLevel + 0.3f) score -= 2f;
                    foreach (float up in new[] { 3f, 9f })
                    {
                        Vector3 eye = at + Vector3.up * 1.7f;
                        Vector3 goal = center + course * (end * 0.7f) + Vector3.up * up;
                        if (!Physics.Linecast(eye, goal, Layers.groundMask, QueryTriggerInteraction.Ignore)) score += 1f;
                    }
                }
                if (score <= best) continue;
                best = score;
                chosen = course;
            }
            return chosen;
        }

        static void Place(PlayerAgent player, Vector3 at, Vector3 look)
        {
            Vector3 course = look - at;
            float yaw = Mathf.Atan2(course.x, course.z) * Mathf.Rad2Deg;
            player.motor.Teleport(Ground(at) + Vector3.up * (0.05f + lift), yaw);
            player.motor.Face(yaw, 3f + lift * 0.35f);
        }

        static IEnumerator Settle(PlayerAgent player, Route route, float seconds)
        {
            float began = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - began < seconds)
            {
                Place(player, route.from, route.look);
                yield return null;
            }
            Game.enemies.ServerKillAll(Vector3.zero, 3000f);
        }

        static IEnumerator Film(AutoPilot pilot, PlayerAgent player)
        {
            float speed = Number(Option("-luz90Passo", "5"));
            int shots = (int)Number(Option("-luz90Quadros", "25"));
            foreach (Route route in Routes())
            {
                Hour(route.hour);
                yield return Settle(player, route, 5f);
                pilot.Note($"FILME {route.name} de {route.from:0} a {route.to:0}");
                float length = Vector3.Distance(route.from, route.to);
                Time.captureDeltaTime = 0.05f;
                float moved = 0f;
                int taken = 0;
                while (moved <= length)
                {
                    Place(player, Vector3.Lerp(route.from, route.to, moved / length), route.look);
                    yield return new WaitForEndOfFrame();
                    if (moved >= taken * length / shots) pilot.Shot($"{route.name}_{(route.night ? "noite" : "dia")}_{taken++:000}");
                    moved += speed * 0.05f;
                }
                Time.captureDeltaTime = 0f;
            }
        }

        static IEnumerator Weigh(AutoPilot pilot, PlayerAgent player)
        {
            Application.targetFrameRate = -1;
            QualitySettings.vSyncCount = 0;
            foreach (Route route in Routes())
            {
                Hour(route.hour);
                yield return Settle(player, route, 6f);
                ProfilerRecorder[] recorders = counterNames.Select(one => ProfilerRecorder.StartNew(ProfilerCategory.Render, one)).ToArray();
                var sums = new double[counterNames.Length];
                var times = new List<float>(4096);
                var cards = new List<double>(4096);
                var mains = new List<double>(4096);
                var timing = new FrameTiming[1];
                float seconds = Number(Option("-luz90Segundos", "10"));
                float began = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - began < seconds)
                {
                    QualitySettings.vSyncCount = 0;
                    Application.targetFrameRate = -1;
                    Place(player, Vector3.Lerp(route.from, route.to, (Time.realtimeSinceStartup - began) / seconds), route.look);
                    FrameTimingManager.CaptureFrameTimings();
                    yield return null;
                    times.Add(Time.unscaledDeltaTime * 1000f);
                    if (FrameTimingManager.GetLatestTimings(1, timing) > 0)
                    {
                        cards.Add(timing[0].gpuFrameTime);
                        mains.Add(timing[0].cpuMainThreadFrameTime);
                    }
                    for (int i = 0; i < recorders.Length; i++) if (recorders[i].Valid) sums[i] += recorders[i].LastValue;
                }
                foreach (ProfilerRecorder one in recorders) one.Dispose();
                if (Option("-luz90Cpu", "") != "") yield return AutoPilot90CPU.Measure(pilot, route.name, 4f);
                times.Sort();
                cards.Sort();
                mains.Sort();
                pilot.Note(string.Format(CultureInfo.InvariantCulture, "PESO {0} {1} | mediana {2:0.00} | p99 {3:0.00} | placa {4:0.00} | principal {5:0.00} | desenhos {6:0} | trocas {7:0} | tri {8:0} mil | sombras {9:0} | luzes {10}", route.name, route.night ? "noite" : "dia", times[times.Count / 2], times[times.Count * 99 / 100], cards.Count > 0 ? cards[cards.Count / 2] : 0, mains.Count > 0 ? mains[mains.Count / 2] : 0, sums[0] / times.Count, sums[1] / times.Count, sums[2] / times.Count / 1000.0, sums[3] / times.Count, LampDirector.current != null ? LampDirector.current.visibleCount : 0));
            }
        }
    }
}
