using System;
using UnityEngine;

public class SwitchController : InteractableBase
{
    public string switchId;
    public PowerSequencePuzzle powerPuzzle;
    public Transform switchTransform;
    public Vector3 onEulerAngles = new Vector3(-35f, 0f, 0f);
    public Vector3 offEulerAngles = new Vector3(35f, 0f, 0f);

    public bool IsOn { get; private set; }

    public event Action<SwitchController, bool> OnSwitchChanged;

    private Quaternion initialLocalRotation;

    private void Awake()
    {
        if (switchTransform == null)
        {
            switchTransform = transform;
        }

        initialLocalRotation = switchTransform.localRotation;
        ApplyVisualState();
    }

    public void SetState(bool value)
    {
        if (IsOn == value)
        {
            return;
        }

        IsOn = value;
        ApplyVisualState();

        if (OnSwitchChanged != null)
        {
            OnSwitchChanged(this, IsOn);
        }
    }

    public void Toggle()
    {
        SetState(!IsOn);

        if (powerPuzzle == null)
        {
            Debug.LogWarning(
                "SwitchController has no PowerSequencePuzzle reference.",
                this);
            return;
        }

        powerPuzzle.SubmitSwitch(switchId);
    }

    protected override void OnInteract(GameObject interactor)
    {
        Toggle();
    }

    private void ApplyVisualState()
    {
        if (switchTransform == null)
        {
            return;
        }

        switchTransform.localRotation = initialLocalRotation *
            Quaternion.Euler(IsOn ? onEulerAngles : offEulerAngles);
    }
}
