using UnityEngine;

namespace Ilhado
{
    public class EnemyDart : MonoBehaviour, IPoolable
    {
        const float hearing = 34f;

        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");

        public Renderer body;
        public TrailRenderer trail;
        public Color tone = Color.white;
        public GameObject endVfx;
        public SfxId endSound = SfxId.CrystalBreak;
        public float endVolume = 0.45f;
        public float endPitch = 1.7f;
        public float spin = 540f;

        Vector3 velocity;
        float left;
        float turn;
        bool flying;
        MaterialPropertyBlock block;

        public void OnSpawned()
        {
            flying = false;
            if (trail != null) trail.Clear();
        }

        public void OnDespawned() => flying = false;

        public void Launch(Vector3 speed, float seconds, Color tint)
        {
            Paint(tint);
            velocity = speed;
            left = seconds;
            turn = Random.value * 360f;
            flying = true;
            transform.rotation = Quaternion.LookRotation(speed);
            if (trail != null) trail.Clear();
        }

        void Paint(Color tint)
        {
            if (block == null) block = new MaterialPropertyBlock();
            block.SetColor(emissionId, body.sharedMaterial.GetColor(emissionId) * tint);
            body.SetPropertyBlock(block);
            if (trail == null) return;
            Color start = tone * tint;
            start.a = 0.85f;
            trail.startColor = start;
            start.a = 0f;
            trail.endColor = start;
        }

        void Update()
        {
            if (!flying) return;
            float dt = Mathf.Min(Time.deltaTime, left);
            transform.position += velocity * dt;
            turn += spin * dt;
            body.transform.localRotation = Quaternion.Euler(0f, 0f, turn);
            left -= dt;
            if (left > 0.0001f) return;
            flying = false;
            PlayerAgent local = Game.localPlayer;
            if (local != null && (local.transform.position - transform.position).sqrMagnitude < hearing * hearing)
            {
                if (endVfx != null) Vfx.Spawn(endVfx, transform.position, Quaternion.LookRotation(-velocity), transform.localScale.x);
                Sfx.PlayAt(endSound, transform.position, endVolume, endPitch * Random.Range(0.92f, 1.1f));
            }
            Pools.Despawn(gameObject);
        }
    }
}
