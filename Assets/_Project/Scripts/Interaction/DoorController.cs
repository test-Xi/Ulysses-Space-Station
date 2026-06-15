using System;
using UnityEngine;

public class DoorController : InteractableBase
{
    public bool isLocked;
    public string requiredPuzzleId;
    public bool autoUnlockWhenPuzzleSolved = true;
    public Transform doorTransform;
    public bool useRotation = true;
    public Vector3 openEulerAngles = new Vector3(0f, 90f, 0f);
    public Vector3 openOffset = new Vector3(0f, 2.5f, 0f);
    public float rotateSpeed = 120f;
    public float moveSpeed = 2f;
    public string lockedPromptText = "门已锁定";
    public string openPromptText = "开门";
    public string closePromptText = "关门";

    public bool IsOpen { get; private set; }

    public bool IsLocked
    {
        get { return isLocked; }
    }

    public event Action<DoorController> OnDoorOpened;
    public event Action<DoorController> OnDoorClosed;
    public event Action<DoorController> OnDoorLocked;
    public event Action<DoorController> OnDoorUnlocked;

    private Vector3 closedLocalPosition;
    private Quaternion closedLocalRotation;
    private bool warnedAboutMissingGameManager;

    private void Awake()
    {
        if (doorTransform == null)
        {
            doorTransform = transform;
        }

        closedLocalPosition = doorTransform.localPosition;
        closedLocalRotation = doorTransform.localRotation;

        if (!string.IsNullOrEmpty(requiredPuzzleId))
        {
            isLocked = true;
        }
    }

    private void Update()
    {
        RefreshLockState();
        UpdateDoorTransform();
    }

    public override bool CanInteract()
    {
        RefreshLockState();
        return base.CanInteract() && !IsLocked;
    }

    public override string GetPromptText()
    {
        RefreshLockState();

        if (!base.CanInteract())
        {
            return string.Empty;
        }

        if (IsLocked)
        {
            return lockedPromptText;
        }

        return IsOpen ? closePromptText : openPromptText;
    }

    public void Lock()
    {
        if (isLocked)
        {
            return;
        }

        isLocked = true;
        Close();

        if (OnDoorLocked != null)
        {
            OnDoorLocked(this);
        }
    }

    public void Unlock()
    {
        if (!isLocked)
        {
            return;
        }

        isLocked = false;

        if (OnDoorUnlocked != null)
        {
            OnDoorUnlocked(this);
        }
    }

    public void Open()
    {
        RefreshLockState();

        if (IsLocked || IsOpen)
        {
            return;
        }

        IsOpen = true;

        if (OnDoorOpened != null)
        {
            OnDoorOpened(this);
        }
    }

    public void Close()
    {
        if (!IsOpen)
        {
            return;
        }

        IsOpen = false;

        if (OnDoorClosed != null)
        {
            OnDoorClosed(this);
        }
    }

    public void ToggleDoor()
    {
        if (IsOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    protected override void OnInteract(GameObject interactor)
    {
        ToggleDoor();
    }

    private void RefreshLockState()
    {
        if (string.IsNullOrEmpty(requiredPuzzleId))
        {
            return;
        }

        if (GameManager.Instance == null)
        {
            if (!warnedAboutMissingGameManager)
            {
                warnedAboutMissingGameManager = true;
                Debug.LogWarning(
                    "DoorController requires GameManager to check puzzle lock state.",
                    this);
            }

            if (!isLocked)
            {
                Lock();
            }

            return;
        }

        warnedAboutMissingGameManager = false;
        bool puzzleSolved = GameManager.Instance.IsPuzzleSolved(requiredPuzzleId);

        if (!puzzleSolved && !isLocked)
        {
            Lock();
        }
        else if (puzzleSolved && autoUnlockWhenPuzzleSolved && isLocked)
        {
            Unlock();
        }
    }

    private void UpdateDoorTransform()
    {
        if (doorTransform == null)
        {
            return;
        }

        if (useRotation)
        {
            Quaternion targetRotation = IsOpen
                ? closedLocalRotation * Quaternion.Euler(openEulerAngles)
                : closedLocalRotation;

            doorTransform.localRotation = Quaternion.RotateTowards(
                doorTransform.localRotation,
                targetRotation,
                Mathf.Max(0f, rotateSpeed) * Time.deltaTime);
        }
        else
        {
            Vector3 targetPosition = IsOpen
                ? closedLocalPosition + openOffset
                : closedLocalPosition;

            doorTransform.localPosition = Vector3.MoveTowards(
                doorTransform.localPosition,
                targetPosition,
                Mathf.Max(0f, moveSpeed) * Time.deltaTime);
        }
    }
}
