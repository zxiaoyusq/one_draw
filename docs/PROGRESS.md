# 项目进度

## 当前里程碑

- M0 — 环境、Harness 与平台兼容性

## 最近通过的任务

- TASK-000 — 仓库与 Harness 初始化
- TASK-010 — Unity 6.5 项目与 MCP 冒烟
- TASK-020 — 微信小游戏 Unity 6.5 兼容性 Spike

## 当前风险

- TASK-020 结论为 KNOWN ISSUE：Unity 内微信转换已完成，但未在微信开发者工具或手机上验证。
- 微信转换 SDK 当前通过 embedded package 本地补丁接入；后续应关注官方 Unity `6000.5.1f1` 兼容版本并移除本地补丁。
- 微信 SDK 仍有 6 条非阻断 warning；转换阶段有一条非阻断 `UnMatched WXReplaceRules` Exception 日志，需要在开发者工具验证时重点关注运行时表现。
- 核心画线触发是否在触屏上足够稳定尚未验证。

## 下一步

- 按 `prompts/01_NEXT_TASK.md`，下一个表内最靠前的 READY 任务是 TASK-100 — 游戏目录、asmdef、场景和灰盒地图。
- 微信开发者工具和真机验证保留为 TASK-020 的人工后续步骤；不得把未运行的设备结果当作 PASS。

## 会话交接模板

```text
日期：2026-06-25
完成：TASK-000；TASK-010；TASK-020 平台 Spike；删除 game/.git 并只使用根 Git；文档基线已对齐 Unity 6000.5.1f1 与 2D URP / URP 2D Renderer；标准 WebGL 最小场景构建成功；按 D-006 embedded package 补丁微信转换 SDK 后，Unity 内微信转换生成 minigame 工程。
验证：Unity MCP active instance 为 game@8f449be4f6764976；Unity 版本为 6000.5.1f1；RendererData 为 UnityEngine.Rendering.Universal.Renderer2DData；TASK-020 标准 WebGL build-6993ebe3e8 成功，0 errors/0 warnings；微信 SDK 补丁后无 C# compile error；转换日志出现 [Converter] All done!；EditMode 测试 2/2 通过；PlayMode runner 0 failed；最终 Console 为 0 条。
未完成：未在微信开发者工具或手机上运行转换产物；本机未发现可调用的微信开发者工具 CLI；未创建任何游戏业务功能。
已知问题：TASK-020 结论为 KNOWN ISSUE；BUG-0003 已通过 D-006 本地补丁解决，但仍需关注官方 SDK 更新；微信开发者工具和真机验证需人工完成。
下一任务：TASK-100 — 游戏目录、asmdef、场景和灰盒地图。
关键文件：docs/TASKS.md；docs/PROGRESS.md；docs/BUGS.md；docs/DECISIONS.md；docs/PLATFORM_SPIKE.md；artifacts/evals/TASK-020/verification.md；game/Packages/com.qq.weixin.minigame/UPSTREAM.md。
Git commit：见本次 TASK-020 SDK 补丁提交。
```
