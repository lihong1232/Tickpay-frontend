# React + TypeScript + Vite

## 环境配置

接口地址通过 `VITE_API_BASE_URL` 配置，代码中用 `import.meta.env.VITE_API_BASE_URL` 读取。

| 文件               | 使用场景                                 | 命令                    |
| ------------------ | ---------------------------------------- | ----------------------- |
| `.env.development` | 本地开发，指向本地后端 `http://localhost:5123` | `npm run dev`           |
| `.env.qa`          | QA 环境                                  | `npm run build:qa`      |
| `.env.production`  | 生产环境                                 | `npm run build`         |
| `.env.local`       | 个人本地覆盖，不提交                     | -                       |

- 本地后端地址与 API 的 http 启动配置一致（`http://localhost:5123`）。浏览器直接请求该地址，后端需允许前端开发地址跨域（CORS）。`vite.config.ts` 中的 `/api` 代理目前未使用。
- qa、production 中的 `QA_API_HOST`、`PROD_API_HOST` 是占位符，部署前替换为真实地址。
- 这些文件只放接口地址，不要放密钥，`VITE_` 开头的变量会打进前端代码。


This template provides a minimal setup to get React working in Vite with HMR and some Oxlint rules.

Currently, two official plugins are available:

- [@vitejs/plugin-react](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react) uses [Oxc](https://oxc.rs)
- [@vitejs/plugin-react-swc](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react-swc) uses [SWC](https://swc.rs/)

## React Compiler

The React Compiler is not enabled on this template because of its impact on dev & build performances. To add it, see [this documentation](https://react.dev/learn/react-compiler/installation).

## Expanding the Oxlint configuration

If you are developing a production application, we recommend enabling type-aware lint rules by installing `tsrs` and editing `.oxlintrc.json`:

```json
{
  "$schema": "./node_modules/oxlint/configuration_schema.json",
  "plugins": ["react", "typescript", "oxc"],
  "options": {
    "typeAware": true
  },
  "rules": {
    "react/rules-of-hooks": "error",
    "react/only-export-components": ["warn", { "allowConstantExport": true }]
  }
}
```

See the [Oxlint rules documentation](https://oxc.rs/docs/guide/usage/linter/rules) for the full list of rules and categories.
