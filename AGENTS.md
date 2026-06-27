# 《一笔镇妖》Codex 项目指令

## 工作方式

- 开始任何任务前，依次读取 `docs/GAME_DESIGN_MVP.md`、`docs/MVP_SCOPE.md`、`docs/TECH_SPEC.md`、当前任务以及 `docs/PROGRESS.md`。
- 一次只实现 `docs/TASKS.md` 中一个任务，不顺手实现后续功能。
- 需求冲突时，以 `GAME_DESIGN_MVP.md` 为玩法真相，以 `MVP_SCOPE.md` 为范围真相；不要自行发明产品需求。
- 遇到需要新增第三方依赖、改变核心规则或扩大 MVP 的情况，先在 `docs/DECISIONS.md` 写提案并把任务标记为 BLOCKED，不直接实施。

## Unity 与 MCP

- Unity 版本固定为 `6000.5.1f1`。不得自动升级编辑器或核心包。
- 每个会话先检查 `unity_instances`；存在多个实例时，使用 `set_active_instance` 选择当前仓库的 Unity 实例。
- 场景、GameObject、组件、Prefab、ScriptableObject、资源导入设置、测试、Console、Play Mode、Build 和 Profiler 优先使用 Unity MCP。
- 批量编辑使用 `batch_execute`，避免大量逐项调用。
- C# 源码优先通过普通文件编辑完成；随后调用 `refresh_unity`、`validate_script`、`read_console` 和 `run_tests` 验证。
- 不直接编辑 `.unity`、`.prefab`、`.asset` 或 `.meta` 的序列化文本，除非 MCP 不可用且任务明确允许。
- 域重载、重新打开项目或 Bridge 重连后，重新确认 active instance。

## 工程约束

- Unity 项目位于 `game/`，运行时代码命名空间统一为 `OneStrokeDemon`。
- 游戏代码放在 `game/Assets/_Game/`；第三方资源不得混入 `_Game`。
- 使用 assembly definitions 分隔 Runtime、Editor、EditMode Tests 和 PlayMode Tests。
- 配置数据优先使用 ScriptableObject；禁止把完整波次、敌人数值和关卡数据散落硬编码在 MonoBehaviour 中。
- 后续涉及配置相关的新增代码或代码更改时，必须以配置表表达可策划调整的内容：同步更新 `config/excel/one_draw_config.xlsx` 或其模板、导出的 JSON、`docs/CONFIG_SCHEMA.md`、运行时数据类、校验逻辑和测试；不得把数值、文案、敌人/波次/掉落等内容列表直接写死在代码里。
- MVP 不引入依赖注入框架、热更新框架、网络框架、行为树插件或商业 Tween 插件。
- 使用对象池管理敌人、弹道和频繁 VFX；热路径避免每帧 LINQ 和可避免的 GC 分配。
- UI 使用 uGUI + TextMeshPro；UI Toolkit 暂不用于运行时 MVP。
- 逻辑路径与美术背景分离。敌人沿 WaypointPath 移动，不能依赖背景像素识别道路。
- 平台能力通过 `IPlatformBridge` 隔离；核心玩法不得直接依赖微信 SDK 类型。

## Git 与文档

- 任务开始前检查 `git status`，不得覆盖无关的用户改动。
- 每个通过验收的任务只生成一个原子提交，格式：`feat(TASK-ID): 描述`、`fix(TASK-ID): 描述` 或 `test(TASK-ID): 描述`。
- 完成后更新 `docs/TASKS.md`、`docs/PROGRESS.md`；发现缺陷更新 `docs/BUGS.md`；发生取舍更新 `docs/DECISIONS.md`。
- 不提交 `Library/`、`Temp/`、`Logs/`、构建产物和 `ArtSource/Generated/` 中未选中的大文件。

## 代码注释规范

- 新增或修改的 C# 代码都要有明确易懂的中文注释

## 完成定义

任务只有同时满足以下条件才可标记 DONE：

1. Unity 无新增编译错误和阻断性 Console 错误。
2. 对应 EditMode/PlayMode 测试通过。
3. 在真实 Play Mode 中完成任务规定的玩家路径。
4. 通过 MCP 保存场景/Prefab，并在 `artifacts/evals/TASK-ID/` 保存截图、日志或测试结果。
5. 检查 Git diff，没有无关改动、假实现、未接通按钮或隐藏的 TODO。
6. 更新任务状态和进度文档。
7. 创建可回滚的原子提交。

编译成功、生成了文件、或界面“看起来存在”都不能单独视为完成。
