using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot6GRAFICOS
    {
        internal struct Vista
        {
            public string name;
            public Vector3 eye;
            public Vector3 forward;
            public bool night;
            public float phase;
        }

        [DefaultExecutionOrder(1000)]
        internal sealed class Tripod : MonoBehaviour
        {
            [System.NonSerialized] public Vista vista;
            public bool active;
            [System.NonSerialized] public string pending;
            [System.NonSerialized] public AutoPilot pilot;

            void LateUpdate()
            {
                PlayerAgent player = Game.localPlayer;
                if (player == null || player.cameraRig == null || player.cameraRig.worldCamera == null) return;
                if (active) player.cameraRig.worldCamera.transform.SetPositionAndRotation(vista.eye, Quaternion.LookRotation(vista.forward));
                else player.cameraRig.worldCamera.transform.localPosition = Vector3.zero;
                if (pending == null) return;
                pilot.Shot(pending);
                pending = null;
            }
        }

        static IEnumerator<float> script;
        static float resumeAt;
        static Tripod tripod;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            script = null;
            resumeAt = 0f;
            tripod = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("graficosFotos", (pilot, player, t) => Run(pilot, t, () => Photos(pilot, player)));
            AutoPilot.RegisterMode("graficosCena", (pilot, player, t) => Run(pilot, t, () => Scene(pilot, player)));
            AutoPilot.RegisterMode("graficosProva", (pilot, player, t) => Run(pilot, t, () => Proof(pilot, player)));
            AutoPilot.RegisterMode("diretor", (pilot, player, t) => Run(pilot, t, () => Direct(pilot, player)));
            WatchMenu();
        }

        static void Run(AutoPilot pilot, float t, System.Func<IEnumerator<float>> create)
        {
            if (script == null)
            {
                script = create();
                resumeAt = t + 1.5f;
            }
            if (t < resumeAt) return;
            if (script.MoveNext()) resumeAt = t + script.Current;
            else pilot.Leave();
        }

        static string Arg(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        static void SetClock(bool night, float phase, int day)
        {
            WorldState world = Game.world;
            world.day.Value = day;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static int proven;
        static int failed;

        static void Prove(AutoPilot pilot, bool good, string text)
        {
            if (good) proven++;
            else failed++;
            pilot.Note((good ? "OK " : "FALHA ") + text);
        }

        static IEnumerator<float> Proof(AutoPilot pilot, PlayerAgent player)
        {
            proven = 0;
            failed = 0;
            player.vitals.godMode = true;
            TerrainGenerator terrain = Game.terrain;
            var pipeline = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
            if (Meadow(out Vector3 field)) player.motor.Teleport(field + Vector3.up * 0.1f, 0f);
            SetClock(false, 0.5f, 1);
            yield return 2f;
            float[] distances = { 50f, 80f, 120f, 200f };
            int[] cascades = { 2, 2, 3, 4 };
            float[] biases = { 1.2f, 1.6f, 2f, 3f };
            int[] budgets = { 2, 4, 6, 8 };
            float fog = 0f;
            double cover = 0;
            int full = 0;
            for (int p = 3; p >= 0; p--)
            {
                GraphicsOptions.Select((GraphicsPreset)p);
                yield return 1.5f;
                string name = GraphicsOptions.preset.choice;
                Prove(pilot, Mathf.Approximately(pipeline.shadowDistance, distances[p]) && pipeline.shadowCascadeCount == cascades[p], $"{name}: sombra do sol ate {pipeline.shadowDistance} m em {pipeline.shadowCascadeCount} cascatas, contorno {Game.dayNight.sun.shadows}");
                Prove(pilot, Mathf.Approximately(QualitySettings.lodBias, biases[p]) && GraphicsOptions.lampBudget == budgets[p], $"{name}: alcance {QualitySettings.lodBias}, luzes com sombra {GraphicsOptions.lampBudget}");
                Prove(pilot, Mathf.Approximately(Shader.GetGlobalFloat("_SeaQuality"), p), $"{name}: agua nivel {Shader.GetGlobalFloat("_SeaQuality")}");
                double reach = terrain.CoverReach();
                if (p == 3)
                {
                    fog = RenderSettings.fogDensity;
                    cover = reach;
                    full = terrain.looseCount;
                }
                Prove(pilot, Mathf.Abs(RenderSettings.fogDensity - fog) < fog * 0.02f, $"{name}: neblina {RenderSettings.fogDensity:0.00000} igual a do Ultra {fog:0.00000}");
                Prove(pilot, terrain.coverCount > 100 && System.Math.Abs(reach - cover) < cover * 0.005, $"{name}: {terrain.coverCount} arbustos, pedras e troncos somem na mesma distancia (media {reach / terrain.coverCount:0.0} m)");
                float share = full > 0 ? terrain.looseCount / (float)full : 0f;
                Prove(pilot, Mathf.Abs(share - GraphicsOptions.grassShare) < 0.03f, $"{name}: {terrain.looseCount} tufos e pedrinhas soltos ({share:P0})");
                GrassField grass = Object.FindAnyObjectByType<GrassField>();
                Prove(pilot, SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null || grass != null && (p == 0 ? grass.drawnTufts == 0 : grass.drawnTufts > 0), $"{name}: grama viva perto do jogador {(grass != null ? grass.drawnTufts : 0)}");
            }
            GrassField planted = Object.FindAnyObjectByType<GrassField>();
            if (planted != null && planted.filledChunks > 0) pilot.Note($"grama viva: {planted.filledChunks} quadras de 8 m, {planted.fillMilliseconds / planted.filledChunks:0.00} ms cada");
            GraphicsOptions.Select(GraphicsPreset.High);
            GraphicsOptions.shadows.Step(1);
            Prove(pilot, GraphicsOptions.current == GraphicsPreset.Custom && GraphicsOptions.shadows.value == 3 && GraphicsOptions.preset.choice == "Personalizado", $"mexer em uma opcao vira {GraphicsOptions.preset.choice}");
            GraphicsOptions.shadows.Step(-1);
            Prove(pilot, GraphicsOptions.current == GraphicsPreset.High, $"voltar a opcao volta para {GraphicsOptions.preset.choice}");
            GraphicsOptions.preset.Step(1);
            GraphicsOptions.preset.Step(1);
            Prove(pilot, GraphicsOptions.current == GraphicsPreset.Low, $"depois do Ultra vem {GraphicsOptions.preset.choice}");
            GraphicsOptions.sync.Set(0);
            GraphicsOptions.frameLimit.Set(1);
            Prove(pilot, QualitySettings.vSyncCount == 0 && Application.targetFrameRate == 60 && GraphicsOptions.frameLimit.available, $"sem sincronizacao o limite vale: {Application.targetFrameRate}");
            GraphicsOptions.ResetDefaults();
            Prove(pilot, QualitySettings.vSyncCount == 1 && GraphicsOptions.current == GraphicsPreset.High && !GraphicsOptions.frameLimit.available, "restaurar padrao volta ao Alto com sincronizacao");
            foreach (GraphicsOption option in GraphicsOptions.all)
            {
                bool described = !string.IsNullOrEmpty(option.label) && !string.IsNullOrEmpty(option.help) && option.choices.Length > 1 && System.Array.IndexOf(GraphicsOptions.sections, option.section) >= 0;
                Prove(pilot, described, $"{option.section} / {option.label}: {option.choice} de {string.Join(", ", option.choices)}");
            }
            pilot.Note($"graficos: {proven} OK, {failed} FALHA");
            yield return 0.5f;
        }

        static IEnumerator<float> Photos(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            player.cameraRig.SetThirdPerson(false);
            tripod = new GameObject("[Tripe]").AddComponent<Tripod>();
            AutoPilot6GRAFICOSTune.Attach(tripod.gameObject, Arg("-ajustes", string.Empty));
            if (Game.ui != null && Game.ui.hud != null) Game.ui.hud.gameObject.SetActive(false);
            string wanted = Arg("-vistas", "todas");
            string[] variants = Arg("-variantes", GraphicsOptions.preset.value.ToString()).Split(',');
            string label = Arg("-rotulo", "p");
            int day = int.Parse(Arg("-dia", "1"));
            if (int.TryParse(Arg("-pixels", string.Empty), out int filter) && Game.pixels != null) Game.pixels.presetIndex = filter;
            List<Vista> vistas = Plan();
            string[] order = wanted == "todas" ? null : wanted.Split(',');
            bool wasNight = false;
            for (int i = 0; i < vistas.Count; i++)
            {
                Vista vista = vistas[i];
                if (order != null && System.Array.IndexOf(order, vista.name) < 0) continue;
                tripod.vista = vista;
                tripod.active = true;
                player.motor.Teleport(vista.eye - Vector3.up * 1.62f, Quaternion.LookRotation(vista.forward).eulerAngles.y);
                SetClock(vista.night, vista.phase, day);
                yield return vista.night != wasNight || vista.phase > 0.85f || i == 0 ? 4f : 1.6f;
                wasNight = vista.night;
                for (int v = 0; v < variants.Length; v++)
                {
                    GraphicsOptions.preset.Set(int.Parse(variants[v]));
                    SetClock(vista.night, vista.phase, day);
                    yield return 0.8f;
                    tripod.pilot = pilot;
                    tripod.pending = $"{pilot.mapNumber}_{vista.name}_{label}{variants[v]}";
                    yield return 0.15f;
                }
                pilot.Note($"vista {vista.name}: olho {vista.eye} frente {vista.forward}");
            }
        }

        static List<Vista> Plan()
        {
            var vistas = new List<Vista>();
            TerrainGenerator terrain = Game.terrain;
            Vector3 morning = SunDirection(0.16f);
            Vector3 noon = SunDirection(0.42f);
            Vector3 dusk = SunDirection(0.93f);
            if (Coast(noon, out Vector3 shore, out Vector3 sea)) vistas.Add(Make("praia", shore, sea, -7f, false, 0.42f));
            if (Forest(0.72f, noon, 0, out Vector3 wood)) vistas.Add(Make("floresta", wood, Flat(noon), 6f, false, 0.36f));
            if (Forest(0.6f, noon, 1, out Vector3 glade)) vistas.Add(Make("clareira", glade, Quaternion.Euler(0f, 70f, 0f) * Flat(noon), -4f, false, 0.4f));
            if (Meadow(out Vector3 field)) vistas.Add(Make("campo", field, Quaternion.Euler(0f, 35f, 0f) * Flat(noon), -9f, false, 0.4f));
            if (Summit(out Vector3 top)) vistas.Add(Make("mirante", top, Flat(-top), -8f, false, 0.45f));
            if (Game.pois.TryFind(PoiKind.Town, out PoiInfo town))
            {
                Street(town, out Vector3 street, out Vector3 along);
                vistas.Add(Make("cidade", street, along, -2f, false, 0.4f));
            }
            if (Forest(0.72f, morning, 2, out Vector3 dawn)) vistas.Add(Make("manha", dawn, Flat(morning), 4f, false, 0.12f));
            if (Coast(dusk, out Vector3 west, out Vector3 westSea)) vistas.Add(Make("tarde", west, westSea, -3f, false, 0.93f));
            if (Summit(out Vector3 peak)) vistas.Add(Make("ocaso", peak, Quaternion.Euler(0f, 18f, 0f) * Flat(dusk), 2f, false, 0.94f));
            if (Coast(noon, out Vector3 bay, out Vector3 bayView)) vistas.Add(Make("noite", bay, bayView, 9f, true, 0.45f));
            if (Game.pois.TryFind(PoiKind.Town, out PoiInfo lit))
            {
                Street(lit, out Vector3 street, out Vector3 along);
                vistas.Add(Make("cidadeNoite", street, along, 0f, true, 0.5f));
            }
            return vistas;
        }

        static Vista Make(string name, Vector3 ground, Vector3 forward, float pitch, bool night, float phase)
        {
            Vector3 flat = Flat(forward);
            Quaternion look = Quaternion.LookRotation(flat) * Quaternion.Euler(-pitch, 0f, 0f);
            return new Vista { name = name, eye = ground + Vector3.up * 1.62f, forward = look * Vector3.forward, night = night, phase = phase };
        }

        static Vector3 Flat(Vector3 direction)
        {
            direction.y = 0f;
            return direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward;
        }

        static Vector3 SunDirection(float phase)
        {
            DayNightCycle cycle = Game.dayNight;
            float arc = Mathf.Sin(phase * Mathf.PI);
            float elevation = Mathf.Lerp(cycle.sunriseElevation, cycle.noonElevation, arc);
            MapDefinition map = Game.terrain.map;
            return Quaternion.Euler(elevation, map.colors.sunAzimuth + (phase - 0.5f) * cycle.sunArc, 0f) * Vector3.back;
        }

        static bool Clear(Vector3 point, float margin) => !Game.pois.IsInsidePoi(point, margin) && !Game.terrain.IsCaveFootprint(point.x, point.z);

        static bool Coast(Vector3 light, out Vector3 best, out Vector3 view)
        {
            best = Vector3.zero;
            view = Vector3.forward;
            TerrainGenerator terrain = Game.terrain;
            WaterMap water = WaterSurface.map;
            var random = new System.Random(terrain.seed * 17 + 3);
            float score = float.MinValue;
            Vector3 aim = Quaternion.Euler(0f, 24f, 0f) * Flat(light);
            for (int i = 0; i < 6000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float distance = terrain.islandRadius * (0.45f + 0.6f * (float)random.NextDouble());
                var point = new Vector3(Mathf.Sin(angle) * distance, 0f, Mathf.Cos(angle) * distance);
                point.y = terrain.SurfaceHeight(point.x, point.z);
                WaterPoint here = water.Sample(point.x, point.z);
                if (point.y < terrain.seaLevel + 0.5f || point.y > terrain.seaLevel + 3f || here.shore > -3f || here.shore < -14f || !Clear(point, 6f)) continue;
                Vector3 far = point + aim * 40f;
                WaterPoint there = water.Sample(far.x, far.z);
                Vector3 side = point + Quaternion.Euler(0f, -38f, 0f) * aim * 26f;
                float value = there.open * 2f + here.beach + Mathf.Clamp01(-water.Sample(side.x, side.z).shore / 10f) * 1.2f;
                if (there.shore < 10f || value <= score) continue;
                score = value;
                best = point;
                view = aim;
            }
            return score > float.MinValue;
        }

        static bool Forest(float density, Vector3 light, int skip, out Vector3 best)
        {
            best = Vector3.zero;
            TerrainGenerator terrain = Game.terrain;
            var random = new System.Random(terrain.seed * 23 + 11 + skip * 101);
            float score = float.MinValue;
            Vector3 aim = Flat(light);
            for (int i = 0; i < 3000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float distance = terrain.islandRadius * 0.8f * Mathf.Sqrt((float)random.NextDouble());
                var point = new Vector3(Mathf.Sin(angle) * distance, 0f, Mathf.Cos(angle) * distance);
                point.y = terrain.SurfaceHeight(point.x, point.z);
                if (point.y < terrain.seaLevel + 2.5f || !Clear(point, 14f)) continue;
                float here = terrain.ForestAt(point.x, point.z);
                Vector3 ahead = point + aim * 22f;
                float value = -Mathf.Abs(here - density) - Mathf.Abs(terrain.ForestAt(ahead.x, ahead.z) - density) * 0.6f - Mathf.Abs(terrain.GetHeight(ahead.x, ahead.z) - point.y) * 0.05f;
                if (value <= score || Physics.CheckSphere(point + Vector3.up * 1.6f, 1.1f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                score = value;
                best = point;
            }
            return score > float.MinValue;
        }

        static bool Meadow(out Vector3 best)
        {
            best = Vector3.zero;
            TerrainGenerator terrain = Game.terrain;
            var random = new System.Random(terrain.seed * 29 + 5);
            float score = float.MinValue;
            for (int i = 0; i < 3000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float distance = terrain.islandRadius * 0.75f * Mathf.Sqrt((float)random.NextDouble());
                var point = new Vector3(Mathf.Sin(angle) * distance, 0f, Mathf.Cos(angle) * distance);
                point.y = terrain.SurfaceHeight(point.x, point.z);
                if (point.y < terrain.seaLevel + 3f || !Clear(point, 20f)) continue;
                float around = terrain.ForestAt(point.x + 24f, point.z) + terrain.ForestAt(point.x - 24f, point.z) + terrain.ForestAt(point.x, point.z + 24f) + terrain.ForestAt(point.x, point.z - 24f);
                float value = -terrain.ForestAt(point.x, point.z) * 4f - Mathf.Abs(around - 1.4f) + terrain.GetNormal(point.x, point.z).y * 3f;
                if (value <= score) continue;
                score = value;
                best = point;
            }
            return score > float.MinValue;
        }

        static bool Summit(out Vector3 best)
        {
            best = Vector3.zero;
            TerrainGenerator terrain = Game.terrain;
            float radius = terrain.islandRadius * 0.8f;
            float high = float.MinValue;
            for (float z = -radius; z <= radius; z += 5f)
            {
                for (float x = -radius; x <= radius; x += 5f)
                {
                    float y = terrain.SurfaceHeight(x, z);
                    var point = new Vector3(x, y, z);
                    if (y <= high || x * x + z * z > radius * radius || !Clear(point, 8f) || terrain.ForestAt(x, z) > 0.25f) continue;
                    high = y;
                    best = point;
                }
            }
            return high > float.MinValue;
        }

        static void Street(PoiInfo poi, out Vector3 eye, out Vector3 along)
        {
            Vector3 center = poi.position;
            Vector3 away = Flat(center.sqrMagnitude > 1f ? center : Vector3.back);
            float best = float.MinValue;
            eye = center;
            along = -away;
            for (int i = 0; i < 24; i++)
            {
                for (int k = 1; k <= 3; k++)
                {
                    Vector3 from = center + Quaternion.Euler(0f, i * 15f, 0f) * away * poi.radius * (0.22f * k);
                    from.y = Game.terrain.GetHeight(from.x, from.z) + 1.62f;
                    if (Physics.CheckSphere(from, 0.7f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    for (int d = 0; d < 24; d++)
                    {
                        Vector3 direction = Quaternion.Euler(0f, d * 15f, 0f) * Vector3.forward;
                        float reach = Physics.SphereCast(from, 0.6f, direction, out RaycastHit hit, 70f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.distance : 70f;
                        float left = Physics.Raycast(from, Quaternion.Euler(0f, 38f, 0f) * direction, out hit, 30f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.distance : 34f;
                        float right = Physics.Raycast(from, Quaternion.Euler(0f, -38f, 0f) * direction, out hit, 30f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.distance : 34f;
                        float value = reach - Mathf.Abs(left - 14f) * 0.7f - Mathf.Abs(right - 14f) * 0.7f;
                        if (value <= best) continue;
                        best = value;
                        eye = from - Vector3.up * 1.62f;
                        along = direction;
                    }
                }
            }
        }
    }
}
