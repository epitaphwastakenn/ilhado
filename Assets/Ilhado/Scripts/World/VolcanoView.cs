using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class VolcanoView : MonoBehaviour
    {
        static readonly int stateId = Shader.PropertyToID("_VolcanoState");

        const int across = 13;
        const float soundSpeed = 340f;
        const float bombSight = 620f;
        const float lampReach = 90f;

        public ParticleSystem steam;
        public ParticleSystem column;
        public ParticleSystem burst;
        public ParticleSystem fountain;
        public ParticleSystem embers;
        public ParticleSystem glow;
        public ParticleSystem fumes;
        public MeshFilter lake;
        public Light crown;
        public Light[] lamps = new Light[0];

        readonly List<MeshRenderer> rivers = new List<MeshRenderer>();
        readonly List<VolcanoDeposit> deposits = new List<VolcanoDeposit>();
        SoundLoop rumble;
        SoundLoop roar;
        SoundLoop bubbling;
        Transform bubbles;
        double shown = -1.0;
        float before;
        float boomAt = -1f;
        float boomLoud;
        float nextFlash;
        float fumeTimer;

        void Awake()
        {
            crown.enabled = false;
            foreach (Light lamp in lamps) lamp.enabled = false;
            lake.gameObject.SetActive(false);
            rumble = SoundLoop.Attach(transform, SfxId.VolcanoRumble, 1300f);
            roar = SoundLoop.Attach(transform, SfxId.VolcanoRoar, 900f);
            rumble.carries = true;
            roar.carries = true;
            rumble.fadeIn = 3f;
            rumble.fadeOut = 6f;
            roar.fadeIn = 1.2f;
            roar.fadeOut = 6f;
            bubbles = new GameObject("Borbulha").transform;
            bubbles.SetParent(transform, false);
            bubbling = SoundLoop.Attach(bubbles, SfxId.LavaLoop, 42f);
            bubbling.fadeIn = 0.8f;
            bubbling.fadeOut = 1.2f;
        }

        void OnDestroy()
        {
            Rest();
            foreach (MeshRenderer river in rivers) if (river != null) Destroy(river.GetComponent<MeshFilter>().sharedMesh);
        }

        void Rest()
        {
            shown = -1.0;
            boomAt = -1f;
            Emit(steam, 0f);
            Emit(column, 0f);
            Emit(fountain, 0f);
            Emit(embers, 0f);
            Emit(glow, 0f);
            crown.enabled = false;
            foreach (Light lamp in lamps) lamp.enabled = false;
            lake.gameObject.SetActive(false);
            foreach (MeshRenderer river in rivers) river.gameObject.SetActive(false);
            foreach (VolcanoDeposit deposit in deposits) deposit.gameObject.SetActive(false);
            Drop();
            if (rumble != null) rumble.Stop();
            if (roar != null) roar.Stop();
            if (bubbling != null) bubbling.Stop();
        }

        void LateUpdate()
        {
            if (!Volcano.isLive || Game.terrain == null)
            {
                if (shown >= 0.0) Rest();
                return;
            }
            if (shown != Volcano.start) Appear();
            float dt = Time.deltaTime;
            Vector3 eye = WeatherLook.eye;
            Shader.SetGlobalVector(stateId, new Vector4(Volcano.front, Volcano.cool, Volcano.sink, (float)(Volcano.age % 4096f)));
            Smoke();
            Pool();
            Blast(eye);
            Throw(eye, dt);
            Shine(eye);
            Speak(eye);
            Shake(eye);
            Fumes(eye, dt);
            for (int i = 0; i < deposits.Count; i++) if (deposits[i].gameObject.activeSelf) deposits[i].Tick(Volcano.depositsReady && Volcano.deposits[i].share <= Volcano.front, dt);
            before = Volcano.age;
        }

        void Appear()
        {
            Rest();
            shown = Volcano.start;
            before = Volcano.age;
            transform.position = Volcano.vent;
            VolcanoLibrary library = VolcanoLibrary.instance;
            lake.gameObject.SetActive(true);
            for (int i = 0; i < Volcano.flows.Count; i++) Pour(i, Volcano.flows[i], library);
            for (int i = 0; i < Volcano.deposits.Count; i++)
            {
                if (i >= deposits.Count) deposits.Add(Instantiate(library.deposit, transform.parent).GetComponent<VolcanoDeposit>());
                deposits[i].gameObject.SetActive(true);
                deposits[i].Place(i, Volcano.deposits[i]);
            }
            Vector3 wind = Weather.wind.sqrMagnitude > 0.5f ? Weather.wind : FireWind.now;
            Drift(steam, wind, 0.8f);
            Drift(column, wind, 1.5f);
            if (Volcano.age > VolcanoPlan.blastAt + 4f && Volcano.isAngry)
            {
                Smoke();
                column.Simulate(Mathf.Min(Volcano.age - VolcanoPlan.blastAt, column.main.startLifetime.constantMax), true, true);
                column.Play();
            }
        }

        static void Drift(ParticleSystem system, Vector3 wind, float share)
        {
            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            Vector3 way = Vector3.ClampMagnitude(wind, 7f) * share;
            velocity.x = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.35f, way.x * 0.6f), new Keyframe(1f, way.x * 1.6f)));
            velocity.y = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f)));
            velocity.z = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.35f, way.z * 0.6f), new Keyframe(1f, way.z * 1.6f)));
        }

        static void Emit(ParticleSystem system, float share)
        {
            if (system == null) return;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTimeMultiplier = share;
            if (share > 0.01f && !system.isPlaying) system.Play(false);
            else if (share <= 0.01f && system.isPlaying && !system.isStopped) system.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }

        void Smoke()
        {
            float age = Volcano.age;
            float calm = age > Volcano.duration ? 0.35f * (1f - WeatherPlan.Smooth((age - Volcano.duration - 260f) / 200f)) : 0f;
            float early = age < VolcanoPlan.blastAt ? 0.35f + 0.65f * age / VolcanoPlan.blastAt : 0f;
            Emit(steam, 5f * Mathf.Max(early, calm));
            Emit(column, 7.5f * Mathf.Clamp01(Volcano.smoke * 1.2f - 0.25f));
            Emit(fountain, 58f * Volcano.fury * (0.55f + 0.45f * Mathf.PerlinNoise(age * 0.45f, 3f)));
            Emit(embers, 26f * Volcano.fury);
            Emit(glow, 2.4f * Mathf.Max(Volcano.fury, Volcano.lake * (1f - Volcano.cool) * 0.6f));
        }

        void Pool()
        {
            Transform place = lake.transform;
            place.position = new Vector3(Volcano.center.x, Volcano.lakeHeight, Volcano.center.y);
            float wide = Volcano.crater * 1.12f;
            place.localScale = new Vector3(wide, 1f, wide);
            bool seen = Volcano.lake > 0.01f && Volcano.sink < 0.98f;
            if (lake.gameObject.activeSelf != seen) lake.gameObject.SetActive(seen);
        }

        void Blast(Vector3 eye)
        {
            float gap = Vector3.Distance(eye, Volcano.vent);
            if (before < VolcanoPlan.blastAt && Volcano.age >= VolcanoPlan.blastAt && Volcano.age < VolcanoPlan.blastAt + 3f)
            {
                burst.Play(true);
                boomAt = Time.time + gap / soundSpeed;
                boomLoud = 1f;
                nextFlash = Time.time + 4f;
            }
            if (Volcano.fury > 0.5f && Time.time > nextFlash)
            {
                nextFlash = Time.time + Random.Range(5f, 13f);
                WeatherSystem weather = WeatherSystem.instance;
                if (weather != null && weather.look != null) weather.look.Crackle(Volcano.vent + new Vector3(Random.Range(-38f, 38f), Random.Range(60f, 130f), Random.Range(-38f, 38f)), Random.Range(0.18f, 0.4f));
            }
            if (boomAt < 0f || Time.time < boomAt) return;
            boomAt = -1f;
            Sfx.PlayAt(SfxId.VolcanoBlast, Vector3.MoveTowards(eye, Volcano.vent, Mathf.Min(gap, 60f)), Mathf.Lerp(1f, 0.55f, gap / 1400f) * boomLoud, 1f, 2600f);
            PlayerAgent player = Game.localPlayer;
            if (player != null && player.isAlive && player.cameraRig != null) player.cameraRig.AddShake(Mathf.Lerp(1.1f, 0.2f, Mathf.Clamp01(gap / 900f)) * Mathf.Lerp(0.45f, 1f, Weather.exposure01));
        }

        void Shine(Vector3 eye)
        {
            float hot = Mathf.Max(Volcano.fury, Volcano.lake * (1f - Volcano.cool));
            crown.enabled = hot > 0.02f;
            crown.transform.position = Volcano.vent + Vector3.up * 26f;
            crown.intensity = hot * (1500f + 500f * Mathf.PerlinNoise(Time.time * 3.1f, 0f));
            bool near = Volcano.burns && Volcano.front > 0f;
            for (int i = 0; i < lamps.Length; i++)
            {
                bool lit = near && i < Volcano.flows.Count;
                if (lit)
                {
                    VolcanoFlow flow = Volcano.flows[i];
                    float gap = flow.Gap(eye, flow.length * Volcano.front, out float along);
                    lit = gap < lampReach;
                    if (lit)
                    {
                        Vector3 spot = flow.At(along, out _);
                        lamps[i].transform.position = Vector3.Lerp(lamps[i].enabled ? lamps[i].transform.position : spot + Vector3.up * 2.6f, spot + Vector3.up * 2.6f, 0.2f);
                        lamps[i].intensity = (1f - Volcano.cool) * (13f + 4f * Mathf.PerlinNoise(Time.time * 4f, i * 7f)) * (1f - WeatherPlan.Smooth(gap / lampReach));
                    }
                }
                if (lamps[i].enabled != lit) lamps[i].enabled = lit;
            }
        }

        void Speak(Vector3 eye)
        {
            rumble.Set(Volcano.tremor > 0.02f, Mathf.Clamp01(Volcano.tremor * 1.25f) * SoundSpace.lull, Mathf.Lerp(0.92f, 1.06f, Volcano.tremor));
            roar.Set(Volcano.fury > 0.02f, Volcano.fury * SoundSpace.lull, 1f);
            float best = float.MaxValue;
            Vector3 spot = Volcano.vent;
            if (Volcano.burns && Volcano.front > 0f)
            {
                for (int i = 0; i < Volcano.flows.Count; i++)
                {
                    float gap = Volcano.flows[i].Gap(eye, Volcano.flows[i].length * Volcano.front, out float along);
                    if (gap >= best) continue;
                    best = gap;
                    spot = Volcano.flows[i].At(along, out _);
                }
            }
            bubbles.position = spot + Vector3.up * 0.6f;
            bubbling.Set(best < 60f, (1f - Volcano.cool) * SoundSpace.lull, 1f);
        }

        static void Shake(Vector3 eye)
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || player.cameraRig == null || !player.isAlive || player.seat != null && player.seat.isLinked) return;
            float near = 1f - WeatherPlan.Smooth((Volcano.Distance(eye) - 90f) / 900f);
            float strength = Volcano.tremor * Mathf.Lerp(0.05f, 0.3f, near) * (0.55f + 0.45f * Mathf.PerlinNoise(Volcano.age * 1.7f, 9f));
            if (strength > 0.02f) player.cameraRig.ShakeAtLeast(strength);
        }

        void Fumes(Vector3 eye, float dt)
        {
            if (Volcano.front <= 0f || Volcano.cool > 0.97f && Volcano.age > Volcano.duration + 160f) return;
            fumeTimer -= dt;
            if (fumeTimer > 0f) return;
            fumeTimer = 0.22f;
            VolcanoFlow flow = Volcano.flows.Count > 0 ? Volcano.flows[Random.Range(0, Volcano.flows.Count)] : null;
            if (flow == null) return;
            float head = flow.length * Volcano.front;
            float along = Random.value < 0.35f && Volcano.front < 1f ? head - Random.Range(0f, 4f) : Random.Range(8f, head);
            Vector3 spot = flow.At(along, out Vector3 way);
            spot += new Vector3(-way.z, 0f, way.x).normalized * (Random.Range(-0.8f, 0.8f) * flow.Half(along));
            if ((spot - eye).sqrMagnitude > 260f * 260f) return;
            fumes.Emit(new ParticleSystem.EmitParams { position = spot + Vector3.up * 0.8f }, 1);
            if (!fumes.isPlaying) fumes.Play();
        }

        void Pour(int index, VolcanoFlow flow, VolcanoLibrary library)
        {
            if (index >= rivers.Count)
            {
                var holder = new GameObject("Rio de lava " + index);
                holder.transform.SetParent(transform.parent, false);
                holder.AddComponent<MeshFilter>().sharedMesh = new Mesh { name = "RioDeLava" };
                MeshRenderer made = holder.AddComponent<MeshRenderer>();
                made.sharedMaterial = library.lava;
                made.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                made.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
                made.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
                rivers.Add(made);
            }
            MeshRenderer river = rivers[index];
            river.gameObject.SetActive(true);
            TerrainGenerator terrain = Game.terrain;
            int rows = (flow.points.Count - 1) * 2 + 1;
            var points = new Vector3[rows * across];
            var normals = new Vector3[rows * across];
            var places = new Vector4[rows * across];
            var triangles = new int[(rows - 1) * (across - 1) * 6];
            for (int r = 0; r < rows; r++)
            {
                float along = r * VolcanoFlow.stride * 0.5f;
                Vector3 middle = flow.At(along, out Vector3 way);
                flow.At(along - 5f, out Vector3 earlier);
                flow.At(along + 5f, out Vector3 later);
                way = way.normalized + earlier.normalized + later.normalized;
                Vector3 side = new Vector3(-way.z, 0f, way.x).normalized;
                float half = flow.Half(along);
                for (int c = 0; c < across; c++)
                {
                    float share = c * 2f / (across - 1) - 1f;
                    float ragged = 1f + 0.16f * (Mathf.PerlinNoise(along * 0.31f + flow.phase * 7f, c < across / 2 ? 3f : 17f) - 0.5f) * 2f * Mathf.Abs(share);
                    Vector3 spot = middle + side * (share * half * ragged);
                    float ground = terrain.SurfaceHeight(spot.x, spot.z);
                    spot.y = ground;
                    int at = r * across + c;
                    points[at] = spot + Vector3.up * (Mathf.Abs(share) > 0.99f ? -0.55f : 0.32f);
                    normals[at] = Vector3.Slerp(terrain.GetNormal(spot.x, spot.z), side * share, 0.22f * Mathf.Abs(share));
                    places[at] = new Vector4(share, along, flow.length, 1f);
                }
            }
            int k = 0;
            for (int r = 0; r < rows - 1; r++)
            {
                for (int c = 0; c < across - 1; c++)
                {
                    int a = r * across + c;
                    triangles[k++] = a;
                    triangles[k++] = a + across;
                    triangles[k++] = a + 1;
                    triangles[k++] = a + 1;
                    triangles[k++] = a + across;
                    triangles[k++] = a + across + 1;
                }
            }
            Mesh mesh = river.GetComponent<MeshFilter>().sharedMesh;
            mesh.Clear();
            mesh.vertices = points;
            mesh.normals = normals;
            mesh.SetUVs(0, places);
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            Bounds bounds = mesh.bounds;
            bounds.Expand(4f);
            mesh.bounds = bounds;
        }
    }
}
