using UnityEngine;

namespace Ilhado
{
    public class BerryBush : MonoBehaviour, IInteractable
    {
        public ResourceNode node;

        void Awake()
        {
            if (node == null) node = GetComponentInParent<ResourceNode>();
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            if (node == null) return null;
            return node.isDepleted ? "Sem frutinhas (crescendo...)" : "[E] Colher frutinhas";
        }

        public bool CanInteract(PlayerAgent viewer)
        {
            return node != null && !node.isDepleted && viewer != null && viewer.isAlive && Game.resources != null && Game.resources.IsSpawned;
        }

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer)) return;
            Game.resources.RequestInteractNodeRpc(node.nodeId);
        }
    }
}
