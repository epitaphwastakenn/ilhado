using UnityEngine;

namespace Ilhado
{
    public class MoleFx : MonoBehaviour, IPoolable
    {
        public ParticleSystem[] systems = new ParticleSystem[0];
        public ParticleSystem[] dusty = new ParticleSystem[0];
        public bool learns = true;
        public Light glow;
        public float glowPeak = 60f;
        public float glowSeconds = 1f;

        MoleThin thin;
        float age;

        void Awake() => thin = new MoleThin(this);

        public void OnSpawned()
        {
            age = 0f;
            thin.Apply();
            if (learns) MoleTone.Learn(transform.position);
            MoleTone.Stain(dusty);
            for (int i = 0; i < systems.Length; i++) systems[i].Play(false);
        }

        void Update()
        {
            if (glow == null) return;
            age += Time.deltaTime;
            float left = 1f - age / glowSeconds;
            glow.enabled = left > 0f;
            if (left <= 0f) return;
            float strength = glowPeak * left * left * Mathf.Clamp01(age * 12f);
            glow.intensity = strength;
            FxLights.Submit(glow.transform.position, glow.range, glow.color, strength * 0.4f);
        }

        public void OnDespawned()
        {
            if (glow != null) glow.enabled = false;
            thin.Silence();
        }
    }
}
