# TASK-020 Verification

Date: 2026-06-25

## Scope

- Task: WeChat Mini Game Unity 6.5 compatibility spike.
- Business gameplay: not implemented.
- Branch: `task/TASK-020-wechat-spike`

## Unity

- Unity version: `6000.5.1f1`
- Unity MCP instance: `game@8f449be4f6764976`
- Scene: `Assets/_Game/Tests/PlatformSpike/TASK020_WebGLSmoke.unity`
- Scene content: one Sprite, one Button, one AudioSource, and screen size text.

## Editor Play Mode

- Button path invoked in real Play Mode.
- AudioSource generated and played `WechatSpikeBeep`.
- Console during smoke run:
  - `TASK-020 spike scene started at 1175x547.`
  - `TASK-020 spike button clicked.`
- Screenshot: `artifacts/evals/TASK-020/webgl_smoke_gameview.png`

## Standard WebGL Build

- Job: `build-6993ebe3e8`
- Result: succeeded
- Output path: `Builds/TASK-020-WebGL`
- Duration: `573.39s`
- Total size: `112.39 MB`
- Errors: `0`
- Warnings: `0`
- Build output was removed after recording evidence and is not committed.

## WeChat SDK

- Repository: `https://github.com/wechat-miniprogram/minigame-tuanjie-transform-sdk`
- Install URL: `https://github.com/wechat-miniprogram/minigame-tuanjie-transform-sdk.git#ed4ad28f433c6b52b5fd3f22a6fa155a0c98c228`
- Commit: `ed4ad28f433c6b52b5fd3f22a6fa155a0c98c228`
- Package: `com.qq.weixin.minigame`
- Package version: `0.1.1`
- Package Manager install job: `a99169c2c58141e6aa8f07054054576b`
- Install result: succeeded
- Unity compile result after import: failed

## Blocker

```text
Library\PackageCache\com.qq.weixin.minigame@ed4ad28f433c\Runtime\WXRuntimeExtDef.cs(135,28): error CS0619: 'Object.GetInstanceID()' is obsolete: 'GetInstanceID is deprecated. Use GetEntityId instead. This will be removed in a future version.'
```

The SDK was removed after recording the error so the Unity project returns to a compilable state.

## Final Checks

- Script validation for `WechatSpikeProbe.cs`: `0` errors, `0` warnings.
- Scene validation for `TASK020_WebGLSmoke`: `0` issues, `0` missing scripts, `0` broken prefabs.
- EditMode tests: `2` total, `2` passed, `0` failed.
- PlayMode runner: `0` failed.
- Final Console after SDK removal and test runner cleanup: `0` entries.
