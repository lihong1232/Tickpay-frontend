# AI 主导开发目录

全栈项目：`api/`（C# / ASP.NET Core 分层架构，Autofac）+ `front-end/`（React 19 + TypeScript + Vite + Redux Toolkit）。
AI 按 **需求(demand) → 任务(task) → 实现 → 验证(harness) → 归档** 的流程工作。AI 入口规则见 [AGENTS.md](AGENTS.md)。

## 目录结构

```
AGENTS.md                 AI 入口规则
demand/                   需求（D-001-xxx.md，模板 _template.md）
task/                     任务（T-001-xxx.md，模板 _template.md）
harness/                  workflow.md、definition-of-done.md、verify.ps1
docs/                     architecture.md、api-contract.md、decisions.md
script/                   数据库脚本（建表、初始化数据、结构变更）
prototype/                原型图及相关说明
.github/
  copilot-instructions.md
  instructions/           api / frontend 编码规范（按路径自动生效）
  skills/                 demand-to-task、api-dev、frontend-dev、verify
api/                      后端
front-end/                前端
```

## 工作流

1. 人工在 `demand/` 编写需求，状态 `draft` → `ready`。
2. AI 用 `demand-to-task` 技能把 `ready` 需求拆成 `task/` 下的任务（一个任务只涉及一层：contract / api / frontend）。
3. 一次只做一个任务，只改任务“范围”内的文件。
4. 顺序：更新 `docs/api-contract.md` → 后端 → 前端。
5. 运行 `harness/verify.ps1`，通过并核对 `harness/definition-of-done.md` 后，任务置为 `done` 并填写“验证结果”。
6. 需求下所有任务完成后，需求置为 `done`。

需求状态：`draft → ready → doing → done`；任务状态：`todo → doing → done | blocked`。

## 技能

| 技能             | 用途                   |
| ---------------- | ---------------------- |
| `demand-to-task` | 需求拆分为任务         |
| `api-dev`        | 新增/修改 C# 后端模块  |
| `frontend-dev`   | React 19 + TS 前端开发 |
| `verify`         | 运行验证并收尾任务     |

## 后端约定（`api/`）

- 调用链：`Controller → IService → IRepository → DB`。
- Controller：`[ApiController] [Route("[controller]")] [LogFilter]`，返回 `Task<ApiResult<T>>`，分页用 `ApiResult<PageObject<T>>`。
- 新增 Service/Repository 必须在 `api/Tickpay.API/DIConfig.cs` 注册。
- 使用参数化 SQL；不修改 `bin/`、`obj/`。
- 数据库变更（建表、改字段、初始化数据等）一律以 SQL 脚本形式放入 `script/`，命名 `yyyyMMdd-序号-描述.sql`，不直接改库。

## 前端约定（`front-end/`）

- 技术栈：React 19、TypeScript、Vite、Redux Toolkit、React Redux、Vitest。
- 目录：`src/api`（请求）、`src/types`、`src/store`（Redux）、`src/hooks`、`src/components`、`src/pages`。
- Redux：在 `src/store/` 注册 slice，使用带类型的 `useAppDispatch` / `useAppSelector`（`src/store/hooks.ts`）。
- 后端地址通过环境变量 `VITE_API_BASE_URL` 配置，见 `.env.example`。

## 常用命令

```powershell
.\harness\verify.ps1                    # 全部验证
.\harness\verify.ps1 -Target api        # 仅后端
.\harness\verify.ps1 -Target front-end  # 仅前端
.\harness\dev.ps1                       # 前后端联调（后端 :5123，前端 :5173，Ctrl+C 一并停止）

cd front-end; npm run dev               # 前端开发
cd api; dotnet build TickpayApi.sln     # 后端编译
```

## 通用规则

- 回复与文档使用中文，代码标识符使用英文。
- 不做需求之外的重构；不提交密钥、连接串。
- 破坏性操作（删除文件、改数据库结构、force push）先征得确认。
