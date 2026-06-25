# 《一笔镇妖》MVP — Codex + Unity MCP 启动包

本目录是一套可直接放在 Git 仓库根目录的开发约束、设计文档和任务树。

## 固定目标

- 引擎：Unity `6000.5.1f1`（Unity 6.5）
- Unity 工程目录：`game/`
- 模板：2D URP / URP 2D Renderer
- 首要平台：Unity Editor、WebGL
- 目标平台验证：微信小游戏快适配
- 画面方向：竖屏 9:16
- MVP 内容：1 张地图、6 波普通战斗、1 个三阶段 Boss、3 类普通敌人、2 种阵眼、开放符线、闭合封阵、敕令、1 次局内法诀选择、结算与重开

## 人工前置步骤

1. 使用 Unity Hub 安装 Unity `6000.5.1f1`，同时安装 Web Build Support。
2. 在本仓库的 `game/` 创建 2D URP 项目并打开一次，渲染器使用 URP 2D Renderer。
3. 在 Unity Package Manager 安装 MCP for Unity：

```text
https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main
```

4. 打开 `Window > MCP for Unity`，启动 Server/Bridge，确认状态为 Connected。
5. 信任本仓库的项目级 `.codex/config.toml`，从仓库根目录启动 Codex。
6. 在 Codex 中运行 `/mcp`，确认 `unityMCP` 可用。

详细步骤见 `docs/UNITY_MCP_SETUP.md`。

## 第一次给 Codex 的指令

复制 `prompts/00_BOOTSTRAP.md` 的内容给 Codex。

随后每次只执行一个任务，使用：

```text
读取 AGENTS.md 与 docs/ 下的权威文档，执行 docs/TASKS.md 中第一个 status=READY 且依赖已满足的任务。不得扩展范围。完成后执行验证、保存证据、更新状态与 PROGRESS.md，再提交一个原子 Git commit。
```

## 权威文档顺序

1. `docs/GAME_DESIGN_MVP.md`：玩法真相
2. `docs/MVP_SCOPE.md`：做什么与不做什么
3. `docs/TECH_SPEC.md`：工程结构与实现边界
4. `docs/ART_BIBLE.md`：美术规范
5. `docs/ART_PROMPTS.md`：出图提示词
6. `docs/TEST_PLAN.md`：如何证明完成
7. `docs/TASKS.md`：执行顺序
8. `docs/DECISIONS.md`：已确认取舍

## 核心原则

- 先用占位素材证明玩法，再替换正式美术。
- 一次只完成一个可试玩、可验收的纵向功能。
- 编译通过不等于完成，必须在真实 Play Mode 中走通玩家路径。
- Unity 场景、Prefab、组件和资源导入优先通过 Unity MCP 操作，不直接手改 YAML。
- 微信小游戏兼容性在 M0 就做空工程冒烟测试，不拖到最后。
