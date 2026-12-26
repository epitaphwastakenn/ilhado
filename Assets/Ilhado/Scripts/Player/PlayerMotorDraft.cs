using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        const float draftPull = 30f;

        float draftSoft;

        public bool inDraft { get; private set; }

        void RideDraft(float dt)
        {
            float lift = CavernUpdraft.all.Count > 0 && !localSwimming ? CavernUpdraft.Lift(transform.position + Vector3.up * 0.5f) : 0f;
            inDraft = lift > 0f;
            if (inDraft)
            {
                draftSoft = CavernUpdraft.softSeconds;
                softLanding = true;
                if (gliding) return;
                verticalVelocity = Mathf.MoveTowards(verticalVelocity, lift, draftPull * dt);
                if (!localGrounded) return;
                launched = true;
                localGrounded = false;
                return;
            }
            if (draftSoft <= 0f) return;
            draftSoft -= dt;
            if (localGrounded) draftSoft = 0f;
            else if (draftSoft > 0f) softLanding = true;
            else
            {
                softLanding = false;
                fallPeak = transform.position.y;
            }
        }
    }
}
