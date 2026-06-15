using System;
using UnityEngine;

public class PowerSequencePuzzle : MonoBehaviour
{
    public string puzzleId = "PowerPuzzle";
    public string[] correctSequence = new string[] { "A", "C", "B" };

    public int CurrentStep { get; private set; }
    public bool IsSolved { get; private set; }

    public event Action<int> OnPowerProgressChanged;
    public event Action OnPowerPuzzleSolved;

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

    public void SubmitSwitch(string switchId)
    {
        SynchronizeWithGameManager();

        if (IsSolved)
        {
            return;
        }

        if (correctSequence == null || correctSequence.Length == 0)
        {
            Debug.LogWarning("PowerSequencePuzzle has no correct sequence.", this);
            return;
        }

        if (CurrentStep < 0 || CurrentStep >= correctSequence.Length)
        {
            ResetProgress();
        }

        if (string.Equals(
            switchId,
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

        ResetProgress();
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
                "PowerSequencePuzzle cannot complete because GameManager.Instance is null.",
                this);
            ResetProgress();
            return;
        }

        GameManager.Instance.SolvePuzzle(puzzleId);

        if (!GameManager.Instance.IsPuzzleSolved(puzzleId))
        {
            Debug.LogWarning(
                "PowerSequencePuzzle was not accepted by GameManager. Check game state and puzzle order.",
                this);
            ResetProgress();
            return;
        }

        IsSolved = true;
        CurrentStep = correctSequence.Length;
        RaiseProgressChanged();

        if (OnPowerPuzzleSolved != null)
        {
            OnPowerPuzzleSolved();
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
        if (OnPowerProgressChanged != null)
        {
            OnPowerProgressChanged(CurrentStep);
        }
    }
}
