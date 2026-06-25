# TASK-020 SDK Patch Evidence

Date: 2026-06-25

- Decision: D-006, accepted after user approval of scheme 2.
- Upstream: `https://github.com/wechat-miniprogram/minigame-tuanjie-transform-sdk`
- Commit: `ed4ad28f433c6b52b5fd3f22a6fa155a0c98c228`
- Embedded path: `game/Packages/com.qq.weixin.minigame/`
- Nested SDK `.git` directory: removed; root repository remains the only Git repository.
- Local documentation: `game/Packages/com.qq.weixin.minigame/UPSTREAM.md`

Patched file:

```text
game/Packages/com.qq.weixin.minigame/Runtime/WXRuntimeExtDef.cs
```

Patch behavior:

```csharp
#if UNITY_6000_0_OR_NEWER
    return unityObject.GetEntityId().GetHashCode();
#else
    return unityObject.GetInstanceID();
#endif
```

Validation after patch:

- Unity refresh and compile completed.
- `WechatSpikeProbe.cs` validation: 0 errors, 0 warnings.
- Console after compile contained 0 errors and 6 SDK warnings.

Remaining SDK warnings:

- `WXConvertCore.cs(783,94)`: `GraphicsDeviceType.OpenGLES2` obsolete.
- `WXEditorSettingHelper.cs(1195,36)`: `GetScriptingDefineSymbolsForGroup` obsolete.
- `WXEditorSettingHelper.cs(1213,21)`: `SetScriptingDefineSymbolsForGroup` obsolete.
- `WXEditorSettingHelper.cs(1222,21)`: `SetScriptingDefineSymbolsForGroup` obsolete.
- `WXConvertCore.cs(903,36)`: `GetScriptingDefineSymbolsForGroup` obsolete.
- `WXPlayableEditorSettingHelper.cs(19,29)`: unused field.
