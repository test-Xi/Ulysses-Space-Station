using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimpleTestPlayerController : MonoBehaviour
{
    public Camera playerCamera;
    public PlayerInteractor playerInteractor;
    public float mouseSensitivity = 2f;
    public float moveSpeed = 5f;
    public float gravity = -20f;
    public float minPitch = -80f;
    public float maxPitch = 80f;

    private CharacterController characterController;
    private float pitch;
    private float verticalVelocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }

        if (playerInteractor == null)
        {
            playerInteractor = GetComponent<PlayerInteractor>();
        }
    }

    private void Start()
    {
        LockCursor();
    }

    private void Update()
    {
        UpdateCursor();

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            UpdateLook();
        }

        UpdateMovement();
    }

    private void UpdateCursor()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Input.GetMouseButtonDown(0))
        {
            LockCursor();
        }
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UpdateLook()
    {
        float yaw = Input.GetAxis("Mouse X") * mouseSensitivity;
        float pitchDelta = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(0f, yaw, 0f);

        if (playerCamera == null)
        {
            return;
        }

        pitch = Mathf.Clamp(pitch - pitchDelta, minPitch, maxPitch);
        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void UpdateMovement()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            horizontal -= 1f;
        }
        if (Input.GetKey(KeyCode.D))
        {
            horizontal += 1f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            vertical -= 1f;
        }
        if (Input.GetKey(KeyCode.W))
        {
            vertical += 1f;
        }

        Vector3 movement = transform.right * horizontal + transform.forward * vertical;
        movement = Vector3.ClampMagnitude(movement, 1f) * moveSpeed;

        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;
        movement.y = verticalVelocity;
        characterController.Move(movement * Time.deltaTime);
    }

    private void OnGUI()
    {
        GUIStyle centered = new GUIStyle(GUI.skin.label);
        centered.alignment = TextAnchor.MiddleCenter;
        centered.normal.textColor = Color.white;

        GUI.Label(
            new Rect((Screen.width - 30f) * 0.5f, (Screen.height - 30f) * 0.5f, 30f, 30f),
            "+",
            centered);

        GUI.Label(
            new Rect(20f, 15f, 720f, 24f),
            "WASD move | Mouse look | E interact | Esc unlock cursor | Click locks cursor");

        if (playerInteractor != null && !string.IsNullOrEmpty(playerInteractor.CurrentPrompt))
        {
            GUI.Label(
                new Rect((Screen.width - 600f) * 0.5f, Screen.height - 55f, 600f, 30f),
                playerInteractor.CurrentPrompt,
                centered);
        }
    }
}
