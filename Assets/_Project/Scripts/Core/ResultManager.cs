using System;
using UnityEngine;

public class ResultManager : MonoBehaviour
{
    public static ResultManager Instance { get; private set; }

    public int LastScore { get; private set; }
    public string LastResultText { get; private set; }

    public event Action<int, string> OnResultCalculated;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        LastResultText = string.Empty;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // Score: success 40 points, three puzzles 45 points, remaining time up to
    // 15 points. The final result is always clamped to the 0-100 range.
    public int CalculateScore(bool success, int solvedPuzzleCount, float remainingTime, float totalTime)
    {
        int successScore = success ? 40 : 0;
        int puzzleScore = Mathf.Clamp(solvedPuzzleCount, 0, 3) * 15;
        float timeRatio = totalTime > 0f ? Mathf.Clamp01(remainingTime / totalTime) : 0f;
        int timeScore = Mathf.RoundToInt(timeRatio * 15f);

        return Mathf.Clamp(successScore + puzzleScore + timeScore, 0, 100);
    }

    public void CalculateAndStoreResult(
        bool success,
        int solvedPuzzleCount,
        float remainingTime,
        float totalTime,
        string failReason)
    {
        LastScore = CalculateScore(success, solvedPuzzleCount, remainingTime, totalTime);

        float usedTime = Mathf.Max(0f, totalTime - remainingTime);
        string statusText = success ? "逃脱成功" : "逃脱失败";
        string reasonText = success || string.IsNullOrEmpty(failReason)
            ? string.Empty
            : "\n失败原因：" + failReason;

        LastResultText = string.Format(
            "{0}{1}\n完成谜题：{2}/3\n用时：{3}\n评分：{4}",
            statusText,
            reasonText,
            Mathf.Clamp(solvedPuzzleCount, 0, 3),
            FormatTime(usedTime),
            LastScore);

        RaiseResultCalculated();
    }

    public void ResetResult()
    {
        LastScore = 0;
        LastResultText = string.Empty;
        RaiseResultCalculated();
    }

    private static string FormatTime(float time)
    {
        int totalSeconds = Mathf.FloorToInt(Mathf.Max(0f, time));
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void RaiseResultCalculated()
    {
        if (OnResultCalculated != null)
        {
            OnResultCalculated(LastScore, LastResultText);
        }
    }
}
