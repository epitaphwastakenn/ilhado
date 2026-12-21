using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(95)]
    [DisallowMultipleComponent]
    public class SurfSpray : MonoBehaviour
    {
        const float inland = 45f;
        const float slamGap = 1.9f;
        const int slamMemory = 8;
        const float slamHeight = 0.06f;

        public GameObject template;
        public float reach = 40f;
        public float dropRate = 190f;
        public float mistRate = 75f;
        public float slamRate = 24f;

        readonly Vector4[] slams = new Vector4[slamMemory];
        ParticleSystem drops;
        ParticleSystem mist;
        float dropDebt;
        float mistDebt;
        float slamDebt;
        int slamSlot;

        public int emitted { get; private set; }
        public int slammed { get; private set; }

        void LateUpdate()
        {
            if (!WaterSurface.isReady || !CombatLibrary.canRender) return;
            PlayerAgent player = Game.localPlayer;
            if (player == null || player.cameraRig == null || player.cameraRig.worldCamera == null) return;
            Transform eye = player.cameraRig.worldCamera.transform;
            Vector3 center = eye.position;
            float shore = WaterSurface.map.Sample(center.x, center.z).shore;
            if (Mathf.Abs(shore) > inland || center.y > WaterSurface.level + 30f || !Prepare()) return;
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            Vector3 forward = eye.forward;
            forward.y = 0f;
            forward.Normalize();
            dropDebt += dropRate * dt;
            mistDebt += mistRate * dt;
            slamDebt += slamRate * dt;
            for (; dropDebt >= 1f; dropDebt--) Throw(center, forward, false);
            for (; mistDebt >= 1f; mistDebt--) Throw(center, forward, true);
            for (; slamDebt >= 1f; slamDebt--) Slam(center, forward);
        }

        bool Prepare()
        {
            if (drops != null) return true;
            if (template == null) return false;
            GameObject clone = Instantiate(template, transform);
            ParticleSystem[] systems = clone.GetComponentsInChildren<ParticleSystem>(true);
            if (systems.Length < 2) return false;
            drops = systems[0];
            mist = systems[1];
            return true;
        }

        Vector3 Around(Vector3 center, Vector3 forward)
        {
            float angle = Random.Range(-75f, 75f) * Mathf.Deg2Rad;
            float distance = reach * Mathf.Sqrt(Random.Range(0.01f, 1f));
            float sin = Mathf.Sin(angle);
            float cos = Mathf.Cos(angle);
            return center + new Vector3(forward.x * cos + forward.z * sin, 0f, forward.z * cos - forward.x * sin) * distance;
        }

        void Throw(Vector3 center, Vector3 forward, bool cloud)
        {
            float phase = cloud ? Random.Range(0.97f, 1.05f) : Random.Range(0.955f, 0.99f);
            if (!WaterSurface.Breaker(Around(center, forward), phase, Random.value, out Vector3 crest, out Vector3 shoreward, out float strength)) return;
            if (Random.value > strength) return;
            var particle = new ParticleSystem.EmitParams();
            Vector3 along = new Vector3(shoreward.z, 0f, -shoreward.x) * Random.Range(-0.7f, 0.7f);
            if (cloud)
            {
                particle.position = crest + Vector3.up * Random.Range(-0.06f, 0.1f);
                particle.velocity = shoreward * Random.Range(1.6f, 2.8f) + Vector3.up * Random.Range(0.05f, 0.42f) + along;
                particle.startLifetime = Random.Range(0.45f, 0.95f);
                particle.startSize3D = new Vector3(Random.Range(0.9f, 1.9f), Random.Range(0.26f, 0.55f), 1f) * Mathf.Lerp(0.7f, 1.15f, strength);
                mist.Emit(particle, 1);
            }
            else
            {
                particle.position = crest + Vector3.up * Random.Range(0f, 0.12f);
                particle.velocity = shoreward * Random.Range(2.2f, 4.2f) + Vector3.up * Random.Range(0.7f, 2.6f) * Mathf.Lerp(0.7f, 1.1f, strength) + along;
                particle.startLifetime = Random.Range(0.3f, 0.7f);
                particle.startSize = Random.Range(0.025f, 0.085f);
                drops.Emit(particle, 1);
            }
            emitted++;
        }

        void Slam(Vector3 center, Vector3 forward)
        {
            Vector3 near = Around(center, forward);
            WaterPoint point = WaterSurface.map.Sample(near.x, near.z);
            if (point.open < 0.45f || point.beach > 0.4f || Mathf.Abs(point.shore) > 14f || !WaterSurface.Seaward(near, out Vector3 seaward)) return;
            Vector3 spot = near + seaward * (0.7f - point.shore);
            float height = WaterSurface.HeightAt(spot) - WaterSurface.level;
            if (height < slamHeight) return;
            for (int i = 0; i < slamMemory; i++)
            {
                if (Time.time - slams[i].w < slamGap && new Vector2(slams[i].x - spot.x, slams[i].z - spot.z).sqrMagnitude < 20f) return;
            }
            slams[slamSlot] = new Vector4(spot.x, 0f, spot.z, Time.time);
            slamSlot = (slamSlot + 1) % slamMemory;
            slammed++;
            float power = Mathf.InverseLerp(slamHeight, 0.2f, height) * point.open;
            spot.y = WaterSurface.level + height;
            var along = new Vector3(seaward.z, 0f, -seaward.x);
            int count = Mathf.RoundToInt(Mathf.Lerp(12f, 34f, power));
            for (int i = 0; i < count; i++)
            {
                var drop = new ParticleSystem.EmitParams { position = spot + along * Random.Range(-1.3f, 1.3f), velocity = Vector3.up * Random.Range(1.2f, Mathf.Lerp(2.6f, 5.2f, power)) + seaward * Random.Range(-0.2f, 1.6f) + along * Random.Range(-0.8f, 0.8f) };
                drop.startLifetime = Random.Range(0.45f, 0.95f);
                drop.startSize = Random.Range(0.03f, 0.1f);
                drops.Emit(drop, 1);
            }
            for (int i = 0; i < 4; i++)
            {
                var puff = new ParticleSystem.EmitParams { position = spot + along * Random.Range(-1f, 1f) + Vector3.up * 0.2f, velocity = Vector3.up * Random.Range(0.5f, 1.5f) + seaward * Random.Range(0.1f, 0.7f) };
                puff.startLifetime = Random.Range(0.7f, 1.3f);
                puff.startSize3D = new Vector3(Random.Range(0.8f, 1.5f), Random.Range(0.5f, 0.95f), 1f) * Mathf.Lerp(0.8f, 1.3f, power);
                mist.Emit(puff, 1);
            }
        }
    }
}
