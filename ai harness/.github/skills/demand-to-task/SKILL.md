---
name: demand-to-task
description: 将 demand/ 中状态为 ready 的需求拆分为 task/ 下的开发任务。用于“拆任务”“分解需求”“规划开发”。
---

## 步骤
1. 读取目标需求 `demand/D-xxx-*.md`；`status` 不是 `ready` 或存在“待确认问题”时，先向用户确认。
2. 阅读 `docs/architecture.md`、`docs/api-contract.md` 以及相关代码，确定影响范围。
3. 按 `task/_template.md` 创建任务，编号接续现有最大编号（`T-001-xxx.md`）。
4. 拆分原则：
   - 一个任务只涉及一层（`contract` / `api` / `frontend`），可独立验证。
   - 顺序：`contract` → `api` → `frontend`，用 `depends_on` 表示。
   - 每个任务写明“范围”（允许修改的路径）和可勾选的验收标准。
5. 回填需求文件的 `tasks` 字段，状态改为 `doing`。
6. 向用户汇报任务清单，等待确认后再开始实现。
