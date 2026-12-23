using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    public partial class WeatherView : MonoBehaviour
    {
        static readonly int amountId = Shader.PropertyToID("_Amount");
        static readonly int travelId = Shader.PropertyToID("_WxTravel");
        static readonly int windId = Shader.PropertyToID("_WxWind");
        static readonly int wetId = Shader.PropertyToID("_WxWet");
        static readonly int driftId = Shader.PropertyToID("_WxDrift");
        static readonly int lensId = Shader.PropertyToID("_WxLens");
        static readonly int noiseId = Shader.PropertyToID("_WxNoise");
        static readonly int puffsId = Shader.PropertyToID("_WxPuffs");
        static readonly int growId = Shader.PropertyToID("_Grow");
        static readonly int lowTintId = Shader.PropertyToID("_LowTint");
        static readonly int highTintId = Shader.PropertyToID("_HighTint");

        public MeshRenderer rain;
        public MeshRenderer rainFar;
        public MeshRenderer snow;
        public MeshRenderer snowFar;
        public MeshRenderer sand;
        public MeshRenderer sandFar;
        public MeshRenderer splash;
        public MeshRenderer surface;
        public MeshRenderer sky;
        public MeshRenderer air;
        public MeshRenderer wall;
        public Volume volume;
        public Material heightMaterial;
        public Texture2D noise;
        public Texture2D puffs;
        public float flurries = 0.1f;
        public float motes = 0.05f;
        public float sandWallHeight = 170f;
        public float snowWallHeight = 150f;

        const int cabinLimit = 4;
        static readonly int cabinsId = Shader.PropertyToID("_WxCabins");
        static readonly int cabinCountId = Shader.PropertyToID("_WxCabinCount");

        const int bodyLimit = 24;
        const float bodyReach = 60f;
        static readonly int bodiesId = Shader.PropertyToID("_WxBodies");
        static readonly int bodyCountId = Shader.PropertyToID("_WxBodyCount");

        readonly Vector4[] bodies = new Vector4[bodyLimit];
        readonly float[] bodyRanks = new float[bodyLimit];
        int bodyCount;
        readonly Matrix4x4[] cabins = new Matrix4x4[cabinLimit];
        readonly float[] cabinRanks = new float[cabinLimit];
        readonly Dictionary<MeshRenderer, Material> materials = new Dictionary<MeshRenderer, Material>();
        WeatherSystem system;
        WeatherRoof roof;
        ColorAdjustments grading;
        WhiteBalance balance;
        Vector3 travel;
        float fallen;
        float arrive;
        float frost;
        Transform eye;
        bool ready;

        public WeatherRoof roofs => roof;
        public bool isShowing => ready;

        public void Begin(WeatherSystem owner)
        {
            system = owner;
            transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var everywhere = new Bounds(Vector3.zero, Vector3.one * 24000f);
            foreach (MeshRenderer target in new[] { rain, rainFar, snow, snowFar, sand, sandFar, splash, surface, sky, air, wall })
            {
                if (target == null) continue;
                materials[target] = target.material;
                if (target != wall) target.localBounds = everywhere;
                target.enabled = false;
            }
            Shader.SetGlobalTexture(noiseId, noise);
            Shader.SetGlobalTexture(puffsId, puffs);
            roof = new WeatherRoof(heightMaterial);
            if (volume != null && volume.profile != null)
            {
                volume.profile.TryGet(out grading);
                volume.profile.TryGet(out balance);
                volume.weight = 0f;
            }
            ready = true;
        }

        void OnDestroy()
        {
            if (roof != null) roof.Release();
            if (volume != null && volume.HasInstantiatedProfile()) Destroy(volume.profile);
            foreach (Material material in materials.Values) Destroy(material);
            materials.Clear();
            WeatherLook.Clear();
            Shader.SetGlobalVector(wetId, Vector4.zero);
            Shader.SetGlobalVector(driftId, Vector4.zero);
            Shader.SetGlobalVector(lensId, Vector4.zero);
            Shader.SetGlobalFloat(cabinCountId, 0f);
            Shader.SetGlobalFloat(bodyCountId, 0f);
        }

        public Material Find(string layer)
        {
            foreach (KeyValuePair<MeshRenderer, Material> pair in materials)
            {
                if (pair.Key != null && pair.Key.name == layer) return pair.Value;
            }
            return null;
        }

        static Camera View()
        {
            PlayerAgent player = Game.localPlayer;
            return player != null && player.cameraRig != null && player.cameraRig.worldCamera != null ? player.cameraRig.worldCamera : null;
        }

        static float Reach() => Game.terrain != null ? Game.terrain.boundaryRadius + 170f : 800f;

        public void Sense(float dt)
        {
            Camera view = View();
            eye = view != null ? view.transform : null;
            WeatherNow now = system.now.Value;
            float age = system.age;
            bool live = system.isLive;
            Vector3 position = eye != null ? eye.position : Vector3.zero;
            float shape = live ? WeatherPlan.Intensity(age, now.duration) : 0f;
            float coverage = live ? WeatherPlan.Cover(age, now.duration) : 0f;
            arrive = 1f;
            if (live && WeatherPlan.Of(now.kind).sweeps)
            {
                float passed = WeatherPlan.Front(age, Reach()) - Vector3.Dot(position, now.direction);
                arrive = WeatherPlan.Smooth((passed + 80f) / 135f);
                shape = arrive * (1f - WeatherPlan.Smooth((age - now.duration) / WeatherPlan.ease));
                coverage = Mathf.Max(WeatherPlan.Smooth((passed + 190f) / 200f), coverage * 0.3f) * (1f - WeatherPlan.Smooth((age - now.duration - 6f) / 30f));
            }
            if (now.kind == WeatherKind.Heat && Game.dayNight != null)
            {
                float sunny = 1f - Mathf.Clamp01(Game.dayNight.nightBlend * 2f);
                shape *= sunny;
                coverage *= sunny;
            }
            WeatherLook.eye = position;
            WeatherLook.rainbow = Rainbow(now, age);
            WeatherLook.kind = live ? now.kind : WeatherKind.Clear;
            WeatherLook.thick = shape * Mathf.Lerp(0.35f, 1f, system.strength);
            WeatherLook.cover = coverage * Mathf.Lerp(0.6f, 1f, system.strength);
            SenseLightning(now, age, position);
        }

        static float Rainbow(WeatherNow now, float age)
        {
            if (now.kind != WeatherKind.Rain && now.kind != WeatherKind.Storm) return 0f;
            float after = age - now.duration;
            if (after < 0f || after > 125f || now.duration < WeatherPlan.rise + WeatherPlan.swell || Game.dayNight == null) return 0f;
            return WeatherPlan.Smooth((after - 5f) / 20f) * (1f - WeatherPlan.Smooth((after - 85f) / 40f)) * (1f - Mathf.Clamp01(Game.dayNight.nightBlend * 5f));
        }

        void LateUpdate()
        {
            if (!ready || system == null) return;
            TickLightning();
            float dt = Time.deltaTime;
            TerrainGenerator terrain = Game.terrain;
            bool shown = eye != null && terrain != null && terrain.isGenerated && Game.world != null;
            if (!shown)
            {
                HideAll();
                return;
            }
            Vector3 position = eye.position;
            WeatherNow now = system.now.Value;
            float age = system.age;
            WeatherKind kind = WeatherLook.kind;
            float thick = WeatherLook.thick;
            Vector3 wind = Weather.windShare > 0.001f ? Vector3.Lerp(FireWind.now, Weather.wind, Weather.windShare) : FireWind.now;
            travel += wind * dt;
            fallen += dt;
            Shader.SetGlobalVector(travelId, new Vector4(travel.x, fallen, travel.z, terrain.seaLevel));
            Shader.SetGlobalVector(windId, new Vector4(wind.x, 0f, wind.z, wind.magnitude));
            bool dry = position.y > terrain.seaLevel - 0.1f || WaterSurface.map == null;
            float scale = GraphicsOptions.effectScale;
            bool tundra = terrain.biome == Biome.Tundra;
            bool desert = terrain.biome == Biome.Desert;
            bool wet = kind == WeatherKind.Rain || kind == WeatherKind.Storm;
            float rainy = wet && dry ? thick * (kind == WeatherKind.Storm ? 1f : 0.55f) : 0f;
            float snowy = !dry ? 0f : kind == WeatherKind.Blizzard ? thick : kind == WeatherKind.Snow ? thick * 0.75f : 0f;
            if (tundra && dry && !wet) snowy = Mathf.Max(snowy, flurries);
            float sandy = !dry ? 0f : kind == WeatherKind.Sandstorm ? thick : desert ? motes * (1f - (Game.dayNight != null ? Game.dayNight.nightBlend : 0f)) : 0f;
            float gale = kind == WeatherKind.Tornado ? Tornado.Grip(position) : 0f;
            if (kind == WeatherKind.Tornado && dry)
            {
                if (tundra) snowy = Mathf.Max(snowy, thick * Mathf.Lerp(0.3f, 0.95f, gale));
                else if (desert) sandy = Mathf.Max(sandy, thick * Mathf.Lerp(0.22f, 0.95f, gale));
                else rainy = thick * Mathf.Lerp(0.22f, 0.7f, gale);
            }
            Drive(rain, rainy * scale);
            Drive(rainFar, rainy * scale);
            Drive(splash, rainy * scale);
            Drive(snow, snowy * scale);
            Drive(snowFar, snowy * scale);
            Drive(sand, sandy * scale);
            Drive(sandFar, kind == WeatherKind.Sandstorm || gale > 0.05f ? sandy * scale : 0f);
            float strength = Mathf.Lerp(0.5f, 1f, now.strength);
            bool past = age >= 0f && now.kind != WeatherKind.Clear;
            float wetness = past && (now.kind == WeatherKind.Rain || now.kind == WeatherKind.Storm) ? WeatherPlan.Wetness(age, now.duration) * strength : 0f;
            float drifts = past ? WeatherPlan.Drifts(age, now.duration) * strength * Mathf.Max(arrive, system.isLive ? 0f : 1f) : 0f;
            float snowCover = now.kind == WeatherKind.Blizzard ? drifts : now.kind == WeatherKind.Snow ? drifts * 0.85f : 0f;
            float sandCover = now.kind == WeatherKind.Sandstorm ? drifts : 0f;
            Shader.SetGlobalVector(wetId, new Vector4(wetness, rainy, snowCover, sandCover));
            float blowing = kind == WeatherKind.Blizzard || kind == WeatherKind.Sandstorm ? thick : kind == WeatherKind.Snow ? thick * 0.25f : kind == WeatherKind.Tornado && !tundra && !desert ? 0f : gale;
            Vector3 heading = now.direction;
            Shader.SetGlobalVector(driftId, new Vector4(blowing, kind == WeatherKind.Sandstorm || kind == WeatherKind.Tornado && desert ? 1f : 0f, heading.x, heading.z));
            float heat = kind == WeatherKind.Heat ? thick : 0f;
            Toggle(surface, dry && (wetness > 0.004f || snowCover > 0.004f || sandCover > 0.004f || blowing > 0.01f || heat > 0.01f));
            float chill = kind == WeatherKind.Blizzard ? thick * Weather.exposure01 : 0f;
            frost = Mathf.MoveTowards(frost, chill, dt * (chill > frost ? 0.12f : 0.3f));
            Shader.SetGlobalVector(lensId, new Vector4(frost, kind == WeatherKind.Sandstorm ? thick * Weather.exposure01 : gale * Weather.exposure01, scale, 0f));
            bool clouded = WeatherLook.cover > 0.003f || thick > 0.003f;
            Toggle(sky, (clouded || WeatherLook.rainbow > 0.003f) && dry);
            Toggle(air, dry && clouded && kind != WeatherKind.Heat);
            Raise(now, age);
            Tone(kind, Mathf.Max(WeatherLook.cover * 0.6f, thick));
            bool needed = rainy > 0f || snowy > 0f || sandy > 0f || clouded || wetness > 0f || drifts > 0f;
            if (!needed) return;
            roof.Tick(position, eye.forward, dt);
            FindCabins(position);
            FindBodies(position, snowCover > 0.004f || sandCover > 0.004f);
        }

        void FindBodies(Vector3 position, bool dusted)
        {
            bodyCount = 0;
            if (dusted)
            {
                IReadOnlyList<BossBase> bosses = BossBase.all;
                for (int i = 0; i < bosses.Count; i++)
                {
                    if (bosses[i] != null) AddBody(bosses[i].transform.position, bosses[i].radius * 1.35f, position);
                }
                for (int i = 0; i < Game.players.Count; i++)
                {
                    PlayerAgent player = Game.players[i];
                    if (player != null) AddBody(player.transform, 0.62f, position);
                }
                IReadOnlyList<Enemy> enemies = Game.enemies != null ? Game.enemies.active : null;
                for (int i = 0; enemies != null && i < enemies.Count; i++)
                {
                    if (enemies[i] != null) AddBody(enemies[i].transform, Mathf.Max(0.55f, enemies[i].radius * 1.2f), position);
                }
            }
            Shader.SetGlobalFloat(bodyCountId, bodyCount);
            if (bodyCount > 0) Shader.SetGlobalVectorArray(bodiesId, bodies);
        }

        int Farthest(float rank)
        {
            int slot = -1;
            for (int k = 0; k < bodyLimit; k++)
            {
                if (bodyRanks[k] <= rank) continue;
                rank = bodyRanks[k];
                slot = k;
            }
            return slot;
        }

        void AddBody(Transform body, float reach, Vector3 position)
        {
            Vector3 feet = body.position;
            if ((feet - position).sqrMagnitude > bodyReach * bodyReach) return;
            AddBody(feet, reach, position);
            AddBody(feet + body.forward * (reach * 0.8f), reach, position);
        }

        void AddBody(Vector3 feet, float reach, Vector3 position)
        {
            float rank = (feet - position).sqrMagnitude;
            if (rank > bodyReach * bodyReach) return;
            int slot = bodyCount < bodyLimit ? bodyCount++ : Farthest(rank);
            if (slot < 0) return;
            bodyRanks[slot] = rank;
            bodies[slot] = new Vector4(feet.x, feet.y, feet.z, reach);
        }

        void FindCabins(Vector3 position)
        {
            int count = 0;
            IReadOnlyList<Vehicle> vehicles = Vehicle.all;
            for (int i = 0; i < vehicles.Count; i++)
            {
                Vehicle vehicle = vehicles[i];
                if (vehicle == null) continue;
                float rank = (vehicle.transform.position - position).sqrMagnitude;
                if (rank > 1600f) continue;
                int slot = count < cabinLimit ? count++ : -1;
                for (int k = 0; k < cabinLimit && slot < 0; k++)
                {
                    if (cabinRanks[k] > rank) slot = k;
                }
                if (slot < 0) continue;
                cabinRanks[slot] = rank;
                Vector3 half = vehicle.shape.extents - new Vector3(0.12f, 0.14f, 0.2f);
                cabins[slot] = Matrix4x4.Scale(new Vector3(1f / Mathf.Max(0.1f, half.x), 1f / Mathf.Max(0.1f, half.y), 1f / Mathf.Max(0.1f, half.z))) * Matrix4x4.Translate(-vehicle.shape.center) * vehicle.transform.worldToLocalMatrix;
            }
            Shader.SetGlobalFloat(cabinCountId, count);
            if (count > 0) Shader.SetGlobalMatrixArray(cabinsId, cabins);
        }

        void Drive(MeshRenderer target, float amount)
        {
            if (target == null) return;
            bool visible = amount > 0.004f;
            if (target.enabled != visible) target.enabled = visible;
            if (visible) materials[target].SetFloat(amountId, amount);
        }

        static void Toggle(MeshRenderer target, bool visible)
        {
            if (target != null && target.enabled != visible) target.enabled = visible;
        }

        void HideAll()
        {
            foreach (MeshRenderer target in materials.Keys) Toggle(target, false);
            if (volume != null) volume.weight = 0f;
        }

        void Raise(WeatherNow now, float age)
        {
            WeatherTraits traits = WeatherPlan.Of(now.kind);
            bool rolling = system.isLive && traits.sweeps && age < WeatherPlan.sweepStart + WeatherPlan.sweepSeconds + 4f;
            Toggle(wall, rolling);
            if (!rolling || wall == null) return;
            float reach = Reach();
            Vector3 direction = now.direction;
            Transform place = wall.transform;
            place.position = direction * WeatherPlan.Front(age, reach) + Vector3.up * (Game.terrain.seaLevel - 6f);
            place.rotation = Quaternion.LookRotation(direction);
            float height = now.kind == WeatherKind.Blizzard ? snowWallHeight : sandWallHeight;
            place.localScale = new Vector3(reach * 2f + 1500f, height, 1f);
            Material material = materials[wall];
            material.SetFloat(growId, WeatherPlan.Smooth(age / 7f) * (1f - WeatherPlan.Smooth((age - WeatherPlan.sweepStart - WeatherPlan.sweepSeconds + 3f) / 6f)));
            WeatherLook.Tone tone = WeatherLook.ToneOf(now.kind);
            material.SetColor(lowTintId, Color.Lerp(tone.high, tone.low, 0.3f));
            material.SetColor(highTintId, Color.Lerp(tone.low, Color.white, 0.26f));
        }

        void Tone(WeatherKind kind, float share)
        {
            if (volume == null) return;
            volume.weight = share;
            if (share <= 0f) return;
            WeatherLook.Tone tone = WeatherLook.ToneOf(kind);
            if (grading != null)
            {
                grading.postExposure.value = tone.exposure;
                grading.contrast.value = tone.contrast;
                grading.saturation.value = tone.saturation;
            }
            if (balance != null) balance.temperature.value = tone.temperature;
        }
    }
}
