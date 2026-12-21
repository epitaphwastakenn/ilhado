namespace Ilhado
{
    public interface IInteractable
    {
        string GetPrompt(PlayerAgent viewer);
        bool CanInteract(PlayerAgent viewer);
        void Interact(PlayerAgent viewer);
    }
}
