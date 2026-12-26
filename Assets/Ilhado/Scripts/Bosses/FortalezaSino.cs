using UnityEngine;

namespace Ilhado
{
    public class FortalezaSino : MonoBehaviour, IInteractable
    {
        public FortalezaViva castle;

        public string GetPrompt(PlayerAgent viewer)
        {
            if (castle == null || !castle.bellAnswers) return null;
            return castle.bellRests ? "O sino ainda vibra" : "Tocar o sino";
        }

        public bool CanInteract(PlayerAgent viewer) => castle != null && castle.bellAnswers && !castle.bellRests;

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer)) castle.RequestRingRpc();
        }
    }
}
