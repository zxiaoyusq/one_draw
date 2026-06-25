# 缺陷记录

| ID | 严重级 | 状态 | 复现步骤 | 期望 | 实际 | 证据 | 关联任务 |
|---|---|---|---|---|---|---|---|
| BUG-0001 | Blocker | Resolved | 在根目录运行 `git init` 后执行 `git add --dry-run --verbose .` | 根仓库可纳入启动包，并追踪 `game/Assets`、`game/Packages`、`game/ProjectSettings` | 已按人工确认删除 `game/.git`，根仓库现在可直接追踪 Unity 工程内容 | `artifacts/evals/TASK-000/verification.md` | TASK-000 |
| BUG-0002 | Blocker | Open | 读取 `mcpforunity://instances`、`game/ProjectSettings/ProjectVersion.txt` 和 `game/Packages/manifest.json` | Unity 项目为 `6000.5.0f1` 2D Core / Built-in Render Pipeline | 当前 Unity 为 `6000.5.1f1`，并包含 URP 包与 URP 设置资源 | `artifacts/evals/TASK-000/verification.md` | TASK-010 |

严重级：Blocker / Critical / Major / Minor / Polish。
