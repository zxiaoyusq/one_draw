# 项目进度

## 当前里程碑

- M1 — 工程骨架与核心玩法灰盒

## 最近通过的任务

- TASK-000 — 仓库与 Harness 初始化
- TASK-010 — Unity 6.5 项目与 MCP 冒烟
- TASK-020 — 微信小游戏 Unity 6.5 兼容性 Spike
- TASK-100 — 游戏目录、asmdef、场景和灰盒地图
- TASK-110 — 神龛、路径、基础敌人移动
- TASK-120 — 波次状态机与基础 HUD
- TASK-200 — 一笔输入、采样、长度限制和渲染

## 当前风险

- TASK-020 结论为 KNOWN ISSUE：Unity 内微信转换已完成，但未在微信开发者工具或手机上验证。
- 微信转换 SDK 当前通过 embedded package 本地补丁接入；后续应关注官方 Unity `6000.5.1f1` 兼容版本并移除本地补丁。
- 微信 SDK 仍有 6 条非阻断 warning；转换阶段有一条非阻断 `UnMatched WXReplaceRules` Exception 日志，需要在开发者工具验证时重点关注运行时表现。
- 核心画线已通过模拟鼠标/触屏路径验证；仍需真机触屏手感验证。
- TASK-200 只完成一笔输入、采样、长度限制和渲染；符线触发器、伤害、闭合封阵、阵眼、法诀、Boss 和正式 6 波配置仍未实现。

## 下一步

- 按 `prompts/01_NEXT_TASK.md`，下一个表内最靠前的 READY 任务是 TASK-210 — 开放符线触发、伤害、减速与印记。
- 微信开发者工具和真机验证保留为 TASK-020 的人工后续步骤；不得把未运行的设备结果当作 PASS。

## 会话交接模板

```text
日期：2026-06-25
完成：TASK-000；TASK-010；TASK-020 平台 Spike；TASK-100 工程骨架、asmdef、Boot/MainMenu/Battle_MVP 场景、灰盒战斗布局、Tags/Layers/Sorting Layers、BattleBootstrap 空状态机；TASK-110 神龛、WaypointPath、纸傀妖占位 Prefab、基础敌人移动与对象池；TASK-120 临时 2 波 WaveController、SpawnSequence/WaveConfig 和基础 BattleHud；TASK-200 一笔输入、采样、长度限制、RDP 简化、LineRenderer 预览、重画和确认；删除 game/.git 并只使用根 Git；文档基线已对齐 Unity 6000.5.1f1 与 2D URP / URP 2D Renderer。
验证：Unity MCP active instance 为 game@8f449be4f6764976；Unity 版本为 6000.5.1f1；RendererData 为 UnityEngine.Rendering.Universal.Renderer2DData；TASK-200 新增/变更 C# validate_script 0 errors/0 warnings；Battle_MVP 场景校验 0 issues；EditMode 测试 15/15 通过；PlayMode 测试 4/4 通过；覆盖慢画、快画达到墨量上限、离屏移动、触 UI 屏蔽、按钮接线、30 次连续重画无残留；截图和日志位于 artifacts/evals/TASK-200/。
未完成：TASK-200 未实现符线触发器、伤害、闭合封阵、阵眼、敕令、法诀、Boss、正式 6 波或完整单局闭环；TASK-020 未在微信开发者工具或手机上运行转换产物；本机未发现可调用的微信开发者工具 CLI。
已知问题：TASK-020 结论为 KNOWN ISSUE；BUG-0003 已通过 D-006 本地补丁解决，但仍需关注官方 SDK 更新；微信开发者工具和真机验证需人工完成。
下一任务：TASK-210 — 开放符线触发、伤害、减速与印记。
关键文件：docs/TASKS.md；docs/PROGRESS.md；artifacts/evals/TASK-200/verification.md；game/Assets/_Game/Scenes/Battle_MVP.unity；game/Assets/_Game/Scripts/Drawing/；game/Assets/_Game/Art/Graybox/RuneLine.mat。
Git commit：见本次 TASK-200 原子提交。
```
