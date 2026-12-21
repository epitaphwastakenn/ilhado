using UnityEngine;

namespace Ilhado
{
    public class StrikePlane : MonoBehaviour, IPoolable
    {
        public Transform propeller;
        public GameObject[] stores = new GameObject[0];
        public AudioSource engine;
        public TrailRenderer[] trails = new TrailRenderer[0];
        public float spinSpeed = 1900f;

        public void OnSpawned()
        {
            for (int i = 0; i < stores.Length; i++) stores[i].SetActive(true);
        }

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

        public void SetStore(int index, bool attached)
        {
            if (index >= 0 && index < stores.Length && stores[index].activeSelf != attached) stores[index].SetActive(attached);
        }

        public void Fly(Vector3 position, Quaternion rotation, float age, float end)
        {
            transform.SetPositionAndRotation(position, rotation);
            if (propeller != null) propeller.localRotation = Quaternion.Euler(0f, 0f, age * spinSpeed % 360f);
            if (engine != null) engine.volume = Mathf.Clamp01(age / 1.2f) * Mathf.Clamp01((end - age) / 1.5f);
        }
    }
}
