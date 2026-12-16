---
id: T-006
demand: D-004
title: 后端增加 CORS 配置
type: api # api | frontend | contract | infra
status: done # todo | doing | done | blocked
depends_on: []
---

## 目标

后端按环境配置允许跨域的前端地址。

## 范围（允许修改的文件/目录）

- `api/Tickpay.API/Program.cs`
- `api/Tickpay.API/appsettings.Development.json`、`appsettings.qa.json`、`appsettings.prod.json`

## 实现要点

- 读取配置 `Cors:AllowedOrigins`（字符串数组），策略名 `FrontEnd`，允许任意请求头和方法。
- `app.UseCors("FrontEnd")` 放在异常处理之前，保证异常响应也带跨域头。
- Development：`http://localhost:5173`、`http://127.0.0.1:5173`；qa、prod 为占位符 `QA_FRONTEND_HOST`、`PROD_FRONTEND_HOST`，部署前替换。

## 验收标准

- [x] 允许的地址返回跨域头，其他地址不返回。
- [x] 预检请求成功。
- [x] `harness/verify.ps1 -Target api` 通过。

## 验证结果

- `harness/verify.ps1 -Target api`：dotnet build 0 个错误，全部通过
- 启动 API 实测：Origin 为 `http://localhost:5173` 时返回 `Access-Control-Allow-Origin: http://localhost:5173`；Origin 为 `http://evil.com` 时无该头；OPTIONS 预检返回 204
- qa、prod 的前端地址仍是占位符
