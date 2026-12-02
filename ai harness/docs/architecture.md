# 架构

## 后端 `api/`（.NET，Autofac 依赖注入）

| 项目                     | 职责                                                                                 |
| ------------------------ | ------------------------------------------------------------------------------------ |
| `Tickpay.API`            | Controller、Filter（`LogFilter`）、`DIConfig.cs` 注册、`Program.cs`                  |
| `Tickpay.Services`       | 业务服务，按模块分目录：`<Module>/I<Module>Service.cs` + `<Module>Service.cs`        |
| `Tickpay.Infrastructure` | 仓储实现 `InfrastructureLayer/*Repository.cs`、`BaseRepository`、`ConnectionManager` |
| `Tickpay.Domain`         | 领域实体、模型、仓储接口                                                             |
| `Tickpay.Worker`         | 后台定时任务                                                                         |
| `Utility`                | 通用工具（MD5、Redis、校验、配置）                                                   |

调用链：`Controller → IService → IRepository → DB`。

现有约定（新代码保持一致）：

- Controller：`[ApiController] [Route("[controller]")] [LogFilter]`，方法用 `[Route("动作名")]` + `[HttpGet]/[HttpPost]`，返回 `Task<ApiResult<T>>`。
- 分页返回 `ApiResult<PageObject<T>>`。
- 在 `DIConfig.cs` 中注册 Repository 与 Service（`SingleInstance`）。
- 现有模块：User、Role、RolePermission、Customer。

## 前端 `front-end/`

React 19 + TypeScript（Vite）。建议结构：

```
src/
  api/        # 请求封装，与 docs/api-contract.md 对应
  types/      # 与后端 ApiResult / Entity 对应的类型
  hooks/
  components/
  pages/
  routes/
```
