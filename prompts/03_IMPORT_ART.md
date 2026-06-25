执行正式美术导入批次。先读取 `docs/ART_BIBLE.md`、`docs/ART_PROMPTS.md` 和 `ArtSource/Selected/art_manifest.csv`。

规则：

- 只处理 manifest 中 status=approved 的资产。
- 先检查尺寸、Alpha、背景残留、命名、视角和用途；不合格资产列入报告，不自动“凑合”。
- 每次只替换一个资产组：背景 → 场景道具 → 敌人 → Boss → UI → VFX。
- 使用 Unity MCP 设置 Texture/Sprite 导入、切片、Atlas、Prefab 引用和 Sorting。
- 每组替换后进入 Play Mode，保存前后截图并检查 Console。
- 不修改玩法数值来掩盖视觉问题。
- 完成后更新 manifest 的 imported 状态和 `docs/PROGRESS.md`。
