using UnityEngine;

public interface IInteractable
{
    bool CanInteract();
    void Interact(GameObject interactor);
    string GetPromptText();
}
