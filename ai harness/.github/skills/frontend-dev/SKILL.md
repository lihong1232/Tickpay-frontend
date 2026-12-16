---
name: frontend-dev
description: 在 front-end/ 下用 React 19 + TypeScript 开发页面、组件、API 封装。用于前端开发任务。
---

## 现状

`front-end/` 已用 Vite 初始化（React 19、TS、Redux Toolkit、Vitest）。脚本：`dev`、`build`、`typecheck`、`lint`、`test`。
后端地址：按环境读取 `.env.development` / `.env.qa` / `.env.production` 中的 `VITE_API_BASE_URL`（开发环境为 `http://localhost:5123`，即 API 启动地址）；构建 QA 用 `npm run build:qa`。
全局状态：在 `src/store/` 新增 slice 并注册到 `store/index.ts`，组件使用 `useAppDispatch` / `useAppSelector`。

## 开发一个功能

1. 对照 `docs/api-contract.md`，在 `src/types/` 写类型（含 `ApiResult<T>`、`PageObject<T>`）。
2. `src/api/` 基于 `client.ts` 的 `request` 封装请求；`src/hooks/` 封装数据与状态逻辑。
3. `src/components/`、`src/pages/` 实现 UI，`src/routes/` 注册路由。
4. 运行 `harness/verify.ps1 -Target front-end`。
