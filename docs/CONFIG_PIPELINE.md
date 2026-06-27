# 配置管线

## 原则

`代码写规则，配置写内容，运行时写状态`。MVP 只把已经存在的玩法内容接入配置：敌人、波次、刷怪、法诀、战斗平衡和 Boss 阶段参数；不新增掉落、建筑、科技、英雄等非 MVP 系统。

## 文件

- 策划源表：`config/excel/one_draw_config.xlsx`
- 字段字典：`docs/CONFIG_SCHEMA.md`
- 策划可读字段表：`config/excel/one_draw_config_fields.csv`
- 导出工具：`tools/config_workbook.py`
- 运行时 JSON：`game/Assets/_Game/Resources/Config/one_draw_config.json`
- 运行时入口：`GameplayConfigService`

## 表

- `EnemyConfig`：敌人 ID、类型、显示名、生命、速度、神龛伤害、开放符线倍率、封阵控制和颜色。
- `WaveConfig`：关卡、波次序号、显示名、刷怪组。
- `SpawnConfig`：刷怪组、敌人 ID、数量、间隔、路径索引。
- `BlessingConfig`：三种 MVP 法诀的显示文本和效果参数。
- `BattleBalance`：朱砂长度、画线采样、神龛生命、符势、开放线、封阵、火/风、敕令和神龛补攻数值。
- `BossConfig`：Boss ID、换阶段预览、P1 换路、P2 禁线/召唤、P2/P3 血量阈值。

## 使用方式

1. 策划编辑 `config/excel/one_draw_config.xlsx`。
2. 导出运行时 JSON：

```powershell
python tools\config_workbook.py export-json config\excel\one_draw_config.xlsx game\Assets\_Game\Resources\Config\one_draw_config.json
```

3. Unity 刷新后由 `GameplayConfigService` 从 `Resources/Config/one_draw_config.json` 加载并校验。
4. 校验失败时运行时不会使用坏配置，场景内 ScriptableObject 兜底值保留，Console 输出错误。
5. 字段含义以 `docs/CONFIG_SCHEMA.md` 为准；给策划看的 CSV 可用以下命令重建：

```powershell
python tools\config_workbook.py write-field-doc config\excel\one_draw_config_fields.csv
```

6. 若 Excel 已关闭，可将字段说明 sheet 写回工作簿：

```powershell
python tools\config_workbook.py update-field-doc config\excel\one_draw_config.xlsx
```

## 约束

- 表格字段名是导出契约，改字段名必须同步更新导出工具、JSON 数据类和测试。
- JSON 只存内容数据，不存运行时血量、当前波次、临时印记等状态。
- 现阶段不引入第三方 Excel 解析依赖；导出工具使用 Python 标准库读写 `.xlsx`。
- Unity 内保留 ScriptableObject 资产作为引用载体和兜底配置，运行时由 JSON 覆盖具体数值。
- 后续涉及配置相关的新增代码或代码更改，必须先判断是否属于可策划调整内容；属于内容的，必须新增/修改配置字段并从 `GameplayConfigService` 读取，禁止把数值、文案、内容列表直接写死在代码里。
- 每次配置结构变更必须同步更新：Excel 源表或模板、运行时 JSON、`docs/CONFIG_SCHEMA.md`、导出工具、运行时数据类、校验逻辑和相关测试。
