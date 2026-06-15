using System;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    public static TimerManager Instance { get; private set; }

    public float TotalTime { get; private set; }
    public float RemainingTime { get; private set; }

    public float UsedTime
    {
        get { return Mathf.Max(0f, TotalTime - RemainingTime); }
    }

    public bool IsRunning { get; private set; }

    public event Action<float> OnTimerChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        if (!IsRunning)
        {
            return;
        }

        RemainingTime = Mathf.Max(0f, RemainingTime - Time.deltaTime);
        RaiseTimerChanged();

        if (RemainingTime > 0f)
        {
            return;
        }

        IsRunning = false;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameFail("倒计时结束，逃脱失败");
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void StartTimer(float seconds)
    {
        TotalTime = Mathf.Max(0f, seconds);
        RemainingTime = TotalTime;
        IsRunning = TotalTime > 0f;
        RaiseTimerChanged();

        if (!IsRunning && GameManager.Instance != null)
        {
            GameManager.Instance.GameFail("倒计时结束，逃脱失败");
        }
    }

    public void StopTimer()
    {
        IsRunning = false;
    }

    public void ResetTimer()
    {
        TotalTime = 0f;
        RemainingTime = 0f;
        IsRunning = false;
        RaiseTimerChanged();
    }

    public string GetFormattedRemainingTime()
    {
        int totalSeconds = Mathf.CeilToInt(Mathf.Max(0f, RemainingTime));
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void RaiseTimerChanged()
    {
        if (OnTimerChanged != null)
        {
            OnTimerChanged(RemainingTime);
        }
    }
}
