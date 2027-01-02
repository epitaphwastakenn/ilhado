using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(800)]
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public sealed partial class VultoDirector : MonoBehaviour
    {
        enum Mode : byte { Idle, Seek, Armed, Act, Leave }

        const float entryQuiet = 180f;
        const float orderQuiet = 6f;
        const float fightQuiet = 25f;
        const float orderSeconds = 600f;
        const float favouriteSeconds = 240f;
        const float rareSeconds = 45f;
        const float restSeconds = 11f;
        const float easyWait = 10f;
        const float shortestHush = 1.5f;
        const double sliceSeconds = 0.00015;
        const double orderSlice = 0.0009;
        const double rehearseSeconds = 0.002;

        static readonly VultoKind[] everyKind = { VultoKind.Glimpse, VultoKind.Window, VultoKind.Lightning, VultoKind.Scope, VultoKind.Balcony, VultoKind.Ridge, VultoKind.Cave };
        static readonly VultoKind[] farKinds = { VultoKind.Scope, VultoKind.Ridge };
        static readonly VultoKind[] middleKinds = { VultoKind.Balcony, VultoKind.Cave, VultoKind.Window };
        static readonly VultoKind[] nearKinds = { VultoKind.Window, VultoKind.Glimpse };

        internal static VultoDirector current { get; private set; }
        internal static bool hurried;
        internal static bool plain;
        internal static bool rehearsed;
        internal static float patience = 6f;
        internal static float orderLimit = orderSeconds;
        internal static System.Action<string, VultoActor> traced;

        static bool orderOpen;
        static VultoKind orderKind;
        static System.Action<VultoState> orderReport;
        static float orderUntil;
        static float hushUntil;
        static Vector3 hushPlace;
        static bool hushed;

        readonly VultoViewer viewer = new VultoViewer();
        readonly VultoEye lens = new VultoEye();
        VultoSpots spots;
        System.Random random;
        Mode mode;
        IEnumerator search;
        float nextTick;
        float nextTry;
        float nextCalm;
        float entered = -1f;
        float lastHurt = -100f;
        float lastHit = -100f;
        float lastShot = -100f;
        float seekSeconds;
        float saveClock;
        float delayUntil;
        int delayDay = -1;
        int today = 1;
        ulong world;
        int turnIndex;
        bool natural;
        bool calm;
        ResourceRequest warmup;
        bool warmed;
        List<System.RuntimeMethodHandle> parts;

        internal VultoSpots places => spots;
        internal VultoEye eye => lens;
        internal string phase => mode.ToString();
        internal bool isBusy => mode == Mode.Act || mode == Mode.Leave;
        internal VultoKind searching { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            current = null;
            hurried = false;
            plain = false;
            rehearsed = false;
            patience = 6f;
            orderLimit = orderSeconds;
            traced = null;
            orderOpen = false;
            orderKind = VultoKind.Any;
            orderReport = null;
            orderUntil = 0f;
            hushUntil = 0f;
            hushPlace = Vector3.zero;
            hushed = false;
            EarVeil.Clear();
            EarVeil.Shut(0f);
            VultoScene.ResetStatics();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (current != null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            var holder = new GameObject("Cenario") { hideFlags = HideFlags.HideInHierarchy };
            DontDestroyOnLoad(holder);
            holder.AddComponent<VultoDirector>();
            holder.AddComponent<VultoMenu>();
            holder.AddComponent<VultoScene>();
        }

        public static bool Force(VultoKind kind, System.Action<VultoState> report)
        {
            if (current == null || Game.localPlayer == null || !Game.worldReady || VultoScene.isPlaying) return false;
            Cancel();
            orderOpen = true;
            orderKind = kind;
            orderReport = report;
            orderUntil = Time.time + orderLimit;
            current.nextTick = 0f;
            report?.Invoke(VultoState.Waiting);
            return true;
        }

        public static void Cancel()
        {
            if (!orderOpen) return;
            bool acting = current != null && current.isBusy;
            orderOpen = false;
            orderReport = null;
            if (current != null && !acting && !current.natural) current.Calm(true);
        }

        void Hush()
        {
            bool shown = isBusy && actor != null;
            if (!shown && !hushed && !EarVeil.isActive) return;
            if (!Present(out PlayerAgent player, out Camera camera))
            {
                hushed = false;
                hushUntil = 0f;
                EarVeil.Clear();
                return;
            }
            float now = Time.unscaledTime;
            if (shown)
            {
                hushPlace = actor.transform.position + Vector3.up * 1.2f;
                hushUntil = Mathf.Max(hushUntil, now + (hushed ? 0.1f : shortestHush));
            }
            hushed = shown;
            bool present = player.isAlive && now < hushUntil;
            float angle = present ? Vector3.Angle(camera.transform.forward, hushPlace - camera.transform.position) : 0f;
            EarVeil.Feel(present, angle, Mathf.Min(Time.unscaledDeltaTime, 0.1f));
        }

        static void Settle(VultoState state)
        {
            if (!orderOpen) return;
            System.Action<VultoState> report = orderReport;
            orderOpen = false;
            orderReport = null;
            report?.Invoke(state);
        }

        void Awake()
        {
            current = this;
            random = new System.Random();
            spots = new VultoSpots(viewer, lens);
            GameEvents.localPlayerReady += OnEntered;
            GameEvents.sessionEnded += OnLeft;
            GameEvents.localDamaged += OnHurt;
            GameEvents.localDied += OnDied;
            GameEvents.localRespawned += OnRespawned;
            GameEvents.hitConfirmed += OnHit;
        }

        void OnApplicationQuit()
        {
            Interrupted();
            VultoMemory.Save();
        }

        void OnDestroy()
        {
            GameEvents.localPlayerReady -= OnEntered;
            GameEvents.sessionEnded -= OnLeft;
            GameEvents.localDamaged -= OnHurt;
            GameEvents.localDied -= OnDied;
            GameEvents.localRespawned -= OnRespawned;
            GameEvents.hitConfirmed -= OnHit;
            Interrupted();
            Drop();
            EarVeil.Clear();
            if (lens.isAlive) lens.Close();
            VultoMemory.Save();
            if (current == this) current = null;
        }

        void OnEntered(PlayerAgent player)
        {
            entered = Time.time;
            world = 0;
            delayDay = -1;
            viewer.Forget();
        }

        void OnLeft()
        {
            Interrupted();
            Settle(VultoState.GaveUp);
            Drop();
            entered = -1f;
            world = 0;
            viewer.Forget();
            VultoMemory.Save();
        }

        void OnHurt(DamageInfo info) => lastHurt = Time.time;

        void OnHit(HitConfirm hit) => lastHit = Time.time;

        void OnDied(string killer)
        {
            PlayerAgent player = Game.localPlayer;
            if (player != null && World() != 0) VultoMemory.Died(world, player.transform.position);
        }

        void OnRespawned()
        {
            entered = Mathf.Max(entered, Time.time - entryQuiet + 60f);
            PlayerAgent player = Game.localPlayer;
            if (player != null && World() != 0) VultoMemory.Sleep(world, player.transform.position);
        }

        ulong World()
        {
            if (world != 0 || Game.world == null) return world;
            string key = Game.world.worldKey.Value.ToString();
            if (key.Length == 0) return 0;
            VultoMemory.Load();
            world = VultoMemory.Hash(key + "|" + PlayerIdentity.TokenFor(key));
            return world;
        }

        static bool Present(out PlayerAgent player, out Camera camera)
        {
            player = Game.localPlayer;
            camera = player != null && player.cameraRig != null && player.cameraRig.isActive ? player.cameraRig.worldCamera : null;
            return camera != null && Game.worldReady && Game.world != null && Game.session != null && Game.session.state == SessionState.InGame;
        }

        void LateUpdate()
        {
            Step();
            Hush();
        }

        void Step()
        {
            if (VultoScene.isPlaying) return;
            if (mode == Mode.Idle && Time.unscaledTime < nextTick) return;
            nextTick = Time.unscaledTime + (warmed ? 1f : 0.1f);
            if (!warmed) Warm();
            if (!Present(out PlayerAgent player, out Camera camera))
            {
                if (mode != Mode.Idle)
                {
                    Interrupted();
                    Drop();
                }
                return;
            }
            today = Game.world.day.Value;
            if (mode == Mode.Idle)
            {
                Tick();
                return;
            }
            viewer.Refresh(player, camera, Time.deltaTime);
            switch (mode)
            {
                case Mode.Seek:
                    Seek();
                    break;
                case Mode.Armed:
                    Await();
                    break;
                default:
                    Act();
                    break;
            }
        }

        void Warm()
        {
            PlayerAgent player = Game.localPlayer;
            Camera view = player != null && player.cameraRig != null && player.cameraRig.isActive ? player.cameraRig.worldCamera : null;
            if (view == null || !Game.worldReady || !lens.Open())
            {
                warmed = Game.localPlayer != null && Game.worldReady && !lens.isAlive;
                return;
            }
            if (warmup == null) warmup = Resources.LoadAsync<VultoActor>("Vulto");
            if (!warmup.isDone || !Rehearse()) return;
            warmed = true;
            Vector3 spot = view.transform.position - view.transform.forward * 5f + Vector3.up * 30f;
            VultoActor sample = VultoActor.Create(spot, 0f);
            if (sample == null) return;
            sample.drizzle = true;
            sample.gazePoint = view.transform.position;
            sample.Show(true);
            body.Clear();
            body.Add(spot);
            lens.Drop(lens.Ask(view, spot + Vector3.up, body, 0, 1, 0f, sample, 90f));
            sample.Show(false);
            sample.Dismiss();
            spots.Learn();
        }

        bool Rehearse()
        {
            if (parts == null)
            {
                parts = new List<System.RuntimeMethodHandle>(512);
                foreach (System.Type type in new[] { typeof(VultoDirector), typeof(VultoSpots), typeof(VultoSpot), typeof(VultoViewer), typeof(VultoEye), typeof(VultoActor), typeof(VultoDark), typeof(VultoMemory), typeof(VultoScene), typeof(VultoStage), typeof(VultoShards), typeof(VultoSceneSound) })
                {
                    Collect(type);
                    foreach (System.Type inner in type.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic)) Collect(inner);
                }
            }
            double begun = Time.realtimeSinceStartupAsDouble;
            while (parts.Count > 0 && Time.realtimeSinceStartupAsDouble - begun < rehearseSeconds)
            {
                parts[parts.Count - 1].GetFunctionPointer();
                parts.RemoveAt(parts.Count - 1);
            }
            return parts.Count == 0;
        }

        void Collect(System.Type type)
        {
            if (type.ContainsGenericParameters) return;
            foreach (ConstructorInfo maker in type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)) parts.Add(maker.MethodHandle);
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            {
                if (!method.IsAbstract && !method.ContainsGenericParameters) parts.Add(method.MethodHandle);
            }
        }

        void Tick()
        {
            if (World() == 0) return;
            VultoMemory.AddPlay(warmed ? 1.0 : 0.1);
            saveClock += 1f;
            if (saveClock > 240f)
            {
                saveClock = 0f;
                VultoMemory.Save();
            }
            if (!orderOpen)
            {
                int day = Game.world.day.Value;
                if (hurried || SaveFolders.isAutopilot && !rehearsed || Game.world.daysUntilBoss == 0 || !VultoMemory.IsDue(world, day)) return;
                if (delayDay != day)
                {
                    delayDay = day;
                    delayUntil = Time.time + Between(15f, 400f);
                }
                if (Time.time < delayUntil) return;
            }
            natural = !orderOpen;
            Begin();
        }

        void Begin()
        {
            if (!lens.Open()) return;
            if (warmup == null) warmup = Resources.LoadAsync<VultoActor>("Vulto");
            mode = Mode.Seek;
            search = null;
            seekSeconds = 0f;
            nextTry = 0f;
            nextCalm = 0f;
            calm = false;
        }

        void Calm(bool stop)
        {
            if (!stop) return;
            Drop();
        }

        void Drop()
        {
            if (search != null) spots.Stop();
            search = null;
            Release();
            mode = Mode.Idle;
        }

        void Seek()
        {
            float dt = Time.deltaTime;
            seekSeconds += dt;
            VultoMemory.AddPlay(dt);
            if (orderOpen && Time.time > orderUntil)
            {
                Settle(VultoState.GaveUp);
                Drop();
                return;
            }
            if (natural && orderOpen)
            {
                natural = false;
                nextTry = 0f;
            }
            if (!natural && !orderOpen || natural && Game.world.daysUntilBoss == 0)
            {
                Drop();
                return;
            }
            if (Time.time >= nextCalm)
            {
                nextCalm = Time.time + 0.25f;
                calm = IsCalm();
                if (natural && !VultoMemory.IsDue(world, Game.world.day.Value))
                {
                    Drop();
                    return;
                }
            }
            if (!calm || !warmup.isDone)
            {
                if (search != null) spots.Stop();
                search = null;
                return;
            }
            if (search == null)
            {
                if (Time.time < nextTry) return;
                searching = NextKind();
                if (searching == VultoKind.Break)
                {
                    Lurk();
                    return;
                }
                if (!Feasible(searching)) return;
                spots.focus = natural && VultoMemory.sightings >= 2 && VultoMemory.Grave(world, out Vector3 grave) ? grave : (Vector3?)null;
                spots.rest = natural ? 0.1f : 0.02f;
                spots.bare = !viewer.scoped;
                spots.homes = !natural || VultoMemory.sightings >= 2;
                search = spots.Search(searching);
            }
            double begun = Time.realtimeSinceStartupAsDouble;
            bool alive = true;
            while (alive && Time.realtimeSinceStartupAsDouble - begun < (natural ? sliceSeconds : orderSlice))
            {
                alive = search.MoveNext();
                if (spots.waiting) break;
            }
            if (alive) return;
            search = null;
            nextTry = Time.time + (natural ? 0.2f : 0.05f);
            if (!spots.success) return;
            if (Shown(spots.found)) Arm();
            else if (natural) nextTry = Time.time + 3f;
        }

        VultoKind NextKind()
        {
            turnIndex++;
            if (!natural && orderKind != VultoKind.Any) return orderKind;
            if (!natural && turnIndex % 2 == 0 && Feasible(VultoKind.Scope) && seekSeconds > Wait(VultoKind.Scope)) return VultoKind.Scope;
            int seen = VultoMemory.sightings;
            VultoKind[] liked = seen == 0 ? farKinds : seen == 1 ? middleKinds : seen == 2 ? nearKinds : everyKind;
            bool wide = !natural || seekSeconds > favouriteSeconds || turnIndex % 5 == 0 && Weather.kind == WeatherKind.Storm;
            VultoKind[] pool = wide ? everyKind : liked;
            for (int i = 0; i < pool.Length; i++)
            {
                VultoKind kind = pool[(turnIndex + i) % pool.Length];
                if (natural && kind == VultoMemory.lastKind || !Feasible(kind) || seekSeconds < Wait(kind)) continue;
                return kind;
            }
            return VultoKind.Any;
        }

        float Wait(VultoKind kind)
        {
            int age = VultoMemory.AgeOf(kind);
            float wait = Mathf.Max(0, 3 - age) * restSeconds;
            if (kind == VultoKind.Glimpse || kind == VultoKind.Ridge) wait += easyWait;
            if (kind == VultoKind.Scope && !viewer.scoped) wait = rareSeconds + Mathf.Max(0, 2 - age) * easyWait;
            return natural ? wait * patience : wait;
        }

        bool Feasible(VultoKind kind)
        {
            if (IsFar(kind) && IsNight()) return false;
            switch (kind)
            {
                case VultoKind.Any: return false;
                case VultoKind.Scope: return viewer.scoped ? viewer.zoom > 3.9f : Bare();
                case VultoKind.Lightning: return Weather.kind == WeatherKind.Storm && WeatherLook.thick > 0.3f && !Game.terrain.IsInsideCave(viewer.eye);
                case VultoKind.Ridge: return Veil() < 0.5f && !Game.terrain.IsInsideCave(viewer.eye);
                case VultoKind.Balcony: return Veil() < 0.75f;
                case VultoKind.Glimpse: return viewer.zoom < 1.5f && !Game.terrain.IsInsideCave(viewer.eye);
                default: return viewer.zoom < 3.9f;
            }
        }

        bool Bare() => (plain || natural || orderKind == VultoKind.Any) && viewer.zoom < 1.5f && Veil() < 0.4f && !Game.terrain.IsInsideCave(viewer.eye);

        static float Veil() => Weather.kind == WeatherKind.Blizzard || Weather.kind == WeatherKind.Sandstorm || Weather.kind == WeatherKind.Fog ? Weather.intensity01 : 0f;

        internal string mood { get; private set; } = string.Empty;

        internal bool IsCalm()
        {
            mood = Unrest();
            return mood.Length == 0;
        }

        string Unrest()
        {
            PlayerAgent player = viewer.agent;
            if (player == null || !player.isAlive || !player.isIdentified || UiFocus.gameplayBlocked) return "tela";
            if (Game.ui != null && Game.ui.loading != null && Game.ui.loading.isOpen) return "carregando";
            float now = Time.time;
            if (!hurried && (entered < 0f || now - entered < (natural ? entryQuiet : orderQuiet))) return "entrada";
            if (now - lastHurt < fightQuiet || now - lastHit < fightQuiet || now - lastShot < 4f) return "luta";
            PlayerMotor motor = player.motor;
            if (motor == null || motor.respawnPending || motor.isTossed || motor.isGliding || motor.isDiving) return "corpo";
            Vector3 feet = player.transform.position;
            if (player.seat != null && player.seat.isSeated && player.seat.vehicle.speed > 8f) return "veiculo";
            if (viewer.drift.sqrMagnitude > 14f * 14f) return "pressa";
            if (Tornado.isLive && (Tornado.foot - feet).sqrMagnitude < 420f * 420f) return "tornado";
            if (Volcano.isAngry && Volcano.Distance(feet) < 520f) return "vulcao";
            IReadOnlyList<BossBase> bosses = BossBase.all;
            for (int i = 0; i < bosses.Count; i++)
            {
                if (bosses[i] != null && bosses[i].isAlive && (bosses[i].transform.position - feet).sqrMagnitude < 260f * 260f) return "chefe";
            }
            if (Game.enemies == null) return string.Empty;
            IReadOnlyList<Enemy> active = Game.enemies.active;
            for (int i = 0; i < active.Count; i++)
            {
                Enemy enemy = active[i];
                if (enemy == null || !enemy.isAlive) continue;
                float distance = (enemy.transform.position - feet).sqrMagnitude;
                if (distance < 13f * 13f) return "perto";
                if (distance < 60f * 60f && (enemy.target == player || distance < 32f * 32f && (enemy.state == EnemyAnim.Windup || enemy.state == EnemyAnim.Attack))) return "cacado";
            }
            return string.Empty;
        }
    }
}
