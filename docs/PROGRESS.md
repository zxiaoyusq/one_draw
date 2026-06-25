# 项目进度

## 当前里程碑

- M1 — 工程骨架与核心玩法灰盒

## 最近通过的任务

- TASK-000 — 仓库与 Harness 初始化
- TASK-010 — Unity 6.5 项目与 MCP 冒烟
- TASK-020 — 微信小游戏 Unity 6.5 兼容性 Spike
- TASK-100 — 游戏目录、asmdef、场景和灰盒地图
- TASK-110 — 神龛、路径、基础敌人移动

## 当前风险

- TASK-020 结论为 KNOWN ISSUE：Unity 内微信转换已完成，但未在微信开发者工具或手机上验证。
- 微信转换 SDK 当前通过 embedded package 本地补丁接入；后续应关注官方 Unity `6000.5.1f1` 兼容版本并移除本地补丁。
- 微信 SDK 仍有 6 条非阻断 warning；转换阶段有一条非阻断 `UnMatched WXReplaceRules` Exception 日志，需要在开发者工具验证时重点关注运行时表现。
- 核心画线触发是否在触屏上足够稳定尚未验证。
- TASK-110 只完成基础路径移动、抵达扣血和回池；波次、画线、符线伤害、阵眼、HUD 和 Boss 仍未实现。

## 下一步

- 按 `prompts/01_NEXT_TASK.md`，下一个表内最靠前的 READY 任务是 TASK-120 — 波次状态机与基础 HUD。
- TASK-200 依赖 TASK-100，当前也已 READY；按表顺序一次仍只执行一个 READY 任务。
- 微信开发者工具和真机验证保留为 TASK-020 的人工后续步骤；不得把未运行的设备结果当作 PASS。

## 会话交接模板

```text
日期：2026-06-25
完成：TASK-000；TASK-010；TASK-020 平台 Spike；TASK-100 工程骨架、asmdef、Boot/MainMenu/Battle_MVP 场景、灰盒战斗布局、Tags/Layers/Sorting Layers、BattleBootstrap 空状态机；TASK-110 神龛、WaypointPath、纸傀妖占位 Prefab、基础敌人移动与对象池；删除 game/.git 并只使用根 Git；文档基线已对齐 Unity 6000.5.1f1 与 2D URP / URP 2D Renderer。
验证：Unity MCP active instance 为 game@8f449be4f6764976；Unity 版本为 6000.5.1f1；RendererData 为 UnityEngine.Rendering.Universal.Renderer2DData；TASK-110 新增/变更 C# validate_script 0 errors/0 warnings；Battle_MVP 场景校验 0 issues；EditMode 测试 10/10 通过；PlayMode 测试 2/2 通过；20 个纸傀妖占位敌人全部沿路径抵达神龛、每个只扣一次血并回池；截图和日志位于 artifacts/evals/TASK-110/。
未完成：TASK-110 未实现波次、绘制输入、符线伤害、阵眼、HUD、Boss 或完整单局闭环；TASK-020 未在微信开发者工具或手机上运行转换产物；本机未发现可调用的微信开发者工具 CLI。
已知问题：TASK-020 结论为 KNOWN ISSUE；BUG-0003 已通过 D-006 本地补丁解决，但仍需关注官方 SDK 更新；微信开发者工具和真机验证需人工完成。
下一任务：TASK-120 — 波次状态机与基础 HUD。
关键文件：docs/TASKS.md；docs/PROGRESS.md；artifacts/evals/TASK-110/verification.md；game/Assets/_Game/Scenes/Battle_MVP.unity；game/Assets/_Game/Scripts/Enemies/；game/Assets/_Game/Scripts/Combat/；game/Assets/_Game/Prefabs/Enemies/PaperDemon.prefab；game/Assets/_Game/Data/Enemies/PaperDemonConfig.asset。
Git commit：见本次 TASK-110 原子提交。
```
