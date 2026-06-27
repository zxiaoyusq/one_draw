# 技术规格

## 1. 基线

- Unity：`6000.5.1f1`
- 模板：2D URP，URP 2D Renderer
- 目标：Editor、WebGL、微信小游戏快适配验证
- UI：uGUI + TextMeshPro
- 输入：统一指针抽象，Editor 鼠标与触屏共用绘制接口
- 语言：C#
- 命名空间：`OneStrokeDemon`
- 分辨率参考：1080 × 1920，Canvas Scaler 使用 Scale With Screen Size

## 2. 仓库结构

```text
/
├── AGENTS.md
├── .codex/config.toml
├── config/
├── docs/
├── prompts/
├── artifacts/evals/
├── ArtSource/
├── tools/
└── game/
    ├── Assets/
    │   └── _Game/
    │       ├── Art/
    │       ├── Audio/
    │       ├── Data/
    │       ├── Editor/
    │       ├── Prefabs/
    │       ├── Scenes/
    │       ├── Scripts/
    │       └── Tests/
    ├── Packages/
    └── ProjectSettings/
```

## 3. 场景

- `Boot.unity`：初始化日志、平台桥和全局配置，然后进入主菜单。
- `MainMenu.unity`：标题、开始、静音和版本号。
- `Battle_MVP.unity`：全部战斗、教程、结算面板。

结算使用面板，不额外切换场景，以减少状态复杂度。

## 4. 程序模块

```text
Scripts/
├── Core/
│   ├── BattleBootstrap.cs
│   ├── BattleStateMachine.cs
│   ├── BattleClock.cs
│   └── MvpMetrics.cs
├── Drawing/
│   ├── StrokeInputController.cs
│   ├── StrokeSampler.cs
│   ├── StrokeSimplifier.cs
│   ├── StrokeValidator.cs
│   ├── RuneStroke.cs
│   ├── OpenRuneRuntime.cs
│   ├── SealFieldRuntime.cs
│   └── RuneSegmentTrigger.cs
├── Combat/
│   ├── Damageable.cs
│   ├── DemonMarkController.cs
│   ├── EdictController.cs
│   ├── ElementNode.cs
│   ├── ShrineController.cs
│   └── ObjectPool.cs
├── Enemies/
│   ├── EnemyController.cs
│   ├── WaypointPath.cs
│   ├── EnemyMover.cs
│   └── EnemyArchetype.cs
├── Boss/
│   ├── InkNianBoss.cs
│   └── BossPhaseController.cs
├── Waves/
│   ├── WaveController.cs
│   └── SpawnSequence.cs
├── Blessings/
│   ├── BlessingDefinition.cs
│   └── BlessingRuntime.cs
├── UI/
│   ├── BattleHud.cs
│   ├── TutorialCoach.cs
│   ├── BlessingPanel.cs
│   └── ResultPanel.cs
└── Platform/
    ├── IPlatformBridge.cs
    ├── EditorPlatformBridge.cs
    └── WeChatPlatformBridgeStub.cs
```

## 5. 数据资产

设计原则：代码写规则，配置写内容，运行时写状态。MVP 使用策划 Excel 源表导出 JSON，运行时由 `GameplayConfigService` 统一加载和校验；字段含义详见 `docs/CONFIG_SCHEMA.md`，管线详见 `docs/CONFIG_PIPELINE.md`。

当前源表与导出文件：

- `config/excel/one_draw_config.xlsx`：策划可编辑源表。
- `config/excel/one_draw_config_fields.csv`：策划可读字段字典。
- `tools/config_workbook.py`：Excel 到 JSON 导出与校验工具。
- `game/Assets/_Game/Resources/Config/one_draw_config.json`：运行时加载的配置快照。

ScriptableObject 保留为 Unity 引用载体和兜底配置：

- `EnemyConfig`：生命、速度、神龛伤害、抗性、视觉 Prefab。
- `WaveConfig`：SpawnSequence 列表、路径、间隔、波次提示。
- `StageConfig`：地图、朱砂长度、全部波次、Boss。
- `RuneBalanceConfig`：符线、封阵、印记、敕令和阵眼数值。
- `BlessingDefinition`：名称、说明、图标、运行时效果枚举。

不在 MonoBehaviour Inspector 中复制大量平衡数据；敌人、波次、刷怪、法诀、战斗平衡和 Boss 阶段参数以 JSON 覆盖现有运行时对象。后续任何可策划调整的数值、文案和内容列表，必须先进入配置表和字段文档，再由运行时代码读取，不允许只改 C# 常量或 Inspector 兜底值。

## 6. 笔画几何

### 采样

- 指针移动达到最小世界距离后记录新点，建议 0.08–0.12 世界单位。
- 实时计算累计长度，超过朱砂上限时把最后一点裁剪到刚好达到上限。
- 松手后使用 Ramer–Douglas–Peucker 简化，容差建议 0.03–0.06。
- 最大保留 64 点，超出时二次等距重采样。

### 开放线碰撞

- 不依赖零宽 EdgeCollider2D。
- 对简化后的每个线段生成或复用一个窄 CapsuleCollider2D/BoxCollider2D Trigger。
- 线段触发器保存稳定 segmentId；敌人按 segmentId 记录短冷却。
- 重叠线段只保留首次有效段或将重复段标记为 inactive，不叠加刷伤害。

### 闭合封阵

- 使用几何函数判断闭合、自交和面积。
- 通过后生成 PolygonCollider2D Trigger。
- 封阵内效果由 `SealFieldRuntime` 按固定 tick 处理，不在每帧为每个敌人分配集合。

所有纯几何逻辑必须可在 EditMode 无场景测试。

## 7. 路径与移动

- `WaypointPath` 保存世界坐标点和累计长度。
- 敌人用沿路径距离推进，而不是 NavMesh 或 A*。
- 风击退通过减少“当前路径距离”实现，避免直接施加物理力导致脱离路线。
- Boss P3 使用独立环形路径。

## 8. 状态机

```text
Boot
→ Menu
→ WavePreview
→ Drawing
→ WaveCombat
→ WaveResolved
→ BlessingChoice（仅一次）
→ BossPhasePreview
→ BossCombat
→ Victory / Defeat
→ Result
```

只有状态机可以切换绘制权限、敌人生成、时间推进和结算。

## 9. 对象池

必须池化：

- 普通敌人和 Boss 召唤物。
- 符线命中特效、燃烧、风推、印记爆裂。
- 神龛弹道和敕令脉冲视觉。

池耗尽时允许扩容并记录警告，但不得每次命中都 Instantiate/Destroy。

## 10. 平台隔离

核心代码只调用：

```csharp
public interface IPlatformBridge
{
    bool IsMiniGame { get; }
    void VibrateLight();
    void ReportEvent(string eventName, IReadOnlyDictionary<string, object> data);
}
```

MVP 的微信实现可以是最小适配或空实现。禁止在 Drawing、Combat、Enemies 中直接引用微信 SDK。

## 11. 性能预算

这是内部目标，不是平台官方限制：

- 中端移动设备目标 60 FPS，最低可接受 30 FPS。
- 同时活跃普通敌人不超过 50。
- 稳态战斗热路径尽量 0 B GC/frame。
- 正式运行纹理单张最大 2048；大背景按实际内存评估，可拆分为背景与前景装饰。
- 未选中的 AI 原图不进入 `Assets/`。
- 首次 WebGL 压缩构建目标不超过 30 MB；若超出，记录来源并先压缩纹理、音频和剔除无用包。

## 12. 调试能力

Development Build 下提供可隐藏调试面板：

- 当前状态、波次、敌人数。
- 符线原始点数、简化点数、长度、闭合面积。
- 符势、印记触发数、敕令次数。
- FPS 与最近 5 秒 GC Alloc。
- 跳过波次、无敌、清场按钮仅限 Development Build。
