namespace PureEther.States.Interfaces
{
    public interface IInteractable
    {
        string ActionText { get; }
        bool CanInteract { get; }
    }
}