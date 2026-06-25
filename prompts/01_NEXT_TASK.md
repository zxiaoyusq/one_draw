读取 `AGENTS.md`、权威设计文档、`docs/PROGRESS.md` 与 `docs/TASKS.md`。

选择第一个 status=READY 且依赖均为 DONE 的任务，并按以下格式执行：

- 先复述目标、明确不做项、验收路径和预计改动文件。
- 检查 Git 工作树，保护无关用户改动。
- 需要 Unity 操作时先检查 `unity_instances` 并选择正确实例。
- 只实现当前任务，不处理后续任务。
- 运行脚本验证、Console 检查、相关 EditMode/PlayMode 测试和真实 Play Mode 验收。
- 把截图/日志保存到 `artifacts/evals/TASK-ID/`。
- 自查 diff，寻找假实现、未接引用、状态泄漏和无关改动。
- 更新 TASKS、PROGRESS、BUGS/DECISIONS（如适用）。
- 验收通过后创建一个原子 commit；否则标记 BLOCKED 或 REVIEW 并写清证据，不宣布完成。
