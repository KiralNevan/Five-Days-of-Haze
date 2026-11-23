namespace FiveDaysOfHaze.Interaction
{
    public interface IAssistantInteractable
    {
        string InteractionLabel { get; }

        void Interact();
    }
}
