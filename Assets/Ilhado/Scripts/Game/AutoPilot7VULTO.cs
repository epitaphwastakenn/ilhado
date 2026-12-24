using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot7VULTO
    {
        [DefaultExecutionOrder(1000)]
        sealed class Stand : MonoBehaviour
        {
            public Vector3 eye;
            public Vector3 target;
            public float field = 60f;
            public bool active;
            public string pending;
            public string onFlash;
            public string film;
            public int frame;
            public System.Func<Vector3> chase;

            void LateUpdate()
            {
                if (player == null || player.cameraRig == null || player.cameraRig.worldCamera == null) return;
                Camera view = player.cameraRig.worldCamera;
                if (chase != null) target = chase();
                if (active)
                {
                    view.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(target - eye));
                    view.fieldOfView = field;
                }
                if (onFlash != null && WeatherLook.flash > 0.4f)
                {
                    pending = onFlash;
                    onFlash = null;
                }
                if (film != null)
                {
                    Track(film, frame);
                    pending = film + "_" + frame.ToString("000");
                    frame++;
                }
                if (pending == null) return;
                Overlays();
                pilot.Shot(pending);
                pending = null;
            }
        }

        static void Overlays()
        {
            Camera screen = Game.pixels != null ? Game.pixels.screenCamera : null;
            if (screen == null || screen.targetTexture == null) return;
            foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            {
                if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = screen;
                canvas.planeDistance = 5f;
            }
        }

        static AutoPilot pilot;
        static PlayerAgent player;
        static VultoActor figure;
        static Stand stand;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            pilot = null;
            player = null;
            figure = null;
            stand = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("vultoFotos", (current, agent, t) =>
            {
                if (t <= 1f || !current.Once("vultoStart")) return;
                pilot = current;
                player = agent;
                current.StartCoroutine(Run());
            });
        }

        static string Argument(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static IEnumerator Run()
        {
            player.vitals.godMode = true;
            AutoPilot5ST.FreezeEnemies();
            if (int.TryParse(Argument("-vultoGraficos", string.Empty), out int preset)) GraphicsOptions.Select((GraphicsPreset)preset);
            Game.ui.hud.gameObject.SetActive(false);
            foreach (Notifications notice in Object.FindObjectsByType<Notifications>(FindObjectsInactive.Include)) notice.gameObject.SetActive(false);
            stand = new GameObject("[Cavalete]").AddComponent<Stand>();
            var watch = System.Diagnostics.Stopwatch.StartNew();
            figure = VultoActor.Create(player.transform.position, 0f);
            pilot.Note($"primeira criação {watch.Elapsed.TotalMilliseconds:0.0} ms");
            if (figure == null)
            {
                pilot.Note("FALHA sem o modelo");
                pilot.Leave();
                yield break;
            }
            foreach (string scene in Argument("-vultoCenas", "perto").Split(','))
            {
                Clear();
                switch (scene)
                {
                    case "perto": yield return Close(); break;
                    case "luz": yield return Lights(); break;
                    case "angulos": yield return Angles(); break;
                    case "passos": yield return Stride(); break;
                    case "escala": yield return Scale(); break;
                    case "sacada": yield return Balcony(); break;
                    case "estrada": yield return Road(); break;
                    case "montanha": yield return Mountain(); break;
                    case "deserto": yield return Dunes(); break;
                    case "casa": yield return House(); break;
                    case "caverna": yield return Cave(); break;
                    case "filme": yield return Film(); break;
                    case "rostos": yield return Faces(); break;
                    case "raio": yield return Bolt(); break;
                    case "vislumbre": yield return Glimpse(); break;
                    case "prova": yield return Prove(); break;
                    case "garoa": yield return Drizzle(); break;
                    case "noite": yield return Dark(); break;
                }
                figure.Show(false);
                figure.LeaveDark();
                pilot.Note("cena " + scene);
                if (path != null) System.IO.File.WriteAllText(System.IO.Path.Combine(pilot.shotFolder, "caminho.csv"), path.ToString());
            }
            pilot.Leave();
        }

        static void Clear() => AutoPilot6CLIMA.Force(WeatherKind.Clear, 0f);

        static void SetClock(bool night, float phase)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static float Course(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

        static Vector3 Turn(float yaw) => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

        static Vector3 Ground(Vector3 point)
        {
            float top = Game.terrain.SurfaceHeight(point.x, point.z);
            if (Physics.Raycast(new Vector3(point.x, top + 1.5f, point.z), Vector3.down, out RaycastHit hit, 4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return hit.point;
            return new Vector3(point.x, top, point.z);
        }

        static void Stay(Vector3 spot, float yaw, Vector3 viewer)
        {
            figure.Show(false);
            figure.Stand();
            figure.gazes = true;
            figure.gazePoint = viewer;
            figure.Place(spot, yaw);
            figure.Show(true);
        }

        static IEnumerator See(Vector3 eye, Vector3 target, float field, float settle)
        {
            stand.eye = eye;
            stand.target = target;
            stand.field = field;
            stand.active = true;
            float until = Time.time + settle;
            Vector3 back = eye - (target - eye).normalized * 4f;
            back.y = Mathf.Max(eye.y - 1.62f, Game.terrain.SurfaceHeight(back.x, back.z) + 0.1f);
            while (Time.time < until)
            {
                player.motor.Teleport(back, Course(target - eye));
                yield return null;
            }
        }

        static IEnumerator Snap(string name)
        {
            stand.pending = name;
            yield return null;
            yield return null;
        }

        static bool Open(Vector3 from, Vector3 to) => !Physics.Linecast(from, to, Layers.groundMask, QueryTriggerInteraction.Ignore);

        static bool Flat(float reach, float wood, int skip, out Vector3 best, float lonely = 0f)
        {
            TerrainGenerator terrain = Game.terrain;
            var random = new System.Random(terrain.seed * 41 + 7 + skip * 13);
            best = Vector3.zero;
            float score = float.MinValue;
            for (int i = 0; i < 2500; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float distance = terrain.islandRadius * 0.72f * Mathf.Sqrt((float)random.NextDouble());
                var point = new Vector3(Mathf.Sin(angle) * distance, 0f, Mathf.Cos(angle) * distance);
                point.y = terrain.SurfaceHeight(point.x, point.z);
                if (point.y < terrain.seaLevel + 3f || Physics.CheckSphere(point + Vector3.up * 1.6f, 1.2f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                float rough = 0f;
                for (int k = 0; k < 8; k++)
                {
                    Vector3 side = point + Turn(k * 45f) * reach;
                    rough += Mathf.Abs(terrain.SurfaceHeight(side.x, side.z) - point.y) + Mathf.Max(0f, terrain.ForestAt(side.x, side.z) - wood) * 6f;
                }
                foreach (PoiInfo info in Game.pois.pois) if (Vector2.Distance(new Vector2(info.position.x, info.position.z), new Vector2(point.x, point.z)) < info.radius + reach + 14f) rough += 30f;
                if (Deadzone.exists && Deadzone.Contains(point, 35f)) continue;
                if (lonely > 0f && -rough > score)
                {
                    foreach (RoadLine line in terrain.roadMap.lines)
                    {
                        foreach (Vector2 one in line.points) rough += Mathf.Max(0f, lonely - Vector2.Distance(one, new Vector2(point.x, point.z))) * 0.3f;
                    }
                    foreach (Vector3 one in nature) rough += (one - point).sqrMagnitude < 196f ? 9f : (one - point).sqrMagnitude < 900f ? 1.2f : 0f;
                }
                if (-rough <= score) continue;
                score = -rough;
                best = point;
            }
            best = Ground(best);
            return score > float.MinValue;
        }

        static readonly List<Vector3> nature = new List<Vector3>();

        static void Survey(bool woodOnly)
        {
            nature.Clear();
            foreach (ResourceNode node in Object.FindObjectsByType<ResourceNode>(FindObjectsInactive.Exclude)) if (!woodOnly || node.kind == ResourceKind.Wood) nature.Add(node.transform.position);
        }

        static bool Leafy(Vector3 from, Vector3 to, float near)
        {
            Vector2 a = new Vector2(from.x, from.z), way = new Vector2(to.x - from.x, to.z - from.z);
            float length = way.magnitude;
            foreach (Vector3 one in nature)
            {
                float along = Vector2.Dot(new Vector2(one.x, one.z) - a, way) / (length * length);
                if (along < 0f || along > 1f || (new Vector2(one.x, one.z) - a - way * along).sqrMagnitude > near * near) continue;
                if (Mathf.Lerp(from.y, to.y, along) - one.y < 11f) return true;
            }
            return false;
        }

        static IEnumerator Close()
        {
            Flat(8f, 0f, 0, out Vector3 spot);
            int before = Game.pixels.presetIndex;
            Game.pixels.presetIndex = 3;
            SetClock(false, 0.4f);
            float yaw = Course(-spot);
            Vector3 ahead = Turn(yaw);
            Vector3 middle = spot + Vector3.up * 1.08f;
            Vector3 eye = spot + ahead * 4.3f + Vector3.up * 1.6f;
            Stay(spot, yaw, eye);
            yield return See(eye, middle, 38f, 3f);
            yield return Snap("9a_frente");
            eye = spot + Turn(yaw - 90f) * 4.3f + Vector3.up * 1.6f;
            Stay(spot, yaw, spot + ahead * 20f + Vector3.up * 1.7f);
            yield return See(eye, middle, 38f, 0.8f);
            yield return Snap("9b_lado");
            Stay(spot, yaw, eye);
            yield return See(eye, middle, 38f, 0.8f);
            yield return Snap("9c_lado_olhando");
            eye = spot + Turn(yaw + 158f) * 4.3f + Vector3.up * 1.7f;
            Stay(spot, yaw, spot + ahead * 20f + Vector3.up * 1.7f);
            yield return See(eye, middle, 38f, 0.8f);
            yield return Snap("9d_costas");
            eye = spot + ahead * 1.5f + Vector3.up * 1.72f;
            Stay(spot, yaw, eye);
            yield return See(eye, spot + Vector3.up * 1.72f, 26f, 0.8f);
            yield return Snap("9e_rosto");
            Vector3 aside = spot + Turn(yaw - 42f) * 1.5f + Vector3.up * 1.72f;
            Stay(spot, yaw, eye);
            yield return See(aside, spot + Vector3.up * 1.72f, 26f, 0.8f);
            yield return Snap("9f_rosto_tres_quartos");
            Vector3 hand = spot + ahead * 1.1f + Turn(yaw + 90f) * 0.65f + Vector3.up * 1.5f;
            yield return See(hand, spot + Vector3.up * 1.36f + Turn(yaw + 90f) * 0.12f + ahead * 0.2f, 34f, 0.6f);
            yield return Snap("9g_mao");
            Vector3 low = spot + ahead * 1.9f + Turn(yaw - 90f) * 0.8f + Vector3.up * 0.55f;
            yield return See(low, spot + Vector3.up * 0.2f, 34f, 0.6f);
            yield return Snap("9h_pes");
            Game.pixels.presetIndex = before;
        }

        static IEnumerator Lights()
        {
            Flat(8f, 0f, 0, out Vector3 spot);
            float yaw = Course(-spot);
            Vector3 eye = spot + Turn(yaw) * 5f + Vector3.up * 1.62f;
            float[] phases = { 0.05f, 0.25f, 0.5f, 0.75f, 0.95f };
            for (int i = 0; i < 10; i++)
            {
                SetClock(i >= 5, phases[i % 5]);
                Stay(spot, yaw, eye);
                yield return See(eye, spot + Vector3.up * 1.1f, 50f, i % 5 == 0 ? 5f : 2.2f);
                Stay(spot, yaw, eye);
                yield return null;
                Light sun = RenderSettings.sun;
                pilot.Note($"luz {i}: sol {(sun != null ? sun.intensity : 0f):0.000} cor {(sun != null ? sun.color.linear.ToString() : "")} ceu {RenderSettings.ambientSkyColor.linear}");
                yield return Snap("luz_" + i);
            }
        }

        static IEnumerator Angles()
        {
            Flat(10f, 0f, 0, out Vector3 spot);
            SetClock(false, 0.4f);
            float yaw = Course(-spot);
            int count = 0;
            foreach (float rise in new[] { 8f, 25f, 45f, -12f })
            {
                foreach (float side in new[] { -75f, -40f, 0f, 40f, 75f })
                {
                    Vector3 way = Turn(yaw + side) * Mathf.Cos(rise * Mathf.Deg2Rad) + Vector3.up * Mathf.Sin(rise * Mathf.Deg2Rad);
                    Vector3 eye = spot + Vector3.up * 1.7f + way * 4.6f;
                    Vector3 lifted = rise < 0f ? spot + Vector3.up * 1.4f : spot;
                    if (rise < 0f) eye += Vector3.up * 1.4f;
                    Stay(lifted, yaw, eye);
                    yield return See(eye, lifted + Vector3.up * 1.25f, 34f, count == 0 ? 3f : 0.5f);
                    yield return Snap($"ang_{count:00}_{rise:0}_{side:0}");
                    count++;
                }
            }
        }

        static IEnumerator Stride()
        {
            Flat(12f, 0f, 0, out Vector3 spot);
            SetClock(false, 0.4f);
            float yaw = Course(-spot);
            Vector3 along = Turn(yaw + 90f);
            string mode = Argument("-vultoPasso", "lado");
            for (int run = 0; run < 3; run++)
            {
                Vector3 velocity = (run == 0 ? along : run == 1 ? -Turn(yaw) : Turn(yaw + 38f)) * 0.8f;
                Vector3 start = spot - velocity * 2.4f;
                Vector3 eye = spot + Turn(yaw) * (run == 1 ? 6f : 7.5f) + Turn(yaw + 90f) * (run == 1 ? 3f : 0f) + Vector3.up * 1.62f;
                Stay(Ground(start), Course(run == 1 ? -velocity : velocity), eye);
                yield return See(eye, spot + Vector3.up * 1.05f, 30f, run == 0 ? 3f : 0.6f);
                figure.Walk(velocity, Course(run == 1 ? -velocity : velocity));
                yield return new WaitForSeconds(1.8f);
                for (int i = 0; i < 8; i++)
                {
                    stand.target = figure.transform.position + Vector3.up * 1.08f;
                    yield return Snap((run == 0 ? "passo_" : run == 1 ? "recuo_" : "diagonal_") + i);
                    yield return new WaitForSeconds(0.13f);
                }
            }
        }

        static IEnumerator Scale()
        {
            Flat(8f, 0f, 1, out Vector3 spot);
            SetClock(false, 0.4f);
            float yaw = Course(-spot);
            Vector3 eye = spot + Turn(yaw) * 5.2f + Vector3.up * 1.5f;
            Vector3 beside = Ground(spot + Turn(yaw - 90f) * 1.25f);
            player.cameraRig.SetThirdPerson(true);
            Stay(Ground(spot + Turn(yaw + 90f) * 0.55f), yaw, eye);
            stand.eye = eye;
            stand.target = spot + Turn(yaw - 90f) * 0.25f + Vector3.up * 1.12f;
            stand.field = 38f;
            stand.active = true;
            player.motor.Teleport(beside, yaw);
            yield return new WaitForSeconds(3f);
            yield return Snap("8_ao_lado_de_um_jogador");
            player.cameraRig.SetThirdPerson(false);
        }

        static IEnumerator Balcony()
        {
            SetClock(false, 0.36f);
            int count = 0;
            var used = new List<Vector3>();
            foreach (PoiDoorway door in Game.pois.doorways)
            {
                float height = door.position.y - Game.terrain.SurfaceHeight(door.position.x, door.position.z);
                if (height < 5f || height > 14f || count >= 4) continue;
                Vector3 outward = door.rotation * Vector3.forward;
                for (int flip = 0; flip < 2; flip++, outward = -outward)
                {
                    Vector3 spot = door.position + outward * 0.78f + Vector3.up * 0.8f;
                    if (!Physics.Raycast(spot, Vector3.down, out RaycastHit floor, 1.2f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    if (Physics.Raycast(spot + outward * 1.4f, Vector3.down, 3.4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    if (used.Exists(one => (one - spot).sqrMagnitude < 100f)) continue;
                    for (int k = 0; k < 9; k++)
                    {
                        Vector3 eye = spot + Quaternion.Euler(0f, (k % 2 == 0 ? 1f : -1f) * (10f + k * 5f), 0f) * outward * (17f - k * 0.6f);
                        eye.y = Game.terrain.SurfaceHeight(eye.x, eye.z) + 1.62f;
                        if (!Open(eye, floor.point + Vector3.up * 1.3f) || !Open(eye, floor.point + Vector3.up * 1.8f) || Physics.CheckSphere(eye, 0.5f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                        used.Add(spot);
                        Stay(floor.point + Vector3.up * 0.005f, Course(outward), eye);
                        yield return See(eye, floor.point + Vector3.up * 0.4f, 60f, 3f);
                        yield return Snap("1_sacada_" + count);
                        yield return See(eye, floor.point + Vector3.up * 0.2f, 32f, 0.5f);
                        yield return Snap("1_sacada_" + count + "_meio");
                        yield return See(eye, floor.point + Vector3.up * 1.1f, 14f, 0.5f);
                        yield return Snap("1_sacada_" + count + "_perto");
                        count++;
                        break;
                    }
                }
            }
            pilot.Note("sacadas " + count);
        }

        static IEnumerator Road()
        {
            SetClock(false, 0.38f);
            TerrainGenerator terrain = Game.terrain;
            Vector3 spot = Vector3.zero, eye = Vector3.zero, tree = Vector3.zero, along = Vector3.forward;
            float best = float.MinValue;
            Survey(true);
            var random = new System.Random(terrain.seed * 7 + int.Parse(Argument("-vultoSorte", "1")));
            foreach (RoadLine line in terrain.roadMap.lines)
            {
                for (float s = 20f; s < line.length - 20f; s += 9f)
                {
                    Vector2 at = line.PointAt(s, out Vector2 tangent);
                    var point = new Vector3(at.x, 0f, at.y);
                    point = Ground(point);
                    Vector3 trunk = Vector3.zero;
                    float close = 14f;
                    foreach (Vector3 one in nature)
                    {
                        float away = Vector2.Distance(new Vector2(one.x, one.z), at);
                        if (away < 4.5f || away >= close) continue;
                        close = away;
                        trunk = one;
                    }
                    if (close >= 14f) continue;
                    for (int k = 0; k < 26; k++)
                    {
                        Vector3 from = point + Turn((float)random.NextDouble() * 360f) * Mathf.Lerp(125f, 195f, (float)random.NextDouble());
                        from.y = terrain.SurfaceHeight(from.x, from.z) + 1.65f;
                        float above = from.y - point.y;
                        if (from.y < terrain.seaLevel + 2f || above < 4f || Physics.CheckSphere(from, 0.7f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                        Vector3 path = trunk - point;
                        if (Mathf.Abs(Vector3.Dot(path.normalized, (from - point).normalized)) > 0.55f) continue;
                        if (!Open(from, point + Vector3.up * 0.2f) || !Open(from, point + Vector3.up * 1.8f) || !Open(from, point + path * 0.45f + Vector3.up * 1.2f)) continue;
                        float value = Mathf.Min(above, 26f) - Mathf.Abs(Vector3.Distance(from, point) - 130f) * 0.2f - close * 0.4f;
                        if (value <= best || Leafy(from, point, 3.4f) || Leafy(from, point + path * 0.5f, 2.6f)) continue;
                        best = value;
                        spot = point;
                        eye = from;
                        tree = trunk;
                        along = new Vector3(tangent.x, 0f, tangent.y);
                    }
                }
            }
            if (best == float.MinValue)
            {
                pilot.Note("FALHA sem mirante para a estrada");
                yield break;
            }
            pilot.Note($"estrada {spot} olho {eye} distância {Vector3.Distance(spot, eye):0} m, árvore a {Vector3.Distance(spot, tree):0.0} m");
            stand.active = false;
            player.motor.Teleport(eye - Vector3.up * 1.6f, Course(spot - eye));
            Stay(spot, Course(along), eye);
            yield return new WaitForSeconds(2f);
            DebugCheats.Give(player, "awp", 1);
            yield return new WaitForSeconds(0.6f);
            player.inventory.RequestSelectRpc(1);
            yield return new WaitForSeconds(1.5f);
            float until = Time.time + 2f;
            while (Time.time < until) yield return Aim(spot + Vector3.up * 1.1f);
            Vector3 beside = Vector3.Cross(Vector3.up, spot - eye).normalized * 1.7f + Vector3.up * 0.1f;
            float limit = Time.time + 5f;
            while (!Mathf.Approximately(player.weapon.scopeZoom, 8f) && Time.time < limit)
            {
                GameInput.simulatedZoom = player.weapon.scopeZoom < 8f ? 1 : -1;
                for (int i = 0; i < 4; i++) yield return Aim(spot + Vector3.up * 1.1f);
            }
            until = Time.time + 1f;
            while (Time.time < until) yield return Aim(spot + Vector3.up * 1.1f);
            pilot.Note($"luneta {player.weapon.scopeZoom}x aberta={player.weapon.scopeView}");
            until = Time.time + 0.6f;
            while (Time.time < until) yield return Aim(spot + beside);
            yield return SnapAim("2a_luneta_parado", () => spot + beside);
            Vector3 to = tree - spot;
            to.y = 0f;
            Vector3 behind = Vector3.ProjectOnPlane(tree - eye, Vector3.up).normalized;
            to = tree + behind * 1.1f - spot;
            to.y = 0f;
            float total = to.magnitude / 0.8f;
            if (filming)
            {
                Time.captureFramerate = 30;
                stand.frame = 0;
                stand.film = "luneta";
                until = Time.time + 1.3f;
                while (Time.time < until) yield return Aim(spot + beside);
                figure.Walk(to.normalized * 0.8f, Course(to));
                until = Time.time + total + 1.5f;
                Vector3 last = Vector3.Lerp(spot, spot + to, 0.6f) + beside;
                while (Time.time < until) yield return Aim(Vector3.Lerp(spot + beside, last, Mathf.SmoothStep(0f, 1f, 1f - (until - Time.time) / (total + 1.5f))));
                stand.film = null;
                Time.captureFramerate = 0;
                GameInput.simulatedAim = false;
                yield break;
            }
            figure.Walk(to.normalized * 0.8f, Course(to));
            for (int i = 0; i < 6; i++)
            {
                until = Time.time + total / 6f;
                while (Time.time < until) yield return Aim(figure.transform.position + beside);
                yield return SnapAim("2b_luneta_andando_" + i, () => figure.transform.position + beside);
            }
            GameInput.simulatedAim = false;
            yield return new WaitForSeconds(1f);
            Stay(spot, Course(along), eye);
            yield return new WaitForSeconds(0.5f);
            yield return Snap("2c_estrada_olho_nu");
        }

        static IEnumerator Aim(Vector3 point)
        {
            GameInput.simulatedAim = true;
            Vector3 way = (point - player.eyePosition).normalized;
            float pitch = -Mathf.Asin(Mathf.Clamp(way.y, -1f, 1f)) * Mathf.Rad2Deg;
            float step = 1f - Mathf.Exp(-14f * Time.deltaTime);
            player.motor.AddRecoil(Mathf.DeltaAngle(pitch, player.motor.pitch) * step, Mathf.DeltaAngle(player.motor.yaw, Course(way)) * step);
            yield return null;
        }

        static IEnumerator SnapAim(string name, System.Func<Vector3> point)
        {
            stand.pending = name;
            yield return Aim(point());
            yield return Aim(point());
        }

        static IEnumerator Mountain()
        {
            SetClock(false, 0.36f);
            player.inventory.ServerClear();
            TerrainGenerator terrain = Game.terrain;
            float radius = terrain.islandRadius * 0.85f;
            var peaks = new List<Vector3>();
            for (float z = -radius; z <= radius; z += 6f)
            {
                for (float x = -radius; x <= radius; x += 6f)
                {
                    float y = terrain.SurfaceHeight(x, z);
                    bool top = true;
                    for (int k = 0; k < 8 && top; k++)
                    {
                        Vector3 side = Turn(k * 45f) * 9f;
                        top = terrain.SurfaceHeight(x + side.x, z + side.z) < y;
                    }
                    if (top) peaks.Add(new Vector3(x, y, z));
                }
            }
            peaks.Sort((a, b) => b.y.CompareTo(a.y));
            int count = 0;
            foreach (Vector3 peak in peaks)
            {
                if (count >= 4) break;
                Vector3 spot = Ground(peak);
                if (Physics.CheckSphere(spot + Vector3.up * 1.4f, 0.9f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                Vector3 chosen = Vector3.zero;
                float best = 9f;
                for (int k = 0; k < 72; k++)
                {
                    Vector3 eye = spot + Turn(k * 15f) * (26f + k / 24 * 14f);
                    eye.y = terrain.SurfaceHeight(eye.x, eye.z) + 1.62f;
                    if (eye.y < terrain.seaLevel + 1.7f || spot.y - eye.y <= best) continue;
                    if (!Open(eye, spot + Vector3.up * 0.3f) || !Open(eye, spot + Vector3.up * 1.8f) || Physics.CheckSphere(eye, 0.6f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    if (Physics.Raycast(spot + Vector3.up * 1.8f, spot + Vector3.up * 1.8f - eye, 400f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    best = spot.y - eye.y;
                    chosen = eye;
                }
                if (chosen == Vector3.zero) continue;
                Stay(spot, Course(chosen - spot) + 35f, chosen);
                Vector3 aim = spot + Vector3.down * 0.6f + Quaternion.Euler(0f, 90f, 0f) * (spot - chosen).normalized * 2.4f;
                yield return See(chosen, aim, 32f, 3f);
                yield return Snap("3_montanha_" + count);
                yield return See(chosen, spot + Vector3.up * 0.8f, 15f, 0.5f);
                yield return Snap("3_montanha_" + count + "_perto");
                count++;
            }
            pilot.Note("montanhas " + count);
        }

        static IEnumerator Dunes()
        {
            Survey(false);
            for (int i = 0; i < 4; i++)
            {
                SetClock(false, 0.5f);
                Flat(26f, 0f, i, out Vector3 spot, 70f);
                float yaw = 0f;
                float least = float.MaxValue;
                for (int k = 0; k < 24; k++)
                {
                    float crowd = 0f;
                    Vector3 way = -Turn(k * 15f);
                    foreach (Vector3 one in nature)
                    {
                        Vector3 to = one - spot;
                        to.y = 0f;
                        if (to.magnitude < 90f && Vector3.Dot(to.normalized, way) > 0.82f) crowd += 1f;
                        if ((one - spot - Turn(k * 15f) * 9f).sqrMagnitude < 40f) crowd += 12f;
                    }
                    if (crowd >= least) continue;
                    least = crowd;
                    yaw = k * 15f;
                }
                Vector3 eye = spot + Turn(yaw) * (i % 2 == 1 ? 22f : 12f);
                eye.y = Game.terrain.SurfaceHeight(eye.x, eye.z) + 1.62f;
                Stay(spot, yaw + 40f, eye);
                yield return See(eye, spot + Vector3.up * 1.3f + Turn(yaw + 90f) * 1.4f, 60f, 3f);
                Stay(spot, yaw + 40f, eye);
                yield return null;
                yield return Snap("4_deserto_" + i);
                yield return See(eye, spot + Vector3.up * 1.1f, 17f, 0.5f);
                yield return Snap("4_deserto_" + i + "_perto");
            }
        }

        static void Put(string id, Vector3 position, float yaw)
        {
            BuildPiece piece = Game.data.buildCatalog.Find(id);
            if (piece == null)
            {
                pilot.Note("FALHA sem a peça " + id);
                return;
            }
            Game.building.ServerSpawn(piece, new StructureSave { pieceId = id, position = position, rotation = Quaternion.Euler(0f, yaw, 0f), ownerName = player.displayName }, true);
            Physics.SyncTransforms();
        }

        static IEnumerator House()
        {
            SetClock(false, 0.36f);
            Survey(false);
            Flat(13f, 0f, 3, out Vector3 site, 30f);
            site.y = Game.terrain.SurfaceHeight(site.x, site.z) + 0.35f;
            player.inventory.ServerClear();
            const float cell = BuildingSystem.cellSize;
            const float half = BuildingSystem.halfCell;
            for (int x = 0; x < 2; x++)
            {
                for (int z = 0; z < 2; z++)
                {
                    Put("fundacao_madeira", site + new Vector3(x * cell, 0f, z * cell), 0f);
                    Put("piso_madeira", site + new Vector3(x * cell, BuildingSystem.storeyHeight, z * cell), 0f);
                }
                Put(x == 0 ? "janela_madeira" : "batente_madeira", site + new Vector3(x * cell, 0f, -half), 180f);
                Put("parede_madeira", site + new Vector3(x * cell, 0f, cell + half), 0f);
                Put(x == 0 ? "janela_madeira" : "parede_madeira", site + new Vector3(-half, 0f, x * cell), 270f);
                Put("parede_madeira", site + new Vector3(cell + half, 0f, x * cell), 90f);
            }
            Put("porta_madeira", site + new Vector3(cell, 0f, -half), 180f);
            yield return new WaitForSeconds(1f);
            Vector3 inside = site + new Vector3(0.15f, 0.6f, 0.35f);
            if (Physics.Raycast(inside + Vector3.up, Vector3.down, out RaycastHit floor, 2.5f, Layers.groundMask, QueryTriggerInteraction.Ignore)) inside = floor.point;
            for (int i = 0; i < 3; i++)
            {
                if (i == 2) SetClock(false, 0.93f);
                Vector3 pane = site + new Vector3(0f, 0f, -half);
                Vector3 eye = pane + (pane - inside).normalized * (i == 1 ? 5.4f : 5.6f) + Vector3.left * (i == 1 ? 0.2f : 0.9f);
                eye.y = Game.terrain.SurfaceHeight(eye.x, eye.z) + 1.62f;
                if (i == 1) eye = new Vector3(site.x - 1.46f, eye.y - 0.6f, pane.z - 5.4f);
                Stay(inside, 180f, eye);
                yield return See(eye, inside + new Vector3(i == 1 ? -0.3f : 0.9f, i == 1 ? 1.4f : 1.15f, 0f), i == 1 ? 24f : 60f, i == 1 ? 1f : 3f);
                Stay(inside, 180f, eye);
                yield return null;
                yield return Snap("5_janela_" + i);
            }
        }

        static IEnumerator Cave()
        {
            SetClock(false, 0.4f);
            int count = 0;
            int limit = int.Parse(Argument("-vultoCavernas", "3"));
            const float full = 9f;
            Survey(true);
            int skip = int.Parse(Argument("-vultoPula", "0"));
            foreach (CaveLayout cave in Game.terrain.caves)
            {
                foreach (CaveMouth mouth in cave.mouths)
                {
                    if (count >= limit) break;
                    if (skip-- > 0) continue;
                    var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
                    var side = new Vector3(outward.z, 0f, -outward.x);
                    Vector3 best = Vector3.zero;
                    float score = 0f;
                    for (int k = 0; k < 30; k++)
                    {
                        Vector3 eye = mouth.position + outward * (13f + k / 5 * 3f) + side * ((k % 5 - 2) * 2.2f);
                        eye.y = Game.terrain.SurfaceHeight(eye.x, eye.z) + 1.62f;
                        if (Physics.CheckSphere(eye, 0.4f, Layers.groundMask, QueryTriggerInteraction.Ignore) || Leafy(eye, mouth.position, 2.6f)) continue;
                        float value = -k * 0.01f;
                        for (int m = -3; m <= 9; m += 2)
                        {
                            Vector3 point = Floor(mouth.position - outward * m);
                            if (Open(eye, point + Vector3.up * 0.3f)) value += 1f;
                            if (Open(eye, point + Vector3.up * 1.8f)) value += 1f;
                        }
                        if (value <= score) continue;
                        score = value;
                        best = eye;
                    }
                    if (score < 11f) continue;
                    Vector3 start = Floor(mouth.position + outward * 3f);
                    pilot.Note($"boca {count} em {mouth.position} altura {mouth.height:0.0}, olho a {Vector3.Distance(best, mouth.position):0.0} m, visão {score:0.0}");
                    yield return See(best, mouth.position + Vector3.up * 1.3f, 34f, 2f);
                    yield return Snap("6_caverna_" + count + "_antes");
                    figure.Show(false);
                    figure.gazes = false;
                    figure.EnterDark(mouth.position, -outward, 0f, full);
                    yield return new WaitForSeconds(4.2f);
                    figure.Stand();
                    figure.Place(start, Course(-outward));
                    figure.Walk(-outward * 0.8f, Course(-outward));
                    figure.Show(true);
                    if (filming)
                    {
                        Time.captureFramerate = 30;
                        yield return Roll("caverna_" + count++, 14.5f);
                        Time.captureFramerate = 0;
                        figure.Show(false);
                        figure.LeaveDark();
                        continue;
                    }
                    for (int i = 0; i < 10; i++)
                    {
                        yield return Snap("6_caverna_" + count + "_" + i);
                        yield return new WaitForSeconds(1.45f);
                    }
                    yield return Snap("6_caverna_" + count + "_x_com");
                    figure.Show(false);
                    yield return Snap("6_caverna_" + count + "_y_sem");
                    figure.LeaveDark();
                    yield return new WaitForSeconds(5f);
                    yield return Snap("6_caverna_" + count + "_z_voltando");
                    yield return new WaitForSeconds(6f);
                    yield return Snap("6_caverna_" + count + "_z_voltou");
                    count++;
                }
            }
            pilot.Note("cavernas " + count);
        }

        static Vector3 Floor(Vector3 point)
        {
            if (Physics.Raycast(point + Vector3.up * 1.7f, Vector3.down, out RaycastHit hit, 9f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return hit.point;
            return point;
        }

        static System.Text.StringBuilder path;
        static bool filming => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-vultoFilmar") >= 0;

        static void Track(string film, int frame)
        {
            VultoActor.Rig rig = figure.rig;
            path ??= new System.Text.StringBuilder("filme,quadro,cabeca x,y,z,frente x,y,z,cotovelo x,y,z,mao x,y,z,cotovelo livre x,y,z,joelho E x,y,z,joelho D x,y,z,sola E x,y,z,sola D x,y,z,ponta x,y,z,raiz x,y,z\n");
            path.Append(film).Append(',').Append(frame);
            foreach (Vector3 point in new[] { rig.head.position, rig.head.forward, rig.fore.position, rig.hand.position, rig.freeFore.position, rig.shinL.position, rig.shinR.position, Sole(rig.footL), Sole(rig.footR), rig.umbrella.TransformPoint(rig.tip), figure.transform.position })
                path.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, ",{0:0.00000},{1:0.00000},{2:0.00000}", point.x, point.y, point.z));
            path.Append('\n');
        }

        static IEnumerator Roll(string name, float seconds)
        {
            stand.film = name;
            stand.frame = 0;
            int frames = Mathf.RoundToInt(seconds * 30f);
            while (stand.frame < frames) yield return null;
            stand.film = null;
        }

        static IEnumerator Act(float pause, System.Action act)
        {
            float until = Time.time + pause;
            while (Time.time < until) yield return null;
            act();
        }

        static IEnumerator Film()
        {
            string wanted = Argument("-vultoFilmes", "lado,recuo,cabeca,garoa,curva");
            Flat(12f, 0f, 0, out Vector3 spot);
            SetClock(false, 0.4f);
            float yaw = Course(-spot);
            Vector3 along = Turn(yaw + 90f);
            Time.captureFramerate = 30;
            foreach (string film in wanted.Split(','))
            {
                stand.chase = null;
                Vector3 eye = spot + Turn(yaw) * 7f + Vector3.up * 1.62f;
                if (film == "lado" || film == "curva")
                {
                    Stay(Ground(spot - along * 1.8f), Course(along), eye);
                    yield return See(eye, spot + Vector3.up * 1.05f, 38f, 2.5f);
                    pilot.StartCoroutine(Act(0.8f, () => figure.Walk(along * 0.8f, Course(along))));
                    if (film == "curva") pilot.StartCoroutine(Act(2.8f, () => figure.Walk(Turn(yaw + 200f) * 0.8f, yaw + 200f)));
                    pilot.StartCoroutine(Act(5f, () => figure.Stand()));
                    yield return Roll(film, 6.6f);
                }
                else if (film == "recuo")
                {
                    Stay(Ground(spot + Turn(yaw) * 1.6f), yaw, eye);
                    yield return See(eye, spot + Vector3.up * 1.05f, 38f, 1f);
                    pilot.StartCoroutine(Act(0.8f, () => figure.Walk(-Turn(yaw) * 0.8f, yaw)));
                    pilot.StartCoroutine(Act(4.6f, () => figure.Stand()));
                    yield return Roll(film, 6f);
                }
                else if (film == "cabeca")
                {
                    Stay(spot, yaw, eye);
                    yield return See(eye, spot + Vector3.up * 1.3f, 38f, 1f);
                    float began = Time.time;
                    stand.chase = () =>
                    {
                        float t = Time.time - began;
                        stand.eye = spot + Turn(yaw + 115f * Mathf.Sin(t * 1.9f)) * (4.6f + Mathf.Sin(t * 1.1f)) + Vector3.up * (1.62f + 1.6f * Mathf.Max(0f, Mathf.Sin(t * 0.9f)));
                        figure.gazePoint = stand.eye;
                        return spot + Vector3.up * 1.3f;
                    };
                    yield return Roll(film, 8f);
                    stand.chase = null;
                }
                else if (film == "garoa")
                {
                    figure.drizzle = true;
                    eye = spot + Turn(yaw + 20f) * 3.4f + Vector3.up * 1.5f;
                    Stay(spot, yaw, eye);
                    yield return See(eye, spot + Vector3.up * 1.75f, 50f, 1f);
                    yield return Roll("garoa_perto", 2.5f);
                    eye = spot + Turn(yaw) * 90f;
                    eye.y = Mathf.Max(Game.terrain.SurfaceHeight(eye.x, eye.z), spot.y) + 14f;
                    Stay(spot, yaw, eye);
                    float field = 2f * Mathf.Atan(Mathf.Tan(30f * Mathf.Deg2Rad) / 8f) * Mathf.Rad2Deg;
                    yield return See(eye, spot + Vector3.up * 1.4f, field, 1f);
                    yield return Roll("garoa_luneta", 2.5f);
                    figure.drizzle = false;
                }
            }
            Time.captureFramerate = 0;
        }

        static IEnumerator Faces()
        {
            Flat(10f, 0f, 0, out Vector3 spot);
            float yaw = Course(-spot);
            int before = Game.pixels.presetIndex;
            var actors = new List<VultoActor>();
            foreach (string mark in new[] { "", "_b", "_c" })
            {
                var prefab = Resources.Load<VultoActor>("Vulto" + mark);
                if (prefab != null) actors.Add(Object.Instantiate(prefab));
            }
            string[] lights = { "dia", "tarde", "nublado" };
            for (int l = 0; l < lights.Length; l++)
            {
                SetClock(false, l == 1 ? 0.95f : 0.4f);
                if (l == 2) AutoPilot6CLIMA.Force(Game.terrain.biome == Biome.Desert ? WeatherKind.Fog : WeatherKind.Snow, 90f, 0.6f);
                for (int a = 0; a < actors.Count; a++)
                {
                    float[] ranges = { 1.5f, 1.5f, 6f, 15f, 130f };
                    for (int r = 0; r < ranges.Length; r++)
                    {
                        Vector3 eye = spot + Turn(yaw + (r == 1 ? 38f : 0f)) * ranges[r] + Vector3.up * 1.68f;
                        if (r == 4) eye.y = spot.y + 24f;
                        VultoActor actor = actors[a];
                        foreach (VultoActor other in actors) other.Show(false);
                        actor.Stand();
                        actor.gazePoint = r == 1 ? spot + Turn(yaw) * 1.5f + Vector3.up * 1.68f : eye;
                        actor.Place(spot, yaw);
                        actor.Show(true);
                        Game.pixels.presetIndex = r < 2 ? 3 : before;
                        float field = r < 2 ? 24f : r == 4 ? 2f * Mathf.Atan(Mathf.Tan(30f * Mathf.Deg2Rad) / 8f) * Mathf.Rad2Deg : 60f;
                        yield return See(eye, spot + Vector3.up * (r < 2 ? 1.74f : 1.2f), field, a == 0 && r == 0 ? 6f : 0.5f);
                        yield return Snap($"rosto_{lights[l]}_{(char)('a' + a)}_{r}");
                    }
                }
            }
            Game.pixels.presetIndex = before;
            foreach (VultoActor actor in actors) actor.Dismiss();
        }

        static IEnumerator Bolt()
        {
            Survey(true);
            Flat(14f, 0.4f, 0, out Vector3 spot);
            SetClock(true, 0.4f);
            AutoPilot6CLIMA.Force(WeatherKind.Storm, 90f);
            float yaw = Course(-spot);
            Vector3 eye = spot + Turn(yaw) * 16f;
            eye.y = Game.terrain.SurfaceHeight(eye.x, eye.z) + 1.62f;
            Stay(spot, yaw + 25f, eye);
            yield return See(eye, spot + Vector3.up * 1.6f, 60f, 7f);
            var weather = Object.FindAnyObjectByType<WeatherSystem>();
            for (int i = 0; i < 3; i++)
            {
                yield return Snap("raio_" + i + "_a_antes");
                stand.onFlash = "raio_" + i + "_b_clarao";
                float limit = Time.time + 25f;
                int tries = 0;
                while (stand.onFlash != null && Time.time < limit)
                {
                    foreach (ResourceNode node in Object.FindObjectsByType<ResourceNode>(FindObjectsInactive.Exclude))
                    {
                        float away = Vector3.Distance(node.transform.position, spot);
                        if (node.kind != ResourceKind.Wood || away < 50f + tries * 7f || away > 160f || !weather.ServerStrike(node)) continue;
                        break;
                    }
                    tries++;
                    yield return new WaitForSeconds(2f);
                }
                stand.onFlash = null;
                yield return new WaitForSeconds(1.5f);
            }
        }

        static IEnumerator Glimpse()
        {
            Survey(true);
            SetClock(false, 0.3f);
            Vector3 best = Vector3.zero, trunk = Vector3.zero, eye = Vector3.zero, course = Vector3.zero;
            float score = float.MinValue;
            foreach (Vector3 one in nature)
            {
                int near = 0;
                foreach (Vector3 two in nature) if ((two - one).sqrMagnitude < 400f) near++;
                if (near < 14 || near > 40) continue;
                for (int k = 0; k < 8; k++)
                {
                    Vector3 from = one + Turn(k * 45f) * 13f;
                    from.y = Game.terrain.SurfaceHeight(from.x, from.z) + 1.62f;
                    Vector3 side = Turn(k * 45f + 90f);
                    Vector3 spot = Ground(one - side * 2.2f - Turn(k * 45f) * 0.8f);
                    if (Leafy(from, spot, 1.6f) || !Open(from, spot + Vector3.up) || Mathf.Abs(from.y - spot.y - 1.62f) > 1.2f) continue;
                    if (near <= score) continue;
                    score = near;
                    best = spot;
                    trunk = one;
                    eye = from;
                    course = side;
                }
            }
            if (score < 0f) yield break;
            figure.Show(false);
            yield return See(eye, Vector3.Lerp(best, trunk, 0.4f) + Vector3.up * 1.5f - course * 2.5f, 60f, 3f);
            figure.gazes = true;
            figure.gazePoint = eye;
            figure.Place(best - course * 0.4f, Course(course));
            figure.Walk(course * 1.5f, Course(course));
            figure.Show(true);
            for (int i = 0; i < 5; i++)
            {
                yield return Snap("vislumbre_" + i);
                yield return new WaitForSeconds(0.08f);
            }
        }

        static void Check(bool good, string text) => pilot.Note((good ? "OK    " : "FALHA ") + text);

        static IEnumerator Prove()
        {
            Flat(14f, 0f, 0, out Vector3 spot);
            SetClock(false, 0.4f);
            yield return See(spot + new Vector3(0f, 1.7f, 9f), spot + Vector3.up, 60f, 1f);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            VultoActor other = VultoActor.Create(spot, 20f);
            pilot.Note($"criar levou {watch.Elapsed.TotalMilliseconds:0.0} ms");
            Renderer[] skins = other.GetComponentsInChildren<Renderer>();
            Check(!System.Array.Exists(skins, skin => skin.enabled), "nasce escondido");
            Check(other.GetComponentsInChildren<Collider>(true).Length == 0 && other.GetComponentsInChildren<NetworkObject>(true).Length == 0, "sem colisor e sem objeto de rede");
            var points = new List<Vector3>();
            float worstHead = 0f, worstNeck = 0f, worstLeak = 0f, worstCover = -9f;
            Mesh cut = other.skins[0].GetComponent<MeshFilter>().sharedMesh;
            Vector3[] corners = cut.vertices;
            var joints = new List<Vector4>();
            var shares = new List<Vector4>();
            cut.GetUVs(2, joints);
            cut.GetUVs(3, shares);
            for (int i = 0; i < 48; i++)
            {
                float rise = new[] { -20f, 0f, 15f, 30f }[i % 4];
                Vector3 way = Quaternion.Euler(-rise, i * 37f, 0f) * Vector3.forward;
                other.gazePoint = spot + Vector3.up * 1.72f + way * 30f;
                other.Show(false);
                other.Place(spot, i * 71f);
                other.Show(true);
                yield return null;
                Transform head = other.rig.head;
                worstHead = Mathf.Max(worstHead, Vector3.Angle(head.forward, other.gazePoint - head.TransformPoint(new Vector3(0f, 0.09f, 0f))));
                worstNeck = Mathf.Max(worstNeck, Mathf.Abs(Mathf.DeltaAngle(other.rig.chest.eulerAngles.y, head.eulerAngles.y)));
                Vector3 toEye = other.gazePoint - head.TransformPoint(new Vector3(0f, 0.09f, 0.09f));
                Vector3 axis = other.rig.umbrella.up;
                Vector3 rim = other.rig.umbrella.TransformPoint(other.rig.rim) - axis * 0.05f;
                float along = Vector3.Dot(rim - head.TransformPoint(new Vector3(0f, 0.09f, 0.09f)), axis) / Vector3.Dot(toEye.normalized, axis);
                float reach = along > 0f ? Vector3.Distance(head.TransformPoint(new Vector3(0f, 0.09f, 0.09f)) + toEye.normalized * along, rim) : 9f;
                worstCover = Mathf.Max(worstCover, other.rig.rimRadius * 0.95f - reach);
                if (i % 6 != 0) continue;
                Bounds box = other.bounds;
                box.Expand(0.02f);
                for (int v = 0; v < corners.Length; v++)
                {
                    Vector3 world = Vector3.zero;
                    for (int k = 0; k < 4; k++)
                    {
                        int joint = (int)joints[v][k];
                        if (shares[v][k] > 0f) world += other.joints[joint].TransformPoint(corners[v] - other.pivots[joint]) * shares[v][k];
                    }
                    worstLeak = Mathf.Max(worstLeak, Vector3.Distance(world, box.ClosestPoint(world)));
                }
            }
            other.SampleShape(points);
            Check(worstHead < 2f, $"cabeça aponta para o alvo com erro máximo de {worstHead:0.0} graus");
            Check(worstNeck < 79f, $"pescoço no máximo a {worstNeck:0} graus do peito");
            Check(worstCover < 0f, $"aba nunca tapa os olhos ({worstCover:0.00} m)");
            Check(points.Count >= 22 && worstLeak < 0.03f, $"{points.Count} pontos na forma, corpo passa {worstLeak * 100f:0.0} cm da caixa");
            other.Show(false);
            other.Place(spot, 0f);
            other.gazePoint = spot + new Vector3(-20f, 1.7f, 3f);
            other.Walk(Vector3.forward * 0.8f, 0f);
            other.Show(true);
            float low = float.MaxValue, high = float.MinValue, slide = 0f;
            Vector3 from = other.transform.position;
            Vector3 left = Sole(other.rig.footL), right = Sole(other.rig.footR);
            float began = Time.time;
            float spent = 0f;
            while (Time.time < began + 4f)
            {
                float slice = Time.deltaTime;
                yield return null;
                spent = slice;
                float level = other.rig.head.position.y - other.transform.position.y;
                low = Mathf.Min(low, level);
                high = Mathf.Max(high, level);
                float slowest = Mathf.Min(Glide(left, other.rig.footL, spent), Glide(right, other.rig.footR, spent));
                slide = Mathf.Max(slide, slowest);
                left = Sole(other.rig.footL);
                right = Sole(other.rig.footR);
            }
            Check(Mathf.Abs(Vector3.Distance(from, other.transform.position) - 0.8f * (Time.time - began)) < 0.12f, $"andou {Vector3.Distance(from, other.transform.position):0.00} m em {Time.time - began:0.0} s");
            Check(high - low < 0.06f, $"cabeça oscila {(high - low) * 100f:0.0} cm em relação ao corpo");
            pilot.Note($"pé de apoio mais rápido {slide:0.00} m/s");
            watch.Restart();
            for (int i = 0; i < 300; i++) other.SendMessage("LateUpdate");
            pilot.Note($"custo {watch.Elapsed.TotalMilliseconds / 300.0:0.000} ms por quadro");
            other.Dismiss();
            yield return null;
            Check(other == null, "Dismiss apaga tudo");
        }

        static Vector3 Sole(Transform ankle) => ankle.TransformPoint(new Vector3(0f, -0.085f, 0.12f));

        static float Glide(Vector3 before, Transform ankle, float time)
        {
            Vector3 way = Sole(ankle) - before;
            way.y = 0f;
            return way.magnitude / Mathf.Max(0.002f, time);
        }

        static IEnumerator Drizzle()
        {
            SetClock(false, 0.45f);
            Survey(false);
            Flat(16f, 0f, 0, out Vector3 spot, 40f);
            float yaw = Course(-spot);
            figure.drizzle = true;
            float[] ranges = { 2.2f, 9f, 28f, 60f, 100f };
            float[] fields = { 60f, 60f, 60f, 60f, 60f };
            for (int i = 0; i < 9; i++)
            {
                bool scoped = i >= 5;
                float away = scoped ? new[] { 60f, 100f, 140f, 190f }[i - 5] : ranges[i];
                Vector3 eye = spot + Turn(yaw) * away;
                for (int k = 0; k < 36 && (Leafy(eye, spot, 3f) || !Open(eye, spot + Vector3.up)); k++)
                {
                    eye = spot + Turn(yaw + k * 10f) * away;
                    eye.y = Mathf.Max(Game.terrain.SurfaceHeight(eye.x, eye.z), spot.y) + (away > 30f ? 9f : 1.62f);
                }
                eye.y = Mathf.Max(Game.terrain.SurfaceHeight(eye.x, eye.z), spot.y) + (away > 30f ? 9f : 1.62f);
                Stay(spot, yaw, eye);
                float field = scoped ? 2f * Mathf.Atan(Mathf.Tan(30f * Mathf.Deg2Rad) / 8f) * Mathf.Rad2Deg : fields[Mathf.Min(i, 4)];
                yield return See(eye, spot + Vector3.up * (i == 0 ? 1.7f : 1.3f), field, i == 0 ? 3f : 0.8f);
                yield return Snap("garoa_" + i + (scoped ? "_luneta8x_" : "_olho_") + away.ToString("0") + "m");
                yield return new WaitForSeconds(0.1f);
                yield return Snap("garoa_" + i + "_b");
            }
            figure.drizzle = false;
        }

        static IEnumerator Dark()
        {
            Flat(14f, 0.4f, 2, out Vector3 spot);
            float yaw = Course(-spot);
            string[] names = { "7a_noite", "7b_neblina", "7c_nevasca", "7d_noite_neblina" };
            for (int i = 0; i < names.Length; i++)
            {
                bool night = i == 0 || i == 3;
                SetClock(night, 0.4f);
                if (i == 1 || i == 3) AutoPilot6CLIMA.Force(WeatherKind.Fog, 90f);
                else if (i == 2) AutoPilot6CLIMA.Force(Game.terrain.biome == Biome.Desert ? WeatherKind.Sandstorm : WeatherKind.Blizzard, 90f);
                else Clear();
                float away = i == 0 ? 12f : i == 1 ? 22f : i == 2 ? 14f : 13f;
                Vector3 eye = spot + Turn(yaw) * away;
                eye.y = Game.terrain.SurfaceHeight(eye.x, eye.z) + 1.62f;
                Stay(spot, yaw + 30f, eye);
                yield return See(eye, spot + Vector3.up * 1.4f, 60f, 7f);
                Stay(spot, yaw + 30f, eye);
                yield return null;
                yield return Snap(names[i]);
                yield return See(eye, spot + Vector3.up * 1.2f, 20f, 0.4f);
                yield return Snap(names[i] + "_perto");
            }
        }
    }
}
