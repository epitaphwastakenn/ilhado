using UnityEngine;

namespace Ilhado
{
    public class StrikePlane : MonoBehaviour, IPoolable
    {
        public Transform[] propellers = new Transform[0];
        public AudioSource engine;
        public TrailRenderer[] trails = new TrailRenderer[0];
        public float spinSpeed = 1900f;

        SoundMuffle muffle;

        public void OnSpawned() { }

        public void OnDespawned()
        {
            if (engine != null) engine.Stop();
            for (int i = 0; i < trails.Length; i++)
            {
                trails[i].emitting = false;
                trails[i].Clear();
            }
        }

        public void Begin(int index)
        {
            bool day = Game.world == null || !Game.world.isNight;
            for (int i = 0; i < trails.Length; i++)
            {
                trails[i].Clear();
                trails[i].emitting = day;
            }
            if (engine == null || index > 1) return;
            engine.clip = StrikeAudio.Engine();
            engine.loop = true;
            engine.pitch = index == 0 ? 1f : 0.93f;
            engine.volume = 0f;
            engine.time = index * 0.37f;
            engine.Play();
        }

        public void Fly(Vector3 position, Quaternion rotation, float age, float end)
        {
            transform.SetPositionAndRotation(position, rotation);
            for (int i = 0; i < propellers.Length; i++) propellers[i].localRotation = Quaternion.Euler(0f, 0f, (age * spinSpeed + i * 47f) % 360f);
            if (engine == null) return;
            if (muffle == null) engine.TryGetComponent(out muffle);
            engine.volume = Mathf.Clamp01(age / 1.2f) * Mathf.Clamp01((end - age) / 1.5f) * (muffle != null ? muffle.gain : 1f);
        }
    }
}
