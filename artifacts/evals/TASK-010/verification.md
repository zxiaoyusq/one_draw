# TASK-010 Verification

Date: 2026-06-25

## Unity and MCP

- Unity instance: `game@8f449be4f6764976`
- Unity version: `6000.5.1f1`
- Project root: `D:/dev/game/one_draw/game`
- Active scene: `Assets/_Game/Tests/Fixtures/MCP_Smoke.unity`
- MCP package: `com.coplaydev.unity-mcp`
- MCP source: `https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main`
- MCP lock hash: `85c101f5329ec1b0c6f70cba44614166dd78f53c`

## Rendering

- Default render pipeline asset: `PC_RPAsset`
- Quality render pipeline asset: `PC_RPAsset`
- RendererData: `OneDraw_2DRenderer`
- RendererData type: `UnityEngine.Rendering.Universal.Renderer2DData`
- URP package version: `17.5.0`

## Scene Smoke

- Scene saved at `game/Assets/_Game/Tests/Fixtures/MCP_Smoke.unity`.
- Scene contains a Camera, a red Sprite, a Canvas text label, and a 2D global light.
- Game View screenshot with UI: `artifacts/evals/TASK-010/mcp_smoke_gameview.png`
- Camera-render screenshot: `artifacts/evals/TASK-010/mcp_smoke_playmode.png`
- Final true Play Mode Console check after clear/re-run: `0` entries.

## Tests

- Script validation: `Assets/_Game/Tests/EditMode/McpSmokeTests.cs`, `0` errors, `0` warnings.
- EditMode job: `451bb9bbbd194a229ca43ea3c97690e5`
- EditMode result: `2` total, `2` passed, `0` failed, `0` skipped.
- Passing tests:
  - `OneStrokeDemon.Tests.McpSmokeTests.DefaultPipelineUsesRenderer2D`
  - `OneStrokeDemon.Tests.McpSmokeTests.ProjectUsesExpectedUnityVersion`
- PlayMode job: `89287e730b744208af08ec7e5fd320c1`
- PlayMode runner result: succeeded with `0` failed. TASK-010 does not add authored PlayMode test cases.

## Notes

- Unity TestRunner emitted transient runner logs during PlayMode test execution. After clearing those runner logs, a separate true Play Mode smoke run of `MCP_Smoke` produced `0` Console entries.
- No gameplay code was created for this task.
