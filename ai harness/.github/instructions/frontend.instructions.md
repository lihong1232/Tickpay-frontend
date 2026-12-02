---
description: React 19 + TypeScript 前端编码规范
applyTo: "front-end/**/*.{ts,tsx}"
---
- 仅使用函数组件与 hooks；TypeScript `strict`，禁止 `any`（确需时写明原因）。
- 接口类型与 `docs/api-contract.md` 保持一致，请求统一封装在 `src/api/`。
- 组件只负责展示，数据获取与状态逻辑放入 hooks。
- 使用 React 19 特性（`use`、`useActionState`、`useOptimistic`、表单 actions）时仅在确有收益处使用。
- 不在代码中硬编码后端地址，使用环境变量（`import.meta.env`）。
