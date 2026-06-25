# 项目进度

## 当前里程碑

- M0 — 环境、Harness 与平台兼容性

## 最近通过的任务

- TASK-000 — 仓库与 Harness 初始化

## 当前风险

- TASK-010 前置不满足：Unity MCP 已连接，但项目版本为 `6000.5.1f1`，且当前工程包含 URP；文档固定要求 `6000.5.0f1` 与 2D Core / Built-in Render Pipeline。
- Unity 6.5 与微信小游戏转换插件的兼容性尚未验证。
- 核心画线触发是否在触屏上足够稳定尚未验证。

## 下一步

- 人工将 Unity 工程对齐到 `6000.5.0f1` 2D Core / Built-in Render Pipeline，或先写决策变更版本/渲染管线；确认前 TASK-010 保持 BLOCKED。

## 会话交接模板

```text
日期：2026-06-25
完成：TASK-000；读取 AGENTS.md 与 docs/ 全部 Markdown；初始化根 Git；按人工确认删除 game/.git；根仓库可直接追踪 game/Assets、game/Packages、game/ProjectSettings；创建 TASK-000 证据目录。
验证：game/.git 不存在且根 .git 存在；git add dry-run 显示 Unity 工程文件会被根仓库追踪；game/Library、game/Temp、game/Logs、game/UserSettings 被忽略；Unity MCP active instance 为 game@8f449be4f6764976；read_console 返回 MCP 连接日志。
未完成：未运行 Unity Play Mode/测试，TASK-000 未创建玩法代码且验证范围为仓库 Harness。
已知问题：BUG-0002 Unity 版本和渲染管线与文档不一致。
下一任务：人工将 Unity 工程对齐到 `6000.5.0f1` 2D Core / Built-in Render Pipeline，或先写决策变更版本/渲染管线；确认前 TASK-010 保持 BLOCKED。
关键文件：docs/TASKS.md；docs/PROGRESS.md；docs/BUGS.md；artifacts/evals/TASK-000/verification.md。
Git commit：提交后填写。
```
