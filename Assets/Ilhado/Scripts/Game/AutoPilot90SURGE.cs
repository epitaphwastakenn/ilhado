using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot90SURGE
    {
        sealed class Thing
        {
            public Renderer renderer;
            public Transform place;
            public string name;
            public int layer;
            public bool loose;
            public bool shown;
            public bool casting;
            public int shape;
            public bool known;
            public bool lively;
            public Bounds last;
        }

        sealed class Cluster
        {
            public LODGroup group;
            public Transform place;
            public Renderer[][] levels;
            public float[] heights;
            public string name;
            public int level;
            public bool known;
            public bool soft;
        }

        sealed class Glow
        {
            public Light light;
            public float strength;
            public bool known;
        }

        sealed class Event
        {
            public string route;
            public string what;
            public string name;
            public float away;
            public float size;
            public float walked;
            public bool soft;
            public bool covered;
        }

        struct Route
        {
            public string name;
            public Vector3 from;
            public Vector3 to;
        }

        const float pace = 5f;
        const float smallest = 0.004f;
        const float visible = 0.015f;

        static readonly List<Thing> things = new List<Thing>(32768);
        static readonly List<Cluster> clusters = new List<Cluster>(16384);
        static readonly List<Glow> glows = new List<Glow>(1024);
        static readonly List<Event> events = new List<Event>(4096);
        static readonly HashSet<Object> seen = new HashSet<Object>();
        static readonly HashSet<Renderer> grouped = new HashSet<Renderer>();
        static readonly Plane[] planes = new Plane[6];
        static AutoPilot pilot;
        static PlayerAgent player;
        static string route;
        static float walked;
        static float tangent;
        static Vector3 eye;
        static bool fresh;

        internal static void Register()
        {
            AutoPilot.RegisterMode("surgeProva", (current, agent, t) =>
            {
                if (t < 3f || !current.Once("surgeProva")) return;
                pilot = current;
                player = agent;
                pilot.Once("timeout");
                current.StartCoroutine(Run());
            });
        }

        static bool Has(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static void Tell(string text)
        {
            File.AppendAllText(Path.Combine(pilot.shotFolder, "surge.txt"), text + "\n");
        }

        static float Surface(float x, float z) => Mathf.Max(Game.terrain.SurfaceHeight(x, z), Game.terrain.WaterLevelAt(x, z));

        static IEnumerator Run()
        {
            player.vitals.godMode = true;
            GraphicsOptions.Select((GraphicsPreset)int.Parse(Option("-nivel", "3")));
            GraphicsOptions.sync.Set(0);
            Game.pixels.SetPreset(Game.pixels.presetLabels.Length - 1);
            AutoPilot71MASCARA.Clock(Has("-noite"), 0.4f);
            if (!Has("-comBichos")) AutoPilot71MASCARA.Calm();
            yield return new WaitForSecondsRealtime(1f);
            string only = Option("-rota", string.Empty);
            SurgeLog.heard = Hear;
            foreach (Route one in Routes())
            {
                if (only.Length > 0 && !only.Split(',').Contains(one.name)) continue;
                yield return Walk(one);
            }
            SurgeLog.heard = null;
            Report();
            pilot.Leave();
        }

        static List<Route> Routes()
        {
            var routes = new List<Route>();
            TerrainGenerator terrain = Game.terrain;
            float island = terrain.islandRadius;
            void Add(string name, System.Func<Vector2, Vector2, float> score, float length = 100f)
            {
                var random = new System.Random(11);
                float best = float.MinValue;
                var found = new Route { name = name };
                for (int i = 0; i < 2500; i++)
                {
                    float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                    float away = Mathf.Sqrt((float)random.NextDouble()) * island * (name == "mar" ? 1.3f : 0.9f);
                    var from = new Vector2(Mathf.Cos(angle) * away, Mathf.Sin(angle) * away);
                    float turn = (float)random.NextDouble() * Mathf.PI * 2f;
                    Vector2 to = from + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * length;
                    float value = score(from, to);
                    if (value <= best) continue;
                    best = value;
                    found.from = new Vector3(from.x, 0f, from.y);
                    found.to = new Vector3(to.x, 0f, to.y);
                }
                if (best > -1000f) routes.Add(found);
            }
            float Along(Vector2 from, Vector2 to, System.Func<Vector2, float> value)
            {
                float total = 0f;
                for (int k = 0; k <= 10; k++) total += value(Vector2.Lerp(from, to, k / 10f));
                return total / 11f;
            }
            bool Dry(Vector2 p) => terrain.SurfaceHeight(p.x, p.y) > terrain.WaterLevelAt(p.x, p.y) + 0.5f;
            bool Free(Vector2 p) => !Game.pois.IsInsidePoi(new Vector3(p.x, 0f, p.y), 10f);
            Add("mata", (a, b) => Along(a, b, p => Dry(p) && Free(p) ? terrain.ForestAt(p.x, p.y) * 2f : -4f));
            Add("campo", (a, b) => Along(a, b, p => Dry(p) && Free(p) ? 1f - terrain.ForestAt(p.x, p.y) - Mathf.Abs(terrain.GetNormal(p.x, p.y).y - 1f) * 4f : -4f));
            void Enter(string name, PoiInfo place)
            {
                float clearest = float.MinValue;
                var street = new Route { name = name };
                for (int k = 0; k < 72; k++)
                {
                    Vector3 toward = Quaternion.Euler(0f, k * 5f, 0f) * Vector3.forward;
                    Vector3 from = place.position - toward * (place.radius * 0.5f + 90f);
                    Vector3 to = place.position + toward * Mathf.Max(0f, 10f - place.radius * 0.5f);
                    float value = 0f;
                    for (int s = 0; s <= 40; s++)
                    {
                        Vector3 spot = Vector3.Lerp(from, to, s / 40f);
                        spot.y = Surface(spot.x, spot.z) + 1.4f;
                        if (Physics.CheckSphere(spot, 1f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) value -= 1f;
                        if (!Dry(new Vector2(spot.x, spot.z))) value -= 0.5f;
                    }
                    if (value <= clearest) continue;
                    clearest = value;
                    street.from = from;
                    street.to = to;
                }
                routes.Add(street);
            }
            PoiInfo town = Game.pois.pois.Where(one => one.kind == PoiKind.Town).OrderByDescending(one => one.radius).FirstOrDefault();
            if (town.radius <= 0f) town = Game.pois.pois.OrderByDescending(one => one.radius).First();
            Enter("cidade", town);
            PoiInfo villa = Game.pois.pois.Where(one => one.name != null && one.name.Contains("Bellacorte")).OrderByDescending(one => one.radius).FirstOrDefault();
            if (villa.radius > 0f) Enter("mansao", villa);
            if (terrain.biome == Biome.Cavern) return routes;
            float sea = terrain.seaLevel;
            Add("praia", (a, b) => Along(a, b, p => Mathf.Abs(terrain.GetHeight(p.x, p.y) - sea - 1.6f) < 1.4f && Free(p) ? 1f : -1f));
            Add("mar", (a, b) => b.magnitude > a.magnitude ? -2000f : Along(a, b, p => terrain.GetHeight(p.x, p.y) < sea - 1.5f ? 1f : -3f) - Mathf.Abs(b.magnitude - island * 0.95f) * 0.004f);
            return routes;
        }

        static IEnumerator Walk(Route one)
        {
            route = one.name;
            Vector3 flat = one.to - one.from;
            flat.y = 0f;
            float length = flat.magnitude;
            float yaw = Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg;
            Vector3 At(float gone)
            {
                Vector3 spot = Vector3.Lerp(one.from, one.to, gone / length);
                spot.y = Surface(spot.x, spot.z) + 0.15f;
                return spot;
            }
            for (float until = Time.realtimeSinceStartup + 4f; Time.realtimeSinceStartup < until;)
            {
                player.motor.Teleport(At(0f), yaw);
                player.motor.Face(yaw, 2f);
                yield return null;
            }
            things.Clear();
            clusters.Clear();
            glows.Clear();
            seen.Clear();
            grouped.Clear();
            fresh = true;
            Learn();
            bool film = Has("-filme");
            float gap = float.Parse(Option("-filmeCada", "4"), System.Globalization.CultureInfo.InvariantCulture);
            int filmed = 0;
            int frames = 0;
            float started = Time.realtimeSinceStartup;
            walked = 0f;
            Look();
            fresh = false;
            for (; walked < length; walked += Mathf.Min(Time.deltaTime, 0.05f) * pace)
            {
                player.motor.Teleport(At(walked), yaw);
                player.motor.Face(yaw, 2f);
                yield return new WaitForEndOfFrame();
                if (frames++ % 45 == 44) Learn();
                Look();
                if (film && walked >= filmed * gap) pilot.Shot($"{route}_{filmed++:00}");
            }
            Tell($"ROTA {route} {one.from.x:0},{one.from.z:0} a {one.to.x:0},{one.to.z:0} | {length:0} m em {frames} quadros, {Time.realtimeSinceStartup - started:0} s | {things.Count} desenhos, {clusters.Count} grupos, {glows.Count} luzes");
        }

        static bool Watched(Renderer one)
        {
            if (one is ParticleSystemRenderer || one is TrailRenderer || one is LineRenderer || one.transform.root.name == "[Pools]" || one.transform.root.name == "Clima(Clone)") return false;
            int layer = one.gameObject.layer;
            return layer != Layers.viewModel && layer != Layers.ui && layer != Layers.stage && !one.transform.IsChildOf(player.transform);
        }

        static string Called(Transform one)
        {
            string name = one.name;
            Transform up = one.parent;
            for (int i = 0; i < 2 && up != null; i++)
            {
                name = up.name + "/" + name;
                up = up.parent;
            }
            return name;
        }

        static void Learn()
        {
            foreach (LODGroup group in Object.FindObjectsByType<LODGroup>(FindObjectsInactive.Include))
            {
                if (!seen.Add(group)) continue;
                LOD[] steps = group.GetLODs();
                foreach (LOD step in steps) foreach (Renderer one in step.renderers) if (one != null) grouped.Add(one);
                if (!steps.Any(step => step.renderers.Any(one => one != null && Watched(one)))) continue;
                clusters.Add(new Cluster { group = group, place = group.transform, name = Called(group.transform), levels = steps.Select(step => step.renderers).ToArray(), heights = steps.Select(step => step.screenRelativeTransitionHeight).ToArray(), soft = group.fadeMode != LODFadeMode.None });
            }
            foreach (Renderer one in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))
            {
                if (!seen.Add(one) || !Watched(one)) continue;
                things.Add(new Thing { renderer = one, place = one.transform, name = Called(one.transform), layer = one.gameObject.layer, loose = !grouped.Contains(one), lively = one is SkinnedMeshRenderer });
            }
            foreach (Light one in Object.FindObjectsByType<Light>(FindObjectsInactive.Include)) if (one.type != LightType.Directional && !one.transform.root.name.StartsWith("MuzzleFlash") && one.transform.root.name != "[Pools]" && seen.Add(one)) glows.Add(new Glow { light = one });
        }

        static int LevelOf(Cluster one)
        {
            if (!one.group.enabled) return -2;
            Vector3 scale = one.place.lossyScale;
            float size = one.group.size * Mathf.Max(Mathf.Abs(scale.x), Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
            float height = size * 0.5f / (Mathf.Max(0.01f, Vector3.Distance(one.place.TransformPoint(one.group.localReferencePoint), eye)) * tangent) * QualitySettings.lodBias;
            for (int i = 0; i < one.heights.Length; i++) if (height >= one.heights[i]) return i;
            return -1;
        }

        static bool Fits(Bounds bounds, out float away, out float size)
        {
            away = Mathf.Sqrt(bounds.SqrDistance(eye));
            size = Mathf.Min(1f, bounds.size.y / (2f * Mathf.Max(0.5f, away) * tangent));
            return size >= smallest && GeometryUtility.TestPlanesAABB(planes, bounds);
        }

        static void Look()
        {
            Camera view = Game.pixels.sourceCamera;
            eye = view.transform.position;
            tangent = Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);
            GeometryUtility.CalculateFrustumPlanes(view, planes);
            float[] limits = view.layerCullDistances;
            for (int i = clusters.Count - 1; i >= 0; i--)
            {
                Cluster one = clusters[i];
                if (one.group == null)
                {
                    clusters.RemoveAt(i);
                    continue;
                }
                int level = one.place.gameObject.activeInHierarchy ? LevelOf(one) : -3;
                int before = one.level;
                bool known = one.known;
                one.level = level;
                one.known = true;
                if (fresh || !known || level == before || level == -3 || before == -3) continue;
                Renderer[] now = Drawn(one, level);
                Renderer[] then = Drawn(one, before);
                if (now.Length == 0 && then.Length == 0) continue;
                Renderer model = now.Length > 0 ? now[0] : then[0];
                Consider(now.Length == 0 ? "some" : then.Length == 0 ? "surge" : "troca", one.name, model.bounds, model, one.soft);
            }
            for (int i = things.Count - 1; i >= 0; i--)
            {
                Thing one = things[i];
                if (one.renderer == null)
                {
                    if (one.lively && one.shown) Consider("removido", one.name, one.last, null, false);
                    things.RemoveAt(i);
                    continue;
                }
                bool shown = VistaFade.Shown(one.renderer) && !one.renderer.forceRenderingOff && one.place.gameObject.activeInHierarchy;
                bool casting = one.renderer.shadowCastingMode != ShadowCastingMode.Off;
                int shape = one.renderer.forceMeshLod;
                if (shown && limits[one.layer] > 0f && Vector3.Distance(one.renderer.bounds.center, eye) - one.renderer.bounds.extents.magnitude > limits[one.layer]) shown = false;
                bool known = one.known && !fresh;
                one.known = true;
                if (known && one.loose && shown != one.shown) Consider(shown ? "surge" : "some", one.name, one.renderer.bounds, one.renderer, VistaFade.Soft(one.renderer));
                else if (known && shown && one.shown && shape != one.shape)
                {
                    float feature = (one.name.EndsWith("Moveis") ? FarShapes.insideSizes : FarShapes.shellSizes)[Mathf.Clamp(Mathf.Max(shape, one.shape) - 1, 0, one.name.EndsWith("Moveis") ? 1 : 2)];
                    Consider("simplifica", one.name, new Bounds(one.renderer.bounds.ClosestPoint(eye), Vector3.one * feature), null, false);
                }
                if (known && shown && one.shown && casting != one.casting) Consider(casting ? "sombra liga" : "sombra apaga", one.name, one.renderer.bounds, one.renderer, false);
                if (!known && !fresh && shown && one.loose) Consider("nasce", one.name, one.renderer.bounds, one.renderer, VistaFade.Came(one.renderer));
                if (one.lively) one.last = one.renderer.bounds;
                one.shown = shown;
                one.casting = casting;
                one.shape = shape;
            }
            for (int i = glows.Count - 1; i >= 0; i--)
            {
                Glow one = glows[i];
                if (one.light == null)
                {
                    glows.RemoveAt(i);
                    continue;
                }
                float strength = one.light.isActiveAndEnabled ? one.light.intensity : 0f;
                float before = one.strength;
                bool known = one.known && !fresh;
                one.known = true;
                one.strength = strength;
                if (!known || strength > 0.05f == before > 0.05f) continue;
                Consider(strength > before ? "luz acende" : "luz apaga", Called(one.light.transform), new Bounds(one.light.transform.position, Vector3.one * Mathf.Min(4f, one.light.range * 0.5f)), null, Mathf.Max(strength, before) < 0.6f);
            }
        }

        static Renderer[] Drawn(Cluster one, int level)
        {
            if (level == -2) return one.levels.SelectMany(step => step).Where(shown => shown != null && shown.enabled).ToArray();
            return level < 0 || level >= one.levels.Length ? System.Array.Empty<Renderer>() : one.levels[level].Where(shown => shown != null && shown.enabled).ToArray();
        }

        static void Hear(string what, string name, Vector3 place, float size) => Consider(what, name, new Bounds(place, Vector3.one * size), null, false);

        static void Consider(string what, string name, Bounds bounds, Renderer model, bool soft)
        {
            if (fresh) return;
            if (model != null && Game.terrain.TryDecorPart(model, eye, out Bounds part)) bounds = part;
            if (name.Contains("FlorestaDistante") || name.Contains("FlorestaDaRegiao")) soft |= FarForest.isSeated;
            if (!Fits(bounds, out float away, out float size)) return;
            bool covered = true;
            for (int i = 0; i < 2 && covered; i++) covered = Physics.Linecast(eye, bounds.center + Vector3.up * (bounds.extents.y * 0.85f * i), out RaycastHit hit, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore) && hit.distance < away - 1f;
            events.Add(new Event { route = route, what = what, name = name, away = away, size = size, walked = walked, soft = soft, covered = covered });
        }

        static void Report()
        {
            Tell($"MAPA {Game.terrain.biome} semente {pilot.worldSeed} nivel {GraphicsOptions.current}");
            foreach (IGrouping<string, Event> group in events.GroupBy(one => one.route))
            {
                int hard = group.Count(one => !one.soft && !one.covered && one.size >= visible);
                Tell($"RESUMO {Game.terrain.biome} {group.Key} | secos acima de 1,5%: {hard} | suaves: {group.Count(one => one.soft && !one.covered && one.size >= visible)} | encobertos: {group.Count(one => one.covered && one.size >= visible)} | menores: {group.Count(one => one.size < visible)} | pior {group.Where(one => !one.soft && !one.covered).Select(one => one.size).DefaultIfEmpty(0f).Max() * 100f:0.0}%");
            }
            Tell("POR FAMILIA (so secos a vista)");
            foreach (var family in events.Where(one => !one.soft && !one.covered).GroupBy(one => one.what + " | " + Family(one.name)).OrderByDescending(one => one.Sum(each => each.size)).Take(80)) Tell($"  {family.Count(),5} x | pior {family.Max(one => one.size) * 100f,5:0.0}% | {family.Min(one => one.away),4:0} a {family.Max(one => one.away),4:0} m | {family.Key}");
            Tell("UM POR UM (150 piores)");
            foreach (Event one in events.Where(one => !one.covered).OrderBy(one => one.soft).ThenByDescending(one => one.size).Take(150)) Tell($"  {one.size * 100f,5:0.0}% | {one.away,4:0} m | {(one.soft ? "suave" : "seco ")} | {one.route} a {one.walked:0} m | {one.what} | {one.name}");
            Tell("FIM");
        }

        static string Family(string name)
        {
            string[] parts = new string(name.Where(letter => !char.IsDigit(letter)).ToArray()).Split('/');
            return parts.Length > 1 ? parts[parts.Length - 2] + "/" + parts[parts.Length - 1] : parts[0];
        }
    }
}
