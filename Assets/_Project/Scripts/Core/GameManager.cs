using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameState
{
    NotStarted,
    Playing,
    Success,
    Failed
}

public class GameManager : MonoBehaviour
{
    public const string PowerPuzzle = "PowerPuzzle";
    public const string AlarmPuzzle = "AlarmPuzzle";
    public const string PasswordPuzzle = "PasswordPuzzle";

    [SerializeField]
    [Range(300f, 480f)]
    private float defaultGameDuration = 420f;

    [SerializeField]
    private bool startAutomatically;

    private readonly HashSet<string> solvedPuzzleIds = new HashSet<string>();

    public static GameManager Instance { get; private set; }

    public GameState CurrentGameState { get; private set; }

    public bool IsSuccess
    {
        get { return CurrentGameState == GameState.Success; }
    }

    public int SolvedPuzzleCount
    {
        get { return solvedPuzzleIds.Count; }
    }

    public string LastFailReason { get; private set; }

    public event Action<GameState> OnGameStateChanged;
    public event Action<string> OnPuzzleSolved;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CurrentGameState = GameState.NotStarted;
        LastFailReason = string.Empty;
    }

    private void Start()
    {
        if (startAutomatically)
        {
            StartGame();
        }
        else
        {
            RefreshObjective();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public bool IsPuzzleSolved(string puzzleId)
    {
        return IsKnownPuzzleId(puzzleId) && solvedPuzzleIds.Contains(puzzleId);
    }

    [ContextMenu("Start Game")]
    public void StartGame()
    {
        if (CurrentGameState == GameState.Playing)
        {
            return;
        }

        solvedPuzzleIds.Clear();
        LastFailReason = string.Empty;

        if (ResultManager.Instance != null)
        {
            ResultManager.Instance.ResetResult();
        }

        CurrentGameState = GameState.Playing;

        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.StartTimer(Mathf.Clamp(defaultGameDuration, 300f, 480f));
        }

        RefreshObjective();
        RaiseGameStateChanged();
    }

    public void SolvePuzzle(string puzzleId)
    {
        if (CurrentGameState != GameState.Playing || !IsExpectedPuzzle(puzzleId))
        {
            return;
        }

        if (!solvedPuzzleIds.Add(puzzleId))
        {
            return;
        }

        if (OnPuzzleSolved != null)
        {
            OnPuzzleSolved(puzzleId);
        }

        RefreshObjective();
    }

    [ContextMenu("Escape Success")]
    public void EscapeSuccess()
    {
        if (CurrentGameState != GameState.Playing || SolvedPuzzleCount < 3)
        {
            return;
        }

        CompleteGame(GameState.Success, string.Empty);
    }

    public void GameFail(string reason)
    {
        if (CurrentGameState != GameState.Playing)
        {
            return;
        }

        LastFailReason = string.IsNullOrEmpty(reason) ? "任务失败" : reason;
        CompleteGame(GameState.Failed, LastFailReason);
    }

    [ContextMenu("Reset Game")]
    public void ResetGame()
    {
        solvedPuzzleIds.Clear();
        LastFailReason = string.Empty;

        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.ResetTimer();
        }

        if (ResultManager.Instance != null)
        {
            ResultManager.Instance.ResetResult();
        }

        CurrentGameState = GameState.NotStarted;
        RefreshObjective();
        RaiseGameStateChanged();
    }

    private void CompleteGame(GameState finalState, string failReason)
    {
        float remainingTime = 0f;
        float totalTime = defaultGameDuration;

        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.StopTimer();
            remainingTime = TimerManager.Instance.RemainingTime;
            totalTime = TimerManager.Instance.TotalTime;
        }

        CurrentGameState = finalState;

        if (ResultManager.Instance != null)
        {
            ResultManager.Instance.CalculateAndStoreResult(
                finalState == GameState.Success,
                SolvedPuzzleCount,
                remainingTime,
                totalTime,
                failReason);
        }

        RefreshObjective();
        RaiseGameStateChanged();
    }

    private bool IsExpectedPuzzle(string puzzleId)
    {
        if (!IsKnownPuzzleId(puzzleId) || solvedPuzzleIds.Contains(puzzleId))
        {
            return false;
        }

        if (!solvedPuzzleIds.Contains(PowerPuzzle))
        {
            return puzzleId == PowerPuzzle;
        }

        if (!solvedPuzzleIds.Contains(AlarmPuzzle))
        {
            return puzzleId == AlarmPuzzle;
        }

        return puzzleId == PasswordPuzzle;
    }

    private static bool IsKnownPuzzleId(string puzzleId)
    {
        return puzzleId == PowerPuzzle ||
               puzzleId == AlarmPuzzle ||
               puzzleId == PasswordPuzzle;
    }

    private void RefreshObjective()
    {
        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.RefreshObjective();
        }
    }

    private void RaiseGameStateChanged()
    {
        if (OnGameStateChanged != null)
        {
            OnGameStateChanged(CurrentGameState);
        }
    }
}
