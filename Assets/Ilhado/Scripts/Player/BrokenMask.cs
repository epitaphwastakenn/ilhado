using UnityEngine;

namespace Ilhado
{
    public class BrokenMask : MonoBehaviour, IPoolable
    {
        const float shrinkTime = 0.7f;

        public Rigidbody body;
        public float lifetime = 9f;
        public Vector3 push = new Vector3(0f, 0.4f, 0.75f);
        public Vector3 tumble = new Vector3(-2.6f, 1.2f, 1.5f);

        Vector3 fullScale;
        float age;

        void Awake() => fullScale = transform.localScale;

        public void OnSpawned()
        {
            age = 0f;
            transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            transform.localScale = fullScale;
            body.position = transform.position;
            body.rotation = transform.rotation;
            body.linearVelocity = transform.TransformDirection(push);
            body.angularVelocity = transform.TransformDirection(Vector3.Scale(tumble, new Vector3(1f, Random.Range(-1f, 1f), Random.Range(-1f, 1f))));
        }

        public void OnDespawned() { }

        void Update()
        {
            age += Time.deltaTime;
            float left = lifetime - age;
            if (left < shrinkTime) transform.localScale = fullScale * Mathf.Clamp01(left / shrinkTime);
        }
    }
}
