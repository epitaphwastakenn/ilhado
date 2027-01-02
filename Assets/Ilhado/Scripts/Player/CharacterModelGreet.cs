using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        const float greetSeconds = 1.9f;

        float greetTime = greetSeconds;
        float greetBlend;

        public void Greet() => greetTime = 0f;

        void UpdateGreet(float dt)
        {
            greetTime = Mathf.Min(greetSeconds, greetTime + dt);
            greetBlend = Approach(greetBlend, greetTime < greetSeconds - 0.35f && !isDead ? 1f : 0f, 9f, dt);
        }

        void PoseGreet()
        {
            if (greetBlend <= 0.001f) return;
            poseLeft = Vector3.Lerp(poseLeft, new Vector3(-0.43f + Mathf.Sin(greetTime * 13f) * 0.07f, 1.66f, 0.2f), greetBlend);
            poseLeftBend = Vector3.Lerp(poseLeftBend, new Vector3(-1f, -0.55f, 0.1f), greetBlend);
            if (greetBlend > 0.2f) poseLeftOnItem = false;
        }
    }
}
