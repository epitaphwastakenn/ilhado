using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        const float farmSeconds = 0.55f;

        FarmFx farmWork;
        float farmAge = 10f;

        public void PlayFarm(FarmFx kind)
        {
            farmWork = kind;
            farmAge = 0f;
        }

        void PoseFarm(float dt)
        {
            farmAge += dt;
            bool hoe = FarmRules.IsHoe(heldItem);
            if (hoe)
            {
                poseGrip = poseChest + new Vector3(0.14f, -0.16f, 0.32f);
                poseRotation = Quaternion.Euler(28f, -18f, 0f);
                poseLeftOnItem = true;
                poseLeftItem = new Vector3(0f, 0.3f, 0f);
                poseLeftBend = new Vector3(-0.7f, -0.8f, -0.3f);
            }
            if (farmAge >= farmSeconds || !FarmRules.Works(heldItem)) return;
            float t = farmAge / farmSeconds;
            float dip = Mathf.Sin(t * Mathf.PI);
            if (hoe)
            {
                float swing = t < 0.35f ? -Mathf.Sin(t / 0.35f * Mathf.PI * 0.5f) : Mathf.Lerp(-1f, 1f, Mathf.Clamp01((t - 0.35f) / 0.25f)) * (1f - Mathf.Clamp01((t - 0.7f) / 0.3f));
                poseGrip += new Vector3(0f, -0.16f * swing, 0.08f * Mathf.Abs(swing));
                poseRotation = Quaternion.Euler(28f + 52f * swing, -18f, 0f);
                return;
            }
            poseGrip += new Vector3(-0.04f, -0.12f, 0.14f) * dip;
            poseRotation = Quaternion.Euler(-15f + (farmWork == FarmFx.Water ? 46f : 30f) * dip, 0f, 0f);
        }
    }
}
