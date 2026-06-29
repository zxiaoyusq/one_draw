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
- TASK-310 — 吞墨年兽三阶段 Boss
- TASK-400 — 教程、结算、重开和完整闭环

## 最近工程改动

- CONFIG-PIPELINE — 已按“代码写规则，配置写内容，运行时写状态”接入 MVP 配置管线：策划编辑 `config/excel/one_draw_config.xlsx`，通过 `tools/config_workbook.py` 导出 `game/Assets/_Game/Resources/Config/one_draw_config.json`，运行时由 `GameplayConfigService` 校验并覆盖现有敌人、波次、刷怪、法诀、战斗平衡和 Boss 参数；证据位于 `artifacts/evals/CONFIG-PIPELINE/`。
- CONFIG-SCHEMA — 已新增 `docs/CONFIG_SCHEMA.md` 和 `config/excel/one_draw_config_fields.csv` 说明每个配置字段含义；导出工具模板会生成 `FieldDoc` sheet，并新增 `update-field-doc` 命令用于在 Excel 关闭后把字段说明写回工作簿。当前 `one_draw_config.xlsx` 被 Excel/其他进程锁定，本次未强行写入该 sheet；证据位于 `artifacts/evals/CONFIG-SCHEMA/`。

## 当前风险

- TASK-020 结论为 KNOWN ISSUE：Unity 内微信转换已完成，但未在微信开发者工具或手机上验证。
- 微信转换 SDK 当前通过 embedded package 本地补丁接入；后续应关注官方 Unity `6000.5.1f1` 兼容版本并移除本地补丁。
- 微信 SDK 仍有 6 条非阻断 warning；转换阶段有一条非阻断 `UnMatched WXReplaceRules` Exception 日志，需要在开发者工具验证时重点关注运行时表现。
- 核心画线已通过模拟鼠标/触屏路径验证；仍需真机触屏手感验证。
- TASK-300 已完成纸傀妖、疾行鬼火、铁甲妖规则差异，6 波普通关卡配置，第 3 波后法诀三选一，以及快速测试波次配置。
- TASK-310 已完成吞墨年兽三阶段 Boss、阶段切换重画、P2 临时禁线与召唤、P3 环形路径和 Boss 血条。
- 火+风完整旋风 VFX 仍仅保留组合标记与敕令中心占位，后续由反馈/VFX 任务处理。
- TASK-400 已完成主菜单入口、教程 Coach、暂停/静音、胜负结算、评分、失败提示、结果页重开和连续重开状态清理。

## 最近修复

- BUG-0005 — 已修正普通波次会在固定 `drawingSeconds` 后自动出怪的问题；现在每波先进入画符阶段，清空旧符线，并等待玩家确认有效笔迹后才进入战斗；证据位于 `artifacts/evals/BUG-0005/`。
- BUG-0004 — 已修正 MainMenu/Battle_MVP 可见 TMP 文本、运行时 HUD/教程/结算文案和 MVP 数据显示名的中英混杂与中文缺字问题；新增 `NotoSansSC SDF` TMP 动态字体，证据位于 `artifacts/evals/TASK-400-text-fix/`。
- CONFIG-PIPELINE — 新增 Excel 到 JSON 导出工具、运行时配置服务和配置校验测试；全量 EditMode 47/47、全量 PlayMode 13/13 通过。

## 下一步

- 按 `prompts/01_NEXT_TASK.md`，下一个表内最靠前的 READY 任务是 TASK-410 — 正式美术生产与导入。
- 微信开发者工具和真机验证保留为 TASK-020 的人工后续步骤；不得把未运行的设备结果当作 PASS。

## 会话交接模板

最新补充：BUG-0005 已修正普通波次自动出怪；`WaveController` 现在进入画符阶段后等待本波有效确认，确认前不会进入 `WaveCombat`。验证结果为相关 PlayMode 2/2、全量 PlayMode 14/14、全量 EditMode 47/47 通过；证据位于 `artifacts/evals/BUG-0005/`。
配置补充：CONFIG-PIPELINE 已完成 Excel 源表、导出工具、运行时 JSON、`GameplayConfigService`、配置覆盖入口和 EditMode 校验测试；验证结果为配置专项 3/3、全量 EditMode 47/47、全量 PlayMode 13/13 通过；证据位于 `artifacts/evals/CONFIG-PIPELINE/`。
配置补充：CONFIG-SCHEMA 已完成字段说明文档、字段 CSV、配置变更规则和工具模板 `FieldDoc` sheet 支持；若需把字段说明写入正式 xlsx，先关闭 Excel，再运行 `python tools\config_workbook.py update-field-doc config\excel\one_draw_config.xlsx`。

```text
日期：2026-06-29
完成：TASK-000；TASK-010；TASK-020 平台 Spike；TASK-100 工程骨架、asmdef、Boot/MainMenu/Battle_MVP 场景、灰盒战斗布局、Tags/Layers/Sorting Layers、BattleBootstrap 空状态机；TASK-110 神龛、WaypointPath、纸傀妖占位 Prefab、基础敌人移动与对象池；TASK-120 WaveController、SpawnSequence/WaveConfig 和基础 BattleHud；TASK-200 一笔输入、采样、长度限制、RDP 简化、LineRenderer 预览、重画和确认；TASK-210 开放符线段池、segmentId 冷却、基础伤害、减速、镇妖印、命中闪白、印记图标和临时音效；TASK-220 闭合封阵几何判定、PolygonCollider2D 封阵、阵内叠印/减速/短定身、非法闭环回退开放线；TASK-230 火/风阵眼激活、火燃烧、风沿路径回退和火+风组合标记；TASK-240 符势累计、主动敕令、印记引爆、同波再次蓄满和神龛补攻；TASK-300 纸傀妖/疾行鬼火/铁甲妖、6 波普通关卡、第 3 波后法诀三选一和快速测试波次；TASK-310 吞墨年兽三阶段 Boss、阶段重画、P2 禁线召唤、P3 环形路径和 Boss 血条；TASK-400 主菜单入口、教程 Coach、暂停/静音、胜负结算、评分、失败提示、结果页重开和连续重开状态清理；BUG-0004 界面中文文本与 TMP 中文字体修复；BUG-0005 普通波次等待确认后才出怪；删除 game/.git 并只使用根 Git；文档基线已对齐 Unity 6000.5.1f1 与 2D URP / URP 2D Renderer。
验证：Unity MCP active instance 为 game@8f449be4f6764976；Unity 版本为 6000.5.1f1；RendererData 为 UnityEngine.Rendering.Universal.Renderer2DData；Battle_MVP 场景校验 0 issues；TASK-400 PlayMode 测试 3/3 通过；全量 EditMode 测试 47/47 通过；全量 PlayMode 测试 14/14 通过；真实 Play Mode 验收通过，覆盖 MainMenu Start/Mute、Battle Pause/Mute、教程、胜利结算、失败结算、结果页重开和连续 3 次重开；BUG-0004 验证全量 EditMode 44/44、全量 PlayMode 13/13、Unity Console 0 error/warning、Battle_MVP Play Mode 中文截图通过；BUG-0005 验证普通波次确认前不刷怪、确认后刷怪；截图和日志位于 artifacts/evals/TASK-400/、artifacts/evals/TASK-400-text-fix/ 与 artifacts/evals/BUG-0005/。
未完成：TASK-020 未在微信开发者工具或手机上运行转换产物；本机未发现可调用的微信开发者工具 CLI；TASK-410 需要人工提供或确认正式美术 Selected 素材。
已知问题：TASK-020 结论为 KNOWN ISSUE；BUG-0003 已通过 D-006 本地补丁解决，但仍需关注官方 SDK 更新；微信开发者工具和真机验证需人工完成。
下一任务：TASK-410 — 正式美术生产与导入。
关键文件：docs/TASKS.md；docs/PROGRESS.md；docs/BUGS.md；artifacts/evals/TASK-400/verification.md；artifacts/evals/TASK-400-text-fix/battle-playmode.png；artifacts/evals/BUG-0005/verification.md；game/Assets/ThirdParty/Fonts/NotoSansSC SDF.asset；game/Assets/_Game/Scenes/MainMenu.unity；game/Assets/_Game/Scenes/Battle_MVP.unity；game/Assets/_Game/Scripts/Core/BattleFlowController.cs；game/Assets/_Game/Scripts/Drawing/StrokeInputController.cs；game/Assets/_Game/Scripts/UI/BattleHud.cs；game/Assets/_Game/Scripts/UI/ResultPanel.cs；game/Assets/_Game/Scripts/UI/TutorialCoach.cs；game/Assets/_Game/Scripts/Waves/WaveController.cs；game/Assets/_Game/Tests/PlayMode/Task120WaveControllerPlayModeTests.cs；game/Assets/_Game/Tests/PlayMode/Task400LoopPlayModeTests.cs。
Git commit：见本次 BUG-0004 原子提交。
```
