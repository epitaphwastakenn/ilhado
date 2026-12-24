using UnityEngine;

namespace Ilhado
{
    public sealed class SecretPaper : MonoBehaviour, IInteractable
    {
        public string paperId;

        public string GetPrompt(PlayerAgent viewer) => viewer == null || string.IsNullOrEmpty(paperId) || !Sees(viewer) ? null : "[E] Ler";

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && !string.IsNullOrEmpty(paperId) && Sees(viewer);

        bool Sees(PlayerAgent viewer) => Vector3.Dot(transform.up, viewer.eyePosition - transform.position) > 0f && !GroundLoot.Blocked(viewer, transform.position);

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer) || Game.ui == null) return;
            bool fresh = SecretJournal.Learn(paperId);
            Game.ui.OpenPaper(paperId, fresh);
        }
    }
}
