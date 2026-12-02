---
name: api-dev
description: 在 api/ 下新增或修改 C# 后端功能（Controller、Service、Repository、实体）。用于后端接口开发任务。
---

## 新增一个模块（以 `Xxx` 为例）
1. 在 `docs/api-contract.md` 确认接口定义。
2. `Tickpay.Domain` / `Tickpay.Infrastructure/DomainLayer/Entities`：新增实体；仓储接口放 `InfrastructureLayer/RepositoryInterfaces`。
3. `Tickpay.Infrastructure/InfrastructureLayer/XxxRepository.cs`：继承/使用 `BaseRepository`，参数化 SQL。
4. `Tickpay.Services/Xxx/IXxxService.cs` 与 `XxxService.cs`。
5. `Tickpay.API/Controllers/XxxController.cs`：参照 `CustomerController` 的特性与返回类型。
6. `Tickpay.API/DIConfig.cs`：注册 Repository 与 Service。
7. 运行 `harness/verify.ps1 -Target api`。

编码前先阅读同类现有模块（如 Customer）并保持风格一致。
