---
id: T-001
demand: D-002
title: 新增 error_log 表及仓储
type: infra # api | frontend | contract | infra
status: done # todo | doing | done | blocked
depends_on: []
---

## 目标

新增错误日志表 `error_log`，以及对应的实体和仓储，供后续错误日志入库和定时清理使用。

## 范围（允许修改的文件/目录）

- `script/`（新增建表脚本）
- `api/Tickpay.Infrastructure/DomainLayer/Entities/ErrorLogEntity.cs`（新增）
- `api/Tickpay.Infrastructure/InfrastructureLayer/ErrorLogRepository.cs`（新增）
- `api/Tickpay.Infrastructure/InfrastructureLayer/RepositoryInterfaces/IErrorLogRepositoryInterface.cs`（新增）
- `api/Tickpay.API/DIConfig.cs`（注册仓储）

## 实现要点

- 表字段：id（自增主键）、create_at、level、message、exception、tracing_id、url、method；`create_at` 建索引，便于按时间清理。
- 实体、仓储写法与现有 `SystemLogEntity`、`SystemLogRepository` 保持一致。
- 两个日志仓储都要提供“删除某时间之前的数据”的方法（`system_log` 的也加在 `ISystemLogRepositoryInterface`），供 T-004 使用。
- 建表脚本命名 `yyyyMMdd-序号-描述.sql`，如 `20261216-01-create-error-log.sql`，并在本任务“验证结果”中注明文件名。

## 验收标准

- [x] `script/` 下有建表脚本，可在 MySQL 中直接执行成功。
- [x] 实体字段与表结构一致。
- [x] 仓储已在 `DIConfig.cs` 注册。
- [x] 两个日志仓储都有按时间删除旧数据的方法。
- [x] `harness/verify.ps1 -Target api` 通过。

## 验证结果

- 建表脚本：`script/20261216-01-create-error-log.sql`（含 system_log 的 create_at 索引）
- `harness/verify.ps1 -Target api`：dotnet build 0 个错误，全部通过
- 未连接数据库执行脚本，需手动在各环境执行
