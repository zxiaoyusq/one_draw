# 设计与工程决策记录

## D-001 — 使用 Unity 6000.5.1f1

- 状态：ACCEPTED
- 原因：当前已创建并通过 MCP 连接的 Unity 工程为 `6000.5.1f1`，统一文档基线以避免无意义降级。
- 影响：微信转换插件兼容性必须在 M0 单独冒烟，不假设天然兼容。
- 日期：2026-06-25

## D-002 — 2D URP / URP 2D Renderer

- 状态：ACCEPTED
- 原因：当前工程已采用 URP；MVP 仍以 Sprite、LineRenderer、简单粒子和 2D 场景为主，使用 URP 2D Renderer 统一移动端/WebGL 渲染基线。
- 后果：允许使用 URP 2D Renderer 支持的 2D Light 和 Sprite-Lit 能力，但不得把核心玩法依赖复杂实时光照或高成本后处理。
- 日期：2026-06-25

## D-003 — 运行时 UI 使用 uGUI

- 状态：ACCEPTED
- 原因：保守控制微信转换风险，并利于 MCP 直接创建 Canvas、Button 和 Image。

## D-004 — 敌人沿预设路径移动

- 状态：ACCEPTED
- 原因：核心创新是画符，不是动态寻路；预设路径更可控、可测试。

## D-005 — 正式美术在灰盒玩法门后生产

- 状态：ACCEPTED
- 原因：避免为可能被推翻的地图和机制提前生产大批素材。

## D-006 — 临时嵌入并补丁微信转换 SDK

- 状态：ACCEPTED
- 背景：TASK-020 使用官方 `com.qq.weixin.minigame` SDK commit `ed4ad28f433c6b52b5fd3f22a6fa155a0c98c228` 时，Unity `6000.5.1f1` 对 `Object.GetInstanceID()` 报 CS0619 编译错误，阻塞微信转换验证。
- 选择：将该官方 SDK commit 作为 embedded package 固定在 `game/Packages/com.qq.weixin.minigame/`，只修改 `WXRuntimeExtDef.cs` 中对象 ID 获取逻辑：Unity 6000 使用 `GetEntityId().GetHashCode()`，旧版本保留 `GetInstanceID()`。
- 替代方案：等待官方 Unity 6000 兼容 commit；或降级 Unity。等待会阻塞平台 Spike，降级与当前技术基线冲突。
- 影响：仓库会暂时包含第三方 SDK 源码和一处可审计补丁；后续若官方发布兼容版本，应移除 embedded package 并回到官方 Git dependency。
- 日期：2026-06-25

## D-007 — MVP 配置采用 Excel 导出 JSON

- 状态：ACCEPTED
- 背景：当前敌人、波次、法诀、战斗平衡和 Boss 数值已经成形，需要让策划按表格维护内容，避免继续把平衡数值散落在 MonoBehaviour Inspector 或代码中。
- 选择：使用 `config/excel/one_draw_config.xlsx` 作为策划源表，通过 `tools/config_workbook.py` 导出到 `Assets/_Game/Resources/Config/one_draw_config.json`，运行时由 `GameplayConfigService` 加载、校验并覆盖现有 ScriptableObject/组件数值。
- 替代方案：直接在 ScriptableObject 中维护；或引入第三方 Excel/配置框架。前者不利于批量策划填表和版本审查，后者会扩大 MVP 依赖面。
- 影响：MVP 保留 ScriptableObject 作为 Unity 引用载体和兜底值；JSON 是运行时内容快照。后续如需要远端配置或二进制协议，可在 `GameplayConfigService` 后替换数据源，不改核心玩法规则。
- 日期：2026-06-27

## 新决策模板

```text
## D-XXX — 标题
- 状态：PROPOSED / ACCEPTED / REJECTED
- 背景：
- 选择：
- 替代方案：
- 影响：
- 日期：
```
