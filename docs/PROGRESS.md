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
- TASK-210 — 开放符线触发、伤害、减速与印记
- TASK-220 — 闭合封阵与几何测试
- TASK-230 — 火/风阵眼与组合规则
- TASK-240 — 符势、敕令与神龛补攻
- TASK-300 — 三类敌人、6 波配置、法诀选择

## 当前风险

- TASK-020 结论为 KNOWN ISSUE：Unity 内微信转换已完成，但未在微信开发者工具或手机上验证。
- 微信转换 SDK 当前通过 embedded package 本地补丁接入；后续应关注官方 Unity `6000.5.1f1` 兼容版本并移除本地补丁。
- 微信 SDK 仍有 6 条非阻断 warning；转换阶段有一条非阻断 `UnMatched WXReplaceRules` Exception 日志，需要在开发者工具验证时重点关注运行时表现。
- 核心画线已通过模拟鼠标/触屏路径验证；仍需真机触屏手感验证。
- TASK-300 已完成纸傀妖、疾行鬼火、铁甲妖规则差异，6 波普通关卡配置，第 3 波后法诀三选一，以及快速测试波次配置。
- 火+风完整旋风 VFX 仍仅保留组合标记与敕令中心占位，后续由反馈/VFX 任务处理。
- Boss 仍未实现。

## 下一步

- 按 `prompts/01_NEXT_TASK.md`，下一个表内最靠前的 READY 任务是 TASK-310 — 吞墨年兽三阶段 Boss。
- 微信开发者工具和真机验证保留为 TASK-020 的人工后续步骤；不得把未运行的设备结果当作 PASS。

## 会话交接模板

```text
日期：2026-06-26
完成：TASK-000；TASK-010；TASK-020 平台 Spike；TASK-100 工程骨架、asmdef、Boot/MainMenu/Battle_MVP 场景、灰盒战斗布局、Tags/Layers/Sorting Layers、BattleBootstrap 空状态机；TASK-110 神龛、WaypointPath、纸傀妖占位 Prefab、基础敌人移动与对象池；TASK-120 WaveController、SpawnSequence/WaveConfig 和基础 BattleHud；TASK-200 一笔输入、采样、长度限制、RDP 简化、LineRenderer 预览、重画和确认；TASK-210 开放符线段池、segmentId 冷却、基础伤害、减速、镇妖印、命中闪白、印记图标和临时音效；TASK-220 闭合封阵几何判定、PolygonCollider2D 封阵、阵内叠印/减速/短定身、非法闭环回退开放线；TASK-230 火/风阵眼激活、火燃烧、风沿路径回退和火+风组合标记；TASK-240 符势累计、主动敕令、印记引爆、同波再次蓄满和神龛补攻；TASK-300 纸傀妖/疾行鬼火/铁甲妖、6 波普通关卡、第 3 波后法诀三选一和快速测试波次；删除 game/.git 并只使用根 Git；文档基线已对齐 Unity 6000.5.1f1 与 2D URP / URP 2D Renderer。
验证：Unity MCP active instance 为 game@8f449be4f6764976；Unity 版本为 6000.5.1f1；RendererData 为 UnityEngine.Rendering.Universal.Renderer2DData；TASK-300 相关脚本 validate_script 0 errors/0 warnings；Battle_MVP 场景校验 0 issues；EditMode 测试 40/40 通过；PlayMode 测试 9/9 通过；真实 Play Mode 验收通过，覆盖 6 波配置、第 3 波后法诀选择、面板隐藏和继续推进；截图和日志位于 artifacts/evals/TASK-300/。
未完成：TASK-300 未实现 Boss、教程、胜负结算、重开或完整单局闭环；TASK-020 未在微信开发者工具或手机上运行转换产物；本机未发现可调用的微信开发者工具 CLI。
已知问题：TASK-020 结论为 KNOWN ISSUE；BUG-0003 已通过 D-006 本地补丁解决，但仍需关注官方 SDK 更新；微信开发者工具和真机验证需人工完成。
下一任务：TASK-310 — 吞墨年兽三阶段 Boss。
关键文件：docs/TASKS.md；docs/PROGRESS.md；artifacts/evals/TASK-300/verification.md；game/Assets/_Game/Scenes/Battle_MVP.unity；game/Assets/_Game/Data/Enemies/；game/Assets/_Game/Data/Waves/；game/Assets/_Game/Data/Blessings/；game/Assets/_Game/Scripts/Blessings/；game/Assets/_Game/Scripts/Enemies/；game/Assets/_Game/Scripts/Waves/。
Git commit：见本次 TASK-300 原子提交。
```
