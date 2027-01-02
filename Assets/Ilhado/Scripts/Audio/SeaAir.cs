using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class SeaAir : MonoBehaviour
    {
        const float offshore = 70f;
        const float bellRange = 110f;

        SoundLoop swell;
        float senseTimer;
        float goal;
        float bellAt;

        public float level { get; private set; }

        void Update()
        {
            senseTimer -= Time.unscaledDeltaTime;
            if (senseTimer <= 0f)
            {
                senseTimer = 0.5f;
                goal = Sense();
            }
            level = Mathf.MoveTowards(level, goal, Time.deltaTime * 0.25f);
            if (swell == null && level > 0f)
            {
                swell = SoundLoop.Attach(transform, SfxId.WavesFar);
                swell.flat = true;
            }
            if (swell != null) swell.Set(level > 0.01f, level * 0.45f * GameSettings.ambienceVolume, 1f);
        }

        float Sense()
        {
            if (!Game.worldReady || Game.terrain == null || Game.terrain.biome == Biome.Cavern || WaterSurface.map == null || !WaterSurface.isReady || !SoundSpace.Listen()) return 0f;
            Vector3 ear = SoundSpace.ear;
            if (ear.y < WaterSurface.HeightAt(ear) || SeaMap.DepthAt(ear) < 1.5f || SeaMap.IsFresh(ear)) return 0f;
            Toll(ear);
            return Mathf.Clamp01(Mathf.Abs(SeaMap.ShoreAt(ear)) / offshore) * (1f - SoundSpace.shelter * 0.7f);
        }

        void Toll(Vector3 ear)
        {
            if (Time.time < bellAt) return;
            IReadOnlyList<SeaSpot> spots = SeaMap.spots;
            for (int i = 0; i < spots.Count; i++)
            {
                if (spots[i].kind != SeaSpotKind.Place || (spots[i].position - ear).sqrMagnitude > bellRange * bellRange) continue;
                Vector3 bell = spots[i].position;
                bell.y = WaterSurface.level + 1.5f;
                bellAt = Time.time + Random.Range(16f, 38f);
                Sfx.PlayAt(SfxId.BuoyBell, bell, 0.7f, Random.Range(0.97f, 1.03f));
                return;
            }
        }
    }
}
