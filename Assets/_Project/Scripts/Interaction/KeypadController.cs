using System;
using UnityEngine;

public class KeypadController : MonoBehaviour
{
    public string puzzleId = "PasswordPuzzle";
    public string correctCode = "7426";
    public TextMesh displayText;

    [SerializeField]
    private int maxDigits = 4;

    public string CurrentInput { get; private set; }
    public bool IsSolved { get; private set; }

    public int MaxDigits
    {
        get { return Mathf.Max(1, maxDigits); }
    }

    public event Action<string> OnInputChanged;
    public event Action OnWrongCode;
    public event Action OnSolved;

    private void Awake()
    {
        CurrentInput = string.Empty;
        UpdateDisplay();
    }

    private void Start()
    {
        SynchronizeWithGameManager();
    }

    private void Update()
    {
        if (IsSolved &&
            GameManager.Instance != null &&
            !GameManager.Instance.IsPuzzleSolved(puzzleId))
        {
            IsSolved = false;
            ClearInput();
        }
    }

    public void AddDigit(string digit)
    {
        SynchronizeWithGameManager();

        if (IsSolved || string.IsNullOrEmpty(digit) || CurrentInput.Length >= MaxDigits)
        {
            return;
        }

        char value = digit[0];
        if (!char.IsDigit(value))
        {
            Debug.LogWarning("KeypadController only accepts digit button values.", this);
            return;
        }

        CurrentInput += value;
        RaiseInputChanged();
    }

    public void ClearInput()
    {
        if (CurrentInput == string.Empty)
        {
            UpdateDisplay();
            return;
        }

        CurrentInput = string.Empty;
        RaiseInputChanged();
    }

    public void SubmitCode()
    {
        SynchronizeWithGameManager();

        if (IsSolved)
        {
            return;
        }

        if (CurrentInput != correctCode)
        {
            ClearInput();

            if (OnWrongCode != null)
            {
                OnWrongCode();
            }

            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogWarning(
                "KeypadController cannot complete because GameManager.Instance is null.",
                this);
            return;
        }

        GameManager.Instance.SolvePuzzle(puzzleId);

        if (!GameManager.Instance.IsPuzzleSolved(puzzleId))
        {
            Debug.LogWarning(
                "KeypadController solution was not accepted by GameManager. Check game state and puzzle order.",
                this);
            ClearInput();
            return;
        }

        IsSolved = true;
        UpdateDisplay();

        if (OnSolved != null)
        {
            OnSolved();
        }
    }

    private void SynchronizeWithGameManager()
    {
        if (IsSolved || GameManager.Instance == null)
        {
            return;
        }

        if (GameManager.Instance.IsPuzzleSolved(puzzleId))
        {
            IsSolved = true;
            UpdateDisplay();
        }
    }

    private void RaiseInputChanged()
    {
        UpdateDisplay();

        if (OnInputChanged != null)
        {
            OnInputChanged(CurrentInput);
        }
    }

    private void UpdateDisplay()
    {
        if (displayText != null)
        {
            displayText.text = IsSolved ? "UNLOCKED" : CurrentInput;
        }
    }
}
