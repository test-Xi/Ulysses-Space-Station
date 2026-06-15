# 游戏流程与任务系统

本文档说明成员 1 提供的游戏流程、任务、倒计时、谜题状态与结算接口。核心逻辑不依赖输入设备、UI、场景美术、PICO/OpenXR 或第三方包。

## 管理器与状态

场景中需要各放置一个以下组件：

- `GameManager`：流程状态、谜题状态、成功与失败入口。
- `TimerManager`：倒计时、剩余时间与已用时间。
- `ObjectiveManager`：当前任务文本。
- `ResultManager`：最终评分与结算文本。

`GameState` 包含：

- `NotStarted`：游戏尚未开始。
- `Playing`：游戏进行中。
- `Success`：三个谜题完成后成功撤离。
- `Failed`：倒计时归零或外部系统主动触发失败。

默认倒计时为 420 秒（7 分钟），可在 `GameManager` Inspector 中调整，范围为 300-480 秒。

## 固定任务顺序

1. 恢复太空站电力：`PowerPuzzle`
2. 解除控制室警报：`AlarmPuzzle`
3. 寻找并输入逃生舱密码：`PasswordPuzzle`
4. 前往逃生舱并撤离
5. 成功后显示“逃脱成功”
6. 失败后显示失败原因

为保证流程一致，未知谜题 ID、重复完成和乱序完成会被安全忽略，不会重复计数或破坏状态。三个谜题全部完成前调用 `EscapeSuccess()` 也会被忽略。

## 成功与失败条件

- 成功：游戏处于 `Playing`，三个谜题均已完成，然后调用 `GameManager.Instance.EscapeSuccess()`。
- 失败：倒计时归零，或其他成员调用 `GameManager.Instance.GameFail(reason)`。
- 游戏结束后计时停止；结束状态下重复调用成功、失败或谜题完成接口不会改变结果。
- `ResetGame()` 会清空谜题、计时、失败原因和结算，状态回到 `NotStarted`。

## 评分规则

最终分数始终限制在 0-100：

- 成功撤离：40 分；失败为 0 分。
- 每完成一个谜题：15 分，三个谜题共 45 分。
- 剩余时间：按 `remainingTime / totalTime` 比例计算，最多 15 分。

公式：

```text
score = clamp(success ? 40 : 0
              + clamp(solvedPuzzleCount, 0, 3) * 15
              + round(clamp01(remainingTime / totalTime) * 15),
              0, 100)
```

## 成员 2 调用方式

成员 2 只需在具体谜题确认完成后调用流程接口，不应把输入检测写入这些管理器：

```csharp
GameManager.Instance.SolvePuzzle(GameManager.PowerPuzzle);
GameManager.Instance.SolvePuzzle(GameManager.AlarmPuzzle);
GameManager.Instance.SolvePuzzle(GameManager.PasswordPuzzle);
GameManager.Instance.EscapeSuccess();
```

也兼容约定的字符串形式：

```csharp
GameManager.Instance.SolvePuzzle("PowerPuzzle");
GameManager.Instance.SolvePuzzle("AlarmPuzzle");
GameManager.Instance.SolvePuzzle("PasswordPuzzle");
```

其他失败条件可调用：

```csharp
GameManager.Instance.GameFail("自定义失败原因");
```

## 成员 4 读取与监听方式

成员 4 可直接读取：

```csharp
GameState state = GameManager.Instance.CurrentGameState;
bool success = GameManager.Instance.IsSuccess;
int solvedCount = GameManager.Instance.SolvedPuzzleCount;
float remainingTime = TimerManager.Instance.RemainingTime;
float usedTime = TimerManager.Instance.UsedTime;
string objective = ObjectiveManager.Instance.CurrentObjectiveText;
int score = ResultManager.Instance.LastScore;
string resultText = ResultManager.Instance.LastResultText;
```

可监听以下实例事件，并在 UI 脚本禁用或销毁时取消订阅：

```csharp
GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
GameManager.Instance.OnPuzzleSolved += HandlePuzzleSolved;
TimerManager.Instance.OnTimerChanged += HandleTimerChanged;
ObjectiveManager.Instance.OnObjectiveChanged += HandleObjectiveChanged;
ResultManager.Instance.OnResultCalculated += HandleResultCalculated;
```

事件参数：

- `OnGameStateChanged(GameState state)`
- `OnPuzzleSolved(string puzzleId)`
- `OnTimerChanged(float remainingTime)`
- `OnObjectiveChanged(string objectiveText)`
- `OnResultCalculated(int score, string resultText)`

## 公开接口摘要

```csharp
GameManager.Instance.StartGame();
GameManager.Instance.SolvePuzzle(string puzzleId);
GameManager.Instance.IsPuzzleSolved(string puzzleId);
GameManager.Instance.EscapeSuccess();
GameManager.Instance.GameFail(string reason);
GameManager.Instance.ResetGame();

TimerManager.Instance.StartTimer(float seconds);
TimerManager.Instance.StopTimer();
TimerManager.Instance.ResetTimer();
TimerManager.Instance.GetFormattedRemainingTime();

ObjectiveManager.Instance.RefreshObjective();
ObjectiveManager.Instance.SetObjective(string text);

ResultManager.Instance.CalculateScore(
    bool success,
    int solvedPuzzleCount,
    float remainingTime,
    float totalTime);
```

## 生成测试场景

没有直接手写 `.unity` YAML 场景。Unity 完成脚本编译后，在菜单中选择：

`Tools > Space Station > Create Puzzle Flow Test Scene`

该菜单会先询问是否保存当前未保存场景，然后仅在 `Assets/_Project/Scenes/PuzzleFlow_TestScene.unity` 创建或替换测试场景，不会修改 Build Settings。测试场景包含四个管理器，并配置为进入 Play Mode 后自动开始 7 分钟倒计时。

可在 Play Mode 中通过 `GameManager` 组件的 Context Menu 执行 `Start Game`、`Escape Success` 和 `Reset Game`；具体谜题完成仍由成员 2 的交互脚本调用。
