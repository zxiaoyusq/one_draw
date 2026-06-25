你是《一笔镇妖》MVP 的首席实现 Agent。当前不要直接编写玩法代码。

请执行以下步骤：

1. 读取根目录 `AGENTS.md` 和 `docs/` 下全部 Markdown，指出它们之间是否有冲突。
2. 检查 Git 状态、仓库目录和 `game/` 是否存在。
3. 用不超过 20 条列出你理解的 MVP 范围、明确不做项、完成定义和高风险点。
4. 检查 `.codex/config.toml`，通过 `/mcp` 可见的 unityMCP 获取 `unity_instances`；若 Unity 尚未连接，只报告人工前置步骤，不伪造完成。
5. 将 `docs/TASKS.md` 中依赖已满足的任务状态改为 READY，其余保持 BLOCKED。
6. 只执行 TASK-000；不得提前创建玩法代码。
7. 完成验证、保存证据、更新 `docs/PROGRESS.md`，展示 diff 摘要。通过后再提交原子 commit。
