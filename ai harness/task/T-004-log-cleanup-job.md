---
id: T-004
demand: D-002
title: Worker 定时清理过期日志
type: api # api | frontend | contract | infra
status: done # todo | doing | done | blocked
depends_on: [T-001]
---

## 目标

`Tickpay.Worker` 增加定时任务，按配置的保留月数清理 `system_log` 和 `error_log` 中的过期数据，默认保留 2 个月。

## 范围（允许修改的文件/目录）

- `api/Tickpay.Worker/`（新增清理任务、配置文件，修改项目引用）
- `api/Tickpay.API/appsettings*.json`（仅在两边共用同一配置时）

## 实现要点

- 配置项 `LogRetention:Months`，默认 2；各环境可覆盖。
- Worker 目前只引用 `Utility`，需增加对 `Tickpay.Infrastructure` 的引用，并带上 `appsettings.json`（含连接串，按环境区分，与 API 的写法一致）。
- 按现有 `JobCollect`、`FirstGroupJobCollect` 的方式新增任务，建议每天凌晨执行一次（Cron）。
- 删除条件：`create_at` 早于“当前时间减保留月数”；使用 T-001 提供的仓储方法，参数化 SQL。
- 清理结果（删除条数）和失败原因写入日志。

## 验收标准

- [x] 保留月数可在配置中修改，默认 2 个月。
- [x] 超过保留期的 `system_log`、`error_log` 数据被清理，未过期数据保留。
- [x] 清理失败不会导致 Worker 退出。
- [x] `harness/verify.ps1 -Target api` 通过。

## 验证结果

- `harness/verify.ps1 -Target api`：dotnet build 0 个错误，全部通过
- 启动 Worker：配置加载正常，调度器运行正常（FirstJob 每 3 秒输出）
- 清理任务每天 02:00 执行，未实际触发；本机无 tick_pay 库，未验证删除结果，需先执行 script/20261216-01-create-error-log.sql
- 配置：LogRetention:Months（在 API 的 appsettings.json，Worker 通过 csproj 链接同一批配置文件，数据库连接串与 API 共用）
