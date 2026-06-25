执行 TASK-020 的兼容性 Spike，只验证平台，不实现业务功能。

- 确认 Unity 是 6000.5.1f1，并在独立 Git 分支工作。
- 记录微信转换 SDK 的来源、版本或 commit。
- 创建最小场景：1 个 Sprite、1 个 Button、1 个 AudioSource、屏幕尺寸文本。
- 标准 WebGL 构建先通过，再执行微信转换。
- 用户需要在微信开发者工具或手机上完成的动作要明确列出，不伪造设备结果。
- 把全部设置、日志、截图和错误写入 `docs/PLATFORM_SPIKE.md`。
- 结论只能是 PASS、KNOWN ISSUE 或 BLOCKED。
- 不自行降级 Unity、不迁移引擎、不引入业务代码。
