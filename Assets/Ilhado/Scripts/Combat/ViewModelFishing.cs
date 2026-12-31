using UnityEngine;

namespace Ilhado
{
    public partial class ViewModel
    {
        const float castSeconds = 0.62f;

        static readonly Vector3 rodRest = new Vector3(0.02f, -0.02f, 0.02f);
        static readonly Vector3 rodBack = new Vector3(-58f, 6f, 10f);
        static readonly Vector3 rodAhead = new Vector3(26f, -3f, -4f);
        static readonly Vector3 rodLift = new Vector3(-2.5f, 0f, 2f);

        float rodPull;

        bool holdsRod => weapon != null && FishingRod.Holds(weapon.heldItem);

        void PoseRod(float dt, ref Vector3 targetPosition, ref Vector3 targetRotation)
        {
            FishFight fight = holdsRod ? FishingRod.fight : null;
            rodPull = Mathf.MoveTowards(rodPull, fight != null ? FishingRod.pulling ? 1f : 0.35f : 0f, dt * 4f);
            if (!holdsRod) return;
            targetPosition += rodRest;
            float cast = FishingRod.castAge / castSeconds;
            if (cast < 1f)
            {
                targetRotation += Keyframes(cast, 0.34f, 0.56f, rodBack, rodAhead);
                targetPosition += Keyframes(cast, 0.34f, 0.56f, new Vector3(0.02f, 0.05f, -0.07f), new Vector3(-0.02f, -0.02f, 0.09f));
            }
            float hook = FishingRod.hookAge / 0.45f;
            if (hook < 1f) targetRotation += new Vector3(-20f, 0f, 3f) * Mathf.Sin(hook * Mathf.PI);
            float pull = Smooth(rodPull);
            if (pull <= 0f) return;
            float strain = fight != null ? fight.tension : 0f;
            float shake = strain > 0.7f ? (strain - 0.7f) * 3f : 0f;
            targetRotation += rodLift * pull + new Vector3(Mathf.Sin(Time.time * 41f), Mathf.Sin(Time.time * 33f + 1f), 0f) * (1.6f * shake);
            targetPosition += new Vector3(-0.015f, -0.01f, -0.04f) * pull;
        }
    }
}
