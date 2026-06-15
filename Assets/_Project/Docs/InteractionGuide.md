# 交互系统与谜题集成指南

## 模块目标

成员 2 模块提供统一交互检测、可替换输入来源、门/按钮/开关/密码盘组件、三个可玩谜题和逃生触发。模块只调用成员 1 的流程接口，不负责倒计时、任务文本、评分、正式 UI、场景美术或 PICO/OpenXR 接入。

## 新增文件

- `Scripts/Interaction/IInteractable.cs`：所有可交互物体统一接口。
- `Scripts/Interaction/IInteractInput.cs`：可替换交互输入接口。
- `Scripts/Interaction/KeyboardInteractInput.cs`：Windows 键盘 E 输入。
- `Scripts/Interaction/PlayerInteractor.cs`：射线目标检测、提示和交互入口。
- `Scripts/Interaction/InteractableBase.cs`：可交互物体通用基类。
- `Scripts/Interaction/DoorController.cs`：谜题锁定、解锁、开关门和简单移动/旋转反馈。
- `Scripts/Interaction/ButtonController.cs`：普通按钮和警报序列按钮。
- `Scripts/Interaction/SwitchController.cs`：电力开关及简单旋转反馈。
- `Scripts/Interaction/KeypadController.cs`：密码输入、清除、确认与结果事件。
- `Scripts/Interaction/KeypadButton.cs`：数字、清除、确认键。
- `Scripts/Interaction/PowerSequencePuzzle.cs`：电力顺序谜题。
- `Scripts/Interaction/AlarmSequencePuzzle.cs`：警报顺序谜题。
- `Scripts/Interaction/EscapeZoneTrigger.cs`：交互或进入触发器后请求撤离。
- `Editor/InteractionTestSceneBuilder.cs`：生成测试场景和占位 Prefab。
- `Docs/PuzzleSolution.md`：谜题答案与集成说明。

## 配置 PlayerInteractor

1. 在玩家根物体添加 `PlayerInteractor` 和 `KeyboardInteractInput`。
2. 将玩家摄像机拖到 `playerCamera`，或将可替换的射线 Transform 拖到 `rayOrigin`。
3. 设置 `interactDistance`，正式场景建议约 2-4 米。
4. 用 `interactLayers` 只包含可交互物体所在 Layer。
5. 可交互物体必须有 Collider，并实现 `IInteractable`。

`PlayerInteractor` 每帧只负责射线检测；按键只由 `IInteractInput` 提供。没有输入组件时，它会自动添加 `KeyboardInteractInput` 并输出警告。`Camera.main` 仅作为 PlayerInteractor 的最后备用射线来源。

成员 4 可读取或监听：

```csharp
string prompt = playerInteractor.CurrentPrompt;
IInteractable target = playerInteractor.CurrentTarget;

playerInteractor.OnPromptChanged += HandlePromptChanged;
playerInteractor.OnTargetChanged += HandleTargetChanged;
playerInteractor.OnInteracted += HandleInteracted;
```

## 创建普通按钮

1. 创建带 Collider 的物体并添加 `ButtonController`。
2. 设置 `promptText` 和可选 `buttonId`。
3. 普通事件逻辑监听 `OnButtonPressed`。
4. 一次性按钮勾选继承字段 `oneShot`。
5. `puzzleIdToSolveDirectly` 仅用于简单集成测试；三个正式测试谜题不要使用一键完成。

按钮、门、开关、密码键均不自行检测 E 键。

## 创建 PowerPuzzle

1. 创建空物体并添加 `PowerSequencePuzzle`。
2. 保持 `puzzleId = "PowerPuzzle"`，正确序列为 `A, C, B`。
3. 创建三个带 Collider 的物体并添加 `SwitchController`。
4. 分别设置 `switchId` 为 `A`、`B`、`C`，并把同一个 `PowerSequencePuzzle` 拖到 `powerPuzzle`。
5. 可监听 `OnPowerProgressChanged` 和 `OnPowerPuzzleSolved`。

错误顺序会将 `CurrentStep` 重置为 0；完成后调用成员 1：

```csharp
GameManager.Instance.SolvePuzzle("PowerPuzzle");
```

## 创建 AlarmPuzzle

1. 创建空物体并添加 `AlarmSequencePuzzle`。
2. 保持 `puzzleId = "AlarmPuzzle"`，正确序列为 `Red, Blue, Yellow, Green`。
3. 创建四个 `ButtonController`，设置对应 `buttonId`。
4. 将同一个 `AlarmSequencePuzzle` 拖到每个按钮的 `alarmPuzzle`。
5. 可监听 `OnAlarmProgressChanged`、`OnAlarmWrongInput` 和 `OnAlarmPuzzleSolved`。

完成后调用：

```csharp
GameManager.Instance.SolvePuzzle("AlarmPuzzle");
```

## 创建密码盘

1. 创建父物体并添加 `KeypadController`，保持 `correctCode = "7426"`。
2. 为数字键、清除键、确认键创建带 Collider 的子物体并添加 `KeypadButton`。
3. 将父物体的 `KeypadController` 拖到每个按钮的 `keypad`。
4. 数字键设为 `Digit` 并填写 `digit`；清除键设为 `Clear`；确认键设为 `Submit`。
5. 可选地将普通 `TextMesh` 拖到 `displayText`，引用为空时逻辑仍可运行。

成员 4 可读取和监听：

```csharp
string input = keypad.CurrentInput;
int maxDigits = keypad.MaxDigits;
keypad.OnInputChanged += HandleInputChanged;
keypad.OnWrongCode += HandleWrongCode;
keypad.OnSolved += HandleSolved;
```

密码正确后调用：

```csharp
GameManager.Instance.SolvePuzzle("PasswordPuzzle");
```

## 设置逃生门和逃生区

逃生门：

1. 在带 Collider 的门物体添加 `DoorController`。
2. 设置 `requiredPuzzleId = "PasswordPuzzle"`。
3. 保持 `autoUnlockWhenPuzzleSolved = true`。
4. 选择旋转开门或取消 `useRotation` 后使用位移开门。

逃生区：

1. 创建带 Trigger Collider 的物体并添加 `EscapeZoneTrigger`。
2. 设置 `requiredPuzzleId = "PasswordPuzzle"`。
3. 玩家根物体使用内置 `Player` Tag，或修改 `requiredInteractorTag`。
4. 把逃生门拖到 `escapeDoor`，保持 `triggerWhenDoorOpened` 开启，即可在玩家开门后撤离。
5. 也可将 EscapeZoneTrigger 放在逃生舱门子交互点或门后触发区。

密码未完成时只触发阻止提示，不会成功。条件满足后调用：

```csharp
GameManager.Instance.EscapeSuccess();
```

## 成员 1 接口调用

成员 2 不计算任务、时间或分数，只在以下位置调用成员 1：

- `PowerSequencePuzzle` 正确完成：`SolvePuzzle("PowerPuzzle")`
- `AlarmSequencePuzzle` 正确完成：`SolvePuzzle("AlarmPuzzle")`
- `KeypadController` 密码正确：`SolvePuzzle("PasswordPuzzle")`
- `EscapeZoneTrigger` 满足撤离条件：`EscapeSuccess()`

所有调用前均检查 `GameManager.Instance`。成员 1 拒绝乱序或非游戏中调用时，谜题不会错误锁死。

## 成员 3 场景挂点

正式场景建议预留并命名：

- `PlayerSpawnPoint`
- `PowerPuzzlePoint`
- `AlarmConsolePoint`
- `PasswordKeypadPoint`
- `EscapeDoorPoint`
- `EscapeZonePoint`

成员 3 可替换占位模型、调整 Collider 和交互点位置，但保持组件引用、谜题 ID 与按钮/开关 ID 不变。正式路线应保证交互目标在玩家射线距离内。

## 成员 4 数据接口

成员 4 可展示但不应修改流程：

```csharp
playerInteractor.CurrentPrompt;
keypad.CurrentInput;
powerPuzzle.CurrentStep;
alarmPuzzle.CurrentStep;
door.IsOpen;
door.IsLocked;
```

对应事件可用于刷新提示、密码输入和谜题进度。当前模块没有创建正式 HUD、菜单或结算 UI。

## PICO/VR 后期替换方式

保留所有谜题和可交互物体不变，新增一个实现 `IInteractInput` 的 PICO 输入组件，并把 `PlayerInteractor.rayOrigin` 指向手柄射线来源即可。不要在门、按钮、开关或密码盘中加入设备按键判断。

## 生成测试场景

Unity 完成脚本编译后选择：

`Tools > Space Station > Create Interaction Test Scene`

菜单会创建：

- `Assets/_Project/Scenes/Interaction_TestScene.unity`
- `Assets/_Project/Prefabs/Interactables/Door.prefab`
- `Button.prefab`
- `Switch.prefab`
- `Keypad.prefab`
- `EscapeZone.prefab`

场景使用固定测试摄像机，不包含完整第一人称移动。需要测试某个物体时，在 Inspector 中旋转 `PlayerCamera` 对准目标，进入 Play Mode 后按 E。Builder 不修改 Build Settings。

## 已知限制

- 没有正式 UI、菜单或结算界面。
- 没有正式场景美术、路线、材质或灯光设计。
- 没有音效和正式动画资源。
- 没有完整第一人称移动。
- 没有 PICO/OpenXR 接入。
