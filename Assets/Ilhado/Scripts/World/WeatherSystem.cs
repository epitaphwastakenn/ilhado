using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [DefaultExecutionOrder(-160)]
    [NoAutoStaticsCleanup]
    public partial class WeatherSystem : NetworkBehaviour
    {
        sealed class Shelter
        {
            public ulong client;
            public float next;
            public float exposure = 1f;
            public bool open = true;
        }

        const float roofReach = 60f;
        const float senseInterval = 0.5f;
        const float hearthReach = 6f;

        public float gapMin = 240f;
        public float gapMax = 600f;
        public float durationMin = 140f;
        public float durationMax = 220f;
        public float bossStrength = 0.6f;

        [NonSerialized] public NetworkVariable<WeatherNow> now = new NetworkVariable<WeatherNow>();

        readonly List<Shelter> shelters = new List<Shelter>();
        readonly List<StructurePiece> nearby = new List<StructurePiece>();
        readonly List<Vector3> hearths = new List<Vector3>();
        readonly Shelter own = new Shelter();
        static readonly List<BurnPlant> crowns = new List<BurnPlant>();
        double nextAt = -1.0;
        double announced = -1.0;
        float shownStrength;
        WeatherKind last;
        bool restored;
        bool subscribed;
        bool hearthsKnown;
        WeatherView view;
        GameObject whirl;
        GameObject mountain;

        public static WeatherSystem instance { get; private set; }
        public static event Action<WeatherKind> begun;

        public double clock => IsSpawned && NetworkManager != null ? NetworkManager.ServerTime.Time : 0.0;
        public float age => (float)(clock - now.Value.start);
        public float strength => shownStrength;
        public double nextEventAt => nextAt;
        public bool isLive => IsSpawned && now.Value.kind != WeatherKind.Clear && age >= 0f && !WeatherPlan.Over(age, now.Value.duration);
        public WeatherView look => view;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            instance = null;
            begun = null;
            crowns.Clear();
        }

        public override void OnNetworkSpawn()
        {
            instance = this;
            shownStrength = now.Value.strength;
            GameEvents.worldReady += OnWorldReady;
            if (IsServer && Game.save != null)
            {
                Game.save.capturing += OnCapturing;
                subscribed = true;
            }
            if (Game.worldReady) OnWorldReady();
        }

        public override void OnNetworkDespawn()
        {
            GameEvents.worldReady -= OnWorldReady;
            if (subscribed && Game.save != null) Game.save.capturing -= OnCapturing;
            subscribed = false;
            if (instance == this)
            {
                instance = null;
                Weather.Clear();
                Tornado.Clear();
                Volcano.Clear();
                WeatherLook.Clear();
            }
            shelters.Clear();
            hearths.Clear();
            hearthsKnown = false;
            bolts.Clear();
            if (view != null) Destroy(view.gameObject);
            view = null;
            if (whirl != null) Destroy(whirl);
            whirl = null;
            if (mountain != null) Destroy(mountain);
            mountain = null;
        }

        void OnWorldReady()
        {
            hearthsKnown = false;
            if (!CombatLibrary.canRender || view != null) return;
            WeatherLibrary library = WeatherLibrary.instance;
            if (library == null || library.view == null) return;
            view = Instantiate(library.view).GetComponent<WeatherView>();
            view.Begin(this);
            if (library.tornado != null && whirl == null) whirl = Instantiate(library.tornado);
            VolcanoLibrary volcano = VolcanoLibrary.instance;
            if (volcano != null && volcano.view != null && mountain == null && canErupt) mountain = Instantiate(volcano.view);
        }

        void Update()
        {
            if (!IsSpawned) return;
            float dt = Time.deltaTime;
            double time = clock;
            if (IsServer) Direct(time);
            Apply(dt);
            TickTornado(dt);
            TickVolcano(dt);
            if (IsServer)
            {
                TrackShelter(dt);
                ServeLightning(time);
            }
            SenseLocal(dt);
            Announce();
            if (view != null) view.Sense(dt);
        }

        void Direct(double time)
        {
            WorldState world = Game.world;
            if (world == null || !world.contentReady) return;
            if (!restored)
            {
                WorldSave saved = Game.save != null ? Game.save.current : null;
                ServerRestore(saved != null ? saved.weatherState : null, saved == null || saved.playSeconds < 60f);
            }
            WeatherNow current = now.Value;
            if (current.kind != WeatherKind.Clear && !WeatherPlan.Over(age, current.duration))
            {
                if (current.strength > bossStrength && BossAlive())
                {
                    current.strength = bossStrength;
                    now.Value = current;
                }
                return;
            }
            if (nextAt < 0.0) nextAt = time + Random.Range(gapMin, gapMax);
            if (time < nextAt || !AnyoneHome()) return;
            WeatherKind kind = TakePlan();
            float duration = Random.Range(durationMin, durationMax);
            if (kind == WeatherKind.Tornado) duration = Random.Range(170f, 215f);
            if (kind == WeatherKind.Eruption) duration = Random.Range(VolcanoPlan.shortest, VolcanoPlan.longest);
            if (kind == WeatherKind.Heat) duration = Mathf.Min(duration, Mathf.Max(100f, world.timeUntilPhaseChange - 30f));
            ServerBegin(kind, WeatherPlan.Of(kind).severe ? Random.Range(0.8f, 1f) : Random.Range(0.7f, 1f), duration, Random.Range(0f, 360f));
        }

        static bool AnyoneHome()
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                if (Game.players[i] != null && Game.players[i].isAlive) return true;
            }
            return false;
        }

        static bool BossAlive()
        {
            IReadOnlyList<BossBase> bosses = BossBase.all;
            for (int i = 0; i < bosses.Count; i++)
            {
                if (bosses[i] != null && bosses[i].IsSpawned && bosses[i].isAlive) return true;
            }
            return false;
        }

        public void ServerBegin(WeatherKind kind, float power, float duration, float heading)
        {
            if (Game.terrain != null && Game.terrain.hasCeiling && kind != WeatherKind.Clear && kind != WeatherKind.Fog) kind = WeatherKind.Fog;
            if (!IsServer || !IsSpawned || kind == WeatherKind.Eruption && !canErupt) return;
            restored = true;
            if (kind == WeatherKind.Clear)
            {
                ServerEnd();
                return;
            }
            if (BossAlive()) power = Mathf.Min(power, bossStrength);
            last = kind;
            double start = clock;
            if (kind == WeatherKind.Eruption) mined.Value = 0;
            if (kind == WeatherKind.Tornado)
            {
                TornadoNow plan = PlanTornado(duration, out duration);
                plan.start = start;
                heading = Mathf.Atan2(plan[9].x - plan[1].x, plan[9].y - plan[1].y) * Mathf.Rad2Deg;
                route.Value = plan;
            }
            now.Value = new WeatherNow { kind = kind, start = start, duration = duration, strength = Mathf.Clamp01(power), heading = heading };
            nextAt = clock + duration + WeatherPlan.tail + Random.Range(gapMin, gapMax);
            nextBolt = 0.0;
        }

        public void ServerEnd()
        {
            if (!IsServer || !isLive) return;
            WeatherNow current = now.Value;
            if (age >= current.duration) return;
            current.duration = age;
            now.Value = current;
            nextAt = clock + WeatherPlan.tail + Random.Range(gapMin, gapMax);
        }

        void Apply(float dt)
        {
            WeatherNow current = now.Value;
            float seconds = age;
            bool live = isLive;
            shownStrength = live && seconds > 1f && Mathf.Abs(shownStrength - current.strength) > 0.001f ? Mathf.MoveTowards(shownStrength, current.strength, dt * 0.08f) : current.strength;
            float shape = live ? WeatherPlan.Intensity(seconds, current.duration) : 0f;
            float cover = live ? WeatherPlan.Cover(seconds, current.duration) : 0f;
            if (current.kind == WeatherKind.Heat && Game.dayNight != null) shape *= 1f - Mathf.Clamp01(Game.dayNight.nightBlend * 2f);
            float intensity = shape * shownStrength;
            WeatherTraits traits = WeatherPlan.Of(live ? current.kind : WeatherKind.Clear);
            Weather.kind = live ? current.kind : WeatherKind.Clear;
            Weather.intensity01 = intensity;
            Weather.visionScale = Mathf.Lerp(1f, traits.vision, intensity);
            Weather.noiseScale = Mathf.Lerp(1f, traits.noise, intensity);
            Weather.fireSpreadScale = Mathf.Lerp(1f, traits.fire, intensity);
            Weather.gripScale = Mathf.Lerp(1f, traits.grip, intensity);
            Weather.growthScale = Mathf.Lerp(1f, traits.growth, intensity);
            Weather.flightShake = traits.shake * intensity;
            Weather.gloom = traits.gloom * intensity;
            float gust = 0.82f + 0.36f * Mathf.PerlinNoise((float)(clock % 4096.0) * 0.23f, current.heading);
            Weather.wind = current.direction * (traits.wind * Mathf.Lerp(0.55f, 1f, current.strength) * gust);
            Weather.windShare = live ? Mathf.Max(cover * 0.6f, intensity) : 0f;
        }

        public static float SeaRage()
        {
            WeatherSystem system = instance;
            if (system == null || !system.isLive) return 0f;
            WeatherNow current = system.now.Value;
            float force = current.kind == WeatherKind.Storm || current.kind == WeatherKind.Tornado ? 1f : current.kind == WeatherKind.Blizzard ? 0.8f : current.kind == WeatherKind.Sandstorm ? 0.6f : current.kind == WeatherKind.Rain ? 0.3f : 0f;
            return force * WeatherPlan.Intensity(system.age, current.duration) * Mathf.Clamp01(current.strength);
        }

        void SenseLocal(float dt)
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || !player.IsSpawned)
            {
                Weather.exposure01 = 1f;
                Weather.strideScale = 1f;
                return;
            }
            Refresh(own, player, dt);
            Weather.exposure01 = own.exposure;
            bool swimming = player.motor != null && player.motor.isSwimming;
            Weather.strideScale = swimming ? 1f : Mathf.Lerp(1f, WeatherPlan.Of(Weather.kind).stride, Weather.intensity01 * own.exposure);
        }

        void Refresh(Shelter shelter, PlayerAgent player, float dt)
        {
            if (Time.time >= shelter.next)
            {
                shelter.next = Time.time + senseInterval;
                shelter.open = Exposed(player, Weather.kind);
            }
            shelter.exposure = Mathf.MoveTowards(shelter.exposure, shelter.open ? 1f : 0f, dt * 1.6f);
        }

        Shelter ShelterOf(PlayerAgent player)
        {
            for (int i = 0; i < shelters.Count; i++)
            {
                if (shelters[i].client == player.OwnerClientId) return shelters[i];
            }
            var fresh = new Shelter { client = player.OwnerClientId };
            shelters.Add(fresh);
            return fresh;
        }

        public static bool Covered(Vector3 head) => Physics.Raycast(head, Vector3.up, roofReach, Layers.groundMask, QueryTriggerInteraction.Ignore);

        public bool Exposed(PlayerAgent player, WeatherKind kind)
        {
            if (player.seat != null && player.seat.isLinked) return false;
            Vector3 feet = player.transform.position;
            Vector3 head = feet + Vector3.up * 1.6f;
            if (kind == WeatherKind.Tornado) return Tornado.Exposure(feet) > 0.5f;
            if (Covered(feet + Vector3.up * 0.7f)) return false;
            if (kind == WeatherKind.Heat) return !InWater(feet) && InSun(head);
            return kind != WeatherKind.Blizzard || !NearFire(feet);
        }

        static bool InWater(Vector3 feet)
        {
            TerrainGenerator terrain = Game.terrain;
            return terrain != null && terrain.isGenerated && feet.y < terrain.seaLevel - 0.35f && terrain.GetHeight(feet.x, feet.z) < terrain.seaLevel - 0.35f;
        }

        static bool InSun(Vector3 head)
        {
            DayNightCycle cycle = Game.dayNight;
            if (cycle == null || cycle.sun == null) return true;
            if (cycle.nightBlend > 0.45f) return false;
            Vector3 toSun = SunDirection(cycle);
            return !Physics.Raycast(head, toSun, 80f, Layers.groundMask, QueryTriggerInteraction.Ignore) && !UnderCrown(head, toSun);
        }

        static Vector3 SunDirection(DayNightCycle cycle) => WeatherLook.flash > 0.01f ? Vector3.up : -cycle.sun.transform.forward;

        static bool UnderCrown(Vector3 head, Vector3 toSun)
        {
            FireSystem fires = FireSystem.instance;
            if (fires == null || !fires.isReady) return false;
            fires.plants.Near(head, 16f, crowns);
            for (int i = 0; i < crowns.Count; i++)
            {
                BurnPlant plant = crowns[i];
                if (plant.height < 2.2f || plant.node == null || plant.node.isBurnt || plant.node.isDepleted) continue;
                Vector3 offset = plant.position + Vector3.up * (plant.height * 0.76f) - head;
                float along = Vector3.Dot(offset, toSun);
                float reach = plant.crown * 1.05f;
                if (along > 0f && offset.sqrMagnitude - along * along < reach * reach) return true;
            }
            return false;
        }

        bool NearFire(Vector3 feet)
        {
            if (!hearthsKnown) FindHearths();
            for (int i = 0; i < hearths.Count; i++)
            {
                if ((hearths[i] - feet).sqrMagnitude < hearthReach * hearthReach) return true;
            }
            if (Game.building == null) return false;
            Game.building.QueryNearby(feet, hearthReach, nearby);
            for (int i = 0; i < nearby.Count; i++)
            {
                StructurePiece piece = nearby[i];
                if ((piece.pieceId != "fogueira" && piece.pieceId != "braseiro") || Mathf.Abs(piece.transform.position.y - feet.y) > 3f) continue;
                if (!piece.TryGetComponent(out BaseLight flame) || flame.lit.Value) return true;
            }
            return false;
        }

        void FindHearths()
        {
            if (!Game.worldReady) return;
            hearthsKnown = true;
            hearths.Clear();
            foreach (PoiLamp lamp in FindObjectsByType<PoiLamp>())
            {
                if (lamp.flame != null && !lamp.nightOnly && lamp.name.StartsWith("Fogueira", StringComparison.Ordinal)) hearths.Add(lamp.transform.position);
            }
        }

        public static float HungerFor(PlayerAgent player)
        {
            WeatherSystem system = instance;
            if (system == null || !system.IsServer || player == null || Weather.intensity01 < 0.01f) return 1f;
            float worst = WeatherPlan.Of(Weather.kind).hunger;
            if (worst == 1f) return 1f;
            return Mathf.Lerp(1f, worst, Weather.intensity01 * system.ServerExposure(player));
        }

        public static float ThirstFor(PlayerAgent player)
        {
            WeatherSystem system = instance;
            if (system == null || !system.IsServer || player == null || Weather.intensity01 < 0.01f) return 1f;
            float worst = WeatherPlan.Of(Weather.kind).thirst;
            if (worst == 1f) return 1f;
            return Mathf.Lerp(1f, worst, Weather.intensity01 * system.ServerExposure(player));
        }

        float ServerExposure(PlayerAgent player) => ShelterOf(player).exposure;

        void TrackShelter(float dt)
        {
            if (Weather.intensity01 < 0.01f)
            {
                shelters.Clear();
                return;
            }
            WeatherTraits traits = WeatherPlan.Of(Weather.kind);
            if (traits.hunger == 1f && traits.thirst == 1f) return;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.IsSpawned && player.isAlive) Refresh(ShelterOf(player), player, dt);
            }
        }

        void Announce()
        {
            if (!isLive || now.Value.start == announced) return;
            announced = now.Value.start;
            begun?.Invoke(now.Value.kind);
            if (age > 8f || Game.localPlayer == null) return;
            WeatherTraits traits = WeatherPlan.Of(now.Value.kind);
            GameEvents.Notify(traits.warning, now.Value.kind == WeatherKind.Tornado || now.Value.kind == WeatherKind.Eruption ? UiTheme.bad : traits.severe ? UiTheme.accent : UiTheme.info);
            if (now.Value.kind == WeatherKind.Tornado || now.Value.kind == WeatherKind.Eruption) SoundAlarm();
        }

        void OnCapturing(WorldSave save)
        {
            if (!restored) return;
            WeatherNow current = now.Value;
            bool live = isLive;
            var state = new WeatherSave { last = (int)last, next = nextAt > 0.0 ? Mathf.Max(0f, (float)(nextAt - clock)) : -1f };
            if (live || Erupting(current))
            {
                state.kind = (int)current.kind;
                state.elapsed = age;
                state.duration = current.duration;
                state.strength = current.strength;
                state.heading = current.heading;
                if (current.kind == WeatherKind.Tornado) SaveRoute(state);
                if (current.kind == WeatherKind.Eruption) state.mined = mined.Value;
            }
            save.weatherState = JsonUtility.ToJson(state);
        }

        public void ServerRestore(string text, bool fresh)
        {
            if (!IsServer) return;
            restored = true;
            double time = clock;
            if (string.IsNullOrEmpty(text))
            {
                nextAt = time + (fresh ? Random.Range(230f, 380f) : Random.Range(120f, 260f));
                return;
            }
            WeatherSave state = null;
            try
            {
                state = JsonUtility.FromJson<WeatherSave>(text);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
            if (state == null || !float.IsFinite(state.elapsed) || !float.IsFinite(state.duration) || !float.IsFinite(state.next)) return;
            last = Known(state.last);
            nextAt = time + (state.next >= 0f ? Mathf.Clamp(state.next, 20f, gapMax + durationMax + WeatherPlan.tail) : Random.Range(gapMin, gapMax));
            WeatherKind kind = Known(state.kind);
            bool cooling = kind == WeatherKind.Eruption && state.elapsed < state.duration + VolcanoPlan.linger;
            if (kind == WeatherKind.Clear || WeatherPlan.Over(state.elapsed, state.duration) && !cooling) return;
            if (kind == WeatherKind.Eruption) mined.Value = state.mined;
            double start = time - Mathf.Max(0f, state.elapsed);
            if (kind == WeatherKind.Tornado)
            {
                if (!TryLoadRoute(state, out TornadoNow plan)) return;
                plan.start = start;
                route.Value = plan;
            }
            now.Value = new WeatherNow { kind = kind, start = start, duration = Mathf.Clamp(state.duration, 0f, 600f), strength = Mathf.Clamp01(state.strength), heading = float.IsFinite(state.heading) ? state.heading : 0f };
            shownStrength = now.Value.strength;
        }

        static WeatherKind Known(int value) => value > 0 && value <= (int)WeatherKind.Eruption ? (WeatherKind)value : WeatherKind.Clear;
    }
}
