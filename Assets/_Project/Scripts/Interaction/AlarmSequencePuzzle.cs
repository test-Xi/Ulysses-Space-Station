using System;
using UnityEngine;

public class AlarmSequencePuzzle : MonoBehaviour
{
    public string puzzleId = "AlarmPuzzle";
    public string[] correctSequence = new string[] { "Red", "Blue", "Yellow", "Green" };

    public int CurrentStep { get; private set; }
    public bool IsSolved { get; private set; }

    public event Action<int> OnAlarmProgressChanged;
    public event Action OnAlarmPuzzleSolved;
    public event Action<string> OnAlarmWrongInput;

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
            ResetProgress();
            IsSolved = false;
        }
    }

    public void SubmitButton(string buttonId)
    {
        SynchronizeWithGameManager();

        if (IsSolved)
        {
            return;
        }

        if (correctSequence == null || correctSequence.Length == 0)
        {
            Debug.LogWarning("AlarmSequencePuzzle has no correct sequence.", this);
            return;
        }

        if (CurrentStep < 0 || CurrentStep >= correctSequence.Length)
        {
            ResetProgress();
        }

        if (string.Equals(
            buttonId,
            correctSequence[CurrentStep],
            StringComparison.OrdinalIgnoreCase))
        {
            CurrentStep++;
            RaiseProgressChanged();

            if (CurrentStep >= correctSequence.Length)
            {
                TryCompletePuzzle();
            }

            return;
        }

        string wrongButtonId = buttonId ?? string.Empty;
        ResetProgress();

        if (OnAlarmWrongInput != null)
        {
            OnAlarmWrongInput(wrongButtonId);
        }
    }

    public void ResetProgress()
    {
        CurrentStep = 0;
        RaiseProgressChanged();
    }

    private void TryCompletePuzzle()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning(
                "AlarmSequencePuzzle cannot complete because GameManager.Instance is null.",
                this);
            ResetProgress();
            return;
        }

        GameManager.Instance.SolvePuzzle(puzzleId);

        if (!GameManager.Instance.IsPuzzleSolved(puzzleId))
        {
            Debug.LogWarning(
                "AlarmSequencePuzzle was not accepted by GameManager. Check game state and puzzle order.",
                this);
            ResetProgress();
            return;
        }

        IsSolved = true;
        CurrentStep = correctSequence.Length;
        RaiseProgressChanged();

        if (OnAlarmPuzzleSolved != null)
        {
            OnAlarmPuzzleSolved();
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
            CurrentStep = correctSequence != null ? correctSequence.Length : 0;
            RaiseProgressChanged();
        }
    }

    private void RaiseProgressChanged()
    {
        if (OnAlarmProgressChanged != null)
        {
            OnAlarmProgressChanged(CurrentStep);
        }
    }
}
