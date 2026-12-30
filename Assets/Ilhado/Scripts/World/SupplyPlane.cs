using UnityEngine;

namespace Ilhado
{
    public class SupplyPlane : MonoBehaviour, IPoolable
    {
        public Transform[] propellers = new Transform[0];
        public Transform ramp;
        public Transform cargo;
        public Vector3 rampOpenEuler = new Vector3(-34f, 0f, 0f);
        public AudioSource engine;
        public float spinSpeed = 1500f;

        SoundMuffle muffle;

        public void OnSpawned() { }

        public void OnDespawned()
        {
            if (engine != null) engine.Stop();
        }

        public void Begin()
        {
            if (engine == null) return;
            engine.clip = StrikeAudio.Engine();
            engine.loop = true;
            engine.pitch = 0.78f;
            engine.volume = 0f;
            engine.Play();
        }

        public void Fly(Vector3 position, Quaternion rotation, float age, float open, bool loaded, float gain)
        {
            transform.SetPositionAndRotation(position, rotation);
            for (int i = 0; i < propellers.Length; i++) propellers[i].localRotation = Quaternion.Euler(0f, 0f, (age * spinSpeed * (i < 2 ? 1f : -1f) + i * 37f) % 360f);
            if (ramp != null) ramp.localRotation = Quaternion.Euler(rampOpenEuler * open);
            if (cargo != null && cargo.gameObject.activeSelf != loaded) cargo.gameObject.SetActive(loaded);
            if (engine == null) return;
            if (muffle == null) engine.TryGetComponent(out muffle);
            engine.volume = gain * (muffle != null ? muffle.gain : 1f);
        }
    }
}
