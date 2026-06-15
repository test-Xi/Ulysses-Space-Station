using System;
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    public Camera playerCamera;
    public Transform rayOrigin;
    public float interactDistance = 3f;
    public LayerMask interactLayers = ~0;

    public string CurrentPrompt { get; private set; }
    public IInteractable CurrentTarget { get; private set; }

    public event Action<string> OnPromptChanged;
    public event Action<IInteractable> OnTargetChanged;
    public event Action<IInteractable> OnInteracted;

    private IInteractInput interactInput;
    private bool warnedAboutRayOrigin;

    private void Awake()
    {
        CurrentPrompt = string.Empty;
        ResolveInput();
        ResolveRaySource();
    }

    private void Update()
    {
        RefreshTarget();

        if (interactInput == null)
        {
            ResolveInput();
        }

        if (interactInput != null && interactInput.InteractPressed())
        {
            TryInteract();
        }
    }

    public void TryInteract()
    {
        if (CurrentTarget == null || !CurrentTarget.CanInteract())
        {
            return;
        }

        IInteractable interactedTarget = CurrentTarget;
        interactedTarget.Interact(gameObject);

        if (OnInteracted != null)
        {
            OnInteracted(interactedTarget);
        }

        RefreshTarget();
    }

    private void RefreshTarget()
    {
        Transform source = ResolveRaySource();
        if (source == null)
        {
            SetCurrentTarget(null);
            return;
        }

        RaycastHit hit;
        Ray ray = new Ray(source.position, source.forward);

        if (!Physics.Raycast(
            ray,
            out hit,
            Mathf.Max(0f, interactDistance),
            interactLayers,
            QueryTriggerInteraction.Collide))
        {
            SetCurrentTarget(null);
            return;
        }

        SetCurrentTarget(FindInteractable(hit.collider));
    }

    private void ResolveInput()
    {
        MonoBehaviour[] behaviours = GetComponents<MonoBehaviour>();

        for (int i = 0; i < behaviours.Length; i++)
        {
            IInteractInput candidate = behaviours[i] as IInteractInput;
            if (candidate != null)
            {
                interactInput = candidate;
                return;
            }
        }

        interactInput = gameObject.AddComponent<KeyboardInteractInput>();
        Debug.LogWarning(
            "PlayerInteractor did not find an IInteractInput. KeyboardInteractInput was added automatically.",
            this);
    }

    private Transform ResolveRaySource()
    {
        if (rayOrigin != null)
        {
            return rayOrigin;
        }

        if (playerCamera != null)
        {
            return playerCamera.transform;
        }

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            playerCamera = mainCamera;
            return playerCamera.transform;
        }

        if (!warnedAboutRayOrigin)
        {
            warnedAboutRayOrigin = true;
            Debug.LogWarning(
                "PlayerInteractor needs a rayOrigin or playerCamera before it can detect interactions.",
                this);
        }

        return null;
    }

    private static IInteractable FindInteractable(Collider targetCollider)
    {
        if (targetCollider == null)
        {
            return null;
        }

        MonoBehaviour[] behaviours = targetCollider.GetComponentsInParent<MonoBehaviour>();

        for (int i = 0; i < behaviours.Length; i++)
        {
            if (behaviours[i] == null || !behaviours[i].isActiveAndEnabled)
            {
                continue;
            }

            IInteractable candidate = behaviours[i] as IInteractable;
            if (candidate != null)
            {
                return candidate;
            }
        }

        return null;
    }

    private void SetCurrentTarget(IInteractable target)
    {
        bool targetChanged = !ReferenceEquals(CurrentTarget, target);
        string nextPrompt = target != null ? target.GetPromptText() : string.Empty;
        nextPrompt = nextPrompt ?? string.Empty;
        bool promptChanged = CurrentPrompt != nextPrompt;

        CurrentTarget = target;
        CurrentPrompt = nextPrompt;

        if (targetChanged && OnTargetChanged != null)
        {
            OnTargetChanged(CurrentTarget);
        }

        if (promptChanged && OnPromptChanged != null)
        {
            OnPromptChanged(CurrentPrompt);
        }
    }
}
