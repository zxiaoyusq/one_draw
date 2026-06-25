# TASK-020 WeChat Conversion Evidence

Date: 2026-06-25

## Configuration

- Config asset: `Assets/WX-WASM-SDK-V2/Editor/MiniGameConfig.asset`
- Project name: `one_draw_task020_spike`
- AppID: `wx0000000000000000`
- Relative output: `Builds/TASK-020-WeChatPatched`
- Development build: enabled
- Clean build: enabled
- WebGL 2: enabled
- Render thread: disabled

The committed config was sanitized after conversion so it does not contain a local absolute path.

## Conversion

- Invocation: `WeChatWASM.WXEditorWin.DoExport(true)`
- Editor log result: `[Converter] All done!`
- Generated directory during run: `game/Builds/TASK-020-WeChatPatched/minigame`
- Generated files included:
  - `project.config.json`
  - `game.js`
  - `game.json`
  - `weapp-adapter.js`
  - `unity-namespace.js`
  - `webgl.wasm.framework.unityweb.js`
  - `wasmcode/caddd1ab6572f066.webgl.wasm.code.unityweb.wasm.br`

Generated `project.config.json` used:

```json
{
  "compileType": "game",
  "appid": "wx0000000000000000",
  "projectname": "one_draw_task020_spike",
  "simulatorType": "wechat",
  "libVersion": "latest"
}
```

The conversion output was removed after recording evidence and is not committed.

## Not Executed

- WeChat Developer Tools import was not executed.
- Phone run was not executed.

Reason:

- No WeChat Developer Tools CLI was found in PATH or common Tencent/local install directories.

Manual follow-up:

1. Install and log into WeChat Developer Tools.
2. Re-run the Unity WeChat conversion with the same config.
3. Import `Builds/TASK-020-WeChatPatched/minigame` in WeChat Developer Tools.
4. Verify button log, audio playback, Canvas ratio, and screen size text.
5. Run on a phone and record device model, base library version, logs, screenshot, foreground/background behavior, touch, and audio.

## Known Conversion Log

The SDK logged a non-blocking exception-like entry during replacement:

```text
UnMatched WXReplaceRules rule: return *handleException(e);?
```

The converter continued and printed `[Converter] All done!`.
