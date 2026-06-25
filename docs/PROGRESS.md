# 项目进度

## 当前里程碑

- M0 — 环境、Harness 与平台兼容性

## 最近通过的任务

- TASK-000 — 仓库与 Harness 初始化
- TASK-010 — Unity 6.5 项目与 MCP 冒烟

## 当前风险

- Unity 6.5 与微信小游戏转换插件的兼容性尚未验证。
- 核心画线触发是否在触屏上足够稳定尚未验证。

## 下一步

- 按 `prompts/01_NEXT_TASK.md`，下一个表内最靠前的 READY 任务是 TASK-020 — 微信小游戏 Unity 6.5 兼容性 Spike。
- TASK-100 也已因依赖 TASK-010 完成而变为 READY；不要在同一轮顺手执行。

## 会话交接模板

```text
日期：2026-06-25
完成：TASK-000；TASK-010；删除 game/.git 并只使用根 Git；文档基线已对齐 Unity 6000.5.1f1 与 2D URP / URP 2D Renderer；通过 MCP 创建并保存 MCP_Smoke 场景；通过 MCP 创建 OneDraw_2DRenderer 并接入默认/Quality Render Pipeline；创建最小 EditMode 冒烟测试。
验证：Unity MCP active instance 为 game@8f449be4f6764976；Unity 版本为 6000.5.1f1；RendererData 为 UnityEngine.Rendering.Universal.Renderer2DData；EditMode 测试 2/2 通过；PlayMode runner 0 failed；真实 Play Mode Console 最终为 0 条；截图保存于 artifacts/evals/TASK-010/mcp_smoke_gameview.png 和 artifacts/evals/TASK-010/mcp_smoke_playmode.png。
未完成：未安装或验证微信小游戏转换 SDK；未创建玩法代码；TASK-010 不包含正式 PlayMode 测试用例。
已知问题：无 TASK-010 阻断问题；平台兼容性仍待 TASK-020 验证。
下一任务：TASK-020 — 微信小游戏 Unity 6.5 兼容性 Spike。
关键文件：docs/TASKS.md；docs/PROGRESS.md；docs/BUGS.md；artifacts/evals/TASK-010/verification.md；game/Assets/_Game/Tests/EditMode/McpSmokeTests.cs；game/Assets/_Game/Tests/Fixtures/MCP_Smoke.unity；game/Assets/Settings/OneDraw_2DRenderer.asset。
Git commit：见本次 TASK-010 原子提交。
```
