# 缺陷记录

| ID | 严重级 | 状态 | 复现步骤 | 期望 | 实际 | 证据 | 关联任务 |
|---|---|---|---|---|---|---|---|
| BUG-0001 | Blocker | Resolved | 在根目录运行 `git init` 后执行 `git add --dry-run --verbose .` | 根仓库可纳入启动包，并追踪 `game/Assets`、`game/Packages`、`game/ProjectSettings` | 已按人工确认删除 `game/.git`，根仓库现在可直接追踪 Unity 工程内容 | `artifacts/evals/TASK-000/verification.md` | TASK-000 |
| BUG-0002 | Major | Resolved | 读取 `mcpforunity://instances`、`game/ProjectSettings/ProjectVersion.txt`、`game/Packages/manifest.json` 和 RendererData 资产 | Unity 项目为 `6000.5.1f1`，使用 2D URP / URP 2D Renderer | 已通过 MCP 创建 `OneDraw_2DRenderer` 并将默认/Quality Render Pipeline 指向 `UnityEngine.Rendering.Universal.Renderer2DData` | `artifacts/evals/TASK-010/verification.md` | TASK-010 |

严重级：Blocker / Critical / Major / Minor / Polish。
