# 项目进度

## 当前里程碑

- M0 — 环境、Harness 与平台兼容性

## 最近通过的任务

- TASK-000 — 仓库与 Harness 初始化
- TASK-010 — Unity 6.5 项目与 MCP 冒烟

## 当前风险

- 微信小游戏转换 SDK `com.qq.weixin.minigame` 在 Unity `6000.5.1f1` 下导入后编译失败，TASK-020 结论为 BLOCKED。
- 核心画线触发是否在触屏上足够稳定尚未验证。

## 下一步

- 按 `prompts/01_NEXT_TASK.md`，下一个表内最靠前的 READY 任务是 TASK-100 — 游戏目录、asmdef、场景和灰盒地图。
- TASK-020 保持 BLOCKED，等待兼容 Unity `6000.5.1f1` 的官方微信转换 SDK 或明确决策。

## 会话交接模板

```text
日期：2026-06-25
完成：TASK-000；TASK-010；执行 TASK-020 平台 Spike；删除 game/.git 并只使用根 Git；文档基线已对齐 Unity 6000.5.1f1 与 2D URP / URP 2D Renderer；标准 WebGL 最小场景构建成功。
验证：Unity MCP active instance 为 game@8f449be4f6764976；Unity 版本为 6000.5.1f1；RendererData 为 UnityEngine.Rendering.Universal.Renderer2DData；TASK-020 标准 WebGL build-6993ebe3e8 成功，0 errors/0 warnings；EditMode 测试 2/2 通过；PlayMode runner 0 failed；最终 Console 为 0 条。
未完成：微信小游戏转换未执行；官方 SDK com.qq.weixin.minigame 导入后编译失败，未生成微信开发者工具工程；未创建任何游戏业务功能。
已知问题：BUG-0003 阻塞 TASK-020；需要官方 SDK 支持 Unity 6000.5.1f1 或明确后续决策。
下一任务：TASK-100 — 游戏目录、asmdef、场景和灰盒地图；TASK-020 保持 BLOCKED。
关键文件：docs/TASKS.md；docs/PROGRESS.md；docs/BUGS.md；docs/PLATFORM_SPIKE.md；artifacts/evals/TASK-020/verification.md；game/Assets/_Game/Tests/PlatformSpike/TASK020_WebGLSmoke.unity。
Git commit：见本次 TASK-020 阻塞证据提交。
```
