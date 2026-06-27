# TASK-400 Text Fix Verification

Date: 2026-06-27

## Scope

- 修正 MainMenu 与 Battle_MVP 中可见 TMP 文本的中英混杂问题。
- 新增 `Assets/ThirdParty/Fonts/NotoSansSC-VF.ttf` 与 `NotoSansSC SDF` TMP 动态字体资产，设置为 TMP 默认/回退字体。
- 将运行时 HUD、教程 Coach、Boss 血条、法诀选择、结算页和失败原因文案改为中文。
- 将 MVP 波次、敌人和法诀 ScriptableObject 显示名/说明改为中文。
- 将后续新建配置资源会使用到的默认显示文本改为中文。

## Evidence

- Play Mode 截图：`artifacts/evals/TASK-400-text-fix/battle-playmode.png`
- EditMode 测试：`artifacts/evals/TASK-400-text-fix/editmode-summary.json`
- PlayMode 测试：`artifacts/evals/TASK-400-text-fix/playmode-summary.json`
- Console 检查：`artifacts/evals/TASK-400-text-fix/console-after-final-tests.json`

## Results

- Unity Console after refresh/play: 0 error, 0 warning.
- EditMode: 44 total, 44 passed, 0 failed.
- PlayMode: 13 total, 13 passed, 0 failed.
- Battle_MVP Play Mode 截图显示中文 HUD/按钮/教程文本，关键 TMP 文本使用 `NotoSansSC SDF` 字体。
