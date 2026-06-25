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
