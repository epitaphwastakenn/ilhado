using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        const float draftPull = 30f;
        const float draftGather = 1.5f;
        const float draftSwirl = 1.3f;
        const float draftVoice = 4f;

        float draftSoft;
        float draftHeard = -10f;

        public bool inDraft { get; private set; }

        void RideDraft(float dt)
        {
            Vector3 center = Vector3.zero;
            float lift = 0f;
            bool held = CavernUpdraft.all.Count > 0 && !localSwimming && CavernUpdraft.Feel(transform.position + Vector3.up * 0.5f, out lift, out center);
            if (held && !inDraft && Time.time - draftHeard > draftVoice)
            {
                draftHeard = Time.time;
                Sfx.PlayAt(SfxId.LumeDraft, transform.position, 0.8f, Random.Range(0.96f, 1.06f));
            }
            inDraft = held;
            if (held)
            {
                draftSoft = CavernUpdraft.softSeconds;
                softLanding = true;
                bool sinking = GameInput.gameplayEnabled && GameInput.crouchHeld && !gliding;
                if (sinking) lift = Mathf.Min(lift, -3.5f);
                verticalVelocity = Mathf.MoveTowards(verticalVelocity, lift, draftPull * dt);
                fallPeak = transform.position.y;
                if (!gliding && GameInput.move.sqrMagnitude < 0.04f && !localGrounded)
                {
                    Vector3 toward = center - transform.position;
                    toward.y = 0f;
                    Vector3 around = Vector3.Cross(Vector3.up, toward).normalized * draftSwirl;
                    horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, Vector3.ClampMagnitude(toward * draftGather, 3.5f) + around, 9f * dt);
                }
                if (!localGrounded || sinking || lift <= 0f) return;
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
