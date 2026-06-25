# TASK-120 验证记录

日期：2026-06-25

## 范围

- 新增 `WaveConfig`、`SpawnSequence`、`WaveController`。
- 新增基础 `BattleHud`，显示神龛 HP、波次、敌人数、朱砂占位和符势占位。
- 在 `Battle_MVP` 中接入两波临时配置，验证预告、绘制占位、战斗、清场、结算和下一波推进。
- 让 TASK-110 的 PlayMode 验收暂停自动波次，避免测试互相污染。
- 未实现一笔输入、符线伤害、阵眼、法诀、Boss 或正式 6 波配置。

## Unity 与 MCP

- Unity instance：`game@8f449be4f6764976`
- Unity version：`6000.5.1f1`

## 验证

- `validate_script`：7 个新增/变更 C# 文件，0 errors / 0 warnings。
- 场景校验：`Battle_MVP` 为 0 issues / 0 missing scripts / 0 broken prefabs。
- EditMode：`OneStrokeDemon.Tests.EditMode`，11/11 通过。
- PlayMode：`OneStrokeDemon.Tests.PlayMode`，3/3 通过；两波临时配置只结算一次，清场后进入下一波，暂停和重启不遗留旧敌人。
- Console：最终 Error 级别复查为 0 条。

## 证据文件

- `scene_evidence.txt`
- `hud_layout.png`
- `test_results.json`
- `console_final.json`
