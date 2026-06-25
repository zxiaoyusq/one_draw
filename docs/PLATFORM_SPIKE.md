# TASK-020 平台兼容性 Spike

日期：2026-06-25

## 结论

**BLOCKED**

标准 WebGL 构建已通过；微信小游戏转换未能执行。阻塞原因是官方微信小游戏转换 SDK 在 Unity `6000.5.1f1` 导入后产生编译错误，Unity 无法进入可转换状态。未降级 Unity，未修改 SDK 源码，未伪造微信开发者工具或真机结果。

## 环境

- Git 分支：`task/TASK-020-wechat-spike`
- Unity：`6000.5.1f1`
- 模板/渲染：2D URP，URP 2D Renderer
- Unity MCP instance：`game@8f449be4f6764976`
- 标准 WebGL 场景：`Assets/_Game/Tests/PlatformSpike/TASK020_WebGLSmoke.unity`
- 场景内容：1 个 Sprite、1 个 Button、1 个 AudioSource、屏幕尺寸文本

## 微信转换 SDK

- 官方仓库：<https://github.com/wechat-miniprogram/minigame-tuanjie-transform-sdk>
- 安装 URL：`https://github.com/wechat-miniprogram/minigame-tuanjie-transform-sdk.git#ed4ad28f433c6b52b5fd3f22a6fa155a0c98c228`
- commit：`ed4ad28f433c6b52b5fd3f22a6fa155a0c98c228`
- 包名：`com.qq.weixin.minigame`
- `package.json` version：`0.1.1`
- `package.json` Unity baseline：`2019.4.29f1`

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
   - Unity 构建预处理自动保存了 `DefaultVolumeProfile.asset`、`PC_RPAsset.asset`、`UniversalRenderPipelineGlobalSettings.asset` 和 `ProjectSettings.asset` 的设置变化；保留这些项目设置变化，构建输出目录不提交。
5. 安装微信转换 SDK：
   - job：`a99169c2c58141e6aa8f07054054576b`
   - 结果：Package Manager install succeeded
   - 之后 Unity 编译失败，无法执行转换。
6. 移除 SDK，恢复项目编译状态；最终 Console 为 `0` 条。

## 阻塞错误

```text
Library\PackageCache\com.qq.weixin.minigame@ed4ad28f433c\Runtime\WXRuntimeExtDef.cs(135,28): error CS0619: 'Object.GetInstanceID()' is obsolete: 'GetInstanceID is deprecated. Use GetEntityId instead. This will be removed in a future version.'
```

同次 Console 还出现：

```text
Failed to find entry-points:
```

## 未执行的人工验证

由于 SDK 导入后编译失败，没有生成微信小游戏转换工程，因此以下步骤未执行：

- 在微信开发者工具中导入转换结果。
- 验证开发者工具内点击、Canvas 比例、音频和日志。
- 在手机上验证触控、音频、前后台和日志。

阻塞解除后的人工步骤：

1. 使用兼容 Unity `6000.5.1f1` 的微信转换 SDK 或官方修复 commit。
2. 重新转换标准 WebGL 输出或由 SDK 直接转换 Unity WebGL 构建。
3. 在微信开发者工具打开转换产物。
4. 点击 `Play Beep`，确认日志、音频、Canvas 比例和屏幕尺寸文本。
5. 真机运行同一场景，记录设备型号、基础库版本、日志和截图。

## 保留证据

- `artifacts/evals/TASK-020/verification.md`
- `artifacts/evals/TASK-020/webgl_build.json`
- `artifacts/evals/TASK-020/sdk_error.json`
- `artifacts/evals/TASK-020/test_results.json`
- `artifacts/evals/TASK-020/console_final.json`
- `artifacts/evals/TASK-020/webgl_smoke_gameview.png`
