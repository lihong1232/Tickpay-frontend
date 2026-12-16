# AI 主导开发目录

全栈项目：`api/`（C# / ASP.NET Core 分层架构）+ `front-end/`（React 19 + TypeScript + Vite + Redux Toolkit）。
AI 按 **需求(demand) → 任务(task) → 实现 → 验证(harness) → 归档** 的流程工作。

## 目录

| 路径                    | 用途                                                                          |
| ----------------------- | ----------------------------------------------------------------------------- |
| `demand/`               | 需求文档。每个需求一个文件，编号 `D-001-xxx.md`，模板见 `demand/_template.md` |
| `task/`                 | 任务文档。由需求拆分，编号 `T-001-xxx.md`，模板见 `task/_template.md`         |
| `harness/`              | 约束与验证：工作流、完成标准、检查脚本                                        |
| `.github/skills/`       | AI 技能（api-dev、frontend-dev、demand-to-task、verify）                      |
| `.github/instructions/` | 按文件路径自动生效的编码规范                                                  |
| `docs/`                 | 架构、API 契约、决策记录                                                      |
| `script/`               | 数据库脚本（建表、初始化数据、结构变更）                                      |
| `prototype/`            | 原型图及相关说明，需求文档可引用对应文件                                      |
| `api/`                  | 后端（见 `docs/architecture.md`）                                             |
| `front-end/`            | 前端（React 19 + TS）                                                         |

## 工作流（必须遵守）

1. 读取 `demand/` 中状态为 `ready` 的需求；信息不足先提问，不要猜。
2. 使用 `demand-to-task` 技能拆分为 `task/` 下的任务，并在需求中回填任务编号。
3. 一次只做一个任务；将任务状态改为 `doing`，只修改任务“范围”内的文件。
4. 实现前后端联动时，先更新 `docs/api-contract.md`，再写后端，最后写前端。
5. 完成后运行 `harness/verify.ps1`，通过后才能把任务置为 `done`，并填写“验证结果”。
6. 所有任务完成后，需求状态置为 `done`。

详细规则见 `harness/workflow.md` 与 `harness/definition-of-done.md`。

## 通用规则

- 回复与文档使用中文，代码标识符使用英文。
- 代码以简洁易懂为先：不使用最新或冷门语法，优先写直白、常见的写法；方法短小、命名清晰，只在必要处写注释。
- 不做需求之外的重构或“顺手优化”。
- 不提交密钥、连接串；配置走 `appsettings*.json` / `.env`（不入库）。
- 不修改 `bin/`、`obj/` 目录。
- 需要生成数据库更新信息（建表、改字段、初始化数据等）时，将 SQL 脚本文件放入 `script/`，命名 `yyyyMMdd-序号-描述.sql`，并在对应任务中注明脚本文件名。
- 破坏性操作（删除文件、改数据库结构、force push）先征得确认。
