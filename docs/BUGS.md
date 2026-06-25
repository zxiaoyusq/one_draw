# 缺陷记录

| ID | 严重级 | 状态 | 复现步骤 | 期望 | 实际 | 证据 | 关联任务 |
|---|---|---|---|---|---|---|---|
| BUG-0001 | Blocker | Resolved | 在根目录运行 `git init` 后执行 `git add --dry-run --verbose .` | 根仓库可纳入启动包，并追踪 `game/Assets`、`game/Packages`、`game/ProjectSettings` | 已按人工确认删除 `game/.git`，根仓库现在可直接追踪 Unity 工程内容 | `artifacts/evals/TASK-000/verification.md` | TASK-000 |
| BUG-0002 | Major | Resolved | 读取 `mcpforunity://instances`、`game/ProjectSettings/ProjectVersion.txt`、`game/Packages/manifest.json` 和 RendererData 资产 | Unity 项目为 `6000.5.1f1`，使用 2D URP / URP 2D Renderer | 已通过 MCP 创建 `OneDraw_2DRenderer` 并将默认/Quality Render Pipeline 指向 `UnityEngine.Rendering.Universal.Renderer2DData` | `artifacts/evals/TASK-010/verification.md` | TASK-010 |
| BUG-0003 | Blocker | Resolved | 在 Unity `6000.5.1f1` 中通过 Package Manager 安装 `https://github.com/wechat-miniprogram/minigame-tuanjie-transform-sdk.git#ed4ad28f433c6b52b5fd3f22a6fa155a0c98c228` | 官方微信转换 SDK 导入后可编译，并可继续执行微信小游戏转换 | 已按 D-006 将同一官方 commit 固定为 embedded package，并补丁 `WXRuntimeExtDef.cs`；Unity 无 C# compile error，微信转换生成 `minigame/project.config.json` | `artifacts/evals/TASK-020/sdk_error.json`；`artifacts/evals/TASK-020/sdk_patch.md`；`artifacts/evals/TASK-020/wechat_conversion.md` | TASK-020 |

严重级：Blocker / Critical / Major / Minor / Polish。
