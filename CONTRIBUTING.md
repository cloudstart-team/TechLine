# TechLine 协作规范

## 环境

- Unity 6000.7.0f1，以 `ProjectSettings/ProjectVersion.txt` 为准。
- 渲染管线 URP 2D；输入使用 Input System；UI 使用 uGUI。
- 不要提交 `Library`、`Temp`、`Logs`、`UserSettings` 以及 IDE 工程文件（`.gitignore` 已处理）。

## 分支

- `main`：始终可运行，只接受 PR 合并，禁止直接推送。
- `feature/<简短主题>`：新功能，例如 `feature/belt-transport`。
- `fix/<简短主题>`：缺陷修复。
- `chore/<简短主题>`：工程配置、依赖、文档。
- 从最新的 `main` 切出；一个分支只做一件事；合并前先 rebase 到最新 `main`。

## 提交

- 格式：`<type>: <简述>`，例如 `sim: add fixed tick scheduler`。
- 每个提交都要能编译、能运行；不提交 IDE 临时文件与生成物。

## 代码分层

- `Assets/Scripts/Core`：基础设施与通用工具，不依赖游戏逻辑。
- `Assets/Scripts/Data`：ScriptableObject 配置定义。
- `Assets/Scripts/Sim`：纯模拟逻辑，不依赖 MonoBehaviour，便于测试与存档。
- `Assets/Scripts/Save`：序列化、存档与版本迁移。
- `Assets/Scripts/UI`：界面、输入与表现层。
- `Assets/Tests/EditMode`、`Assets/Tests/PlayMode`：自动化测试。

## 验证

- 提交前在 Unity Test Runner 中跑通 EditMode 与 PlayMode 测试。
- 涉及模拟层的改动必须补测试：确定性、边界条件、堵塞不丢物。
