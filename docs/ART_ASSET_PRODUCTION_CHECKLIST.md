# 美术素材制作清单

本文档用于 TASK-410「正式美术生产与导入」前的素材制作、选图、命名和 Unity 导入检查。风格真相以 `docs/ART_BIBLE.md` 为准，提示词来源以 `docs/ART_PROMPTS.md` 为准，玩法与范围分别以 `docs/GAME_DESIGN_MVP.md`、`docs/MVP_SCOPE.md` 为准。

## 1. 当前基线

- 游戏方向：竖屏 9:16 手机画面。
- 当前战斗 Canvas：`750 x 1334` 逻辑分辨率；UI 资产按该尺寸检查可读性。
- Unity：`6000.5.1f1`。
- 渲染：2D URP，URP 2D Renderer。
- UI：uGUI + TextMeshPro。
- 当前灰盒场景：`game/Assets/_Game/Scenes/Battle_MVP.unity`。
- 当前灰盒参考截图：优先在 TASK-410 开始时重新从 Game View 导出；现有 UI 参考可见 `artifacts/evals/UI-portrait/battle-ui-portrait-final.png`。

## 2. 风格约束

所有正式素材必须满足：

- 中国民俗奇幻，暗黑可爱，不写实恐怖。
- 剪纸式清晰厚轮廓 + 手绘水墨晕染纹理。
- 主色为朱砂红、墨黑、旧纸米白；少量暗金与青绿色幽光。
- 火阵眼使用暖橙红，风阵眼使用青白/青绿。
- 统一柔和左上方光源。
- 小尺寸优先可读，敌人、阵眼、按钮不用文字也能区分。
- 不包含可读文字、Logo、水印、边框、写实血腥。

角色、道具、图标、VFX 透明素材必须额外满足：

- 透明背景，主体完整居中。
- 四周保留透明安全边距。
- 无地面场景、无投影硬边、无背景残留。
- 透明边缘不得有白边、黑边、半透明脏边。

## 3. 目录与交付流

```text
ArtSource/
├── Generated/                 # AI/外部工具候选原图，不直接进入 Unity
└── Selected/
    ├── art_manifest.csv       # 选中清单，TASK-410 导入依据
    └── *.png                  # 人工确认选中的最终透明/背景图

game/Assets/_Game/Art/
├── Backgrounds/               # 战斗背景、道路叠层、入口等
├── Sprites/
│   ├── Props/                 # 神龛、妖门、阵眼等
│   ├── Enemies/               # 普通敌人与 Boss
│   └── UI/                    # 图标、面板、按钮
├── VFX/                       # SpriteSheet、笔刷、法术特效
├── Materials/                 # RuneLine 等材质
└── Atlases/                   # SpriteAtlas
```

规则：

- 未选中的 AI 原图不得进入 `game/Assets/`。
- `ArtSource/Generated/` 中的大图默认不提交，除非明确需要溯源。
- `ArtSource/Selected/art_manifest.csv` 中每个 `selected` 行必须有 `file_name`。
- 第三方购买素材放在 `game/Assets/ThirdParty/`，不要混入 `_Game`。
- 素材替换时逐类导入、逐类截图验证，不一次性全换。

## 4. 命名规范

文件名使用小写英文、数字和下划线：

```text
<asset_id>__<short_name>__<variant>.png
```

示例：

```text
bg_001__battle_courtyard__base.png
node_001__fire_node__off.png
node_001__fire_node__on.png
en_002__swift_wisp__main.png
boss_001__ink_nian__p2.png
ui_003__edict_button__normal.png
fx_004__fire_wind_tornado__sheet_12f.png
```

变体后缀建议：

- `base`：基础版。
- `off` / `on`：未激活 / 激活。
- `normal` / `pressed` / `disabled`：按钮状态。
- `p1` / `p2` / `p3`：Boss 阶段。
- `sheet_8f` / `sheet_12f`：VFX 合图帧数。

## 5. 通用制作规格

| 类型 | 源文件建议 | Unity 导入 | 关键要求 |
|---|---:|---|---|
| 战斗背景 | 1536 x 2732 或更高 | Sprite，Max Size 2048；质量不够时拆分 | 保留道路、神龛、火/风阵眼位置，不含 UI/敌人/文字 |
| 透明角色/道具 | 512-1024 方图 | Sprite，PPU 100，Alpha Is Transparency On | 主体完整，中心对齐，轮廓清晰 |
| UI 图标 | 256 x 256 | Sprite (2D and UI)，Mip Maps Off | 48-96 像素显示仍可辨识 |
| UI 面板/按钮 | 512-1024 宽图 | Sprite (2D and UI)，按需 9-slice | 边框可拉伸，中间区域干净 |
| VFX 合图 | 单帧 128-256，规则网格 | Multiple Sprite，Mip Maps Off | 帧尺寸一致，透明间距足够 |
| 符线笔刷 | 128 x 128 | Texture/Sprite，Alpha | 灰度或红色软边，不能有硬方形边 |

额外约束：

- 运行时单张纹理长边默认不超过 2048；更大的源图只保留在 `ArtSource/Selected/`，导入时压缩或拆分。
- 背景如果导入后道路不清楚，优先拆出道路叠层，而不是让程序路径依赖背景像素。
- 角色和交互物默认 Pivot = Center；UI 默认 Pivot = Center；需要贴地对齐的装饰可单独说明。
- 默认 PPU = 100；不要为了匹配大小随意改 PPU，优先在 Prefab 或 RectTransform 调整缩放。
- UI 与角色关闭 Mip Maps；大背景是否开启由实际缩放测试决定。
- Sprite Mesh Type 默认 Full Rect；只有透明区域过大且不影响点击/碰撞时才用 Tight。

## 6. Unity 导入分组

| 分组 | 目标路径 | Atlas | 压缩建议 |
|---|---|---|---|
| 背景/道路/入口 | `game/Assets/_Game/Art/Backgrounds/` | `BattleEnvironment.spriteatlas` | 高质量压缩，Max Size 2048 |
| 神龛/阵眼/场景道具 | `game/Assets/_Game/Art/Sprites/Props/` | `BattleProps.spriteatlas` | 高质量压缩，Alpha 保留 |
| 敌人与 Boss | `game/Assets/_Game/Art/Sprites/Enemies/` | `Enemies.spriteatlas` | 高质量压缩，Alpha 保留 |
| UI 图标/面板 | `game/Assets/_Game/Art/Sprites/UI/` | `BattleUI.spriteatlas` | UI 清晰优先，Mip Maps Off |
| VFX | `game/Assets/_Game/Art/VFX/` | `BattleVFX.spriteatlas` | 帧间距足够，避免采样串色 |
| 符线材质 | `game/Assets/_Game/Art/Materials/` | 不进 Atlas | URP 2D 可用材质 |

## 7. P0 制作清单：TASK-410 必须先交付

这些资产用于替换当前灰盒，不看文字也要能分辨玩法对象。

| ID | 素材 | 数量 | 建议源尺寸 | 背景 | 当前替换目标 | 备注 |
|---|---|---:|---:|---|---|---|
| BG-001 | 旧镇妖司战斗庭院背景 | 1 | 1536 x 2732 | 不透明 | `Battlefield/Background` | 必须保留双入口、道路汇合、中央神龛空位、火/风阵眼空位 |
| ROAD-001 | 左右道路与汇合道路叠层 | 1-3 | 1536 x 2732 或分段 | 透明 | `LeftRoad` / `RightRoad` / `MergeRoad` | 若 BG-001 道路已足够清晰，可不单独制作 |
| GATE-001 | 左妖门 | 1 | 768 x 768 | 透明 | `LeftDemonGate` | 可与右门共用镜像，但门内方向要合理 |
| GATE-002 | 右妖门 | 1 | 768 x 768 | 透明 | `RightDemonGate` | 入口轮廓要清楚，不能像普通装饰 |
| PROP-001 | 中央镇妖神龛 | 1 | 1024 x 1024 | 透明 | `Shrine` | 要能表现被保护目标，低血量裂纹可放 P1 |
| NODE-001-OFF | 火阵眼未激活 | 1 | 512 x 512 | 透明 | `FireElementNode` | 暖橙红，未激活亮度较低 |
| NODE-001-ON | 火阵眼激活 | 1 | 512 x 512 | 透明 | `FireElementNode` | 同造型亮起，支持运行时切换 |
| NODE-002-OFF | 风阵眼未激活 | 1 | 512 x 512 | 透明 | `WindElementNode` | 青白/青绿，未激活亮度较低 |
| NODE-002-ON | 风阵眼激活 | 1 | 512 x 512 | 透明 | `WindElementNode` | 同造型亮起，支持运行时切换 |
| EN-001 | 纸傀妖 | 1 | 768 x 768 | 透明 | 敌人 Prefab | 小尺寸能看出纸符、杂兵身份 |
| EN-002 | 疾行鬼火 | 1 | 768 x 768 | 透明 | 敌人 Prefab | 必须比纸傀妖更轻、更快、更青绿 |
| EN-003 | 铁甲妖 | 1 | 768 x 768 | 透明 | 敌人 Prefab | 必须一眼看出高防御、低速重量感 |
| BOSS-001-P1 | 吞墨年兽 P1 | 1 | 1024 x 1024 | 透明 | `InkNianBoss` | 普通冲阵阶段 |
| BOSS-001-P2 | 吞墨年兽 P2 | 1 | 1024 x 1024 | 透明 | `InkNianBoss` | 吞符/咬线阶段，身份比例保持一致 |
| BOSS-001-P3 | 吞墨年兽 P3 | 1 | 1024 x 1024 | 透明 | `InkNianBoss` | 最终绕龛阶段，墨旋和符纸更强 |
| UI-001 | 顶部 HUD 背板 | 1 | 750 x 128 | 透明 | `TopHudBand` 等 | 暗墨底，金线分隔，不遮挡文字 |
| UI-002 | 底部操作区背板 | 1 | 750 x 260 | 透明 | `BottomCommandBand` | 给敕令/重画/确认提供清晰底层 |
| UI-003 | 敕令按钮 | 3 状态 | 512 x 512 | 透明 | `EdictButton` | 圆形朱砂法印；按钮可读性最高 |
| UI-004 | 重画按钮 | 3 状态 | 256 x 128 | 透明 | `StrokeRedrawButton` | 图标优先，不依赖文字 |
| UI-005 | 确认按钮 | 3 状态 | 256 x 128 | 透明 | `StrokeConfirmButton` | 与重画形成明确主次 |
| UI-006 | 暂停/静音/重开图标 | 3 | 256 x 256 | 透明 | 顶部三个按钮 | 使用图标，不做整块长文字 |
| UI-007 | Boss 血条框与填充 | 1 组 | 512 x 96 | 透明 | `BossHealthBar` | 红黑金，能容纳阶段感 |
| UI-008 | 法诀选择面板与卡框 | 1 组 | 1024 x 512 | 透明 | `BlessingPanel` | 三选一卡牌必须可横向/竖屏展示 |
| UI-009 | 结算卷轴面板 | 1 | 1024 x 1024 | 透明 | `ResultPanel` | 容纳胜负、评分、按钮 |
| SPLASH-001 | 主菜单插画 | 1 | 1080 x 1920 或 750 x 1334 | 不透明 | `MainMenu` 背景 | 画面上下留标题和开始按钮空间 |

## 8. P1 制作清单：反馈与可读性增强

这些资产能明显提升手感，但若时间不足，可随 TASK-420 完成。

| ID | 素材 | 数量 | 建议源尺寸 | 背景 | 用途 |
|---|---|---:|---:|---|---|
| FX-001 | 朱砂符线笔刷端点 | 1 | 128 x 128 | 透明 | `RuneLine.mat` / LineRenderer |
| FX-002 | 符线命中青绿爆点 | 8 帧 | 1024 x 128 或 4x2 网格 | 透明 | 敌人穿线命中 |
| FX-003 | 镇妖印图标/头顶标记 | 1-5 层 | 256 x 256 | 透明 | 敌人印记层数反馈 |
| FX-004 | 印记爆裂 | 8 帧 | 1024 x 128 或 4x2 网格 | 透明 | 敕令引爆 |
| FX-005 | 火燃烧小特效 | 8 帧 | 1024 x 128 或 4x2 网格 | 透明 | 火阵眼附加燃烧 |
| FX-006 | 风击退气流 | 8 帧 | 1024 x 128 或 4x2 网格 | 透明 | 风阵眼反推 |
| FX-007 | 火焰旋风 | 12 帧 | 1536 x 256 或 4x3 网格 | 透明 | 火+风组合敕令 |
| FX-008 | 开放符线敕令脉冲 | 8 帧 | 1024 x 128 或 4x2 网格 | 透明 | 脉冲沿线移动 |
| FX-009 | 闭合封阵收缩环 | 8 帧 | 1024 x 128 或 4x2 网格 | 透明 | 封阵敕令 |
| FX-010 | 神龛自动攻击弹道 | 4-6 帧 | 768 x 128 | 透明 | 神龛补攻 |
| FX-011 | 神龛受击/低血裂纹叠层 | 2-3 | 1024 x 1024 | 透明 | 神龛状态反馈 |
| FX-012 | Boss 吞线/禁线提示 | 1-2 | 512 x 512 | 透明 | P2 禁用线段提示 |
| FX-013 | 敌人死亡纸屑/墨散 | 8 帧 | 1024 x 128 或 4x2 网格 | 透明 | 击败反馈 |

## 9. P2 制作清单：装饰与版本包装

| ID | 素材 | 数量 | 建议源尺寸 | 背景 | 用途 |
|---|---|---:|---:|---|---|
| DECOR-001 | 边缘符纸、铜铃、石灯笼 | 6-10 | 256-512 | 透明 | 背景边缘装饰 |
| DECOR-002 | 地面纸屑/裂纹/墨痕 decal | 6-10 | 256-512 | 透明 | 丰富战场但不挡路 |
| UI-010 | 朱砂/符势/神龛/火/风小图标 | 5 | 256 | 透明 | HUD 指示图标 |
| UI-011 | 法诀专属小图标 | 3 | 256 | 透明 | 朱砂烈、回锋敕、小阵真诀 |
| UI-012 | 评级 S/A/B/C 图章 | 4 | 512 | 透明 | 结算评级 |
| LOGO-001 | 游戏标题字图 | 1 | 1024 x 512 | 透明 | 主菜单；若使用 TMP 可不做 |

## 10. VFX 合图切片规则

- 每帧尺寸一致，例如 128 x 128、192 x 192 或 256 x 256。
- 帧之间至少 8 像素透明间距，避免压缩采样串色。
- 合图建议横排或规则网格；不要把不同特效混在一张图里。
- 合图文件名必须写明帧数，例如 `fx_004__mark_burst__sheet_8f.png`。
- Unity 导入 `Sprite Mode = Multiple`，按网格切片。
- 每个特效第一帧和最后一帧应尽量接近透明，便于对象池回收时不闪烁。

## 11. 背景与道路验收

BG-001 是最容易破坏玩法可读性的资产，必须单独验收：

- 双妖门、两条道路、汇合点和神龛位置与灰盒构图一致。
- 道路区域亮度/纹理与场景边缘有明显区分。
- 装饰集中在边缘，不遮挡路线、阵眼、敌人和符线。
- 火阵眼、风阵眼周围至少保留 1 个阵眼直径的视觉空地。
- 中央神龛周围留出 Boss P3 绕行和封阵观察空间。
- 背景不含敌人、不含 UI、不含可读文字。
- 逻辑路径仍使用 `WaypointPath`，不依赖背景像素。

## 12. UI 验收

以 `750 x 1334` Game View 截图检查：

- 顶部 HUD 不与暂停/静音/重开按钮重叠。
- 底部敕令按钮、重画、确认、朱砂、符势不遮挡中央战斗重点。
- 敕令按钮是第一视觉主按钮，重画与确认是次级按钮。
- 法诀三选一在中文两行说明下不溢出。
- 结算面板能容纳胜利/失败、评分、关键数据和重开/菜单按钮。
- 图标在 48 像素显示时仍能分辨含义。
- UI 面板不得使用会导致文字难读的高对比花纹。

## 13. 选图前检查

每个候选在进入 `ArtSource/Selected/` 前先检查：

- 是否符合 `ART_BIBLE.md` 固定风格锚段。
- 是否无文字、无 Logo、无水印。
- 角色/道具是否透明背景且主体完整。
- 是否与其他同类资产视角一致。
- 小尺寸缩到 64-96 像素是否还能识别。
- 敌人之间是否能一眼区分功能：纸傀妖=普通，鬼火=快速，铁甲妖=高防。
- 火/风阵眼是否能一眼区分元素与激活状态。
- Boss 三阶段是否是同一只年兽，而不是三只不同怪。

## 14. 导入前检查

TASK-410 导入前，`ArtSource/Selected/art_manifest.csv` 至少包含：

```csv
id,file_name,type,status,source_prompt,notes
BG-001,bg_001__battle_courtyard__base.png,background,selected,ART_PROMPTS.md#背景,Use greybox screenshot as composition reference
PROP-001,prop_001__shrine__base.png,sprite,selected,ART_PROMPTS.md#神龛,transparent PNG
```

状态规则：

- `pending`：尚未选图。
- `selected`：已选中，允许导入。
- `rejected`：风格/尺寸/透明/可读性不合格。
- `imported`：Unity 中已导入并替换引用。
- `verified`：Play Mode 截图和 Console 检查通过。

## 15. 导入后验收

每批素材导入后都要保存证据：

- 导入前灰盒截图。
- 导入后 Editor/Game View 截图。
- Play Mode 真实截图。
- Unity Console error/warning。
- Git diff 摘要。

验收标准：

- 不看文字能区分三类敌人、火/风阵眼、神龛和 Boss。
- 道路、敌人、符线和 UI 没有互相遮挡。
- 没有白边、拉伸、模糊、丢引用或 SpriteAtlas 串色。
- 没有新增编译错误或阻断性 Console 错误。
- 不提交 `Library/`、`Temp/`、`Logs/`、构建产物和未选中的大图。
