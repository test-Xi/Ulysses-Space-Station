# 谜题答案与集成说明

## PowerPuzzle：恢复电力

- 正确顺序：`A → C → B`
- 线索文本：`备用电力启动顺序：太阳翼 A，冷却阵列 C，主反应堆 B。`
- 玩家依次与三个 `SwitchController` 交互。
- 任意错误输入会将 `CurrentStep` 重置为 0，不触发游戏失败或扣分。
- 正确完成后 `PowerSequencePuzzle` 调用：

```csharp
GameManager.Instance.SolvePuzzle("PowerPuzzle");
```

## AlarmPuzzle：解除警报

- 正确顺序：`Red → Blue → Yellow → Green`
- 线索文本：`警报日志：R-B-Y-G 是上一次安全关闭序列。`
- 玩家依次按下四个 `ButtonController`。
- 任意错误输入会重置警报输入，并触发 `OnAlarmWrongInput`，不会触发游戏失败。
- 正确完成后 `AlarmSequencePuzzle` 调用：

```csharp
GameManager.Instance.SolvePuzzle("AlarmPuzzle");
```

## PasswordPuzzle：逃生舱密码

- 正确密码：`7426`
- 线索文本：`逃生舱密码由四个维护编号组成：7 号电力舱、4 号警报塔、2 号氧气阀、6 号逃生舱。`
- 数字键调用 `AddDigit`，清除键调用 `ClearInput`，确认键调用 `SubmitCode`。
- 错误密码会清空输入并触发 `OnWrongCode`，不会触发游戏失败。
- 正确后 `KeypadController` 调用：

```csharp
GameManager.Instance.SolvePuzzle("PasswordPuzzle");
```

## EscapeSuccess 条件

- 必须先完成 `PasswordPuzzle`；按照成员 1 流程，这也意味着电力和警报谜题已经完成。
- 玩家可以进入带 Trigger Collider 的 `EscapeZoneTrigger`、与其交互，或打开它所监听的逃生舱门。
- 条件满足后调用：

```csharp
GameManager.Instance.EscapeSuccess();
```

- 密码未完成、GameManager 不存在或当前流程不允许撤离时，只输出提示或警告，不会崩溃。

## 给组长的集成说明

1. 将成员 1 的四个管理器与成员 2 的交互组件放入最终集成场景。
2. 确保游戏开始后按固定顺序完成电力、警报、密码，再进入逃生区。
3. 确保玩家有 `PlayerInteractor`、一个实现 `IInteractInput` 的输入组件、可替换射线来源。
4. 检查所有可交互物体有 Collider，Trigger 只用于逃生区。
5. 不要把测试场景加入 Build Settings，除非组长统一决定。

## 给成员 3 的布置说明

- 在 `PowerPuzzlePoint` 放置三个开关，ID 保持 A、B、C。
- 在 `AlarmConsolePoint` 放置四个按钮，ID 保持 Red、Blue、Yellow、Green。
- 在 `PasswordKeypadPoint` 布置数字、Clear、Submit 按钮。
- 将密码锁门放在 `EscapeDoorPoint`，将撤离触发器放在 `EscapeZonePoint`。
- 可以替换占位模型和调整简单反馈，但不要改变谜题答案和成员 1 接口调用。

## 给成员 4 的展示建议

成员 4 可监听以下接口制作展示，但成员 2 不实现 UI：

- `PlayerInteractor.OnPromptChanged`：交互提示。
- `PowerSequencePuzzle.OnPowerProgressChanged`：电力进度。
- `AlarmSequencePuzzle.OnAlarmProgressChanged` 和 `OnAlarmWrongInput`：警报进度与错误反馈。
- `KeypadController.OnInputChanged`、`OnWrongCode`、`OnSolved`：密码显示与反馈。
- `DoorController` 开关、锁定、解锁事件：门状态提示。
- `EscapeZoneTrigger.OnEscapeBlocked`：撤离条件不足提示。
