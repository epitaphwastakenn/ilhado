using UnityEngine;

namespace Ilhado
{
    public class GalleonShot : MonoBehaviour, IPoolable
    {
        const float skim = 1.05f;
        const float furrowStep = 3.2f;

        public Transform ball;
        public GameObject furrowFx;
        public GameObject burstFx;
        public ParticleSystem trail;

        Vector3 origin;
        Vector3 direction;
        float startHeight;
        float reach;
        float speed;
        float travelled;
        float delay;
        float nextFurrow;
        float linger;
        bool flying;
        GalleonSea sea;

        public void OnSpawned()
        {
            flying = false;
            if (ball != null) ball.gameObject.SetActive(false);
        }

        public void OnDespawned()
        {
            flying = false;
            sea = null;
            if (trail != null) trail.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Launch(Vector3 muzzle, Vector3 lane, Vector3 way, float distance, float pace, float wait, GalleonSea water)
        {
            origin = lane;
            direction = way;
            startHeight = muzzle.y;
            reach = distance;
            speed = Mathf.Max(5f, pace);
            travelled = 0f;
            delay = wait;
            nextFurrow = 3f;
            linger = 0f;
            sea = water;
            flying = true;
            transform.SetPositionAndRotation(muzzle, Quaternion.LookRotation(way));
        }

        void Update()
        {
            if (!flying)
            {
                if (linger <= 0f) return;
                linger -= Time.deltaTime;
                if (linger <= 0f) Pools.Despawn(gameObject);
                return;
            }
            if (delay > 0f)
            {
                delay -= Time.deltaTime;
                return;
            }
            if (ball != null && !ball.gameObject.activeSelf)
            {
                ball.gameObject.SetActive(true);
                if (trail != null) trail.Play(true);
            }
            travelled = Mathf.Min(reach, travelled + speed * Time.deltaTime);
            Vector3 point = origin + direction * travelled;
            float floor = Game.terrain != null ? Game.terrain.GetHeight(point.x, point.z) : point.y;
            point.y = Mathf.Lerp(startHeight, floor + skim, Mathf.Clamp01(travelled / 7f));
            Vector3 step = point - transform.position;
            transform.position = point;
            if (step.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(step);
            if (travelled >= nextFurrow)
            {
                nextFurrow += furrowStep;
                var earth = new Vector3(point.x, floor + 0.1f, point.z);
                BossFx.Spawn(furrowFx, earth, transform.rotation, 1f);
                if (sea != null) sea.Kick(earth, 1.4f, 1.5f, 0.3f);
            }
            if (travelled < reach) return;
            flying = false;
            linger = 0.9f;
            if (ball != null) ball.gameObject.SetActive(false);
            if (trail != null) trail.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            BossFx.Spawn(burstFx, point, Quaternion.identity, 1f);
            BossFx.Sound(SfxId.RockBreak, point, 0.6f, Random.Range(0.75f, 0.9f), 80f);
            BossFx.Shake(point, 14f, 0.3f);
            if (sea != null) sea.Kick(new Vector3(point.x, floor, point.z), 2.2f, 3.6f, 0.7f);
        }
    }
}
