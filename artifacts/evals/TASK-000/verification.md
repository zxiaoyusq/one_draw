# TASK-000 验证记录

日期：2026-06-25

## Git 与目录

- `D:\dev\game\one_draw` 原本执行 `git status` 返回：`fatal: not a git repository`。
- 已执行 `git init`，根目录现在是空 Git 仓库，当前分支为 `master`，尚无 commit。
- `game/` 存在，且按人工确认已删除 `game/.git`，现在只使用根目录 Git。
- 根目录 `git add --dry-run --verbose .` 可直接看到 `game/Assets`、`game/Packages`、`game/ProjectSettings` 文件，没有 embedded repo 警告。
- 已新增根目录 `.gitattributes` 定义 Unity 属性宏，并从 `game/.gitattributes` 移除子目录中不合法的宏定义。
- 根目录 `.gitignore` 和 `game/.gitignore` 能忽略 `game/Library`、`game/Temp`、`game/Logs`、`game/UserSettings`，未发现 `game/Assets`、`game/Packages`、`game/ProjectSettings` 被 ignore。

## Unity 与 MCP

- `.codex/config.toml` 配置 `unityMCP`：`http://localhost:8080/mcp`，`enabled = true`，`required = false`。
- `mcpforunity://custom-tools` 可读，返回 `tool_count = 30`。
- `mcpforunity://instances` 返回 1 个实例：`game@8f449be4f6764976`。
- 已设置 active instance：`game@8f449be4f6764976`。
- MCP 实例报告 Unity 版本：`6000.5.1f1`。
- `game/ProjectSettings/ProjectVersion.txt` 内容为 `m_EditorVersion: 6000.5.1f1`。
- `game/Packages/manifest.json` 包含 `com.coplaydev.unity-mcp` 与 `com.unity.render-pipelines.universal`。
- `read_console` 返回 7 条 MCP 启动/连接日志，未返回玩法或编译相关错误；本任务未改 Unity 资源。

## 结果

- TASK-000 没有创建玩法代码。
- TASK-000 满足仓库 Harness 验收：根仓库可纳入启动包与 Unity 工程内容，Unity 生成目录被忽略，证据已保存。
- 未运行 Play Mode 或 Unity 测试：TASK-000 无玩法代码，验证范围为仓库结构和 MCP 连接状态。
- TASK-010 仍不满足前置：当前 Unity 版本和渲染管线与文档基线不一致。
