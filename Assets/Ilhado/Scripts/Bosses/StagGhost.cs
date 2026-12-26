using UnityEngine;

namespace Ilhado
{
    public class StagGhost : MonoBehaviour, IPoolable
    {
        public StagBody body;
        public StagLook look;
        public ParticleSystem wake;
        public float gatherTime = 0.95f;
        public float fadeTime = 0.85f;

        Vector3 from;
        Vector3 to;
        Vector3 way;
        float untilStart;
        float duration;
        float age;
        bool active;
        bool loosed;
        int beats;

        public void OnSpawned()
        {
            active = false;
            look.Restart();
            look.ShowSpirit(0f, 1f, 0f, Vector3.zero);
            if (wake != null) wake.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void OnDespawned() => active = false;

        public void Run(Vector3 start, Vector3 end, float wait, float seconds)
        {
            from = start;
            to = end;
            way = TundraBossKit.PlanarDirection(start, end, Vector3.forward);
            untilStart = wait;
            duration = Mathf.Max(0.2f, seconds);
            age = 0f;
            loosed = false;
            beats = 0;
            active = true;
            transform.SetPositionAndRotation(from, Quaternion.LookRotation(way, Vector3.up));
            body.Plant(transform);
            body.landed = Landed;
            TundraBossKit.Sound(SfxId.StagEcho, from + Vector3.up * 5f, 0.9f, 0.9f);
        }

        void Landed(int index, Vector3 point, float pace)
        {
            if (++beats % 2 == 0) return;
            StagFx library = StagFx.instance;
            if (library != null) BossFx.Spawn(library.print, point, Quaternion.LookRotation(way, Vector3.up), 1.5f);
        }

        void Update()
        {
            if (!active) return;
            float dt = Time.deltaTime;
            age += dt;
            float run = age - untilStart;
            bool runs = run >= 0f && run < duration;
            float share = Mathf.Clamp01(run / duration);
            Vector3 place = Vector3.Lerp(from, to, share);
            place.y = BossWorld.SurfaceHeight(new Vector3(place.x, transform.position.y, place.z), 1.6f);
            transform.position = place;
            float speed = TundraBossKit.PlanarDistance(from, to) / duration;
            StagPose pose = runs ? StagStance.Charge() : run < 0f ? StagStance.Aim(age, 1) : StagStance.Brake();
            body.Tick(runs ? way * speed : Vector3.zero, 0f, pose, null, dt);
            float gather = Mathf.Clamp01((age - (untilStart - gatherTime)) / gatherTime);
            float gone = Mathf.Clamp01((run - duration) / fadeTime);
            float melt = Mathf.Max((1f - gather) * 1.05f, gone * 1.1f);
            look.Show(gather * (1f - gone), runs ? 0.8f : 0.3f, 0f, dt);
            look.ShowSpirit(gather * (1f - gone * gone), melt, place.y, runs ? way * -2.4f : Vector3.zero);
            if (runs && !loosed)
            {
                loosed = true;
                if (wake != null) wake.Play(true);
                TundraBossKit.Sound(SfxId.StagDash, place + Vector3.up * 4f, 0.8f, 1.25f);
            }
            if (run >= duration && wake != null && wake.isEmitting) wake.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            if (run < duration + fadeTime + 0.6f) return;
            active = false;
            Pools.Despawn(gameObject);
        }
    }
}
