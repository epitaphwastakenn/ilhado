using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [DefaultExecutionOrder(80)]
    public class WaterTouch : MonoBehaviour
    {
        const float sprayReach = 34f;
        const float cascadeReach = 75f;
        const float guestReach = 45f;
        const float wheelStride = 0.11f;
        const int mostGuests = 4;

        static readonly int guestsId = Shader.PropertyToID("_FallGuests");
        static readonly int guestCountId = Shader.PropertyToID("_FallGuestCount");
        static readonly int eyeId = Shader.PropertyToID("_WetEye");
        static readonly int lensId = Shader.PropertyToID("_WetLens");

        static WaterTouch instance;
        static float quietUntil;

        readonly Vector4[] guests = new Vector4[mostGuests];
        readonly List<WaterFall> close = new List<WaterFall>();
        ParticleSystem drops;
        ParticleSystem haze;
        MeshRenderer lens;
        Mesh pane;
        float glance;
        float vehicleBeat;
        float ringBeat;
        float shoulderDebt;
        float wet;
        float slide;
        bool soaked;
        int guestCount;

        public static float shower { get; private set; }
        public static bool muted { get; set; }
        public static int emitted { get; private set; }
        public static int struck { get; private set; }
        public static float wetness => instance != null ? instance.wet : 0f;
        public static int guestsUnder => instance != null ? instance.guestCount : 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            instance = null;
            quietUntil = 0f;
            shower = 0f;
            muted = false;
            emitted = 0;
            struck = 0;
        }

        public static void Wake()
        {
            if (instance != null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            quietUntil = Time.time + 6f;
            instance = new GameObject("Toque da água").AddComponent<WaterTouch>();
        }

        void OnDestroy()
        {
            if (pane != null) Destroy(pane);
            if (lens != null) Destroy(lens.gameObject);
            if (instance != this) return;
            instance = null;
            shower = 0f;
            Shader.SetGlobalFloat(guestCountId, 0f);
        }

        public static void Strike(Vector3 from, Vector3 to)
        {
            if (instance == null || muted || !Near(to, from) || !WaterSpots.Crosses(from, to, out Vector3 point, out bool curtain)) return;
            struck++;
            if (curtain) instance.Burst(point, 7, 1.5f, 0.035f);
            else WaterFx.SplashAt(point, 0.3f);
            Sfx.PlayAt(SfxId.Splash, point, curtain ? 0.2f : 0.35f, Random.Range(1.25f, 1.5f));
        }

        public static void Drop(Vector3 position)
        {
            if (instance == null || muted || Time.time < quietUntil || !Near(position, position)) return;
            if (!WaterSpots.LevelAt(position, out float level))
            {
                if (!WaterSurface.isReady) return;
                level = WaterSurface.HeightAt(position);
            }
            if (position.y > level - 0.03f) return;
            WaterFx.SplashAt(new Vector3(position.x, level, position.z), 0.26f);
            Sfx.PlayAt(SfxId.Splash, position, 0.3f, Random.Range(1.15f, 1.4f));
        }

        static bool Near(Vector3 a, Vector3 b)
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null) return false;
            Vector3 seat = player.transform.position;
            Vector3 run = b - a;
            float share = run.sqrMagnitude > 0.0001f ? Mathf.Clamp01(Vector3.Dot(seat - a, run) / run.sqrMagnitude) : 0f;
            return (a + run * share - seat).sqrMagnitude < 4900f;
        }

        void LateUpdate()
        {
            PlayerAgent local = Game.localPlayer;
            Camera view = local != null && local.cameraRig != null ? local.cameraRig.worldCamera : null;
            if (view == null || muted)
            {
                shower = 0f;
                Shader.SetGlobalFloat(guestCountId, 0f);
                if (lens != null) lens.enabled = false;
                return;
            }
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            Vector3 eye = view.transform.position;
            glance -= dt;
            if (glance <= 0f)
            {
                glance = 0.35f;
                Gather(eye);
            }
            if (Prepare()) for (int i = 0; i < close.Count; i++) Spray(close[i], eye, dt);
            Ripple(dt);
            Guests(local, eye, dt);
            Lens(local, view, dt);
            Wheels(eye, dt);
        }

        void Gather(Vector3 eye)
        {
            close.Clear();
            if (Game.terrain != null && Game.terrain.hasCeiling) WaterSpots.Follow(Game.terrain.cavernFalls);
            for (int i = 0; i < WaterSpots.falls.Count; i++) if ((WaterSpots.falls[i].foot - eye).sqrMagnitude < sprayReach * sprayReach) close.Add(WaterSpots.falls[i]);
            for (int i = 0; i < WaterSpots.cascades.Count; i++) if ((WaterSpots.cascades[i].foot - eye).sqrMagnitude < cascadeReach * cascadeReach) close.Add(WaterSpots.cascades[i]);
        }

        bool Prepare()
        {
            if (drops != null) return true;
            SurfSpray surf = WaterFx.instance != null ? WaterFx.instance.GetComponent<SurfSpray>() : null;
            if (surf == null || surf.template == null) return false;
            ParticleSystem[] systems = Instantiate(surf.template, transform).GetComponentsInChildren<ParticleSystem>(true);
            if (systems.Length < 2) return false;
            drops = systems[0];
            haze = systems[1];
            return true;
        }

        void Spray(WaterFall fall, Vector3 eye, float dt)
        {
            bool wild = fall.kind == FallKind.Cavern;
            float away = Vector3.Distance(fall.foot, eye);
            float share = Mathf.Clamp01(1.2f - away / (wild ? cascadeReach : sprayReach)) * Mathf.Lerp(0.4f, 1f, Mathf.Clamp01(GraphicsOptions.effectScale));
            float rate = (wild ? 90f : fall.kind == FallKind.Jet ? 9f : fall.kind == FallKind.Bell ? 46f : 34f + 26f * fall.width) * share;
            float wanted = rate * dt;
            int count = (int)wanted + (Random.value < wanted - (int)wanted ? 1 : 0);
            float power = wild ? 3.6f : Mathf.Clamp(Mathf.Sqrt(fall.drop) * 0.85f, 0.7f, 2.4f);
            for (int i = 0; i < count; i++)
            {
                Vector3 seat = Seat(fall);
                if (fall.stones != null && Random.value < 0.6f)
                {
                    Vector4 stone = fall.stones[Random.Range(0, fall.stones.Length)];
                    seat = (Vector3)stone + Random.insideUnitSphere * (stone.w * 0.7f);
                    seat.y = stone.y + 0.05f;
                }
                Vector2 out2 = Random.insideUnitCircle;
                float up = power * Random.Range(0.55f, 1.5f);
                var drop = new ParticleSystem.EmitParams { position = seat + Vector3.up * 0.03f, velocity = new Vector3(out2.x * power * 0.75f, up, out2.y * power * 0.75f) + fall.way * (power * 0.18f), applyShapeToPosition = false };
                drop.startLifetime = Mathf.Clamp(up * 0.2f, 0.16f, 0.9f);
                drop.startSize = wild ? Random.Range(0.05f, 0.15f) : Random.Range(0.016f, fall.kind == FallKind.Jet ? 0.034f : 0.052f);
                drop.startColor = new Color(0.86f, 0.98f, 1f, Random.Range(0.55f, 0.95f));
                drops.Emit(drop, 1);
                emitted++;
            }
            if (!wild || Random.value > 9f * share * dt) return;
            var cloud = new ParticleSystem.EmitParams { position = Seat(fall) + Vector3.up * 0.4f, velocity = new Vector3(Random.Range(-1f, 1f), Random.Range(1.2f, 2.6f), Random.Range(-1f, 1f)) + fall.way * Random.Range(0.5f, 2.5f), applyShapeToPosition = false };
            cloud.startLifetime = Random.Range(0.8f, 1.6f);
            cloud.startSize3D = Vector3.one * Random.Range(1.2f, 2.6f);
            haze.Emit(cloud, 1);
        }

        static Vector3 Seat(WaterFall fall)
        {
            if (fall.kind != FallKind.Bell) return fall.foot + fall.side * (Random.Range(-0.5f, 0.5f) * fall.width) + fall.way * Random.Range(-0.06f, 0.12f);
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = fall.width + fall.reach;
            return fall.foot + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
        }

        void Ripple(float dt)
        {
            ringBeat -= dt;
            if (ringBeat > 0f || close.Count == 0) return;
            ringBeat = 0.32f;
            WaterFall fall = close[Random.Range(0, close.Count)];
            if (fall.pooled) WaterRings.Add(Seat(fall), fall.kind == FallKind.Jet ? 0.3f : fall.kind == FallKind.Cavern ? 1.4f : 0.6f);
        }

        void Guests(PlayerAgent local, Vector3 eye, float dt)
        {
            guestCount = 0;
            bool under = false;
            for (int i = 0; i < Game.players.Count && guestCount < mostGuests; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.isAlive || (player.transform.position - eye).sqrMagnitude > guestReach * guestReach) continue;
                Vector3 head = player.eyePosition + Vector3.up * 0.12f;
                WaterFall fall = WaterSpots.Over(head, 0.38f);
                if (fall == null) continue;
                guests[guestCount++] = new Vector4(head.x, head.y, head.z, 0.46f);
                Shoulders(head, dt);
                if (player == local) under = true;
            }
            Shader.SetGlobalFloat(guestCountId, guestCount);
            if (guestCount > 0) Shader.SetGlobalVectorArray(guestsId, guests);
            if (under != soaked)
            {
                soaked = under;
                Sfx.Play(under ? SfxId.Splash : SfxId.WaterExit, under ? 0.5f : 0.35f, under ? 1.1f : 1.2f);
            }
            shower = Mathf.MoveTowards(shower, under ? 1f : 0f, dt * (under ? 6f : 3f));
        }

        void Shoulders(Vector3 head, float dt)
        {
            if (drops == null) return;
            shoulderDebt += 95f * dt;
            for (; shoulderDebt >= 1f; shoulderDebt--)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                bool crown = Random.value < 0.35f;
                var drop = new ParticleSystem.EmitParams { position = head + way * (crown ? 0.14f : 0.3f) - Vector3.up * (crown ? 0f : 0.32f), velocity = way * Random.Range(1f, 2.3f) + Vector3.up * Random.Range(0.5f, 1.7f), applyShapeToPosition = false };
                drop.startLifetime = Random.Range(0.25f, 0.5f);
                drop.startSize = Random.Range(0.016f, 0.045f);
                drop.startColor = new Color(0.86f, 0.98f, 1f, 0.85f);
                drops.Emit(drop, 1);
            }
        }

        void Burst(Vector3 point, int count, float power, float size)
        {
            if (!Prepare()) return;
            for (int i = 0; i < count; i++)
            {
                var drop = new ParticleSystem.EmitParams { position = point, velocity = Random.insideUnitSphere * power + Vector3.up * (power * 0.4f), applyShapeToPosition = false };
                drop.startLifetime = Random.Range(0.2f, 0.45f);
                drop.startSize = size * Random.Range(0.6f, 1.3f);
                drop.startColor = new Color(0.86f, 0.98f, 1f, 0.9f);
                drops.Emit(drop, 1);
            }
        }

        void Lens(PlayerAgent local, Camera view, float dt)
        {
            wet = shower > 0.5f && local.isAlive ? Mathf.MoveTowards(wet, 1f, dt * 2.2f) : Mathf.MoveTowards(wet, 0f, dt * 0.28f);
            Material material = CavernLibrary.instance != null ? CavernLibrary.instance.lens : null;
            if (material == null) return;
            bool wanted = wet > 0.01f && !local.cameraRig.isThirdPerson;
            if (lens == null)
            {
                if (!wanted) return;
                pane = new Mesh { name = "LenteMolhada" };
                pane.SetVertices(new List<Vector3> { new Vector3(-1f, -1f, 1f), new Vector3(-1f, 1f, 1f), new Vector3(1f, 1f, 1f), new Vector3(1f, -1f, 1f) });
                pane.SetUVs(0, new List<Vector2> { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) });
                pane.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
                pane.bounds = new Bounds(Vector3.zero, Vector3.one * 50f);
                lens = AbismoWaters.Body("Lente molhada", view.transform, material);
                lens.GetComponent<MeshFilter>().sharedMesh = pane;
            }
            if (lens.enabled != wanted) lens.enabled = wanted;
            if (!wanted) return;
            slide += dt;
            Shader.SetGlobalVector(lensId, new Vector4(wet, slide, 0f, 0f));
            Shader.SetGlobalVector(eyeId, view.transform.position);
        }

        void Wheels(Vector3 eye, float dt)
        {
            vehicleBeat -= dt;
            if (vehicleBeat > 0f) return;
            vehicleBeat = wheelStride;
            IReadOnlyList<Vehicle> all = Vehicle.all;
            for (int i = 0; i < all.Count; i++)
            {
                Vehicle vehicle = all[i];
                if (vehicle == null) continue;
                Vector3 seat = vehicle.transform.position;
                float speed = vehicle.velocity.magnitude;
                if (speed < 1.5f || (seat - eye).sqrMagnitude > 3600f) continue;
                if (!WaterSpots.LevelAt(seat, out float level))
                {
                    if (!WaterSurface.isReady) continue;
                    level = WaterSurface.HeightAt(seat);
                }
                if (seat.y > level + 0.1f || seat.y < level - 2.2f) continue;
                float power = Mathf.InverseLerp(1.5f, 16f, speed);
                Vector3 flank = vehicle.transform.right * (Random.value < 0.5f ? -0.9f : 0.9f) + vehicle.transform.forward * Random.Range(-1.4f, 1.6f);
                var at = new Vector3(seat.x + flank.x, level, seat.z + flank.z);
                WaterFx.SplashAt(at, Mathf.Lerp(0.3f, 0.9f, power));
                if (Random.value < 0.3f) Sfx.PlayAt(power > 0.5f ? SfxId.SplashBig : SfxId.Splash, at, Mathf.Lerp(0.2f, 0.6f, power), Random.Range(0.9f, 1.1f));
            }
        }
    }
}
