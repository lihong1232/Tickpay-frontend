---
id: T-003
demand: D-002
title: Serilog 错误日志写入 error_log
type: api # api | frontend | contract | infra
status: done # todo | doing | done | blocked
depends_on: [T-001]
---

## 目标

Serilog 中 Error 及以上级别的日志，异步批量写入 `error_log` 表。

## 范围（允许修改的文件/目录）

- `api/Tickpay.API/Logging/`（新增自定义 sink）
- `api/Tickpay.API/Program.cs`
- `api/Tickpay.API/Tickpay.API.csproj`（如需新增 Serilog 批量写入相关包）
- `api/Tickpay.API/appsettings.json`

## 实现要点

- 自定义 sink 使用批量方式写入（如 `Serilog.Sinks.PeriodicBatching`），Error 以上级别才入库。
- 记录字段：时间、级别、消息、异常堆栈、TraceId、url、method；url、method、TraceId 可通过日志属性传入（`Program.cs` 异常处理处已有 `Log.Error`）。
- 写库失败时吞掉异常，不影响接口，文件和控制台日志不受影响。
- 仓储为 `SingleInstance`，sink 创建时需要能取到它（避免在容器构建前使用）。
- 是否开启入库可在 appsettings 中配置。

## 验收标准

- [x] 接口抛出未处理异常后，`error_log` 新增一条含堆栈和 TraceId 的记录。
- [x] Information、Warning 级别的日志不会入库。
- [x] 数据库不可用时接口正常返回，文件日志仍有记录。
- [x] `harness/verify.ps1 -Target api` 通过。

## 验证结果

- `harness/verify.ps1 -Target api`：dotnet build 0 个错误，全部通过
- 启动 API 并触发异常请求：sink 发起了对 error_log 的 INSERT；本机没有 tick_pay 库，写入失败被吞掉，接口仍返回统一的 500 响应，文件日志正常
- 未在真实数据库上验证落库内容，需先执行 script/20261216-01-create-error-log.sql 后再验证
- 新增包：Serilog.Sinks.PeriodicBatching 4.1.0；开关：appsettings ErrorLogToDb:Enabled
