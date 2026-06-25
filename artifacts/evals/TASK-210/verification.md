# TASK-210 验证记录

日期：2026-06-25

## 范围

- 新增开放符线运行时 `OpenRuneRuntime` 和池化 `RuneSegmentTrigger`。
- 敌人穿开放符线段时获得基础伤害 10、1 层镇妖印、0.8 秒 20% 减速。
- 同一敌人对同一 segmentId 使用 0.35 秒触发冷却；不同线段可分别触发。
- 重叠/重复描画的近重复线段会被过滤，避免重复刷伤害。
- 新增 `Damageable`、`DemonMarkController`、`DemonHitFeedback`，并接入 PaperDemon Prefab。
- Battle 场景中 `RuneStrokeInput` 接入 `OpenRuneRuntime`、`AudioSource` 和 `RuneSegmentPool`；Main Camera 补 `AudioListener`。
- 未实现闭合封阵、阵眼、符势、敕令、法诀、Boss 或正式 6 波平衡。

## 验证

- `validate_script`：TASK-210 相关运行时代码 0 errors / 0 warnings。
- 场景校验：`Battle_MVP` 为 0 issues / 0 missing scripts / 0 broken prefabs。
- EditMode：`OneStrokeDemon.Tests.EditMode`，20/20 通过。
- PlayMode：`OneStrokeDemon.Tests.PlayMode`，5/5 通过；新增测试覆盖 Battle 场景内开放符线命中、伤害、印记、减速、击杀回池且不伤神龛。
- Play Mode 证据状态：1 个符线段命中，敌人 HP 20→10，印记 1 层，移动倍率 0.8。
- Console：最终 Error 级别复查为 0 条。

## 证据文件

- `open_rune_hit.png`
- `scene_evidence.txt`
- `test_results.json`
- `console_final.json`
