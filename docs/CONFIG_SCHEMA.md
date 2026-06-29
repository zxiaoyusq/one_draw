# 配置字段说明

本文档说明 `config/excel/one_draw_config.xlsx` 中每个配置表字段的含义。字段名是导出契约，必须与 `tools/config_workbook.py`、`GameplayConfigData.cs` 和运行时 JSON 保持一致。

## 总规则

- 配置写内容：敌人、波次、刷怪、法诀、战斗平衡、Boss 阶段参数等可调内容必须来自配置表。
- 代码写规则：代码只实现计算、状态流转、校验和配置读取，不直接写死可策划调整的数值、文案或内容列表。
- 运行时写状态：当前血量、当前波次、临时印记、冷却、已选择法诀等局内状态不得写入配置。
- 新增或修改配置字段时，必须同步更新 Excel 源表、运行时 JSON、`GameplayConfigData.cs`、`GameplayConfigValidator`、导出工具、字段说明文档和相关测试。
- 若某个需求无法用现有配置表达，先扩展配置结构；不要为了赶进度把内容硬编码进 MonoBehaviour 或普通 C# 常量。

## EnemyConfig

| 字段 | 类型 | 必填 | 含义 | 规则/示例 |
|---|---:|:---:|---|---|
| `id` | int | 是 | 敌人唯一 ID，被 `SpawnConfig.enemyId` 和 `BossConfig.bossId` 引用。 | 稳定不复用；当前 `1001/1002/1003/9001`。 |
| `key` | string | 是 | 面向工具和审阅的稳定英文 key，不参与玩家显示。 | `snake_case`，同一表内唯一。 |
| `archetype` | enum | 是 | 运行时代码中的敌人类型，用于匹配 `EnemyArchetype` 和 Unity 资产。 | `PaperDemon` / `SwiftWisp` / `IroncladDemon` / `InkNianBoss`。 |
| `name` | string | 是 | 玩家可见敌人名称。 | 用于 UI、日志和配置审阅。 |
| `maxHealth` | int | 是 | 敌人出生时最大生命值。 | 必须大于 0。 |
| `moveSpeed` | float | 是 | 敌人沿 `WaypointPath` 前进速度，单位为世界单位/秒。 | 必须大于 0。 |
| `shrineDamage` | int | 是 | 敌人抵达神龛时造成的伤害。 | 不能为负数。 |
| `openRuneDamageMultiplier` | float | 是 | 敌人受到开放符线基础伤害时的倍率。 | 不能为负数；铁甲妖当前为 `0.45`。 |
| `canBeImmobilizedBySeal` | bool | 是 | 是否会被封阵叠印后的短定身影响。 | Boss 为 `false`，普通敌人通常为 `true`。 |
| `despawnOnReachShrine` | bool | 是 | 抵达神龛后是否离场回收。 | Boss 为 `false`，普通敌人为 `true`。 |
| `bodyColor` | string | 是 | 灰盒敌人的显示颜色。 | HTML 色值，如 `#F2DBA8` 或 `#FFFFFFFF`。 |

## WaveConfig

| 字段 | 类型 | 必填 | 含义 | 规则/示例 |
|---|---:|:---:|---|---|
| `id` | int | 是 | 波次配置行唯一 ID。 | 建议 `stageId * 100 + waveIndex`。 |
| `stageId` | int | 是 | 所属关卡 ID。 | 当前 MVP 只有 `1001`。 |
| `waveIndex` | int | 是 | 波次顺序，从 1 开始。 | 必须唯一；运行时按场景 wave 数组顺序匹配。 |
| `name` | string | 是 | 波次玩家可见/调试显示名。 | 显示在 HUD 和验证日志中。 |
| `spawnGroup` | int | 是 | 引用 `SpawnConfig` 中的一组刷怪序列。 | 必须存在于 `SpawnConfig.spawnGroup`。 |
| `clearRequired` | bool | 是 | 是否要求本波清场后再进入下一阶段。 | 当前 MVP 应保持 `true`；字段为后续扩展预留。 |

## SpawnConfig

| 字段 | 类型 | 必填 | 含义 | 规则/示例 |
|---|---:|:---:|---|---|
| `spawnGroup` | int | 是 | 刷怪组 ID，被 `WaveConfig.spawnGroup` 引用。 | 同组多行按表格顺序依次执行。 |
| `enemyId` | int | 是 | 本序列生成的敌人 ID。 | 必须存在于 `EnemyConfig.id`。 |
| `count` | int | 是 | 本序列生成敌人数量。 | 必须大于 0。 |
| `interval` | float | 是 | 同一序列中相邻敌人的生成间隔，单位秒。 | 不能为负数。 |
| `pathIndex` | int | 是 | 使用 `Battle_MVP` 场景 `enemyPaths` 的索引。 | 当前 `0` 为左路，`1` 为右路；越界会被运行时夹取。 |

## BlessingConfig

| 字段 | 类型 | 必填 | 含义 | 规则/示例 |
|---|---:|:---:|---|---|
| `type` | enum | 是 | 法诀类型，绑定运行时 `BlessingType`。 | `CinnabarFierce` / `ReturningEdict` / `SmallSealArt`。 |
| `name` | string | 是 | 法诀按钮显示名。 | 玩家可见文本。 |
| `description` | string | 是 | 法诀说明文本。 | 必须与实际效果一致。 |
| `openDamageMultiplier` | float | 否 | 朱砂烈对开放符线基础伤害的倍率。 | 仅 `CinnabarFierce` 使用；空值保留兜底。 |
| `returnDamageMultiplier` | float | 否 | 回锋敕返程敕令按首次伤害折算的倍率。 | 仅 `ReturningEdict` 使用；当前 `0.5`。 |
| `smallSealAreaThreshold` | float | 否 | 小阵真诀判定小封阵的面积阈值。 | 仅 `SmallSealArt` 使用；封阵面积小于该值生效。 |
| `smallSealMarkTickMultiplier` | float | 否 | 小阵真诀使封阵叠印 tick 间隔缩短的倍率。 | 仅 `SmallSealArt` 使用；`0.6` 表示更快。 |
| `smallSealEdictDamageMultiplier` | float | 否 | 小阵真诀使封阵敕令伤害提高的倍率。 | 仅 `SmallSealArt` 使用；`1.4` 表示 +40%。 |

## BattleBalance

| 字段 | 类型 | 必填 | 含义 | 规则/示例 |
|---|---:|:---:|---|---|
| `configVersion` | string | 是 | 配置版本号。 | 建议按日期递增，如 `2026.06.27.001`。 |
| `minClientVersion` | string | 是 | 兼容该配置的最低客户端版本。 | MVP 当前为 `0.1.0`。 |
| `stageId` | int | 是 | 当前配置对应的关卡 ID。 | 当前 MVP 只有 `1001`。 |
| `stageName` | string | 是 | 关卡显示名。 | 当前为 `旧镇妖司`。 |
| `blessingAfterWaveNumber` | int | 是 | 第几波结束后弹出法诀三选一。 | 当前为 `3`。 |
| `wavePreviewSeconds` | float | 是 | 进入每波前的预告时长，单位秒。 | 不能为负数。 |
| `drawingSeconds` | float | 是 | 普通波次进入画符阶段后的最短停留时长，单位秒；到时后仍必须等待玩家点击确认才出怪。 | 不能为负数；设为 0 表示确认后可立刻出怪。 |
| `resolvedSeconds` | float | 是 | 波次清场后的结算等待时长，单位秒。 | 不能为负数。 |
| `cinnabarLength` | float | 是 | HUD 显示的朱砂长度占位值。 | 必须大于 0。 |
| `shrineMaxHealth` | int | 是 | 神龛最大生命值。 | 必须大于 0。 |
| `maxRuneForce` | int | 是 | 符势最大值，达到后可释放敕令。 | 必须大于 0。 |
| `strokeMaxLength` | float | 是 | 单笔绘制最大长度。 | 必须大于 0。 |
| `strokeMinSampleDistance` | float | 是 | 输入采样最小距离，单位世界单位。 | 必须大于 0。 |
| `strokeSimplifyTolerance` | float | 是 | RDP 简化容差。 | 不能为负数；越大点越少。 |
| `strokeMaxSimplifiedPoints` | int | 是 | 简化后最多保留点数。 | 必须大于等于 2。 |
| `maxActivatedElementNodes` | int | 是 | 一笔最多激活的阵眼数量。 | 当前 MVP 为 `2`。 |
| `openRuneBaseDamage` | int | 是 | 开放符线命中的基础伤害。 | 不能为负数。 |
| `openHitForceGain` | int | 是 | 开放符线有效命中获得的符势。 | 不能为负数。 |
| `segmentCooldownSeconds` | float | 是 | 同敌人同线段再次触发的冷却秒数。 | 不能为负数。 |
| `openSlowMultiplier` | float | 是 | 开放符线减速倍率。 | `0.8` 表示移动速度变为 80%。 |
| `openSlowSeconds` | float | 是 | 开放符线减速持续秒数。 | 不能为负数。 |
| `duplicateTolerance` | float | 是 | 判断重复描线的容差。 | 不能为负数。 |
| `sealCloseDistance` | float | 是 | 封阵首尾闭合距离阈值。 | 必须大于 0。 |
| `sealMinimumArea` | float | 是 | 封阵最小有效面积。 | 必须大于 0。 |
| `sealMinimumPointCount` | int | 是 | 封阵最少有效点数。 | 必须大于等于 3。 |
| `sealMarkTickSeconds` | float | 是 | 封阵内叠印 tick 间隔秒数。 | 必须大于 0。 |
| `sealSlowMultiplier` | float | 是 | 封阵内敌人减速倍率。 | `0.75` 表示移动速度变为 75%。 |
| `sealImmobilizeMarks` | int | 是 | 普通敌人叠到多少印后短定身。 | 必须大于等于 1。 |
| `sealImmobilizeSeconds` | float | 是 | 封阵短定身持续秒数。 | 不能为负数。 |
| `fireDamagePerSecond` | float | 是 | 火阵眼燃烧每秒伤害。 | 不能为负数。 |
| `fireBurnSeconds` | float | 是 | 火阵眼燃烧持续秒数。 | 不能为负数。 |
| `windKnockbackDistance` | float | 是 | 风阵眼沿路径反推距离。 | 不能为负数。 |
| `windCooldownSeconds` | float | 是 | 同敌人风击退冷却秒数。 | 不能为负数。 |
| `edictBaseDamage` | int | 是 | 敕令脉冲基础伤害。 | 不能为负数。 |
| `edictDamagePerMark` | int | 是 | 每层镇妖印引爆追加伤害。 | 不能为负数。 |
| `edictPulseRadius` | float | 是 | 敕令脉冲命中半径。 | 必须大于 0。 |
| `shrineAttackInterval` | float | 是 | 神龛自动补攻间隔秒数。 | 必须大于 0。 |
| `shrineAttackDamage` | int | 是 | 神龛自动补攻伤害。 | 不能为负数。 |

## BossConfig

| 字段 | 类型 | 必填 | 含义 | 规则/示例 |
|---|---:|:---:|---|---|
| `bossId` | int | 是 | Boss 使用的敌人 ID。 | 必须存在于 `EnemyConfig.id`，当前为 `9001`。 |
| `phasePreviewSeconds` | float | 是 | Boss 换阶段预览/允许重画时长。 | 不能为负数。 |
| `phaseOneSwitchSeconds` | float | 是 | P1 左右路径切换间隔秒数。 | 必须大于 0。 |
| `phaseTwoDisableIntervalSeconds` | float | 是 | P2 禁用高触发线段的间隔秒数。 | 必须大于 0。 |
| `phaseTwoDisableSeconds` | float | 是 | P2 单次禁线持续秒数。 | 必须大于 0。 |
| `phaseTwoSummonIntervalSeconds` | float | 是 | P2 召唤纸傀的间隔秒数。 | 必须大于 0。 |
| `phaseTwoHealthRatio` | float | 是 | Boss 血量比例低于等于该值进入 P2。 | 0 到 1；必须高于 `phaseThreeHealthRatio`。 |
| `phaseThreeHealthRatio` | float | 是 | Boss 血量比例低于等于该值进入 P3。 | 0 到 1；必须低于 `phaseTwoHealthRatio`。 |
