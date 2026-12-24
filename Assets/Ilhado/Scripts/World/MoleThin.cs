using UnityEngine;

namespace Ilhado
{
    public sealed class MoleThin
    {
        readonly ParticleSystem[] systems;
        readonly float[] rates;
        readonly ParticleSystem.Burst[][] bursts;
        float applied = 1f;

        public MoleThin(Component root)
        {
            systems = root.GetComponentsInChildren<ParticleSystem>(true);
            rates = new float[systems.Length];
            bursts = new ParticleSystem.Burst[systems.Length][];
            for (int i = 0; i < systems.Length; i++)
            {
                ParticleSystem.EmissionModule emission = systems[i].emission;
                rates[i] = emission.rateOverTimeMultiplier;
                bursts[i] = new ParticleSystem.Burst[emission.burstCount];
                emission.GetBursts(bursts[i]);
            }
        }

        public void Apply()
        {
            float share = GraphicsOptions.effectScale;
            if (Mathf.Approximately(share, applied)) return;
            applied = share;
            for (int i = 0; i < systems.Length; i++)
            {
                ParticleSystem.EmissionModule emission = systems[i].emission;
                emission.rateOverTimeMultiplier = rates[i] * share;
                for (int k = 0; k < bursts[i].Length; k++)
                {
                    ParticleSystem.Burst burst = bursts[i][k];
                    burst.count = Mathf.Max(1f, Mathf.Round(burst.count.constantMax * share));
                    emission.SetBurst(k, burst);
                }
            }
        }

        public void Silence()
        {
            for (int i = 0; i < systems.Length; i++) systems[i].Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
