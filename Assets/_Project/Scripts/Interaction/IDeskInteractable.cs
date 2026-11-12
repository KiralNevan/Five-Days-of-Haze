namespace FiveDaysOfHaze.Interaction
{
    public interface IDeskInteractable
    {
        string ItemId { get; }

        void Interact();
    }
}
