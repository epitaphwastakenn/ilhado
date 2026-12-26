using UnityEngine;

namespace Ilhado
{
    public partial class AirstrikeSystem
    {
        static void AnimateCavern(Show show, float age)
        {
            StrikeData strike = show.strike;
            Vector3 target = strike.target;
            TerrainGenerator terrain = Game.terrain;
            float roof = terrain.CeilingAt(target.x, target.z);
            float glow = Mathf.Clamp01(age / 1.6f) * Mathf.Clamp01((StrikePlan.lastImpact + 1.2f - age) / 2f);
            if (glow > 0f) CavernRoof.Mark(strike.seed, new Vector3(target.x, roof, target.z), 0f, glow * (0.72f + 0.2f * Mathf.Sin(age * 9f)), StrikePlan.radius * 1.5f);
            for (int i = 0; i < show.spikes.Length; i++)
            {
                if (show.fallen[i]) continue;
                StrikeBomb bomb = StrikePlan.Bomb(strike, i);
                if (show.spikes[i] == null)
                {
                    if (age > bomb.impact)
                    {
                        show.fallen[i] = true;
                        continue;
                    }
                    Vector3 floor = StrikePlan.Ground(bomb.x, bomb.z, strike.altitude - 4f);
                    show.spikes[i] = CavernSpike.Take(new Vector3(bomb.x, terrain.CeilingAt(bomb.x, bomb.z) - 1f, bomb.z), floor, bomb.heavy ? 1.75f : 0.8f + 0.45f * WorldNoise.Hash01(i, 9, strike.seed), strike.seed + i * 31);
                }
                if (show.spikes[i].Pose(age, bomb.impact, bomb.heavy || i % 4 == 1)) continue;
                show.fallen[i] = true;
                show.spikes[i] = null;
            }
        }

        static void DropSpikes(Show show)
        {
            for (int i = 0; i < show.spikes.Length; i++)
            {
                if (show.spikes[i] != null) show.spikes[i].Release();
                show.spikes[i] = null;
            }
        }
    }
}
