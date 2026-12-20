# TechLine

2D 自动化生产游戏（类异星工厂 / 戴森球计划），基于 Unity 6000.7.0f1 + URP 2D。

## 快速开始

1. 安装 Unity 6000.7.0f1（版本以 `ProjectSettings/ProjectVersion.txt` 为准）。
2. 打开 `D:\code\UnityProjects\TechLine`，等待包解析完成。
3. 打开 `Assets/Scenes/SampleScene.unity` 并运行；左上角会显示版本信息 HUD。

## 目录结构

- `Assets/Scripts/Core`：基础设施与通用工具
- `Assets/Scripts/Data`：ScriptableObject 配置
- `Assets/Scripts/Sim`：纯模拟逻辑（不依赖 MonoBehaviour）
- `Assets/Scripts/Save`：存档与序列化
- `Assets/Scripts/UI`：界面与输入
- `Assets/Tests/EditMode`、`Assets/Tests/PlayMode`：自动化测试

## 协作

分支命名、提交格式与验证要求见 [CONTRIBUTING.md](CONTRIBUTING.md)。
