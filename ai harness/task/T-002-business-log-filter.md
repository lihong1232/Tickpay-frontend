---
id: T-002
demand: D-002
title: LogFilter 记录业务操作日志并脱敏
type: api # api | frontend | contract | infra
status: done # todo | doing | done | blocked
depends_on: []
---

## 目标

补全 `LogFilter`，接口调用后把路径、请求参数、用户、TraceId 写入 `system_log` 表；请求参数中的敏感字段脱敏。

## 范围（允许修改的文件/目录）

- `api/Tickpay.API/Filter/LogFilter.cs`
- `api/Utility/`（新增脱敏工具类，如 `LogMasker.cs`）
- `api/Tickpay.API/DIConfig.cs`（仅在需要时）

## 实现要点

- 在 `OnActionExecuting` 记录请求，字段对应 `SystemLogEntity`：`tracing_id`、`user_id`、`module_id`、`text`、`type`、`create_at`、`user_identity`。
- 参数序列化为 JSON 后脱敏：字段名包含 `password`、`pwd`、`token`、`secret`（不区分大小写）的值替换为 `***`。
- 通过 `context.HttpContext.RequestServices` 取得 `ISystemLogRepositoryInterface`。
- 写库失败只记录到 Serilog，不能影响接口返回。
- 写库不阻塞接口：异步执行，不等待结果。
- 不引入新语法，保持直白写法。

## 验收标准

- [x] 调用业务接口后，`system_log` 新增一条记录，含 TraceId、用户、模块、参数。
- [x] 参数中的 password 等敏感字段显示为 `***`。
- [x] 数据库不可用时接口仍正常返回。
- [x] `harness/verify.ps1 -Target api` 通过。

## 验证结果

- `harness/verify.ps1 -Target api`：dotnet build 0 个错误，全部通过
- 脱敏：临时控制台验证，Password/pwd/apiToken 等字段输出 ***，嵌套对象和数组均生效，非 JSON 输出 ***
- 启动 API 调用接口：过滤器触发对 system_log 的 INSERT；本机无 tick_pay 库，写入失败只记警告，接口不受影响
- 未在真实数据库上验证落库内容；各 Service 里原有的 system_log 写入未改动（仍会各写一条）
