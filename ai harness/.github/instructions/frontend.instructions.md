---
description: React 19 + TypeScript 前端编码规范
applyTo: "front-end/**/*.{ts,tsx}"
---
- 仅使用函数组件与 hooks；TypeScript `strict`，禁止 `any`（确需时写明原因）。
- 接口类型与 `docs/api-contract.md` 保持一致，请求统一封装在 `src/api/`。
- 组件只负责展示，数据获取与状态逻辑放入 hooks。
- 写法保持简单易懂，不使用最新语法：不用 `use`、`useActionState`、`useOptimistic`、表单 actions 等 React 19 新特性，用 `useState`/`useEffect` 等常规 hooks；避免复杂的泛型、条件类型和链式炫技写法。
- 不在代码中硬编码后端地址，使用环境变量（`import.meta.env`）。
