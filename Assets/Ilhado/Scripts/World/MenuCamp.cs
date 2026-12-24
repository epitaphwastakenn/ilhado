using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [DisallowMultipleComponent]
    public sealed class MenuCamp : MonoBehaviour
    {
        public const string resourcePath = "MenuAcampamento";

        const int flock = 6;
        const float gullSize = 1.5f;
        const float clothLength = 1.05f;

        struct Seat
        {
            public string name;
            public string on;
            public float x;
            public float z;
            public float yaw;
            public float lean;
            public float roll;
            public float lift;
            public float follow;
        }

        static readonly Seat[] seats =
        {
            new Seat { name = "fogueira", follow = 1f },
            new Seat { name = "tripe", yaw = 20f, lift = -0.03f },
            new Seat { name = "tronco", x = 1.75f, z = 1.25f, yaw = 20f, lift = -0.05f, follow = 1f },
            new Seat { name = "violao_claro", on = "tronco", x = -0.38f, z = -0.3f, yaw = 176f, lean = -17f, roll = 5f, lift = 0.03f },
            new Seat { name = "violao_escuro", on = "tronco", x = 0.47f, z = -0.3f, yaw = 185f, lean = -17f, roll = -6f, lift = 0.03f },
            new Seat { name = "caixote", x = -1.35f, z = 1.05f, yaw = 24f, follow = 1f },
            new Seat { name = "lampiao", on = "caixote", x = 0.06f, z = 0.04f, yaw = 16f, lift = 0.38f },
            new Seat { name = "barco", x = -3f, z = 7f, yaw = 112f, roll = 6f, lift = -0.17f, follow = 1f },
            new Seat { name = "barraca", x = 4.7f, z = 5f, yaw = 214f, lift = -0.02f, follow = 0.8f },
            new Seat { name = "palmeira", x = 7.1f, z = 5.2f, yaw = 236f },
            new Seat { name = "mastro", x = 2.5f, z = 6.4f, yaw = 0f, roll = -3f }
        };

        public Transform[] props = new Transform[0];
        public ParticleSystem flames;
        public ParticleSystem smoke;
        public Light fire;
        public Light lantern;
        public Transform gull;

        readonly Transform[] birds = new Transform[flock];
        readonly Transform[] wings = new Transform[flock * 2];
        Vector3 roost;
        float fireBase;
        float lanternBase;
        Transform flag;
        Mesh cloth;
        Vector3[] rest;
        Vector3[] waved;

        void Awake()
        {
            fireBase = fire != null ? fire.intensity : 0f;
            lanternBase = lantern != null ? lantern.intensity : 0f;
            Transform pole = Find("mastro");
            flag = pole != null ? pole.Find("bandeira") : null;
            if (flag == null) return;
            cloth = flag.GetComponent<MeshFilter>().mesh;
            cloth.MarkDynamic();
            rest = cloth.vertices;
            waved = new Vector3[rest.Length];
        }

        void OnDestroy()
        {
            if (cloth != null) Destroy(cloth);
        }

        public void Settle(TerrainGenerator terrain, Vector3 center, Vector3 along)
        {
            transform.SetPositionAndRotation(center, Quaternion.LookRotation(along));
            foreach (Seat seat in seats)
            {
                Transform prop = Find(seat.name);
                if (prop == null) continue;
                Transform host = seat.on != null ? Find(seat.on) : null;
                if (host != null)
                {
                    prop.SetPositionAndRotation(host.TransformPoint(new Vector3(seat.x, seat.lift, seat.z)), host.rotation * Quaternion.Euler(0f, seat.yaw, 0f) * Quaternion.Euler(seat.lean, 0f, seat.roll));
                    continue;
                }
                Vector3 spot = transform.TransformPoint(new Vector3(seat.x, 0f, seat.z));
                spot.y = terrain.GetHeight(spot.x, spot.z) + seat.lift;
                Quaternion turn = transform.rotation * Quaternion.Euler(0f, seat.yaw, 0f) * Quaternion.Euler(seat.lean, 0f, seat.roll);
                prop.SetPositionAndRotation(spot, Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, terrain.GetNormal(spot.x, spot.z)), seat.follow) * turn);
            }
            Restart(flames);
            Restart(smoke);
            Hatch();
        }

        public void Visit(MenuView view)
        {
            for (int i = 0; i < props.Length; i++) if (props[i] != null) props[i].gameObject.SetActive(!view.aloft);
            for (int i = 0; i < flock; i++) if (birds[i] != null) birds[i].gameObject.SetActive(!view.aloft);
            if (smoke != null) smoke.gameObject.SetActive(GraphicsOptions.effects.value > 0);
            if (view.aloft) return;
            Vector3 ahead = Vector3.ProjectOnPlane(view.target - view.eye, Vector3.up).normalized;
            roost = view.eye + ahead * 46f - new Vector3(ahead.z, 0f, -ahead.x) * 5f + Vector3.up * 9.5f;
        }

        static void Restart(ParticleSystem system)
        {
            if (system == null) return;
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            system.Play(true);
        }

        Transform Find(string wanted)
        {
            for (int i = 0; i < props.Length; i++) if (props[i] != null && props[i].name == wanted) return props[i];
            return null;
        }

        void Hatch()
        {
            if (gull == null || birds[0] != null) return;
            for (int i = 0; i < flock; i++)
            {
                birds[i] = Instantiate(gull, transform);
                birds[i].localScale = Vector3.one * gullSize;
                birds[i].gameObject.SetActive(true);
                wings[i * 2] = birds[i].GetChild(0);
                wings[i * 2 + 1] = birds[i].GetChild(1);
            }
        }

        void Update()
        {
            float now = Time.time;
            if (fire != null) fire.intensity = fireBase * (0.82f + 0.3f * Mathf.PerlinNoise(now * 3.1f, 0.7f));
            if (lantern != null) lantern.intensity = lanternBase * (0.92f + 0.14f * Mathf.PerlinNoise(now * 1.7f, 4.2f));
            if (flag != null && flag.gameObject.activeInHierarchy) Wave(now);
            if (birds[0] == null || !birds[0].gameObject.activeSelf) return;
            for (int i = 0; i < flock; i++) Soar(i, now);
        }

        void Wave(float now)
        {
            float gust = 0.7f + 0.5f * Mathf.PerlinNoise(now * 0.23f, 9.1f);
            for (int i = 0; i < rest.Length; i++)
            {
                Vector3 point = rest[i];
                float along = Mathf.Clamp01(point.x / clothLength);
                point.z += Mathf.Sin(along * 6.4f - now * 5.6f) * 0.085f * along * gust;
                point.y += Mathf.Sin(along * 4.1f - now * 3.7f + 1f) * 0.03f * along - (1.5f - gust) * 0.16f * along * along;
                point.x *= 1f - 0.05f * along * gust;
                waved[i] = point;
            }
            cloth.vertices = waved;
            cloth.RecalculateNormals();
            flag.localRotation = Quaternion.Euler(0f, -16f + 12f * Mathf.Sin(now * 0.31f), 0f);
        }

        void Soar(int index, float now)
        {
            float wide = 9f + index * 5f;
            float pace = 6.4f / wide * (index % 2 == 0 ? 1f : -1f);
            float angle = now * pace + index * 2.4f;
            Vector3 center = roost + new Vector3(Mathf.Sin(now * 0.031f + index) * 16f, index * 1.7f, Mathf.Cos(now * 0.027f + index * 2f) * 16f);
            float bob = Mathf.Sin(now * 0.37f + index * 1.9f);
            Vector3 place = center + new Vector3(Mathf.Sin(angle) * wide, bob * 1.6f, Mathf.Cos(angle) * wide * 0.7f);
            Vector3 course = new Vector3(Mathf.Cos(angle) * wide, bob * 0.6f, -Mathf.Sin(angle) * wide * 0.7f) * pace;
            birds[index].SetPositionAndRotation(place, Quaternion.LookRotation(course) * Quaternion.Euler(0f, 0f, pace > 0f ? -17f : 17f));
            float beat = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.56f, 0.74f, Mathf.PerlinNoise(now * 0.21f, index * 7.3f)));
            float flap = Mathf.Sin(now * 9.5f + index) * 26f * beat + Mathf.Sin(now * 0.9f + index) * 3f + 4f;
            wings[index * 2].localRotation = Quaternion.Euler(0f, 0f, -flap);
            wings[index * 2 + 1].localRotation = Quaternion.Euler(0f, 0f, flap);
        }
    }
}
