using UnityEngine;

namespace Ilhado
{
    public class FortalezaPorta : MonoBehaviour, IInteractable
    {
        public FortalezaRuina ruin;

        public string GetPrompt(PlayerAgent viewer) => CanInteract(viewer) ? "Bater na porta" : null;

        public bool CanInteract(PlayerAgent viewer) => ruin != null && ruin.answersDoor;

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer)) ruin.Knock();
        }
    }
}
