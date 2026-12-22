using UnityEngine;

namespace Ilhado
{
    public class LightningBolt : MonoBehaviour, IPoolable
    {
        static readonly int ageId = Shader.PropertyToID("_Age");
        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int seedId = Shader.PropertyToID("_Seed");

        public MeshRenderer body;
        public float lifetime = 0.75f;

        MaterialPropertyBlock block;
        float age;
        float power = 1f;
        float seed;
        bool alive;

        public void OnSpawned()
        {
            alive = false;
            if (body != null) body.enabled = false;
        }

        public void OnDespawned() => OnSpawned();

        public void Strike(Vector3 top, Vector3 foot, float strength, float roll)
        {
            Vector3 way = top - foot;
            float height = Mathf.Max(1f, way.magnitude);
            transform.SetPositionAndRotation(foot, Quaternion.FromToRotation(Vector3.up, way / height) * Quaternion.Euler(0f, roll * 360f, 0f));
            transform.localScale = Vector3.one * height;
            age = 0f;
            power = strength;
            seed = roll;
            alive = true;
            if (body != null) body.enabled = true;
            Paint();
        }

        void LateUpdate()
        {
            if (!alive) return;
            age += Time.deltaTime;
            if (age >= lifetime)
            {
                alive = false;
                Pools.Despawn(gameObject);
                return;
            }
            Paint();
        }

        void Paint()
        {
            if (body == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            block.SetFloat(ageId, age);
            block.SetFloat(powerId, power);
            block.SetFloat(seedId, seed);
            body.SetPropertyBlock(block);
        }
    }
}
