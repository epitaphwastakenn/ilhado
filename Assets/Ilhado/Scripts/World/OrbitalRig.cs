using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class OrbitalRig : MonoBehaviour, IPoolable
    {
        static readonly int footId = Shader.PropertyToID("_Foot");
        static readonly int upId = Shader.PropertyToID("_Up");
        static readonly int spanId = Shader.PropertyToID("_Span");
        static readonly int radiiId = Shader.PropertyToID("_Radii");
        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int cloudId = Shader.PropertyToID("_Cloud");
        static readonly int coreColorId = Shader.PropertyToID("_CoreColor");
        static readonly int shellColorId = Shader.PropertyToID("_ShellColor");
        static readonly int innerColorId = Shader.PropertyToID("_InnerColor");
        static readonly int streakId = Shader.PropertyToID("_Streak");
        static readonly int reachId = Shader.PropertyToID("_Reach");
        static readonly int haloColorId = Shader.PropertyToID("_HaloColor");
        static readonly int circleId = Shader.PropertyToID("_Circle");
        static readonly int poolId = Shader.PropertyToID("_Pool");
        static readonly int crackId = Shader.PropertyToID("_Crack");
        static readonly int beamId = Shader.PropertyToID("_Beam");
        static readonly int waveId = Shader.PropertyToID("_Wave");
        static readonly int aimId = Shader.PropertyToID("_Aim");
        static readonly int seedId = Shader.PropertyToID("_Seed");
        static readonly int seaId = Shader.PropertyToID("_Sea");

        static readonly int shoveId = Shader.PropertyToID("_PlantShove");
        static readonly int shoveShapeId = Shader.PropertyToID("_PlantShoveShape");

        static readonly List<Vector3> points = new List<Vector3>(8192);
        static readonly List<Vector2> coordinates = new List<Vector2>(8192);
        static readonly List<int> indices = new List<int>(8192);

        public const float height = 3200f;
        const float trailSeconds = 3.6f;

        public Renderer beam;
        public Renderer pilot;
        public Renderer[] guides = new Renderer[0];
        public Renderer ground;
        public MeshFilter groundFilter;
        public Renderer bubble;
        public Renderer[] hoops = new Renderer[0];
        public Renderer[] pulses = new Renderer[0];
        public Transform mouth;
        public ParticleSystem[] charge = new ParticleSystem[0];
        public ParticleSystem[] rise = new ParticleSystem[0];
        public ParticleSystem[] blast = new ParticleSystem[0];
        public ParticleSystem[] boil = new ParticleSystem[0];
        public ParticleSystem[] wake = new ParticleSystem[0];
        public ParticleSystem[] dry = new ParticleSystem[0];
        public Light glow;
        public Light pillar;
        public OrbitalSky sky;
        public OrbitalVoice voice;
        public Vector4 beamRadii = new Vector4(1.45f, 3.7f, 15f, 62f);
        public float groundSize = 46f;
        public float glowPeak = 90f;
        public float pillarPeak = 1100f;
        public float emberPeak = 0.75f;
        public float beamSmokeLight = 170f;
        public float pulseRate = 0.95f;
        public Color coldLight = new Color(0.6f, 0.82f, 1f, 1f);
        public Color hotLight = new Color(1f, 0.5f, 0.2f, 1f);

        MaterialPropertyBlock block;
        MaterialPropertyBlock groundBlock;
        Mesh mesh;
        OrbitalData strike;
        float lastAge;
        bool charging;
        bool rising;
        bool blasted;
        bool boiling;
        bool waking;
        bool shoved;
        bool wet;
        float beamExtent = 1f;
        float guideExtent = 1f;
        float pilotExtent = 1f;
        ParticleSystem[] steady;
        float[] rates;

        void Awake()
        {
            beamExtent = Extent(beam, beamRadii.w);
            guideExtent = guides.Length > 0 ? Extent(guides[0], 0f) : 1f;
            pilotExtent = Extent(pilot, 26f);
            var list = new List<ParticleSystem>();
            list.AddRange(charge);
            list.AddRange(rise);
            list.AddRange(boil);
            steady = list.ToArray();
            rates = new float[steady.Length];
            for (int i = 0; i < steady.Length; i++) rates[i] = steady[i].emission.rateOverTimeMultiplier;
        }

        void Thin(float share)
        {
            for (int i = 0; i < steady.Length; i++)
            {
                ParticleSystem.EmissionModule emission = steady[i].emission;
                emission.rateOverTimeMultiplier = rates[i] * share;
            }
        }

        static float Extent(Renderer target, float least)
        {
            Material material = target != null ? target.sharedMaterial : null;
            return material == null ? 1f : Mathf.Max(least, material.GetVector(radiiId).w) * (1f + material.GetVector(reachId).y);
        }

        public void OnSpawned()
        {
            charging = false;
            rising = false;
            blasted = false;
            boiling = false;
            waking = false;
            shoved = false;
            lastAge = 0f;
            Hide();
        }

        public void OnDespawned()
        {
            Hide();
            Silence(charge);
            Silence(rise);
            Silence(blast);
            Silence(boil);
            Silence(wake);
            Shader.SetGlobalVector(shoveShapeId, Vector4.zero);
            if (voice != null) voice.Silence();
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }

        void Hide()
        {
            Show(beam, false);
            Show(pilot, false);
            for (int i = 0; i < guides.Length; i++) Show(guides[i], false);
            Show(ground, false);
            Show(bubble, false);
            for (int i = 0; i < hoops.Length; i++) Show(hoops[i], false);
            for (int i = 0; i < pulses.Length; i++) Show(pulses[i], false);
            if (glow != null) glow.enabled = false;
            if (pillar != null) pillar.enabled = false;
        }

        static void Show(Renderer target, bool visible)
        {
            if (target != null && target.enabled != visible) target.enabled = visible;
        }

        static void Silence(ParticleSystem[] list)
        {
            for (int i = 0; i < list.Length; i++) list[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        static void Fade(ParticleSystem[] list)
        {
            for (int i = 0; i < list.Length; i++) list[i].Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        void Play(ParticleSystem[] list)
        {
            for (int i = 0; i < list.Length; i++)
            {
                if (!wet || System.Array.IndexOf(dry, list[i]) < 0) list[i].Play(true);
            }
        }

        public void Begin(OrbitalData data, float age)
        {
            strike = data;
            lastAge = age;
            if (block == null) block = new MaterialPropertyBlock();
            if (groundBlock == null) groundBlock = new MaterialPropertyBlock();
            transform.SetPositionAndRotation(data.target, Quaternion.identity);
            wet = Game.terrain != null && Game.terrain.isGenerated && Game.terrain.GetHeight(data.target.x, data.target.z) < Game.terrain.seaLevel - 0.25f;
            BuildGround();
            Thin(GraphicsOptions.effectScale);
            blasted = age > OrbitalPlan.ignite + 1f;
            shoved = age > OrbitalPlan.ignite + 0.5f;
            waking = age > OrbitalPlan.stop + 24f;
            if (sky != null) sky.Begin(data);
            if (voice != null) voice.Begin(data);
        }

        void BuildGround()
        {
            if (groundFilter == null || Game.terrain == null) return;
            if (mesh == null)
            {
                mesh = new Mesh { name = "ChaoOrbital" };
                mesh.MarkDynamic();
                groundFilter.sharedMesh = mesh;
            }
            Game.terrain.FillCircle(strike.target, groundSize, 0.01f, points, coordinates, indices);
            mesh.Clear();
            mesh.SetVertices(points);
            mesh.SetUVs(0, coordinates);
            mesh.SetTriangles(indices, 0, true);
            ground.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        public void Pose(float age)
        {
            Vector3 spot = OrbitalPlan.Beam(strike, age);
            TerrainGenerator terrain = Game.terrain;
            if (terrain != null && terrain.isGenerated) spot.y = Mathf.Max(terrain.SurfaceHeight(spot.x, spot.z), terrain.seaLevel);
            if (mouth != null) mouth.position = spot;
            float blaze = OrbitalPlan.Blaze(age, strike.seed);
            PoseBeam(spot, age, blaze);
            PoseGuides(age);
            PosePilot(spot, age);
            PoseGround(spot, age, blaze);
            PoseAir(age);
            PosePulses(spot, age, blaze);
            PoseLights(spot, age, blaze);
            PosePlants(age, blaze);
            Stage(age);
            Shake(spot, age, blaze);
            if (voice != null) voice.Pose(spot, age);
            lastAge = age;
        }

        void PlaceColumn(Renderer target, Vector3 foot, Vector3 up, float size, float reach)
        {
            Transform column = target.transform;
            column.SetPositionAndRotation(foot - up * 6f, Quaternion.FromToRotation(Vector3.up, up));
            column.localScale = new Vector3(reach, size + 6f, reach);
            target.bounds = new Bounds(foot, Vector3.one * 9000f);
        }

        void PoseBeam(Vector3 spot, float age, float blaze)
        {
            float start = OrbitalPlan.ignite - OrbitalPlan.drop;
            bool visible = age >= start && age < OrbitalPlan.stop + OrbitalPlan.dying;
            Show(beam, visible);
            if (!visible) return;
            float width = OrbitalPlan.Width(age);
            float front = Mathf.Lerp(height * 0.7f, 0f, Mathf.Clamp01((age - start) / OrbitalPlan.drop));
            float fall = Mathf.Clamp01((age - OrbitalPlan.stop) / (OrbitalPlan.dying * 0.92f));
            float tail = age < OrbitalPlan.stop ? height * 2f : Mathf.Lerp(height * 0.55f, 0f, 1f - (1f - fall) * (1f - fall));
            float power = age < OrbitalPlan.ignite ? 1.25f : Mathf.Lerp(1f, blaze, 0.55f);
            if (age > OrbitalPlan.stop) power = Mathf.Lerp(1.2f, 0.5f, fall);
            PlaceColumn(beam, spot, Vector3.up, height, beamExtent);
            block.Clear();
            block.SetVector(footId, new Vector4(spot.x, spot.y, spot.z, height));
            block.SetVector(upId, Vector3.up);
            block.SetVector(radiiId, new Vector4(beamRadii.x * width, beamRadii.y * Mathf.Lerp(1f, width, 0.8f), beamRadii.z * Mathf.Lerp(1f, width, 0.5f), beamRadii.w));
            block.SetVector(spanId, new Vector4(front <= 0.01f ? -50f : front, tail, age < OrbitalPlan.ignite || age > OrbitalPlan.stop ? 1.6f : 0f, 7f));
            block.SetFloat(powerId, power);
            block.SetFloat(cloudId, OrbitalPlan.cloudHeight);
            beam.SetPropertyBlock(block);
        }

        void PoseGuides(float age)
        {
            float end = OrbitalPlan.ignite - OrbitalPlan.hush;
            bool visible = age < end;
            float progress = Mathf.Clamp01(age / end);
            float close = Mathf.Lerp(OrbitalPlan.radius, 0.35f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((progress - 0.12f) / 0.8f)));
            float turn = strike.seed % 360 + age * 24f + progress * progress * progress * 420f;
            for (int i = 0; i < guides.Length; i++)
            {
                Show(guides[i], visible);
                if (!visible) continue;
                float angle = (turn + i * 360f / guides.Length) * Mathf.Deg2Rad;
                Vector3 land = strike.target + new Vector3(Mathf.Cos(angle) * close, 0f, Mathf.Sin(angle) * close);
                TerrainGenerator terrain = Game.terrain;
                if (terrain != null && terrain.isGenerated) land.y = Mathf.Max(terrain.SurfaceHeight(land.x, land.z), terrain.seaLevel);
                Vector3 source = strike.target + new Vector3(Mathf.Cos(angle + 0.7f) * 60f, height, Mathf.Sin(angle + 0.7f) * 60f);
                Vector3 way = source - land;
                float size = way.magnitude;
                Vector3 up = way / size;
                float begin = i * 0.16f;
                float front = Mathf.Lerp(height * 0.5f, 0f, Mathf.Clamp01((age - begin) / 0.22f));
                float pulse = 0.8f + 0.2f * Mathf.Sin(age * (9f + progress * 26f) + i * 2.1f);
                float power = (age < begin ? 0f : 1f) * pulse * Mathf.Lerp(0.85f, 1.8f, progress * progress);
                PlaceColumn(guides[i], land, up, size, guideExtent);
                block.Clear();
                block.SetVector(footId, new Vector4(land.x, land.y, land.z, size));
                block.SetVector(upId, up);
                block.SetVector(spanId, new Vector4(front <= 0.01f ? -50f : front, height * 2f, front > 0.01f ? 1.5f : 0f, 3f));
                block.SetFloat(powerId, power);
                guides[i].SetPropertyBlock(block);
            }
        }

        void PosePilot(Vector3 spot, float age)
        {
            float begin = OrbitalPlan.ignite - 1.9f;
            float end = OrbitalPlan.ignite - OrbitalPlan.hush * 0.75f;
            float after = age - OrbitalPlan.stop - OrbitalPlan.dying * 0.6f;
            bool before = age > begin && age < end;
            bool trail = after > 0f && after < trailSeconds;
            Show(pilot, before || trail);
            if (!before && !trail) return;
            float grow = Mathf.Clamp01((age - begin) / (end - begin));
            PlaceColumn(pilot, spot, Vector3.up, height, pilotExtent);
            block.Clear();
            block.SetVector(footId, new Vector4(spot.x, spot.y, spot.z, height));
            block.SetVector(upId, Vector3.up);
            if (before)
            {
                block.SetVector(spanId, new Vector4(-50f, height * 2f, 0f, 4f));
                block.SetVector(radiiId, new Vector4(0.05f + 0.13f * grow, 0.3f + 0.65f * grow * grow, 2f + 3f * grow, 12f));
                block.SetFloat(powerId, grow * grow * (0.75f + 0.25f * Mathf.Sin(age * 60f)));
            }
            else
            {
                float fade = 1f - after / trailSeconds;
                block.SetVector(spanId, new Vector4(-50f, height * 2f, 0f, 4f));
                block.SetVector(radiiId, new Vector4(0.001f, 1.3f + after * 0.85f, 5f + after * 1.5f, 26f));
                block.SetVector(streakId, new Vector4(0.03f, 0.4f, 0.55f, 0.2f));
                block.SetFloat(powerId, 0.2f * fade * fade);
                block.SetColor(coreColorId, Color.clear);
                block.SetColor(innerColorId, new Color(0.3f, 0.3f, 0.85f, 1f));
                block.SetColor(shellColorId, new Color(0.62f, 0.72f, 2.2f, 1f));
                block.SetColor(haloColorId, new Color(0.08f, 0.09f, 0.34f, 1f));
            }
            block.SetFloat(cloudId, OrbitalPlan.cloudHeight);
            pilot.SetPropertyBlock(block);
        }

        void PoseGround(Vector3 spot, float age, float blaze)
        {
            float heat = OrbitalPlan.Heat(age);
            bool visible = age < OrbitalPlan.endTime - 4f;
            Show(ground, visible);
            if (!visible) return;
            float t = age - OrbitalPlan.ignite;
            float progress = Mathf.Clamp01(age / OrbitalPlan.ignite);
            float vanish = Mathf.Clamp01((OrbitalPlan.endTime - 4f - age) / 12f);
            float glare = blaze * 1.35f;
            if (t < 0f) glare = 0.5f * Mathf.Pow(Mathf.Clamp01((age - OrbitalPlan.ignite + 1.9f) / 1.6f), 2f) * (1f - OrbitalPlan.Hush(age));
            groundBlock.SetVector(circleId, new Vector4(strike.target.x, strike.target.y, strike.target.z, groundSize));
            groundBlock.SetVector(poolId, new Vector4(OrbitalPlan.Pool(age) * Mathf.Lerp(0.4f, 1f, vanish), heat, 5.5f * vanish + 0.2f, Mathf.Clamp01(0.12f + heat)));
            groundBlock.SetVector(crackId, new Vector4(t > 0f ? Mathf.Lerp(4f, 24f, Mathf.Clamp01(t / (OrbitalPlan.burn * 0.8f))) * vanish : 0.01f, heat * 1.05f, vanish, 0f));
            groundBlock.SetVector(beamId, new Vector4(spot.x, spot.z, t < 0f ? 1.6f : 5.2f, glare));
            groundBlock.SetVector(waveId, t > 0f && t < 1.6f ? new Vector4(3f + t * 58f, 3f + t * 6f, 2.6f * Mathf.Exp(-t * 2.6f), 0f) : Vector4.zero);
            float aim = age < OrbitalPlan.ignite ? Mathf.Clamp01(age / 0.35f) * (1f - OrbitalPlan.Hush(age)) : 0f;
            groundBlock.SetVector(aimId, new Vector4(progress, aim, OrbitalPlan.radius, 0f));
            groundBlock.SetFloat(seedId, strike.seed % 61 * 0.73f);
            groundBlock.SetFloat(seaId, Game.terrain != null ? Game.terrain.seaLevel : -1000f);
            ground.SetPropertyBlock(groundBlock);
        }

        void PoseAir(float age)
        {
            float t = age - OrbitalPlan.ignite;
            bool open = t > 0f && t < 1.15f;
            Show(bubble, open);
            if (open)
            {
                float size = 7f + 150f * (1f - Mathf.Exp(-t * 2.1f));
                bubble.transform.position = strike.target + Vector3.down * size * 0.04f;
                bubble.transform.localScale = new Vector3(size, size * 0.82f, size);
                float left = 1f - t / 1.15f;
                block.Clear();
                block.SetFloat(powerId, left * left * 1.5f);
                bubble.SetPropertyBlock(block);
                bubble.bounds = new Bounds(strike.target, Vector3.one * 900f);
            }
            for (int i = 0; i < hoops.Length; i++)
            {
                float begin = i * 0.085f;
                float life = 1.9f + i * 0.2f;
                float own = t - begin;
                bool visible = own > 0f && own < life;
                Show(hoops[i], visible);
                if (!visible) continue;
                float size = 12f + (170f + 70f * i) * (1f - Mathf.Exp(-own * 1.5f));
                hoops[i].transform.position = strike.target + Vector3.up * (46f + 92f * i);
                hoops[i].transform.localScale = new Vector3(size, 1f, size);
                float left = 1f - own / life;
                block.Clear();
                block.SetFloat(powerId, left * left * 1.6f);
                hoops[i].SetPropertyBlock(block);
                hoops[i].bounds = new Bounds(strike.target, Vector3.one * 2400f);
            }
        }

        void PosePulses(Vector3 spot, float age, float blaze)
        {
            bool on = blaze > 0.05f && age > OrbitalPlan.ignite + 0.35f && age < OrbitalPlan.stop - 0.1f;
            float distance = Vector3.Distance(OrbitalSky.Eye(), spot);
            float grow = 1f + Mathf.Min(distance * 0.0045f, 4.4f);
            for (int i = 0; i < pulses.Length; i++)
            {
                Show(pulses[i], on);
                if (!on) continue;
                float t = Mathf.Repeat((age - OrbitalPlan.ignite) * pulseRate + i / (float)pulses.Length, 1f);
                float level = OrbitalPlan.cloudHeight * (1f - t);
                float splash = 1f - Mathf.Clamp01(level / 34f);
                float size = grow * (8.5f + 1.5f * Mathf.Sin(i * 2.4f + age * 3f) + 15f * splash * splash);
                pulses[i].transform.position = spot + Vector3.up * (level + 0.6f);
                pulses[i].transform.localScale = new Vector3(size, 1f, size);
                block.Clear();
                block.SetFloat(powerId, Mathf.Clamp01(t * 6f) * (1f - splash * 0.75f) * 1.15f);
                pulses[i].SetPropertyBlock(block);
                pulses[i].bounds = new Bounds(strike.target, Vector3.one * 2400f);
            }
        }

        void PoseLights(Vector3 spot, float age, float blaze)
        {
            float heat = age > OrbitalPlan.stop && !wet ? OrbitalPlan.Heat(age) : 0f;
            float ember = heat * heat * emberPeak * (0.9f + 0.2f * Mathf.PerlinNoise(age * 3f, 0.4f));
            float early = age < OrbitalPlan.ignite ? 0.05f * Mathf.Pow(Mathf.Clamp01((age - OrbitalPlan.ignite + 1.9f) / 1.6f), 2f) * (1f - OrbitalPlan.Hush(age)) : 0f;
            float strength = Mathf.Max(blaze, Mathf.Max(ember, early));
            if (glow != null)
            {
                glow.enabled = strength > 0.004f;
                if (glow.enabled)
                {
                    float hot = blaze > 0.02f ? 0f : age < OrbitalPlan.ignite ? 0f : 1f;
                    glow.color = Color.Lerp(coldLight, hotLight, hot);
                    glow.intensity = glowPeak * strength;
                    glow.transform.position = spot + Vector3.up * (blaze > 0.02f ? 5f : 2.2f);
                    FxLights.Submit(spot + Vector3.up * 5f, 70f, glow.color, beamSmokeLight * strength);
                    if (blaze > 0.02f) FxLights.Submit(spot + Vector3.up * 26f, 95f, coldLight, beamSmokeLight * 2.4f * strength);
                    if (blaze > 0.02f) FxLights.Submit(spot + Vector3.up * 0.4f, 26f, hotLight, beamSmokeLight * 0.3f * strength);
                }
            }
            if (pillar == null) return;
            pillar.enabled = blaze > 0.01f;
            if (!pillar.enabled) return;
            pillar.color = coldLight;
            pillar.intensity = pillarPeak * blaze;
            pillar.transform.position = spot + Vector3.up * 48f;
        }

        void PosePlants(float age, float blaze)
        {
            bool on = age > 1.5f && age < OrbitalPlan.stop + 1.5f;
            if (!on)
            {
                if (lastAge > 1.5f && lastAge < OrbitalPlan.stop + 1.5f) Shader.SetGlobalVector(shoveShapeId, Vector4.zero);
                return;
            }
            float t = age - OrbitalPlan.ignite;
            float pull = t < 0f ? -0.3f * Mathf.Clamp01((age - 1.5f) / 4f) * (1f - OrbitalPlan.Hush(age) * 0.8f) : 0.62f * Mathf.Min(1f, blaze);
            Shader.SetGlobalVector(shoveId, new Vector4(strike.target.x, strike.target.z, t > 0f ? 2f + t * 58f : -1000f, pull));
            Shader.SetGlobalVector(shoveShapeId, new Vector4(t > 0f ? 1.15f : 0f, t < 0f ? 44f : 72f, age, 1f));
        }

        void Stage(float age)
        {
            bool loading = age < OrbitalPlan.ignite - 0.1f;
            if (loading != charging)
            {
                charging = loading;
                if (loading) Play(charge);
                else Fade(charge);
            }
            bool lifting = age > 1.8f && loading;
            if (lifting != rising)
            {
                rising = lifting;
                if (lifting) Play(rise);
                else Fade(rise);
            }
            if (!blasted && age >= OrbitalPlan.ignite)
            {
                blasted = true;
                Silence(rise);
                Play(blast);
            }
            bool burning = age >= OrbitalPlan.ignite && age < OrbitalPlan.stop + 0.1f;
            if (burning != boiling)
            {
                boiling = burning;
                if (burning) Play(boil);
                else Fade(boil);
            }
            if (waking || age < OrbitalPlan.stop) return;
            waking = true;
            Play(wake);
        }

        void Shake(Vector3 spot, float age, float blaze)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.cameraRig == null) return;
            Vector3 offset = local.transform.position - spot;
            float distance = new Vector2(offset.x, offset.z).magnitude;
            float near = 1f - Mathf.Clamp01((distance - 8f) / 150f);
            if (blaze > 0.05f) local.cameraRig.ShakeAtLeast(0.62f * near * near * Mathf.Min(1f, blaze));
            else if (age > 3f && age < OrbitalPlan.ignite) local.cameraRig.ShakeAtLeast(0.2f * near * near * Mathf.Clamp01((age - 3f) / 3f));
            float arrival = OrbitalPlan.ignite + distance / OrbitalPlan.soundSpeed;
            if (lastAge < arrival && age >= arrival && age < arrival + 1f) local.cameraRig.AddShake(Mathf.Lerp(0.34f, 1f, 1f / (1f + distance / 140f)));
            if (shoved || age < OrbitalPlan.ignite) return;
            shoved = true;
            if (!local.isAlive || local.motor == null || distance > 26f || distance < 0.2f || Mathf.Abs(offset.y) > 14f) return;
            if (Physics.Linecast(spot + Vector3.up * 1.5f, local.transform.position + Vector3.up, DamageSystem.coverMask, QueryTriggerInteraction.Ignore)) return;
            Vector3 away = new Vector3(offset.x / distance, 0.45f, offset.z / distance).normalized;
            local.motor.AddImpulse(away * Mathf.Lerp(15f, 4f, distance / 26f));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            points.Clear();
            coordinates.Clear();
            indices.Clear();
            Shader.SetGlobalVector(shoveShapeId, Vector4.zero);
        }
    }
}
