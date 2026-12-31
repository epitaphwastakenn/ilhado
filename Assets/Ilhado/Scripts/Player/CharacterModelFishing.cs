using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        const float rodLean = 38f;

        float rodPullWanted;
        float rodCastWanted;
        float rodPull;
        float rodCast;

        public void SetRodPull(float pull, float cast)
        {
            rodPullWanted = pull;
            rodCastWanted = cast;
        }

        void PoseRod(float dt)
        {
            if (!FishingRod.Holds(heldItem)) return;
            rodPull = Mathf.MoveTowards(rodPull, rodPullWanted, dt * 4f);
            rodCast = Mathf.MoveTowards(rodCast, rodCastWanted, dt * (rodCastWanted > rodCast ? 20f : 4f));
            float strain = rodPull;
            poseGrip = poseChest + new Vector3(0.15f, -0.2f + 0.06f * strain, 0.33f - 0.07f * strain + 0.08f * rodCast);
            poseRotation = Quaternion.Euler(rodLean - 26f * strain + 26f * rodCast + Mathf.Sin(clock * 21f) * 1.6f * Mathf.Clamp01(strain * 2f - 1f), -4f, 0f);
            if (strain <= 0.05f) return;
            poseLeftOnItem = true;
            poseLeftItem = new Vector3(0f, 0.24f * Mathf.Clamp01(strain * 3f), 0.012f);
            poseLeftBend = new Vector3(-0.7f, -0.8f, -0.3f);
        }
    }
}
