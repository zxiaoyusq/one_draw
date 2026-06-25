# Embedded Upstream

- Source: https://github.com/wechat-miniprogram/minigame-tuanjie-transform-sdk
- Commit: `ed4ad28f433c6b52b5fd3f22a6fa155a0c98c228`
- Local patch: `Runtime/WXRuntimeExtDef.cs` uses `Object.GetEntityId().GetHashCode()` on Unity 6000 to avoid CS0619 from obsolete `Object.GetInstanceID()` and obsolete `EntityId` integer conversion.
- Remove this embedded package when an official Unity 6000 compatible SDK is available.
