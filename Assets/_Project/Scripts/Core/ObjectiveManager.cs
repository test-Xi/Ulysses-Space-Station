using System;
using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance { get; private set; }

    public string CurrentObjectiveText { get; private set; }

    public event Action<string> OnObjectiveChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CurrentObjectiveText = string.Empty;
    }

    private void Start()
    {
        RefreshObjective();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void RefreshObjective()
    {
        if (GameManager.Instance == null)
        {
            SetObjective("等待游戏流程初始化");
            return;
        }

        switch (GameManager.Instance.CurrentGameState)
        {
            case GameState.NotStarted:
                SetObjective("等待游戏开始");
                return;
            case GameState.Success:
                SetObjective("逃脱成功");
                return;
            case GameState.Failed:
                SetObjective("任务失败：" + GameManager.Instance.LastFailReason);
                return;
        }

        if (!GameManager.Instance.IsPuzzleSolved(GameManager.PowerPuzzle))
        {
            SetObjective("恢复太空站电力");
        }
        else if (!GameManager.Instance.IsPuzzleSolved(GameManager.AlarmPuzzle))
        {
            SetObjective("解除控制室警报");
        }
        else if (!GameManager.Instance.IsPuzzleSolved(GameManager.PasswordPuzzle))
        {
            SetObjective("寻找并输入逃生舱密码");
        }
        else
        {
            SetObjective("前往逃生舱并撤离");
        }
    }

    public void SetObjective(string text)
    {
        string nextText = text ?? string.Empty;

        if (CurrentObjectiveText == nextText)
        {
            return;
        }

        CurrentObjectiveText = nextText;

        if (OnObjectiveChanged != null)
        {
            OnObjectiveChanged(CurrentObjectiveText);
        }
    }
}
