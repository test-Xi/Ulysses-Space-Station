using System;
using UnityEngine;

public class EscapeZoneTrigger : InteractableBase
{
    public string requiredPuzzleId = "PasswordPuzzle";
    public bool triggerOnEnter = true;
    public bool triggerWhenDoorOpened = true;
    public DoorController escapeDoor;
    public string requiredInteractorTag = "Player";
    public string blockedPromptText = "需要先验证逃生舱密码";

    public event Action OnEscapeTriggered;
    public event Action<string> OnEscapeBlocked;

    private bool escapeTriggered;

    private void OnEnable()
    {
        if (escapeDoor != null)
        {
            escapeDoor.OnDoorOpened += HandleDoorOpened;
        }
    }

    private void OnDisable()
    {
        if (escapeDoor != null)
        {
            escapeDoor.OnDoorOpened -= HandleDoorOpened;
        }
    }

    private void Update()
    {
        if (escapeTriggered &&
            GameManager.Instance != null &&
            GameManager.Instance.CurrentGameState != GameState.Success)
        {
            escapeTriggered = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!triggerOnEnter || escapeTriggered || other == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(requiredInteractorTag) &&
            other.gameObject.tag != requiredInteractorTag)
        {
            return;
        }

        AttemptEscape();
    }

    public override bool CanInteract()
    {
        return base.CanInteract() && !escapeTriggered;
    }

    public override string GetPromptText()
    {
        if (!CanInteract())
        {
            return string.Empty;
        }

        if (GameManager.Instance != null &&
            !IsRequiredPuzzleSolved())
        {
            return blockedPromptText;
        }

        return promptText;
    }

    protected override void OnInteract(GameObject interactor)
    {
        if (!AttemptEscape())
        {
            RejectInteraction();
        }
    }

    private bool AttemptEscape()
    {
        if (escapeTriggered)
        {
            return false;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogWarning(
                "EscapeZoneTrigger cannot escape because GameManager.Instance is null.",
                this);
            RaiseBlocked("GameManager 不存在");
            return false;
        }

        if (!IsRequiredPuzzleSolved())
        {
            Debug.Log("Escape blocked: required password puzzle is not solved.", this);
            RaiseBlocked(blockedPromptText);
            return false;
        }

        GameManager.Instance.EscapeSuccess();

        if (!GameManager.Instance.IsSuccess)
        {
            Debug.LogWarning(
                "EscapeZoneTrigger was not accepted by GameManager. Check game state and puzzle completion.",
                this);
            RaiseBlocked("当前无法撤离");
            return false;
        }

        escapeTriggered = true;

        if (OnEscapeTriggered != null)
        {
            OnEscapeTriggered();
        }

        return true;
    }

    private void HandleDoorOpened(DoorController openedDoor)
    {
        if (triggerWhenDoorOpened)
        {
            AttemptEscape();
        }
    }

    private void RaiseBlocked(string reason)
    {
        if (OnEscapeBlocked != null)
        {
            OnEscapeBlocked(reason);
        }
    }

    private bool IsRequiredPuzzleSolved()
    {
        return string.IsNullOrEmpty(requiredPuzzleId) ||
               (GameManager.Instance != null &&
                GameManager.Instance.IsPuzzleSolved(requiredPuzzleId));
    }
}
