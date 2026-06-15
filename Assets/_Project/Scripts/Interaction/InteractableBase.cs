using System;
using UnityEngine;

public class InteractableBase : MonoBehaviour, IInteractable
{
    public string promptText = "交互";
    public bool interactable = true;
    public bool oneShot;

    public bool HasInteracted { get; private set; }

    public event Action<InteractableBase> OnInteracted;

    private bool interactionAccepted;

    public virtual bool CanInteract()
    {
        return interactable && (!oneShot || !HasInteracted);
    }

    public virtual string GetPromptText()
    {
        return CanInteract() ? promptText : string.Empty;
    }

    public virtual void Interact(GameObject interactor)
    {
        if (!CanInteract())
        {
            return;
        }

        interactionAccepted = true;
        OnInteract(interactor);

        if (!interactionAccepted)
        {
            return;
        }

        HasInteracted = true;

        if (OnInteracted != null)
        {
            OnInteracted(this);
        }
    }

    public void SetInteractable(bool value)
    {
        interactable = value;
    }

    protected virtual void OnInteract(GameObject interactor)
    {
    }

    protected void RejectInteraction()
    {
        interactionAccepted = false;
    }
}
