---
description: C# 后端编码规范
applyTo: "api/**/*.cs"
---
- 分层：Controller → Service(接口+实现) → Repository(接口+实现)，禁止跨层调用。
- Controller 保持与 `CustomerController` 一致：`[ApiController]`、`[Route("[controller]")]`、`[LogFilter]`，返回 `Task<ApiResult<T>>`。
- 新增 Service/Repository 必须在 `api/Tickpay.API/DIConfig.cs` 注册。
- 数据访问使用参数化 SQL，不拼接用户输入。
- I/O 使用 async/await。
- 不修改 `bin/`、`obj/`。
- 写法保持简单易懂，不使用最新语法：不用 record、主构造函数、集合表达式 `[]`、模式匹配花样写法、顶级语句等；用普通 class、显式类型、传统 if/switch、LINQ 仅限简单查询。
