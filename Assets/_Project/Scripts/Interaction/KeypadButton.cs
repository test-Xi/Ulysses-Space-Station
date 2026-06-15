using UnityEngine;

public enum KeypadButtonType
{
    Digit,
    Clear,
    Submit
}

public class KeypadButton : InteractableBase
{
    public KeypadController keypad;
    public KeypadButtonType buttonType;
    public string digit;

    protected override void OnInteract(GameObject interactor)
    {
        if (keypad == null)
        {
            Debug.LogWarning("KeypadButton has no KeypadController reference.", this);
            RejectInteraction();
            return;
        }

        switch (buttonType)
        {
            case KeypadButtonType.Digit:
                keypad.AddDigit(digit);
                break;
            case KeypadButtonType.Clear:
                keypad.ClearInput();
                break;
            case KeypadButtonType.Submit:
                keypad.SubmitCode();
                break;
        }
    }
}
