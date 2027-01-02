using UnityEngine;

namespace Ilhado
{
    public sealed class VolcanoRock : MonoBehaviour, IPoolable
    {
        static readonly int heatId = Shader.PropertyToID("_Heat");
        const float whistleFrom = 2.1f;
        const float whistleReach = 34f;

        public Transform stone;
        public MeshRenderer skin;
        public ParticleSystem trail;
        public ParticleSystem fire;
        public Light lamp;

        MaterialPropertyBlock block;
        Vector3 axis;
        float size;
        bool whistled;

        public void OnSpawned() => whistled = false;

        public void OnDespawned()
        {
            trail.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            fire.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            lamp.enabled = false;
        }

        public void Launch(float scale)
        {
            size = scale;
            axis = Random.onUnitSphere;
            stone.localScale = Vector3.one * scale;
            Paint(1f);
            trail.Clear(true);
            trail.Play();
            fire.Play();
            lamp.enabled = false;
        }

        void Paint(float heat)
        {
            if (block == null) block = new MaterialPropertyBlock();
            block.SetFloat(heatId, heat);
            skin.SetPropertyBlock(block);
        }

        public void Fly(Vector3 spot, float turn, float left, Vector3 land)
        {
            transform.position = spot;
            stone.Rotate(axis, turn, Space.World);
            if (whistled || left > whistleFrom) return;
            whistled = true;
            if ((WeatherLook.eye - land).sqrMagnitude < whistleReach * whistleReach) Sfx.PlayAt(SfxId.TomeFall, Vector3.Lerp(spot, land, 0.6f), 1f, 0.8f, 70f);
        }

        public void Land(Vector3 point)
        {
            transform.position = point + Vector3.up * (0.12f * size);
            trail.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            lamp.enabled = true;
        }

        public void Cool(float share)
        {
            Paint(1f - WeatherPlan.Smooth(share * 1.25f));
            lamp.intensity = 5f * size * Mathf.Clamp01(1f - share * 1.6f);
            if (share > 0.35f && fire.isPlaying) fire.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            stone.localScale = Vector3.one * (size * (1f - WeatherPlan.Smooth((share - 0.82f) / 0.18f)));
        }
    }
}
