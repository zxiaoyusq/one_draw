# Unity 6.5 + Codex + MCP for Unity 设置

## 1. Unity

- 安装 Unity `6000.5.1f1`。
- 安装 Web Build Support。
- 在仓库根目录创建 `game/` 2D URP 项目，渲染器使用 URP 2D Renderer。
- 立即把 `game/ProjectSettings/ProjectVersion.txt` 提交到 Git，以固定编辑器版本。

## 2. 安装 MCP for Unity

Unity 中打开：

```text
Window > Package Manager > + > Add package from git URL
```

输入：

```text
https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main
```

安装成功后：

1. `Window > MCP for Unity`。
2. 点击 Auto-Setup 或 Start Server/Start Bridge。
3. 确认 Bridge 与 Server 正常。
4. 当前方案使用 HTTP：`http://localhost:8080/mcp`。
5. 若端口由插件显示为其他值，同步修改 `.codex/config.toml`。

## 3. Codex

项目级 `.codex/config.toml` 已包含：

```toml
[mcp_servers.unityMCP]
url = "http://localhost:8080/mcp"
startup_timeout_sec = 20
tool_timeout_sec = 120
enabled = true
required = false
```

从仓库根目录启动 Codex，然后运行：

```text
/mcp
```

让 Codex：

```text
列出 unity_instances，选择项目名对应实例；读取 project_info；创建一个临时空物体 MCP_SmokeTest；保存场景；删除该物体；读取 Console；运行空测试集。不要修改其他内容。
```

## 4. MCP 使用分工

### 普通文件工具更合适

- C# 代码编辑。
- Markdown、JSON、asmdef 文本。
- Git diff、status、commit。

### Unity MCP 更合适

- GameObject、组件和层级。
- 场景创建、打开、保存和验证。
- Prefab 创建与引用绑定。
- Sprite、Texture、音频导入设置。
- ScriptableObject 资产。
- Console、Play Mode、测试、Build 和 Profiler。

## 5. 每个任务的推荐验证序列

1. 检查并设置 active Unity instance。
2. 清理或记录当前 Console 基线。
3. 修改代码/资源。
4. `refresh_unity` 等待域重载完成。
5. 对改动脚本执行 `validate_script`。
6. `read_console`，修复所有新增 Error。
7. `run_tests` 执行相关 EditMode/PlayMode 测试。
8. 打开目标场景，进入 Play Mode，执行验收路径。
9. 保存 Game View 截图与 Console 摘要到 `artifacts/evals/TASK-ID/`。
10. 退出 Play Mode，保存场景和资产。

## 6. 微信小游戏兼容性冒烟

在核心开发前建立独立分支：

```text
spike/wechat-unity65
```

通过 Package Manager 尝试安装：

```text
https://github.com/wechat-miniprogram/minigame-tuanjie-transform-sdk.git
```

验证最小路径：

- 空场景或简单 Sprite 场景可以构建标准 WebGL。
- 转换插件菜单出现。
- 可以生成微信小游戏工程。
- 微信开发者工具能加载并显示场景。
- 鼠标/触屏点击、音频播放和 Canvas 缩放可用。

把插件版本、commit、Unity 版本、构建设置、错误和结论写入 `docs/PLATFORM_SPIKE.md`。若失败，保留证据并继续 Editor MVP；未经明确决策不自行降级 Unity。
