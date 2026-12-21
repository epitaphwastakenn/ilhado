using UnityEngine;

namespace Ilhado
{
    public class FallingBomb : MonoBehaviour, IPoolable
    {
        public AudioSource whistle;
        public Transform body;

        public void OnSpawned()
        {
        }

        public void OnDespawned()
        {
            if (whistle != null) whistle.Stop();
        }

        public void Begin(bool loud, float age)
        {
            if (whistle == null || !loud) return;
            whistle.clip = StrikeAudio.Whistle();
            whistle.pitch = Random.Range(0.9f, 1.1f);
            whistle.time = Mathf.Clamp(age, 0f, whistle.clip.length - 0.05f);
            whistle.Play();
        }

        public void Fly(Vector3 position, Vector3 velocity, float age)
        {
            transform.position = position;
            if (velocity.sqrMagnitude > 0.00001f) transform.rotation = Quaternion.LookRotation(velocity.normalized, Vector3.up);
            if (body != null) body.localRotation = Quaternion.Euler(0f, 0f, age * 130f);
        }
    }
}
