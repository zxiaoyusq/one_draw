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

## WeChat SDK Patch

- Repository: `https://github.com/wechat-miniprogram/minigame-tuanjie-transform-sdk`
- Commit: `ed4ad28f433c6b52b5fd3f22a6fa155a0c98c228`
- Package: `com.qq.weixin.minigame`
- Package version: `0.1.1`
- Decision: D-006
- Current package path: `game/Packages/com.qq.weixin.minigame/`
- Patch: `Runtime/WXRuntimeExtDef.cs` uses `Object.GetEntityId().GetHashCode()` on Unity 6000 and keeps `Object.GetInstanceID()` for older Unity versions.
- Compile result after patch: no C# compile errors.
- Remaining SDK compile warnings: 6, all in SDK editor code.

## WeChat Conversion

- Config asset: `Assets/WX-WASM-SDK-V2/Editor/MiniGameConfig.asset`
- Project name: `one_draw_task020_spike`
- AppID: `wx0000000000000000`
- Output path used during run: `Builds/TASK-020-WeChatPatched`
- Invocation: `WeChatWASM.WXEditorWin.DoExport(true)`
- Result evidence: Editor log printed `[Converter] All done!`
- Generated output included `minigame/project.config.json`, `game.js`, `game.json`, `webgl.wasm.framework.unityweb.js`, and `wasmcode/*.br`.
- Conversion output was removed after recording evidence and is not committed.

## Known Issues

- WeChat Developer Tools CLI was not found in PATH or common Tencent/local install directories.
- Developer Tools import and phone run were not executed.
- Conversion logged one non-blocking SDK `Exception`: `UnMatched WXReplaceRules rule: return *handleException(e);?`

## Final Checks

- Script validation for `WechatSpikeProbe.cs`: `0` errors, `0` warnings.
- EditMode tests: `2` total, `2` passed, `0` failed.
- PlayMode runner: succeeded; project currently has `0` authored PlayMode test cases, `0` failed.
- Final Console after clearing test runner noise: `0` entries.
