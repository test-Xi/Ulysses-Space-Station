using UnityEngine;

public class InteractionTestRuntime : MonoBehaviour
{
    public PlayerInteractor playerInteractor;
    public PowerSequencePuzzle powerPuzzle;
    public AlarmSequencePuzzle alarmPuzzle;
    public KeypadController keypad;
    public DoorController escapeDoor;
    public EscapeZoneTrigger escapeZone;

    public SwitchController[] powerSwitches;
    public ButtonController[] alarmButtons;
    public KeypadButton[] keypadButtons;

    public TextMesh powerStatus;
    public TextMesh alarmStatus;
    public TextMesh passwordStatus;
    public TextMesh escapeStatus;

    private int previousPowerStep;
    private int previousAlarmStep;
    private bool startupLogged;

    private void Start()
    {
        Subscribe();
        RefreshStatusText();
        Debug.Log("[InteractionTest] Runtime logger ready. Use the official PlayerInteractor E interaction chain.");
    }

    private void Update()
    {
        if (!startupLogged &&
            GameManager.Instance != null &&
            GameManager.Instance.CurrentGameState == GameState.Playing)
        {
            startupLogged = true;
            Debug.Log("[InteractionTest] GameManager.StartGame active.");

            if (TimerManager.Instance != null)
            {
                Debug.Log(
                    "[InteractionTest] Timer running: " +
                    TimerManager.Instance.GetFormattedRemainingTime());
            }
        }

        RefreshStatusText();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        if (playerInteractor != null)
        {
            playerInteractor.OnInteracted += HandleInteracted;
        }

        if (powerPuzzle != null)
        {
            previousPowerStep = powerPuzzle.CurrentStep;
            powerPuzzle.OnPowerProgressChanged += HandlePowerProgress;
            powerPuzzle.OnPowerPuzzleSolved += HandlePowerSolved;
        }

        if (alarmPuzzle != null)
        {
            previousAlarmStep = alarmPuzzle.CurrentStep;
            alarmPuzzle.OnAlarmProgressChanged += HandleAlarmProgress;
            alarmPuzzle.OnAlarmWrongInput += HandleAlarmWrongInput;
            alarmPuzzle.OnAlarmPuzzleSolved += HandleAlarmSolved;
        }

        if (keypad != null)
        {
            keypad.OnInputChanged += HandleKeypadInput;
            keypad.OnWrongCode += HandleWrongCode;
            keypad.OnSolved += HandlePasswordSolved;
        }

        if (escapeDoor != null)
        {
            escapeDoor.OnDoorUnlocked += HandleDoorUnlocked;
            escapeDoor.OnDoorOpened += HandleDoorOpened;
        }

        if (escapeZone != null)
        {
            escapeZone.OnEscapeTriggered += HandleEscapeTriggered;
            escapeZone.OnEscapeBlocked += HandleEscapeBlocked;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPuzzleSolved += HandleGameManagerPuzzleSolved;
            GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
        }

        SubscribePowerSwitches(true);
        SubscribeAlarmButtons(true);
        SubscribeKeypadButtons(true);
    }

    private void Unsubscribe()
    {
        if (playerInteractor != null)
        {
            playerInteractor.OnInteracted -= HandleInteracted;
        }

        if (powerPuzzle != null)
        {
            powerPuzzle.OnPowerProgressChanged -= HandlePowerProgress;
            powerPuzzle.OnPowerPuzzleSolved -= HandlePowerSolved;
        }

        if (alarmPuzzle != null)
        {
            alarmPuzzle.OnAlarmProgressChanged -= HandleAlarmProgress;
            alarmPuzzle.OnAlarmWrongInput -= HandleAlarmWrongInput;
            alarmPuzzle.OnAlarmPuzzleSolved -= HandleAlarmSolved;
        }

        if (keypad != null)
        {
            keypad.OnInputChanged -= HandleKeypadInput;
            keypad.OnWrongCode -= HandleWrongCode;
            keypad.OnSolved -= HandlePasswordSolved;
        }

        if (escapeDoor != null)
        {
            escapeDoor.OnDoorUnlocked -= HandleDoorUnlocked;
            escapeDoor.OnDoorOpened -= HandleDoorOpened;
        }

        if (escapeZone != null)
        {
            escapeZone.OnEscapeTriggered -= HandleEscapeTriggered;
            escapeZone.OnEscapeBlocked -= HandleEscapeBlocked;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPuzzleSolved -= HandleGameManagerPuzzleSolved;
            GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
        }

        SubscribePowerSwitches(false);
        SubscribeAlarmButtons(false);
        SubscribeKeypadButtons(false);
    }

    private void SubscribePowerSwitches(bool subscribe)
    {
        if (powerSwitches == null)
        {
            return;
        }

        for (int i = 0; i < powerSwitches.Length; i++)
        {
            if (powerSwitches[i] == null)
            {
                continue;
            }

            if (subscribe)
            {
                powerSwitches[i].OnInteracted += HandlePowerSwitchInteracted;
            }
            else
            {
                powerSwitches[i].OnInteracted -= HandlePowerSwitchInteracted;
            }
        }
    }

    private void SubscribeAlarmButtons(bool subscribe)
    {
        if (alarmButtons == null)
        {
            return;
        }

        for (int i = 0; i < alarmButtons.Length; i++)
        {
            if (alarmButtons[i] == null)
            {
                continue;
            }

            if (subscribe)
            {
                alarmButtons[i].OnButtonPressed += HandleAlarmButtonPressed;
            }
            else
            {
                alarmButtons[i].OnButtonPressed -= HandleAlarmButtonPressed;
            }
        }
    }

    private void SubscribeKeypadButtons(bool subscribe)
    {
        if (keypadButtons == null)
        {
            return;
        }

        for (int i = 0; i < keypadButtons.Length; i++)
        {
            if (keypadButtons[i] == null)
            {
                continue;
            }

            if (subscribe)
            {
                keypadButtons[i].OnInteracted += HandleKeypadButtonInteracted;
            }
            else
            {
                keypadButtons[i].OnInteracted -= HandleKeypadButtonInteracted;
            }
        }
    }

    private void HandleInteracted(IInteractable target)
    {
        Debug.Log("[InteractionTest] PlayerInteractor interacted with " + target.GetType().Name + ".");
    }

    private void HandlePowerSwitchInteracted(InteractableBase interactable)
    {
        SwitchController powerSwitch = interactable as SwitchController;
        if (powerSwitch != null)
        {
            Debug.Log(
                "[InteractionTest] Pressed power switch " + powerSwitch.switchId +
                ". Current progress: " + powerPuzzle.CurrentStep + "/3.");
        }
    }

    private void HandlePowerProgress(int step)
    {
        if (step == 0 && previousPowerStep > 0)
        {
            Debug.Log("[InteractionTest] PowerPuzzle wrong sequence. Reset.");
        }
        else
        {
            Debug.Log("[InteractionTest] PowerPuzzle progress: " + step + "/3.");
        }

        previousPowerStep = step;
    }

    private void HandlePowerSolved()
    {
        Debug.Log("[InteractionTest] PowerPuzzle solved.");
    }

    private void HandleAlarmButtonPressed(ButtonController button)
    {
        Debug.Log(
            "[InteractionTest] Pressed alarm button " + button.buttonId +
            ". Current progress: " + alarmPuzzle.CurrentStep + "/4.");
    }

    private void HandleAlarmProgress(int step)
    {
        if (step == 0 && previousAlarmStep > 0)
        {
            Debug.Log("[InteractionTest] AlarmPuzzle sequence reset.");
        }
        else
        {
            Debug.Log("[InteractionTest] AlarmPuzzle progress: " + step + "/4.");
        }

        previousAlarmStep = step;
    }

    private void HandleAlarmWrongInput(string buttonId)
    {
        Debug.Log("[InteractionTest] AlarmPuzzle wrong input " + buttonId + ". Reset.");
    }

    private void HandleAlarmSolved()
    {
        Debug.Log("[InteractionTest] AlarmPuzzle solved.");
    }

    private void HandleKeypadButtonInteracted(InteractableBase interactable)
    {
        KeypadButton button = interactable as KeypadButton;
        if (button == null)
        {
            return;
        }

        string value = button.buttonType == KeypadButtonType.Digit
            ? button.digit
            : button.buttonType.ToString();

        Debug.Log(
            "[InteractionTest] Pressed keypad button " + value +
            ". Current input: " + keypad.CurrentInput + ".");
    }

    private void HandleKeypadInput(string input)
    {
        Debug.Log("[InteractionTest] Password input: " + input + ".");
    }

    private void HandleWrongCode()
    {
        Debug.Log("[InteractionTest] PasswordPuzzle wrong code. Input cleared.");
    }

    private void HandlePasswordSolved()
    {
        Debug.Log("[InteractionTest] PasswordPuzzle solved.");
    }

    private void HandleDoorUnlocked(DoorController door)
    {
        Debug.Log("[InteractionTest] EscapeDoor unlocked.");
    }

    private void HandleDoorOpened(DoorController door)
    {
        Debug.Log("[InteractionTest] EscapeDoor opened.");
    }

    private void HandleEscapeTriggered()
    {
        Debug.Log("[InteractionTest] EscapeSuccess accepted.");
    }

    private void HandleEscapeBlocked(string reason)
    {
        Debug.Log("[InteractionTest] Escape blocked: " + reason + ".");
    }

    private void HandleGameManagerPuzzleSolved(string puzzleId)
    {
        Debug.Log(
            "[InteractionTest] Called GameManager.SolvePuzzle(\"" + puzzleId +
            "\") and it was accepted.");
    }

    private void HandleGameStateChanged(GameState state)
    {
        Debug.Log("[InteractionTest] Game state changed: " + state + ".");

        if (state == GameState.Success)
        {
            Debug.Log("[InteractionTest] GameManager.Instance.EscapeSuccess() completed.");
        }
    }

    private void RefreshStatusText()
    {
        if (powerStatus != null && powerPuzzle != null)
        {
            powerStatus.text = powerPuzzle.IsSolved
                ? "POWER: SOLVED"
                : "POWER: " + powerPuzzle.CurrentStep + "/3";
        }

        if (alarmStatus != null && alarmPuzzle != null)
        {
            alarmStatus.text = alarmPuzzle.IsSolved
                ? "ALARM: SOLVED"
                : "ALARM: " + alarmPuzzle.CurrentStep + "/4";
        }

        if (passwordStatus != null && keypad != null)
        {
            passwordStatus.text = keypad.IsSolved
                ? "PASSWORD: SOLVED"
                : "PASSWORD: " + keypad.CurrentInput;
        }

        if (escapeStatus != null && escapeDoor != null)
        {
            escapeStatus.text = escapeDoor.IsOpen
                ? "ESCAPE: OPEN"
                : escapeDoor.IsLocked ? "ESCAPE: LOCKED" : "ESCAPE: UNLOCKED";
        }
    }
}
