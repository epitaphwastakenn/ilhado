using UnityEngine;

namespace Ilhado
{
    public class EnemyFuse : MonoBehaviour, IPoolable
    {
        public Transform stick;
        public ParticleSystem sparks;

        EnemyLobPath path;
        float age;
        float fuse;
        float hiss;
        Vector3 spin;
        bool lit;

        public void OnSpawned() => lit = false;

        public void OnDespawned()
        {
            lit = false;
            if (sparks != null) sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Launch(EnemyLobPath value, float rest)
        {
            path = value;
            fuse = rest;
            age = 0f;
            hiss = 0f;
            lit = true;
            spin = new Vector3(Random.Range(380f, 620f), Random.Range(-90f, 90f), Random.Range(-160f, 160f));
            stick.localRotation = Random.rotation;
            if (sparks != null) sparks.Play(true);
        }

        void Update()
        {
            if (!lit) return;
            age += Time.deltaTime;
            float t = Mathf.Clamp01(age / Mathf.Max(0.05f, path.seconds));
            transform.position = path.At(t);
            if (t < 1f) stick.Rotate(spin * Time.deltaTime, Space.Self);
            else
            {
                float bounce = Mathf.Abs(Mathf.Sin((age - path.seconds) * 11f)) * Mathf.Exp(-(age - path.seconds) * 7f) * 0.3f;
                transform.position = path.to + Vector3.up * (0.06f + bounce);
                stick.localRotation = Quaternion.Slerp(stick.localRotation, Quaternion.Euler(90f, path.to.x * 57f % 360f, 0f), Time.deltaTime * 14f);
            }
            hiss -= Time.deltaTime;
            if (hiss <= 0f)
            {
                hiss = 0.55f;
                Sfx.PlayAt(SfxId.BombHiss, transform.position, 0.8f, Mathf.Lerp(1.1f, 1.7f, age / (path.seconds + fuse)));
            }
            if (age < path.seconds + fuse) return;
            lit = false;
            Pools.Despawn(gameObject);
        }
    }
}
