# Unity Console 已知问题

## Unity 版本

当前项目版本为 Unity `2019.3.7f1`。

## 四条红色错误

已观察到的错误：

```text
GetLoadedImportedAssetsAndTargetHashes called with invalid targetHash
GetLoadedImportedAssetsAndTargetHashes called with invalid targetHash
Assertion failed on expression: 'it->second.IsValid()'
Assertion failed on expression: 'it->second.IsValid()'
```

这些消息来自 Unity 原生 AssetDatabase/资源导入缓存断言，不是成员 2 运行时代码抛出的 C# 异常。错误出现时选中的资源位于：

`Assets/AssetStoreOriginals/_SNAPS_PrototypingAssets/About`

安全排查结果：

- SNAPS `About` 文件夹及内部资源存在，没有零字节文件。
- SNAPS `About` 相关 `.meta` 存在且 GUID 格式有效。
- 全项目没有发现重复资源 GUID。
- `Assets/_Project` 没有缺失或明显损坏的 `.meta`。
- 成员 2 运行时代码与 Editor Builder 使用 Unity 2019.3.7f1 程序集编译通过。
- 项目代码、Packages 和 ProjectSettings 中没有上述 `targetHash` 或断言文本。

因此不应为这四条错误修改成员 1/2 代码，也不应删除 SNAPS 原资源。

## 安全处理步骤

在 Unity Editor 中按顺序操作，每一步完成后观察错误是否消失：

1. 点击 Console 窗口中的 `Clear`。
2. 在 Project 窗口右键以下文件夹并选择 `Reimport`：

   `Assets/AssetStoreOriginals/_SNAPS_PrototypingAssets/About`

3. 如果错误仍出现，可右键更上层目录并选择 `Reimport`：

   `Assets/AssetStoreOriginals/_SNAPS_PrototypingAssets`

4. 如果仍存在，保存工作后正常关闭 Unity，再重新打开项目。
5. 不要删除整个 `Library` 文件夹。只有在用户明确确认、项目已备份且上述步骤均无效时，才考虑重建 Library。

Reimport 过程中可能再次短暂显示导入断言；导入完成后清空 Console，再确认错误是否持续出现。

## 原项目黄色警告脚本

以下脚本来自源项目，本次没有修改：

- `Assets/Scripts/Switch.cs`
- `Assets/Scripts/PasswordPuzzle.cs`

它们存在潜在运行时问题，例如 Inspector 引用为空时可能产生空引用，以及 `PasswordPuzzle` 中创建 `WaitForSeconds` 但没有通过协程等待。它们与上述 AssetDatabase `targetHash/IsValid()` 红色断言不是同一类问题。

## 本次未执行

- 未删除或修改 `Library`。
- 未修改或删除 `AssetStoreOriginals`/SNAPS 资源。
- 未运行 Unity batchmode。
- 未修改 ProjectSettings、Build Settings、Packages 或源项目场景。
