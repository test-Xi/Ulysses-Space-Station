using UnityEngine;

public class KeyboardInteractInput : MonoBehaviour, IInteractInput
{
    public KeyCode interactKey = KeyCode.E;

    public bool InteractPressed()
    {
        return Input.GetKeyDown(interactKey);
    }
}
