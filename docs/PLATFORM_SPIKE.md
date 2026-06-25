# TASK-020 平台兼容性 Spike

日期：2026-06-25

## 结论

**KNOWN ISSUE**

标准 WebGL 构建已通过；按 D-006 将官方微信小游戏转换 SDK 固定为 embedded package 并补丁后，Unity `6000.5.1f1` 下已可编译并完成微信小游戏转换，生成 `minigame/project.config.json` 等产物。

未伪造外部验证：本机未发现微信开发者工具 CLI，未在微信开发者工具或手机上运行转换产物。因此平台结论不是 PASS，而是 KNOWN ISSUE。

## 环境

- Git 分支：`task/TASK-020-wechat-spike`
- Unity：`6000.5.1f1`
- 模板/渲染：2D URP，URP 2D Renderer
- Unity MCP instance：`game@8f449be4f6764976`
- 标准 WebGL 场景：`Assets/_Game/Tests/PlatformSpike/TASK020_WebGLSmoke.unity`
- 场景内容：1 个 Sprite、1 个 Button、1 个 AudioSource、屏幕尺寸文本

## 微信转换 SDK

- 官方仓库：<https://github.com/wechat-miniprogram/minigame-tuanjie-transform-sdk>
- commit：`ed4ad28f433c6b52b5fd3f22a6fa155a0c98c228`
- 包名：`com.qq.weixin.minigame`
- `package.json` version：`0.1.1`
- `package.json` Unity baseline：`2019.4.29f1`
- 当前接入方式：embedded package，路径 `game/Packages/com.qq.weixin.minigame/`
- 本地补丁：`Runtime/WXRuntimeExtDef.cs` 在 Unity 6000 使用 `Object.GetEntityId().GetHashCode()`，旧版本保留 `Object.GetInstanceID()`
- 上游说明：`game/Packages/com.qq.weixin.minigame/UPSTREAM.md`

## 执行记录

1. 在独立分支 `task/TASK-020-wechat-spike` 工作。
2. 使用 MCP 创建最小场景 `TASK020_WebGLSmoke.unity`。
3. Editor Play Mode 验证：
   - 场景启动日志出现。
   - Button 事件触发日志出现。
   - AudioSource 生成并播放 `WechatSpikeBeep`。
   - Game View 截图：`artifacts/evals/TASK-020/webgl_smoke_gameview.png`
4. 标准 WebGL 构建：
   - job：`build-6993ebe3e8`
   - 结果：Succeeded
   - 输出路径：`Builds/TASK-020-WebGL`
   - 耗时：`573.39s`
   - 体积：`112.39 MB`
   - errors：`0`
   - warnings：`0`
   - 构建产物未提交。
5. 官方 Git package 首次导入后阻塞：
   - `WXRuntimeExtDef.cs` 调用 `Object.GetInstanceID()`，在 Unity `6000.5.1f1` 报 CS0619。
   - 已记录为 `BUG-0003`，本次通过 D-006 embedded package 补丁解决。
6. 微信转换：
   - 配置路径：`Assets/WX-WASM-SDK-V2/Editor/MiniGameConfig.asset`
   - 项目名：`one_draw_task020_spike`
   - AppID：`wx0000000000000000`，仅用于 Spike 的占位值
   - 相对输出：`Builds/TASK-020-WeChatPatched`
   - 调用：`WeChatWASM.WXEditorWin.DoExport(true)`
   - 结果：日志出现 `[Converter] All done!`
   - 生成内容：`minigame/project.config.json`、`game.js`、`game.json`、`webgl.wasm.framework.unityweb.js`、`wasmcode/*.br` 等
   - 转换产物已在记录证据后删除，未提交构建输出。

## 已知问题

- 未在微信开发者工具中打开转换产物；本机常见 Tencent/本地安装目录和 PATH 未发现可调用的开发者工具 CLI。
- 未做手机真机验证，因此触控、音频、前后台、基础库版本兼容性仍未证明。
- 转换过程中 SDK 输出过一条非阻断 `Exception` 日志：`UnMatched WXReplaceRules rule: return *handleException(e);?`；之后仍打印 `[Converter] All done!`。
- SDK 当前仍有 6 条编译 warning，均来自 SDK 自身的 obsolete API 或未使用字段；无 C# compile error。

## 人工验证步骤

1. 安装并登录微信开发者工具。
2. 从 Unity 重新执行微信转换，或打开本任务同等配置生成的 `Builds/TASK-020-WeChatPatched/minigame`。
3. 在微信开发者工具中导入 `minigame/project.config.json` 所在目录。
4. 点击 `Play Beep`，确认按钮日志、音频、Canvas 比例和屏幕尺寸文本。
5. 真机运行同一场景，记录设备型号、基础库版本、前后台切换、触控、音频、日志和截图。

## 最终验证

- `WechatSpikeProbe.cs` validate：0 errors，0 warnings。
- EditMode tests：2 total，2 passed，0 failed。
- PlayMode runner：Succeeded；当前无 authored PlayMode test cases，0 failed。
- 最终 Console：清理测试噪声后 0 entries。

## 保留证据

- `artifacts/evals/TASK-020/verification.md`
- `artifacts/evals/TASK-020/webgl_build.json`
- `artifacts/evals/TASK-020/sdk_error.json`
- `artifacts/evals/TASK-020/sdk_patch.md`
- `artifacts/evals/TASK-020/wechat_conversion.md`
- `artifacts/evals/TASK-020/test_results.json`
- `artifacts/evals/TASK-020/console_final.json`
- `artifacts/evals/TASK-020/webgl_smoke_gameview.png`
