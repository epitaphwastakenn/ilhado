using UnityEngine;

namespace Ilhado
{
    public sealed class SecretDoorUse : MonoBehaviour, IInteractable
    {
        public SecretDoor door;

        string prompt;
        bool promptInside;
        bool promptCard;

        public string GetPrompt(PlayerAgent viewer)
        {
            if (viewer == null || door == null || door.isOpen) return null;
            bool inside = door.IsBehind(viewer.eyePosition);
            bool card = !inside && Carries(viewer);
            if (prompt != null && inside == promptInside && card == promptCard) return prompt;
            promptInside = inside;
            promptCard = card;
            string color = door.place.tone;
            prompt = inside ? "[E] Abrir por dentro" : card ? "[E] Passar o cartão " + color : "Trancada. Precisa do cartão " + color + ".";
            return prompt;
        }

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && door != null && !door.isOpen && SecretVault.instance != null && SecretVault.instance.IsSpawned;

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer)) SecretVault.instance.RequestOpenRpc((byte)door.index, viewer.eyePosition);
        }

        bool Carries(PlayerAgent viewer) => viewer.inventory != null && viewer.inventory.model != null && Game.items != null && viewer.inventory.model.Count(Game.items.IndexOf(SecretVault.CardId(door.place.tone))) > 0;
    }
}
