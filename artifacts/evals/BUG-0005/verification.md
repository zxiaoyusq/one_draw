# BUG-0005 验证记录

日期：2026-06-29

## 修复内容

- `WaveController` 普通波次进入 `Drawing` 时先清空旧符线。
- 普通波次不再在 `drawingSeconds` 到时后自动进入 `WaveCombat`。
- 只有收到本波有效 `StrokeConfirmed` 后，才允许进入 `WaveCombat` 并开始刷怪。
- 已确认笔迹不能被直接起笔覆盖，避免确认后到开怪前出现预览线与实际生效线不一致。
- `drawingSeconds` 字段说明已改为普通波次画符阶段最短停留时长，之后仍等待玩家确认。

## Unity MCP

- Instance：`game@8f449be4f6764976`
- Unity：`6000.5.1f1`

## 自动测试

- `OneStrokeDemon.Tests.Task120WaveControllerPlayModeTests.ConfiguredWavesResolveOnceAndRestartCleanly`：PASS
- `OneStrokeDemon.Tests.Task120WaveControllerPlayModeTests.FirstWaveWaitsForPlayerConfirmationBeforeSpawning`：PASS
- 全量 PlayMode：14/14 PASS
- 全量 EditMode：47/47 PASS

## Console

- 未出现 C# 编译错误或阻断性运行时错误。
- 本次 Console 仅见 Unity/MCP 编辑器环境提示：MCP WebSocket receive warning、VS/Unity UDP 端口占用提示，以及 Unity Test Runner 保存结果日志。

## 结论

Battle_MVP 普通波次已符合设计流程：波次预告 -> 画一笔 -> 点击确认 -> 开始出怪。
